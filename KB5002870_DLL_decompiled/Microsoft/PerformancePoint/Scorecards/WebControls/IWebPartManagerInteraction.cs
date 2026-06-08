using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[CLSCompliant(false)]
public interface IWebPartManagerInteraction
{
	SPWebPartConnectionCollection WebPartConnections { get; }

	WebPartCollection WebParts { get; }

	WebPartZoneCollection Zones { get; }
}
