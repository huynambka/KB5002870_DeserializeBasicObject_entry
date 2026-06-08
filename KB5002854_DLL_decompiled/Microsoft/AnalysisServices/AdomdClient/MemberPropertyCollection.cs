using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MemberPropertyCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private MemberPropertyCollection memberProperties;

		public MemberProperty Current
		{
			get
			{
				try
				{
					return memberProperties[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(MemberPropertyCollection memberProperties)
		{
			this.memberProperties = memberProperties;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= memberProperties.Count)
			{
				return false;
			}
			return true;
		}

		public void Reset()
		{
			currentIndex = -1;
		}
	}

	private const int STANDARD_PROP_OFFSET = 5;

	private const string namesHashtablePropertyName = "MemberPropertiesNamesHash";

	private int firstMemberPropertyOffset;

	private DataRow memberAxisRow;

	private Member parentMember;

	private Collection<int> indexMap;

	private Hashtable namesHash;

	public MemberProperty this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int index2 = index + firstMemberPropertyOffset;
			return new MemberProperty(memberAxisRow, indexMap[index2], parentMember);
		}
	}

	public MemberProperty this[string index]
	{
		get
		{
			MemberProperty memberProperty = Find(index);
			if (null == memberProperty)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return memberProperty;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot
	{
		get
		{
			if (memberAxisRow == null)
			{
				return this;
			}
			return memberAxisRow.Table.Columns.SyncRoot;
		}
	}

	public int Count
	{
		get
		{
			if (memberAxisRow == null)
			{
				return 0;
			}
			return Math.Max(indexMap.Count - firstMemberPropertyOffset, 0);
		}
	}

	internal MemberPropertyCollection(DataRow memberAxisRow, Member parentMember, int internallyAddedDimensionPropertyCount)
	{
		if (parentMember == null)
		{
			throw new ArgumentNullException("parentMember");
		}
		if (memberAxisRow == null)
		{
			indexMap = new Collection<int>();
		}
		else
		{
			indexMap = memberAxisRow.Table.ExtendedProperties["MemberProperties"] as Collection<int>;
		}
		this.memberAxisRow = memberAxisRow;
		this.parentMember = parentMember;
		firstMemberPropertyOffset = 5 + internallyAddedDimensionPropertyCount;
		if (this.memberAxisRow == null)
		{
			namesHash = new Hashtable();
		}
		else
		{
			namesHash = GetOrCreateNamesHashtable(this.memberAxisRow.Table, internallyAddedDimensionPropertyCount);
		}
	}

	public MemberProperty Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		int propertyColumnIndex = GetPropertyColumnIndex(index);
		if (-1 == propertyColumnIndex)
		{
			return null;
		}
		return new MemberProperty(memberAxisRow, propertyColumnIndex, parentMember);
	}

	private int GetPropertyColumnIndex(string propName)
	{
		if (namesHash[propName] is int)
		{
			return (int)namesHash[propName];
		}
		return -1;
	}

	private static Hashtable GetNamesHash(DataTable table, int firstPropertyOffSet)
	{
		Hashtable hashtable = new Hashtable();
		if (table == null)
		{
			return hashtable;
		}
		AdomdUtils.FillPropertiesNamesHashTable(table, hashtable, firstPropertyOffSet);
		return hashtable;
	}

	internal static Hashtable GetOrCreateNamesHashtable(DataTable table, int internallyAddedPropCount)
	{
		if (table.ExtendedProperties["MemberPropertiesNamesHash"] is Hashtable)
		{
			return table.ExtendedProperties["MemberPropertiesNamesHash"] as Hashtable;
		}
		Hashtable hashtable = GetNamesHash(table, 5 + internallyAddedPropCount);
		table.ExtendedProperties["MemberPropertiesNamesHash"] = hashtable;
		return hashtable;
	}

	public void CopyTo(MemberProperty[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		AdomdUtils.CheckCopyToParameters(array, index, Count);
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
