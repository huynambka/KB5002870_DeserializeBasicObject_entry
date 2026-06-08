using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A10 RID: 6672
	internal class AzureImagePreviewService
	{
		// Token: 0x17005308 RID: 21256
		// (get) Token: 0x06010C86 RID: 68742 RVA: 0x0067E8F0 File Offset: 0x0067CAF0
		private string AzureImagePreviewAuthCertThumbprint
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_azureImagePreviewAuthCertThumbprint))
				{
					SPFarm local = SPFarm.Local;
					this.m_azureImagePreviewAuthCertThumbprint = local.InitializationSettings.GetValue<string>("Certificate_AzureImagePreviewAuth_PrimaryCertThumbprint");
					ULS.SendTraceTag(17175319U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}: AzureImagePreviewAuthCertThumbprint: {1}", new object[] { "AzureImagePreviewService", this.m_azureImagePreviewAuthCertThumbprint });
				}
				return this.m_azureImagePreviewAuthCertThumbprint;
			}
		}

		// Token: 0x17005309 RID: 21257
		// (get) Token: 0x06010C87 RID: 68743 RVA: 0x0067E95C File Offset: 0x0067CB5C
		private X509Certificate2 AzureImagePreviewAuthCert
		{
			get
			{
				if (this.m_azureImagePreviewAuthCert == null)
				{
					this.m_azureImagePreviewAuthCert = SPUtility.FindCertificateByThumbprint(StoreName.My, this.AzureImagePreviewAuthCertThumbprint);
					if (this.m_azureImagePreviewAuthCert == null)
					{
						ULS.SendTraceTag(17175320U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "{0}: AzureImagePreviewAuthCert: Failed to find cert in local store with thumbprint {1}", new object[] { "AzureImagePreviewService", this.m_azureImagePreviewAuthCertThumbprint });
					}
				}
				return this.m_azureImagePreviewAuthCert;
			}
		}

		// Token: 0x06010C88 RID: 68744 RVA: 0x0067E9C0 File Offset: 0x0067CBC0
		internal AzureImagePreviewService(string resourceUrl)
		{
			this.m_resourceUrl = resourceUrl;
		}

		// Token: 0x06010C89 RID: 68745 RVA: 0x0067E9E8 File Offset: 0x0067CBE8
		internal PreviewImage GetPreview(SPContext spContext, string extension, Stream imageStream)
		{
			PreviewImage previewImage2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AzureImagePreviewService: GetPreview", TaggingUtilities.ReserveTag(9027744U), TaggingUtilities.ReserveTag(9027745U), TaggingUtilities.ReserveTag(9027746U), SPLogType.Diagnostic, null))
			{
				string empty = string.Empty;
				if (string.IsNullOrEmpty(empty))
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17175321U), "AzureImagePreviewService: GetPreview: Auth token is empty", null);
					throw new InvalidDataException("AzureImagePreviewService: GetPreview: Auth token is empty");
				}
				string text = SPUrlUtility.CombineUrl(this.m_resourceUrl, "/api/imagepreview");
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "extension", extension);
				WebRequest webRequest = SPWebRequest.SafeCreateForMSFTHost(new Uri(text), spContext, null, "unknown");
				webRequest.Method = "POST";
				webRequest.PreAuthenticate = true;
				webRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer " + empty);
				webRequest.Timeout = 10000;
				try
				{
					using (Stream requestStream = webRequest.GetRequestStream())
					{
						imageStream.CopyTo(requestStream);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				PreviewImage previewImage = new PreviewImage
				{
					PreviewImageStream = new MemoryStream(),
					PreviewImageFormat = ImageFormat.Png,
					PreviewImageSize = Size.Empty
				};
				try
				{
					WebResponse response = webRequest.GetResponse();
					int num = int.Parse(response.Headers.Get("x-Width"), CultureInfo.InvariantCulture);
					int num2 = int.Parse(response.Headers.Get("x-Height"), CultureInfo.InvariantCulture);
					previewImage.PreviewImageSize = new Size(num, num2);
					ULS.SendTraceTag(9027747U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}: GetPreview: Preview width: {1}, height: {2}", new object[] { "AzureImagePreviewService", num, num2 });
					using (Stream responseStream = response.GetResponseStream())
					{
						responseStream.CopyTo(previewImage.PreviewImageStream);
						previewImage.PreviewImageStream.Position = 0L;
					}
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
				previewImage2 = previewImage;
			}
			return previewImage2;
		}

		// Token: 0x0400AC0E RID: 44046
		private const string ULSPrefix = "AzureImagePreviewService";

		// Token: 0x0400AC0F RID: 44047
		private const string AzureImagePreviewAuthCertThumbprintKey = "Certificate_AzureImagePreviewAuth_PrimaryCertThumbprint";

		// Token: 0x0400AC10 RID: 44048
		private const string AzureImagePreviewServiceClientId = "cb93517d-cc96-44b4-b607-a774eb352d1a";

		// Token: 0x0400AC11 RID: 44049
		private const string AADTenantId = "ea8a4392-515e-481f-879e-6571ff2a8a36";

		// Token: 0x0400AC12 RID: 44050
		private const string GetPreviewAPIPath = "/api/imagepreview";

		// Token: 0x0400AC13 RID: 44051
		protected const int c_ResponseTimeout = 10000;

		// Token: 0x0400AC14 RID: 44052
		private string m_resourceUrl = string.Empty;

		// Token: 0x0400AC15 RID: 44053
		private string m_azureImagePreviewAuthCertThumbprint = string.Empty;

		// Token: 0x0400AC16 RID: 44054
		private X509Certificate2 m_azureImagePreviewAuthCert;
	}
}
