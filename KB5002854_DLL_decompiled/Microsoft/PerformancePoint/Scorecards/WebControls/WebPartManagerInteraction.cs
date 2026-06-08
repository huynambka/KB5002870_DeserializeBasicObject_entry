using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[CLSCompliant(false)]
public class WebPartManagerInteraction : IWebPartManagerInteraction
{
	private readonly SPWebPartManager _webPartManager;

	public SPWebPartConnectionCollection WebPartConnections => _webPartManager.SPWebPartConnections;

	public WebPartCollection WebParts => ((WebPartManager)(object)_webPartManager).WebParts;

	public WebPartZoneCollection Zones => ((WebPartManager)(object)_webPartManager).Zones;

	public WebPartManagerInteraction(SPWebPartManager webPartManager)
	{
		_webPartManager = webPartManager;
	}
}
