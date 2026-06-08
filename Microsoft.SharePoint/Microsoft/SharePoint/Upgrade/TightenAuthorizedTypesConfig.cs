using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003232 RID: 12850
	[TargetSchemaVersion("16.0.26.9", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class TightenAuthorizedTypesConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DBD RID: 40381
		// (get) Token: 0x0601E8A9 RID: 125097 RVA: 0x00A84592 File Offset: 0x00A82792
		public override string Description
		{
			get
			{
				return "Update the list of authorizedTypes for the workflow.";
			}
		}

		// Token: 0x0601E8AA RID: 125098 RVA: 0x00A8459C File Offset: 0x00A8279C
		public override void Upgrade()
		{
			base.Log.InfoTag(2467147U, "=====TightenAuthorizedTypesConfig");
			XmlDocument appWebConfig = base.AppWebConfig;
			this.EnsureNodeRemoved(appWebConfig, string.Format("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "*"));
			this.EnsureNodeRemoved(appWebConfig, string.Format("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "*"));
			this.EnsureNodeRemoved(appWebConfig, string.Format("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "*"));
			this.EnsureNodeRemoved(appWebConfig, string.Format("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", "*"));
			XmlNode xmlNode = appWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
			this.AppendNewAuthorizedTypeNode(appWebConfig, xmlNode, "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", this.safeAuthorizedTypesInSysWFActivities, "True");
			this.AppendNewAuthorizedTypeNode(appWebConfig, xmlNode, "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", this.safeAuthorizedTypesInSysWFActivities, "True");
			this.AppendNewAuthorizedTypeNode(appWebConfig, xmlNode, "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", this.unSafeAuthorizedTypesInSysWFActivities, "False");
			this.AppendNewAuthorizedTypeNode(appWebConfig, xmlNode, "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", this.unSafeAuthorizedTypesInSysWFActivities, "False");
			this.AppendNewAuthorizedTypeNode(appWebConfig, xmlNode, "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", this.safeAuthorizedTypesInSysWFComponentModel, "True");
			this.AppendNewAuthorizedTypeNode(appWebConfig, xmlNode, "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", this.safeAuthorizedTypesInSysWFComponentModel, "True");
			this.AppendNewAuthorizedTypeNode(appWebConfig, xmlNode, "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", this.unSafeAuthorizedTypesInSysWFComponentModel, "False");
			this.AppendNewAuthorizedTypeNode(appWebConfig, xmlNode, "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Workflow.*", this.unSafeAuthorizedTypesInSysWFComponentModel, "False");
			base.AppWebConfigModified = true;
		}

		// Token: 0x0601E8AB RID: 125099 RVA: 0x00A84740 File Offset: 0x00A82940
		private void EnsureNodeRemoved(XmlDocument webConfig, string xPath)
		{
			XmlNode xmlNode = webConfig.SelectSingleNode(xPath);
			base.Log.InfoTag(2467147U, "=====EnsureNodeRemoved");
			if (xmlNode != null)
			{
				base.Log.InfoTag(2467147U, "=====Found EnsureNodeRemoved");
				xmlNode.ParentNode.RemoveChild(xmlNode);
			}
		}

		// Token: 0x0601E8AC RID: 125100 RVA: 0x00A84790 File Offset: 0x00A82990
		private void AppendNewAuthorizedTypeNode(XmlDocument xd, XmlNode xeAuthorizedTypesNode, string assemblyToAuthorize, string nameSpaceToAuthorize, string[] typeNamesToAuthorize, string authorizedStr)
		{
			foreach (string text in typeNamesToAuthorize)
			{
				XmlNode xmlNode = xd.CreateNode(XmlNodeType.Element, "authorizedType", null);
				XmlAttribute xmlAttribute = xd.CreateAttribute(null, "Assembly", null);
				xmlAttribute.Value = assemblyToAuthorize;
				xmlNode.Attributes.Append(xmlAttribute);
				xmlAttribute = xd.CreateAttribute(null, "Namespace", null);
				xmlAttribute.Value = nameSpaceToAuthorize;
				xmlNode.Attributes.Append(xmlAttribute);
				xmlAttribute = xd.CreateAttribute(null, "TypeName", null);
				xmlAttribute.Value = text;
				xmlNode.Attributes.Append(xmlAttribute);
				xmlAttribute = xd.CreateAttribute(null, "Authorized", null);
				xmlAttribute.Value = authorizedStr;
				xmlNode.Attributes.Append(xmlAttribute);
				xeAuthorizedTypesNode.AppendChild(xmlNode);
			}
		}

		// Token: 0x04019366 RID: 103270
		private const string authorizedTypeString = "authorizedType";

		// Token: 0x04019367 RID: 103271
		private const string assemblyString = "Assembly";

		// Token: 0x04019368 RID: 103272
		private const string namespaceString = "Namespace";

		// Token: 0x04019369 RID: 103273
		private const string typeNameString = "TypeName";

		// Token: 0x0401936A RID: 103274
		private const string authorizedString = "Authorized";

		// Token: 0x0401936B RID: 103275
		private const string falseString = "False";

		// Token: 0x0401936C RID: 103276
		private const string trueString = "True";

		// Token: 0x0401936D RID: 103277
		private const string sysWFAAssemblyVersion3 = "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x0401936E RID: 103278
		private const string sysWFAAssemblyVersion4 = "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x0401936F RID: 103279
		private const string sysWFCAssemblyVersion3 = "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x04019370 RID: 103280
		private const string sysWFCAssemblyVersion4 = "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x04019371 RID: 103281
		private const string sysWFNamespace = "System.Workflow.*";

		// Token: 0x04019372 RID: 103282
		private string[] safeAuthorizedTypesInSysWFActivities = new string[]
		{
			"CallExternalMethodActivity", "CallExternalMethodActivityValidator", "CorrelationAliasAttribute", "CorrelationInitializerAttribute", "CorrelationParameterAttribute", "DelayActivity", "EventDeliveryFailedException", "EventDrivenActivity", "EventHandlersActivity", "EventHandlingScopeActivity",
			"EventQueueName", "ExternalDataEventArgs", "ExternalDataExchangeAttribute", "ExternalDataExchangeService", "ExternalDataExchangeserviceSection", "HandleExternalEventActivity", "HandleExternalEventActivityValidator", "IfElseActivity", "IfElseBranchActivity", "ListenActivity",
			"MessageEventSubscription", "ParallelActivity", "PolicyActivity", "ReplicatorChildEventArgs", "RuleConditionReference", "SequenceActivity", "SequentialWorkflowActivity", "WebWorkflowRole", "WorkflowAuthorizationException", "WorkflowRole",
			"WorkflowRoleCollection", "WorkflowSubscriptionService"
		};

		// Token: 0x04019373 RID: 103283
		private string[] unSafeAuthorizedTypesInSysWFActivities = new string[]
		{
			"ActiveDirectoryRole", "ActiveDirectoryRoleFactory", "CodeActivity", "CodeCondition", "CompensatableSequenceActivity", "ConditionalEventArgs", "InvokeWebServiceActivity", "InvokeWebServiceEventArgs", "InvokeWorkflowActivity", "SetStateActivity",
			"SetStateEventArgs", "StateActivity", "StateActivityValidator", "StateFinalizationActivity", "StateInitializationActivity", "StateMachineWorkflowActivity", "StateMachineWorkflowInstance", "WebServiceFaultActivity", "WebServiceInputActivity", "WebServiceOutputActivity",
			"WorkflowWebService"
		};

		// Token: 0x04019374 RID: 103284
		private string[] safeAuthorizedTypesInSysWFComponentModel = new string[]
		{
			"Activity", "ActivityBind", "ActivityChangeAction", "ActivityCollection", "ActivityCollectionChangeEventArgs", "ActivityCondition", "ActivityExecutionContext", "ActivityExecutionContextManager", "ActivityExecutionStatusChangedEventArgs", "AddedActivityAction",
			"AlternateFlowActivityAttribute", "CancellationHandlerActivity", "CompositeActivity", "DependencyObject", "DependencyProperty", "FaultHandlerActivity", "FaultHandlersActivity", "PersistOnCloseAttribute", "PropertyMetadata", "QueueEventArgs",
			"RemovedActivityAction", "SynchronizationScopeActivity", "TerminateActivity", "ThrowActivity", "WorkflowChangeAction", "WorkflowChanges", "WorkflowParameterBinding", "WorkflowParameterBindingCollection", "WorkflowTerminatedException", "WorkflowMarkupSourceAttribute",
			"NullExtension"
		};

		// Token: 0x04019375 RID: 103285
		private string[] unSafeAuthorizedTypesInSysWFComponentModel = new string[] { "CompensatableTransactionScopeActivity", "CompensateActivity", "CompensationHandlerActivity", "SuspendActivity", "TransactionScopeActivity", "WorkflowTransactionOptions" };
	}
}
