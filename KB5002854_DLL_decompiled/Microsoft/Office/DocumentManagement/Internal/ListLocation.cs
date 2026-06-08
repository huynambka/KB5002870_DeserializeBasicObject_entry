using System;

namespace Microsoft.Office.DocumentManagement.Internal;

public sealed class ListLocation : IComparable
{
	public Guid m_webGuid;

	public Guid m_listGuid;

	public override bool Equals(object obj)
	{
		ListLocation listLocation = obj as ListLocation;
		if (listLocation == null)
		{
			return false;
		}
		if (listLocation.m_webGuid.Equals(m_webGuid))
		{
			return listLocation.m_listGuid.Equals(m_listGuid);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return m_webGuid.GetHashCode() ^ m_listGuid.GetHashCode();
	}

	public int CompareTo(object obj)
	{
		ListLocation listLocation = obj as ListLocation;
		if (listLocation == null)
		{
			return -1;
		}
		int num = listLocation.m_webGuid.CompareTo(m_webGuid);
		if (num != 0)
		{
			return num;
		}
		return listLocation.m_listGuid.CompareTo(m_listGuid);
	}

	public ListLocation(Guid webId, Guid listId)
	{
		m_webGuid = webId;
		m_listGuid = listId;
	}

	public static bool operator ==(ListLocation obj1, ListLocation obj2)
	{
		return obj1?.Equals(obj2) ?? ((object)null == obj2);
	}

	public static bool operator !=(ListLocation obj1, ListLocation obj2)
	{
		return !(obj1 == obj2);
	}

	public static bool operator <(ListLocation obj1, ListLocation obj2)
	{
		if ((object)obj1 != null)
		{
			return obj1.CompareTo(obj2) < 0;
		}
		return (object)null != obj2;
	}

	public static bool operator >(ListLocation obj1, ListLocation obj2)
	{
		if ((object)obj1 != null)
		{
			return obj1.CompareTo(obj2) > 0;
		}
		return false;
	}
}
