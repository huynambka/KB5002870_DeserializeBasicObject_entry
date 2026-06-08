using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPImportObjectCollection : SPBaseCollection
{
	private List<SPImportObject> m_deployObjectList;

	private bool m_isDirty;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_deployObjectList.Count;
		}
	}

	internal override bool IsDirty => m_isDirty;

	public SPImportObject this[int index] => m_deployObjectList[index];

	public SPImportObjectCollection()
	{
		m_deployObjectList = new List<SPImportObject>();
	}

	public SPImportObjectCollection(int capacity)
	{
		m_deployObjectList = new List<SPImportObject>(capacity);
	}

	internal override object ItemAtIndex(int index)
	{
		return m_deployObjectList[index];
	}

	internal void Add(SPImportObject importObj)
	{
		if (importObj == null)
		{
			throw new ArgumentNullException("importObj");
		}
		m_deployObjectList.Add(importObj);
		m_isDirty = true;
	}

	public void CopyTo(SPImportObject[] importObjArray, int index)
	{
		if (importObjArray == null)
		{
			throw new ArgumentNullException("importObjArray");
		}
		for (int i = 0; i < Count; i++)
		{
			importObjArray.SetValue(this[i], index + i);
		}
	}

	internal override void Undirty()
	{
		m_isDirty = false;
	}

	internal void Validate()
	{
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		foreach (SPImportObject deployObject in m_deployObjectList)
		{
			if (deployObject.Type != SPDeploymentObjectType.ListItem)
			{
				continue;
			}
			string value = null;
			if (dictionary.TryGetValue(deployObject.ParentId, out value))
			{
				if (deployObject.TargetParentUrl.CompareTo(value) != 0)
				{
					throw new SPException(SPResource.GetString("InvalidTargetUrl"));
				}
			}
			else
			{
				dictionary.Add(deployObject.ParentId, deployObject.TargetParentUrl);
			}
		}
	}
}
