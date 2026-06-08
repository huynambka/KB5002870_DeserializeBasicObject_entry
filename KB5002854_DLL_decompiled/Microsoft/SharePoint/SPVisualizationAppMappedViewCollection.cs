using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "97C60F7B-3061-47C1-A65D-444D8EAD845D", IsBeta = true, Name = "VisualizationAppMappedViewCollection", CollectionChildItemType = typeof(SPView))]
internal sealed class SPVisualizationAppMappedViewCollection : List<SPView>
{
}
