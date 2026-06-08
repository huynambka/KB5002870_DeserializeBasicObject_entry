using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02003545 RID: 13637
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class PageUrlNormalization
	{
		// Token: 0x0601FBDB RID: 130011 RVA: 0x00AFE7C0 File Offset: 0x00AFC9C0
		public static Uri GetUrl()
		{
			Uri uri = null;
			if (HttpContext.Current != null)
			{
				string urlFromCache = PageUrlNormalization.GetUrlFromCache();
				if (!string.IsNullOrEmpty(urlFromCache))
				{
					uri = new Uri(urlFromCache);
				}
				else
				{
					string text = ((SPUtility.OriginalServerRelativeRequestUrl != null) ? SPUtility.OriginalServerRelativeRequestUrl : string.Empty);
					Uri uri2 = new Uri(SPAlternateUrl.ContextUri, text);
					uri = PageUrlNormalization.GetUrl(uri2, PageUrlNormalizationOption.Default, null);
				}
			}
			return uri;
		}

		// Token: 0x0601FBDC RID: 130012 RVA: 0x00AFE818 File Offset: 0x00AFCA18
		public static void SetUrl(Uri url)
		{
			if (HttpContext.Current != null && null != url)
			{
				PageUrlNormalization.AddUrlToCache(url.AbsoluteUri);
				return;
			}
			ULS.SendTraceTag(942697592U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Url Could not be set as Current Context is null ", new object[] { "", "" });
		}

		// Token: 0x0601FBDD RID: 130013 RVA: 0x00AFE870 File Offset: 0x00AFCA70
		public static void SetUrl(PageUrlNormalizationOption option)
		{
			if (HttpContext.Current != null)
			{
				string text = ((SPUtility.OriginalServerRelativeRequestUrl != null) ? SPUtility.OriginalServerRelativeRequestUrl : string.Empty);
				Uri uri = new Uri(SPAlternateUrl.ContextUri, text);
				PageUrlNormalization.SetUrl(uri, option, null);
				return;
			}
			ULS.SendTraceTag(942697593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Url Could not be set as Current Context is null ", new object[] { "", "" });
		}

		// Token: 0x0601FBDE RID: 130014 RVA: 0x00AFE8DC File Offset: 0x00AFCADC
		public static void SetUrl(PageUrlNormalizationOption option, params string[] parameters)
		{
			if (HttpContext.Current != null)
			{
				string text = ((SPUtility.OriginalServerRelativeRequestUrl != null) ? SPUtility.OriginalServerRelativeRequestUrl : string.Empty);
				Uri uri = new Uri(SPAlternateUrl.ContextUri, text);
				PageUrlNormalization.SetUrl(uri, option, parameters);
				return;
			}
			ULS.SendTraceTag(942697594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Url Could not be set as Current Context is null ", new object[] { "", "" });
		}

		// Token: 0x0601FBDF RID: 130015 RVA: 0x00AFE947 File Offset: 0x00AFCB47
		public static void SetUrl(Uri url, PageUrlNormalizationOption option)
		{
			PageUrlNormalization.SetUrl(url, option, null);
		}

		// Token: 0x0601FBE0 RID: 130016 RVA: 0x00AFE954 File Offset: 0x00AFCB54
		public static void SetUrl(Uri url, PageUrlNormalizationOption option, params string[] parameters)
		{
			try
			{
				Uri uri = PageUrlNormalization.NormalizeUrl(url, option, parameters);
				if (null != uri)
				{
					PageUrlNormalization.AddUrlToCache(uri.AbsoluteUri);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(942697776U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error calculating Normalized Url ", new object[] { "", ex.Message });
			}
		}

		// Token: 0x0601FBE1 RID: 130017 RVA: 0x00AFE9C4 File Offset: 0x00AFCBC4
		public static Uri GetUrl(Uri url, PageUrlNormalizationOption option)
		{
			return PageUrlNormalization.GetUrl(url, option, null);
		}

		// Token: 0x0601FBE2 RID: 130018 RVA: 0x00AFE9D0 File Offset: 0x00AFCBD0
		public static Uri GetUrl(Uri url, PageUrlNormalizationOption option, params string[] parameters)
		{
			Uri uri = null;
			try
			{
				uri = PageUrlNormalization.NormalizeUrl(url, option, parameters);
				if (null != uri)
				{
					PageUrlNormalization.AddUrlToCache(uri.AbsoluteUri);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(942697777U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error calculating Normalized Url ", new object[] { "", ex.Message });
			}
			if (!(uri == null))
			{
				return uri;
			}
			return url;
		}

		// Token: 0x0601FBE3 RID: 130019 RVA: 0x00AFEA4C File Offset: 0x00AFCC4C
		private static Uri GetSerializedAlternateAccessMappedUrl(Uri url)
		{
			if (!(null == SPFarm.Local) && SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(url.AbsoluteUri) != null)
			{
				return new Uri(SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(url.AbsoluteUri));
			}
			return url;
		}

		// Token: 0x0601FBE4 RID: 130020 RVA: 0x00AFEA9C File Offset: 0x00AFCC9C
		private static Uri GetDeserializedAlternateAccessMappedUrl(Uri url)
		{
			if (!(null == SPFarm.Local) && SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(url.AbsoluteUri, SPUrlZone.Intranet) != null)
			{
				return new Uri(SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(url.AbsoluteUri));
			}
			return url;
		}

		// Token: 0x0601FBE5 RID: 130021 RVA: 0x00AFEAEC File Offset: 0x00AFCCEC
		private static Uri PreserveParameters(Uri url, string[] Parameters)
		{
			if (null == url)
			{
				return null;
			}
			Uri uri;
			if (Parameters != null && Parameters.Length != 0 && !string.IsNullOrEmpty(url.Query))
			{
				string text = HttpUtility.UrlDecode(url.GetLeftPart(UriPartial.Path));
				string text2 = HttpUtility.UrlDecode(url.Query);
				string text3 = "?";
				for (int i = 0; i < Parameters.Length; i++)
				{
					string urlValueWithParam = PageUrlNormalization.GetUrlValueWithParam(text2, Parameters[i].Trim());
					if (!string.IsNullOrEmpty(urlValueWithParam))
					{
						text3 = text3 + urlValueWithParam + "&";
					}
				}
				if (text3.EndsWith("?") || text3.EndsWith("&"))
				{
					text3 = text3.Substring(0, text3.Length - 1);
				}
				uri = new Uri(text + text3);
			}
			else
			{
				uri = new Uri(HttpUtility.UrlDecode(url.GetLeftPart(UriPartial.Path)));
			}
			return PageUrlNormalization.GetSerializedAlternateAccessMappedUrl(PageUrlNormalization.PurgeUrl(uri));
		}

		// Token: 0x0601FBE6 RID: 130022 RVA: 0x00AFEBD4 File Offset: 0x00AFCDD4
		private static Uri DiscardParameters(Uri url, string[] Parameters)
		{
			if (null == url)
			{
				return null;
			}
			Uri uri;
			if (Parameters == null || Parameters.Length == 0 || string.IsNullOrEmpty(url.Query))
			{
				uri = new Uri(HttpUtility.UrlDecode(url.OriginalString));
			}
			else
			{
				string text = HttpUtility.UrlDecode(url.GetLeftPart(UriPartial.Path));
				string text2 = HttpUtility.UrlDecode(url.Query);
				string text3 = HttpUtility.UrlDecode(url.Query);
				for (int i = 0; i < Parameters.Length; i++)
				{
					string urlValueWithParam = PageUrlNormalization.GetUrlValueWithParam(text2, Parameters[i].Trim());
					if (!string.IsNullOrEmpty(urlValueWithParam))
					{
						text3 = text3.Replace(urlValueWithParam, string.Empty);
					}
				}
				text3 = text3.Replace("&&", "&").Replace("?&", "?");
				if (text3.EndsWith("&") || text3.EndsWith("?"))
				{
					text3 = text3.Substring(0, text3.Length - 1);
				}
				uri = new Uri(HttpUtility.UrlDecode(text + text3));
			}
			return PageUrlNormalization.GetSerializedAlternateAccessMappedUrl(PageUrlNormalization.PurgeUrl(uri));
		}

		// Token: 0x0601FBE7 RID: 130023 RVA: 0x00AFECE0 File Offset: 0x00AFCEE0
		private static Uri DefaultModifier(Uri url)
		{
			Uri uri = url;
			bool flag = false;
			if (PageUrlNormalization.IsWacUrl(url))
			{
				uri = PageUrlNormalization.GenerateWACUrl(url);
			}
			if (SPContext.Current != null && null != url)
			{
				if (PageUrlNormalization.IsForm())
				{
					if (PageUrlNormalization.IsDocOrPictureLibrary())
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
				else if (PageUrlNormalization.IsView())
				{
					uri = PageUrlNormalization.DiscardParameters(uri, PageUrlNormalization.m_ViewParamsBlackList);
					flag = true;
				}
				else if (SPContext.Current.List != null)
				{
					uri = new Uri(url.GetLeftPart(UriPartial.Authority) + "/" + SPContext.Current.RootFolderUrl);
				}
				else
				{
					uri = PageUrlNormalization.DiscardParameters(uri, PageUrlNormalization.m_SPPageBlackList);
					flag = true;
				}
			}
			if (!flag && !(null == uri))
			{
				uri = PageUrlNormalization.GetSerializedAlternateAccessMappedUrl(PageUrlNormalization.PurgeUrl(uri));
			}
			return uri;
		}

		// Token: 0x0601FBE8 RID: 130024 RVA: 0x00AFEE00 File Offset: 0x00AFD000
		private static Uri NormalizeUrl(Uri url, PageUrlNormalizationOption mo, string[] Parameters)
		{
			Uri uri = null;
			if (null != url)
			{
				switch (mo)
				{
				case PageUrlNormalizationOption.Default:
					uri = PageUrlNormalization.DefaultModifier(url);
					break;
				case PageUrlNormalizationOption.NoModification:
					uri = url;
					break;
				case PageUrlNormalizationOption.PreserveParameters:
					uri = PageUrlNormalization.PreserveParameters(url, Parameters);
					break;
				case PageUrlNormalizationOption.DiscardParameters:
					uri = PageUrlNormalization.DiscardParameters(url, Parameters);
					break;
				default:
					ULS.SendTraceTag(942697778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid PageUrlNormalizationOption specified ", new object[] { "", "" });
					break;
				}
			}
			return uri;
		}

		// Token: 0x0601FBE9 RID: 130025 RVA: 0x00AFEE84 File Offset: 0x00AFD084
		private static string GetUrlFromCache()
		{
			string text = null;
			try
			{
				text = ((HttpContext.Current.Items["PageNormalizedUrlCalculated"] == null) ? null : HttpContext.Current.Items["PageNormalizedUrlCalculated"].ToString());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(942697779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error retrieving HttpContext.Current.Items ", new object[] { "PageNormalizedUrlCalculated", ex.Message });
			}
			return text;
		}

		// Token: 0x0601FBEA RID: 130026 RVA: 0x00AFEF0C File Offset: 0x00AFD10C
		private static void AddUrlToCache(string url)
		{
			try
			{
				bool flag = PageUrlNormalization.CheckCurrentCache(url);
				if (url != null && flag)
				{
					HttpContext.Current.Items.Add("PageNormalizedUrlCalculated", url);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(942697780U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error updaing HttpContext.Current.Items ", new object[] { "PageNormalizedUrlCalculated", ex.Message });
			}
		}

		// Token: 0x0601FBEB RID: 130027 RVA: 0x00AFEF80 File Offset: 0x00AFD180
		private static bool CheckCurrentCache(string url)
		{
			bool flag = false;
			try
			{
				string text = ((HttpContext.Current.Items["PageNormalizedUrlCalculated"] == null) ? null : HttpContext.Current.Items["PageNormalizedUrlCalculated"].ToString());
				if (string.IsNullOrEmpty(text))
				{
					flag = true;
				}
				else if (string.Compare(url, text) != 0)
				{
					HttpContext.Current.Items.Remove("PageNormalizedUrlCalculated");
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(942697781U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error retrieving HttpContext.Current.Items ", new object[] { "PageNormalizedUrlCalculated", ex.Message });
			}
			return flag;
		}

		// Token: 0x0601FBEC RID: 130028 RVA: 0x00AFF034 File Offset: 0x00AFD234
		private static bool IsForm()
		{
			return SPContext.Current.FormContext.FormMode == SPControlMode.Edit || SPContext.Current.FormContext.FormMode == SPControlMode.Display || SPContext.Current.FormContext.FormMode == SPControlMode.New;
		}

		// Token: 0x0601FBED RID: 130029 RVA: 0x00AFF070 File Offset: 0x00AFD270
		private static bool IsDocOrPictureLibrary()
		{
			bool flag = false;
			if (SPContext.Current != null && SPContext.Current.List != null)
			{
				flag = SPContext.Current.List.BaseTemplate == SPListTemplateType.DocumentLibrary || SPContext.Current.List.BaseTemplate == SPListTemplateType.PictureLibrary;
			}
			return flag;
		}

		// Token: 0x0601FBEE RID: 130030 RVA: 0x00AFF0C0 File Offset: 0x00AFD2C0
		public static bool IsWacUrl(Uri url)
		{
			if (url == null)
			{
				return false;
			}
			bool flag = false;
			string[] array = new string[] { "Wordviewer.aspx", "PowerPoint.aspx", "OneNote.aspx", "XLViewer.aspx" };
			if (!string.IsNullOrEmpty(url.AbsolutePath))
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (url.AbsolutePath.EndsWith(array[i], StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601FBEF RID: 130031 RVA: 0x00AFF134 File Offset: 0x00AFD334
		private static Uri GenerateWACUrl(Uri url)
		{
			string text = string.Empty;
			Uri uri = null;
			try
			{
				if (!string.IsNullOrEmpty(url.Query) && url.Query.IndexOf("Id=", StringComparison.OrdinalIgnoreCase) > -1)
				{
					string text2 = url.Query.Substring(1);
					string[] array = new string[] { "&" };
					string[] array2 = text2.Split(array, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < array2.Length; i++)
					{
						if (array2[i].StartsWith("id=", StringComparison.OrdinalIgnoreCase))
						{
							text = url.GetLeftPart(UriPartial.Authority) + array2[i].Substring(3);
							uri = new Uri(text);
							break;
						}
						if (array2[i].StartsWith("PresentationId=", StringComparison.OrdinalIgnoreCase))
						{
							text = url.GetLeftPart(UriPartial.Authority) + array2[i].Substring(15);
							uri = new Uri(text);
							break;
						}
					}
				}
			}
			catch (ArgumentOutOfRangeException ex)
			{
				ULS.SendTraceTag(1668102263U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.Message, new object[] { "error extracting wac url", "" });
			}
			catch (UriFormatException ex2)
			{
				ULS.SendTraceTag(1668102264U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex2.Message, new object[] { "error extracting wac url", "" });
			}
			catch (ArgumentNullException ex3)
			{
				ULS.SendTraceTag(1668102265U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex3.Message, new object[] { "error extracting wac url", "" });
			}
			if (null == uri)
			{
				uri = url;
			}
			return uri;
		}

		// Token: 0x0601FBF0 RID: 130032 RVA: 0x00AFF2F8 File Offset: 0x00AFD4F8
		private static bool IsView()
		{
			bool flag = false;
			try
			{
				flag = null != SPContext.Current.ViewContext.View;
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x0601FBF1 RID: 130033 RVA: 0x00AFF334 File Offset: 0x00AFD534
		private static Uri PurgeUrl(Uri url)
		{
			Uri uri = null;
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
				uri = new Uri(text);
			}
			return uri;
		}

		// Token: 0x0601FBF2 RID: 130034 RVA: 0x00AFF3C4 File Offset: 0x00AFD5C4
		private static string GetUrlValue(string url, ref int offset)
		{
			int num = url.IndexOf('&', offset);
			string text;
			if (num == -1)
			{
				text = url.Substring(offset);
				offset = url.Length;
			}
			else
			{
				text = url.Substring(offset, num - offset);
				offset = num + 1;
			}
			return HttpUtility.UrlDecode(text);
		}

		// Token: 0x0601FBF3 RID: 130035 RVA: 0x00AFF40C File Offset: 0x00AFD60C
		private static void GetUrlValueIndex(string url, ref int offset)
		{
			int num = url.IndexOf('&', offset);
			if (num == -1)
			{
				offset = url.Length;
				return;
			}
			offset = num;
		}

		// Token: 0x0601FBF4 RID: 130036 RVA: 0x00AFF434 File Offset: 0x00AFD634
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
			int num2 = num + length2 + 1;
			PageUrlNormalization.GetUrlValueIndex(url, ref num2);
			return url.Substring(num, num2 - num);
		}

		// Token: 0x04019F13 RID: 106259
		private const string s_UrlKey = "PageNormalizedUrlCalculated";

		// Token: 0x04019F14 RID: 106260
		private static string[] m_ViewParamsBlackList = new string[]
		{
			"FolderCTID", "PageFirstRow", "PagedPrev", "Paged", "p_FSObjType", "p_FileLeafRef", "Source", "SortField", "SortDir", "p_ID",
			"View"
		};

		// Token: 0x04019F15 RID: 106261
		private static string[] m_SPPageBlackList = new string[] { "Mode", "Source", "ControlMode", "DisplayMode" };
	}
}
