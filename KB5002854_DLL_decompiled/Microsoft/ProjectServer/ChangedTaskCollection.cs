using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "42f8a23d-32a8-49c3-b334-3726f970c462", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, CollectionChildItemType = typeof(ChangedTask), CollectionIndexerMethodClientName = "GetById", Internal = true)]
public class ChangedTaskCollection : ChangedEntityCollection<ChangedTask>
{
}
