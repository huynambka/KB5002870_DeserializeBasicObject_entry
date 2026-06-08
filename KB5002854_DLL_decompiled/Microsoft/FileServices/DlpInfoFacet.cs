using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "dataLossPrevention", RequiredRight = ResourceRight.None, ServerTypeId = "23A0306D-81C9-4630-82B9-B09E062540DD", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class DlpInfoFacet
{
	[ClientCallableProperty(Name = "notify", RequiredRight = ResourceRight.None, SetProperty = false)]
	public DlpPolicyType Notify { get; internal set; }

	[ClientCallableProperty(Name = "block", RequiredRight = ResourceRight.None, SetProperty = false)]
	public DlpPolicyType Block { get; internal set; }

	internal DlpInfoFacet(FileServiceConstants.DLPOptions.DlpType type)
	{
		if (type.HasFlag(FileServiceConstants.DLPOptions.DlpType.block))
		{
			Block = new DlpPolicyType();
		}
		if (type.HasFlag(FileServiceConstants.DLPOptions.DlpType.notify))
		{
			Notify = new DlpPolicyType();
		}
	}
}
