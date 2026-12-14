namespace DirectoryAwarePredictor;

internal static class PathNormalizer
{
	public static string Normalize(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
			return string.Empty;

		try
		{
			return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		}
		catch
		{
			return path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		}
	}

	public static bool Equals(string a, string b) =>
		string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);
}