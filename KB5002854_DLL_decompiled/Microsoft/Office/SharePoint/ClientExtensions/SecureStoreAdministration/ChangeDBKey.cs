using System;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class ChangeDBKey : SSSAdminBasePage
{
	protected PageLevelError pageLevelError;

	protected ButtonSection BtnSectionBottom;

	protected EncodedLiteral KeyManagementPageTitle;

	protected EncodedLiteral topLegend1;

	protected EncodedLiteral topLegend2;

	protected TextBox SSSvcPassPhrase;

	protected TextBox SSSvcConfirmPassPhrase;

	protected EncodedLiteral labelConfirmPassPhrase;

	protected RequiredFieldValidator SSSvcConfirmPassPhraseValidator;

	protected CustomValidator CusValPassPhraseComplexity;

	protected Button OkButton;

	public override string PageToRedirectOnCancel => string.Empty;

	protected KeyManagementMode PageMode
	{
		get
		{
			if (((Control)(object)this).Page.Request["Mode"] == 1.ToString(CultureInfo.InvariantCulture))
			{
				return KeyManagementMode.RefreshKey;
			}
			return KeyManagementMode.GenerateNewKey;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00cb: Expected O, but got Unknown
		base.OnLoad(e);
		SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
		if (context == null)
		{
			SSSAdminHelper.ScenarioIdErrorHandler(this, "OnLoad");
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			try
			{
				if (PageMode == KeyManagementMode.RefreshKey)
				{
					PreparePageForRefreshKey();
				}
				else if (base.CurrentProxy.IsMasterSecretKeyPopulated())
				{
					((Literal)(object)topLegend1).Text = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_GenerateNewKeyTopLegend", CultureInfo.CurrentUICulture));
				}
				((Control)(object)this).Page.SetFocus(SSSvcPassPhrase);
				context.PersistDataToSessionState("AppId", (object)base.ServiceAppId);
				context.PersistDataToSessionState("IsPopUI", (object)SPContext.Current.IsPopUI);
				context.PersistDataToSessionState("Mode", (object)PageMode);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Error occured while generating or refreshing key for secure store service application {0}. Error message: {1}", ((SPPersistedObject)base.CurrentProxy).Name, ((Exception)(object)ex2).Message);
				OkButton.Enabled = false;
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding", CultureInfo.CurrentUICulture);
			}
			catch (CommunicationException ex3)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Error occured while generating or refreshing key for secure store service application {0}. Error message: {1}", ((SPPersistedObject)base.CurrentProxy).Name, ex3.Message);
				OkButton.Enabled = false;
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding", CultureInfo.CurrentUICulture);
			}
		}
		((Control)(object)this).Page.Form.DefaultButton = OkButton.UniqueID;
		((Control)(object)this).Page.Form.DefaultFocus = SSSvcPassPhrase.UniqueID;
	}

	protected void CusVal_PassPhraseComplexity(object sender, ServerValidateEventArgs args)
	{
		//IL_003a: Expected O, but got Unknown
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (!(sender is CustomValidator customValidator))
		{
			args.IsValid = false;
			return;
		}
		try
		{
			SecureStoreServiceApplicationProxy.ValidateProposedPassphraseComplexity(SSSvcPassPhrase.Text);
		}
		catch (SecureStoreServiceException ex)
		{
			SecureStoreServiceException ex2 = ex;
			customValidator.ErrorMessage = ((Exception)(object)ex2).Message;
			args.IsValid = false;
		}
		catch (CommunicationException)
		{
			customValidator.ErrorMessage = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			args.IsValid = false;
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0131: Expected O, but got Unknown
		//IL_0158: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)(object)this).Page.IsValid || !SPUtility.ValidateFormDigest())
		{
			return;
		}
		SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
		if (context != null)
		{
			bool flag = true;
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			try
			{
				val.Begin();
				try
				{
					string text = SSSvcPassPhrase.Text;
					if (PageMode == KeyManagementMode.GenerateNewKey)
					{
						bool flag2 = !base.CurrentProxy.IsMasterSecretKeyPopulated();
						string changeKeyToken = base.CurrentProxy.GetChangeKeyToken();
						base.CurrentProxy.ChangeKey(changeKeyToken, text);
						int num = 0;
						while (!base.CurrentProxy.IsMasterSecretKeyPopulated())
						{
							num++;
							if (num > 20)
							{
								throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_NoMasterKeyPopulated", CultureInfo.CurrentUICulture));
							}
							Thread.Sleep(1000);
						}
						if (flag2)
						{
							base.CurrentProxy.SetChangeKeyPassphrase(text);
							base.CurrentProxy.SetKey(text);
						}
						else
						{
							base.CurrentProxy.SetChangeKeyPassphrase(text);
						}
					}
					else
					{
						base.CurrentProxy.SetChangeKeyPassphrase(text);
						base.CurrentProxy.SetKey(text);
					}
				}
				catch (FaultException ex)
				{
					flag = false;
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to generate/refresh key due to error:" + ex.Message);
				}
				catch (SecureStoreServiceException ex2)
				{
					SecureStoreServiceException ex3 = ex2;
					flag = false;
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to generate/refresh key due to error:" + ((Exception)(object)ex3).Message);
				}
				catch (SPException ex4)
				{
					SPException ex5 = ex4;
					flag = false;
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to generate/refresh key due to error:" + ((Exception)(object)ex5).Message);
				}
				catch (SecurityNegotiationException)
				{
					flag = false;
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "The current user does not have the corresponding access right for secure store service application {0}.", new object[1] { base.ServiceAppId }));
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
				catch (CommunicationException ex7)
				{
					flag = false;
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to generate/refresh key due to error:" + ex7.Message);
				}
				if (flag)
				{
					if (SPContext.Current.IsPopUI)
					{
						SSSAdminHelper.RegisterScriptToCloseDialog(((Control)(object)this).Page);
					}
					else
					{
						val.End("ManageSSSvcApplication.aspx?AppId=" + base.ServiceAppId);
					}
				}
				else
				{
					string text2 = context.TransitionToNextPage(false);
					val.End(text2);
				}
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		SSSAdminHelper.ScenarioIdErrorHandler(this, "BtnOK_OnClick");
	}

	private void PreparePageForRefreshKey()
	{
		if (!base.CurrentProxy.IsMasterSecretKeyPopulated())
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Master key was not populated while trying to refresh key.");
			throw new InvalidOperationException(Resources.ResourceManager.GetString("SSSAdmin_NoMasterKeyPopulated", CultureInfo.CurrentUICulture));
		}
		((Literal)(object)KeyManagementPageTitle).Text = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_RefreshKeyPageTitle", CultureInfo.CurrentUICulture));
		((Control)(object)topLegend1).Visible = false;
		((Literal)(object)topLegend2).Text = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_RefreshKeyTopLegend2", CultureInfo.CurrentUICulture));
		((Control)(object)labelConfirmPassPhrase).Visible = false;
		SSSvcConfirmPassPhrase.Visible = false;
		SSSvcConfirmPassPhraseValidator.Enabled = false;
		CusValPassPhraseComplexity.Enabled = false;
	}
}
