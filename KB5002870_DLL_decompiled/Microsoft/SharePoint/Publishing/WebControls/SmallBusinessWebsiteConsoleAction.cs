using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SmallBusinessWebsiteConsoleAction : ConsoleAction
{
	private const string DoVersionRevertFieldName = "sbwDoVersionRevertState";

	internal const string DesignTabId = "Ribbon.DesignTab";

	internal const string BingMapTabId = "Ribbon.EditingTools.CPInsert.Media.Map";

	private static readonly string[] TrimmedIds = new string[37]
	{
		"Ribbon.WikiPageTab.LibrarySettings.LibSettings", "Ribbon.WikiPageTab.LibrarySettings.LibraryPermissions", "Ribbon.WikiPageTab.Manage.Permissions", "Ribbon.WikiPageTab.Manage.EditPageUrls", "Ribbon.WikiPageTab.EditAndCheckout.Checkout", "Ribbon.WikiPageTab.EditAndCheckout.SaveEdit.Menu.EditInDesigner.Edit", "Ribbon.WikiPageTab.PubPageActions.ConvertToTopicPage", "Ribbon.WikiPageTab.PubPageActions.PreviewMenu", "Ribbon.WikiPageTab.PubPageActions.CheckForDraft", "Ribbon.WikiPageTab.PubPageActions.SetHomePage",
		"Ribbon.WikiPageTab.PubPageActions.IncomingLinks", "Ribbon.WikiPageTab.Share", "Ribbon.EditingTools.CPEditTab.EditAndCheckout.Checkout", "Ribbon.EditingTools.CPEditTab.EditAndCheckout.SaveEdit.Menu.EditInDesigner.Edit", "Ribbon.Documents.EditCheckout.CheckOut", "Ribbon.Documents.EditCheckout.CheckIn", "Ribbon.Documents.EditCheckout.DiscardCheckOut", "Ribbon.Documents.Manage.ManagePermissions", "Ribbon.Documents.Copies.SendTo", "Ribbon.Documents.Workflow.ViewWorkflows",
		"Ribbon.Documents.Workflow.Moderate", "Ribbon.Documents.Workflow.CancelApproval", "Ribbon.Documents.Translation", "Ribbon.Documents.TagsAndNotes", "Ribbon.Library.CustomViews", "Ribbon.Library.Actions", "Ribbon.Library.CustomizeLibrary", "Ribbon.Library.Settings.LibraryPermissions", "Ribbon.Library.Settings.ManageWorkflows", "Ribbon.Library.Translation",
		"Ribbon.PublishTab", "Ribbon.List.Actions.ConnectToClient", "Ribbon.List.Actions.ExportToProject", "Ribbon.List.Actions.OpenWithAccess", "Ribbon.List.Settings.ListPermissions", "Ribbon.List.Settings.ManageWorkflows", "Ribbon.List.CustomizeList"
	};

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	internal static string DoVersionRevertFieldValue
	{
		get
		{
			if (HttpContext.Current != null)
			{
				return HttpContext.Current.Request.Form["sbwDoVersionRevertState"] ?? string.Empty;
			}
			return string.Empty;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void ConfigureRibbon()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null || !((Ribbon)(object)current).CommandUIVisible)
		{
			ULS.SendTraceTag(1360224u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SmallBusinessWebsiteConsoleAction: Skipping ribbon configuration because SPRibbon.GetCurrent returned null or SPRibbon.CommandUIVisible returned false.");
			return;
		}
		ULS.SendTraceTag(1980613u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SmallBusinessWebsiteConsoleAction: Configure ribbon.");
		string[] trimmedIds = TrimmedIds;
		foreach (string trimmedId in trimmedIds)
		{
			((Ribbon)(object)current).TrimById(trimmedId);
		}
		SPList list = SPContext.Current.List;
		if (list != null && !list.EnableMinorVersions)
		{
			((Ribbon)(object)current).TrimById("Ribbon.WikiPageTab.Manage.VersionRevert");
			((Ribbon)(object)current).TrimById("Ribbon.WikiPageTab.PublishingGroup");
		}
		SPControlMode formMode;
		if (((Ribbon)(object)current).IsTabAvailable("Ribbon.WikiPageTab") && (int)(formMode = SPContext.Current.FormContext.FormMode) != 2 && (int)formMode != 3 && ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions(CommonUtilities.DesignerRequiredRightsMask))
		{
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.DesignTab");
		}
		if (((Ribbon)(object)current).IsTabAvailable("Ribbon.WikiPageTab") && ((int)(formMode = SPContext.Current.FormContext.FormMode) == 2 || (int)formMode == 3))
		{
			if (SPContext.Current.Web.CurrentUser != null)
			{
				ConfigureMap(current);
			}
			else
			{
				((Ribbon)(object)current).TrimById("Ribbon.EditingTools.CPInsert.Media.Map");
			}
		}
	}

	private void ConfigureMap(SPRibbon ribbon)
	{
		SPLanguageCollection clientLanguages = SPContext.Current.Web.CurrentUser.LanguageSettings.ClientLanguages;
		string name = Thread.CurrentThread.CurrentCulture.Name;
		string name2 = Thread.CurrentThread.CurrentUICulture.Name;
		if (SmallBusinessWebsiteFeature.IsGeospatialPlatformBlocked(name, clientLanguages))
		{
			((Ribbon)(object)ribbon).TrimById("Ribbon.EditingTools.CPInsert.Media.Map");
			return;
		}
		string regionFromCultureInfo = SmallBusinessWebsiteFeature.GetRegionFromCultureInfo(name2);
		string text = string.Format(CultureInfo.InvariantCulture, "var BingMapCurrenUitLanguage = '{0}', BingMapRegion='{1}';", new object[2] { name2, regionFromCultureInfo });
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "RegisterUserRegionInfo", text);
		}
	}

	private void ConfigureVersionRevert()
	{
		string text = ((ConsoleUtilities.ContextualListItemCached is ICachedPage { IsMajorVersion: false, HasMajorVersion: not false }) ? "true" : "false");
		string text2 = "var g_sbwIsVersionRevertButtonEnabled = " + text + ";";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), "isVersionRevertButtonEnabled"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "isVersionRevertButtonEnabled", text2);
		}
		string text3 = string.Format(CultureInfo.InvariantCulture, "function SetDoVersionRevert() {{\r\n                                    var doVersionRevert = document.getElementById('{0}');\r\n                                    if (doVersionRevert != null) \r\n                                        {{ doVersionRevert.value = '1'; }}\r\n                                }};", new object[1] { "sbwDoVersionRevertState" });
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), "setDoVersionRevert"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "setDoVersionRevert", text3);
		}
		SPPageContentManager.RegisterHiddenField((Control)this, "sbwDoVersionRevertState", "0");
	}

	private static void DoVersionRevert()
	{
		//IL_0093: Expected O, but got Unknown
		SPFile contextualFile = ConsoleUtilities.ContextualFile;
		int majorVersion = SPContext.Current.File.MajorVersion;
		int minorVersion = SPContext.Current.File.MinorVersion;
		if (majorVersion == 0 || minorVersion == 0)
		{
			ULS.SendTraceTag(2422750u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Tried to revert page with version {0}.{1}, which is not possible", majorVersion, minorVersion);
			return;
		}
		string text = majorVersion + ".0";
		try
		{
			contextualFile.Versions.RestoreByLabel(text);
			ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.AbsoluteUri, encodeUrl: false, endResponse: true);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2422751u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to revert page ({0}) to version {1} : {2}", contextualFile, text, ((Exception)(object)ex2).Message);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (DoVersionRevertFieldValue.Equals("1"))
		{
			DoVersionRevert();
		}
		base.OnInit(e);
	}

	private void NavBarHelpOverride()
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), "NavBarHelpOverride"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "NavBarHelpOverride", "var navBarHelpOverrideKey = \"SPOWebsite\";");
		}
	}

	private void RegisterFooterScript()
	{
		if (!SPPageContentManager.IsStartupScriptRegistered(Page, typeof(SmallBusinessWebsiteConsoleAction), "AdjustForFooterHeight"))
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(SmallBusinessWebsiteConsoleAction), "AdjustForFooterHeight", "(function (){\r\n\r\n\t\t\t\t\tif (document.getElementById('ms-belltown-table'))\r\n\t\t\t\t\t{\r\n\t\t\t\t\t    var footer = document.getElementById('footer');\r\n    \t\t\t\t\tvar content = document.querySelector('.contentwrapper');\r\n\r\n            \t\t\tif (footer && content) {\r\n\t\t\t\t\t\t\tcontent.style.marginBottom = footer.clientHeight + 'px';\r\n\t\t\t\t\t\t}\r\n\r\n\t\t\t\t\t} else if (document.all && document.querySelector && !document.addEventListener) \r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tvar titleRow = document.getElementById('titlerow');\r\n\t\t\t\t\t\tvar contentRow = document.getElementById('contentrow');\r\n\t\t\t\t\t\tvar footerRow = document.getElementById('DeltaPlaceHolderFooter');\r\n\r\n\t\t\t\t\t\tif (titleRow && contentRow && footerRow) {\r\n\t\t\t\t\t\t\ttitleRow.style.height = titleRow.clientHeight + 'px';\r\n\t\t\t\t\t\t\tcontentRow.style.height = 'auto';\r\n\t\t\t\t\t\t\tfooterRow.style.height = footerRow.clientHeight + 'px';\r\n\t\t\t\t\t\t};\r\n\t\t\t\t\t};\r\n\t\t\t\t\r\n\t\t\t\t}());");
		}
	}

	private void DisableBlogRibbonActions()
	{
		if (SPContext.Current.ListItem != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			PublishingPage publishingPage = new PublishingPage(SPContext.Current.ListItem);
			if (publishingPage.Url != null && (publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.BlogPageNameUppercase) || publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.PostPageNameUppercase) || publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.PostsPageNameUppercase) || publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.ArchivesPageNameUppercase)))
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(SmallBusinessWebsiteConsoleAction), "DisableSBWPageLayoutButtons", "window.disablePageLayoutActions=true;window.disableFriendlyUrlDeletion=true;");
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ConfigPublishingBlog();
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		NavBarHelpOverride();
		ConfigureRibbon();
		ConfigureVersionRevert();
		RegisterFooterScript();
		DisableBlogRibbonActions();
		CssRegistration.Register("sbw.css");
	}

	private void ConfigPublishingBlog()
	{
		if (SPContext.Current.ListItem == null)
		{
			return;
		}
		PublishingPage publishingPage = new PublishingPage(SPContext.Current.ListItem);
		if (publishingPage.Url == null)
		{
			return;
		}
		if (publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.BlogPageNameUppercase))
		{
			FixBlogServerSideUrlRendering();
		}
		else
		{
			if (!publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.PostPageNameUppercase) && !publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.PostsPageNameUppercase))
			{
				return;
			}
			HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(CommonUtilities.CurrentUri);
			HttpUrlQueryBuilder httpUrlQueryBuilder = new HttpUrlQueryBuilder(httpUrlBuilder.Query);
			string pairAndRemove = httpUrlQueryBuilder.GetPairAndRemove("UrlSuffix");
			if (string.IsNullOrEmpty(pairAndRemove))
			{
				return;
			}
			string[] array = pairAndRemove.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			if ((publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.PostPageNameUppercase) && array.Length == 0) || (publishingPage.Url.ToUpperInvariant().Contains(SmallBusinessWebsiteFeature.PostsPageNameUppercase) && array.Length < 2))
			{
				return;
			}
			string text = null;
			SPView val = null;
			CultureInfo culture = new CultureInfo(Convert.ToInt32(SPContext.Current.Web.Language));
			if (string.Equals(array[0], ServerResources.GetString(ResourceFileType.Satellite, "PublishingBlogCategoryText", culture), StringComparison.CurrentCultureIgnoreCase))
			{
				if (array.Length < 2 || !int.TryParse(array[1], out var result))
				{
					return;
				}
				text = string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef Name='PostCategory' LookupId='TRUE'/><Value Type='Integer'>{0}</Value></Eq>", new object[1] { result });
				val = GetBlogOutlineView("Category.aspx");
				string text2 = ServerResources.GetString(ResourceFileType.STSTemplate, "categories_schema_blg_title", culture);
				SPList val2 = SPContext.Current.Web.Lists[text2];
				if (val2 == null)
				{
					return;
				}
				SPListItem itemById = val2.GetItemById(result);
				if (itemById != null && itemById.DisplayName != null)
				{
					SPContext.Current.ListItemDisplayName = itemById.DisplayName;
				}
				string value = CommonUtilities.ConcatUrls(SPContext.Current.Web.Url, ServerResources.GetString(ResourceFileType.Satellite, "PublishingBlogBlogText", culture), pairAndRemove);
				HttpContext.Current.Items["CanonicalURLWithParameters"] = value;
			}
			else if (string.Equals(array[0], ServerResources.GetString(ResourceFileType.Satellite, "PublishingBlogDateText", culture), StringComparison.CurrentCultureIgnoreCase))
			{
				int result2 = 0;
				int result3 = 0;
				int result4 = 0;
				if (!int.TryParse(array[1], out result2))
				{
					result2 = 9998;
				}
				if (result2 < 1 || result2 > 9998)
				{
					result2 = 9998;
				}
				if (array.Length > 2 && int.TryParse(array[2], out result3) && (result3 < 1 || result3 > 12))
				{
					result2 = 9998;
					result3 = 0;
				}
				if (array.Length > 3 && int.TryParse(array[3], out result4))
				{
					if (result3 == 0)
					{
						result4 = 0;
					}
					else if (result4 < 1 || result4 > DateTime.DaysInMonth(result2, result3))
					{
						result2 = 9998;
						result3 = 0;
						result4 = 0;
					}
				}
				DateTime dateTime = new DateTime(result2, (result3 == 0) ? 1 : result3, (result4 == 0) ? 1 : result4, 0, 0, 0, new GregorianCalendar());
				DateTime dateTime2 = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
				DateTime dateTime3 = new DateTime(result2, (result3 == 0) ? 12 : result3, (result4 == 0) ? DateTime.DaysInMonth(result2, (result3 == 0) ? 12 : result3) : result4, 23, 59, 59, new GregorianCalendar());
				DateTime dateTime4 = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime3);
				text = string.Format(CultureInfo.InvariantCulture, "<And><And><Geq><FieldRef Name='PublishedDate'/><Value Type='DateTime' IncludeTimeValue='TRUE' StorageTZ='TRUE'>{0}</Value></Geq><Lt><FieldRef Name='PublishedDate'\r\n                            /><Value Type='DateTime' IncludeTimeValue='TRUE' StorageTZ='TRUE'>{1}</Value></Lt></And><Eq><FieldRef Name='_ModerationStatus' />\r\n                        <Value Type='ModStat'>0</Value></Eq></And>", new object[2]
				{
					SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime2),
					SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime4)
				});
				val = GetBlogOutlineView("Date.aspx");
				if (result3 == 0)
				{
					SPContext.Current.ListItemDisplayName = dateTime2.Year.ToString(CultureInfo.CurrentCulture);
				}
				else if (result4 == 0)
				{
					SPContext.Current.ListItemDisplayName = dateTime2.ToString(CultureInfo.CurrentCulture.DateTimeFormat.YearMonthPattern, CultureInfo.CurrentCulture);
				}
				else
				{
					SPContext.Current.ListItemDisplayName = dateTime2.ToString("d", CultureInfo.CurrentCulture);
				}
				string value2 = CommonUtilities.ConcatUrls(SPContext.Current.Web.Url, ServerResources.GetString(ResourceFileType.Satellite, "PublishingBlogBlogText", culture), pairAndRemove);
				HttpContext.Current.Items["CanonicalURLWithParameters"] = value2;
			}
			else
			{
				if (!int.TryParse(array[0], out var result5))
				{
					return;
				}
				text = string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef Name='ID'/><Value Type='ID'>{0}</Value></Eq>", new object[1] { result5 });
				string text3 = ServerResources.GetString(ResourceFileType.STSTemplate, "posts_schema_blg_title", culture);
				SPList val3 = SPContext.Current.Web.Lists[text3];
				if (val3 == null)
				{
					return;
				}
				SPListItem itemById2 = val3.GetItemById(result5);
				if (itemById2 != null && itemById2.DisplayName != null)
				{
					SPContext.Current.ListItemDisplayName = itemById2.DisplayName;
				}
				string value3 = CommonUtilities.ConcatUrls(SPContext.Current.Web.Url, ServerResources.GetString(ResourceFileType.Satellite, "PublishingBlogBlogText", culture), ServerResources.GetString(ResourceFileType.Satellite, "PublishingBlogPostText", culture), pairAndRemove);
				HttpContext.Current.Items["CanonicalURLWithParameters"] = value3;
			}
			Control control = FindXsltListViewWebPartRecursive(Page);
			XsltListViewWebPart val4 = (XsltListViewWebPart)(object)((control is XsltListViewWebPart) ? control : null);
			if (val4 != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				CommonUtilities.LoadXmlString(xmlDocument, (val != null) ? val.GetViewXml() : ((DataFormWebPart)val4).XmlDefinition);
				XmlElement xmlElement = xmlDocument["View"];
				XmlNode xmlNode = xmlElement.SelectSingleNode("//Query");
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("//Where");
				if (xmlNode2 == null)
				{
					xmlNode2 = xmlDocument.CreateElement("Where");
					xmlNode.AppendChild(xmlNode2);
				}
				xmlNode2.InnerXml = text;
				if (!val4.ClientRender)
				{
					((DataFormWebPart)val4).XslLink = SiteAdminUrls.GetLayoutsFileUrl("Xsl/PublishingBlog.xsl", localized: false, relativeToCurrentWeb: false);
				}
				((DataFormWebPart)val4).XmlDefinition = xmlDocument.InnerXml;
			}
		}
	}

	private static Control FindXsltListViewWebPartRecursive(Control control)
	{
		XsltListViewWebPart val = (XsltListViewWebPart)(object)((control is XsltListViewWebPart) ? control : null);
		if (val != null && !string.IsNullOrEmpty(((DataFormWebPart)val).XmlDefinition) && ((DataFormWebPart)val).XmlDefinition.Contains("CategoryWithLink"))
		{
			return control;
		}
		foreach (Control control4 in control.Controls)
		{
			Control control3 = FindXsltListViewWebPartRecursive(control4);
			if (control3 != null)
			{
				return control3;
			}
		}
		return null;
	}

	private static SPView GetBlogOutlineView(string viewPageName)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		CultureInfo culture = new CultureInfo(Convert.ToInt32(SPContext.Current.Web.Language));
		string text = ServerResources.GetString(ResourceFileType.STSTemplate, "posts_schema_blg_title", culture);
		SPList val = SPContext.Current.Web.Lists[text];
		if (val == null)
		{
			return null;
		}
		foreach (SPView item in (SPBaseCollection)val.Views)
		{
			SPView val2 = item;
			if (!string.IsNullOrEmpty(val2.Url) && val2.Url.Contains(viewPageName))
			{
				return val2;
			}
		}
		return null;
	}

	private void FixBlogServerSideUrlRendering()
	{
		Control control = FindXsltListViewWebPartRecursive(Page);
		XsltListViewWebPart val = (XsltListViewWebPart)(object)((control is XsltListViewWebPart) ? control : null);
		if (val != null && !val.ClientRender)
		{
			((DataFormWebPart)val).XslLink = SiteAdminUrls.GetLayoutsFileUrl("Xsl/PublishingBlog.xsl", localized: false, relativeToCurrentWeb: false);
		}
	}
}
