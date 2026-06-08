using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class PageUrlNormalization
{
	private const string s_UrlKey = "PageNormalizedUrlCalculated";

	private static string[] m_ViewParamsBlackList = new string[11]
	{
		"FolderCTID", "PageFirstRow", "PagedPrev", "Paged", "p_FSObjType", "p_FileLeafRef", "Source", "SortField", "SortDir", "p_ID",
		"View"
	};

	private static string[] m_SPPageBlackList = new string[4] { "Mode", "Source", "ControlMode", "DisplayMode" };

	public static Uri GetUrl()
	{
		Uri result = null;
		if (HttpContext.Current != null)
		{
			string urlFromCache = GetUrlFromCache();
			if (!string.IsNullOrEmpty(urlFromCache))
			{
				result = new Uri(urlFromCache);
			}
			else
			{
				string relativeUri = ((SPUtility.OriginalServerRelativeRequestUrl != null) ? SPUtility.OriginalServerRelativeRequestUrl : string.Empty);
				Uri url = new Uri(SPAlternateUrl.ContextUri, relativeUri);
				result = GetUrl(url, PageUrlNormalizationOption.Default, (string[])null);
			}
		}
		return result;
	}

	public static void SetUrl(Uri url)
	{
		if (HttpContext.Current != null && null != url)
		{
			AddUrlToCache(url.AbsoluteUri);
			return;
		}
		ULS.SendTraceTag(942697592u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Url Could not be set as Current Context is null ", "", "");
	}

	public static void SetUrl(PageUrlNormalizationOption option)
	{
		if (HttpContext.Current != null)
		{
			string relativeUri = ((SPUtility.OriginalServerRelativeRequestUrl != null) ? SPUtility.OriginalServerRelativeRequestUrl : string.Empty);
			Uri url = new Uri(SPAlternateUrl.ContextUri, relativeUri);
			SetUrl(url, option, (string[])null);
		}
		else
		{
			ULS.SendTraceTag(942697593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Url Could not be set as Current Context is null ", "", "");
		}
	}

	public static void SetUrl(PageUrlNormalizationOption option, params string[] parameters)
	{
		if (HttpContext.Current != null)
		{
			string relativeUri = ((SPUtility.OriginalServerRelativeRequestUrl != null) ? SPUtility.OriginalServerRelativeRequestUrl : string.Empty);
			Uri url = new Uri(SPAlternateUrl.ContextUri, relativeUri);
			SetUrl(url, option, parameters);
		}
		else
		{
			ULS.SendTraceTag(942697594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Url Could not be set as Current Context is null ", "", "");
		}
	}

	public static void SetUrl(Uri url, PageUrlNormalizationOption option)
	{
		SetUrl(url, option, (string[])null);
	}

	public static void SetUrl(Uri url, PageUrlNormalizationOption option, params string[] parameters)
	{
		Uri uri = null;
		try
		{
			uri = NormalizeUrl(url, option, parameters);
			if (null != uri)
			{
				AddUrlToCache(uri.AbsoluteUri);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(942697776u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error calculating Normalized Url ", "", ex.Message);
		}
	}

	public static Uri GetUrl(Uri url, PageUrlNormalizationOption option)
	{
		return GetUrl(url, option, (string[])null);
	}

	public static Uri GetUrl(Uri url, PageUrlNormalizationOption option, params string[] parameters)
	{
		Uri uri = null;
		try
		{
			uri = NormalizeUrl(url, option, parameters);
			if (null != uri)
			{
				AddUrlToCache(uri.AbsoluteUri);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(942697777u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error calculating Normalized Url ", "", ex.Message);
		}
		if (!(uri == null))
		{
			return uri;
		}
		return url;
	}

	private static Uri GetSerializedAlternateAccessMappedUrl(Uri url)
	{
		if (!(null == SPFarm.Local) && SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(url.AbsoluteUri) != null)
		{
			return new Uri(SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(url.AbsoluteUri));
		}
		return url;
	}

	private static Uri GetDeserializedAlternateAccessMappedUrl(Uri url)
	{
		if (!(null == SPFarm.Local) && SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(url.AbsoluteUri, SPUrlZone.Intranet) != null)
		{
			return new Uri(SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(url.AbsoluteUri));
		}
		return url;
	}

	private static Uri PreserveParameters(Uri url, string[] Parameters)
	{
		Uri uri = url;
		if (null == url)
		{
			return null;
		}
		if (Parameters != null && Parameters.Length != 0 && !string.IsNullOrEmpty(url.Query))
		{
			string text = HttpUtility.UrlDecode(url.GetLeftPart(UriPartial.Path));
			string url2 = HttpUtility.UrlDecode(url.Query);
			string text2 = "?";
			for (int i = 0; i < Parameters.Length; i++)
			{
				string urlValueWithParam = GetUrlValueWithParam(url2, Parameters[i].Trim());
				if (!string.IsNullOrEmpty(urlValueWithParam))
				{
					text2 = text2 + urlValueWithParam + "&";
				}
			}
			if (text2.EndsWith("?") || text2.EndsWith("&"))
			{
				text2 = text2.Substring(0, text2.Length - 1);
			}
			uri = new Uri(text + text2);
		}
		else
		{
			uri = new Uri(HttpUtility.UrlDecode(url.GetLeftPart(UriPartial.Path)));
		}
		return GetSerializedAlternateAccessMappedUrl(PurgeUrl(uri));
	}

	private static Uri DiscardParameters(Uri url, string[] Parameters)
	{
		Uri uri = null;
		if (null == url)
		{
			return null;
		}
		if (Parameters == null || Parameters.Length == 0 || string.IsNullOrEmpty(url.Query))
		{
			uri = new Uri(HttpUtility.UrlDecode(url.OriginalString));
		}
		else
		{
			string text = HttpUtility.UrlDecode(url.GetLeftPart(UriPartial.Path));
			string url2 = HttpUtility.UrlDecode(url.Query);
			string text2 = HttpUtility.UrlDecode(url.Query);
			for (int i = 0; i < Parameters.Length; i++)
			{
				string urlValueWithParam = GetUrlValueWithParam(url2, Parameters[i].Trim());
				if (!string.IsNullOrEmpty(urlValueWithParam))
				{
					text2 = text2.Replace(urlValueWithParam, string.Empty);
				}
			}
			text2 = text2.Replace("&&", "&").Replace("?&", "?");
			if (text2.EndsWith("&") || text2.EndsWith("?"))
			{
				text2 = text2.Substring(0, text2.Length - 1);
			}
			uri = new Uri(HttpUtility.UrlDecode(text + text2));
		}
		return GetSerializedAlternateAccessMappedUrl(PurgeUrl(uri));
	}

	private static Uri DefaultModifier(Uri url)
	{
		Uri uri = url;
		bool flag = false;
		if (IsWacUrl(url))
		{
			uri = GenerateWACUrl(url);
		}
		if (SPContext.Current != null && null != url)
		{
			if (IsForm())
			{
				if (IsDocOrPictureLibrary())
				{
					uri = new Uri(url.GetLeftPart(UriPartial.Authority) + SPContext.Current.ListItemServerRelativeUrl);
				}
				else if (HttpContext.Current != null)
				{
					string valueCheckType = SPRequestParameterUtility.GetValueCheckType<int>(HttpContext.Current.Request, "Id");
					if (valueCheckType != null)
					{
						uri = new Uri(url.GetLeftPart(UriPartial.Authority) + SPContext.Current.List.DefaultDisplayFormUrl + "?Id=" + valueCheckType);
					}
				}
			}
			else if (IsView())
			{
				uri = DiscardParameters(uri, m_ViewParamsBlackList);
				flag = true;
			}
			else if (SPContext.Current.List != null)
			{
				uri = new Uri(url.GetLeftPart(UriPartial.Authority) + "/" + SPContext.Current.RootFolderUrl);
			}
			else
			{
				uri = DiscardParameters(uri, m_SPPageBlackList);
				flag = true;
			}
		}
		if (!flag && !(null == uri))
		{
			uri = GetSerializedAlternateAccessMappedUrl(PurgeUrl(uri));
		}
		return uri;
	}

	private static Uri NormalizeUrl(Uri url, PageUrlNormalizationOption mo, string[] Parameters)
	{
		Uri result = null;
		if (null != url)
		{
			switch (mo)
			{
			case PageUrlNormalizationOption.Default:
				result = DefaultModifier(url);
				break;
			case PageUrlNormalizationOption.NoModification:
				result = url;
				break;
			case PageUrlNormalizationOption.DiscardParameters:
				result = DiscardParameters(url, Parameters);
				break;
			case PageUrlNormalizationOption.PreserveParameters:
				result = PreserveParameters(url, Parameters);
				break;
			default:
				ULS.SendTraceTag(942697778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid PageUrlNormalizationOption specified ", "", "");
				break;
			}
		}
		return result;
	}

	private static string GetUrlFromCache()
	{
		string result = null;
		try
		{
			result = ((HttpContext.Current.Items["PageNormalizedUrlCalculated"] == null) ? null : HttpContext.Current.Items["PageNormalizedUrlCalculated"].ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(942697779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error retrieving HttpContext.Current.Items ", "PageNormalizedUrlCalculated", ex.Message);
		}
		return result;
	}

	private static void AddUrlToCache(string url)
	{
		try
		{
			bool flag = CheckCurrentCache(url);
			if (url != null && flag)
			{
				HttpContext.Current.Items.Add("PageNormalizedUrlCalculated", url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(942697780u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error updaing HttpContext.Current.Items ", "PageNormalizedUrlCalculated", ex.Message);
		}
	}

	private static bool CheckCurrentCache(string url)
	{
		bool result = false;
		try
		{
			string text = ((HttpContext.Current.Items["PageNormalizedUrlCalculated"] == null) ? null : HttpContext.Current.Items["PageNormalizedUrlCalculated"].ToString());
			if (string.IsNullOrEmpty(text))
			{
				result = true;
			}
			else if (string.Compare(url, text) != 0)
			{
				HttpContext.Current.Items.Remove("PageNormalizedUrlCalculated");
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(942697781u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error retrieving HttpContext.Current.Items ", "PageNormalizedUrlCalculated", ex.Message);
		}
		return result;
	}

	private static bool IsForm()
	{
		if (SPContext.Current.FormContext.FormMode != SPControlMode.Edit && SPContext.Current.FormContext.FormMode != SPControlMode.Display)
		{
			return SPContext.Current.FormContext.FormMode == SPControlMode.New;
		}
		return true;
	}

	private static bool IsDocOrPictureLibrary()
	{
		bool result = false;
		if (SPContext.Current != null && SPContext.Current.List != null)
		{
			result = SPContext.Current.List.BaseTemplate == SPListTemplateType.DocumentLibrary || SPContext.Current.List.BaseTemplate == SPListTemplateType.PictureLibrary;
		}
		return result;
	}

	public static bool IsWacUrl(Uri url)
	{
		if (url == null)
		{
			return false;
		}
		bool result = false;
		string[] array = new string[4] { "Wordviewer.aspx", "PowerPoint.aspx", "OneNote.aspx", "XLViewer.aspx" };
		if (!string.IsNullOrEmpty(url.AbsolutePath))
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (url.AbsolutePath.EndsWith(array[i], StringComparison.OrdinalIgnoreCase))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private static Uri GenerateWACUrl(Uri url)
	{
		string empty = string.Empty;
		Uri uri = null;
		try
		{
			if (!string.IsNullOrEmpty(url.Query) && url.Query.IndexOf("Id=", StringComparison.OrdinalIgnoreCase) > -1)
			{
				string text = url.Query.Substring(1);
				string[] separator = new string[1] { "&" };
				string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].StartsWith("id=", StringComparison.OrdinalIgnoreCase))
					{
						empty = url.GetLeftPart(UriPartial.Authority) + array[i].Substring(3);
						uri = new Uri(empty);
						break;
					}
					if (array[i].StartsWith("PresentationId=", StringComparison.OrdinalIgnoreCase))
					{
						empty = url.GetLeftPart(UriPartial.Authority) + array[i].Substring(15);
						uri = new Uri(empty);
						break;
					}
				}
			}
		}
		catch (ArgumentOutOfRangeException ex)
		{
			ULS.SendTraceTag(1668102263u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.Message, "error extracting wac url", "");
		}
		catch (UriFormatException ex2)
		{
			ULS.SendTraceTag(1668102264u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex2.Message, "error extracting wac url", "");
		}
		catch (ArgumentNullException ex3)
		{
			ULS.SendTraceTag(1668102265u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex3.Message, "error extracting wac url", "");
		}
		if (null == uri)
		{
			uri = url;
		}
		return uri;
	}

	private static bool IsView()
	{
		bool result = false;
		try
		{
			result = null != SPContext.Current.ViewContext.View;
		}
		catch
		{
		}
		return result;
	}

	private static Uri PurgeUrl(Uri url)
	{
		Uri result = null;
		if (null != url)
		{
			string text = url.AbsoluteUri;
			if (!string.IsNullOrEmpty(url.Fragment))
			{
				text = text.Replace(url.Fragment, "");
			}
			text = text.Replace("&&", "&").Replace("?&", "?");
			if (text.EndsWith("&") || text.EndsWith("?"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			result = new Uri(text);
		}
		return result;
	}

	private static string GetUrlValue(string url, ref int offset)
	{
		int num = url.IndexOf('&', offset);
		string str;
		if (num == -1)
		{
			str = url.Substring(offset);
			offset = url.Length;
		}
		else
		{
			str = url.Substring(offset, num - offset);
			offset = num + 1;
		}
		return HttpUtility.UrlDecode(str);
	}

	private static void GetUrlValueIndex(string url, ref int offset)
	{
		int num = url.IndexOf('&', offset);
		if (num == -1)
		{
			offset = url.Length;
		}
		else
		{
			offset = num;
		}
	}

	private static string GetUrlValueWithParam(string url, string param)
	{
		int num = url.IndexOf(param, StringComparison.InvariantCultureIgnoreCase);
		if (num == -1)
		{
			return string.Empty;
		}
		int length = url.Length;
		int length2 = param.Length;
		if (num + length2 + 1 > length || string.Compare(url, num, param, 0, length2, StringComparison.Ordinal) != 0 || url[num + length2] != '=')
		{
			return string.Empty;
		}
		int offset = num + length2 + 1;
		GetUrlValueIndex(url, ref offset);
		return url.Substring(num, offset - num);
	}
}
