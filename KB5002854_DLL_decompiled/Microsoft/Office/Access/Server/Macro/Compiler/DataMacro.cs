using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Serialization;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Access.Server.Quickflow.Compiler;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class DataMacro : IDisposable
{
	private const string BuildActivitiesAsmQualifier = "PublicKeyToken=71e9bce111e9429c";

	private const string NeutralActivitiesAsmQualifier = "PublicKeyToken=null";

	private MSysAsoItem m_item;

	private string m_macroAxl;

	private string m_macroName;

	private string m_macroNameEncoded;

	private string m_macroEvent;

	private List<Parameter> m_parameterDefs;

	private AxlMacroCompilationContext m_compilationContext;

	private bool m_disposed;

	private CompositeActivity m_workflowActivity;

	private RuleDefinitions m_ruleDefs;

	public CompositeActivity WorkflowActivity => m_workflowActivity;

	public RuleDefinitions RuleDefs => m_ruleDefs;

	public string MacroAxl => m_macroAxl;

	public string MacroName => m_macroName;

	public string MacroEvent => m_macroEvent;

	public string EntityName => m_item.Name;

	public MSysAso MSysAso => m_item.MSysAso;

	public bool IsQuickflow
	{
		get
		{
			if (MacroEvent != null)
			{
				return MacroEvent.StartsWith("Before", ignoreCase: true, Web.Locale);
			}
			return false;
		}
	}

	public SPWeb Web => m_item.Web;

	public List<Parameter> ParameterDefinitions => m_parameterDefs;

	public AxlMacroCompilationContext CompilationContext => m_compilationContext;

	internal string MacroEventOrName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_macroName))
			{
				return m_macroName;
			}
			return m_macroEvent;
		}
	}

	internal string EncodedMacroName
	{
		get
		{
			if (string.IsNullOrEmpty(m_macroNameEncoded))
			{
				m_macroNameEncoded = DataMacrosHelper.EncodeMacroName(MacroEventOrName);
			}
			return m_macroNameEncoded;
		}
	}

	public DataMacro(MSysAsoItem item, string macroAxl, string macroName, string macroEvent)
	{
		m_item = item;
		m_macroAxl = macroAxl;
		m_macroName = macroName;
		m_macroEvent = macroEvent;
	}

	~DataMacro()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public void SaveMacro(SPWeb web, WebPartPagesWebService assocService)
	{
		try
		{
			SPFolder workflowsFolder = MacroCompilationUtility.GetWorkflowsFolder(web);
			workflowsFolder.SubFolders.Add(GetWorkflowName());
			if (m_workflowActivity != null)
			{
				SaveWorkflow(web);
			}
			SaveRules(web, m_workflowActivity != null);
		}
		catch (Exception ex)
		{
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_MacroSaveFailed, ex, MacroEventOrName);
		}
		try
		{
			if (m_workflowActivity != null)
			{
				AssociateWorkflowWithList(web, assocService);
			}
			else
			{
				AssociateQuickflowWithList(web, assocService);
			}
		}
		catch (Exception ex2)
		{
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_MacroAssociationFailed, ex2, MacroEventOrName, m_item.Name);
		}
	}

	public string GetWorkflowName()
	{
		string macroName;
		if (m_macroEvent != null)
		{
			macroName = m_macroEvent;
		}
		else
		{
			if (m_macroName == null)
			{
				ULS.SendTraceTag(880441141u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Name of the event for the macro has to be specified.");
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			macroName = m_macroName;
		}
		return DataMacrosHelper.GetWorkflowName(GetList(), macroName);
	}

	public void CompileAsWorkflow()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		using (XmlReader xmlReader = Axl.CreateAxlReader(m_macroAxl, validate: false))
		{
			if (m_compilationContext == null)
			{
				m_compilationContext = new AxlMacroCompilationContext(this);
			}
			m_compilationContext.AddMacroToCompilationStack(EntityName, MacroEventOrName);
			xmlReader.Read();
			m_workflowActivity = (CompositeActivity)(RootWorkflowActivityWithData)AxlFragmentCompiler.GetFragmentCompiler("DataMacro").CompileXmlChunk(m_compilationContext, xmlReader);
			m_ruleDefs = m_compilationContext.RulesDefinitions;
			m_parameterDefs = m_compilationContext.TopMacroParameters;
		}
		if (GetTreeActivityCount(m_workflowActivity) > 1000)
		{
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_MacroActionsLimitExceeded);
		}
	}

	public ContextAwareSequenceActivity CompileMacroActionsAgainstContext(AxlMacroCompilationContext compilationContext, string providedParameters)
	{
		RootWorkflowActivityWithData val = null;
		compilationContext.AddMacroToCompilationStack(EntityName, MacroName);
		using (XmlReader xmlReader = Axl.CreateAxlReader(m_macroAxl, validate: false))
		{
			xmlReader.Read();
			Activity activity = AxlFragmentCompiler.GetFragmentCompiler("DataMacro").CompileXmlChunk(compilationContext, xmlReader);
			val = (RootWorkflowActivityWithData)(object)((activity is RootWorkflowActivityWithData) ? activity : null);
		}
		ContextAwareSequenceActivity result = ((CompositeActivity)(object)val).Activities[3] as ContextAwareSequenceActivity;
		MacroCompilationUtility.EnsureParametersAreValid(MacroName, compilationContext.TopMacroParameters, providedParameters);
		compilationContext.PopTopMacroFromCompilationStack();
		return result;
	}

	public void CompileAsQuickflow()
	{
		XmlReader xmlReader = null;
		QuickflowCompilationContext quickflowCompilationContext = new QuickflowCompilationContext(MacroEventOrName);
		try
		{
			string markup = "<DataMacros xmlns=\"http://schemas.microsoft.com/office/accessservices/2009/11/application\">" + m_macroAxl + "</DataMacros>";
			xmlReader = Axl.CreateAxlReader(markup, validate: true);
			xmlReader.Read();
			List<CodeStatement> list = QuickflowCompilerBase.QuickflowCompilers["DataMacro"].CompileXmlChunk(xmlReader, quickflowCompilationContext);
			string workflowName = GetWorkflowName();
			RuleDefinitions ruleDefinitions = new RuleDefinitions();
			ruleDefinitions.RuleSets.Add(new RuleSet(workflowName));
			Rule rule = new Rule();
			rule.Name = workflowName;
			rule.Condition = new RuleExpressionCondition("RootCondition_" + workflowName, new CodePrimitiveExpression(true));
			foreach (CodeStatement item in list)
			{
				rule.ThenActions.Add(new RuleStatementAction(item));
			}
			ruleDefinitions.RuleSets[0].Rules.Add(rule);
			foreach (RuleSet ruleSet in quickflowCompilationContext.RuleSets)
			{
				ruleDefinitions.RuleSets.Add(ruleSet);
			}
			m_ruleDefs = ruleDefinitions;
		}
		finally
		{
			((IDisposable)xmlReader)?.Dispose();
		}
	}

	public void RecompileAsWorkflow()
	{
		if (m_compilationContext != null)
		{
			m_compilationContext.Dispose();
			m_compilationContext = null;
		}
		if (m_workflowActivity != null)
		{
			m_workflowActivity.Dispose();
			m_workflowActivity = null;
		}
		m_ruleDefs = null;
		CompileAsWorkflow();
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!m_disposed && disposing)
		{
			if (m_workflowActivity != null)
			{
				m_workflowActivity.Dispose();
			}
			if (m_compilationContext != null)
			{
				m_compilationContext.Dispose();
			}
		}
		m_disposed = true;
	}

	private static int GetTreeActivityCount(Activity activity)
	{
		int num = 1;
		if (activity is CompositeActivity { Activities: not null } compositeActivity)
		{
			foreach (Activity activity2 in compositeActivity.Activities)
			{
				num += GetTreeActivityCount(activity2);
			}
		}
		return num;
	}

	private void AttachDataMacrosEventReceivers(SPList list)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SPEventReceiverType[] requiredEventReceiverType = GetRequiredEventReceiverType();
		SPEventReceiverType[] array = requiredEventReceiverType;
		foreach (SPEventReceiverType receiverType in array)
		{
			EventReceiverUtilities.AttachReceiver(list, receiverType, typeof(AccessServicesListEventReceiver), 32767);
		}
	}

	private void SaveRules(SPWeb web, bool rulesForWorkflow)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		TextWriter textWriter = null;
		XmlWriter xmlWriter = null;
		string workflowName = GetWorkflowName();
		try
		{
			textWriter = new StringWriter(CultureInfo.InvariantCulture);
			xmlWriter = new XmlTextWriter(textWriter);
			WorkflowMarkupSerializer workflowMarkupSerializer = new WorkflowMarkupSerializer();
			workflowMarkupSerializer.Serialize(xmlWriter, m_ruleDefs);
			string text = textWriter.ToString();
			if (rulesForWorkflow)
			{
				string text2 = typeof(WorkflowCodeTypeReferenceExpression).Assembly.ToString();
				string newValue = text2.Replace("PublicKeyToken=71e9bce111e9429c", "PublicKeyToken=null");
				text = text.Replace(text2, newValue);
			}
			Encoding encoding = new UTF8Encoding();
			SPFolder val = null;
			SPFolder workflowsFolder = MacroCompilationUtility.GetWorkflowsFolder(web);
			val = workflowsFolder.SubFolders[workflowName];
			foreach (SPFile item in (SPBaseCollection)val.Files)
			{
				SPFile val2 = item;
				if (val2.Name == "m.xoml.rules")
				{
					val2.Delete();
				}
			}
			val.Files.Add("m.xoml.rules", encoding.GetBytes(text));
		}
		finally
		{
			textWriter?.Close();
			xmlWriter?.Close();
		}
	}

	private void SaveWorkflow(SPWeb web)
	{
		using TextWriter textWriter = new StringWriter(CultureInfo.InvariantCulture);
		using XmlWriter xmlWriter = new XmlTextWriter(textWriter);
		WorkflowMarkupSerializer workflowMarkupSerializer = new WorkflowMarkupSerializer();
		workflowMarkupSerializer.Serialize(xmlWriter, m_workflowActivity);
		xmlWriter.Flush();
		SPFolder workflowsFolder = MacroCompilationUtility.GetWorkflowsFolder(web);
		Encoding encoding = new UTF8Encoding();
		SPFolder val = null;
		string s = textWriter.ToString().Replace("PublicKeyToken=71e9bce111e9429c", "PublicKeyToken=null");
		string workflowName = GetWorkflowName();
		val = workflowsFolder.SubFolders[workflowName];
		val.Files.Add("m.xoml", encoding.GetBytes(s));
	}

	private void AssociateQuickflowWithList(SPWeb web, WebPartPagesWebService assocService)
	{
		SPList list = GetList();
		string text = list.ID.ToString();
		string text2 = web.Lists["Macros"].ID.ToString();
		string workflowName = GetWorkflowName();
		StringBuilder stringBuilder = new StringBuilder(4096);
		SPFolder val = web.Lists["Macros"].RootFolder.SubFolders[workflowName];
		int iD = ((SPItem)val.Files["m.xoml.rules"].Item).ID;
		string format = "<WorkflowConfig><Template Type=\"RulesOnly\" BaseID=\"{0}\" DocLibID=\"{1}\" RulesID=\"{3}\" RulesVersion=\"{4}\" Ruleset=\"{7}\" ></Template><Association ListID=\"{2}\" TaskListID=\"{5}\" HistoryListID=\"{6}\"></Association></WorkflowConfig>";
		string[] args = new string[8]
		{
			"{" + Guid.NewGuid().ToString() + "}",
			"{" + text2 + "}",
			"{" + text + "}",
			iD.ToString(CultureInfo.InvariantCulture),
			"V1.0",
			"{" + web.Lists["AccsrvWorkflowsTasks"].ID.ToString() + "}",
			"{" + web.Lists["AccsrvWorkflowsHistory"].ID.ToString() + "}",
			workflowName
		};
		stringBuilder.AppendFormat(format, args);
		SPFile val2 = null;
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		val2 = val.Files.Add("m.workflow.config.xml", uTF8Encoding.GetBytes(stringBuilder.ToString()));
		assocService.AssociateWorkflowMarkup(val2.Url, "V1.0");
		AttachDataMacrosEventReceivers(list);
	}

	private void AssociateWorkflowWithList(SPWeb web, WebPartPagesWebService assocService)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected O, but got Unknown
		SPList list = GetList();
		string text = list.ID.ToString();
		string text2 = web.Lists["Macros"].ID.ToString();
		string workflowName = GetWorkflowName();
		StringBuilder stringBuilder = new StringBuilder(4096);
		string format = "<WorkflowConfig><Template BaseID=\"{0}\" DocLibID=\"{1}\" XomlHref=\"{2}/{3}/{7}\" XomlVersion=\"V1.0\" RulesHref=\"{2}/{3}/{8}\" RulesVersion=\"V1.0\" ></Template><Association ListID=\"{4}\" TaskListID=\"{5}\" HistoryListID=\"{6}\" StartManually=\"true\"></Association><ContentTypes></ContentTypes><Initiation URL=\"{2}/{3}/{9}\" ><Fields /><Parameters></Parameters></Initiation><MetaData><HasTaskList>false</HasTaskList><HasHistoryList>false</HasHistoryList><HasStatusColumn>false</HasStatusColumn></MetaData></WorkflowConfig>";
		string[] args = new string[10]
		{
			"{" + Guid.NewGuid().ToString() + "}",
			"{" + text2 + "}",
			"Macros",
			workflowName,
			"{" + text + "}",
			"{" + web.Lists["AccsrvWorkflowsTasks"].ID.ToString() + "}",
			"{" + web.Lists["AccsrvWorkflowsHistory"].ID.ToString() + "}",
			"m.xoml",
			"m.xoml.rules",
			"m.aspx"
		};
		stringBuilder.AppendFormat(format, args);
		SPFile val = null;
		SPFolder val2 = MacroCompilationUtility.GetWorkflowsFolder(web).SubFolders[workflowName];
		foreach (SPFile item in (SPBaseCollection)val2.Files)
		{
			SPFile val3 = item;
			if (val3.Name == "m.xoml.wfconfig.xml")
			{
				val3.Delete();
			}
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		val = val2.Files.Add("m.xoml.wfconfig.xml", uTF8Encoding.GetBytes(stringBuilder.ToString()));
		assocService.AssociateWorkflowMarkup(val.Url, "V1.0");
		int num = 0;
		foreach (SPEventReceiverDefinition item2 in (SPBaseCollection)list.EventReceivers)
		{
			SPEventReceiverDefinition val4 = item2;
			if (num < val4.SequenceNumber)
			{
				num = val4.SequenceNumber;
			}
		}
		if (m_macroEvent != null)
		{
			AttachDataMacrosEventReceivers(list);
		}
	}

	private SPEventReceiverType[] GetRequiredEventReceiverType()
	{
		if (m_macroEvent.Equals("BeforeChange", StringComparison.OrdinalIgnoreCase))
		{
			return (SPEventReceiverType[])(object)new SPEventReceiverType[2]
			{
				(SPEventReceiverType)1,
				(SPEventReceiverType)2
			};
		}
		if (m_macroEvent.Equals("BeforeDelete", StringComparison.OrdinalIgnoreCase))
		{
			return (SPEventReceiverType[])(object)new SPEventReceiverType[1] { (SPEventReceiverType)3 };
		}
		if (m_macroEvent.Equals("AfterInsert", StringComparison.OrdinalIgnoreCase))
		{
			return (SPEventReceiverType[])(object)new SPEventReceiverType[2]
			{
				(SPEventReceiverType)10001,
				(SPEventReceiverType)1
			};
		}
		if (m_macroEvent.Equals("AfterUpdate", StringComparison.OrdinalIgnoreCase))
		{
			return (SPEventReceiverType[])(object)new SPEventReceiverType[2]
			{
				(SPEventReceiverType)10002,
				(SPEventReceiverType)2
			};
		}
		if (m_macroEvent.Equals("AfterDelete", StringComparison.OrdinalIgnoreCase))
		{
			return (SPEventReceiverType[])(object)new SPEventReceiverType[2]
			{
				(SPEventReceiverType)3,
				(SPEventReceiverType)10003
			};
		}
		ULS.SendTraceTag(880441142u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Unrecognized event " + m_macroEvent);
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidEventName, m_macroEvent);
	}

	private SPList GetList()
	{
		SPListCollection lists = Web.Lists;
		return MacroCompilationUtility.FindList(lists, m_item.Name);
	}
}
