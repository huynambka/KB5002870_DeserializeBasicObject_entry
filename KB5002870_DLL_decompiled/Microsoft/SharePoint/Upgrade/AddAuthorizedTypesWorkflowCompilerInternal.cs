using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.6", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class AddAuthorizedTypesWorkflowCompilerInternal : SPWebConfigIisSiteAction
{
	private const string authorizedTypeString = "authorizedType";

	private const string assemblyString = "Assembly";

	private const string namespaceString = "Namespace";

	private const string typeNameString = "TypeName";

	private const string authorizedString = "Authorized";

	private const string falseString = "False";

	public override string Description => "Update the list of authorizedTypes for the workflow compiler internal.";

	public override void Upgrade()
	{
		XmlDocument appWebConfig = base.AppWebConfig;
		XmlNode xmlNode = appWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
		xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "WorkflowCompilerInternal"));
		xmlNode.AppendChild(GetNewAuthorizedTypeNode(appWebConfig, "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "WorkflowCompilerInternal"));
		base.AppWebConfigModified = true;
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
		xmlAttribute.Value = "False";
		xmlNode.Attributes.Append(xmlAttribute);
		return xmlNode;
	}
}
