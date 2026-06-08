using System;

namespace Microsoft.Office.Project.DataEdit.Obj;

[Serializable]
internal class ProjProperty : IComparable
{
	private uint m_id;

	private uint m_pid;

	private uint m_size;

	private uint m_type;

	private string m_szName;

	public uint type => m_type;

	public uint size => m_size;

	public uint pid => m_pid;

	public uint id => m_id;

	public ProjProperty(uint id, uint pid, uint size, uint type, string szName)
	{
		m_id = id;
		m_pid = pid;
		m_size = size;
		m_type = type;
		m_szName = szName;
	}

	public int CompareTo(object obj)
	{
		if (obj is ProjProperty)
		{
			ProjProperty projProperty = (ProjProperty)obj;
			return m_pid.CompareTo(projProperty.m_pid);
		}
		if (obj is uint)
		{
			return m_pid.CompareTo((uint)obj);
		}
		throw new ArgumentException("object is not a ProjProperty");
	}
}
