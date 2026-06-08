using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.RankerTuning;

[DataContract]
[Serializable]
public class NamedIDCollection<T, I> : IEnumerable<T>, IEnumerable where T : INamedID<I>, new()
{
	[DataMember]
	protected List<T> mList;

	[DataMember]
	protected Dictionary<string, int> mOffsetByName;

	[DataMember]
	protected Dictionary<I, int> mOffsetByID;

	internal T this[int index] => mList[index];

	internal int Count => mList.Count;

	internal NamedIDCollection()
	{
		mList = new List<T>();
		mOffsetByName = new Dictionary<string, int>();
		mOffsetByID = new Dictionary<I, int>();
	}

	internal NamedIDCollection(NamedIDCollection<T, I> nids)
		: this()
	{
		foreach (T nid in nids)
		{
			Add(nid);
		}
	}

	internal bool ContainsID(I id)
	{
		return mOffsetByID.ContainsKey(id);
	}

	internal T ByName(string name)
	{
		return mList[mOffsetByName[name]];
	}

	internal T ByID(I id)
	{
		return mList[mOffsetByID[id]];
	}

	internal int OffsetByName(string name)
	{
		return mOffsetByName[name];
	}

	internal int OffsetByID(I id)
	{
		return mOffsetByID[id];
	}

	internal void ReIndexIDs()
	{
		mOffsetByID.Clear();
		for (int i = 0; i < mList.Count; i++)
		{
			INamedID<I> namedID = mList[i];
			mOffsetByID.Add(namedID.ID, i);
		}
	}

	internal void Add(T nid)
	{
		mList.Add(nid);
		int value = mList.Count - 1;
		mOffsetByName.Add(nid.Name, value);
		mOffsetByID.Add(nid.ID, value);
	}

	internal void AddRange(List<T> nids)
	{
		foreach (T nid in nids)
		{
			Add(nid);
		}
	}

	internal bool Contains(string name)
	{
		return mOffsetByName.ContainsKey(name);
	}

	internal bool Contains(I id)
	{
		return mOffsetByID.ContainsKey(id);
	}

	internal void Clear()
	{
		mOffsetByName.Clear();
		mOffsetByID.Clear();
		mList.Clear();
	}

	internal void CopyTo(T[] array, int arrayIndex)
	{
		mList.CopyTo(array, arrayIndex);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return mList.GetEnumerator();
	}

	public IEnumerator GetEnumerator()
	{
		return mList.GetEnumerator();
	}

	internal IEnumerable<int> OffsetsMatchingName(string nameRegEx)
	{
		Regex regex = new Regex("^" + nameRegEx + "$", RegexOptions.Compiled);
		return from item in mOffsetByName
			where regex.IsMatch(item.Key)
			select item.Value;
	}
}
