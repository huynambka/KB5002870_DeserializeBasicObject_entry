using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.Office.Access.Services.Administration;

internal abstract class ListSetting<T> : CollectionSetting, IEnumerable<T>, IEnumerable where T : ListSettingEntry, new()
{
	private List<T> m_list = new List<T>();

	protected List<T> InnerList => m_list;

	public IEnumerator<T> GetEnumerator()
	{
		return InnerList.GetEnumerator();
	}

	internal override ListSettingEntry Add(StringDictionary commandArguments)
	{
		if (!ListSettingEntry.ValidateKey<T>(commandArguments))
		{
			throw new ArgumentException("Invalid key for commandArguments", "commandArguments");
		}
		T entry = ListSettingEntry.Create<T>(commandArguments);
		return Add(entry);
	}

	internal override ListSettingEntry Add(ListSettingEntry entry)
	{
		return InsertAt(entry, InnerList.Count);
	}

	internal override ListSettingEntry Get(StringDictionary commandArguments)
	{
		int index;
		return Get(commandArguments, out index);
	}

	internal override ListSettingEntry Remove(StringDictionary commandArguments)
	{
		Get(commandArguments, out var index);
		return RemoveAt(index);
	}

	internal override ListSettingEntry Remove(ListSettingEntry entry)
	{
		Get(entry, out var index);
		return RemoveAt(index);
	}

	internal override void Update(ListSettingEntry updatedEntry, ListSettingEntry newEntry)
	{
		int index;
		if (updatedEntry.Equals(newEntry))
		{
			Remove(updatedEntry, out index);
			InsertAt(newEntry, index);
		}
		else
		{
			Get(updatedEntry, out index);
			InsertAt(newEntry, index);
			RemoveAt(index + 1);
		}
		newEntry.SetDirty(ListSettingEntry.EventLogCode.Update);
	}

	internal override void SetAttributes(object[] attributes)
	{
		base.SetAttributes(attributes);
		foreach (T inner in InnerList)
		{
			T current = inner;
			current.SetAttributes(base.GroupName);
		}
	}

	internal bool Contains(T item)
	{
		return InnerList.Contains(item);
	}

	internal override Type GetEntryType()
	{
		return typeof(T);
	}

	internal override void ReportToSqm()
	{
		T val = new T();
		val.ReportToSqm(ValueSetting.SqmOperation.Clear);
		foreach (T item in m_list)
		{
			item.ReportToSqm(ValueSetting.SqmOperation.Add);
		}
	}

	protected override IEnumerator GetEnumeratorInternal()
	{
		return ((IEnumerable<T>)this).GetEnumerator();
	}

	private ListSettingEntry Get(StringDictionary commandArguments, out int index)
	{
		if (!ListSettingEntry.ValidateKey<T>(commandArguments))
		{
			throw new ArgumentException("Invalidd key for commandArguments", "commandArguments");
		}
		T soughtEntry = ListSettingEntry.Create<T>(commandArguments);
		return Get(soughtEntry, out index);
	}

	private ListSettingEntry Get(ListSettingEntry soughtEntry, out int index)
	{
		if (!InnerList.Contains((T)soughtEntry))
		{
			throw new SettingException(AccessServerMessageId.SettingValidationFailed, soughtEntry.ToString());
		}
		index = InnerList.IndexOf((T)soughtEntry);
		return InnerList[index];
	}

	private ListSettingEntry Remove(ListSettingEntry entry, out int index)
	{
		Get(entry, out index);
		return RemoveAt(index);
	}

	private ListSettingEntry InsertAt(ListSettingEntry entry, int index)
	{
		entry.GroupName = base.GroupName;
		entry.Validate();
		if (InnerList.Contains((T)entry))
		{
			throw new SettingException(AccessServerMessageId.SettingValidationFailed, entry.ToString());
		}
		InnerList.Insert(index, (T)entry);
		entry.SetDirty(ListSettingEntry.EventLogCode.Add);
		SetDirty();
		return entry;
	}

	private ListSettingEntry RemoveAt(int index)
	{
		T result = InnerList[index];
		InnerList.RemoveAt(index);
		result.SetDirty(ListSettingEntry.EventLogCode.Remove);
		SetDirty();
		return result;
	}
}
