using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPFeatureUpgradeActionsDefinition
{
	internal const string m_tagApplyElementManifests = "ApplyElementManifests";

	internal const string m_tagVersionRange = "VersionRange";

	private bool m_receiverInitialized;

	private string m_receiverAssembly;

	private string m_receiverClass;

	private SPFeatureDefinition m_featdef;

	private XmlNode m_xnUpgradeActionsDef;

	private int m_uniqueId;

	private IList<SPFeatureUpgradeAction> m_upgradeActions;

	private static IDictionary<string, Type> s_dictActionTypes;

	internal static IDictionary<string, Type> ActionTypesDict
	{
		get
		{
			EnsureActionTypeDict();
			return s_dictActionTypes;
		}
	}

	internal SPFeatureDefinition FeatureDefinition => m_featdef;

	internal string ReceiverAssembly
	{
		get
		{
			EnsureReceiver();
			return m_receiverAssembly;
		}
	}

	internal string ReceiverClass
	{
		get
		{
			EnsureReceiver();
			return m_receiverClass;
		}
	}

	internal SPFeatureUpgradeActionsDefinition(SPFeatureDefinition featdef, XmlNode xnUpgradeActionsDef)
	{
		if (null == featdef)
		{
			throw new ArgumentNullException("featdef");
		}
		m_featdef = featdef;
		m_xnUpgradeActionsDef = xnUpgradeActionsDef;
	}

	private void EnsureReceiver()
	{
		if (!m_receiverInitialized)
		{
			if (m_xnUpgradeActionsDef != null)
			{
				m_receiverAssembly = SPUtility.XmlGetAttrVal(m_xnUpgradeActionsDef, "ReceiverAssembly");
				m_receiverClass = SPUtility.XmlGetAttrVal(m_xnUpgradeActionsDef, "ReceiverClass");
			}
			if (null == m_receiverAssembly != (null == m_receiverClass))
			{
				throw new ArgumentException(SPResource.GetString("FeatureCreateUpgradeReceiverFailed", m_receiverAssembly, m_receiverClass, FeatureDefinition.DisplayName, FeatureDefinition.FeatureId));
			}
			if (m_receiverAssembly == null)
			{
				m_receiverAssembly = FeatureDefinition.ReceiverAssembly;
				m_receiverClass = FeatureDefinition.ReceiverClass;
			}
			m_receiverInitialized = true;
		}
	}

	internal IList<SPFeatureUpgradeAction> GetUpgradeActions(bool fForce)
	{
		IList<SPFeatureUpgradeAction> list = null;
		if (m_upgradeActions == null)
		{
			list = new List<SPFeatureUpgradeAction>();
			if (m_xnUpgradeActionsDef != null)
			{
				foreach (XmlNode item in m_xnUpgradeActionsDef)
				{
					if (item.NodeType == XmlNodeType.Comment)
					{
						continue;
					}
					if ("VersionRange" == item.Name)
					{
						SPVersionRange versionRange = new SPVersionRange(item);
						foreach (XmlNode item2 in item)
						{
							SPFeatureUpgradeAction sPFeatureUpgradeAction = CreateAndValidateAction(item2, versionRange, fForce);
							if (sPFeatureUpgradeAction != null)
							{
								list.Add(sPFeatureUpgradeAction);
							}
						}
					}
					else
					{
						SPFeatureUpgradeAction sPFeatureUpgradeAction = CreateAndValidateAction(item, null, fForce);
						if (sPFeatureUpgradeAction != null)
						{
							list.Add(sPFeatureUpgradeAction);
						}
					}
				}
			}
		}
		m_upgradeActions = list;
		return m_upgradeActions;
	}

	private SPFeatureUpgradeAction CreateAndValidateAction(XmlNode xnActionDef, SPVersionRange versionRange, bool fForce)
	{
		SPFeatureUpgradeAction sPFeatureUpgradeAction = null;
		try
		{
			sPFeatureUpgradeAction = CreateAppropriateActionType(xnActionDef, versionRange);
			sPFeatureUpgradeAction?.Validate();
		}
		catch (Exception ex)
		{
			string text;
			try
			{
				text = ((sPFeatureUpgradeAction == null) ? xnActionDef.Name : sPFeatureUpgradeAction.ActionName);
			}
			catch
			{
				text = "Unknown";
			}
			ULS.SendTraceTag(963014248u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature upgrade action '{0}' for {1} threw an exception during creation and validation of the action: {2}", new object[3] { text, FeatureDefinition.NameAndIdString, ex.Message }));
			if (!fForce)
			{
				throw;
			}
		}
		return sPFeatureUpgradeAction;
	}

	private SPFeatureUpgradeAction CreateAppropriateActionType(XmlNode xnActionDef, SPVersionRange versionRange)
	{
		SPFeatureUpgradeAction sPFeatureUpgradeAction = null;
		IDictionary<string, Type> actionTypesDict = ActionTypesDict;
		if (actionTypesDict.ContainsKey(xnActionDef.Name))
		{
			Type type = actionTypesDict[xnActionDef.Name];
			sPFeatureUpgradeAction = (SPFeatureUpgradeAction)Activator.CreateInstance(type);
			sPFeatureUpgradeAction.UpgradeActionsDefinition = this;
			sPFeatureUpgradeAction.XmlDefinition = xnActionDef;
			sPFeatureUpgradeAction.VersionRange = versionRange;
			sPFeatureUpgradeAction.ActionId = m_uniqueId++;
			return sPFeatureUpgradeAction;
		}
		throw new SPException(SPResource.GetString("UnknownFeatureUpgradeAction", xnActionDef.Name, FeatureDefinition.NameAndIdString));
	}

	private static void EnsureActionTypeDict()
	{
		if (s_dictActionTypes == null)
		{
			Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
			dictionary.Add(SPCustomFeatureUpgradeAction.RootTag, typeof(SPCustomFeatureUpgradeAction));
			dictionary.Add(SPApplyElementManifestsUpgradeAction.RootTag, typeof(SPApplyElementManifestsUpgradeAction));
			dictionary.Add(SPMapFileUpgradeAction.RootTag, typeof(SPMapFileUpgradeAction));
			dictionary.Add(SPAddContentTypeFieldUpgradeAction.RootTag, typeof(SPAddContentTypeFieldUpgradeAction));
			Interlocked.CompareExchange(ref s_dictActionTypes, dictionary, null);
		}
	}

	internal static List<XmlNodeList> BuildUpgradeManifestList(XmlNode xnGlobalDefinition)
	{
		List<XmlNodeList> list = new List<XmlNodeList>();
		XmlNamespaceManager xmlNamespaceManager = SPFeatureDefinition.CreateNamespaceManager();
		XmlNode upgradeActionsDefinition = SPFeatureDefinition.GetUpgradeActionsDefinition(xnGlobalDefinition, xmlNamespaceManager);
		string xpath = SPFeatureDefinition.WssPrefix + "ElementManifest";
		if (upgradeActionsDefinition != null)
		{
			foreach (XmlNode item3 in upgradeActionsDefinition)
			{
				if ("VersionRange" == item3.Name)
				{
					foreach (XmlNode item4 in item3)
					{
						if ("ApplyElementManifests" == item4.Name)
						{
							XmlNodeList item = item4.SelectNodes(xpath, xmlNamespaceManager);
							list.Add(item);
						}
					}
				}
				else if ("ApplyElementManifests" == item3.Name)
				{
					XmlNodeList item2 = item3.SelectNodes(xpath, xmlNamespaceManager);
					list.Add(item2);
				}
			}
		}
		return list;
	}
}
