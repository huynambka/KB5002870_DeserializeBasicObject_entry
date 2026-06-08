using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[PersistOnClose]
public class InitializeMacroActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty WorkflowPropertiesProperty = DependencyProperty.Register("WorkflowProperties", typeof(SPWorkflowActivationProperties), typeof(InitializeMacroActivity));

	public static DependencyProperty ListProperty = DependencyProperty.Register("List", typeof(string), typeof(InitializeMacroActivity));

	public static DependencyProperty ItemProperty = DependencyProperty.Register("Item", typeof(int), typeof(InitializeMacroActivity));

	public static DependencyProperty ExpectedParametersProperty = DependencyProperty.Register("ExpectedParameters", typeof(string), typeof(InitializeMacroActivity));

	[ValidationOption(ValidationOption.Required)]
	public SPWorkflowActivationProperties WorkflowProperties
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (SPWorkflowActivationProperties)GetValue(WorkflowPropertiesProperty);
		}
		set
		{
			SetValue(WorkflowPropertiesProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string List
	{
		get
		{
			return (string)GetValue(ListProperty);
		}
		set
		{
			SetValue(ListProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public int Item
	{
		get
		{
			return (int)GetValue(ItemProperty);
		}
		set
		{
			SetValue(ItemProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ExpectedParameters
	{
		get
		{
			return (string)GetValue(ExpectedParametersProperty);
		}
		set
		{
			SetValue(ExpectedParametersProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		WorkflowInitiationData workflowInitiationData = null;
		try
		{
			ULS.PerfmonIncrement(PCID.As14MacrosRunning, 1L);
			workflowInitiationData = ExtractWorkflowInitData(WorkflowProperties.InitiationData);
			if (DataMacrosHelper.IsAfterEventMacro(workflowInitiationData.MacroName))
			{
				DataMacrosHelper.OnAfterEventStarted(workflowInitiationData.MacroInstanceId);
			}
			SPWeb web = base.__Context.Web;
			SPList val = web.Lists[workflowInitiationData.ListID];
			if (!string.IsNullOrEmpty(workflowInitiationData.MacroInstanceId))
			{
				ULS.SendTraceTag(1684632117u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "In InitializeMacroActivity: AssociationName '{0}', MacroInstanceId '{1}', UserName '{2}'", base.__Context.AssociationTitle, workflowInitiationData.MacroInstanceId, (web.CurrentUser != null) ? ((SPPrincipal)web.CurrentUser).LoginName : "<Anonymous User>");
			}
			else
			{
				ULS.SendTraceTag(1680893558u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "In InitializeMacroActivity: AssociationName '{0}', UserName '{1}'", base.__Context.AssociationTitle, (web.CurrentUser != null) ? ((SPPrincipal)web.CurrentUser).LoginName : "<Anonymous User>");
			}
			StringComparer comparer = StringComparer.Create(web.Locale, ignoreCase: true);
			base.__MacroExecutionContext = new MacroExecutionContext(val.Title, comparer, workflowInitiationData);
			List<Parameter> list = null;
			Dictionary<string, object> dictionary = null;
			if (ExpectedParameters != null)
			{
				list = MacroAxlParserHelper.ParseParameters(ExpectedParameters);
				dictionary = list.ToDictionary((Parameter param) => param.Name, (Parameter param) => (object)null, StringComparer.Create(web.Locale, ignoreCase: true));
			}
			if (workflowInitiationData.MacroParameters != null && dictionary != null)
			{
				KeyValuePair[] macroParameters = workflowInitiationData.MacroParameters;
				for (int num = 0; num < macroParameters.Length; num++)
				{
					KeyValuePair keyValuePair = macroParameters[num];
					dictionary[(string)keyValuePair.Key] = keyValuePair.Value;
				}
			}
			if (list != null)
			{
				foreach (Parameter expectedParam in list)
				{
					if (workflowInitiationData.MacroParameters == null || !workflowInitiationData.MacroParameters.Any((KeyValuePair kvp) => string.Compare((string)kvp.Key, expectedParam.Name, ignoreCase: true, web.Locale) == 0))
					{
						throw MacroExecutionException.CreateMacroExecutionException(-8408, AccessServerMessageId.MacroExecutionException_MissingParameterToDataMacro, expectedParam.Name);
					}
				}
			}
			base.__MacroExecutionContext.PushInitialFrame(comparer, dictionary);
			List = workflowInitiationData.ListID.ToString();
			if (DataMacrosHelper.IsAfterEventMacro(workflowInitiationData.MacroName))
			{
				PrepareFieldValueItemStackEntry(workflowInitiationData, val, comparer);
				PrepareListItemStackEntry(workflowInitiationData, val, comparer);
			}
		}
		catch (Exception ex)
		{
			try
			{
				if (ex is AccessServerMessageIdException)
				{
					ULS.SendTraceTag(1700948533u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Recognized exception trying to initialize macro instance: '{0}'", ex.Message);
				}
				else
				{
					ULS.SendExceptionTag(1650948665u, ULSCat.msoulscat_ACCSRV14_Data, ex, "InitializeMacroActivity '{0}' failed. ", base.Name);
				}
				MacroExecutionException ex2 = MacroExecutionException.CreateMacroExecutionException(ex, null, null, -4002, AccessServerMessageId.MacroExecutionException_FailedToStartMacro);
				MacroExecutionContext.HandleActivityException(ex2, base.__MacroExecutionContext);
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(1698182964u, ULSCat.msoulscat_ACCSRV14_Data, ex3, "Failure in fault handler in InitializeMacroActivity '{0}'. ", base.Name);
			}
		}
		return ActivityExecutionStatus.Closed;
	}

	private static WorkflowInitiationData ExtractWorkflowInitData(string initDataString)
	{
		string s = "";
		using (StringReader input = new StringReader(initDataString))
		{
			using XmlReader xmlReader = XmlReader.Create(input);
			xmlReader.ReadToDescendant("AccsrvMacroInitData");
			xmlReader.ReadStartElement();
			s = xmlReader.ReadString();
		}
		WorkflowInitiationData workflowInitiationData = null;
		using StringReader input2 = new StringReader(s);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(WorkflowInitiationData));
		XmlReader xmlReader2 = XmlReader.Create(input2, new XmlReaderSettings
		{
			XmlResolver = null
		});
		return (WorkflowInitiationData)xmlSerializer.Deserialize(xmlReader2);
	}

	private void PrepareFieldValueItemStackEntry(WorkflowInitiationData initData, SPList list, StringComparer comparer)
	{
		FieldValueItemStackEntry fieldValueItemStackEntry = null;
		fieldValueItemStackEntry = ((!(initData.MacroName == "AfterInsert")) ? new FieldValueItemStackEntry(list.ParentWeb, initData, "Old", comparer) : new FieldValueItemStackEntry(list.ParentWeb, "Old", initData.ListID, comparer));
		base.__MacroExecutionContext.ItemStack.Push(fieldValueItemStackEntry, isForEachRecord: false);
	}

	private void PrepareListItemStackEntry(WorkflowInitiationData initData, SPList list, StringComparer comparer)
	{
		ItemStackEntryBase itemStackEntryBase = null;
		if (initData.MacroName != "AfterDelete")
		{
			Item = initData.ItemID;
			itemStackEntryBase = ((!(initData.MacroName == "AfterUpdate")) ? new NewListItemStackEntry(list, initData.ItemID, list.Title, comparer, initData.NewItemFields) : new NewListItemStackEntry(list, initData.ItemID, list.Title, comparer, initData.OldItemFields, initData.NewItemFields));
		}
		else
		{
			itemStackEntryBase = new FieldValueItemStackEntry(list.ParentWeb, list.Title, initData.ListID, comparer);
		}
		base.__MacroExecutionContext.ItemStack.Push(itemStackEntryBase, isForEachRecord: false);
	}
}
