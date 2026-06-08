using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.9", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class TightenAuthorizedTypesConfig : SPWebConfigIisSiteAction
{
	private const string authorizedTypeString = "authorizedType";

	private const string assemblyString = "Assembly";

	private const string namespaceString = "Namespace";

	private const string typeNameString = "TypeName";

	private const string authorizedString = "Authorized";

	private const string falseString = "False";

	private const string trueString = "True";

	private const string sysWFAAssemblyVersion3 = "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	private const string sysWFAAssemblyVersion4 = "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	private const string sysWFCAssemblyVersion3 = "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	private const string sysWFCAssemblyVersion4 = "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	private const string sysWFNamespace = "System.Workflow.*";

	private string[] safeAuthorizedTypesInSysWFActivities = new string[32]
	{
		"CallExternalMethodActivity", "CallExternalMethodActivityValidator", "CorrelationAliasAttribute", "CorrelationInitializerAttribute", "CorrelationParameterAttribute", "DelayActivity", "EventDeliveryFailedException", "EventDrivenActivity", "EventHandlersActivity", "EventHandlingScopeActivity",
		"EventQueueName", "ExternalDataEventArgs", "ExternalDataExchangeAttribute", "ExternalDataExchangeService", "ExternalDataExchangeserviceSection", "HandleExternalEventActivity", "HandleExternalEventActivityValidator", "IfElseActivity", "IfElseBranchActivity", "ListenActivity",
		"MessageEventSubscription", "ParallelActivity", "PolicyActivity", "ReplicatorChildEventArgs", "RuleConditionReference", "SequenceActivity", "SequentialWorkflowActivity", "WebWorkflowRole", "WorkflowAuthorizationException", "WorkflowRole",
		"WorkflowRoleCollection", "WorkflowSubscriptionService"
	};

	private string[] unSafeAuthorizedTypesInSysWFActivities = new string[21]
	{
		"ActiveDirectoryRole", "ActiveDirectoryRoleFactory", "CodeActivity", "CodeCondition", "CompensatableSequenceActivity", "ConditionalEventArgs", "InvokeWebServiceActivity", "InvokeWebServiceEventArgs", "InvokeWorkflowActivity", "SetStateActivity",
		"SetStateEventArgs", "StateActivity", "StateActivityValidator", "StateFinalizationActivity", "StateInitializationActivity", "StateMachineWorkflowActivity", "StateMachineWorkflowInstance", "WebServiceFaultActivity", "WebServiceInputActivity", "WebServiceOutputActivity",
		"WorkflowWebService"
	};

	private string[] safeAuthorizedTypesInSysWFComponentModel = new string[31]
	{
		"Activity", "ActivityBind", "ActivityChangeAction", "ActivityCollection", "ActivityCollectionChangeEventArgs", "ActivityCondition", "ActivityExecutionContext", "ActivityExecutionContextManager", "ActivityExecutionStatusChangedEventArgs", "AddedActivityAction",
		"AlternateFlowActivityAttribute", "CancellationHandlerActivity", "CompositeActivity", "DependencyObject", "DependencyProperty", "FaultHandlerActivity", "FaultHandlersActivity", "PersistOnCloseAttribute", "PropertyMetadata", "QueueEventArgs",
		"RemovedActivityAction", "SynchronizationScopeActivity", "TerminateActivity", "ThrowActivity", "WorkflowChangeAction", "WorkflowChanges", "WorkflowParameterBinding", "WorkflowParameterBindingCollection", "WorkflowTerminatedException", "WorkflowMarkupSourceAttribute",
		"NullExtension"
	};

	private string[] unSafeAuthorizedTypesInSysWFComponentModel = new string[6] { "CompensatableTransactionScopeActivity", "CompensateActivity", "CompensationHandlerActivity", "SuspendActivity", "TransactionScopeActivity", "WorkflowTransactionOptions" };

	public override string Description => "Update the list of authorizedTypes for the workflow.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467147u, "=====TightenAuthorizedTypesConfig");
		XmlDocument appWebConfig = base.AppWebConfig;
		EnsureNodeRemoved(appWebConfig, string.Format("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "*"));
		EnsureNodeRemoved(appWebConfig, string.Format("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "*"));
		EnsureNodeRemoved(appWebConfig, string.Format("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "*"));
		EnsureNodeRemoved(appWebConfig, string.Format("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "*"));
		XmlNode xeAuthorizedTypesNode = appWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
		AppendNewAuthorizedTypeNode(appWebConfig, xeAuthorizedTypesNode, "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", safeAuthorizedTypesInSysWFActivities, "True");
		AppendNewAuthorizedTypeNode(appWebConfig, xeAuthorizedTypesNode, "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", safeAuthorizedTypesInSysWFActivities, "True");
		AppendNewAuthorizedTypeNode(appWebConfig, xeAuthorizedTypesNode, "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", unSafeAuthorizedTypesInSysWFActivities, "False");
		AppendNewAuthorizedTypeNode(appWebConfig, xeAuthorizedTypesNode, "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", unSafeAuthorizedTypesInSysWFActivities, "False");
		AppendNewAuthorizedTypeNode(appWebConfig, xeAuthorizedTypesNode, "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", safeAuthorizedTypesInSysWFComponentModel, "True");
		AppendNewAuthorizedTypeNode(appWebConfig, xeAuthorizedTypesNode, "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", safeAuthorizedTypesInSysWFComponentModel, "True");
		AppendNewAuthorizedTypeNode(appWebConfig, xeAuthorizedTypesNode, "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", unSafeAuthorizedTypesInSysWFComponentModel, "False");
		AppendNewAuthorizedTypeNode(appWebConfig, xeAuthorizedTypesNode, "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", unSafeAuthorizedTypesInSysWFComponentModel, "False");
		base.AppWebConfigModified = true;
	}

	private void EnsureNodeRemoved(XmlDocument webConfig, string xPath)
	{
		XmlNode xmlNode = webConfig.SelectSingleNode(xPath);
		base.Log.InfoTag(2467147u, "=====EnsureNodeRemoved");
		if (xmlNode != null)
		{
			base.Log.InfoTag(2467147u, "=====Found EnsureNodeRemoved");
			xmlNode.ParentNode.RemoveChild(xmlNode);
		}
	}

	private void AppendNewAuthorizedTypeNode(XmlDocument xd, XmlNode xeAuthorizedTypesNode, string assemblyToAuthorize, string nameSpaceToAuthorize, string[] typeNamesToAuthorize, string authorizedStr)
	{
		foreach (string value in typeNamesToAuthorize)
		{
			XmlNode xmlNode = xd.CreateNode(XmlNodeType.Element, "authorizedType", null);
			XmlAttribute xmlAttribute = xd.CreateAttribute(null, "Assembly", null);
			xmlAttribute.Value = assemblyToAuthorize;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = xd.CreateAttribute(null, "Namespace", null);
			xmlAttribute.Value = nameSpaceToAuthorize;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = xd.CreateAttribute(null, "TypeName", null);
			xmlAttribute.Value = value;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = xd.CreateAttribute(null, "Authorized", null);
			xmlAttribute.Value = authorizedStr;
			xmlNode.Attributes.Append(xmlAttribute);
			xeAuthorizedTypesNode.AppendChild(xmlNode);
		}
	}
}
