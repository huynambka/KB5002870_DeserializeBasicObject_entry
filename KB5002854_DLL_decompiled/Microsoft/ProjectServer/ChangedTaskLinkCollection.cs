using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "98eefbef-0a8c-45ed-91c2-3c958a2a936e", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, CollectionChildItemType = typeof(ChangedTaskLink), CollectionIndexerMethodClientName = "GetById", Internal = true)]
public class ChangedTaskLinkCollection : ChangedEntityCollection<ChangedTaskLink>
{
}
