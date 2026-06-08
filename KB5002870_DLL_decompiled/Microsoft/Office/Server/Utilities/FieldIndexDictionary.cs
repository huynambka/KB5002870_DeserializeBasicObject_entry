using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal sealed class FieldIndexDictionary : KeyedCollection<string, FieldIndexRef>
{
	private const string IndexSeparator = "; ";

	protected override string GetKeyForItem(FieldIndexRef item)
	{
		if (item == null)
		{
			return string.Empty;
		}
		return item.FieldIndexKey;
	}

	public void AddIfKeyNotContained(FieldIndexRef item)
	{
		KeyedCollectionHelper.AddIfKeyNotContained(GetKeyForItem(item), item, this);
	}

	public override string ToString()
	{
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		using (IEnumerator<FieldIndexRef> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				FieldIndexRef current = enumerator.Current;
				stringBuilder.Append(current.ToString());
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append("; ");
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal static bool IsMultiValueLookupField(SPField field)
	{
		SPFieldLookup val = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		if (val != null)
		{
			return val.AllowMultipleValues;
		}
		return false;
	}

	internal static FieldIndexDictionary GetAvailableIndicesForList(SPList sourceList)
	{
		return GetAvailableIndicesForList(sourceList, includeMultiValueLookup: true);
	}

	internal static FieldIndexDictionary GetAvailableIndicesForList(SPList sourceList, bool includeMultiValueLookup)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		CommonUtility.ConfirmNotNull(sourceList, "sourceList");
		FieldIndexDictionary fieldIndexDictionary = new FieldIndexDictionary();
		foreach (SPFieldIndex item4 in (SPBaseCollection)sourceList.FieldIndexes)
		{
			SPFieldIndex val = item4;
			if (val.FieldCount == 2)
			{
				SPField val2 = CommonUtility.TryGetField(sourceList.Fields, val.GetField(0));
				SPField val3 = CommonUtility.TryGetField(sourceList.Fields, val.GetField(1));
				if (val2 != null && val3 != null)
				{
					FieldIndexRef item = new FieldIndexRef(val.Id, val2.InternalName, val2.Id, val2.Type, val3.InternalName, val3.Id, val3.Type);
					fieldIndexDictionary.AddIfKeyNotContained(item);
				}
			}
		}
		foreach (SPField item5 in (SPBaseCollection)sourceList.Fields)
		{
			SPField val4 = item5;
			if (val4.Indexed)
			{
				FieldIndexRef item2 = new FieldIndexRef(val4.Id, val4.InternalName, val4.Id, val4.Type, indexedMVLField: false);
				fieldIndexDictionary.AddIfKeyNotContained(item2);
			}
			else if (includeMultiValueLookup && IsMultiValueLookupField(val4))
			{
				FieldIndexRef item3 = new FieldIndexRef(val4.Id, val4.InternalName, val4.Id, val4.Type, indexedMVLField: true);
				fieldIndexDictionary.AddIfKeyNotContained(item3);
			}
		}
		return fieldIndexDictionary;
	}
}
