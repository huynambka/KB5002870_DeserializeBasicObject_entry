using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Engine;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class SerializationHelperSelector
{
	private static Dictionary<Type, ISerializationHelper> s_typeHelperMap;

	private static ISerializationHelper s_nullHelper;

	private static short s_helperId;

	private static Dictionary<short, ISerializationHelper> s_helperMap = InitializeHelperMaps();

	internal static ISerializationHelper GetHelperForType(Type type)
	{
		if (!s_typeHelperMap.TryGetValue(type, out var value))
		{
			if (typeof(ICustomSerializable).IsAssignableFrom(type))
			{
				s_typeHelperMap.TryGetValue(typeof(CustomSerializableSerializationHelperStub), out value);
			}
			if (value == null)
			{
				ULS.ShipAssertTag(1701929264u, ULSCat.msoulscat_ACCSRV14_Query, false, "SerializationHelperSelector.GetHelperForType: Serialization helper for type '{0}' not found. The stream has an unrecognized format.", type.Name);
				throw new QueryException(AccessServerMessageId.QueryException_InvalidCompiledQueryFormat);
			}
		}
		return value;
	}

	internal static ISerializationHelper GetHelperForObject(object graph)
	{
		if (graph == null)
		{
			return s_nullHelper;
		}
		return GetHelperForType(graph.GetType());
	}

	internal static ISerializationHelper GetHelperForHelperId(short helperId)
	{
		if (!s_helperMap.TryGetValue(helperId, out var value))
		{
			ULS.ShipAssertTag(1701929265u, ULSCat.msoulscat_ACCSRV14_Query, false, "SerializationHelperSelector.GetHelperForHelperId: Serialization helper for helper ID '{0}' not found. The stream has an unrecognized format.", helperId);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidCompiledQueryFormat);
		}
		return value;
	}

	private static bool RegisterTypeHelper(Dictionary<short, ISerializationHelper> helperMap, Dictionary<Type, ISerializationHelper> typeHelperMap, ISerializationHelper helper)
	{
		return RegisterTypeHelper(helperMap, typeHelperMap, helper, ++s_helperId);
	}

	private static bool RegisterTypeHelper(Dictionary<short, ISerializationHelper> helperMap, Dictionary<Type, ISerializationHelper> typeHelperMap, ISerializationHelper helper, short helperId)
	{
		if (helper == null)
		{
			throw new ArgumentNullException("helper");
		}
		if (helperMap.ContainsKey(helperId))
		{
			ISerializationHelper serializationHelper = helperMap[helperId];
			throw new ArgumentException(serializationHelper.ObjectType.ToString() + " is already registered.");
		}
		if (!typeHelperMap.ContainsKey(helper.ObjectType))
		{
			helper.HelperId = helperId;
			typeHelperMap.Add(helper.ObjectType, helper);
			helperMap.Add(helper.HelperId, helper);
			return true;
		}
		return false;
	}

	private static Dictionary<short, ISerializationHelper> InitializeHelperMaps()
	{
		Dictionary<Type, ISerializationHelper> typeHelperMap = new Dictionary<Type, ISerializationHelper>();
		Dictionary<short, ISerializationHelper> dictionary = new Dictionary<short, ISerializationHelper>();
		s_helperId = short.MinValue;
		NullSerializationHelper helper = new NullSerializationHelper();
		RegisterTypeHelper(dictionary, typeHelperMap, helper);
		RegisterTypeHelper(dictionary, typeHelperMap, new CustomSerializableSerializationHelperStub());
		RegisterTypeHelper(dictionary, typeHelperMap, new BooleanSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new ByteSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new CharSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new SingleSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new DoubleSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new DecimalSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new Int16SerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new Int32SerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new Int64SerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new StringSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new DateTimeSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new GuidSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new SByteSerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new UInt16SerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new UInt32SerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new UInt64SerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new ObjectArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new BooleanArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new ByteArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new CharArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new SingleArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new DoubleArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new DecimalArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new Int16ArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new Int32ArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new Int64ArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new StringArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new DateTimeArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new GuidArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new SByteArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new UInt16ArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new UInt32ArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new UInt64ArraySerializationHelper());
		RegisterTypeHelper(dictionary, typeHelperMap, new ArraySerializationHelper(typeof(Array)));
		RegisterTypeHelper(dictionary, typeHelperMap, new ArraySerializationHelper(typeof(QueryObjectParameter[])));
		RegisterTypeHelper(dictionary, typeHelperMap, new ArraySerializationHelper(typeof(FetchOperator.SourceFieldDescription[])));
		RegisterTypeHelper(dictionary, typeHelperMap, new ArraySerializationHelper(typeof(FetchOperator.UnprojectedSourceFieldDescription[])));
		RegisterTypeHelper(dictionary, typeHelperMap, new ArraySerializationHelper(typeof(SchemaField[])));
		RegisterTypeHelper(dictionary, typeHelperMap, new IListSerializationHelper(typeof(ArrayList)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IListSerializationHelper(typeof(List<ProjectOperator.OutputField>)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IListSerializationHelper(typeof(List<SortOperator.SortSpecification>)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IListSerializationHelper(typeof(List<ExtendOperator.NamedExpression>)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IListSerializationHelper(typeof(List<QueryExpression>)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IListSerializationHelper(typeof(List<string>)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IDictionarySerializationHelper(typeof(Hashtable)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IDictionarySerializationHelper(typeof(SortedList)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IDictionarySerializationHelper(typeof(OrderedDictionary)));
		RegisterTypeHelper(dictionary, typeHelperMap, new IDictionarySerializationHelper(typeof(Dictionary<string, QueryObjectParameter>)));
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<bool>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<byte>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<char>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<float>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<double>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<decimal>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<short>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<int>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<long>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<DateTime>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<Guid>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<sbyte>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<ushort>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<uint>());
		RegisterTypeHelper(dictionary, typeHelperMap, new NullableArraySerializationHelper<ulong>());
		s_nullHelper = helper;
		s_typeHelperMap = typeHelperMap;
		s_helperMap = dictionary;
		return dictionary;
	}
}
