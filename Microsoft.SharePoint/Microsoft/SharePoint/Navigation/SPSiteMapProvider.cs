using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D39 RID: 7481
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPSiteMapProvider : SiteMapProvider
	{
		// Token: 0x06012859 RID: 75865 RVA: 0x0071A105 File Offset: 0x00718305
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Initialize(string name, NameValueCollection attributes)
		{
			base.Initialize(name, attributes);
		}

		// Token: 0x0601285A RID: 75866 RVA: 0x0071A110 File Offset: 0x00718310
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNode(string rawUrl)
		{
			SiteMapNode siteMapNode = null;
			if (rawUrl == null)
			{
				throw new ArgumentNullException();
			}
			SPWeb currentContextWeb = SPSiteMapProvider.GetCurrentContextWeb();
			if (currentContextWeb != null)
			{
				if (currentContextWeb.Url == rawUrl)
				{
					siteMapNode = SPContentMapProvider.CreateWebNode(this, currentContextWeb, SPSiteMapNodeType.WebAncestor);
				}
				else
				{
					siteMapNode = currentContextWeb.GetWebAncestorByUrl(this, rawUrl);
				}
			}
			return siteMapNode;
		}

		// Token: 0x0601285B RID: 75867 RVA: 0x0071A154 File Offset: 0x00718354
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNode(HttpContext context)
		{
			SiteMapNode siteMapNode = null;
			if (context == null)
			{
				throw new ArgumentNullException();
			}
			SPWeb contextWeb = SPControl.GetContextWeb(context);
			if (contextWeb != null)
			{
				siteMapNode = contextWeb.GetFirstUniqueNavWebNode(this);
			}
			return siteMapNode;
		}

		// Token: 0x0601285C RID: 75868 RVA: 0x0071A180 File Offset: 0x00718380
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNodeFromKey(string key)
		{
			SiteMapNode siteMapNode = null;
			if (key == null)
			{
				throw new ArgumentNullException();
			}
			SPWeb currentContextWeb = SPSiteMapProvider.GetCurrentContextWeb();
			if (currentContextWeb != null)
			{
				if (key == currentContextWeb.ID.ToString())
				{
					siteMapNode = SPContentMapProvider.CreateWebNode(this, currentContextWeb, SPSiteMapNodeType.WebAncestor);
				}
				else
				{
					siteMapNode = currentContextWeb.GetWebAncestorById(this, key);
				}
			}
			return siteMapNode;
		}

		// Token: 0x0601285D RID: 75869 RVA: 0x0071A1D4 File Offset: 0x007183D4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode GetParentNode(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			SPWeb currentContextWeb = SPSiteMapProvider.GetCurrentContextWeb();
			if (currentContextWeb == null)
			{
				return null;
			}
			bool flag = true;
			SiteMapNode siteMapNode = currentContextWeb.GetWebAncestorParent(this, node, ref flag);
			if (siteMapNode == null && !flag)
			{
				SPWeb spweb = SPSiteMapProvider.OpenWebById(currentContextWeb, node.Key);
				if (spweb != null)
				{
					if (spweb.ParentWeb != null)
					{
						siteMapNode = SPContentMapProvider.CreateWebNode(this, spweb.ParentWeb, SPSiteMapNodeType.WebAncestor);
					}
					spweb.Close();
				}
			}
			return siteMapNode;
		}

		// Token: 0x0601285E RID: 75870 RVA: 0x0071A23C File Offset: 0x0071843C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
			SPWeb currentContextWeb = SPSiteMapProvider.GetCurrentContextWeb();
			if (currentContextWeb != null)
			{
				SPWeb spweb = null;
				SPWebCollection spwebCollection = null;
				if (node.Key == currentContextWeb.ID.ToString())
				{
					spwebCollection = currentContextWeb.GetSubwebsForCurrentUser();
				}
				else
				{
					spweb = SPSiteMapProvider.OpenWebById(currentContextWeb, node.Key);
					if (spweb != null)
					{
						spwebCollection = spweb.GetSubwebsForCurrentUser();
					}
				}
				foreach (object obj in spwebCollection)
				{
					SPWeb spweb2 = (SPWeb)obj;
					SiteMapNode siteMapNode = SPContentMapProvider.CreateWebNode(this, spweb2, SPSiteMapNodeType.WebAncestor);
					siteMapNodeCollection.Add(siteMapNode);
				}
				if (spweb != null)
				{
					spweb.Close();
				}
			}
			return siteMapNodeCollection;
		}

		// Token: 0x0601285F RID: 75871 RVA: 0x0071A310 File Offset: 0x00718510
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override SiteMapNode GetRootNodeCore()
		{
			SiteMapNode siteMapNode = null;
			SPWeb currentContextWeb = SPSiteMapProvider.GetCurrentContextWeb();
			if (currentContextWeb != null)
			{
				if (currentContextWeb.IsRootWeb)
				{
					siteMapNode = SPContentMapProvider.CreateWebNode(this, currentContextWeb, SPSiteMapNodeType.WebAncestor);
				}
				else
				{
					siteMapNode = SPContentMapProvider.CreateWebNode(this, currentContextWeb.Site.RootWeb, SPSiteMapNodeType.WebAncestor);
				}
			}
			return siteMapNode;
		}

		// Token: 0x06012860 RID: 75872 RVA: 0x0071A34F File Offset: 0x0071854F
		private static SPWeb GetCurrentContextWeb()
		{
			return SPControl.GetContextWeb(HttpContext.Current);
		}

		// Token: 0x06012861 RID: 75873 RVA: 0x0071A35B File Offset: 0x0071855B
		private static SPWeb OpenWebById(SPWeb webContext, string strId)
		{
			return webContext.Site.OpenWeb(new Guid(strId));
		}
	}
}
