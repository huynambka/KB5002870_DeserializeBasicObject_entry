using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "createAction", RequiredRight = ResourceRight.None, ServerTypeId = "D38B659C-3326-491B-BA46-0D297DC1B43B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class CreateFacet
{
	internal CreateFacet()
	{
	}
}
