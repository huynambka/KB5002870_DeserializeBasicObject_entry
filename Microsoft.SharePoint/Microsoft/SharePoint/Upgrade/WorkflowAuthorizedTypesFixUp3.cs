using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200320C RID: 12812
	[TargetSchemaVersion("4.0.29.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
	internal class WorkflowAuthorizedTypesFixUp3 : WorkflowAuthorizedTypesFixUpBase
	{
		// Token: 0x17009D95 RID: 40341
		// (get) Token: 0x0601E81B RID: 124955 RVA: 0x00A81C8E File Offset: 0x00A7FE8E
		public override string Description
		{
			get
			{
				return "Ensure that the application config file contains the TargetFx node and assembly references required for Workflow 4.0.";
			}
		}

		// Token: 0x0601E81C RID: 124956 RVA: 0x00A81C98 File Offset: 0x00A7FE98
		public override bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes)
		{
			bool flag = false;
			if (WorkflowAuthorizedTypesFixUp3.UpgradeAuthorizedTypesSection(doc, "configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUp3.UpgradeAuthorizedTypesSection(doc, "configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedRuleTypes"))
			{
				flag = true;
			}
			XmlNode xmlNode = doc.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
			XmlElement xmlElement = xmlNode as XmlElement;
			if (this.EnsureAttribute(doc, "requestValidationMode", "2.0", "//system.web/httpRuntime"))
			{
				flag = true;
			}
			if (this.EnsureAttribute(doc, "clientIDMode", "AutoID", "//system.web/pages"))
			{
				flag = true;
			}
			if (this.EnsureAttribute(doc, "legacyCasModel", "true", "//system.web/trust"))
			{
				flag = true;
			}
			base.Log.DebugTag(2467230U, "Fixing up authorizedTypes targetFx node.");
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System", "Guid", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System", "DateTime", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System", "Boolean", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System", "Double", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System", "String", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System.Collections", "Hashtable", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System.Collections", "ArrayList", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System.Diagnostics", "DebuggableAttribute", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System.Runtime.CompilerServices", "CompilationRelaxationsAttribute", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System.Runtime.CompilerServices", "RuntimeCompatibilityAttribute", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System", "Int32", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System", "TimeSpan", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.MscorLibReference4, "System.Collections.ObjectModel", "Collection`1", "True"))
			{
				flag = true;
			}
			flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.WorkflowSystemActionsReference, "*", "*", "True");
			flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.WorkflowSystemActionsReference4, "System.Workflow.*", "*", "True");
			flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, this.WorkflowRuntimeReference4, "System.Workflow.Runtime", "CorrelationToken", "True");
			flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.SystemWorkflowComponentModel, "System.Workflow.*", "*", "True");
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.SystemWorkflowComponentModel4, "System.Workflow.*", "*", "True"))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601E81D RID: 124957 RVA: 0x00A81F78 File Offset: 0x00A80178
		private bool EnsureAttribute(XmlDocument doc, string attributeName, string attributeValue, string nodeSearchPath)
		{
			bool flag = false;
			base.Log.DebugTag(2467231U, string.Format(CultureInfo.InvariantCulture, "Fixing up {0} at {1}", new object[] { attributeName, nodeSearchPath }));
			XmlNode xmlNode = doc.SelectSingleNode(nodeSearchPath);
			if (xmlNode != null)
			{
				XmlAttribute xmlAttribute = xmlNode.Attributes[attributeName];
				if (xmlAttribute == null)
				{
					xmlAttribute = doc.CreateAttribute(attributeName);
					xmlNode.Attributes.Append(xmlAttribute);
					flag = true;
				}
				if (string.Compare(xmlAttribute.Value, attributeValue, StringComparison.OrdinalIgnoreCase) != 0)
				{
					xmlAttribute.Value = attributeValue;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601E81E RID: 124958 RVA: 0x00A82004 File Offset: 0x00A80204
		internal static bool UpgradeAuthorizedTypesSection(XmlDocument targetConfig, string authorizedTypesSectionpPath)
		{
			bool flag = false;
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
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode3 = (XmlNode)obj;
						if (!xmlNode2.InnerXml.Contains(xmlNode3.OuterXml))
						{
							XmlNode xmlNode4 = xmlNode3.Clone();
							flag = true;
							if (authorizedTypesSectionpPath.Contains("authorizedRuleTypes"))
							{
								xmlNode4.InnerXml = xmlNode4.InnerXml.Replace("Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35").Replace("Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").Replace("Version=2.0.0.0", "Version=4.0.0.0");
							}
							xmlNode2.AppendChild(xmlNode4);
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x17009D96 RID: 40342
		// (get) Token: 0x0601E81F RID: 124959 RVA: 0x00A82150 File Offset: 0x00A80350
		protected string MscorLibReference4
		{
			get
			{
				return "mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
			}
		}

		// Token: 0x17009D97 RID: 40343
		// (get) Token: 0x0601E820 RID: 124960 RVA: 0x00A82157 File Offset: 0x00A80357
		protected string WorkflowRuntimeReference4
		{
			get
			{
				return "System.Workflow.Runtime, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
			}
		}

		// Token: 0x0401933D RID: 103229
		internal const string HttpRuntimePath = "//system.web/httpRuntime";

		// Token: 0x0401933E RID: 103230
		internal const string RequestValidationModeName = "requestValidationMode";

		// Token: 0x0401933F RID: 103231
		internal const string RequestValidationModeValue = "2.0";

		// Token: 0x04019340 RID: 103232
		internal const string PagesPath = "//system.web/pages";

		// Token: 0x04019341 RID: 103233
		internal const string ClientIdModeName = "clientIDMode";

		// Token: 0x04019342 RID: 103234
		internal const string ClientIdModeValue = "AutoID";

		// Token: 0x04019343 RID: 103235
		internal const string TrustPath = "//system.web/trust";

		// Token: 0x04019344 RID: 103236
		internal const string LegacyCasModelName = "legacyCasModel";

		// Token: 0x04019345 RID: 103237
		internal const string LegacyCasModelValue = "true";
	}
}
