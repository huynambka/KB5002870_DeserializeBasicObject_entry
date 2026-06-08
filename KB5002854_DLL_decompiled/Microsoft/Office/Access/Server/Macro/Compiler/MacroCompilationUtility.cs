using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using System.Workflow.Activities.Rules;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.Quickflow.Compiler;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class MacroCompilationUtility : IDisposable
{
	private const string RootActivityClassName = "Microsoft.SharePoint.WorkflowActions.RootWorkflowActivityWithData";

	private const string RootActivityAsmName = "Microsoft.SharePoint.WorkflowActions";

	private const string NeutralSharepointAsmNamespaceQualifier = "xmlns:ns2=\"clr-namespace:Microsoft.SharePoint.WorkflowActions;Assembly=Microsoft.SharePoint.WorkflowActions, Version=16.0.0.0, Culture=neutral, PublicKeyToken=null\" />";

	private const string BuildSharepointAsmNamespaceQualifier = "xmlns:ns2=\"clr-namespace:Microsoft.SharePoint.WorkflowActions;Assembly=Microsoft.SharePoint.WorkflowActions, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />";

	private WebPartPagesWebService m_partsService;

	private SPWeb m_web;

	private bool m_disposed;

	internal WebPartPagesWebService WebPartPagesWebService
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			if (m_partsService == null)
			{
				m_partsService = new WebPartPagesWebService(Web);
			}
			return m_partsService;
		}
	}

	private SPWeb Web => m_web;

	private SPFolder WorkflowsFolder => GetWorkflowsFolder(Web);

	internal MacroCompilationUtility(SPWeb web)
	{
		m_web = web;
	}

	public void CompileEntityItem(MSysAsoItem item)
	{
		try
		{
			CompileEntityDataMacros(item);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(964324919u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Compilation of entity item {0} failed with error: {1}", item.Name, ex);
			throw;
		}
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_web != null)
			{
				m_web.Dispose();
			}
			if (m_partsService != null)
			{
				((MarshalByValueComponent)(object)m_partsService).Dispose();
			}
			m_disposed = true;
		}
	}

	internal static SPFile TryGetFile(SPFolder parentFolder, string filename)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPFile item in (SPBaseCollection)parentFolder.Files)
		{
			SPFile val = item;
			if (val.Name == filename)
			{
				return val;
			}
		}
		return null;
	}

	internal static SPFolder TryGetFolder(SPFolder parentFolder, string subfolder)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPFolder item in (SPBaseCollection)parentFolder.SubFolders)
		{
			SPFolder val = item;
			if (val.Name == subfolder)
			{
				return val;
			}
		}
		return null;
	}

	internal static SPFolder GetWorkflowsFolder(SPWeb web)
	{
		SPList obj = web.Lists["Macros"];
		SPDocumentLibrary val = (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
		return ((SPList)val).RootFolder;
	}

	internal static SPList FindList(SPListCollection listColl, string listName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (SPList item in (SPBaseCollection)listColl)
		{
			SPList val = item;
			if (val.Title == listName)
			{
				return val;
			}
		}
		ULS.SendTraceTag(880441186u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "List with the name " + listName + " not found");
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
	}

	internal static Rule CreateRuleWithCondition(string condition, string rulesetName)
	{
		Rule rule = new Rule();
		rule.Name = "__rule_" + rulesetName;
		rule.Condition = new RuleExpressionCondition("__condition_" + rulesetName, Microsoft.Office.Access.Server.Quickflow.Compiler.ConditionalBlockCompiler.CompileConditionEvaluation(condition));
		return rule;
	}

	internal void EnsureAllEntityMacrosDeleted(string entityName)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		SPFolder workflowsFolder = WorkflowsFolder;
		SPList bindableList = Web.GetBindableList(entityName);
		EventReceiverUtilities.DetachAllReceivers(bindableList, typeof(AccessServicesListEventReceiver));
		string workflowNamePrefix = DataMacrosHelper.GetWorkflowNamePrefix(bindableList);
		List<SPWorkflowAssociation> list = new List<SPWorkflowAssociation>(((SPBaseCollection)bindableList.WorkflowAssociations).Count);
		foreach (SPWorkflowAssociation item in (SPBaseCollection)bindableList.WorkflowAssociations)
		{
			SPWorkflowAssociation val = item;
			if (val.Name.StartsWith(workflowNamePrefix, StringComparison.Ordinal))
			{
				list.Add(val);
			}
		}
		foreach (SPWorkflowAssociation item2 in list)
		{
			bindableList.WorkflowAssociations.Remove(item2);
		}
		List<SPFolder> list2 = new List<SPFolder>();
		foreach (SPFolder item3 in (SPBaseCollection)workflowsFolder.SubFolders)
		{
			SPFolder val2 = item3;
			if (val2.Name.StartsWith(workflowNamePrefix, StringComparison.Ordinal))
			{
				list2.Add(val2);
			}
		}
		foreach (SPFolder item4 in list2)
		{
			int count = ((SPBaseCollection)item4.Files).Count;
			for (int i = 0; i < count; i++)
			{
				item4.Files[0].Delete();
			}
			item4.Delete();
		}
	}

	internal static DataMacro GetDataMacro(MSysAso msysAso, string tableName, string macroName)
	{
		if (!(msysAso.FindItem(tableName, AccessServerObjectType.Entity) is MSysAsoItem item))
		{
			throw new MacroCompilationException(AccessServerMessageId.MacroExecutionException_InvalidObject, tableName);
		}
		Dictionary<string, DataMacro> dictionary = ParseMacros(item);
		DataMacro value = null;
		if (!dictionary.TryGetValue(macroName, out value))
		{
			throw new MacroCompilationException(AccessServerMessageId.MacroExecutionException_InvalidObject, macroName);
		}
		return value;
	}

	internal static void EnsureParametersAreValid(string referencedMacroName, List<Parameter> expectedParams, string providedParamsXml)
	{
		List<Parameter> list = null;
		if (providedParamsXml != null)
		{
			list = MacroAxlParserHelper.ParseParameters(providedParamsXml);
			foreach (Parameter item in list)
			{
				if (expectedParams == null || !expectedParams.Select((Parameter par) => par.Name).Contains(item.Name, StringComparer.CurrentCultureIgnoreCase))
				{
					throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidParameter, item.Name, referencedMacroName);
				}
			}
			if (list.Count != expectedParams.Count)
			{
				throw new MacroCompilationException(AccessServerMessageId.QueryException_RequiredParameterNotSupplied);
			}
		}
		else if (expectedParams != null && expectedParams.Count > 0)
		{
			throw new MacroCompilationException(AccessServerMessageId.QueryException_RequiredParameterNotSupplied);
		}
	}

	private static Dictionary<string, DataMacro> ParseMacros(MSysAsoItem item)
	{
		Dictionary<string, DataMacro> dictionary = new Dictionary<string, DataMacro>();
		StringReader stringReader = null;
		XmlReader xmlReader = null;
		string text = item.ServerObject.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return dictionary;
		}
		try
		{
			stringReader = new StringReader(text);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);
			bool flag;
			for (flag = xmlReader.Read(); flag && (xmlReader.Name != "DataMacros" || xmlReader.NodeType != XmlNodeType.Element); flag = xmlReader.Read())
			{
			}
			if (!flag)
			{
				return dictionary;
			}
			if (xmlReader.Read())
			{
				while (xmlReader.NodeType != XmlNodeType.EndElement)
				{
					string attribute = xmlReader.GetAttribute("Name");
					string attribute2 = xmlReader.GetAttribute("Event");
					string macroAxl = xmlReader.ReadOuterXml();
					dictionary.Add((attribute == null) ? attribute2 : attribute, new DataMacro(item, macroAxl, attribute, attribute2));
				}
			}
		}
		finally
		{
			xmlReader?.Close();
			stringReader?.Close();
		}
		return dictionary;
	}

	private void CompileEntityDataMacros(MSysAsoItem item)
	{
		Dictionary<string, DataMacro> dictionary = ParseMacros(item);
		try
		{
			foreach (KeyValuePair<string, DataMacro> item2 in dictionary)
			{
				DataMacro value = item2.Value;
				try
				{
					if (item2.Value.IsQuickflow)
					{
						value.CompileAsQuickflow();
					}
					else
					{
						value.CompileAsWorkflow();
					}
				}
				catch (Exception ex)
				{
					throw CreateMacroCompilationExceptionWithName(value.MacroEventOrName, ex);
				}
			}
			foreach (KeyValuePair<string, DataMacro> item3 in dictionary)
			{
				DataMacro value2 = item3.Value;
				try
				{
					value2.SaveMacro(Web, WebPartPagesWebService);
				}
				catch (Exception ex2)
				{
					throw CreateMacroCompilationExceptionWithName(value2.MacroEventOrName, ex2);
				}
			}
		}
		finally
		{
			foreach (KeyValuePair<string, DataMacro> item4 in dictionary)
			{
				item4.Value.Dispose();
			}
		}
	}

	private static MacroCompilationException CreateMacroCompilationExceptionWithName(string macroEventOrName, Exception ex)
	{
		if (ex is XmlException ex2)
		{
			return new MacroCompilationException(macroEventOrName, AccessServerMessageId.MacroCompilationException_InvalidAxl, ex2);
		}
		if (ex is AccessServerMessageIdException ex3)
		{
			return new MacroCompilationException(macroEventOrName, ex3.ExceptionMessage);
		}
		return new MacroCompilationException(macroEventOrName, AccessServerMessageId.ObjectCompilation_ObjectCompilationFailed, ex, macroEventOrName);
	}
}
