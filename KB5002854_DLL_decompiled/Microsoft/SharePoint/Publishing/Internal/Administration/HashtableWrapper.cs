using System.Collections;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class HashtableWrapper<K, T> where K : class where T : class
{
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public class Pair
	{
		private K key;

		private T value;

		public K Key
		{
			get
			{
				return key;
			}
			set
			{
				key = value;
			}
		}

		public T Value
		{
			get
			{
				return value;
			}
			set
			{
				this.value = value;
			}
		}

		public Pair(K key, T objectValue)
		{
			Key = key;
			Value = objectValue;
		}

		public Pair()
		{
		}
	}

	private Hashtable hashtable = new Hashtable();

	internal Hashtable Table
	{
		get
		{
			EnsureHashtable();
			return hashtable;
		}
	}

	public Pair[] Pairs
	{
		get
		{
			Pair[] array = new Pair[hashtable.Keys.Count];
			int num = 0;
			foreach (DictionaryEntry item in hashtable)
			{
				array[checked(num++)] = new Pair((K)item.Key, (T)item.Value);
			}
			return array;
		}
		set
		{
			int num = value.Length;
			EnsureHashtable();
			hashtable.Clear();
			for (int i = 0; i < num; i = checked(i + 1))
			{
				hashtable.Add(value[i].Key, value[i].Value);
			}
		}
	}

	public HashtableWrapper()
	{
	}

	public HashtableWrapper(Hashtable table)
	{
		hashtable = table;
	}

	private void EnsureHashtable()
	{
		if (hashtable == null)
		{
			hashtable = new Hashtable();
		}
	}
}
