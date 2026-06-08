using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200322F RID: 12847
	[TargetSchemaVersion("16.0.26.6", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddAuthorizedTypesWorkflowCompilerInternal : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DBA RID: 40378
		// (get) Token: 0x0601E89F RID: 125087 RVA: 0x00A8432C File Offset: 0x00A8252C
		public override string Description
		{
			get
			{
				return "Update the list of authorizedTypes for the workflow compiler internal.";
			}
		}

		// Token: 0x0601E8A0 RID: 125088 RVA: 0x00A84334 File Offset: 0x00A82534
		public override void Upgrade()
		{
			XmlDocument appWebConfig = base.AppWebConfig;
			XmlNode xmlNode = appWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
			xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "WorkflowCompilerInternal"));
			xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "WorkflowCompilerInternal"));
			base.AppWebConfigModified = true;
		}

		// Token: 0x0601E8A1 RID: 125089 RVA: 0x00A84398 File Offset: 0x00A82598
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

		// Token: 0x04019360 RID: 103264
		private const string authorizedTypeString = "authorizedType";

		// Token: 0x04019361 RID: 103265
		private const string assemblyString = "Assembly";

		// Token: 0x04019362 RID: 103266
		private const string namespaceString = "Namespace";

		// Token: 0x04019363 RID: 103267
		private const string typeNameString = "TypeName";

		// Token: 0x04019364 RID: 103268
		private const string authorizedString = "Authorized";

		// Token: 0x04019365 RID: 103269
		private const string falseString = "False";
	}
}
