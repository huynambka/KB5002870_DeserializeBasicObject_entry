using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.JScript;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GridSerializer : IJsonSerializable, IHierarchyQueryable
{
	private enum GridOperationalConstants
	{
		HierarchyOutlineText,
		HierarchyOutlineLevel,
		GroupingOutlineLevel,
		HierarchyDescendantCount,
		GroupingDescendantCount,
		GanttDependents,
		GanttBarStyleIds,
		GridRowStyleId,
		RecordEditMode
	}

	private static class Crc32
	{
		private static uint[] CrcTable = new uint[256]
		{
			0u, 1996959894u, 3993919788u, 2567524794u, 124634137u, 1886057615u, 3915621685u, 2657392035u, 249268274u, 2044508324u,
			3772115230u, 2547177864u, 162941995u, 2125561021u, 3887607047u, 2428444049u, 498536548u, 1789927666u, 4089016648u, 2227061214u,
			450548861u, 1843258603u, 4107580753u, 2211677639u, 325883990u, 1684777152u, 4251122042u, 2321926636u, 335633487u, 1661365465u,
			4195302755u, 2366115317u, 997073096u, 1281953886u, 3579855332u, 2724688242u, 1006888145u, 1258607687u, 3524101629u, 2768942443u,
			901097722u, 1119000684u, 3686517206u, 2898065728u, 853044451u, 1172266101u, 3705015759u, 2882616665u, 651767980u, 1373503546u,
			3369554304u, 3218104598u, 565507253u, 1454621731u, 3485111705u, 3099436303u, 671266974u, 1594198024u, 3322730930u, 2970347812u,
			795835527u, 1483230225u, 3244367275u, 3060149565u, 1994146192u, 31158534u, 2563907772u, 4023717930u, 1907459465u, 112637215u,
			2680153253u, 3904427059u, 2013776290u, 251722036u, 2517215374u, 3775830040u, 2137656763u, 141376813u, 2439277719u, 3865271297u,
			1802195444u, 476864866u, 2238001368u, 4066508878u, 1812370925u, 453092731u, 2181625025u, 4111451223u, 1706088902u, 314042704u,
			2344532202u, 4240017532u, 1658658271u, 366619977u, 2362670323u, 4224994405u, 1303535960u, 984961486u, 2747007092u, 3569037538u,
			1256170817u, 1037604311u, 2765210733u, 3554079995u, 1131014506u, 879679996u, 2909243462u, 3663771856u, 1141124467u, 855842277u,
			2852801631u, 3708648649u, 1342533948u, 654459306u, 3188396048u, 3373015174u, 1466479909u, 544179635u, 3110523913u, 3462522015u,
			1591671054u, 702138776u, 2966460450u, 3352799412u, 1504918807u, 783551873u, 3082640443u, 3233442989u, 3988292384u, 2596254646u,
			62317068u, 1957810842u, 3939845945u, 2647816111u, 81470997u, 1943803523u, 3814918930u, 2489596804u, 225274430u, 2053790376u,
			3826175755u, 2466906013u, 167816743u, 2097651377u, 4027552580u, 2265490386u, 503444072u, 1762050814u, 4150417245u, 2154129355u,
			426522225u, 1852507879u, 4275313526u, 2312317920u, 282753626u, 1742555852u, 4189708143u, 2394877945u, 397917763u, 1622183637u,
			3604390888u, 2714866558u, 953729732u, 1340076626u, 3518719985u, 2797360999u, 1068828381u, 1219638859u, 3624741850u, 2936675148u,
			906185462u, 1090812512u, 3747672003u, 2825379669u, 829329135u, 1181335161u, 3412177804u, 3160834842u, 628085408u, 1382605366u,
			3423369109u, 3138078467u, 570562233u, 1426400815u, 3317316542u, 2998733608u, 733239954u, 1555261956u, 3268935591u, 3050360625u,
			752459403u, 1541320221u, 2607071920u, 3965973030u, 1969922972u, 40735498u, 2617837225u, 3943577151u, 1913087877u, 83908371u,
			2512341634u, 3803740692u, 2075208622u, 213261112u, 2463272603u, 3855990285u, 2094854071u, 198958881u, 2262029012u, 4057260610u,
			1759359992u, 534414190u, 2176718541u, 4139329115u, 1873836001u, 414664567u, 2282248934u, 4279200368u, 1711684554u, 285281116u,
			2405801727u, 4167216745u, 1634467795u, 376229701u, 2685067896u, 3608007406u, 1308918612u, 956543938u, 2808555105u, 3495958263u,
			1231636301u, 1047427035u, 2932959818u, 3654703836u, 1088359270u, 936918000u, 2847714899u, 3736837829u, 1202900863u, 817233897u,
			3183342108u, 3401237130u, 1404277552u, 615818150u, 3134207493u, 3453421203u, 1423857449u, 601450431u, 3009837614u, 3294710456u,
			1567103746u, 711928724u, 3020668471u, 3272380065u, 1510334235u, 755167117u
		};

		public static uint GetCrc32(IEnumerable<string> strings)
		{
			uint num = uint.MaxValue;
			foreach (string @string in strings)
			{
				for (int i = 0; i < @string.Length; i++)
				{
					num = (num >> 8) ^ CrcTable[(num & 0xFF) ^ (byte)@string[i]];
				}
			}
			return num ^ 0xFFFFFFFFu;
		}
	}

	[DataContract]
	internal class HierarchyState : IJsonSerializable
	{
		[DataMember]
		public List<object> recordKeys { get; set; }

		[DataMember]
		public List<int> recordIdxs { get; set; }

		[DataMember]
		public List<int> recordDescendantCounts { get; set; }

		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}
	}

	[DataContract]
	protected class SerializedUpdate<T>
	{
		[DataMember]
		public T recordKey;

		[DataMember]
		public int type;

		[DataMember]
		public string fieldKey;

		[DataMember]
		public int newOutlineLevel;

		[DataMember]
		public T afterRecordKey;

		[DataMember]
		public SerializedProp newProp;

		[DataMember]
		public int levelDelta;
	}

	[DataContract]
	protected class SerializedProp
	{
		[DataMember]
		public bool hasDataValue;

		[DataMember]
		public bool hasLocalizedValue;

		[DataMember]
		public string localizedValue;

		[DataMember]
		public string dataValue;
	}

	[DataContract]
	protected class SerializedChange<T>
	{
		[DataMember]
		public int changeNumber;

		[DataMember]
		public List<SerializedUpdate<T>> updates;
	}

	internal class HierarchyQueryNode : IHierarchyQueryNode
	{
		public int OutlineLevel { get; set; }

		public bool IsParent { get; set; }

		public object Key { get; set; }

		public object ParentKey { get; set; }
	}

	private interface IRowIndexView
	{
		DataRow this[int i] { get; }

		int Count { get; }

		object KeyAt(int i);
	}

	private class ArrayRowIndexView : IRowIndexView
	{
		private DataRow[] _items;

		private DataColumn _keyColumn;

		public DataRow this[int i] => _items[i];

		public int Count => _items.Length;

		public object KeyAt(int i)
		{
			return this[i][_keyColumn];
		}

		public ArrayRowIndexView(DataRow[] items, string keyColumn)
		{
			_items = items;
			_keyColumn = (items.Any() ? items.First().Table.Columns[keyColumn] : null);
		}
	}

	private class MutableRowIndexView : IRowIndexView
	{
		private class MutableKeyIndex<T> : IEnumerable<T>, IEnumerable
		{
			private LinkedList<T> _list;

			private IDictionary<T, LinkedListNode<T>> _listIdx;

			public MutableKeyIndex(IEnumerable<T> keys)
			{
				_list = new LinkedList<T>(keys);
				_listIdx = new Dictionary<T, LinkedListNode<T>>(_list.Count);
				for (LinkedListNode<T> linkedListNode = _list.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
				{
					_listIdx[linkedListNode.Value] = linkedListNode;
				}
			}

			public bool Insert(T key, T afterKey)
			{
				bool result = false;
				if (_listIdx.ContainsKey(afterKey) && !_listIdx.ContainsKey(key))
				{
					_listIdx[key] = _list.AddAfter(_listIdx[afterKey], key);
					result = true;
				}
				return result;
			}

			public bool Remove(T key)
			{
				bool result = false;
				if (_listIdx.ContainsKey(key))
				{
					_list.Remove(_listIdx[key]);
					_listIdx.Remove(key);
					result = true;
				}
				return result;
			}

			public IEnumerator<T> GetEnumerator()
			{
				return _list.GetEnumerator();
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return _list.GetEnumerator();
			}
		}

		private IList<object> _keys;

		private IDictionary<object, DataRow> _drIndex;

		public DataRow this[int i] => _drIndex[_keys[i]];

		public int Count => _keys.Count;

		public object KeyAt(int i)
		{
			return _keys[i];
		}

		public MutableRowIndexView(IEnumerable<DataRow> rows, IEnumerable<Update> postViewIndexUpdates, DataColumn keyColumn)
		{
			Func<DataRow, object> keySelector = (DataRow dr) => dr[keyColumn];
			_drIndex = rows.ToDictionary(keySelector);
			ProcessUpdatesAndPopulateKeys(rows.Select((DataRow dr) => dr[keyColumn]), postViewIndexUpdates);
		}

		private void ProcessUpdatesAndPopulateKeys(IEnumerable<object> keys, IEnumerable<Update> postViewIndexUpdates)
		{
			MutableKeyIndex<object> mutableKeyIndex = new MutableKeyIndex<object>(keys);
			foreach (Update postViewIndexUpdate in postViewIndexUpdates)
			{
				bool flag = true;
				if (postViewIndexUpdate.Type == Update.UpdateType.Insert)
				{
					InsertRecordUpdate insertRecordUpdate = postViewIndexUpdate as InsertRecordUpdate;
					flag = mutableKeyIndex.Insert(insertRecordUpdate.RecordKey, insertRecordUpdate.AfterRecordKey);
				}
				else if (postViewIndexUpdate.Type == Update.UpdateType.Delete)
				{
					flag = mutableKeyIndex.Remove(postViewIndexUpdate.RecordKey);
				}
				if (!flag)
				{
					ULS.SendTraceTag(1731343462u, (ULSCat)0, (ULSTraceLevel)100, "Tried to insert after or delete a record that was not found on the server. Key being updated was {0}.", new object[1] { postViewIndexUpdate.RecordKey });
				}
			}
			_keys = mutableKeyIndex.ToList();
		}
	}

	private class DataRowComparer<T> : IComparer<T>
	{
		private IDictionary<string, GridField> _fields;

		private FieldOrderCollection _fieldOrderCollection;

		private Func<T, DataRow> _dataRowSelector;

		private bool _strict;

		public DataRowComparer(GridSerializer serializer, FieldOrderCollection fieldOrderCollection, Func<T, DataRow> dataRowSelector, bool strict)
		{
			_fields = serializer.GridFieldMap;
			_dataRowSelector = dataRowSelector;
			_strict = strict;
			_fieldOrderCollection = new FieldOrderCollection();
			_fieldOrderCollection.AddRange(fieldOrderCollection);
			if (!string.IsNullOrEmpty(serializer.HierarchyOutlineTextColumnName))
			{
				_fieldOrderCollection.Add(new FieldOrder(serializer.HierarchyOutlineTextColumnName, isDescending: false));
			}
			_fieldOrderCollection.Add(new FieldOrder(serializer.KeyColumnName, isDescending: false));
		}

		public int Compare(T x, T y)
		{
			DataRow dataRow = _dataRowSelector(x);
			DataRow dataRow2 = _dataRowSelector(y);
			if (dataRow == null || dataRow2 == null)
			{
				if (dataRow != null)
				{
					return 1;
				}
				if (dataRow2 != null)
				{
					return -1;
				}
				return 0;
			}
			foreach (FieldOrder item in _fieldOrderCollection)
			{
				if (item != null)
				{
					DataColumn dataColumn = dataRow.Table.Columns[item.FieldKey];
					if (dataColumn == null)
					{
						ULS.SendTraceTag(1718104684u, (ULSCat)0, (ULSTraceLevel)50, "Tried to sort by column {0} when it was not present.", new object[1] { item.FieldKey });
						return 0;
					}
					int num = CompareFields(dataRow.Field<object>(dataColumn), dataRow2.Field<object>(dataColumn), _strict, _fields[item.FieldKey]);
					if (num != 0)
					{
						return item.IsDescending ? (-num) : num;
					}
				}
			}
			return 0;
		}
	}

	private class FilterExpressionUtility : IFilterExpressionUtility
	{
		public GridField GridField { get; set; }

		public CultureInfo LocaleCulture { get; set; }
	}

	private interface IFilterExpression
	{
		bool Evaluate(DataRow dr, FilterExpressionUtility utility);
	}

	private class FilterSVFieldComparison : IFilterExpression
	{
		private GridField _field;

		private FilterComparisonOperator _op;

		private object _dataValue;

		public FilterSVFieldComparison(GridField field, FilterComparisonOperator op, object dataValue)
		{
			_field = field;
			_op = op;
			_dataValue = dataValue;
		}

		public bool Evaluate(DataRow dr, FilterExpressionUtility utility)
		{
			utility.GridField = _field;
			return _op.SingleValueCompare(dr.Field<object>(_field.FieldKey), _dataValue, utility);
		}
	}

	private class FilterMVFieldComparison : IFilterExpression
	{
		private GridField _field;

		private FilterComparisonOperator _op;

		private IEnumerable<object> _dataValues;

		public FilterMVFieldComparison(GridField field, FilterComparisonOperator op, IEnumerable<object> dataValues)
		{
			_field = field;
			_op = op;
			_dataValues = NormalizeMultiValueEntry(field, dataValues);
		}

		public bool Evaluate(DataRow dr, FilterExpressionUtility utility)
		{
			utility.GridField = _field;
			return _op.MultiValueCompare((IEnumerable<object>)dr.Field<object>(_field.FieldKey), _dataValues, utility);
		}
	}

	private class FilterLogicalAnd : IFilterExpression
	{
		private IEnumerable<IFilterExpression> _expressions;

		public FilterLogicalAnd(IEnumerable<IFilterExpression> expressions)
		{
			if (expressions == null || !expressions.Any())
			{
				throw new ArgumentNullException("expressions");
			}
			_expressions = expressions;
		}

		public bool Evaluate(DataRow dr, FilterExpressionUtility utility)
		{
			return _expressions.Aggregate(seed: true, (bool accum, IFilterExpression expr) => accum && expr.Evaluate(dr, utility));
		}
	}

	private class FilterLogicalOr : IFilterExpression
	{
		private IEnumerable<IFilterExpression> _expressions;

		public FilterLogicalOr(IEnumerable<IFilterExpression> expressions)
		{
			if (expressions == null || !expressions.Any())
			{
				throw new ArgumentNullException("expressions");
			}
			_expressions = expressions;
		}

		public bool Evaluate(DataRow dr, FilterExpressionUtility utility)
		{
			return _expressions.Aggregate(seed: false, (bool accum, IFilterExpression expr) => accum || expr.Evaluate(dr, utility));
		}
	}

	private class FilterAlwaysTrue : IFilterExpression
	{
		public bool Evaluate(DataRow dr, FilterExpressionUtility utility)
		{
			return true;
		}
	}

	private class EqualsOperator : FilterComparisonOperator
	{
		public EqualsOperator()
			: base("Equals", SVCompare, MVCompare)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			return utility.GridField.Compare(dataValue1, dataValue2, strict: false) == 0;
		}

		public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
		{
			if (dataValue1 == null || dataValue2 == null)
			{
				return dataValue1 == dataValue2;
			}
			GridFieldSingleValueComparer comparer = new GridFieldSingleValueComparer(utility.GridField, strict: false);
			return dataValue1.SequenceEqual(dataValue2, comparer);
		}
	}

	private class NotEqualOperator : FilterComparisonOperator
	{
		public NotEqualOperator()
			: base("NotEqual", SVCompare, MVCompare)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			return utility.GridField.Compare(dataValue1, dataValue2, strict: false) != 0;
		}

		public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
		{
			return !EqualsOperator.MVCompare(dataValue1, dataValue2, utility);
		}
	}

	private class LessThanOperator : FilterComparisonOperator
	{
		public LessThanOperator()
			: base("LessThan", SVCompare, null)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			return utility.GridField.Compare(dataValue1, dataValue2, strict: false) < 0;
		}
	}

	private class LessThanOrEqualOperator : FilterComparisonOperator
	{
		public LessThanOrEqualOperator()
			: base("LessThanOrEqual", SVCompare, null)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			return utility.GridField.Compare(dataValue1, dataValue2, strict: false) <= 0;
		}
	}

	private class GreaterThanOperator : FilterComparisonOperator
	{
		public GreaterThanOperator()
			: base("GreaterThan", SVCompare, null)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			return utility.GridField.Compare(dataValue1, dataValue2, strict: false) > 0;
		}
	}

	private class GreaterThanOrEqualOperator : FilterComparisonOperator
	{
		public GreaterThanOrEqualOperator()
			: base("GreaterThanOrEqual", SVCompare, null)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			return utility.GridField.Compare(dataValue1, dataValue2, strict: false) >= 0;
		}
	}

	private class BeginsWithOperator : FilterComparisonOperator
	{
		public BeginsWithOperator()
			: base("BeginsWith", SVCompare, null)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			string text = dataValue1 as string;
			string text2 = dataValue2 as string;
			if (text != null && text2 != null)
			{
				return text.StartsWith(text2, ignoreCase: true, utility.LocaleCulture);
			}
			return false;
		}
	}

	private class ContainsOperator : FilterComparisonOperator
	{
		public ContainsOperator()
			: base("Contains", SVCompare, MVCompare)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			string text = dataValue1 as string;
			string text2 = dataValue2 as string;
			if (text != null && text2 != null)
			{
				return text.ToLower(utility.LocaleCulture).Contains(text2.ToLower(utility.LocaleCulture));
			}
			return false;
		}

		public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
		{
			if (dataValue1 == null || dataValue2 == null || dataValue2.Count() != 1)
			{
				return false;
			}
			string v2 = dataValue2.First() as string;
			return dataValue1.OfType<string>().Any((string dataValue3) => SVCompare(dataValue3, v2, utility));
		}
	}

	private class ExcludesOperator : FilterComparisonOperator
	{
		public ExcludesOperator()
			: base("Excludes", SVCompare, MVCompare)
		{
		}

		public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
		{
			return !ContainsOperator.SVCompare(dataValue1, dataValue2, utility);
		}

		public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
		{
			return !ContainsOperator.MVCompare(dataValue1, dataValue2, utility);
		}
	}

	private class ContainsValuesOperator : FilterComparisonOperator
	{
		public ContainsValuesOperator()
			: base("ContainsValues", null, MVCompare)
		{
		}

		public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
		{
			if (dataValue1 == null || dataValue2 == null)
			{
				return dataValue1 == dataValue2;
			}
			GridFieldSingleValueComparer comparer = new GridFieldSingleValueComparer(utility.GridField, strict: false);
			return dataValue1.Intersect(dataValue2, comparer).Count() == dataValue2.Count();
		}
	}

	private class ExcludesValuesOperator : FilterComparisonOperator
	{
		public ExcludesValuesOperator()
			: base("ExcludesValues", null, MVCompare)
		{
		}

		public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
		{
			return !ContainsValuesOperator.MVCompare(dataValue1, dataValue2, utility);
		}
	}

	private class AutoFilterEntry : IJsonSerializable
	{
		public string DisplayString { get; set; }

		public object DataValue { get; set; }

		public string ToJson(Serializer s)
		{
			object value = DisplayString;
			if (string.Equals(DisplayString ?? string.Empty, (DataValue as string) ?? string.Empty))
			{
				value = 1;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("displayString", value);
			dictionary.Add("dataValue", DataValue);
			Dictionary<string, object> o = dictionary;
			return ((s == null) ? Serializer.Shared : s).SerializeToJson(o);
		}
	}

	private class AutoFilterInternalEntry
	{
		public object DataValue;

		public DataRow DataRow;
	}

	private class AutoFilterInternalEntryEqualityComparer : IEqualityComparer<AutoFilterInternalEntry>
	{
		private GridField _field;

		public AutoFilterInternalEntryEqualityComparer(GridField field)
		{
			_field = field;
		}

		public bool Equals(AutoFilterInternalEntry x, AutoFilterInternalEntry y)
		{
			return _field.Compare(x.DataValue, y.DataValue, strict: false) == 0;
		}

		public int GetHashCode(AutoFilterInternalEntry obj)
		{
			return (obj.DataValue ?? string.Empty).GetHashCode();
		}
	}

	private class GridFieldSingleValueComparer : IComparer<object>, IEqualityComparer<object>
	{
		private GridField _field;

		private bool _strict;

		public GridFieldSingleValueComparer(GridField field, bool strict)
		{
			_field = field;
			_strict = strict;
		}

		public int Compare(object x, object y)
		{
			return _field.Compare(x, y, _strict);
		}

		public new bool Equals(object x, object y)
		{
			return _field.Compare(x, y, _strict) == 0;
		}

		public int GetHashCode(object obj)
		{
			return (obj ?? string.Empty).GetHashCode();
		}
	}

	private interface ICompleteHierarchyProvider<TKey>
	{
		void ApplyLevelOutlineUpdate(OutlineLevelUpdate update);

		void ApplyInsertUpdate(InsertRecordUpdate update);

		void ApplyRemoveUpdate(RemoveRecordUpdate update);

		TKey GetParent(TKey key);

		int? GetOutlineLevel(TKey key);

		bool IsParent(TKey key);
	}

	private class CompleteHierarchyProvider<TKey, TTag> : IJsonSerializable, ICompleteHierarchyProvider<TKey> where TTag : IJsonSerializable
	{
		private class Node
		{
			private IList<Node> _children;

			public TKey Key { get; set; }

			public Node Parent { get; set; }

			public TTag Tag { get; set; }

			public IList<Node> Children
			{
				get
				{
					if (_children == null)
					{
						_children = new List<Node>();
					}
					return _children;
				}
			}

			public bool AnyChildren()
			{
				if (_children != null)
				{
					return _children.Count > 0;
				}
				return false;
			}
		}

		private IDictionary<TKey, Node> _nodesByKey;

		private Node _topLevelNode;

		private TKey GetKeyFromTableRow(DataRow dr)
		{
			return dr.Field<TKey>("Key");
		}

		private TTag GetTagFromTableRow(DataRow dr)
		{
			if (dr.Table.Columns.Contains("Tag"))
			{
				return dr.Field<TTag>("Tag");
			}
			return default(TTag);
		}

		private int GetParentIdxFromTableRow(DataRow dr)
		{
			return dr.Field<int>("Parent");
		}

		private Node GetParentFromTableIdx(IList<DataRow> rows, int idx)
		{
			return GetNodeFromTableIdx(rows, GetParentIdxFromTableRow(rows[idx]));
		}

		private Node GetNodeFromTableIdx(IList<DataRow> rows, int idx)
		{
			return _nodesByKey[GetKeyFromTableRow(rows[idx])];
		}

		public CompleteHierarchyProvider(IEnumerable<DataRow> completeHierarchy)
		{
			if (completeHierarchy == null || !completeHierarchy.Any())
			{
				throw new ArgumentNullException("completeHierarchy");
			}
			_nodesByKey = new Dictionary<TKey, Node>();
			DataRow[] array = completeHierarchy.ToArray();
			foreach (DataRow item in completeHierarchy)
			{
				TKey keyFromTableRow = GetKeyFromTableRow(item);
				_nodesByKey.Add(keyFromTableRow, new Node
				{
					Key = keyFromTableRow,
					Parent = null,
					Tag = GetTagFromTableRow(item)
				});
			}
			for (int i = 1; i < array.Length; i++)
			{
				Node nodeFromTableIdx = GetNodeFromTableIdx(array, i);
				Node parentFromTableIdx = GetParentFromTableIdx(array, i);
				parentFromTableIdx.Children.Add(nodeFromTableIdx);
				nodeFromTableIdx.Parent = parentFromTableIdx;
			}
			_topLevelNode = GetNodeFromTableIdx(array, 0);
		}

		public TKey GetParent(TKey key)
		{
			if (_nodesByKey[key].Parent != null)
			{
				return _nodesByKey[key].Parent.Key;
			}
			return default(TKey);
		}

		public int? GetOutlineLevel(TKey key)
		{
			int? num = null;
			if (_nodesByKey.ContainsKey(key))
			{
				num = 0;
				Node node = _nodesByKey[key];
				while (node.Parent != null)
				{
					num++;
					node = node.Parent;
					if (num > _nodesByKey.Count)
					{
						throw new InvalidOperationException("There was a cycle in the hierarchy of nodes: either a node with its parent set to itself or multi-level cycle.");
					}
				}
			}
			return num;
		}

		private void IndentTask(TKey key)
		{
			Node node = _nodesByKey[key];
			int num = node.Parent.Children.IndexOf(node);
			if (num == 0)
			{
				throw new InvalidOperationException("Invalid outline level change: cannot indent a record with no previous siblings.");
			}
			Node node2 = node.Parent.Children[num - 1];
			node.Parent.Children.RemoveAt(num);
			node.Parent = node2;
			node2.Children.Add(node);
		}

		private void OutdentTask(TKey key)
		{
			Node node = _nodesByKey[key];
			int num = node.Parent.Children.IndexOf(node) + 1;
			while (num < node.Parent.Children.Count)
			{
				node.Parent.Children[num].Parent = node;
				node.Children.Add(node.Parent.Children[num]);
				node.Parent.Children.RemoveAt(num);
			}
			Node parent = node.Parent.Parent;
			if (parent == null)
			{
				throw new InvalidOperationException("Invalid outline level change: cannot outdent a record past the top level.");
			}
			int num2 = parent.Children.IndexOf(node.Parent);
			node.Parent.Children.Remove(node);
			node.Parent = parent;
			parent.Children.Insert(num2 + 1, node);
		}

		private void Insert(TKey key, TKey afterKey, int? outlineLevel)
		{
			if (!_nodesByKey.ContainsKey(afterKey))
			{
				throw new InvalidOperationException();
			}
			Node node = new Node();
			node.Key = key;
			Node node2 = node;
			_nodesByKey.Add(key, node2);
			Node node3 = _nodesByKey[afterKey];
			Node node4 = ((!outlineLevel.HasValue) ? node3.Parent : node3);
			if (outlineLevel.HasValue)
			{
				int? num = GetOutlineLevel(node4.Key);
				if (outlineLevel > num + 1)
				{
					throw new InvalidOperationException("invalid outline level for inserted record.");
				}
				while (true)
				{
					int? num2 = outlineLevel;
					int? num3 = num + 1;
					if (num2.GetValueOrDefault() >= num3.GetValueOrDefault() || !(num2.HasValue & num3.HasValue) || node4 == null)
					{
						break;
					}
					num--;
					node3 = node4;
					node4 = node4.Parent;
				}
				if (node4 == null)
				{
					throw new InvalidOperationException("invalid outline level for inserted record.");
				}
			}
			IList<Node> children = node4.Children;
			if (node3 == node4)
			{
				children.Insert(0, node2);
			}
			else
			{
				children.Insert(children.IndexOf(node3) + 1, node2);
			}
			node2.Parent = node4;
		}

		private void Delete(TKey key)
		{
			if (!_nodesByKey.ContainsKey(key))
			{
				return;
			}
			Node node = _nodesByKey[key];
			if (node.Parent == null)
			{
				throw new InvalidOperationException("cannot delete top level record.");
			}
			IEnumerable<Node> descendants = GetDescendants(node);
			node.Parent.Children.Remove(node);
			_nodesByKey.Remove(node.Key);
			foreach (Node item in descendants)
			{
				_nodesByKey.Remove(item.Key);
			}
		}

		private IEnumerable<Node> GetDescendants(Node n)
		{
			List<Node> list = new List<Node>();
			foreach (Node child in n.Children)
			{
				list.Add(child);
				list.AddRange(GetDescendants(child));
			}
			return list;
		}

		public void ApplyLevelOutlineUpdate(OutlineLevelUpdate update)
		{
			if (update.LevelDelta > 0)
			{
				for (int i = 0; i < update.LevelDelta; i++)
				{
					IndentTask((TKey)update.RecordKey);
				}
				return;
			}
			for (int num = 0; num > update.LevelDelta; num--)
			{
				OutdentTask((TKey)update.RecordKey);
			}
		}

		public void ApplyInsertUpdate(InsertRecordUpdate update)
		{
			Insert((TKey)update.RecordKey, (TKey)update.AfterRecordKey, update.NewOutlineLevel);
		}

		public void ApplyRemoveUpdate(RemoveRecordUpdate update)
		{
			Delete((TKey)update.RecordKey);
		}

		public bool IsParent(TKey key)
		{
			if (_nodesByKey.ContainsKey(key))
			{
				return _nodesByKey[key].AnyChildren();
			}
			return false;
		}

		public string ToJson(Serializer s)
		{
			List<Node> list = new List<Node>();
			Flatten(new Node[1] { _topLevelNode }, list);
			Dictionary<TKey, int> nodeListIdx = new Dictionary<TKey, int>();
			int num = 0;
			foreach (Node item in list)
			{
				nodeListIdx[item.Key] = num++;
			}
			return ((s != null) ? s : Serializer.Shared).SerializeToJson(list.Select((Node node) => new Dictionary<string, object>
			{
				{ "Key", node.Key },
				{
					"Parent",
					(node.Parent == null) ? ((int?)null) : new int?(nodeListIdx[node.Parent.Key])
				},
				{ "Tag", node.Tag }
			}));
		}

		private static void Flatten(IEnumerable<Node> nodeList, List<Node> flattenedNodes)
		{
			foreach (Node node in nodeList)
			{
				flattenedNodes.Add(node);
				Flatten(node.Children, flattenedNodes);
			}
		}
	}

	private class HierarchySet
	{
		protected delegate void HierarchyNodeFunction(HierarchyNode n, int outlineLevel);

		protected delegate bool HierarchyNodePredicate(HierarchyNode n, int outlineLevel);

		protected delegate void HierarchyNodeListFunction(IList<HierarchyNode> nodes, int outlineLevel);

		protected List<HierarchyNode> _topLevelNodes = new List<HierarchyNode>();

		protected HierarchyValidationMode _validationMode;

		private DataColumn _parentKeyCol;

		private DataColumn _outlineLevelCol;

		private DataColumn _descendantCol;

		private DataColumn _keyCol;

		protected IDictionary<object, HierarchyNode> _filteredNodes;

		protected IDictionary<object, DataRow> _unfilteredRows;

		protected GridSerializer Serializer { get; private set; }

		protected virtual string ParentKeyColumnName => Serializer.HierarchyParentKeyColumnName;

		protected DataColumn ParentKeyColumn
		{
			get
			{
				if (_parentKeyCol == null)
				{
					_parentKeyCol = TryAddColumn(ParentKeyColumnName, null);
				}
				return _parentKeyCol;
			}
		}

		protected virtual string OutlineLevelColumnName => Serializer.HierarchyOutlineLevelColumnName;

		protected DataColumn OutlineLevelColumn
		{
			get
			{
				if (_outlineLevelCol == null)
				{
					_outlineLevelCol = TryAddColumn(OutlineLevelColumnName, typeof(int));
				}
				return _outlineLevelCol;
			}
		}

		protected virtual string DescendantCountColumnName => Serializer.HierarchyDescendantCountColumnName;

		protected DataColumn DescendantCountColumn
		{
			get
			{
				if (_descendantCol == null)
				{
					_descendantCol = TryAddColumn(DescendantCountColumnName, typeof(int));
				}
				return _descendantCol;
			}
		}

		protected string KeyColumnName => Serializer.KeyColumnName;

		protected virtual DataColumn KeyColumn
		{
			get
			{
				if (_keyCol == null)
				{
					_keyCol = Serializer._sourceTable.Columns[KeyColumnName];
				}
				return _keyCol;
			}
		}

		public virtual FieldOrderCollection SortOrder => Serializer.SortedColumns;

		public IEnumerable<object> ParentKeys
		{
			get
			{
				List<object> keys = new List<object>();
				if (Serializer._completeHierarchyProvider == null)
				{
					ForEachNode(delegate(HierarchyNode node, int outlineLevel)
					{
						if (node.Children != null)
						{
							keys.Add(node.Row[KeyColumn]);
						}
					}, null);
				}
				else
				{
					ForEachNode(delegate(HierarchyNode node, int outlineLevel)
					{
						if (Serializer._completeHierarchyProvider.IsParent(node.Row[KeyColumn]))
						{
							keys.Add(node.Row[KeyColumn]);
						}
					}, null);
				}
				return keys;
			}
		}

		private DataColumn TryAddColumn(string columnName, Type ColumnType)
		{
			DataColumn dataColumn;
			if (!Serializer._sourceTable.Columns.Contains(columnName))
			{
				dataColumn = new DataColumn(columnName, (ColumnType != null) ? ColumnType : typeof(object));
				Serializer._sourceTable.Columns.Add(dataColumn);
			}
			else
			{
				dataColumn = Serializer._sourceTable.Columns[columnName];
			}
			return dataColumn;
		}

		public HierarchySet(GridSerializer serializer, IEnumerable<DataRow> unfilteredRows, IEnumerable<DataRow> filteredRows, HierarchyValidationMode validationMode)
		{
			Serializer = serializer;
			_validationMode = validationMode;
			Func<DataRow, object> keySelector = (DataRow dr) => dr[KeyColumn];
			_unfilteredRows = unfilteredRows.ToDictionary(keySelector);
			_filteredNodes = filteredRows.ToDictionary((DataRow dr) => dr[KeyColumn], (DataRow dr) => new HierarchyNode(dr));
		}

		private void PopulateParentChildRelationshipsAndRestoreFilteredAncestors()
		{
			ICollection<HierarchyNode> values = _filteredNodes.Values;
			Dictionary<object, HierarchyNode> dictionary;
			do
			{
				dictionary = new Dictionary<object, HierarchyNode>();
				foreach (HierarchyNode item in values)
				{
					object obj = item.Row[KeyColumn];
					object obj2 = ((Serializer._completeHierarchyProvider == null) ? item.Row.Field<object>(ParentKeyColumn) : FindNextParentInUnfilteredHierarchy(obj));
					if (obj2 == null || obj2.Equals(obj))
					{
						_topLevelNodes.Add(item);
						continue;
					}
					if (_filteredNodes.ContainsKey(obj2))
					{
						_filteredNodes[obj2].AddChild(item);
						continue;
					}
					if (dictionary.ContainsKey(obj2))
					{
						dictionary[obj2].AddChild(item);
						continue;
					}
					dictionary[obj2] = new HierarchyNode(_unfilteredRows[obj2]);
					dictionary[obj2].AddChild(item);
				}
				SPUtility.MergeDictionaries(_filteredNodes, dictionary);
				values = dictionary.Values;
			}
			while (dictionary.Any());
			if (_topLevelNodes.Count == 0 && _filteredNodes.Values.Count > 0)
			{
				ULS.SendTraceTag(540892u, (ULSCat)0, (ULSTraceLevel)10, "GridSerializer.HierarchySet.PopulateParentChildRelationshipsAndRestoreFilteredAncestors: couldn't find a top level node even though there where nodes to process.  Circular dependancy?", new object[0]);
				if (_validationMode == HierarchyValidationMode.ThrowOnInvalidSet)
				{
					throw new ArgumentException("Couldn't find any top level nodes.");
				}
			}
			if (_validationMode != HierarchyValidationMode.None)
			{
				ValidateParentRelationships();
			}
		}

		private void ValidateParentRelationships()
		{
			HashSet<HierarchyNode> nodes = new HashSet<HierarchyNode>(_filteredNodes.Values);
			Action<HierarchyNode> traverse = null;
			traverse = delegate(HierarchyNode node)
			{
				nodes.Remove(node);
				if (node.Children != null)
				{
					node.Children.ForEach(delegate(HierarchyNode child)
					{
						traverse(child);
					});
				}
			};
			_topLevelNodes.ForEach(delegate(HierarchyNode topLevelNode)
			{
				traverse(topLevelNode);
			});
			if (nodes.Count > 0)
			{
				object obj = nodes.First().Row[KeyColumn];
				ULS.SendTraceTag(540893u, (ULSCat)0, (ULSTraceLevel)10, "GridSerializer.HierarchySet.ValidateParentRelationships: Couldn't traverse to all nodes, unexpected loop around item: {0}.", new object[1] { obj });
				if (_validationMode == HierarchyValidationMode.ThrowOnInvalidSet)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Found a parent loop around item {0}.", new object[1] { obj }));
				}
			}
		}

		public object FindNextParentInUnfilteredHierarchy(object key)
		{
			do
			{
				key = Serializer._completeHierarchyProvider.GetParent(key);
			}
			while (key != null && !_unfilteredRows.ContainsKey(key));
			return key;
		}

		public virtual void Init()
		{
			PopulateParentChildRelationshipsAndRestoreFilteredAncestors();
			PopulateOutlineLevels();
			PopulateDescendantCount();
		}

		public IEnumerable<DataRow> BuildRowCollection(bool sort)
		{
			List<DataRow> rows = new List<DataRow>();
			DataRowComparer<HierarchyNode> dataRowComparer = new DataRowComparer<HierarchyNode>(Serializer, SortOrder, (HierarchyNode node) => node.Row, strict: true);
			Action<List<HierarchyNode>> AccumulateLevel = null;
			AccumulateLevel = delegate(List<HierarchyNode> nodes)
			{
				if (nodes != null)
				{
					if (sort)
					{
						using (new SPMonitoredScope("JSGrid.Serializer.BuildRowCollection.Sort"))
						{
							nodes.Sort(dataRowComparer);
						}
					}
					nodes.ForEach(delegate(HierarchyNode node)
					{
						rows.Add(node.Row);
						AccumulateLevel(node.Children);
					});
				}
			};
			AccumulateLevel(_topLevelNodes);
			return rows;
		}

		public IEnumerable<IHierarchyQueryNode> GetPagedHierarchySet(int first, int count)
		{
			IEnumerable<DataRow> source = BuildRowCollection(sort: true);
			List<HierarchyQueryNode> list = new List<HierarchyQueryNode>();
			HashSet<object> parentKeys = new HashSet<object>();
			Func<DataRow, HierarchyQueryNode> func = delegate(DataRow dr)
			{
				object obj = FindNextParentInUnfilteredHierarchy(dr[KeyColumn]);
				if (obj != null)
				{
					parentKeys.Add(obj);
				}
				return new HierarchyQueryNode
				{
					Key = dr[KeyColumnName],
					ParentKey = obj,
					OutlineLevel = (int)dr[OutlineLevelColumn]
				};
			};
			if (source.Count() <= first)
			{
				first = 0;
			}
			foreach (DataRow item in source.Skip(first).Take(count))
			{
				list.Add(func(item));
			}
			if (first > 0 && list.Count > 0)
			{
				for (object parentKey = list[0].ParentKey; parentKey != null; parentKey = list[0].ParentKey)
				{
					list.Insert(0, func(_unfilteredRows[parentKey]));
				}
			}
			list.ForEach(delegate(HierarchyQueryNode node)
			{
				node.IsParent = parentKeys.Contains((IComparable)node.Key);
			});
			return list;
		}

		public virtual void PostProcessSlicedSet(IEnumerable<DataRow> slicedRows)
		{
		}

		public virtual void PopulateDescendantCount()
		{
			PopulateDescendantCountRecursive(_topLevelNodes);
		}

		public virtual void PopulateOutlineLevels()
		{
			if (Serializer._completeHierarchyProvider == null)
			{
				ForEachNode(delegate(HierarchyNode node, int outlineLevel)
				{
					node.Row[OutlineLevelColumn] = outlineLevel;
				}, null);
			}
			else
			{
				ForEachNode(delegate(HierarchyNode node, int outlineLevel)
				{
					node.Row[OutlineLevelColumn] = Serializer._completeHierarchyProvider.GetOutlineLevel(node.Row[KeyColumn]);
				}, null);
			}
		}

		public IEnumerable<object> ExpandTo(uint expandToLevel)
		{
			List<object> keyList = new List<object>();
			Func<IEnumerable<HierarchyNode>, int, bool> Visit = null;
			Visit = delegate(IEnumerable<HierarchyNode> nodes, int level)
			{
				if (nodes != null)
				{
					foreach (HierarchyNode node in nodes)
					{
						if (level >= expandToLevel && node.Children != null)
						{
							keyList.Add(node.Row[KeyColumnName]);
						}
						Visit(node.Children, level + 1);
					}
				}
				return true;
			};
			Visit(_topLevelNodes, 0);
			return keyList;
		}

		public HierarchyState GenerateHierarchyState(IEnumerable<object> recordKeys)
		{
			HashSet<object> keySet = new HashSet<object>(recordKeys);
			List<object> orderedKeyList = new List<object>(keySet.Count);
			List<int> orderedIndexList = new List<int>(keySet.Count);
			List<int> orderedDescendantCountList = new List<int>(keySet.Count);
			int recordIdx = -1;
			Action<IEnumerable<HierarchyNode>> Visit = null;
			Visit = delegate(IEnumerable<HierarchyNode> nodes)
			{
				if (nodes != null)
				{
					foreach (HierarchyNode node in nodes)
					{
						int item = ++recordIdx;
						Visit(node.Children);
						object item2 = node.Row[KeyColumn.ColumnName];
						if (keySet.Contains(item2))
						{
							orderedKeyList.Add(item2);
							orderedIndexList.Add(item);
							orderedDescendantCountList.Add(node.Row.Field<int?>(DescendantCountColumn.ColumnName) ?? 0);
						}
					}
				}
			};
			Visit(_topLevelNodes);
			HierarchyState hierarchyState = new HierarchyState();
			hierarchyState.recordKeys = orderedKeyList;
			hierarchyState.recordIdxs = orderedIndexList;
			hierarchyState.recordDescendantCounts = orderedDescendantCountList;
			return hierarchyState;
		}

		protected void ForEachNode(HierarchyNodeFunction fn, HierarchyNodePredicate pred)
		{
			ForEachNode(fn, null, pred, _topLevelNodes, 0);
		}

		protected void ForEachNodeList(HierarchyNodeListFunction fn, HierarchyNodePredicate pred)
		{
			ForEachNode(null, fn, pred, _topLevelNodes, 0);
		}

		private void ForEachNode(HierarchyNodeFunction nodeFn, HierarchyNodeListFunction nodesFn, HierarchyNodePredicate pred, IList<HierarchyNode> nodes, int outlineLevel)
		{
			if (nodes == null || nodes.Count <= 0)
			{
				return;
			}
			foreach (HierarchyNode node in nodes)
			{
				if (pred == null || pred(node, outlineLevel + 1))
				{
					ForEachNode(nodeFn, nodesFn, pred, node.Children, outlineLevel + 1);
				}
				nodeFn?.Invoke(node, outlineLevel);
			}
			nodesFn?.Invoke(nodes, outlineLevel);
		}

		private int PopulateDescendantCountRecursive(IList<HierarchyNode> curNodes)
		{
			int num = 0;
			if (curNodes != null)
			{
				foreach (HierarchyNode curNode in curNodes)
				{
					int num2 = PopulateDescendantCountRecursive(curNode.Children);
					if (num2 != 0 || !curNode.Row.IsNull(DescendantCountColumn))
					{
						curNode.Row.SetField(DescendantCountColumn, (num2 != 0) ? new int?(num2) : ((int?)null));
					}
					num += num2;
				}
				num += curNodes.Count;
			}
			return num;
		}
	}

	private sealed class GroupedSet : HierarchySet
	{
		private IList<GroupingNode> _generatedRows = new List<GroupingNode>();

		private IList<GroupingNode> _slicedGeneratedRows = new List<GroupingNode>();

		private IList<int> _groupedColumnDepths;

		private bool _bSharePointGrid;

		private IList<object> _groupingRowStyleIds;

		private int _groupingDepth;

		private DataColumn _keyColumn;

		private IDictionary<object, int> _levelMap = new Dictionary<object, int>();

		public int GroupingDepth => Math.Max(_groupingDepth, base.Serializer._groupedColumns.Count);

		protected override string DescendantCountColumnName => base.Serializer.GroupingDescendantCountColumnName;

		protected override string OutlineLevelColumnName => base.Serializer.GroupingOutlineLevelColumnName;

		protected override string ParentKeyColumnName => base.Serializer.GroupingParentKeyColumnName;

		protected override DataColumn KeyColumn
		{
			get
			{
				if (_keyColumn == null)
				{
					base.Serializer._sourceTable.PrimaryKey = null;
					DataColumn dataColumn = base.Serializer._sourceTable.Columns[base.KeyColumnName];
					dataColumn.ColumnName = base.KeyColumnName + "_old";
					_keyColumn = base.Serializer._sourceTable.Columns.Add(base.KeyColumnName, typeof(object));
					foreach (DataRow row in base.Serializer._sourceTable.Rows)
					{
						row[_keyColumn] = row[dataColumn];
					}
					base.Serializer._sourceTable.Columns.Remove(dataColumn);
				}
				return _keyColumn;
			}
		}

		public override FieldOrderCollection SortOrder
		{
			get
			{
				FieldOrderCollection fieldOrderCollection = new FieldOrderCollection();
				fieldOrderCollection.AddRange(base.Serializer._groupedColumns);
				fieldOrderCollection.AddRange(base.Serializer.SortedColumns);
				return fieldOrderCollection;
			}
		}

		public IList<GroupingNode> SlicedGeneratedRows => _slicedGeneratedRows;

		public GroupedSet(GridSerializer serializer, IEnumerable<DataRow> unfilteredRows, IEnumerable<DataRow> filteredRows, bool bSharePointGrid, IDictionary<string, HashSet<object>> groupValuesToBeFiltered)
			: base(serializer, unfilteredRows, filteredRows, HierarchyValidationMode.None)
		{
			_bSharePointGrid = bSharePointGrid;
			_groupedColumnDepths = new int[base.Serializer._groupedColumns.Count];
			_groupingRowStyleIds = ((base.Serializer._groupingGanttBarStyleIds != null) ? base.Serializer._groupingGanttBarStyleIds.ToArray() : null);
			List<GroupingNode> list = new List<GroupingNode>();
			DataRowComparer<DataRow> comparer = new DataRowComparer<DataRow>(base.Serializer, SortOrder, (DataRow dr) => dr, strict: false);
			foreach (DataRow item in filteredRows.OrderBy((DataRow dr) => dr, comparer))
			{
				GroupingNode groupingNode = null;
				int? num = null;
				for (int num2 = 0; num2 < base.Serializer._groupedColumns.Count; num2++)
				{
					string fieldKey = base.Serializer._groupedColumns[num2].FieldKey;
					DataColumn column = base.Serializer._sourceTable.Columns[fieldKey];
					if (!num.HasValue)
					{
						if (list.Count - 1 < num2 || CompareFields(list[num2].DataVal, item.Field<object>(column), strict: false, base.Serializer.GridFieldMap[fieldKey]) != 0)
						{
							num = num2;
							for (int num3 = list.Count - 1; num3 >= num2; num3--)
							{
								list.RemoveAt(num2);
							}
						}
						else
						{
							groupingNode = list[num2];
						}
					}
					if ((groupValuesToBeFiltered == null || !groupValuesToBeFiltered.ContainsKey(fieldKey) || !groupValuesToBeFiltered[fieldKey].Contains(item.Field<object>(column))) && num.HasValue && num <= num2)
					{
						GroupingNode groupingNode2 = CreateGroupingNode(num2, fieldKey, item, groupingNode);
						if (groupingNode == null)
						{
							_topLevelNodes.Add(groupingNode2);
						}
						list.Add(groupingNode2);
						groupingNode = groupingNode2;
					}
				}
				groupingNode.AddChild(new HierarchyNode(item));
				item[base.ParentKeyColumn] = (string)groupingNode.Row[KeyColumn.ColumnName];
			}
			foreach (GroupingNode generatedRow in _generatedRows)
			{
				base.Serializer._sourceTable.Rows.Add(generatedRow.Row);
			}
			if (base.Serializer._enableHierarchicalGrouping)
			{
				PopulateHierarchicalGroupingColumns();
			}
		}

		public override void Init()
		{
			PopulateDescendantCount();
			if (!_bSharePointGrid)
			{
				PopulateOutlineLevels();
			}
		}

		private GroupingNode CreateGroupingNode(int columnLevel, string columnName, DataRow row, GroupingNode parentNode)
		{
			return CreateGroupingNode(columnLevel, columnName, row, parentNode, GenerateGroupedRowKey(row, columnLevel), row.Field<object>(columnName));
		}

		private GroupingNode CreateGroupingNode(int columnLevel, string columnName, DataRow row, GroupingNode parentNode, string newKey, object dataValue)
		{
			DataRow dataRow = base.Serializer._sourceTable.NewRow();
			dataRow[base.ParentKeyColumn] = parentNode?.Row[KeyColumn];
			dataRow[KeyColumn] = newKey;
			IList<GroupBy> list = new List<GroupBy>();
			for (int i = 0; i <= columnLevel; i++)
			{
				GroupBy groupBy = new GroupBy(base.Serializer._groupedColumns[i].FieldKey, (columnName == base.Serializer._groupedColumns[i].FieldKey) ? dataValue : row[base.Serializer._groupedColumns[i].FieldKey]);
				list.Add(groupBy);
				if (groupBy.FieldKey != KeyColumn.ColumnName)
				{
					dataRow.SetField(groupBy.FieldKey, groupBy.DataValue);
				}
			}
			GroupingNode groupingNode = new GroupingNode(dataRow, dataValue, list, parentNode);
			_generatedRows.Add(groupingNode);
			return groupingNode;
		}

		public override void PopulateOutlineLevels()
		{
			SetOutlineLevels(_topLevelNodes, 0, 0, null);
		}

		private void SetOutlineLevels(IList<HierarchyNode> nodes, int outlineLevel, int lastGroupingLevel, object lastDataVal)
		{
			if (nodes == null || nodes.Count <= 0)
			{
				return;
			}
			foreach (HierarchyNode node in nodes)
			{
				if (node is GroupingNode groupingNode)
				{
					int num = outlineLevel + ((lastGroupingLevel != groupingNode.Criteria.Count - 1 && lastDataVal != null && _levelMap.ContainsKey(lastDataVal)) ? (_groupedColumnDepths[lastGroupingLevel] - _levelMap[lastDataVal]) : 0);
					SetOutlineLevels(groupingNode.Children, num + 1, groupingNode.Criteria.Count - 1, groupingNode.DataVal);
					SetOutlineLevel(groupingNode, num);
					_groupingDepth = Math.Max(_groupingDepth, num + 1);
				}
			}
		}

		private void PopulateHierarchicalGroupingColumns()
		{
			int i;
			for (i = base.Serializer._groupedColumns.Count - 1; i >= 0; i--)
			{
				string fieldKey = base.Serializer._groupedColumns[i].FieldKey;
				if (base.Serializer.GridFieldMap[fieldKey].HierarchyTable == null || base.Serializer.GridFieldMap[fieldKey].MultiValue)
				{
					continue;
				}
				ForEachNodeList(delegate(IList<HierarchyNode> nodes, int outlineLevel)
				{
					if (outlineLevel == i)
					{
						int val = ProcessGroupingNodeListForHierarchy(nodes, base.Serializer._groupedColumns[i], i);
						_groupedColumnDepths[i] = Math.Max(val, _groupedColumnDepths[i]);
					}
				}, (HierarchyNode n, int outlineLevel) => outlineLevel <= i);
			}
		}

		private int ComputeLevel(IDictionary<object, object> hTable, object item)
		{
			int num = 0;
			object obj;
			for (obj = item; obj != null; obj = hTable[obj])
			{
				num++;
				if (_levelMap.ContainsKey(obj))
				{
					num += _levelMap[obj];
					break;
				}
			}
			obj = item;
			while (obj != null && !_levelMap.ContainsKey(obj))
			{
				num = (_levelMap[obj] = num - 1);
				obj = hTable[obj];
			}
			return _levelMap[item];
		}

		private int ProcessGroupingNodeListForHierarchy(IList<HierarchyNode> nodes, FieldOrder order, int columnLevel)
		{
			int num = 0;
			IDictionary<object, object> hierarchyTable = base.Serializer.GridFieldMap[order.FieldKey].HierarchyTable;
			IDictionary<object, GroupingNode> dictionary = new Dictionary<object, GroupingNode>();
			foreach (GroupingNode node in nodes)
			{
				object obj = node.Row.Field<object>(order.FieldKey);
				if (obj != null && hierarchyTable.ContainsKey(obj))
				{
					dictionary[obj] = node;
				}
			}
			object[] array = dictionary.Keys.ToArray();
			foreach (object obj2 in array)
			{
				num = Math.Max(ComputeLevel(hierarchyTable, obj2), num);
				object obj3 = hierarchyTable[obj2];
				if (obj3 == null)
				{
					continue;
				}
				IList<object> list = new List<object>();
				while (obj3 != null && !dictionary.ContainsKey(obj3))
				{
					list.Add(obj3);
					obj3 = hierarchyTable[obj3];
				}
				GroupingNode groupingNode2 = dictionary[obj2];
				GroupingNode groupingNode3 = ((obj3 != null) ? dictionary[obj3] : null);
				string text = GenerateGroupedRowKey(groupingNode2.Row, columnLevel);
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					text = text + ':' + list[num2].ToString();
					GroupingNode groupingNode4 = CreateGroupingNode(columnLevel, order.FieldKey, groupingNode2.Row, groupingNode3, text, list[num2]);
					dictionary.Add(list[num2], groupingNode4);
					if (groupingNode3 == null)
					{
						nodes.Add(groupingNode4);
						groupingNode4.Parent = groupingNode2.Parent;
					}
					groupingNode3 = groupingNode4;
				}
				nodes.Remove(groupingNode2);
				groupingNode3.AddChild(groupingNode2);
				groupingNode2.Parent = groupingNode3;
			}
			return num;
		}

		private void SetOutlineLevel(GroupingNode n, int outlineLevel)
		{
			n.Row[base.OutlineLevelColumn] = outlineLevel;
			if (base.Serializer._groupingGanttBarStyleIds != null)
			{
				n.Row[base.Serializer.GanttBarStyleIdsColumnName] = _groupingRowStyleIds[outlineLevel % _groupingRowStyleIds.Count];
			}
		}

		public override void PostProcessSlicedSet(IEnumerable<DataRow> slicedRows)
		{
			Dictionary<object, DataRow> dictionary = slicedRows.ToDictionary((DataRow dr) => dr[KeyColumn.ColumnName]);
			IList<GroupingNode> list = new List<GroupingNode>();
			Dictionary<object, DataRow> dictionary2 = new Dictionary<object, DataRow>();
			foreach (GroupingNode generatedRow in _generatedRows)
			{
				if (!dictionary.TryGetValue(generatedRow.Row[KeyColumn.ColumnName], out var value))
				{
					continue;
				}
				dictionary2[generatedRow.Row[KeyColumn.ColumnName]] = generatedRow.Row;
				generatedRow.Row = value;
				foreach (GroupBy criterion in generatedRow.Criteria)
				{
					if (criterion.FieldKey != KeyColumn.ColumnName)
					{
						value[criterion.FieldKey] = value.Table.Columns[criterion.FieldKey].DefaultValue;
					}
				}
				if (generatedRow.Parent == null || !dictionary.ContainsKey(generatedRow.Parent.Row[KeyColumn.ColumnName]))
				{
					list.Add(generatedRow);
				}
			}
			HashSet<HierarchyNode> visitedNodes = new HashSet<HierarchyNode>();
			Action<GroupingNode> Visit = null;
			Visit = delegate(GroupingNode node)
			{
				if (!visitedNodes.Contains(node))
				{
					visitedNodes.Add(node);
					if (node.Children != null)
					{
						foreach (HierarchyNode child in node.Children)
						{
							if (child is GroupingNode obj)
							{
								Visit(obj);
							}
						}
					}
					_slicedGeneratedRows.Add(node);
				}
			};
			foreach (GroupingNode item in list)
			{
				Visit(item);
			}
			if (base.Serializer._fnPopulateGroupingRows != null)
			{
				base.Serializer._fnPopulateGroupingRows(_slicedGeneratedRows);
			}
			foreach (GroupingNode generatedRow2 in _generatedRows)
			{
				if (dictionary2.TryGetValue(generatedRow2.Row[KeyColumn.ColumnName], out var value2))
				{
					generatedRow2.Row = value2;
				}
			}
		}

		private string GenerateGroupedRowKey(DataRow seedRow, int groupOutlineLevel)
		{
			StringBuilder stringBuilder = new StringBuilder(base.Serializer.GroupingRecordKeyPrefix);
			stringBuilder.Append(" ");
			for (int i = 0; i <= groupOutlineLevel; i++)
			{
				string fieldKey = base.Serializer._groupedColumns[i].FieldKey;
				stringBuilder.Append(fieldKey);
				stringBuilder.Append(":");
				object obj = seedRow.Field<object>(fieldKey);
				if (obj != null)
				{
					if (base.Serializer.GridFieldMap[fieldKey].MultiValue)
					{
						foreach (object item in (IEnumerable)obj)
						{
							if (item != null)
							{
								stringBuilder.Append(item.ToString());
								stringBuilder.Append("_");
							}
						}
					}
					else
					{
						stringBuilder.Append(obj.ToString());
					}
				}
				if (i != groupOutlineLevel)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}
	}

	public const string DefaultGroupingRecordKeyPrefix = "grp_";

	public const string DefaultGanttBarStyleIdsColumnName = "_GANTTBARSTYLEIDS";

	public const string DefaultGridRowStyleIdColumnName = "_GRIDROWSTYLEID";

	public const string DefaultGroupingDescendantCountColumnName = "_GRPDESC";

	public const string DefaultGroupingOutlineLevelColumnName = "_GRPLVL";

	public const string DefaultGroupingParentKeyColumnName = "_GRPPAR";

	public const string DefaultHierarchyDescendantCountColumnName = "_HIERDESC";

	public const string DefaultHierarchyOutlineLevelColumnName = "_HIERLEVEL";

	public const string DefaultRecordEditModeColumnName = "_EDITMODE";

	private Dictionary<GridOperationalConstants, string> _gridOperationalConstantsFieldKeyMap = new Dictionary<GridOperationalConstants, string>();

	private DataTable _sourceTable;

	private DataTable _explicitFilteredRows;

	private IDictionary<string, object> _ganttInfo;

	private bool _isHierarchyEnabled;

	private bool _hierarchyReserved;

	private GanttStyleInfo _ganttStyleInfo;

	private PostFilterUpdate _gridCellStyleUpdater;

	private PostFilterUpdate _recordEditModeUpdater;

	private IDictionary<string, LookupTypeInfo> _lookupTypes;

	private IEnumerable<GridField> _fields;

	private IEnumerable<GridColumn> _columns;

	private IEnumerable<PivotedGridColumn> _pivotedColumns;

	private PopulateGroupingRows _fnPopulateGroupingRows;

	private FieldOrderCollection _groupedColumns;

	private IEnumerable<object> _groupingGridRowStyleIds;

	private IEnumerable<object> _groupingGanttBarStyleIds;

	private bool _ganttReserved;

	private ObjectBuilderFromLocalized _objectBuilder;

	private ObjectBuilderFromSerialized _objectBuilderFromSerialized;

	private List<Change> _localChanges;

	private List<Update> _postViewIndexRelatedChanges;

	private IDictionary<object, DataRowState> _clientChangedRows = new Dictionary<object, DataRowState>();

	private IDictionary<object, IDictionary<string, object>> _originalPropertyValues = new Dictionary<object, IDictionary<string, object>>();

	private bool _enableHierarchicalGrouping;

	private IEnumerable<object> _hierarchyStateKeys;

	private uint? _hierarchyExpandLevel;

	private IDictionary<string, FilterComparisonOperator> _rowFilterOperators;

	private bool _serializeUnfilteredHierarchy;

	private ICompleteHierarchyProvider<object> _completeHierarchyProvider;

	private HierarchyValidationMode _hierarchyValidationMode;

	internal bool _bSharePointGrid;

	public IDictionary<string, HashSet<object>> groupValuesToBeFiltered;

	internal IDictionary<string, string> FilterState;

	private IDictionary<string, object> _additionalParams;

	private IDictionary<string, CellStyle> _cellStyles;

	private string _listSeparator = ";";

	private IDictionary<string, GridField> _fieldMap;

	private IDictionary<string, GridColumn> _columnMap;

	private IDictionary<object, DataRow> _index;

	private IDictionary<Type, JsonEncoder> _jsonEncoders;

	private static readonly FilterComparisonOperator[] _builtInOperators = new FilterComparisonOperator[11]
	{
		new EqualsOperator(),
		new NotEqualOperator(),
		new LessThanOperator(),
		new LessThanOrEqualOperator(),
		new GreaterThanOperator(),
		new GreaterThanOrEqualOperator(),
		new BeginsWithOperator(),
		new ContainsOperator(),
		new ExcludesOperator(),
		new ContainsValuesOperator(),
		new ExcludesValuesOperator()
	};

	private static XmlSchemaSet rowFilterSchemaSet = new XmlSchemaSet();

	private static string rowFilterXsdMarkup = "\r\n            <xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>\r\n                <xs:element name='Filter'>\r\n                    <xs:complexType>\r\n                        <xs:sequence>\r\n                            <xs:choice>\r\n                                <xs:element name='FieldComparison' type='FieldComparison' />\r\n                                <xs:element name='LogicalOperator' type='LogicalOperator' />\r\n                            </xs:choice>\r\n                        </xs:sequence>\r\n                    </xs:complexType>\r\n                </xs:element>\r\n\r\n                <xs:complexType name='FieldComparison'>\r\n                    <xs:sequence>\r\n                        <xs:element name='Field' type='xs:string' />\r\n                        <xs:element name='Operator' type='xs:string' />\r\n                        <xs:element name='Operand' type='xs:anyType' maxOccurs='unbounded' />\r\n                    </xs:sequence>\r\n                </xs:complexType>\r\n\r\n                <xs:complexType name='LogicalOperator'>\r\n                    <xs:sequence minOccurs='2' maxOccurs='unbounded'>\r\n                        <xs:choice>\r\n                            <xs:element name='FieldComparison' type='FieldComparison' />\r\n                            <xs:element name='LogicalOperator' type='LogicalOperator' />\r\n                        </xs:choice>\r\n                    </xs:sequence>\r\n                    <xs:attribute name='Type' type='LogicalOperatorType' use='required' />\r\n                </xs:complexType>\r\n\r\n                <xs:simpleType name='LogicalOperatorType'>\r\n                    <xs:restriction base='xs:string'>\r\n                        <xs:enumeration value='And' />\r\n                        <xs:enumeration value='Or' />\r\n                    </xs:restriction>\r\n                </xs:simpleType>\r\n            </xs:schema>";

	private string _dummyColumnName;

	public string GroupingRecordKeyPrefix { get; set; }

	public string GanttBarStyleIdsColumnName { get; set; }

	public string GridRowStyleIdColumnName { get; set; }

	public string GroupingDescendantCountColumnName { get; set; }

	public string GroupingOutlineLevelColumnName { get; set; }

	public string GroupingParentKeyColumnName { get; set; }

	public string HierarchyDescendantCountColumnName { get; set; }

	public string HierarchyOutlineLevelColumnName { get; set; }

	public string RecordEditModeColumnName { get; set; }

	internal bool SharePointGrid
	{
		get
		{
			return _bSharePointGrid;
		}
		set
		{
			_bSharePointGrid = value;
		}
	}

	public bool DisableRecordKeyHash { get; set; }

	public uint? RememberedRecordKeyHash { get; set; }

	public string HierarchyParentKeyColumnName { get; private set; }

	public string HierarchyOutlineTextColumnName { get; private set; }

	public string GanttDependentsColumnName { get; private set; }

	public IEnumerable<string> AutoFilterColumnKeys { get; set; }

	public static string StringPropTypeId => "String";

	public string KeyColumnName { get; private set; }

	public CultureInfo LocaleCulture { get; set; }

	public string RowFilter { get; set; }

	public IDictionary<string, string> RowAutoFilter { get; set; }

	public SerializeMode Mode { get; set; }

	public PagingFilter PagingFilter { get; set; }

	public Action<DataTable> PostProcess { get; set; }

	public Func<IEnumerable<object>, SliceUpdate> PostSliceFieldAppender { get; set; }

	public FieldOrderCollection SortedColumns { get; set; }

	public IDictionary<string, object> AdditionalParams
	{
		get
		{
			if (_additionalParams == null)
			{
				_additionalParams = new Dictionary<string, object>();
			}
			return _additionalParams;
		}
	}

	public IDictionary<string, CellStyle> CellStyles
	{
		get
		{
			if (_cellStyles == null)
			{
				_cellStyles = new Dictionary<string, CellStyle>();
			}
			return _cellStyles;
		}
	}

	private bool IsGanttEnabled => _ganttInfo != null;

	public bool IsHierarchyEnabled => _isHierarchyEnabled;

	public bool IsGroupingEnabled
	{
		get
		{
			if (_groupedColumns != null)
			{
				return _groupedColumns.Any();
			}
			return false;
		}
	}

	public bool IsGanttJavaScriptRequired
	{
		get
		{
			if (!_ganttReserved)
			{
				return IsGanttEnabled;
			}
			return true;
		}
	}

	public PaneLayout PaneLayout { get; set; }

	public string MultiValueSeparator
	{
		get
		{
			return _listSeparator;
		}
		set
		{
			_listSeparator = value;
		}
	}

	public IEnumerable<GridField> GridFields
	{
		get
		{
			return _fields;
		}
		set
		{
			_fields = value;
			_fieldMap = null;
		}
	}

	public bool IncludeNonGridFields { get; set; }

	public IDictionary<string, GridField> GridFieldMap
	{
		get
		{
			if (_fieldMap == null && GridFields != null)
			{
				_fieldMap = GridFields.ToDictionary((GridField fld) => fld.FieldKey);
			}
			return _fieldMap;
		}
	}

	public IEnumerable<GridColumn> GridColumns
	{
		get
		{
			return _columns;
		}
		set
		{
			_columns = value;
			_columnMap = null;
		}
	}

	public IDictionary<string, GridColumn> GridColumnMap
	{
		get
		{
			if (_columnMap == null && GridColumns != null)
			{
				_columnMap = GridColumns.ToDictionary((GridColumn col) => col.ColumnKey);
			}
			return _columnMap;
		}
	}

	public IEnumerable<PivotedGridColumn> PivotedGridColumns => _pivotedColumns;

	public KeyDeserializer KeyDeserializer { get; set; }

	public GanttStyleInfo GanttStyleInfo => _ganttStyleInfo;

	protected IDictionary<object, DataRow> Index
	{
		get
		{
			if (_index == null)
			{
				_index = _sourceTable.Rows.OfType<DataRow>().ToDictionary((DataRow dr) => dr[KeyColumnName]);
			}
			return _index;
		}
	}

	public IDictionary<Type, JsonEncoder> JsonEncoders
	{
		get
		{
			if (_jsonEncoders == null)
			{
				_jsonEncoders = new Dictionary<Type, JsonEncoder>();
			}
			return _jsonEncoders;
		}
	}

	public object BottomRecordKey { get; set; }

	public bool EnableAutoFilterEntryGeneration { get; set; }

	internal int? ExplicitRowFilterCount
	{
		get
		{
			if (_explicitFilteredRows != null)
			{
				return _explicitFilteredRows.Rows.Count;
			}
			return null;
		}
	}

	private int? MinimalModeRecordCount { get; set; }

	private int? CurrentTopRecord { get; set; }

	private bool InMinimalMode { get; set; }

	private string DummyColumnName
	{
		get
		{
			if (_dummyColumnName == null)
			{
				_dummyColumnName = "!";
				while (_sourceTable.Columns.Contains(_dummyColumnName))
				{
					_dummyColumnName += "!";
				}
			}
			return _dummyColumnName;
		}
	}

	public GridSerializer(SerializeMode mode, DataTable externalSourceTable, string keyColumnName, FieldOrderCollection sortedColumns, IEnumerable<GridField> gridFields, IEnumerable<GridColumn> gridColumns)
	{
		if (string.IsNullOrEmpty(keyColumnName))
		{
			throw new ArgumentNullException("keyColumnName");
		}
		if (sortedColumns == null)
		{
			throw new ArgumentNullException("sortedColumns");
		}
		if (gridFields == null)
		{
			throw new ArgumentNullException("gridFields");
		}
		StoreSourceTable(externalSourceTable);
		GroupingRecordKeyPrefix = "grp_";
		GanttBarStyleIdsColumnName = "_GANTTBARSTYLEIDS";
		GridRowStyleIdColumnName = "_GRIDROWSTYLEID";
		GroupingDescendantCountColumnName = "_GRPDESC";
		GroupingOutlineLevelColumnName = "_GRPLVL";
		GroupingParentKeyColumnName = "_GRPPAR";
		HierarchyDescendantCountColumnName = "_HIERDESC";
		HierarchyOutlineLevelColumnName = "_HIERLEVEL";
		RecordEditModeColumnName = "_EDITMODE";
		Mode = mode;
		KeyColumnName = keyColumnName;
		SortedColumns = ValidateOrderCollection(sortedColumns);
		GridFields = gridFields;
		GridColumns = gridColumns;
		PaneLayout = PaneLayout.GridOnly;
		LocaleCulture = CultureInfo.CurrentCulture;
	}

	private FieldOrderCollection ValidateOrderCollection(FieldOrderCollection fields)
	{
		if (_bSharePointGrid)
		{
			return fields;
		}
		IEnumerable<FieldOrder> enumerable = fields.Where((FieldOrder fieldOrder) => !_sourceTable.Columns.Contains(fieldOrder.FieldKey));
		foreach (FieldOrder item in enumerable)
		{
			ULS.SendTraceTag(1718104683u, (ULSCat)0, (ULSTraceLevel)50, "Tried to sort by column {0} when it was not present.", new object[1] { item.FieldKey });
		}
		return new FieldOrderCollection(fields.Where((FieldOrder fieldOrder) => _sourceTable.Columns.Contains(fieldOrder.FieldKey)));
	}

	private void StoreSourceTable(DataTable externalSourceTable)
	{
		_sourceTable = externalSourceTable;
		if (_sourceTable == null)
		{
			_sourceTable = new DataTable();
			_sourceTable.Locale = CultureInfo.InvariantCulture;
		}
		if (_sourceTable.DataSet != null || (_sourceTable.Constraints != null && _sourceTable.Constraints.Count != 0))
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			foreach (DataColumn column in _sourceTable.Columns)
			{
				DataColumn dataColumn2 = new DataColumn(column.ColumnName, column.DataType);
				if (column.DataType == typeof(DateTime))
				{
					dataColumn2.DateTimeMode = column.DateTimeMode;
				}
				dataTable.Columns.Add(dataColumn2);
			}
			foreach (DataRow row in _sourceTable.Rows)
			{
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2.ItemArray = (object[])row.ItemArray.Clone();
				dataTable.Rows.Add(dataRow2);
			}
			_sourceTable = dataTable;
		}
		foreach (DataColumn column2 in _sourceTable.Columns)
		{
			column2.AllowDBNull = true;
			column2.ReadOnly = false;
		}
	}

	public static int DefaultCompare(object left, object right, bool strict)
	{
		if (left is IComparable comparable)
		{
			try
			{
				return comparable.CompareTo(right);
			}
			catch (ArgumentException innerException)
			{
				throw new InvalidOperationException(SPResource.GetString("JSGrid_ComparedDifferentTypes"), innerException);
			}
		}
		if (left == null)
		{
			if (right == null)
			{
				return 0;
			}
			return -1;
		}
		throw new InvalidOperationException(SPResource.GetString("JSGrid_ComparedTypesMustImplementIComparable"));
	}

	public void RestoreHierarchyState(string originalStateAsJson)
	{
		HierarchyState hierarchyState = null;
		if (!string.IsNullOrEmpty(originalStateAsJson))
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(HierarchyState));
			using (XmlDictionaryReader reader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(originalStateAsJson), new XmlDictionaryReaderQuotas()))
			{
				hierarchyState = (HierarchyState)dataContractJsonSerializer.ReadObject(reader, verifyObjectName: false);
			}
			if (KeyDeserializer != null)
			{
				hierarchyState.recordKeys = hierarchyState.recordKeys.Select((object key) => KeyDeserializer(key.ToString())).ToList();
			}
		}
		_hierarchyExpandLevel = null;
		_hierarchyStateKeys = hierarchyState?.recordKeys;
	}

	public void SetHierarchyStateExpandedToLevel(uint level)
	{
		_hierarchyStateKeys = null;
		_hierarchyExpandLevel = level;
	}

	public void EnableIncrementalChanges(ObjectBuilderFromLocalized objectBuilder)
	{
		_objectBuilder = objectBuilder;
		_localChanges = new List<Change>();
		_postViewIndexRelatedChanges = new List<Update>();
	}

	public void ApplyIncrementalChanges(IEnumerable<Change> changes)
	{
		_localChanges.AddRange(changes);
	}

	public void ApplyPostViewIncrementalInsertsAndDeletes(IEnumerable<Change> changes)
	{
		_postViewIndexRelatedChanges.AddRange(changes.SelectMany((Change ch) => ch.Updates.Where((Update upd) => upd.Type == Update.UpdateType.Delete || upd.Type == Update.UpdateType.Insert).ToArray()));
	}

	private static object TryBuildObject(object recordKey, string fieldKey, string rawSerializedValue, IEnumerable<Type> embeddedDataTypes, ObjectBuilderFromSerialized builder, CellPropTypeIdRetriever propTypeGenerator)
	{
		bool flag = false;
		object createdObject = null;
		if (builder != null)
		{
			flag = builder(propTypeGenerator(recordKey, fieldKey), rawSerializedValue, out createdObject);
		}
		if (!flag && rawSerializedValue != null)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(object), embeddedDataTypes);
			using XmlDictionaryReader reader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(rawSerializedValue), new XmlDictionaryReaderQuotas());
			try
			{
				createdObject = dataContractJsonSerializer.ReadObject(reader, verifyObjectName: false);
			}
			catch
			{
				createdObject = rawSerializedValue;
			}
		}
		return createdObject;
	}

	public static IList<Change> GetChangesFromJson<KeyType>(string json, IEnumerable<Type> embeddedDataTypes, ObjectBuilderFromSerialized builder, CellPropTypeIdRetriever propTypeGenerator)
	{
		List<Change> list = new List<Change>();
		if (!string.IsNullOrEmpty(json))
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(List<SerializedChange<KeyType>>), new Type[2]
			{
				typeof(SerializedProp),
				typeof(SerializedUpdate<KeyType>)
			});
			List<SerializedChange<KeyType>> list2;
			using (XmlDictionaryReader reader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(json), new XmlDictionaryReaderQuotas()))
			{
				list2 = (List<SerializedChange<KeyType>>)dataContractJsonSerializer.ReadObject(reader, verifyObjectName: false);
			}
			if (list2 != null)
			{
				list.Capacity = list2.Count;
				foreach (SerializedChange<KeyType> item in list2)
				{
					Change change = new Change();
					change.ChangeNumber = item.changeNumber;
					list.Add(change);
					if (item.updates == null)
					{
						continue;
					}
					foreach (SerializedUpdate<KeyType> update2 in item.updates)
					{
						Update update = null;
						switch (update2.type)
						{
						case 0:
							update = new InsertRecordUpdate(update2.recordKey, update2.afterRecordKey, update2.newOutlineLevel);
							break;
						case 1:
							update = new OutlineLevelUpdate(update2.recordKey, update2.levelDelta);
							break;
						case 2:
							update = new PropUpdate(update2.recordKey, update2.fieldKey, new Prop(update2.newProp.hasDataValue, update2.newProp.hasLocalizedValue, (update2.newProp.hasDataValue && update2.newProp.dataValue != null) ? TryBuildObject(update2.recordKey, update2.fieldKey, update2.newProp.dataValue, embeddedDataTypes, builder, propTypeGenerator) : null, update2.newProp.hasLocalizedValue ? GlobalObject.unescape(update2.newProp.localizedValue) : null));
							break;
						case 3:
							update = new RemoveRecordUpdate(update2.recordKey);
							break;
						}
						if (update != null)
						{
							change.Updates.Add(update);
						}
					}
				}
			}
			list.Sort();
		}
		return list;
	}

	private bool ColumnIsPresent(string colName)
	{
		return ColumnIsPresent(colName, null);
	}

	private bool ColumnIsPresent(string colName, Type dataType)
	{
		if (colName != null && _sourceTable.Columns.Contains(colName))
		{
			if (!(dataType == null))
			{
				return _sourceTable.Columns[colName].DataType == dataType;
			}
			return true;
		}
		return false;
	}

	public void ReserveHierarchy<TTag>(DataTable unfilteredHierarchyTable, string hierarchyParentKeyColumnName, string hierarchyOutlineTextColumnName, bool serializeUnfilteredHierarchy, HierarchyValidationMode validationMode, DataTable explicitFilteredRows) where TTag : IJsonSerializable
	{
		if (unfilteredHierarchyTable != null && unfilteredHierarchyTable.DataSet != null && unfilteredHierarchyTable.DataSet.Tables != null)
		{
			if (!unfilteredHierarchyTable.DataSet.Tables.CanRemove(unfilteredHierarchyTable))
			{
				throw new ArgumentException("unfilteredHierarchyTable cannot be removed from its dataset");
			}
			unfilteredHierarchyTable.DataSet.Tables.Remove(unfilteredHierarchyTable);
		}
		_hierarchyValidationMode = validationMode;
		_explicitFilteredRows = explicitFilteredRows;
		_completeHierarchyProvider = ((unfilteredHierarchyTable != null) ? new CompleteHierarchyProvider<object, TTag>(unfilteredHierarchyTable.Rows.OfType<DataRow>()) : null);
		HierarchyParentKeyColumnName = hierarchyParentKeyColumnName;
		HierarchyOutlineTextColumnName = hierarchyOutlineTextColumnName;
		_serializeUnfilteredHierarchy = serializeUnfilteredHierarchy;
		_hierarchyReserved = true;
	}

	public void ReserveHierarchy(DataTable unfilteredHierarchyTable, string hierarchyParentKeyColumnName, string hierarchyOutlineTextColumnName, bool serializeUnfilteredHierarchy)
	{
		ReserveHierarchy<IJsonSerializable>(unfilteredHierarchyTable, hierarchyParentKeyColumnName, hierarchyOutlineTextColumnName, serializeUnfilteredHierarchy, HierarchyValidationMode.None, null);
	}

	public void EnableReservedHierarchy()
	{
		if (!_hierarchyReserved)
		{
			throw new ArgumentException("Can only call this function when hierarchy is already reserved.");
		}
		if (IsGroupingEnabled)
		{
			throw new ArgumentException("Cannot enable hierarchy when grouping is enabled.");
		}
		if (!ColumnIsPresent(HierarchyParentKeyColumnName))
		{
			throw new ArgumentException("HierarchyParentKeyColumnName");
		}
		if (!ColumnIsPresent(HierarchyOutlineTextColumnName))
		{
			throw new ArgumentException("HierarchyOutlineTextColumnName");
		}
		_isHierarchyEnabled = true;
	}

	public void EnableHierarchyWithExplicitFilter<TTag>(DataTable unfilteredHierarchyTable, string hierarchyParentKeyColumnName, string hierarchyOutlineTextColumnName, bool serializeUnfilteredHierarchy, HierarchyValidationMode validationMode, DataTable explicitFilteredRows) where TTag : IJsonSerializable
	{
		ReserveHierarchy<TTag>(unfilteredHierarchyTable, hierarchyParentKeyColumnName, hierarchyOutlineTextColumnName, serializeUnfilteredHierarchy, validationMode, explicitFilteredRows);
		EnableReservedHierarchy();
	}

	public void EnableHierarchy(DataTable unfilteredHierarchyTable, string hierarchyParentKeyColumnName, string hierarchyOutlineTextColumnName, bool serializeUnfilteredHierarchy)
	{
		EnableHierarchyWithExplicitFilter<IJsonSerializable>(unfilteredHierarchyTable, hierarchyParentKeyColumnName, hierarchyOutlineTextColumnName, serializeUnfilteredHierarchy, HierarchyValidationMode.None, null);
	}

	public void ReserveGrouping(string hierarchyOutlineTextColumnName)
	{
		HierarchyOutlineTextColumnName = hierarchyOutlineTextColumnName;
	}

	public void EnableGrouping(FieldOrderCollection groupedColumns, IEnumerable<object> groupingGridRowStyleIds, IEnumerable<object> groupingGanttBarStyleIds, PopulateGroupingRows fnPopulateGroupingRows, string hierarchyOutlineTextColumnName, bool enableHierarchicalGrouping)
	{
		ReserveGrouping(hierarchyOutlineTextColumnName);
		if (!_bSharePointGrid && !ColumnIsPresent(HierarchyOutlineTextColumnName))
		{
			throw new ArgumentException("HierarchyOutlineTextColumnName");
		}
		_groupedColumns = ValidateOrderCollection(groupedColumns);
		_groupingGridRowStyleIds = groupingGridRowStyleIds;
		_groupingGanttBarStyleIds = groupingGanttBarStyleIds;
		_fnPopulateGroupingRows = fnPopulateGroupingRows;
		_enableHierarchicalGrouping = enableHierarchicalGrouping;
	}

	public void EnableRecordEditMode(PostFilterUpdate updater)
	{
		_recordEditModeUpdater = updater;
	}

	public void EnableGridRowStyles(PostFilterUpdate updater)
	{
		_gridCellStyleUpdater = updater;
	}

	public void ReserveGantt(string ganttDependentsColumnName)
	{
		GanttDependentsColumnName = ganttDependentsColumnName;
		_ganttReserved = true;
	}

	public void EnableGantt(DateTime earliestBarBegin, DateTime latestBarEnd, GanttStyleInfo ganttStyleInfo, string ganttDependentsColumnName)
	{
		ReserveGantt(ganttDependentsColumnName);
		_ganttInfo = new Dictionary<string, object>();
		_ganttInfo["StartDate"] = earliestBarBegin;
		_ganttInfo["FinishDate"] = latestBarEnd;
		_ganttInfo["Styles"] = (_ganttStyleInfo = ganttStyleInfo);
		PaneLayout = PaneLayout.GridAndGantt;
	}

	internal IHierarchyQueryable GetHierarchyQueryInterface()
	{
		if (!_hierarchyReserved)
		{
			throw new InvalidOperationException("You can only query for the HierarchyQueryInterface after hierarchy has been reserved.");
		}
		return this;
	}

	IEnumerable<IHierarchyQueryNode> IHierarchyQueryable.GetPagedHierachyRows(int first, int count)
	{
		return GetPagedHierachyRows(first, count);
	}

	internal IEnumerable<IHierarchyQueryNode> GetPagedHierachyRows(int first, int count)
	{
		DataRow[] array = (from dr in _sourceTable.Rows.OfType<DataRow>()
			where !RowDeletedByClientChanges(dr[KeyColumnName])
			select dr).ToArray();
		IEnumerable<DataRow> filteredRows;
		if (_explicitFilteredRows == null)
		{
			filteredRows = array;
		}
		else
		{
			DataColumn idCol = _explicitFilteredRows.Columns[KeyColumnName];
			Dictionary<object, DataRow> filteredDict = _explicitFilteredRows.Rows.OfType<DataRow>().ToDictionary((DataRow dr) => dr[idCol]);
			idCol = _sourceTable.Columns[KeyColumnName];
			filteredRows = array.Where((DataRow row) => filteredDict.ContainsKey(row[idCol]));
		}
		HierarchySet hierarchySet = new HierarchySet(this, array, filteredRows, _hierarchyValidationMode);
		hierarchySet.Init();
		return hierarchySet.GetPagedHierarchySet(first, count);
	}

	public void EnableMinimalMode(int numRows, int curTopRow)
	{
		MinimalModeRecordCount = numRows;
		CurrentTopRecord = curTopRow;
		InMinimalMode = true;
	}

	public void EnablePivotedGridPane(IEnumerable<PivotedGridColumn> pivotedColumns)
	{
		int num = -1;
		foreach (PivotedGridColumn pivotedColumn in pivotedColumns)
		{
			if (pivotedColumn != null)
			{
				if (num == -1)
				{
					num = pivotedColumn.FieldKeys.Count();
				}
				else if (pivotedColumn.FieldKeys.Count() != num)
				{
					throw new ArgumentException("all columns must specify the same number of fields");
				}
			}
		}
		_pivotedColumns = pivotedColumns;
		PaneLayout = PaneLayout.GridAndPivotedGrid;
	}

	public void EnableRowFiltering(IEnumerable<FilterComparisonOperator> customRowFilterOperators, ObjectBuilderFromSerialized objectBuilderFromSerialized)
	{
		if (objectBuilderFromSerialized == null)
		{
			throw new ArgumentNullException("objectBuilderFromSerialized");
		}
		_rowFilterOperators = ((customRowFilterOperators == null) ? _builtInOperators : customRowFilterOperators.Union(_builtInOperators)).ToDictionary((FilterComparisonOperator oper) => oper.ID);
		_objectBuilderFromSerialized = objectBuilderFromSerialized;
	}

	public void RegisterPropLookupType(LookupTypeInfo info)
	{
		if (_lookupTypes == null)
		{
			_lookupTypes = new Dictionary<string, LookupTypeInfo>();
		}
		_lookupTypes[info.Id] = info;
	}

	public string LocalizeField(DataRow dr, GridField field, object dataValue)
	{
		string result = null;
		bool flag = dataValue is DBNull || dataValue == null;
		if (field.MultiValue)
		{
			if (!flag)
			{
				string separator = MultiValueSeparator + " ";
				List<string> list = new List<string>();
				foreach (object item in (IEnumerable)dataValue)
				{
					list.Add(LocalizeSingleValueField(dr, field, item));
				}
				result = SPUtility.EnumerableToString(list, separator);
			}
		}
		else
		{
			result = LocalizeSingleValueField(dr, field, (!flag) ? dataValue : null);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public string ToJson(Serializer s)
	{
		using (new SPMonitoredScope("GridSerializer.ToJson"))
		{
			return new Serializer(JsonEncoders, s).SerializeToJson(BuildOutput());
		}
	}

	private IEnumerable<DataRow> ExpandRows(IEnumerable<DataRow> unfilteredRows, IEnumerable<DataRow> filteredRows, bool onlyMakingAutoFilterEntries, out HierarchySet hierarchySet)
	{
		hierarchySet = null;
		if (IsHierarchyEnabled || (IsGroupingEnabled && !onlyMakingAutoFilterEntries))
		{
			using (new SPMonitoredScope("JSGrid.Serializer.ExpandRows.HierarchyOrGroupping"))
			{
				if (IsHierarchyEnabled)
				{
					hierarchySet = new HierarchySet(this, unfilteredRows, filteredRows, _hierarchyValidationMode);
				}
				else
				{
					hierarchySet = new GroupedSet(this, unfilteredRows, filteredRows, _bSharePointGrid, groupValuesToBeFiltered);
				}
				hierarchySet.Init();
			}
			return hierarchySet.BuildRowCollection(IsHierarchyEnabled && !onlyMakingAutoFilterEntries);
		}
		if (onlyMakingAutoFilterEntries)
		{
			return filteredRows;
		}
		return filteredRows.OrderBy((DataRow dr) => dr, new DataRowComparer<DataRow>(this, SortedColumns, (DataRow dr) => dr, strict: true)).ToArray();
	}

	private DataTable BuildSlicedTable(IEnumerable<DataRow> expandedRows, HierarchyState hierarchyState, DataRow forceIncludeRow)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		foreach (DataColumn column in _sourceTable.Columns)
		{
			DataColumn dataColumn2 = new DataColumn(column.ColumnName, column.DataType);
			if (column.DataType == typeof(DateTime))
			{
				dataColumn2.DateTimeMode = column.DateTimeMode;
			}
			dataTable.Columns.Add(dataColumn2);
		}
		if (PagingFilter != null)
		{
			IRowIndexView rowIndexView = GetRowIndexView(expandedRows);
			bool flag = false;
			foreach (int item in GetIndicesInCurrentPage(rowIndexView, hierarchyState))
			{
				if (item < rowIndexView.Count)
				{
					CloneRow(rowIndexView[item], dataTable);
					if (rowIndexView[item] == forceIncludeRow)
					{
						flag = true;
					}
				}
			}
			if (!flag && forceIncludeRow != null)
			{
				CloneRow(forceIncludeRow, dataTable);
			}
		}
		else
		{
			foreach (DataRow expandedRow in expandedRows)
			{
				CloneRow(expandedRow, dataTable);
			}
		}
		return dataTable;
	}

	private IRowIndexView GetRowIndexView(IEnumerable<DataRow> rows)
	{
		if (Mode != SerializeMode.Slice || _postViewIndexRelatedChanges == null || !_postViewIndexRelatedChanges.Any() || !rows.Any())
		{
			return new ArrayRowIndexView(rows.ToArray(), KeyColumnName);
		}
		return new MutableRowIndexView(rows, _postViewIndexRelatedChanges, rows.First().Table.Columns[KeyColumnName]);
	}

	private void CloneRow(DataRow toClone, DataTable targetTable)
	{
		object key = toClone[KeyColumnName];
		DataRowState dataRowState = (_clientChangedRows.ContainsKey(key) ? _clientChangedRows[key] : DataRowState.Unchanged);
		if (dataRowState == DataRowState.Deleted)
		{
			return;
		}
		DataRow dataRow = targetTable.NewRow();
		dataRow.ItemArray = (object[])toClone.ItemArray.Clone();
		if (dataRowState == DataRowState.Modified && _originalPropertyValues.ContainsKey(key))
		{
			foreach (string key2 in _originalPropertyValues[key].Keys)
			{
				dataRow[key2] = _originalPropertyValues[key][key2];
			}
		}
		targetTable.Rows.Add(dataRow);
	}

	private IEnumerable<int> GetIndicesInCurrentPage(IRowIndexView rows, HierarchyState hierarchyState)
	{
		if (PagingFilter.Ranges != null)
		{
			return PagingFilter.Ranges.SelectMany((Range range) => range.Values);
		}
		if (hierarchyState == null)
		{
			return Enumerable.Range(0, PagingFilter.FirstVisibleCount);
		}
		List<int> list = new List<int>();
		Dictionary<object, int> dictionary = hierarchyState.recordKeys.Select((object key, int idx) => new
		{
			Key = key,
			Desc = hierarchyState.recordDescendantCounts[idx]
		}).ToDictionary(inf => inf.Key, inf => inf.Desc);
		int num = 0;
		int num2 = 0;
		while (num2 < PagingFilter.FirstVisibleCount && num < rows.Count)
		{
			list.Add(num);
			if (dictionary.TryGetValue(rows.KeyAt(num), out var value))
			{
				num += value;
			}
			num2++;
			num++;
		}
		return list;
	}

	private void ValidateSliceUpdate(SliceUpdate sliceUpdate)
	{
		if (sliceUpdate == null || sliceUpdate.NewValues == null)
		{
			throw new ArgumentNullException("NewValues");
		}
		HashSet<string> source = new HashSet<string>(sliceUpdate.NewValues.SelectMany((KeyValuePair<object, IDictionary<string, object>> kv) => kv.Value.Keys));
		if (source.Any((string fk) => GridFieldMap.ContainsKey(fk)))
		{
			throw new ArgumentException("You can only add data to columns that did not previously exist");
		}
		if (sliceUpdate.GridFields != null && sliceUpdate.GridFields.Any((GridField gf) => GridFieldMap.ContainsKey(gf.FieldKey)))
		{
			throw new ArgumentException("You cannot add a grid field that is already present");
		}
		if (sliceUpdate.GridColumns != null)
		{
			if (sliceUpdate.GridColumns.Any((GridColumn gc) => GridColumnMap.ContainsKey(gc.ColumnKey) || GridFieldMap.ContainsKey(gc.FieldKey)))
			{
				throw new ArgumentException("You cannot add a grid column that is already present, nor can you add a grid column that references an existing field");
			}
			if (sliceUpdate.GridColumns.Any((GridColumn gc) => gc.IsAutoFilterable))
			{
				throw new ArgumentException("You cannot add grid columns that are auto filterable from a PostSlice update");
			}
		}
		if (sliceUpdate.PivotedColumns != null)
		{
			if (_pivotedColumns == null)
			{
				throw new ArgumentException("Pivoted Columns must be enabled ");
			}
			HashSet<string> pivotedColumnKeys = new HashSet<string>(_pivotedColumns.Select((PivotedGridColumn pc) => pc.ColumnKey));
			if (sliceUpdate.PivotedColumns.Any((PivotedGridColumn pc) => pivotedColumnKeys.Contains(pc.ColumnKey)))
			{
				throw new ArgumentException("You cannot add a pivoted grid column that is already present");
			}
			if (sliceUpdate.PivotedColumns.SelectMany((PivotedGridColumn pc) => pc.FieldKeys).Any((string fk) => GridColumnMap.ContainsKey(fk)))
			{
				throw new ArgumentException("You cannot add a pivoted grid column that references an existing field key");
			}
		}
	}

	private void ApplySliceUpdate(DataTable slicedTable, SliceUpdate sliceUpdate)
	{
		if (sliceUpdate == null)
		{
			return;
		}
		ValidateSliceUpdate(sliceUpdate);
		HashSet<string> updatedFieldKeys = new HashSet<string>(sliceUpdate.NewValues.SelectMany((KeyValuePair<object, IDictionary<string, object>> kv) => kv.Value.Keys));
		DataColumn[] source = (from fk in updatedFieldKeys.Union((sliceUpdate.GridFields != null) ? sliceUpdate.GridFields.Select((GridField gf) => gf.FieldKey) : new string[0]).Union((sliceUpdate.GridColumns != null) ? sliceUpdate.GridColumns.Select((GridColumn gf) => gf.FieldKey) : new string[0]).Union((sliceUpdate.PivotedColumns != null) ? sliceUpdate.PivotedColumns.SelectMany((PivotedGridColumn gf) => gf.FieldKeys) : new string[0])
			select new DataColumn(fk, typeof(object))).ToArray();
		slicedTable.Columns.AddRange(source.Where((DataColumn column) => !slicedTable.Columns.Contains(column.ColumnName)).ToArray());
		Dictionary<object, DataRow> dictionary = slicedTable.Rows.OfType<DataRow>().ToDictionary((DataRow dr) => dr[KeyColumnName]);
		foreach (object key in sliceUpdate.NewValues.Keys)
		{
			foreach (string key2 in sliceUpdate.NewValues[key].Keys)
			{
				dictionary[key][key2] = sliceUpdate.NewValues[key][key2];
			}
		}
		if (sliceUpdate.GridFields != null)
		{
			GridFields = GridFields.Concat(sliceUpdate.GridFields).ToArray();
		}
		if (sliceUpdate.GridColumns != null)
		{
			if (sliceUpdate.GetAfterColumnKey == null)
			{
				GridColumns = GridColumns.Concat(sliceUpdate.GridColumns).ToArray();
			}
			else
			{
				AddSlicedGridColumnsInOrder(sliceUpdate);
			}
		}
		if (sliceUpdate.PivotedColumns != null)
		{
			_pivotedColumns = _pivotedColumns.Concat(sliceUpdate.PivotedColumns).ToArray();
		}
		ApplyLocalChangesWithFilter((Update upd) => upd.Type == Update.UpdateType.Prop && updatedFieldKeys.Contains((upd as PropUpdate).FieldKey));
		NormalizeMultiValueFieldsWithFilter((GridField gf) => updatedFieldKeys.Contains(gf.FieldKey), slicedTable);
	}

	private void AddSlicedGridColumnsInOrder(SliceUpdate sliceUpdate)
	{
		HashSet<GridColumn> hashSet = new HashSet<GridColumn>();
		List<GridColumn> list = GridColumns.ToList();
		foreach (GridColumn gridColumn in sliceUpdate.GridColumns)
		{
			string toInsertAfter = sliceUpdate.GetAfterColumnKey(gridColumn.ColumnKey);
			int num = 0;
			if (toInsertAfter != null)
			{
				num = list.FindIndex((GridColumn curGc) => curGc.ColumnKey.Equals(toInsertAfter, StringComparison.OrdinalIgnoreCase));
				if (num == -1)
				{
					num = list.Count;
				}
				do
				{
					num++;
				}
				while (num <= list.Count - 1 && hashSet.Contains(list[num]));
			}
			if (num > list.Count - 1)
			{
				list.Add(gridColumn);
			}
			else
			{
				list.Insert(num, gridColumn);
			}
			hashSet.Add(gridColumn);
		}
		GridColumns = list;
	}

	private IDictionary<string, object> BuildOutput()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		AutoPopulateLookupBasedGridFields();
		SetupOperationalConstants();
		NormalizeMultiValueFields();
		ApplyLocalChanges();
		DataRow[] array = (from dr in _sourceTable.Rows.OfType<DataRow>()
			where !RowDeletedByClientChanges(dr[KeyColumnName])
			select dr).ToArray();
		IEnumerable<DataRow> source = array;
		DataRow bottomRecordDataRow = null;
		if (BottomRecordKey != null && Index.ContainsKey(BottomRecordKey))
		{
			bottomRecordDataRow = Index[BottomRecordKey];
			array = array.Where((DataRow dr) => dr != bottomRecordDataRow).ToArray();
		}
		HierarchySet hierarchySet = null;
		int? groupingDepth = null;
		IEnumerable<object> enumerable = null;
		HierarchyState hierarchyState = null;
		DataTable dataTable = null;
		IEnumerable<DataRow> enumerable2 = null;
		if (InMinimalMode && Mode != SerializeMode.AutoFilter && _bSharePointGrid)
		{
			dictionary["AutoFilterState"] = FilterState;
			dictionary["MetaData"] = CreateMetaData(null, null, groupingDepth);
			dictionary["RecordCount"] = MinimalModeRecordCount;
			dictionary["TopRecord"] = CurrentTopRecord;
			enumerable2 = Enumerable.Empty<DataRow>();
			dataTable = new DataTable();
		}
		else
		{
			IEnumerable<DataRow> enumerable3 = ApplyRowFilter(array).ToArray();
			IDictionary<string, object> deserializedAutoFilterCriteria;
			IEnumerable<DataRow> filteredRows = ApplyRowAutoFilter(enumerable3, RowAutoFilter, out deserializedAutoFilterCriteria).ToArray();
			if (EnableAutoFilterEntryGeneration)
			{
				dictionary["AutoFilterEntries"] = ComputeAutoFilterEntries(array, enumerable3);
			}
			if (Mode == SerializeMode.RowView || Mode == SerializeMode.TableView || Mode == SerializeMode.Full)
			{
				dictionary["AutoFilterState"] = deserializedAutoFilterCriteria?.ToDictionary((KeyValuePair<string, object> entry) => entry.Key, (KeyValuePair<string, object> entry) => entry.Value ?? string.Empty);
			}
			IEnumerable<DataRow> enumerable4 = ExpandRows(array, filteredRows, onlyMakingAutoFilterEntries: false, out hierarchySet);
			if (hierarchySet != null && GridColumnMap != null && GridFieldMap.ContainsKey(HierarchyOutlineTextColumnName))
			{
				GridColumnMap[HierarchyOutlineTextColumnName].IsVisible = true;
				GridColumnMap[HierarchyOutlineTextColumnName].IsHidable = false;
			}
			if (bottomRecordDataRow != null)
			{
				List<DataRow> list = new List<DataRow>(enumerable4);
				list.Add(bottomRecordDataRow);
				enumerable4 = list;
			}
			source = enumerable4;
			if (Mode != SerializeMode.AutoFilter)
			{
				if (hierarchySet != null)
				{
					if (IsGroupingEnabled)
					{
						GroupedSet groupedSet = hierarchySet as GroupedSet;
						groupingDepth = groupedSet.GroupingDepth;
						enumerable = groupedSet.SlicedGeneratedRows.Select((GroupingNode node) => node.Row[KeyColumnName]);
					}
					else
					{
						enumerable = hierarchySet.ParentKeys;
					}
					if (_hierarchyExpandLevel.HasValue)
					{
						_hierarchyStateKeys = hierarchySet.ExpandTo(_hierarchyExpandLevel.Value);
					}
					if (_hierarchyStateKeys != null)
					{
						hierarchyState = hierarchySet.GenerateHierarchyState(_hierarchyStateKeys);
					}
				}
				dataTable = BuildSlicedTable(enumerable4, hierarchyState, bottomRecordDataRow);
				enumerable2 = dataTable.Rows.OfType<DataRow>().ToArray();
				if (PostSliceFieldAppender != null)
				{
					ApplySliceUpdate(dataTable, PostSliceFieldAppender(enumerable2.Select((DataRow dr) => dr[KeyColumnName])));
				}
				hierarchySet?.PostProcessSlicedSet(enumerable2);
				if (IsGroupingEnabled && _completeHierarchyProvider != null)
				{
					enumerable = enumerable.Concat(from dr in enumerable2
						select dr[KeyColumnName] into key
						where _completeHierarchyProvider.IsParent(key)
						select key);
				}
			}
			uint? num = null;
			bool? recordKeyOrderChanged = null;
			if (Mode != SerializeMode.AutoFilter && !DisableRecordKeyHash)
			{
				IEnumerable<string> strings = enumerable4.Select((DataRow row) => row[KeyColumnName].ToString());
				num = Crc32.GetCrc32(strings);
				recordKeyOrderChanged = RememberedRecordKeyHash.HasValue && RememberedRecordKeyHash != num;
			}
			if (Mode != SerializeMode.AutoFilter && recordKeyOrderChanged.HasValue && recordKeyOrderChanged.Value && Mode == SerializeMode.Slice)
			{
				Mode = SerializeMode.RowView;
			}
			dictionary["MetaData"] = CreateMetaData(num, recordKeyOrderChanged, groupingDepth);
		}
		if (Mode != SerializeMode.AutoFilter)
		{
			if (_gridCellStyleUpdater != null)
			{
				_gridCellStyleUpdater(this, dataTable);
			}
			if (_recordEditModeUpdater != null)
			{
				_recordEditModeUpdater(this, dataTable);
			}
			dictionary["LocalizedTable"] = CreateLocalizedData(enumerable2);
			TrimUnlocalizedDataTableColumns(dataTable);
			dictionary["UnlocalizedTable"] = dataTable;
			dictionary["ViewDepKeys"] = enumerable;
			dictionary["AdditionalParams"] = _additionalParams;
		}
		if (Mode == SerializeMode.TableView || Mode == SerializeMode.Full)
		{
			CheckColumnsAndFields();
			dictionary["LookupTableInfo"] = ((_lookupTypes != null) ? _lookupTypes.Values : null);
			dictionary["Fields"] = GridFields;
			dictionary["Columns"] = GridColumns;
			dictionary["MultiValueSeparator"] = MultiValueSeparator;
			dictionary["CellStyles"] = _cellStyles;
			dictionary["PivotedColumns"] = _pivotedColumns;
			dictionary["GanttInfo"] = _ganttInfo;
			dictionary["PaneLayout"] = PaneLayout;
			dictionary["AutoFilterableColumns"] = EnableAutoFilterEntryGeneration;
		}
		if (Mode == SerializeMode.RowView || Mode == SerializeMode.Full || Mode == SerializeMode.TableView)
		{
			dictionary["ViewInfo"] = source.Select((DataRow dr) => dr[KeyColumnName]);
			dictionary["SortState"] = SortedColumns;
			dictionary["HierarchyState"] = hierarchyState;
			if (_completeHierarchyProvider != null && _serializeUnfilteredHierarchy)
			{
				dictionary["UnfilteredHierarchy"] = _completeHierarchyProvider;
			}
			if (IsGroupingEnabled)
			{
				dictionary["GroupingGridRowStyleIds"] = _groupingGridRowStyleIds;
			}
		}
		if (PostProcess != null)
		{
			PostProcess(dataTable);
		}
		return dictionary;
	}

	private void AutoPopulateLookupBasedGridFields()
	{
		if (_lookupTypes == null)
		{
			return;
		}
		foreach (GridField gridField in GridFields)
		{
			if (gridField.PropertyTypeId != null && _lookupTypes.TryGetValue(gridField.PropertyTypeId, out var value))
			{
				if (gridField.Localizer == null)
				{
					gridField.Localizer = value.ValueLocalizer;
				}
				if (gridField.CustomComparer == null)
				{
					gridField.CustomComparer = value.ValueComparer;
				}
			}
		}
	}

	private IEnumerable<DataRow> ApplyRowFilter(IEnumerable<DataRow> rows)
	{
		if (_explicitFilteredRows != null)
		{
			DataColumn idCol = _explicitFilteredRows.Columns[KeyColumnName];
			Dictionary<object, DataRow> filteredDict = _explicitFilteredRows.Rows.OfType<DataRow>().ToDictionary((DataRow dr) => dr[idCol]);
			idCol = _sourceTable.Columns[KeyColumnName];
			rows = rows.Where((DataRow row) => filteredDict.ContainsKey(row[idCol]));
		}
		IFilterExpression expression = DeserializeRowFilter();
		FilterExpressionUtility utility = new FilterExpressionUtility
		{
			LocaleCulture = LocaleCulture
		};
		if (expression != null)
		{
			return rows.Where((DataRow dr) => expression.Evaluate(dr, utility));
		}
		return rows;
	}

	private IEnumerable<DataRow> ApplyRowAutoFilter(IEnumerable<DataRow> rows, IDictionary<string, string> autoFilterCriteria, out IDictionary<string, object> deserializedAutoFilterCriteria)
	{
		IFilterExpression expression = BuildRowAutoFilterExpression(autoFilterCriteria, out deserializedAutoFilterCriteria);
		FilterExpressionUtility utility = new FilterExpressionUtility
		{
			LocaleCulture = LocaleCulture
		};
		if (expression != null)
		{
			return rows.Where((DataRow dr) => expression.Evaluate(dr, utility));
		}
		return rows;
	}

	private IFilterExpression BuildRowAutoFilterExpression(IDictionary<string, string> autoFilterCriteria, out IDictionary<string, object> deserializedAutoFilterCriteria)
	{
		if (autoFilterCriteria == null || autoFilterCriteria.Count == 0 || _objectBuilderFromSerialized == null)
		{
			deserializedAutoFilterCriteria = null;
			return null;
		}
		Dictionary<string, object> deserializedCriteria = new Dictionary<string, object>();
		IFilterExpression[] array = autoFilterCriteria.Where((KeyValuePair<string, string> entry) => GridFieldMap.ContainsKey(entry.Key)).Select(delegate(KeyValuePair<string, string> entry)
		{
			GridField gridField = GridFieldMap[entry.Key];
			_objectBuilderFromSerialized(gridField.PropertyTypeId, entry.Value, out var createdObject);
			deserializedCriteria[entry.Key] = createdObject;
			return (!gridField.MultiValue) ? ((IFilterExpression)new FilterSVFieldComparison(gridField, _rowFilterOperators["Equals"], createdObject)) : ((IFilterExpression)new FilterMVFieldComparison(gridField, _rowFilterOperators["ContainsValues"], new object[1] { createdObject }));
		}).ToArray();
		deserializedAutoFilterCriteria = deserializedCriteria;
		if (!array.Any())
		{
			return null;
		}
		return new FilterLogicalAnd(array);
	}

	public static IEnumerable<string> GetFilterFields(string rowFilterXml)
	{
		return new HashSet<string>((!string.IsNullOrEmpty(rowFilterXml)) ? (from elem in DeserializeAndValidateRowFilterXml(rowFilterXml).Root.Descendants("Field")
			select elem.Value) : new string[0]);
	}

	private IFilterExpression DeserializeRowFilter()
	{
		if (string.IsNullOrEmpty(RowFilter))
		{
			return null;
		}
		XDocument xDocument = DeserializeAndValidateRowFilterXml(RowFilter);
		Func<XElement, IFilterExpression> ProcessElement = null;
		ProcessElement = delegate(XElement elem)
		{
			if (elem.Name == "LogicalOperator")
			{
				IEnumerable<IFilterExpression> expressions = elem.Elements().Select(ProcessElement);
				if (!elem.Attribute("Type").Value.Equals("And", StringComparison.InvariantCulture))
				{
					return new FilterLogicalOr(expressions);
				}
				return new FilterLogicalAnd(expressions);
			}
			string value = elem.Element("Field").Value;
			string value2 = elem.Element("Operator").Value;
			IEnumerable<string> source = from el in elem.Elements("Operand")
				select el.Value;
			if (!_rowFilterOperators.TryGetValue(value2, out var value3))
			{
				return new FilterAlwaysTrue();
			}
			if (!GridFieldMap.TryGetValue(value, out var field))
			{
				return new FilterAlwaysTrue();
			}
			if (!field.MultiValue && source.Count() != 1)
			{
				return new FilterAlwaysTrue();
			}
			if (field.MultiValue && value3.MultiValueCompare == null)
			{
				return new FilterAlwaysTrue();
			}
			if (!field.MultiValue && value3.SingleValueCompare == null)
			{
				return new FilterAlwaysTrue();
			}
			IOrderedEnumerable<object> source2 = source.Select(delegate(string str)
			{
				_objectBuilderFromSerialized(field.PropertyTypeId, str, out var createdObject);
				return createdObject;
			}).OrderBy((object o) => o, new GridFieldSingleValueComparer(field, strict: true));
			return (!field.MultiValue) ? ((IFilterExpression)new FilterSVFieldComparison(field, value3, source2.First())) : ((IFilterExpression)new FilterMVFieldComparison(field, value3, source2.ToArray()));
		};
		return ProcessElement((XElement)xDocument.Element("Filter").FirstNode);
	}

	private static XDocument DeserializeAndValidateRowFilterXml(string serializedRowFilter)
	{
		if (rowFilterSchemaSet.Count == 0)
		{
			lock (rowFilterSchemaSet)
			{
				if (rowFilterSchemaSet.Count == 0)
				{
					rowFilterSchemaSet.Add("", XmlReader.Create(new StringReader(rowFilterXsdMarkup)));
				}
			}
		}
		XDocument xDocument = XDocument.Parse(serializedRowFilter);
		StringBuilder errorMessages = new StringBuilder();
		xDocument.Validate(rowFilterSchemaSet, delegate(object o, ValidationEventArgs e)
		{
			errorMessages.AppendLine(e.Message);
		});
		if (errorMessages.Length > 0)
		{
			throw new ArgumentException(errorMessages.ToString(), "RowFilter");
		}
		return xDocument;
	}

	private IDictionary<string, IEnumerable<AutoFilterEntry>> ComputeAutoFilterEntries(IEnumerable<DataRow> unfilteredRows, IEnumerable<DataRow> partiallyFilteredRows)
	{
		IEnumerable<string> source = ((AutoFilterColumnKeys != null) ? AutoFilterColumnKeys : GridColumns.Select((GridColumn column) => column.ColumnKey));
		IEnumerable<DataRow> fullyFilteredExpandedRows = null;
		return source.ToDictionary((string columnKey) => columnKey, delegate(string columnKey)
		{
			if (!GridFieldMap.ContainsKey(columnKey))
			{
				return (IEnumerable<AutoFilterEntry>)null;
			}
			GridField field = GridFieldMap[columnKey];
			GridColumn gridColumn = GridColumnMap[columnKey];
			if (!gridColumn.IsAutoFilterable || field.Localizer == null)
			{
				return (IEnumerable<AutoFilterEntry>)null;
			}
			IEnumerable<DataRow> source2;
			if (RowAutoFilter != null && RowAutoFilter.ContainsKey(columnKey))
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(RowAutoFilter);
				dictionary.Remove(columnKey);
				source2 = ExpandRows(unfilteredRows, ApplyRowAutoFilter(partiallyFilteredRows, dictionary, out var _), onlyMakingAutoFilterEntries: true, out var _);
			}
			else
			{
				source2 = (fullyFilteredExpandedRows = ((fullyFilteredExpandedRows != null) ? fullyFilteredExpandedRows : ExpandRows(unfilteredRows, ApplyRowAutoFilter(partiallyFilteredRows, RowAutoFilter, out var _), onlyMakingAutoFilterEntries: true, out var _)));
			}
			DataColumn dc = _sourceTable.Columns[columnKey];
			AutoFilterInternalEntry[] arrayOfNullValue = new AutoFilterInternalEntry[1]
			{
				new AutoFilterInternalEntry()
			};
			IEnumerable<AutoFilterInternalEntry> source3 = (field.MultiValue ? source2.SelectMany((DataRow dr) => (dr.Field<object>(dc) != null) ? ((IEnumerable<object>)dr.Field<object>(dc)).Select((object obj) => new AutoFilterInternalEntry
			{
				DataValue = obj,
				DataRow = dr
			}) : arrayOfNullValue) : source2.Select((DataRow dr) => new AutoFilterInternalEntry
			{
				DataValue = dr.Field<object>(dc),
				DataRow = dr
			}));
			AutoFilterInternalEntry[] array = source3.Distinct(new AutoFilterInternalEntryEqualityComparer(field)).Take(51).ToArray();
			return (array.Length > 50) ? new AutoFilterEntry[0] : array.Select((AutoFilterInternalEntry afie) => new AutoFilterEntry
			{
				DataValue = afie.DataValue,
				DisplayString = (LocalizeSingleValueField(afie.DataRow, field, afie.DataValue) ?? string.Empty)
			}).OrderBy((AutoFilterEntry afEntry) => afEntry.DataValue, new GridFieldSingleValueComparer(field, strict: false)).ToArray();
		});
	}

	private void AddOriginalPropertyValue(object recordKey, string fieldKey)
	{
		if (!_originalPropertyValues.ContainsKey(recordKey))
		{
			_originalPropertyValues[recordKey] = new Dictionary<string, object>();
		}
		_originalPropertyValues[recordKey][fieldKey] = Index[recordKey][fieldKey];
	}

	private DataRowState? TryApplyLocalPropUpdate(Update update)
	{
		DataRowState? result = null;
		if (update is PropUpdate propUpdate && Index.ContainsKey(propUpdate.RecordKey) && _sourceTable.Columns.Contains(propUpdate.FieldKey))
		{
			if (propUpdate.NewProp.HasDataValue)
			{
				AddOriginalPropertyValue(propUpdate.RecordKey, propUpdate.FieldKey);
				GridField gridField = (GridFieldMap.ContainsKey(propUpdate.FieldKey) ? GridFieldMap[propUpdate.FieldKey] : null);
				Index[propUpdate.RecordKey].SetField(propUpdate.FieldKey, (gridField != null && gridField.MultiValue) ? NormalizeMultiValueEntry(gridField, propUpdate.NewProp.DataValue) : propUpdate.NewProp.DataValue);
				result = DataRowState.Modified;
			}
			else if (propUpdate.NewProp.HasLocalizedValue)
			{
				bool flag = true;
				object createdObject;
				if (GridFieldMap.ContainsKey(propUpdate.FieldKey) && GridFieldMap[propUpdate.FieldKey].MultiValue)
				{
					string[] array = propUpdate.NewProp.LocalizedValue.Split(new string[1] { _listSeparator }, StringSplitOptions.RemoveEmptyEntries);
					List<object> list;
					createdObject = (list = new List<object>(array.Length));
					for (int i = 0; i < array.Length; i++)
					{
						flag = _objectBuilder(Index[propUpdate.RecordKey], propUpdate.FieldKey, array[i], out var createdObject2);
						list.Add(createdObject2);
					}
				}
				else
				{
					flag = _objectBuilder(Index[propUpdate.RecordKey], propUpdate.FieldKey, propUpdate.NewProp.LocalizedValue, out createdObject);
				}
				if (flag)
				{
					AddOriginalPropertyValue(propUpdate.RecordKey, propUpdate.FieldKey);
					Index[propUpdate.RecordKey].SetField(propUpdate.FieldKey, createdObject);
					result = DataRowState.Modified;
				}
			}
		}
		return result;
	}

	private DataRowState? TryApplyLocalDeleteUpdate(Update update)
	{
		DataRowState? result = null;
		if (update is RemoveRecordUpdate removeRecordUpdate && Index.ContainsKey(removeRecordUpdate.RecordKey))
		{
			if (_completeHierarchyProvider == null)
			{
				if (IsHierarchyEnabled)
				{
					throw new ArgumentException("Hierarchy updates are only allowed when complete Hierarchy information has been provided.");
				}
			}
			else
			{
				_completeHierarchyProvider.ApplyRemoveUpdate(removeRecordUpdate);
			}
			result = DataRowState.Deleted;
		}
		return result;
	}

	private DataRowState? TryApplyLocalOutlineLevelUpdate(Update update)
	{
		DataRowState? result = null;
		if (update is OutlineLevelUpdate update2)
		{
			if (_completeHierarchyProvider == null)
			{
				if (IsHierarchyEnabled)
				{
					throw new ArgumentException("Hierarchy updates are only allowed when complete Hierarchy information has been provided.");
				}
			}
			else
			{
				_completeHierarchyProvider.ApplyLevelOutlineUpdate(update2);
				result = DataRowState.Modified;
			}
		}
		return result;
	}

	private DataRowState? TryApplyLocalInsertUpdate(Update update)
	{
		DataRowState? result = null;
		if (update is InsertRecordUpdate insertRecordUpdate)
		{
			if (_completeHierarchyProvider == null)
			{
				if (IsHierarchyEnabled)
				{
					throw new ArgumentException("Hierarchy updates are only allowed when complete Hierarchy information has been provided.");
				}
			}
			else
			{
				_completeHierarchyProvider.ApplyInsertUpdate(insertRecordUpdate);
			}
			DataRow dataRow = _sourceTable.NewRow();
			dataRow[KeyColumnName] = insertRecordUpdate.RecordKey;
			Index[insertRecordUpdate.RecordKey] = dataRow;
			_sourceTable.Rows.Add(dataRow);
			if (insertRecordUpdate.DefaultValues != null)
			{
				foreach (KeyValuePair<string, object> item in insertRecordUpdate.DefaultValues.Where((KeyValuePair<string, object> e) => _sourceTable.Columns.Contains(e.Key)))
				{
					GridField gridField = (GridFieldMap.ContainsKey(item.Key) ? GridFieldMap[item.Key] : null);
					dataRow.SetField(item.Key, (gridField != null && gridField.MultiValue) ? NormalizeMultiValueEntry(gridField, item.Value) : item.Value);
				}
			}
			result = DataRowState.Added;
		}
		return result;
	}

	private void ApplyLocalChanges()
	{
		ApplyLocalChangesWithFilter(null);
	}

	private void ApplyLocalChangesWithFilter(Predicate<Update> filter)
	{
		if (_objectBuilder == null || _localChanges == null)
		{
			return;
		}
		foreach (Update update in Change.GetUpdates(_localChanges))
		{
			if (filter == null || filter(update))
			{
				DataRowState? dataRowState = TryApplyLocalPropUpdate(update) ?? TryApplyLocalDeleteUpdate(update) ?? TryApplyLocalInsertUpdate(update) ?? TryApplyLocalOutlineLevelUpdate(update) ?? DataRowState.Unchanged;
				_clientChangedRows[update.RecordKey] = dataRowState.Value;
			}
		}
	}

	private void CheckColumnsAndFields()
	{
		foreach (GridColumn gridColumn in GridColumns)
		{
			if (!GridFieldMap.ContainsKey(gridColumn.FieldKey))
			{
				throw new InvalidOperationException("Columns must have valid field references");
			}
		}
		if (_pivotedColumns != null)
		{
			foreach (PivotedGridColumn pivotedColumn in _pivotedColumns)
			{
				foreach (string fieldKey in pivotedColumn.FieldKeys)
				{
					if (!GridFieldMap.ContainsKey(fieldKey))
					{
						throw new InvalidOperationException("Pivoted columns must have valid field references");
					}
				}
			}
		}
		foreach (GridField gridField in GridFields)
		{
			if (!gridField.SerializeDataValue && !gridField.SerializeLocalizedValue)
			{
				throw new InvalidOperationException("GridFields must have at least one of SerializeDataValue or SerializeLocalizedValue set to True");
			}
		}
	}

	private void NormalizeMultiValueFields()
	{
		NormalizeMultiValueFieldsWithFilter(null, _sourceTable);
	}

	private void NormalizeMultiValueFieldsWithFilter(Predicate<GridField> filter, DataTable toUpdate)
	{
		foreach (GridField gridField in GridFields)
		{
			if ((filter != null && !filter(gridField)) || !gridField.MultiValue || !toUpdate.Columns.Contains(gridField.FieldKey))
			{
				continue;
			}
			DataColumn dataColumn = toUpdate.Columns[gridField.FieldKey];
			dataColumn.ColumnName = DummyColumnName;
			DataColumn column = toUpdate.Columns.Add(gridField.FieldKey, typeof(IEnumerable<object>));
			GridFieldSingleValueComparer comparer = new GridFieldSingleValueComparer(gridField, strict: true);
			foreach (DataRow row in toUpdate.Rows)
			{
				row[column] = NormalizeMultiValueEntry(comparer, row.Field<object>(dataColumn));
			}
			toUpdate.Columns.Remove(dataColumn);
		}
	}

	private static IEnumerable<object> NormalizeMultiValueEntry(GridField field, object entry)
	{
		return NormalizeMultiValueEntry(new GridFieldSingleValueComparer(field, strict: true), entry);
	}

	private static IEnumerable<object> NormalizeMultiValueEntry(GridFieldSingleValueComparer comparer, object entry)
	{
		IEnumerable<object> result = null;
		try
		{
			if (entry != null)
			{
				object[] array = ((IEnumerable)entry).OfType<object>().Where(delegate(object obj)
				{
					if (obj == null)
					{
						return false;
					}
					return !(obj is string text) || text.Length != 0;
				}).Distinct(comparer)
					.OrderBy((object o) => o, comparer)
					.ToArray();
				result = ((array.Length == 0) ? null : array);
			}
		}
		catch (InvalidCastException)
		{
			if (!(entry is IEnumerable))
			{
				throw new InvalidOperationException("Objects appearing in MultiValue fields in the source table must implement IEnumerable, be null or be DBNull");
			}
			throw;
		}
		return result;
	}

	private void SetupOperationalConstants()
	{
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.HierarchyOutlineText] = HierarchyOutlineTextColumnName;
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.HierarchyOutlineLevel] = HierarchyOutlineLevelColumnName;
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.GroupingOutlineLevel] = GroupingOutlineLevelColumnName;
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.HierarchyDescendantCount] = HierarchyDescendantCountColumnName;
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.GroupingDescendantCount] = GroupingDescendantCountColumnName;
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.GanttDependents] = GanttDependentsColumnName;
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.GanttBarStyleIds] = GanttBarStyleIdsColumnName;
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.GridRowStyleId] = GridRowStyleIdColumnName;
		_gridOperationalConstantsFieldKeyMap[GridOperationalConstants.RecordEditMode] = RecordEditModeColumnName;
	}

	private IDictionary<string, object> CreateMetaData(uint? computedRecordKeyHash, bool? recordKeyOrderChanged, int? groupingDepth)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		switch (Mode)
		{
		case SerializeMode.Full:
		case SerializeMode.TableView:
			dictionary["GridOperationalConstantsFieldKeyMap"] = _gridOperationalConstantsFieldKeyMap;
			dictionary["KeyColumnName"] = KeyColumnName;
			dictionary["IsGanttEnabled"] = IsGanttEnabled;
			goto case SerializeMode.RowView;
		case SerializeMode.RowView:
			dictionary["IsSorted"] = true;
			dictionary["GroupingLevel"] = (groupingDepth.HasValue ? groupingDepth.Value : 0);
			dictionary["IsHierarchyEnabled"] = IsHierarchyEnabled;
			dictionary["GroupingPrefix"] = GroupingRecordKeyPrefix;
			goto case SerializeMode.Slice;
		case SerializeMode.Slice:
			if (computedRecordKeyHash.HasValue)
			{
				dictionary["RecordKeyHash"] = computedRecordKeyHash;
			}
			if (recordKeyOrderChanged.HasValue)
			{
				dictionary["RecordKeyOrderChanged"] = recordKeyOrderChanged;
			}
			break;
		}
		return dictionary;
	}

	private bool IsGroupingRecord(DataRow dr)
	{
		return dr[KeyColumnName].ToString().StartsWith(GroupingRecordKeyPrefix, StringComparison.Ordinal);
	}

	private IEnumerable<DataRow> CreateLocalizedData(IEnumerable<DataRow> unlocalizedSlicedRows)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		foreach (GridField gridField in GridFields)
		{
			if (gridField.SerializeLocalizedValue && gridField.Localizer != null)
			{
				dataTable.Columns.Add(gridField.FieldKey, typeof(string));
			}
		}
		List<DataRow> list = new List<DataRow>();
		foreach (DataRow dr in unlocalizedSlicedRows)
		{
			DataRow dataRow = dataTable.NewRow();
			IEnumerable<GridField> gridFields = GridFields;
			Func<GridField, bool> predicate = (GridField gf) => gf.SerializeLocalizedValue && gf.Localizer != null && (!(gf.FieldKey == KeyColumnName) || !IsGroupingRecord(dr));
			foreach (GridField item in gridFields.Where(predicate))
			{
				string value = LocalizeField(dr, item, dr.Field<object>(item.FieldKey));
				if (!string.IsNullOrEmpty(value))
				{
					dataRow[item.FieldKey] = value;
				}
			}
			list.Add(dataRow);
		}
		return list;
	}

	private static string LocalizeSingleValueField(DataRow dr, GridField field, object dataValue)
	{
		if (field.Localizer == null)
		{
			return string.Empty;
		}
		return field.Localizer(dr, (dataValue == DBNull.Value) ? null : dataValue);
	}

	private void TrimUnlocalizedDataTableColumns(DataTable dt)
	{
		HashSet<string> opConstFields = new HashSet<string>(_gridOperationalConstantsFieldKeyMap.Values);
		(from dc in dt.Columns.OfType<DataColumn>()
			where !string.Equals(dc.ColumnName, KeyColumnName, StringComparison.Ordinal) && !opConstFields.Contains(dc.ColumnName) && ((GridFieldMap.ContainsKey(dc.ColumnName) && !GridFieldMap[dc.ColumnName].SerializeDataValue) || (!IncludeNonGridFields && !GridFieldMap.ContainsKey(dc.ColumnName)))
			select dc).ToList().ForEach(delegate(DataColumn dc)
		{
			dt.Columns.Remove(dc);
		});
	}

	private static int CompareFields(object left, object right, bool strict, GridField field)
	{
		if (field.MultiValue)
		{
			if (left != null && ((IEnumerable)left).OfType<object>().All((object o) => field.Compare(o, null, strict) == 0))
			{
				left = null;
			}
			if (right != null && ((IEnumerable)right).OfType<object>().All((object o) => field.Compare(o, null, strict) == 0))
			{
				right = null;
			}
			if (left == null || right == null)
			{
				if (left != null)
				{
					return 1;
				}
				if (right != null)
				{
					return -1;
				}
				return 0;
			}
			IEnumerator enumerator = ((IEnumerable)left).GetEnumerator();
			IEnumerator enumerator2 = ((IEnumerable)right).GetEnumerator();
			bool flag;
			do
			{
				flag = enumerator.MoveNext();
				bool flag2 = enumerator2.MoveNext();
				if (flag != flag2)
				{
					if (!flag)
					{
						return -1;
					}
					return 1;
				}
				if (flag)
				{
					int num = field.Compare(enumerator.Current, enumerator2.Current, strict);
					if (num != 0)
					{
						return num;
					}
				}
			}
			while (flag);
			return 0;
		}
		return field.Compare(left, right, strict);
	}

	private bool RowDeletedByClientChanges(object key)
	{
		if (_clientChangedRows.TryGetValue(key, out var value))
		{
			return value == DataRowState.Deleted;
		}
		return false;
	}
}
