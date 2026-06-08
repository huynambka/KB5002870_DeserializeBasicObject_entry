using System;
using System.Collections;
using System.Globalization;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Navigation;

internal class SPCachedNavigation
{
	private enum SPCachedNavigationItems
	{
		Id,
		ParentId,
		Title,
		Url,
		NumChildren,
		NavNodeType,
		TitleResource,
		IsDocLib,
		ListTemplateType
	}

	private object[,] m_NavNodes;

	private int m_iCount;

	private Hashtable m_NodesDict;

	private Hashtable m_FirstChildDict;

	private SPWeb m_Web;

	private bool m_bWebInContextDomain = true;

	public SPWeb Web => m_Web;

	private bool WebInContextDomain
	{
		get
		{
			return m_bWebInContextDomain;
		}
		set
		{
			m_bWebInContextDomain = value;
		}
	}

	internal SPCachedNavigation(SPWeb web)
	{
		m_Web = web;
		if (SPContext.Current != null && m_Web.Site.WebApplication.Id != SPContext.Current.Web.Site.WebApplication.Id)
		{
			WebInContextDomain = false;
		}
		InitCachedNavigationData();
	}

	private SPSiteMapNode CreateNode(SiteMapProvider provider, int index)
	{
		string text = (string)m_NavNodes[3, index];
		if (!WebInContextDomain && text.StartsWith("/"))
		{
			text = Web.Site.ServerUrl + (string)m_NavNodes[3, index];
		}
		string text2 = null;
		if (Web.UICulture.LCID == CultureInfo.CurrentUICulture.LCID)
		{
			text2 = (string)m_NavNodes[2, index];
		}
		else
		{
			string text3 = (string)m_NavNodes[6, index];
			if (text3.StartsWith("$Resources"))
			{
				text2 = SPUtility.GetLocalizedString(text3, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
			else
			{
				SPUserResource sPUserResource = (((int)m_NavNodes[1, index] != 1002 || !Web.Navigation.UseShared) ? Web.UserResources[text3] : Web.NavParentUserResources[text3]);
				if (sPUserResource != null)
				{
					text2 = sPUserResource.Value;
				}
			}
			if (text2 == null)
			{
				text2 = (string)m_NavNodes[2, index];
			}
		}
		if (Web.UIVersion <= 3)
		{
			text2 = SPHttpUtility.HtmlEncode(text2);
		}
		SPSiteMapNode sPSiteMapNode;
		try
		{
			SPListTemplateType listTemplateType = SPListTemplateType.NoListTemplate;
			if (!SPKillSwitch.IsActivated(SPNavigationNode.ListTemplateTypeNavColumnKillSwitchId, "1/19/2017", "OCW - revert listTemplateType change in nav") && m_NavNodes.GetLength(0) > 8)
			{
				listTemplateType = (SPListTemplateType)m_NavNodes[8, index];
			}
			sPSiteMapNode = new SPSiteMapNode(provider, Convert.ToString(m_NavNodes[0, index], CultureInfo.InvariantCulture), text, text2, (int)m_NavNodes[4, index], (int)m_NavNodes[0, index], (int)m_NavNodes[1, index], (int)m_NavNodes[7, index] != 0, listTemplateType);
		}
		catch (HttpException)
		{
			sPSiteMapNode = null;
		}
		if (sPSiteMapNode != null)
		{
			sPSiteMapNode.ReadOnly = true;
		}
		return sPSiteMapNode;
	}

	public SPSiteMapNode GetNode(SiteMapProvider provider, int id)
	{
		if (m_NodesDict.Contains(id))
		{
			int index = (int)m_NodesDict[id];
			return CreateNode(provider, index);
		}
		if (m_NodesDict.Count > 0 && id == 1002)
		{
			return new SPSiteMapNode(provider, "1002", string.Empty, string.Empty, 0, 1002, 0, isDocLib: false, SPListTemplateType.NoListTemplate);
		}
		return null;
	}

	public SPSiteMapNode GetChildNode(SiteMapProvider provider, int id, int iRankChild)
	{
		if (m_FirstChildDict.Contains(id))
		{
			int index = (int)m_FirstChildDict[id] + iRankChild;
			return CreateNode(provider, index);
		}
		return null;
	}

	public SPSiteMapNode GetCurrentNodeByUrl(SiteMapProvider provider, string url)
	{
		if (!m_NodesDict.Contains(1002))
		{
			return null;
		}
		if (!m_FirstChildDict.Contains(1002))
		{
			return null;
		}
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return null;
		}
		bool flag = current.List != null;
		bool flag2 = current.ItemId != 0;
		SiteMapNode siteMapNode = null;
		SiteMapProvider siteMapProvider = null;
		bool flag3 = 0 <= url.IndexOf("/_layouts/");
		bool flag4 = !flag3 && 0 <= url.IndexOf("/_admin/");
		if (flag3 || flag4)
		{
			siteMapNode = current.SiteMapNode;
			if (siteMapNode == null)
			{
				if (flag3)
				{
					siteMapProvider = SiteMap.Providers["SPXmlContentMapProvider"];
				}
				else if (flag4)
				{
					siteMapProvider = SiteMap.Providers["SPXmlAdminContentMapProvider"];
				}
				if (siteMapProvider != null)
				{
					siteMapNode = siteMapProvider.CurrentNode;
				}
			}
			else
			{
				siteMapProvider = siteMapNode.Provider;
			}
		}
		string text = null;
		int num = (int)m_NodesDict[1002];
		int num2 = (int)m_FirstChildDict[1002];
		int num3 = num2 + (int)m_NavNodes[4, num];
		url = Web.GetServerRelativeUrlFromUrl(url, includeQueryString: false, canonicalizeUrl: true);
		int length = url.Length;
		int length2 = Web.ServerRelativeUrl.Length;
		int num4 = -1;
		int num5 = -1;
		int num6 = -1;
		int num7 = int.MaxValue;
		int num8 = 0;
		for (int i = num2; i < num3; i++)
		{
			int num9 = (int)m_NavNodes[5, i];
			if ((!flag && (num9 == 2 || num9 == 3)) || (!flag2 && num9 == 3))
			{
				continue;
			}
			string text2 = (string)m_NavNodes[3, i];
			if (string.Compare(text2, url, StringComparison.OrdinalIgnoreCase) == 0)
			{
				num8 = length;
				num4 = i;
				break;
			}
			int num10 = ((string.Compare(text2, 0, url, 0, text2.Length, StringComparison.OrdinalIgnoreCase) != 0) ? (text2.LastIndexOf('/') + 1) : text2.Length);
			if (num10 <= 0 || num10 < length2)
			{
				continue;
			}
			if ((!flag3 || 0 > text2.IndexOf("/_layouts/", StringComparison.OrdinalIgnoreCase)) && (!flag4 || 0 > text2.IndexOf("/_admin/", StringComparison.OrdinalIgnoreCase)) && string.Compare(text2, 0, url, 0, num10, StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (num10 > num8 && (num8 == 0 || num10 - num8 > 1 || text2[num10 - 1] != '/'))
				{
					num8 = num10;
					num4 = i;
				}
			}
			else if (flag && num9 == 2 && num5 < 0)
			{
				if (text == null)
				{
					text = current.List.DefaultViewUrl;
				}
				if (string.Compare(text2, text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					num5 = i;
				}
			}
			if (siteMapNode == null || num7 == 0)
			{
				continue;
			}
			int num11 = 0;
			SiteMapNode siteMapNode2 = siteMapNode;
			while (siteMapNode2 != null && siteMapNode2.Provider == siteMapProvider && num11 < num7)
			{
				if (text2 == siteMapNode2.Url)
				{
					num6 = i;
					num7 = num11;
					break;
				}
				siteMapNode2 = siteMapNode2.ParentNode;
				num11++;
			}
		}
		int num12 = -1;
		if (num4 >= 0 && num8 == length)
		{
			num12 = num4;
		}
		else if (num6 >= 0)
		{
			num12 = num6;
		}
		else if (num5 >= 0)
		{
			num12 = num5;
		}
		else if (num4 >= 0)
		{
			num12 = num4;
		}
		if (num12 >= 0)
		{
			return CreateNode(provider, num12);
		}
		return null;
	}

	internal void InitCachedNavigationData()
	{
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		m_Web.Request.GetCachedNavigationData(m_Web.Url, (uint)Thread.CurrentThread.CurrentUICulture.LCID, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter);
		m_NavNodes = sP2DSafeArrayWriter.DataArray;
		m_iCount = sP2DSafeArrayWriter.RowCount;
		m_NodesDict = new Hashtable();
		m_FirstChildDict = new Hashtable();
		int num = 0;
		for (int i = 0; i < m_iCount; i++)
		{
			if (num != (int)m_NavNodes[1, i])
			{
				m_FirstChildDict[m_NavNodes[1, i]] = i;
				num = (int)m_NavNodes[1, i];
			}
			m_NodesDict[m_NavNodes[0, i]] = i;
		}
	}
}
