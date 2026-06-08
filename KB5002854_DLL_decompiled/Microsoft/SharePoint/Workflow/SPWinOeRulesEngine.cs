using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel.Serialization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

internal class SPWinOeRulesEngine : SPWorkflowEngineBase
{
	private static Hashtable s_cachedRuleDefinitions;

	private SPWorkflowRulesTypeProvider m_typeProvider;

	public static Hashtable CachedRuleDefinitions
	{
		get
		{
			if (s_cachedRuleDefinitions == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (s_cachedRuleDefinitions == null)
					{
						s_cachedRuleDefinitions = Hashtable.Synchronized(new Hashtable());
					}
				}
			}
			return s_cachedRuleDefinitions;
		}
	}

	public override bool IsGlobal => true;

	public override bool IsReentrant => true;

	public SPWinOeRulesEngine()
		: base("SPWinOeRulesEngine")
	{
	}

	internal override SPWorkflow CreateWorkflow(object context, SPWorkflowAssociation assoc, SPWorkflowEvent startEvent, bool bCreateOnly)
	{
		SPWeb parentWeb = assoc.ParentWeb;
		Guid docLibID = Guid.Empty;
		int xomlID = 0;
		int xomlVer = 0;
		int rulesID = 0;
		int rulesVer = 0;
		object obj = null;
		string codeBesideClass = assoc.TemplateIdSet.CodeBesideClass;
		Type typeFromHandle = typeof(object);
		if (startEvent == null)
		{
			throw new SPException("Could not process empty events for this rules workflow.");
		}
		if (startEvent.EventData == null || startEvent.EventData.Length < 2)
		{
			throw new SPException();
		}
		obj = startEvent.EventData[1];
		typeFromHandle = obj.GetType();
		if (!SPWorkflowNoCodeSupport.ConvertAssmNameToXomlAndRulesInfo(assoc.TemplateIdSet.CodeBesideAssm, out docLibID, out xomlID, out xomlVer, out rulesID, out rulesVer))
		{
			throw new SPException("Could not load the rules file for this rules workflow.");
		}
		string codeBesideAssm = assoc.TemplateIdSet.CodeBesideAssm;
		RuleDefinitions ruleDefinitions = (RuleDefinitions)CachedRuleDefinitions[codeBesideAssm];
		if (ruleDefinitions == null)
		{
			int userid = -1;
			DateTime lastModified = DateTime.Now;
			byte[] bytes = SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(parentWeb, docLibID, rulesID, rulesVer, out userid, out lastModified);
			Encoding uTF = Encoding.UTF8;
			StringReader input = new StringReader(uTF.GetString(bytes));
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(uTF.GetString(bytes))))
			{
				if (!SPNoCodeXomlCompiler.IsGoodWorkflow(xmlReader, parentWeb))
				{
					throw new SPException("The rules file is not a valid rules file.");
				}
			}
			SPUtility.InitializeWorkflowTypeAuthorizer();
			WorkflowMarkupSerializer workflowMarkupSerializer = new WorkflowMarkupSerializer();
			ruleDefinitions = workflowMarkupSerializer.Deserialize(xmlTextReader) as RuleDefinitions;
			lock (CachedRuleDefinitions.SyncRoot)
			{
				RuleDefinitions ruleDefinitions2 = (RuleDefinitions)CachedRuleDefinitions[codeBesideAssm];
				if (ruleDefinitions2 == null)
				{
					CachedRuleDefinitions.Add(codeBesideAssm, ruleDefinitions);
				}
				else
				{
					ruleDefinitions = ruleDefinitions2;
				}
			}
		}
		foreach (RuleSet ruleSet in ruleDefinitions.RuleSets)
		{
			ruleSet.ChainingBehavior = RuleChainingBehavior.None;
		}
		if (m_typeProvider == null)
		{
			m_typeProvider = new SPWorkflowRulesTypeProvider(typeFromHandle, parentWeb);
		}
		else
		{
			m_typeProvider.RebaseType(typeFromHandle);
		}
		RuleValidation validation = new RuleValidation(typeFromHandle, m_typeProvider);
		RuleExecution ruleExecution = new RuleExecution(validation, obj, null);
		foreach (RuleSet ruleSet2 in ruleDefinitions.RuleSets)
		{
			if (string.IsNullOrEmpty(codeBesideClass) || ruleSet2.Name == codeBesideClass)
			{
				ruleSet2.Execute(ruleExecution);
			}
		}
		return null;
	}

	internal override bool RunWorkflow(SPWorkflowHostService host, SPWorkflow workflow, Collection<SPWorkflowEvent> events, TimeSpan timeOut)
	{
		throw new NotSupportedException();
	}
}
