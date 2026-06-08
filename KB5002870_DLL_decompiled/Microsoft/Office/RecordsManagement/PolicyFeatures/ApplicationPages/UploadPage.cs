using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class UploadPage : LayoutsPageBase
{
	protected enum ClientSource
	{
		SpAppsIM,
		Html5DragDrop,
		MultiFileUploadDialog,
		EasyUpload
	}

	private const string GuidRegex = "^([a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}|\\([a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}\\)|\\{[a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}\\}|[a-fA-F\\d]{32})$";

	private const string GuidRegexSp = "^\\{0[x|X][a-fA-F\\d]{8},(0[x|X][a-fA-F\\d]{4},){2}\\{(0[x|X][a-fA-F\\d]{2},){7}0[x|X][a-fA-F\\d]{2}\\}\\}$";

	private static Guid s_guidUseSPResourcePath = new Guid("{9BFDB871-60DF-4EF0-B334-EF7B0F1E5A41}");

	protected HtmlInputFile InputFile;

	protected HyperLink ListTitle;

	protected TextBox CheckInComment;

	protected CheckBox OverwriteSingle;

	protected CheckBox OverwriteMultiple;

	protected Control SingleItemSection;

	protected Control MultipleItemSection;

	protected InputFormSection VersionCommentSection;

	protected PlaceHolder MultipleUploadWarning;

	protected HyperLink UploadMultipleLink;

	protected Literal PostURL;

	protected Literal ConfirmationURL;

	protected Literal Destination;

	protected bool customPage;

	protected string customBreadcrumb;

	private SPContentTypeId m_ctId = SPContentTypeId.Empty;

	protected string avReportURL = "";

	protected string strListTitle = "";

	private SPWeb m_web;

	private bool m_isMountedFolder;

	private bool m_checkedIfMounted;

	protected DropDownList AvailableDocLibs;

	protected HyperLink OpenWithExplorerLink;

	protected bool isGeneralUploadInit;

	protected bool isGeneralUploadValue;

	private string m_folderUrl;

	private SPFolder m_folder;

	protected SPDocumentLibrary m_list;

	private bool currentAssetFolderUpdated;

	private bool isFileSuccessfullyUploaded;

	protected bool MultipleUploadMode
	{
		get
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				return SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "MultipleUpload") == "1";
			}
			return false;
		}
	}

	protected bool AllowMultipleUploads => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "AllowMultipleUploads") != "0";

	protected bool IsAJAX => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "IsAjax") == "1";

	protected bool IsGeneralUpload
	{
		get
		{
			if (!isGeneralUploadInit)
			{
				isGeneralUploadValue = SPUtility.IsCompatibilityLevel15Up && SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "List") == null;
				isGeneralUploadInit = true;
			}
			return isGeneralUploadValue;
		}
	}

	private bool IsMountedFolder
	{
		get
		{
			if (!m_checkedIfMounted)
			{
				GetMountedWebIfNecessary();
			}
			return m_isMountedFolder;
		}
	}

	private SPWeb PrivateWeb
	{
		get
		{
			if (!m_checkedIfMounted)
			{
				GetMountedWebIfNecessary();
			}
			return m_web;
		}
	}

	protected bool EnableMultiFileUploadDialog
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)this).Web.Site.CompatibilityLevel >= 15 && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MultiFileUploadDialog) && !CurrentListHasRequiredField && !((SPList)CurrentList).ContentTypesEnabled && AllowMultipleUploads)
			{
				return true;
			}
			return false;
		}
	}

	protected bool CurrentListHasRequiredField
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			foreach (SPField item in (SPBaseCollection)((SPList)CurrentList).Fields)
			{
				SPField val = item;
				if (IsCustomEditableField(val) && val.Required)
				{
					return true;
				}
			}
			return false;
		}
	}

	protected string QueryTitle => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Title");

	protected virtual string SourceUrl => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");

	private bool IsSimpleList
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			if (IsSolutionCatalog)
			{
				return true;
			}
			if (CurrentList == null)
			{
				return false;
			}
			foreach (SPField item in (SPBaseCollection)((SPList)CurrentList).Fields)
			{
				SPField field = item;
				if (IsCustomEditableField(field))
				{
					return false;
				}
			}
			bool flag = false;
			PropertyInfo property = ((object)CurrentList).GetType().GetProperty("ForceDefaultContentType");
			if (property != null)
			{
				MethodInfo getMethod = property.GetGetMethod();
				if (getMethod != null)
				{
					flag = (bool)getMethod.Invoke(CurrentList, null);
				}
			}
			if (!flag && ((SPList)CurrentList).ContentTypesEnabled && ((SPBaseCollection)((SPList)CurrentList).ContentTypes).Count > 1)
			{
				return false;
			}
			return true;
		}
	}

	protected bool IsPictureLibrary
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			if (!IsGeneralUpload)
			{
				return (int)((SPList)CurrentList).BaseTemplate == 109;
			}
			return false;
		}
	}

	protected bool IsTemplateCatalog
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between Unknown and I4
			if (!IsGeneralUpload)
			{
				if ((int)((SPList)CurrentList).BaseTemplate != 114)
				{
					return (int)((SPList)CurrentList).BaseTemplate == 111;
				}
				return true;
			}
			return false;
		}
	}

	protected bool IsWebPartCatalog
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			if (!IsGeneralUpload)
			{
				return (int)((SPList)CurrentList).BaseTemplate == 113;
			}
			return false;
		}
	}

	protected bool IsMasterPageCatalog
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			if (!IsGeneralUpload)
			{
				return (int)((SPList)CurrentList).BaseTemplate == 116;
			}
			return false;
		}
	}

	protected bool IsSolutionCatalog
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			if (!IsGeneralUpload)
			{
				return (int)((SPList)CurrentList).BaseTemplate == 121;
			}
			return false;
		}
	}

	protected bool IsAppPackageList => !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "AppPackages"));

	protected string RedirectUrl => PrivateWeb.Site.MakeFullUrl(((SPList)CurrentList).DefaultViewUrl);

	protected virtual string CurrentFolderServerRelativeUrl
	{
		get
		{
			if (m_folderUrl == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "RootFolder");
				if (!string.IsNullOrEmpty(value))
				{
					m_folderUrl = value;
				}
				else
				{
					m_folderUrl = ((SPList)CurrentList).RootFolder.ServerRelativeUrl;
				}
			}
			return m_folderUrl;
		}
	}

	protected SPFolder CurrentFolder
	{
		get
		{
			if (m_folder == null)
			{
				m_folder = PrivateWeb.GetFolder(SPResourcePath.FromDecodedUrl(CurrentFolderServerRelativeUrl));
			}
			return m_folder;
		}
		set
		{
			m_folder = value;
			if (value != null)
			{
				m_folderUrl = m_folder.ServerRelativeUrl;
			}
			else
			{
				m_folderUrl = null;
			}
		}
	}

	protected virtual SPDocumentLibrary CurrentList
	{
		get
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			if (m_list == null)
			{
				if (IsGeneralUpload)
				{
					if (AvailableDocLibs != null && AvailableDocLibs.SelectedItem != null)
					{
						string value = AvailableDocLibs.SelectedItem.Value;
						if (!string.IsNullOrEmpty(value))
						{
							if (!Guid.TryParse(value, out var result) || Guid.Empty == result)
							{
								throw new SPException(SPResource.GetString("ListGone", new object[0]));
							}
							ref SPDocumentLibrary list = ref m_list;
							SPList obj = PrivateWeb.Lists[result];
							list = (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
							if (m_list == null)
							{
								throw new SPException(SPResource.GetString("NotInDocLib", new object[0]));
							}
							CurrentFolder = ((SPList)m_list).RootFolder;
						}
					}
				}
				else
				{
					string text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)this).Request, "List");
					if (text != null)
					{
						if (!TryParseGuid(text, out var guid))
						{
							throw new SPException(SPResource.GetString("ListGone", new object[0]));
						}
						SPList obj2 = PrivateWeb.Lists[guid];
						SPDocumentLibrary val = (SPDocumentLibrary)(object)((obj2 is SPDocumentLibrary) ? obj2 : null);
						if (val == null)
						{
							throw new SPException(SPResource.GetString("NotInDocLib", new object[0]));
						}
						m_list = val;
					}
				}
			}
			return m_list;
		}
	}

	protected override bool SupportsReadOnlySite => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)69632;

	protected override bool RequireDefaultLayoutsRights => false;

	protected bool IsFileSuccessfullyUploaded => isFileSuccessfullyUploaded;

	protected override void OnPreInit(EventArgs e)
	{
		if (!customPage && !IsAJAX)
		{
			string customUploadPage = PrivateWeb.CustomUploadPage;
			if (!string.IsNullOrEmpty(customUploadPage))
			{
				try
				{
					((Page)this).Server.Transfer(customUploadPage);
				}
				catch (Exception)
				{
				}
			}
		}
		((LayoutsPageBase)this).OnPreInit(e);
	}

	private void GetMountedWebIfNecessary()
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		m_checkedIfMounted = true;
		SPContext val = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : null);
		if (val != null)
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UploadAspxGetMountedFolderWeb", TaggingUtilities.ReserveTag(6046227u), TaggingUtilities.ReserveTag(6046228u), TaggingUtilities.ReserveTag(6046229u), (SPLogType)0);
			try
			{
				if (HttpContext.Current.Request.HttpMethod == "POST")
				{
					if (!SPUtility.ValidateFormDigest())
					{
						string message = string.Format(CultureInfo.InvariantCulture, "UploadAspxGetMountedFolderWeb: FormDigestValidationFailed. QueryString:({0})", new object[1] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046230u), message);
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
					}
					val.Web.AllowUnsafeUpdates = true;
				}
				m_web = val.Web;
				m_isMountedFolder = true;
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "UploadAspxGetMountedFolderWeb: exception thrown. QueryString:({0}). e:({1})", new object[2]
				{
					(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
					ex
				});
				sPReliabilityMonitor.UnexpectedFailure(message2);
			}
		}
		if (m_web == null)
		{
			m_web = ((UnsecuredLayoutsPageBase)this).Web;
		}
	}

	protected bool IsCustomEditableField(SPField field)
	{
		if (field.InternalName != "Title" && field.CanBeDisplayedInEditForm && !field.DefaultListField && !StsCompareStrings(field.GetProperty("ShowInEditForm"), "FALSE"))
		{
			return true;
		}
		return false;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Invalid comparison between Unknown and I4
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(e);
		if (SPUtility.IsCompatibilityLevel15Up && !((Page)this).IsPostBack && !IsAJAX && (SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "MultipleUpload") == "1" || MultipleUploadMode))
		{
			throw new SPException(SPResource.GetString("MultipleUploadNotSupported", new object[0]));
		}
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)CurrentList;
		if (IsGeneralUpload && !((Page)this).IsPostBack)
		{
			PopulateAvailableDocLibs();
		}
		if (CurrentList == null || ((Page)this).IsPostBack)
		{
			return;
		}
		if (!IsAJAX)
		{
			ListTitle.Text = SPHttpUtility.HtmlEncode(((SPList)CurrentList).Title);
			ListTitle.NavigateUrl = ((SPList)CurrentList).DefaultViewUrl;
			if (!string.IsNullOrEmpty(((SPList)CurrentList).Title))
			{
				strListTitle = SPHttpUtility.HtmlEncode(((SPList)CurrentList).Title + " - ");
			}
			string text = ((!((SPList)CurrentList).EnableVersioning) ? ((UnsecuredLayoutsPageBase)this).GetResourceString("upload_document_overwrite_file", new object[0]) : ((UnsecuredLayoutsPageBase)this).GetResourceString("upload_document_overwrite_version", new object[0]));
			string text2 = null;
			if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				text2 = PrivateWeb.Url + "/_layouts/inplview.aspx?Cmd=ClosePopUI";
			}
			if (AllowMultipleUploads && MultipleUploadMode)
			{
				OverwriteMultiple.Text = SPHttpUtility.HtmlEncode(text);
				MultipleItemSection.Visible = true;
				SingleItemSection.Visible = false;
				foreach (SPField item in (SPBaseCollection)((SPList)CurrentList).Fields)
				{
					SPField val = item;
					if (val.Required && val.CanBeDisplayedInEditForm)
					{
						MultipleUploadWarning.Visible = true;
					}
				}
				string text3 = PrivateWeb.Url + "/_vti_bin/shtml.dll/" + ((SPList)CurrentList).Forms[(PAGETYPE)8].Url;
				PostURL.Text = SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(text3, true)));
				ConfirmationURL.Text = SPHttpUtility.HtmlEncode((text2 != null) ? text2 : ((SourceUrl != null) ? SourceUrl : RedirectUrl));
			}
			else
			{
				if (!((SPList)CurrentList).EnableVersioning)
				{
					((Control)(object)VersionCommentSection).Visible = false;
				}
				OverwriteSingle.Text = SPHttpUtility.HtmlEncode(text);
				if (!SPUtility.IsCompatibilityLevel15Up && AllowMultipleUploads)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Upload.aspx?MultipleUpload=1&List=");
					stringBuilder.Append(((SPList)CurrentList).ID.ToString());
					if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
					{
						stringBuilder.Append("&IsDlg=1");
					}
					stringBuilder.Append("&RootFolder=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(CurrentFolderServerRelativeUrl));
					if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
					{
						stringBuilder.Append("&Source=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
					}
					else if (SourceUrl != null)
					{
						stringBuilder.Append("&Source=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SourceUrl));
					}
					UploadMultipleLink.Visible = ((SPSecurableObject)CurrentList).DoesUserHavePermissions((SPBasePermissions)68719476736L);
					UploadMultipleLink.NavigateUrl = stringBuilder.ToString();
				}
				else if (UploadMultipleLink != null)
				{
					UploadMultipleLink.Visible = false;
				}
			}
			Destination.Text = SPHttpUtility.HtmlEncode(CurrentFolderServerRelativeUrl);
			if (SPUtility.IsCompatibilityLevel15Up && OpenWithExplorerLink != null)
			{
				OpenWithExplorerLink.Visible = (int)((SPList)CurrentList).BaseType == 1 && (int)((SPList)CurrentList).BaseTemplate != 119 && !IsSolutionCatalog && !IsGeneralUpload && AllowMultipleUploads && ((SPSecurableObject)CurrentList).DoesUserHavePermissions((SPBasePermissions)68719476736L);
			}
		}
		else
		{
			OnSubmit(null, null);
		}
	}

	private void PopulateAvailableDocLibs()
	{
		AvailableDocLibs.Items.Clear();
		List<SPDocumentLibrary> actionableDocumentLibraries = GetActionableDocumentLibraries(PrivateWeb, requireAddListItemsPermissions: true);
		foreach (SPDocumentLibrary item in actionableDocumentLibraries)
		{
			AvailableDocLibs.Items.Add(new ListItem(((SPList)item).Title, ((SPList)item).ID.ToString()));
		}
		int bestDefaultIndex = GetBestDefaultIndex(actionableDocumentLibraries);
		if (bestDefaultIndex > 0)
		{
			AvailableDocLibs.SelectedIndex = bestDefaultIndex;
		}
	}

	internal static List<SPDocumentLibrary> GetActionableDocumentLibraries(SPWeb web, bool requireAddListItemsPermissions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0074: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between I4 and Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between I4 and Unknown
		using (new SuppressAccessDeniedRedirectInScope())
		{
			List<SPDocumentLibrary> list = new List<SPDocumentLibrary>();
			foreach (SPList item in (SPBaseCollection)web.Lists)
			{
				SPList val = item;
				try
				{
					SPDocumentLibrary val2 = (SPDocumentLibrary)(object)((val is SPDocumentLibrary) ? val : null);
					if (val2 != null && !((SPList)val2).Hidden && 1 == (int)((SPList)val2).BaseType && 119 != (int)((SPList)val2).BaseTemplate && !val2.IsCatalog && (!requireAddListItemsPermissions || (requireAddListItemsPermissions && val.DoesUserHavePermissions((SPBasePermissions)2, false))))
					{
						list.Add(val2);
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ULS.SendExceptionTag(3690954u, GetExceptionCategory(), (Exception)(object)ex3, "An exception was generated while populating the list of available libraries to upload.");
				}
			}
			return list;
		}
	}

	protected virtual int GetBestDefaultIndex(List<SPDocumentLibrary> lists)
	{
		if (lists != null)
		{
			for (int i = 0; i < lists.Count; i++)
			{
				if (((SPList)lists[i]).IsSiteAssetsLibrary)
				{
					return i;
				}
			}
		}
		return -1;
	}

	protected void UpdateCurrentFolderIfNeeded()
	{
		//IL_01f2: Expected O, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		if (currentAssetFolderUpdated || !IsGeneralUpload || SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "AssetPageFolder") == null)
		{
			return;
		}
		currentAssetFolderUpdated = true;
		SPDocumentLibrary currentList = CurrentList;
		if (currentList == null || !((SPList)currentList).IsSiteAssetsLibrary)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		try
		{
			Uri uri = new Uri(value);
			value = uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
			value = "/" + value;
		}
		catch (UriFormatException)
		{
			return;
		}
		string extension = Path.GetExtension(value);
		if (!string.IsNullOrEmpty(extension))
		{
			value = value.Substring(0, value.LastIndexOf(extension, StringComparison.Ordinal));
		}
		string serverRelativeUrl = PrivateWeb.ServerRelativeUrl;
		if (value.StartsWith(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			value = value.Substring(serverRelativeUrl.Length);
		}
		try
		{
			if (value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				value = value.Substring(1);
			}
			string[] array = value.Split('/');
			SPFolder val = null;
			string serverRelativeUrl2 = ((SPList)currentList).RootFolder.ServerRelativeUrl;
			string text = null;
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				text = ((!string.IsNullOrEmpty(text)) ? (text + "/" + text2) : text2);
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(new Guid("82CE971B-CD39-495B-8932-EDC626B2E324"), "12/31/2016", "UploadPage.UpdateCurrentFolderIfNeededKillSwitchId"))
				{
					SPResourcePath val2 = SPUrlUtility.CombineUrl(SPResourcePath.FromDecodedUrl(serverRelativeUrl2), SPResourcePath.FromDecodedUrl(text));
					val = PrivateWeb.GetFolder(val2);
				}
				else
				{
					string text3 = Path.Combine(serverRelativeUrl2, text);
					val = PrivateWeb.GetFolder(text3);
				}
				if (!val.Exists)
				{
					SPFolderCreationInformation val3 = new SPFolderCreationInformation();
					val3.Overwrite = true;
					val.ParentFolder.SubFolders.Add(val.Path, val3);
				}
			}
			if (val != null)
			{
				CurrentFolder = val;
			}
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendExceptionTag(3690955u, GetExceptionCategory(), (Exception)(object)ex3, "An exception was generated while updating the upload folder to an Asset location. Using the root folder instead.");
		}
	}

	protected virtual void PreProcessOfSingleFileUpload()
	{
	}

	protected virtual void PostProcessOfSingleFileUpload()
	{
	}

	protected virtual void OnSubmit(object o, EventArgs e)
	{
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(3690956u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Called.");
		if (SPUtility.IsCompatibilityLevel15Up && !IsAJAX && (SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "MultipleUpload") == "1" || MultipleUploadMode))
		{
			throw new SPException(SPResource.GetString("MultipleUploadNotSupported", new object[0]));
		}
		bool isMySite = CurrentList != null && (int)((SPList)CurrentList).BaseTemplate == 700;
		bool isMountedFolder = IsMountedFolder;
		if (!IsAJAX)
		{
			if (MultipleUploadMode)
			{
				if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
				{
					((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
					((Control)(object)this).Context.Response.Flush();
					((Control)(object)this).Context.Response.End();
				}
				else
				{
					SPUtility.Redirect(RedirectUrl, (SPRedirectFlags)17, ((Control)(object)this).Context);
				}
				return;
			}
			bool flag = false;
			bool flag2 = false;
			string text = string.Empty;
			string fileData = GetFileData(InputFile.PostedFile, "SingleFileForm", isMySite);
			try
			{
				ULS.SendTraceTag(3690957u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Start: {0}", fileData);
				LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800961u), TaggingUtilities.ReserveTag(6046231u), TaggingUtilities.ReserveTag(4800962u));
				ULS.PerfmonIncrement(PCID.SingleFileUploadStart, 1L);
				SPUserEngagement.WriteLog("FileUploadSingleAttempt", (Dictionary<string, object>)null);
				((Control)(object)this).Page.Validate();
				if (!((Control)(object)this).Page.IsValid)
				{
					flag2 = true;
					text = "Page.Validate() failed";
					LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800963u), TaggingUtilities.ReserveTag(6046232u), TaggingUtilities.ReserveTag(4800964u));
					return;
				}
				SPLongOperation val = new SPLongOperation((Page)(object)this);
				try
				{
					val.Begin();
					UpdateCurrentFolderIfNeeded();
					PreProcessOfSingleFileUpload();
					SPFile val2 = null;
					isFileSuccessfullyUploaded = true;
					try
					{
						val2 = UploadFile();
					}
					catch (Exception ex)
					{
						isFileSuccessfullyUploaded = false;
						if (ex is PathTooLongException)
						{
							SPException ex2 = new SPException(ex.Message, -2130245272);
							throw ex2;
						}
						throw;
					}
					finally
					{
						PostProcessOfSingleFileUpload();
					}
					if (val2 != null)
					{
						try
						{
							if ((IsSimpleList && (int)val2.Level != 255) || val2.Item == null)
							{
								if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
								{
									if (IsSolutionCatalog && val2.Name != null && val2.Name.Length > 4 && val2.Name.Substring(val2.Name.Length - 4).ToLower(CultureInfo.InvariantCulture) == ".wsp")
									{
										flag = true;
										OnSubmitSolution(val, val2);
									}
									else
									{
										string serverRelativeUrl = val2.ServerRelativeUrl;
										string text2 = ((serverRelativeUrl.IndexOf(".", StringComparison.Ordinal) > 0) ? SPUtility.MapToIcon(PrivateWeb, serverRelativeUrl, string.Empty, (IconSize)0) : "icgen.gif");
										string text3 = string.Format(CultureInfo.InvariantCulture, "retVal = {{}};\r\n                                                retVal['newFileUrl'] = \"{0}\";\r\n                                                retVal['isFolder'] = \"false\";\r\n                                                retVal['newFileSize'] = {1};\r\n                                                retVal['newFileIcon'] = \"{2}\";\r\n                                                window.frameElement.commitPopup(retVal);", new object[3]
										{
											SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrl),
											val2.Length,
											SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
										});
										flag = true;
										val.EndScript(text3);
									}
								}
								else
								{
									flag = true;
									val.End(RedirectUrl, (SPRedirectFlags)17, ((Control)(object)this).Context, (string)null);
								}
							}
							else
							{
								flag = true;
								val.End(GetEditFormUrl(val2), (SPRedirectFlags)0, ((Control)(object)this).Context, (string)null, ((UnsecuredLayoutsPageBase)this).IsDialogMode ? "window.frameElement.overrideDialogResult(1 /*ok*/);" : null);
							}
							return;
						}
						catch (FileNotFoundException)
						{
							if (!string.IsNullOrEmpty(avReportURL))
							{
								flag2 = true;
								text = "Infected file is uploaded for the first time and failed to be cleaned";
								LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800965u), TaggingUtilities.ReserveTag(6046233u), TaggingUtilities.ReserveTag(4800966u));
								val.End(GetEditFormUrl(val2), (SPRedirectFlags)0, ((Control)(object)this).Context, (string)null, ((UnsecuredLayoutsPageBase)this).IsDialogMode ? "window.frameElement.overrideDialogResult(1 /*ok*/);" : null);
								return;
							}
							throw;
						}
					}
					text = "'file' is null";
					return;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex4)
			{
				if (ex4 is DirectoryNotFoundException)
				{
					flag2 = true;
					text = "Trying to create a file in a location that doesn't exists";
					LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(6104321u), TaggingUtilities.ReserveTag(6104322u), TaggingUtilities.ReserveTag(6104323u));
				}
				if (ex4 is UnauthorizedAccessException)
				{
					flag2 = true;
					text = "Unauthorized access";
					LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(6156935u), TaggingUtilities.ReserveTag(6156936u), TaggingUtilities.ReserveTag(6156937u));
				}
				SPException ex5 = (SPException)(object)((ex4 is SPException) ? ex4 : null);
				if (ex5 != null)
				{
					switch (ex5.ErrorCode)
					{
					case -2147023080:
					case -2130575282:
					case -2130245277:
					case -2130239147:
						flag2 = true;
						text = "Site has exceeded its maximum file storage limit";
						LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800967u), TaggingUtilities.ReserveTag(6046234u), TaggingUtilities.ReserveTag(4800968u));
						break;
					case -2130575245:
						flag2 = true;
						text = "The uploaded file contains invalid characters which are not allowed";
						LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800969u), TaggingUtilities.ReserveTag(6046235u), TaggingUtilities.ReserveTag(4800970u));
						break;
					case -2130245272:
						flag2 = true;
						text = "The uploaded file's name causes the path to exceed the 260 character URL path limit or the 128 character single item limit";
						LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800971u), TaggingUtilities.ReserveTag(6046236u), TaggingUtilities.ReserveTag(4800972u));
						break;
					case -2147018894:
					case -2130245250:
						flag2 = true;
						text = "File is opened in client or WAC and the user tries to upload and overwrite the file";
						LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800973u), TaggingUtilities.ReserveTag(6046237u), TaggingUtilities.ReserveTag(4800974u));
						break;
					case -2147221018:
					case -2130245276:
						flag2 = true;
						text = "File type has been blocked for SharePoint Online";
						LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800975u), TaggingUtilities.ReserveTag(6046238u), TaggingUtilities.ReserveTag(4800976u));
						break;
					case -2130247151:
						flag2 = true;
						text = "A file with the name ... already exists";
						LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800977u), TaggingUtilities.ReserveTag(6046239u), TaggingUtilities.ReserveTag(4800978u));
						break;
					case -2130575306:
					case -2130245362:
						flag2 = true;
						text = "Trying to overwrite an existing file which is checked out by someone else";
						LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800979u), TaggingUtilities.ReserveTag(6046240u), TaggingUtilities.ReserveTag(4800980u));
						break;
					case -2147024608:
						flag2 = true;
						text = "A later version of this item has already been modified.";
						LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(6156938u), TaggingUtilities.ReserveTag(6156939u), TaggingUtilities.ReserveTag(6156940u));
						break;
					}
				}
				if (!flag2)
				{
					text = ex4.ToString();
				}
				throw;
			}
			finally
			{
				if (flag)
				{
					ULS.SendTraceTag(3690963u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Success: {0}", fileData);
					LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800981u), TaggingUtilities.ReserveTag(6046241u), TaggingUtilities.ReserveTag(4800982u));
					ULS.PerfmonIncrement(PCID.SingleFileUploadSuccess, 1L);
					SPUserEngagement.WriteLog("FileUploadSingleSuccess", (Dictionary<string, object>)null);
				}
				else if (flag2)
				{
					ULS.SendTraceTag(4231959u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit ExpectedFailure: {0}&Failure={1}", fileData, text);
					ULS.PerfmonIncrement(PCID.SingleFileUploadSuccess, 1L);
					SPUserEngagement.WriteLog("FileUploadSingleFail", (Dictionary<string, object>)null);
				}
				else
				{
					ULS.SendTraceTag(4231960u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Failure: {0}&Failure={1}", fileData, text);
					LogSingleFileUploadMonitorTag(isMySite, isMountedFolder, TaggingUtilities.ReserveTag(4800983u), TaggingUtilities.ReserveTag(6046242u), TaggingUtilities.ReserveTag(4800984u));
					SPUserEngagement.WriteLog("FileUploadSingleFail", (Dictionary<string, object>)null);
				}
			}
		}
		ULS.SendTraceTag(3690958u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmitAjax: Total={0}", ((Page)this).Request.Files.Count);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		ClientSource clientSource = (ClientSource)Enum.Parse(typeof(ClientSource), ((Page)this).Request.Headers["ClientSource"]);
		switch (clientSource)
		{
		case ClientSource.SpAppsIM:
			SPUserEngagement.WriteLog("FileUploadSpAppsIMAttempt", new Dictionary<string, object> { 
			{
				"numberOfFiles",
				((Page)this).Request.Files.Count
			} });
			break;
		case ClientSource.Html5DragDrop:
			SPUserEngagement.WriteLog("FileUploadWebDragDropAttempt", new Dictionary<string, object> { 
			{
				"numberOfFiles",
				((Page)this).Request.Files.Count
			} });
			break;
		case ClientSource.EasyUpload:
			SPUserEngagement.WriteLog("FileUploadEasyUploadAttempt", new Dictionary<string, object> { 
			{
				"numberOfFiles",
				((Page)this).Request.Files.Count
			} });
			break;
		}
		if (((Page)this).Request.Files.Count > 1)
		{
			switch (clientSource)
			{
			case ClientSource.MultiFileUploadDialog:
				SPReliabilityMonitorBase.WriteUsageTag(5624280u, "MultiFileUploadDialog_MultipleFiles");
				break;
			case ClientSource.EasyUpload:
				SPReliabilityMonitorBase.WriteUsageTag(6104730u, "EasyUpload_MultipleFiles");
				break;
			}
		}
		int num = 0;
		for (int i = 0; i < ((Page)this).Request.Files.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(",");
			}
			HttpPostedFile httpPostedFile = ((Page)this).Request.Files[i];
			CheckInComment.Text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "CheckInComment", (SPRequestParameterSource)1);
			bool flag3 = false;
			bool flag4 = false;
			string text4 = string.Empty;
			string fileData2 = GetFileData(httpPostedFile, ((Page)this).Request.Headers["ClientSource"], isMySite, i + 1, ((Page)this).Request.Files.Count);
			try
			{
				switch (clientSource)
				{
				case ClientSource.SpAppsIM:
					ULS.SendTraceTag(3690959u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Start: {0}", fileData2);
					ULS.PerfmonIncrement(PCID.SPAppsIMFileUploadStart, 1L);
					break;
				case ClientSource.Html5DragDrop:
					ULS.SendTraceTag(3690960u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Start: {0}", fileData2);
					ULS.PerfmonIncrement(PCID.MultipleFileUploadStart, 1L);
					break;
				default:
					ULS.SendTraceTag(4532423u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Start: {0}", fileData2);
					ULS.PerfmonIncrement(PCID.MultipleFileUploadStart, 1L);
					break;
				}
				LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4800985u), TaggingUtilities.ReserveTag(6046243u), TaggingUtilities.ReserveTag(4800986u), TaggingUtilities.ReserveTag(4800987u), TaggingUtilities.ReserveTag(6046272u), TaggingUtilities.ReserveTag(4800988u), TaggingUtilities.ReserveTag(4800989u), TaggingUtilities.ReserveTag(6046273u), TaggingUtilities.ReserveTag(4800990u));
				SPFile val3 = UploadFile(httpPostedFile);
				if (val3 != null)
				{
					flag3 = true;
					num++;
					stringBuilder.Append("\"1\"");
				}
				else
				{
					text4 = "'file' is null";
					stringBuilder.Append("\"Unknown error\"");
				}
			}
			catch (Exception ex6)
			{
				if (ex6 is PathTooLongException)
				{
					flag4 = true;
					text4 = "The uploaded file's name causes the path to exceed the 260 character URL path limit or the 128 character single item limit";
					LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4800991u), TaggingUtilities.ReserveTag(6046274u), TaggingUtilities.ReserveTag(4800992u), TaggingUtilities.ReserveTag(4800993u), TaggingUtilities.ReserveTag(6046275u), TaggingUtilities.ReserveTag(4800994u), TaggingUtilities.ReserveTag(4800995u), TaggingUtilities.ReserveTag(6046276u), TaggingUtilities.ReserveTag(4801024u));
				}
				if (ex6 is UnauthorizedAccessException)
				{
					flag4 = true;
					text4 = "Unauthorized access.";
					LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(6156941u), TaggingUtilities.ReserveTag(6156942u), TaggingUtilities.ReserveTag(6156943u), TaggingUtilities.ReserveTag(6156944u), TaggingUtilities.ReserveTag(6156945u), TaggingUtilities.ReserveTag(6156946u), TaggingUtilities.ReserveTag(6156947u), TaggingUtilities.ReserveTag(6156948u), TaggingUtilities.ReserveTag(6156949u));
				}
				if (ex6 is DirectoryNotFoundException)
				{
					flag4 = true;
					text4 = "Trying to create a file in a location that doesn't exists";
					LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(6104324u), TaggingUtilities.ReserveTag(6104325u), TaggingUtilities.ReserveTag(6104326u), TaggingUtilities.ReserveTag(6104327u), TaggingUtilities.ReserveTag(6104328u), TaggingUtilities.ReserveTag(6104329u), TaggingUtilities.ReserveTag(6104330u), TaggingUtilities.ReserveTag(6104331u), TaggingUtilities.ReserveTag(6104332u));
				}
				SPException ex7 = (SPException)(object)((ex6 is SPException) ? ex6 : null);
				if (ex7 != null)
				{
					switch (ex7.ErrorCode)
					{
					case -2147023080:
					case -2130575282:
					case -2130245277:
					case -2130239147:
						flag4 = true;
						text4 = "Site has exceeded its maximum file storage limit";
						LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4801025u), TaggingUtilities.ReserveTag(6046277u), TaggingUtilities.ReserveTag(4801026u), TaggingUtilities.ReserveTag(4801027u), TaggingUtilities.ReserveTag(6046278u), TaggingUtilities.ReserveTag(4801028u), TaggingUtilities.ReserveTag(4801029u), TaggingUtilities.ReserveTag(6046279u), TaggingUtilities.ReserveTag(4801030u));
						break;
					case -2130575245:
						flag4 = true;
						text4 = "The uploaded file contains invalid characters which are not allowed";
						LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4801031u), TaggingUtilities.ReserveTag(6046280u), TaggingUtilities.ReserveTag(4801032u), TaggingUtilities.ReserveTag(4801033u), TaggingUtilities.ReserveTag(6046281u), TaggingUtilities.ReserveTag(4801034u), TaggingUtilities.ReserveTag(4801035u), TaggingUtilities.ReserveTag(6046282u), TaggingUtilities.ReserveTag(4801036u));
						break;
					case -2147018894:
					case -2130245250:
						flag4 = true;
						text4 = "File is opened in client or WAC and the user tries to upload and overwrite the file";
						LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4801037u), TaggingUtilities.ReserveTag(6046283u), TaggingUtilities.ReserveTag(4801038u), TaggingUtilities.ReserveTag(4801039u), TaggingUtilities.ReserveTag(6046284u), TaggingUtilities.ReserveTag(4801040u), TaggingUtilities.ReserveTag(4801041u), TaggingUtilities.ReserveTag(6046285u), TaggingUtilities.ReserveTag(4801042u));
						break;
					case -2147221018:
					case -2130245276:
						flag4 = true;
						text4 = "File type has been blocked for SharePoint Online";
						LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4801043u), TaggingUtilities.ReserveTag(6046286u), TaggingUtilities.ReserveTag(4801044u), TaggingUtilities.ReserveTag(4801045u), TaggingUtilities.ReserveTag(6046287u), TaggingUtilities.ReserveTag(4801046u), TaggingUtilities.ReserveTag(4801047u), TaggingUtilities.ReserveTag(6046288u), TaggingUtilities.ReserveTag(4801048u));
						break;
					case -2130247151:
						flag4 = true;
						text4 = "A file with the name ... already exists";
						LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4801049u), TaggingUtilities.ReserveTag(6046289u), TaggingUtilities.ReserveTag(4801050u), TaggingUtilities.ReserveTag(4801051u), TaggingUtilities.ReserveTag(6046290u), TaggingUtilities.ReserveTag(4801052u), TaggingUtilities.ReserveTag(4801053u), TaggingUtilities.ReserveTag(6046291u), TaggingUtilities.ReserveTag(4801054u));
						break;
					case -2130575306:
					case -2130245362:
						flag4 = true;
						text4 = "Trying to overwrite an existing file which is checked out by someone else";
						LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4801055u), TaggingUtilities.ReserveTag(6046292u), TaggingUtilities.ReserveTag(4801056u), TaggingUtilities.ReserveTag(4801057u), TaggingUtilities.ReserveTag(6046293u), TaggingUtilities.ReserveTag(4801058u), TaggingUtilities.ReserveTag(4801059u), TaggingUtilities.ReserveTag(6046294u), TaggingUtilities.ReserveTag(4801088u));
						break;
					case -2147024608:
						flag4 = true;
						text4 = "A later version of this item has already been modified.";
						LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(6156950u), TaggingUtilities.ReserveTag(6156951u), TaggingUtilities.ReserveTag(6156952u), TaggingUtilities.ReserveTag(6156953u), TaggingUtilities.ReserveTag(6156954u), TaggingUtilities.ReserveTag(6156955u), TaggingUtilities.ReserveTag(6156956u), TaggingUtilities.ReserveTag(6156957u), TaggingUtilities.ReserveTag(6156958u));
						break;
					}
				}
				if (!flag4)
				{
					text4 = ex6.ToString();
				}
				stringBuilder.Append("\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(ex6.Message)));
				stringBuilder.Append("\"");
			}
			finally
			{
				if (flag3)
				{
					switch (clientSource)
					{
					case ClientSource.SpAppsIM:
						ULS.SendTraceTag(3690961u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Success: {0}", fileData2);
						ULS.PerfmonIncrement(PCID.SPAppsIMFileUploadSuccess, 1L);
						break;
					case ClientSource.Html5DragDrop:
						ULS.SendTraceTag(3690962u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Success: {0}", fileData2);
						ULS.PerfmonIncrement(PCID.MultipleFileUploadSuccess, 1L);
						break;
					default:
						ULS.SendTraceTag(4532425u, GetExceptionCategory(), ULSTraceLevel.Monitorable, "UploadOnSubmit Success: {0}", fileData2);
						ULS.PerfmonIncrement(PCID.MultipleFileUploadSuccess, 1L);
						break;
					}
					LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4801089u), TaggingUtilities.ReserveTag(6046295u), TaggingUtilities.ReserveTag(4801090u), TaggingUtilities.ReserveTag(4801091u), TaggingUtilities.ReserveTag(6046296u), TaggingUtilities.ReserveTag(4801092u), TaggingUtilities.ReserveTag(4801093u), TaggingUtilities.ReserveTag(6046297u), TaggingUtilities.ReserveTag(4801094u));
				}
				else if (flag4)
				{
					string output = string.Format(CultureInfo.InvariantCulture, "UploadOnSubmit ExpectedFailure: {0}&Failure={1}", new object[2] { fileData2, text4 });
					switch (clientSource)
					{
					case ClientSource.SpAppsIM:
						ULS.SendTraceTag(4231961u, GetExceptionCategory(), ULSTraceLevel.Monitorable, output);
						ULS.PerfmonIncrement(PCID.SPAppsIMFileUploadSuccess, 1L);
						break;
					case ClientSource.Html5DragDrop:
						ULS.SendTraceTag(4231962u, GetExceptionCategory(), ULSTraceLevel.Monitorable, output);
						ULS.PerfmonIncrement(PCID.MultipleFileUploadSuccess, 1L);
						break;
					default:
						ULS.SendTraceTag(4532427u, GetExceptionCategory(), ULSTraceLevel.Monitorable, output);
						ULS.PerfmonIncrement(PCID.MultipleFileUploadSuccess, 1L);
						break;
					}
				}
				else
				{
					string output2 = string.Format(CultureInfo.InvariantCulture, "UploadOnSubmit Failure: {0}&Failure={1}", new object[2] { fileData2, text4 });
					switch (clientSource)
					{
					case ClientSource.SpAppsIM:
						ULS.SendTraceTag(4801095u, GetExceptionCategory(), ULSTraceLevel.Monitorable, output2);
						break;
					case ClientSource.Html5DragDrop:
						ULS.SendTraceTag(4801096u, GetExceptionCategory(), ULSTraceLevel.Monitorable, output2);
						break;
					default:
						ULS.SendTraceTag(4801097u, GetExceptionCategory(), ULSTraceLevel.Monitorable, output2);
						break;
					}
					LogMultipleFileUploadMonitorTag(isMySite, isMountedFolder, clientSource, TaggingUtilities.ReserveTag(4801098u), TaggingUtilities.ReserveTag(6046298u), TaggingUtilities.ReserveTag(4801099u), TaggingUtilities.ReserveTag(4801100u), TaggingUtilities.ReserveTag(6046299u), TaggingUtilities.ReserveTag(4801101u), TaggingUtilities.ReserveTag(4801102u), TaggingUtilities.ReserveTag(6046300u), TaggingUtilities.ReserveTag(4801103u));
				}
			}
		}
		if (num == ((Page)this).Request.Files.Count)
		{
			switch (clientSource)
			{
			case ClientSource.SpAppsIM:
				SPUserEngagement.WriteLog("FileUploadisSpAppsIMSuccess", new Dictionary<string, object> { 
				{
					"numberOfFiles",
					((Page)this).Request.Files.Count
				} });
				break;
			case ClientSource.Html5DragDrop:
				SPUserEngagement.WriteLog("FileUploadWebDragDropSuccess", new Dictionary<string, object> { 
				{
					"numberOfFiles",
					((Page)this).Request.Files.Count
				} });
				break;
			case ClientSource.EasyUpload:
				SPUserEngagement.WriteLog("FileUploadEasyUploadSuccess", new Dictionary<string, object> { 
				{
					"numberOfFiles",
					((Page)this).Request.Files.Count
				} });
				break;
			}
		}
		else
		{
			switch (clientSource)
			{
			case ClientSource.SpAppsIM:
				SPUserEngagement.WriteLog("FileUploadisSpAppsIMFail", new Dictionary<string, object>
				{
					{
						"numberOfFiles",
						((Page)this).Request.Files.Count
					},
					{
						"numberOfFilesFailed",
						((Page)this).Request.Files.Count - num
					}
				});
				break;
			case ClientSource.Html5DragDrop:
				SPUserEngagement.WriteLog("FileUploadWebDragDropFail", new Dictionary<string, object>
				{
					{
						"numberOfFiles",
						((Page)this).Request.Files.Count
					},
					{
						"numberOfFilesFailed",
						((Page)this).Request.Files.Count - num
					}
				});
				break;
			case ClientSource.EasyUpload:
				SPUserEngagement.WriteLog("FileUploadEasyUploadFail", new Dictionary<string, object>
				{
					{
						"numberOfFiles",
						((Page)this).Request.Files.Count
					},
					{
						"numberOfFilesFailed",
						((Page)this).Request.Files.Count - num
					}
				});
				break;
			}
		}
		stringBuilder.Append("]");
		((Control)(object)this).Context.Response.Write(stringBuilder.ToString());
		((Control)(object)this).Context.Response.Flush();
		((Control)(object)this).Context.Response.End();
	}

	private static void LogSingleFileUploadMonitorTag(bool isMySite, bool isMountedFolder, uint mySiteTag, uint mySiteMountedFolderTag, uint teamSiteTag)
	{
		if (isMySite)
		{
			if (isMountedFolder)
			{
				SPReliabilityMonitorBase.WriteRawTag(mySiteMountedFolderTag);
			}
			else
			{
				SPReliabilityMonitorBase.WriteRawTag(mySiteTag);
			}
		}
		else
		{
			SPReliabilityMonitorBase.WriteRawTag(teamSiteTag);
		}
	}

	private static void LogMultipleFileUploadMonitorTag(bool isMySite, bool isMountedFolder, ClientSource source, uint mySiteAppTag, uint mySiteMountedFolderAppTag, uint teamSiteAppTag, uint mySiteDragDropTag, uint mySiteMountedFolderDragDropTag, uint teamSiteDragDropTag, uint mySiteDialogTag, uint mySiteMountedFolderDialogTag, uint teamSiteDialogTag)
	{
		switch (source)
		{
		case ClientSource.SpAppsIM:
			if (isMySite)
			{
				if (isMountedFolder)
				{
					SPReliabilityMonitorBase.WriteRawTag(mySiteMountedFolderAppTag);
				}
				else
				{
					SPReliabilityMonitorBase.WriteRawTag(mySiteAppTag);
				}
			}
			else
			{
				SPReliabilityMonitorBase.WriteRawTag(teamSiteAppTag);
			}
			break;
		case ClientSource.Html5DragDrop:
			if (isMySite)
			{
				if (isMountedFolder)
				{
					SPReliabilityMonitorBase.WriteRawTag(mySiteMountedFolderDragDropTag);
				}
				else
				{
					SPReliabilityMonitorBase.WriteRawTag(mySiteDragDropTag);
				}
			}
			else
			{
				SPReliabilityMonitorBase.WriteRawTag(teamSiteDragDropTag);
			}
			break;
		case ClientSource.MultiFileUploadDialog:
		case ClientSource.EasyUpload:
			if (isMySite)
			{
				if (isMountedFolder)
				{
					SPReliabilityMonitorBase.WriteRawTag(mySiteMountedFolderDialogTag);
				}
				else
				{
					SPReliabilityMonitorBase.WriteRawTag(mySiteDialogTag);
				}
			}
			else
			{
				SPReliabilityMonitorBase.WriteRawTag(teamSiteDialogTag);
			}
			break;
		}
	}

	private static string GetFileData(HttpPostedFile file, string entryPoint, bool isMySite, int index = 1, int total = 1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "EntryPoint={0}&Index={1}&Total={2}&IsMySite={3}&FileSize=", entryPoint, index, total, isMySite);
		try
		{
			stringBuilder.Append(file.ContentLength);
		}
		catch
		{
			stringBuilder.Append("N/A");
		}
		stringBuilder.Append("&FileExtension=");
		try
		{
			stringBuilder.Append(Path.GetExtension(file.FileName));
		}
		catch
		{
			stringBuilder.Append("N/A");
		}
		return stringBuilder.ToString();
	}

	private void OnSubmitSolution(SPLongOperation longOperation, SPFile file)
	{
		int iD = ((SPItem)file.Item).ID;
		string text = file.Item.Properties["SolutionId"] as string;
		string text2 = file.Item.Properties["SolutionHash"] as string;
		string text3 = null;
		if (((UnsecuredLayoutsPageBase)this).Site != null && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && PrivateWeb != null && PrivateWeb.CurrentUser != null && PrivateWeb.CurrentUser.IsSiteAdmin && ((SPSecurableObject)PrivateWeb).DoesUserHavePermissions((SPBasePermissions)262144))
		{
			string uploadedSolutionOp = SPUtility.GetUploadedSolutionOp(((UnsecuredLayoutsPageBase)this).Site, text, text2);
			if (uploadedSolutionOp != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(CurrentFolderServerRelativeUrl);
				stringBuilder.Append("/Forms/Activate.aspx?IsDlg=1&op=");
				stringBuilder.Append(uploadedSolutionOp);
				stringBuilder.Append("&ID=");
				stringBuilder.Append(iD.ToString());
				if (SourceUrl != null)
				{
					stringBuilder.Append("&Source=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SourceUrl));
				}
				text3 = stringBuilder.ToString();
			}
		}
		if (text3 != null)
		{
			longOperation.End(text3, (SPRedirectFlags)0, ((Control)(object)this).Context, (string)null, ((UnsecuredLayoutsPageBase)this).IsDialogMode ? "window.frameElement.overrideDialogResult(1 /*ok*/);" : null);
		}
		else
		{
			longOperation.EndScript("window.frameElement.commitPopup();");
		}
	}

	private static string GetLeafName(string s)
	{
		int num = s.LastIndexOf('\\');
		if (num >= 0)
		{
			return s.Substring(num + 1);
		}
		return s;
	}

	protected virtual string GetEditFormUrl(SPFile spfile)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return GetEditFormUrl(PrivateWeb, (SPList)(object)CurrentList, CurrentFolder, m_ctId, CheckInComment.Text, spfile, SourceUrl, ((Page)this).Request);
	}

	internal unsafe static string GetEditFormUrl(SPWeb web, SPList currentList, SPFolder currentFolder, SPContentTypeId id, string comments, SPFile spfile, string sourceUrl, HttpRequest request)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		stringBuilder.Append(web.Url);
		stringBuilder.Append("/");
		stringBuilder.Append(currentList.Forms[(PAGETYPE)6].Url);
		stringBuilder.Append("?Mode=Upload");
		if (comments != null)
		{
			stringBuilder.Append("&CheckInComment=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(comments));
		}
		stringBuilder.Append("&ID=");
		stringBuilder.Append(((SPItem)spfile.Item).ID);
		stringBuilder.Append("&RootFolder=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(currentFolder.ServerRelativeUrl));
		if (id != SPContentTypeId.Empty)
		{
			stringBuilder.Append("&ContentTypeId=");
			stringBuilder.Append(((object)(*(SPContentTypeId*)(&id))/*cast due to .constrained prefix*/).ToString());
			flag = true;
		}
		if (sourceUrl != null)
		{
			stringBuilder.Append("&Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(sourceUrl));
		}
		string[] allKeys = request.QueryString.AllKeys;
		foreach (string text in allKeys)
		{
			if (text != "Source" && text != "Mode" && text != "CheckInComment" && text != "RootFolder" && text != "List" && text != "MultipleUpload" && text != "ID" && (!flag || !(text == "ContentTypeId")))
			{
				string[] values = request.QueryString.GetValues(text);
				foreach (string text2 in values)
				{
					stringBuilder.Append("&");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
				}
			}
		}
		return stringBuilder.ToString();
	}

	private SPFile UploadFile(HttpPostedFile requestFile, out string leafName, out SPVirusCheckStatus checkStatus, out string virusMessage)
	{
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected I4, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I4
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected I4, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		UpdateCurrentFolderIfNeeded();
		HttpPostedFile httpPostedFile;
		if (requestFile == null)
		{
			httpPostedFile = InputFile.PostedFile;
			if (httpPostedFile == null && ((Page)this).Request.Files.Count > 0)
			{
				httpPostedFile = ((Page)this).Request.Files[0];
			}
		}
		else
		{
			httpPostedFile = requestFile;
		}
		leafName = GetLeafName(httpPostedFile.FileName);
		string text = CurrentFolderServerRelativeUrl + "/" + leafName;
		SPFile file = PrivateWeb.GetFile(SPResourcePath.FromDecodedUrl(text));
		bool flag = false;
		if (file != null)
		{
			flag = file.Exists;
		}
		if (flag)
		{
			if (!OverwriteSingle.Checked)
			{
				SPUserEngagement.WriteLog("FileUploadFileExistsError", (Dictionary<string, object>)null);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FileAlreadyExistsError", new object[3]
				{
					file.Name,
					file.ModifiedBy,
					SPUtility.FormatDate(PrivateWeb, file.TimeLastModified, (SPDateFormat)0)
				}), -2130247151);
			}
			if (file.Item != null)
			{
				m_ctId = file.Item.ContentTypeId;
			}
			bool flag2 = false;
			string text2 = null;
			if ((int)file.CheckOutType != 2)
			{
				text2 = ((SPPrincipal)file.CheckedOutByUser).LoginName;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				if (text2 != ((SPPrincipal)PrivateWeb.CurrentUser).LoginName)
				{
					SPUserEngagement.WriteLog("FileUploadFileCheckedOutError", (Dictionary<string, object>)null);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FileAlreadyCheckedOutError", new object[3]
					{
						file.Name,
						text2,
						SPUtility.FormatDate(PrivateWeb, file.CheckedOutDate, (SPDateFormat)0)
					}), -2130245362);
				}
			}
			else if (((SPList)CurrentList).ForceCheckout)
			{
				file.CheckOut();
				flag2 = true;
			}
			try
			{
				SPFileSaveBinaryParameters val = new SPFileSaveBinaryParameters();
				val.CheckInComment = CheckInComment.Text;
				val.ThrowOnVirusFound = false;
				file.SaveBinary(httpPostedFile.InputStream, val);
				checkStatus = (SPVirusCheckStatus)(int)val.OutVirusCheckStatus;
				virusMessage = val.OutVirusCheckMessage;
				SQM.DpIncrementOne(SQMDP.DATAID_NUMSINGLEFILEUPLOADS);
			}
			catch (Exception)
			{
				if (flag2)
				{
					file.UndoCheckOut();
				}
				throw;
			}
			SPUserEngagement.WriteLog("FileUploadReplace", (Dictionary<string, object>)null);
			return file;
		}
		SPFileCollectionAddParameters val2 = new SPFileCollectionAddParameters();
		val2.Overwrite = OverwriteSingle.Checked;
		val2.CheckRequiredFields = true;
		val2.AutoCheckoutOnInvalidData = true;
		val2.CheckInComment = CheckInComment.Text;
		val2.ThrowOnVirusFound = false;
		file = CurrentFolder.Files.Add(SPResourcePath.FromDecodedUrl(leafName), httpPostedFile.InputStream, val2);
		checkStatus = (SPVirusCheckStatus)(int)val2.OutVirusCheckStatus;
		virusMessage = val2.OutVirusCheckMessage;
		return file;
	}

	private SPFile UploadFile()
	{
		return UploadFile(null);
	}

	private SPFile UploadFile(HttpPostedFile requestFile)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Invalid comparison between Unknown and I4
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		UpdateCurrentFolderIfNeeded();
		string text = "";
		string leafName;
		SPVirusCheckStatus checkStatus;
		string virusMessage;
		SPFile val = UploadFile(requestFile, out leafName, out checkStatus, out virusMessage);
		if (virusMessage != null)
		{
			string[] array = virusMessage.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
			switch (array.Length)
			{
			case 1:
				text = GetVersionedString15("FileScanError");
				virusMessage = array[0];
				break;
			case 2:
				text = array[0];
				virusMessage = virusMessage.Substring(array[0].Length);
				break;
			default:
				text = GetVersionedString15("FileScanError");
				break;
			}
			isFileSuccessfullyUploaded = false;
		}
		if (IsAJAX && (int)checkStatus != 0)
		{
			SPUserEngagement.WriteLog("FileUploadAjaxVirus", (Dictionary<string, object>)null);
			string text2 = ((!string.IsNullOrWhiteSpace(virusMessage)) ? virusMessage : ((!string.IsNullOrWhiteSpace(text)) ? text : GetVersionedString15("FileScanError")));
			throw new SPException(text2);
		}
		SPVirusReportStatus sPVirusReportStatus = SPVirusReportStatus.Clean;
		if ((int)checkStatus != 0)
		{
			SPUserEngagement.WriteLog("FileUploadSingleVirus", (Dictionary<string, object>)null);
			sPVirusReportStatus = (((int)checkStatus == 3) ? SPVirusReportStatus.UploadCleaned : (((int)checkStatus != 6) ? SPVirusReportStatus.UploadInfected : SPVirusReportStatus.Timeout));
			isFileSuccessfullyUploaded = false;
		}
		string text3 = sPVirusReportStatus.ToString("D");
		if ((int)checkStatus != 0)
		{
			string text4 = ((SPList)CurrentList).ParentWeb.Url + "/_layouts/AvReport.aspx?Status=" + text3;
			string text5 = text4;
			text4 = text5 + "&Document=" + SPHttpUtility.UrlKeyValueEncode(leafName) + "&Info=" + SPHttpUtility.UrlKeyValueEncode(virusMessage);
			text4 = text4 + "&Title=" + SPHttpUtility.UrlKeyValueEncode(text);
			string text6 = null;
			text6 = ((val == null || (int)checkStatus != 3) ? GetRedirectUrl(((Page)this).Request, (SPList)(object)CurrentList) : GetEditFormUrl(val));
			text6 = SPHttpUtility.UrlPathEncode(text6, true);
			SPUtility.Redirect(avReportURL = text4 + "&useNext=" + SPHttpUtility.UrlKeyValueEncode(text6), (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		return val;
	}

	protected void ValidateFile(object source, ServerValidateEventArgs args)
	{
		CustomValidator customValidator = (CustomValidator)source;
		HtmlInputFile htmlInputFile = (HtmlInputFile)customValidator.FindControl(customValidator.ControlToValidate);
		LogSpecialCharsInFilename(GetLeafName(htmlInputFile.PostedFile.FileName));
		if (!((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "UploadPage.ValidateFileKillSwitchId")) ? SPUrlUtility.IsLegalFileName(GetLeafName(htmlInputFile.PostedFile.FileName)) : SPUrlUtility.IsLegalFileName(((UnsecuredLayoutsPageBase)this).Web, GetLeafName(htmlInputFile.PostedFile.FileName))))
		{
			args.IsValid = false;
			SPUserEngagement.WriteLog("FileUploadSingleNameInvalidError", (Dictionary<string, object>)null);
		}
		else if (htmlInputFile.PostedFile != null && htmlInputFile.PostedFile.ContentLength > 0)
		{
			args.IsValid = true;
		}
		else
		{
			SPUserEngagement.WriteLog("FileUploadSingleEmptyFileError", (Dictionary<string, object>)null);
			args.IsValid = false;
		}
	}

	private void LogSpecialCharsInFilename(string filename)
	{
		if (filename.Contains("#"))
		{
			ULS.SendTraceTag(5629198u, GetExceptionCategory(), ULSTraceLevel.Medium, "FileUploadSingleNameContainsHash");
		}
		if (filename.Contains("%"))
		{
			ULS.SendTraceTag(5629199u, GetExceptionCategory(), ULSTraceLevel.Medium, "FileUploadSingleNameContainsPercent");
		}
	}

	internal string GetVersionedString15(string name, params object[] values)
	{
		if (PrivateWeb.Site.CompatibilityLevel >= 15)
		{
			name += "_15";
		}
		return SPResource.GetString(name, values);
	}

	private static ULSCat GetExceptionCategory()
	{
		return ULSCat.msoulscat_OSRV_General;
	}

	private static bool StsCompareStrings(string str1, string str2)
	{
		CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
		return 0 == compareInfo.Compare(str1, str2, CompareOptions.IgnoreCase);
	}

	private static bool TryParseGuid(string convertToGuid, out Guid guid)
	{
		guid = Guid.Empty;
		if (!IsGuid(convertToGuid))
		{
			return false;
		}
		try
		{
			guid = new Guid(convertToGuid);
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
		return true;
	}

	private static bool IsGuid(string strId)
	{
		if (string.IsNullOrEmpty(strId))
		{
			return false;
		}
		strId = strId.Trim();
		bool flag = false;
		if (strId.Length < 32)
		{
			return false;
		}
		if (strId.Contains("x") || strId.Contains("X"))
		{
			strId = strId.Replace(" ", "");
			return Regex.IsMatch(strId, "^\\{0[x|X][a-fA-F\\d]{8},(0[x|X][a-fA-F\\d]{4},){2}\\{(0[x|X][a-fA-F\\d]{2},){7}0[x|X][a-fA-F\\d]{2}\\}\\}$", RegexOptions.Compiled);
		}
		return Regex.IsMatch(strId, "^([a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}|\\([a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}\\)|\\{[a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}\\}|[a-fA-F\\d]{32})$", RegexOptions.Compiled);
	}

	private static string GetRedirectUrl(HttpRequest request, SPList list)
	{
		string text = request.QueryString["Source"];
		if (!SPUrlUtility.IsProtocolAllowed(text))
		{
			text = string.Empty;
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = SPHttpUtility.UrlPathDecode(text, true);
			if (!SPUtility.RedirectValidate(text, HttpContext.Current))
			{
				text = null;
			}
		}
		if (string.IsNullOrEmpty(text) && list != null)
		{
			text = (SPKillSwitch.IsActivated(new Guid("E47A5FBB-45AC-4EC8-A0EB-E32F83EB1252"), "09/05/2016", "Use SPResourcePath KillSwitch") ? list.RootFolder.ServerRelativeUrl : list.RootFolder.ServerRelativePath.DecodedUrl);
		}
		return text;
	}
}
