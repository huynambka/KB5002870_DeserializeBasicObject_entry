using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AppInstanceErrorType", ServerTypeId = "{D9AF9943-B4F3-45C0-8471-5368C1C72E7E}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
public enum SPAppInstanceErrorType
{
	Transient,
	Configuration,
	App
}
