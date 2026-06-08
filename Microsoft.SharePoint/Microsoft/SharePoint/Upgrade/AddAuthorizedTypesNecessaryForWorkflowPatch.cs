using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003227 RID: 12839
	[TargetSchemaVersion("16.0.24.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddAuthorizedTypesNecessaryForWorkflowPatch : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB2 RID: 40370
		// (get) Token: 0x0601E885 RID: 125061 RVA: 0x00A83C4E File Offset: 0x00A81E4E
		public override string Description
		{
			get
			{
				return "Update the list of authorizedTypes for the workflow compiler";
			}
		}

		// Token: 0x0601E886 RID: 125062 RVA: 0x00A83C58 File Offset: 0x00A81E58
		public override void Upgrade()
		{
			if (!SPKillSwitch.IsActivated(this.authorizedTypesKillSwitch, "9/17/2018", "Update the list of authorizedTypes for the workflow compiler."))
			{
				base.Log.InfoTag(38897247U, string.Format(CultureInfo.InvariantCulture, "Adding additional types to the authorizedTypes list: {0}.", new object[] { base.AppWebConfigPath }));
				XmlDocument appWebConfig = base.AppWebConfig;
				XmlNode xmlNode = appWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.Activities.Rules", "RuleDefinitions"));
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.Activities.Rules", "RuleExpressionCondition"));
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeBinaryOperatorExpression"));
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodePrimitiveExpression"));
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeMethodInvokeExpression"));
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeMethodReferenceExpression"));
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeFieldReferenceExpression"));
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodeThisReferenceExpression"));
				xmlNode.AppendChild(this.GetNewAuthorizedTypeNode(appWebConfig, "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.CodeDom", "CodePropertyReferenceExpression"));
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E887 RID: 125063 RVA: 0x00A83DD0 File Offset: 0x00A81FD0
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

		// Token: 0x04019359 RID: 103257
		private const string authorizedTypeString = "authorizedType";

		// Token: 0x0401935A RID: 103258
		private const string assemblyString = "Assembly";

		// Token: 0x0401935B RID: 103259
		private const string namespaceString = "Namespace";

		// Token: 0x0401935C RID: 103260
		private const string typeNameString = "TypeName";

		// Token: 0x0401935D RID: 103261
		private const string authorizedString = "Authorized";

		// Token: 0x0401935E RID: 103262
		private const string trueString = "True";

		// Token: 0x0401935F RID: 103263
		private Guid authorizedTypesKillSwitch = new Guid("C9E6D8BA-BE5C-4B7B-92F1-00F20D895CC2");
	}
}
