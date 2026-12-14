using System.Text.RegularExpressions;

namespace DirectoryAwarePredictor;

public static class PredictorSettings
{
	private static readonly object Lock = new();

	public const string DefaultDirectoryBoundPattern =
		@"^(cd|chdir|set-location|sl|pushd|popd)\b";

	private static Regex _directoryBoundRegex = CreateRegex(DefaultDirectoryBoundPattern);
	private static Regex? _excludeFromHistoryRegex;

	public static string DirectoryBoundPattern
	{
		get { lock (Lock) return _directoryBoundRegex.ToString(); }
	}

	public static string? ExcludeFromHistoryPattern
	{
		get { lock (Lock) return _excludeFromHistoryRegex?.ToString(); }
	}

	public static void SetDirectoryBoundPattern(string pattern)
	{
		if (string.IsNullOrWhiteSpace(pattern))
			throw new ArgumentException("Pattern cannot be empty.", nameof(pattern));

		lock (Lock)
			_directoryBoundRegex = CreateRegex(pattern);
	}

	public static void SetExcludeFromHistoryPattern(string? pattern)
	{
		lock (Lock)
		{
			_excludeFromHistoryRegex = string.IsNullOrWhiteSpace(pattern)
				? null
				: CreateRegex(pattern);
		}
	}

	public static bool IsDirectoryBound(string command)
	{
		var line = command.Trim();
		lock (Lock)
			return _directoryBoundRegex.IsMatch(line);
	}

	public static bool ShouldRecord(string command)
	{
		var line = command.Trim();
		lock (Lock)
			return _excludeFromHistoryRegex is null || !_excludeFromHistoryRegex.IsMatch(line);
	}

	internal static bool ShouldInclude(string command, string recordedDirectory, string currentDirectory)
	{
		if (IsDirectoryBound(command))
			return PathNormalizer.Equals(recordedDirectory, currentDirectory);

		return true;
	}

	private static Regex CreateRegex(string pattern) =>
		new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
}