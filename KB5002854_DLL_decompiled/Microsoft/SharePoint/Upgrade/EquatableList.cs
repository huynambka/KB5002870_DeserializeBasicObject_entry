using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Upgrade;

internal class EquatableList<T> : List<T>
{
	private object m_owner;

	private SPLog m_log;

	private string m_path;

	internal SPLog Log => m_log;

	internal string Path => m_path;

	internal object Owner => m_owner;

	internal Schema Schema => m_owner as Schema;

	public EquatableList(Schema sch)
	{
		m_owner = sch;
		m_log = sch.Log;
		m_path = sch.FullName;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!obj.GetType().Equals(GetType()))
		{
			throw new ArgumentException();
		}
		bool result = true;
		EquatableList<T> equatableList = obj as EquatableList<T>;
		int num = Math.Min(base.Count, equatableList.Count);
		for (int i = 0; i < num; i++)
		{
			T val = base[i];
			T val2 = equatableList[i];
			if (val != null || val2 != null)
			{
				if (val == null)
				{
					result = false;
					Log.Fail("{2}.[{1}] NON NULL {0}", typeof(T).Name, val2, equatableList.Path);
				}
				else if (val2 == null)
				{
					result = false;
					Log.Fail("{2}.[{1}] NON NULL {0}", typeof(T).Name, val, equatableList.Path);
				}
				else if (!val.Equals(val2))
				{
					result = false;
					Log.Fail("{2}.[{1}] NON EQUAL {0}", typeof(T).Name, val2, equatableList.Path);
				}
			}
		}
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (!equatableList.Contains(current) && Schema.Set != Schema.SetType.Super)
				{
					result = false;
					Log.Fail("{2}.[{1}] MISSING {0}", typeof(T).Name, current, equatableList.Path);
				}
			}
		}
		foreach (T item in equatableList)
		{
			if (!Contains(item) && Schema.Set != Schema.SetType.Sub)
			{
				result = false;
				Log.Fail("{2}.[{1}] EXTRA {0}", typeof(T).Name, item, equatableList.Path);
			}
		}
		return result;
	}

	public override int GetHashCode()
	{
		throw new NotImplementedException();
	}
}
