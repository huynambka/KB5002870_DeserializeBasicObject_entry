using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.24.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class AddAuthorizedTypesNecessaryForWorkflowPatch : SPWebConfigIisSiteAction
{
	private const string authorizedTypeString = "authorizedType";

	private const string assemblyString = "Assembly";

	private const string namespaceString = "Namespace";

	private const string typeNameString = "TypeName";

	private const string authorizedString = "Authorized";

	private const string trueString = "True";

	private Guid authorizedTypesKillSwitch = new Guid("C9E6D8BA-BE5C-4B7B-92F1-00F20D895CC2");

	public override string Description => "Update the list of authorizedTypes for the workflow compiler";

	public override void Upgrade()
	{
		if (!SPKillSwitch.IsActivated(authorizedTypesKillSwitch, "9/17/2018", "Update the list of authorizedTypes for the workflow compiler."))
		{
			base.Log.InfoTag(38897247u, string.Format(CultureInfo.InvariantCulture, "Adding additional types to the authorizedTypes list: {0}.", new object[1] { base.AppWebConfigPath }));
			XmlDocument appWebConfig = base.AppWebConfig;
			XmlNode xmlNode = appWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.Activities.Rules", "RuleDefinitions"));
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.Activities.Rules", "RuleExpressionCondition"));
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeBinaryOperatorExpression"));
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodePrimitiveExpression"));
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeMethodInvokeExpression"));
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeMethodReferenceExpression"));
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeFieldReferenceExpression"));
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeThisReferenceExpression"));
			xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodePropertyReferenceExpression"));
			base.AppWebConfigModified = true;
		}
	}

	private XmlNode GetNewAuthorizedTypeNode(XmlDocument xd, string assemblyToAuthorize, string nameSpaceToAuthorize, string typeNameToAuthorize)
	{
		XmlNode xmlNode = xd.CreateNode(XmlNodeType.Element, "authorizedType", null);
		XmlAttribute xmlAttribute = xd.CreateAttribute(null, "Assembly", null);
		xmlAttribute.Value = assemblyToAuthorize;
		xmlNode.Attributes.Append(xmlAttribute);
		xmlAttribute = xd.CreateAttribute(null, "Namespace", null);
		xmlAttribute.Value = nameSpaceToAuthorize;
		xmlNode.Attributes.Append(xmlAttribute);
		xmlAttribute = xd.CreateAttribute(null, "TypeName", null);
		xmlAttribute.Value = typeNameToAuthorize;
		xmlNode.Attributes.Append(xmlAttribute);
		xmlAttribute = xd.CreateAttribute(null, "Authorized", null);
		xmlAttribute.Value = "True";
		xmlNode.Attributes.Append(xmlAttribute);
		return xmlNode;
	}
}
