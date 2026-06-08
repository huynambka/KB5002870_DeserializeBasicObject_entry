using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BaseInfoCollection<T> : IEnumerable<T>, IEnumerable where T : BaseInfo
{
	private static readonly Guid KillSwitchContinueWithExportWhenNameIsInDictionary = new Guid("641d8aa1-922e-4df0-bd9d-7d565c07c139");

	[DataMember]
	private readonly Dictionary<string, T> dictionary = new Dictionary<string, T>();

	protected Dictionary<string, T> Dictionary => dictionary;

	[DataMember]
	public string LastItemName { get; set; }

	public T this[string name]
	{
		get
		{
			if (dictionary.ContainsKey(name))
			{
				return dictionary[name];
			}
			throw new KeyNotFoundException(name);
		}
	}

	public BaseInfoCollection()
	{
	}

	public BaseInfoCollection(IEnumerable<T> enumerable)
	{
		if (enumerable == null)
		{
			throw new ArgumentNullException("enumerable");
		}
		foreach (T item in enumerable)
		{
			Add(item);
		}
	}

	internal void Add(T item)
	{
		dictionary.Add(item.Name, item);
		LastItemName = item.Name;
	}

	internal void AddRange(IEnumerable<T> items)
	{
		foreach (T item in items)
		{
			T current = item;
			if (!SPKillSwitch.IsActivated(KillSwitchContinueWithExportWhenNameIsInDictionary, "10/16/2017", "Continue with the export even if the mapping name exists in the dictionary."))
			{
				if (!TryAdd(current))
				{
					T val = Dictionary[current.Name];
					if (!val.Equals(current))
					{
						string stackTrace = Environment.StackTrace;
						ULS.SendTraceTag(25261952u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "BaseInfoCollection::AddRange failed for item:{0}, stack trace:{1}", current.Name, stackTrace);
						throw new ArgumentException("TryAdd failed because the key exists, but the item is different from item in the dictionary");
					}
				}
			}
			else
			{
				Add(current);
			}
		}
	}

	internal bool TryAdd(T item)
	{
		if (dictionary.ContainsKey(item.Name))
		{
			return false;
		}
		Add(item);
		return true;
	}

	public int Count()
	{
		return dictionary.Count();
	}

	public bool Contains(string name)
	{
		return dictionary.ContainsKey(name);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<T> GetEnumerator()
	{
		return dictionary.Values.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return dictionary.GetEnumerator();
	}
}
