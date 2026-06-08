using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPModuleCollection : SPBaseCollection
{
	private SPWeb m_web;

	private SPModule[] m_rgmodule;

	public SPWeb Web => m_web;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rgmodule.Length;
		}
	}

	public SPModule this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return m_rgmodule[index];
		}
	}

	internal override bool IsDirty => false;

	internal SPModuleCollection(SPWeb web, SPModule[] rgmodule)
	{
		m_web = web;
		m_rgmodule = rgmodule;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}
}
