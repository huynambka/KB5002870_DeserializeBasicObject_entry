using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFeatureDependencyCollection : SPBaseCollection
{
	private SPFeatureDefinition m_featdefParent;

	private List<SPFeatureDependency> m_lstfeatdep;

	internal SPFeatureDefinition Parent => m_featdefParent;

	internal override bool IsDirty => false;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_lstfeatdep.Count;
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return m_lstfeatdep[iIndex];
	}

	internal override void Undirty()
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPFeatureDependency[] dependencyList, int index)
	{
		m_lstfeatdep.CopyTo(dependencyList, index);
	}

	internal SPFeatureDependencyCollection(SPFeatureDefinition featdefParent, XmlNodeList xnlDependencies)
	{
		m_featdefParent = featdefParent;
		List<SPFeatureDependency> list = new List<SPFeatureDependency>();
		foreach (XmlNode xnlDependency in xnlDependencies)
		{
			SPFeatureDependency item = new SPFeatureDependency(this, xnlDependency);
			list.Add(item);
		}
		m_lstfeatdep = list;
	}

	internal bool Contains(Guid featid)
	{
		foreach (SPFeatureDependency item in m_lstfeatdep)
		{
			if (item.FeatureId == featid)
			{
				return true;
			}
		}
		return false;
	}
}
