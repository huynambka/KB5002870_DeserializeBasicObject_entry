using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.29.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
internal class WorkflowAuthorizedTypesFixUp3 : WorkflowAuthorizedTypesFixUpBase
{
	internal const string HttpRuntimePath = "//system.web/httpRuntime";

	internal const string RequestValidationModeName = "requestValidationMode";

	internal const string RequestValidationModeValue = "2.0";

	internal const string PagesPath = "//system.web/pages";

	internal const string ClientIdModeName = "clientIDMode";

	internal const string ClientIdModeValue = "AutoID";

	internal const string TrustPath = "//system.web/trust";

	internal const string LegacyCasModelName = "legacyCasModel";

	internal const string LegacyCasModelValue = "true";

	public override string Description => "Ensure that the application config file contains the TargetFx node and assembly references required for Workflow 4.0.";

	protected string MscorLibReference4 => "mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

	protected string WorkflowRuntimeReference4 => "System.Workflow.Runtime, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	public override bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes)
	{
		bool flag = false;
		if (UpgradeAuthorizedTypesSection(doc, "configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes"))
		{
			flag = true;
		}
		if (UpgradeAuthorizedTypesSection(doc, "configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedRuleTypes"))
		{
			flag = true;
		}
		XmlNode xmlNode = doc.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
		XmlElement authorizedTypesNode = xmlNode as XmlElement;
		if (EnsureAttribute(doc, "requestValidationMode", "2.0", "//system.web/httpRuntime"))
		{
			flag = true;
		}
		if (EnsureAttribute(doc, "clientIDMode", "AutoID", "//system.web/pages"))
		{
			flag = true;
		}
		if (EnsureAttribute(doc, "legacyCasModel", "true", "//system.web/trust"))
		{
			flag = true;
		}
		base.Log.DebugTag(2467230u, "Fixing up authorizedTypes targetFx node.");
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System", "Guid", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System", "DateTime", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System", "Boolean", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System", "Double", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System", "String", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System.Collections", "Hashtable", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System.Collections", "ArrayList", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System.Diagnostics", "DebuggableAttribute", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System.Runtime.CompilerServices", "CompilationRelaxationsAttribute", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System.Runtime.CompilerServices", "RuntimeCompatibilityAttribute", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System", "Int32", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System", "TimeSpan", "True"))
		{
			flag = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, MscorLibReference4, "System.Collections.ObjectModel", "Collection`1", "True"))
		{
			flag = true;
		}
		flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.WorkflowSystemActionsReference, "*", "*", "True");
		flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.WorkflowSystemActionsReference4, "System.Workflow.*", "*", "True");
		flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, WorkflowRuntimeReference4, "System.Workflow.Runtime", "CorrelationToken", "True");
		flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.SystemWorkflowComponentModel, "System.Workflow.*", "*", "True");
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.SystemWorkflowComponentModel4, "System.Workflow.*", "*", "True"))
		{
			flag = true;
		}
		return flag;
	}

	private bool EnsureAttribute(XmlDocument doc, string attributeName, string attributeValue, string nodeSearchPath)
	{
		bool result = false;
		base.Log.DebugTag(2467231u, string.Format(CultureInfo.InvariantCulture, "Fixing up {0} at {1}", new object[2] { attributeName, nodeSearchPath }));
		XmlNode xmlNode = doc.SelectSingleNode(nodeSearchPath);
		if (xmlNode != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes[attributeName];
			if (xmlAttribute == null)
			{
				xmlAttribute = doc.CreateAttribute(attributeName);
				xmlNode.Attributes.Append(xmlAttribute);
				result = true;
			}
			if (string.Compare(xmlAttribute.Value, attributeValue, StringComparison.OrdinalIgnoreCase) != 0)
			{
				xmlAttribute.Value = attributeValue;
				result = true;
			}
		}
		return result;
	}

	internal static bool UpgradeAuthorizedTypesSection(XmlDocument targetConfig, string authorizedTypesSectionpPath)
	{
		bool result = false;
		XmlNode xmlNode = targetConfig.SelectSingleNode(authorizedTypesSectionpPath);
		if (xmlNode != null && xmlNode.HasChildNodes)
		{
			XmlNodeList xmlNodeList = xmlNode.SelectNodes("child::authorizedType");
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("child::targetFx[@version='v4.0']");
				if (xmlNode2 == null)
				{
					xmlNode2 = targetConfig.CreateNode(XmlNodeType.Element, "targetFx", string.Empty);
					xmlNode2.Attributes.Append(targetConfig.CreateAttribute("version")).Value = "v4.0";
					xmlNode.AppendChild(xmlNode2);
				}
				foreach (XmlNode item in xmlNodeList)
				{
					if (!xmlNode2.InnerXml.Contains(item.OuterXml))
					{
						XmlNode xmlNode4 = item.Clone();
						result = true;
						if (authorizedTypesSectionpPath.Contains("authorizedRuleTypes"))
						{
							xmlNode4.InnerXml = xmlNode4.InnerXml.Replace("Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35").Replace("Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").Replace("Version=2.0.0.0", "Version=4.0.0.0");
						}
						xmlNode2.AppendChild(xmlNode4);
					}
				}
			}
		}
		return result;
	}
}
