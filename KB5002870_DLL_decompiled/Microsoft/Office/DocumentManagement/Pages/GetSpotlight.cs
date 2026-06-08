using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class GetSpotlight : IHttpHandler
{
	private class CtTemplate
	{
		internal SPContentType Ct;

		internal string Url;

		internal string AppId;

		internal CtTemplate(SPContentType p_ct, string p_url, string p_appId)
		{
			Ct = p_ct;
			Url = p_url;
			AppId = p_appId;
		}
	}

	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		HttpRequest request = context.Request;
		HttpResponse response = context.Response;
		string text = request.QueryString["ListName"];
		string text2 = request.QueryString["App"];
		int result = CultureInfo.CurrentCulture.LCID;
		string text3 = context.Request.QueryString["lidhelp"];
		if (!string.IsNullOrEmpty(text3) && !int.TryParse(text3, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
		{
			throw new ArgumentException("lidhelp must be an integer");
		}
		if (string.IsNullOrEmpty(text))
		{
			response.StatusCode = 400;
			return;
		}
		text2 = text2 ?? string.Empty;
		text2 = text2.ToUpper(CultureInfo.InvariantCulture);
		bool flag = false;
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		try
		{
			SPUtility.SetThreadCulture(contextWeb);
			SPList list = contextWeb.GetList(UrlUtility.EnsureTrailingSlash(contextWeb.Url) + text);
			((SPSecurableObject)list).CheckPermissions((SPBasePermissions)2);
			SPDocumentLibrary val = (SPDocumentLibrary)(object)((list is SPDocumentLibrary) ? list : null);
			if (val == null)
			{
				throw new ArgumentException("doclib must not be null");
			}
			List<CtTemplate> list2 = new List<CtTemplate>();
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val2 = item;
				string documentTemplateUrl = val2.DocumentTemplateUrl;
				if (!string.IsNullOrEmpty(documentTemplateUrl))
				{
					string appId = GetAppId(documentTemplateUrl);
					if (!string.IsNullOrEmpty(appId) && (string.IsNullOrEmpty(text2) || appId.Equals(text2, StringComparison.OrdinalIgnoreCase)))
					{
						list2.Add(new CtTemplate(val2, documentTemplateUrl, appId));
					}
				}
			}
			string s = GenerateSpotlightXml(contextWeb, result, list.ParentWeb.Url + '/' + list.RootFolder.Url, list2);
			response.ContentEncoding = Encoding.UTF8;
			response.ContentType = "text/XML";
			response.Cache.SetExpires(DateTime.Now);
			response.Cache.SetCacheability(HttpCacheability.Public);
			response.Write(s);
		}
		catch (UnauthorizedAccessException ex)
		{
			response.StatusCode = 401;
			SPUtility.HandleAccessDenied((Exception)ex);
		}
		catch (FileNotFoundException)
		{
			response.StatusCode = 404;
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex4)
		{
			ULSEvent.eventDlcTmplDiscSpotlightGenerationFailed_s.Send(ex4.Message);
			flag = true;
		}
		if (flag)
		{
			response.StatusCode = 500;
		}
	}

	private static string GetAppId(string templateUrl)
	{
		Regex regex = new Regex("(?i:)\\.(((?<WD>do[ct])|(?<XL>xl[st])|(?<PP>p[po]t))[xm]?|(?<VO>v(s[dstx]|[dt]x)))$");
		Match match = regex.Match(templateUrl);
		string[] groupNames = regex.GetGroupNames();
		foreach (string text in groupNames)
		{
			if (!int.TryParse(text, out var _) && match.Groups[text].Success)
			{
				return text;
			}
		}
		return string.Empty;
	}

	private static string GenerateSpotlightXml(SPWeb web, int lcid, string doclibUrl, List<CtTemplate> templates)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings);
		xmlWriter.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\"");
		xmlWriter.WriteComment("Office Server generated Spotlight XML");
		string text = "urn:schemas-microsoft-com:office:office";
		xmlWriter.WriteStartElement("o", "featuredcontent", text);
		xmlWriter.WriteAttributeString("lcid", lcid.ToString(CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("xmlns", "o", null, text);
		List<string> list = new List<string>();
		foreach (CtTemplate template in templates)
		{
			if (!list.Contains(template.AppId))
			{
				list.Add(template.AppId);
			}
		}
		foreach (string item in list)
		{
			xmlWriter.WriteStartElement("o", "application", text);
			xmlWriter.WriteAttributeString("id", item);
			xmlWriter.WriteStartElement("o", "featuredtemplates", text);
			xmlWriter.WriteAttributeString("startdate", "1901-01-01");
			xmlWriter.WriteAttributeString("enddate", "2201-01-01");
			foreach (CtTemplate template2 in templates)
			{
				if (string.Equals(template2.AppId, item, StringComparison.OrdinalIgnoreCase))
				{
					string name;
					string templateFullUrl;
					string templateLastModifiedDate;
					string templateFileName;
					try
					{
						name = template2.Ct.Name;
						GetTemplateFileDetails(web, template2.Url, out templateFullUrl, out templateLastModifiedDate, out templateFileName);
					}
					catch
					{
						continue;
					}
					xmlWriter.WriteStartElement("o", "featuredtemplate", text);
					xmlWriter.WriteAttributeString("source", templateFullUrl);
					xmlWriter.WriteAttributeString("lmod", templateLastModifiedDate);
					xmlWriter.WriteAttributeString("savelocation", doclibUrl);
					xmlWriter.WriteAttributeString("title", name);
					xmlWriter.WriteAttributeString("filename", templateFileName);
					xmlWriter.WriteEndElement();
				}
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		return stringWriter.ToString();
	}

	private static void GetTemplateFileDetails(SPWeb currentWeb, string templateUrl, out string templateFullUrl, out string templateLastModifiedDate, out string templateFileName)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		templateFullUrl = string.Empty;
		templateLastModifiedDate = string.Empty;
		templateFileName = string.Empty;
		try
		{
			SPFile file = currentWeb.GetFile(templateUrl);
			GetTemplateFileDetails(currentWeb, file, out templateFullUrl, out templateLastModifiedDate, out templateFileName);
		}
		catch
		{
			ULS.SendTraceTag(2371589u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "GetSpotlight.GetTemplateFileDetails(): Failed to open template file {0} from current web, trying other webs in the site collection.", templateUrl);
			try
			{
				string text = currentWeb.Site.MakeFullUrl(templateUrl);
				SPSite val = new SPSite(text);
				try
				{
					if (val.ID == currentWeb.Site.ID)
					{
						SPWeb val2 = val.OpenWeb();
						try
						{
							SPFile file2 = val2.GetFile(text);
							GetTemplateFileDetails(val2, file2, out templateFullUrl, out templateLastModifiedDate, out templateFileName);
							return;
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch
			{
				ULS.SendTraceTag(2371590u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "GetSpotlight.GetTemplateFileDetails(): Failed to open template file {0} from the current site collection, skipping.", templateUrl);
				throw new FileNotFoundException(templateUrl);
			}
		}
	}

	private static void GetTemplateFileDetails(SPWeb web, SPFile file, out string templateFullUrl, out string templateLastModifiedDate, out string templateFileName)
	{
		templateFullUrl = web.Url + '/' + file.Url;
		templateLastModifiedDate = file.TimeLastModified.ToString("R", CultureInfo.InvariantCulture);
		templateFileName = file.Name;
	}
}
