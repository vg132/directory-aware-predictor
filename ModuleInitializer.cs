using System.Management.Automation;
using System.Management.Automation.Subsystem;

namespace DirectoryAwarePredictor;

/// <summary>
/// Register the predictor on module loading and unregister it on module un-loading.
/// </summary>
public class Init : IModuleAssemblyInitializer, IModuleAssemblyCleanup
{
	private const string Identifier = "D54973C9-52AC-4D4F-B469-533B5509DA93";

	public void OnImport()
	{
		var predictor = new DirectoryAwarePredictor(Identifier);
		SubsystemManager.RegisterSubsystem(SubsystemKind.CommandPredictor, predictor);
	}

	public void OnRemove(PSModuleInfo psModuleInfo)
	{
		SubsystemManager.UnregisterSubsystem(SubsystemKind.CommandPredictor, new Guid(Identifier));
	}
}