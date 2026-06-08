using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType("ExportObjects")]
public sealed class SPExportObjectCollection : SPBaseCollection
{
	private List<SPExportObject> m_deployObjectList;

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

	public SPExportObject this[int index] => m_deployObjectList[index];

	public SPExportObjectCollection()
	{
		m_deployObjectList = new List<SPExportObject>();
	}

	public SPExportObjectCollection(int capacity)
	{
		m_deployObjectList = new List<SPExportObject>(capacity);
	}

	internal override object ItemAtIndex(int index)
	{
		return m_deployObjectList[index];
	}

	public void Add(SPExportObject exportObj)
	{
		if (exportObj == null)
		{
			throw new ArgumentNullException("exportObj");
		}
		exportObj.Validate();
		m_deployObjectList.Add(exportObj);
		m_isDirty = true;
	}

	public void CopyTo(SPExportObject[] exportObjArray, int index)
	{
		if (exportObjArray == null)
		{
			throw new ArgumentNullException("exportObjArray");
		}
		for (int i = 0; i < Count; i++)
		{
			exportObjArray.SetValue(this[i], index + i);
		}
	}

	public void Clear()
	{
		m_deployObjectList.Clear();
	}

	internal override void Undirty()
	{
		m_isDirty = false;
	}
}
