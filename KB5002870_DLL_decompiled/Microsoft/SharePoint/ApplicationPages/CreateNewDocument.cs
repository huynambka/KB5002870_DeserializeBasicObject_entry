using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CreateNewDocument : LayoutsPageBase
{
	protected TextBox textBoxFileName;

	protected LinkButton linkListName;

	protected Label labelFileExtension;

	protected ButtonSection buttonSectionMain;

	protected Button buttonOK;

	protected Button buttonCancel;

	private static readonly Guid useDecodedFileNameKillSwitch = new Guid("8ADF1966-2C47-453A-91B9-CF3FB333EA69");

	private static readonly Guid KillSwitchVisioEditLicense = new Guid("75d2f2a7-baaa-4fe4-a315-d9c10a9f33ae");

	private static readonly Guid KillSwitchEnforceVisioEditLicense = new Guid("aec820b0-20a9-4be2-abf8-106d4b42db09");

	private SPList _currentList;

	private SPSite _currentSite;

	private SPWeb _currentWeb;

	private bool _hasEffectiveWeb;

	private string _templateUrl;

	private string _templateType;

	private string _saveLocationUrl;

	private string _sourceUrl;

	private string _progId;

	private SPDocumentTemplateType _dttTemplateType;

	private bool _isTemplateByType;

	private string _templateExtension;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)65536;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected I8, but got Unknown
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPContext val = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : null);
		if (val != null && val.Web != null)
		{
			_currentWeb = val.Web;
			_hasEffectiveWeb = true;
		}
		else
		{
			_currentWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			_hasEffectiveWeb = false;
		}
		_currentSite = _currentWeb.Site;
		_templateUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "id");
		_templateType = SPRequestParameterUtility.GetValueCheckType<int>(((Page)this).Request, "TemplateType");
		_saveLocationUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SaveLocation");
		_sourceUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		_progId = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "progid");
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<int>(((Page)this).Request, "Item");
		SPFolder val2 = null;
		try
		{
			val2 = (SPKillSwitch.IsActivated(new Guid("8268C6A3-503E-4F3F-B1C2-ED29D5F7E1E1"), "09/05/2016", "Use SPResourcePath KillSwitch") ? _currentWeb.GetFolder(_saveLocationUrl) : _currentWeb.GetFolder(SPResourcePath.FromDecodedUrl(_saveLocationUrl)));
			_currentList = _currentWeb.Lists.GetList(val2.ParentListId, false);
		}
		catch (Exception)
		{
			throw new SPException(SPResource.GetString("ListDoesNotExist", new object[0]));
		}
		if (_currentList.IrmEnabled)
		{
			throw new SPException(SPResource.GetString("ErrorFileNewInIRMedDocLib", new object[0]));
		}
		if (!string.IsNullOrEmpty(_templateUrl) && !string.IsNullOrEmpty(_templateType))
		{
			throw new ArgumentException(SPResource.GetString("InvalidNewDocumentArgument", new object[0]));
		}
		if (!string.IsNullOrEmpty(_templateUrl))
		{
			_templateExtension = Path.GetExtension(_templateUrl);
		}
		else
		{
			if (string.IsNullOrEmpty(_templateType))
			{
				throw new ArgumentException(SPResource.GetString("InvalidNewDocumentArgument", new object[0]));
			}
			try
			{
				int num = Convert.ToInt32(_templateType, CultureInfo.InvariantCulture);
				_dttTemplateType = (SPDocumentTemplateType)num;
				_templateExtension = GetTemplateExtensionFromType(_dttTemplateType);
				if (string.IsNullOrEmpty(_templateExtension))
				{
					throw new SPException(SPResource.GetString("InvalidDoclibTemplateType", new object[1] { _templateType }));
				}
				_isTemplateByType = true;
			}
			catch (Exception ex2)
			{
				throw new SPException(SPResource.GetString("InvalidDoclibTemplateType", new object[1] { _templateType }), ex2);
			}
		}
		ActionEntry actionEntryForTemplate = SPList.GetActionEntryForTemplate(_templateExtension, _progId);
		if (actionEntryForTemplate == null)
		{
			if (!_isTemplateByType)
			{
				throw new SPException(SPResource.GetString("InvalidDoclibTemplateUrl", new object[1] { _templateUrl }));
			}
			throw new SPException(SPResource.GetString("InvalidDoclibTemplateType", new object[1] { _templateType }));
		}
		if (!SPKillSwitch.IsActivated(KillSwitchVisioEditLicense, "08/10/2017", "KillSwitchVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck) && _templateExtension.Equals(".vsdx", StringComparison.OrdinalIgnoreCase))
		{
			if (actionEntryForTemplate.ShouldCheckLicense)
			{
				bool flag = false;
				if (!((SPKillSwitch.IsActivated(KillSwitchEnforceVisioEditLicense, "12/28/2017", "KillSwitchEnforceVisioEditLicense") || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnforceVisioEditLicenseCheck)) ? (_currentWeb.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation) || _currentSite.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit")) : _currentSite.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit")))
				{
					throw new SPException(SPResource.GetString("ErrorFileNewNoEditingLicense", new object[0]));
				}
			}
		}
		else if (actionEntryForTemplate.ShouldCheckLicense && !_currentSite.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit"))
		{
			throw new SPException(SPResource.GetString("ErrorFileNewNoEditingLicense", new object[0]));
		}
		if ((!string.IsNullOrEmpty(_templateUrl) || !string.IsNullOrEmpty(_templateType)) && !string.IsNullOrEmpty(_sourceUrl))
		{
			if (val2.RequiresCheckout && !string.IsNullOrEmpty(actionEntryForTemplate.NewProgId))
			{
				throw new SPException(SPResource.GetString("ErrorFileNewInRCICOFolder", new object[0]));
			}
			if (!val2.CheckPermissions((SPBasePermissions)2))
			{
				ULS.SendTraceTag(4846024u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "Folder AddListItems Permission check failed. asking for 0x{0:x}, have 0x{1:x}", new object[2]
				{
					2uL,
					(ulong)(long)val2.EffectiveRawPermissions
				});
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
		}
		else
		{
			if (string.IsNullOrEmpty(valueCheckType) || string.IsNullOrEmpty(_sourceUrl))
			{
				throw new SPException(SPResource.GetString("ListDoesNotExist", new object[0]));
			}
			SPListItem itemById;
			try
			{
				int num2 = int.Parse(valueCheckType, CultureInfo.InvariantCulture);
				itemById = _currentList.GetItemById(num2);
			}
			catch (Exception)
			{
				throw new SPException(SPResource.GetString("ListItemNotFound", new object[0]));
			}
			if (itemById == null)
			{
				throw new SPException(SPResource.GetString("ListItemNotFound", new object[0]));
			}
			if (itemById.MissingRequiredFields)
			{
				throw new SPException(SPResource.GetString("MissingRequiredField", new object[0]));
			}
			LaunchWopiForNewDocument(itemById);
		}
		if (!((Page)this).IsPostBack)
		{
			InitializePageControls(actionEntryForTemplate);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		((Control)(object)this).Page.Response.AddHeader("X-Download-Options", "noopen");
	}

	protected void textBoxFileNameCustVal_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!SPUrlUtility.IsLegalFileName(textBoxFileName.Text))
		{
			args.IsValid = false;
		}
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (!((Page)this).IsValid)
		{
			return;
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		string text = textBoxFileName.Text;
		if (!SPUrlUtility.IsLegalFileName(text))
		{
			throw new SPException(SPResource.GetString("InvalidFileName", new object[1] { text }));
		}
		SPListItem val = null;
		bool allowUnsafeUpdates = false;
		try
		{
			if (_hasEffectiveWeb)
			{
				allowUnsafeUpdates = _currentWeb.AllowUnsafeUpdates;
				_currentWeb.AllowUnsafeUpdates = true;
			}
			val = CreateDocumentFromListTemplate(text, out var _);
		}
		catch (Exception ex)
		{
			throw new SPException(SPResource.GetString("ErrorCreateNewDocument", new object[0]), ex);
		}
		finally
		{
			if (_hasEffectiveWeb)
			{
				try
				{
					_currentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
				catch
				{
				}
			}
		}
		if (val == null)
		{
			throw new SPException(SPResource.GetString("ErrorCreateNewDocument", new object[0]));
		}
		PopulateRequiredFields(val);
		LaunchWopiForNewDocument(val);
	}

	protected void ButtonCancelClick(object sender, EventArgs e)
	{
		string text = ((_sourceUrl != null) ? _sourceUrl : ((_currentList != null) ? _currentList.DefaultViewUrl : ((_currentSite == null) ? _currentWeb.Url : _currentSite.Url)));
		SPContext current = SPContext.Current;
		if (current != null && current.IsPopUI)
		{
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(text, (SPRedirectFlags)64, ((Control)(object)this).Context);
		}
	}

	private void InitializePageControls(ActionEntry actionEntry)
	{
		((Control)(object)this).Page.Form.DefaultButton = buttonOK.UniqueID;
		string text = ((!string.IsNullOrEmpty(actionEntry.NewProgId)) ? null : SPList.GetNewFileExtension(actionEntry, _templateExtension));
		labelFileExtension.Text = ((text == null) ? string.Empty : SPHttpUtility.HtmlEncode(text));
		linkListName.Text = SPHttpUtility.HtmlEncode(_currentList.Title);
		linkListName.PostBackUrl = _currentList.DefaultViewUrl;
		buttonSectionMain.ShowStandardCancelButton = false;
		buttonOK.Enabled = true;
		buttonCancel.Enabled = true;
	}

	private SPListItem CreateDocumentFromListTemplate(string fileName, out ActionEntry actionEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		if ((int)_currentList.BaseType != 1)
		{
			throw new SPException(SPResource.GetString("NotInDocLib", new object[0]));
		}
		SPList currentList = _currentList;
		SPDocumentLibrary docLib = (SPDocumentLibrary)(object)((currentList is SPDocumentLibrary) ? currentList : null);
		SPFolder currentFolder = (SPKillSwitch.IsActivated(new Guid("7F7DB895-D8F6-4B36-A0AE-3A0DB9B645F6"), "09/05/2016", "Use SPResourcePath KillSwitch") ? _currentWeb.GetFolder(_saveLocationUrl) : _currentWeb.GetFolder(SPResourcePath.FromDecodedUrl(_saveLocationUrl)));
		actionEntry = SPList.GetActionEntryForTemplate(_templateExtension, _progId);
		if (actionEntry != null)
		{
			bool flag = !string.IsNullOrEmpty(actionEntry.NewProgId);
			fileName = GetNewFilename(actionEntry, fileName, _templateExtension, !flag);
			if (!UpdateFilePath(ref fileName, ref currentFolder, (SPList)(object)docLib, _currentWeb))
			{
				throw new SPException(SPResource.GetString("InvalidPath", new object[1] { currentFolder.Url }));
			}
			if (flag)
			{
				if (!SPKillSwitch.IsActivated(useDecodedFileNameKillSwitch, "09/05/2016", "Use SPResourcePath KillSwitch"))
				{
					return CreateContainerDocument(SPResourcePath.FromDecodedUrl(fileName), currentFolder, actionEntry);
				}
				return CreateContainerDocument(SPResourcePath.FromLegacyUrl(fileName), currentFolder, actionEntry);
			}
			if (!_isTemplateByType)
			{
				return _currentList.CreateDocument(fileName, currentFolder, _templateUrl);
			}
			return _currentList.CreateDocument(fileName, currentFolder, _dttTemplateType);
		}
		throw new SPException(SPResource.GetString("InvalidDoclibTemplateUrl", new object[1] { _templateUrl }));
	}

	private SPListItem CreateContainerDocument(SPResourcePath filePath, SPFolder targetFolder, ActionEntry actionEntry)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (targetFolder.SubFolders[filePath].Exists)
			{
				throw new SPException(SPResource.GetString("FileNameExists", new object[0]));
			}
		}
		catch (ArgumentException)
		{
		}
		SPFolder val = null;
		SPListItem val2 = null;
		SPList documentLibrary = (SPList)(object)targetFolder.DocumentLibrary;
		if (documentLibrary != null)
		{
			val2 = documentLibrary.AddItem(targetFolder.Path, (SPFileSystemObjectType)1, filePath);
		}
		if (val2 == null)
		{
			val = targetFolder.SubFolders.Add(filePath, (SPFolderCreationInformation)null);
			targetFolder.Update();
			val2 = val.Item;
		}
		val2.ProgId = actionEntry.NewProgId;
		((SPItem)val2).Update();
		return val2;
	}

	private void PopulateRequiredFields(SPListItem newItem)
	{
		if (newItem.MissingRequiredFields && !_hasEffectiveWeb)
		{
			string text = _currentList.ParentWeb.Url + "/" + SPUtility.GetLayoutsFolder(_currentList.ParentWeb) + "/CreateNewDocument.aspx?Source=" + _sourceUrl + "&Item=" + ((SPItem)newItem).ID + "&SaveLocation=" + _saveLocationUrl;
			string itemWopiUrl = GetItemWopiUrl(newItem);
			string empty = string.Empty;
			SPUtility.DetermineRedirectUrl(itemWopiUrl, (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null, ref empty);
			string text2 = "Id=" + ((SPItem)newItem).ID;
			text2 = text2 + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text);
			text2 = text2 + "&DialogRedirectUrl=" + SPHttpUtility.UrlKeyValueEncode(empty);
			SPUtility.Redirect(_currentList.DefaultEditFormUrl, (SPRedirectFlags)64, ((Control)(object)this).Context, text2);
		}
	}

	private string GetItemWopiUrl(SPListItem listItem)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		string text = SPHttpUtility.UrlKeyValueEncode(SPUrlUtility.CombineUrl(listItem.ParentList.ParentWebUrl, listItem.Url));
		SPWOPIAction val = (SPWOPIAction)2;
		if (_isTemplateByType)
		{
			val = ((DocumentTemplateInformation)SPList.TemplateTypeInfo[_dttTemplateType]).action;
		}
		return SPWOPIHost.GetFrameRedirUrl(val, text, false);
	}

	private void LaunchWopiForNewDocument(SPListItem listItem)
	{
		string itemWopiUrl = GetItemWopiUrl(listItem);
		if (_hasEffectiveWeb)
		{
			itemWopiUrl = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(_currentWeb), itemWopiUrl);
			RedirectToPage(itemWopiUrl, (SPRedirectFlags)1, SPContext.Current);
		}
		else
		{
			RedirectToPage(itemWopiUrl, (SPRedirectFlags)5, SPContext.Current);
		}
	}

	private static string GetNewFilename(ActionEntry actionEntry, string fileName, string templateExtension, bool includeExtension = true)
	{
		if (templateExtension.Length == 0 || !includeExtension)
		{
			return fileName;
		}
		string newFileExtension = SPList.GetNewFileExtension(actionEntry, templateExtension);
		if (!string.IsNullOrEmpty(newFileExtension))
		{
			return fileName + newFileExtension;
		}
		return fileName;
	}

	private static bool UpdateFilePath(ref string fileName, ref SPFolder currentFolder, SPList docLib, SPWeb web)
	{
		int num = fileName.LastIndexOf('/');
		if (num > -1)
		{
			string text = docLib.RootFolder.Url + "/" + fileName.Substring(0, num);
			SPFolder val = (SPKillSwitch.IsActivated(new Guid("98F5EF7C-A674-4D7D-B50E-BB4F313AC98F"), "09/05/2016", "Use SPResourcePath KillSwitch") ? web.GetFolder(text) : web.GetFolder(SPResourcePath.FromDecodedUrl(text)));
			if (val.Exists)
			{
				currentFolder = val;
				fileName = fileName.Substring(num + 1);
				return true;
			}
			return false;
		}
		return true;
	}

	private string GetTemplateExtensionFromType(SPDocumentTemplateType templateType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		if (SPList.TemplateTypeInfo.ContainsKey(templateType))
		{
			result = ((DocumentTemplateInformation)SPList.TemplateTypeInfo[templateType]).extension;
		}
		return result;
	}

	private void RedirectToPage(string targetUrl, SPRedirectFlags sPRedirectFlags, SPContext context)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (context.IsPopUI)
		{
			string empty = string.Empty;
			SPUtility.DetermineRedirectUrl(targetUrl, sPRedirectFlags, ((Control)(object)this).Context, (string)null, ref empty);
			string s = "<script type='text/javascript'>window.frameElement.commitPopup('" + empty + "');</script>";
			((Control)(object)this).Context.Response.Write(s);
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(targetUrl, sPRedirectFlags, ((Control)(object)this).Context);
		}
	}
}
