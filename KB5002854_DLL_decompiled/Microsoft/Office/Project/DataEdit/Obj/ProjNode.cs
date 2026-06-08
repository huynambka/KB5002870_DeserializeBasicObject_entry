using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Obj;

[Serializable]
internal class ProjNode : IComparable
{
	private Guid m_guid;

	private bool m_fdeleted;

	private bool m_fnew;

	private bool[] m_rgdirty;

	private bool m_fNodeDirty;

	private ChangeLog m_log;

	private Dictionary<Guid, object> m_customFieldValues;

	private Dictionary<Guid, bool> m_customFieldDirty;

	public Guid guid
	{
		get
		{
			return m_guid;
		}
		set
		{
			m_guid = value;
		}
	}

	public bool fdeleted
	{
		get
		{
			return m_fdeleted;
		}
		set
		{
			m_fdeleted = value;
		}
	}

	public bool fnew
	{
		get
		{
			return m_fnew;
		}
		set
		{
			m_fnew = value;
		}
	}

	public bool fNodeDirty
	{
		get
		{
			return m_fNodeDirty;
		}
		set
		{
			m_fNodeDirty = value;
		}
	}

	public int CountOfProperties => m_rgdirty.Length;

	public ChangeLog ChangeLog
	{
		get
		{
			return m_log;
		}
		set
		{
			m_log = value;
		}
	}

	public Dictionary<Guid, object> CustomFieldValues => m_customFieldValues;

	public Dictionary<Guid, bool> CustomFieldDirty => m_customFieldDirty;

	public void SetDirtyAll(bool fset)
	{
		for (int i = 0; i < m_rgdirty.Length; i++)
		{
			SetDirty(i, fset);
		}
	}

	public void SetDirty(int iprop, bool fset)
	{
		m_rgdirty[iprop] = fset;
	}

	public bool IsDirty(int iprop)
	{
		return m_rgdirty[iprop];
	}

	public ProjNode(int entityID, Guid guid, int cprops)
	{
		m_guid = guid;
		m_rgdirty = new bool[cprops];
		for (int i = 0; i < cprops; i++)
		{
			m_rgdirty[i] = false;
		}
		m_fnew = true;
		m_log = new ChangeLog(entityID, guid);
		m_customFieldValues = new Dictionary<Guid, object>(0);
		m_customFieldDirty = new Dictionary<Guid, bool>(0);
	}

	public int CompareTo(object obj)
	{
		if (obj is ProjNode)
		{
			ProjNode projNode = (ProjNode)obj;
			if (projNode != null)
			{
				return m_guid.CompareTo(projNode.guid);
			}
			return 0;
		}
		if (obj is Guid)
		{
			return guid.CompareTo((Guid)obj);
		}
		throw new ArgumentException("object is not a ProjNode");
	}

	public void CopyCustomFieldsTo(ICustomFieldData data)
	{
		ULS.ShipAssertTag(926316651u, ULSCat.msoulscat_PS_ProjectOperations, data != null);
		ULS.ShipAssertTag(926316652u, ULSCat.msoulscat_PS_ProjectOperations, m_customFieldValues != null);
		data.CopyCustomFieldValuesTo(m_customFieldValues);
	}
}
