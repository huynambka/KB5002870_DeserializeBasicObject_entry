using System;
using System.Collections.ObjectModel;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Serialization;
using System.Workflow.Runtime;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class MacroFragmentCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		if (axlReader.NodeType != XmlNodeType.Element || axlReader.Name != "DataMacro")
		{
			ULS.SendTraceTag(880441188u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "<macro/> clause is expected.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		axlReader.ReadStartElement();
		if (axlReader.Name == "Parameters")
		{
			context.TopMacroParameters = MacroAxlParserHelper.ParseParameters(axlReader);
		}
		RootWorkflowActivityWithData val = (context.RootActivity = new RootWorkflowActivityWithData());
		((Collection<WorkflowDataField>)(object)val.WorkflowFields).Add(new WorkflowDataField("__list", typeof(string).FullName));
		((Collection<WorkflowDataField>)(object)val.WorkflowFields).Add(new WorkflowDataField("__item", typeof(int).FullName));
		((Collection<WorkflowDataField>)(object)val.WorkflowFields).Add(new WorkflowDataField("__context", typeof(WorkflowContext).FullName));
		((Collection<WorkflowDataField>)(object)val.WorkflowFields).Add(new WorkflowDataField("__initParams", typeof(SPWorkflowActivationProperties).FullName));
		((Collection<WorkflowDataField>)(object)val.WorkflowFields).Add(new WorkflowDataField("__workflowId", typeof(Guid).FullName));
		((Collection<WorkflowDataField>)(object)val.WorkflowFields).Add(new WorkflowDataField("__macroExecutionContext", typeof(MacroExecutionContext).FullName));
		((Activity)(object)val).Name = "ROOT";
		((DependencyObject)(object)val).SetValue(WorkflowMarkupSerializer.XClassProperty, (object)"Microsoft.SharePoint.Workflow.ROOT");
		OnWorkflowActivated val3 = new OnWorkflowActivated();
		((Activity)(object)val3).Name = context.GetNextActivityID();
		((DependencyObject)(object)val3).SetBinding(OnWorkflowActivated.WorkflowIdProperty, new ActivityBind(((Activity)(object)val).Name, "__workflowId"));
		((DependencyObject)(object)val3).SetBinding(OnWorkflowActivated.WorkflowPropertiesProperty, new ActivityBind(((Activity)(object)val).Name, "__initParams"));
		((HandleExternalEventActivity)(object)val3).CorrelationToken = new CorrelationToken();
		((HandleExternalEventActivity)(object)val3).CorrelationToken.Name = "refObject";
		((HandleExternalEventActivity)(object)val3).CorrelationToken.OwnerActivityName = ((Activity)(object)val).Name;
		((HandleExternalEventActivity)(object)val3).EventName = null;
		ApplyActivation val4 = new ApplyActivation();
		((Activity)(object)val4).Name = context.GetNextActivityID();
		((DependencyObject)(object)val4).SetBinding(ApplyActivation.__ContextProperty, new ActivityBind(((Activity)(object)val).Name, "__context"));
		((DependencyObject)(object)val4).SetBinding(ApplyActivation.__WorkflowPropertiesProperty, new ActivityBind(((Activity)(object)val).Name, "__initParams"));
		((CompositeActivity)(object)val).Activities.Add((Activity)(object)val3);
		((CompositeActivity)(object)val).Activities.Add((Activity)(object)val4);
		InitializeMacroActivity initializeMacroActivity = new InitializeMacroActivity();
		initializeMacroActivity.Name = context.GetNextActivityID();
		initializeMacroActivity.SetBinding(BaseAccessServicesActionActivity.__ContextProperty, new ActivityBind(((Activity)(object)val).Name, "__context"));
		initializeMacroActivity.SetBinding(BaseAccessServicesActionActivity.__MacroExecutionContextProperty, new ActivityBind(((Activity)(object)val).Name, "__macroExecutionContext"));
		initializeMacroActivity.SetBinding(InitializeMacroActivity.WorkflowPropertiesProperty, new ActivityBind(((Activity)(object)val).Name, "__initParams"));
		initializeMacroActivity.SetBinding(InitializeMacroActivity.ListProperty, new ActivityBind(((Activity)(object)val).Name, "__list"));
		initializeMacroActivity.SetBinding(InitializeMacroActivity.ItemProperty, new ActivityBind(((Activity)(object)val).Name, "__item"));
		if (context.TopMacroParameters != null)
		{
			initializeMacroActivity.ExpectedParameters = MacroAxlParserHelper.GetParametersAsXml(context.TopMacroParameters);
		}
		((CompositeActivity)(object)val).Activities.Add(initializeMacroActivity);
		while (axlReader.NodeType == XmlNodeType.Element)
		{
			Activity item = AxlFragmentCompiler.GetFragmentCompiler(axlReader.Name).CompileXmlChunk(context, axlReader);
			((CompositeActivity)(object)val).Activities.Add(item);
		}
		axlReader.ReadEndElement();
		FinalizeMacroActivity finalizeMacroActivity = new FinalizeMacroActivity();
		finalizeMacroActivity.Name = context.GetNextActivityID();
		finalizeMacroActivity.SetBinding(BaseAccessServicesActionActivity.__ContextProperty, new ActivityBind(((Activity)(object)val).Name, "__context"));
		finalizeMacroActivity.SetBinding(BaseAccessServicesActionActivity.__MacroExecutionContextProperty, new ActivityBind(((Activity)(object)val).Name, "__macroExecutionContext"));
		((CompositeActivity)(object)val).Activities.Add(finalizeMacroActivity);
		return (Activity)(object)val;
	}
}
