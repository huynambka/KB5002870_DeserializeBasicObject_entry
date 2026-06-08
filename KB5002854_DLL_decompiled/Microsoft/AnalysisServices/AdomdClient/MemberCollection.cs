using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MemberCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private MemberCollection members;

		public Member Current
		{
			get
			{
				try
				{
					return members[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => members[currentIndex];

		internal Enumerator(MemberCollection members)
		{
			this.members = members;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= members.Count)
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

	private IMemberCollectionInternal memberCollectionInternal;

	public Member this[int index] => memberCollectionInternal[index];

	public Member this[string index]
	{
		get
		{
			Member member = Find(index);
			if (null == member)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return member;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => memberCollectionInternal.SyncRoot;

	public int Count => memberCollectionInternal.Count;

	internal MemberCollection(AdomdConnection connection, Tuple tuple, string cubeName)
	{
		memberCollectionInternal = new AxisTupleMemberCollection(connection, tuple, cubeName);
	}

	internal MemberCollection(AdomdConnection connection, DataTable memberHierarchyDataTable, string cubeName, Level parentLevel, Member parentMember)
	{
		if (memberHierarchyDataTable == null)
		{
			memberCollectionInternal = new EmptyMembersCollection();
		}
		else
		{
			memberCollectionInternal = new AxisHierarchyMemberCollection(connection, memberHierarchyDataTable, cubeName, parentLevel, parentMember);
		}
	}

	public Member Find(string index)
	{
		return memberCollectionInternal.Find(index);
	}

	public void CopyTo(Member[] array, int index)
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
