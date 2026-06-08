using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "31738358-BAAD-400C-9678-B5528C432AB5", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public static class SiteServicesAddins
{
	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static AddinSettings GetSettings(Guid addinId)
	{
		CheckRights();
		return GetSettings(SPContext.Current.Site, addinId);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void SetSettings(AddinSettings addin)
	{
		CheckRights();
		SetSettings(SPContext.Current.Site, addin);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void DeleteSettings(Guid addinId)
	{
		CheckRights();
		DeleteSettings(SPContext.Current.Site, addinId);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static AddinPlugin GetPlugin(string pluginName)
	{
		CheckRights();
		return GetPlugin(SPContext.Current.Site, pluginName);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void SetPlugin(AddinPlugin plugin)
	{
		CheckRights();
		SetPlugin(SPContext.Current.Site, plugin);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void DeletePlugin(string pluginName)
	{
		CheckRights();
		DeletePlugin(SPContext.Current.Site, pluginName);
	}

	internal static AddinSettings GetSettings(SPSite site, Guid addinId)
	{
		List<AddinSettings> allSettings = GetAllSettings(site);
		return allSettings.FirstOrDefault((AddinSettings info) => info.Id == addinId);
	}

	internal static void SetSettings(SPSite site, AddinSettings addin)
	{
		List<AddinSettings> allSettings = GetAllSettings(site);
		AddinSettings addinSettings = allSettings.FirstOrDefault((AddinSettings info) => info.Id == addin.Id);
		if (addinSettings != null)
		{
			if (!addinSettings.IsSettingsChanged(addin))
			{
				return;
			}
			allSettings.RemoveAll((AddinSettings info) => info.Id == addin.Id);
		}
		allSettings.Add(addin);
		WriteToPropertyBag(site, allSettings);
		ULS.SendTraceTag(1960066u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "SiteServicesAddins.SetSettings: Site service addin {0} is added or updated", addin.Id);
	}

	internal static void DeleteSettings(SPSite site, Guid addinId)
	{
		List<AddinSettings> allSettings = GetAllSettings(site);
		allSettings.RemoveAll((AddinSettings addin) => addin.Id == addinId);
		WriteToPropertyBag(site, allSettings);
		ULS.SendTraceTag(1960067u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "SiteServicesAddins.DeleteSettings: Site service addin {0} is deleted", addinId);
	}

	internal static List<AddinSettings> GetAllSettings(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		CommonUtilities.ConfirmNotNull(site.RootWeb, "site.RootWeb");
		CommonUtilities.ConfirmNotNull(site.RootWeb.AllProperties, "site.RootWeb.AllProperties");
		IEnumerable<AddinSettings> enumerable = ReadFromPropertyBag(site.RootWeb.AllProperties, site.Url);
		if (enumerable == null)
		{
			return new List<AddinSettings>();
		}
		ULS.SendTraceTag(2213699u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteServicesAddins.GetAllSettings: {0} addins are successfully returned", enumerable.Count());
		return enumerable.ToList();
	}

	internal static List<AddinSettings> GetAllCachedSettings(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		try
		{
			ICacheManager manager = CacheManagerFactory.GetManager(site);
			if (manager == null)
			{
				ULS.SendTraceTag(2213700u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SiteServicesAddins.GetAllCachedSettings: Site {0} was not cached", site.Url);
				return null;
			}
			ICachedObjectFactory objectFactory = manager.ObjectFactory;
			ICachedArea rootArea = objectFactory.RootArea;
			return (rootArea.SiteServicesAddinsSettingsCache != null) ? rootArea.SiteServicesAddinsSettingsCache.Values.ToList() : null;
		}
		catch (Exception)
		{
			string text = ((site == null || site.RootWeb == null) ? "NULL" : site.ServerRelativeUrl);
			ULS.SendTraceTag(1960068u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SiteServicesAddins.GetAllCachedSettings: Failed loading site services addins from CachedAreaUtils. Root web URL : {0}", text);
			throw;
		}
	}

	internal static AddinSettings GetCachedSettings(SPSite site, Guid addinId)
	{
		return GetAllCachedSettings(site)?.FirstOrDefault((AddinSettings info) => info.Id == addinId);
	}

	internal static string GetMetaTags(SPContext context, AddinSettings addin)
	{
		StringBuilder stringBuilder = new StringBuilder();
		object tokenValue = default(object);
		foreach (KeyValuePair<string, string> metaTagPagePropertyMapping in addin.MetaTagPagePropertyMappings)
		{
			if (metaTagPagePropertyMapping.Value != null)
			{
				if (metaTagPagePropertyMapping.Value.StartsWith("{", StringComparison.OrdinalIgnoreCase) && metaTagPagePropertyMapping.Value.EndsWith("}", StringComparison.OrdinalIgnoreCase))
				{
					string token = metaTagPagePropertyMapping.Value.Substring(1, checked(metaTagPagePropertyMapping.Value.Length - 2)).Trim();
					tokenValue = SearchTokenExpansion.GetTokenValue(token, SearchTokenExpansionContext.Current);
				}
				else
				{
					context.GetValueFromPageData(metaTagPagePropertyMapping.Value, ref tokenValue);
				}
				if (tokenValue != null)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<meta property=\"{0}\" content=\"{1}\"/>", new object[2] { metaTagPagePropertyMapping.Key, tokenValue }));
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal static IEnumerable<AddinSettings> ReadFromPropertyBag(Hashtable siteProperties, string siteUrl)
	{
		CommonUtilities.ConfirmNotNull(siteProperties, "siteProperties");
		if (!siteProperties.ContainsKey("_SiteServicesAddinsPropertyBag"))
		{
			ULS.SendTraceTag(2213701u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SiteServicesAddins.ReadFromPropertyBag: Site services addins don't exist for site collection {0}.", siteUrl);
			return null;
		}
		string text = siteProperties["_SiteServicesAddinsPropertyBag"] as string;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2213702u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SiteServicesAddins.ReadFromPropertyBag: Site services addins settings of site collection {0} is currently null or empty.", siteUrl);
			return null;
		}
		List<AddinSettings> list = Deserialize(text);
		if (list == null)
		{
			ULS.SendTraceTag(2213703u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SiteServicesAddins.ReadFromPropertyBag: Deserialize site services addins settings of site collection {0} failed.", siteUrl);
			return null;
		}
		list.RemoveAll((AddinSettings addin) => addin.Id == Guid.Empty);
		ULS.SendTraceTag(2213704u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteServicesAddins.ReadFromPropertyBag: Read site services addins settings of site collection {0}.", siteUrl);
		return list;
	}

	internal static AddinPlugin GetPlugin(SPSite site, string pluginName)
	{
		SPFile pluginFile = GetPluginFile(site, pluginName);
		if (pluginFile == null)
		{
			return null;
		}
		AddinPlugin pluginContent = GetPluginContent(pluginFile, pluginName);
		if (pluginContent != null)
		{
			pluginContent.Title = SPHttpUtility.HtmlDecode(pluginContent.Title);
			pluginContent.Description = SPHttpUtility.HtmlDecode(pluginContent.Description);
			pluginContent.Markup = SPHttpUtility.HtmlDecode(pluginContent.Markup);
		}
		return pluginContent;
	}

	internal static void SetPlugin(SPSite site, AddinPlugin plugin)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		SPList catalog = site.RootWeb.GetCatalog((SPListTemplateType)113);
		if (catalog != null && catalog.RootFolder != null)
		{
			string fileContent = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n                <webParts>\r\n\t                <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n\t\t                <metaData>\r\n\t\t\t                <type name=\r\n                \"Microsoft.SharePoint.WebPartPages.ScriptEditorWebPart, Microsoft.SharePoint, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n\t\t\t                <importErrorMessage>$Resources:core,ImportErrorMessage;</importErrorMessage>\r\n\t\t                </metaData>\r\n\t\t                <data>\r\n\t\t\t                <properties>\r\n\t\t\t\t                <property name=\"Title\" type=\"string\">{0}</property>\r\n\t\t\t\t                <property name=\"Description\" type=\"string\">{1}</property>\r\n                                <property name=\"Content\" type=\"string\">{2}</property>\r\n\t\t\t\t                <property name=\"ChromeType\" type=\"chrometype\">None</property>\r\n\t\t\t                </properties>\r\n\t\t                </data>\r\n\t                </webPart>\r\n                </webParts>", new object[3]
			{
				SPHttpUtility.HtmlEncode(plugin.Title),
				SPHttpUtility.HtmlEncode(plugin.Description),
				SPHttpUtility.HtmlEncode(plugin.Markup)
			});
			ProvisioningHelper.AddOrReplaceFileInFolder(catalog.RootFolder, GetPluginFileName(plugin.Title), fileContent, allowReplace: true);
			SPFile pluginFile = GetPluginFile(site, plugin.Title);
			if (pluginFile == null)
			{
				throw new SPException(Resources.GetString("SiteServicesAddinsSocialPluginWebPartFailedToCreate"));
			}
			pluginFile.Item[new Guid("423da382-317c-4cac-bd14-9cd39192791c")] = SiteServicesAddinsDefines.SiteServicesAddinsSocialPluginWebPartsGroup;
			((SPItem)pluginFile.Item).Update();
		}
	}

	internal static void DeletePlugin(SPSite site, string pluginName)
	{
		SPFile pluginFile = GetPluginFile(site, pluginName);
		if (pluginFile != null)
		{
			pluginFile.Delete();
		}
	}

	private static void CheckRights()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		if (currentUser == null || !((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions(CommonUtilities.DesignerRequiredRightsMask))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	private static void WriteToPropertyBag(SPSite site, IEnumerable<AddinSettings> infosToSerialize)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		CommonUtilities.ConfirmNotNull(site.RootWeb, "site.RootWeb");
		CommonUtilities.ConfirmNotNull(site.RootWeb.AllProperties, "site.RootWeb.AllProperties");
		string newValue = Serialize(infosToSerialize.ToList());
		CommonUtilities.SetStringProperty(site.RootWeb.AllProperties, "_SiteServicesAddinsPropertyBag", newValue);
		site.RootWeb.Update();
		ULS.SendTraceTag(2213705u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteServicesAddins.WriteToPropertyBag: Write site services addins settings back to site collection {0}.", site.Url);
	}

	private static string Serialize(List<AddinSettings> addinsList)
	{
		List<AddinSettingsManifest> t = addinsList.Select((AddinSettings addin) => new AddinSettingsManifest(addin)).ToList();
		return CommonUtilities.SerializeObjectToXml(t);
	}

	private static List<AddinSettings> Deserialize(string providerString)
	{
		try
		{
			List<AddinSettingsManifest> source = CommonUtilities.DeserializeObjectFromXml<List<AddinSettingsManifest>>(providerString);
			return source.Select((AddinSettingsManifest addinManifest) => new AddinSettings(addinManifest)).ToList();
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(2213706u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SiteServicesAddinSettings.Deserialize: Error occurs during deserialization, exception message: {0}", ex.Message);
		}
		return null;
	}

	private static SPFolder GetPluginFolder(SPSite site)
	{
		SPList catalog = site.RootWeb.GetCatalog((SPListTemplateType)113);
		if (catalog == null)
		{
			return null;
		}
		return catalog.RootFolder;
	}

	private static SPFile GetPluginFile(SPSite site, string pluginName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPFolder pluginFolder = GetPluginFolder(site);
		if (pluginFolder == null)
		{
			return null;
		}
		foreach (SPFile item in (SPBaseCollection)pluginFolder.Files)
		{
			SPFile val = item;
			if (string.Equals(val.Name, GetPluginFileName(pluginName), StringComparison.OrdinalIgnoreCase))
			{
				return val;
			}
		}
		return null;
	}

	private static AddinPlugin GetPluginContent(SPFile pluginFile, string pluginName)
	{
		AddinPlugin addinPlugin = new AddinPlugin();
		addinPlugin.Title = pluginName;
		using (StreamReader streamReader = new StreamReader(pluginFile.OpenBinaryStream()))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(streamReader.ReadToEnd(), new XmlReaderSettings
			{
				XmlResolver = null
			}))
			{
				xmlDocument.Load(reader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("ab", "http://schemas.microsoft.com/WebPart/v3");
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//ab:property[@name='Description']", xmlNamespaceManager);
			if (xmlNodeList != null && xmlNodeList.Count != 0)
			{
				addinPlugin.Description = xmlNodeList[0].InnerText;
			}
			XmlNodeList xmlNodeList2 = xmlDocument.SelectNodes("//ab:property[@name='Content']", xmlNamespaceManager);
			if (xmlNodeList2 != null && xmlNodeList2.Count != 0)
			{
				addinPlugin.Markup = xmlNodeList2[0].InnerText;
			}
		}
		return addinPlugin;
	}

	private static string GetPluginFileName(string pluginName)
	{
		StringBuilder stringBuilder = new StringBuilder(pluginName);
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			stringBuilder = stringBuilder.Replace(oldChar, '_');
		}
		return string.Concat(stringBuilder, ".webpart");
	}
}
