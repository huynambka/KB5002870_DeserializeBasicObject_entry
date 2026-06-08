using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Upgrade;

internal class EquatableCollection<T> : List<T>
{
	private object m_owner;

	private SPLog m_log;

	private string m_path;

	internal SPLog Log => m_log;

	internal string Path => m_path;

	internal object Owner => m_owner;

	internal Schema Schema => m_owner as Schema;

	public EquatableCollection(Schema sch)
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
		EquatableCollection<T> equatableCollection = obj as EquatableCollection<T>;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (!equatableCollection.Contains(current) && Schema.Set != Schema.SetType.Super)
				{
					result = false;
					Log.Fail("{2}.[{1}] MISSING {0}", typeof(T).Name, current, equatableCollection.Path);
				}
			}
		}
		foreach (T item in equatableCollection)
		{
			if (!Contains(item) && Schema.Set != Schema.SetType.Sub)
			{
				result = false;
				Log.Fail("{2}.[{1}] EXTRA {0}", typeof(T).Name, item, equatableCollection.Path);
			}
		}
		return result;
	}

	public override int GetHashCode()
	{
		throw new NotImplementedException();
	}
}
