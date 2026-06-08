using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class AliasInfoCollection : KeyedCollection<string, AliasInfo>, IEquatable<AliasInfoCollection>, IDiffable
{
	protected override string GetKeyForItem(AliasInfo aliasInfo)
	{
		return aliasInfo.AliasName;
	}

	public AliasInfoCollection Clone()
	{
		AliasInfoCollection aliasInfoCollection = new AliasInfoCollection();
		using IEnumerator<AliasInfo> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			AliasInfo current = enumerator.Current;
			aliasInfoCollection.Add(current.Clone());
		}
		return aliasInfoCollection;
	}

	public bool Equals(AliasInfoCollection other)
	{
		if (other != null)
		{
			if (base.Count != other.Count)
			{
				return false;
			}
			for (int i = 0; i < base.Count; i++)
			{
				if (!base[i].Equals(other[i]))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	DiffCollection IDiffable.Diff(object oldValue)
	{
		if (!(oldValue is AliasInfoCollection oldCollection))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Expecting object of type {0}", new object[1] { GetType().Name }), "oldValue");
		}
		return Diff(oldCollection);
	}

	public DiffCollection Diff(AliasInfoCollection oldCollection)
	{
		DiffCollection diffCollection = new DiffCollection();
		Hashtable hashtable = new Hashtable();
		foreach (AliasInfo item in base.Items)
		{
			AliasInfo aliasInfo = null;
			if (oldCollection.Contains(item.AliasName))
			{
				aliasInfo = oldCollection[item.AliasName];
			}
			if (aliasInfo == null)
			{
				diffCollection.Add(new Diff(item.AliasName, Helper.GetString("OldValueMissing", CultureInfo.CurrentCulture), item.AliasName));
			}
			else
			{
				diffCollection.AddRange(item.Diff(aliasInfo));
			}
			hashtable.Add(item.AliasName, item.AliasName);
		}
		foreach (AliasInfo item2 in oldCollection)
		{
			if (hashtable[item2.AliasName] == null)
			{
				diffCollection.Add(new Diff(item2.AliasName, item2.AliasName, Helper.GetString("NewValueMissing", CultureInfo.CurrentCulture)));
			}
		}
		return diffCollection;
	}
}
