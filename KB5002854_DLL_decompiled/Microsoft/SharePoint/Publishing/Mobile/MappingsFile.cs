using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Mobile;

internal abstract class MappingsFile<T> where T : MappingTargetBase, new()
{
	private SPFile baseFile;

	private string baseFileUrl;

	private SPWeb web;

	private bool isWebAlreadyElevated;

	protected Dictionary<string, T> mappings;

	private static object lockObject = new object();

	private SPWeb rootWebToBeUsedForSavingNoMobileMappingsProperty;

	public SPWeb Web => web;

	public abstract string VirtualPathPrefix { get; }

	public T this[string channelAlias]
	{
		get
		{
			if (!mappings.ContainsKey(channelAlias))
			{
				Add(channelAlias, new T());
			}
			return mappings[channelAlias];
		}
	}

	public Dictionary<string, T>.KeyCollection Keys => mappings.Keys;

	public bool Exists { get; private set; }

	internal SPWeb RootWebToBeUsedForSavingNoMobileMappingsProperty
	{
		get
		{
			return rootWebToBeUsedForSavingNoMobileMappingsProperty;
		}
		set
		{
			if (value != null && value.IsRootWeb)
			{
				rootWebToBeUsedForSavingNoMobileMappingsProperty = value;
			}
		}
	}

	internal DefaultChannelMappings DefaultChannelMappings { get; private set; }

	protected void Initialize(SPWeb sourceWeb, bool isElevatedWeb, string dirName, string fileName)
	{
		web = sourceWeb;
		isWebAlreadyElevated = isElevatedWeb;
		baseFileUrl = CommonUtilities.ConcatUrls(dirName, fileName);
		mappings = PopulateMappings();
	}

	private string GetMappingsFileContent(SPWeb sourceWeb)
	{
		SPFile file = sourceWeb.GetFile(baseFile.Url);
		return Utilities.Encoding.GetString(file.OpenBinary());
	}

	private string GetMappingsFileContentAsSuperUser()
	{
		SPWeb val = null;
		if (isWebAlreadyElevated)
		{
			return GetMappingsFileContent(web);
		}
		try
		{
			ICacheManager manager = CacheManagerFactory.GetManager(web.Site);
			val = manager.ObjectFactory.OpenWebFromSuperUserSite(web.ID);
			return GetMappingsFileContent(val);
		}
		finally
		{
			if (val != null)
			{
				CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val);
				CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val.Site);
			}
		}
	}

	private Dictionary<string, T> PopulateMappings()
	{
		Dictionary<string, T> result = new Dictionary<string, T>();
		string text = string.Empty;
		try
		{
			baseFile = Web.GetFile(baseFileUrl);
			text = Web.ServerRelativeUrl;
			string text2 = null;
			Exists = false;
			try
			{
				text2 = GetMappingsFileContentAsSuperUser();
				Exists = true;
			}
			catch (SPException)
			{
			}
			if (text2 == null)
			{
				mappings = new Dictionary<string, T>();
				Update(mappings, forceOverwrite: true);
			}
			else
			{
				EnsureFileContentSizeIsInLimits(text2, baseFile.ServerRelativeUrl);
				Match match = Utilities.MappingsExtractorRegex.Match(text2);
				if (match.Success)
				{
					XElement xElement = XElement.Parse(match.Groups[0].Value);
					IEnumerable<Tuple<string, T>> source = from xmlMapping in xElement.Elements("mapping")
						select CreateFromXElement(xmlMapping);
					PopulateDefaultChannelMappings(xElement);
					int num = source.ToArray().Length;
					if (num > Constants.MaximumNumberOfDeviceChannels)
					{
						ULS.SendTraceTag(104075u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Too many mappings defined in file '{0}' in web '{1}'. Number of mappings found: {2}. The first {3} mappings will be used.", baseFileUrl, text, num, Constants.MaximumNumberOfDeviceChannels);
					}
					result = source.Where((Tuple<string, T> mapping) => mapping != null).Take(checked((int)Constants.MaximumNumberOfDeviceChannels)).ToDictionary((Tuple<string, T> mapping) => mapping.Item1, (Tuple<string, T> mapping) => mapping.Item2);
				}
				else
				{
					ULS.SendTraceTag(104074u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Mappings file xml is broken: '{0}' in web '{1}'.", baseFileUrl, text);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(104076u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unexpected error when trying to populate mobile mappings file '{0}' in web '{1}': {2} at {3}", baseFileUrl, text, ex2.Message, ex2.StackTrace);
		}
		return result;
	}

	private static void EnsureFileContentSizeIsInLimits(string fileContent, string url)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (fileContent.Length > checked(2400 * Constants.MaximumNumberOfDeviceChannels))
		{
			ULS.SendTraceTag(104077u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Mappings file content exceeds maximum size: '{0}'.", url);
			string formattedString = Resources.GetFormattedString("ErrorMobileMappingsFileMaximumFileSizeExceeded", url);
			throw new SPException(formattedString);
		}
	}

	public abstract Tuple<string, T> CreateFromXElement(XElement xmlMapping);

	public abstract XElement ToXElement(Tuple<string, T> mapping);

	public void Add(string channelAlias, T mapping)
	{
		mappings.Add(channelAlias, mapping);
	}

	private static void AddMappingsFileContentTypeToMasterPageGalleryIfNotExists(SPWeb web)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = web.AvailableContentTypes[ContentTypeId.DeviceChannelMappings];
		if (val == null)
		{
			ULS.SendTraceTag(1644506u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Mappings file content type is not found on the web '{0}'.", web.Url);
			return;
		}
		SPList catalog = web.GetCatalog((SPListTemplateType)116);
		if (catalog.IsContentTypeAllowed(val))
		{
			SPContentType val2 = CommonUtilities.FindContentTypeOnList(catalog.ContentTypes, ContentTypeId.DeviceChannelMappings);
			if (val2 == null)
			{
				catalog.ContentTypes.Add(val);
				ULS.SendTraceTag(1644507u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Mappings file content type is added to the master page gallery of web '{0}'.", web.Url);
			}
		}
		else
		{
			ULS.SendTraceTag(1644508u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Mappings file content type is not allowed on the master page gallery of web '{0}'.", web.Url);
		}
	}

	public void UpdateSingleChannel(string channelAlias)
	{
		Dictionary<string, T> dictionary = new Dictionary<string, T>(1);
		dictionary.Add(channelAlias, mappings[channelAlias]);
		Update(dictionary, forceOverwrite: false);
	}

	public void Update()
	{
		Update(forceUpdate: false);
	}

	internal void Update(bool forceUpdate)
	{
		Update(mappings, forceUpdate);
	}

	private void Update(Dictionary<string, T> mappingsToBeUpdated, bool forceOverwrite)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PublishingMobile: Save device channel mappings.", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			lock (lockObject)
			{
				HashSet<string> currentDeviceChannelAliases = GetCurrentDeviceChannelAliases(Web.Site);
				TrimMappingsOfDeletedChannels(currentDeviceChannelAliases, mappingsToBeUpdated);
				bool flag = false;
				Dictionary<string, T> dictionary;
				if (forceOverwrite)
				{
					dictionary = mappingsToBeUpdated;
					flag = true;
				}
				else
				{
					dictionary = PopulateMappings();
					TrimMappingsOfDeletedChannels(currentDeviceChannelAliases, dictionary);
					foreach (string key2 in mappingsToBeUpdated.Keys)
					{
						T val2 = mappingsToBeUpdated[key2];
						string key = key2;
						if (val2.HasChanged)
						{
							flag = true;
							T val3;
							if (dictionary.ContainsKey(key))
							{
								val3 = dictionary[key];
								dictionary.Remove(key);
							}
							else
							{
								val3 = new T();
							}
							T other = val3;
							val2.CopyChangesTo(other);
							if (!val3.IsContentNullOrEmpty)
							{
								dictionary.Add(key, val3);
							}
						}
					}
				}
				if (flag || HasDefaultChannelMappingsChanged())
				{
					UpdateFile(dictionary);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static HashSet<string> GetCurrentDeviceChannelAliases(SPSite site)
	{
		PublishingSite publishingSite = new PublishingSite(site);
		DeviceChannelCollection deviceChannels = publishingSite.DeviceChannels;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (DeviceChannel value in deviceChannels.Values)
		{
			hashSet.Add(value.Alias);
		}
		return hashSet;
	}

	private static void TrimMappingsOfDeletedChannels(HashSet<string> deviceChannelAliases, Dictionary<string, T> mappingsToBeTrimmed)
	{
		List<string> list = new List<string>();
		foreach (string key in mappingsToBeTrimmed.Keys)
		{
			if (!deviceChannelAliases.Contains(key))
			{
				list.Add(key);
			}
		}
		foreach (string item in list)
		{
			mappingsToBeTrimmed.Remove(item);
		}
	}

	private void UpdateFile(Dictionary<string, T> mappingsToBeSaved)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		XElement xElement = new XElement("mappings");
		xElement.Add(mappingsToBeSaved.Keys.Select((string key) => ToXElement(new Tuple<string, T>(key, mappingsToBeSaved[key]))));
		AddDefaultChannelMappings(xElement);
		byte[] fileContent = Utilities.Encoding.GetBytes(Utilities.GenerateFileContent(xElement, VirtualPathPrefix));
		bool fileExists = false;
		SPSite val = new SPSite(Web.Url);
		try
		{
			CommonUtilities.RunWithElevatedSite(val, allowUnsafeUpdates: true, delegate(SPSite elevatedSite)
			{
				//IL_0132: Expected O, but got Unknown
				//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Invalid comparison between Unknown and I4
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Invalid comparison between Unknown and I4
				//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_011b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0121: Invalid comparison between Unknown and I4
				SPWeb val2 = elevatedSite.OpenWeb(web.ID);
				try
				{
					try
					{
						val2.AllowUnsafeUpdates = true;
						SPFile val3 = val2.GetFile(baseFile.Url);
						if (val3.Exists)
						{
							fileExists = true;
							if ((int)val3.Level != 255)
							{
								val3.CheckOut();
							}
							val3.SaveBinary(fileContent);
						}
						else
						{
							AddMappingsFileContentTypeToMasterPageGalleryIfNotExists(val2);
							val3 = (baseFile = val2.Files.Add(baseFile.Url, fileContent));
							fileExists = true;
							if ((int)val3.Level != 255)
							{
								val3.CheckOut();
							}
						}
						SPListItem item = val3.Item;
						bool flag = false;
						SPContentTypeId deviceChannelMappings = ContentTypeId.DeviceChannelMappings;
						if (!((SPContentTypeId)(ref deviceChannelMappings)).IsParentOf((SPContentTypeId)item[SPBuiltInFieldId.ContentTypeId]))
						{
							item[SPBuiltInFieldId.ContentTypeId] = ContentTypeId.DeviceChannelMappings;
							flag = true;
						}
						if (flag)
						{
							((SPItem)item).Update();
						}
						val3.CheckIn(string.Empty, (SPCheckinType)1);
						SPModerationInformation moderationInformation = val3.Item.ModerationInformation;
						if (moderationInformation != null && (int)moderationInformation.Status == 2)
						{
							val3.Approve(string.Empty);
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(104078u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Sharepoint error while updating mappings file '{0}': {1}", baseFile.Url, ((Exception)(object)ex2).Message);
						throw;
					}
					finally
					{
						SaveNoMobileMappingsInfoToRootWeb(elevatedSite, val2, fileExists, mappingsToBeSaved.Count == 0);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SaveNoMobileMappingsInfoToRootWeb(SPSite site, SPWeb currentWeb, bool mappingsFileExists, bool hasNoMobileMappings)
	{
		SPWeb val = ((rootWebToBeUsedForSavingNoMobileMappingsProperty != null) ? RootWebToBeUsedForSavingNoMobileMappingsProperty : ((!Web.IsRootWeb || !isWebAlreadyElevated) ? (currentWeb.IsRootWeb ? currentWeb : site.RootWeb) : Web));
		bool flag = false;
		string noMobileMappingKey = MobileCache.GetNoMobileMappingKey(currentWeb);
		bool flag2 = val.AllProperties.ContainsKey(noMobileMappingKey);
		if (hasNoMobileMappings || !mappingsFileExists)
		{
			if (flag2)
			{
				bool booleanProperty = CommonUtilities.GetBooleanProperty(val.AllProperties, noMobileMappingKey, defaultValue: true);
				if (mappingsFileExists != booleanProperty)
				{
					CommonUtilities.SetBooleanProperty(val.AllProperties, noMobileMappingKey, mappingsFileExists);
					flag = true;
				}
			}
			else
			{
				CommonUtilities.SetBooleanProperty(val.AllProperties, noMobileMappingKey, mappingsFileExists);
				flag = true;
			}
		}
		else if (!hasNoMobileMappings && flag2)
		{
			val.AllProperties.Remove(noMobileMappingKey);
			flag = true;
		}
		if (flag)
		{
			val.Update();
			ICacheManager manager = CacheManagerFactory.GetManager(site);
			manager.ObjectFactory.FlushCache(logFlush: true);
			_ = manager.ObjectFactory.RootArea;
		}
	}

	protected static string GetChildElementValue(XElement parent, string childName)
	{
		string result = null;
		XElement xElement = parent.Element(childName);
		if (xElement != null)
		{
			result = xElement.Value;
		}
		return result;
	}

	protected static string GetChildElementAttributeValue(XElement parent, string childName, string attrName)
	{
		string result = null;
		XElement xElement = parent.Element(childName);
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute(attrName);
			if (xAttribute != null)
			{
				result = xAttribute.Value;
			}
		}
		return result;
	}

	protected static XAttribute EnsureChildElementAndItsAttribute(XElement parent, string childName, string attrName)
	{
		XElement xElement = parent.Element(childName);
		if (xElement == null)
		{
			throw new ArgumentNullException(childName);
		}
		XAttribute xAttribute = xElement.Attribute(attrName);
		if (xAttribute == null)
		{
			throw new ArgumentNullException(childName + "#" + attrName);
		}
		return xAttribute;
	}

	protected string ExpandUrlTokens(string url)
	{
		url = CommonUtility.ExpandUrlTokens(url, Web.Site.ServerRelativeUrl, Web.ServerRelativeUrl, CultureInfo.GetCultureInfo(Convert.ToInt32(Web.Language)).Name);
		return url;
	}

	private string GetUrlWithTokensExpanded(XElement element, string xname)
	{
		string text = null;
		XElement xElement = element.Element(xname);
		if (xElement != null)
		{
			text = DesignPackageUtilities.GetAttributeValue(xElement, "token");
			if (text == null)
			{
				text = DesignPackageUtilities.GetAttributeValue(xElement, "href");
			}
			if (text != null)
			{
				text = ExpandUrlTokens(text);
			}
		}
		return text;
	}

	protected string UrlTokenize(string untokenizedUrl)
	{
		string serverRelativeUrl = Web.Site.ServerRelativeUrl;
		if (untokenizedUrl.StartsWith(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			untokenizedUrl = CommonUtilities.ConcatUrls("~sitecollection/", untokenizedUrl.Substring(serverRelativeUrl.Length));
		}
		else if (untokenizedUrl.Length > 0)
		{
			ULS.SendTraceTag(886409u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Failed to convert a server relative url to a url with ~sitecollection prefix; the url '{1}' does not start with site server relative url '{0}'.", serverRelativeUrl, untokenizedUrl);
		}
		return untokenizedUrl;
	}

	private void PopulateDefaultChannelMappings(XElement xmlMappings)
	{
		XElement xElement = xmlMappings.Element("defaultChannelMapping");
		if (xElement == null)
		{
			DefaultChannelMappings = null;
			return;
		}
		DefaultChannelMappings = new DefaultChannelMappings();
		DefaultChannelMappings.siteMasterUrl = GetUrlWithTokensExpanded(xElement, "siteMasterUrl");
		DefaultChannelMappings.systemMasterUrl = GetUrlWithTokensExpanded(xElement, "systemMasterUrl");
		DefaultChannelMappings.alternateCssUrl = GetUrlWithTokensExpanded(xElement, "alternateCssUrl");
		DefaultChannelMappings.themedCssFolderUrl = GetUrlWithTokensExpanded(xElement, "themedCssFolderUrl");
		DefaultChannelMappings.isThemeShared = DesignPackageUtilities.GetBoolAttribute(xElement, "themedCssFolderUrl", "isthemeshared", defaultValue: true);
	}

	private bool HasDefaultChannelMappingsChanged()
	{
		return DefaultChannelMappings == null || string.CompareOrdinal(Web.CustomMasterUrl, DefaultChannelMappings.siteMasterUrl) != 0 || string.CompareOrdinal(Web.MasterUrl, DefaultChannelMappings.systemMasterUrl) != 0 || string.CompareOrdinal(Web.AlternateCssUrl, DefaultChannelMappings.alternateCssUrl) != 0 || string.CompareOrdinal(Web.ThemedCssFolderUrl, DefaultChannelMappings.themedCssFolderUrl) != 0;
	}

	private static string ConvertNullToEmptyString(string text)
	{
		if (text == null)
		{
			return string.Empty;
		}
		return text;
	}

	private void AddDefaultChannelMappings(XElement parent)
	{
		string text = ConvertNullToEmptyString(Web.AlternateCssUrl);
		string text2 = ConvertNullToEmptyString(Web.ThemedCssFolderUrl);
		parent.Add(new XElement("defaultChannelMapping", new XElement("siteMasterUrl", new XAttribute("token", UrlTokenize(Web.CustomMasterUrl)), new XAttribute("href", Web.CustomMasterUrl)), new XElement("systemMasterUrl", new XAttribute("token", UrlTokenize(Web.MasterUrl)), new XAttribute("href", Web.MasterUrl)), new XElement("alternateCssUrl", new XAttribute("token", UrlTokenize(text)), new XAttribute("href", text)), new XElement("themedCssFolderUrl", new XAttribute("token", UrlTokenize(text2)), new XAttribute("href", text2), new XAttribute("isthemeshared", ThmxTheme.IsThemeShared(Web)))));
	}
}
