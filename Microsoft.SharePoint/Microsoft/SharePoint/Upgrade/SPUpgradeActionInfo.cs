using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030A6 RID: 12454
	public class SPUpgradeActionInfo
	{
		// Token: 0x0601E250 RID: 123472 RVA: 0x00A6C8FC File Offset: 0x00A6AAFC
		public SPUpgradeActionInfo()
		{
			this.m_Name = null;
			this.m_ID = null;
			this.m_BaseType = SPUpgradeActionBaseType.Invalid;
			this.m_TargetObjectType = null;
			this.m_ParentType = null;
			this.m_BeginVersion = null;
			this.m_EndVersion = null;
			this.m_TargetVersion = null;
			this.m_BackwardsCompatibleSchemaVersion = null;
			this.m_CompatibilityLevel = 0;
		}

		// Token: 0x17009AED RID: 39661
		// (get) Token: 0x0601E251 RID: 123473 RVA: 0x00A6C955 File Offset: 0x00A6AB55
		// (set) Token: 0x0601E252 RID: 123474 RVA: 0x00A6C95D File Offset: 0x00A6AB5D
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17009AEE RID: 39662
		// (get) Token: 0x0601E253 RID: 123475 RVA: 0x00A6C966 File Offset: 0x00A6AB66
		// (set) Token: 0x0601E254 RID: 123476 RVA: 0x00A6C96E File Offset: 0x00A6AB6E
		public string ID
		{
			get
			{
				return this.m_ID;
			}
			set
			{
				this.m_ID = value;
			}
		}

		// Token: 0x17009AEF RID: 39663
		// (get) Token: 0x0601E255 RID: 123477 RVA: 0x00A6C977 File Offset: 0x00A6AB77
		// (set) Token: 0x0601E256 RID: 123478 RVA: 0x00A6C97F File Offset: 0x00A6AB7F
		public SPUpgradeActionBaseType BaseType
		{
			get
			{
				return this.m_BaseType;
			}
			set
			{
				this.m_BaseType = value;
			}
		}

		// Token: 0x17009AF0 RID: 39664
		// (get) Token: 0x0601E257 RID: 123479 RVA: 0x00A6C988 File Offset: 0x00A6AB88
		// (set) Token: 0x0601E258 RID: 123480 RVA: 0x00A6C990 File Offset: 0x00A6AB90
		public string ParentType
		{
			get
			{
				return this.m_ParentType;
			}
			set
			{
				this.m_ParentType = value;
			}
		}

		// Token: 0x17009AF1 RID: 39665
		// (get) Token: 0x0601E259 RID: 123481 RVA: 0x00A6C999 File Offset: 0x00A6AB99
		// (set) Token: 0x0601E25A RID: 123482 RVA: 0x00A6C9A1 File Offset: 0x00A6ABA1
		public string TargetObjectType
		{
			get
			{
				return this.m_TargetObjectType;
			}
			set
			{
				this.m_TargetObjectType = value;
			}
		}

		// Token: 0x17009AF2 RID: 39666
		// (get) Token: 0x0601E25B RID: 123483 RVA: 0x00A6C9AA File Offset: 0x00A6ABAA
		// (set) Token: 0x0601E25C RID: 123484 RVA: 0x00A6C9B2 File Offset: 0x00A6ABB2
		public Version BeginVersion
		{
			get
			{
				return this.m_BeginVersion;
			}
			set
			{
				this.m_BeginVersion = value;
			}
		}

		// Token: 0x17009AF3 RID: 39667
		// (get) Token: 0x0601E25D RID: 123485 RVA: 0x00A6C9BB File Offset: 0x00A6ABBB
		// (set) Token: 0x0601E25E RID: 123486 RVA: 0x00A6C9C3 File Offset: 0x00A6ABC3
		public Version EndVersion
		{
			get
			{
				return this.m_EndVersion;
			}
			set
			{
				this.m_EndVersion = value;
			}
		}

		// Token: 0x17009AF4 RID: 39668
		// (get) Token: 0x0601E25F RID: 123487 RVA: 0x00A6C9CC File Offset: 0x00A6ABCC
		// (set) Token: 0x0601E260 RID: 123488 RVA: 0x00A6C9D4 File Offset: 0x00A6ABD4
		public Version TargetVersion
		{
			get
			{
				return this.m_TargetVersion;
			}
			set
			{
				this.m_TargetVersion = value;
			}
		}

		// Token: 0x17009AF5 RID: 39669
		// (get) Token: 0x0601E261 RID: 123489 RVA: 0x00A6C9DD File Offset: 0x00A6ABDD
		// (set) Token: 0x0601E262 RID: 123490 RVA: 0x00A6C9E5 File Offset: 0x00A6ABE5
		public Version BackwardsCompatibleSchemaVersion
		{
			get
			{
				return this.m_BackwardsCompatibleSchemaVersion;
			}
			set
			{
				this.m_BackwardsCompatibleSchemaVersion = value;
			}
		}

		// Token: 0x17009AF6 RID: 39670
		// (get) Token: 0x0601E263 RID: 123491 RVA: 0x00A6C9EE File Offset: 0x00A6ABEE
		// (set) Token: 0x0601E264 RID: 123492 RVA: 0x00A6C9F6 File Offset: 0x00A6ABF6
		public int CompatibilityLevel
		{
			get
			{
				return this.m_CompatibilityLevel;
			}
			set
			{
				this.m_CompatibilityLevel = value;
			}
		}

		// Token: 0x0601E265 RID: 123493 RVA: 0x00A6CA00 File Offset: 0x00A6AC00
		internal static IEnumerable<SPUpgradeActionInfo> ListKnownUpgradeActions()
		{
			SPChunkedArrayList<SPUpgradeActionInfo> spchunkedArrayList = new SPChunkedArrayList<SPUpgradeActionInfo>(100);
			SPUpgradeActionInfo.ListKnownSPActions(ref spchunkedArrayList);
			SPUpgradeActionInfo.ListKnownTemplateUpgradeActions(ref spchunkedArrayList);
			SPUpgradeActionInfo.ListKnownFeatureUpgradeActions(ref spchunkedArrayList);
			return spchunkedArrayList;
		}

		// Token: 0x0601E266 RID: 123494 RVA: 0x00A6CA2C File Offset: 0x00A6AC2C
		internal static SPUpgradeActionInfo FillFromSPSequence(SPSequence seq)
		{
			SPUpgradeActionInfo spupgradeActionInfo = new SPUpgradeActionInfo();
			spupgradeActionInfo.Name = seq.Type.ToString();
			spupgradeActionInfo.ID = seq.Id.ToString();
			spupgradeActionInfo.BaseType = SPUpgradeActionBaseType.SPSequence;
			spupgradeActionInfo.TargetObjectType = seq.ObjectType.ToString();
			if (seq is ISchemaVersioned)
			{
				TargetSchemaVersionAttribute targetSchemaVersionAttribute = null;
				try
				{
					targetSchemaVersionAttribute = SPUtility.GetAttribute(seq.GetType(), typeof(TargetSchemaVersionAttribute), true) as TargetSchemaVersionAttribute;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1979526U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error inspecting schema version attribute for sequence {0} while listing known upgrade actions. {1}", new object[]
					{
						spupgradeActionInfo.Name,
						ex.ToString()
					}));
				}
				if (targetSchemaVersionAttribute != null)
				{
					spupgradeActionInfo.BeginVersion = (spupgradeActionInfo.EndVersion = (spupgradeActionInfo.TargetVersion = targetSchemaVersionAttribute.TargetSchemaVersion));
				}
				if (seq is ICompatibleSchemaVersioned)
				{
					BackwardsCompatibleSchemaVersionAttribute backwardsCompatibleSchemaVersionAttribute = null;
					try
					{
						backwardsCompatibleSchemaVersionAttribute = SPUtility.GetAttribute(seq.GetType(), typeof(BackwardsCompatibleSchemaVersionAttribute), true) as BackwardsCompatibleSchemaVersionAttribute;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1979527U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error inspecting backwards compatible schema version attribute for sequence {0} while listing known upgrade actions. {1}", new object[]
						{
							spupgradeActionInfo.Name,
							ex2.ToString()
						}));
					}
					spupgradeActionInfo.BackwardsCompatibleSchemaVersion = backwardsCompatibleSchemaVersionAttribute.BackwardsCompatibleSchemaVersion;
				}
			}
			spupgradeActionInfo.CompatibilityLevel = 15;
			return spupgradeActionInfo;
		}

		// Token: 0x0601E267 RID: 123495 RVA: 0x00A6CBB0 File Offset: 0x00A6ADB0
		internal static SPUpgradeActionInfo FillFromSPAction(SPSequence seq, SPAction action)
		{
			SPUpgradeActionInfo spupgradeActionInfo = SPUpgradeActionInfo.FillFromSPSequence(seq);
			return new SPUpgradeActionInfo
			{
				Name = action.Type.ToString(),
				ID = spupgradeActionInfo.ID,
				BaseType = SPUpgradeActionBaseType.SPAction,
				ParentType = spupgradeActionInfo.Name,
				TargetObjectType = spupgradeActionInfo.TargetObjectType,
				BeginVersion = action.TargetSchemaVersion,
				EndVersion = action.TargetSchemaVersion,
				TargetVersion = spupgradeActionInfo.TargetVersion,
				BackwardsCompatibleSchemaVersion = null,
				CompatibilityLevel = 15
			};
		}

		// Token: 0x0601E268 RID: 123496 RVA: 0x00A6CC3C File Offset: 0x00A6AE3C
		private static void ListKnownSPActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions)
		{
			SPUpgradeSession spupgradeSession = new SPUpgradeSession();
			Dictionary<SPSequence, List<SPAction>> knownUpgradeActionsDict = spupgradeSession.GetKnownUpgradeActionsDict();
			foreach (KeyValuePair<SPSequence, List<SPAction>> keyValuePair in knownUpgradeActionsDict)
			{
				SPSequence key = keyValuePair.Key;
				List<SPAction> value = keyValuePair.Value;
				SPUpgradeActionInfo spupgradeActionInfo = SPUpgradeActionInfo.FillFromSPSequence(key);
				upgradeActions.Append(spupgradeActionInfo);
				if (value != null)
				{
					foreach (SPAction spaction in value)
					{
						SPUpgradeActionInfo spupgradeActionInfo2 = SPUpgradeActionInfo.FillFromSPAction(key, spaction);
						upgradeActions.Append(spupgradeActionInfo2);
					}
				}
			}
		}

		// Token: 0x0601E269 RID: 123497 RVA: 0x00A6CD04 File Offset: 0x00A6AF04
		internal static SPUpgradeActionInfo FillFromTemplateAction(SPXmlWebTemplateConfiguration wtc, int cl)
		{
			SPUpgradeActionInfo spupgradeActionInfo = new SPUpgradeActionInfo();
			Dictionary<int, string> webTemplateNameDict = SPWebTemplateCollection.GetWebTemplateNameDict();
			string text = null;
			if (!webTemplateNameDict.TryGetValue(wtc.ID, out text))
			{
				text = wtc.ID.ToString(CultureInfo.InvariantCulture);
			}
			spupgradeActionInfo.Name = text;
			spupgradeActionInfo.ID = wtc.ID.ToString(CultureInfo.InvariantCulture);
			spupgradeActionInfo.BaseType = SPUpgradeActionBaseType.Template;
			spupgradeActionInfo.TargetObjectType = "Microsoft.SharePoint.SPWebTemplate";
			spupgradeActionInfo.BeginVersion = new Version(wtc.FromProductVersion, 0, 0, wtc.BeginFromSchemaVersion);
			spupgradeActionInfo.EndVersion = new Version(cl, 0, 0, wtc.EndFromSchemaVersion);
			spupgradeActionInfo.TargetVersion = new Version(cl, 0, 0, wtc.ToSchemaVersion);
			spupgradeActionInfo.BackwardsCompatibleSchemaVersion = null;
			spupgradeActionInfo.CompatibilityLevel = cl;
			return spupgradeActionInfo;
		}

		// Token: 0x0601E26A RID: 123498 RVA: 0x00A6CDC8 File Offset: 0x00A6AFC8
		private static void ListKnownTemplateUpgradeActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions)
		{
			foreach (int num in SPUpgradeActionInfo.s_CompatibilityLevels)
			{
				SPXmlConfigurationManager instanceByCompatibilityLevel = SPXmlConfigurationManager.GetInstanceByCompatibilityLevel(num);
				List<SPXmlConfiguration> list = instanceByCompatibilityLevel.SelectXmlConfigurations(SPXmlConfiguration.WebTemplateUpgradeXPath);
				foreach (SPXmlConfiguration spxmlConfiguration in list)
				{
					XmlNodeList xmlNodeList = spxmlConfiguration.DocumentElement.SelectNodes(SPXmlConfiguration.WebTemplateUpgradeXPath, SPXmlConfiguration.XmlNamespaceManager);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						SPXmlWebTemplateConfiguration spxmlWebTemplateConfiguration = new SPXmlWebTemplateConfiguration(spxmlConfiguration, xmlNode);
						SPUpgradeActionInfo spupgradeActionInfo = SPUpgradeActionInfo.FillFromTemplateAction(spxmlWebTemplateConfiguration, num);
						upgradeActions.Append(spupgradeActionInfo);
					}
				}
			}
		}

		// Token: 0x0601E26B RID: 123499 RVA: 0x00A6CEE0 File Offset: 0x00A6B0E0
		internal static SPUpgradeActionInfo FillFromFeatureAction(SPFeatureUpgradeAction fua)
		{
			SPUpgradeActionInfo spupgradeActionInfo = new SPUpgradeActionInfo();
			SPFeatureDefinition featureDefinition = fua.FeatureDefinition;
			spupgradeActionInfo.Name = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[] { featureDefinition.DisplayName, fua.ActionName });
			spupgradeActionInfo.ID = featureDefinition.FeatureId.ToString();
			spupgradeActionInfo.BaseType = SPUpgradeActionBaseType.Feature;
			spupgradeActionInfo.TargetObjectType = "Microsoft.SharePoint.SPFeature";
			spupgradeActionInfo.BeginVersion = fua.VersionRange.BeginVersion;
			spupgradeActionInfo.EndVersion = fua.VersionRange.EndVersion;
			spupgradeActionInfo.TargetVersion = featureDefinition.Version;
			spupgradeActionInfo.BackwardsCompatibleSchemaVersion = null;
			spupgradeActionInfo.CompatibilityLevel = featureDefinition.CompatibilityLevel;
			return spupgradeActionInfo;
		}

		// Token: 0x0601E26C RID: 123500 RVA: 0x00A6CF98 File Offset: 0x00A6B198
		internal static SPUpgradeActionInfo FillFromFeatureDefinition(SPFeatureDefinition fd)
		{
			return new SPUpgradeActionInfo
			{
				Name = fd.DisplayName,
				ID = fd.FeatureId.ToString(),
				BaseType = SPUpgradeActionBaseType.Feature,
				TargetObjectType = "Microsoft.SharePoint.SPFeature",
				BeginVersion = null,
				EndVersion = fd.Version,
				TargetVersion = fd.Version,
				BackwardsCompatibleSchemaVersion = null,
				CompatibilityLevel = fd.CompatibilityLevel
			};
		}

		// Token: 0x0601E26D RID: 123501 RVA: 0x00A6D018 File Offset: 0x00A6B218
		private static void ListKnownFeatureUpgradeActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions)
		{
			foreach (SPFeatureDefinition spfeatureDefinition in SPFarm.Local.FeatureDefinitions)
			{
				try
				{
					foreach (SPFeatureUpgradeAction spfeatureUpgradeAction in spfeatureDefinition.UpgradeActions)
					{
						SPUpgradeActionInfo spupgradeActionInfo = SPUpgradeActionInfo.FillFromFeatureAction(spfeatureUpgradeAction);
						upgradeActions.Append(spupgradeActionInfo);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1979529U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error evaluating upgrade actions for feature {0} while listing known upgrade actions. {1}", new object[]
					{
						spfeatureDefinition.FeatureId,
						ex.ToString()
					}));
				}
			}
		}

		// Token: 0x04019251 RID: 102993
		private string m_Name;

		// Token: 0x04019252 RID: 102994
		private string m_ID;

		// Token: 0x04019253 RID: 102995
		private SPUpgradeActionBaseType m_BaseType;

		// Token: 0x04019254 RID: 102996
		private string m_TargetObjectType;

		// Token: 0x04019255 RID: 102997
		private string m_ParentType;

		// Token: 0x04019256 RID: 102998
		private Version m_BeginVersion;

		// Token: 0x04019257 RID: 102999
		private Version m_EndVersion;

		// Token: 0x04019258 RID: 103000
		private Version m_TargetVersion;

		// Token: 0x04019259 RID: 103001
		private Version m_BackwardsCompatibleSchemaVersion;

		// Token: 0x0401925A RID: 103002
		private int m_CompatibilityLevel;

		// Token: 0x0401925B RID: 103003
		private static List<int> s_CompatibilityLevels = new List<int> { 14, 15 };
	}
}
