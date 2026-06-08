using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class HelpPanelUsage : SPSimpleUsageEvent
{
	internal string EventName;

	internal string SearchTerm;

	internal string SelectedTitle;

	internal string SelectedUrl;

	internal string ProductVersion;

	internal string SiteTemplate;

	internal string PageName;

	internal string Language;

	internal string UserRole;

	internal string Webparts;

	internal string ListTemplateName;

	internal string Subscriptions;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("EventName", EventName);
			dictionary.Add("SearchTerm", SearchTerm);
			dictionary.Add("SelectedTitle", SelectedTitle);
			dictionary.Add("SelectedUrl", SelectedUrl);
			dictionary.Add("ProductVersion", ProductVersion);
			dictionary.Add("SiteTemplate", SiteTemplate);
			dictionary.Add("PageName", PageName);
			dictionary.Add("Language", Language);
			dictionary.Add("UserRole", UserRole);
			dictionary.Add("Webparts", Webparts);
			dictionary.Add("ListTemplateName", ListTemplateName);
			dictionary.Add("Subscriptions", Subscriptions);
			return dictionary;
		}
	}

	public HelpPanelUsage(string pEventName, string pSearchTerm, string pSelectedTitle, string pSelectedUrl, string pProductVersion, string pSiteTemplate, string pPageName, string pLanguage, string pUserRole, string pWebparts, string pListTemplateName, string pSubscriptions)
	{
		EventName = pEventName;
		SearchTerm = pSearchTerm;
		SelectedTitle = pSelectedTitle;
		SelectedUrl = pSelectedUrl;
		ProductVersion = pProductVersion;
		SiteTemplate = pSiteTemplate;
		PageName = pPageName;
		Language = pLanguage;
		UserRole = pUserRole;
		Webparts = pWebparts;
		ListTemplateName = pListTemplateName;
		Subscriptions = pSubscriptions;
	}

	internal HelpPanelUsage()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("HelpPanelUsage", PropertyDictionary);
	}

	public static void WriteLog(string pEventName, string pSearchTerm, string pSelectedTitle, string pSelectedUrl, string pProductVersion, string pSiteTemplate, string pPageName, string pLanguage, string pUserRole, string pWebparts, string pListTemplateName, string pSubscriptions)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("EventName", pEventName);
		dictionary.Add("SearchTerm", pSearchTerm);
		dictionary.Add("SelectedTitle", pSelectedTitle);
		dictionary.Add("SelectedUrl", pSelectedUrl);
		dictionary.Add("ProductVersion", pProductVersion);
		dictionary.Add("SiteTemplate", pSiteTemplate);
		dictionary.Add("PageName", pPageName);
		dictionary.Add("Language", pLanguage);
		dictionary.Add("UserRole", pUserRole);
		dictionary.Add("Webparts", pWebparts);
		dictionary.Add("ListTemplateName", pListTemplateName);
		dictionary.Add("Subscriptions", pSubscriptions);
		SPSimpleUsageEventLog.WriteLog("HelpPanelUsage", dictionary);
	}
}
