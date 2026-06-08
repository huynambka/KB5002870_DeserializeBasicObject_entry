using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPCustomFeatureUpgradeAction : SPFeatureUpgradeAction
{
	internal const string m_tagCustomUpgradeAction = "CustomUpgradeAction";

	internal const string m_tagParameters = "Parameters";

	internal const string m_tagParameter = "Parameter";

	internal const string m_attrName = "Name";

	private bool m_receiverInitialized;

	private string m_name;

	private string m_actionName;

	private IDictionary<string, string> m_parameters;

	private string m_receiverAssembly;

	private string m_receiverClass;

	private SPFeatureReceiver m_receiverObject;

	internal static string RootTag => "CustomUpgradeAction";

	internal override string ActionName
	{
		get
		{
			if (m_actionName == null)
			{
				m_actionName = base.ActionName + "." + Name;
			}
			return m_actionName;
		}
	}

	internal string Name
	{
		get
		{
			if (m_name == null)
			{
				m_name = SPUtility.XmlGetAttrVal(base.XmlDefinition, "Name");
			}
			return m_name;
		}
	}

	internal IDictionary<string, string> Parameters
	{
		get
		{
			if (m_parameters == null)
			{
				m_parameters = new Dictionary<string, string>();
				string xpath = SPFeatureDefinition.WssPrefix + "Parameters";
				XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager);
				if (xmlNode != null)
				{
					xpath = SPFeatureDefinition.WssPrefix + "Parameter";
					XmlNodeList xmlNodeList = xmlNode.SelectNodes(xpath, base.NamespaceManager);
					if (xmlNodeList != null)
					{
						foreach (XmlNode item in xmlNodeList)
						{
							string text = SPUtility.XmlGetAttrVal(item, "Name");
							if (text != null)
							{
								m_parameters[text] = item.InnerText;
							}
						}
					}
				}
			}
			return m_parameters;
		}
	}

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

	internal SPFeatureReceiver GetReceiverObject()
	{
		if (m_receiverObject == null)
		{
			Assembly assembly = null;
			Type type = null;
			try
			{
				assembly = Assembly.Load(ReceiverAssembly);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963014253u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, SPResource.GetString("FeatureLoadUpgradeAssemblyFailed", ReceiverAssembly, base.FeatureDefinition.Id.ToString()) + ": " + ex.ToString());
			}
			if (assembly == null)
			{
				string text = ReceiverAssembly.Replace("14.0.0.0", "15.0.0.0");
				try
				{
					assembly = Assembly.Load(text);
				}
				catch (Exception ex2)
				{
					throw new ArgumentException(SPResource.GetString("FeatureLoadUpgradeAssemblyFailed", text, base.FeatureDefinition.Id.ToString()) + ": " + ex2.ToString());
				}
			}
			try
			{
				type = assembly.GetType(ReceiverClass);
				m_receiverObject = (SPFeatureReceiver)Activator.CreateInstance(type);
			}
			catch (Exception ex3)
			{
				throw new InvalidOperationException(SPResource.GetString("FeatureCreateUpgradeReceiverFailed", ReceiverAssembly, ReceiverClass, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id.ToString()) + ": " + ex3.ToString());
			}
		}
		return m_receiverObject;
	}

	private void EnsureReceiver()
	{
		if (!m_receiverInitialized)
		{
			m_receiverAssembly = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ReceiverAssembly");
			m_receiverClass = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ReceiverClass");
			if (null == m_receiverAssembly != (null == m_receiverClass))
			{
				throw new ArgumentException(SPResource.GetString("FeatureCreateUpgradeReceiverFailed", m_receiverAssembly, m_receiverClass, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id.ToString()));
			}
			if (m_receiverAssembly == null)
			{
				m_receiverAssembly = base.UpgradeActionsDefinition.ReceiverAssembly;
				m_receiverClass = base.UpgradeActionsDefinition.ReceiverClass;
			}
			m_receiverInitialized = true;
		}
	}

	internal override void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
		if (ReceiverAssembly == null || ReceiverClass == null)
		{
			ULS.SendTraceTag(591554u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: Upgrading Feature '{0}' (ID: '{1}').  Error calling CustomUpgradeAction '{2}', " + ((ReceiverAssembly == null) ? "ReceiverAssembly" : "ReceiverClass") + " not specified.", new object[3]
			{
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id.ToString(),
				Name
			}));
			return;
		}
		bool flag = false;
		try
		{
			if (GetReceiverObject() != null)
			{
				flag = true;
			}
		}
		catch (ArgumentException)
		{
		}
		catch (InvalidOperationException)
		{
		}
		if (base.FeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Web)
		{
			return;
		}
		if (!flag && base.FeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
		{
			Verify.IsTrueTag(1717908533u, ULSCat.msoulscat_WSS_UserCode, base.FeatureDefinition.Scope == SPFeatureScope.Site || base.FeatureDefinition.Scope == SPFeatureScope.Web, SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported"));
			string solutionHash = null;
			string solutionValidatorHash = null;
			string solutionValidationErrorUrl = null;
			string solutionValidationErrorMessage = null;
			try
			{
				base.FeatureDefinition.DoSPUserFeatureCallout(site, web, SPFeatureCallOutOperation.FeatureUpgrading, solutionHash, solutionValidatorHash, solutionValidationErrorUrl, solutionValidationErrorMessage, Name, Parameters);
				return;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1731225465u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}", ReceiverAssembly, ReceiverClass, "CustomUpgradeAction:" + Name, base.FeatureDefinition.Id.ToString(), ex3.ToString()));
				throw;
			}
		}
		try
		{
			GetReceiverObject()?.FeatureUpgrading(props, Name, Parameters);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(963014254u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}", ReceiverAssembly, ReceiverClass, "CustomUpgradeAction:" + Name, base.FeatureDefinition.Id.ToString(), ex4.ToString()));
			throw;
		}
	}

	internal override void Validate()
	{
		base.Validate();
		EnsureReceiver();
	}
}
