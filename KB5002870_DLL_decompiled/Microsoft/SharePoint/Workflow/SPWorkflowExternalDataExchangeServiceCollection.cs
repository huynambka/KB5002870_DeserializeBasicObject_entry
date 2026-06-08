using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWorkflowExternalDataExchangeServiceCollection : SPBaseCollection
{
	private bool m_fDirty;

	private IDictionary<Guid, SPWorkflowExternalDataExchangeService> m_classes;

	private IDictionary<Guid, Guid> m_typeIds;

	public SPWorkflowExternalDataExchangeService this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			IEnumerator enumerator = m_classes.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (index == 0)
				{
					return (SPWorkflowExternalDataExchangeService)enumerator.Current;
				}
				index--;
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public SPWorkflowExternalDataExchangeService this[Guid id]
	{
		get
		{
			if (m_classes.ContainsKey(id))
			{
				return m_classes[id];
			}
			if (m_typeIds.ContainsKey(id))
			{
				return m_classes[m_typeIds[id]];
			}
			throw new ArgumentException();
		}
	}

	public SPWorkflowExternalDataExchangeService this[Type type] => this[type.GUID];

	internal override bool IsDirty => m_fDirty;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_classes.Values.Count;
		}
	}

	internal SPWorkflowExternalDataExchangeServiceCollection()
	{
		m_classes = new Dictionary<Guid, SPWorkflowExternalDataExchangeService>();
		m_typeIds = new Dictionary<Guid, Guid>();
	}

	internal void Add(ServiceConfigurationElement serviceCfg)
	{
		if (!m_classes.ContainsKey(serviceCfg.ClassType.GUID))
		{
			serviceCfg.ClassObject.SetParent(this);
			m_classes[serviceCfg.ClassType.GUID] = serviceCfg.ClassObject;
			Type[] interfaces = serviceCfg.ClassType.GetInterfaces();
			foreach (Type type in interfaces)
			{
				m_typeIds[type.GUID] = serviceCfg.ClassType.GUID;
			}
		}
	}

	internal override void Undirty()
	{
		m_fDirty = false;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}
}
