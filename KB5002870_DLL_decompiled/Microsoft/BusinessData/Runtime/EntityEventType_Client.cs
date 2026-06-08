using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime;

[ClientCallableType(Name = "EntityEventType", ServerTypeId = "7D5E72A8-E4CA-4813-84C4-A479614927D0", ScriptClientNamespace = "SP.BusinessData.Runtime", ValueObject = true)]
[SubsetCallableType]
internal enum EntityEventType_Client
{
	None,
	ItemAdded,
	ItemUpdated,
	ItemDeleted
}
