using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Mobile;

internal class Utilities
{
	internal const string MappingsXName = "mappings";

	internal const string MappingXName = "mapping";

	internal const string MasterUrlXName = "masterUrl";

	internal const string ChannelAliasXName = "channelAlias";

	internal const string DefaultChannelMappingXName = "defaultChannelMapping";

	internal const string SiteMasterUrlXName = "siteMasterUrl";

	internal const string SystemMasterUrlXName = "systemMasterUrl";

	internal const string AlternateCssUrlXName = "alternateCssUrl";

	internal const string ThemedCssFolderUrlXName = "themedCssFolderUrl";

	internal const string IsThemeSharedXName = "isthemeshared";

	internal const string HRefXName = "href";

	internal const string TokenXName = "token";

	public const string CustomMasterUrlForMappingToken = "~CustomMasterUrlForMapping";

	internal const string QueryOrderString = "<OrderBy><FieldRef Name=\"ChannelPriority\" Ascending=\"false\"></FieldRef><FieldRef Name=\"Created\" Ascending=\"true\"></FieldRef></OrderBy>";

	public const string MappingsFileName = "__DeviceChannelMappings.aspx";

	internal static readonly int DefaultChannelListItemId = 1;

	internal static UTF8Encoding Encoding = new UTF8Encoding();

	internal static Regex MappingsExtractorRegex = new Regex("(<mappings>.*</mappings>|<mappings */>)", RegexOptions.Compiled | RegexOptions.Singleline);

	internal static readonly int DefaultChannelPriority = 1;

	internal static bool IsPublishingMobileInUse
	{
		get
		{
			bool result = false;
			try
			{
				result = SPContext.Current.Site != null && IsPublishingMobileFeatureEnabled(SPContext.Current.Site) && !IsmSPXFeatureEnabled(SPContext.Current.Web) && !HasSingleChannelForCurrentRequest(useActiveChannels: true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1857162u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unexpected error occurred when trying to determine if publishing mobile is in use for page '{0}': '{1}' at {2}", CommonUtilities.GetRealCurrentAbsoluteUriOrEmptyString(), ex.Message, ex.StackTrace);
			}
			return result;
		}
	}

	public static SPList GetMobileChannelsList(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		string path = CommonUtilities.ConcatUrls(web.ServerRelativeUrl, "DeviceChannels");
		SPList mobileChannelsList = null;
		try
		{
			SPSite site = web.Site;
			CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: true, delegate(SPSite elevatedSite)
			{
				mobileChannelsList = elevatedSite.RootWeb.GetList(path);
			});
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(104080u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Error in list {0}: {1}", path, ex.ToString());
		}
		catch (DirectoryNotFoundException ex2)
		{
			ULS.SendTraceTag(104081u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Error in list {0}: {1}", path, ex2.ToString());
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(104082u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Error in list {0}: {1}", path, ex3.ToString());
		}
		return mobileChannelsList;
	}

	public static SPList GetMobileChannelsListAsSuperUser(ICacheManager cacheManager)
	{
		SPList val = null;
		SPSite val2 = null;
		try
		{
			val2 = cacheManager.ObjectFactory.SuperUserSite;
			return GetMobileChannelsList(val2.RootWeb);
		}
		finally
		{
			CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2);
		}
	}

	public static string GetServerRelativeUrlForMasterPageMappingsFile(SPWeb web)
	{
		return CommonUtilities.ConcatUrls(CommonUtilities.ConcatUrls(web.ServerRelativeUrl, "_catalogs/masterpage"), "__DeviceChannelMappings.aspx");
	}

	internal static bool HasSingleChannelForCurrentRequest(bool useActiveChannels)
	{
		IMobileCache mobileCacheForContextUri = CacheManagerFactory.GetMobileCacheForContextUri();
		if (mobileCacheForContextUri == null)
		{
			return true;
		}
		if (useActiveChannels)
		{
			CachedMobileChannelBase[] activeMobileChannels = mobileCacheForContextUri.ActiveMobileChannels;
			return activeMobileChannels == null || activeMobileChannels.Length <= 1;
		}
		Dictionary<string, CachedMobileChannelBase> allMobileChannels = mobileCacheForContextUri.AllMobileChannels;
		return allMobileChannels == null || allMobileChannels.Count <= 1;
	}

	internal static bool IsSingleMappingForCurrentRequest()
	{
		IMobileCache mobileCacheForContextUri = CacheManagerFactory.GetMobileCacheForContextUri();
		if (mobileCacheForContextUri == null || SPContext.Current == null || SPContext.Current.Web == null)
		{
			return true;
		}
		Dictionary<string, CachedMappingTargetMasterPage> masterPageMapping = mobileCacheForContextUri.GetMasterPageMapping(SPContext.Current.Web);
		if (masterPageMapping != null)
		{
			return masterPageMapping.Keys.Count == 0;
		}
		return true;
	}

	public static bool IsmSPXFeatureEnabled(SPWeb web)
	{
		if (web != null)
		{
			return web.Features[WssFeatureIds.MBrowserRedirect] != null;
		}
		return false;
	}

	public static bool IsPublishingMobileFeatureEnabled(SPSite site)
	{
		if (site != null)
		{
			return site.Features[FeatureIds.PublishingMobile] != null;
		}
		return false;
	}

	public static bool IsDefaultChannel(string channelAlias)
	{
		return string.CompareOrdinal(channelAlias, DeviceChannel.DefaultChannelAlias) == 0;
	}

	internal static void SerializeMappingsXml(StringBuilder sb, XElement mappingsXml)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.OmitXmlDeclaration = true;
		using XmlWriter writer = XmlWriter.Create(sb, xmlWriterSettings);
		mappingsXml.Save(writer);
	}

	internal static string GenerateFileContent(XElement mappingsXml, string virtualPathPrefix)
	{
		RemoveMappingsIfMasterUrlIsEmpty(mappingsXml);
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			int num = 1 + mappingsXml.Elements().Count((XElement element) => DesignPackageUtilities.HasLocalName(element, "mapping"));
			for (int num2 = 0; num2 < num; num2++)
			{
				stringBuilder.Append("<%@ Reference VirtualPath=\"");
				stringBuilder.Append(virtualPathPrefix);
				stringBuilder.Append(num2);
				stringBuilder.Append("\" %>");
			}
			stringBuilder.Append("<%@ Page Language=\"C#\" Inherits=\"Microsoft.SharePoint.Publishing.Internal.WebControls.MappingsFileBasePage\" %>");
			stringBuilder.Append("<html><body>");
			SerializeMappingsXml(stringBuilder, mappingsXml);
			stringBuilder.Append("</body></html>");
			return stringBuilder.ToString();
		}
	}

	internal static void RemoveMappingsIfMasterUrlIsEmpty(XElement mappingsXml)
	{
		List<XElement> list = new List<XElement>();
		foreach (XElement item in mappingsXml.Descendants("masterUrl"))
		{
			if (string.IsNullOrEmpty(DesignPackageUtilities.GetAttributeValue(item, "token")))
			{
				XElement xElement = item.Ancestors("mapping").FirstOrDefault();
				if (xElement != null)
				{
					list.Add(xElement);
				}
			}
		}
		foreach (XElement item2 in list)
		{
			item2.Remove();
		}
	}
}
