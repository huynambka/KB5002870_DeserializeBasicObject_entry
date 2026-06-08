using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class DesignDataDownloadHandler : IHttpHandler
{
	private class SPFontComparer : EqualityComparer<SPFont>
	{
		public override bool Equals(SPFont x, SPFont y)
		{
			foreach (KeyValuePair<string, ThemeFont> fontSlot in x.FontSlots)
			{
				if (!y.FontSlots.TryGetValue(fontSlot.Key, out var value))
				{
					return false;
				}
				ThemeFontFace currentLanguageFont = fontSlot.Value.CurrentLanguageFont;
				ThemeFontFace currentLanguageFont2 = value.CurrentLanguageFont;
				if ((currentLanguageFont == null && currentLanguageFont2 != null) || (currentLanguageFont2 == null && currentLanguageFont != null))
				{
					return false;
				}
				if (currentLanguageFont != null && !currentLanguageFont.Name.Equals(currentLanguageFont2.Name, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			foreach (string key in y.FontSlots.Keys)
			{
				if (!x.FontSlots.ContainsKey(key))
				{
					return false;
				}
			}
			return true;
		}

		public override int GetHashCode(SPFont obj)
		{
			int num = 0;
			foreach (KeyValuePair<string, ThemeFont> fontSlot in obj.FontSlots)
			{
				ThemeFontFace currentLanguageFont = fontSlot.Value.CurrentLanguageFont;
				string text = ((currentLanguageFont == null) ? "NULL" : currentLanguageFont.Name.ToUpperInvariant());
				num ^= (fontSlot.Key.ToUpperInvariant() + ":" + text).GetHashCode();
			}
			return num;
		}
	}

	private SPWeb m_web;

	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		m_web = SPContext.Current.Web;
		bool flag = false;
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		try
		{
			if (int.TryParse(SPRequestParameterUtility.GetValue<string>(context.Request, "lcid"), NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out var result))
			{
				flag = true;
				try
				{
					Thread.CurrentThread.CurrentUICulture = new CultureInfo(result);
				}
				catch (CultureNotFoundException)
				{
					flag = false;
					Thread.CurrentThread.CurrentUICulture = currentUICulture;
					ULS.SendTraceTag(2105409u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "designdata called with invalid LCID parameter: {0}", new object[1] { result.ToString(CultureInfo.InvariantCulture) });
				}
			}
			context.Response.ContentType = "application/json";
			string value = SPRequestParameterUtility.GetValue<string>(context.Request, "__NewThemesLocation");
			bool flag2 = false;
			if (!string.IsNullOrEmpty(value) && SPRequestParameterUtility.GetValue<bool?>(context.Request, "__OverrideThemesLocation").HasValue)
			{
				flag2 = true;
			}
			string value2 = "\"" + SPRequestParameterUtility.GetValue<string>(context.Request, "__OverrideThemesLocation") + "\"";
			string value3 = "\"" + value + "\"";
			string value4 = "\"" + (flag2 ? SPEncode.UrlEncodeAsUrl(m_web.CustomMasterUrl) : SPEncode.UrlEncodeAsUrl(m_web.MasterUrl)) + "\"";
			string value5 = GenerateMasterPagePreviewData();
			string value6 = GenerateThemeData(flag2, value);
			string value7 = GenerateFontSchemeData();
			StringBuilder stringBuilder = new StringBuilder("{");
			stringBuilder.Append("\"overrideThemesLocation\" : ");
			stringBuilder.Append(value2);
			stringBuilder.Append(",");
			stringBuilder.Append("\"newThemesLocation\" : ");
			stringBuilder.Append(value3);
			stringBuilder.Append(",");
			stringBuilder.Append("\"current\" : ");
			stringBuilder.Append(value4);
			stringBuilder.Append(",");
			stringBuilder.Append("\"preview\" : {");
			stringBuilder.Append(value5);
			stringBuilder.Append("},");
			stringBuilder.Append("\"themes\" : {");
			stringBuilder.Append(value6);
			stringBuilder.Append("},");
			stringBuilder.Append("\"fontSchemes\" : {");
			stringBuilder.Append(value7);
			stringBuilder.Append("}");
			context.Response.Output.Write(stringBuilder.ToString());
			context.Response.Cache.SetExpires(DateTime.Now.AddYears(1));
			context.Response.Cache.SetCacheability(HttpCacheability.Public);
			context.Response.Cache.SetValidUntilExpires(validUntilExpires: false);
			context.Response.Flush();
		}
		finally
		{
			if (flag)
			{
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
			}
		}
	}

	private string GenerateMasterPagePreviewData()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		SPMonitoredScope val = new SPMonitoredScope("SPPreviewDataLoad");
		try
		{
			SPList catalog = m_web.GetCatalog((SPListTemplateType)116);
			if (catalog != null)
			{
				SPFolder rootFolder = catalog.RootFolder;
				if (rootFolder != null && rootFolder.Exists)
				{
					CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
					SPListItemCollection masterFiles = GetMasterFiles(catalog, rootFolder, ".master");
					SPListItemCollection masterFiles2 = GetMasterFiles(catalog, rootFolder, ".preview");
					Dictionary<string, SPFile> dictionary = (from masterPreview in ((IEnumerable)masterFiles2).OfType<SPListItem>()
						where masterPreview.File != null
						select masterPreview).ToDictionary((SPListItem masterPreview) => masterPreview.File.ServerRelativeUrl ?? string.Empty, (SPListItem masterPreview) => masterPreview.File);
					string themeGalleryUrl = ThmxTheme.GetThemeGalleryUrl(m_web.Site);
					bool flag = true;
					foreach (SPListItem item in (SPBaseCollection)masterFiles)
					{
						SPListItem val2 = item;
						if ((int)val2.FileSystemObjectType != 0)
						{
							continue;
						}
						SPFile file = val2.File;
						string serverRelativeUrl = file.ServerRelativeUrl;
						int length = file.Name.LastIndexOf(".MASTER", StringComparison.OrdinalIgnoreCase);
						string str = file.Name.Substring(0, length);
						string text = currentUICulture.TextInfo.ToTitleCase(str);
						int length2 = serverRelativeUrl.LastIndexOf(".MASTER", StringComparison.OrdinalIgnoreCase);
						string key = serverRelativeUrl.Substring(0, length2) + ".preview";
						try
						{
							if (dictionary.TryGetValue(key, out var value))
							{
								string text2 = Encoding.UTF8.GetString(value.OpenBinary());
								string[] array = text2.Split(new string[1] { "[SECTION]" }, StringSplitOptions.None);
								string text3 = Regex.Replace(array[0], "\\r\\n", string.Empty);
								text3 = SPUrlUtility.CombineUrl(themeGalleryUrl + "/" + SPUtility.CurrentThemeFolderName, text3);
								string text4 = Regex.Replace(array[1], "\\r\\n", string.Empty);
								text4 = SPUrlUtility.CombineUrl(themeGalleryUrl + "/" + SPUtility.CurrentThemeFolderName, text4);
								string text5 = Regex.Replace(array[2], "\\s+", " ");
								string text6 = Regex.Replace(array[3], "\\s+", " ");
								StringBuilder stringBuilder2 = new StringBuilder();
								if (flag)
								{
									flag = false;
								}
								else
								{
									stringBuilder2.Append(",");
								}
								stringBuilder2.AppendLine("\"" + SPEncode.UrlEncodeAsUrl(serverRelativeUrl) + "\" : {");
								stringBuilder2.AppendLine("\"defaultColorPalette\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPEncode.UrlEncodeAsUrl(text3)) + "\",");
								stringBuilder2.AppendLine("\"defaultFontScheme\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPEncode.UrlEncodeAsUrl(text4)) + "\",");
								stringBuilder2.AppendLine("\"html\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text6) + "\",");
								stringBuilder2.AppendLine("\"css\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "\",");
								stringBuilder2.AppendLine("\"title\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "\"}");
								stringBuilder.AppendLine(stringBuilder2.ToString());
							}
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(798982u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Design Data: Exception processing preview file for masterpage '{0}'", new object[1] { file.ServerRelativeUrl });
						}
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return stringBuilder.ToString();
	}

	private static SPListItemCollection GetMasterFiles(SPList masterPageGallery, SPFolder folder, string fullExtension)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Folder = folder;
		val.ViewAttributes = "Scope=\"Recursive\"";
		val.RowLimit = 0u;
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>\r\n                    <Contains>\r\n                        <FieldRef Name='FileLeafRef'/><Value Type='File'>{0}</Value>\r\n                    </Contains>\r\n                </Where>", new object[1] { fullExtension });
		return masterPageGallery.GetItems(val);
	}

	private string GenerateThemeData(bool overrideThemesLocation, string newThemesLocation)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SPThemeDataLoad");
		try
		{
			ReadOnlyCollection<SPColor> readOnlyCollection = null;
			readOnlyCollection = SPColor.GetColorPalettesFromFolder(m_web.Site, SPUtility.CurrentThemeFolderName, false);
			List<SPColor> list = new List<SPColor>(readOnlyCollection);
			list.Sort((SPColor x, SPColor y) => string.Compare(x.ServerRelativeUrl, y.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase));
			if (overrideThemesLocation && !string.IsNullOrEmpty(newThemesLocation))
			{
				ReadOnlyCollection<SPColor> colorPalettesFromFolder = SPColor.GetColorPalettesFromFolder(m_web.Site, newThemesLocation, true);
				list.AddRange(colorPalettesFromFolder.Where((SPColor x) => x.ServerRelativeUrl.IndexOf(Guid.Empty.ToString("D"), StringComparison.OrdinalIgnoreCase) != -1));
			}
			StringBuilder stringBuilder = new StringBuilder(list.Count);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(new JavaScriptConverter[1] { (JavaScriptConverter)new JavaScriptColorConverter(false) });
			bool flag = true;
			foreach (SPColor item in list)
			{
				try
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.AppendLine(",");
					}
					stringBuilder.Append("\"");
					stringBuilder.Append(SPEncode.UrlEncodeAsUrl(item.ServerRelativeUrl));
					stringBuilder.Append("\" : ");
					javaScriptSerializer.Serialize(item, stringBuilder);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(798983u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Design Data: Exception processing color palette file '{0}'", new object[1] { item.ServerRelativeUrl });
				}
			}
			return stringBuilder.ToString();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GenerateFontSchemeData()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SPFontDataLoad");
		try
		{
			ReadOnlyCollection<SPFont> readOnlyCollection = null;
			readOnlyCollection = SPFont.GetFontSchemesFromFolder(m_web.Site, SPUtility.CurrentThemeFolderName);
			StringBuilder stringBuilder = new StringBuilder();
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			int num = 0;
			Dictionary<SPFont, string> dictionary = new Dictionary<SPFont, string>(new SPFontComparer());
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>(readOnlyCollection.Count);
			bool flag = true;
			foreach (SPFont item in readOnlyCollection.OrderBy((SPFont fs) => fs.ServerRelativeUrl, StringComparer.OrdinalIgnoreCase))
			{
				try
				{
					if (!dictionary.ContainsKey(item))
					{
						dictionary.Add(item, SPEncode.UrlEncodeAsUrl(item.ServerRelativeUrl));
						dictionary2.Add(SPEncode.UrlEncodeAsUrl(item.ServerRelativeUrl), num++);
					}
					else
					{
						int value = dictionary2[dictionary[item]];
						dictionary2.Add(SPEncode.UrlEncodeAsUrl(item.ServerRelativeUrl), value);
					}
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.AppendLine(",");
					}
					stringBuilder.Append("\"");
					stringBuilder.Append(SPEncode.UrlEncodeAsUrl(item.ServerRelativeUrl));
					stringBuilder.Append("\" : ");
					javaScriptSerializer.Serialize(item, stringBuilder);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1407045u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Design Data: Exception processing font scheme file '{0}'", new object[1] { item.ServerRelativeUrl });
				}
			}
			stringBuilder.Append("},");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"fontSchemeDuplicateKeyCount\" : {0},", new object[1] { num });
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("\"fontSchemeDuplicateKeys\" : ");
			javaScriptSerializer.Serialize(dictionary2, stringBuilder);
			return stringBuilder.ToString();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
