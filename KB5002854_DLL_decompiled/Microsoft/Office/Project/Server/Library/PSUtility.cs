using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library.Slapi;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.Office.Project.Server.Library;

public static class PSUtility
{
	public static class ProjectionEqualityComparer
	{
		public static ProjectionEqualityComparer<TSource, TKey> Create<TSource, TKey>(Func<TSource, TKey> projection, IEqualityComparer<TKey> comparer = null)
		{
			return new ProjectionEqualityComparer<TSource, TKey>(projection, comparer);
		}
	}

	public class ProjectionEqualityComparer<TSource, TKey> : EqualityComparer<TSource>
	{
		private Func<TSource, TKey> _projection;

		private IEqualityComparer<TKey> _comparer;

		public ProjectionEqualityComparer(Func<TSource, TKey> projection, IEqualityComparer<TKey> comparer = null)
		{
			if (projection == null)
			{
				throw new ArgumentNullException("projection");
			}
			_projection = projection;
			_comparer = comparer ?? EqualityComparer<TKey>.Default;
		}

		public override bool Equals(TSource obj1, TSource obj2)
		{
			if (obj1 == null && obj2 == null)
			{
				return true;
			}
			if (obj1 == null || obj2 == null)
			{
				return false;
			}
			return _comparer.Equals(_projection(obj1), _projection(obj2));
		}

		public override int GetHashCode(TSource obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			return _comparer.GetHashCode(_projection(obj));
		}
	}

	public static IDictionary<TKey, DataRow> BuildIndex<TKey>(this DataTable table, Func<DataRow, TKey> keySelector)
	{
		return table.Rows.OfType<DataRow>().ToDictionary(keySelector, ignoreMultipleEntries: true);
	}

	public static IDictionary<TKey, IGrouping<TKey, DataRow>> BuildChainedIndex<TKey>(this DataTable table, Func<DataRow, TKey> keySelector)
	{
		return table.Rows.OfType<DataRow>().GroupBy(keySelector).ToDictionary((IGrouping<TKey, DataRow> group) => group.Key);
	}

	public static string GetTemporaryColumnName(this DataTable table)
	{
		string text = "*temp*";
		while (table.Columns.Contains(text))
		{
			text += "*";
		}
		return text;
	}

	public static IEnumerable<T> FlattenTree<T>(this IEnumerable<T> nodeList, Func<T, IEnumerable<T>> getNodeChildren)
	{
		List<T> list = new List<T>();
		foreach (T node in nodeList)
		{
			list.Add(node);
			list.AddRange(getNodeChildren(node).FlattenTree(getNodeChildren));
		}
		return list;
	}

	public static bool TryParseGuid(string input, out Guid guid)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		return Guid.TryParse(input, out guid);
	}

	public static Guid NewSequentialUid()
	{
		if (NativeMethods.UuidCreateSequential(out var guid) == 0)
		{
			byte[] array = guid.ToByteArray();
			Array.Reverse(array, 0, 4);
			Array.Reverse(array, 4, 2);
			Array.Reverse(array, 6, 2);
			return new Guid(array);
		}
		return Guid.NewGuid();
	}

	public static int LowerBound<TBase, TKey>(TKey key, IList<TBase> sortedList, Func<TBase, TKey> keySelector)
	{
		return LowerBound(key, sortedList, keySelector, Comparer<TKey>.Default);
	}

	public static int LowerBound<TBase, TKey>(TKey key, IList<TBase> sortedList, Func<TBase, TKey> keySelector, IComparer<TKey> keyComparer)
	{
		if (sortedList != null && keySelector != null && keyComparer != null)
		{
			int num = -1;
			int num2 = sortedList.Count;
			while (num2 - num > 1)
			{
				int num3 = num + num2 >> 1;
				if (keyComparer.Compare(keySelector(sortedList[num3]), key) < 0)
				{
					num = num3;
				}
				else
				{
					num2 = num3;
				}
			}
			return num2;
		}
		return 0;
	}

	[DebuggerStepThrough]
	public static IEnumerable<T> Apply<T>(this IEnumerable<T> enumerable, Action<T> fn)
	{
		foreach (T item in enumerable)
		{
			fn(item);
		}
		return enumerable;
	}

	[DebuggerStepThrough]
	public static IEnumerable<T> Apply<T>(this IEnumerable<T> enumerable, Action<T, int> fn)
	{
		int num = 0;
		foreach (T item in enumerable)
		{
			fn(item, num++);
		}
		return enumerable;
	}

	public static Dictionary<TKey, TSource> ToDictionary<TKey, TSource>(this IEnumerable<TSource> enumerable, Func<TSource, TKey> keySelector, bool ignoreMultipleEntries)
	{
		return enumerable.ToDictionary(keySelector, EqualityComparer<TKey>.Default, ignoreMultipleEntries);
	}

	public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> enumerable, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer, bool ignoreMultipleEntries)
	{
		Dictionary<TKey, TSource> r;
		if (ignoreMultipleEntries)
		{
			r = new Dictionary<TKey, TSource>(comparer);
			enumerable.Apply(delegate(TSource elem)
			{
				r[keySelector(elem)] = elem;
			});
		}
		else
		{
			r = enumerable.ToDictionary(keySelector, comparer);
		}
		return r;
	}

	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> enumerable, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, bool ignoreMultipleEntries)
	{
		return enumerable.ToDictionary(keySelector, elementSelector, EqualityComparer<TKey>.Default, ignoreMultipleEntries);
	}

	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> enumerable, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer, bool ignoreMultipleEntries)
	{
		Dictionary<TKey, TElement> r;
		if (ignoreMultipleEntries)
		{
			r = new Dictionary<TKey, TElement>(comparer);
			enumerable.Apply(delegate(TSource elem)
			{
				r[keySelector(elem)] = elementSelector(elem);
			});
		}
		else
		{
			r = enumerable.ToDictionary(keySelector, elementSelector, comparer);
		}
		return r;
	}

	public static Dictionary<TKey, TBase> ToDictionaryWithDuplicateKeyEvent<TKey, TBase>(this IEnumerable<TBase> enumerable, Func<TBase, TKey> keySelector, Action<TKey, TBase, TBase> onDuplicateKeyEncountered)
	{
		return enumerable.ToDictionaryWithDuplicateKeyEvent(keySelector, (TBase elem) => elem, onDuplicateKeyEncountered);
	}

	public static Dictionary<TKey, TElement> ToDictionaryWithDuplicateKeyEvent<TKey, TElement, TBase>(this IEnumerable<TBase> enumerable, Func<TBase, TKey> keySelector, Func<TBase, TElement> elementSelector, Action<TKey, TElement, TElement> onDuplicateKeyEncountered)
	{
		if (onDuplicateKeyEncountered == null)
		{
			throw new ArgumentNullException("onDuplicateKeyEncountered");
		}
		Dictionary<TKey, TElement> dictionary = new Dictionary<TKey, TElement>();
		foreach (TBase item in enumerable)
		{
			TKey val = keySelector(item);
			TElement val2 = elementSelector(item);
			if (dictionary.TryGetValue(val, out var value))
			{
				onDuplicateKeyEncountered(val, val2, value);
			}
			else
			{
				dictionary.Add(val, val2);
			}
		}
		return dictionary;
	}

	public static IDictionary<KeyType, ValType> AppendDictionary<KeyType, ValType>(this IDictionary<KeyType, ValType> toGrow, IDictionary<KeyType, ValType> toAppend)
	{
		if (toAppend == null)
		{
			throw new ArgumentNullException("toAppend");
		}
		foreach (KeyType key in toAppend.Keys)
		{
			toGrow[key] = toAppend[key];
		}
		return toGrow;
	}

	public static HashSet<TBase> ToSet<TBase>(this IEnumerable<TBase> enumerable)
	{
		return new HashSet<TBase>(enumerable);
	}

	public static HashSet<TBase> ToSet<TBase>(this IEnumerable<TBase> enumerable, IEqualityComparer<TBase> comparer)
	{
		return new HashSet<TBase>(enumerable, comparer);
	}

	public static HashSet<TKey> ToSet<TKey, TBase>(this IEnumerable<TBase> enumerable, Func<TBase, TKey> keySelector)
	{
		return new HashSet<TKey>(enumerable.Select(keySelector));
	}

	public static HashSet<TKey> ToSet<TKey, TBase>(this IEnumerable<TBase> enumerable, Func<TBase, TKey> keySelector, IEqualityComparer<TKey> comparer)
	{
		return new HashSet<TKey>(enumerable.Select(keySelector), comparer);
	}

	public static IEnumerable<IEnumerable<T>> Partition<T>(this IEnumerable<T> src, int partitionSize)
	{
		if (partitionSize < 1)
		{
			throw new ArgumentException("must be 1 or more", "partitionSize");
		}
		using IEnumerator<T> enumerator = src.GetEnumerator();
		while (enumerator.MoveNext())
		{
			yield return TakeN(enumerator, partitionSize);
		}
	}

	private static IEnumerable<T> TakeN<T>(IEnumerator<T> enumerator, int n)
	{
		int num;
		do
		{
			yield return enumerator.Current;
			n = (num = n - 1);
		}
		while (num > 0 && enumerator.MoveNext());
	}

	public static IEnumerable<TSource> Distinct<TSource, TKey>(this IEnumerable<TSource> enumerable, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> keyComparer = null)
	{
		return enumerable.Distinct(ProjectionEqualityComparer.Create(keySelector, keyComparer));
	}

	public static bool DeserializeObjectFromJson<T>(string json, IEnumerable<Type> knownTypes, out T createdObject)
	{
		return DeserializeObjectFromJson<T>(json, knownTypes, out createdObject, typeof(T));
	}

	public static bool DeserializeObjectFromJson<T>(string json, IEnumerable<Type> knownTypes, out T createdObject, Type type)
	{
		bool flag = string.IsNullOrEmpty(json);
		createdObject = default(T);
		if (!flag)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type, knownTypes);
			using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
			try
			{
				createdObject = (T)dataContractJsonSerializer.ReadObject(stream);
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20232009u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Got exception while deserializing json. Type: {0}, JSON: {1}, Exception: {2}.", type.ToInvariantString(), PIIUtility.FormatForPIIScrub(json), ex);
			}
		}
		return flag;
	}

	public static string SerializeObjectToJson<T>(T obj, IEnumerable<Type> knownTypes)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T), knownTypes);
		using MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, obj);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	public static void SerializeProperties<T>(T serializable, SerializationInfo info, StreamingContext context, T defaults)
	{
		(from prop in typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where prop.CanRead && prop.CanWrite && !prop.IsDefined(typeof(NonSerializedAttribute), inherit: true) && (defaults == null || !prop.GetValue(serializable, null).Equals(prop.GetValue(defaults, null)))
			select prop).Apply(delegate(PropertyInfo prop)
		{
			info.AddValue(prop.Name, prop.GetValue(serializable, null));
		});
	}

	public static void DeserializeProperties<T>(T serializable, SerializationInfo info, StreamingContext context)
	{
		SerializationInfoEnumerator enumerator = info.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SerializationEntry current = enumerator.Current;
			PropertyInfo property = typeof(T).GetProperty(current.Name);
			if (!(property != null) || !property.CanRead || !property.CanWrite || property.IsDefined(typeof(NonSerializedAttribute), inherit: true))
			{
				continue;
			}
			object obj = current.Value;
			try
			{
				if (property.PropertyType != current.ObjectType)
				{
					obj = ((!property.PropertyType.IsEnum) ? Convert.ChangeType(obj, property.PropertyType) : Enum.ToObject(property.PropertyType, obj));
				}
				property.SetValue(serializable, obj, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20232010u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Couldn't deserialize/set property {0}. Value was {1} and exception was {2}.", current.Name, (obj == null) ? "[NULL]" : PIIUtility.FormatForPIIScrub(obj.ToInvariantString()), ex);
				throw;
			}
		}
	}

	public static T GetValue<T>(this DataRow row, string fieldName)
	{
		T created = default(T);
		if (row.Table.Columns.Contains(fieldName) && !row.IsNull(fieldName))
		{
			TryGetObjectAsType<T>(row[fieldName], out created);
		}
		return created;
	}

	public static bool TryGetObjectAsType<T>(object o, out T created)
	{
		bool result = false;
		created = default(T);
		try
		{
			if (o is IConvertible)
			{
				Type type = typeof(T);
				if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
				{
					type = type.GetGenericArguments()[0];
				}
				created = (T)Convert.ChangeType(o, type);
			}
			else
			{
				created = (T)o;
			}
			result = true;
		}
		catch (InvalidCastException)
		{
		}
		return result;
	}

	public static int Compare<T>(T left, T right, Func<T, T, int> compare)
	{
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
		return compare(left, right);
	}

	public static HttpUriValidationResult ValidateHttpUri(string webPathToValidate, string baseWebPath)
	{
		Uri uri;
		try
		{
			uri = ((!webPathToValidate.StartsWith(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) && !webPathToValidate.StartsWith(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)) ? new Uri(new Uri(baseWebPath), webPathToValidate) : new Uri(webPathToValidate));
		}
		catch (UriFormatException)
		{
			return HttpUriValidationResult.InvalidFormat;
		}
		if (Uri.UriSchemeHttp != uri.Scheme && Uri.UriSchemeHttps != uri.Scheme)
		{
			return HttpUriValidationResult.NotHttpBased;
		}
		return HttpUriValidationResult.Valid;
	}

	public static bool HasColumn<T>(this T table, string columnName) where T : DataTable
	{
		if (table == null)
		{
			throw new ArgumentNullException("table");
		}
		if (string.IsNullOrEmpty(columnName))
		{
			throw new ArgumentNullException("columnName");
		}
		return table.Columns.Contains(columnName);
	}

	public static string ToJson<T>(this T dataSet) where T : DataSet
	{
		if (dataSet == null)
		{
			throw new ArgumentNullException("dataSet");
		}
		foreach (DataRelation relation in dataSet.Relations)
		{
			relation.Nested = true;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(dataSet.GetXml())))
		{
			xmlDocument.Load(reader);
		}
		return JsonConvert.SerializeXmlNode((XmlNode)xmlDocument, (Formatting)1).Replace("null", "\"\"").Replace("'", "'");
	}

	public static bool ColumnValueIsChanged<T>(this T row, string columnName) where T : DataRow
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (!row.Table.HasColumn(columnName))
		{
			throw new InvalidOperationException("column '" + columnName + "' does not belong to table '" + row.Table.TableName + "'");
		}
		DataColumn column = row.Table.Columns[columnName];
		if (row.RowState == DataRowState.Modified)
		{
			if (row.IsNull(column, DataRowVersion.Original) || row[column, DataRowVersion.Original].Equals(row[column]))
			{
				if (row.IsNull(column, DataRowVersion.Original))
				{
					return !row.IsNull(column);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool ColumnValueIsChanged<T>(this T row, DataColumn column) where T : DataRow
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		return row.ColumnValueIsChanged(column.ColumnName);
	}

	public static bool HasChanges<T>(this T row) where T : DataRow
	{
		return (row.RowState & (DataRowState.Added | DataRowState.Deleted | DataRowState.Modified)) != 0;
	}

	public static void SafeDispose<T>(ref T disposable) where T : IDisposable
	{
		IDisposable disposable2 = disposable;
		disposable = default(T);
		if (disposable2 != null)
		{
			try
			{
				disposable2.Dispose();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3490136u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "exception disposing type {0}, exception {1}", typeof(T), ex);
			}
		}
	}

	public static void SafeDispose(ref object disposable)
	{
		if (disposable is IDisposable disposable2)
		{
			try
			{
				disposable2.Dispose();
			}
			catch (Exception ex)
			{
				Type type = disposable.GetType();
				ULS.SendTraceTag(3490137u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "exception disposing type {0}, exception {1}", type.FullName, ex);
			}
		}
	}

	public static void GetChangedItems<T>(IEnumerable<T> currentItems, IEnumerable<T> latestItems, out IEnumerable<T> newItems, out IEnumerable<T> oldItems) where T : IEquatable<T>
	{
		GetChangedItems(currentItems, latestItems, out newItems, out oldItems, EqualityComparer<T>.Default);
	}

	public static void GetChangedItems<T>(IEnumerable<T> currentItems, IEnumerable<T> latestItems, out IEnumerable<T> newItems, out IEnumerable<T> oldItems, IEqualityComparer<T> comparer) where T : IEquatable<T>
	{
		newItems = latestItems.Except(currentItems, comparer).ToArray();
		oldItems = currentItems.Except(latestItems, comparer).ToArray();
	}

	public static bool BlockingGetFarmObject<T>(Func<bool> blockWaitMethod, Func<object, T> getMethod, object data, string objectName, out T farmObject)
	{
		for (farmObject = getMethod(data); farmObject == null; farmObject = getMethod(data))
		{
			ULS.SendTraceTag(3490138u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "farm object {0} was null. most likely we are unable to connect to the config db.", objectName);
			if (blockWaitMethod())
			{
				return false;
			}
		}
		return true;
	}

	public static string CSharpCallerMarker()
	{
		return "C#";
	}

	public static bool SetEqual<T>(IEnumerable<T> enumerable1, IEnumerable<T> enumerable2)
	{
		return SetEqual(enumerable1, enumerable2, EqualityComparer<T>.Default);
	}

	public static bool SetEqual<T>(IEnumerable<T> enumerable1, IEnumerable<T> enumerable2, IEqualityComparer<T> comparer)
	{
		if (enumerable1 == null && enumerable2 == null)
		{
			return true;
		}
		if (enumerable1 != null && enumerable2 != null)
		{
			HashSet<T> hashSet = enumerable1.ToSet(comparer);
			hashSet.SymmetricExceptWith(enumerable2);
			return hashSet.Count == 0;
		}
		return false;
	}

	public static string SecureStringToString(SecureString secureString)
	{
		if (secureString == null)
		{
			return null;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.SecureStringToBSTR(secureString);
			return Marshal.PtrToStringBSTR(intPtr);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.ZeroFreeBSTR(intPtr);
			}
		}
	}

	public static SecureString StringToSecureString(string stringValue)
	{
		if (stringValue == null)
		{
			return null;
		}
		SecureString secureString = new SecureString();
		try
		{
			for (int i = 0; i < stringValue.Length; i++)
			{
				secureString.AppendChar(stringValue[i]);
			}
			return secureString;
		}
		catch
		{
			secureString.Dispose();
			throw;
		}
	}

	public static string ToInvariantString(this object o)
	{
		return Convert.ToString(o, CultureInfo.InvariantCulture);
	}

	public static void AddDisposableObjectToItems(this HttpContext context, string key, IDisposable value)
	{
		context.Items[key] = value;
		context.DisposeOnPipelineCompleted(value);
	}

	internal static SPMonitoredScope NewSPMonitoredScopeNoThrowForUnitTests(string name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		try
		{
			return new SPMonitoredScope(name);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4290531u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "Exception creating a new SPMonitoredScope with name {0}", name);
		}
		return null;
	}

	internal static SPMonitoredScope NewSPMonitoredScopeNoThrowForUnitTests(string name, TraceSeverity traceLevel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return new SPMonitoredScope(name, traceLevel, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(16807393u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "Exception creating a new SPMonitoredScope with name {0} and trace level {1}", name, traceLevel);
		}
		return null;
	}

	internal static SPTaskUsageMonitoredScope NewSPTaskUsageMonitoredScopeNoThrowForUnitTests(SPDiagnosticsState diagnosticsState, string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		try
		{
			return new SPTaskUsageMonitoredScope(diagnosticsState, name);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4561043u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "Exception creating a new SPTaskUsageMonitoredScope with name {0}", name);
		}
		return null;
	}

	internal static void WriteSLAPILogNoThrowForUnitTests(SPSimpleUsageEvent logEvent)
	{
		try
		{
			logEvent.WriteLog();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4797071u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "Exception when writing SLAPI log");
		}
	}

	internal static void RunWithRetry(Action action, Func<Exception, bool> onException, int maxRetry, int retryIntervalSeconds)
	{
		int num = 0;
		while (true)
		{
			try
			{
				action();
				break;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17135834u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "PSUtility.RunWithRetry(), executing action failed. retryCount:{0} got exception:{1}.", num, ex);
				bool flag = true;
				if (onException != null)
				{
					flag = onException(ex);
				}
				if (flag && num++ < maxRetry)
				{
					ULS.SendTraceTag(17135835u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "PSUtility.RunWithRetry(), will try after {0} seconds.", retryIntervalSeconds);
					Thread.Sleep(retryIntervalSeconds * 1000);
					continue;
				}
				ULS.SendTraceTag(17135836u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "PSUtility.RunWithRetry(), reached max retry {0}, throwing last exception:{1}.", maxRetry, ex);
				throw;
			}
		}
	}

	internal static bool IsColumnChanged(DataRow row, DataColumn column)
	{
		object original;
		object current;
		return IsColumnChanged(row, column, out original, out current);
	}

	internal static bool IsColumnChanged(DataRow row, DataColumn column, out object original, out object current)
	{
		current = (row.IsNull(column) ? null : row[column]);
		original = ((!row.HasVersion(DataRowVersion.Original) || row.IsNull(column, DataRowVersion.Original)) ? null : row[column, DataRowVersion.Original]);
		if ((current == null && original == null) || (current != null && original != null && current.Equals(original)))
		{
			return false;
		}
		return true;
	}

	internal static bool IsSubArrayOf(Guid[] subArray, Guid[] array)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>(subArray);
		HashSet<Guid> other = new HashSet<Guid>(array);
		return hashSet.IsSubsetOf(other);
	}
}
