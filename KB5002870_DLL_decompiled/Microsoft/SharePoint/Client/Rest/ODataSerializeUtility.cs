using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client.Rest;

internal static class ODataSerializeUtility
{
	private static readonly Guid ExplicitlyStructuredAnnotationsKillSwitch = Guid.Parse("4682FDBE-F53E-48A7-8C0F-F58E4659916F");

	private static readonly Guid MonitoredScopeRemovalKillSwitch = Guid.Parse("59B10E33-0406-44E6-AD03-6E2D254620FE");

	private static Dictionary<Type, Func<object, string>> s_primitiveToStringFunc;

	private static readonly Guid RelativeQueryKillSwitch = Guid.Parse("0c3b62ad-9db4-4101-899e-a8b0ad627d0b");

	internal static bool IsMonitoredScopeRemovalKillSwitchActive => KillSwitch.IsActivated(MonitoredScopeRemovalKillSwitch, "2018/01/06", "IsMonitoredScopeRemovalKillSwitchActive");

	private static string FuncBoolToString(object value)
	{
		if (!(bool)value)
		{
			return "false";
		}
		return "true";
	}

	private static string FuncByteToString(object value)
	{
		return ((byte)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncSByteToString(object value)
	{
		return ((sbyte)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncInt16ToString(object value)
	{
		return ((short)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncUInt16ToString(object value)
	{
		return ((ushort)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncInt32ToString(object value)
	{
		return ((int)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncUInt32ToString(object value)
	{
		return ((uint)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncInt64ToString(object value)
	{
		return ((long)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncUInt64ToString(object value)
	{
		return ((ulong)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncSingleToString(object value)
	{
		return ((float)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncDoubleToString(object value)
	{
		return ((double)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncDecimalToString(object value)
	{
		return ((decimal)value).ToString(CultureInfo.InvariantCulture);
	}

	private static string FuncDateTimeToString(object value)
	{
		return ((DateTime)value).ToString("o", CultureInfo.InvariantCulture);
	}

	private static string FuncDateTimeOffsetToString(object value)
	{
		return ((DateTimeOffset)value).ToString("o", CultureInfo.InvariantCulture);
	}

	private static string FuncTimeSpanToString(object value)
	{
		return XmlConvert.ToString((TimeSpan)value);
	}

	private static string FuncGuidToString(object value)
	{
		return ((Guid)value).ToString("D");
	}

	private static string FuncByteArrayToString(object value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array = (byte[])value;
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0:X}", new object[1] { (int)array[i] });
		}
		return stringBuilder.ToString();
	}

	private static string FuncStringToString(object value)
	{
		return (string)value;
	}

	internal static string GetPrimitiveStringValue(object value)
	{
		if (value == null || value == DBNull.Value)
		{
			return "null";
		}
		Dictionary<Type, Func<object, string>> dictionary = s_primitiveToStringFunc;
		if (dictionary == null)
		{
			dictionary = new Dictionary<Type, Func<object, string>>();
			dictionary[typeof(bool)] = FuncBoolToString;
			dictionary[typeof(byte)] = FuncByteToString;
			dictionary[typeof(sbyte)] = FuncSByteToString;
			dictionary[typeof(short)] = FuncInt16ToString;
			dictionary[typeof(ushort)] = FuncUInt16ToString;
			dictionary[typeof(int)] = FuncInt32ToString;
			dictionary[typeof(uint)] = FuncUInt32ToString;
			dictionary[typeof(long)] = FuncInt64ToString;
			dictionary[typeof(ulong)] = FuncUInt64ToString;
			dictionary[typeof(float)] = FuncSingleToString;
			dictionary[typeof(double)] = FuncDoubleToString;
			dictionary[typeof(decimal)] = FuncDecimalToString;
			dictionary[typeof(DateTime)] = FuncDateTimeToString;
			dictionary[typeof(DateTimeOffset)] = FuncDateTimeOffsetToString;
			dictionary[typeof(TimeSpan)] = FuncTimeSpanToString;
			dictionary[typeof(Guid)] = FuncGuidToString;
			dictionary[typeof(string)] = FuncStringToString;
			dictionary[typeof(byte[])] = FuncByteArrayToString;
			s_primitiveToStringFunc = dictionary;
		}
		Type type = value.GetType();
		if (dictionary.TryGetValue(type, out var value2))
		{
			return value2(value);
		}
		throw new ClientServiceException(Resources.GetString("CannotSerializeData", type.FullName));
	}

	public static object ToODataValue(Enum value, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		Type underlyingType = Enum.GetUnderlyingType(value.GetType());
		return ToODataValue(Convert.ChangeType(value, underlyingType, CultureInfo.InvariantCulture), proxyContext);
	}

	public static object ToODataValue(object value, ProxyContext proxyContext)
	{
		return ToODataValue(value, proxyContext, ignoreNullPropertiesFromResponse: false);
	}

	public static object ToODataValue(object value, ProxyContext proxyContext, bool ignoreNullPropertiesFromResponse, bool wrapPrimitives = false)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		value = AdjustType(value);
		if (value == null)
		{
			return value;
		}
		if (value == DBNull.Value)
		{
			return null;
		}
		Type type = value.GetType();
		if (ODataUtility.IsODataPrimitive(type))
		{
			if (!KillSwitch.IsActivated(ExplicitlyStructuredAnnotationsKillSwitch, "20170726", "ExplicitlyStructuredAnnotationsKillSwitch"))
			{
				if (wrapPrimitives)
				{
					return (object)new ODataPrimitiveValue(value);
				}
				return value;
			}
			return value;
		}
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
		if (valueTypeConverter != null)
		{
			return GetODataValue(value, valueTypeConverter, proxyContext, ignoreNullPropertiesFromResponse);
		}
		if (type == typeof(DataTable))
		{
			return ConvertDataTableToODataValue((DataTable)value, proxyContext);
		}
		if (value is IDictionary dict)
		{
			ODataCollectionValue val = new ODataCollectionValue();
			val.TypeName = Utility.GetCollectionTypeName("SP.KeyValue");
			val.Items = ConvertDictionaryToODataValueItems(dict, proxyContext);
			return val;
		}
		Type elementType = ExpressionUtility.GetElementType(type);
		if (type == typeof(StringCollection) || (elementType != null && (ODataUtility.IsODataPrimitive(elementType) || ProxyMap.GetValueTypeConverter(elementType, proxyContext.ServiceHost) != null)))
		{
			return ToODataMultiValue((IEnumerable)value, elementType, proxyContext);
		}
		throw new ClientServiceException(Resources.GetString("CannotSerializeData", type.FullName));
	}

	internal static ODataCollectionValue ToODataMultiValue(IEnumerable collection, Type elementType, ProxyContext proxyContext)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (collection == null)
		{
			return null;
		}
		ODataCollectionValue val = new ODataCollectionValue();
		val.Items = ToODataValueItems(collection, proxyContext);
		if (elementType != null)
		{
			IEdmTypeReference edmTypeReference = ClientCallableEdmModelBuilder.GetInstance(proxyContext).GetEdmTypeReference(elementType, proxyContext);
			if (edmTypeReference != null)
			{
				val.TypeName = Utility.GetCollectionTypeName(ExtensionMethods.FullName(edmTypeReference));
			}
		}
		return val;
	}

	private static IEnumerable ToODataValueItems(IEnumerable collection, ProxyContext proxyContext)
	{
		foreach (object child in collection)
		{
			yield return ToODataValue(child, proxyContext);
		}
	}

	private static IEnumerable ConvertDictionaryToODataValueItems(IDictionary dict, ProxyContext proxyContext)
	{
		foreach (object objKey in dict.Keys)
		{
			if (objKey is string key)
			{
				yield return ConvertKeyValueToODataValue(key, dict[key], proxyContext);
			}
		}
	}

	private static ODataComplexValue ConvertKeyValueToODataValue(string key, object value, ProxyContext proxyContext)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		value = AdjustType(value);
		string value2;
		string value3;
		if (value == null || value == DBNull.Value)
		{
			value2 = null;
			value3 = "Null";
		}
		else
		{
			Type type = value.GetType();
			if (ODataUtility.IsODataPrimitive(type))
			{
				value2 = GetPrimitiveStringValue(value);
				value3 = ODataUtility.GetPrimitiveResourceTypeName(type);
			}
			else
			{
				ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
				if (valueTypeConverter == null)
				{
					throw new ClientServiceException(Resources.GetString("CannotSerializeData", type.FullName));
				}
				value3 = valueTypeConverter.TargetTypeScriptClientFullName;
				value2 = value.ToString();
			}
		}
		ODataComplexValue val = new ODataComplexValue();
		val.TypeName = "SP.KeyValue";
		ODataProperty[] array = (ODataProperty[])(object)new ODataProperty[3];
		ODataProperty val2 = new ODataProperty();
		val2.Name = "Key";
		val2.Value = key;
		array[0] = val2;
		ODataProperty val3 = new ODataProperty();
		val3.Name = "Value";
		val3.Value = value2;
		array[1] = val3;
		ODataProperty val4 = new ODataProperty();
		val4.Name = "ValueType";
		val4.Value = value3;
		array[2] = val4;
		ODataProperty[] properties = array;
		val.Properties = properties;
		return val;
	}

	private static ODataComplexValue ConvertDataTableToODataValue(DataTable value, ProxyContext proxyContext)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ODataComplexValue val = new ODataComplexValue();
		val.TypeName = "SP.SimpleDataTable";
		ODataProperty val2 = new ODataProperty();
		val2.Name = "Rows";
		ODataCollectionValue val3 = new ODataCollectionValue();
		val3.Items = DataRowCollectionAsEnumerable(value.Rows, proxyContext);
		val2.Value = val3;
		val.Properties = (IEnumerable<ODataProperty>)(object)new ODataProperty[1] { val2 };
		return val;
	}

	private static IEnumerable DataRowCollectionAsEnumerable(DataRowCollection rows, ProxyContext proxyContext)
	{
		foreach (DataRow row in rows)
		{
			yield return ConvertDataRowToODataValue(row, proxyContext);
		}
	}

	private static ODataComplexValue ConvertDataRowToODataValue(DataRow row, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ODataComplexValue val = new ODataComplexValue();
		val.TypeName = "SP.SimpleDataRow";
		ODataProperty val2 = new ODataProperty();
		val2.Name = "Cells";
		ODataCollectionValue val3 = new ODataCollectionValue();
		val3.Items = ConvertDataRow(row, proxyContext);
		val2.Value = val3;
		val.Properties = (IEnumerable<ODataProperty>)(object)new ODataProperty[1] { val2 };
		return val;
	}

	private static IEnumerable<ODataComplexValue> ConvertDataRow(DataRow row, ProxyContext proxyContext)
	{
		foreach (DataColumn column in row.Table.Columns)
		{
			string key = column.ColumnName;
			object value = row[column];
			yield return ConvertKeyValueToODataValue(key, value, proxyContext);
		}
	}

	internal static object AdjustType(object value)
	{
		if (value == null)
		{
			return value;
		}
		if (value == DBNull.Value)
		{
			return null;
		}
		Type type = value.GetType();
		if (type.IsEnum)
		{
			Type underlyingType = Enum.GetUnderlyingType(type);
			return AdjustType(Convert.ChangeType(value, underlyingType, CultureInfo.InvariantCulture));
		}
		if (type == typeof(ushort))
		{
			return Convert.ChangeType(value, typeof(int), CultureInfo.InvariantCulture);
		}
		if (type == typeof(uint))
		{
			return Convert.ChangeType(value, typeof(long), CultureInfo.InvariantCulture);
		}
		if (type == typeof(ulong))
		{
			return Convert.ChangeType(value, typeof(long), CultureInfo.InvariantCulture);
		}
		if (type == typeof(Uri))
		{
			return ((Uri)value).OriginalString;
		}
		if (type == typeof(char))
		{
			return value.ToString();
		}
		return value;
	}

	internal static void Write(object value, ServerStub serverStub, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (serverStub == null)
		{
			throw new ArgumentNullException("serverStub");
		}
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using (IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(serverStub.TargetType, "_SerializeToOData"))
			{
				try
				{
					RESTfulODataWriter writer2 = new ODataWriterWrapper(writer, proxyContext);
					if (serverStub.TryWriteToODataWriter(value, path, writer2, query, proxyContext))
					{
						if (serverStub.IsFeed && query.InlineCount.HasValue && query.InlineCount.Value && !serverStub.FeedCustomWriteSupportInlineCount)
						{
							proxyContext.ServiceHost.SendTraceTag(6555615u, TraceLevel.Warning, "The request specified $inlinecount but {0} does not support $inlinecount", serverStub.TargetTypeScriptClientFullName);
						}
					}
					else if (serverStub.IsFeed)
					{
						WriteAsFeed(value, serverStub, writer, query, proxyContext);
					}
					else
					{
						WriteAsEntityWithMonitoredScope(value, serverStub, path, writer, query, proxyContext);
					}
					return;
				}
				catch (Exception exception)
				{
					clientServiceMonitoredScope.LogException(exception);
					throw;
				}
			}
		}
		RESTfulODataWriter writer3 = new ODataWriterWrapper(writer, proxyContext);
		if (serverStub.TryWriteToODataWriter(value, path, writer3, query, proxyContext))
		{
			if (serverStub.IsFeed && query.InlineCount.HasValue && query.InlineCount.Value && !serverStub.FeedCustomWriteSupportInlineCount)
			{
				proxyContext.ServiceHost.SendTraceTag(35975177u, TraceLevel.Warning, "The request specified $inlinecount but {0} does not support $inlinecount", serverStub.TargetTypeScriptClientFullName);
			}
		}
		else if (serverStub.IsFeed)
		{
			WriteAsFeed(value, serverStub, writer, query, proxyContext);
		}
		else
		{
			WriteAsEntityWithMonitoredScope(value, serverStub, path, writer, query, proxyContext);
		}
	}

	private static void WriteAsFeed(object value, ServerStub serverStub, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		RESTfulQueryResult rESTfulQueryResult = serverStub.GetRESTfulQueryResult(value, query);
		IEnumerable enumerable;
		if (rESTfulQueryResult == null)
		{
			serverStub.OnRESTfulQuerying(value, query);
			enumerable = value as IEnumerable;
			if (enumerable != null)
			{
				RestClientQueryableExpression restClientQueryableExpression = query.QueryableExpression;
				if (restClientQueryableExpression == null)
				{
					restClientQueryableExpression = new RestClientQueryableExpression();
				}
				enumerable = serverStub.Process(enumerable, restClientQueryableExpression, proxyContext);
			}
		}
		else
		{
			enumerable = rESTfulQueryResult;
		}
		ODataFeed val = new ODataFeed();
		val.Id = Utility.GetUniqueODataId();
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			JsonLightUtility.LightupJsonLightWriter(query, val, value, proxyContext);
		}
		if (enumerable != null && query.InlineCount.HasValue && query.InlineCount.Value)
		{
			if (rESTfulQueryResult != null && rESTfulQueryResult.InlineCount.HasValue)
			{
				val.Count = rESTfulQueryResult.InlineCount.Value;
			}
			else
			{
				long num = 0L;
				foreach (object item in enumerable)
				{
					if (item != null)
					{
						num++;
					}
				}
				val.Count = num;
			}
		}
		if (rESTfulQueryResult != null && !string.IsNullOrEmpty(rESTfulQueryResult.NextPageSkipToken))
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection["$skiptoken"] = rESTfulQueryResult.NextPageSkipToken;
			Uri currentRestUri = Utility.GetCurrentRestUri(proxyContext, nameValueCollection);
			val.NextPageLink = currentRestUri;
		}
		else if (rESTfulQueryResult != null && rESTfulQueryResult.NextLink != null)
		{
			val.NextPageLink = rESTfulQueryResult.NextLink;
		}
		if (rESTfulQueryResult != null && rESTfulQueryResult.DeltaLink != null)
		{
			val.DeltaLink = rESTfulQueryResult.DeltaLink;
		}
		foreach (ODataInstanceAnnotation oDataInstanceAnnotation in GetODataInstanceAnnotations(value, serverStub, proxyContext))
		{
			val.InstanceAnnotations.Add(oDataInstanceAnnotation);
		}
		writer.WriteStart(val);
		if (enumerable != null)
		{
			RESTfulQuery rESTfulQuery = new RESTfulQuery();
			rESTfulQuery.Expand = query.Expand;
			rESTfulQuery.Select = query.Select;
			foreach (object item2 in enumerable)
			{
				if (item2 != null)
				{
					ServerStub serverStub2 = ProxyMap.GetServerStub(item2.GetType(), proxyContext.ServiceHost);
					if (serverStub2 != null)
					{
						Write(item2, serverStub2, null, writer, rESTfulQuery, proxyContext);
					}
				}
			}
		}
		writer.WriteEnd();
	}

	private static void WriteAsEntityWithMonitoredScope(object value, ServerStub serverStub, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using (IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(serverStub.TargetType, "_WriteAsEntity"))
			{
				try
				{
					WriteAsEntity(value, serverStub, path, writer, query, proxyContext);
					return;
				}
				catch (Exception exception)
				{
					clientServiceMonitoredScope.LogException(exception);
					throw;
				}
			}
		}
		WriteAsEntity(value, serverStub, path, writer, query, proxyContext);
	}

	private static void WriteAsEntity(object value, ServerStub serverStub, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		serverStub.OnRESTfulQuerying(value, query);
		ODataEntry val = new ODataEntry();
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			JsonLightUtility.LightupJsonLightWriter((ODataItem)(object)val, value, proxyContext, null);
		}
		if (path == null)
		{
			if (IsMonitoredScopeRemovalKillSwitchActive)
			{
				using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(serverStub.TargetType, "_GetObjectUrlPath");
				try
				{
					path = serverStub.GetObjectUrlPath(value);
				}
				catch (Exception exception)
				{
					clientServiceMonitoredScope.LogException(exception);
					throw;
				}
			}
			else
			{
				path = serverStub.GetObjectUrlPath(value);
			}
		}
		if (path == null)
		{
			path = new Uri(serverStub.TargetTypeScriptClientFullName + Guid.NewGuid().ToString(), UriKind.Relative);
		}
		val.Id = new Uri(proxyContext.ServiceHost.ServiceBaseUriWithPathPartition, path.ToString()).ToString();
		val.EditLink = path;
		val.TypeName = serverStub.TargetTypeScriptClientFullName;
		if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(proxyContext.MetadataLevel))
		{
			SerializationTypeNameAnnotation val2 = new SerializationTypeNameAnnotation();
			val2.TypeName = serverStub.TargetTypeScriptClientFullName;
			((ODataAnnotatable)val).SetAnnotation<SerializationTypeNameAnnotation>(val2);
		}
		string text = null;
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using IClientServiceMonitoredScope clientServiceMonitoredScope2 = proxyContext.ServiceHost.CreateMonitoredScope(serverStub.TargetType, "_GetETag");
			try
			{
				text = serverStub.GetObjectETagHttpHeaderValue(value);
			}
			catch (Exception exception2)
			{
				clientServiceMonitoredScope2.LogException(exception2);
				throw;
			}
		}
		else
		{
			text = serverStub.GetObjectETagHttpHeaderValue(value);
		}
		if (!string.IsNullOrEmpty(text))
		{
			val.ETag = text;
		}
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using (proxyContext.CreatePerformanceMarkerScope(Utility.GetMonitoredScopeName(serverStub.TargetType, "_WriteAsEntity")))
			{
				val.Properties = GetODataScalarProperties(value, serverStub, query, proxyContext, includeExpandoField: true);
				foreach (ODataInstanceAnnotation oDataInstanceAnnotation in GetODataInstanceAnnotations(value, serverStub, proxyContext, query.ShouldSelectProperty))
				{
					val.InstanceAnnotations.Add(oDataInstanceAnnotation);
				}
				writer.WriteStart(val);
				WriteNavigationProperties(value, serverStub, path, writer, query, proxyContext);
				writer.WriteEnd();
				return;
			}
		}
		val.Properties = GetODataScalarProperties(value, serverStub, query, proxyContext, includeExpandoField: true);
		foreach (ODataInstanceAnnotation oDataInstanceAnnotation2 in GetODataInstanceAnnotations(value, serverStub, proxyContext, query.ShouldSelectProperty))
		{
			val.InstanceAnnotations.Add(oDataInstanceAnnotation2);
		}
		writer.WriteStart(val);
		WriteNavigationProperties(value, serverStub, path, writer, query, proxyContext);
		writer.WriteEnd();
	}

	internal static void WriteNavigationProperties(object value, ServerStub serverStub, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		bool flag = KillSwitch.IsActivated(RelativeQueryKillSwitch, "20170508", "RelativeQueryKillSwitch");
		foreach (PropertyInformation value2 in serverStub.GetAllPropertyInfos(proxyContext).Values)
		{
			if (value2.IsStatic || (value2.PropertyODataType != ODataType.Entity && value2.PropertyODataType != ODataType.Feed) || !query.ShouldSelectProperty(value2.Name, ODataMetadataHelper.ShouldExcludeNavigationLinkFromDefaultRetrival(proxyContext.MetadataLevel)))
			{
				continue;
			}
			ODataNavigationLink val = new ODataNavigationLink();
			val.IsCollection = value2.PropertyODataType == ODataType.Feed;
			Uri uri = Utility.AppendRelativeUrl(path, value2.Name);
			val.Name = value2.Name;
			val.Url = uri;
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				val.AssociationLinkUrl = null;
			}
			writer.WriteStart(val);
			if (query.ShouldExpandProperty(value2.Name))
			{
				RESTfulQuery relativeQuery = null;
				if (!flag)
				{
					relativeQuery = RESTfulOperationContext.Current.RelativeQuery;
				}
				try
				{
					RESTfulQuery rESTfulQuery = query.CreateQueryForProperty(value2.Name);
					if (!flag)
					{
						RESTfulOperationContext.Current.RelativeQuery = rESTfulQuery;
					}
					object obj = null;
					if (IsMonitoredScopeRemovalKillSwitchActive)
					{
						proxyContext.BeginPerformanceMarker(value2.Name);
						obj = serverStub.GetProperty(value, value2.Name, proxyContext);
						proxyContext.EndPerformanceMarker(value2.Name);
					}
					else
					{
						obj = serverStub.GetProperty(value, value2.Name, proxyContext);
					}
					if (obj != null)
					{
						ServerStub serverStub2 = ProxyMap.GetServerStub(obj.GetType(), proxyContext.ServiceHost);
						if (serverStub2 != null)
						{
							Write(obj, serverStub2, uri, writer, rESTfulQuery, proxyContext);
						}
					}
				}
				catch
				{
					if (!flag)
					{
						RESTfulOperationContext.Current.RelativeQuery = relativeQuery;
					}
					throw;
				}
			}
			writer.WriteEnd();
		}
	}

	internal static IEnumerable<ODataInstanceAnnotation> GetODataInstanceAnnotations(object value, ServerStub serverStub, ProxyContext proxyContext, Func<string, bool> shouldReturnAnnotation = null)
	{
		foreach (InstanceAnnotationInformation instanceAnnotationInformation in serverStub.GetAllInstanceAnnotations(proxyContext).Values)
		{
			if (shouldReturnAnnotation != null && !shouldReturnAnnotation(instanceAnnotationInformation.FullName))
			{
				continue;
			}
			object instanceAnnotationValue = serverStub.GetInstanceAnnotation(value, instanceAnnotationInformation.FullName, proxyContext);
			if (instanceAnnotationValue == null)
			{
				continue;
			}
			if (instanceAnnotationValue is IDictionary dictionary)
			{
				List<ODataProperty> allProperties = new List<ODataProperty>(dictionary.Count);
				foreach (object key in dictionary.Keys)
				{
					ODataComplexValue val = ConvertKeyValueToODataValue(key.ToString(), dictionary[key], proxyContext);
					if (val != null && val.Properties != null)
					{
						ODataProperty val2 = val.Properties.FirstOrDefault((ODataProperty p) => p.Name.Equals("Key"));
						ODataProperty val3 = val.Properties.FirstOrDefault((ODataProperty p) => p.Name.Equals("Value"));
						if (val2 != null && val2.Value != null && val3 != null && val3.Value != null)
						{
							ODataProperty val4 = new ODataProperty();
							val4.Name = val2.Value.ToString();
							val4.Value = val3.Value;
							allProperties.Add(val4);
						}
					}
				}
				string fullName = instanceAnnotationInformation.FullName;
				ODataComplexValue val5 = new ODataComplexValue();
				val5.Properties = allProperties;
				yield return new ODataInstanceAnnotation(fullName, (ODataValue)(object)val5);
			}
			else if (!KillSwitch.IsActivated(ExplicitlyStructuredAnnotationsKillSwitch, "20170726", "ExplicitlyStructuredAnnotationsKillSwitch"))
			{
				yield return new ODataInstanceAnnotation(instanceAnnotationInformation.FullName, (ODataValue)ToODataValue(instanceAnnotationValue, proxyContext, ignoreNullPropertiesFromResponse: false, wrapPrimitives: true));
			}
			else
			{
				yield return new ODataInstanceAnnotation(instanceAnnotationInformation.FullName, (ODataValue)new ODataPrimitiveValue(instanceAnnotationValue));
			}
		}
	}

	internal static IEnumerable<ODataProperty> GetODataScalarProperties(object value, ServerStub serverStub, RESTfulQuery query, ProxyContext proxyContext, bool includeExpandoField)
	{
		foreach (PropertyInformation propInfo in serverStub.GetAllPropertyInfos(proxyContext).Values)
		{
			if (!propInfo.IsStatic && ODataUtility.IsScalarProperty(propInfo) && query.ShouldSelectProperty(propInfo.Name, propInfo.ExcludeFromDefaultRetrieval))
			{
				object propValue;
				if (IsMonitoredScopeRemovalKillSwitchActive)
				{
					proxyContext.BeginPerformanceMarker(propInfo.Name);
					propValue = serverStub.GetProperty(value, propInfo.Name, proxyContext);
					proxyContext.EndPerformanceMarker(propInfo.Name);
				}
				else
				{
					propValue = serverStub.GetProperty(value, propInfo.Name, proxyContext);
				}
				if (propValue == null && propInfo.PropertyODataType == ODataType.MultiValue && !serverStub.IgnoreNullPropertiesFromResponse && proxyContext.ServiceHost.IsFeatureEnabled(ClientServiceExpFeatureId.MultiValueNullToEmptyArray))
				{
					Type elementType = ExpressionUtility.GetElementType(propInfo.PropertyType);
					propValue = Array.CreateInstance(elementType, 0);
				}
				if (propInfo.RESTfulPropertyType != null)
				{
					propValue = Convert.ChangeType(propValue, propInfo.RESTfulPropertyType, CultureInfo.InvariantCulture);
				}
				ODataProperty val = new ODataProperty();
				val.Name = propInfo.Name;
				val.Value = ToODataValue(propValue, proxyContext, serverStub.IgnoreNullPropertiesFromResponse);
				ODataProperty item = val;
				if (!serverStub.IgnoreNullPropertiesFromResponse || item.Value != null)
				{
					yield return item;
				}
			}
		}
		if (includeExpandoField)
		{
			string[] fieldNames;
			if (IsMonitoredScopeRemovalKillSwitchActive)
			{
				proxyContext.BeginPerformanceMarker("_GetExpandoFieldNames");
				fieldNames = serverStub.GetExpandoFieldNames(value);
				proxyContext.EndPerformanceMarker("_GetExpandoFieldNames");
			}
			else
			{
				fieldNames = serverStub.GetExpandoFieldNames(value);
			}
			if (fieldNames != null)
			{
				bool checkedGetFieldValue = false;
				try
				{
					string[] array = fieldNames;
					foreach (string fieldName in array)
					{
						string normalizedPropertyName = fieldName;
						if (!serverStub.SkipExpandoPropertyNameNormalization)
						{
							normalizedPropertyName = ODataUtility.NormalizePropertyName(fieldName);
						}
						bool useNormalizedPropertyName = normalizedPropertyName != fieldName;
						if (!serverStub.HasProperty(fieldName) && (!useNormalizedPropertyName || !serverStub.HasProperty(normalizedPropertyName)) && (query.ShouldSelectProperty(fieldName) || (useNormalizedPropertyName && query.ShouldSelectProperty(normalizedPropertyName))))
						{
							if (!checkedGetFieldValue)
							{
								checkedGetFieldValue = true;
								serverStub.CheckBlockedMethod("GetFieldValue", proxyContext);
							}
							object fieldValue;
							if (IsMonitoredScopeRemovalKillSwitchActive)
							{
								proxyContext.BeginPerformanceMarker("Field " + fieldName);
								fieldValue = serverStub.GetExpandoFieldValue(value, fieldName);
								proxyContext.EndPerformanceMarker("Field " + fieldName);
							}
							else
							{
								fieldValue = serverStub.GetExpandoFieldValue(value, fieldName);
							}
							ODataProperty val2 = new ODataProperty();
							val2.Name = normalizedPropertyName;
							val2.Value = ToODataValue(fieldValue, proxyContext, serverStub.IgnoreNullPropertiesFromResponse);
							ODataProperty item2 = val2;
							if (!serverStub.IgnoreNullPropertiesFromResponse || item2.Value != null)
							{
								yield return item2;
							}
						}
					}
				}
				finally
				{
				}
			}
		}
		if (serverStub.CollectionChildItemType != null && value is IEnumerable collection)
		{
			IEnumerable enu = serverStub.EnumerateChildItems(collection, proxyContext);
			ODataProperty val3 = new ODataProperty();
			val3.Name = "Items";
			val3.Value = ToODataMultiValue(enu, serverStub.CollectionChildItemType, proxyContext);
			ODataProperty item3 = val3;
			if (!serverStub.IgnoreNullPropertiesFromResponse || item3.Value != null)
			{
				yield return item3;
			}
		}
	}

	internal static ODataComplexValue GetODataValue(object value, ValueTypeConverter valueTypeConverter, ProxyContext proxyContext)
	{
		return GetODataValue(value, valueTypeConverter, proxyContext, ignoreNullPropertiesFromResponse: false);
	}

	internal static ODataComplexValue GetODataValue(object value, ValueTypeConverter valueTypeConverter, ProxyContext proxyContext, bool ignoreNullPropertiesFromResponse)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ODataComplexValue val = new ODataComplexValue();
		val.Properties = GetODataProperties(value, valueTypeConverter, proxyContext, ignoreNullPropertiesFromResponse);
		val.TypeName = valueTypeConverter.TargetTypeScriptClientFullName;
		return val;
	}

	private static IEnumerable<ODataProperty> GetODataProperties(object value, ValueTypeConverter valueTypeConverter, ProxyContext proxyContext)
	{
		return GetODataProperties(value, valueTypeConverter, proxyContext, ignoreNullPropertiesFromResponse: false);
	}

	private static IEnumerable<ODataProperty> GetODataProperties(object value, ValueTypeConverter valueTypeConverter, ProxyContext proxyContext, bool ignoreNullPropertiesFromResponse)
	{
		ignoreNullPropertiesFromResponse |= valueTypeConverter.IgnoreNullPropertiesFromResponse;
		IEnumerable<PropertyInformation> propInfos = valueTypeConverter.GetAllPropertyInfos(proxyContext).Values;
		foreach (PropertyInformation propInfo in propInfos)
		{
			if (!(propInfo.PropertyType != null) || propInfo.PropertyType.Equals(typeof(Stream)))
			{
				continue;
			}
			object propValue = valueTypeConverter.GetProperty(value, propInfo.Name, proxyContext);
			if (propValue == null && propInfo.PropertyODataType == ODataType.MultiValue && !ignoreNullPropertiesFromResponse)
			{
				if (propInfo.PropertyType.GetConstructor(Type.EmptyTypes) != null)
				{
					propValue = Activator.CreateInstance(propInfo.PropertyType);
				}
				else
				{
					Type elementType = ExpressionUtility.GetElementType(propInfo.PropertyType);
					propValue = Array.CreateInstance(elementType, 0);
				}
			}
			if (propInfo.RESTfulPropertyType != null)
			{
				propValue = Convert.ChangeType(propValue, propInfo.RESTfulPropertyType, CultureInfo.InvariantCulture);
			}
			ODataProperty val = new ODataProperty();
			val.Name = propInfo.Name;
			val.Value = ToODataValue(propValue, proxyContext, ignoreNullPropertiesFromResponse);
			ODataProperty item = val;
			if (!ignoreNullPropertiesFromResponse || item.Value != null)
			{
				yield return item;
			}
		}
		if (valueTypeConverter.CollectionChildItemType != null && value is IEnumerable collection)
		{
			ODataCollectionValue multiValue = ToODataMultiValue(collection, valueTypeConverter.CollectionChildItemType, proxyContext);
			string propName = valueTypeConverter.ChildItemsName;
			if (propName == null)
			{
				propName = "Items";
			}
			ODataProperty val2 = new ODataProperty();
			val2.Name = propName;
			val2.Value = multiValue;
			ODataProperty item2 = val2;
			if (!ignoreNullPropertiesFromResponse || item2.Value != null)
			{
				yield return item2;
			}
		}
	}
}
