using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPSupersetWebPart
{
	private System.Web.UI.WebControls.WebParts.WebPart m_webPart;

	private string m_zoneID;

	private int m_zoneIndex;

	internal System.Web.UI.WebControls.WebParts.WebPart WebPart => m_webPart;

	internal string ZoneID
	{
		get
		{
			if (!string.IsNullOrEmpty(m_zoneID))
			{
				return m_zoneID;
			}
			return null;
		}
	}

	internal int ZoneIndex => m_zoneIndex;

	internal SPSupersetWebPart(System.Web.UI.WebControls.WebParts.WebPart webPart, string zoneID, int zoneIndex)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		m_webPart = webPart;
		m_zoneID = zoneID;
		m_zoneIndex = zoneIndex;
	}

	internal SPSupersetWebPart(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		m_webPart = webPart;
		if (webPart is WebPart webPart2)
		{
			m_zoneID = webPart2.ZoneID_NoValidation;
			m_zoneIndex = webPart2.PartOrder_NoValidation;
		}
	}
}
