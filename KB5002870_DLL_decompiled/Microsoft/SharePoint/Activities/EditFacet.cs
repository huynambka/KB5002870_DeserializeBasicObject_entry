using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "FC3799DD-5226-4671-AE94-1661F1A81983", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class EditFacet
{
}
