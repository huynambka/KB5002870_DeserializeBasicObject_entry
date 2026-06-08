using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class SerializerHelpers
{
	public static void SetOutlineLevel(this GridSerializer gs, int viewOutlineLevel, string[] groupBy, bool hidingTopLevel)
	{
		if (viewOutlineLevel >= 0)
		{
			if (groupBy != null && groupBy.Any())
			{
				gs.SetHierarchyStateExpandedToLevel((uint)viewOutlineLevel);
			}
			else
			{
				gs.SetHierarchyStateExpandedToLevel((uint)(viewOutlineLevel + 1 - (hidingTopLevel ? 1 : 0)));
			}
		}
	}

	public static void FilterFieldSetIntersect(IEnumerable<PWAViewReportField> originalFields, Filter.FieldCollection filterFields)
	{
		HashSet<string> hashSet = new HashSet<string>(originalFields.Select((PWAViewReportField vfField) => vfField.SQLName.ToUpperInvariant()));
		for (int num = filterFields.Count - 1; num >= 0; num--)
		{
			if (!hashSet.Contains(filterFields[num].FieldName.ToUpperInvariant()))
			{
				filterFields.RemoveAt(num);
			}
		}
	}

	public static IDictionary<KeyType, ValueType> DeserializeDictionary<KeyType, ValueType>(string json)
	{
		if (!PSUtility.DeserializeObjectFromJson<IDictionary<KeyType, ValueType>>(json, new Type[2]
		{
			typeof(KeyType),
			typeof(ValueType)
		}, out var createdObject) || createdObject == null)
		{
			return new Dictionary<KeyType, ValueType>();
		}
		return createdObject;
	}

	public static IEnumerable<GridColumn> GetGridColumns(TableQueryInfo tableInfo, IEnumerable<PWAViewReportField> baseFields)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		string afterColumnKey = null;
		foreach (PWAViewReportField item in baseFields.Where((PWAViewReportField f) => !string.IsNullOrEmpty(f.SQLName)))
		{
			GridColumn val = new GridColumn();
			((BaseGridColumn)val).Name = ((item.Label != null) ? item.Label : item.Name);
			((BaseGridColumn)val).Width = item.Width;
			val.IsVisible = !item.IsHidden;
			val.FieldKey = ((item.IsCustomField > 0) ? item.FieldUID.ToString(string.Empty, CultureInfo.InvariantCulture) : item.SQLName);
			GridColumn val2 = val;
			if (tableInfo != null && (tableInfo.PostSliceIntrinsicFieldNames.Contains(item.SQLName) || (item.IsCustomField != 0 && tableInfo.PostSliceCustomFieldNames.Contains(item.SQLName))))
			{
				val2.IsAutoFilterable = false;
				tableInfo.AddPostSliceColumn(val2, afterColumnKey);
			}
			else
			{
				list.Add(val2);
				afterColumnKey = ((BaseGridColumn)val2).ColumnKey;
			}
		}
		return list;
	}

	internal static void UpdateFields(IDictionary<string, GridField> gridFieldMap, IEnumerable<PWAViewReportField> fields)
	{
		(from f in fields
			where f.IsReadOnly
			select (f.IsCustomField <= 0) ? f.SQLName : f.FieldUID.ToString(string.Empty, CultureInfo.InvariantCulture) into fk
			where gridFieldMap.ContainsKey(fk)
			select fk).Apply(delegate(string fk)
		{
			gridFieldMap[fk].EditMode = (EditMode)0;
		});
	}

	public static string SerializeWithCompressedGuids(object toSerialize)
	{
		return SerializeWithCompressedGuids(Serializer.Shared, toSerialize);
	}

	public static string SerializeWithCompressedGuids(Serializer baseSerializer, object toSerialize)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Dictionary<Type, JsonEncoder> dictionary = new Dictionary<Type, JsonEncoder>();
		dictionary[typeof(Guid)] = (JsonEncoder)((Serializer ser, object o) => JsonUtility.EncodeFunctionCall("guid", (IEnumerable<string>)new string[1] { o.ToString() }));
		return new Serializer((IDictionary<Type, JsonEncoder>)dictionary, baseSerializer).SerializeToJson(toSerialize);
	}

	public static string SerializeWithoutCompressedGuids(object toSerialize)
	{
		return SerializeWithoutCompressedGuids(Serializer.Shared, toSerialize);
	}

	public static string SerializeWithoutCompressedGuids(Serializer baseSerializer, object toSerialize)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Dictionary<Type, JsonEncoder> dictionary = new Dictionary<Type, JsonEncoder>();
		dictionary[typeof(Guid)] = (JsonEncoder)((Serializer ser, object o) => Serializer.Shared.SerializeToJson(o));
		return new Serializer((IDictionary<Type, JsonEncoder>)dictionary, baseSerializer).SerializeToJson(toSerialize);
	}
}
