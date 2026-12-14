namespace DirectoryAwarePredictor;

internal readonly record struct RankedCommand(string Text, string RecordedDirectory);

internal static class HistoryStore
{
	private static readonly object Lock = new();
	private static readonly LinkedList<(string Cmd, string Dir)> History = new();

	private const int MaxEntries = 2000;

	public static void Record(string command, string directory)
	{
		if (string.IsNullOrWhiteSpace(command))
			return;

		if (!PredictorSettings.ShouldRecord(command))
			return;

		var dir = PathNormalizer.Normalize(directory);

		lock (Lock)
		{
			RemoveExact(command, dir);
			History.AddFirst((command, dir));

			while (History.Count > MaxEntries)
				History.RemoveLast();
		}
	}

	public static IEnumerable<RankedCommand> GetRanked(string input, string cwd, int? maxCount = null)
	{
		var normalizedCwd = PathNormalizer.Normalize(cwd);
		var prefix = input ?? string.Empty;
		var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		var count = 0;

		lock (Lock)
		{
			foreach (var (cmd, dir) in History)
			{
				if (maxCount is int limit && count >= limit)
					yield break;

				if (!cmd.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
					continue;

				if (!PredictorSettings.ShouldInclude(cmd, dir, normalizedCwd))
					continue;

				if (!seen.Add(cmd))
					continue;

				yield return new RankedCommand(cmd, dir);
				count++;
			}
		}
	}

	private static void RemoveExact(string command, string directory)
	{
		for (var node = History.First; node is not null; node = node.Next)
		{
			if (string.Equals(node.Value.Cmd, command, StringComparison.Ordinal) &&
			    PathNormalizer.Equals(node.Value.Dir, directory))
			{
				History.Remove(node);
				return;
			}
		}
	}
}