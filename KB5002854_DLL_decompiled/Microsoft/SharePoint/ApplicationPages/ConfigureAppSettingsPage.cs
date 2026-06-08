using System;
using System.ServiceModel;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ConfigureAppSettingsPage : GlobalAdminPageBase
{
	protected InputFormSection AppDomainSection;

	protected InputFormSection AppPrefixSection;

	protected TextBox TxtAppPrefix;

	protected TextBox TxtAppDomain;

	protected Label ConfigureAppSettingsMessageLabel;

	protected ButtonSection BtnSection;

	private SPSiteSubscriptionSettingsManager mgr;

	private SPSiteSubscriptionMetadata metadata;

	protected override void OnLoad(EventArgs e)
	{
		//IL_01a1: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		SPSubscriptionSettingsServiceApplicationProxy local = SPSubscriptionSettingsServiceApplicationProxy.Local;
		bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.StopReadsFromSubsSettingsDB, (SPWeb)null);
		try
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)local || flag)
			{
				mgr = SPSiteSubscriptionSettingsManager.Local;
				if (mgr == null)
				{
					DisableChangesAndDisplayMessage();
					return;
				}
				metadata = mgr.GetMetadata(SPSiteSubscriptionIdentifier.Default);
				if (base.IsPostBack)
				{
					return;
				}
				bool flag2 = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, (SPContext)null, (SPWeb)null);
				if (metadata != null)
				{
					if (flag2 && metadata.Name != null)
					{
						string text = UrlConverter.ConvertHostToUnicode(metadata.Name, false);
						if (text == null)
						{
							ULS.SendTraceTag(5620480u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Failed to convert host {0} to unicode.", new object[1] { metadata.Name });
							throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
						}
						TxtAppPrefix.Text = text;
					}
					else
					{
						TxtAppPrefix.Text = metadata.Name;
					}
				}
				AppManagementService localOrThrow = AppManagementService.LocalOrThrow;
				if (flag2 && localOrThrow.AppDomain != null)
				{
					string text2 = UrlConverter.ConvertHostToUnicode(localOrThrow.AppDomain, false);
					if (text2 == null)
					{
						ULS.SendTraceTag(5796311u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Failed to convert app domain {0} to unicode.", new object[1] { localOrThrow.AppDomain });
						throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
					}
					TxtAppDomain.Text = text2;
				}
				else
				{
					TxtAppDomain.Text = localOrThrow.AppDomain;
				}
			}
			else
			{
				DisableChangesAndDisplayMessage();
			}
		}
		catch (SPEndpointAddressNotFoundException ex)
		{
			SPEndpointAddressNotFoundException ex2 = ex;
			ULS.SendTraceTag(2433363u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Fetching subscription services metadata failed with SPEndpointAddressNotFoundException: '{0}'", new object[1] { ((object)ex2).ToString() });
			DisableChangesAndDisplayMessage();
		}
		catch (ServerTooBusyException ex3)
		{
			ULS.SendTraceTag(2433364u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Fetching subscription services metadata failed with ServerTooBusyException: '{0}'", new object[1] { ex3.ToString() });
			DisableChangesAndDisplayMessage();
		}
	}

	private void DisableChangesAndDisplayMessage()
	{
		EnsureChildControls();
		ConfigureAppSettingsMessageLabel.Text = AdminUtil.GetResource("ConfigureAppSettings_ServiceNotRunning");
		((Control)(object)AppDomainSection).Visible = false;
		((Control)(object)AppPrefixSection).Visible = false;
		((Control)(object)BtnSection).Visible = false;
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		//IL_00b5: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		if (metadata != null)
		{
			bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, (SPContext)null, (SPWeb)null);
			try
			{
				if (flag && TxtAppPrefix.Text != null)
				{
					string text = UrlConverter.ConvertHostToAscii(TxtAppPrefix.Text, false);
					if (text == null)
					{
						ULS.SendTraceTag(5796312u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Failed to convert app prefix {0} to Ascii.", new object[1] { TxtAppPrefix.Text });
						throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
					}
					metadata.Name = text;
				}
				else
				{
					metadata.Name = TxtAppPrefix.Text;
				}
				metadata.Update(false);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(2376983u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Update App Prefix failed with SPException: '{0}'", new object[1] { ((object)ex2).ToString() });
				throw new SPException(AdminUtil.GetResource("ConfigureAppSettings_PrefixCantBeUpdated"));
			}
			AppManagementService localOrThrow = AppManagementService.LocalOrThrow;
			if (flag && TxtAppDomain.Text != null)
			{
				string text2 = UrlConverter.ConvertHostToAscii(TxtAppDomain.Text, false);
				if (text2 == null)
				{
					ULS.SendTraceTag(5796313u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Failed to convert app domain {0} to Ascii.", new object[1] { TxtAppDomain.Text });
					throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
				}
				localOrThrow.AppDomain = text2;
			}
			else
			{
				localOrThrow.AppDomain = TxtAppDomain.Text;
			}
			((SPPersistedObject)localOrThrow).Update();
		}
		RedirectOnOK();
	}
}
