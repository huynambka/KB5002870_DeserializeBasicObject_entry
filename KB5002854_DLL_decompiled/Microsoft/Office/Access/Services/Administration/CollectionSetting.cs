using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.Office.Access.Services.Administration;

internal abstract class CollectionSetting : SettingBase, IEnumerable
{
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumeratorInternal();
	}

	internal abstract ListSettingEntry Add(ListSettingEntry entry);

	internal abstract ListSettingEntry Get(StringDictionary commandArguments);

	internal abstract ListSettingEntry Add(StringDictionary commandArguments);

	internal abstract ListSettingEntry Remove(StringDictionary commandArguments);

	internal abstract ListSettingEntry Remove(ListSettingEntry entry);

	internal abstract void Update(ListSettingEntry updatedEntry, ListSettingEntry newEntry);

	internal override void SetDefaultValue()
	{
	}

	internal abstract Type GetEntryType();

	protected abstract IEnumerator GetEnumeratorInternal();
}
