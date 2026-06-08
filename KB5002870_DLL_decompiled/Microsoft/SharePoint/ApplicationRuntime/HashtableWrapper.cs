using System;
using System.Collections;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime;

[Obsolete("The HashtableWrapper class is no longer supported and will be removed in a future release.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlInclude(typeof(string))]
public class HashtableWrapper
{
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class Pair
	{
		public object Name;

		public object Value;

		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Pair(object name, object val)
		{
			Name = name;
			Value = val;
		}

		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Pair()
		{
		}
	}

	private Hashtable _Hashtable;

	[XmlIgnore]
	public Hashtable Table => _Hashtable;

	public Pair[] Pairs
	{
		get
		{
			Pair[] array = new Pair[_Hashtable.Keys.Count];
			int num = 0;
			foreach (DictionaryEntry item in _Hashtable)
			{
				array[num++] = new Pair(item.Key, item.Value);
			}
			return array;
		}
		set
		{
			int num = value.Length;
			_Hashtable.Clear();
			for (int i = 0; i < num; i++)
			{
				_Hashtable.Add(value[i].Name, value[i].Value);
			}
		}
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public HashtableWrapper()
		: this(new Hashtable())
	{
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public HashtableWrapper(Hashtable table)
	{
		_Hashtable = table;
	}
}
