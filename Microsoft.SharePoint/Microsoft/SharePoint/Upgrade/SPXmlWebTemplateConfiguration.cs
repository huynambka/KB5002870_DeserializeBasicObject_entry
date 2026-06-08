using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030AF RID: 12463
	internal sealed class SPXmlWebTemplateConfiguration
	{
		// Token: 0x17009B46 RID: 39750
		// (get) Token: 0x0601E374 RID: 123764 RVA: 0x00A75E90 File Offset: 0x00A74090
		internal int ID
		{
			get
			{
				return SPUtility.XmlAttrAsInt32(this.m_xnWebTemplate, "ID", -1);
			}
		}

		// Token: 0x17009B47 RID: 39751
		// (get) Token: 0x0601E375 RID: 123765 RVA: 0x00A75EA3 File Offset: 0x00A740A3
		internal string LocaleId
		{
			get
			{
				return SPUtility.XmlGetAttrVal(this.m_xnWebTemplate, "LocaleId");
			}
		}

		// Token: 0x17009B48 RID: 39752
		// (get) Token: 0x0601E376 RID: 123766 RVA: 0x00A75EB5 File Offset: 0x00A740B5
		internal int FromProductVersion
		{
			get
			{
				return SPUtility.XmlAttrAsInt32(this.m_xnWebTemplate, "FromProductVersion", 2);
			}
		}

		// Token: 0x17009B49 RID: 39753
		// (get) Token: 0x0601E377 RID: 123767 RVA: 0x00A75EC8 File Offset: 0x00A740C8
		internal int BeginFromSchemaVersion
		{
			get
			{
				return SPUtility.XmlAttrAsInt32(this.m_xnWebTemplate, "BeginFromSchemaVersion", 0);
			}
		}

		// Token: 0x17009B4A RID: 39754
		// (get) Token: 0x0601E378 RID: 123768 RVA: 0x00A75EDB File Offset: 0x00A740DB
		internal int EndFromSchemaVersion
		{
			get
			{
				return SPUtility.XmlAttrAsInt32(this.m_xnWebTemplate, "EndFromSchemaVersion", 0);
			}
		}

		// Token: 0x17009B4B RID: 39755
		// (get) Token: 0x0601E379 RID: 123769 RVA: 0x00A75EEE File Offset: 0x00A740EE
		internal int ToSchemaVersion
		{
			get
			{
				return SPUtility.XmlAttrAsInt32(this.m_xnWebTemplate, "ToSchemaVersion", 0);
			}
		}

		// Token: 0x17009B4C RID: 39756
		// (get) Token: 0x0601E37A RID: 123770 RVA: 0x00A75F01 File Offset: 0x00A74101
		internal bool RemoveSiteExternalSecurityProvider
		{
			get
			{
				return SPUtility.XmlIsAttrTrue(this.m_xnWebTemplate, "RemoveSiteExternalSecurityProvider");
			}
		}

		// Token: 0x17009B4D RID: 39757
		// (get) Token: 0x0601E37B RID: 123771 RVA: 0x00A75F14 File Offset: 0x00A74114
		internal List<SPMap<string, string>> FileMappings
		{
			get
			{
				string text = "u:Files/u:File";
				XmlNodeList xmlNodeList = this.m_xnWebTemplate.SelectNodes(text, SPXmlConfiguration.XmlNamespaceManager);
				List<SPMap<string, string>> list = null;
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					list = new List<SPMap<string, string>>(xmlNodeList.Count);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlAttributeCollection attributes = xmlNode.Attributes;
						string value = attributes.GetNamedItem("FromPath").Value;
						string value2 = attributes.GetNamedItem("ToPath").Value;
						if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
						{
							list.Add(new SPMap<string, string>(value, value2));
						}
						else
						{
							this.Log.DebugTag(2459328U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Illegal FromPath/ToPath pair in <File> upgrade specification: {0}", new object[] { xmlNode.OuterXml }));
						}
					}
				}
				return list;
			}
		}

		// Token: 0x17009B4E RID: 39758
		// (get) Token: 0x0601E37C RID: 123772 RVA: 0x00A7602C File Offset: 0x00A7422C
		internal List<SPMap<string, SPXmlWebTemplateConfiguration.ListMappingInfo>> ListMappings
		{
			get
			{
				string text = "u:Lists/u:List";
				XmlNodeList xmlNodeList = this.m_xnWebTemplate.SelectNodes(text, SPXmlConfiguration.XmlNamespaceManager);
				List<SPMap<string, SPXmlWebTemplateConfiguration.ListMappingInfo>> list = null;
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					list = new List<SPMap<string, SPXmlWebTemplateConfiguration.ListMappingInfo>>(xmlNodeList.Count);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlAttributeCollection attributes = xmlNode.Attributes;
						bool flag = true;
						string value = attributes.GetNamedItem("FromTemplateId").Value;
						string value2 = attributes.GetNamedItem("ToFeatureId").Value;
						SPXmlWebTemplateConfiguration.ListMappingInfo listMappingInfo = new SPXmlWebTemplateConfiguration.ListMappingInfo();
						if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
						{
							try
							{
								listMappingInfo.FromTemplateId = int.Parse(value, CultureInfo.InvariantCulture);
								listMappingInfo.ToFeatureId = new Guid(value2);
								goto IL_0166;
							}
							catch (FormatException ex)
							{
								this.Log.DebugTag(2459329U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Format Exception: {0}", new object[] { ex.Message }));
								flag = false;
								goto IL_0166;
							}
							catch (Exception ex2)
							{
								this.Log.DebugTag(2459330U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Exception occurred: {0}", new object[] { ex2.Message }));
								flag = false;
								goto IL_0166;
							}
							goto IL_013E;
						}
						goto IL_013E;
						IL_0166:
						if (flag)
						{
							list.Add(new SPMap<string, SPXmlWebTemplateConfiguration.ListMappingInfo>(value, listMappingInfo));
							continue;
						}
						this.Log.DebugTag(2459332U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Illegal <List> upgrade specification: {0}", new object[] { xmlNode.OuterXml }));
						continue;
						IL_013E:
						this.Log.DebugTag(2459331U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: FromTemplateId and ToFeatureId must be specified.", new object[0]));
						flag = false;
						goto IL_0166;
					}
				}
				return list;
			}
		}

		// Token: 0x0601E37D RID: 123773 RVA: 0x00A76258 File Offset: 0x00A74458
		private SPXmlWebTemplateConfiguration.UrlColumnInfo GetUrlMapping(string urlMappingNamespace)
		{
			SPXmlWebTemplateConfiguration.UrlColumnInfo urlColumnInfo = null;
			string text = "u:" + urlMappingNamespace;
			XmlNode xmlNode = this.m_xnWebTemplate.SelectSingleNode(text, SPXmlConfiguration.XmlNamespaceManager);
			if (xmlNode != null)
			{
				XmlAttributeCollection attributes = xmlNode.Attributes;
				string text2 = null;
				string text3 = null;
				XmlAttribute xmlAttribute = attributes.GetNamedItem("FromUrl") as XmlAttribute;
				if (xmlAttribute != null)
				{
					text2 = xmlAttribute.Value;
				}
				xmlAttribute = attributes.GetNamedItem("ToUrl") as XmlAttribute;
				if (xmlAttribute != null)
				{
					text3 = xmlAttribute.Value;
				}
				urlColumnInfo = new SPXmlWebTemplateConfiguration.UrlColumnInfo();
				urlColumnInfo.FromUrl = text2;
				urlColumnInfo.ToUrl = text3;
			}
			return urlColumnInfo;
		}

		// Token: 0x17009B4F RID: 39759
		// (get) Token: 0x0601E37E RID: 123774 RVA: 0x00A762EA File Offset: 0x00A744EA
		internal SPXmlWebTemplateConfiguration.UrlColumnInfo CustomJsUrlMapping
		{
			get
			{
				return this.GetUrlMapping("CustomJsUrl");
			}
		}

		// Token: 0x17009B50 RID: 39760
		// (get) Token: 0x0601E37F RID: 123775 RVA: 0x00A762F7 File Offset: 0x00A744F7
		internal SPXmlWebTemplateConfiguration.UrlColumnInfo AlternateCssUrlMapping
		{
			get
			{
				return this.GetUrlMapping("AlternateCssUrl");
			}
		}

		// Token: 0x17009B51 RID: 39761
		// (get) Token: 0x0601E380 RID: 123776 RVA: 0x00A76304 File Offset: 0x00A74504
		internal SPXmlWebTemplateConfiguration.UrlColumnInfo AlternateHeaderUrlMapping
		{
			get
			{
				return this.GetUrlMapping("AlternateHeaderUrl");
			}
		}

		// Token: 0x17009B52 RID: 39762
		// (get) Token: 0x0601E381 RID: 123777 RVA: 0x00A76314 File Offset: 0x00A74514
		internal List<SPXmlWebTemplateConfiguration.FeatureInfo> SiteFeatures
		{
			get
			{
				string text = "u:AppliedSiteFeatures/u:Feature";
				XmlNodeList xmlNodeList = this.m_xnWebTemplate.SelectNodes(text, SPXmlConfiguration.XmlNamespaceManager);
				List<SPXmlWebTemplateConfiguration.FeatureInfo> list = null;
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					list = new List<SPXmlWebTemplateConfiguration.FeatureInfo>(xmlNodeList.Count);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlAttributeCollection attributes = xmlNode.Attributes;
						string value = attributes.GetNamedItem("ID").Value;
						bool flag = SPUtility.XmlIsAttrTrue(xmlNode, "Force");
						bool flag2 = true;
						SPXmlWebTemplateConfiguration.FeatureInfo featureInfo = new SPXmlWebTemplateConfiguration.FeatureInfo();
						if (!string.IsNullOrEmpty(value))
						{
							try
							{
								featureInfo.Id = new Guid(value);
								featureInfo.Force = flag;
								goto IL_0109;
							}
							catch (FormatException ex)
							{
								this.Log.DebugTag(2459333U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Format Exception: {0}", new object[] { ex.Message }));
								flag2 = false;
								goto IL_0109;
							}
							goto IL_00E1;
						}
						goto IL_00E1;
						IL_0109:
						if (flag2)
						{
							list.Add(featureInfo);
							continue;
						}
						this.Log.DebugTag(2459335U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Illegal <Feature> upgrade specification in AppliedSiteFeatures: {0}", new object[] { xmlNode.OuterXml }));
						continue;
						IL_00E1:
						this.Log.DebugTag(2459334U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Feature ID attribute must be specified in AppliedSiteFeatures.", new object[0]));
						flag2 = false;
						goto IL_0109;
					}
				}
				return list;
			}
		}

		// Token: 0x17009B53 RID: 39763
		// (get) Token: 0x0601E382 RID: 123778 RVA: 0x00A764C4 File Offset: 0x00A746C4
		internal List<SPXmlWebTemplateConfiguration.FeatureInfo> WebFeatures
		{
			get
			{
				string text = "u:AppliedWebFeatures/u:Feature";
				XmlNodeList xmlNodeList = this.m_xnWebTemplate.SelectNodes(text, SPXmlConfiguration.XmlNamespaceManager);
				List<SPXmlWebTemplateConfiguration.FeatureInfo> list = null;
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					list = new List<SPXmlWebTemplateConfiguration.FeatureInfo>(xmlNodeList.Count);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlAttributeCollection attributes = xmlNode.Attributes;
						string value = attributes.GetNamedItem("ID").Value;
						bool flag = SPUtility.XmlIsAttrTrue(xmlNode, "Force");
						bool flag2 = true;
						SPXmlWebTemplateConfiguration.FeatureInfo featureInfo = new SPXmlWebTemplateConfiguration.FeatureInfo();
						if (!string.IsNullOrEmpty(value))
						{
							try
							{
								featureInfo.Id = new Guid(value);
								featureInfo.Force = flag;
								goto IL_0109;
							}
							catch (FormatException ex)
							{
								this.Log.DebugTag(2459336U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Format Exception: {0}", new object[] { ex.Message }));
								flag2 = false;
								goto IL_0109;
							}
							goto IL_00E1;
						}
						goto IL_00E1;
						IL_0109:
						if (flag2)
						{
							list.Add(featureInfo);
							continue;
						}
						this.Log.DebugTag(2459338U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Illegal <Feature> upgrade specification in AppliedWebFeatures: {0}", new object[] { xmlNode.OuterXml }));
						continue;
						IL_00E1:
						this.Log.DebugTag(2459337U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Feature ID attribute must be specified in AppliedWebFeatures.", new object[0]));
						flag2 = false;
						goto IL_0109;
					}
				}
				return list;
			}
		}

		// Token: 0x17009B54 RID: 39764
		// (get) Token: 0x0601E383 RID: 123779 RVA: 0x00A76674 File Offset: 0x00A74874
		internal SPXmlConfiguration Parent
		{
			get
			{
				return this.m_xcParent;
			}
		}

		// Token: 0x17009B55 RID: 39765
		// (get) Token: 0x0601E384 RID: 123780 RVA: 0x00A7667C File Offset: 0x00A7487C
		internal SPLog Log
		{
			get
			{
				return this.m_xcParent.Log;
			}
		}

		// Token: 0x0601E385 RID: 123781 RVA: 0x00A76689 File Offset: 0x00A74889
		internal SPXmlWebTemplateConfiguration(SPXmlConfiguration xcParent, XmlNode xnWebTemplate)
		{
			this.m_xcParent = xcParent;
			this.m_xnWebTemplate = xnWebTemplate;
		}

		// Token: 0x0601E386 RID: 123782 RVA: 0x00A766A0 File Offset: 0x00A748A0
		internal bool SupportsLanguage(uint lcid)
		{
			string localeId = this.LocaleId;
			if (localeId == "*")
			{
				return true;
			}
			uint num = uint.Parse(localeId, NumberFormatInfo.InvariantInfo);
			return num == lcid;
		}

		// Token: 0x0601E387 RID: 123783 RVA: 0x00A766D8 File Offset: 0x00A748D8
		internal bool IsApplicable(SPWebTemplateSequence wtseq)
		{
			bool flag = false;
			if (wtseq.WebTemplate.ID == this.ID)
			{
				Version webTemplateVersion = wtseq.WebTemplateVersion;
				Version targetWebTemplateVersion = wtseq.TargetWebTemplateVersion;
				flag = this.FromProductVersion == webTemplateVersion.Major && this.ToSchemaVersion == targetWebTemplateVersion.Revision && this.BeginFromSchemaVersion <= webTemplateVersion.Revision && webTemplateVersion.Revision <= this.EndFromSchemaVersion;
				Version version = new Version(this.FromProductVersion, 0, 0, this.BeginFromSchemaVersion);
				Version version2 = new Version(3, 0, 0, this.EndFromSchemaVersion);
				if (flag)
				{
					this.Log.DebugTag(2459339U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Found matching upgrade WebTemplate XML for '{0}' at: '{1}'", new object[]
					{
						wtseq.WebTemplate.Name,
						this.Parent.FileName
					}));
					this.Log.DebugTag(2459340U, string.Format(CultureInfo.InvariantCulture, "Template upgrade:     ContentDB version of {0}: {1}", new object[]
					{
						wtseq.WebTemplate.Name,
						webTemplateVersion
					}));
					this.Log.DebugTag(2459341U, string.Format(CultureInfo.InvariantCulture, "Template upgrade:      onet.xml version of {0}: {1}", new object[]
					{
						wtseq.WebTemplate.Name,
						targetWebTemplateVersion
					}));
					this.Log.DebugTag(2459342U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: <WebTemplate> for {0} supports the range of versions from {1} to {2}.", new object[]
					{
						wtseq.WebTemplate.Name,
						version,
						version2
					}));
					this.LogWebTemplateTag();
				}
				else
				{
					this.Log.DebugTag(2459343U, string.Format(CultureInfo.InvariantCulture, "Template upgrade: Skipped upgrade WebTemplate XML for template '{0}' at: '{1}'.", new object[]
					{
						wtseq.WebTemplate.Name,
						this.Parent.FileName
					}));
					this.LogWebTemplateTag();
					if (this.FromProductVersion != webTemplateVersion.Major)
					{
						this.Log.DebugTag(2459344U, string.Format(CultureInfo.InvariantCulture, "Template upgrade:   FromProductVersion '{0}' does not match current database version '{1}' for template '{2}'.", new object[]
						{
							this.FromProductVersion,
							webTemplateVersion.Major,
							wtseq.WebTemplate.Name
						}));
					}
					else if (this.ToSchemaVersion != targetWebTemplateVersion.Revision)
					{
						this.Log.DebugTag(2459345U, string.Format(CultureInfo.InvariantCulture, "Template upgrade:   ToSchemaVersion '{0}' does not match onet.xml Revision tag '{1}' for template '{2}'.", new object[]
						{
							this.ToSchemaVersion,
							targetWebTemplateVersion.Revision,
							wtseq.WebTemplate.Name
						}));
					}
					else
					{
						this.Log.DebugTag(2459346U, string.Format(CultureInfo.InvariantCulture, "Template upgrade:   ContentDB version '{0}' for template '{1}' does not fall in range [{2},{3}].", new object[]
						{
							webTemplateVersion.Revision,
							wtseq.WebTemplate.Name,
							this.BeginFromSchemaVersion,
							this.EndFromSchemaVersion
						}));
					}
				}
			}
			return flag;
		}

		// Token: 0x0601E388 RID: 123784 RVA: 0x00A76A08 File Offset: 0x00A74C08
		internal void LogWebTemplateTag()
		{
			string text = "<WebTemplate";
			foreach (object obj in this.m_xnWebTemplate.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string text2 = text;
				text = string.Concat(new string[] { text2, " ", xmlAttribute.Name, "=\"", xmlAttribute.Value, "\"" });
			}
			text += " />";
			this.Log.DebugTag(2459347U, string.Format(CultureInfo.InvariantCulture, "Template upgrade:   Upgrade XML: {0}", new object[] { text }));
		}

		// Token: 0x040192B3 RID: 103091
		internal const string attrID = "ID";

		// Token: 0x040192B4 RID: 103092
		internal const string attrForce = "Force";

		// Token: 0x040192B5 RID: 103093
		internal const string attrLocaleId = "LocaleId";

		// Token: 0x040192B6 RID: 103094
		internal const string attrFromPath = "FromPath";

		// Token: 0x040192B7 RID: 103095
		internal const string attrToPath = "ToPath";

		// Token: 0x040192B8 RID: 103096
		internal const string attrFromProductVersion = "FromProductVersion";

		// Token: 0x040192B9 RID: 103097
		internal const string attrFromTemplateId = "FromTemplateId";

		// Token: 0x040192BA RID: 103098
		internal const string attrToFeatureId = "ToFeatureId";

		// Token: 0x040192BB RID: 103099
		internal const string attrRemoveSiteSecPvdr = "RemoveSiteExternalSecurityProvider";

		// Token: 0x040192BC RID: 103100
		internal const string attrToSchemaVersion = "ToSchemaVersion";

		// Token: 0x040192BD RID: 103101
		internal const string attrBeginFromSchemaVersion = "BeginFromSchemaVersion";

		// Token: 0x040192BE RID: 103102
		internal const string attrEndFromSchemaVersion = "EndFromSchemaVersion";

		// Token: 0x040192BF RID: 103103
		internal const string attrFromUrl = "FromUrl";

		// Token: 0x040192C0 RID: 103104
		internal const string attrToUrl = "ToUrl";

		// Token: 0x040192C1 RID: 103105
		private SPXmlConfiguration m_xcParent;

		// Token: 0x040192C2 RID: 103106
		private XmlNode m_xnWebTemplate;

		// Token: 0x020030B0 RID: 12464
		internal class ListMappingInfo
		{
			// Token: 0x040192C3 RID: 103107
			public int FromTemplateId;

			// Token: 0x040192C4 RID: 103108
			public Guid ToFeatureId;
		}

		// Token: 0x020030B1 RID: 12465
		internal class FeatureInfo
		{
			// Token: 0x040192C5 RID: 103109
			public Guid Id;

			// Token: 0x040192C6 RID: 103110
			public bool Force;
		}

		// Token: 0x020030B2 RID: 12466
		internal class UrlColumnInfo
		{
			// Token: 0x040192C7 RID: 103111
			public string FromUrl;

			// Token: 0x040192C8 RID: 103112
			public string ToUrl;
		}
	}
}
