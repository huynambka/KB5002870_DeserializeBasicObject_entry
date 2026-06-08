using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.WebServices;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ComponentRibbonHelper : WebControl
{
	[DataContract]
	internal class PageFieldsGalleryButtonInfo
	{
		[DataMember]
		internal string buttonLabelText;
	}

	[DataContract]
	internal class PageFieldsGalleryButtonList
	{
		[DataMember]
		internal List<PageFieldsGalleryButtonInfo> buttonInfoList = new List<PageFieldsGalleryButtonInfo>();
	}

	[DataContract]
	internal class WebPartsGalleryButtonInfo
	{
		[DataMember]
		internal string buttonLabelText;

		[DataMember]
		internal string buttonValue;

		[DataMember]
		internal string buttonGroupName;

		[DataMember]
		internal string buttonIcon;
	}

	[DataContract]
	internal class SiteElementsGalleryButtonInfo
	{
		[DataMember]
		internal string buttonLabelText;

		[DataMember]
		internal string buttonValue;
	}

	[DataContract]
	internal class WebPartsGalleryButtonList
	{
		[DataMember]
		internal List<WebPartsGalleryButtonInfo> buttonInfoList = new List<WebPartsGalleryButtonInfo>();
	}

	[DataContract]
	internal class SiteElementsGalleryButtonList
	{
		[DataMember]
		internal List<SiteElementsGalleryButtonInfo> buttonInfoList = new List<SiteElementsGalleryButtonInfo>();
	}

	private const string RibbonDesignTabId = "Ribbon.HtmlDesignTab";

	private const string RibbonDisplayTemplatesDesignTabId = "Ribbon.HtmlDisplayTemplatesTab";

	private static string designScriptLoadingScript;

	private static string designScriptLoadingScriptKey = "DesignScriptLoadingScriptKey";

	private static string DesignScriptLoadingScript
	{
		get
		{
			if (designScriptLoadingScript == null)
			{
				string scriptInfoList = "\r\n[['SP.js', 'SP', true],\r\n ['SP.Ribbon.js', 'SP.Ribbon', true],\r\n ['SP.UI.Rte.js', 'SP.UI.RTE', true],\r\n ['SP.Publishing.Resources.resx', 'SP.Publishing.Resources', false],\r\n ['SP.UI.Pub.HtmlDesign.js', 'Pub.HtmlDesign', true]]";
				designScriptLoadingScript = PublishingRibbon.GetScriptLoadingScriptCode("EnsureDesignScripts", scriptInfoList, "PublishingRibbonUpdateRibbon");
			}
			return designScriptLoadingScript;
		}
	}

	private void MakeRibbonVisible()
	{
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.HtmlDesignTab");
			((Ribbon)(object)current).SetInitialTabId("Ribbon.HtmlDesignTab", "WSSPageStateVisibilityContext");
			((Ribbon)(object)current).Minimized = false;
			((Ribbon)(object)current).ServerRendered = true;
			((Control)(object)current).Visible = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		MakeRibbonVisible();
	}

	private static WebPartsGalleryButtonList GetWebPartsGalleryButtonList()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		SPWeb web = SPContext.Current.Web;
		SPList catalog = web.GetCatalog((SPListTemplateType)113);
		SPQuery val = new SPQuery();
		val.RowLimit = 0u;
		val.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='Title'/><FieldRef Name='WebPartPartImageLarge'/><FieldRef Name='{0}'/>", new object[1] { "Group" });
		val.Query = string.Format(CultureInfo.InvariantCulture, "<Where><And><Neq><FieldRef Name='{0}'/><Value Type='Text'>{1}</Value></Neq><Neq><FieldRef Name='{0}'/><Value Type='Text'>{2}</Value></Neq></And></Where><OrderBy><FieldRef Name='{0}'/></OrderBy>", new object[3] { "Group", "$Resources:core,AuthoringWebPartGroup;", "$Resources:core,ContentRollupWebPartGroup;" });
		SPListItemCollection items = catalog.GetItems(val);
		WebPartsGalleryButtonList webPartsGalleryButtonList = new WebPartsGalleryButtonList();
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val2 = item;
			WebPartsGalleryButtonInfo webPartsGalleryButtonInfo = new WebPartsGalleryButtonInfo();
			string text = ((SPItem)val2)["Group"] as string;
			if (text == null)
			{
				text = string.Empty;
			}
			string title = val2.Title;
			webPartsGalleryButtonInfo.buttonGroupName = Resources.GetStringExViaSPUtility(text);
			webPartsGalleryButtonInfo.buttonLabelText = Resources.GetStringExViaSPUtility(title);
			webPartsGalleryButtonInfo.buttonValue = val2.Url;
			webPartsGalleryButtonInfo.buttonIcon = (string)((SPItem)val2)["WebPartPartImageLarge"];
			webPartsGalleryButtonList.buttonInfoList.Add(webPartsGalleryButtonInfo);
		}
		return webPartsGalleryButtonList;
	}

	private static SiteElementsGalleryButtonList GetSiteElementGalleryButtonList()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		SiteElementsGalleryButtonList siteElementsGalleryButtonList = new SiteElementsGalleryButtonList();
		if (!CommonUtilities.TryGetListByUrl(SPContext.Current.Web, "Site Elements", out var list))
		{
			ULS.SendTraceTag(2373842u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Snippets Gallery - Site elements list could not be found");
			return siteElementsGalleryButtonList;
		}
		SPQuery val = new SPQuery();
		val.Query = "<FieldRef Name='Title'/>";
		val.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef ID='{0}'/><FieldRef ID='{1}'/>", new object[2]
		{
			SPBuiltInFieldId.Title,
			FieldId.SBWSiteElementDisplayName
		});
		val.ViewFieldsOnly = true;
		val.RowLimit = 0u;
		SPListItemCollection items = list.GetItems(val);
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val2 = item;
			SiteElementsGalleryButtonInfo siteElementsGalleryButtonInfo = new SiteElementsGalleryButtonInfo();
			siteElementsGalleryButtonInfo.buttonLabelText = (string)val2[FieldId.SBWSiteElementDisplayName];
			siteElementsGalleryButtonInfo.buttonValue = (string)val2[SPBuiltInFieldId.Title];
			siteElementsGalleryButtonList.buttonInfoList.Add(siteElementsGalleryButtonInfo);
		}
		return siteElementsGalleryButtonList;
	}

	internal unsafe static PageFieldsGalleryButtonList GetPageFieldsGalleryButtonListForContentTypeId(SPContentTypeId contentTypeId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(contentTypeId, "contentTypeId");
		PageFieldsGalleryButtonList pageFieldsGalleryButtonList = new PageFieldsGalleryButtonList();
		SPWeb web = SPContext.Current.Web;
		SPContentTypeCollection contentTypes = web.ContentTypes;
		if (contentTypes == null)
		{
			ULS.SendTraceTag(262402u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ComponentConfigureControls: Failed to fetch the content types from the root web of the current SPSite.");
			throw new SPException(Resources.GetString("HtmlDesignFailedToFetchContentTypesFromRootWebError"));
		}
		SPContentType val = contentTypes[contentTypeId];
		if (val == null)
		{
			ULS.SendTraceTag(262403u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ComponentConfigureControls: The content type with Id={0} does not exist in the list of content types.", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString());
			throw new SPException(Resources.GetFormattedString("HtmlDesignContentTypeDoesNotExistError", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString()));
		}
		ArrayList arrayList = SharepointPublishingToolboxService.FilterOutPageFields(val, contentTypes);
		if (arrayList != null)
		{
			foreach (SPField item in arrayList)
			{
				SPField val2 = item;
				if (!val2.Hidden)
				{
					PageFieldsGalleryButtonInfo pageFieldsGalleryButtonInfo = new PageFieldsGalleryButtonInfo();
					string buttonLabelText = ((val2.TitleResource != null) ? val2.TitleResource.GetValueForUICulture(web.UICulture) : val2.Title);
					pageFieldsGalleryButtonInfo.buttonLabelText = buttonLabelText;
					pageFieldsGalleryButtonList.buttonInfoList.Add(pageFieldsGalleryButtonInfo);
				}
			}
		}
		return pageFieldsGalleryButtonList;
	}

	private static WebPartsGalleryButtonList GetWebPartsGalleryButtonListForGroupName(string groupName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		SPWeb web = SPContext.Current.Web;
		SPList catalog = web.GetCatalog((SPListTemplateType)113);
		SPQuery val = new SPQuery();
		val.RowLimit = 0u;
		val.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='Title'/><FieldRef Name='WebPartPartImageLarge'/><FieldRef Name='{0}'/>", new object[1] { "Group" });
		val.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name='{0}'/><Value Type='Text'>{1}</Value></Eq></Where><OrderBy><FieldRef Name='Title'/></OrderBy>", new object[2] { "Group", groupName });
		SPListItemCollection items = catalog.GetItems(val);
		WebPartsGalleryButtonList webPartsGalleryButtonList = new WebPartsGalleryButtonList();
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val2 = item;
			WebPartsGalleryButtonInfo webPartsGalleryButtonInfo = new WebPartsGalleryButtonInfo();
			webPartsGalleryButtonInfo.buttonLabelText = Resources.GetStringExViaSPUtility(val2.Title);
			webPartsGalleryButtonInfo.buttonValue = val2.Url;
			webPartsGalleryButtonInfo.buttonIcon = (string)((SPItem)val2)["WebPartPartImageLarge"];
			webPartsGalleryButtonList.buttonInfoList.Add(webPartsGalleryButtonInfo);
		}
		return webPartsGalleryButtonList;
	}

	internal static ContentTypeIdFieldValue GetContentTypeFieldValue(string pathToPageLayout)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		ContentTypeIdFieldValue contentTypeIdFieldValue = null;
		SPWeb web = SPContext.Current.Web;
		SPListItem val = null;
		try
		{
			val = web.GetListItem(pathToPageLayout);
		}
		catch
		{
			ULS.SendTraceTag(262404u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ComponentConfigureControls: The page {0} does not exist in the web {1}.", pathToPageLayout, web.Url);
			throw new SPException(Resources.GetFormattedString("HtmlDesignPageDoesNotExistInWebError", pathToPageLayout, web.Url));
		}
		try
		{
			return (ContentTypeIdFieldValue)val[FieldId.AssociatedContentType];
		}
		catch
		{
			ULS.SendTraceTag(262405u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ComponentConfigureControls: The field {0} does not exist in the list item {1}.", FieldId.AssociatedContentType, val.Url);
			throw new SPException(Resources.GetFormattedString("HtmlDesignAssociatedContentTypeFieldDoesNotExistError", FieldId.AssociatedContentType, val.Url));
		}
	}

	internal static bool IsPageLayout(string pathToPageLayout, out ContentTypeIdFieldValue associatedContentTypeFieldValue)
	{
		associatedContentTypeFieldValue = null;
		if (!string.IsNullOrEmpty(pathToPageLayout))
		{
			associatedContentTypeFieldValue = GetContentTypeFieldValue(pathToPageLayout);
		}
		if (associatedContentTypeFieldValue != null)
		{
			return !associatedContentTypeFieldValue.IsEmpty;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		base.OnPreRender(e);
		RegisterHtmlDesignerClientScript(Page);
		if (IsPageLayout(Page.Request.QueryString["Url"], out var associatedContentTypeFieldValue))
		{
			SPRibbon current = SPRibbon.GetCurrent(Page);
			if (current != null)
			{
				((Ribbon)(object)current).TrimById("Ribbon.HtmlDesignTab.Containers.CPH");
				((Ribbon)(object)current).TrimById("Ribbon.HtmlDesignTab.Brand");
				((Ribbon)(object)current).TrimById("Ribbon.HtmlDesignTab.Navigation");
				((Ribbon)(object)current).TrimById("Ribbon.HtmlDesignTab.Administration");
			}
			PageFieldsGalleryButtonList pageFieldsGalleryButtonListForContentTypeId = GetPageFieldsGalleryButtonListForContentTypeId(associatedContentTypeFieldValue.Id);
			PageFieldsGalleryButtonList pageFieldsGalleryButtonListForContentTypeId2 = GetPageFieldsGalleryButtonListForContentTypeId(ContentTypeId.Page);
			pageFieldsGalleryButtonListForContentTypeId.OutputJson(Page, "contenttypebuttonlist");
			pageFieldsGalleryButtonListForContentTypeId2.OutputJson(Page, "pagecontenttypebuttonlist");
		}
		else
		{
			SPRibbon current2 = SPRibbon.GetCurrent(Page);
			if (current2 != null)
			{
				((Ribbon)(object)current2).TrimById("Ribbon.HtmlDesignTab.PageFields");
				((Ribbon)(object)current2).TrimById("Ribbon.HtmlDesignTab.Containers.WebPartZone");
			}
		}
		WebPartsGalleryButtonList webPartsGalleryButtonListForGroupName = GetWebPartsGalleryButtonListForGroupName("$Resources:core,AuthoringWebPartGroup;");
		webPartsGalleryButtonListForGroupName.OutputJson(Page, "mediaandcontentbuttonlist");
		WebPartsGalleryButtonList webPartsGalleryButtonListForGroupName2 = GetWebPartsGalleryButtonListForGroupName("$Resources:core,ContentRollupWebPartGroup;");
		webPartsGalleryButtonListForGroupName2.OutputJson(Page, "contentrollupbuttonlist");
		WebPartsGalleryButtonList webPartsGalleryButtonList = GetWebPartsGalleryButtonList();
		webPartsGalleryButtonList.OutputJson(Page, "webpartsgallerybuttonlist");
		SiteElementsGalleryButtonList siteElementGalleryButtonList = GetSiteElementGalleryButtonList();
		siteElementGalleryButtonList.OutputJson(Page, "siteelementbuttonlist");
	}

	internal static void RegisterHtmlDesignerClientScript(Page page)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		dictionary.Add("SP.Ribbon.js", value: false);
		dictionary.Add("SP.UI.Rte.js", value: false);
		dictionary.Add("SP.Publishing.Resources.resx", value: false);
		dictionary.Add("SP.UI.Pub.HtmlDesign.js", value: false);
		Dictionary<string, bool> scriptList = dictionary;
		PublishingRibbon.RegisterScriptListEnsuringFunction(page);
		PublishingRibbon.RegisterFilesOnDemand(page, typeof(ComponentRibbonHelper), scriptList, designScriptLoadingScriptKey, DesignScriptLoadingScript);
	}
}
