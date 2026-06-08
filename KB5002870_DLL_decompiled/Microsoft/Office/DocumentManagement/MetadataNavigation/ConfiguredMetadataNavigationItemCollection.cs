using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

[ClientCallableType(ServerTypeId = "{37D7C927-279A-4CD0-BFB8-DEF3DFDF4415}", CollectionChildItemType = typeof(ConfiguredMetadataNavigationItem), ValueObject = true, IsBeta = true)]
public sealed class ConfiguredMetadataNavigationItemCollection : List<ConfiguredMetadataNavigationItem>
{
}
