using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "discardCheckoutAction", RequiredRight = ResourceRight.None, ServerTypeId = "9EDE7FEE-6938-4E84-A411-E8F6582EBBAF", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class DiscardCheckoutFacet
{
	internal DiscardCheckoutFacet()
	{
	}
}
