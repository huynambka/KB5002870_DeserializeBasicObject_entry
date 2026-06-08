using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.SharePoint.Client.Rest;

internal static class EdmTypeUtility
{
	private static Dictionary<Type, IEdmPrimitiveTypeReference> s_EdmPrimitiveTypeReferenceMap;

	private static Dictionary<Type, IEdmPrimitiveTypeReference> s_NullableEdmPrimitiveTypeReferenceMap;

	private static Dictionary<string, Type> s_EdmPrimitiveTypeNameToTypeMap;

	private static Dictionary<string, IEdmPrimitiveTypeReference> s_EdmPrimitiveTypeNameToTypeReferenceMap;

	private static Dictionary<Type, IEdmPrimitiveTypeReference> EdmPrimitiveTypeReferenceMap
	{
		get
		{
			Dictionary<Type, IEdmPrimitiveTypeReference> dictionary = s_EdmPrimitiveTypeReferenceMap;
			if (dictionary == null)
			{
				dictionary = new Dictionary<Type, IEdmPrimitiveTypeReference>();
				dictionary[typeof(bool)] = EdmCoreModel.Instance.GetBoolean(false);
				dictionary[typeof(byte)] = EdmCoreModel.Instance.GetByte(false);
				dictionary[typeof(sbyte)] = EdmCoreModel.Instance.GetSByte(false);
				dictionary[typeof(short)] = EdmCoreModel.Instance.GetInt16(false);
				dictionary[typeof(ushort)] = EdmCoreModel.Instance.GetInt32(false);
				dictionary[typeof(int)] = EdmCoreModel.Instance.GetInt32(false);
				dictionary[typeof(uint)] = EdmCoreModel.Instance.GetInt64(false);
				dictionary[typeof(long)] = EdmCoreModel.Instance.GetInt64(false);
				dictionary[typeof(ulong)] = EdmCoreModel.Instance.GetInt64(false);
				dictionary[typeof(float)] = EdmCoreModel.Instance.GetSingle(false);
				dictionary[typeof(double)] = EdmCoreModel.Instance.GetDouble(false);
				dictionary[typeof(DateTime)] = EdmCoreModel.Instance.GetPrimitive((EdmPrimitiveTypeKind)4, false);
				dictionary[typeof(TimeSpan)] = EdmCoreModel.Instance.GetPrimitive((EdmPrimitiveTypeKind)16, false);
				dictionary[typeof(Guid)] = EdmCoreModel.Instance.GetGuid(false);
				dictionary[typeof(decimal)] = (IEdmPrimitiveTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false);
				dictionary[typeof(byte[])] = (IEdmPrimitiveTypeReference)(object)EdmCoreModel.Instance.GetBinary(true);
				dictionary[typeof(char)] = (IEdmPrimitiveTypeReference)(object)EdmCoreModel.Instance.GetString(false);
				dictionary[typeof(string)] = (IEdmPrimitiveTypeReference)(object)EdmCoreModel.Instance.GetString(true);
				dictionary[typeof(Uri)] = (IEdmPrimitiveTypeReference)(object)EdmCoreModel.Instance.GetString(true);
				dictionary[typeof(Stream)] = EdmCoreModel.Instance.GetStream(true);
				s_EdmPrimitiveTypeReferenceMap = dictionary;
			}
			return dictionary;
		}
	}

	private static Dictionary<Type, IEdmPrimitiveTypeReference> NullableEdmPrimitiveTypeReferenceMap
	{
		get
		{
			Dictionary<Type, IEdmPrimitiveTypeReference> dictionary = s_NullableEdmPrimitiveTypeReferenceMap;
			if (dictionary == null)
			{
				dictionary = new Dictionary<Type, IEdmPrimitiveTypeReference>();
				dictionary[typeof(bool?)] = EdmCoreModel.Instance.GetBoolean(true);
				dictionary[typeof(byte?)] = EdmCoreModel.Instance.GetByte(true);
				dictionary[typeof(sbyte?)] = EdmCoreModel.Instance.GetSByte(true);
				dictionary[typeof(short?)] = EdmCoreModel.Instance.GetInt16(true);
				dictionary[typeof(ushort?)] = EdmCoreModel.Instance.GetInt32(true);
				dictionary[typeof(int?)] = EdmCoreModel.Instance.GetInt32(true);
				dictionary[typeof(uint?)] = EdmCoreModel.Instance.GetInt64(true);
				dictionary[typeof(long?)] = EdmCoreModel.Instance.GetInt64(true);
				dictionary[typeof(ulong?)] = EdmCoreModel.Instance.GetInt64(true);
				dictionary[typeof(float?)] = EdmCoreModel.Instance.GetSingle(true);
				dictionary[typeof(double?)] = EdmCoreModel.Instance.GetDouble(true);
				dictionary[typeof(DateTime?)] = EdmCoreModel.Instance.GetPrimitive((EdmPrimitiveTypeKind)4, true);
				dictionary[typeof(TimeSpan?)] = EdmCoreModel.Instance.GetPrimitive((EdmPrimitiveTypeKind)16, true);
				dictionary[typeof(Guid?)] = EdmCoreModel.Instance.GetGuid(true);
				dictionary[typeof(decimal?)] = (IEdmPrimitiveTypeReference)(object)EdmCoreModel.Instance.GetDecimal(true);
				dictionary[typeof(char?)] = (IEdmPrimitiveTypeReference)(object)EdmCoreModel.Instance.GetString(true);
				s_NullableEdmPrimitiveTypeReferenceMap = dictionary;
			}
			return dictionary;
		}
	}

	private static Dictionary<string, Type> EdmPrimitiveTypeNameToTypeMap
	{
		get
		{
			Dictionary<string, Type> dictionary = s_EdmPrimitiveTypeNameToTypeMap;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, Type>();
				foreach (KeyValuePair<Type, IEdmPrimitiveTypeReference> item in EdmPrimitiveTypeReferenceMap)
				{
					if (item.Key != typeof(Uri))
					{
						dictionary[ExtensionMethods.FullName((IEdmTypeReference)(object)item.Value)] = item.Key;
					}
				}
				s_EdmPrimitiveTypeNameToTypeMap = dictionary;
			}
			return dictionary;
		}
	}

	private static Dictionary<string, IEdmPrimitiveTypeReference> EdmPrimitiveTypeNameToTypeReferenceMap
	{
		get
		{
			Dictionary<string, IEdmPrimitiveTypeReference> dictionary = s_EdmPrimitiveTypeNameToTypeReferenceMap;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, IEdmPrimitiveTypeReference>();
				foreach (KeyValuePair<Type, IEdmPrimitiveTypeReference> item in EdmPrimitiveTypeReferenceMap)
				{
					dictionary[ExtensionMethods.FullName((IEdmTypeReference)(object)item.Value)] = item.Value;
				}
				s_EdmPrimitiveTypeNameToTypeReferenceMap = dictionary;
			}
			return dictionary;
		}
	}

	internal static IEdmPrimitiveTypeReference GetEdmPrimitiveTypeReference(Type type)
	{
		if (TryGetEdmPrimitiveTypeReference(type, out var primitiveTypeReference))
		{
			return primitiveTypeReference;
		}
		throw new ArgumentException("Cannot find type");
	}

	internal static bool TryGetEdmPrimitiveTypeReference(Type type, out IEdmPrimitiveTypeReference primitiveTypeReference)
	{
		if (type.IsEnum)
		{
			type = type.GetEnumUnderlyingType();
		}
		if (EdmPrimitiveTypeReferenceMap.TryGetValue(type, out primitiveTypeReference))
		{
			return true;
		}
		if (NullableEdmPrimitiveTypeReferenceMap.TryGetValue(type, out primitiveTypeReference))
		{
			return true;
		}
		primitiveTypeReference = null;
		return false;
	}

	internal static bool TryGetEdmPrimitiveTypeReference(string typeName, out IEdmPrimitiveTypeReference primitiveTypeReference)
	{
		if (EdmPrimitiveTypeNameToTypeReferenceMap.TryGetValue(typeName, out primitiveTypeReference))
		{
			return true;
		}
		primitiveTypeReference = null;
		return false;
	}

	internal static bool TryGetTypeFromEdmPrimitiveTypeName(string typeName, out Type type)
	{
		return EdmPrimitiveTypeNameToTypeMap.TryGetValue(typeName, out type);
	}
}
