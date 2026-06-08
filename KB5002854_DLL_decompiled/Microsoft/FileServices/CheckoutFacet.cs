using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "checkoutAction", RequiredRight = ResourceRight.None, ServerTypeId = "70F47C96-C887-498A-911B-8DD5D9924883", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class CheckoutFacet
{
	internal CheckoutFacet()
	{
	}
}
