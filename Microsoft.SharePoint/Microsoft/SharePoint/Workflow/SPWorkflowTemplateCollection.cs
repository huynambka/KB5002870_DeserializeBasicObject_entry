using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002513 RID: 9491
	[ClientCallableType(Name = "WorkflowTemplateCollection", ServerTypeId = "{f64cc3d2-888a-43cc-b579-ef32f83338a4}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPWorkflowTemplate), SampleUrl = "{apiroot}/web/workflowtemplates")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWorkflowTemplateCollection : SPBaseCollection
	{
		// Token: 0x060174B6 RID: 95414 RVA: 0x008E5564 File Offset: 0x008E3764
		internal SPWorkflowTemplateCollection(SPWeb parentWeb)
		{
			this.m_parentWeb = parentWeb;
			this.InitializeDefaults();
		}

		// Token: 0x060174B7 RID: 95415 RVA: 0x008E5579 File Offset: 0x008E3779
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void InitializeDefaults()
		{
			this.m_templates = new ArrayList();
		}

		// Token: 0x17006F63 RID: 28515
		public SPWorkflowTemplate this[int index]
		{
			get
			{
				return (SPWorkflowTemplate)this.m_templates[index];
			}
		}

		// Token: 0x17006F64 RID: 28516
		public SPWorkflowTemplate this[Guid templateId]
		{
			[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				if (templateId == Guid.Empty)
				{
					return null;
				}
				if (this.m_templateDict == null)
				{
					this.m_templateDict = new HybridDictionary();
					foreach (object obj in this.m_templates)
					{
						SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
						this.m_templateDict.Add(spworkflowTemplate.Id, spworkflowTemplate);
					}
				}
				return (SPWorkflowTemplate)this.m_templateDict[templateId];
			}
		}

		// Token: 0x060174BA RID: 95418 RVA: 0x008E5640 File Offset: 0x008E3840
		public SPWorkflowTemplate GetTemplateByName(string name, CultureInfo cultureInfo)
		{
			name = name.Trim();
			foreach (object obj in this.m_templates)
			{
				SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
				if (string.Compare(spworkflowTemplate.Name, name, true, cultureInfo) == 0)
				{
					return spworkflowTemplate;
				}
			}
			return null;
		}

		// Token: 0x060174BB RID: 95419 RVA: 0x008E56B4 File Offset: 0x008E38B4
		[ClientCallableMethod(CacheReturnValue = true, ReturnObjectIdentity = true)]
		internal SPWorkflowTemplate GetByName([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string name)
		{
			name = name.Trim();
			foreach (object obj in this.m_templates)
			{
				SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
				if (name == spworkflowTemplate.Name)
				{
					return spworkflowTemplate;
				}
			}
			return null;
		}

		// Token: 0x060174BC RID: 95420 RVA: 0x008E5724 File Offset: 0x008E3924
		internal void Add(SPWorkflowTemplate template)
		{
			if (template == null)
			{
				throw new ArgumentNullException();
			}
			template = (SPWorkflowTemplate)template.Clone();
			template.ParentCollection = this;
			if (this.m_templateDict == null)
			{
				foreach (object obj in this.m_templates)
				{
					SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
					if (spworkflowTemplate.Id == template.Id)
					{
						return;
					}
				}
				this.m_templates.Add(template);
				return;
			}
			if (this.m_templateDict[template.Id] != null)
			{
				return;
			}
			this.m_templateDict.Add(template.Id, template);
			this.m_templates.Add(template);
		}

		// Token: 0x060174BD RID: 95421 RVA: 0x008E57FC File Offset: 0x008E39FC
		internal void Remove(SPWorkflowTemplate template)
		{
			if (template == null)
			{
				throw new ArgumentNullException();
			}
			this.m_templates.Remove(template);
			if (this.m_templateDict != null)
			{
				this.m_templateDict.Remove(template.Id);
			}
			if (this._templatesByBaseID != null)
			{
				this._templatesByBaseID.Remove(template.TemplateIdSet.BaseId);
			}
		}

		// Token: 0x060174BE RID: 95422 RVA: 0x008E5860 File Offset: 0x008E3A60
		public SPWorkflowTemplate GetTemplateByBaseID(Guid baseTemplateId)
		{
			if (this._templatesByBaseID == null)
			{
				this._templatesByBaseID = new HybridDictionary();
				foreach (object obj in this.m_templates)
				{
					SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
					if (this._templatesByBaseID.Contains(spworkflowTemplate.TemplateIdSet.BaseId))
					{
						this._templatesByBaseID.Remove(spworkflowTemplate.TemplateIdSet.BaseId);
					}
					this._templatesByBaseID.Add(spworkflowTemplate.TemplateIdSet.BaseId, spworkflowTemplate);
				}
			}
			return (SPWorkflowTemplate)this._templatesByBaseID[baseTemplateId];
		}

		// Token: 0x17006F65 RID: 28517
		// (get) Token: 0x060174BF RID: 95423 RVA: 0x008E5934 File Offset: 0x008E3B34
		// (set) Token: 0x060174C0 RID: 95424 RVA: 0x008E593C File Offset: 0x008E3B3C
		internal SPWeb ParentWeb
		{
			get
			{
				return this.m_parentWeb;
			}
			set
			{
				this.m_parentWeb = value;
			}
		}

		// Token: 0x17006F66 RID: 28518
		// (get) Token: 0x060174C1 RID: 95425 RVA: 0x008E5945 File Offset: 0x008E3B45
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_templates.Count;
			}
		}

		// Token: 0x17006F67 RID: 28519
		// (get) Token: 0x060174C2 RID: 95426 RVA: 0x008E5952 File Offset: 0x008E3B52
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060174C3 RID: 95427 RVA: 0x008E5955 File Offset: 0x008E3B55
		internal override object ItemAtIndex(int index)
		{
			return this[index];
		}

		// Token: 0x060174C4 RID: 95428 RVA: 0x008E595E File Offset: 0x008E3B5E
		internal override void Undirty()
		{
		}

		// Token: 0x0400F0FB RID: 61691
		[Persisted]
		private ArrayList m_templates;

		// Token: 0x0400F0FC RID: 61692
		private SPWeb m_parentWeb;

		// Token: 0x0400F0FD RID: 61693
		private HybridDictionary m_templateDict;

		// Token: 0x0400F0FE RID: 61694
		private HybridDictionary _templatesByBaseID;
	}
}
