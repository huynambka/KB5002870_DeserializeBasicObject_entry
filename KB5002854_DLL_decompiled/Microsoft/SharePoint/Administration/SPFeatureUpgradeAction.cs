using System;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPFeatureUpgradeAction
{
	private SPVersionRange m_versionRange;

	private XmlNode m_xnActionDef;

	private SPFeatureDefinition m_featdef;

	private XmlNamespaceManager m_nsmgr;

	private SPFeatureUpgradeActionsDefinition m_upgradeActionsDef;

	private int m_actionId;

	internal virtual string ActionName => XmlDefinition.Name;

	internal SPFeatureUpgradeActionsDefinition UpgradeActionsDefinition
	{
		get
		{
			return m_upgradeActionsDef;
		}
		set
		{
			m_upgradeActionsDef = value;
			m_featdef = m_upgradeActionsDef.FeatureDefinition;
		}
	}

	internal SPVersionRange VersionRange
	{
		get
		{
			return m_versionRange;
		}
		set
		{
			m_versionRange = value;
		}
	}

	internal XmlNode XmlDefinition
	{
		get
		{
			return m_xnActionDef;
		}
		set
		{
			m_xnActionDef = value;
		}
	}

	internal SPFeatureDefinition FeatureDefinition => m_featdef;

	protected XmlNamespaceManager NamespaceManager
	{
		get
		{
			EnsureNamespaceManager();
			return m_nsmgr;
		}
	}

	internal int ActionId
	{
		get
		{
			return m_actionId;
		}
		set
		{
			m_actionId = value;
		}
	}

	protected static string WssPrefix => SPFeatureDefinition.WssPrefix;

	internal bool SkipForGhostedViews
	{
		get
		{
			if (m_xnActionDef != null)
			{
				return string.CompareOrdinal(SPUtility.XmlGetAttrVal(m_xnActionDef, "MayExcludeGhostedViews"), bool.TrueString) == 0;
			}
			return false;
		}
	}

	protected string GetRootAttrVal(string attrName)
	{
		return SPUtility.XmlGetAttrVal(XmlDefinition, attrName);
	}

	internal virtual void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
	}

	internal virtual void Validate()
	{
		bool flag = false;
		Type type = GetType();
		SPFeatureDefinition featureDefinition = FeatureDefinition;
		SPFeatureScope scope = FeatureDefinition.Scope;
		if (!(type == typeof(SPCustomFeatureUpgradeAction)) && !(type == typeof(SPApplyElementManifestsUpgradeAction)) && (type == typeof(SPMapFileUpgradeAction) || type == typeof(SPAddContentTypeFieldUpgradeAction)) && scope != SPFeatureScope.Site && scope != SPFeatureScope.Web)
		{
			string name = m_xnActionDef.Name;
			string text = scope.ToString();
			ULS.SendTraceTag(963014455u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Upgrade Action '{0}' in {1}, has invalid scope '{2}'.", name, featureDefinition.NameAndIdString, text);
			throw new InvalidOperationException(SPResource.GetString("InvalidFeatureUpgradeActionScope", name, text));
		}
	}

	private void EnsureNamespaceManager()
	{
		if (m_nsmgr == null)
		{
			XmlNameTable nameTable = new NameTable();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
			xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
			m_nsmgr = xmlNamespaceManager;
		}
	}
}
