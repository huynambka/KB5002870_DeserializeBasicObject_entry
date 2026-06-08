using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public sealed class SiteIO
{
	private SiteIO()
	{
	}

	public static string ReadInitialSiteData()
	{
		HttpContext current = HttpContext.Current;
		HttpRequest request = current.Request;
		string text = ReadSiteData(request["fileUrl"], request["editMode"]);
		return AntiXss.JavaScriptEncode(text, false);
	}

	public static string ReadSiteData(string pageUrl, string editMode)
	{
		SPUserEngagement.WriteLog("SiteDesigner_SiteIOReadSiteData", (Dictionary<string, object>)null);
		SPSite site = SPContext.Current.Site;
		SPWeb rootWeb = site.RootWeb;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<SiteData><RootMaster></RootMaster><PageList></PageList></SiteData>");
		XmlElement elemRootMaster = xmlDocument.SelectSingleNode("/SiteData/RootMaster") as XmlElement;
		XmlElement elemPageList = xmlDocument.SelectSingleNode("/SiteData/PageList") as XmlElement;
		bool isOwner = true;
		GetRootMasterSettings(rootWeb, isOwner, ref elemRootMaster);
		GetPageList(rootWeb, xmlDocument, pageUrl, editMode, ref elemPageList);
		return xmlDocument.DocumentElement.OuterXml;
	}

	public static string WriteSiteData(Stream dataStream)
	{
		SPUserEngagement.WriteLog("SiteDesigner_SiteIOWriteSiteData", (Dictionary<string, object>)null);
		string result = "Success";
		try
		{
			SPSite site = SPContext.Current.Site;
			SPWeb rootWeb = site.RootWeb;
			using XmlTextReader xmlTextReader = new XmlTextReader(dataStream);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.XmlResolver = null;
			XmlReader reader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(reader);
			XmlElement xmlElement = xmlDocument.SelectSingleNode("/SiteData/RootMaster") as XmlElement;
			bool flag = xmlElement.GetAttribute("PagePropsDirty") == "1";
			bool flag2 = xmlElement.GetAttribute("PageContentDirty") == "1";
			if (flag)
			{
				SetRootMasterSettings(rootWeb, xmlElement);
			}
			if (flag2)
			{
				XmlElement xmlElement2 = xmlDocument.SelectSingleNode("/SiteData/Page") as XmlElement;
				string attribute = xmlElement2.GetAttribute("url");
				XmlCDataSection xmlCDataSection = xmlElement2.FirstChild as XmlCDataSection;
				SPFile file = rootWeb.GetFile(attribute);
				if (file.Exists)
				{
					file.Properties["mswh_BkImageEnabled"] = xmlElement2.GetAttribute("BkImageEnabled");
					file.Properties["mswh_BkImageURL"] = xmlElement2.GetAttribute("BkImageURL");
					file.Properties["mswh_BkImagePosition"] = xmlElement2.GetAttribute("BkImagePosition");
					file.Properties["mswh_BkImageRepeat"] = xmlElement2.GetAttribute("BkImageRepeat");
					file.Update();
					SetPageContent(file, xmlCDataSection.Data);
				}
				else
				{
					result = "DeletedFile";
				}
			}
			rootWeb.Update();
		}
		catch
		{
			result = "Failure";
		}
		return result;
	}

	public static string DeletePage(Stream dataStream)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		SPUserEngagement.WriteLog("SiteDesigner_SiteIODeletePage", (Dictionary<string, object>)null);
		int num = -1;
		if (dataStream == null)
		{
			return string.Empty;
		}
		if (dataStream.Length > int.MaxValue)
		{
			return string.Empty;
		}
		int num2 = (int)dataStream.Length;
		byte[] array = new byte[num2];
		dataStream.Read(array, 0, num2);
		string s = Encoding.UTF8.GetString(array);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
		bool valueAsBoolean = xPathNavigator.SelectSingleNode("/DeletePageRequest/@shouldDeleteLastPage").ValueAsBoolean;
		string value = xPathNavigator.SelectSingleNode("/DeletePageRequest/Page/@url").Value;
		string value2 = string.Empty;
		if (string.Compare(FileManager.PublicSitePathValue + "/default.aspx", value.TrimStart('/'), StringComparison.OrdinalIgnoreCase) != 0)
		{
			try
			{
				SPSite site = SPContext.Current.Site;
				SPWeb rootWeb = site.RootWeb;
				FileManager val = new FileManager(rootWeb);
				SPFile file = rootWeb.GetFile(value);
				if (file.Exists)
				{
					if (Array.IndexOf(Common.SystemFilesList, file.Url) >= 0)
					{
						num = 2;
					}
					else
					{
						SPFolder parentFolder = file.ParentFolder;
						if (!parentFolder.ServerRelativeUrl.Equals(PublicSite.GetServerRelativePath(rootWeb) + FileManager.PublicSitePathValue, StringComparison.InvariantCultureIgnoreCase))
						{
							num = -1;
						}
						else
						{
							SPFile[] array2 = default(SPFile[]);
							val.GetOrderedArray((FileOrderBy)0, (SortOrder)0, ref array2);
							int num3 = 0;
							string text = string.Empty;
							string text2 = string.Empty;
							bool flag = false;
							foreach (SPFile val2 in array2)
							{
								if (val2.Name.EndsWith(".aspx", StringComparison.InvariantCultureIgnoreCase))
								{
									num3++;
									if (flag && string.IsNullOrEmpty(text2))
									{
										text2 = val2.Url;
										break;
									}
									if (val2.Name.Equals(file.Name, StringComparison.InvariantCultureIgnoreCase))
									{
										flag = true;
									}
									if (!flag)
									{
										text = val2.Url;
									}
								}
							}
							if (!valueAsBoolean && num3 <= 1)
							{
								num = 1;
							}
							else
							{
								value2 = (string.IsNullOrEmpty(text2) ? text : text2);
								val.DeleteFile(file.Name);
								num = 0;
							}
						}
					}
				}
			}
			catch
			{
				num = -1;
			}
		}
		else
		{
			num = 2;
		}
		bool flag2 = num == 0;
		XmlDocument xmlDocument2 = new XmlDocument();
		XmlElement xmlElement = xmlDocument2.CreateElement("DeletePageResponse");
		xmlElement.SetAttribute("success", flag2.ToString());
		if (!string.IsNullOrEmpty(value2))
		{
			xmlElement.SetAttribute("displayNext", value2);
		}
		xmlDocument2.AppendChild(xmlElement);
		XmlElement xmlElement2 = xmlDocument2.CreateElement("Page");
		xmlElement2.SetAttribute("url", value);
		xmlElement2.SetAttribute("result", num.ToString(CultureInfo.InvariantCulture));
		xmlElement.AppendChild(xmlElement2);
		return xmlDocument2.OuterXml;
	}

	public static string GetPageContent(string pageUrl)
	{
		SPUserEngagement.WriteLog("SiteDesigner_SiteIOGetPageContent", (Dictionary<string, object>)null);
		SPSite site = SPContext.Current.Site;
		SPWeb rootWeb = site.RootWeb;
		SPFile file = rootWeb.GetFile(pageUrl);
		if (file.Exists)
		{
			return GetPageContent(file);
		}
		return "DeletedFile";
	}

	private static void GetRootMasterSettings(SPWeb web, bool isOwner, ref XmlElement elemRootMaster)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		string value = HeaderImageIO.InitialLoad(web);
		FileManager val = new FileManager(web);
		string configData = WebConfigManager.GetConfigData("EnableDynamicHeaderImage", "true");
		elemRootMaster.SetAttribute("NavNodes", PublicSite.GetNavigationNodesXml(web));
		elemRootMaster.SetAttribute("UserIsOwner", isOwner ? "1" : "0");
		elemRootMaster.SetAttribute("DomainName", PublicSite.GetDomainName(web));
		elemRootMaster.SetAttribute("GlobalSearchSwitch", PublicSite.GetGlobalSearchSwitch);
		elemRootMaster.SetAttribute("LogoImage", string.Empty);
		string[] array = PublicSite.GeneralProperties();
		foreach (string text in array)
		{
			elemRootMaster.SetAttribute(text, PublicSite.GetProperty(web, text));
		}
		string property = PublicSite.GetProperty(web, "LayoutID");
		if (string.IsNullOrEmpty(property))
		{
			elemRootMaster.SetAttribute("LayoutID", "11");
		}
		elemRootMaster.SetAttribute("CommerceEnabled", "0");
		elemRootMaster.SetAttribute("CommerceActive", "0");
		elemRootMaster.SetAttribute("CartUrl", string.Empty);
		if (!string.IsNullOrEmpty(value))
		{
			elemRootMaster.SetAttribute("CustomImageID", PublicSite.GetProperty(web, "CustomImageID"));
		}
		else
		{
			if (PublicSite.GetProperty(web, "Category") == "CustomImage")
			{
				PublicSite.SetProperty(web, "Category", "Accounting");
			}
			elemRootMaster.SetAttribute("Category", PublicSite.GetProperty(web, "Category"));
			elemRootMaster.SetAttribute("CustomImageID", string.Empty);
		}
		if (!configData.Equals("false", StringComparison.OrdinalIgnoreCase) && PublicSite.GetProperty(web, "Category") != "CustomImage" && string.IsNullOrEmpty(HeaderImageIO.GetFileName(web, val.DefaultDynamicImagePath + PublicSite.GetProperty(web, "Category"))))
		{
			PublicSite.ResetThemeCategoryPath(web);
		}
		elemRootMaster.SetAttribute("EnableDynamicHeader", configData);
		SPNavigationNode membersLinkNode = Navigation.GetMembersLinkNode(web);
		elemRootMaster.SetAttribute("MemberLoginUrl", (membersLinkNode != null) ? membersLinkNode.Url : "");
	}

	private static void SetRootMasterSettings(SPWeb web, XmlElement elemRootMaster)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		lock (((StringDictionary)(object)web.Properties).SyncRoot)
		{
			string property = PublicSite.GetProperty(web, "DisplayMemberLogin");
			string attribute = elemRootMaster.GetAttribute("DisplayMemberLogin");
			FileManager val = new FileManager(web);
			Navigation val2 = new Navigation(web);
			if (!string.IsNullOrEmpty(attribute) && !attribute.Equals(property, StringComparison.OrdinalIgnoreCase))
			{
				val2.SetMembersLinkVisibility(attribute.Equals("1", StringComparison.OrdinalIgnoreCase));
			}
			string text = CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
			string[] array = PublicSite.GeneralProperties();
			foreach (string text2 in array)
			{
				if ((string.Compare(text2, "ColorTheme", StringComparison.OrdinalIgnoreCase) != 0 || PublicSite.ValidateColorTheme(text, elemRootMaster.GetAttribute(text2))) && (string.Compare(text2, "LayoutID", StringComparison.OrdinalIgnoreCase) != 0 || PublicSite.ValidateThemeLayout(elemRootMaster.GetAttribute(text2))))
				{
					PublicSite.SetProperty(web, text2, TrimPropertiesToSize(text2, elemRootMaster.GetAttribute(text2)));
				}
			}
			PublicSite.SetProperty(web, "CustomImageID", TrimPropertiesToSize("CustomImageID", elemRootMaster.GetAttribute("CustomImageID")));
			PublicSite.SetProperty(web, "SiteBackgroundFileName", PublicSite.GenerateSiteBackground(web, PublicSite.GetProperty(web, "SiteBackground"), val.SiteBackgroundFilePath, PublicSite.GetProperty(web, "ColorTheme"), PublicSite.GetProperty(web, "CustomColors")));
			HeaderImageIO.SaveChanges(web);
			web.Properties.Update();
			val2.Update();
		}
		PublicSite.UpdateCssFile(web, true);
	}

	private static string TrimPropertiesToSize(string propertyName, string valueToTrim)
	{
		bool flag = true;
		int num = 0;
		if (!propertyName.Equals("footerlinks", StringComparison.OrdinalIgnoreCase))
		{
			num = PropertyConfig.Instance.GetPropertyLimit(propertyName);
			if (num == 0)
			{
				return valueToTrim;
			}
			flag = false;
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.XmlResolver = null;
			xmlDocument.LoadXml("<Property></Property>");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/Property");
			XmlNode xmlNode2 = null;
			xmlNode.InnerXml = (flag ? SPEncode.HtmlDecode(valueToTrim) : valueToTrim);
			xmlNode2 = ((!xmlNode.HasChildNodes || xmlNode.FirstChild.NodeType == XmlNodeType.Text) ? xmlNode : xmlNode.FirstChild);
			if (flag)
			{
				int propertyLimit = PropertyConfig.Instance.GetPropertyLimit("footerlink-name");
				int propertyLimit2 = PropertyConfig.Instance.GetPropertyLimit("footerlink-link");
				XmlNodeList xmlNodeList = xmlNode2.SelectNodes("//Link");
				foreach (XmlNode item in xmlNodeList)
				{
					if (propertyLimit > 0 && item.FirstChild.InnerText.Length > propertyLimit)
					{
						item.FirstChild.InnerText = item.FirstChild.InnerText.Substring(0, propertyLimit);
					}
					if (propertyLimit2 > 0 && item.LastChild.InnerText.Length > propertyLimit2)
					{
						item.LastChild.InnerText = item.LastChild.InnerText.Substring(0, propertyLimit2);
					}
				}
			}
			else
			{
				string text = SPEncode.HtmlDecode(xmlNode2.InnerText);
				if (text.Length > num)
				{
					xmlNode2.InnerText = SPEncode.HtmlEncode(text.Substring(0, num));
				}
			}
			return xmlNode.InnerXml;
		}
		catch
		{
			return valueToTrim;
		}
	}

	private static void GetPageList(SPWeb web, XmlDocument doc, string pageUrl, string editMode, ref XmlElement elemPageList)
	{
		bool foundDefault = false;
		if (string.IsNullOrEmpty(pageUrl))
		{
			pageUrl = FileManager.PublicSitePathValue + "/default.aspx";
		}
		SPFolder folder = web.GetFolder(FileManager.PublicSitePathValue);
		SPFile[] array = default(SPFile[]);
		FileManager.GetOrderedArray(folder, (FileOrderBy)6, (SortOrder)0, ref array);
		SPFile[] array2 = array;
		foreach (SPFile file in array2)
		{
			GetPage(web, doc, pageUrl, file, ref elemPageList, ref foundDefault);
		}
		if (!foundDefault && editMode == "email")
		{
			SPFile file2 = web.GetFile(pageUrl);
			GetPage(web, doc, pageUrl, file2, ref elemPageList, ref foundDefault);
		}
	}

	private static void GetPage(SPWeb web, XmlDocument doc, string pageUrl, SPFile file, ref XmlElement elemPageList, ref bool foundDefault)
	{
		string url = file.Url;
		string extension = Path.GetExtension(url);
		if (extension != ".aspx")
		{
			return;
		}
		XmlElement xmlElement = doc.CreateElement("Page");
		string value = HttpUtility.HtmlDecode(PageManager.GetPagePropertyValue(file, "vti_title"));
		string value2 = ((file.Properties["mswh_HeaderEnabled"] != null) ? (file.Properties["mswh_HeaderEnabled"] as string) : "true");
		string value3 = ((file.Properties["mswh_FooterEnabled"] != null) ? (file.Properties["mswh_FooterEnabled"] as string) : "true");
		string value4 = ((file.Properties["mswh_NavEnabled"] != null) ? (file.Properties["mswh_NavEnabled"] as string) : "true");
		string value5 = ((file.Properties["mswh_BkImageEnabled"] != null) ? (file.Properties["mswh_BkImageEnabled"] as string) : "0");
		string value6 = ((file.Properties["mswh_BkImageURL"] != null) ? (file.Properties["mswh_BkImageURL"] as string) : "");
		string value7 = ((file.Properties["mswh_BkImagePosition"] != null) ? (file.Properties["mswh_BkImagePosition"] as string) : "");
		string value8 = ((file.Properties["mswh_BkImageRepeat"] != null) ? (file.Properties["mswh_BkImageRepeat"] as string) : "");
		xmlElement.SetAttribute("name", value);
		xmlElement.SetAttribute("url", url);
		xmlElement.SetAttribute("ShowHeader", value2);
		xmlElement.SetAttribute("ShowFooter", value3);
		xmlElement.SetAttribute("ShowNav", value4);
		xmlElement.SetAttribute("BkImageEnabled", value5);
		xmlElement.SetAttribute("BkImageURL", value6);
		xmlElement.SetAttribute("BkImagePosition", value7);
		xmlElement.SetAttribute("BkImageRepeat", value8);
		if (file.Properties["mswh_PageWidth"] != null)
		{
			string value9 = file.Properties["mswh_PageWidth"] as string;
			if (!string.IsNullOrEmpty(value9))
			{
				xmlElement.SetAttribute("PageWidth", value9);
			}
		}
		if (!foundDefault)
		{
			pageUrl = pageUrl.TrimStart('/');
			string strA = file.ServerRelativeUrl.TrimStart('/');
			if (string.Compare(url, pageUrl, ignoreCase: true) == 0 || string.Compare(strA, pageUrl, ignoreCase: true) == 0)
			{
				foundDefault = true;
				xmlElement.SetAttribute("isDefault", "true");
				XmlCDataSection newChild = doc.CreateCDataSection(GetPageContent(web, url));
				xmlElement.AppendChild(newChild);
			}
		}
		elemPageList.AppendChild(xmlElement);
	}

	private static string GetPageContent(SPWeb web, string pageUrl)
	{
		SPFile file = web.GetFile(pageUrl);
		return GetPageContent(file);
	}

	private static string GetPageContent(SPFile file)
	{
		byte[] buffer = file.OpenBinary();
		using StreamReader streamReader = new StreamReader(new MemoryStream(buffer), Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	private static void SetPageContent(SPFile file, string content)
	{
		FileManager.SaveFileWithProperties(file.ParentFolder, file.Name, content, file.Properties);
	}
}
