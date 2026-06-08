using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

internal sealed class RankCompare
{
	public static int Compare(object x, object y)
	{
		XmlNode xmlNode = x as XmlNode;
		XmlNode xmlNode2 = y as XmlNode;
		if (xmlNode == null || xmlNode2 == null)
		{
			return 0;
		}
		XmlElement xmlElement = xmlNode["rank"];
		XmlElement xmlElement2 = xmlNode2["rank"];
		int result = 0;
		int result2 = 0;
		if (xmlElement == null || !int.TryParse(xmlElement.InnerText, out result))
		{
			ULS.SendTraceTag(1731228780u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the rank parameter.");
		}
		if (xmlElement2 == null || !int.TryParse(xmlElement2.InnerText, out result2))
		{
			ULS.SendTraceTag(1731228781u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the rank parameter.");
		}
		if (result == result2)
		{
			return 0;
		}
		if (result <= result2)
		{
			return 1;
		}
		return -1;
	}
}
