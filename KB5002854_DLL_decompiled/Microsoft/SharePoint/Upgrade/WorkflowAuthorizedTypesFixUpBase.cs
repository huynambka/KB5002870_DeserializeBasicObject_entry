using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class WorkflowAuthorizedTypesFixUpBase : SPWebConfigIisSiteAction
{
	private string _workflowActionsAssembly;

	protected string MscorLibReference => "mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

	protected string WorkflowRuntimeReference => "System.Workflow.Runtime, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	protected string WorkflowSystemActionsReference => "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	protected string WorkflowSystemActionsReference4 => "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	protected string SystemWorkflowComponentModel => "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	protected string SystemWorkflowComponentModel4 => "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	protected string SharePointAssemblyReference => typeof(SPWebConfigIisSiteAction).Assembly.FullName;

	protected string SharePointActionsReference
	{
		get
		{
			if (string.IsNullOrEmpty(_workflowActionsAssembly))
			{
				_workflowActionsAssembly = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.WorkflowActions, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
				{
					SPConstant.WSSCurrentStartBuildVersion.ToString(),
					"71e9bce111e9429c"
				});
			}
			return _workflowActionsAssembly;
		}
	}

	public override void Upgrade()
	{
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
		if (xmlNode != null && xmlNode is XmlElement xeAuthorizedTypes && UpgradeInternal(base.AppWebConfig, xeAuthorizedTypes))
		{
			base.AppWebConfigModified = true;
		}
	}

	public abstract bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes);

	protected static bool EnsureAuthorizedType(XmlDocument doc, XmlElement authorizedTypesNode, string assemblyName, string namespaceName, string typeNames, string authorized)
	{
		bool result = false;
		string xpath = string.Format(CultureInfo.InvariantCulture, "{0}[@Assembly = '{1}' and @Namespace = '{2}' and @TypeName = '{3}']", "authorizedType", assemblyName, namespaceName, typeNames);
		XmlElement xmlElement = authorizedTypesNode.SelectSingleNode(xpath) as XmlElement;
		if (xmlElement == null)
		{
			result = true;
			xmlElement = doc.CreateElement("authorizedType");
			xmlElement.SetAttribute("Assembly", assemblyName);
			xmlElement.SetAttribute("Namespace", namespaceName);
			xmlElement.SetAttribute("TypeName", typeNames);
			authorizedTypesNode = authorizedTypesNode.AppendChild(xmlElement) as XmlElement;
		}
		if (string.IsNullOrEmpty(xmlElement.GetAttribute("Authorized")) || string.Compare(xmlElement.GetAttribute("Authorized"), authorized, StringComparison.OrdinalIgnoreCase) != 0)
		{
			result = true;
			xmlElement.SetAttribute("Authorized", authorized);
		}
		return result;
	}

	protected static bool RemoveNode(XmlNode baseNode, string subNodePath)
	{
		XmlNode xmlNode = baseNode.SelectSingleNode(subNodePath);
		if (xmlNode != null)
		{
			baseNode.RemoveChild(xmlNode);
			return true;
		}
		return false;
	}
}
