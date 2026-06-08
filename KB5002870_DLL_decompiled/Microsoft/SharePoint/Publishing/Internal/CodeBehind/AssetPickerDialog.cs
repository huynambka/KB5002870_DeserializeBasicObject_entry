using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal.States;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class AssetPickerDialog : LayoutsPageBase, IPostBackEventHandler
{
	internal const string APDRemotePicker = "AssetPortalBrowser.aspx";

	internal const string APDRemoteQPName = "APRemoteUrl";

	internal const string APDAssetUrlQPName = "AssetUrl";

	internal const string APDAssetViewQPName = "AssetView";

	internal const string APDListIdQPName = "List";

	internal const string APDWebIdQPName = "MDWeb";

	internal const string APDFileExtQPName = "APDExts";

	internal const string APDRootFolderQPName = "RootFolder";

	internal const string APDFolderCTIDQPName = "FolderCTID";

	internal const string APDIsNewWindowName = "APIsNewWindow";

	internal const string APDReturnItemFields = "ReturnItemFields";

	internal const string APDLastFailedUrl = "FailUrl";

	internal const string APDLastRedirUrl = "RedirUrl";

	internal const string APDAssetType = "AssetType";

	internal const string APDIsDialog = "IsDlg";

	internal const string APDXDomainUrl = "XDom1Url";

	internal const string APDXDomainText = "XDom2";

	internal const string APDXDomainListItemFields = "XDom3";

	internal const string Thumbs = "Thumbs";

	internal const string Details = "Details";

	private const string HtmlLineFeed = "<BR><BR>";

	protected const string AssetTypeImage = "Image";

	protected const string AssetTypeMedia = "Media";

	internal const string UrlKey = "url";

	internal const string MessKey = "message";

	internal const string AddNewItemLinkID = "AddNewItemLink";

	private const string AssetPickerXsl = "/_layouts/xsl/AssetPicker.xsl";

	private const string AssetPickerConfigLocation = "SharePoint/AssetPicker";

	private const string AssetPickerConfigReturnAbsoluteUrlKey = "returnAbsoluteUrl";

	private const SPBasePermissions RequiredRights = (SPBasePermissions)200737uL;

	private const SPBasePermissions EditRights = (SPBasePermissions)549756011007uL;

	private const string ThumbStyleKey = "APDThumbNailStyle";

	private const string ViewingModeKey = "APDViewMode";

	private const string MediaAssetsConfigLocation = "SharePoint/MediaAssets";

	private const string AssetPickerConfigValidImageExtensions = "imageFileExtensions";

	private const string AssetLastImageLocationKey = "__ImageAssetLastLocation";

	private const string AssetLastLocationKey = "__AssetLastLocation";

	private const string UploadButtonScriptTemplate = "var dOpt={{url: '{0}', args: null, dialogReturnValueCallback:RefreshPage, showMaximized:true, showClose:true, autoSize:false}}; SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() {{SP.UI.ModalDialog.showModalDialog(dOpt);}}); return false;";

	private const string PreviousListTemplateKey = "APDPrevLstTmplt";

	private static readonly string AssetPickerPageServerRelativeUrl = SiteAdminUrls.GetLayoutsFileUrl("AssetPortalBrowser.aspx", localized: false, relativeToCurrentWeb: false);

	private bool selectingImages;

	private static readonly bool ReturnAbsoluteUrl = IsConfiguredToReturnAbsoluteUrl();

	private List<SPView> xslviews;

	private bool isConfigured;

	private string referenceLoc;

	private SmtContextManager smtContextManager = new SmtContextManager();

	protected Toolbar toolbar1;

	protected PlaceHolder toolbarPlaceholder;

	private SMObjectList objectList1;

	private XsltListViewWebPart lvdfwp;

	private AssetPickerLinksMenu linksMenu;

	private bool locationIsConfigured;

	protected PlaceHolder dialogTitle;

	protected PlaceHolder errorMessagePlaceholder;

	protected Label errorMessage;

	protected HtmlImage titleImage;

	protected GoToLocationUrl assetGoToLocationUrl;

	protected Label currentContainerName;

	protected TextBox assetCurrentObjectUrlTextBox;

	private SPGridViewPager pager1;

	private bool isPublicSite;

	private bool openFilePublishDialog;

	private Control listViewWebPartToolbar;

	private static readonly HashSet<string> ValidImageExtensions = GetValidImageExtensionsOrDefault();

	private bool isListChangedOnPostBack;

	private static HashSet<SPListTemplateType> listTemplatesRequiringRedirect = new HashSet<SPListTemplateType>((IEnumerable<SPListTemplateType>)(object)new SPListTemplateType[1] { (SPListTemplateType)171 });

	private static string[] queryStringValuesToStatePersist = new string[12]
	{
		"AssetView", "FailUrl", "RedirUrl", "APDExts", "ReturnItemFields", "AssetType", "APRemoteUrl", "IsDlg", "APDPrevLstTmplt", "XDom1Url",
		"XDom2", "XDom3"
	};

	internal Toolbar Toolbar14 => toolbar1;

	internal string ListViewName
	{
		get
		{
			string stateValue = GetStateValue("AssetView");
			if (!string.IsNullOrEmpty(stateValue))
			{
				return stateValue;
			}
			return ObjectList1.ListViewName;
		}
		set
		{
			if (ObjectList1 != null)
			{
				ObjectList1.ListViewName = value;
			}
			SetStateValue("AssetView", value);
			ULS.SendTraceTag(845509493u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPicker.ListViewName - set to: '{0}'", value);
		}
	}

	internal string ThumbNailStyle
	{
		get
		{
			string text = ((Control)(object)this).ViewState["APDThumbNailStyle"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return "medium";
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(845509495u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPicker.ThumbNailStyle - Set to: '{0}'", value);
				((Control)(object)this).ViewState["APDThumbNailStyle"] = value;
				if (((Control)(object)this).Page != null)
				{
					SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "APDThumbNailStyle", SPHttpUtility.HtmlEncode(value));
				}
			}
		}
	}

	internal string ViewingMode
	{
		get
		{
			string text = ((Control)(object)this).ViewState["APDViewMode"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return "Thumbs";
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(845509496u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPicker.ViewingMode - Set to: '{0}'", value);
				((Control)(object)this).ViewState["APDViewMode"] = value;
			}
		}
	}

	protected SMObjectList ObjectList1
	{
		get
		{
			return objectList1;
		}
		set
		{
			objectList1 = value;
		}
	}

	protected XsltListViewWebPart XsltListView
	{
		get
		{
			if (lvdfwp == null)
			{
				Control control = CommonUtilities.FindControlByWalking(ObjectList1.NamingContainer, "XslListViewWebPart");
				XsltListViewWebPart val = null;
				if (control != null)
				{
					val = (XsltListViewWebPart)(object)((control is XsltListViewWebPart) ? control : null);
				}
				if (val == null)
				{
					throw new InvalidDataException(Resources.GetString("AssetPickerXslLVWPNotFound"));
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListViewFilePickerMode))
				{
					val.IsFilePickerMode = true;
				}
				lvdfwp = val;
			}
			return lvdfwp;
		}
	}

	protected AssetPickerLinksMenu LinksMenu
	{
		get
		{
			return linksMenu;
		}
		set
		{
			linksMenu = value;
		}
	}

	internal bool LocationIsConfigured
	{
		get
		{
			return locationIsConfigured;
		}
		set
		{
			locationIsConfigured = value;
		}
	}

	protected SPGridViewPager GridViewPager1
	{
		get
		{
			return pager1;
		}
		set
		{
			pager1 = value;
		}
	}

	internal List<string> FileExtensions
	{
		get
		{
			List<string> list = GetListFromString(GetStateValue("APDExts"));
			if (list == null || list.Count == 0)
			{
				if (list == null)
				{
					list = new List<string>();
				}
				string assetTypeToBeSelected;
				if ((assetTypeToBeSelected = AssetTypeToBeSelected) != null && assetTypeToBeSelected == "Image")
				{
					foreach (string validImageExtension in ValidImageExtensions)
					{
						list.Add(validImageExtension);
					}
					SetStateValue("APDExts", GetListAsString(list));
				}
			}
			return list;
		}
		set
		{
			SetStateValue("APDExts", GetListAsString(value));
		}
	}

	internal List<string> ReturnItemFields
	{
		get
		{
			return GetListFromString(GetStateValue("ReturnItemFields"));
		}
		set
		{
			SetStateValue("ReturnItemFields", GetListAsString(value));
		}
	}

	private string InitialHost
	{
		get
		{
			return GetStateValue("APRemoteUrl");
		}
		set
		{
			SetStateValue("APRemoteUrl", value);
		}
	}

	protected Control XsltListViewToolbar
	{
		get
		{
			if (listViewWebPartToolbar == null)
			{
				foreach (Control control in ((Control)(object)XsltListView).Controls)
				{
					if (control.GetType() == typeof(ViewToolBar))
					{
						listViewWebPartToolbar = control;
						break;
					}
				}
			}
			return listViewWebPartToolbar;
		}
	}

	private bool IsNewWindowOpened => !string.IsNullOrEmpty(((Page)this).Request.QueryString["APIsNewWindow"]);

	private string LastFailedInputUrl
	{
		get
		{
			return GetStateValue("FailUrl");
		}
		set
		{
			SetStateValue("FailUrl", value);
		}
	}

	private string LastFailedRedirectUrl
	{
		get
		{
			return GetStateValue("RedirUrl");
		}
		set
		{
			SetStateValue("RedirUrl", value);
		}
	}

	protected string AssetTypeToBeSelected
	{
		get
		{
			return GetStateValue("AssetType");
		}
		set
		{
			SetStateValue("AssetType", value);
		}
	}

	private ObjectSerializer CurrentObjectSerializer
	{
		get
		{
			if (!string.IsNullOrEmpty(objectList1.SmtContext))
			{
				return ObjectSerializer.GetObjectSerializer(objectList1.SmtContext);
			}
			return null;
		}
	}

	protected SPView View { get; set; }

	protected bool SetDefaultLocationForImagesOrMedia
	{
		get
		{
			if (!"Image".Equals(AssetTypeToBeSelected, StringComparison.OrdinalIgnoreCase))
			{
				return "Media".Equals(AssetTypeToBeSelected, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	private string referenceLocation
	{
		get
		{
			if (!string.IsNullOrEmpty(referenceLoc))
			{
				return referenceLoc;
			}
			return ObjectList1.SmtContext;
		}
		set
		{
			if (string.IsNullOrEmpty(InitialHost))
			{
				referenceLoc = value;
			}
			else
			{
				referenceLoc = InitialHost;
			}
		}
	}

	protected string StateValuesQueryStringSegment => GetStateValuesQueryStringSegment(includeUrls: true);

	protected string AdditionalQueryString => GetStateValuesQueryStringSegment(includeUrls: false);

	private bool IsReturningSelectedValue { get; set; }

	protected bool InitializeAssetPickerElementsOnLoad
	{
		get
		{
			if (!IsReturningSelectedValue)
			{
				return ObjectList1.Visible;
			}
			return true;
		}
	}

	private SPListTemplateType PreviousListTemplate
	{
		get
		{
			if (!string.IsNullOrEmpty(GetStateValue("APDPrevLstTmplt")) && int.TryParse(((Control)(object)this).ViewState["APDPrevLstTmplt"] as string, out var result))
			{
				return (SPListTemplateType)result;
			}
			return (SPListTemplateType)0;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Expected I4, but got Unknown
			SetStateValue("APDPrevLstTmplt", ((int)value).ToString(CultureInfo.InvariantCulture));
		}
	}

	private AssetPickerDialogReturnValue CrossDomainReturnValue
	{
		get
		{
			AssetPickerDialogReturnValue result = null;
			string stateValue = GetStateValue("XDom1Url");
			if (!string.IsNullOrEmpty(stateValue))
			{
				result = new AssetPickerDialogReturnValue(stateValue, GetStateValue("XDom2"), GetStateValue("XDom3"));
			}
			return result;
		}
		set
		{
			SetStateValue("XDom1Url", value.AssetUrl);
			SetStateValue("XDom2", value.AssetText);
			SetStateValue("XDom3", value.ListItemFields);
		}
	}

	private static bool IsConfiguredToReturnAbsoluteUrl()
	{
		if (WebConfigurationManager.GetSection("SharePoint/AssetPicker") is Hashtable hashtable && hashtable.ContainsKey("returnAbsoluteUrl") && bool.TryParse(hashtable["returnAbsoluteUrl"] as string, out var result))
		{
			return result;
		}
		return false;
	}

	protected override void OnInit(EventArgs e)
	{
		SPSecurity.CatchAccessDeniedException = false;
		ThumbNailStyle = ((Control)(object)this).Page.Request.Form["APDThumbNailStyle"];
		ObjectList1.ObjectToolbar = Toolbar14;
		if (((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite())
		{
			HttpContext.Current.Items.Add("ThemeOverride", "none");
			isPublicSite = true;
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		registerForEvents();
		ObjectList1.SmtContextManager = smtContextManager;
		CopyStateValuesFromQueryString();
		AssetPickerDialogReturnValue crossDomainReturnValue = CrossDomainReturnValue;
		if (crossDomainReturnValue != null)
		{
			CloseDialogWithSelectedValue(crossDomainReturnValue);
		}
		MasterPage master = ((Control)(object)this).Page.Master;
		DialogMaster val = (DialogMaster)(object)((master is DialogMaster) ? master : null);
		if (val != null && SPUtility.ContextCompatibilityLevel >= 15)
		{
			val.StrictMode = true;
			val.OkButton.Text = Resources.GetString("AssetPickerDialogOkButtonText");
		}
		ConfigureXsltView(isViewSwitched: false);
	}

	private static string[] WebsWSProxy(string externalUrl)
	{
		string[] array = new string[2]
		{
			string.Empty,
			string.Empty
		};
		XmlNode xmlNode = null;
		AssetPickerUrlDiscovery assetPickerUrlDiscovery = new AssetPickerUrlDiscovery(externalUrl);
		try
		{
			xmlNode = assetPickerUrlDiscovery.GetAllSubWebCollection();
		}
		catch (SoapException ex)
		{
			ULS.SendTraceTag(947481697u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.WebsWSProxy - exception from '{0}': '{1}'", externalUrl, ex.Message);
			array[0] = ex.Message;
		}
		catch (WebException ex2)
		{
			ULS.SendTraceTag(947481698u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.WebsWSProxy - exception from '{0}': '{1}'", externalUrl, ex2.Message);
			array[0] = ex2.Message;
		}
		if (xmlNode == null)
		{
			array[0] = Resources.GetString("AssetPickerDialogNotWssSite");
		}
		int num = 0;
		string text = string.Empty;
		if (array[0].Length == 0)
		{
			XmlNodeList xmlNodeList = xmlNode.SelectNodes("*");
			foreach (XmlNode item in xmlNodeList)
			{
				string value = item.Attributes["Url"].Value;
				if (externalUrl.IndexOf(value, StringComparison.OrdinalIgnoreCase) > -1 && value.Length > num)
				{
					num = value.Length;
					text = value;
				}
			}
			if (num > 0)
			{
				array[0] = text;
			}
			else
			{
				array[0] = Resources.GetString("AssetPickerDialogNoMatch");
			}
		}
		if (text.StartsWith("http", StringComparison.OrdinalIgnoreCase))
		{
			if (text.IndexOf(":80", StringComparison.Ordinal) > -1 && externalUrl.IndexOf(":80", StringComparison.Ordinal) == -1)
			{
				text = text.Replace(":80", "");
			}
			if (text.Length < externalUrl.Length)
			{
				array[1] = externalUrl.Substring(checked(text.Length + 1));
			}
		}
		ULS.SendTraceTag(947481699u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.WebsWSProxy - returning: Url or message='{0}': Library='{1}'", array[0], array[1]);
		return array;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)(object)this).Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		ObjectList1.Visible = false;
		((Control)(object)GridViewPager1).Visible = false;
		errorMessagePlaceholder.Visible = false;
		((Control)(object)XsltListView).Visible = false;
		if (isPublicSite && ((Page)this).IsPostBack)
		{
			openFilePublishDialog = IsPublishFileNeeded();
		}
		string text = Resources.GetString("AssetPickerDialogAssetTitle");
		selectingImages = AssetPickerHelpers.IsSelectingImages(HttpContext.Current);
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			titleImage.Src = SiteAdminUrls.GetLayoutsFileUrl("IMAGES/ApLinkPicker.gif", localized: false, relativeToCurrentWeb: false);
			titleImage.Alt = "";
			string text2 = ((Page)this).Request.QueryString["OverrideDialogImageUrl"];
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2);
				titleImage.Src = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text2, true));
			}
			else if (!string.IsNullOrEmpty(AssetTypeToBeSelected))
			{
				switch (AssetTypeToBeSelected)
				{
				case "Image":
					titleImage.Src = SiteAdminUrls.GetLayoutsFileUrl("IMAGES/ApImagePicker.gif", localized: false, relativeToCurrentWeb: false);
					break;
				case "Media":
					titleImage.Src = SiteAdminUrls.GetLayoutsFileUrl("IMAGES/ital.png", localized: false, relativeToCurrentWeb: false);
					break;
				}
			}
		}
		string text3 = ((Page)this).Request.QueryString["OverrideDialogTitle"];
		if (!string.IsNullOrEmpty(text3))
		{
			text = SPHttpUtility.HtmlEncode(text3);
		}
		dialogTitle.Controls.Add(new LiteralControl(text));
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ConfigureDialogLocation();
			if (errorMessagePlaceholder.Visible)
			{
				return;
			}
			if (!ShouldUseObjectList(CurrentObjectSerializer))
			{
				initToolbar();
			}
		}
		GridViewPager1.GridViewId = ((Control)(object)ObjectList1.ObjectGridView).ID;
		((LayoutsPageBase)this).OnLoad(e);
		string text4 = "function APD_CallBackVerifyChosenUrl(urlToVerify) { " + ((Control)(object)this).Page.ClientScript.GetPostBackEventReference((Control)(object)this, "urlToVerify") + "}";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(AssetPickerDialog), "CallBackFunction", text4);
		if (((Control)(object)this).Page.IsCallback)
		{
			ConfigureChildControls();
		}
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(AssetPickerDialog), "g_AllowSilverlightPrompt", string.Format(CultureInfo.InvariantCulture, "var g_AllowSilverlightPrompt = {0};", new object[1] { Convert.ToInt32(SPContext.Current == null || SPContext.Current.Site.WebApplication.AllowSilverlightPrompt) }));
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack && !IsReturningSelectedValue)
		{
			ConfigureDialogLocation();
			if (ShouldUseObjectList(CurrentObjectSerializer))
			{
				UseObjectList();
			}
			else
			{
				UseXsltListView();
				ConfigureChildControls();
				initToolbar();
			}
		}
		if (((Control)(object)XsltListView).Visible && XsltListViewToolbar != null)
		{
			XsltListViewToolbar.Visible = false;
		}
		((LayoutsPageBase)this).OnLoadComplete(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		SetupContainerNameViewHeader();
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)this).OnUnload(e);
		if (ULS.ShouldTrace(ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose))
		{
			object[] data = new object[2]
			{
				ObjectSerializer.CacheCount,
				ObjectSerializer.CacheReport
			};
			ULS.SendTraceTag(930035819u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPicker.OnUnload - ObjectSerializer Cache Report: size={0} Report[{1}]", data);
		}
		ObjectSerializer.ClearCache();
	}

	protected override void OnDataBinding(EventArgs e)
	{
		if (!((Control)(object)XsltListView).Visible && !ObjectList1.Visible)
		{
			ULS.SendTraceTag(845509497u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPicker.OnDataBinding - Picker is data binding, but controls are not ready yet");
			throw new InvalidDataException(Resources.GetString("AssetPickerBadDataBind"));
		}
		((Control)this).OnDataBinding(e);
	}

	private static List<string> GetListFromString(string listString)
	{
		char[] separator = new char[2] { ',', '|' };
		List<string> list = null;
		if (!string.IsNullOrEmpty(listString))
		{
			string[] array = listString.Split(separator);
			list = new List<string>(array.Length);
			string[] array2 = array;
			foreach (string item in array2)
			{
				list.Add(item);
			}
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	private static string GetListAsString(List<string> listItems)
	{
		if (listItems == null || listItems.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string listItem in listItems)
		{
			stringBuilder.Append(listItem).Append('|');
		}
		stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
		return stringBuilder.ToString();
	}

	private void LinksMenu_GoTo(object sender, SMGoToEventArgs gotoEventArgs)
	{
		ULS.SendTraceTag(845509498u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog - LinksMenu_GoTo event Goto: [{0}]", gotoEventArgs.Target);
		if (string.IsNullOrEmpty(gotoEventArgs.Target))
		{
			handleRedirect(gotoEventArgs.TargetUrl, skipCrossSiteCollectionWarning: true);
		}
		else
		{
			ConfigureDialogLocation(LinksMenu.CurrentObject.Id);
		}
	}

	private void assetGoToLocationUrl_GoTo(object sender, SMGoToEventArgs gotoEventArgs)
	{
		ULS.SendTraceTag(913273651u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.GoToLocationUrl: event Goto: [{0}]", gotoEventArgs.Target);
		string text = assetGoToLocationUrl.OriginalRequestLocationUrl;
		int num = text.IndexOf("Forms", StringComparison.OrdinalIgnoreCase);
		if (num > 0 && text.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) == checked(num + 5) && text.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, num);
		}
		if (SPUrlUtility.IsUrlRelative(text))
		{
			handleRedirect(SPUrlUtility.CombineUrl(GetCurrentContextHostUrl(), text));
		}
		else
		{
			handleRedirect(text);
		}
	}

	private static bool isUriSchemeSupported(Uri testLink)
	{
		bool result = false;
		string[] array = new string[2]
		{
			Uri.UriSchemeHttp,
			Uri.UriSchemeHttps
		};
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (testLink.Scheme == text)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void handleRedirect(string url)
	{
		handleRedirect(url, skipCrossSiteCollectionWarning: false);
	}

	private void handleRedirect(string url, bool skipCrossSiteCollectionWarning)
	{
		try
		{
			Uri uri = new Uri(url);
			url = uri.OriginalString;
			if (!isUriSchemeSupported(uri))
			{
				uri = new Uri(":");
			}
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(947481700u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.LinksMenu_GoTo - Url to go to '{0}' is invalid: {1}", url, ex.Message);
			displayErrorMessage(ex.Message);
			return;
		}
		catch (UriFormatException ex2)
		{
			ULS.SendTraceTag(947481701u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.LinksMenu_GoTo - Url to go to '{0}' is invalid: {1}", url, ex2.Message);
			displayErrorMessage(ex2.Message, clearPreviousErrors: true);
			return;
		}
		if (!IsNewWindowOpened || string.IsNullOrEmpty(errorMessage.Text))
		{
			ClearLastFailedUrls();
		}
		bool isSameSiteCollection = false;
		Dictionary<string, string> dictionary = translateForRedirect(url, out isSameSiteCollection);
		if (string.IsNullOrEmpty(dictionary["url"]))
		{
			if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				displayUrlError(url, null);
			}
			displayErrorMessage(dictionary["message"], clearPreviousErrors: true);
		}
		else if (isSameSiteCollection || skipCrossSiteCollectionWarning)
		{
			ULS.SendTraceTag(845509680u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog - LinksMenu_GoTo redirecting to: [{0}]", dictionary["url"]);
			PickerRedirect(dictionary["url"]);
		}
		else
		{
			displayUrlError(url, dictionary["url"]);
		}
	}

	private void PickerRedirect(string redirectUrl)
	{
		((Control)(object)this).Context.Response.Redirect(redirectUrl, endResponse: true);
	}

	private Dictionary<string, string> translateForRedirect(string candidateUrl, out bool isSameSiteCollection)
	{
		ULS.SendTraceTag(947481702u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.translateForRedirect - starting with Url: 's'", candidateUrl);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("url", "");
		dictionary.Add("message", "");
		isSameSiteCollection = true;
		if (candidateUrl.ToUpperInvariant().Contains(AssetPickerPageServerRelativeUrl.ToUpperInvariant()))
		{
			dictionary["url"] = candidateUrl;
			return dictionary;
		}
		string absoluteUrl = null;
		if (sameHostUrl(candidateUrl, out absoluteUrl, out isSameSiteCollection))
		{
			dictionary["url"] = absoluteUrl;
			return dictionary;
		}
		string text = string.Empty;
		Uri uri = null;
		try
		{
			uri = new Uri(candidateUrl);
		}
		catch (ArgumentNullException ex)
		{
			dictionary["message"] = ex.Message;
			return dictionary;
		}
		catch (UriFormatException ex2)
		{
			dictionary["message"] = ex2.Message;
			return dictionary;
		}
		checked
		{
			if (string.IsNullOrEmpty(text))
			{
				text = uri.Scheme + Uri.SchemeDelimiter + uri.Host + ":" + uri.Port.ToString(CultureInfo.InvariantCulture) + "/";
				int num = candidateUrl.ToUpperInvariant().IndexOf("SITES/", StringComparison.Ordinal);
				if (num > -1)
				{
					int num2 = candidateUrl.IndexOf("/", num + 6, StringComparison.Ordinal);
					string text2 = "sites/";
					text2 = ((num2 <= -1) ? candidateUrl.Substring(num) : candidateUrl.Substring(num, num2 - num + 1));
					text += text2;
				}
			}
			if (uri.IsDefaultPort)
			{
				string text3 = ((uri.Scheme == Uri.UriSchemeHttp) ? ":80" : ":443");
				if (text.IndexOf(text3, StringComparison.Ordinal) > -1 && candidateUrl.IndexOf(text3, StringComparison.Ordinal) == -1)
				{
					text = text.Replace(text3, "");
				}
			}
			StringBuilder pickerUrl = new StringBuilder(text);
			int startIndex = (text.EndsWith("/", StringComparison.Ordinal) ? (text.Length - 1) : text.Length);
			string text4 = candidateUrl.Substring(startIndex);
			ULS.SendTraceTag(947481705u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.translateForRedirect: externalUrl='{0}'; matchedUrl='{1}'; libraryPart='{2}'", candidateUrl, text, text4);
			string text5 = string.Empty;
			string rootFolder = string.Empty;
			int num3 = text4.ToUpperInvariant().IndexOf("FORMS", StringComparison.Ordinal);
			int num4 = -1;
			int num5 = 0;
			if (num3 > 0)
			{
				num4 = text4.LastIndexOf("/", num3 - 6, StringComparison.OrdinalIgnoreCase);
				num5 = num4 + 1;
				text5 = text4.Substring(0, num5);
			}
			ULS.SendTraceTag(947481706u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.translateForRedirect: 1. After Forms removal lib = '{0}'", text5);
			if (string.IsNullOrEmpty(text5))
			{
				text5 = text4;
			}
			if (!string.IsNullOrEmpty(text5))
			{
				if (text5[0] != '/')
				{
					text5 = "/" + text5;
				}
				text5 = text5.TrimEnd('/');
			}
			ULS.SendTraceTag(947481708u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.translateForRedirect: 3. After slash added lib = '{0}'", text5);
			if (!string.IsNullOrEmpty(text5) && text5.Length > 1)
			{
				int num6 = text5.ToUpperInvariant().IndexOf("LISTS", StringComparison.OrdinalIgnoreCase);
				if (num6 == 1)
				{
					text5 = text5.Substring(6);
				}
				int num7 = text5.IndexOf("/", 1, StringComparison.OrdinalIgnoreCase);
				if (num7 > -1)
				{
					rootFolder = text5;
					text5 = text5.Substring(0, num7);
				}
			}
			ULS.SendTraceTag(947481709u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.translateForRedirect: 4. After Lists removed lib = '{0}'", text5);
			if (pickerUrl[pickerUrl.Length - 1] == '/')
			{
				pickerUrl.Remove(pickerUrl.Length - 1, 1);
			}
			string remoteUrl = pickerUrl.ToString();
			UpdateQueryParams(ref pickerUrl, text5, rootFolder, remoteUrl);
			dictionary["url"] = pickerUrl.ToString();
			return dictionary;
		}
	}

	private static XmlNode getAllSubWebsForUrl(string url, ref Dictionary<string, string> result)
	{
		XmlNode xmlNode = null;
		AssetPickerUrlDiscovery assetPickerUrlDiscovery = new AssetPickerUrlDiscovery(url);
		try
		{
			xmlNode = assetPickerUrlDiscovery.GetAllSubWebCollection();
		}
		catch (SoapException ex)
		{
			ULS.SendTraceTag(947481703u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.translateForRedirect - exception from '{0}': '{1}'", url, ex.Message);
			result["message"] = ex.Message;
		}
		catch (WebException ex2)
		{
			ULS.SendTraceTag(947481704u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.translateForRedirect - exception from '{0}': '{1}'", url, ex2.Message);
			result["message"] = ex2.Message;
		}
		if (xmlNode == null)
		{
			result["message"] = Resources.GetString("AssetPickerDialogNotWssSite");
		}
		return xmlNode;
	}

	internal bool sameHostUrl(string externalUrl, out string absoluteUrl, out bool isSameSiteCollection)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00aa: Expected O, but got Unknown
		ULS.SendTraceTag(947481710u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.sameHostUrl - start");
		string text = externalUrl;
		bool flag = false;
		absoluteUrl = string.Empty;
		string text2 = string.Empty;
		string value = string.Empty;
		string assetLib = string.Empty;
		string rootFolder = string.Empty;
		string text3 = null;
		if (!text.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = "/" + text;
		}
		Uri uri = null;
		try
		{
			if (!text.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				Uri currentUri = CommonUtilities.CurrentUri;
				uri = new Uri(currentUri, text);
				text2 = uri.AbsoluteUri;
			}
			else
			{
				uri = new Uri(text);
				text2 = text;
			}
			SPSite val = null;
			try
			{
				SPSite val2 = new SPSite(text2);
				val = val2;
				SPSite val3 = val2;
				try
				{
					if (SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.SiteSubscription != null && val.SiteSubscription != null)
					{
						SPSocialUtil.EnforceTenantCompatibility(SPContext.Current.Site.SiteSubscription.Id, val.SiteSubscription.Id, throwIfIncompatible: true);
					}
					SPWeb val4 = null;
					object obj = null;
					SPWeb val5 = (val4 = val.OpenWeb());
					try
					{
						if (val4 == null)
						{
							throw new FileNotFoundException();
						}
						ULS.SendTraceTag(947481711u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.sameHostUrl: Site collection jump to site '{0}', web '{1}'", val.Url, val4.ServerRelativeUrl);
						value = val4.Url;
						string text4 = default(string);
						if (SPUtility.DetermineRedirectUrl(uri.LocalPath, (SPRedirectFlags)0, ((Control)(object)this).Context, string.Empty, ref text4))
						{
							obj = val4.GetObject(text2);
							if (obj != null)
							{
								SPListItem val6 = (SPListItem)((obj is SPListItem) ? obj : null);
								SPFolder val7 = (SPFolder)((obj is SPFolder) ? obj : null);
								SPFile val8 = (SPFile)((obj is SPFile) ? obj : null);
								if (val6 != null)
								{
									ULS.SendTraceTag(947481712u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.sameHostUrl: Site collection jump to SPListItem '{0}'", val6.Url);
									if (val6.Folder != null)
									{
										assetLib = (rootFolder = val6.Folder.ServerRelativeUrl);
									}
									else
									{
										assetLib = SPUrlUtility.CombineUrl(val6.Web.ServerRelativeUrl, val6.Url);
										SPFolder folder = val6.Web.GetFolder(SPUtility.GetUrlDirectory(val6.Url));
										rootFolder = ((!folder.Exists) ? val6.ParentList.RootFolder.ServerRelativeUrl : folder.ServerRelativeUrl);
									}
								}
								else if (val7 != null)
								{
									ULS.SendTraceTag(947481713u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.sameSiteUrl: Site collection jump to SPFolder '{0}'", val7.Url);
									assetLib = (rootFolder = val7.ServerRelativeUrl);
								}
								else if (val8 != null)
								{
									ULS.SendTraceTag(947481962u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.sameHostUrl: Site collection jump to SPFile '{0}'", val8.Url);
									assetLib = SPUrlUtility.CombineUrl(val8.Web.ServerRelativeUrl, val8.Url);
									rootFolder = val8.ParentFolder.ServerRelativeUrl;
								}
							}
							flag = true;
							Guid guid = ((CurrentObjectSerializer == null) ? SPContext.Current.Site.ID : CurrentObjectSerializer.Site.ID);
							if (val.ID != guid)
							{
								text3 = val.Url;
							}
						}
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(947481963u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.sameHostUrl - Exception processing '{0}' - {1}", text2, ex.Message);
				flag = false;
			}
			catch (ArgumentException)
			{
				flag = false;
			}
		}
		catch (UriFormatException ex3)
		{
			ULS.SendTraceTag(947481964u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.sameHostUrl - Could not get a full URI from the input Asset URL: [{0}]\n{1}", text2, ex3.ToString());
			flag = false;
		}
		if (flag)
		{
			StringBuilder pickerUrl = new StringBuilder(value);
			UpdateQueryParams(ref pickerUrl, assetLib, rootFolder, text3);
			absoluteUrl = pickerUrl.ToString();
			isSameSiteCollection = string.IsNullOrEmpty(text3);
		}
		else
		{
			absoluteUrl = string.Empty;
			isSameSiteCollection = false;
		}
		string text5 = (flag ? "" : "not");
		ULS.SendTraceTag(947481965u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.sameHostUrl - finish with result that '{0}' is {1} in same web application [{2}]", externalUrl, text5, absoluteUrl);
		return flag;
	}

	private bool IsCurrentUrlConfiguredForContext(ObjectSerializer testContextObject)
	{
		if (testContextObject == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(((Page)this).Request.QueryString["MDWeb"]))
		{
			return false;
		}
		if (SPContext.Current.Web.ID != testContextObject.Web.ID)
		{
			return false;
		}
		if (testContextObject.List != null && (string.IsNullOrEmpty(((Page)this).Request.QueryString["List"]) || (SPContext.Current.List != null && SPContext.Current.List.ID != testContextObject.List.ID)))
		{
			return false;
		}
		if (testContextObject.Folder != null && testContextObject.List != null && string.IsNullOrEmpty(((Page)this).Request.QueryString["RootFolder"]) && testContextObject.Folder.UniqueId != testContextObject.List.RootFolder.UniqueId)
		{
			return false;
		}
		return true;
	}

	private void UpdateQueryParams(ref StringBuilder pickerUrl, string assetLib, string rootFolder, string remoteUrl)
	{
		MakeNewUrlPartsServerRelative(remoteUrl, ref assetLib, ref rootFolder);
		GetQueryParamsForNewUrlParts(assetLib, remoteUrl, out var webId, out var listId, out var webServerRelativeUrl);
		string text = pickerUrl.ToString();
		if (!string.IsNullOrEmpty(webServerRelativeUrl))
		{
			string text2 = PrepareUrlStringForComparison(text);
			string value = PrepareUrlStringForComparison(webServerRelativeUrl);
			if (!text2.EndsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				text = SPUrlUtility.CombineUrl(text, webServerRelativeUrl);
			}
		}
		bool flag = string.IsNullOrEmpty(remoteUrl);
		string text3 = AssetPickerPageServerRelativeUrl;
		if (!flag)
		{
			string newValue = CommonUtilities.EnsureUrlStartsAndEndsWithSlash("14");
			string oldValue = CommonUtilities.EnsureUrlStartsAndEndsWithSlash("16");
			if (SPUtility.ContextCompatibilityLevel <= 15)
			{
				newValue = "/";
			}
			text3 = text3.Replace(oldValue, newValue);
		}
		text = SPUrlUtility.CombineUrl(text, text3);
		pickerUrl.Remove(0, pickerUrl.Length);
		pickerUrl.Append(text);
		pickerUrl.Append("?");
		for (int i = 0; i < ((Page)this).Request.QueryString.Count; i = checked(i + 1))
		{
			if (!string.IsNullOrEmpty(((Page)this).Request.QueryString.GetKey(i)) && flag && (((Page)this).Request.QueryString.GetKey(i).Equals("hlks", StringComparison.Ordinal) || ((Page)this).Request.QueryString.GetKey(i).Equals("plks", StringComparison.Ordinal)))
			{
				AddQueryStringParameterToUrl(ref pickerUrl, ((Page)this).Request.QueryString.GetKey(i), ((Page)this).Request.QueryString.Get(i));
			}
		}
		if (!string.IsNullOrEmpty(remoteUrl) && string.IsNullOrEmpty(InitialHost) && IsUrlFromRemoteWebApp(SPContext.Current.Web, remoteUrl, out var currentHost))
		{
			InitialHost = ((currentHost != null) ? currentHost.AbsoluteUri : CommonUtilities.CurrentUri.GetLeftPart(UriPartial.Authority));
		}
		if (!string.IsNullOrEmpty(assetLib) && assetLib == "/")
		{
			assetLib = null;
		}
		if (!string.IsNullOrEmpty(rootFolder) && rootFolder == "/")
		{
			rootFolder = null;
		}
		AddQueryStringParameterToUrl(ref pickerUrl, "AssetUrl", assetLib);
		AddQueryStringParameterToUrl(ref pickerUrl, "RootFolder", rootFolder);
		if (webId != Guid.Empty)
		{
			AddQueryStringParameterToUrl(ref pickerUrl, "MDWeb", webId.ToString());
		}
		if (listId != Guid.Empty)
		{
			AddQueryStringParameterToUrl(ref pickerUrl, "List", listId.ToString());
		}
		if (flag && string.IsNullOrEmpty(((Page)this).Request.QueryString["hlks"]) && linksMenu.HomeLinks != null)
		{
			AddQueryStringParameterToUrl(ref pickerUrl, "hlks", AssetPickerHelpers.GetEncodedLinks(linksMenu.HomeLinks));
		}
		pickerUrl.Append(StateValuesQueryStringSegment);
	}

	private static bool IsUrlFromRemoteWebApp(SPWeb currentWeb, string remoteUrl, out Uri currentHost)
	{
		bool result = false;
		bool flag = false;
		currentHost = null;
		if (currentWeb == null)
		{
			currentWeb = SPContext.Current.Web;
		}
		if (Uri.TryCreate(currentWeb.Url, UriKind.Absolute, out var result2) && Uri.TryCreate(result2.GetLeftPart(UriPartial.Authority), UriKind.Absolute, out currentHost) && Uri.TryCreate(remoteUrl, UriKind.Absolute, out var result3) && Uri.TryCreate(result3.GetLeftPart(UriPartial.Authority), UriKind.Absolute, out var result4))
		{
			flag = true;
			result = !currentHost.Equals(result4);
		}
		if (!flag)
		{
			ULS.SendTraceTag(603089u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Could not successfully compare the current and remote host names. Current={0}. Initial={1}.", currentWeb.Url, remoteUrl);
		}
		return result;
	}

	private void GetQueryParamsForNewUrlParts(string assetLib, string remoteUrl, out Guid webId, out Guid listId, out string webServerRelativeUrl)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		SPSite val = null;
		SPWeb val2 = null;
		webId = Guid.Empty;
		listId = Guid.Empty;
		webServerRelativeUrl = null;
		try
		{
			val = (SPSite)((!string.IsNullOrEmpty(remoteUrl)) ? ((object)new SPSite(remoteUrl)) : ((object)SPContext.Current.Site));
			val2 = ((!string.IsNullOrEmpty(assetLib) && !(assetLib == "/")) ? val.OpenWeb(assetLib, false) : val.RootWeb);
			webId = val2.ID;
			webServerRelativeUrl = val2.ServerRelativeUrl;
			SPList val3 = null;
			if (!string.IsNullOrEmpty(assetLib))
			{
				val3 = val2.GetList(assetLib);
			}
			if (val3 != null)
			{
				listId = val3.ID;
				string text = ((Page)this).Request.QueryString["View"];
				Guid result = Guid.Empty;
				if (string.IsNullOrEmpty(ListViewName) && !string.IsNullOrEmpty(text) && Guid.TryParse(text, out result))
				{
					View = val3.Views[result];
					ListViewName = View.Title;
				}
			}
		}
		catch (FileNotFoundException)
		{
			listId = Guid.Empty;
		}
		catch (ArgumentException)
		{
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
			if (val2 != null)
			{
				val2.Dispose();
			}
		}
	}

	private static void MakeNewUrlPartsServerRelative(string remoteUrl, ref string assetLib, ref string rootFolder)
	{
		if (string.IsNullOrEmpty(assetLib) || string.IsNullOrEmpty(remoteUrl) || SPUrlUtility.IsUrlRelative(remoteUrl))
		{
			return;
		}
		string uriString = PrepareUrlStringForComparison(remoteUrl);
		string text = PrepareUrlStringForComparison(assetLib);
		Uri uri = new Uri(uriString);
		string localPath = uri.LocalPath;
		if (!string.IsNullOrEmpty(localPath) && !text.StartsWith(localPath, StringComparison.OrdinalIgnoreCase))
		{
			localPath = new Uri(remoteUrl).LocalPath;
			assetLib = SPUrlUtility.CombineUrl(localPath, assetLib);
			if (!string.IsNullOrEmpty(rootFolder))
			{
				rootFolder = SPUrlUtility.CombineUrl(localPath, rootFolder);
			}
		}
	}

	private static void AddQueryStringParameterToUrl(ref StringBuilder url, string param, string value)
	{
		AddQueryStringParameterToUrl(ref url, param, value, encodeValue: false);
	}

	private static void AddQueryStringParameterToUrl(ref StringBuilder url, string param, string value, bool encodeValue)
	{
		if (!string.IsNullOrEmpty(value))
		{
			if (url.Length == 0 || url[checked(url.Length - 1)] != '&')
			{
				url.Append("&");
			}
			if (encodeValue)
			{
				url.Append(SPHttpUtility.UrlKeyValueEncode(param, value));
				return;
			}
			url.Append(param);
			url.Append("=");
			url.Append(value);
		}
	}

	private void ClearLastFailedUrls()
	{
		string lastFailedInputUrl = (LastFailedRedirectUrl = null);
		LastFailedInputUrl = lastFailedInputUrl;
	}

	private void displayUrlError(string inputFailedUrl, string redirectUrl)
	{
		string text = inputFailedUrl;
		if (!string.IsNullOrEmpty(inputFailedUrl))
		{
			text = inputFailedUrl.Trim();
		}
		ULS.SendTraceTag(913273652u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "AssetPickerDialog.displayUrlError: Could not retrieve and object for the following URL: [{0}]\nUntrimmed Input - [{1}]", text, inputFailedUrl);
		errorMessagePlaceholder.Visible = true;
		ObjectList1.Visible = false;
		((Control)(object)GridViewPager1).Visible = false;
		((Control)(object)XsltListView).Visible = false;
		string text2 = SPHttpUtility.HtmlEncode(Resources.GetString("AssetPickerDialogErrorMessageText")) + "<BR><BR>";
		string text3 = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		HyperLink hyperLink = new HyperLink();
		bool flag = CommonUtilities.IsLinkUrlValid(text);
		if (GoToLocationUrl.IsInternalUrlFragment(text))
		{
			text2 += SPHttpUtility.HtmlEncode(Resources.GetString("AssetPickerDialogInternalAnchorMessageText"));
		}
		else if (flag)
		{
			text2 += SPHttpUtility.HtmlEncode(Resources.GetString("AssetPickerDialogExternalSiteMessageText"));
			text3 = SPHttpUtility.HtmlEncode(Resources.GetString("AssetPickerDialogErrorTestLinkText")) + "&nbsp;";
			hyperLink.Text = SPHttpUtility.HtmlEncode(text);
			hyperLink.NavigateUrl = text;
			hyperLink.ToolTip = text;
			hyperLink.Target = "_blank";
			text3 += GetHtmlForLink(hyperLink);
		}
		else
		{
			text3 = SPHttpUtility.HtmlEncode(Resources.GetString("AssetPickerDialogInvalidUrlErrorMessageText"));
		}
		if (!string.IsNullOrEmpty(text3))
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, Resources.GetString("AssetPickerDialogActionItemText"), new object[1] { text3 }));
		}
		bool flag2 = CommonUtilities.IsLinkUrlValid(redirectUrl);
		if (!string.IsNullOrEmpty(redirectUrl) && flag2)
		{
			text3 = SPHttpUtility.HtmlEncode(Resources.GetString("AssetPickerDialogErrorRedirectLinkInstructionText")) + "&nbsp;";
			hyperLink.Text = SPHttpUtility.HtmlEncode(Resources.GetString("AssetPickerDialogErrorRedirectLinkText"));
			hyperLink.NavigateUrl = redirectUrl;
			hyperLink.ToolTip = redirectUrl;
			hyperLink.Target = "_self";
			text3 += GetHtmlForLink(hyperLink);
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, Resources.GetString("AssetPickerDialogActionItemText"), new object[1] { text3 }));
		}
		if (stringBuilder.Length != 0)
		{
			text2 += string.Format(CultureInfo.InvariantCulture, Resources.GetString("AssetPickerDialogActionsGroupText"), new object[1] { stringBuilder.ToString() });
		}
		errorMessage.Text = text2;
		if (IsNewWindowOpened)
		{
			LastFailedInputUrl = inputFailedUrl;
			LastFailedRedirectUrl = redirectUrl;
		}
	}

	private static string GetHtmlForLink(HyperLink link)
	{
		StringBuilder stringBuilder = new StringBuilder();
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		link.RenderControl(htmlTextWriter);
		htmlTextWriter.Flush();
		return stringBuilder.ToString();
	}

	private void ObjectList_GoTo(object sender, SMGoToEventArgs gotoEventArgs)
	{
		ULS.SendTraceTag(913273653u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ObjectList event Goto: [{0}]", gotoEventArgs.Target);
		ConfigureDialogLocation(gotoEventArgs.Target);
	}

	private void ObjectList_Refresh(object sender, EventArgs e)
	{
		ULS.SendTraceTag(913273655u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.refreshView: [{0}]", ObjectList1.SmtContext);
	}

	protected SPWeb GetContextWeb()
	{
		SPWeb result = SPContext.Current.Web;
		ObjectSerializer currentObjectSerializer = CurrentObjectSerializer;
		if (currentObjectSerializer != null)
		{
			switch (currentObjectSerializer.Type)
			{
			case "Area":
			case "SPWeb":
				result = currentObjectSerializer.Web;
				break;
			case "SPList":
				result = currentObjectSerializer.List.ParentWeb;
				break;
			case "SPFolder":
				result = currentObjectSerializer.Folder.ParentWeb;
				break;
			}
		}
		return result;
	}

	protected SPList GetContextList()
	{
		SPList result = SPContext.Current.List;
		ObjectSerializer currentObjectSerializer = CurrentObjectSerializer;
		if (currentObjectSerializer != null)
		{
			switch (currentObjectSerializer.Type)
			{
			case "Area":
			case "SPWeb":
				result = null;
				break;
			case "SPList":
				result = currentObjectSerializer.List;
				break;
			case "SPFolder":
				result = currentObjectSerializer.Folder.ParentWeb.Lists[currentObjectSerializer.Folder.ParentListId];
				break;
			}
		}
		return result;
	}

	protected string GetContextRootFolderUrl()
	{
		string result = string.Empty;
		ObjectSerializer currentObjectSerializer = CurrentObjectSerializer;
		if (currentObjectSerializer != null)
		{
			switch (currentObjectSerializer.Type)
			{
			case "Area":
			case "SPWeb":
				result = string.Empty;
				break;
			case "SPList":
				result = currentObjectSerializer.List.RootFolder.ServerRelativeUrl;
				break;
			case "SPFolder":
				result = currentObjectSerializer.Folder.ServerRelativeUrl;
				break;
			}
		}
		return result;
	}

	protected void BtnAssetPickerDialogOkClick(object sender, EventArgs e)
	{
		ULS.SendTraceTag(913273657u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BtnAssetPickerDialogOkClick invoked: [{0}]", assetGoToLocationUrl.LocationUrl);
		OnItemSelected();
	}

	private void SetupContainerNameViewHeader()
	{
		ObjectSerializer currentObjectSerializer = CurrentObjectSerializer;
		if (ObjectList1.IsReportsViewSelected)
		{
			if (ObjectList1.SmtQueryParameters != null)
			{
				string stringFromResourceFileIfExists = SiteManagerUtils.GetStringFromResourceFileIfExists(ObjectList1.SmtQueryParameters.QueryTitle);
				currentContainerName.Text = SPHttpUtility.NoEncode(Resources.GetFormattedString("SmtReportHeader", stringFromResourceFileIfExists, currentObjectSerializer.Title));
			}
			return;
		}
		currentContainerName.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("AssetPickerTitle", currentObjectSerializer.Title, UrlUtility.EnsureNoTrailingSlash(SPUrlUtility.CombineUrl(GetCurrentContextHostUrl(), currentObjectSerializer.Url))));
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			currentContainerName.Style.Add(HtmlTextWriterStyle.Position, "relative");
			currentContainerName.Style.Add(HtmlTextWriterStyle.Top, "5px");
		}
	}

	private static string GetCurrentContextHostUrl()
	{
		bool flag = NeedToAttachPortNumber(SPContext.Current.Site.Protocol, SPContext.Current.Site.Port);
		return string.Format(CultureInfo.InvariantCulture, "{0}//{1}{2}", new object[3]
		{
			SPContext.Current.Site.Protocol,
			SPContext.Current.Site.HostName,
			flag ? (":" + SPContext.Current.Site.Port.ToString(CultureInfo.InvariantCulture)) : string.Empty
		});
	}

	private static bool NeedToAttachPortNumber(string protocol, int portNumber)
	{
		string text = null;
		text = ((string.IsNullOrEmpty(protocol) || !protocol.EndsWith(":", StringComparison.Ordinal)) ? protocol : protocol.Substring(0, checked(protocol.Length - 1)));
		if (!(text == Uri.UriSchemeHttp) || portNumber == 80)
		{
			if (text == Uri.UriSchemeHttps)
			{
				return portNumber != 443;
			}
			return false;
		}
		return true;
	}

	private static HashSet<string> GetValidImageExtensionsOrDefault()
	{
		List<string> list = null;
		if (WebConfigurationManager.GetSection("SharePoint/MediaAssets") is Hashtable hashtable && hashtable.ContainsKey("imageFileExtensions") && hashtable["imageFileExtensions"] is string listString)
		{
			list = GetListFromString(listString);
		}
		if (list == null || list.Count == 0)
		{
			List<string> list2 = new List<string>();
			list2.Add("bmp");
			list2.Add("gif");
			list2.Add("jpeg");
			list2.Add("jpg");
			list2.Add("jpe");
			list2.Add("png");
			list = list2;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string item in list)
		{
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item.ToUpperInvariant());
			}
		}
		return hashSet;
	}

	internal static bool IsImageUrl(string fullUrlToTest)
	{
		if (string.IsNullOrEmpty(fullUrlToTest))
		{
			return false;
		}
		string text = fullUrlToTest;
		int num = fullUrlToTest.IndexOf("?", StringComparison.Ordinal);
		if (-1 == num)
		{
			num = fullUrlToTest.IndexOf("#", StringComparison.Ordinal);
		}
		if (-1 != num)
		{
			text = fullUrlToTest.Substring(0, num);
		}
		string text2 = string.Empty;
		checked
		{
			if (!string.IsNullOrEmpty(text))
			{
				num = text.LastIndexOf(".", StringComparison.Ordinal);
				if (-1 != num && num + 1 < text.Length)
				{
					text2 = text.Substring(num + 1);
				}
			}
			ULS.SendTraceTag(913273697u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Verifying that the extension [{0}] of URL ['{1}' - full: '{2}'] is a recognized image type.", text2, text, fullUrlToTest);
			if (!string.IsNullOrEmpty(text2))
			{
				return ValidImageExtensions.Contains(text2.ToUpperInvariant());
			}
			return false;
		}
	}

	private static string getAssetLastLocationPropertyKey(bool useImageKey)
	{
		SPWeb web = SPContext.Current.Web;
		string result = string.Empty;
		if (web != null)
		{
			result = web.Site.RootWeb.ID.ToString();
			result = ((!useImageKey) ? (result + "__AssetLastLocation") : (result + "__ImageAssetLastLocation"));
		}
		return result;
	}

	public void RaisePostBackEvent(string eventArg)
	{
		CommonUtilities.ConfirmNotNull(eventArg, "eventArg");
		char[] separator = new char[2]
		{
			((Page)(object)this).IdSeparator,
			'='
		};
		string text = null;
		string[] array = eventArg.Split(separator);
		string text2 = array[0];
		ULS.SendTraceTag(845509683u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.RaisePostBackEvent: eventArg = ", eventArg);
		switch (text2)
		{
		case "Goto":
			text = HttpUtility.HtmlDecode(array[1]);
			if (!string.IsNullOrEmpty(text))
			{
				ListViewName = string.Empty;
				ConfigureDialogLocation(text);
				ULS.SendTraceTag(895711850u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.RaisePostBackEvent Go to: [{0}]", text);
			}
			break;
		case "ViewSelection":
			if (array.Length > 1)
			{
				ListViewName = array[1];
				ULS.SendTraceTag(895711861u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.RaisePostBackEvent selected view is: [{0}]", array[1]);
			}
			ConfigureDialogLocation(ObjectList1.SmtContext);
			break;
		case "PublishedLinks":
			text = HttpUtility.HtmlDecode(array[1]);
			if (!string.IsNullOrEmpty(text))
			{
				ListViewName = string.Empty;
				ConfigureDialogLocation(text);
				ULS.SendTraceTag(895758385u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.RaisePostBackEvent PublishedLinks: [{0}]", text);
			}
			break;
		default:
			ULS.SendTraceTag(930035822u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.RaisePostBackEvent urlVerify (Asset picker Double click): [{0}]", assetGoToLocationUrl.LocationUrl);
			OnItemSelected();
			break;
		}
	}

	private ObjectSerializer setContextToUrl(string urlForContext)
	{
		assetGoToLocationUrl.LocationUrl = urlForContext;
		ObjectSerializer currentObject = assetGoToLocationUrl.CurrentObject;
		if (currentObject == null || !IsCurrentUrlConfiguredForContext(currentObject))
		{
			handleRedirect(urlForContext);
		}
		else
		{
			setContextToObject(currentObject);
		}
		return currentObject;
	}

	private void setContextToObject(ObjectSerializer newContextObject)
	{
		if (newContextObject != null)
		{
			if (!IsCurrentUrlConfiguredForContext(newContextObject))
			{
				handleRedirect(SPUrlUtility.CombineUrl(GetCurrentContextHostUrl(), newContextObject.Url));
			}
			isListChangedOnPostBack = ((Control)(object)this).Page.IsPostBack && CurrentObjectSerializer != null && CurrentObjectSerializer.List != null && newContextObject.List != null && CurrentObjectSerializer.List.ID != newContextObject.List.ID;
			objectList1.SmtContext = newContextObject.Id;
			referenceLocation = newContextObject.Id;
			if (newContextObject.Type == "SPWeb" || newContextObject.Type == "Area")
			{
				ListViewName = string.Empty;
			}
			if (ShouldUseObjectList(newContextObject))
			{
				UseObjectList();
			}
			else
			{
				UseXsltListView();
			}
			ConfigureChildControls();
			ULS.SendTraceTag(913273656u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.setContextToObject: Set the object list context to: [{0}]", objectList1.SmtContext);
		}
	}

	private static ObjectSerializer GetContextFromGuid(string webId, string listId)
	{
		ObjectSerializer result = null;
		SPWeb val = SPContext.Current.Web;
		string text = webId;
		string text2 = listId;
		checked
		{
			if (!string.IsNullOrEmpty(text2))
			{
				if (text2.StartsWith("{", StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2.Substring(1);
				}
				if (text2.EndsWith("}", StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (text.StartsWith("{", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(1);
				}
				if (text.EndsWith("}", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				Guid guid = new Guid(text2);
				if (!string.IsNullOrEmpty(text))
				{
					Guid guid2 = new Guid(text);
					try
					{
						if (guid2 != val.ID)
						{
							val = SPContext.Current.Site.OpenWeb(guid2);
						}
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(947481966u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.GetContextFromGuid: User cannot access Web with Guid:'{0}'", text);
						val = null;
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(947481967u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.GetContextFromGuid: User cannot find Web with Guid:'{0}'", text);
						val = null;
					}
				}
				SPList val2 = null;
				if (guid == SPContext.Current.ListId && SPContext.Current.List != null)
				{
					val2 = SPContext.Current.List;
				}
				else if (val != null)
				{
					val2 = val.Lists[guid];
				}
				if (val2 != null)
				{
					result = ObjectSerializer.GetObjectSerializer(val2);
				}
			}
			else if (!string.IsNullOrEmpty(text))
			{
				Guid guid3 = new Guid(text);
				try
				{
					if (guid3 != val.ID)
					{
						val = SPContext.Current.Site.OpenWeb(guid3);
					}
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(947481968u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.GetContextFromGuid: User cannot access Web with Guid:'{0}'", text);
					val = null;
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(947481971u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.GetContextFromGuid: User cannot find Web with Guid:'{0}'", text);
					val = null;
				}
				if (val != null)
				{
					result = ObjectSerializer.GetObjectSerializer(val);
				}
			}
			return result;
		}
	}

	private void registerForEvents()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Button okButton = ((DialogMaster)((Control)(object)this).Page.Master).OkButton;
		okButton.Click += BtnAssetPickerDialogOkClick;
		okButton.UseSubmitBehavior = false;
		ObjectList1.GoTo += ObjectList_GoTo;
		ObjectList1.Refresh += ObjectList_Refresh;
		assetGoToLocationUrl.GoTo += assetGoToLocationUrl_GoTo;
		LinksMenu.GoTo += LinksMenu_GoTo;
	}

	private void displayErrorMessage(string message)
	{
		displayErrorMessage(message, clearPreviousErrors: false);
	}

	private void displayErrorMessage(string message, bool clearPreviousErrors)
	{
		if (string.IsNullOrEmpty(message))
		{
			message = string.Empty;
		}
		errorMessagePlaceholder.Visible = true;
		ObjectList1.Visible = false;
		((Control)(object)GridViewPager1).Visible = false;
		((Control)(object)XsltListView).Visible = false;
		if (string.IsNullOrEmpty(errorMessage.Text) || clearPreviousErrors)
		{
			errorMessage.Text = SPHttpUtility.HtmlEncode(message);
			return;
		}
		string text = errorMessage.Text;
		errorMessage.Text = SPHttpUtility.HtmlEncode(text) + "<BR><BR>" + SPHttpUtility.HtmlEncode(message);
	}

	private string GetResultClientScript(ref string selectedPath, ref string selectedText, ref string selectedPrompt, ref string selectedItemFieldsJSON)
	{
		//IL_01c6: Expected O, but got Unknown
		string text = SPHttpUtility.UrlPathDecode(assetGoToLocationUrl.LocationUrl, false);
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Trim();
		}
		string text2 = string.Empty;
		string returnedDefaultTextValue = text;
		SPWeb containerWeb = null;
		try
		{
			SPSecurity.CatchAccessDeniedException = false;
			ULS.SendTraceTag(913273698u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.GetResultClientScript: script postback to RaiseCallbackEvent: [{0}] (As image? {1})", text, selectingImages.ToString());
			if (!CommonUtilities.IsLinkUrlValid(text))
			{
				ULS.SendTraceTag(913273699u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AssetPickerDialog.GetResultClientScript: Invalid URL so returning an error string to the client script callback");
				return "alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("AssetPickerDialogInvalidUrlErrorMessageText")) + "');";
			}
			ObjectSerializer objectFromUrl = GoToLocationUrl.GetObjectFromUrl(text);
			if ((FileExtensions.Count != 0 || AssetTypeToBeSelected.Equals("Image", StringComparison.OrdinalIgnoreCase)) && objectFromUrl != null && objectFromUrl.Type == "SPFolder" && objectFromUrl.Url.Equals(text, StringComparison.OrdinalIgnoreCase) && objectFromUrl.Folder.ProgID != "Sharepoint.VideoSet")
			{
				return "alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("AssetPickerDialogFolderNotSelectableErrorMessageText")) + "');";
			}
			string assetLastLocationPropertyKey = getAssetLastLocationPropertyKey(selectingImages);
			if (objectFromUrl != null && !string.IsNullOrEmpty(assetLastLocationPropertyKey))
			{
				string navLink = SmtUrlGenerator.GetNavLink(objectFromUrl);
				ULS.SendTraceTag(913273701u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.GetResultClientScript: URL is valid so remembering the most recent asset location in the user profile: {0}", navLink);
				try
				{
					CommonUtilities.SaveToUserProfileStorage(assetLastLocationPropertyKey, navLink, useCurrentWeb: true);
				}
				catch (UnauthorizedAccessException ex)
				{
					ULS.SendTraceTag(930379383u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.GetResultClientScript: Access denied in non-critical operation trying to save last remembered asset locations [{0}] to userinfo profile list: {1}", navLink, ex.ToString());
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ULS.SendTraceTag(930379384u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.GetResultClientScript: Unknown SPException in non-critical operation trying to save last remembered asset locations [{0}] to userinfo profile list: {1}", navLink, ((object)ex3).ToString());
				}
				containerWeb = objectFromUrl.Web;
			}
			string defaultDisplayText = LinkFieldValue.GetDefaultDisplayText(text);
			ULS.SendTraceTag(913273702u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.GetResultClientScript: Returning success and suggested default text [{0}] for URL [{1}]", defaultDisplayText, text);
			text2 = string.Empty;
			returnedDefaultTextValue = defaultDisplayText;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(930035821u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.GetResultClientScript: Unexpected exception performing Asset URL verification callback: [{0}]\n{1}", text, ex4.ToString());
			if (ex4 == null)
			{
				throw;
			}
		}
		if (AssetPickerHelpers.IsSelectingImages(HttpContext.Current) && !IsImageUrl(text))
		{
			ULS.SendTraceTag(913273700u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "URL does not appear to be an image so returning an error string to the client script callback");
			text2 = Resources.GetString("AssetPickerDialogInvalidImageUrlErrorMessageText");
		}
		string selectedUrl = assetGoToLocationUrl.LocationUrl;
		GetResultScriptCodeVariables(containerWeb, ref selectedUrl, ref returnedDefaultTextValue, out var itemFieldsScriptObject);
		IsReturningSelectedValue = !string.IsNullOrEmpty(selectedUrl);
		string format = "APD_HandleReturnValuesForDialogClose('{0}', '{1}', '{2}', {3});";
		string result = string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.EcmaScriptStringLiteralEncode(selectedUrl), SPHttpUtility.EcmaScriptStringLiteralEncode(returnedDefaultTextValue), SPHttpUtility.EcmaScriptStringLiteralEncode(text2), itemFieldsScriptObject);
		selectedPath = selectedUrl;
		selectedText = returnedDefaultTextValue;
		selectedPrompt = text2;
		selectedItemFieldsJSON = itemFieldsScriptObject;
		return result;
	}

	private void GetResultScriptCodeVariables(SPWeb containerWeb, ref string selectedUrl, ref string returnedDefaultTextValue, out string itemFieldsScriptObject)
	{
		Uri result = null;
		if (ReturnAbsoluteUrl || (!string.IsNullOrEmpty(InitialHost) && IsUrlFromRemoteWebApp(containerWeb, InitialHost, out result)))
		{
			string text = ((!(result != null) && !Uri.TryCreate(SPContext.Current.Web.Url, UriKind.Absolute, out result)) ? CommonUtilities.CurrentUri.GetLeftPart(UriPartial.Authority) : result.GetLeftPart(UriPartial.Authority));
			selectedUrl = SPUrlUtility.CombineUrl(text, assetGoToLocationUrl.LocationUrl);
		}
		FindAppropriateListItemUrl(containerWeb, out var item, ref selectedUrl, ref returnedDefaultTextValue);
		itemFieldsScriptObject = GetReturnItemFieldsListScriptObject(item);
	}

	private static SPListItem GetReturnListItem(string url, SPWeb itemWeb)
	{
		try
		{
			SPWeb val = itemWeb ?? SPContext.Current.Web;
			object obj = val.GetObject(url);
			if (obj != null)
			{
				return (SPListItem)((obj is SPListItem) ? obj : null);
			}
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (UriFormatException)
		{
			return null;
		}
		return null;
	}

	private static void FindAppropriateListItemUrl(SPWeb containerWeb, out SPListItem item, ref string selectedUrl, ref string returnedDefaultTextValue)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		item = GetReturnListItem(selectedUrl, containerWeb);
		if (item == null)
		{
			return;
		}
		SPBaseType baseType = item.ParentList.BaseType;
		if ((int)baseType != 0)
		{
			switch (baseType - 4)
			{
			default:
				return;
			case 0:
			case 1:
				break;
			}
		}
		returnedDefaultTextValue = item.Name;
		selectedUrl = string.Format(CultureInfo.InvariantCulture, "{0}?ID={1}", new object[2]
		{
			SPUrlUtility.IsUrlRelative(selectedUrl) ? item.ParentList.DefaultDisplayFormUrl : item.ParentList.ParentWeb.Site.MakeFullUrl(item.ParentList.DefaultDisplayFormUrl),
			((SPItem)item).ID.ToString(CultureInfo.InvariantCulture)
		});
	}

	private string GetReturnItemFieldsListScriptObject(SPListItem item)
	{
		string result = "null";
		if (ReturnItemFields == null || ReturnItemFields.Count == 0)
		{
			return result;
		}
		if (item != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			foreach (string returnItemField in ReturnItemFields)
			{
				if (((SPItem)item).Fields.ContainsField(returnItemField))
				{
					object obj = ((SPItem)item)[returnItemField];
					stringBuilder.AppendFormat("{0}: {1},", SPHttpUtility.EcmaScriptStringLiteralEncode(returnItemField), (obj != null) ? ("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(obj.ToString()) + "'") : "null");
				}
			}
			if (stringBuilder.Length > 1)
			{
				stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
		return result;
	}

	private static bool ShouldUseObjectList(ObjectSerializer smo)
	{
		bool result = false;
		if (smo.Type == "Area" || smo.Type == "SPWeb")
		{
			result = true;
		}
		return result;
	}

	private void UseObjectList()
	{
		if (!errorMessagePlaceholder.Visible)
		{
			ObjectList1.Visible = true;
			((Control)(object)GridViewPager1).Visible = true;
			((Control)(object)XsltListView).Visible = false;
		}
	}

	private void UseXsltListView()
	{
		if (!errorMessagePlaceholder.Visible)
		{
			ObjectList1.Visible = false;
			((Control)(object)GridViewPager1).Visible = false;
			((Control)(object)XsltListView).Visible = true;
		}
	}

	private void ConfigureXsltView(bool isViewSwitched)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		val = ((CurrentObjectSerializer == null) ? SPContext.Current.List : CurrentObjectSerializer.List);
		if (((Page)this).IsPostBack && listTemplatesRequiringRedirect.Contains(PreviousListTemplate) && (val == null || val.BaseTemplate != PreviousListTemplate))
		{
			ULS.SendTraceTag(1709516u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureXsltView - peforming redirect since switching from library of type '{0}' to '{1}'", ((object)PreviousListTemplate).ToString(), (val != null) ? ((object)val.BaseTemplate).ToString() : "web");
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(CommonUtilities.CurrentUri.Query);
			nameValueCollection.Remove("APDPrevLstTmplt");
			UriBuilder uriBuilder = new UriBuilder(CommonUtilities.CurrentUri.GetLeftPart(UriPartial.Path));
			uriBuilder.Query = CommonUtilities.ToQueryString(nameValueCollection, appendToExistingQueryString: false).Substring(1);
			PickerRedirect(uriBuilder.ToString());
		}
		if (val == null)
		{
			return;
		}
		try
		{
			View = (string.IsNullOrEmpty(ListViewName) ? val.DefaultView : val.Views[ListViewName]);
		}
		catch (ArgumentException)
		{
			View = val.DefaultView;
			ListViewName = View.Title;
		}
		if (View == null)
		{
			ULS.SendTraceTag(1443398u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.ConfigureXsltView - no view can be found in list '{0}' with ID '{1}' at web '{2}'", val.Title, val.ID, val.ParentWebUrl);
			return;
		}
		ULS.SendTraceTag(895758444u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureXsltView - using View '{0}' for '{1}'", View.Title, val.ID);
		if (string.IsNullOrEmpty(ListViewName))
		{
			ListViewName = View.Title;
		}
		PreviousListTemplate = val.BaseTemplate;
		ConfigureXsltViewRenderMode(View, isViewSwitched);
	}

	private void ConfigureChildControls()
	{
		ULS.SendTraceTag(895758386u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureChildControls - start");
		ObjectSerializer currentObjectSerializer = CurrentObjectSerializer;
		if (currentObjectSerializer == null)
		{
			ULS.SendTraceTag(895758387u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.ConfigureChildControls - missing context object!");
		}
		else
		{
			if (isConfigured)
			{
				return;
			}
			ULS.SendTraceTag(895758390u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureChildControls - configuring child controls for '{0}'", currentObjectSerializer.Id);
			AssetPickerHelpers.RegisterHiddenAssetPickerViewState(HttpContext.Current, ((Control)(object)this).Page);
			switch (currentObjectSerializer.Type)
			{
			case "SPFolder":
			case "SPList":
				if (!errorMessagePlaceholder.Visible && !ShouldUseObjectList(currentObjectSerializer))
				{
					ULS.SendTraceTag(895758438u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureChildControls - Using XsltListViewWebPart");
					xslviews = AssetPickerHelpers.GetXslViews(currentObjectSerializer.List);
					objectList1.Visible = false;
					((Control)(object)GridViewPager1).Visible = false;
					((Control)(object)XsltListView).Visible = true;
					if (View == null)
					{
						ULS.SendTraceTag(895758439u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetPickerDialog.ConfigureChildControls - could not determine View for '{0}'", currentObjectSerializer.Id);
						displayErrorMessage(Resources.GetString("AssetPickerDialogMissingViews"), clearPreviousErrors: true);
						return;
					}
					if (!string.IsNullOrEmpty(ListViewName) && !string.Equals(ListViewName, View.Title, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(1340378u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureChildControls - reconfiguring the XSLT after switching the view in the list.");
						ConfigureXsltView(isViewSwitched: true);
					}
					XsltListViewWebPart xsltListView = XsltListView;
					((DataFormWebPart)xsltListView).ParameterBindings = ((DataFormWebPart)xsltListView).ParameterBindings + View.ParameterBindings;
					ConfigureParameterBindings(currentObjectSerializer);
					((DataFormWebPart)XsltListView).ListDisplayName = currentObjectSerializer.List.Title;
					((DataFormWebPart)XsltListView).ListUrl = currentObjectSerializer.Url;
					((BaseXsltListWebPart)XsltListView).WebId = currentObjectSerializer.Web.ID;
					if (SPUtility.ContextCompatibilityLevel >= 15 && ((Control)(object)this).Page.IsPostBack)
					{
						((Control)(object)this).DataBind(raiseOnDataBinding: true);
					}
					break;
				}
				goto default;
			default:
				((Control)(object)XsltListView).Visible = false;
				if (!errorMessagePlaceholder.Visible)
				{
					ULS.SendTraceTag(895758644u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureChildControls - Using ObjectList for '{0}'", currentObjectSerializer.Id);
					UseObjectList();
					ObjectList1.ObjectToolbar = Toolbar14;
					((Control)(object)this).OnDataBinding(new EventArgs());
				}
				else
				{
					ULS.SendTraceTag(895758645u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AssetPickerDialog.ConfigureChildControls - Displaying error message for '{0}'", currentObjectSerializer.Id);
					ObjectList1.Visible = false;
					((Control)(object)GridViewPager1).Visible = false;
					((Control)(object)XsltListView).Visible = false;
				}
				break;
			}
			isConfigured = true;
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				Toolbar14.Visible = true;
			}
			ULS.SendTraceTag(895758646u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureChildControls - finished");
		}
	}

	private void ConfigureXsltViewRenderMode(SPView view, bool isViewSwitched)
	{
		XsltListView.ViewFlag = "1";
		((Part)(object)XsltListView).ChromeType = PartChromeType.None;
		XsltListView.DisableViewSelectorMenu = true;
		XsltListView.DisableSaveAsNewViewButton = true;
		XsltListView.InplaceSearchEnabled = false;
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			((BaseXsltListWebPart)XsltListView).ViewGuid = View.ID.ToString();
			if (isViewSwitched)
			{
				ULS.SendTraceTag(1443399u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureXsltViewRenderMode -Cleaning up data source to ensure we get the right set of items for new view.");
				((DataFormWebPart)XsltListView).CleanUpDataSource();
			}
			ULS.SendTraceTag(1382239u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureXsltViewRenderMode - Using client rendering in XLV");
			((DataFormWebPart)XsltListView).XmlDefinition = view.SchemaXml;
			((BaseXsltListWebPart)XsltListView).JSLink = "assetpickers.js";
			XsltListView.ResetClientRender();
			if (XsltListView.View != null)
			{
				XsltListView.View.TabularView = false;
				if (!string.IsNullOrEmpty(XsltListView.View.JSLink))
				{
					((BaseXsltListWebPart)XsltListView).JSLink = XsltListView.View.JSLink + "|" + ((BaseXsltListWebPart)XsltListView).JSLink;
				}
			}
			PerformFiltering();
			((DataFormWebPart)XsltListView).GetDataSource();
		}
		if (XsltListView.ServerRender || SPUtility.ContextCompatibilityLevel < 15)
		{
			ULS.SendTraceTag(1340377u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureXsltViewRenderMode - Using XSL rendering");
			((DataFormWebPart)XsltListView).XslLink = "/_layouts/xsl/AssetPicker.xsl";
			XsltListView.ServerRender = true;
			if (!string.IsNullOrEmpty(view.ParameterBindings) && view.ParameterBindings.Contains("Viewing") && view.ParameterBindings.Contains("Thumbs"))
			{
				ULS.SendTraceTag(895758641u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureXsltViewRenderMode - View is an 'Asset Library Thumbnails'");
				AssetPickerHelpers.EnsureThumbnailSizes(view, view.ParentList);
				ViewingMode = "Thumbs";
				((DataFormWebPart)XsltListView).XmlDefinition = view.SchemaXml;
			}
			else
			{
				ULS.SendTraceTag(895758643u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureXsltViewRenderMode - View being rendered using Picker tabular xsl");
				ViewingMode = "Details";
				SetXsltViewXml(ViewingMode, view.SchemaXml);
			}
			PerformFiltering();
		}
		else if (isViewSwitched)
		{
			((DataFormWebPart)XsltListView).InvalidateView();
		}
	}

	private void PerformFiltering()
	{
		if (View != null && View.ParentList is SPDocumentLibrary)
		{
			StartFilteringOnFileExtensions();
		}
		else
		{
			StopFilteringOnFileExtensions();
		}
	}

	private void SetXsltViewXml(string viewingMode, string viewSchemaXml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(viewSchemaXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("View");
		if (viewingMode.Equals("Thumbs", StringComparison.OrdinalIgnoreCase))
		{
			xmlNode.Attributes["BaseViewID"].Value = "40";
		}
		else
		{
			xmlNode.Attributes["BaseViewID"].Value = "4";
		}
		((DataFormWebPart)XsltListView).XmlDefinition = xmlDocument.OuterXml;
	}

	private void ConfigureDialogLocation()
	{
		ConfigureDialogLocation(null);
	}

	private void ConfigureDialogLocation(string objectId)
	{
		if (locationIsConfigured)
		{
			return;
		}
		ULS.SendTraceTag(895758706u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureDialogLocation - start with object Id '{0}'", objectId);
		string text = ((Page)this).Request.QueryString["AssetUrl"];
		string text2 = SPHttpUtility.UrlKeyValueDecode(((Page)this).Request.QueryString["List"]);
		string text3 = SPHttpUtility.UrlKeyValueDecode(((Page)this).Request.QueryString["MDWeb"]);
		string text4 = ((Page)this).Request.QueryString["RootFolder"];
		_ = string.Empty;
		if (GoToLocationUrl.IsUrlProtocolOnly(text))
		{
			text = null;
		}
		ObjectSerializer objectSerializer = null;
		if (!string.IsNullOrEmpty(objectId))
		{
			objectSerializer = ObjectSerializer.GetObjectSerializer(objectId);
			ClearLastFailedUrls();
			ULS.SendTraceTag(895758707u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureDialogLocation - used objectid to set location: '{0}'", objectSerializer.Url);
		}
		if (!string.IsNullOrEmpty(text4))
		{
			text = text4;
		}
		if (objectSerializer == null && !string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(913273648u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureDialogLocation using AssetUrl: '{0}'", text);
			objectSerializer = setContextToUrl(text);
		}
		else if (objectSerializer == null && !string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(895758708u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureDialogLocation using WebId: '{0}' ListId: '{1}'", text3, text2);
			objectSerializer = GetContextFromGuid(text3, text2);
			if (!string.IsNullOrEmpty(text4) && text4.ToUpperInvariant().CompareTo(objectSerializer.Url.ToUpperInvariant()) != 0 && SPFolderHierarchy.TryGetFolderByUrl(objectSerializer.Web, text4, fCheckIfExists: true, out var folder))
			{
				objectSerializer = ObjectSerializer.GetObjectSerializer(folder);
			}
			if (objectSerializer == null)
			{
				string formattedString = Resources.GetFormattedString("AssetPickerDialogContextNotFound", text3, text2);
				displayErrorMessage(formattedString);
			}
			else
			{
				if (!((Control)(object)this).Page.IsPostBack && objectSerializer.Folder != null && objectSerializer.Folder.ProgID == "Sharepoint.VideoSet")
				{
					objectSerializer = ObjectSerializer.GetObjectSerializer(objectSerializer.Folder.ParentFolder);
					if (objectSerializer != null)
					{
						handleRedirect(SPUrlUtility.CombineUrl(GetCurrentContextHostUrl(), objectSerializer.Url));
					}
				}
				setContextToObject(objectSerializer);
			}
		}
		else if (objectSerializer == null && !string.IsNullOrEmpty(text3) && string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(895758709u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureDialogLocation using WebId: '{0}' ListId: '{1}'", text3, text2);
			objectSerializer = GetContextFromGuid(text3, text2);
		}
		else if (objectSerializer == null && !string.IsNullOrEmpty(text4))
		{
			ULS.SendTraceTag(895758713u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureDialogLocation using root folder: '{0}'", text4);
			objectSerializer = setContextToUrl(text4);
		}
		if (objectSerializer == null && ((Control)(object)this).Page.IsPostBack)
		{
			objectSerializer = CurrentObjectSerializer;
		}
		if (objectSerializer == null)
		{
			ObjectSerializer objectSerializer2 = null;
			if ("false" != ((Page)this).Request.QueryString["DefaultToLastUsedLocation"])
			{
				ULS.SendTraceTag(895758714u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureDialogLocation looking for last remembered location");
				objectSerializer2 = getLastRememberedLocation();
			}
			if (objectSerializer2 == null)
			{
				SPWeb web = SPContext.Current.Web;
				ULS.SendTraceTag(913273650u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureDialogLocation: Could not find any existing asset, remembered asset location or default look in location.  Defaulting dialog to the current web [{0}]", (web == null) ? "{SPContext.Current.Web is null}" : web.Title);
				if (SetDefaultLocationForImagesOrMedia && SPUtility.ContextCompatibilityLevel >= 15)
				{
					List<SPDocumentLibrary> actionableDocumentLibraries = CommonUtilities.GetActionableDocumentLibraries(web, requireAddListItemsPermissions: false);
					List<string> suggestedContentBrowserLocations = AssetPickerLinksMenu.GetSuggestedContentBrowserLocations(((Control)(object)this).Page);
					int bestDefaultAssetLibraryIndex = CommonUtilities.GetBestDefaultAssetLibraryIndex(web, actionableDocumentLibraries, suggestedContentBrowserLocations);
					if (bestDefaultAssetLibraryIndex >= 0)
					{
						objectSerializer2 = ObjectSerializer.GetObjectSerializer(web.Lists[((SPList)actionableDocumentLibraries[bestDefaultAssetLibraryIndex]).ID]);
					}
					else if (suggestedContentBrowserLocations != null && suggestedContentBrowserLocations.Count > 0)
					{
						LinksMenu.RaisePostBackEvent(suggestedContentBrowserLocations[0]);
						return;
					}
				}
				if (objectSerializer2 == null)
				{
					objectSerializer2 = ObjectSerializer.GetObjectSerializer(web);
				}
			}
			objectSerializer = objectSerializer2;
		}
		setContextToObject(objectSerializer);
		ConfigureAssetGoToLocationUrl(objectSerializer, text);
		LocationIsConfigured = true;
	}

	private void ConfigureAssetGoToLocationUrl(ObjectSerializer currentLocationObject, string urlToGoTo)
	{
		assetGoToLocationUrl.SetCurrentObject(currentLocationObject);
		if (!string.IsNullOrEmpty(LastFailedInputUrl))
		{
			displayUrlError(LastFailedInputUrl, LastFailedRedirectUrl);
			ClearLastFailedUrls();
		}
		else if (!string.IsNullOrEmpty(urlToGoTo) && !((Control)(object)this).Page.IsPostBack)
		{
			string text = PrepareUrlStringForComparison(currentLocationObject.Url);
			string text2 = PrepareUrlStringForComparison(urlToGoTo);
			if (!text.EndsWith(text2, StringComparison.Ordinal))
			{
				bool flag;
				try
				{
					flag = Uri.TryCreate(text2, UriKind.RelativeOrAbsolute, out var _) && CurrentObjectSerializer.Web.GetFile(text2).Exists;
				}
				catch (ArgumentException)
				{
					flag = false;
				}
				catch (UriFormatException)
				{
					flag = false;
				}
				catch (FileNotFoundException)
				{
					flag = false;
				}
				if (!flag)
				{
					displayUrlError(SPUrlUtility.CombineUrl(GetCurrentContextHostUrl(), urlToGoTo), null);
				}
			}
			assetGoToLocationUrl.LocationUrl = urlToGoTo;
		}
		else
		{
			assetGoToLocationUrl.LocationUrl = currentLocationObject.Url;
		}
	}

	private static string PrepareUrlStringForComparison(string url)
	{
		if (url != null)
		{
			return UrlUtility.EnsureTrailingSlash(url.ToUpperInvariant());
		}
		return null;
	}

	private ObjectSerializer getLastRememberedLocation()
	{
		ObjectSerializer result = null;
		string assetLastLocationPropertyKey = getAssetLastLocationPropertyKey(selectingImages);
		string text = string.Empty;
		if (!string.IsNullOrEmpty(assetLastLocationPropertyKey))
		{
			text = CommonUtilities.GetFromUserProfileStorage<string>(assetLastLocationPropertyKey, useCurrentWeb: true);
			if (!string.IsNullOrEmpty(text))
			{
				result = GoToLocationUrl.GetObjectFromUrl(text);
			}
		}
		ULS.SendTraceTag(913273649u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.getLastRememberedLocation: Looked for last remembered asset location from user info Key=[{0}] Value=[{1}]", assetLastLocationPropertyKey, (text == null) ? "{Not Found}" : text);
		return result;
	}

	private void ConfigureParameterBindings(ObjectSerializer smo)
	{
		ULS.SendTraceTag(895758896u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: start");
		string text = CommonUtilities.EnsureEndsWithPathSeparator(smo.List.ParentWebUrl) + smo.List.Forms[(PAGETYPE)4].Url;
		string text2 = null;
		string text3 = "false";
		switch (smo.Type)
		{
		case "SPFolder":
			text2 = CommonUtilities.EnsureEndsWithPathSeparator(smo.Folder.ServerRelativeUrl);
			if (((SPSecurableObject)smo.Folder.ParentWeb.Lists[smo.Folder.ParentListId]).DoesUserHavePermissions((SPBasePermissions)549756011007L))
			{
				text3 = "true";
			}
			break;
		case "SPListItem":
			text2 = ((smo.ListItem.Folder != null) ? smo.ListItem.Folder.ServerRelativeUrl : smo.ListItem.ParentList.RootFolder.ServerRelativeUrl);
			break;
		case "SPFile":
			text2 = smo.File.ParentFolder.ServerRelativeUrl;
			break;
		default:
			text2 = CommonUtilities.EnsureEndsWithPathSeparator(smo.List.RootFolder.ServerRelativeUrl);
			if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request.QueryString["RootFolder"]))
			{
				text2 = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(((Control)(object)this).Page.Request.QueryString["RootFolder"]);
			}
			if (((SPSecurableObject)smo.List).DoesUserHavePermissions((SPBasePermissions)549756011007L))
			{
				text3 = "true";
			}
			break;
		}
		((DataFormWebPart)XsltListView).ParameterValues.Set("URL_ItemDisplay", text);
		if (((Control)(object)this).Page != null)
		{
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "APD_DisplayUrl", text);
		}
		ULS.SendTraceTag(895758897u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: URL_ItemDisplay={0}", text);
		((DataFormWebPart)XsltListView).ParameterValues.Set("ParentId", SPHttpUtility.EcmaScriptStringLiteralEncode(smo.Parent));
		if (((Control)(object)this).Page != null)
		{
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "APD_LibraryId", SPHttpUtility.HtmlEncode(smo.Parent));
		}
		ULS.SendTraceTag(895758898u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: ParentId={0}", smo.Parent);
		((DataFormWebPart)XsltListView).ParameterValues.Set("URL_Library", text2);
		if (((Control)(object)this).Page != null)
		{
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "APD_LibraryUrl", text2);
		}
		ULS.SendTraceTag(895758899u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: URL_Library={0}", text2);
		string pickerPagePath = GetPickerPagePath(smo);
		((DataFormWebPart)XsltListView).ParameterValues.Set("PagePathFinal", pickerPagePath);
		if (((Control)(object)this).Page != null)
		{
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "APD_PagePath", pickerPagePath);
		}
		ULS.SendTraceTag(895758900u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: APD_PagePath={0}", pickerPagePath);
		((DataFormWebPart)XsltListView).ParameterValues.Set("Picking", "yes");
		ULS.SendTraceTag(895758901u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: Picking=yes");
		((DataFormWebPart)XsltListView).ParameterValues.Set("ThumbStyle", ThumbNailStyle);
		if (((Control)(object)this).Page != null)
		{
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "APDThumbNailStyle", SPHttpUtility.HtmlEncode(ThumbNailStyle));
		}
		ULS.SendTraceTag(895758902u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: ThumbStyle={0}", ThumbNailStyle);
		((DataFormWebPart)XsltListView).ParameterValues.Set("Viewing", ViewingMode);
		ULS.SendTraceTag(895758903u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: Viewing={0}", ViewingMode);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		SPList list = smo.List;
		SPDocumentLibrary val = (SPDocumentLibrary)(object)((list is SPDocumentLibrary) ? list : null);
		if (val != null && val.ThumbnailsEnabled)
		{
			num = val.ThumbnailSize;
			num2 = val.WebImageWidth;
			num3 = val.WebImageHeight;
		}
		((DataFormWebPart)XsltListView).ParameterValues.Set("ThumbnailSize", num.ToString(CultureInfo.InvariantCulture));
		ULS.SendTraceTag(895758947u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: ThumbnailSize={0}", num.ToString(CultureInfo.InvariantCulture));
		((DataFormWebPart)XsltListView).ParameterValues.Set("WebImageWidth", num2.ToString(CultureInfo.InvariantCulture));
		ULS.SendTraceTag(895758948u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: WebImageWidth={0}", num2.ToString(CultureInfo.InvariantCulture));
		((DataFormWebPart)XsltListView).ParameterValues.Set("WebImageHeight", num3.ToString(CultureInfo.InvariantCulture));
		ULS.SendTraceTag(895758949u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: WebImageHeight={0}", num3.ToString(CultureInfo.InvariantCulture));
		((DataFormWebPart)XsltListView).ParameterValues.Set("CanEdit", text3);
		ULS.SendTraceTag(895758966u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: CanEdit={0}", text3);
		((DataFormWebPart)XsltListView).ParameterValues.Set("NoAnnouncements", SPResource.GetString("SMGenericEmptyMessage", new object[0]));
		((DataFormWebPart)XsltListView).ParameterValues.Set("NoAnnouncementsHowTo", string.Empty);
		ULS.SendTraceTag(895758967u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.ConfigureParameterBindings: finished");
		((DataFormWebPart)XsltListView).ParameterValues.Set("FolderUrlAdditionalQueryString", StateValuesQueryStringSegment);
		((DataFormWebPart)XsltListView).ParameterValues.Set("RootFolder", smo.Url);
		if (isListChangedOnPostBack)
		{
			((DataFormWebPart)XsltListView).ParameterValues.Set("dvt_firstrow", "1");
			((DataFormWebPart)XsltListView).ParameterValues.Set("dvt_nextpagedata", string.Empty);
			((DataFormWebPart)XsltListView).ParameterValues.Set("dvt_prevpagedata", string.Empty);
			((DataFormWebPart)XsltListView).ParameterValues.Set("dvt_startposition", string.Empty);
		}
	}

	private string GetPickerPagePath(ObjectSerializer smo)
	{
		string text = null;
		switch (smo.Type)
		{
		case "SPFolder":
			text = ((Control)(object)this).Page.Request.RawUrl;
			text = RemoveQP("RootFolder", text);
			text = RemoveQP("FolderCTID", text);
			break;
		case "SPListItem":
			text = CommonUtilities.ConcatUrls(smo.Site.Url, smo.ListItem.ParentList.RootFolder.ServerRelativeUrl);
			text = ((((Control)(object)this).Page == null) ? "" : ("?" + ((Control)(object)this).Page.Request.QueryString));
			break;
		case "SPFile":
			text = CommonUtilities.ConcatUrls(smo.Site.Url, smo.File.Item.ParentList.RootFolder.ServerRelativeUrl);
			text = ((((Control)(object)this).Page == null) ? "" : ("?" + ((Control)(object)this).Page.Request.QueryString));
			break;
		default:
			text = CommonUtilities.ConcatUrls(smo.Site.Url, AssetPickerPageServerRelativeUrl);
			text += ((((Control)(object)this).Page == null) ? "" : ("?" + ((Control)(object)this).Page.Request.QueryString));
			text = RemoveQP("RootFolder", text);
			text = RemoveQP("FolderCTID", text);
			break;
		}
		text = UpdateStateValuesInQueryString(text);
		return text + "&";
	}

	private void StartFilteringOnFileExtensions()
	{
		if (!((Control)(object)XsltListView).Visible || string.IsNullOrEmpty(((DataFormWebPart)XsltListView).XmlDefinition) || FileExtensions.Count == 0)
		{
			return;
		}
		ULS.SendTraceTag(947481972u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StartFilteringOnFileExtensions: XmlDefinition before={0}", ((DataFormWebPart)XsltListView).XmlDefinition);
		string value = string.Format(CultureInfo.InvariantCulture, "<Neq><FieldRef Name=\"ProgId\"/><Value Type=\"Text\">{0}</Value></Neq>", new object[1] { "Sharepoint.VideoSet" });
		StringBuilder stringBuilder = new StringBuilder(500);
		bool flag = "Image".Equals(AssetTypeToBeSelected, StringComparison.OrdinalIgnoreCase);
		if (flag)
		{
			stringBuilder.Append("<And>");
		}
		stringBuilder.Append("<Or>");
		stringBuilder.Append("<In>");
		stringBuilder.Append("<FieldRef Name=\"File_x0020_Type\"></FieldRef>");
		stringBuilder.Append("<Values>");
		foreach (string fileExtension in FileExtensions)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Value Type=\"Text\">{0}</Value>", new object[1] { fileExtension }));
		}
		stringBuilder.Append("</Values>");
		stringBuilder.Append("</In>");
		stringBuilder.Append("<IsNull><FieldRef Name=\"File_x0020_Type\"></FieldRef></IsNull>");
		stringBuilder.Append("</Or>");
		if (flag)
		{
			stringBuilder.Append(value);
			stringBuilder.Append("</And>");
		}
		ULS.SendTraceTag(947481973u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StartFilteringOnFileExtensions: file extension filter={0}", stringBuilder.ToString());
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(((DataFormWebPart)XsltListView).XmlDefinition)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = xmlDocument.ChildNodes.Item(0);
		ULS.SendTraceTag(947481975u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StartFilteringOnFileExtensions: viewXml before={0}", xmlNode.OuterXml);
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("//Query");
		if (xmlNode2 == null)
		{
			XmlElement xmlElement = xmlDocument.CreateElement("Query");
			xmlElement.InnerXml = "<Where>" + stringBuilder.ToString() + "</Where>";
			xmlNode.AppendChild(xmlElement);
			ULS.SendTraceTag(947481976u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StartFilteringOnFileExtensions: when no query new View={0}", xmlNode.OuterXml);
			((DataFormWebPart)XsltListView).XmlDefinition = xmlNode.OuterXml;
		}
		else
		{
			ULS.SendTraceTag(947481977u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StartFilteringOnFileExtensions: existing Query={0}", xmlNode2.OuterXml);
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("/Where");
			if (xmlNode3 == null)
			{
				XmlElement xmlElement2 = xmlDocument.CreateElement("Where");
				xmlElement2.InnerXml = stringBuilder.ToString();
				xmlNode2.AppendChild(xmlElement2);
				ULS.SendTraceTag(947481978u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StartFilteringOnFileExtensions: when query exists new View={0}", xmlNode.OuterXml);
				((DataFormWebPart)XsltListView).XmlDefinition = xmlNode.OuterXml;
			}
			else
			{
				XmlElement xmlElement3 = xmlDocument.CreateElement("Where");
				xmlElement3.InnerXml = xmlNode3.InnerXml + "<And>" + stringBuilder.ToString() + "</And>";
				xmlNode2.ReplaceChild(xmlElement3, xmlNode3);
				ULS.SendTraceTag(947482160u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StartFilteringOnFileExtensions: when query and where exist new View={0}", xmlNode.OuterXml);
				((DataFormWebPart)XsltListView).XmlDefinition = xmlNode.OuterXml;
			}
		}
		ULS.SendTraceTag(947482161u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StartFilteringOnFileExtensions: XmlDefinition after={0}", ((DataFormWebPart)XsltListView).XmlDefinition);
	}

	private void StopFilteringOnFileExtensions()
	{
		FileExtensions.Clear();
		ULS.SendTraceTag(947482162u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AssetPickerDialog.StopFilteringOnFileExtensions: filtering stopped.");
	}

	private string RemoveQP(string qpname, string url)
	{
		int num = url.IndexOf(qpname, StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return url;
		}
		int num2 = url.IndexOf('&', num);
		checked
		{
			if (num > 0 && url.ToCharArray(num - 1, 1)[0] == '&')
			{
				num--;
			}
			url = url.Substring(0, num) + ((num2 == -1) ? "" : url.Substring(num2));
			return RemoveQP(qpname, url);
		}
	}

	private void initToolbar()
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			if (toolbarPlaceholder == null)
			{
				return;
			}
			toolbarPlaceholder.Controls.Add(GetViewSelector());
			if (CurrentObjectSerializer == null)
			{
				return;
			}
			bool isSamePort;
			string uploadLinkSource = GetUploadLinkSource(out isSamePort);
			if (!string.IsNullOrEmpty(uploadLinkSource))
			{
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("SPAN");
				string formattedString = Resources.GetFormattedString("AssetPickerDialogUploadLabel", HttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, "var dOpt={{url: '{0}', args: null, dialogReturnValueCallback:RefreshPage, showMaximized:true, showClose:true, autoSize:false}}; SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() {{SP.UI.ModalDialog.showModalDialog(dOpt);}}); return false;", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(uploadLinkSource) })), "AddNewItemLink");
				htmlGenericControl.InnerHtml = formattedString;
				if (!isSamePort)
				{
					htmlGenericControl.Attributes["data-ieonly"] = "1";
				}
				toolbarPlaceholder.Controls.Add(htmlGenericControl);
			}
		}
		else
		{
			initToolbar14();
		}
	}

	private void initToolbar14()
	{
		if (toolbar1 == null)
		{
			toolbar1 = new Toolbar();
		}
		if (toolbar1.Initialized)
		{
			return;
		}
		toolbar1.AddSpacerTable = false;
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(AssetPickerBaseState), "g_APD_CurrentListUrl", "var g_APD_CurrentListUrl = '" + SPEncode.ScriptEncode(SmtUrlGenerator.GetNavLink(CurrentObjectSerializer)) + "';");
		}
		toolbar1.Add(GetViewSelector());
		if (CurrentObjectSerializer != null)
		{
			bool isSamePort;
			string uploadLinkSource = GetUploadLinkSource(out isSamePort);
			if (!string.IsNullOrEmpty(uploadLinkSource))
			{
				string text = Resources.GetString("AssetPickerToolbarUploadButton");
				ToolbarButton toolbarButton = new ToolbarButton("Upload", text, text, null, "/_layouts/Images/Upload.gif", text, null, null, displayState: true, enabledState: true, ToolbarButton.TriState.None);
				toolbarButton.AttachEvent("href", "javascript:void(0)");
				toolbarButton.AttachEvent("onclick", string.Format(CultureInfo.InvariantCulture, "var dOpt={{url: '{0}', args: null, dialogReturnValueCallback:RefreshPage, showMaximized:true, showClose:true, autoSize:false}}; SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() {{SP.UI.ModalDialog.showModalDialog(dOpt);}}); return false;", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(uploadLinkSource) }));
				toolbarButton.ID = "AddNewItemLink";
				toolbar1.Add(toolbarButton);
			}
		}
		toolbar1.Visible = true;
		toolbar1.Initialized = true;
	}

	private ToolbarViewSelectionDropdown GetViewSelector()
	{
		ToolbarViewSelectionDropdown toolbarViewSelectionDropdown = CreateToolbarSelectionButton(CurrentObjectSerializer, null);
		toolbarViewSelectionDropdown.CurrentView = ((View == null) ? ListViewName : View.Title);
		toolbarViewSelectionDropdown.Text = toolbarViewSelectionDropdown.CurrentViewDisplayName;
		toolbarViewSelectionDropdown.ShowDropDownLabel = false;
		toolbarViewSelectionDropdown.ForceImageSize = false;
		toolbarViewSelectionDropdown.Image = null;
		toolbarViewSelectionDropdown.RightAligned = true;
		return toolbarViewSelectionDropdown;
	}

	private string GetUploadLinkSource(out bool isSamePort)
	{
		string text = null;
		isSamePort = true;
		try
		{
			text = ((CurrentObjectSerializer.Folder != null) ? SmtUrlGenerator.GetFolderNewItemLink(CurrentObjectSerializer.Folder) : SmtUrlGenerator.GetListNewItemLink(CurrentObjectSerializer));
			text = CommonUtilities.ConvertToAbsoluteUrl(text, SPContext.Current.Site, unescape: false);
			if (!string.IsNullOrEmpty(InitialHost) && SPUtility.IsCompatibilityLevel15Up && !IsSameHost(out var _, out isSamePort))
			{
				text = null;
			}
		}
		catch (ArgumentException)
		{
		}
		return text;
	}

	private static string GetRootFolder(ObjectSerializer smo)
	{
		return smo.Type switch
		{
			"SPList" => smo.List.RootFolder.ServerRelativeUrl, 
			"SPFolder" => smo.Folder.ServerRelativeUrl, 
			"SPListItem" => smo.ListItem.ParentList.RootFolder.ServerRelativeUrl, 
			_ => string.Empty, 
		};
	}

	private ToolbarViewSelectionDropdown CreateToolbarSelectionButton(ObjectSerializer smo, List<SPView> views)
	{
		string id = smo.Id;
		string menuText = "???";
		string text = Resources.GetString("SmtViews");
		string accessKey = Resources.GetString("SmtOLViewMenuAccessKey");
		string width = "120px";
		ToolbarViewSelectionDropdown toolbarViewSelectionDropdown = new ToolbarViewSelectionDropdown(((Control)(object)this).ID + "ViewSelection", menuText, text, accessKey, "/_layouts/images/blank.gif", text, null, width, displayState: true, enabledState: true, id, null, (Control)(object)this);
		if (views != null)
		{
			toolbarViewSelectionDropdown.SpecialViews = views;
		}
		toolbarViewSelectionDropdown.RenderCompactly = true;
		toolbarViewSelectionDropdown.UseSpan = true;
		return toolbarViewSelectionDropdown;
	}

	private static string getParent(string nodeContext)
	{
		string result = nodeContext;
		if (!string.IsNullOrEmpty(nodeContext))
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(contextSite, nodeContext);
			if (objectSerializer != null && objectSerializer.DoesObjectExist)
			{
				result = objectSerializer.Parent;
			}
		}
		return result;
	}

	private string GetStateValue(string keyName)
	{
		return ((Control)(object)this).ViewState[keyName] as string;
	}

	private void SetStateValue(string keyName, string value)
	{
		((Control)(object)this).ViewState[keyName] = value;
	}

	private void CopyStateValuesFromQueryString()
	{
		string[] array = queryStringValuesToStatePersist;
		foreach (string text in array)
		{
			string text2 = ((Page)this).Request.QueryString[text];
			if (!string.IsNullOrEmpty(text2) && text.ToUpperInvariant().Contains("URL"))
			{
				text2 = SPHttpUtility.UrlKeyValueDecode(text2);
			}
			SetStateValue(text, text2);
		}
		ReturnItemFields = GetListFromString(GetStateValue("ReturnItemFields"));
		FileExtensions = GetListFromString(GetStateValue("APDExts"));
	}

	private string GetStateValuesQueryStringSegment(bool includeUrls)
	{
		StringBuilder url = new StringBuilder();
		string[] array = queryStringValuesToStatePersist;
		foreach (string text in array)
		{
			bool flag = text.ToUpperInvariant().Contains("URL");
			if (includeUrls || !flag || text.Equals("APRemoteUrl", StringComparison.OrdinalIgnoreCase))
			{
				AddQueryStringParameterToUrl(ref url, text, GetStateValue(text), flag);
			}
		}
		return url.ToString();
	}

	private string UpdateStateValuesInQueryString(string queryString)
	{
		string[] array = queryStringValuesToStatePersist;
		foreach (string qpname in array)
		{
			queryString = RemoveQP(qpname, queryString);
		}
		queryString += StateValuesQueryStringSegment;
		return queryString;
	}

	private void OnItemSelected()
	{
		string selectedText;
		string selectedPrompt;
		string selectedItemFieldsJSON;
		string selectedPath = (selectedText = (selectedPrompt = (selectedItemFieldsJSON = string.Empty)));
		string resultClientScript = GetResultClientScript(ref selectedPath, ref selectedText, ref selectedPrompt, ref selectedItemFieldsJSON);
		bool flag = SPUtility.IsCompatibilityLevel15Up && IsReturningSelectedValue && string.IsNullOrEmpty(selectedPrompt);
		AssetPickerDialogReturnValue assetPickerDialogReturnValue = null;
		if (flag)
		{
			assetPickerDialogReturnValue = new AssetPickerDialogReturnValue(selectedPath, selectedText, selectedItemFieldsJSON);
			if (!string.IsNullOrEmpty(InitialHost) && (!IsSameHost(out var initialUri, out var isSamePort) || !isSamePort))
			{
				UriBuilder uriBuilder = new UriBuilder(CommonUtilities.ConcatUrls(initialUri.ToString(), AssetPickerPageServerRelativeUrl));
				CrossDomainReturnValue = assetPickerDialogReturnValue;
				uriBuilder.Query += GetStateValuesQueryStringSegment(includeUrls: true);
				handleRedirect(uriBuilder.ToString(), skipCrossSiteCollectionWarning: true);
			}
		}
		if (flag)
		{
			CloseDialogWithSelectedValue(assetPickerDialogReturnValue);
		}
		else
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(AssetPickerDialog), "ButtonAssetPickerCloseDialog", resultClientScript);
		}
	}

	private bool IsSameHost(out Uri initialUri, out bool isSamePort)
	{
		bool flag = Uri.TryCreate(InitialHost, UriKind.Absolute, out initialUri) && initialUri.Host.Equals(CommonUtilities.CurrentUri.Host, StringComparison.OrdinalIgnoreCase);
		isSamePort = flag && initialUri.Port == CommonUtilities.CurrentUri.Port;
		return flag;
	}

	internal bool IsPublishFileNeeded()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		SPList contextList = GetContextList();
		if (contextList != null && (!contextList.EnableMinorVersions || (int)contextList.DraftVersionVisibility == 0))
		{
			return false;
		}
		SPFile file = null;
		SPWeb web = SPContext.Current.Web;
		if (web != null && web.TryGetFile(assetGoToLocationUrl.LocationUrl, out file) && (int)file.Level != 1)
		{
			return true;
		}
		return false;
	}

	private void CloseDialogWithSelectedValue(AssetPickerDialogReturnValue returnValue)
	{
		if (isPublicSite && openFilePublishDialog)
		{
			string script = PublicSitesPublishDialog.OpenDialogScriptForAssetPicker(returnValue);
			((Page)this).ClientScript.RegisterClientScriptBlock(((Control)(object)this).Page.GetType(), "PublicSitesPublishForAssetPicker", script, addScriptTags: true);
			return;
		}
		((Control)(object)this).Context.Response.Write(string.Format(CultureInfo.InvariantCulture, "<script type='text/javascript'>var returnValue = {{AssetUrl:\"{0}\",AssetText:\"{1}\",ListItemFields:\"{2}\"}};window.frameElement.commonModalDialogClose(1, returnValue);</script>", new object[3]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(returnValue.AssetUrl),
			SPHttpUtility.EcmaScriptStringLiteralEncode(returnValue.AssetText),
			SPHttpUtility.EcmaScriptStringLiteralEncode(returnValue.ListItemFields)
		}));
		((Control)(object)this).Context.Response.Flush();
		((Control)(object)this).Context.Response.End();
	}
}
