using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class NormalizedGridChangeList : IEnumerable<Change>, IEnumerable
{
	public delegate ConversionType? CellConversionTypeIdRetriever(object recordKey, string fieldKey);

	private IPlatformContext _context;

	private PJTextConvGenerator _conversionGenerator;

	private ViewConstants.ViewType _viewType;

	private SortedList<int, Change> _items = new SortedList<int, Change>();

	private CellConversionTypeIdRetriever _conversionTypeRetriever;

	private Func<Guid, CustomFieldDefinition> _localCustomFieldRetriever;

	private TimeSpan _utcOffset;

	public int Count => _items.Count;

	public Change this[int index] => _items.Values[index];

	private IEnumerable<Update> Updates => _items.Values.GetUpdates();

	public NormalizedGridChangeList(IPlatformContext context, ViewConstants.ViewType viewType, TextConverter tc, bool timeStampFieldsInLocalTime = false)
		: this(context, viewType, (Guid? uid) => tc, timeStampFieldsInLocalTime)
	{
	}

	public NormalizedGridChangeList(IPlatformContext context, ViewConstants.ViewType viewType, PJTextConvGenerator gen, bool timeStampFieldsInLocalTime = false)
	{
		_context = context;
		_conversionGenerator = gen;
		_viewType = viewType;
		if (timeStampFieldsInLocalTime)
		{
			DateTime now = DateTime.Now;
			DateTime utcNow = DateTime.UtcNow;
			_utcOffset = utcNow - now;
		}
		else
		{
			_utcOffset = new TimeSpan(0L);
		}
	}

	public NormalizedGridChangeList Slice(int start, int end)
	{
		if (start < 0 || start > _items.Count || end > _items.Count || end < 0 || end < start)
		{
			throw new InvalidOperationException();
		}
		NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(_context, _viewType, _conversionGenerator);
		normalizedGridChangeList.Populate(from item in _items.Skip(start).Take(end - start)
			select item.Value);
		return normalizedGridChangeList;
	}

	public void PopulateFromJson(string changesJson)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		_conversionTypeRetriever = null;
		Populate(GridSerializer.GetChangesFromJson<Guid>(changesJson, (IEnumerable<Type>)null, (ObjectBuilderFromSerialized)delegate(string propTypeId, string serializedValue, out object createdObject)
		{
			return ProjectGridSerializerPopulator.TryBuildObjectFromPropTypeIdAndSerializedValue(propTypeId, serializedValue, out createdObject);
		}, (CellPropTypeIdRetriever)((object recordKey, string fieldKey) => ConversionTypeManager.GetConversionType(_context, fieldKey, _viewType).ToString())));
	}

	public void PopulateFromJson(string changesJson, CellConversionTypeIdRetriever customTypeConverter)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		_conversionTypeRetriever = customTypeConverter;
		Populate(GridSerializer.GetChangesFromJson<Guid>(changesJson, (IEnumerable<Type>)null, (ObjectBuilderFromSerialized)delegate(string propTypeId, string serializedValue, out object createdObject)
		{
			return ProjectGridSerializerPopulator.TryBuildObjectFromPropTypeIdAndSerializedValue(propTypeId, serializedValue, out createdObject);
		}, (CellPropTypeIdRetriever)delegate(object recordKey, string fieldKey)
		{
			ConversionType? conversionType = ((customTypeConverter != null) ? customTypeConverter(recordKey, fieldKey) : ((ConversionType?)null));
			return conversionType.HasValue ? conversionType.ToString() : ConversionTypeManager.GetConversionType(_context, fieldKey, _viewType).ToString();
		}));
	}

	public void PopulateFromJson(string changesJson, Func<Guid, CustomFieldDefinition> localCfRetriever)
	{
		_localCustomFieldRetriever = localCfRetriever;
		PopulateFromJson(changesJson);
	}

	public void Populate(IEnumerable<Change> changes)
	{
		Dictionary<int, Change> dictionary = changes.ToDictionary((Change chg) => chg.ChangeNumber);
		if (changes.Count() > dictionary.Count)
		{
			throw new InvalidOperationException("tried to add a change when there was already one with the same key present in the list.");
		}
		_items = new SortedList<int, Change>(dictionary);
		EnsureLocalizedAndDataValuePresentForAllPropUpdates();
	}

	public void AddRange(IEnumerable<Change> changes)
	{
		if (!changes.Any())
		{
			return;
		}
		if (changes.Any((Change chg) => _items.IndexOfKey(chg.ChangeNumber) != -1))
		{
			throw new InvalidOperationException("tried to add a change when there was already one with the same key present in the list.");
		}
		foreach (Change change in changes)
		{
			_items.Add(change.ChangeNumber, change);
		}
		EnsureLocalizedAndDataValuePresentForAllPropUpdates();
	}

	private void EnsureLocalizedAndDataValuePresentForAllPropUpdates()
	{
		AddFormatToChanges();
		LocalizeLookupTableUpdates();
		foreach (PropUpdate item in Updates.OfType<PropUpdate>())
		{
			if ((item.FieldKey == "CREATED_DATE" || item.FieldKey == "MOD_DATE") && item.NewProp.HasDataValue)
			{
				item.NewProp.DataValue = (DateTime)item.NewProp.DataValue + _utcOffset;
			}
			if (item.NewProp.HasDataValue && !item.NewProp.HasLocalizedValue)
			{
				if (ManualFieldUtil.IsManualField(item.FieldKey) && item.NewProp.DataValue is string)
				{
					item.NewProp.LocalizedValue = (string)item.NewProp.DataValue;
				}
				if (TryLocalizeValueForCell((Guid?)((Update)item).RecordKey, item.FieldKey, item.NewProp.DataValue, out var locValue))
				{
					item.NewProp.LocalizedValue = locValue;
				}
				else if (item.NewProp.DataValue == null)
				{
					item.NewProp.LocalizedValue = string.Empty;
				}
			}
			if (!item.NewProp.HasDataValue && item.NewProp.HasLocalizedValue)
			{
				if (TryBuildValueForCellFromLocalizedValue((Guid?)((Update)item).RecordKey, item.FieldKey, item.NewProp.LocalizedValue, out var createdObject))
				{
					item.NewProp.DataValue = createdObject;
				}
				else if (ManualFieldUtil.IsManualField(item.FieldKey))
				{
					item.NewProp.DataValue = item.NewProp.LocalizedValue;
				}
				else if (string.IsNullOrEmpty(item.NewProp.LocalizedValue))
				{
					item.NewProp.DataValue = null;
				}
			}
		}
		RemoveFormatFromDuration();
	}

	private bool TryLocalizeObject(object toLocalize, ConversionType? convType, TextConverter textConv, out string locValue)
	{
		bool flag = false;
		locValue = null;
		if (convType.HasValue && textConv != null)
		{
			ConversionType type = convType.Value;
			if (type == ConversionType.Word)
			{
				type = ConversionType.Number;
			}
			if (TextConverter.IsConvTypeSupported(type))
			{
				Type systemType = TextConverter.GetSystemType(type);
				bool flag2 = false;
				if (toLocalize != null)
				{
					Type type2 = toLocalize.GetType();
					if (type2.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type2.GetGenericTypeDefinition()) && systemType.IsAssignableFrom(type2.GetGenericArguments()[0]))
					{
						locValue = PSDBUtility.EnumerableToString(from o in ((IEnumerable)toLocalize).OfType<object>()
							select textConv.ToString(type, o), _context.LocaleCulture.TextInfo.ListSeparator);
						flag2 = true;
					}
				}
				if (!flag2)
				{
					locValue = textConv.ToString(type, toLocalize);
				}
				flag = true;
			}
		}
		if (!flag)
		{
			flag = true;
			if (toLocalize != null)
			{
				locValue = toLocalize.ToString();
			}
			else
			{
				locValue = string.Empty;
			}
		}
		return flag;
	}

	private static bool TryCreateObject(string locValue, ConversionType? convType, TextConverter textConv, out object created)
	{
		bool result = false;
		created = null;
		if (!string.IsNullOrEmpty(locValue) && convType.HasValue)
		{
			ConversionType conversionType = convType.Value;
			if (conversionType == ConversionType.Word)
			{
				conversionType = ConversionType.Number;
			}
			if (conversionType == ConversionType.Guid)
			{
				try
				{
					created = new Guid(locValue);
					result = true;
				}
				catch (FormatException)
				{
				}
			}
			else
			{
				result = textConv.TryParse(conversionType, locValue, out created);
			}
		}
		return result;
	}

	private bool TryBuildValueForCellFromLocalizedValue(Guid? recordKey, string fieldKey, string locValue, out object createdObject)
	{
		return TryCreateObject(locValue, ConversionTypeManager.GetConversionType(_context, fieldKey, _viewType), _conversionGenerator(recordKey), out createdObject);
	}

	private bool TryLocalizeValueForCell(Guid? recordKey, string fieldKey, object toLocalize, out string locValue)
	{
		ConversionType? convType = null;
		if (_conversionTypeRetriever != null)
		{
			convType = _conversionTypeRetriever(recordKey, fieldKey);
		}
		if (!convType.HasValue)
		{
			convType = ConversionTypeManager.GetConversionType(_context, fieldKey, _viewType);
		}
		return TryLocalizeObject(toLocalize, convType, _conversionGenerator(recordKey), out locValue);
	}

	private void LocalizeLookupTableUpdates()
	{
		foreach (PropUpdate item in Updates.OfType<PropUpdate>())
		{
			if (!CustomFieldUtil.IsLookupTableType(_context, _localCustomFieldRetriever, item.FieldKey, out var isMultiValueCf) || item.NewProp.DataValue == null)
			{
				continue;
			}
			if (isMultiValueCf)
			{
				if (!(item.NewProp.DataValue is List<LookupTableGridValue> list))
				{
					if (PSUtility.DeserializeObjectFromJson<List<Guid>>((string)item.NewProp.DataValue, null, out var createdObject))
					{
						item.NewProp.DataValue = createdObject;
					}
					else
					{
						item.NewProp.DataValue = null;
					}
					continue;
				}
				foreach (LookupTableGridValue item2 in list)
				{
					if (TryLocalizeValueForCell((Guid?)((Update)item).RecordKey, item.FieldKey, item2.itemValue, out var locValue))
					{
						item.NewProp.LocalizedValue = locValue;
					}
				}
				item.NewProp.DataValue = list.Select((LookupTableGridValue t) => t.itemUid).ToList();
			}
			else if (!(item.NewProp.DataValue is LookupTableGridValue lookupTableGridValue))
			{
				if (ObjectDeserializer.Deserialize(ConversionType.Guid, (string)item.NewProp.DataValue, out var createdObject2))
				{
					item.NewProp.DataValue = createdObject2;
				}
				else
				{
					item.NewProp.DataValue = null;
				}
			}
			else
			{
				if (TryLocalizeValueForCell((Guid?)((Update)item).RecordKey, item.FieldKey, lookupTableGridValue.itemValue, out var locValue2))
				{
					item.NewProp.LocalizedValue = locValue2;
				}
				item.NewProp.DataValue = lookupTableGridValue.itemValue;
			}
		}
	}

	private void AddFormatToChanges()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		foreach (Change value in _items.Values)
		{
			(from pUpd in value.Updates.OfType<PropUpdate>()
				group pUpd by (Guid?)((Update)pUpd).RecordKey).Apply(delegate(IGrouping<Guid?, PropUpdate> grp)
			{
				Dictionary<string, PropUpdate> dictionary = grp.ToDictionary((PropUpdate pUpd) => pUpd.FieldKey, ignoreMultipleEntries: true);
				foreach (string key in dictionary.Keys)
				{
					TextConvFormatSource.SourceInfo formatSourceInfo = TextConvFormatSource.GetFormatSourceInfo(key);
					if (formatSourceInfo != null && dictionary.ContainsKey(formatSourceInfo.FormatFieldName))
					{
						int? num2 = dictionary[key].NewProp.DataValue as int?;
						if (formatSourceInfo.ConversionType == ConversionType.Duration && num2.HasValue && dictionary[formatSourceInfo.FormatFieldName].NewProp.DataValue != null)
						{
							DurationFormatType durationFormatType = (DurationFormatType)Enum.ToObject(typeof(DurationFormatType), dictionary[formatSourceInfo.FormatFieldName].NewProp.DataValue);
							dictionary[key].NewProp.DataValue = DurationConverter.CreateDuration(num2.Value, (durationFormatType == (DurationFormatType)0) ? DurationFormatType.None : durationFormatType);
						}
					}
				}
			});
		}
		foreach (Change value2 in _items.Values)
		{
			for (int num = value2.Updates.Count - 1; num >= 0; num--)
			{
				if ((int)value2.Updates[num].Type == 2)
				{
					Update obj = value2.Updates[num];
					PropUpdate val = (PropUpdate)(object)((obj is PropUpdate) ? obj : null);
					if (TextConvFormatSource.IsFormatField(val.FieldKey))
					{
						value2.Updates.RemoveAt(num);
					}
				}
			}
		}
	}

	private void RemoveFormatFromDuration()
	{
		Updates.OfType<PropUpdate>().Apply(delegate(PropUpdate upd)
		{
			TextConvFormatSource.SourceInfo formatSourceInfo = TextConvFormatSource.GetFormatSourceInfo(upd.FieldKey);
			if (formatSourceInfo != null && formatSourceInfo.ConversionType == ConversionType.Duration && upd.NewProp.DataValue is IDuration duration)
			{
				upd.NewProp.DataValue = duration.Value;
			}
		});
	}

	public IEnumerator<Change> GetEnumerator()
	{
		return _items.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _items.Values.GetEnumerator();
	}
}
