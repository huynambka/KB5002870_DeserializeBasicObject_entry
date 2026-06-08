using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F6 RID: 12790
	[TargetSchemaVersion("4.0.7.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.3416.1000")]
	internal class WorkflowAuthorizedTypesFixUp : WorkflowAuthorizedTypesFixUpBase
	{
		// Token: 0x17009D7F RID: 40319
		// (get) Token: 0x0601E7CB RID: 124875 RVA: 0x00A8019B File Offset: 0x00A7E39B
		public override string Description
		{
			get
			{
				return "Ensure that the application config file contains the proper AuthorizedTypes section entries.";
			}
		}

		// Token: 0x0601E7CC RID: 124876 RVA: 0x00A801A4 File Offset: 0x00A7E3A4
		public override bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes)
		{
			bool flag = false;
			if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Assembly='mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089' and @Namespace='System*' and @TypeName='*' and @Authorized='True']"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Assembly='System, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089' and @Namespace='System*' and @TypeName='*' and @Authorized='True']"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Assembly='System.Transactions, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089' and @Namespace='System*' and @TypeName='*' and @Authorized='True']"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Assembly='System.Workflow.Runtime, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35' and @Namespace='System.Workflow.*' and @TypeName='*' and @Authorized='True']"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "Guid", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "DateTime", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "Boolean", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "Double", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "String", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Collections", "Hashtable", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Collections", "ArrayList", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Diagnostics", "DebuggableAttribute", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Runtime.CompilerServices", "CompilationRelaxationsAttribute", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Runtime.CompilerServices", "RuntimeCompatibilityAttribute", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "Int32", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "TimeSpan", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Collections.ObjectModel", "Collection`1", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Namespace='Microsoft.SharePoint.Workflow' and @TypeName='SPWorkflowActivationProperties' and @Authorized='True']"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Namespace='Microsoft.SharePoint.Workflow' and @TypeName='SPWorkflowTaskProperties' and @Authorized='True']"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Namespace='Microsoft.SharePoint.Workflow' and @TypeName='SPWorkflowHistoryEventType' and @Authorized='True']"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Namespace='Microsoft.SharePoint.WorkflowActions' and @TypeName='*' and @Authorized='True']"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPWorkflowActivationProperties", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPWorkflowTaskProperties", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPWorkflowHistoryEventType", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointActionsReference, "Microsoft.SharePoint.WorkflowActions", "*", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.WorkflowRuntimeReference, "System.Workflow.Runtime", "CorrelationToken", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPItemKey", "True"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPWorkflowUserContext", "True"))
			{
				flag = true;
			}
			return flag;
		}
	}
}
