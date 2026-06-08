using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CertificateSettingSection : UserControl
{
	private const string isEditKey = "IsEdit";

	protected Label LabCertFriendlyNameRootAuthority;

	protected Label LabCertFriendlyNameTokenIssuer;

	protected Label LabCertExpirationDateRootAuthority;

	protected Label LabCertExpirationDateTokenIssuer;

	protected Label LabCertThumbprintRootAuthority;

	protected Label LabCertThumbprintTokenIssuer;

	protected Label LabCertIssuerRootAuthority;

	protected Label LabCertIssuerTokenIssuer;

	protected Label LabCertIssuedToRootAuthority;

	protected Label LabCertIssuedToTokenIssuer;

	protected InputFormControl FCFriendlyNameRootAuthority;

	protected InputFormControl FCFriendlyNameTokenIssuer;

	protected InputFormControl FCExpirationDateRootAuthority;

	protected InputFormControl FCExpirationDateTokenIssuer;

	protected InputFormControl FCIssuerRootAuthority;

	protected InputFormControl FCIssuerTokenIssuer;

	protected InputFormControl FCIssuedToRootAuthority;

	protected InputFormControl FCIssuedToTokenIssuer;

	protected InputFormControl FCThumbprintRootAuthority;

	protected InputFormControl FCThumbprintTokenIssuer;

	protected InputFormControl FCCertFileRootAuthority;

	protected InputFormCheckBox ChkTokenIssuerCert;

	protected TextBox TxtTrustDescription;

	protected HtmlInputFile InputCertFileRootAuthority;

	protected HtmlInputFile InputCertFileTokenIssuer;

	protected InputFormSection CertificateSectionTokenIssuer;

	protected InputFormRequiredFieldValidator ReqValCertFileNameRootAuthority;

	protected InputFormCustomValidator CustValCertFileNameRootAuthority;

	protected InputFormRequiredFieldValidator ReqValCertFileNameTokenIssuer;

	protected InputFormCustomValidator CustValCertFileNameTokenIssuer;

	private X509Certificate2 importedCertificateRootAuthority;

	private X509Certificate2 importedCertificateTokenIssuer;

	private string currentCertThumbprint;

	private bool isProvider;

	internal string CurrentCertThumbprint
	{
		get
		{
			return currentCertThumbprint;
		}
		set
		{
			currentCertThumbprint = value;
		}
	}

	public bool TokenIssuerCertEnabled => ChkTokenIssuerCert.Checked;

	public X509Certificate2 ImportedCertificateRootAuthority
	{
		get
		{
			return importedCertificateRootAuthority;
		}
		set
		{
			importedCertificateRootAuthority = value;
		}
	}

	public X509Certificate2 ImportedCertificateTokenIssuer
	{
		get
		{
			return importedCertificateTokenIssuer;
		}
		set
		{
			importedCertificateTokenIssuer = value;
		}
	}

	public bool IsEdit
	{
		get
		{
			return (bool)ViewState["IsEdit"];
		}
		set
		{
			ViewState["IsEdit"] = value;
		}
	}

	public bool IsProvider
	{
		get
		{
			return isProvider;
		}
		set
		{
			isProvider = value;
		}
	}

	public string TokenIssuerDescription
	{
		get
		{
			return TxtTrustDescription.Text.Trim();
		}
		set
		{
			if (value == null)
			{
				TxtTrustDescription.Text = string.Empty;
			}
			else
			{
				TxtTrustDescription.Text = value.Trim();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		bool isEdit = IsEdit;
		if (!Page.IsPostBack)
		{
			if (isEdit)
			{
				InputCertFileRootAuthority.Focus();
				if (ImportedCertificateRootAuthority == null)
				{
					LabCertThumbprintRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
					LabCertFriendlyNameRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
					LabCertIssuerRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
					LabCertIssuedToRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
					LabCertExpirationDateRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
				}
				else
				{
					if (string.IsNullOrEmpty(ImportedCertificateRootAuthority.FriendlyName))
					{
						LabCertFriendlyNameRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
					}
					else
					{
						LabCertFriendlyNameRootAuthority.Text = SPHttpUtility.HtmlEncode(ImportedCertificateRootAuthority.FriendlyName);
					}
					if (string.IsNullOrEmpty(ImportedCertificateRootAuthority.Issuer))
					{
						LabCertIssuerRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
					}
					else
					{
						LabCertIssuerRootAuthority.Text = SPHttpUtility.HtmlEncode(ImportedCertificateRootAuthority.Issuer);
					}
					if (string.IsNullOrEmpty(ImportedCertificateRootAuthority.Subject))
					{
						LabCertIssuedToRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
					}
					else
					{
						LabCertIssuedToRootAuthority.Text = SPHttpUtility.HtmlEncode(ImportedCertificateRootAuthority.Subject);
					}
					try
					{
						LabCertExpirationDateRootAuthority.Text = SPHttpUtility.HtmlEncode(ImportedCertificateRootAuthority.GetExpirationDateString());
					}
					catch (ArgumentOutOfRangeException ex)
					{
						ULS.SendTraceTag(1731420519u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not supported date found. {0}", ex.ToString());
						LabCertExpirationDateRootAuthority.Text = SPHttpUtility.HtmlEncode(ex.Message);
					}
					LabCertThumbprintRootAuthority.Text = SPHttpUtility.HtmlEncode(ImportedCertificateRootAuthority.Thumbprint.ToString());
				}
				if (!IsProvider)
				{
					CertificateSectionTokenIssuer.Visible = false;
				}
				else
				{
					if (ImportedCertificateTokenIssuer == null)
					{
						LabCertFriendlyNameTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
						LabCertExpirationDateTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
						LabCertIssuerTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
						LabCertIssuedToTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
						LabCertThumbprintTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
					}
					else
					{
						if (string.IsNullOrEmpty(ImportedCertificateTokenIssuer.FriendlyName))
						{
							LabCertFriendlyNameTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
						}
						else
						{
							LabCertFriendlyNameTokenIssuer.Text = SPHttpUtility.HtmlEncode(ImportedCertificateTokenIssuer.FriendlyName);
						}
						if (string.IsNullOrEmpty(ImportedCertificateTokenIssuer.Issuer))
						{
							LabCertIssuerTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
						}
						else
						{
							LabCertIssuerTokenIssuer.Text = SPHttpUtility.HtmlEncode(ImportedCertificateTokenIssuer.Issuer);
						}
						if (string.IsNullOrEmpty(ImportedCertificateTokenIssuer.Subject))
						{
							LabCertIssuedToTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate"));
						}
						else
						{
							LabCertIssuedToTokenIssuer.Text = SPHttpUtility.HtmlEncode(ImportedCertificateTokenIssuer.Subject);
						}
						try
						{
							LabCertExpirationDateTokenIssuer.Text = SPHttpUtility.NoEncode(ImportedCertificateTokenIssuer.GetExpirationDateString());
						}
						catch (ArgumentOutOfRangeException ex2)
						{
							ULS.SendTraceTag(1731420520u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not supported date found. {0}", ex2.ToString());
							LabCertExpirationDateRootAuthority.Text = SPHttpUtility.HtmlEncode(ex2.Message);
						}
						LabCertThumbprintTokenIssuer.Text = SPHttpUtility.NoEncode(ImportedCertificateTokenIssuer.Thumbprint.ToString());
					}
					ChkTokenIssuerCert.Enabled = false;
					ChkTokenIssuerCert.Checked = true;
					TxtTrustDescription.Enabled = true;
				}
			}
			else
			{
				FCThumbprintRootAuthority.Visible = false;
				FCThumbprintTokenIssuer.Visible = false;
				FCFriendlyNameRootAuthority.Visible = false;
				FCFriendlyNameTokenIssuer.Visible = false;
				FCIssuerRootAuthority.Visible = false;
				FCIssuerTokenIssuer.Visible = false;
				FCIssuedToRootAuthority.Visible = false;
				FCIssuedToTokenIssuer.Visible = false;
				FCExpirationDateRootAuthority.Visible = false;
				FCExpirationDateTokenIssuer.Visible = false;
			}
		}
		ReqValCertFileNameRootAuthority.Enabled = !isEdit;
		ReqValCertFileNameTokenIssuer.Enabled = !isEdit && ChkTokenIssuerCert.Checked;
		CustValCertFileNameTokenIssuer.Enabled = ChkTokenIssuerCert.Checked;
	}

	protected void ValidateCertFileRootAuthority(object sender, ServerValidateEventArgs args)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		InputFormCustomValidator inputFormCustomValidator = (InputFormCustomValidator)sender;
		if (InputCertFileRootAuthority.PostedFile == null && IsEdit)
		{
			args.IsValid = true;
			return;
		}
		args.IsValid = ValidateUploadedCertFile(InputCertFileRootAuthority, out importedCertificateRootAuthority);
		if (!args.IsValid)
		{
			inputFormCustomValidator.ErrorMessage = string.Format(CultureInfo.CurrentUICulture, "{0} {1}", new object[2]
			{
				SPResource.GetString("ManageTrust_InvalidRootCertFile"),
				SPResource.GetString("ManageTrust_InvalidCertFileCommonCause")
			});
		}
	}

	protected void ValidateCertFileTokenIssuer(object sender, ServerValidateEventArgs args)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (!ChkTokenIssuerCert.Checked)
		{
			args.IsValid = true;
			return;
		}
		InputFormCustomValidator inputFormCustomValidator = (InputFormCustomValidator)sender;
		if (InputCertFileTokenIssuer.PostedFile == null && IsEdit)
		{
			args.IsValid = true;
			return;
		}
		args.IsValid = ValidateUploadedCertFile(InputCertFileTokenIssuer, out importedCertificateTokenIssuer);
		if (!args.IsValid)
		{
			inputFormCustomValidator.ErrorMessage = string.Format(CultureInfo.CurrentUICulture, "{0} {1}", new object[2]
			{
				SPResource.GetString("ManageTrust_InvalidSTSCertFile"),
				SPResource.GetString("ManageTrust_InvalidCertFileCommonCause")
			});
		}
	}

	private bool ValidateUploadedCertFile(HtmlInputFile inputFile, out X509Certificate2 cert)
	{
		cert = null;
		if (inputFile.PostedFile == null || inputFile.PostedFile.ContentLength == 0)
		{
			return false;
		}
		string empty = string.Empty;
		try
		{
			empty = Path.GetFileName(inputFile.PostedFile.FileName);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(16791247u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Invalid file path. Error message: {0}", ex.Message);
			return false;
		}
		if (!SPUrlUtility.IsLegalFileName(empty))
		{
			ULS.SendTraceTag(16791248u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The file name is not legal.");
			return false;
		}
		try
		{
			byte[] array = new byte[inputFile.PostedFile.ContentLength];
			inputFile.PostedFile.InputStream.Read(array, 0, array.Length);
			cert = new X509Certificate2(array);
		}
		catch (CryptographicException ex2)
		{
			ULS.SendTraceTag(1718448180u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Invalid certificate. Error message: {0}", ex2.Message);
			return false;
		}
		return true;
	}
}
