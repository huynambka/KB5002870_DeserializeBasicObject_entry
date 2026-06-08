using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "3CED95DC-1ABB-424B-A27A-228F4920E1B0", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class CreateFacet
{
}
