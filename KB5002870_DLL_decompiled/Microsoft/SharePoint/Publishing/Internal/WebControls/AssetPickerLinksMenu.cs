using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AssetPickerLinksMenu : WebControl, IPostBackEventHandler
{
	public delegate void GoToEventHandler(object sender, SMGoToEventArgs e);

	private const string PublishedLinksId = "AssetPickerPublishedLinks";

	private const string PublishedLinksTemplateId = "AssetPickerPublishedLinksTemplate";

	internal const string HomeLinksQP = "hlks";

	internal const string PublishedLinksQP = "plks";

	private const string HomeLinksKey = "APD_HomeLinksKey";

	private ObjectSerializer currentObject;

	private string locationUrl;

	private Menu allLinksMenu;

	private MenuTemplate menuTemplate;

	private static readonly object EventGoTo = new object();

	internal Dictionary<string, string> HomeLinks
	{
		get
		{
			return ViewState["APD_HomeLinksKey"] as Dictionary<string, string>;
		}
		set
		{
			ViewState["APD_HomeLinksKey"] = value;
		}
	}

	internal ObjectSerializer CurrentObject => currentObject;

	public string LocationUrl
	{
		get
		{
			return locationUrl;
		}
		set
		{
			locationUrl = value;
		}
	}

	public event GoToEventHandler GoTo
	{
		add
		{
			base.Events.AddHandler(EventGoTo, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventGoTo, value);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Page != null && HomeLinks == null && !string.IsNullOrEmpty(Page.Request.QueryString["hlks"]))
		{
			HomeLinks = AssetPickerHelpers.GetLinksFromBase64(Page.Request.QueryString["hlks"]);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		SetupMenuItems();
	}

	internal void SetupMenuItems()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		menuTemplate = new MenuTemplate();
		((Control)(object)menuTemplate).ID = CommonUtilities.GetUniqueControlId("AssetPickerPublishedLinksTemplate");
		Controls.Add((Control)(object)menuTemplate);
		allLinksMenu = new Menu();
		allLinksMenu.UseMaximumWidth = true;
		allLinksMenu.Text = Resources.GetString("AssetPickerLinksMenuTitle");
		string uniqueControlId = CommonUtilities.GetUniqueControlId("AssetPickerPublishedLinks");
		allLinksMenu.ClientIdOverride = uniqueControlId;
		allLinksMenu.AlignmentElementOverrideClientId = uniqueControlId + "_t";
		allLinksMenu.Template = menuTemplate;
		Controls.Add((Control)(object)allLinksMenu);
		if (HomeLinks == null)
		{
			HomeLinks = AssetPickerHelpers.GetDefaultSiteCollectionLinks(null);
		}
		AddMenuItemsFromLinksList(HomeLinks, isPublishedLink: false);
		allLinksMenu.MenuFormat = (MenuFormat)2;
		AssetPickerHelpers.CommonStyleMenu(allLinksMenu);
		if (HomeLinks.Count > 0)
		{
			base.Attributes["data-hasLinks"] = true.ToString();
		}
		if (!SPUtility.IsCompatibilityLevel15Up && HomeLinks.Count != 0 && Parent != null && Parent.Parent != null && Parent.Parent is TableCell tableCell)
		{
			tableCell.Style.Add(HtmlTextWriterStyle.PaddingLeft, "15px");
		}
		allLinksMenu.InitializeControlIds(NamingContainer);
	}

	private void AddMenuItemsFromLinksList(Dictionary<string, string> linksList, bool isPublishedLink)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		foreach (string key in linksList.Keys)
		{
			string text = linksList[key];
			string uniqueControlId = CommonUtilities.GetUniqueControlId(isPublishedLink ? "AssetPickerPublishedLinks" : "defaultLinks");
			MenuItemTemplate val = new MenuItemTemplate(text);
			val.ClientOnClickScript = "APD_RemoveFormQP('RootFolder'); ";
			val.ClientOnClickScript += "APD_RemoveFormQP('FolderCTID'); ";
			val.ClientOnClickScript = val.ClientOnClickScript + "APD_AddFormQP('AssetUrl','" + SPHttpUtility.EcmaScriptStringLiteralEncode(key) + "'); ";
			val.ClientOnClickScript = val.ClientOnClickScript + Page.ClientScript.GetPostBackEventReference(this, key) + ";";
			((Control)(object)val).ID = uniqueControlId;
			val.ImageUrl = SiteAdminUrls.GetLayoutsFileUrl(isPublishedLink ? "IMAGES/APImageLib.gif" : "IMAGES/itdl.png", localized: false, relativeToCurrentWeb: false);
			((Control)(object)menuTemplate).Controls.Add((Control)(object)val);
		}
	}

	internal void SetCurrentObject(ObjectSerializer newCurrentObject)
	{
		if (newCurrentObject != null)
		{
			string text = (LocationUrl = SmtUrlGenerator.GetNavLink(newCurrentObject));
			ULS.SendTraceTag(2020568682u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerLinksMenu - Setting current object for Link to: {0} [{1}]", newCurrentObject.Id, text);
			currentObject = newCurrentObject;
		}
	}

	internal static List<string> GetSuggestedContentBrowserLocations(Page page)
	{
		Dictionary<string, string> dictionary = null;
		if (page != null)
		{
			if (!string.IsNullOrEmpty(page.Request.QueryString["hlks"]))
			{
				dictionary = AssetPickerHelpers.GetLinksFromBase64(page.Request.QueryString["hlks"]);
			}
			if (dictionary == null)
			{
				dictionary = AssetPickerHelpers.GetDefaultSiteCollectionLinks(null);
			}
			if (dictionary != null)
			{
				return dictionary.Keys.ToList();
			}
		}
		return null;
	}

	private void raiseGoTo(SMGoToEventArgs e)
	{
		((GoToEventHandler)base.Events[EventGoTo])?.Invoke(this, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		SetCurrentObject(GoToLocationUrl.GetObjectFromUrl(eventArgument));
		if (currentObject != null)
		{
			SMGoToEventArgs e = new SMGoToEventArgs(CurrentObject.Id);
			e.TargetUrl = eventArgument;
			raiseGoTo(e);
			ULS.SendTraceTag(2020568683u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerLinksMenu - RaisePostBackEvent objectified link '{0}' to '{1}'", eventArgument, CurrentObject.Id);
		}
		else
		{
			ULS.SendTraceTag(2020568685u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "AssetPickerLinksMenu - RaisePostBackEvent could not objectify for the Site Collection or Published link: {0}", eventArgument);
			SMGoToEventArgs e2 = new SMGoToEventArgs(string.Empty);
			e2.TargetUrl = eventArgument;
			raiseGoTo(e2);
		}
	}
}
