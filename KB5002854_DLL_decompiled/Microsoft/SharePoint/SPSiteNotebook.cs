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

namespace Microsoft.SharePoint;

public static class SPSiteNotebook
{
	internal const string OnenoteProgId = "OneNote.Notebook";

	internal const string OriginalNotebookUrlProperty = "OriginalNotebookUrl";

	private const string fileNamePlaceHolder = "%0";

	private static readonly Guid UseWebLanguageKillSwitch = new Guid("41EB65DB-3C64-426C-9935-8D7AE161E8F2");

	private static string[] validTemplateNamesArray = new string[1] { "plc" };

	private static List<string> validTemplateNames = new List<string>(validTemplateNamesArray);

	public static void ReplaceWithTemplate(string notebookUrl, string templateName)
	{
		ValidateTemplateName(templateName);
		Uri result = null;
		Uri.TryCreate(notebookUrl, UriKind.Absolute, out result);
		if (result == null)
		{
			throw new ArgumentException("Url must be valid", "notebookUrl");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteNotebook.ReplaceWithTemplate", TaggingUtilities.ReserveTag(18424579u), TaggingUtilities.ReserveTag(18424580u), TaggingUtilities.ReserveTag(18424581u));
		bool isLocalManifest = false;
		SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(templateName, out isLocalManifest);
		if (resourceManifest == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18424582u), "ReplaceWithTemplate: Unable to get manifest");
			throw new SPException("Unable to get manifest");
		}
		using SPSite sPSite = new SPSite(notebookUrl);
		using SPWeb sPWeb = sPSite.OpenWeb();
		sPWeb.AllowUnsafeUpdates = true;
		SPFolder folder = sPWeb.GetFolder(notebookUrl);
		if (folder.Exists)
		{
			if (folder.ItemCount > 0)
			{
				ULS.SendTraceTag(18424583u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Notebook folder was not empty");
				for (int num = folder.SubFolders.Count - 1; num >= 0; num--)
				{
					folder.SubFolders[num].Delete();
				}
				for (int num2 = folder.Files.Count - 1; num2 >= 0; num2--)
				{
					folder.Files[num2].Delete();
				}
			}
			CultureInfo uICulture = sPWeb.UICulture;
			ReplaceWithTemplateCore(sPReliabilityMonitor, folder, resourceManifest, isLocalManifest, uICulture);
			sPReliabilityMonitor.Success();
			return;
		}
		sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18424584u), "ReplaceWithTemplate: notebookUrl did not point to a folder");
		throw new ArgumentException("The SPFolder at the URL does not exist.", "notebookUrl");
	}

	private static void ReplaceWithTemplateCore(SPReliabilityMonitor monitor, SPFolder rootFolder, SPResourceManifest manifest, bool isLocalManifest, CultureInfo preferredCulture)
	{
		string culture = manifest.GetCulture(isLocalManifest, preferredCulture);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ScriptResource script in manifest.Resources.Scripts)
		{
			SPFolder sPFolder = rootFolder;
			string text = script.Path.Substring(script.Path.IndexOf('/') + 1);
			string text2 = text.Substring(text.LastIndexOf('/') + 1);
			if (text.Contains("/"))
			{
				string text3 = text.Substring(0, text.LastIndexOf('/'));
				if (!hashSet.Contains(text3))
				{
					sPFolder = rootFolder.EnsureSubFolder(text3);
					hashSet.Add(text3);
				}
				else
				{
					sPFolder = rootFolder.ParentWeb.GetFolder(Path.Combine(rootFolder.Url, text3));
				}
			}
			if (string.IsNullOrEmpty(manifest.DefaultBaseUri.ToString()))
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18424585u), "ReplaceWithTemplate: Unable to get base Uri from manifest.");
				throw new SPException("Unable to get base Uri from manifest.");
			}
			Uri uri = new Uri(manifest.DefaultBaseUri, new Uri(script.GetScriptPath(culture), UriKind.Relative));
			HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(uri, SPContext.Current, typeof(SPSiteNotebook), "static");
			if (httpWebRequest == null)
			{
				continue;
			}
			httpWebRequest.CachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore);
			try
			{
				using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				if (httpWebResponse.StatusCode != HttpStatusCode.OK)
				{
					ULS.SendTraceTag(18424586u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ReplaceWithTemplate: file request returned status code " + httpWebResponse.StatusCode.ToString() + ": " + httpWebResponse.StatusDescription);
				}
				using Stream stream = httpWebResponse.GetResponseStream();
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				sPFolder.Files.Add(text2, memoryStream);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendExceptionTag(18424587u, ULSCat.msoulscat_WSS_General, ex, "Failed to load the notebook template from the URI '{0}' because of a network error.", uri.ToString());
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18424588u), "ReplaceWithTemplate: Error copying " + text2 + " from the CDN.");
				throw;
			}
		}
		rootFolder.Update();
	}

	private static void ValidateTemplateName(string templateName)
	{
		if (!validTemplateNames.Contains(templateName.ToLowerInvariant()))
		{
			throw new ArgumentOutOfRangeException("templateName", "The specified template is not in the list of valid templates.");
		}
	}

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
		SPListItem siteNotebookItem = GetSiteNotebookItem(web);
		return SPUrlUtility.CombineUrl(web.Url, siteNotebookItem.Url);
	}

	private static string NotebookFileName(SPWeb web)
	{
		string text = SPResource.GetString(web.UICulture, "SiteNotebook");
		if (text.Contains("%0"))
		{
			text = text.Replace("%0", web.Title);
		}
		text = SPUtilityInternal.ReplaceUnsafeCharsInUrlFragment(text, allowSlash: false, '-');
		SPList sPList = web.Lists.EnsureSiteAssetsLibrary();
		int length = sPList.RootFolderUrl.Length;
		if (!SPUrlUtility.IsLegalFileName(text) || text.Length > SPGlobal.MAX_LEAFNAME_LENGTH || text.Length + length + 1 > SPGlobal.MAX_FULL_URL_LENGTH)
		{
			text = SPResource.GetString(web.UICulture, "SiteNotebookAltTitle");
		}
		return text.Trim();
	}

	internal static void ProvisionNotebook(SPWeb web)
	{
		try
		{
			ULS.SendTraceTag(4310789u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: ProvisionNotebook, web Url: {0}", web.Url);
			SPList sPList = web.Lists.EnsureSiteAssetsLibrary();
			ULS.SendTraceTag(4310790u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: ProvisionNotebook, site assets Url: {0}", (sPList != null) ? sPList.RootFolder.ServerRelativeUrl : "[[null]]");
			string text = NotebookFileName(web);
			ULS.SendTraceTag(4310791u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: ProvisionNotebook, notebookName: {0}", text);
			SPListItemCollection itemsByTitle = sPList.GetItemsByTitle(text, 1u);
			if (itemsByTitle.Count == 0)
			{
				ULS.SendTraceTag(4310792u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: Notebook not found so creating a new one, folder: {0}, name: {1}", sPList.RootFolder.ServerRelativeUrl, text);
				SPListItem sPListItem = sPList.AddItem(sPList.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder, text);
				if (sPListItem.IsNew)
				{
					sPListItem.SortType = SPFileSystemObjectType.File;
				}
				sPListItem.ProgId = "OneNote.Notebook";
				sPListItem.Update();
				ULS.SendTraceTag(4310793u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: notebook Item Update succeeded.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4310794u, ULSCat.msoulscat_WSS_General, ex, "Provisioning Notebook: Unhandled exception while provisioning the site notebook.");
			throw;
		}
	}

	internal static void AddLink(SPWeb web)
	{
		ULS.SendTraceTag(4310795u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: Adding link, web.URL: {0}", web.Url);
		string text = null;
		string title = SPResource.GetString(web.UICulture, "SiteNotebookLink");
		SPNavigationNode sPNavigationNode = FindNotebookLink(web);
		if (sPNavigationNode != null)
		{
			text = sPNavigationNode.Url;
			if (text != null && -1 != text.IndexOf(SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "groupstatus.aspx"), StringComparison.OrdinalIgnoreCase))
			{
				sPNavigationNode.Url = LinkUrl(web);
				sPNavigationNode.Update();
				ULS.SendTraceTag(18974534u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: notebook node found and replaced URL, previous node url: {0}, new node url: {1}", text, sPNavigationNode.Url);
				text = sPNavigationNode.Url;
			}
		}
		if (sPNavigationNode == null && WebHasNav(web))
		{
			ULS.SendTraceTag(4310796u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: this web has a nav but no site notebook link found");
			SPNavigationNode sPNavigationNode2 = FindHomeLink(web);
			text = LinkUrl(web);
			sPNavigationNode = new SPNavigationNode(title, "$Resources:core,SiteNotebookLink", text);
			if (sPNavigationNode2 != null)
			{
				web.Navigation.QuickLaunch.Add(sPNavigationNode, sPNavigationNode2);
				ULS.SendTraceTag(4310797u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: homelink node found and added our node after the homelink node, node.title: {0}, node.url: {1}, homeNode.Title: {2}, homeNode.Url: {3}", sPNavigationNode.Title, sPNavigationNode.Url, sPNavigationNode2.Title, sPNavigationNode2.Url);
			}
			else
			{
				web.Navigation.QuickLaunch.AddAsFirst(sPNavigationNode);
				ULS.SendTraceTag(4310798u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: homelink node NOT found so added our node as first, node.title: {0}, node.url: {1}", sPNavigationNode.Title, sPNavigationNode.Url);
			}
		}
	}

	internal static void RemoveLink(SPWeb web)
	{
		ULS.SendTraceTag(4310799u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: Removing link from here: {0}", web.Url);
		SPNavigationNode sPNavigationNode = FindNotebookLink(web);
		if (sPNavigationNode != null)
		{
			ULS.SendTraceTag(4310800u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Provisioning Notebook: Found the notebook node and deleting it, node.title: {0}, node.url: {1}", sPNavigationNode.Title, sPNavigationNode.Url);
			web.Navigation.QuickLaunch.Delete(sPNavigationNode);
		}
		RemoveNotebookUrlProperty(web);
	}

	private static SPNavigationNode FindLinkByTitle(SPWeb web, string linkTitle)
	{
		if (WebHasNav(web))
		{
			foreach (SPNavigationNode item in web.Navigation.QuickLaunch)
			{
				if (item == null)
				{
					continue;
				}
				if (!SPKillSwitch.IsActivated(UseWebLanguageKillSwitch, "10/03/2017", "Use the web language to get the node title"))
				{
					if (item.TitleResource.GetValueForUICulture(web.UICulture) == linkTitle)
					{
						return item;
					}
					continue;
				}
				ULS.SendTraceTag(4310801u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Looking for Notebook link by title, node.Title: {0}, node.TitleResource.Name: {1}, node.TitleResource.Value: {2}, linkTitle: {3}", item.Title, item.TitleResource.Name, item.TitleResource.Value, linkTitle);
				if (item.Title == linkTitle)
				{
					return item;
				}
			}
		}
		return null;
	}

	private static SPNavigationNode FindNotebookLink(SPWeb web)
	{
		string text = SPResource.GetString(web.UICulture, "SiteNotebookLink");
		if (web.Site.CompatibilityLevel >= 15)
		{
			return FindLinkByTitle(web, text);
		}
		if (WebHasNav(web))
		{
			SPNavigationNode sPNavigationNode = web.Navigation.QuickLaunch[0];
			if (sPNavigationNode != null && sPNavigationNode.Title == text)
			{
				return sPNavigationNode;
			}
		}
		return null;
	}

	private static SPNavigationNode FindHomeLink(SPWeb web)
	{
		if (WebHasNav(web))
		{
			return web.Navigation.GetNodeById(1031);
		}
		return null;
	}

	private static bool WebHasNav(SPWeb web)
	{
		if (web.Navigation != null && web.Navigation.QuickLaunch != null)
		{
			return true;
		}
		return false;
	}

	private static SPListItem GetSiteNotebookItem(SPWeb web)
	{
		SPList sPList = web.Lists.EnsureSiteAssetsLibrary();
		if (sPList == null)
		{
			return null;
		}
		string additionalNodes = NotebookFileName(web);
		return web.GetListItem(SPUrlUtility.CombineUrl(sPList.RootFolder.ServerRelativeUrl, additionalNodes));
	}

	private static string LinkUrl(SPWeb web)
	{
		SPListItem sPListItem;
		try
		{
			sPListItem = GetSiteNotebookItem(web);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendExceptionTag(6821841u, ULSCat.msoulscat_WSS_General, ex, "Failed to get the Site Notebook for web {0}. The notebook may have been moved, renamed, or deleted, or the web title may have changed", web.ID);
			sPListItem = null;
		}
		if (sPListItem == null)
		{
			return string.Empty;
		}
		return SPWOPIHost.GetFrameUrl(sPListItem, SPWOPIAction.EditNew);
	}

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
			ULS.SendExceptionTag(6632133u, ULSCat.msoulscat_WSS_General, ex, "RemoveNotebookUrlProperty: Unhandled exception while updating the web property");
		}
	}
}
