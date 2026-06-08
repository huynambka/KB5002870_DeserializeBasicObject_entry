using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmToClrConverter
{
	private static class CastHelper
	{
		public static T CastToClrType<T>(object obj)
		{
			return (T)obj;
		}

		public static List<T> EnumerableToListOfT<T>(IEnumerable enumerable)
		{
			return enumerable.Cast<T>().ToList();
		}
	}

	private static readonly Type TypeICollectionOfT = typeof(ICollection<>);

	private static readonly Type TypeIListOfT = typeof(IList<>);

	private static readonly Type TypeListOfT = typeof(List<>);

	private static readonly Type TypeIEnumerableOfT = typeof(IEnumerable<>);

	private static readonly Type TypeNullableOfT = typeof(Nullable<>);

	private static readonly MethodInfo CastToClrTypeMethodInfo = PlatformHelper.GetMethod(typeof(CastHelper), "CastToClrType");

	private static readonly MethodInfo EnumerableToListOfTMethodInfo = PlatformHelper.GetMethod(typeof(CastHelper), "EnumerableToListOfT");

	private readonly Dictionary<IEdmStructuredValue, object> convertedObjects = new Dictionary<IEdmStructuredValue, object>();

	private readonly Dictionary<Type, MethodInfo> enumerableConverters = new Dictionary<Type, MethodInfo>();

	private readonly Dictionary<Type, MethodInfo> enumTypeConverters = new Dictionary<Type, MethodInfo>();

	private readonly TryCreateObjectInstance tryCreateObjectInstanceDelegate;

	private readonly TryGetClrPropertyInfo tryGetClrPropertyInfoDelegate;

	internal TryGetClrTypeName TryGetClrTypeNameDelegate { get; private set; }

	public EdmToClrConverter()
	{
	}

	public EdmToClrConverter(TryCreateObjectInstance tryCreateObjectInstanceDelegate)
	{
		EdmUtil.CheckArgumentNull(tryCreateObjectInstanceDelegate, "tryCreateObjectInstanceDelegate");
		this.tryCreateObjectInstanceDelegate = tryCreateObjectInstanceDelegate;
	}

	public EdmToClrConverter(TryCreateObjectInstance tryCreateObjectInstanceDelegate, TryGetClrPropertyInfo tryGetClrPropertyInfoDelegate, TryGetClrTypeName tryGetClrTypeNameDelegate)
	{
		this.tryCreateObjectInstanceDelegate = tryCreateObjectInstanceDelegate;
		this.tryGetClrPropertyInfoDelegate = tryGetClrPropertyInfoDelegate;
		TryGetClrTypeNameDelegate = tryGetClrTypeNameDelegate;
	}

	public T AsClrValue<T>(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		bool convertEnumValues = false;
		return (T)AsClrValue(edmValue, typeof(T), convertEnumValues);
	}

	public object AsClrValue(IEdmValue edmValue, Type clrType)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		EdmUtil.CheckArgumentNull(clrType, "clrType");
		bool convertEnumValues = true;
		return AsClrValue(edmValue, clrType, convertEnumValues);
	}

	public void RegisterConvertedObject(IEdmStructuredValue edmValue, object clrObject)
	{
		convertedObjects.Add(edmValue, clrObject);
	}

	internal static byte[] AsClrByteArray(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		if (edmValue is IEdmNullValue)
		{
			return null;
		}
		return ((IEdmBinaryValue)edmValue).Value;
	}

	internal static string AsClrString(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		if (edmValue is IEdmNullValue)
		{
			return null;
		}
		return ((IEdmStringValue)edmValue).Value;
	}

	internal static bool AsClrBoolean(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmBooleanValue)edmValue).Value;
	}

	internal static long AsClrInt64(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmIntegerValue)edmValue).Value;
	}

	internal static char AsClrChar(IEdmValue edmValue)
	{
		return (char)checked((ushort)AsClrInt64(edmValue));
	}

	internal static byte AsClrByte(IEdmValue edmValue)
	{
		return checked((byte)AsClrInt64(edmValue));
	}

	internal static short AsClrInt16(IEdmValue edmValue)
	{
		return checked((short)AsClrInt64(edmValue));
	}

	internal static int AsClrInt32(IEdmValue edmValue)
	{
		return checked((int)AsClrInt64(edmValue));
	}

	internal static double AsClrDouble(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmFloatingValue)edmValue).Value;
	}

	internal static float AsClrSingle(IEdmValue edmValue)
	{
		return (float)AsClrDouble(edmValue);
	}

	internal static TimeOfDay AsClrTimeOfDay(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmTimeOfDayValue)edmValue).Value;
	}

	internal static Date AsClrDate(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmDateValue)edmValue).Value;
	}

	internal static decimal AsClrDecimal(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmDecimalValue)edmValue).Value;
	}

	internal static TimeSpan AsClrDuration(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmDurationValue)edmValue).Value;
	}

	internal static Guid AsClrGuid(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmGuidValue)edmValue).Value;
	}

	internal static DateTimeOffset AsClrDateTimeOffset(IEdmValue edmValue)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		return ((IEdmDateTimeOffsetValue)edmValue).Value;
	}

	private static bool TryConvertAsNonGuidPrimitiveType(Type clrType, IEdmValue edmValue, out object clrValue)
	{
		if ((object)clrType == typeof(bool))
		{
			clrValue = AsClrBoolean(edmValue);
			return true;
		}
		if ((object)clrType == typeof(char))
		{
			clrValue = AsClrChar(edmValue);
			return true;
		}
		checked
		{
			if ((object)clrType == typeof(sbyte))
			{
				clrValue = (sbyte)AsClrInt64(edmValue);
				return true;
			}
			if ((object)clrType == typeof(byte))
			{
				clrValue = AsClrByte(edmValue);
				return true;
			}
			if ((object)clrType == typeof(short))
			{
				clrValue = AsClrInt16(edmValue);
				return true;
			}
			if ((object)clrType == typeof(ushort))
			{
				clrValue = (ushort)AsClrInt64(edmValue);
				return true;
			}
			if ((object)clrType == typeof(int))
			{
				clrValue = AsClrInt32(edmValue);
				return true;
			}
			if ((object)clrType == typeof(uint))
			{
				clrValue = (uint)AsClrInt64(edmValue);
				return true;
			}
			if ((object)clrType == typeof(long))
			{
				clrValue = AsClrInt64(edmValue);
				return true;
			}
			if ((object)clrType == typeof(ulong))
			{
				clrValue = (ulong)AsClrInt64(edmValue);
				return true;
			}
			if ((object)clrType == typeof(float))
			{
				clrValue = AsClrSingle(edmValue);
				return true;
			}
			if ((object)clrType == typeof(double))
			{
				clrValue = AsClrDouble(edmValue);
				return true;
			}
			if ((object)clrType == typeof(decimal))
			{
				clrValue = AsClrDecimal(edmValue);
				return true;
			}
			if ((object)clrType == typeof(string))
			{
				clrValue = AsClrString(edmValue);
				return true;
			}
			clrValue = null;
			return false;
		}
	}

	private static MethodInfo FindICollectionOfElementTypeAddMethod(Type collectionType, Type elementType)
	{
		Type type = typeof(ICollection<>).MakeGenericType(elementType);
		return PlatformHelper.GetMethod(type, "Add");
	}

	private PropertyInfo FindProperty(Type clrObjectType, string propertyName)
	{
		if (tryGetClrPropertyInfoDelegate != null)
		{
			PropertyInfo propertyInfo = null;
			if (tryGetClrPropertyInfoDelegate(clrObjectType, propertyName, out propertyInfo))
			{
				return propertyInfo;
			}
			return null;
		}
		List<PropertyInfo> list = (from p in PlatformHelper.GetProperties(clrObjectType)
			where p.Name == propertyName
			select p).ToList();
		switch (list.Count)
		{
		case 0:
			return null;
		case 1:
			return list[0];
		default:
		{
			PropertyInfo propertyInfo2 = list[0];
			for (int num = 1; num < list.Count; num++)
			{
				PropertyInfo propertyInfo3 = list[num];
				if (PlatformHelper.IsAssignableFrom(propertyInfo2.DeclaringType, propertyInfo3.DeclaringType))
				{
					propertyInfo2 = propertyInfo3;
				}
			}
			return propertyInfo2;
		}
		}
	}

	private static string GetEdmValueInterfaceName(IEdmValue edmValue)
	{
		Type type = typeof(IEdmValue);
		foreach (Type item in from i in PlatformHelper.GetInterfaces(edmValue.GetType())
			orderby i.FullName
			select i)
		{
			if (PlatformHelper.IsAssignableFrom(type, item) && (object)type != item)
			{
				type = item;
			}
		}
		return type.Name;
	}

	private static bool IsBuiltInOrEnumType(Type type)
	{
		if (!type.IsPrimitive() && (object)type != typeof(string) && (object)type != typeof(decimal))
		{
			return type.IsEnum();
		}
		return true;
	}

	private object AsClrValue(IEdmValue edmValue, Type clrType, bool convertEnumValues)
	{
		if (!IsBuiltInOrEnumType(clrType))
		{
			if (clrType.IsGenericType() && (object)clrType.GetGenericTypeDefinition() == TypeNullableOfT)
			{
				if (edmValue is IEdmNullValue)
				{
					return null;
				}
				return AsClrValue(edmValue, PlatformHelper.GetGenericArguments(clrType).Single());
			}
			if ((object)clrType == typeof(Guid))
			{
				return AsClrGuid(edmValue);
			}
			if ((object)clrType == typeof(Date))
			{
				return AsClrDate(edmValue);
			}
			if ((object)clrType == typeof(DateTimeOffset))
			{
				return AsClrDateTimeOffset(edmValue);
			}
			if ((object)clrType == typeof(TimeOfDay))
			{
				return AsClrTimeOfDay(edmValue);
			}
			if ((object)clrType == typeof(TimeSpan))
			{
				return AsClrDuration(edmValue);
			}
			if ((object)clrType == typeof(byte[]))
			{
				return AsClrByteArray(edmValue);
			}
			if (clrType.IsGenericType() && clrType.IsInterface() && ((object)clrType.GetGenericTypeDefinition() == TypeICollectionOfT || (object)clrType.GetGenericTypeDefinition() == TypeIListOfT || (object)clrType.GetGenericTypeDefinition() == TypeIEnumerableOfT))
			{
				return AsListOfT(edmValue, clrType);
			}
			return AsClrObject(edmValue, clrType);
		}
		if (clrType.IsEnum())
		{
			Type underlyingType = Enum.GetUnderlyingType(clrType);
			IEdmEnumValue edmEnumValue = edmValue as IEdmEnumValue;
			object clrValue = null;
			if (edmEnumValue != null)
			{
				if (edmEnumValue.Value is EdmEnumMemberValue edmEnumMemberValue && !TryConvertEnumType(underlyingType, edmEnumMemberValue.Value, out clrValue))
				{
					throw new InvalidCastException(Strings.EdmToClr_UnsupportedType(underlyingType));
				}
			}
			else if (!TryConvertAsNonGuidPrimitiveType(underlyingType, edmValue, out clrValue))
			{
				throw new InvalidCastException(Strings.EdmToClr_UnsupportedType(underlyingType));
			}
			if (!convertEnumValues)
			{
				return clrValue;
			}
			return GetEnumValue(clrValue, clrType);
		}
		object clrValue2 = null;
		if (!TryConvertAsNonGuidPrimitiveType(clrType, edmValue, out clrValue2))
		{
			throw new InvalidCastException(Strings.EdmToClr_UnsupportedType(clrType));
		}
		return clrValue2;
	}

	private static bool TryConvertEnumType(Type type, long enumValue, out object clrValue)
	{
		if ((object)type == typeof(sbyte))
		{
			clrValue = (sbyte)enumValue;
			return true;
		}
		if ((object)type == typeof(byte))
		{
			clrValue = (byte)enumValue;
			return true;
		}
		if ((object)type == typeof(short))
		{
			clrValue = (short)enumValue;
			return true;
		}
		if ((object)type == typeof(ushort))
		{
			clrValue = (ushort)enumValue;
			return true;
		}
		if ((object)type == typeof(int))
		{
			clrValue = (int)enumValue;
			return true;
		}
		if ((object)type == typeof(uint))
		{
			clrValue = (uint)enumValue;
			return true;
		}
		if ((object)type == typeof(long))
		{
			clrValue = enumValue;
			return true;
		}
		clrValue = null;
		return false;
	}

	private object AsListOfT(IEdmValue edmValue, Type clrType)
	{
		if (edmValue is IEdmNullValue)
		{
			return null;
		}
		Type type = PlatformHelper.GetGenericArguments(clrType).Single();
		if (!enumerableConverters.TryGetValue(type, out var value))
		{
			value = EnumerableToListOfTMethodInfo.MakeGenericMethod(type);
			enumerableConverters.Add(type, value);
		}
		try
		{
			return value.Invoke(null, new object[1] { AsIEnumerable(edmValue, type) });
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException != null && ex.InnerException is InvalidCastException)
			{
				throw ex.InnerException;
			}
			throw;
		}
	}

	private object GetEnumValue(object clrValue, Type clrType)
	{
		if (!enumTypeConverters.TryGetValue(clrType, out var value))
		{
			value = CastToClrTypeMethodInfo.MakeGenericMethod(clrType);
			enumTypeConverters.Add(clrType, value);
		}
		try
		{
			return value.Invoke(null, new object[1] { clrValue });
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException != null && ex.InnerException is InvalidCastException)
			{
				throw ex.InnerException;
			}
			throw;
		}
	}

	private object AsClrObject(IEdmValue edmValue, Type clrObjectType)
	{
		EdmUtil.CheckArgumentNull(edmValue, "edmValue");
		EdmUtil.CheckArgumentNull(clrObjectType, "clrObjectType");
		if (edmValue is IEdmNullValue)
		{
			return null;
		}
		if (!(edmValue is IEdmStructuredValue edmStructuredValue))
		{
			if (edmValue is IEdmCollectionValue)
			{
				throw new InvalidCastException(Strings.EdmToClr_CannotConvertEdmCollectionValueToClrType(clrObjectType.FullName));
			}
			throw new InvalidCastException(Strings.EdmToClr_CannotConvertEdmValueToClrType(GetEdmValueInterfaceName(edmValue), clrObjectType.FullName));
		}
		if (convertedObjects.TryGetValue(edmStructuredValue, out var value))
		{
			return value;
		}
		if (!clrObjectType.IsClass())
		{
			throw new InvalidCastException(Strings.EdmToClr_StructuredValueMappedToNonClass);
		}
		if (tryCreateObjectInstanceDelegate != null && tryCreateObjectInstanceDelegate(edmStructuredValue, clrObjectType, this, out value, out var objectInstanceInitialized))
		{
			if (value != null)
			{
				Type type = value.GetType();
				if (!PlatformHelper.IsAssignableFrom(clrObjectType, type))
				{
					throw new InvalidCastException(Strings.EdmToClr_TryCreateObjectInstanceReturnedWrongObject(type.FullName, clrObjectType.FullName));
				}
				clrObjectType = type;
			}
		}
		else
		{
			value = Activator.CreateInstance(clrObjectType);
			objectInstanceInitialized = false;
		}
		convertedObjects[edmStructuredValue] = value;
		if (!objectInstanceInitialized && value != null)
		{
			PopulateObjectProperties(edmStructuredValue, value, clrObjectType);
		}
		return value;
	}

	private void PopulateObjectProperties(IEdmStructuredValue edmValue, object clrObject, Type clrObjectType)
	{
		HashSetInternal<string> hashSetInternal = new HashSetInternal<string>();
		foreach (IEdmPropertyValue propertyValue in edmValue.PropertyValues)
		{
			PropertyInfo propertyInfo = FindProperty(clrObjectType, propertyValue.Name);
			if ((object)propertyInfo != null)
			{
				if (hashSetInternal.Contains(propertyValue.Name))
				{
					throw new InvalidCastException(Strings.EdmToClr_StructuredPropertyDuplicateValue(propertyValue.Name));
				}
				if (!TrySetCollectionProperty(propertyInfo, clrObject, propertyValue))
				{
					object value = AsClrValue(propertyValue.Value, propertyInfo.PropertyType);
					propertyInfo.SetValue(clrObject, value, null);
				}
				hashSetInternal.Add(propertyValue.Name);
			}
		}
	}

	private bool TrySetCollectionProperty(PropertyInfo clrProperty, object clrObject, IEdmPropertyValue propertyValue)
	{
		if (propertyValue.Value is IEdmNullValue)
		{
			return false;
		}
		Type propertyType = clrProperty.PropertyType;
		if (propertyType.IsGenericType())
		{
			Type genericTypeDefinition = propertyType.GetGenericTypeDefinition();
			bool flag = (object)genericTypeDefinition == TypeIEnumerableOfT;
			IEnumerable<Type> interfaces = PlatformHelper.GetInterfaces(propertyType);
			if (flag || interfaces.Any((Type t) => (object)t.GetGenericTypeDefinition() == TypeIEnumerableOfT))
			{
				object obj = clrProperty.GetValue(clrObject, null);
				Type type = PlatformHelper.GetGenericArguments(propertyType).Single();
				Type type2;
				if (obj == null)
				{
					type2 = TypeListOfT.MakeGenericType(type);
					obj = Activator.CreateInstance(type2);
					clrProperty.SetValue(clrObject, obj, null);
				}
				else
				{
					if (flag)
					{
						throw new InvalidCastException(Strings.EdmToClr_IEnumerableOfTPropertyAlreadyHasValue(clrProperty.Name, clrProperty.DeclaringType.FullName));
					}
					type2 = obj.GetType();
				}
				MethodInfo methodInfo = FindICollectionOfElementTypeAddMethod(type2, type);
				foreach (object item in AsIEnumerable(propertyValue.Value, type))
				{
					try
					{
						methodInfo.Invoke(obj, new object[1] { item });
					}
					catch (TargetInvocationException ex)
					{
						if (ex.InnerException != null && ex.InnerException is InvalidCastException)
						{
							throw ex.InnerException;
						}
						throw;
					}
				}
				return true;
			}
		}
		return false;
	}

	private IEnumerable AsIEnumerable(IEdmValue edmValue, Type elementType)
	{
		foreach (IEdmDelayedValue element in ((IEdmCollectionValue)edmValue).Elements)
		{
			if (element.Value != null || (elementType.IsGenericType() && (object)elementType.GetGenericTypeDefinition() == TypeNullableOfT))
			{
				yield return AsClrValue(element.Value, elementType);
			}
		}
	}
}
