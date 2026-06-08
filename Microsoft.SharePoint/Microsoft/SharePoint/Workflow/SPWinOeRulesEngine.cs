using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel.Serialization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002524 RID: 9508
	internal class SPWinOeRulesEngine : SPWorkflowEngineBase
	{
		// Token: 0x06017576 RID: 95606 RVA: 0x008EA4EC File Offset: 0x008E86EC
		public SPWinOeRulesEngine()
			: base("SPWinOeRulesEngine")
		{
		}

		// Token: 0x17006F92 RID: 28562
		// (get) Token: 0x06017577 RID: 95607 RVA: 0x008EA4FC File Offset: 0x008E86FC
		public static Hashtable CachedRuleDefinitions
		{
			get
			{
				if (SPWinOeRulesEngine.s_cachedRuleDefinitions == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPWinOeRulesEngine.s_cachedRuleDefinitions == null)
						{
							SPWinOeRulesEngine.s_cachedRuleDefinitions = Hashtable.Synchronized(new Hashtable());
						}
					}
				}
				return SPWinOeRulesEngine.s_cachedRuleDefinitions;
			}
		}

		// Token: 0x17006F93 RID: 28563
		// (get) Token: 0x06017578 RID: 95608 RVA: 0x008EA550 File Offset: 0x008E8750
		public override bool IsGlobal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006F94 RID: 28564
		// (get) Token: 0x06017579 RID: 95609 RVA: 0x008EA553 File Offset: 0x008E8753
		public override bool IsReentrant
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601757A RID: 95610 RVA: 0x008EA558 File Offset: 0x008E8758
		internal override SPWorkflow CreateWorkflow(object context, SPWorkflowAssociation assoc, SPWorkflowEvent startEvent, bool bCreateOnly)
		{
			SPWeb parentWeb = assoc.ParentWeb;
			Guid empty = Guid.Empty;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			object obj = null;
			string codeBesideClass = assoc.TemplateIdSet.CodeBesideClass;
			Type type = typeof(object);
			if (startEvent == null)
			{
				throw new SPException("Could not process empty events for this rules workflow.");
			}
			if (startEvent.EventData == null || startEvent.EventData.Length < 2)
			{
				throw new SPException();
			}
			obj = startEvent.EventData[1];
			type = obj.GetType();
			if (!SPWorkflowNoCodeSupport.ConvertAssmNameToXomlAndRulesInfo(assoc.TemplateIdSet.CodeBesideAssm, out empty, out num, out num2, out num3, out num4))
			{
				throw new SPException("Could not load the rules file for this rules workflow.");
			}
			string codeBesideAssm = assoc.TemplateIdSet.CodeBesideAssm;
			RuleDefinitions ruleDefinitions = (RuleDefinitions)SPWinOeRulesEngine.CachedRuleDefinitions[codeBesideAssm];
			if (ruleDefinitions == null)
			{
				int num5 = -1;
				DateTime now = DateTime.Now;
				byte[] array = SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(parentWeb, empty, num3, num4, out num5, out now);
				Encoding utf = Encoding.UTF8;
				StringReader stringReader = new StringReader(utf.GetString(array));
				XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				using (XmlReader xmlReader = XmlReader.Create(new StringReader(utf.GetString(array))))
				{
					if (!SPNoCodeXomlCompiler.IsGoodWorkflow(xmlReader, parentWeb))
					{
						throw new SPException("The rules file is not a valid rules file.");
					}
				}
				SPUtility.InitializeWorkflowTypeAuthorizer();
				WorkflowMarkupSerializer workflowMarkupSerializer = new WorkflowMarkupSerializer();
				ruleDefinitions = workflowMarkupSerializer.Deserialize(xmlTextReader) as RuleDefinitions;
				lock (SPWinOeRulesEngine.CachedRuleDefinitions.SyncRoot)
				{
					RuleDefinitions ruleDefinitions2 = (RuleDefinitions)SPWinOeRulesEngine.CachedRuleDefinitions[codeBesideAssm];
					if (ruleDefinitions2 == null)
					{
						SPWinOeRulesEngine.CachedRuleDefinitions.Add(codeBesideAssm, ruleDefinitions);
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
			if (this.m_typeProvider == null)
			{
				this.m_typeProvider = new SPWorkflowRulesTypeProvider(type, parentWeb);
			}
			else
			{
				this.m_typeProvider.RebaseType(type);
			}
			RuleValidation ruleValidation = new RuleValidation(type, this.m_typeProvider);
			RuleExecution ruleExecution = new RuleExecution(ruleValidation, obj, null);
			foreach (RuleSet ruleSet2 in ruleDefinitions.RuleSets)
			{
				if (string.IsNullOrEmpty(codeBesideClass) || ruleSet2.Name == codeBesideClass)
				{
					ruleSet2.Execute(ruleExecution);
				}
			}
			return null;
		}

		// Token: 0x0601757B RID: 95611 RVA: 0x008EA808 File Offset: 0x008E8A08
		internal override bool RunWorkflow(SPWorkflowHostService host, SPWorkflow workflow, Collection<SPWorkflowEvent> events, TimeSpan timeOut)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400F151 RID: 61777
		private static Hashtable s_cachedRuleDefinitions;

		// Token: 0x0400F152 RID: 61778
		private SPWorkflowRulesTypeProvider m_typeProvider;
	}
}
