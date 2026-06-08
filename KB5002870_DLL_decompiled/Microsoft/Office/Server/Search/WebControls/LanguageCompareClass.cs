using System;
using System.Collections;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

internal sealed class LanguageCompareClass : IComparer
{
	private bool m_bChs;

	public LanguageCompareClass(bool bChs)
	{
		m_bChs = bChs;
	}

	int IComparer.Compare(object x, object y)
	{
		XmlNode xmlNode = (XmlNode)x;
		XmlNode xmlNode2 = (XmlNode)y;
		XmlElement xmlElement = xmlNode["detectedlanguage"];
		XmlElement xmlElement2 = xmlNode2["detectedlanguage"];
		int num = 0;
		int num2 = 0;
		try
		{
			num = ((!string.IsNullOrEmpty(xmlElement.InnerText)) ? int.Parse(xmlElement.InnerText) : 0);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1684943928u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the detectedlanguage parameter.");
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1684943929u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the detectedlanguage parameter.");
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(1684943969u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the detectedlanguage parameter.");
		}
		try
		{
			num2 = ((!string.IsNullOrEmpty(xmlElement2.InnerText)) ? int.Parse(xmlElement2.InnerText) : 0);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1684943970u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the detectedlanguage parameter.");
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1684943971u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the detectedlanguage parameter.");
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(1684943972u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the detectedlanguage parameter.");
		}
		if (num == num2)
		{
			return RankCompare.Compare(x, y);
		}
		if (m_bChs)
		{
			if (2052 == num)
			{
				return -1;
			}
			if (1028 == num)
			{
				if (2052 == num2)
				{
					return 1;
				}
				return -1;
			}
		}
		else
		{
			if (1028 == num)
			{
				return -1;
			}
			if (2052 == num)
			{
				if (1028 == num2)
				{
					return 1;
				}
				return -1;
			}
		}
		return 1;
	}
}
