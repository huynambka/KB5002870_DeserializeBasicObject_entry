using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Spx.WebSite.Controls;
using Microsoft.SharePoint.Spx.WebSite.VideoConverter;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class ServiceHandler : IHttpHandler
{
	private const string CLID = "Microsoft.SharePoint.Spx.WebSite.ApplicationPages.ServiceHandler";

	private const string RequestDigestHeaderKey = "X-RequestDigest";

	private const string customColorsXMLTemplate = "<?xml version=\"1.0\"?><CustomColorXMLVerify xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:noNamespaceSchemaLocation=\"CustomColorXMLVerify.xsd\">{0}</CustomColorXMLVerify>";

	private static string CustomColorsXsdUrlRelative => "/" + SPUtility.ContextLayoutsFolder + "/wh/editor/CustomColorXMLVerify.xsd";

	public bool IsReusable => false;

	private static void validationHandler(object sender, ValidationEventArgs args)
	{
		throw new ArgumentException("Invalid value used in Input XML : " + args.Message);
	}

	public void ProcessRequest(HttpContext context)
	{
		//IL_003a: Expected O, but got Unknown
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Expected O, but got Unknown
		SPUserEngagement.WriteLog("SiteDesigner_ServiceHandlerProcessRequest", (Dictionary<string, object>)null);
		HttpResponse response = context.Response;
		HttpRequest request = context.Request;
		bool flag = false;
		if (string.Compare(request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) == 0)
		{
			try
			{
				flag = SPUtility.ValidateFormDigest();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1751474992u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, "{0},{1}. {2}. {3}", "Microsoft.SharePoint.Spx.WebSite.ApplicationPages.ServiceHandler", "ProcessRequest", "ValidateFormDigest failed for this request: -  Url:" + request.Url.ToString(), SPXDiagnosticCategory.GetExceptionString((Exception)(object)ex2));
			}
			if (!flag)
			{
				response.StatusCode = 401;
				ULS.SendTraceTag(1751474993u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Microsoft.SharePoint.Spx.WebSite.ApplicationPages.ServiceHandler", "ProcessRequest", "ValidateFormDigest failed for this request: -  Url:" + request.Url.ToString()), string.Empty);
				return;
			}
		}
		string text = HttpContext.Current.Server.MapPath("/" + SPUtility.ContextLayoutsFolder + "/WH/Editor/");
		string xsdUrl = HttpContext.Current.Server.MapPath(CustomColorsXsdUrlRelative);
		response.AppendHeader("X-RequestDigest", Common.GetUpdatedFormDigest());
		SPWeb web = SPContext.Current.Web;
		if (web == null || !((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)262144))
		{
			response.StatusCode = 403;
			ULS.SendTraceTag(1731606834u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Microsoft.SharePoint.Spx.WebSite.ApplicationPages.ServiceHandler", "ProcessRequest", "User does not have permission to edit this site: -  Url:" + request.Url.ToString()), string.Empty);
			return;
		}
		if (request.UrlReferrer.Host != request.Url.Host)
		{
			response.StatusCode = 403;
			ULS.SendTraceTag(1731606835u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Microsoft.SharePoint.Spx.WebSite.ApplicationPages.ServiceHandler", "ProcessRequest", "External referrer(" + request.UrlReferrer.ToString() + ") not allowed.  Url:" + request.Url.ToString()), string.Empty);
			return;
		}
		string text2 = request["methodName"];
		switch (text2)
		{
		case "ReadSiteData":
		case "WriteSiteData":
		case "DeletePage":
		case "GetPageContent":
		case "GetDesignTimeHtml":
		case "GenerateSiteBackground":
		case "CreateHeader":
		case "ChangePattern":
		case "GenerateZoneBackground":
		case "GenerateBackgroundImageFromFile":
		case "CancelSave":
			if (request["webKey"] != Common.GetClientKey())
			{
				response.StatusCode = 403;
				ULS.SendTraceTag(1731606836u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Microsoft.SharePoint.Spx.WebSite.ApplicationPages.ServiceHandler", "ProcessRequest", "webKey mismatch.  Url:" + request.Url.ToString()), string.Empty);
				return;
			}
			break;
		}
		SPUtility.SetThreadCulture(web);
		response.ContentType = "text/plain";
		response.ContentEncoding = Encoding.UTF8;
		response.Charset = "utf-8";
		response.Cache.SetCacheability(HttpCacheability.NoCache);
		string s = string.Empty;
		try
		{
			switch (text2)
			{
			case "ReadSiteData":
				s = SiteIO.ReadSiteData(request["fileUrl"], request["editMode"]);
				break;
			case "WriteSiteData":
				s = SiteIO.WriteSiteData(request.InputStream);
				break;
			case "DeletePage":
				s = SiteIO.DeletePage(request.InputStream);
				break;
			case "GetPageContent":
				s = SiteIO.GetPageContent(request["fileUrl"]);
				break;
			case "GetDesignTimeHtml":
				s = ControlManager.GetDesignTimeHtml(request["outerHtml"]);
				break;
			case "FindLocations":
				s = MapPoint.FindLocationsXml(request["CultureName"], request["DataSourceName"], request["CountryRegion"], request["Address"]);
				break;
			case "FindWeatherLocations":
				s = MsnWeatherService.FindWeatherLocationsXml(request["SearchStr"], request["CultureName"], request["Units"]);
				break;
			case "GetStockQuotes":
				s = MsnStockService.GetStockQuotesXml(request["Symbols"]);
				break;
			case "GetImageGalleryList":
			{
				FileManager val = new FileManager(web);
				StringBuilder stringBuilder = new StringBuilder();
				SPFile[] array = default(SPFile[]);
				string[] array2 = default(string[]);
				val.GetImageGalleryData((FileOrderBy)0, (SortOrder)0, ref array, ref array2);
				stringBuilder.Append("<imagelist>");
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.Append("<image name=\"");
					stringBuilder.Append(AntiXss.HtmlAttributeEncode(array[i].ServerRelativeUrl));
					stringBuilder.Append("\" thumbnail=\"");
					stringBuilder.Append(AntiXss.HtmlAttributeEncode(array2[i]));
					stringBuilder.Append("\" />");
				}
				stringBuilder.Append("</imagelist>");
				s = stringBuilder.ToString();
				break;
			}
			case "VideoConvert":
				s = VideoConvert(request);
				break;
			case "GenerateSiteBackground":
				s = ((!validateInputXML(request.Form["customColors"], "<?xml version=\"1.0\"?><CustomColorXMLVerify xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:noNamespaceSchemaLocation=\"CustomColorXMLVerify.xsd\">{0}</CustomColorXMLVerify>", xsdUrl)) ? "Failed" : PublicSite.GenerateSiteBackground(web, request["backgroundType"], request["backgroundImgDir"], request["colorTheme"], request["customColors"]));
				break;
			case "CreateHeader":
			{
				string text3 = ((!(request.Form["category"] != "CustomImage")) ? request.Form["imgPath"] : (text + "images\\ThemeImages\\" + request.Form["category"] + "\\" + request.Form["imgPath"] + ".jpg"));
				s = ((!validateInputXML(request.Form["customColors"], "<?xml version=\"1.0\"?><CustomColorXMLVerify xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:noNamespaceSchemaLocation=\"CustomColorXMLVerify.xsd\">{0}</CustomColorXMLVerify>", xsdUrl)) ? "Failed" : HeaderImageIO.CreateThemeImage(web, text3, request.Form["layout"], request.Form["color"], text, request.Form["category"], request.Form["customColors"]));
				break;
			}
			case "ChangePattern":
				s = ((!validateInputXML(request.Form["customColors"], "<?xml version=\"1.0\"?><CustomColorXMLVerify xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:noNamespaceSchemaLocation=\"CustomColorXMLVerify.xsd\">{0}</CustomColorXMLVerify>", xsdUrl)) ? "Failed" : HeaderImageIO.ChangeThemeImagePattern(web, request.Form["layout"], request.Form["color"], text, request.Form["category"], request.Form["customColors"]));
				break;
			case "GenerateZoneBackground":
				s = PublicSite.GenerateSiteBackground(web, request["backgroundType"], request["backgroundImgDir"], (string)null, request["backgroundColor"], Convert.ToInt32(request["backgroundTotalHeight"], CultureInfo.InvariantCulture), Convert.ToInt32(request["backgroundSolidColorHeight"], CultureInfo.InvariantCulture), Convert.ToInt32(request["backgroundGradientColorHeight"], CultureInfo.InvariantCulture), getOpacity(request["opacity"]));
				break;
			case "GenerateBackgroundImageFromFile":
				s = PublicSite.GenerateBackgroundImageFromFile(web, request["filePath"], request["backgroundImgDir"], (string)null, getOpacity(request["opacity"]));
				break;
			case "CancelSave":
				s = HeaderImageIO.InitialLoad(web);
				break;
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1731606837u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Microsoft.SharePoint.Spx.WebSite.ApplicationPages.ServiceHandler", "ProcessRequest", "Exception thrown when processing the request: " + text2 + "  Url:" + request.Url.ToString()), SPXDiagnosticCategory.GetExceptionString(ex3));
		}
		response.Write(s);
	}

	private static float getOpacity(string value)
	{
		if (int.TryParse(value, out var result) && 0 <= result && result <= 100)
		{
			return (float)result / 100f;
		}
		return 1f;
	}

	private static string VideoConvert(HttpRequest request)
	{
		string text = request.Form["strVideoInput"];
		Video v = VideoProviderManager.FindVideo(text);
		return VideoProvider.GenerateEmbedHtml(text, v);
	}

	private static bool validateInputXML(string inputXML, string xmlTemplate, string xsdUrl)
	{
		if (string.IsNullOrEmpty(inputXML))
		{
			return true;
		}
		string xmlString = string.Format(CultureInfo.InvariantCulture, xmlTemplate, new object[1] { inputXML });
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Document;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.ValidationEventHandler += validationHandler;
		xmlReaderSettings.Schemas.Add(null, xsdUrl);
		return validateXML(xmlString, xmlReaderSettings);
	}

	private static bool validateXML(string xmlString, XmlReaderSettings validationSettings)
	{
		using StringReader input = new StringReader(xmlString);
		using XmlReader xmlReader = XmlReader.Create(input, validationSettings);
		bool result = true;
		try
		{
			while (xmlReader.Read())
			{
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606838u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Microsoft.SharePoint.Spx.WebSite.ApplicationPages.ServiceHandler", "ValidateXML", "Exception thrown when validating XML"), SPXDiagnosticCategory.GetExceptionString(ex));
			result = false;
		}
		return result;
	}
}
