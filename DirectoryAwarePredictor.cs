using System.Management.Automation.Subsystem.Prediction;

namespace DirectoryAwarePredictor;

public class DirectoryAwarePredictor : ICommandPredictor
{
	private const int MaxSuggestions = 50;

	private readonly Guid _guid;

	public Guid Id => _guid;
	public string Name => nameof(DirectoryAwarePredictor);
	public string Description =>
		"Directory-scoped history for navigation commands; everything else is shown in every folder.";

	internal DirectoryAwarePredictor(string guid)
	{
		_guid = new Guid(guid);
	}

	public SuggestionPackage GetSuggestion(
		PredictionClient client,
		PredictionContext context,
		CancellationToken cancellationToken)
	{
		var input = context.InputAst.Extent.Text;
		var cwd = Environment.CurrentDirectory;
		var suggestions = new List<PredictiveSuggestion>();

		foreach (var entry in HistoryStore.GetRanked(input, cwd, MaxSuggestions))
		{
			cancellationToken.ThrowIfCancellationRequested();

			var tooltip = PathNormalizer.Equals(entry.RecordedDirectory, cwd)
				? entry.RecordedDirectory
				: $"{entry.RecordedDirectory} (other directory)";

			suggestions.Add(new PredictiveSuggestion(entry.Text, tooltip));
		}

		return suggestions.Count == 0
			? default
			: new SuggestionPackage(suggestions);
	}

	public bool CanAcceptFeedback(PredictionClient client, PredictorFeedbackKind feedback) => false;

	public void OnSuggestionDisplayed(PredictionClient client, uint session, int countOrIndex)
	{
	}

	public void OnSuggestionAccepted(PredictionClient client, uint session, string acceptedSuggestion)
	{
	}

	public void OnCommandLineAccepted(PredictionClient client, IReadOnlyList<string> history)
	{
	}

	public void OnCommandLineExecuted(PredictionClient client, string commandLine, bool success)
	{
		if (!success)
			return;

		HistoryStore.Record(commandLine, Environment.CurrentDirectory);
	}
}