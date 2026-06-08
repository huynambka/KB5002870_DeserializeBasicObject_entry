using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class WebsImpl : SPBaseImpl, IWebs
{
	internal const string GuidFormat = "B";

	public WebsImpl(WebService webService)
		: base(webService)
	{
	}

	public SPChunkedStringBuffer GetWebCollection()
	{
		SPWebCollection val = null;
		val = (((SPSecurableObject)base.Web).DoesUserHavePermissions((SPBasePermissions)67108864) ? base.Web.Webs : base.Web.GetSubwebsForCurrentUser());
		return GetWebCollection(val);
	}

	protected SPChunkedStringBuffer GetWebCollection(SPWebCollection webs)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("Webs");
			foreach (SPWeb item in (SPBaseCollection)webs)
			{
				SPWeb val3 = item;
				((XmlWriter)(object)val2).WriteStartElement("Web");
				((XmlWriter)(object)val2).WriteAttributeString("Title", val3.Title);
				((XmlWriter)(object)val2).WriteAttributeString("Url", val3.Url);
				((XmlWriter)(object)val2).WriteEndElement();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	protected string GetWeb(SPWeb web)
	{
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder)))
		{
			xmlTextWriter.WriteStartElement("Web");
			xmlTextWriter.WriteAttributeString("Title", web.Title);
			xmlTextWriter.WriteAttributeString("Url", web.Url);
			xmlTextWriter.WriteAttributeString("Description", web.Description);
			xmlTextWriter.WriteAttributeString("Language", web.Language.ToString());
			xmlTextWriter.WriteAttributeString("FarmId", ((SPPersistedObject)((SPPersistedObject)web.Site.WebApplication).Farm).Id.ToString("B"));
			xmlTextWriter.WriteAttributeString("SiteId", web.Site.ID.ToString("B"));
			if (!((SPPersistedObject)web.Site.WebApplication).Farm.ServerDebugFlags.Contains(33001))
			{
				xmlTextWriter.WriteAttributeString("IsSPO", SPGlobal.IsSPO.ToString(CultureInfo.InvariantCulture));
			}
			xmlTextWriter.WriteAttributeString("Id", web.ID.ToString("B"));
			bool flag = web.EffectiveExcludeFromOfflineClient;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent);
			if (flag4 && SPUtility.ShouldRestrictUnmanagedSyncClient(base.Context.Request, web, (bool?)null))
			{
				flag = true;
			}
			bool flag5 = false;
			bool flag6 = false;
			SPUtility.GetGrooveBlockState(base.Context.Request, web, ref flag5, ref flag6);
			if (!flag && flag5)
			{
				flag = true;
				flag2 = true;
			}
			if (flag6)
			{
				flag3 = true;
			}
			if (!flag2 && flag3)
			{
				xmlTextWriter.WriteAttributeString("ClientOnDeprecatedPath", true.ToString());
			}
			else if (flag4)
			{
				xmlTextWriter.WriteAttributeString("ClientOnDeprecatedPath", false.ToString());
			}
			xmlTextWriter.WriteAttributeString("ExcludeFromOfflineClient", flag.ToString());
			if (flag2 || flag4)
			{
				xmlTextWriter.WriteAttributeString("ClientNoLongerSupported", flag2.ToString());
			}
			xmlTextWriter.WriteAttributeString("CellStorageWebServiceEnabled", web.Site.WebApplication.CellStorageWebServiceEnabled.ToString(CultureInfo.InvariantCulture));
			SPChunkedStringBuffer val = new SPChunkedStringBuffer();
			try
			{
				ListDataImpl.AppendAlternateUrls(val, web.Site, includeAttributeName: false);
				if (((SPChunkedArrayList<char>)(object)val).Length > 0)
				{
					xmlTextWriter.WriteAttributeString("AlternateUrls", ((object)val).ToString());
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			xmlTextWriter.WriteEndElement();
			if (flag4)
			{
				string text = "Undefined";
				string value = ((object)(WebTemplate)(-1)).ToString();
				if (web != null)
				{
					text = ((web.CurrentUser != null) ? web.CurrentUser.IsSiteAdmin.ToString() : text);
					value = web.WebTemplateId.ToString();
				}
				SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(37042313u), "Groove GetWeb request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
				{
					{ "IsSiteAdmin", text },
					{ "WebTemplateId", value }
				}, (string)null);
			}
		}
		return stringBuilder.ToString();
	}

	public string GetWeb(string webUrl)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		SPWeb web = base.Web;
		string text = SPHttpUtility.UrlPathDecode(webUrl, false);
		if (webUrl == "" || webUrl == "." || SPUtilityInternal.StsCompareStrings(webUrl, web.Url) || SPUtilityInternal.StsCompareStrings(text, web.Url))
		{
			return GetWeb(web);
		}
		foreach (SPWeb item in (SPBaseCollection)web.Webs)
		{
			SPWeb val = item;
			if (SPUtilityInternal.StsCompareStrings(val.Url, webUrl) || SPUtilityInternal.StsCompareStrings(val.Url, text))
			{
				return GetWeb(val);
			}
		}
		throw SoapErrors.MakeCOMException((SoapErrorsEnum)1, new object[1] { "webUrl" });
	}

	public SPChunkedStringBuffer GetListTemplates()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			base.Web.ListTemplates.GetSchemaXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetAllSubWebCollection()
	{
		return GetWebCollection(base.Site.AllWebs);
	}

	public string WebUrlFromPageUrl(string pageUrl)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPSite val = null;
		SPWeb val2 = null;
		string result = null;
		try
		{
			val = new SPSite(new Uri(pageUrl).ToString());
			val2 = val.OpenWeb();
			result = SPUtility.GetFullUrl(val, val2.ServerRelativeUrl);
			if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
			{
				string text = "Undefined";
				string value = ((object)(WebTemplate)(-1)).ToString();
				if (val2 != null)
				{
					text = ((val2.CurrentUser != null) ? val2.CurrentUser.IsSiteAdmin.ToString() : text);
					value = val2.WebTemplateId.ToString();
				}
				SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(37042314u), "Groove WebUrlFromPageUrl request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
				{
					{ "IsSiteAdmin", text },
					{ "WebTemplateId", value }
				}, (string)null);
			}
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
			if (val2 != null)
			{
				val2.Close();
			}
		}
		return result;
	}

	public CustomizedPageStatus GetCustomizedPageStatus(string fileUrl)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		SPFile file = base.Web.GetFile(fileUrl);
		return (CustomizedPageStatus)file.CustomizedPageStatus;
	}

	public void RevertFileContentStream(string fileUrl)
	{
		SPFile file = base.Web.GetFile(fileUrl);
		file.RevertContentStream();
	}

	public void RevertAllFileContentStreams()
	{
		base.Web.RevertAllDocumentContentStreams();
	}

	public void CustomizeCss(string cssFile)
	{
		base.Web.CustomizeCss(cssFile);
		base.Web.Update();
	}

	public void RevertCss(string cssFile)
	{
		base.Web.RevertCss(cssFile);
		base.Web.Update();
	}

	public string GetObjectIdFromUrl(string objectUrl)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected I4, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected I4, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		SPSite val = null;
		SPWeb val2 = null;
		Guid empty = Guid.Empty;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		SPList val3 = null;
		SPBaseType val4 = (SPBaseType)(-1);
		SPListTemplateType val5 = (SPListTemplateType)(-1);
		int num = 0;
		try
		{
			val = new SPSite(new Uri(objectUrl).ToString());
			val2 = val.OpenWeb();
			object objectForUrl = val2.GetObjectForUrl(objectUrl, ref empty);
			if (empty != Guid.Empty)
			{
				val3 = val2.Lists[empty];
				val4 = val3.BaseType;
				val5 = val3.BaseTemplate;
			}
			if (objectForUrl is SPListItem)
			{
				flag = true;
				SPListItem val6 = (SPListItem)((objectForUrl is SPListItem) ? objectForUrl : null);
				num = ((SPItem)val6).ID;
				if (val6.Folder != null)
				{
					flag3 = true;
				}
				if (val3 != null && (int)val3.BaseType == 1)
				{
					if (val6.File != null)
					{
						flag2 = true;
					}
					else if (val6.Folder != null)
					{
						flag3 = true;
					}
				}
			}
			else if (objectForUrl is SPFile)
			{
				flag2 = true;
			}
			else if (objectForUrl is SPFolder)
			{
				flag3 = true;
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			xmlTextWriter.WriteStartElement("ObjectId");
			xmlTextWriter.WriteAttributeString("ListId", (empty != Guid.Empty) ? empty.ToString("B") : "");
			if (val3 != null)
			{
				xmlTextWriter.WriteAttributeString("ListServerTemplate", Convert.ToString((uint)(int)val5));
				xmlTextWriter.WriteAttributeString("ListBaseType", Convert.ToString((uint)(int)val4));
			}
			xmlTextWriter.WriteAttributeString("ListItem", Convert.ToString(flag));
			if (flag)
			{
				xmlTextWriter.WriteAttributeString("ListItemId", Convert.ToString(num, CultureInfo.InvariantCulture));
			}
			xmlTextWriter.WriteAttributeString("File", Convert.ToString(flag2));
			xmlTextWriter.WriteAttributeString("Folder", Convert.ToString(flag3));
			SPChunkedStringBuffer val7 = new SPChunkedStringBuffer();
			try
			{
				ListDataImpl.AppendAlternateUrls(val7, val, includeAttributeName: false);
				if (((SPChunkedArrayList<char>)(object)val7).Length > 0)
				{
					xmlTextWriter.WriteAttributeString("AlternateUrls", ((object)val7).ToString());
				}
			}
			finally
			{
				((IDisposable)val7)?.Dispose();
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
			if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
			{
				string text = "Undefined";
				string value = ((object)(WebTemplate)(-1)).ToString();
				if (val2 != null)
				{
					text = ((val2.CurrentUser != null) ? val2.CurrentUser.IsSiteAdmin.ToString() : text);
					value = val2.WebTemplateId.ToString();
				}
				SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(37042315u), "Groove GetObjectIdFromUrl request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
				{
					{
						"ListId",
						empty.ToString("B")
					},
					{
						"SPListTemplateType",
						((object)val5).ToString()
					},
					{ "IsSiteAdmin", text },
					{ "WebTemplateId", value }
				}, (string)null);
			}
			return stringBuilder.ToString();
		}
		catch (FileNotFoundException)
		{
			string redirectUrl = SPSite.GetRedirectUrl(new Uri(objectUrl));
			if (!string.IsNullOrEmpty(redirectUrl))
			{
				throw new SPException(redirectUrl, -2130575358);
			}
			throw new SPException(SPResource.GetString("ItemAtUrlDoesNotExist", new object[1] { objectUrl }), -2147024894);
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
			if (val2 != null)
			{
				val2.Close();
			}
		}
	}
}
