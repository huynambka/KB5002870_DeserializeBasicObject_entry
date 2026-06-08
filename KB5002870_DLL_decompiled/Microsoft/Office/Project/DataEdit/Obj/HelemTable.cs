using System;
using System.Collections;

namespace Microsoft.Office.Project.DataEdit.Obj;

[Serializable]
internal class HelemTable
{
	private Hashtable m_rgguid;

	private Hashtable m_rgindx;

	private ArrayList m_rghelem;

	private int m_cprops;

	public ProjHelem this[int i] => (ProjHelem)m_rghelem[i];

	public HelemTable(int cprops)
	{
		m_cprops = cprops;
		m_rghelem = new ArrayList();
		m_rgindx = new Hashtable();
		m_rgguid = new Hashtable();
	}

	public int AddHelem(int indx, bool fdeleted, ProjHelem helem)
	{
		Guid guid = helem.node.guid;
		helem.node.fdeleted = fdeleted;
		helem.node.fnew = true;
		m_rgguid.Add(guid, indx);
		m_rgindx.Add(indx, guid);
		m_rghelem.Insert(indx, helem);
		return 0;
	}

	public int NumHelems()
	{
		return m_rghelem.Count;
	}

	public int Delete(Guid guid)
	{
		int result = 0;
		if (m_rgguid.ContainsKey(guid))
		{
			int num = (int)m_rgguid[guid];
			m_rgguid.Remove(guid);
			m_rgindx.Remove(num);
			this[num].node.fdeleted = true;
		}
		else
		{
			result = -1;
		}
		return result;
	}

	public int GetIndex(Guid guid)
	{
		object obj = m_rgguid[guid];
		if (obj == null)
		{
			return -1;
		}
		return (int)obj;
	}

	public Guid GetGuid(int indx)
	{
		object obj = m_rgindx[indx];
		if (obj == null)
		{
			return Guid.Empty;
		}
		return (Guid)obj;
	}

	public int SetElemNew(Guid guid, bool fnew)
	{
		int result = 0;
		if (m_rgguid.ContainsKey(guid))
		{
			int i = (int)m_rgguid[guid];
			this[i].node.fnew = fnew;
		}
		else
		{
			result = -1;
		}
		return result;
	}

	public void SetColDirty(Guid guid, uint iprop, bool fdirty)
	{
		if (!m_rgguid.ContainsKey(guid))
		{
			return;
		}
		int i = (int)m_rgguid[guid];
		if (iprop == uint.MaxValue)
		{
			for (int j = 0; j < m_cprops; j++)
			{
				this[i].node.SetDirty(j, fdirty);
			}
		}
		else if (iprop < m_cprops)
		{
			this[i].node.SetDirty((int)iprop, fdirty);
		}
	}

	public void SetColDirty(Guid guid, uint[] rgiprop, bool fdirty)
	{
		if (!m_rgguid.ContainsKey(guid))
		{
			return;
		}
		int i = (int)m_rgguid[guid];
		for (int j = 0; j < rgiprop.GetLength(0); j++)
		{
			uint num = rgiprop[j];
			if (num == uint.MaxValue)
			{
				for (int k = 0; k < m_cprops; k++)
				{
					this[i].node.SetDirty(k, fdirty);
				}
			}
			else if (num < m_cprops)
			{
				this[i].node.SetDirty((int)num, fdirty);
			}
		}
	}

	public bool IsColDirty(Guid guid, uint iprop)
	{
		bool flag = false;
		if (m_rgguid.ContainsKey(guid))
		{
			int i = (int)m_rgguid[guid];
			if (iprop == uint.MaxValue)
			{
				for (int j = 0; j < m_cprops; j++)
				{
					flag = this[i].node.IsDirty(j);
					if (flag)
					{
						break;
					}
				}
			}
			else if (iprop < m_cprops)
			{
				flag = this[i].node.IsDirty((int)iprop);
			}
		}
		return flag;
	}
}
