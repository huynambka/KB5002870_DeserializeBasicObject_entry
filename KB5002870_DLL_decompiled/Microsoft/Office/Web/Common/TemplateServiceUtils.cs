using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Office.Ofc.Xml;
using Microsoft.Office.ServiceInfrastructure.RestClient;
using Microsoft.Office.ServiceInfrastructure.Runtime.Util;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class TemplateServiceUtils : ITemplateServiceUtils
{
	internal const string AcceptAny = "*/*";

	internal const string AcceptXml = "application/xml";

	internal const string AcceptJson = "application/json";

	internal const string UserAgent = "MSWAC";

	private const string BlankTemplateFileNameWithoutExtension = "blank";

	public const string TemplateParameterValueBlank = "blank";

	private const string TemplateBinaryUrlXPath = "/*[local-name()=\"Template\"]/*[local-name()=\"TemplateBinaryUrl\"]";

	private const string AssetsUrlPiece = "assets";

	private const string GetUrlPiece = "get";

	private const string StartUrlPiece = "start";

	private const string TemplateUrlPiece = "template";

	private const string AddinTemplateUrlPiece = "addintemplate";

	private const string TemplatesUrlPiece = "templates";

	private const string AppsQueryParameter = "apps";

	private const string CultureQueryParameter = "culture";

	private const string ShowQueryParameter = "show";

	private const string SourceIdQueryParameter = "sourceid";

	private const string OmexAssetIdQueryParameter = "omexassetid";

	private const string OmexCampaignIdParameterName = "omexcampaignid";

	private const string OmexSessionIdParameterName = "omexsessionid";

	private const string OmexClientParameterName = "omextemplateclient";

	private const string WacSessionIdParamName = "wacsessionid";

	private const string WebAddinTemplatePrefix = "WA";

	private static int TemplateMetadataRequestTimeout => Config.GetValue("TemplateMetadataRequestTimeout", 4000);

	private static int TemplateBinaryRequestTimeout => Config.GetValue("TemplateBinaryRequestTimeout", 8000);

	public static async Task<MemoryStream> OpenTemplateStreamAsync(BaseTemplateServiceRequestor requestor, string templateId, string fileExtension, int lcid, Guid correlationGuid, string templateUrl = null, string omexClient = null, string omexCampaign = null, string omexSession = null)
	{
		Log.TraceTag(4028375u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.OpenTemplateStreamAsync called [Template: {0}, FileExtension: {1}, Lcid: {2}, OmexClient: {3}, OmexSessionPresent: {4}, OmexCampaign: {5}]", templateId, fileExtension, lcid, omexClient ?? "", (!string.IsNullOrWhiteSpace(omexSession)).ToString(), omexCampaign ?? "");
		if (templateId.Equals("blank", StringComparison.OrdinalIgnoreCase))
		{
			Log.TraceTag(3764883u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.OpenTemplateStreamAsync: Request is for blank template");
			return await OpenBlankTemplateStreamAsync(requestor.BlankTemplateRootPath, fileExtension, lcid);
		}
		Log.TraceTag(3764884u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.OpenTemplateStreamAsync: Request is for non-blank template: {0}", templateId);
		if (Config.GetValue("TemplateServiceExternalRequestsAreDisabled", defaultValue: false))
		{
			throw new InvalidOperationException("TemplateServiceUtils.OpenTemplateStreamAsync: External template service requests are currently disabled.");
		}
		if (string.IsNullOrEmpty(templateUrl))
		{
			templateUrl = await TemplateIdToUrlAsync(requestor, templateId, lcid, correlationGuid, omexClient, omexCampaign, omexSession);
			if (templateId.StartsWith("WA", StringComparison.OrdinalIgnoreCase))
			{
				templateUrl = OsiHttpUtility.AppendOrReplaceQueryParameter(templateUrl, "wacsessionid", requestor.SessionId);
			}
		}
		HttpRequestPerfTrackers perfTrackers = new HttpRequestPerfTrackers(WacPerfCounters.WacCreateNewDocument_TemplateDownloadRequestAverageTime, WacPerfCounters.WacCreateNewDocument_TemplateDownloadRequestAverageTimeBase, WacPerfCounters.WacCreateNewDocument_TemplateDownloadRequestRate, WacPerfCounters.WacCreateNewDocument_TemplateDownloadRequestFailureRate, requestor.EnableRequestLogging, requestor.SessionId);
		return await requestor.OpenResponseStreamFromUrlAsync(templateUrl, "*/*", "MSWAC", TemplateBinaryRequestTimeout, perfTrackers, "TemplateServiceUtils.OpenTemplateStreamAsync", correlationGuid);
	}

	public async Task<string> GetTemplateListJsonAsync(BaseTemplateServiceRequestor requestor, string appCode, int templateCount, int lcid, Guid correlationGuid)
	{
		return await GetTemplateListJsonAsync(requestor, appCode, templateCount, lcid, correlationGuid, "MSWAC");
	}

	public static async Task<string> GetTemplateListJsonAsync(BaseTemplateServiceRequestor requestor, string appCode, int templateCount, int lcid, Guid correlationGuid, string userAgent = "MSWAC")
	{
		Log.TraceTag(4028376u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.GetTemplateListJsonAsync called [AppCode: {0}, TemplateCount: {1}, Lcid: {2}, UserAgent: {3}]", appCode, templateCount, lcid, userAgent);
		string templateServiceBaseUrl = requestor.GetTemplateServiceBaseUrl();
		CultureInfo cultureInfo = new CultureInfo(lcid);
		string[] array = new string[3] { "assets", "templates", "start" };
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (!string.IsNullOrEmpty(cultureInfo.Name))
		{
			dictionary["culture"] = cultureInfo.Name;
		}
		if (!string.IsNullOrEmpty(appCode))
		{
			dictionary["apps"] = appCode;
		}
		if (templateCount > 0)
		{
			dictionary["show"] = templateCount.ToString(CultureInfo.InvariantCulture);
		}
		Uri uri = RestUriBuilder.BuildUri(true, templateServiceBaseUrl, (object[])array, dictionary);
		HttpRequestPerfTrackers perfTrackers = new HttpRequestPerfTrackers(WacPerfCounters.WacCreateNewDocument_TemplateListRequestAverageTime, WacPerfCounters.WacCreateNewDocument_TemplateListRequestAverageTimeBase, WacPerfCounters.WacCreateNewDocument_TemplateListRequestRate, WacPerfCounters.WacCreateNewDocument_TemplateListRequestFailureRate, requestor.EnableRequestLogging, requestor.SessionId);
		using MemoryStream stream = await requestor.OpenResponseStreamFromUrlAsync(uri.AbsoluteUri, "application/json", userAgent, TemplateMetadataRequestTimeout, perfTrackers, "TemplateServiceUtils.GetTemplateListJsonAsync", correlationGuid);
		return new StreamReader(stream).ReadToEnd();
	}

	internal static string CreateBlankTemplateFileSystemPath(string websiteDir, string fileExtension, int lcid, bool isPseudo = false)
	{
		if (string.IsNullOrEmpty(websiteDir))
		{
			throw new ArgumentException("websiteDir");
		}
		if (string.IsNullOrEmpty(fileExtension) || !fileExtension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("fileExtension");
		}
		if (lcid <= 0)
		{
			throw new ArgumentException("lcid");
		}
		string text = lcid.ToString(CultureInfo.InvariantCulture) + (isPseudo ? ".pseudo" : string.Empty);
		string empty = string.Empty;
		switch (fileExtension.ToUpperInvariant())
		{
		case ".DOCX":
		case ".XLSX":
		case ".VSDX":
			empty = "Templates\\" + text;
			break;
		case ".PPTX":
			empty = "ppttemplates\\" + text;
			break;
		default:
			throw new InvalidOperationException("Unsupported file extension: " + fileExtension);
		}
		return Path.Combine(websiteDir, empty, "blank" + fileExtension);
	}

	private static async Task<string> TemplateIdToUrlAsync(BaseTemplateServiceRequestor requestor, string templateId, int lcid, Guid correlationGuid, string omexClient, string omexCampaign, string omexSession)
	{
		Log.TraceTag(4028377u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.TemplateIdToUrlAsync called [TemplateId: {0}, Lcid: {1},  OmexClient: {2}, OmexSessionPresent: {3}, OmexCampaign: {4}]", templateId, lcid, omexClient ?? "", (!string.IsNullOrWhiteSpace(omexSession)).ToString(), omexCampaign ?? "");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		CultureInfo cultureInfo = new CultureInfo(lcid);
		if (!string.IsNullOrEmpty(cultureInfo.Name))
		{
			dictionary["culture"] = cultureInfo.Name;
		}
		string text;
		string[] array;
		if (templateId != null && templateId.StartsWith("WA", StringComparison.OrdinalIgnoreCase))
		{
			text = requestor.GetAddinTemplateServiceBaseUrl();
			array = new string[3] { "assets", "get", "addintemplate" };
			if (!string.IsNullOrEmpty(templateId))
			{
				dictionary["omexassetid"] = templateId;
			}
			if (!string.IsNullOrEmpty(omexSession))
			{
				dictionary["omexsessionid"] = omexSession;
			}
			if (!string.IsNullOrEmpty(omexCampaign))
			{
				dictionary["omexcampaignid"] = omexCampaign;
			}
			if (!string.IsNullOrEmpty(omexClient))
			{
				dictionary["omextemplateclient"] = omexClient;
			}
			if (!string.IsNullOrEmpty(requestor.SessionId))
			{
				dictionary["wacsessionid"] = requestor.SessionId;
			}
		}
		else
		{
			text = requestor.GetTemplateServiceBaseUrl();
			array = new string[3] { "assets", "get", "template" };
			if (!string.IsNullOrEmpty(templateId))
			{
				dictionary["sourceid"] = templateId;
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			Log.TraceTag(37614240u, (LogCategory)438, Log.Level.Error, "TemplateServiceUtils.TemplateIdToUrlAsync: BaseUrl for async templates call not defined for this environment");
			return null;
		}
		Uri uri = RestUriBuilder.BuildUri(true, text, (object[])array, dictionary);
		HttpRequestPerfTrackers perfTrackers = new HttpRequestPerfTrackers(WacPerfCounters.WacCreateNewDocument_TemplateIdToUrlRequestAverageTime, WacPerfCounters.WacCreateNewDocument_TemplateIdToUrlRequestAverageTimeBase, WacPerfCounters.WacCreateNewDocument_TemplateIdToUrlRequestRate, WacPerfCounters.WacCreateNewDocument_TemplateIdToUrlRequestFailureRate, requestor.EnableRequestLogging, requestor.SessionId);
		XmlDocument xmlDocument;
		using (MemoryStream memoryStream = await requestor.OpenResponseStreamFromUrlAsync(uri.AbsoluteUri, "application/xml", "MSWAC", TemplateMetadataRequestTimeout, perfTrackers, "TemplateServiceUtils.TemplateIdToUrlAsync", correlationGuid))
		{
			xmlDocument = SafeXmlDocument.Load((Stream)memoryStream);
		}
		string text2 = null;
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/*[local-name()=\"Template\"]/*[local-name()=\"TemplateBinaryUrl\"]");
		if (xmlNode != null)
		{
			text2 = xmlNode.InnerText;
			Log.TraceTag(4028378u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.TemplateIdToUrlAsync: TemplateBinaryUrl XML element found [TemplateUrl: {0}]", text2);
		}
		else
		{
			Log.TraceTag(4028379u, (LogCategory)438, Log.Level.Error, "TemplateServiceUtils.TemplateIdToUrlAsync: TemplateBinaryUrl XML element was not found in response", text2);
		}
		return text2;
	}

	private static async Task<MemoryStream> OpenBlankTemplateStreamAsync(string blankTemplateRootPath, string fileExtension, int lcid)
	{
		Log.TraceTag(4028380u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.OpenBlankTemplateStreamAsync called [BlankTemplateRootPath: {0}, FileExtension: {1}, Lcid: {2}]", blankTemplateRootPath, fileExtension, lcid);
		MemoryStream result = null;
		try
		{
			using FileStream templateFileStream = OpenBlankTemplateFileStream(blankTemplateRootPath, fileExtension, lcid);
			int streamLength = checked((int)templateFileStream.Length);
			byte[] fileContents = new byte[streamLength];
			await templateFileStream.ReadAsync(fileContents, 0, streamLength);
			result = new MemoryStream(fileContents, writable: false);
			Log.TraceTag(4028381u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.OpenBlankTemplateStreamAsync: Blank template stream successfully opened [Length: {0}]", streamLength);
		}
		catch (Exception ex)
		{
			result = null;
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(3764885u, (LogCategory)438, Log.Level.Error, "TemplateServiceUtils.OpenBlankTemplateStreamAsync: Exception opening blank template stream [Exception: {0}]", ex.ToString());
		}
		return result;
	}

	public static FileStream OpenBlankTemplateFileStream(string blankTemplateRootPath, string fileExtension, int lcid)
	{
		FileInfo fileInfo = new FileInfo(CreateBlankTemplateFileSystemPath(blankTemplateRootPath, fileExtension, lcid));
		FileStream fileStream = null;
		try
		{
			return fileInfo.OpenRead();
		}
		catch (DirectoryNotFoundException)
		{
			Log.TraceTag(3995405u, (LogCategory)438, Log.Level.Info, "TemplateServiceUtils.OpenBlankTemplateFileStream: Failed to find blank template for LCID {0}; looking for pseudo-loc version", lcid);
			fileInfo = new FileInfo(CreateBlankTemplateFileSystemPath(blankTemplateRootPath, fileExtension, lcid, isPseudo: true));
			return fileInfo.OpenRead();
		}
	}

	Task<MemoryStream> ITemplateServiceUtils.OpenTemplateStreamAsync(BaseTemplateServiceRequestor requestor, string templateId, string fileExtension, int lcid, Guid correlationGuid, string templateUrl, string omexClient, string omexCampaign, string omexSession)
	{
		return OpenTemplateStreamAsync(requestor, templateId, fileExtension, lcid, correlationGuid, templateUrl, omexClient, omexCampaign, omexSession);
	}
}
