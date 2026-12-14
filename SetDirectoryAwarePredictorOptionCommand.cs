using System.Management.Automation;

namespace DirectoryAwarePredictor;

[Cmdlet(VerbsCommon.Set, "DirectoryAwarePredictorOption")]
[OutputType(typeof(DirectoryAwarePredictorOptions))]
public sealed class SetDirectoryAwarePredictorOptionCommand : PSCmdlet
{
	[Parameter]
	public string? DirectoryBoundPattern { get; set; }

	/// <summary>
	/// If the command line matches this regex, it is not stored in directory-aware history
	/// (same idea as PSReadLine <c>-AddToHistoryHandler</c> returning <c>$false</c>).
	/// </summary>
	[Parameter]
	public string? ExcludeFromHistoryPattern { get; set; }

	protected override void ProcessRecord()
	{
		if (DirectoryBoundPattern is not null)
			PredictorSettings.SetDirectoryBoundPattern(DirectoryBoundPattern);

		if (ExcludeFromHistoryPattern is not null)
			PredictorSettings.SetExcludeFromHistoryPattern(ExcludeFromHistoryPattern);

		WriteObject(new DirectoryAwarePredictorOptions(
			PredictorSettings.DirectoryBoundPattern,
			PredictorSettings.ExcludeFromHistoryPattern));
	}
}

public sealed record DirectoryAwarePredictorOptions(
	string DirectoryBoundPattern,
	string? ExcludeFromHistoryPattern);