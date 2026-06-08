using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Cache;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F3 RID: 4595
	public static class SPSiteNotebook
	{
		// Token: 0x0600B724 RID: 46884 RVA: 0x0049822C File Offset: 0x0049642C
		public static void ReplaceWithTemplate(string notebookUrl, string templateName)
		{
			SPSiteNotebook.ValidateTemplateName(templateName);
			Uri uri = null;
			Uri.TryCreate(notebookUrl, UriKind.Absolute, out uri);
			if (uri == null)
			{
				throw new ArgumentException("Url must be valid", "notebookUrl");
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteNotebook.ReplaceWithTemplate", TaggingUtilities.ReserveTag(18424579U), TaggingUtilities.ReserveTag(18424580U), TaggingUtilities.ReserveTag(18424581U), SPLogType.Engagement, null))
			{
				bool flag = false;
				SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(templateName, out flag, false);
				if (resourceManifest == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18424582U), "ReplaceWithTemplate: Unable to get manifest", null);
					throw new SPException("Unable to get manifest");
				}
				using (SPSite spsite = new SPSite(notebookUrl))
				{
					using (SPWeb spweb = spsite.OpenWeb())
					{
						spweb.AllowUnsafeUpdates = true;
						SPFolder folder = spweb.GetFolder(notebookUrl);
						if (!folder.Exists)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18424584U), "ReplaceWithTemplate: notebookUrl did not point to a folder", null);
							throw new ArgumentException("The SPFolder at the URL does not exist.", "notebookUrl");
						}
						if (folder.ItemCount > 0)
						{
							ULS.SendTraceTag(18424583U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Notebook folder was not empty");
							for (int i = folder.SubFolders.Count - 1; i >= 0; i--)
							{
								folder.SubFolders[i].Delete();
							}
							for (int j = folder.Files.Count - 1; j >= 0; j--)
							{
								folder.Files[j].Delete();
							}
						}
						CultureInfo uiculture = spweb.UICulture;
						SPSiteNotebook.ReplaceWithTemplateCore(spreliabilityMonitor, folder, resourceManifest, flag, uiculture);
						spreliabilityMonitor.Success(null);
					}
				}
			}
		}

		// Token: 0x0600B725 RID: 46885 RVA: 0x0049842C File Offset: 0x0049662C
		private static void ReplaceWithTemplateCore(SPReliabilityMonitor monitor, SPFolder rootFolder, SPResourceManifest manifest, bool isLocalManifest, CultureInfo preferredCulture)
		{
			string culture = manifest.GetCulture(isLocalManifest, preferredCulture);
			HashSet<string> hashSet = new HashSet<string>();
			foreach (ScriptResource scriptResource in manifest.Resources.Scripts)
			{
				SPFolder spfolder = rootFolder;
				string text = scriptResource.Path.Substring(scriptResource.Path.IndexOf('/') + 1);
				string text2 = text.Substring(text.LastIndexOf('/') + 1);
				if (text.Contains("/"))
				{
					string text3 = text.Substring(0, text.LastIndexOf('/'));
					if (!hashSet.Contains(text3))
					{
						spfolder = rootFolder.EnsureSubFolder(text3);
						hashSet.Add(text3);
					}
					else
					{
						spfolder = rootFolder.ParentWeb.GetFolder(Path.Combine(rootFolder.Url, text3));
					}
				}
				if (string.IsNullOrEmpty(manifest.DefaultBaseUri.ToString()))
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18424585U), "ReplaceWithTemplate: Unable to get base Uri from manifest.", null);
					throw new SPException("Unable to get base Uri from manifest.");
				}
				Uri uri = new Uri(manifest.DefaultBaseUri, new Uri(scriptResource.GetScriptPath(culture), UriKind.Relative));
				HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(uri, SPContext.Current, typeof(SPSiteNotebook), "static");
				if (httpWebRequest != null)
				{
					httpWebRequest.CachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore);
					try
					{
						using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
						{
							if (httpWebResponse.StatusCode != HttpStatusCode.OK)
							{
								ULS.SendTraceTag(18424586U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ReplaceWithTemplate: file request returned status code " + httpWebResponse.StatusCode.ToString() + ": " + httpWebResponse.StatusDescription);
							}
							using (Stream responseStream = httpWebResponse.GetResponseStream())
							{
								using (MemoryStream memoryStream = new MemoryStream())
								{
									responseStream.CopyTo(memoryStream);
									spfolder.Files.Add(text2, memoryStream);
								}
							}
						}
					}
					catch (InvalidOperationException ex)
					{
						ULS.SendExceptionTag(18424587U, ULSCat.msoulscat_WSS_General, ex, "Failed to load the notebook template from the URI '{0}' because of a network error.", new object[] { uri.ToString() });
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18424588U), "ReplaceWithTemplate: Error copying " + text2 + " from the CDN.", null);
						throw;
					}
				}
			}
			rootFolder.Update();
		}

		// Token: 0x0600B726 RID: 46886 RVA: 0x0049870C File Offset: 0x0049690C
		private static void ValidateTemplateName(string templateName)
		{
			if (!SPSiteNotebook.validTemplateNames.Contains(templateName.ToLowerInvariant()))
			{
				throw new ArgumentOutOfRangeException("templateName", "The specified template is not in the list of valid templates.");
			}
		}

		// Token: 0x0600B727 RID: 46887 RVA: 0x00498730 File Offset: 0x00496930
		public static string GetNotebookLocationUrl(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.Features[Guid.Parse("F151BB39-7C3B-414F-BB36-6BF18872052F")] == null)
			{
				throw new ArgumentException("Parameter 'web' must have an activated Site Notebook feature", "web");
			}
			SPListItem siteNotebookItem = SPSiteNotebook.GetSiteNotebookItem(web);
			return SPUrlUtility.CombineUrl(web.Url, siteNotebookItem.Url);
		}

		// Token: 0x0600B728 RID: 46888 RVA: 0x0049878C File Offset: 0x0049698C
		private static string NotebookFileName(SPWeb web)
		{
			string text = SPResource.GetString(web.UICulture, "SiteNotebook", new object[0]);
			if (text.Contains("%0"))
			{
				text = text.Replace("%0", web.Title);
			}
			text = SPUtilityInternal.ReplaceUnsafeCharsInUrlFragment(text, false, '-');
			SPList splist = web.Lists.EnsureSiteAssetsLibrary();
			int length = splist.RootFolderUrl.Length;
			if (!SPUrlUtility.IsLegalFileName(text) || text.Length > SPGlobal.MAX_LEAFNAME_LENGTH || text.Length + length + 1 > SPGlobal.MAX_FULL_URL_LENGTH)
			{
				text = SPResource.GetString(web.UICulture, "SiteNotebookAltTitle", new object[0]);
			}
			return text.Trim();
		}

		// Token: 0x0600B729 RID: 46889 RVA: 0x00498834 File Offset: 0x00496A34
		internal static void ProvisionNotebook(SPWeb web)
		{
			try
			{
				ULS.SendTraceTag(4310789U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: ProvisionNotebook, web Url: {0}", new object[] { web.Url });
				SPList splist = web.Lists.EnsureSiteAssetsLibrary();
				ULS.SendTraceTag(4310790U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: ProvisionNotebook, site assets Url: {0}", new object[] { (splist != null) ? splist.RootFolder.ServerRelativeUrl : "[[null]]" });
				string text = SPSiteNotebook.NotebookFileName(web);
				ULS.SendTraceTag(4310791U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: ProvisionNotebook, notebookName: {0}", new object[] { text });
				SPListItemCollection itemsByTitle = splist.GetItemsByTitle(text, 1U);
				if (itemsByTitle.Count == 0)
				{
					ULS.SendTraceTag(4310792U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: Notebook not found so creating a new one, folder: {0}, name: {1}", new object[]
					{
						splist.RootFolder.ServerRelativeUrl,
						text
					});
					SPListItem splistItem = splist.AddItem(splist.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder, text);
					if (splistItem.IsNew)
					{
						splistItem.SortType = SPFileSystemObjectType.File;
					}
					splistItem.ProgId = "OneNote.Notebook";
					splistItem.Update();
					ULS.SendTraceTag(4310793U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: notebook Item Update succeeded.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(4310794U, ULSCat.msoulscat_WSS_General, ex, "Provisioning Notebook: Unhandled exception while provisioning the site notebook.", new object[0]);
				throw;
			}
		}

		// Token: 0x0600B72A RID: 46890 RVA: 0x004989AC File Offset: 0x00496BAC
		internal static void AddLink(SPWeb web)
		{
			ULS.SendTraceTag(4310795U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: Adding link, web.URL: {0}", new object[] { web.Url });
			string @string = SPResource.GetString(web.UICulture, "SiteNotebookLink", new object[0]);
			SPNavigationNode spnavigationNode = SPSiteNotebook.FindNotebookLink(web);
			if (spnavigationNode != null)
			{
				string text = spnavigationNode.Url;
				if (text != null && -1 != text.IndexOf(SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "groupstatus.aspx"), StringComparison.OrdinalIgnoreCase))
				{
					spnavigationNode.Url = SPSiteNotebook.LinkUrl(web);
					spnavigationNode.Update();
					ULS.SendTraceTag(18974534U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: notebook node found and replaced URL, previous node url: {0}, new node url: {1}", new object[] { text, spnavigationNode.Url });
					text = spnavigationNode.Url;
				}
			}
			if (spnavigationNode == null && SPSiteNotebook.WebHasNav(web))
			{
				ULS.SendTraceTag(4310796U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: this web has a nav but no site notebook link found");
				SPNavigationNode spnavigationNode2 = SPSiteNotebook.FindHomeLink(web);
				string text = SPSiteNotebook.LinkUrl(web);
				spnavigationNode = new SPNavigationNode(@string, "$Resources:core,SiteNotebookLink", text);
				if (spnavigationNode2 != null)
				{
					web.Navigation.QuickLaunch.Add(spnavigationNode, spnavigationNode2);
					ULS.SendTraceTag(4310797U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: homelink node found and added our node after the homelink node, node.title: {0}, node.url: {1}, homeNode.Title: {2}, homeNode.Url: {3}", new object[] { spnavigationNode.Title, spnavigationNode.Url, spnavigationNode2.Title, spnavigationNode2.Url });
					return;
				}
				web.Navigation.QuickLaunch.AddAsFirst(spnavigationNode);
				ULS.SendTraceTag(4310798U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: homelink node NOT found so added our node as first, node.title: {0}, node.url: {1}", new object[] { spnavigationNode.Title, spnavigationNode.Url });
			}
		}

		// Token: 0x0600B72B RID: 46891 RVA: 0x00498B58 File Offset: 0x00496D58
		internal static void RemoveLink(SPWeb web)
		{
			ULS.SendTraceTag(4310799U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: Removing link from here: {0}", new object[] { web.Url });
			SPNavigationNode spnavigationNode = SPSiteNotebook.FindNotebookLink(web);
			if (spnavigationNode != null)
			{
				ULS.SendTraceTag(4310800U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: Found the notebook node and deleting it, node.title: {0}, node.url: {1}", new object[] { spnavigationNode.Title, spnavigationNode.Url });
				web.Navigation.QuickLaunch.Delete(spnavigationNode);
			}
			SPSiteNotebook.RemoveNotebookUrlProperty(web);
		}

		// Token: 0x0600B72C RID: 46892 RVA: 0x00498BE0 File Offset: 0x00496DE0
		private static SPNavigationNode FindLinkByTitle(SPWeb web, string linkTitle)
		{
			if (SPSiteNotebook.WebHasNav(web))
			{
				foreach (object obj in web.Navigation.QuickLaunch)
				{
					SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
					if (spnavigationNode != null)
					{
						if (!SPKillSwitch.IsActivated(SPSiteNotebook.UseWebLanguageKillSwitch, "10/03/2017", "Use the web language to get the node title"))
						{
							if (spnavigationNode.TitleResource.GetValueForUICulture(web.UICulture) == linkTitle)
							{
								return spnavigationNode;
							}
						}
						else
						{
							ULS.SendTraceTag(4310801U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Looking for Notebook link by title, node.Title: {0}, node.TitleResource.Name: {1}, node.TitleResource.Value: {2}, linkTitle: {3}", new object[]
							{
								spnavigationNode.Title,
								spnavigationNode.TitleResource.Name,
								spnavigationNode.TitleResource.Value,
								linkTitle
							});
							if (spnavigationNode.Title == linkTitle)
							{
								return spnavigationNode;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600B72D RID: 46893 RVA: 0x00498CE0 File Offset: 0x00496EE0
		private static SPNavigationNode FindNotebookLink(SPWeb web)
		{
			string @string = SPResource.GetString(web.UICulture, "SiteNotebookLink", new object[0]);
			if (web.Site.CompatibilityLevel >= 15)
			{
				return SPSiteNotebook.FindLinkByTitle(web, @string);
			}
			if (SPSiteNotebook.WebHasNav(web))
			{
				SPNavigationNode spnavigationNode = web.Navigation.QuickLaunch[0];
				if (spnavigationNode != null && spnavigationNode.Title == @string)
				{
					return spnavigationNode;
				}
			}
			return null;
		}

		// Token: 0x0600B72E RID: 46894 RVA: 0x00498D49 File Offset: 0x00496F49
		private static SPNavigationNode FindHomeLink(SPWeb web)
		{
			if (SPSiteNotebook.WebHasNav(web))
			{
				return web.Navigation.GetNodeById(1031);
			}
			return null;
		}

		// Token: 0x0600B72F RID: 46895 RVA: 0x00498D65 File Offset: 0x00496F65
		private static bool WebHasNav(SPWeb web)
		{
			return web.Navigation != null && web.Navigation.QuickLaunch != null;
		}

		// Token: 0x0600B730 RID: 46896 RVA: 0x00498D80 File Offset: 0x00496F80
		private static SPListItem GetSiteNotebookItem(SPWeb web)
		{
			SPList splist = web.Lists.EnsureSiteAssetsLibrary();
			if (splist == null)
			{
				return null;
			}
			string text = SPSiteNotebook.NotebookFileName(web);
			return web.GetListItem(SPUrlUtility.CombineUrl(splist.RootFolder.ServerRelativeUrl, text));
		}

		// Token: 0x0600B731 RID: 46897 RVA: 0x00498DBC File Offset: 0x00496FBC
		private static string LinkUrl(SPWeb web)
		{
			SPListItem splistItem;
			try
			{
				splistItem = SPSiteNotebook.GetSiteNotebookItem(web);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendExceptionTag(6821841U, ULSCat.msoulscat_WSS_General, ex, "Failed to get the Site Notebook for web {0}. The notebook may have been moved, renamed, or deleted, or the web title may have changed", new object[] { web.ID });
				splistItem = null;
			}
			if (splistItem == null)
			{
				return string.Empty;
			}
			return SPWOPIHost.GetFrameUrl(splistItem, SPWOPIAction.EditNew);
		}

		// Token: 0x0600B732 RID: 46898 RVA: 0x00498E24 File Offset: 0x00497024
		private static void RemoveNotebookUrlProperty(SPWeb web)
		{
			try
			{
				if (web.AllProperties.ContainsKey("OriginalNotebookUrl"))
				{
					web.AllProperties.Remove("OriginalNotebookUrl");
					web.Update();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6632133U, ULSCat.msoulscat_WSS_General, ex, "RemoveNotebookUrlProperty: Unhandled exception while updating the web property", new object[0]);
			}
		}

		// Token: 0x04006BDA RID: 27610
		internal const string OnenoteProgId = "OneNote.Notebook";

		// Token: 0x04006BDB RID: 27611
		internal const string OriginalNotebookUrlProperty = "OriginalNotebookUrl";

		// Token: 0x04006BDC RID: 27612
		private const string fileNamePlaceHolder = "%0";

		// Token: 0x04006BDD RID: 27613
		private static readonly Guid UseWebLanguageKillSwitch = new Guid("41EB65DB-3C64-426C-9935-8D7AE161E8F2");

		// Token: 0x04006BDE RID: 27614
		private static string[] validTemplateNamesArray = new string[] { "plc" };

		// Token: 0x04006BDF RID: 27615
		private static List<string> validTemplateNames = new List<string>(SPSiteNotebook.validTemplateNamesArray);
	}
}
