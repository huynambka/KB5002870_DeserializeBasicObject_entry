using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D38 RID: 7480
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPNavigationProvider : SiteMapProvider, IEditableSiteMapProvider
	{
		// Token: 0x06012839 RID: 75833 RVA: 0x00719532 File Offset: 0x00717732
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Initialize(string name, NameValueCollection attributes)
		{
			base.Initialize(name, attributes);
		}

		// Token: 0x0601283A RID: 75834 RVA: 0x0071953C File Offset: 0x0071773C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNode(string rawUrl)
		{
			if (rawUrl == null)
			{
				throw new ArgumentNullException();
			}
			SiteMapNode siteMapNode;
			if (this.Web == null)
			{
				siteMapNode = new SPSiteMapNode(this, "0", string.Empty, string.Empty, 0, 0, 0, false, SPListTemplateType.NoListTemplate);
				siteMapNode.ReadOnly = true;
			}
			else if (rawUrl.StartsWith("sid:"))
			{
				int num = Convert.ToInt32(rawUrl.Substring(4), CultureInfo.InvariantCulture);
				siteMapNode = this.GetSiteMapNode(num);
				if (siteMapNode == null && (num == 1002 || num == 1025))
				{
					siteMapNode = new SPSiteMapNode(this, Convert.ToString(num, CultureInfo.InvariantCulture), string.Empty, string.Empty, 0, num, 0, false, SPListTemplateType.NoListTemplate);
					siteMapNode.ReadOnly = true;
				}
				if (siteMapNode == null)
				{
					siteMapNode = this.GetSiteMapNodeFromSPNode(this.Web.Navigation.GetNodeById(num));
				}
			}
			else
			{
				siteMapNode = this.GetSiteMapNodeFromSPNode(this.Web.Navigation.GetNodeByUrl(rawUrl));
			}
			return siteMapNode;
		}

		// Token: 0x0601283B RID: 75835 RVA: 0x0071961B File Offset: 0x0071781B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNode(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException();
			}
			return base.RootNode;
		}

		// Token: 0x0601283C RID: 75836 RVA: 0x0071962C File Offset: 0x0071782C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNodeFromKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException();
			}
			return this.GetSiteMapNode(key);
		}

		// Token: 0x0601283D RID: 75837 RVA: 0x00719650 File Offset: 0x00717850
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode GetParentNode(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			SPSiteMapNode spsiteMapNode = (SPSiteMapNode)node;
			if (spsiteMapNode == null)
			{
				throw new ArgumentNullException();
			}
			return this.GetSiteMapNode(spsiteMapNode.ParentId);
		}

		// Token: 0x0601283E RID: 75838 RVA: 0x00719688 File Offset: 0x00717888
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
			SPSiteMapNode spsiteMapNode = (SPSiteMapNode)node;
			if (spsiteMapNode == null)
			{
				throw new ArgumentNullException();
			}
			for (int i = 0; i < spsiteMapNode.NumberOfChildren; i++)
			{
				SiteMapNode siteMapNode;
				try
				{
					siteMapNode = this.GetSiteMapNode(spsiteMapNode.Id, i);
				}
				catch (SPException)
				{
					break;
				}
				if (siteMapNode != null && (!SPNavigationProvider.IsNewsNode(siteMapNode.Url) || SPNavigationProvider.ShouldNewsNodeBeAdded()))
				{
					siteMapNodeCollection.Add(siteMapNode);
				}
			}
			if (spsiteMapNode.Id == 1025 && SPContext.Current != null && SPContext.Current.Web != null && SPUtility.ContextCompatibilityLevel >= 15 && this.CheckWebTemplate())
			{
				SPUser currentUser = SPContext.Current.Web.CurrentUser;
				bool flag = currentUser != null && currentUser.IsSiteAuditor && SPContext.Current.Site != null && SPContext.Current.Site.RootWeb != null;
				SPWeb spweb = (flag ? SPContext.Current.Site.RootWeb : SPContext.Current.Web);
				string text = string.Format("{0}/{1}/{2}?{3}=1", new object[]
				{
					spweb.Url,
					SPUtility.GetLayoutsFolder(spweb),
					flag ? "AdminRecycleBin.aspx" : "RecycleBin.aspx",
					"ql"
				});
				string text2 = HttpContext.GetGlobalResourceObject("wss", "StsDefault_RecycleBin", CultureInfo.CurrentUICulture) as string;
				SPSiteMapNode spsiteMapNode2 = new SPSiteMapNode(this, (-1).ToString(), text, text2, 0, -1, spsiteMapNode.Id, false, SPListTemplateType.NoListTemplate);
				siteMapNodeCollection.Add(spsiteMapNode2);
			}
			return siteMapNodeCollection;
		}

		// Token: 0x0601283F RID: 75839 RVA: 0x0071983C File Offset: 0x00717A3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override SiteMapNode GetRootNodeCore()
		{
			return this.GetSiteMapNode(1025);
		}

		// Token: 0x170059F1 RID: 23025
		// (get) Token: 0x06012840 RID: 75840 RVA: 0x00719858 File Offset: 0x00717A58
		public override SiteMapNode CurrentNode
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.Web == null)
				{
					return null;
				}
				return SPContext.Current.GetCurrentNode(this, this.Web);
			}
		}

		// Token: 0x06012841 RID: 75841 RVA: 0x00719878 File Offset: 0x00717A78
		private bool CheckWebTemplate()
		{
			if (!SPKillSwitch.IsActivated(SPNavigationProvider.AddRecycleBinToGroupSite, "9/6/2016", "STS_AddRecycleBinToGroupSite"))
			{
				return SPContext.Current.Web.WebTemplateId == 1 || SPContext.Current.Web.WebTemplateId == 64;
			}
			return SPContext.Current.Web.WebTemplate == "STS";
		}

		// Token: 0x06012842 RID: 75842 RVA: 0x007198DC File Offset: 0x00717ADC
		private SPSiteMapNode GetSiteMapNodeFromSPNode(SPNavigationNode spNode)
		{
			if (spNode == null)
			{
				return null;
			}
			SPSiteMapNode spsiteMapNode = null;
			string text = spNode.Title;
			if (spNode.Navigation.Web.UIVersion <= 3)
			{
				text = SPHttpUtility.HtmlEncode(text);
			}
			try
			{
				spsiteMapNode = new SPSiteMapNode(this, Convert.ToString(spNode.Id, CultureInfo.InvariantCulture), spNode.Url, SPHttpUtility.HtmlEncode(spNode.Title), spNode.NumberOfChildren, spNode.Id, spNode.ParentId, spNode.IsDocLib, spNode.ListTemplateType);
			}
			catch (HttpException)
			{
			}
			if (spsiteMapNode != null)
			{
				spsiteMapNode.ReadOnly = true;
			}
			return spsiteMapNode;
		}

		// Token: 0x06012843 RID: 75843 RVA: 0x00719978 File Offset: 0x00717B78
		private SPSiteMapNode GetSiteMapNode(int iNodeId)
		{
			SPSiteMapNode spsiteMapNode = null;
			if (this.Web == null)
			{
				return spsiteMapNode;
			}
			spsiteMapNode = this.Web.CachedNavigation.GetNode(this, iNodeId);
			if (spsiteMapNode == null)
			{
				spsiteMapNode = this.GetSiteMapNodeFromSPNode(this.Web.Navigation.GetNodeById(iNodeId));
			}
			return spsiteMapNode;
		}

		// Token: 0x06012844 RID: 75844 RVA: 0x007199C0 File Offset: 0x00717BC0
		private SPSiteMapNode GetSiteMapNode(string strNodeId)
		{
			return this.GetSiteMapNode(Convert.ToInt32(strNodeId, CultureInfo.InvariantCulture));
		}

		// Token: 0x06012845 RID: 75845 RVA: 0x007199D4 File Offset: 0x00717BD4
		private SPSiteMapNode GetSiteMapNode(int iParentId, int index)
		{
			SPSiteMapNode spsiteMapNode = null;
			if (this.Web == null)
			{
				return spsiteMapNode;
			}
			spsiteMapNode = this.Web.CachedNavigation.GetChildNode(this, iParentId, index);
			if (spsiteMapNode == null)
			{
				spsiteMapNode = this.GetSiteMapNodeFromSPNode(this.Web.Navigation.GetNodeById(iParentId).Children[index]);
			}
			return spsiteMapNode;
		}

		// Token: 0x170059F2 RID: 23026
		// (get) Token: 0x06012846 RID: 75846 RVA: 0x00719A28 File Offset: 0x00717C28
		protected virtual SPWeb Web
		{
			get
			{
				return SPControl.GetContextWeb(HttpContext.Current);
			}
		}

		// Token: 0x170059F3 RID: 23027
		// (get) Token: 0x06012847 RID: 75847 RVA: 0x00719A34 File Offset: 0x00717C34
		bool IEditableSiteMapProvider.IsEditable
		{
			get
			{
				return this.IsEditable;
			}
		}

		// Token: 0x170059F4 RID: 23028
		// (get) Token: 0x06012848 RID: 75848 RVA: 0x00719A3C File Offset: 0x00717C3C
		protected virtual bool IsEditable
		{
			get
			{
				if (this.Web.Site.CompatibilityLevel >= 15 && SPNavigationProvider.IsWebSupportedForInlineEdit(this.Web))
				{
					if (this.Web.Navigation.UseShared)
					{
						string text = HttpContext.Current.Items["IEditableSiteMapProvider_StartingNodeUrl"] as string;
						if (!string.IsNullOrEmpty(text) && text.StartsWith("sid:", StringComparison.OrdinalIgnoreCase))
						{
							int num = Convert.ToInt32(text.Substring(4), CultureInfo.InvariantCulture);
							if (num == 1002)
							{
								return false;
							}
						}
					}
					return this.Web.DoesUserHavePermissions(SPBasePermissions.ManageLists);
				}
				return false;
			}
		}

		// Token: 0x170059F5 RID: 23029
		// (get) Token: 0x06012849 RID: 75849 RVA: 0x00719ADB File Offset: 0x00717CDB
		string IEditableSiteMapProvider.EditLinksAlternateAction
		{
			get
			{
				return this.EditLinksAlternateAction;
			}
		}

		// Token: 0x170059F6 RID: 23030
		// (get) Token: 0x0601284A RID: 75850 RVA: 0x00719AE3 File Offset: 0x00717CE3
		protected virtual string EditLinksAlternateAction
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170059F7 RID: 23031
		// (get) Token: 0x0601284B RID: 75851 RVA: 0x00719AE6 File Offset: 0x00717CE6
		int IEditableSiteMapProvider.MaximumSupportedNodeDepth
		{
			get
			{
				return this.MaximumSupportedNodeDepth;
			}
		}

		// Token: 0x170059F8 RID: 23032
		// (get) Token: 0x0601284C RID: 75852 RVA: 0x00719AEE File Offset: 0x00717CEE
		protected virtual int MaximumSupportedNodeDepth
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0601284D RID: 75853 RVA: 0x00719AF1 File Offset: 0x00717CF1
		public static bool IsWebSupportedForInlineEdit(SPWeb web)
		{
			return web != null && ((IList<string>)SPNavigationProvider.SupportedWebTemplatesForEdit).Contains(web.WebTemplateConfiguration);
		}

		// Token: 0x0601284E RID: 75854 RVA: 0x00719B0D File Offset: 0x00717D0D
		EditableAspMenuState IEditableSiteMapProvider.GetMenuState(string startingNodeKey, int maximumDepth, StringCollection customProperties)
		{
			return this.GetMenuState(startingNodeKey, maximumDepth);
		}

		// Token: 0x0601284F RID: 75855 RVA: 0x00719B18 File Offset: 0x00717D18
		protected virtual EditableAspMenuState GetMenuState(string startingNodeKey, int maximumDepth)
		{
			SPSiteMapNode siteMapNode = this.GetSiteMapNode(startingNodeKey);
			if (siteMapNode == null)
			{
				return null;
			}
			EditableAspMenuState editableAspMenuState = new EditableAspMenuState();
			editableAspMenuState.Version = XmlConvert.ToString(DateTime.UtcNow, XmlDateTimeSerializationMode.Utc);
			editableAspMenuState.StartingNodeKey = Convert.ToString(siteMapNode.Id, CultureInfo.InvariantCulture);
			editableAspMenuState.StartingNodeTitle = siteMapNode.Title;
			editableAspMenuState.SPSitePrefix = this.Web.Site.ServerRelativeUrl;
			editableAspMenuState.SPWebPrefix = this.Web.ServerRelativeUrl;
			editableAspMenuState.SimpleUrl = siteMapNode.Url;
			this.BuildEditableMenuNodeList(editableAspMenuState.Nodes, siteMapNode, maximumDepth, 0);
			return editableAspMenuState;
		}

		// Token: 0x06012850 RID: 75856 RVA: 0x00719BB0 File Offset: 0x00717DB0
		private void BuildEditableMenuNodeList(List<EditableAspMenuNode> list, SPSiteMapNode parentNode, int maxDepth = 2147483647, int depth = 0)
		{
			if (depth >= maxDepth)
			{
				return;
			}
			foreach (object obj in parentNode.ChildNodes)
			{
				SiteMapNode siteMapNode = (SiteMapNode)obj;
				SPSiteMapNode spsiteMapNode = siteMapNode as SPSiteMapNode;
				if (spsiteMapNode != null)
				{
					EditableAspMenuNode editableAspMenuNode = new EditableAspMenuNode();
					editableAspMenuNode.Key = Convert.ToString(spsiteMapNode.Id, CultureInfo.InvariantCulture);
					editableAspMenuNode.Title = spsiteMapNode.Title;
					editableAspMenuNode.SimpleUrl = spsiteMapNode.Url;
					editableAspMenuNode.NodeType = EditableAspMenuNodeType.SimpleLink;
					int id = spsiteMapNode.Id;
					if (id != -1)
					{
						if (id == 1033)
						{
							editableAspMenuNode.DisallowAddChildren = true;
						}
					}
					else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RecycleBinRedZoneFixes) && SPUtility.ContextCompatibilityLevel >= 15)
					{
						editableAspMenuNode.DisallowAddChildren = true;
						editableAspMenuNode.DisallowChangeParent = true;
						editableAspMenuNode.DisallowDelete = true;
						editableAspMenuNode.DisallowEdit = true;
					}
					this.BuildEditableMenuNodeList(editableAspMenuNode.Nodes, spsiteMapNode, maxDepth, depth + 1);
					list.Add(editableAspMenuNode);
				}
			}
		}

		// Token: 0x06012851 RID: 75857 RVA: 0x00719CC8 File Offset: 0x00717EC8
		void IEditableSiteMapProvider.SaveUpdatedMenuState(EditableAspMenuState newState)
		{
			this.SaveUpdatedMenuState(newState);
		}

		// Token: 0x06012852 RID: 75858 RVA: 0x00719CD4 File Offset: 0x00717ED4
		protected virtual void SaveUpdatedMenuState(EditableAspMenuState newState)
		{
			ULS.SendTraceTag(3539596U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Saving updated structured navigation menu.", new object[0]);
			if (newState == null)
			{
				throw new ArgumentNullException("newState");
			}
			int num = Convert.ToInt32(newState.StartingNodeKey, CultureInfo.InvariantCulture);
			if (num < 0)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidStartingNodeId", new object[0]));
			}
			bool flag = this.ProcessUpdatedNavigationNodes(newState.Nodes, num, true) | this.ProcessUpdatedNavigationNodes(newState.Nodes, num, false);
			if (flag)
			{
				this.Web.CachedNavigation.InitCachedNavigationData();
			}
		}

		// Token: 0x06012853 RID: 75859 RVA: 0x00719D68 File Offset: 0x00717F68
		public static void ValidateUrl(string url)
		{
			Uri uri = null;
			if (string.IsNullOrEmpty(url))
			{
				return;
			}
			if (!Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out uri) || !SPUrlUtility.IsProtocolAllowed(url))
			{
				throw new UriFormatException(SPResource.GetString("AlternateUrlInvalidFormat", new object[0]));
			}
		}

		// Token: 0x06012854 RID: 75860 RVA: 0x00719DAC File Offset: 0x00717FAC
		private bool ProcessUpdatedNavigationNodes(List<EditableAspMenuNode> nodes, int parentNodeId, bool bFirstPass)
		{
			if (parentNodeId < 0)
			{
				return false;
			}
			bool flag = false;
			SPNavigationNode spnavigationNode = null;
			SPNavigationNode nodeById = this.Web.Navigation.GetNodeById(parentNodeId);
			if (nodeById == null)
			{
				return false;
			}
			SPNavigationNodeCollection children = nodeById.Children;
			foreach (EditableAspMenuNode editableAspMenuNode in nodes)
			{
				int num = Convert.ToInt32(editableAspMenuNode.Key, CultureInfo.InvariantCulture);
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RecycleBinRedZoneFixes) || num != -1)
				{
					SPNavigationNode spnavigationNode2 = this.Web.Navigation.GetNodeById(num);
					string text = SPHttpUtility.HtmlDecode(editableAspMenuNode.Title);
					string text2 = editableAspMenuNode.SimpleUrl;
					if (string.IsNullOrEmpty(text2.Trim()))
					{
						text2 = null;
					}
					else if (!editableAspMenuNode.IsDeleted)
					{
						SPNavigationProvider.ValidateUrl(text2);
					}
					if (spnavigationNode2 != null)
					{
						if (bFirstPass)
						{
							if (!editableAspMenuNode.IsDeleted)
							{
								bool flag2 = false;
								if (spnavigationNode2.Title != text)
								{
									spnavigationNode2.Title = text;
									flag2 = true;
								}
								if (spnavigationNode2.Url != text2 && editableAspMenuNode.NodeType == EditableAspMenuNodeType.SimpleLink)
								{
									spnavigationNode2.Url = text2;
									flag2 = true;
								}
								if (flag2)
								{
									spnavigationNode2.Update();
									flag = true;
								}
							}
							bool flag3 = false;
							if (spnavigationNode2.ParentId != parentNodeId)
							{
								flag3 = true;
							}
							else
							{
								int num2 = children.GetNodeIndex(spnavigationNode2) - 1;
								int nodeIndex = children.GetNodeIndex(spnavigationNode);
								if (num2 != nodeIndex)
								{
									flag3 = true;
								}
							}
							if (flag3)
							{
								if (spnavigationNode != null)
								{
									spnavigationNode2.Move(children, spnavigationNode);
								}
								else
								{
									spnavigationNode2.MoveToFirst(children);
								}
								flag = true;
							}
						}
						else if (editableAspMenuNode.IsDeleted)
						{
							spnavigationNode2.Delete();
							flag = true;
						}
					}
					else
					{
						if (editableAspMenuNode.IsDeleted || !bFirstPass)
						{
							continue;
						}
						spnavigationNode2 = new SPNavigationNode(text, text2, true);
						if (spnavigationNode != null)
						{
							children.Add(spnavigationNode2, spnavigationNode);
						}
						else
						{
							children.AddAsFirst(spnavigationNode2);
						}
						flag = true;
					}
					flag |= this.ProcessUpdatedNavigationNodes(editableAspMenuNode.Nodes, spnavigationNode2.Id, bFirstPass);
					spnavigationNode = spnavigationNode2;
				}
			}
			return flag;
		}

		// Token: 0x06012855 RID: 75861 RVA: 0x00719FC4 File Offset: 0x007181C4
		internal static bool IsNewsNode(string url)
		{
			return url.EndsWith("_layouts/15/News.aspx", StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06012856 RID: 75862 RVA: 0x00719FD4 File Offset: 0x007181D4
		internal static bool ShouldNewsNodeBeAdded()
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ClientSideTeamNews) && (SPContext.Current.Web.WebTemplateId == 68 || (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexTeamNewsLeftNav) && (SPContext.Current.Web.WebTemplateId == 64 || SPContext.Current.Web.WebTemplateConfiguration == "STS#3")));
		}

		// Token: 0x0400C357 RID: 50007
		private static readonly string[] SupportedWebTemplatesForEdit = new string[]
		{
			"STS#0", "STS#3", "SPSMSITEHOST#0", "SPSPERS#0", "SPSPERS#2", "SPSPERS#3", "SPSPERS#4", "SPSPERS#5", "SPSPERS#6", "SPSPERS#7",
			"SPSPERS#8", "SPSPERS#9", "SPSPERS#10", "PROJECTSITE#0", "GROUP#0", "SITEPAGEPUBLISHING#0"
		};

		// Token: 0x0400C358 RID: 50008
		private static readonly Guid AddRecycleBinToGroupSite = new Guid("c2cd8f14-5e08-4440-a98c-c183a906aa57");
	}
}
