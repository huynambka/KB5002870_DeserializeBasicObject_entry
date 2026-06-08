using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "debc5c66-715b-4e20-833d-16c07b7d1e73", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, CollectionChildItemType = typeof(ChangedAssignment), CollectionIndexerMethodClientName = "GetById", Internal = true)]
public class ChangedAssignmentCollection : ChangedEntityCollection<ChangedAssignment>
{
}
