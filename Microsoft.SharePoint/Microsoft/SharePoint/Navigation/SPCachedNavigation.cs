using System;
using System.Collections;
using System.Globalization;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D28 RID: 7464
	internal class SPCachedNavigation
	{
		// Token: 0x06012762 RID: 75618 RVA: 0x007159A0 File Offset: 0x00713BA0
		internal SPCachedNavigation(SPWeb web)
		{
			this.m_Web = web;
			if (SPContext.Current != null && this.m_Web.Site.WebApplication.Id != SPContext.Current.Web.Site.WebApplication.Id)
			{
				this.WebInContextDomain = false;
			}
			this.InitCachedNavigationData();
		}

		// Token: 0x170059A6 RID: 22950
		// (get) Token: 0x06012763 RID: 75619 RVA: 0x00715A0A File Offset: 0x00713C0A
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x170059A7 RID: 22951
		// (get) Token: 0x06012764 RID: 75620 RVA: 0x00715A12 File Offset: 0x00713C12
		// (set) Token: 0x06012765 RID: 75621 RVA: 0x00715A1A File Offset: 0x00713C1A
		private bool WebInContextDomain
		{
			get
			{
				return this.m_bWebInContextDomain;
			}
			set
			{
				this.m_bWebInContextDomain = value;
			}
		}

		// Token: 0x06012766 RID: 75622 RVA: 0x00715A24 File Offset: 0x00713C24
		private SPSiteMapNode CreateNode(SiteMapProvider provider, int index)
		{
			string text = (string)this.m_NavNodes[3, index];
			if (!this.WebInContextDomain && text.StartsWith("/"))
			{
				text = this.Web.Site.ServerUrl + (string)this.m_NavNodes[3, index];
			}
			string text2 = null;
			if (this.Web.UICulture.LCID == CultureInfo.CurrentUICulture.LCID)
			{
				text2 = (string)this.m_NavNodes[2, index];
			}
			else
			{
				string text3 = (string)this.m_NavNodes[6, index];
				if (text3.StartsWith("$Resources"))
				{
					text2 = SPUtility.GetLocalizedString(text3, "core", (uint)CultureInfo.CurrentUICulture.LCID);
				}
				else
				{
					SPUserResource spuserResource;
					if ((int)this.m_NavNodes[1, index] == 1002 && this.Web.Navigation.UseShared)
					{
						spuserResource = this.Web.NavParentUserResources[text3];
					}
					else
					{
						spuserResource = this.Web.UserResources[text3];
					}
					if (spuserResource != null)
					{
						text2 = spuserResource.Value;
					}
				}
				if (text2 == null)
				{
					text2 = (string)this.m_NavNodes[2, index];
				}
			}
			if (this.Web.UIVersion <= 3)
			{
				text2 = SPHttpUtility.HtmlEncode(text2);
			}
			SPSiteMapNode spsiteMapNode;
			try
			{
				SPListTemplateType splistTemplateType = SPListTemplateType.NoListTemplate;
				if (!SPKillSwitch.IsActivated(SPNavigationNode.ListTemplateTypeNavColumnKillSwitchId, "1/19/2017", "OCW - revert listTemplateType change in nav") && this.m_NavNodes.GetLength(0) > 8)
				{
					splistTemplateType = (SPListTemplateType)this.m_NavNodes[8, index];
				}
				spsiteMapNode = new SPSiteMapNode(provider, Convert.ToString(this.m_NavNodes[0, index], CultureInfo.InvariantCulture), text, text2, (int)this.m_NavNodes[4, index], (int)this.m_NavNodes[0, index], (int)this.m_NavNodes[1, index], (int)this.m_NavNodes[7, index] != 0, splistTemplateType);
			}
			catch (HttpException)
			{
				spsiteMapNode = null;
			}
			if (spsiteMapNode != null)
			{
				spsiteMapNode.ReadOnly = true;
			}
			return spsiteMapNode;
		}

		// Token: 0x06012767 RID: 75623 RVA: 0x00715C48 File Offset: 0x00713E48
		public SPSiteMapNode GetNode(SiteMapProvider provider, int id)
		{
			if (this.m_NodesDict.Contains(id))
			{
				int num = (int)this.m_NodesDict[id];
				return this.CreateNode(provider, num);
			}
			if (this.m_NodesDict.Count > 0 && id == 1002)
			{
				return new SPSiteMapNode(provider, "1002", string.Empty, string.Empty, 0, 1002, 0, false, SPListTemplateType.NoListTemplate);
			}
			return null;
		}

		// Token: 0x06012768 RID: 75624 RVA: 0x00715CC0 File Offset: 0x00713EC0
		public SPSiteMapNode GetChildNode(SiteMapProvider provider, int id, int iRankChild)
		{
			if (this.m_FirstChildDict.Contains(id))
			{
				int num = (int)this.m_FirstChildDict[id] + iRankChild;
				return this.CreateNode(provider, num);
			}
			return null;
		}

		// Token: 0x06012769 RID: 75625 RVA: 0x00715D04 File Offset: 0x00713F04
		public SPSiteMapNode GetCurrentNodeByUrl(SiteMapProvider provider, string url)
		{
			if (!this.m_NodesDict.Contains(1002))
			{
				return null;
			}
			if (!this.m_FirstChildDict.Contains(1002))
			{
				return null;
			}
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				return null;
			}
			bool flag = spcontext.List != null;
			bool flag2 = spcontext.ItemId != 0;
			SiteMapNode siteMapNode = null;
			SiteMapProvider siteMapProvider = null;
			bool flag3 = 0 <= url.IndexOf("/_layouts/");
			bool flag4 = !flag3 && 0 <= url.IndexOf("/_admin/");
			if (flag3 || flag4)
			{
				siteMapNode = spcontext.SiteMapNode;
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
			int num = (int)this.m_NodesDict[1002];
			int num2 = (int)this.m_FirstChildDict[1002];
			int num3 = num2 + (int)this.m_NavNodes[4, num];
			url = this.Web.GetServerRelativeUrlFromUrl(url, false, true);
			int length = url.Length;
			int length2 = this.Web.ServerRelativeUrl.Length;
			int num4 = -1;
			int num5 = -1;
			int num6 = -1;
			int num7 = int.MaxValue;
			int num8 = 0;
			for (int i = num2; i < num3; i++)
			{
				int num9 = (int)this.m_NavNodes[5, i];
				if ((flag || (num9 != 2 && num9 != 3)) && (flag2 || num9 != 3))
				{
					string text2 = (string)this.m_NavNodes[3, i];
					if (string.Compare(text2, url, StringComparison.OrdinalIgnoreCase) == 0)
					{
						num8 = length;
						num4 = i;
						break;
					}
					int num10;
					if (string.Compare(text2, 0, url, 0, text2.Length, StringComparison.OrdinalIgnoreCase) == 0)
					{
						num10 = text2.Length;
					}
					else
					{
						num10 = text2.LastIndexOf('/') + 1;
					}
					if (num10 > 0 && num10 >= length2)
					{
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
								text = spcontext.List.DefaultViewUrl;
							}
							if (string.Compare(text2, text, StringComparison.OrdinalIgnoreCase) == 0)
							{
								num5 = i;
							}
						}
						if (siteMapNode != null && num7 != 0)
						{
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
					}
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
				return this.CreateNode(provider, num12);
			}
			return null;
		}

		// Token: 0x0601276A RID: 75626 RVA: 0x00716054 File Offset: 0x00714254
		internal void InitCachedNavigationData()
		{
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			this.m_Web.Request.GetCachedNavigationData(this.m_Web.Url, (uint)Thread.CurrentThread.CurrentUICulture.LCID, sp2DSafeArrayWriter);
			this.m_NavNodes = sp2DSafeArrayWriter.DataArray;
			this.m_iCount = sp2DSafeArrayWriter.RowCount;
			this.m_NodesDict = new Hashtable();
			this.m_FirstChildDict = new Hashtable();
			int num = 0;
			for (int i = 0; i < this.m_iCount; i++)
			{
				if (num != (int)this.m_NavNodes[1, i])
				{
					this.m_FirstChildDict[this.m_NavNodes[1, i]] = i;
					num = (int)this.m_NavNodes[1, i];
				}
				this.m_NodesDict[this.m_NavNodes[0, i]] = i;
			}
		}

		// Token: 0x0400C2CB RID: 49867
		private object[,] m_NavNodes;

		// Token: 0x0400C2CC RID: 49868
		private int m_iCount;

		// Token: 0x0400C2CD RID: 49869
		private Hashtable m_NodesDict;

		// Token: 0x0400C2CE RID: 49870
		private Hashtable m_FirstChildDict;

		// Token: 0x0400C2CF RID: 49871
		private SPWeb m_Web;

		// Token: 0x0400C2D0 RID: 49872
		private bool m_bWebInContextDomain = true;

		// Token: 0x02001D29 RID: 7465
		private enum SPCachedNavigationItems
		{
			// Token: 0x0400C2D2 RID: 49874
			Id,
			// Token: 0x0400C2D3 RID: 49875
			ParentId,
			// Token: 0x0400C2D4 RID: 49876
			Title,
			// Token: 0x0400C2D5 RID: 49877
			Url,
			// Token: 0x0400C2D6 RID: 49878
			NumChildren,
			// Token: 0x0400C2D7 RID: 49879
			NavNodeType,
			// Token: 0x0400C2D8 RID: 49880
			TitleResource,
			// Token: 0x0400C2D9 RID: 49881
			IsDocLib,
			// Token: 0x0400C2DA RID: 49882
			ListTemplateType
		}
	}
}
