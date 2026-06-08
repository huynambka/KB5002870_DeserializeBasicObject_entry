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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D7E RID: 3454
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class CertificateSettingSection : UserControl
	{
		// Token: 0x17002CAA RID: 11434
		// (get) Token: 0x060094BB RID: 38075 RVA: 0x003FCE90 File Offset: 0x003FB090
		// (set) Token: 0x060094BC RID: 38076 RVA: 0x003FCE98 File Offset: 0x003FB098
		internal string CurrentCertThumbprint
		{
			get
			{
				return this.currentCertThumbprint;
			}
			set
			{
				this.currentCertThumbprint = value;
			}
		}

		// Token: 0x17002CAB RID: 11435
		// (get) Token: 0x060094BD RID: 38077 RVA: 0x003FCEA1 File Offset: 0x003FB0A1
		public bool TokenIssuerCertEnabled
		{
			get
			{
				return this.ChkTokenIssuerCert.Checked;
			}
		}

		// Token: 0x17002CAC RID: 11436
		// (get) Token: 0x060094BE RID: 38078 RVA: 0x003FCEAE File Offset: 0x003FB0AE
		// (set) Token: 0x060094BF RID: 38079 RVA: 0x003FCEB6 File Offset: 0x003FB0B6
		public X509Certificate2 ImportedCertificateRootAuthority
		{
			get
			{
				return this.importedCertificateRootAuthority;
			}
			set
			{
				this.importedCertificateRootAuthority = value;
			}
		}

		// Token: 0x17002CAD RID: 11437
		// (get) Token: 0x060094C0 RID: 38080 RVA: 0x003FCEBF File Offset: 0x003FB0BF
		// (set) Token: 0x060094C1 RID: 38081 RVA: 0x003FCEC7 File Offset: 0x003FB0C7
		public X509Certificate2 ImportedCertificateTokenIssuer
		{
			get
			{
				return this.importedCertificateTokenIssuer;
			}
			set
			{
				this.importedCertificateTokenIssuer = value;
			}
		}

		// Token: 0x17002CAE RID: 11438
		// (get) Token: 0x060094C2 RID: 38082 RVA: 0x003FCED0 File Offset: 0x003FB0D0
		// (set) Token: 0x060094C3 RID: 38083 RVA: 0x003FCEE7 File Offset: 0x003FB0E7
		public bool IsEdit
		{
			get
			{
				return (bool)this.ViewState["IsEdit"];
			}
			set
			{
				this.ViewState["IsEdit"] = value;
			}
		}

		// Token: 0x17002CAF RID: 11439
		// (get) Token: 0x060094C4 RID: 38084 RVA: 0x003FCEFF File Offset: 0x003FB0FF
		// (set) Token: 0x060094C5 RID: 38085 RVA: 0x003FCF07 File Offset: 0x003FB107
		public bool IsProvider
		{
			get
			{
				return this.isProvider;
			}
			set
			{
				this.isProvider = value;
			}
		}

		// Token: 0x17002CB0 RID: 11440
		// (get) Token: 0x060094C6 RID: 38086 RVA: 0x003FCF10 File Offset: 0x003FB110
		// (set) Token: 0x060094C7 RID: 38087 RVA: 0x003FCF22 File Offset: 0x003FB122
		public string TokenIssuerDescription
		{
			get
			{
				return this.TxtTrustDescription.Text.Trim();
			}
			set
			{
				if (value == null)
				{
					this.TxtTrustDescription.Text = string.Empty;
					return;
				}
				this.TxtTrustDescription.Text = value.Trim();
			}
		}

		// Token: 0x060094C8 RID: 38088 RVA: 0x003FCF4C File Offset: 0x003FB14C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			bool isEdit = this.IsEdit;
			if (!this.Page.IsPostBack)
			{
				if (isEdit)
				{
					this.InputCertFileRootAuthority.Focus();
					if (this.ImportedCertificateRootAuthority == null)
					{
						this.LabCertThumbprintRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
						this.LabCertFriendlyNameRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
						this.LabCertIssuerRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
						this.LabCertIssuedToRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
						this.LabCertExpirationDateRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
					}
					else
					{
						if (string.IsNullOrEmpty(this.ImportedCertificateRootAuthority.FriendlyName))
						{
							this.LabCertFriendlyNameRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
						}
						else
						{
							this.LabCertFriendlyNameRootAuthority.Text = SPHttpUtility.HtmlEncode(this.ImportedCertificateRootAuthority.FriendlyName);
						}
						if (string.IsNullOrEmpty(this.ImportedCertificateRootAuthority.Issuer))
						{
							this.LabCertIssuerRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
						}
						else
						{
							this.LabCertIssuerRootAuthority.Text = SPHttpUtility.HtmlEncode(this.ImportedCertificateRootAuthority.Issuer);
						}
						if (string.IsNullOrEmpty(this.ImportedCertificateRootAuthority.Subject))
						{
							this.LabCertIssuedToRootAuthority.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
						}
						else
						{
							this.LabCertIssuedToRootAuthority.Text = SPHttpUtility.HtmlEncode(this.ImportedCertificateRootAuthority.Subject);
						}
						try
						{
							this.LabCertExpirationDateRootAuthority.Text = SPHttpUtility.HtmlEncode(this.ImportedCertificateRootAuthority.GetExpirationDateString());
						}
						catch (ArgumentOutOfRangeException ex)
						{
							ULS.SendTraceTag(1731420519U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not supported date found. {0}", new object[] { ex.ToString() });
							this.LabCertExpirationDateRootAuthority.Text = SPHttpUtility.HtmlEncode(ex.Message);
						}
						this.LabCertThumbprintRootAuthority.Text = SPHttpUtility.HtmlEncode(this.ImportedCertificateRootAuthority.Thumbprint.ToString());
					}
					if (!this.IsProvider)
					{
						this.CertificateSectionTokenIssuer.Visible = false;
					}
					else
					{
						if (this.ImportedCertificateTokenIssuer == null)
						{
							this.LabCertFriendlyNameTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
							this.LabCertExpirationDateTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
							this.LabCertIssuerTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
							this.LabCertIssuedToTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
							this.LabCertThumbprintTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
						}
						else
						{
							if (string.IsNullOrEmpty(this.ImportedCertificateTokenIssuer.FriendlyName))
							{
								this.LabCertFriendlyNameTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
							}
							else
							{
								this.LabCertFriendlyNameTokenIssuer.Text = SPHttpUtility.HtmlEncode(this.ImportedCertificateTokenIssuer.FriendlyName);
							}
							if (string.IsNullOrEmpty(this.ImportedCertificateTokenIssuer.Issuer))
							{
								this.LabCertIssuerTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
							}
							else
							{
								this.LabCertIssuerTokenIssuer.Text = SPHttpUtility.HtmlEncode(this.ImportedCertificateTokenIssuer.Issuer);
							}
							if (string.IsNullOrEmpty(this.ImportedCertificateTokenIssuer.Subject))
							{
								this.LabCertIssuedToTokenIssuer.Text = SPHttpUtility.NoEncode(SPResource.GetString("ManageTrust_TrustNoCertificate", new object[0]));
							}
							else
							{
								this.LabCertIssuedToTokenIssuer.Text = SPHttpUtility.HtmlEncode(this.ImportedCertificateTokenIssuer.Subject);
							}
							try
							{
								this.LabCertExpirationDateTokenIssuer.Text = SPHttpUtility.NoEncode(this.ImportedCertificateTokenIssuer.GetExpirationDateString());
							}
							catch (ArgumentOutOfRangeException ex2)
							{
								ULS.SendTraceTag(1731420520U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not supported date found. {0}", new object[] { ex2.ToString() });
								this.LabCertExpirationDateRootAuthority.Text = SPHttpUtility.HtmlEncode(ex2.Message);
							}
							this.LabCertThumbprintTokenIssuer.Text = SPHttpUtility.NoEncode(this.ImportedCertificateTokenIssuer.Thumbprint.ToString());
						}
						this.ChkTokenIssuerCert.Enabled = false;
						this.ChkTokenIssuerCert.Checked = true;
						this.TxtTrustDescription.Enabled = true;
					}
				}
				else
				{
					this.FCThumbprintRootAuthority.Visible = false;
					this.FCThumbprintTokenIssuer.Visible = false;
					this.FCFriendlyNameRootAuthority.Visible = false;
					this.FCFriendlyNameTokenIssuer.Visible = false;
					this.FCIssuerRootAuthority.Visible = false;
					this.FCIssuerTokenIssuer.Visible = false;
					this.FCIssuedToRootAuthority.Visible = false;
					this.FCIssuedToTokenIssuer.Visible = false;
					this.FCExpirationDateRootAuthority.Visible = false;
					this.FCExpirationDateTokenIssuer.Visible = false;
				}
			}
			this.ReqValCertFileNameRootAuthority.Enabled = !isEdit;
			this.ReqValCertFileNameTokenIssuer.Enabled = !isEdit && this.ChkTokenIssuerCert.Checked;
			this.CustValCertFileNameTokenIssuer.Enabled = this.ChkTokenIssuerCert.Checked;
		}

		// Token: 0x060094C9 RID: 38089 RVA: 0x003FD4D4 File Offset: 0x003FB6D4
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
			if (this.InputCertFileRootAuthority.PostedFile == null && this.IsEdit)
			{
				args.IsValid = true;
				return;
			}
			args.IsValid = this.ValidateUploadedCertFile(this.InputCertFileRootAuthority, out this.importedCertificateRootAuthority);
			if (!args.IsValid)
			{
				inputFormCustomValidator.ErrorMessage = string.Format(CultureInfo.CurrentUICulture, "{0} {1}", new object[]
				{
					SPResource.GetString("ManageTrust_InvalidRootCertFile", new object[0]),
					SPResource.GetString("ManageTrust_InvalidCertFileCommonCause", new object[0])
				});
			}
		}

		// Token: 0x060094CA RID: 38090 RVA: 0x003FD584 File Offset: 0x003FB784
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
			if (!this.ChkTokenIssuerCert.Checked)
			{
				args.IsValid = true;
				return;
			}
			InputFormCustomValidator inputFormCustomValidator = (InputFormCustomValidator)sender;
			if (this.InputCertFileTokenIssuer.PostedFile == null && this.IsEdit)
			{
				args.IsValid = true;
				return;
			}
			args.IsValid = this.ValidateUploadedCertFile(this.InputCertFileTokenIssuer, out this.importedCertificateTokenIssuer);
			if (!args.IsValid)
			{
				inputFormCustomValidator.ErrorMessage = string.Format(CultureInfo.CurrentUICulture, "{0} {1}", new object[]
				{
					SPResource.GetString("ManageTrust_InvalidSTSCertFile", new object[0]),
					SPResource.GetString("ManageTrust_InvalidCertFileCommonCause", new object[0])
				});
			}
		}

		// Token: 0x060094CB RID: 38091 RVA: 0x003FD64C File Offset: 0x003FB84C
		private bool ValidateUploadedCertFile(HtmlInputFile inputFile, out X509Certificate2 cert)
		{
			cert = null;
			if (inputFile.PostedFile == null || inputFile.PostedFile.ContentLength == 0)
			{
				return false;
			}
			string text = string.Empty;
			try
			{
				text = Path.GetFileName(inputFile.PostedFile.FileName);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(16791247U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Invalid file path. Error message: {0}", new object[] { ex.Message });
				return false;
			}
			if (!SPUrlUtility.IsLegalFileName(text))
			{
				ULS.SendTraceTag(16791248U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The file name is not legal.");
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
				ULS.SendTraceTag(1718448180U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Invalid certificate. Error message: {0}", new object[] { ex2.Message });
				return false;
			}
			return true;
		}

		// Token: 0x040052A6 RID: 21158
		private const string isEditKey = "IsEdit";

		// Token: 0x040052A7 RID: 21159
		protected Label LabCertFriendlyNameRootAuthority;

		// Token: 0x040052A8 RID: 21160
		protected Label LabCertFriendlyNameTokenIssuer;

		// Token: 0x040052A9 RID: 21161
		protected Label LabCertExpirationDateRootAuthority;

		// Token: 0x040052AA RID: 21162
		protected Label LabCertExpirationDateTokenIssuer;

		// Token: 0x040052AB RID: 21163
		protected Label LabCertThumbprintRootAuthority;

		// Token: 0x040052AC RID: 21164
		protected Label LabCertThumbprintTokenIssuer;

		// Token: 0x040052AD RID: 21165
		protected Label LabCertIssuerRootAuthority;

		// Token: 0x040052AE RID: 21166
		protected Label LabCertIssuerTokenIssuer;

		// Token: 0x040052AF RID: 21167
		protected Label LabCertIssuedToRootAuthority;

		// Token: 0x040052B0 RID: 21168
		protected Label LabCertIssuedToTokenIssuer;

		// Token: 0x040052B1 RID: 21169
		protected InputFormControl FCFriendlyNameRootAuthority;

		// Token: 0x040052B2 RID: 21170
		protected InputFormControl FCFriendlyNameTokenIssuer;

		// Token: 0x040052B3 RID: 21171
		protected InputFormControl FCExpirationDateRootAuthority;

		// Token: 0x040052B4 RID: 21172
		protected InputFormControl FCExpirationDateTokenIssuer;

		// Token: 0x040052B5 RID: 21173
		protected InputFormControl FCIssuerRootAuthority;

		// Token: 0x040052B6 RID: 21174
		protected InputFormControl FCIssuerTokenIssuer;

		// Token: 0x040052B7 RID: 21175
		protected InputFormControl FCIssuedToRootAuthority;

		// Token: 0x040052B8 RID: 21176
		protected InputFormControl FCIssuedToTokenIssuer;

		// Token: 0x040052B9 RID: 21177
		protected InputFormControl FCThumbprintRootAuthority;

		// Token: 0x040052BA RID: 21178
		protected InputFormControl FCThumbprintTokenIssuer;

		// Token: 0x040052BB RID: 21179
		protected InputFormControl FCCertFileRootAuthority;

		// Token: 0x040052BC RID: 21180
		protected InputFormCheckBox ChkTokenIssuerCert;

		// Token: 0x040052BD RID: 21181
		protected TextBox TxtTrustDescription;

		// Token: 0x040052BE RID: 21182
		protected HtmlInputFile InputCertFileRootAuthority;

		// Token: 0x040052BF RID: 21183
		protected HtmlInputFile InputCertFileTokenIssuer;

		// Token: 0x040052C0 RID: 21184
		protected InputFormSection CertificateSectionTokenIssuer;

		// Token: 0x040052C1 RID: 21185
		protected InputFormRequiredFieldValidator ReqValCertFileNameRootAuthority;

		// Token: 0x040052C2 RID: 21186
		protected InputFormCustomValidator CustValCertFileNameRootAuthority;

		// Token: 0x040052C3 RID: 21187
		protected InputFormRequiredFieldValidator ReqValCertFileNameTokenIssuer;

		// Token: 0x040052C4 RID: 21188
		protected InputFormCustomValidator CustValCertFileNameTokenIssuer;

		// Token: 0x040052C5 RID: 21189
		private X509Certificate2 importedCertificateRootAuthority;

		// Token: 0x040052C6 RID: 21190
		private X509Certificate2 importedCertificateTokenIssuer;

		// Token: 0x040052C7 RID: 21191
		private string currentCertThumbprint;

		// Token: 0x040052C8 RID: 21192
		private bool isProvider;
	}
}
