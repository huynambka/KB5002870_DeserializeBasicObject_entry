using System.Collections.Generic;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ClientSideComponent;

public interface IClientWebPartRenderer
{
	string Render(ClientWebPart clientWebPart, Dictionary<string, string> properties);
}
