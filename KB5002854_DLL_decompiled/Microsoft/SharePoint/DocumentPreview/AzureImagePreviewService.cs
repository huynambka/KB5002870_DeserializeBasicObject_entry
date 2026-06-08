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

namespace Microsoft.SharePoint.DocumentPreview;

internal class AzureImagePreviewService
{
	private const string ULSPrefix = "AzureImagePreviewService";

	private const string AzureImagePreviewAuthCertThumbprintKey = "Certificate_AzureImagePreviewAuth_PrimaryCertThumbprint";

	private const string AzureImagePreviewServiceClientId = "cb93517d-cc96-44b4-b607-a774eb352d1a";

	private const string AADTenantId = "ea8a4392-515e-481f-879e-6571ff2a8a36";

	private const string GetPreviewAPIPath = "/api/imagepreview";

	protected const int c_ResponseTimeout = 10000;

	private string m_resourceUrl = string.Empty;

	private string m_azureImagePreviewAuthCertThumbprint = string.Empty;

	private X509Certificate2 m_azureImagePreviewAuthCert;

	private string AzureImagePreviewAuthCertThumbprint
	{
		get
		{
			if (string.IsNullOrEmpty(m_azureImagePreviewAuthCertThumbprint))
			{
				SPFarm local = SPFarm.Local;
				m_azureImagePreviewAuthCertThumbprint = local.InitializationSettings.GetValue<string>("Certificate_AzureImagePreviewAuth_PrimaryCertThumbprint");
				ULS.SendTraceTag(17175319u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}: AzureImagePreviewAuthCertThumbprint: {1}", "AzureImagePreviewService", m_azureImagePreviewAuthCertThumbprint);
			}
			return m_azureImagePreviewAuthCertThumbprint;
		}
	}

	private X509Certificate2 AzureImagePreviewAuthCert
	{
		get
		{
			if (m_azureImagePreviewAuthCert == null)
			{
				m_azureImagePreviewAuthCert = SPUtility.FindCertificateByThumbprint(StoreName.My, AzureImagePreviewAuthCertThumbprint);
				if (m_azureImagePreviewAuthCert == null)
				{
					ULS.SendTraceTag(17175320u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "{0}: AzureImagePreviewAuthCert: Failed to find cert in local store with thumbprint {1}", "AzureImagePreviewService", m_azureImagePreviewAuthCertThumbprint);
				}
			}
			return m_azureImagePreviewAuthCert;
		}
	}

	internal AzureImagePreviewService(string resourceUrl)
	{
		m_resourceUrl = resourceUrl;
	}

	internal PreviewImage GetPreview(SPContext spContext, string extension, Stream imageStream)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AzureImagePreviewService: GetPreview", TaggingUtilities.ReserveTag(9027744u), TaggingUtilities.ReserveTag(9027745u), TaggingUtilities.ReserveTag(9027746u), SPLogType.Diagnostic);
		string empty = string.Empty;
		if (string.IsNullOrEmpty(empty))
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17175321u), "AzureImagePreviewService: GetPreview: Auth token is empty");
			throw new InvalidDataException("AzureImagePreviewService: GetPreview: Auth token is empty");
		}
		string strUrl = SPUrlUtility.CombineUrl(m_resourceUrl, "/api/imagepreview");
		strUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "extension", extension);
		WebRequest webRequest = SPWebRequest.SafeCreateForMSFTHost(new Uri(strUrl), spContext);
		webRequest.Method = "POST";
		webRequest.PreAuthenticate = true;
		webRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer " + empty);
		webRequest.Timeout = 10000;
		try
		{
			using Stream destination = webRequest.GetRequestStream();
			imageStream.CopyTo(destination);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		PreviewImage result = new PreviewImage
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
			result.PreviewImageSize = new Size(num, num2);
			ULS.SendTraceTag(9027747u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}: GetPreview: Preview width: {1}, height: {2}", "AzureImagePreviewService", num, num2);
			using Stream stream = response.GetResponseStream();
			stream.CopyTo(result.PreviewImageStream);
			result.PreviewImageStream.Position = 0L;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
		sPReliabilityMonitor.Success();
		return result;
	}
}
