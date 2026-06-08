using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreSetCredentialsPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SecureStoreSetCredentials : LayoutsPageBase
{
	private const int targetApplicationMaxLen = 256;

	protected SPGridView targetApplicationGridView;

	protected PageLevelError pageLevelError;

	protected CredentialFieldSection CredentialFieldSection;

	protected HiddenField showSslWarning;

	protected HiddenField sourceUrl;

	protected HiddenField goBackToSite;

	protected HiddenField errorMsg;

	protected Button BtnOK;

	protected Button BtnCancel;

	protected string errorMessage = string.Empty;

	private ISecureStore currentProxy;

	private string referrer;

	protected ISecureStore CurrentProxy
	{
		get
		{
			if (currentProxy == null)
			{
				errorMessage = string.Empty;
				currentProxy = GetSecureStore();
			}
			return currentProxy;
		}
	}

	protected string TargetAppId
	{
		get
		{
			string para = ((Control)(object)this).Page.Request["TargetAppId"];
			if (SSSAdminHelper.ValidateStringParameter(ref para))
			{
				return SPHttpUtility.HtmlEncode(para);
			}
			return string.Empty;
		}
	}

	protected string UnEncodedTargetAppId
	{
		get
		{
			string para = ((Control)(object)this).Page.Request["TargetAppId"];
			if (SSSAdminHelper.ValidateStringParameter(ref para))
			{
				return para;
			}
			return string.Empty;
		}
	}

	protected bool IsRedirectionEnabled => GetRedirectionEnabled(((Control)(object)this).Page);

	protected int FieldNumber
	{
		get
		{
			return (int)((Control)(object)this).ViewState["FieldNumber"];
		}
		set
		{
			((Control)(object)this).ViewState["FieldNumber"] = value;
		}
	}

	protected IList<TargetApplicationField> FieldList
	{
		get
		{
			return (IList<TargetApplicationField>)((Control)(object)this).ViewState["FieldList"];
		}
		set
		{
			((Control)(object)this).ViewState["FieldList"] = value;
		}
	}

	protected string Referrer
	{
		get
		{
			if (string.IsNullOrEmpty(referrer))
			{
				string para = ((Control)(object)this).Page.Request["source"];
				if (SSSAdminHelper.ValidateStringParameter(ref para) && SPUtility.RedirectValidate(para, ((Control)(object)this).Context))
				{
					referrer = para;
				}
				else
				{
					referrer = null;
				}
			}
			return referrer;
		}
	}

	private static ISecureStore GetSecureStore()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			string text = Resources.ResourceManager.GetString("SSSUser_UnableToGetFarm", CultureInfo.CurrentUICulture);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecureStoreSetCredentials: Unable to get the SPFarm.Local");
			throw new SecureStoreException(text);
		}
		SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SecureStoreServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			string text2 = Resources.ResourceManager.GetString("SSSUser_UnableToGetServiceProxy", CultureInfo.CurrentUICulture);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecureStoreSetCredentials: Unable to get the SecureStoreServiceProxy");
			throw new SecureStoreException(text2);
		}
		return value.GetSecureStore(SPServiceContext.Current);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!string.IsNullOrEmpty(errorMsg.Value))
		{
			BtnOK.Enabled = false;
			CredentialFieldSection.Visible = false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_01e1: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		bool flag = SPAlternateUrl.ContextUri.Scheme == Uri.UriSchemeHttps;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!IsRedirectionEnabled)
			{
				goBackToSite.Value = "-1";
			}
			sourceUrl.Value = (string.IsNullOrEmpty(Referrer) ? string.Empty : Referrer);
			if (!string.IsNullOrEmpty(showSslWarning.Value) && string.CompareOrdinal(showSslWarning.Value, "1") == 0)
			{
				showSslWarning.Value = "0";
				if (string.CompareOrdinal(goBackToSite.Value, "1") == 0)
				{
					OnClose();
					return;
				}
			}
			else if (!flag)
			{
				showSslWarning.Value = "1";
			}
			try
			{
				if (!IsTargetApplicationNameValid(UnEncodedTargetAppId))
				{
					ShowError(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSUser_InvalidTargetApplicationName", CultureInfo.CurrentUICulture), new object[1] { 256.ToString(CultureInfo.CurrentUICulture) }));
				}
				else if (!IsValidTargetApplication(UnEncodedTargetAppId))
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SecureStoreSetCredentials.OnLoad: Application validation failed for {0}.", UnEncodedTargetAppId);
					ShowError(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSUser_TargetApplicationAccessDenied", CultureInfo.CurrentUICulture), new object[1] { 256.ToString(CultureInfo.CurrentUICulture) }));
				}
				else
				{
					IList<TargetApplicationField> list = (FieldList = CurrentProxy.GetUserApplicationFields(UnEncodedTargetAppId));
					FieldNumber = list.Count;
					CredentialFieldSection.InitializeGridView(FieldList);
				}
				return;
			}
			catch (SecureStoreException ex)
			{
				SecureStoreException ex2 = ex;
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SecureStoreSetCredentials.OnLoad: Unable to get the application info. Exception {0}.", ex2);
				ShowError((Exception)(object)ex2);
				return;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SecureStoreSetCredentials.OnLoad: Unable to get the application info. Exception {0}.", ex3);
				ShowError(ex3);
				return;
			}
		}
		showSslWarning.Value = "0";
	}

	private void ShowError(Exception e)
	{
		string text = "";
		if (e != null)
		{
			text += e.Message;
		}
		ShowError(text);
	}

	private void ShowError(string error)
	{
		errorMsg.Value = error;
		BtnOK.Enabled = false;
	}

	protected void CancelBtn_Click(object sender, EventArgs e)
	{
		OnClose();
	}

	private void OnClose()
	{
		if (Referrer != null && IsRedirectionEnabled)
		{
			if (!SPUtility.Redirect(Referrer, (SPRedirectFlags)65, HttpContext.Current))
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SecureStoreSetCredentials.OnClose: SPUtility.Redirect failed for {0}.", Referrer);
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(Page), "closePage", "window.close();");
			}
		}
		else
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(Page), "closePage", "window.close();");
		}
	}

	protected void OkBtn_Click(object sender, EventArgs e)
	{
		//IL_008e: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		if (((Control)(object)this).Page.IsValid && SPUtility.ValidateFormDigest())
		{
			try
			{
				string[] fieldValues = CredentialFieldSection.GetFieldValues();
				IList<ISecureStoreCredential> list = new List<ISecureStoreCredential>(fieldValues.Length);
				IList<TargetApplicationField> fieldList = FieldList;
				for (int i = 0; i < fieldValues.Length; i++)
				{
					list.Add((ISecureStoreCredential)(object)SSSAdminHelper.CreateCredential(fieldValues[i], fieldList[i].CredentialType));
				}
				SecureStoreCredentialCollection val = new SecureStoreCredentialCollection(list);
				try
				{
					CurrentProxy.SetCredentials(UnEncodedTargetAppId, val);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (SecureStoreException ex)
			{
				SecureStoreException ex2 = ex;
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SecureStoreSetCredentials.OkBtn_Click: Unable to set the credentials. Exception {0}.", ex2);
				pageLevelError.ErrorText = ((Exception)(object)ex2).Message;
				ShowError((Exception)(object)ex2);
				CredentialFieldSection.InitializeGridView(FieldList);
				return;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SecureStoreSetCredentials.OkBtn_Click: Unable to set the credentials. Exception {0}.", ex3);
				pageLevelError.ErrorText = ex3.Message;
				ShowError(ex3);
				CredentialFieldSection.InitializeGridView(FieldList);
				return;
			}
			OnClose();
		}
		else
		{
			CredentialFieldSection.InitializeGridView(FieldList);
		}
	}

	private static bool IsTargetApplicationNameValid(string targetAppId)
	{
		if (string.IsNullOrEmpty(targetAppId) || targetAppId.Length > 256)
		{
			return false;
		}
		return true;
	}

	private bool IsValidTargetApplication(string targetAppId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ITargetApplicationDefinition userApplication = (ITargetApplicationDefinition)(object)CurrentProxy.GetUserApplication(targetAppId);
		if (userApplication == null || (userApplication.Type & 1) != 0)
		{
			return false;
		}
		return true;
	}

	internal static bool GetRedirectionEnabled(Page page)
	{
		bool result = true;
		string para = page.Request["Redirect"];
		if (SSSAdminHelper.ValidateStringParameter(ref para) && !string.IsNullOrEmpty(para) && !bool.TryParse(para, out result))
		{
			result = true;
		}
		return result;
	}
}
