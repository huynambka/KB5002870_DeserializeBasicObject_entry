using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02003319 RID: 13081
	internal sealed class SPBlogFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601EB73 RID: 125811 RVA: 0x00A8D434 File Offset: 0x00A8B634
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(1422019U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureActivated: begin");
			this.Log.InfoTag(2459353U, "BlogFeatureReceiver.FeatureActivated: begin");
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			SPBlogFeatureReceiver.ProvisionBlogContentFeaturesIfNecessary(spweb);
			this.AddQuickLaunchBlogEntryPointIfNecessary(spweb);
			this.UpgrdeBlogPostsPageIfNecessary(spweb);
			this.AddNotificationsWebPartIfNecessary(spweb);
			this.SetWelcomPageUrlIfNecessary(spweb);
			ULS.SendTraceTag(1422020U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureActivated: end");
			this.Log.InfoTag(2459354U, "BlogFeatureReceiver.FeatureActivated: end");
		}

		// Token: 0x0601EB74 RID: 125812 RVA: 0x00A8D4E4 File Offset: 0x00A8B6E4
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(2159308U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureDeactivating: begin");
			this.Log.InfoTag(2459355U, "BlogFeatureReceiver.FeatureDeactivating: begin");
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			this.RemoveQuickLaunchBlogEntryPointIfNecessary(spweb);
			ULS.SendTraceTag(2159309U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureDeactivating: end");
			this.Log.InfoTag(2459356U, "BlogFeatureReceiver.FeatureDeactivating: end");
		}

		// Token: 0x0601EB75 RID: 125813 RVA: 0x00A8D578 File Offset: 0x00A8B778
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			ULS.SendTraceTag(2209753U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureUpgrading: begin " + upgradeActionName);
			this.Log.InfoTag(2459357U, "BlogFeatureReceiver.FeatureUpgrading: begin " + upgradeActionName);
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			if (string.Equals(upgradeActionName, "AddNotificationsWebPart", StringComparison.Ordinal))
			{
				this.AddNotificationsWebPartIfNecessary(spweb);
			}
			if (string.Equals(upgradeActionName, "SetWelcomePage", StringComparison.Ordinal))
			{
				this.SetWelcomPageUrlIfNecessary(spweb);
			}
			if (string.Equals(upgradeActionName, "MakeQueryStringViewsReadOnly", StringComparison.Ordinal))
			{
				this.MakeQueryStringViewsReadOnly(spweb);
			}
			ULS.SendTraceTag(2209754U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureUpgrading: end " + upgradeActionName);
			this.Log.InfoTag(2459358U, "BlogFeatureReceiver.FeatureUpgrading: end " + upgradeActionName);
		}

		// Token: 0x17009EB4 RID: 40628
		// (get) Token: 0x0601EB76 RID: 125814 RVA: 0x00A8D65C File Offset: 0x00A8B85C
		private SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x0601EB77 RID: 125815 RVA: 0x00A8D680 File Offset: 0x00A8B880
		[SuppressPoundPercentUnsafeRef(new string[] { "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
		private static SPFile GetBlogFile(SPWeb web, string folderId, string fileName)
		{
			SPFile spfile = null;
			SPFolder spfolder;
			if (string.IsNullOrEmpty(folderId))
			{
				spfolder = web.RootFolder;
			}
			else
			{
				spfolder = web.GetFolder(CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]) + "/" + CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, folderId, new object[0]));
			}
			if (spfolder != null)
			{
				spfile = spfolder.Files.GetFileByUrlNoThrow(fileName);
			}
			else
			{
				ULS.SendTraceTag(2209755U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "BlogFeatureReceiver.GetBlogFile: could not locate file: " + fileName);
			}
			return spfile;
		}

		// Token: 0x0601EB78 RID: 125816 RVA: 0x00A8D70C File Offset: 0x00A8B90C
		private void UpgrdeBlogPostsPageIfNecessary(SPWeb web)
		{
			SPFile blogFile = SPBlogFeatureReceiver.GetBlogFile(web, "blogpost_Folder", "Post.aspx");
			if (blogFile != null)
			{
				try
				{
					using (SPLimitedWebPartManager limitedWebPartManager = blogFile.GetLimitedWebPartManager(PersonalizationScope.Shared))
					{
						if (limitedWebPartManager != null)
						{
							foreach (object obj in limitedWebPartManager.WebParts)
							{
								global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
								ListFormWebPart listFormWebPart = webPart as ListFormWebPart;
								if (listFormWebPart != null)
								{
									limitedWebPartManager.DeleteWebPart(webPart);
									break;
								}
							}
						}
					}
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode != -2147024738 && ex.ErrorCode != -2130575306 && ex.ErrorCode != -2130245362)
					{
						throw;
					}
					this.Log.WarningTag(2742032U, "SPBlogFeatureReceiver.UpgrdeBlogPostsPageIfNecessary: Skipping upgradng the page at: {0} because of exception: {1}.", new object[] { blogFile.Path, ex });
				}
			}
		}

		// Token: 0x0601EB79 RID: 125817 RVA: 0x00A8D824 File Offset: 0x00A8BA24
		private void AddNotificationsWebPartIfNecessary(SPWeb web)
		{
			SPFile blogFile = SPBlogFeatureReceiver.GetBlogFile(web, null, "default.aspx");
			if (blogFile != null)
			{
				try
				{
					BlogLinksWebPart blogLinksWebPart = null;
					using (SPLimitedWebPartManager limitedWebPartManager = blogFile.GetLimitedWebPartManager(PersonalizationScope.Shared))
					{
						if (limitedWebPartManager != null)
						{
							foreach (object obj in limitedWebPartManager.WebParts)
							{
								global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
								blogLinksWebPart = webPart as BlogLinksWebPart;
								if (blogLinksWebPart != null)
								{
									break;
								}
							}
							if (blogLinksWebPart == null)
							{
								string text = CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]) + "/" + CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]);
								SPList splist = SPBlogFeatureReceiver.TryGetList(web, SPUrlUtility.CombineUrl(web.Url, text));
								BlogLinksWebPart blogLinksWebPart2 = new BlogLinksWebPart();
								if (splist != null)
								{
									blogLinksWebPart2.ListId = splist.ID;
								}
								blogLinksWebPart2.ListUrl = text;
								blogLinksWebPart2.ChromeType = PartChromeType.None;
								limitedWebPartManager.AddWebPartInternal(blogLinksWebPart2, "Right", 3, false);
							}
						}
					}
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode != -2147024738 && ex.ErrorCode != -2130575306 && ex.ErrorCode != -2130245362)
					{
						throw;
					}
					this.Log.WarningTag(2742033U, "SPBlogFeatureReceiver.AddNotificationsWebPartIfNecessary: Skipping upgrading the page at: {0} because of exception: {1}.", new object[] { blogFile.Path, ex });
				}
			}
		}

		// Token: 0x0601EB7A RID: 125818 RVA: 0x00A8D9C0 File Offset: 0x00A8BBC0
		[SuppressPoundPercentUnsafeRef(new string[] { "75e6afcb-c3c8-46ca-b73a-22d40f900486" })]
		private void SetWelcomPageUrlIfNecessary(SPWeb web)
		{
			if (web != null && 9 == web.WebTemplateId)
			{
				SPFolder rootFolder = web.RootFolder;
				if (rootFolder != null && string.IsNullOrEmpty(rootFolder.WelcomePage))
				{
					rootFolder.WelcomePage = "default.aspx";
					rootFolder.Update();
				}
			}
		}

		// Token: 0x0601EB7B RID: 125819 RVA: 0x00A8DA04 File Offset: 0x00A8BC04
		private void MakeQueryStringViewsReadOnly(SPWeb web)
		{
			ULS.SendTraceTag(4838981U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: begin for web ({0})", new object[] { web.Url });
			this.Log.InfoTag(4838982U, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: begin for web ({0})", new object[] { web.Url });
			string text = SPUrlUtility.CombineUrl(CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]), CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]));
			SPList splist = SPBlogFeatureReceiver.TryGetList(web, SPUrlUtility.CombineUrl(web.Url, text));
			if (splist == null)
			{
				ULS.SendTraceTag(4838983U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: Could not find posts list for blog at ({0})", new object[] { web.Url });
				this.Log.InfoTag(4838984U, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: Could not find posts list for blog at ({0})", new object[] { web.Url });
			}
			else
			{
				this.MakeViewReadOnly(splist, "7", web);
				this.MakeViewReadOnly(splist, "8", web);
				this.MakeViewReadOnly(splist, "9", web);
			}
			string text2 = SPUrlUtility.CombineUrl(CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]), CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogcomments_Folder", new object[0]));
			SPList splist2 = SPBlogFeatureReceiver.TryGetList(web, SPUrlUtility.CombineUrl(web.Url, text2));
			if (splist2 == null)
			{
				ULS.SendTraceTag(4838985U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: Could not find posts list for blog at ({0})", new object[] { web.Url });
				this.Log.InfoTag(4838986U, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: Could not find posts list for blog at ({0})", new object[] { web.Url });
			}
			else
			{
				this.MakeViewReadOnly(splist2, "0", web);
			}
			ULS.SendTraceTag(4838987U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: complete for web ({0})", new object[] { web.Url });
			this.Log.InfoTag(4838988U, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: complete for web ({0})", new object[] { web.Url });
		}

		// Token: 0x0601EB7C RID: 125820 RVA: 0x00A8DC2C File Offset: 0x00A8BE2C
		private void MakeViewReadOnly(SPList list, string baseViewId, SPWeb web)
		{
			ULS.SendTraceTag(4838989U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.MakeViewReadOnly: attempting to make view with baseid {0} on the {1} list read only", new object[] { baseViewId, list.Title });
			this.Log.InfoTag(4838990U, "BlogFeatureReceiver.MakeViewReadOnly: attempting to make view with baseid {0} on the {1} list read only", new object[] { baseViewId, list.Title });
			try
			{
				SPView viewByBaseViewId = list.Views.GetViewByBaseViewId(baseViewId);
				if (viewByBaseViewId == null)
				{
					ULS.SendTraceTag(4838991U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "BlogFeatureReceiver.MakeViewReadOnly: Could not find view with baseid {0} for {1} list for blog at ({2})", new object[] { baseViewId, list.Title, web.Url });
					this.Log.InfoTag(4838992U, "BlogFeatureReceiver.MakeViewReadOnly: Could not find view with baseid {0} for {1} list for blog at ({2})", new object[] { baseViewId, list.Title, web.Url });
				}
				else if (viewByBaseViewId.ReadOnlyView)
				{
					ULS.SendTraceTag(4838993U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Monitorable, "BlogFeatureReceiver.MakeViewReadOnly: View is already readonly. baseid {0} for {1} list for blog at ({2})", new object[] { baseViewId, list.Title, web.Url });
					this.Log.InfoTag(4838994U, "BlogFeatureReceiver.MakeViewReadOnly: View is already readonly. baseid {0} for {1} list for blog at ({2})", new object[] { baseViewId, list.Title, web.Url });
				}
				else
				{
					viewByBaseViewId.SetReadOnly(true);
					viewByBaseViewId.Update();
					ULS.SendTraceTag(4838995U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.MakeViewReadOnly: completed making view with baseid {0} on the {1} list read only", new object[] { baseViewId, list.Title });
					this.Log.InfoTag(4838996U, "BlogFeatureReceiver.MakeViewReadOnly: completed making view with baseid {0} on the {1} list read only", new object[] { baseViewId, list.Title });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4838997U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "BlogFeatureReceiver.MakeViewReadOnly: Error making view readonly: baseid {0} for {1} list for blog at ({2}): {3}", new object[]
				{
					baseViewId,
					list.Title,
					web.Url,
					ex.ToString()
				});
				this.Log.InfoTag(4838998U, "BlogFeatureReceiver.MakeViewReadOnly: Error making view readonly: baseid {0} for {1} list for blog at ({2}): {3}", new object[]
				{
					baseViewId,
					list.Title,
					web.Url,
					ex.ToString()
				});
			}
		}

		// Token: 0x0601EB7D RID: 125821 RVA: 0x00A8DEA4 File Offset: 0x00A8C0A4
		private void AddQuickLaunchBlogEntryPointIfNecessary(SPWeb web)
		{
			if (9 != web.WebTemplateId)
			{
				SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
				if (quickLaunch != null)
				{
					bool flag = false;
					foreach (object obj in quickLaunch)
					{
						SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
						if (spnavigationNode.Properties.Contains("BlogSummary"))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						SPFile blogFile = SPBlogFeatureReceiver.GetBlogFile(web, "blogpost_Folder", "Summary.aspx");
						if (blogFile != null)
						{
							SPNavigationNode spnavigationNode2 = new SPNavigationNode(Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(SPBlogFeatureReceiver.BlogQuickLaunchTitleResource, "core", web.Language), SPBlogFeatureReceiver.BlogQuickLaunchTitleResource, SPUrlUtility.CombineUrl(web.ServerRelativeUrl, blogFile.Path.DecodedUrl));
							quickLaunch.AddAsLast(spnavigationNode2);
							spnavigationNode2.Properties.Add("BlogSummary", true);
							spnavigationNode2.Update();
						}
					}
				}
			}
		}

		// Token: 0x0601EB7E RID: 125822 RVA: 0x00A8DFA4 File Offset: 0x00A8C1A4
		private void RemoveQuickLaunchBlogEntryPointIfNecessary(SPWeb web)
		{
			if (9 != web.WebTemplateId)
			{
				SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
				if (quickLaunch != null)
				{
					foreach (object obj in quickLaunch)
					{
						SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
						if (spnavigationNode.Properties != null && spnavigationNode.Properties.Contains("BlogSummary"))
						{
							quickLaunch.Delete(spnavigationNode);
							break;
						}
					}
				}
			}
		}

		// Token: 0x0601EB7F RID: 125823 RVA: 0x00A8E030 File Offset: 0x00A8C230
		private static void ProvisionBlogContentFeaturesIfNecessary(SPWeb web)
		{
			if (SPBlogFeatureReceiver.TryGetList(web, SPUrlUtility.CombineUrl(web.Url, CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]) + "/" + CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]))) == null)
			{
				ULS.SendTraceTag(1950400U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Posts list is not present. Activating the BlogContent feature.");
				web.Features.Add(new Guid("0D1C50F7-0309-431c-ADFB-B777D5473A65"), true);
				ULS.SendTraceTag(1950401U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Activated the BlogContent feature");
				ULS.SendTraceTag(1950402U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Deactivating the BlogContent feature");
				web.Features.Remove(new Guid("0D1C50F7-0309-431c-ADFB-B777D5473A65"));
				ULS.SendTraceTag(1950403U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Deactivated the BlogContent feature");
				if (9 == web.WebTemplateId)
				{
					ULS.SendTraceTag(2475092U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Activating the BlogHomePage feature");
					web.Features.Add(new Guid("E4639BB7-6E95-4E2F-B562-03B832DD4793"), true);
					ULS.SendTraceTag(2475093U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Activated the BlogHomePage feature");
					ULS.SendTraceTag(2475094U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Deactivating the BlogHomePage feature");
					web.Features.Remove(new Guid("E4639BB7-6E95-4E2F-B562-03B832DD4793"));
					ULS.SendTraceTag(2475095U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Deactivated the BlogHomePage feature");
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(1950404U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: No need to activate the BlogContent feature");
			}
		}

		// Token: 0x0601EB80 RID: 125824 RVA: 0x00A8E1BC File Offset: 0x00A8C3BC
		[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
		private static SPList TryGetList(SPWeb web, string url)
		{
			SPList splist = null;
			Exception ex = null;
			try
			{
				splist = web.GetList(url);
			}
			catch (DirectoryNotFoundException ex2)
			{
				ex = ex2;
			}
			catch (FileNotFoundException ex3)
			{
				ex = ex3;
			}
			catch (ArgumentException ex4)
			{
				ex = ex4;
			}
			catch (SPException ex5)
			{
				ex = ex5;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(1950405U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPBlogFeatureReceiver.TryGetList failed: {0}", new object[] { ex.ToString() });
				splist = null;
			}
			else if (splist == null)
			{
				ULS.SendTraceTag(2209756U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPBlogFeatureReceiver.TryGetList: did not find a list at location: {0}", new object[] { url });
			}
			return splist;
		}

		// Token: 0x04019399 RID: 103321
		private const string BlogContentFeatureId = "0D1C50F7-0309-431c-ADFB-B777D5473A65";

		// Token: 0x0401939A RID: 103322
		private const string BlogHomePageFeatureId = "E4639BB7-6E95-4E2F-B562-03B832DD4793";

		// Token: 0x0401939B RID: 103323
		private const int BlogSiteTemplateId = 9;

		// Token: 0x0401939C RID: 103324
		private const string BlogSummaryPropertyName = "BlogSummary";

		// Token: 0x0401939D RID: 103325
		private const int ERROR_CHECKOUT_REQUIRED = -2147024738;

		// Token: 0x0401939E RID: 103326
		private const int ERROR_DOCUMENTLOCKED = -2130575306;

		// Token: 0x0401939F RID: 103327
		private const int ERROR_CHECKED_OUT = -2130245362;

		// Token: 0x040193A0 RID: 103328
		private static string BlogQuickLaunchTitleResource = "$Resources:core,BlogQuickLaunchTitle;";

		// Token: 0x040193A1 RID: 103329
		private SPLog m_log;
	}
}
