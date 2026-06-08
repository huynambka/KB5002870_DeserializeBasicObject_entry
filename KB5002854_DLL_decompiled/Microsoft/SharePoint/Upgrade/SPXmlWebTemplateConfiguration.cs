using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal sealed class SPXmlWebTemplateConfiguration
{
	internal class ListMappingInfo
	{
		public int FromTemplateId;

		public Guid ToFeatureId;
	}

	internal class FeatureInfo
	{
		public Guid Id;

		public bool Force;
	}

	internal class UrlColumnInfo
	{
		public string FromUrl;

		public string ToUrl;
	}

	internal const string attrID = "ID";

	internal const string attrForce = "Force";

	internal const string attrLocaleId = "LocaleId";

	internal const string attrFromPath = "FromPath";

	internal const string attrToPath = "ToPath";

	internal const string attrFromProductVersion = "FromProductVersion";

	internal const string attrFromTemplateId = "FromTemplateId";

	internal const string attrToFeatureId = "ToFeatureId";

	internal const string attrRemoveSiteSecPvdr = "RemoveSiteExternalSecurityProvider";

	internal const string attrToSchemaVersion = "ToSchemaVersion";

	internal const string attrBeginFromSchemaVersion = "BeginFromSchemaVersion";

	internal const string attrEndFromSchemaVersion = "EndFromSchemaVersion";

	internal const string attrFromUrl = "FromUrl";

	internal const string attrToUrl = "ToUrl";

	private SPXmlConfiguration m_xcParent;

	private XmlNode m_xnWebTemplate;

	internal int ID => Microsoft.SharePoint.Utilities.SPUtility.XmlAttrAsInt32(m_xnWebTemplate, "ID", -1);

	internal string LocaleId => Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnWebTemplate, "LocaleId");

	internal int FromProductVersion => Microsoft.SharePoint.Utilities.SPUtility.XmlAttrAsInt32(m_xnWebTemplate, "FromProductVersion", 2);

	internal int BeginFromSchemaVersion => Microsoft.SharePoint.Utilities.SPUtility.XmlAttrAsInt32(m_xnWebTemplate, "BeginFromSchemaVersion", 0);

	internal int EndFromSchemaVersion => Microsoft.SharePoint.Utilities.SPUtility.XmlAttrAsInt32(m_xnWebTemplate, "EndFromSchemaVersion", 0);

	internal int ToSchemaVersion => Microsoft.SharePoint.Utilities.SPUtility.XmlAttrAsInt32(m_xnWebTemplate, "ToSchemaVersion", 0);

	internal bool RemoveSiteExternalSecurityProvider => Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(m_xnWebTemplate, "RemoveSiteExternalSecurityProvider");

	internal List<SPMap<string, string>> FileMappings
	{
		get
		{
			string xpath = "u:Files/u:File";
			XmlNodeList xmlNodeList = m_xnWebTemplate.SelectNodes(xpath, SPXmlConfiguration.XmlNamespaceManager);
			List<SPMap<string, string>> list = null;
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				list = new List<SPMap<string, string>>(xmlNodeList.Count);
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttributeCollection attributes = item.Attributes;
					string value = attributes.GetNamedItem("FromPath").Value;
					string value2 = attributes.GetNamedItem("ToPath").Value;
					if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
					{
						list.Add(new SPMap<string, string>(value, value2));
						continue;
					}
					Log.DebugTag(2459328u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Illegal FromPath/ToPath pair in <File> upgrade specification: {0}", new object[1] { item.OuterXml }));
				}
			}
			return list;
		}
	}

	internal List<SPMap<string, ListMappingInfo>> ListMappings
	{
		get
		{
			string xpath = "u:Lists/u:List";
			XmlNodeList xmlNodeList = m_xnWebTemplate.SelectNodes(xpath, SPXmlConfiguration.XmlNamespaceManager);
			List<SPMap<string, ListMappingInfo>> list = null;
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				list = new List<SPMap<string, ListMappingInfo>>(xmlNodeList.Count);
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttributeCollection attributes = item.Attributes;
					bool flag = true;
					string value = attributes.GetNamedItem("FromTemplateId").Value;
					string value2 = attributes.GetNamedItem("ToFeatureId").Value;
					ListMappingInfo listMappingInfo = new ListMappingInfo();
					if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
					{
						try
						{
							listMappingInfo.FromTemplateId = int.Parse(value, CultureInfo.InvariantCulture);
							listMappingInfo.ToFeatureId = new Guid(value2);
						}
						catch (FormatException ex)
						{
							Log.DebugTag(2459329u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Format Exception: {0}", new object[1] { ex.Message }));
							flag = false;
						}
						catch (Exception ex2)
						{
							Log.DebugTag(2459330u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Exception occurred: {0}", new object[1] { ex2.Message }));
							flag = false;
						}
					}
					else
					{
						Log.DebugTag(2459331u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: FromTemplateId and ToFeatureId must be specified."));
						flag = false;
					}
					if (flag)
					{
						list.Add(new SPMap<string, ListMappingInfo>(value, listMappingInfo));
						continue;
					}
					Log.DebugTag(2459332u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Illegal <List> upgrade specification: {0}", new object[1] { item.OuterXml }));
				}
			}
			return list;
		}
	}

	internal UrlColumnInfo CustomJsUrlMapping => GetUrlMapping("CustomJsUrl");

	internal UrlColumnInfo AlternateCssUrlMapping => GetUrlMapping("AlternateCssUrl");

	internal UrlColumnInfo AlternateHeaderUrlMapping => GetUrlMapping("AlternateHeaderUrl");

	internal List<FeatureInfo> SiteFeatures
	{
		get
		{
			string xpath = "u:AppliedSiteFeatures/u:Feature";
			XmlNodeList xmlNodeList = m_xnWebTemplate.SelectNodes(xpath, SPXmlConfiguration.XmlNamespaceManager);
			List<FeatureInfo> list = null;
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				list = new List<FeatureInfo>(xmlNodeList.Count);
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttributeCollection attributes = item.Attributes;
					string value = attributes.GetNamedItem("ID").Value;
					bool force = Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(item, "Force");
					bool flag = true;
					FeatureInfo featureInfo = new FeatureInfo();
					if (!string.IsNullOrEmpty(value))
					{
						try
						{
							featureInfo.Id = new Guid(value);
							featureInfo.Force = force;
						}
						catch (FormatException ex)
						{
							Log.DebugTag(2459333u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Format Exception: {0}", new object[1] { ex.Message }));
							flag = false;
						}
					}
					else
					{
						Log.DebugTag(2459334u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Feature ID attribute must be specified in AppliedSiteFeatures."));
						flag = false;
					}
					if (flag)
					{
						list.Add(featureInfo);
						continue;
					}
					Log.DebugTag(2459335u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Illegal <Feature> upgrade specification in AppliedSiteFeatures: {0}", new object[1] { item.OuterXml }));
				}
			}
			return list;
		}
	}

	internal List<FeatureInfo> WebFeatures
	{
		get
		{
			string xpath = "u:AppliedWebFeatures/u:Feature";
			XmlNodeList xmlNodeList = m_xnWebTemplate.SelectNodes(xpath, SPXmlConfiguration.XmlNamespaceManager);
			List<FeatureInfo> list = null;
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				list = new List<FeatureInfo>(xmlNodeList.Count);
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttributeCollection attributes = item.Attributes;
					string value = attributes.GetNamedItem("ID").Value;
					bool force = Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(item, "Force");
					bool flag = true;
					FeatureInfo featureInfo = new FeatureInfo();
					if (!string.IsNullOrEmpty(value))
					{
						try
						{
							featureInfo.Id = new Guid(value);
							featureInfo.Force = force;
						}
						catch (FormatException ex)
						{
							Log.DebugTag(2459336u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Format Exception: {0}", new object[1] { ex.Message }));
							flag = false;
						}
					}
					else
					{
						Log.DebugTag(2459337u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Feature ID attribute must be specified in AppliedWebFeatures."));
						flag = false;
					}
					if (flag)
					{
						list.Add(featureInfo);
						continue;
					}
					Log.DebugTag(2459338u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Illegal <Feature> upgrade specification in AppliedWebFeatures: {0}", new object[1] { item.OuterXml }));
				}
			}
			return list;
		}
	}

	internal SPXmlConfiguration Parent => m_xcParent;

	internal SPLog Log => m_xcParent.Log;

	private UrlColumnInfo GetUrlMapping(string urlMappingNamespace)
	{
		UrlColumnInfo urlColumnInfo = null;
		string xpath = "u:" + urlMappingNamespace;
		XmlNode xmlNode = m_xnWebTemplate.SelectSingleNode(xpath, SPXmlConfiguration.XmlNamespaceManager);
		if (xmlNode != null)
		{
			XmlAttributeCollection attributes = xmlNode.Attributes;
			string fromUrl = null;
			string toUrl = null;
			if (attributes.GetNamedItem("FromUrl") is XmlAttribute xmlAttribute)
			{
				fromUrl = xmlAttribute.Value;
			}
			if (attributes.GetNamedItem("ToUrl") is XmlAttribute xmlAttribute2)
			{
				toUrl = xmlAttribute2.Value;
			}
			urlColumnInfo = new UrlColumnInfo();
			urlColumnInfo.FromUrl = fromUrl;
			urlColumnInfo.ToUrl = toUrl;
		}
		return urlColumnInfo;
	}

	internal SPXmlWebTemplateConfiguration(SPXmlConfiguration xcParent, XmlNode xnWebTemplate)
	{
		m_xcParent = xcParent;
		m_xnWebTemplate = xnWebTemplate;
	}

	internal bool SupportsLanguage(uint lcid)
	{
		string localeId = LocaleId;
		if (localeId == "*")
		{
			return true;
		}
		uint num = uint.Parse(localeId, NumberFormatInfo.InvariantInfo);
		if (num == lcid)
		{
			return true;
		}
		return false;
	}

	internal bool IsApplicable(SPWebTemplateSequence wtseq)
	{
		bool flag = false;
		if (wtseq.WebTemplate.ID == ID)
		{
			Version webTemplateVersion = wtseq.WebTemplateVersion;
			Version targetWebTemplateVersion = wtseq.TargetWebTemplateVersion;
			flag = FromProductVersion == webTemplateVersion.Major && ToSchemaVersion == targetWebTemplateVersion.Revision && BeginFromSchemaVersion <= webTemplateVersion.Revision && webTemplateVersion.Revision <= EndFromSchemaVersion;
			Version version = new Version(FromProductVersion, 0, 0, BeginFromSchemaVersion);
			Version version2 = new Version(3, 0, 0, EndFromSchemaVersion);
			if (flag)
			{
				Log.DebugTag(2459339u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Found matching upgrade WebTemplate XML for '{0}' at: '{1}'", new object[2]
				{
					wtseq.WebTemplate.Name,
					Parent.FileName
				}));
				Log.DebugTag(2459340u, string.Format(CultureInfo.InvariantCulture, "Template upgrade:     ContentDB version of {0}: {1}", new object[2]
				{
					wtseq.WebTemplate.Name,
					webTemplateVersion
				}));
				Log.DebugTag(2459341u, string.Format(CultureInfo.InvariantCulture, "Template upgrade:      onet.xml version of {0}: {1}", new object[2]
				{
					wtseq.WebTemplate.Name,
					targetWebTemplateVersion
				}));
				Log.DebugTag(2459342u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: <WebTemplate> for {0} supports the range of versions from {1} to {2}.", new object[3]
				{
					wtseq.WebTemplate.Name,
					version,
					version2
				}));
				LogWebTemplateTag();
			}
			else
			{
				Log.DebugTag(2459343u, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Skipped upgrade WebTemplate XML for template '{0}' at: '{1}'.", new object[2]
				{
					wtseq.WebTemplate.Name,
					Parent.FileName
				}));
				LogWebTemplateTag();
				if (FromProductVersion != webTemplateVersion.Major)
				{
					Log.DebugTag(2459344u, string.Format(CultureInfo.InvariantCulture, "Template upgrade:   FromProductVersion '{0}' does not match current database version '{1}' for template '{2}'.", new object[3]
					{
						FromProductVersion,
						webTemplateVersion.Major,
						wtseq.WebTemplate.Name
					}));
				}
				else if (ToSchemaVersion != targetWebTemplateVersion.Revision)
				{
					Log.DebugTag(2459345u, string.Format(CultureInfo.InvariantCulture, "Template upgrade:   ToSchemaVersion '{0}' does not match onet.xml Revision tag '{1}' for template '{2}'.", new object[3]
					{
						ToSchemaVersion,
						targetWebTemplateVersion.Revision,
						wtseq.WebTemplate.Name
					}));
				}
				else
				{
					Log.DebugTag(2459346u, string.Format(CultureInfo.InvariantCulture, "Template upgrade:   ContentDB version '{0}' for template '{1}' does not fall in range [{2},{3}].", webTemplateVersion.Revision, wtseq.WebTemplate.Name, BeginFromSchemaVersion, EndFromSchemaVersion));
				}
			}
		}
		return flag;
	}

	internal void LogWebTemplateTag()
	{
		string text = "<WebTemplate";
		foreach (XmlAttribute attribute in m_xnWebTemplate.Attributes)
		{
			string text2 = text;
			text = text2 + " " + attribute.Name + "=\"" + attribute.Value + "\"";
		}
		text += " />";
		Log.DebugTag(2459347u, string.Format(CultureInfo.InvariantCulture, "Template upgrade:   Upgrade XML: {0}", new object[1] { text }));
	}
}
