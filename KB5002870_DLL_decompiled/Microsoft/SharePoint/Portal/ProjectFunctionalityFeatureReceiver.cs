using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ProjectFunctionalityFeatureReceiver : SPFeatureReceiver
{
	private enum WikiType
	{
		NotWiki,
		Wiki,
		EnterpriseWiki
	}

	private const string WikiPageZoneId = "wpz";

	private const string WikiPublishingField = "PublishingPageContent";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		((SPFeatureReceiver)this).FeatureActivated(properties);
		SPWeb val = (SPWeb)properties.Feature.Parent;
		CreateDocumentLibraryIfNecessary(val);
		SPList taskList = CreateTaskListIfNecessary(val);
		CreateEventListIfNecessary(val);
		AddHomePageContent(val, taskList);
		SPList val2 = val.Lists.EnsureSiteAssetsLibrary();
		ArrangeLeftNavLinks(val);
		ULS.ShipAssertTag(1713365u, ULSCat.msoulscat_SPS_WebParts, val2 != null, "EnsureSiteAssetsLibrary didn't return a list.");
	}

	private static void ArrangeLeftNavLinks(SPWeb web)
	{
		ULS.SendTraceTag(2412800u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Starts to reorder left nav links");
		SPNavigationNode val = FindNavigationNodeByTitle(web, "$Resources:core,category_Recent;");
		if (val != null)
		{
			if (((SPBaseCollection)val.Children).Count == 0)
			{
				ULS.SendTraceTag(2451456u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "QuickLanch has no elemements, removing recent node");
				web.Navigation.QuickLaunch.Delete(val);
			}
			else
			{
				ULS.SendTraceTag(2427041u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "QuickLanch has elemements, moving recent node");
				val.MoveToLast(web.Navigation.QuickLaunch);
			}
		}
		SPNavigationNode val2 = FindNavigationNodeByTitle(web, "$Resources:core,shareddocuments_Title_15;");
		SPNavigationNode val3 = FindNavigationNodeByTitle(web, "$Resources:core,taskList;");
		checked
		{
			if (val3 != null && ((SPBaseCollection)web.Navigation.QuickLaunch).Count > 1)
			{
				ULS.SendTraceTag(2412803u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Reorder documents task list");
				web.Navigation.QuickLaunch.Delete(val3);
				if (val2 != null)
				{
					web.Navigation.QuickLaunch.Add(val3, val2);
				}
				else
				{
					web.Navigation.QuickLaunch.Add(val3, web.Navigation.QuickLaunch[((SPBaseCollection)web.Navigation.QuickLaunch).Count - 1]);
				}
			}
			SPNavigationNode val4 = FindNavigationNodeByTitle(web, "$Resources:core,calendarList;");
			if (val4 != null && ((SPBaseCollection)web.Navigation.QuickLaunch).Count > 1)
			{
				ULS.SendTraceTag(2412804u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Reorder documents calendar");
				web.Navigation.QuickLaunch.Delete(val4);
				if (val3 != null)
				{
					web.Navigation.QuickLaunch.Add(val4, val3);
				}
				else if (val2 != null)
				{
					web.Navigation.QuickLaunch.Add(val4, val2);
				}
				else
				{
					web.Navigation.QuickLaunch.Add(val4, web.Navigation.QuickLaunch[((SPBaseCollection)web.Navigation.QuickLaunch).Count - 1]);
				}
			}
			web.Update();
		}
	}

	private static SPNavigationNode FindNavigationNodeByTitle(SPWeb web, string title)
	{
		return ((IEnumerable)web.Navigation.QuickLaunch).Cast<SPNavigationNode>().FirstOrDefault((SPNavigationNode node) => node.Title == SPUtility.GetLocalizedString(title, (string)null, web.Language));
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		((SPFeatureReceiver)this).FeatureDeactivating(properties);
		SPWeb web = (SPWeb)properties.Feature.Parent;
		RemoveHomePageContent(web);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		SPWeb web = (SPWeb)properties.Feature.Parent;
		if (upgradeActionName == "ReorderNavLinks")
		{
			ArrangeLeftNavLinks(web);
		}
	}

	private static void AddHomePageContent(SPWeb web, SPList taskList)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		SPFile defaultPage = GetDefaultPage(web);
		if (defaultPage == null || !defaultPage.Exists)
		{
			return;
		}
		bool flag = false;
		if (defaultPage.RequiresCheckout && (int)defaultPage.CheckOutType == 2)
		{
			defaultPage.CheckOut();
			flag = true;
		}
		try
		{
			if (!defaultPage.RequiresCheckout || ((SPMember)defaultPage.CheckedOutByUser).ID == ((SPMember)web.CurrentUser).ID)
			{
				ProjectSummaryWebPart projectSummaryWebPart = new ProjectSummaryWebPart();
				((Part)(object)projectSummaryWebPart).Title = "$Resources:spscore,ProjectSummaryWebPartTitle;";
				((Part)(object)projectSummaryWebPart).Description = "$Resources:spscore,ProjectSummaryWebPartDescription;";
				((Part)(object)projectSummaryWebPart).ChromeType = PartChromeType.None;
				projectSummaryWebPart.UpdateTargetWeb(web);
				projectSummaryWebPart.PrimaryTaskListUrl = taskList.RootFolder.Url;
				projectSummaryWebPart.ListId = taskList.ID;
				projectSummaryWebPart.CreateDefaultPanels(web);
				WikiType wikiType = IsWikiPage(defaultPage);
				switch (wikiType)
				{
				case WikiType.NotWiki:
					AddWebPartToWebPartPage(defaultPage, (WebPart)(object)projectSummaryWebPart);
					break;
				case WikiType.Wiki:
				case WikiType.EnterpriseWiki:
					AddWebPartToWikiPage(defaultPage, (WebPart)(object)projectSummaryWebPart, wikiType);
					break;
				default:
					ULS.ShipAssertTag(1915092u, ULSCat.msoulscat_SPS_WebParts, false, "Type not known {0}", wikiType);
					break;
				}
			}
			else
			{
				ULS.SendTraceTag(2483930u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Monitorable, "Home page at {0} is already checked out by {1}. Continuing to add project functionality without adding a Project Summary webpart.", defaultPage.Url, ((SPPrincipal)defaultPage.CheckedOutByUser).Name);
			}
		}
		finally
		{
			if (flag)
			{
				defaultPage.CheckIn(string.Empty);
			}
		}
	}

	private static void AddWebPartToWebPartPage(SPFile file, WebPart webPart)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			if (FindAlreadyAddedWebParts(limitedWebPartManager).Any())
			{
				return;
			}
			string text = "Top";
			if (limitedWebPartManager.WebParts != null && ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count > 0)
			{
				WebPart val = ((IEnumerable)limitedWebPartManager.WebParts).OfType<WebPart>().FirstOrDefault((WebPart existingWebPart) => !string.IsNullOrEmpty(existingWebPart.ZoneID));
				if (val != null)
				{
					text = val.ZoneID;
				}
			}
			GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				limitedWebPartManager.AddWebPart((WebPart)(object)webPart, text, 0);
				file.Update();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static void AddWebPartToWikiPage(SPFile file, WebPart webPart, WikiType type)
	{
		SPListItem listItem = file.GetListItem(new string[1] { "WikiField" });
		string wikiContent = GetWikiContent(listItem, type);
		if (string.IsNullOrEmpty(wikiContent))
		{
			throw new InvalidOperationException("The WikiField contents of the home page is empty.");
		}
		((Control)(object)webPart).ID = "g_" + Guid.NewGuid().ToString().Replace('-', '_');
		SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			if (FindAlreadyAddedWebParts(limitedWebPartManager).Any())
			{
				return;
			}
			limitedWebPartManager.AddWebPart((WebPart)(object)webPart, "wpz", 0);
			XElement xElement = null;
			XElement xElement2 = null;
			ULS.SendTraceTag(2213537u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Tries to parse wiki content");
			try
			{
				xElement2 = XElement.Parse("<root>" + wikiContent + "</root>");
			}
			catch (XmlException)
			{
				ULS.SendTraceTag(2213538u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "Failed to parse '{0}' as an XML", wikiContent);
			}
			if (xElement2 != null)
			{
				Queue<XElement> queue = new Queue<XElement>();
				queue.Enqueue(xElement2);
				while (queue.Count > 0)
				{
					XElement xElement3 = queue.Dequeue();
					if (xElement3.Name == "div")
					{
						XAttribute xAttribute = xElement3.Attribute("class");
						if (xAttribute != null && xAttribute.Value.Contains("ms-rte-layoutszone-inner"))
						{
							xElement = xElement3;
							break;
						}
					}
					foreach (XElement item in xElement3.Elements())
					{
						queue.Enqueue(item);
					}
				}
			}
			if (xElement != null)
			{
				ULS.SendTraceTag(2213539u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Layout node found");
				string text = default(Guid).ToString();
				xElement.AddFirst(new XElement("div", text));
				wikiContent = xElement2.ToString();
				wikiContent = wikiContent.Substring(6, checked(wikiContent.Length - 13)).Replace(text, RenderWebPartForWikiPage(webPart, createLayout: false));
			}
			else
			{
				ULS.SendTraceTag(2213568u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Layout node not found");
				wikiContent = wikiContent.Insert(0, RenderWebPartForWikiPage(webPart, createLayout: true));
			}
			SetWikiContent(listItem, type, wikiContent);
			listItem.SystemUpdate(false);
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static void SetWikiContent(SPListItem item, WikiType type, string contents)
	{
		switch (type)
		{
		case WikiType.Wiki:
			item[SPBuiltInFieldId.WikiField] = contents;
			break;
		case WikiType.EnterpriseWiki:
			((SPItem)item)["PublishingPageContent"] = contents;
			break;
		}
	}

	private static string GetWikiContent(SPListItem item, WikiType type)
	{
		string result = null;
		switch (type)
		{
		case WikiType.Wiki:
			result = item[SPBuiltInFieldId.WikiField] as string;
			break;
		case WikiType.EnterpriseWiki:
			result = ((SPItem)item)["PublishingPageContent"] as string;
			break;
		default:
			ULS.ShipAssertTag(1915093u, ULSCat.msoulscat_SPS_WebParts, false, "The type {0} is not a wiki type", type);
			break;
		}
		return result;
	}

	private static SPList CreateEventListIfNecessary(SPWeb web)
	{
		string text = SPUtility.ConcatUrls(SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", (string)null, web.Language), SPUtility.GetLocalizedString("$Resources:core,calendar_Folder;", (string)null, web.Language));
		SPList val = FindAnyList(web, ProjectSite.EventListFeatureUid, text, SPUtility.GetLocalizedString("$Resources:core,calendarList;", (string)null, web.Language));
		if (val == null)
		{
			string title = "$Resources:core,calendarList;";
			val = CreateList(web, title, text, ProjectSite.EventListFeatureUid, 106);
		}
		return val;
	}

	private static SPList CreateDocumentLibraryIfNecessary(SPWeb web)
	{
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,shareddocuments_Folder;", (string)null, web.Language);
		SPList val = FindExactList(web, localizedString, SPUtility.GetLocalizedString("$Resources:core,shareddocuments_Title_15;", (string)null, web.Language));
		if (val == null)
		{
			string title = "$Resources:core,shareddocuments_Title_15;";
			val = CreateList(web, title, localizedString, ProjectSite.DocumentLibraryFeatureUid, 101);
		}
		return val;
	}

	private static SPList CreateList(SPWeb web, string title, string baseUrl, Guid featureUid, int contentTypeId)
	{
		string url = baseUrl;
		int num = 0;
		while (((IEnumerable)web.Lists).OfType<SPList>().Any((SPList list) => string.Equals(list.RootFolder.Url, url, StringComparison.OrdinalIgnoreCase)))
		{
			num = checked(num + 1);
			url = string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:spscore,General_ListUrlWithNumber;", (string)null, web.Language), new object[2] { baseUrl, num });
			if (num > 100)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Could not find a list url based on {0} to create a list (tried 100 variations).", new object[1] { baseUrl }));
			}
		}
		if (num != 0)
		{
			url = string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:spscore,General_ListTitleWithNumber;", (string)null, web.Language), new object[2] { baseUrl, num });
			title = title + " " + num;
		}
		Guid guid = web.Lists.Add(title, (string)null, url, featureUid.ToString(), contentTypeId, (string)null, (QuickLaunchOptions)1);
		SPList val = web.Lists[guid];
		val.OnQuickLaunch = true;
		val.Update();
		return val;
	}

	private static SPList CreateTaskListIfNecessary(SPWeb web)
	{
		string text = SPUtility.ConcatUrls(SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", (string)null, web.Language), SPUtility.GetLocalizedString("$Resources:core,tasks_Folder;", (string)null, web.Language));
		SPList val = FindAnyList(web, ProjectSite.TaskListFeatureUid, text, SPUtility.GetLocalizedString("$Resources:core,taskList;", (string)null, web.Language));
		if (val == null)
		{
			string title = "$Resources:core,taskList;";
			val = CreateList(web, title, text, ProjectSite.TaskListFeatureUid, 171);
		}
		return val;
	}

	private static IList<ProjectSummaryWebPart> FindAlreadyAddedWebParts(SPLimitedWebPartManager webPartManager)
	{
		return ((IEnumerable)webPartManager.WebParts).OfType<ProjectSummaryWebPart>().ToList();
	}

	private static SPList FindAnyList(SPWeb web, Guid featureUid, string listUrl, string title)
	{
		SPList val = FindExactList(web, listUrl, title);
		if (val == null || val.TemplateFeatureId != featureUid)
		{
			val = ProjectSite.FindDefaultList(web, featureUid);
		}
		return val;
	}

	private static SPList FindExactList(SPWeb web, string listUrl, string title)
	{
		return ((IEnumerable)web.Lists).OfType<SPList>().FirstOrDefault((SPList currentList) => string.Equals(currentList.RootFolder.Url, listUrl, StringComparison.OrdinalIgnoreCase) || string.Equals(currentList.Title, title, StringComparison.OrdinalIgnoreCase));
	}

	private static SPFile GetDefaultPage(SPWeb web)
	{
		string text = ((web.RootFolder != null && !string.IsNullOrEmpty(web.RootFolder.WelcomePage)) ? web.RootFolder.WelcomePage : "default.aspx");
		return web.GetFile(text);
	}

	private static void RemoveHomePageContent(SPWeb web)
	{
		SPFile defaultPage = GetDefaultPage(web);
		if (defaultPage != null && defaultPage.Exists)
		{
			WikiType wikiType = IsWikiPage(defaultPage);
			switch (wikiType)
			{
			case WikiType.NotWiki:
				RemoveWebPartFromWebPartPage(defaultPage);
				break;
			case WikiType.Wiki:
			case WikiType.EnterpriseWiki:
				RemoveWebPartFromWikiPage(defaultPage, wikiType);
				break;
			default:
				ULS.ShipAssertTag(1915094u, ULSCat.msoulscat_SPS_WebParts, false, "Type not known {0}", wikiType);
				break;
			}
		}
	}

	private static void RemoveWebPartFromWebPartPage(SPFile file)
	{
		SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			IList<ProjectSummaryWebPart> list = FindAlreadyAddedWebParts(limitedWebPartManager);
			if (!list.Any())
			{
				return;
			}
			foreach (ProjectSummaryWebPart item in list)
			{
				limitedWebPartManager.DeleteWebPart((WebPart)(object)item);
			}
			file.Update();
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static void RemoveWebPartFromWikiPage(SPFile file, WikiType type)
	{
		SPListItem listItem = file.GetListItem(new string[1] { "WikiField" });
		string text = GetWikiContent(listItem, type);
		if (string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException("The WikiField contents of the home page is empty.");
		}
		SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			IEnumerable<ProjectSummaryWebPart> enumerable = FindAlreadyAddedWebParts(limitedWebPartManager);
			if (!enumerable.Any())
			{
				return;
			}
			foreach (ProjectSummaryWebPart item in enumerable)
			{
				limitedWebPartManager.DeleteWebPart((WebPart)(object)item);
				string text2 = RenderWebPartForWikiPage((WebPart)(object)item, createLayout: false);
				int num = text.IndexOf(text2, StringComparison.Ordinal);
				if (num != -1)
				{
					text = text.Remove(num, text2.Length);
				}
				else
				{
					ULS.SendTraceTag(1683606u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "We could not find the project dashboard webpart on the wiki homepage for this site, so we are not removing anything.");
				}
			}
			SetWikiContent(listItem, type, text);
			listItem.SystemUpdate(false);
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static string RenderWebPartForWikiPage(WebPart webPart, bool createLayout)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!((Control)(object)webPart).ID.StartsWith("g_", StringComparison.Ordinal) || !Guid.TryParse(((Control)(object)webPart).ID.Substring(2).Replace('_', '-'), out var result))
		{
			ULS.SendTraceTag(1683607u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "The specified webpart's ID ({0}) was not in the proper format, so we could not render it into HTML for the wiki homepage.", ((Control)(object)webPart).ID);
			return null;
		}
		string value = result.ToString();
		if (createLayout)
		{
			stringBuilder.Append("<table id=\"layoutsTable\" style=\"width&#58;100%\"><tbody><tr style=\"vertical-align&#58;top\"><td style=\"width&#58;100%\">");
			stringBuilder.Append("<div class=\"ms-rte-layoutszone-outer\" style=\"width&#58;100%\"><div class=\"ms-rte-layoutszone-inner\" style=\"min-height&#58;60px;word-wrap&#58;break-word\">");
		}
		stringBuilder.Append("<span>");
		stringBuilder.Append("<span>");
		stringBuilder.Append("<div class=\"ms-rtestate-read ms-rte-wpbox\"><div class=\"ms-rtestate-read ");
		stringBuilder.Append(value);
		stringBuilder.Append("\" id=\"div_");
		stringBuilder.Append(value);
		stringBuilder.Append("\"></div>");
		stringBuilder.Append("<div class=\"ms-rtestate-read\" id=\"vid_");
		stringBuilder.Append(value);
		stringBuilder.Append("\" style=\"display:none\"></div>");
		stringBuilder.Append("</div>");
		stringBuilder.Append("</span>");
		stringBuilder.Append("</span>");
		stringBuilder.Append("<p> </p>");
		if (createLayout)
		{
			stringBuilder.Append("</div></div>");
			stringBuilder.Append("</td></tr></tbody></table><span id=\"layoutsData\" style=\"display&#58;none\">false,false,1</span>");
		}
		return stringBuilder.ToString();
	}

	private static WikiType IsWikiPage(SPFile file)
	{
		if (file != null && file.Exists && file.InDocumentLibrary)
		{
			SPListItem listItem = file.GetListItem(new string[1] { "WikiField" });
			if (listItem != null)
			{
				if (((SPItem)listItem).Fields.Contains(SPBuiltInFieldId.WikiField) && !string.IsNullOrEmpty(listItem[SPBuiltInFieldId.WikiField] as string))
				{
					return WikiType.Wiki;
				}
				if (((SPItem)listItem).Fields.ContainsField("PublishingPageContent") && !string.IsNullOrEmpty(((SPItem)listItem)["PublishingPageContent"] as string))
				{
					return WikiType.EnterpriseWiki;
				}
			}
		}
		return WikiType.NotWiki;
	}

	internal static void AddSiteFeedWebPartToProjectHomePage(SiteFeedWebPart webpart, SPWeb web)
	{
		SPFile defaultPage = GetDefaultPage(web);
		if (defaultPage == null || !defaultPage.Exists)
		{
			return;
		}
		if (IsWikiPage(defaultPage) == WikiType.NotWiki)
		{
			ULS.SendTraceTag(2462615u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Adding site feed webpart to non wiki page");
			SPLimitedWebPartManager limitedWebPartManager = defaultPage.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				limitedWebPartManager.AddWebPart((WebPart)(object)webpart, "Left", 999);
				WebPart obj = ((IEnumerable)limitedWebPartManager.WebParts).OfType<WebPart>().FirstOrDefault((WebPart existingWebPart) => ((object)existingWebPart).GetType() == typeof(XsltListViewWebPart));
				XsltListViewWebPart val = (XsltListViewWebPart)(object)((obj is XsltListViewWebPart) ? obj : null);
				if (val != null)
				{
					((DataFormWebPart)val).ViewId = 50;
					((BaseXsltListWebPart)val).ViewGuid = string.Empty;
					val.InplaceSearchEnabled = false;
					val.DisableViewSelectorMenu = true;
					val.DisableSaveAsNewViewButton = true;
					limitedWebPartManager.MoveWebPart((WebPart)(object)val, "Right", 0);
					limitedWebPartManager.SaveChanges((WebPart)(object)val);
				}
				defaultPage.Update();
				return;
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		ULS.ShipAssertTag(2462616u, ULSCat.msoulscat_SPS_WebParts, false, "AddSiteFeedWebPartToProjectHomePage called for a wiki page.");
	}
}
