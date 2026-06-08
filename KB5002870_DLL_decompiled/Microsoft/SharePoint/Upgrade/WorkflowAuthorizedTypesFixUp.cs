using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.7.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.3416.1000")]
internal class WorkflowAuthorizedTypesFixUp : WorkflowAuthorizedTypesFixUpBase
{
	public override string Description => "Ensure that the application config file contains the proper AuthorizedTypes section entries.";

	public override bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes)
	{
		bool result = false;
		if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Assembly='mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089' and @Namespace='System*' and @TypeName='*' and @Authorized='True']"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Assembly='System, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089' and @Namespace='System*' and @TypeName='*' and @Authorized='True']"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Assembly='System.Transactions, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089' and @Namespace='System*' and @TypeName='*' and @Authorized='True']"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Assembly='System.Workflow.Runtime, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35' and @Namespace='System.Workflow.*' and @TypeName='*' and @Authorized='True']"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "Guid", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "DateTime", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "Boolean", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "Double", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "String", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Collections", "Hashtable", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Collections", "ArrayList", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Diagnostics", "DebuggableAttribute", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Runtime.CompilerServices", "CompilationRelaxationsAttribute", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Runtime.CompilerServices", "RuntimeCompatibilityAttribute", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "Int32", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System", "TimeSpan", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.MscorLibReference, "System.Collections.ObjectModel", "Collection`1", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Namespace='Microsoft.SharePoint.Workflow' and @TypeName='SPWorkflowActivationProperties' and @Authorized='True']"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Namespace='Microsoft.SharePoint.Workflow' and @TypeName='SPWorkflowTaskProperties' and @Authorized='True']"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Namespace='Microsoft.SharePoint.Workflow' and @TypeName='SPWorkflowHistoryEventType' and @Authorized='True']"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.RemoveNode(xeAuthorizedTypes, "authorizedType[@Namespace='Microsoft.SharePoint.WorkflowActions' and @TypeName='*' and @Authorized='True']"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPWorkflowActivationProperties", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPWorkflowTaskProperties", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPWorkflowHistoryEventType", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointActionsReference, "Microsoft.SharePoint.WorkflowActions", "*", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.WorkflowRuntimeReference, "System.Workflow.Runtime", "CorrelationToken", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPItemKey", "True"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.SharePointAssemblyReference, "Microsoft.SharePoint.Workflow", "SPWorkflowUserContext", "True"))
		{
			result = true;
		}
		return result;
	}
}
