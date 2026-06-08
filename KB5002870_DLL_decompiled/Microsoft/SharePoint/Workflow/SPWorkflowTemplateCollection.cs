using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[ClientCallableType(Name = "WorkflowTemplateCollection", ServerTypeId = "{f64cc3d2-888a-43cc-b579-ef32f83338a4}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPWorkflowTemplate), SampleUrl = "{apiroot}/web/workflowtemplates")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPWorkflowTemplateCollection : SPBaseCollection
{
	[Persisted]
	private ArrayList m_templates;

	private SPWeb m_parentWeb;

	private HybridDictionary m_templateDict;

	private HybridDictionary _templatesByBaseID;

	public SPWorkflowTemplate this[int index] => (SPWorkflowTemplate)m_templates[index];

	public SPWorkflowTemplate this[Guid templateId]
	{
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			if (templateId == Guid.Empty)
			{
				return null;
			}
			if (m_templateDict == null)
			{
				m_templateDict = new HybridDictionary();
				foreach (SPWorkflowTemplate template in m_templates)
				{
					m_templateDict.Add(template.Id, template);
				}
			}
			return (SPWorkflowTemplate)m_templateDict[templateId];
		}
	}

	internal SPWeb ParentWeb
	{
		get
		{
			return m_parentWeb;
		}
		set
		{
			m_parentWeb = value;
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_templates.Count;
		}
	}

	internal override bool IsDirty => false;

	internal SPWorkflowTemplateCollection(SPWeb parentWeb)
	{
		m_parentWeb = parentWeb;
		InitializeDefaults();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void InitializeDefaults()
	{
		m_templates = new ArrayList();
	}

	public SPWorkflowTemplate GetTemplateByName(string name, CultureInfo cultureInfo)
	{
		name = name.Trim();
		foreach (SPWorkflowTemplate template in m_templates)
		{
			if (string.Compare(template.Name, name, ignoreCase: true, cultureInfo) == 0)
			{
				return template;
			}
		}
		return null;
	}

	[ClientCallableMethod(CacheReturnValue = true, ReturnObjectIdentity = true)]
	internal SPWorkflowTemplate GetByName([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string name)
	{
		name = name.Trim();
		foreach (SPWorkflowTemplate template in m_templates)
		{
			if (name == template.Name)
			{
				return template;
			}
		}
		return null;
	}

	internal void Add(SPWorkflowTemplate template)
	{
		if (template == null)
		{
			throw new ArgumentNullException();
		}
		template = (SPWorkflowTemplate)template.Clone();
		template.ParentCollection = this;
		if (m_templateDict != null)
		{
			if (m_templateDict[template.Id] == null)
			{
				m_templateDict.Add(template.Id, template);
				m_templates.Add(template);
			}
			return;
		}
		foreach (SPWorkflowTemplate template2 in m_templates)
		{
			if (template2.Id == template.Id)
			{
				return;
			}
		}
		m_templates.Add(template);
	}

	internal void Remove(SPWorkflowTemplate template)
	{
		if (template == null)
		{
			throw new ArgumentNullException();
		}
		m_templates.Remove(template);
		if (m_templateDict != null)
		{
			m_templateDict.Remove(template.Id);
		}
		if (_templatesByBaseID != null)
		{
			_templatesByBaseID.Remove(template.TemplateIdSet.BaseId);
		}
	}

	public SPWorkflowTemplate GetTemplateByBaseID(Guid baseTemplateId)
	{
		if (_templatesByBaseID == null)
		{
			_templatesByBaseID = new HybridDictionary();
			foreach (SPWorkflowTemplate template in m_templates)
			{
				if (_templatesByBaseID.Contains(template.TemplateIdSet.BaseId))
				{
					_templatesByBaseID.Remove(template.TemplateIdSet.BaseId);
				}
				_templatesByBaseID.Add(template.TemplateIdSet.BaseId, template);
			}
		}
		return (SPWorkflowTemplate)_templatesByBaseID[baseTemplateId];
	}

	internal override object ItemAtIndex(int index)
	{
		return this[index];
	}

	internal override void Undirty()
	{
	}
}
