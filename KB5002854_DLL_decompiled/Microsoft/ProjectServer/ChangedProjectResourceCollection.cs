using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "68ef67ef-1528-43b2-a06d-79865276ecaf", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, CollectionChildItemType = typeof(ChangedProjectResource), CollectionIndexerMethodClientName = "GetById", Internal = true)]
public class ChangedProjectResourceCollection : ChangedEntityCollection<ChangedProjectResource>
{
}
