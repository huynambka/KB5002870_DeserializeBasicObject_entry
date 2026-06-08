using System;
using System.Security.Cryptography.X509Certificates;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageServiceFarmTrust : TrustBasePage
{
	protected CertificateSettingSection CertificateSettingSection;

	protected Button BtnOk;

	protected Label LabelErrorMessage;

	protected override void OnLoad(EventArgs args)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(args);
		if (base.IsPostBack)
		{
			return;
		}
		CertificateSettingSection.IsEdit = base.IsEdit;
		Page.Form.DefaultButton = BtnOk.UniqueID;
		if (!base.IsEdit)
		{
			return;
		}
		TrustGeneralSetting.IsEdit = true;
		CertificateSettingSection.IsProvider = base.CurrentType == ServiceFarmTrustType.Provider;
		if (base.CurrentType == ServiceFarmTrustType.NotSupported)
		{
			throw new SPException(SPResource.GetString("ManageTrust_ServiceTrustTypeNotSupported", new object[0]));
		}
		if (base.CurrentType == ServiceFarmTrustType.Provider)
		{
			TrustGeneralSetting.TrustName = ((SPPersistedObject)base.TrustedAccessProvider).Name;
			CertificateSettingSection.TokenIssuerDescription = ((SPTrustedProviderBase)base.TrustedAccessProvider).Description;
			if (((SPTrustedProviderBase)base.TrustedAccessProvider).SigningCertificate != null)
			{
				CertificateSettingSection.ImportedCertificateTokenIssuer = ((SPTrustedProviderBase)base.TrustedAccessProvider).SigningCertificate;
			}
		}
		else
		{
			TrustGeneralSetting.TrustName = ((SPPersistedObject)base.TrustedRootAuthority).Name;
		}
		if ((SPPersistedObject)(object)base.TrustedRootAuthority != (SPPersistedObject)null && base.TrustedRootAuthority.Certificate != null)
		{
			CertificateSettingSection.ImportedCertificateRootAuthority = base.TrustedRootAuthority.Certificate;
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest() || !Page.IsValid)
		{
			return;
		}
		X509Certificate2 importedCertificateRootAuthority = CertificateSettingSection.ImportedCertificateRootAuthority;
		X509Certificate2 importedCertificateTokenIssuer = CertificateSettingSection.ImportedCertificateTokenIssuer;
		if (importedCertificateRootAuthority == null && !base.IsEdit)
		{
			ULS.SendTraceTag(1698261877u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Cannot retrieve an X.509 certificate while setting a SPTrustedRootAuthority.");
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ConfigureClaims_InvalidCertificate", new object[0]));
			return;
		}
		if (base.IsEdit)
		{
			if (base.CurrentType == ServiceFarmTrustType.Provider)
			{
				((SPTrustedProviderBase)base.TrustedAccessProvider).Description = CertificateSettingSection.TokenIssuerDescription;
				if (importedCertificateTokenIssuer != null)
				{
					((SPTrustedProviderBase)base.TrustedAccessProvider).SigningCertificate = importedCertificateTokenIssuer;
				}
				((SPPersistedObject)base.TrustedAccessProvider).Update();
				((SPPersistedObject)base.StsManager).Update();
			}
			if (importedCertificateRootAuthority != null)
			{
				if ((SPPersistedObject)(object)base.TrustedRootAuthority != (SPPersistedObject)null)
				{
					base.TrustedRootAuthority.Certificate = importedCertificateRootAuthority;
					((SPPersistedObject)base.TrustedRootAuthority).Update();
				}
				else
				{
					CreateRootAuthority(importedCertificateRootAuthority);
				}
			}
		}
		else
		{
			CreateRootAuthority(importedCertificateRootAuthority);
			if (CertificateSettingSection.TokenIssuerCertEnabled)
			{
				SPTrustedAccessProvider val = new SPTrustedAccessProvider((SPPersistedObject)(object)base.StsManager, TrustGeneralSetting.TrustName, CertificateSettingSection.TokenIssuerDescription, importedCertificateTokenIssuer);
				((SPPersistedChildCollection<SPTrustedAccessProvider>)(object)base.StsManager.TrustedAccessProviders).Add(val);
				((SPPersistedObject)base.StsManager).Update();
			}
		}
		EndOperation(1);
	}

	private void CreateRootAuthority(X509Certificate2 certificate)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		SPTrustedRootAuthority val = new SPTrustedRootAuthority(TrustGeneralSetting.TrustName, localOrThrow, certificate);
		((SPPersistedChildCollection<SPTrustedRootAuthority>)(object)localOrThrow.RootAuthorities).Add(val);
		((SPPersistedObject)localOrThrow).Update();
	}
}
