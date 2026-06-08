using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

public class SPUpgradeActionInfo
{
	private string m_Name;

	private string m_ID;

	private SPUpgradeActionBaseType m_BaseType;

	private string m_TargetObjectType;

	private string m_ParentType;

	private Version m_BeginVersion;

	private Version m_EndVersion;

	private Version m_TargetVersion;

	private Version m_BackwardsCompatibleSchemaVersion;

	private int m_CompatibilityLevel;

	private static List<int> s_CompatibilityLevels = new List<int> { 14, 15 };

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public string ID
	{
		get
		{
			return m_ID;
		}
		set
		{
			m_ID = value;
		}
	}

	public SPUpgradeActionBaseType BaseType
	{
		get
		{
			return m_BaseType;
		}
		set
		{
			m_BaseType = value;
		}
	}

	public string ParentType
	{
		get
		{
			return m_ParentType;
		}
		set
		{
			m_ParentType = value;
		}
	}

	public string TargetObjectType
	{
		get
		{
			return m_TargetObjectType;
		}
		set
		{
			m_TargetObjectType = value;
		}
	}

	public Version BeginVersion
	{
		get
		{
			return m_BeginVersion;
		}
		set
		{
			m_BeginVersion = value;
		}
	}

	public Version EndVersion
	{
		get
		{
			return m_EndVersion;
		}
		set
		{
			m_EndVersion = value;
		}
	}

	public Version TargetVersion
	{
		get
		{
			return m_TargetVersion;
		}
		set
		{
			m_TargetVersion = value;
		}
	}

	public Version BackwardsCompatibleSchemaVersion
	{
		get
		{
			return m_BackwardsCompatibleSchemaVersion;
		}
		set
		{
			m_BackwardsCompatibleSchemaVersion = value;
		}
	}

	public int CompatibilityLevel
	{
		get
		{
			return m_CompatibilityLevel;
		}
		set
		{
			m_CompatibilityLevel = value;
		}
	}

	public SPUpgradeActionInfo()
	{
		m_Name = null;
		m_ID = null;
		m_BaseType = SPUpgradeActionBaseType.Invalid;
		m_TargetObjectType = null;
		m_ParentType = null;
		m_BeginVersion = null;
		m_EndVersion = null;
		m_TargetVersion = null;
		m_BackwardsCompatibleSchemaVersion = null;
		m_CompatibilityLevel = 0;
	}

	internal static IEnumerable<SPUpgradeActionInfo> ListKnownUpgradeActions()
	{
		SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions = new SPChunkedArrayList<SPUpgradeActionInfo>(100);
		ListKnownSPActions(ref upgradeActions);
		ListKnownTemplateUpgradeActions(ref upgradeActions);
		ListKnownFeatureUpgradeActions(ref upgradeActions);
		return upgradeActions;
	}

	internal static SPUpgradeActionInfo FillFromSPSequence(SPSequence seq)
	{
		SPUpgradeActionInfo sPUpgradeActionInfo = new SPUpgradeActionInfo();
		sPUpgradeActionInfo.Name = seq.Type.ToString();
		sPUpgradeActionInfo.ID = seq.Id.ToString();
		sPUpgradeActionInfo.BaseType = SPUpgradeActionBaseType.SPSequence;
		sPUpgradeActionInfo.TargetObjectType = seq.ObjectType.ToString();
		if (seq is ISchemaVersioned)
		{
			TargetSchemaVersionAttribute targetSchemaVersionAttribute = null;
			try
			{
				targetSchemaVersionAttribute = SPUtility.GetAttribute(seq.GetType(), typeof(TargetSchemaVersionAttribute), bRequired: true) as TargetSchemaVersionAttribute;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1979526u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error inspecting schema version attribute for sequence {0} while listing known upgrade actions. {1}", new object[2]
				{
					sPUpgradeActionInfo.Name,
					ex.ToString()
				}));
			}
			if (targetSchemaVersionAttribute != null)
			{
				Version version = (sPUpgradeActionInfo.TargetVersion = targetSchemaVersionAttribute.TargetSchemaVersion);
				Version beginVersion = (sPUpgradeActionInfo.EndVersion = version);
				sPUpgradeActionInfo.BeginVersion = beginVersion;
			}
			if (seq is ICompatibleSchemaVersioned)
			{
				BackwardsCompatibleSchemaVersionAttribute backwardsCompatibleSchemaVersionAttribute = null;
				try
				{
					backwardsCompatibleSchemaVersionAttribute = SPUtility.GetAttribute(seq.GetType(), typeof(BackwardsCompatibleSchemaVersionAttribute), bRequired: true) as BackwardsCompatibleSchemaVersionAttribute;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1979527u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error inspecting backwards compatible schema version attribute for sequence {0} while listing known upgrade actions. {1}", new object[2]
					{
						sPUpgradeActionInfo.Name,
						ex2.ToString()
					}));
				}
				sPUpgradeActionInfo.BackwardsCompatibleSchemaVersion = backwardsCompatibleSchemaVersionAttribute.BackwardsCompatibleSchemaVersion;
			}
		}
		sPUpgradeActionInfo.CompatibilityLevel = 15;
		return sPUpgradeActionInfo;
	}

	internal static SPUpgradeActionInfo FillFromSPAction(SPSequence seq, SPAction action)
	{
		SPUpgradeActionInfo sPUpgradeActionInfo = FillFromSPSequence(seq);
		SPUpgradeActionInfo sPUpgradeActionInfo2 = new SPUpgradeActionInfo();
		sPUpgradeActionInfo2.Name = action.Type.ToString();
		sPUpgradeActionInfo2.ID = sPUpgradeActionInfo.ID;
		sPUpgradeActionInfo2.BaseType = SPUpgradeActionBaseType.SPAction;
		sPUpgradeActionInfo2.ParentType = sPUpgradeActionInfo.Name;
		sPUpgradeActionInfo2.TargetObjectType = sPUpgradeActionInfo.TargetObjectType;
		sPUpgradeActionInfo2.BeginVersion = action.TargetSchemaVersion;
		sPUpgradeActionInfo2.EndVersion = action.TargetSchemaVersion;
		sPUpgradeActionInfo2.TargetVersion = sPUpgradeActionInfo.TargetVersion;
		sPUpgradeActionInfo2.BackwardsCompatibleSchemaVersion = null;
		sPUpgradeActionInfo2.CompatibilityLevel = 15;
		return sPUpgradeActionInfo2;
	}

	private static void ListKnownSPActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions)
	{
		SPUpgradeSession sPUpgradeSession = new SPUpgradeSession();
		Dictionary<SPSequence, List<SPAction>> knownUpgradeActionsDict = sPUpgradeSession.GetKnownUpgradeActionsDict();
		foreach (KeyValuePair<SPSequence, List<SPAction>> item in knownUpgradeActionsDict)
		{
			SPSequence key = item.Key;
			List<SPAction> value = item.Value;
			SPUpgradeActionInfo value2 = FillFromSPSequence(key);
			upgradeActions.Append(value2);
			if (value == null)
			{
				continue;
			}
			foreach (SPAction item2 in value)
			{
				SPUpgradeActionInfo value3 = FillFromSPAction(key, item2);
				upgradeActions.Append(value3);
			}
		}
	}

	internal static SPUpgradeActionInfo FillFromTemplateAction(SPXmlWebTemplateConfiguration wtc, int cl)
	{
		SPUpgradeActionInfo sPUpgradeActionInfo = new SPUpgradeActionInfo();
		Dictionary<int, string> webTemplateNameDict = SPWebTemplateCollection.GetWebTemplateNameDict();
		string value = null;
		if (!webTemplateNameDict.TryGetValue(wtc.ID, out value))
		{
			value = wtc.ID.ToString(CultureInfo.InvariantCulture);
		}
		sPUpgradeActionInfo.Name = value;
		sPUpgradeActionInfo.ID = wtc.ID.ToString(CultureInfo.InvariantCulture);
		sPUpgradeActionInfo.BaseType = SPUpgradeActionBaseType.Template;
		sPUpgradeActionInfo.TargetObjectType = "Microsoft.SharePoint.SPWebTemplate";
		sPUpgradeActionInfo.BeginVersion = new Version(wtc.FromProductVersion, 0, 0, wtc.BeginFromSchemaVersion);
		sPUpgradeActionInfo.EndVersion = new Version(cl, 0, 0, wtc.EndFromSchemaVersion);
		sPUpgradeActionInfo.TargetVersion = new Version(cl, 0, 0, wtc.ToSchemaVersion);
		sPUpgradeActionInfo.BackwardsCompatibleSchemaVersion = null;
		sPUpgradeActionInfo.CompatibilityLevel = cl;
		return sPUpgradeActionInfo;
	}

	private static void ListKnownTemplateUpgradeActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions)
	{
		foreach (int s_CompatibilityLevel in s_CompatibilityLevels)
		{
			SPXmlConfigurationManager instanceByCompatibilityLevel = SPXmlConfigurationManager.GetInstanceByCompatibilityLevel(s_CompatibilityLevel);
			List<SPXmlConfiguration> list = instanceByCompatibilityLevel.SelectXmlConfigurations(SPXmlConfiguration.WebTemplateUpgradeXPath);
			foreach (SPXmlConfiguration item in list)
			{
				XmlNodeList xmlNodeList = item.DocumentElement.SelectNodes(SPXmlConfiguration.WebTemplateUpgradeXPath, SPXmlConfiguration.XmlNamespaceManager);
				foreach (XmlNode item2 in xmlNodeList)
				{
					SPXmlWebTemplateConfiguration wtc = new SPXmlWebTemplateConfiguration(item, item2);
					SPUpgradeActionInfo value = FillFromTemplateAction(wtc, s_CompatibilityLevel);
					upgradeActions.Append(value);
				}
			}
		}
	}

	internal static SPUpgradeActionInfo FillFromFeatureAction(SPFeatureUpgradeAction fua)
	{
		SPUpgradeActionInfo sPUpgradeActionInfo = new SPUpgradeActionInfo();
		SPFeatureDefinition featureDefinition = fua.FeatureDefinition;
		sPUpgradeActionInfo.Name = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { featureDefinition.DisplayName, fua.ActionName });
		sPUpgradeActionInfo.ID = featureDefinition.FeatureId.ToString();
		sPUpgradeActionInfo.BaseType = SPUpgradeActionBaseType.Feature;
		sPUpgradeActionInfo.TargetObjectType = "Microsoft.SharePoint.SPFeature";
		sPUpgradeActionInfo.BeginVersion = fua.VersionRange.BeginVersion;
		sPUpgradeActionInfo.EndVersion = fua.VersionRange.EndVersion;
		sPUpgradeActionInfo.TargetVersion = featureDefinition.Version;
		sPUpgradeActionInfo.BackwardsCompatibleSchemaVersion = null;
		sPUpgradeActionInfo.CompatibilityLevel = featureDefinition.CompatibilityLevel;
		return sPUpgradeActionInfo;
	}

	internal static SPUpgradeActionInfo FillFromFeatureDefinition(SPFeatureDefinition fd)
	{
		SPUpgradeActionInfo sPUpgradeActionInfo = new SPUpgradeActionInfo();
		sPUpgradeActionInfo.Name = fd.DisplayName;
		sPUpgradeActionInfo.ID = fd.FeatureId.ToString();
		sPUpgradeActionInfo.BaseType = SPUpgradeActionBaseType.Feature;
		sPUpgradeActionInfo.TargetObjectType = "Microsoft.SharePoint.SPFeature";
		sPUpgradeActionInfo.BeginVersion = null;
		sPUpgradeActionInfo.EndVersion = fd.Version;
		sPUpgradeActionInfo.TargetVersion = fd.Version;
		sPUpgradeActionInfo.BackwardsCompatibleSchemaVersion = null;
		sPUpgradeActionInfo.CompatibilityLevel = fd.CompatibilityLevel;
		return sPUpgradeActionInfo;
	}

	private static void ListKnownFeatureUpgradeActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions)
	{
		foreach (SPFeatureDefinition featureDefinition in SPFarm.Local.FeatureDefinitions)
		{
			try
			{
				foreach (SPFeatureUpgradeAction upgradeAction in featureDefinition.UpgradeActions)
				{
					SPUpgradeActionInfo value = FillFromFeatureAction(upgradeAction);
					upgradeActions.Append(value);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1979529u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error evaluating upgrade actions for feature {0} while listing known upgrade actions. {1}", new object[2]
				{
					featureDefinition.FeatureId,
					ex.ToString()
				}));
			}
		}
	}
}
