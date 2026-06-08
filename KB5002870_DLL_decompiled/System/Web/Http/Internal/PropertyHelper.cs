using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace System.Web.Http.Internal;

internal class PropertyHelper
{
	private delegate TValue ByRefFunc<TDeclaringType, TValue>(ref TDeclaringType arg);

	private static ConcurrentDictionary<Type, PropertyHelper[]> _reflectionCache = new ConcurrentDictionary<Type, PropertyHelper[]>();

	private Func<object, object> _valueGetter;

	private static readonly MethodInfo _callPropertyGetterOpenGenericMethod = typeof(PropertyHelper).GetMethod("CallPropertyGetter", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly MethodInfo _callPropertyGetterByReferenceOpenGenericMethod = typeof(PropertyHelper).GetMethod("CallPropertyGetterByReference", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly MethodInfo _callPropertySetterOpenGenericMethod = typeof(PropertyHelper).GetMethod("CallPropertySetter", BindingFlags.Static | BindingFlags.NonPublic);

	public virtual string Name { get; protected set; }

	public PropertyHelper(PropertyInfo property)
	{
		Name = property.Name;
		_valueGetter = MakeFastPropertyGetter(property);
	}

	public static Action<TDeclaringType, object> MakeFastPropertySetter<TDeclaringType>(PropertyInfo propertyInfo) where TDeclaringType : class
	{
		MethodInfo setMethod = propertyInfo.GetSetMethod();
		Type reflectedType = propertyInfo.ReflectedType;
		Type parameterType = setMethod.GetParameters()[0].ParameterType;
		Delegate firstArgument = setMethod.CreateDelegate(typeof(Action<, >).MakeGenericType(reflectedType, parameterType));
		MethodInfo method = _callPropertySetterOpenGenericMethod.MakeGenericMethod(reflectedType, parameterType);
		Delegate obj = Delegate.CreateDelegate(typeof(Action<TDeclaringType, object>), firstArgument, method);
		return (Action<TDeclaringType, object>)obj;
	}

	public object GetValue(object instance)
	{
		return _valueGetter(instance);
	}

	public static PropertyHelper[] GetProperties(object instance)
	{
		return GetProperties(instance, CreateInstance, _reflectionCache);
	}

	public static Func<object, object> MakeFastPropertyGetter(PropertyInfo propertyInfo)
	{
		MethodInfo getMethod = propertyInfo.GetGetMethod();
		Type reflectedType = getMethod.ReflectedType;
		Type returnType = getMethod.ReturnType;
		Delegate obj;
		if (reflectedType.IsValueType)
		{
			Delegate firstArgument = getMethod.CreateDelegate(typeof(ByRefFunc<, >).MakeGenericType(reflectedType, returnType));
			MethodInfo method = _callPropertyGetterByReferenceOpenGenericMethod.MakeGenericMethod(reflectedType, returnType);
			obj = Delegate.CreateDelegate(typeof(Func<object, object>), firstArgument, method);
		}
		else
		{
			Delegate firstArgument2 = getMethod.CreateDelegate(typeof(Func<, >).MakeGenericType(reflectedType, returnType));
			MethodInfo method2 = _callPropertyGetterOpenGenericMethod.MakeGenericMethod(reflectedType, returnType);
			obj = Delegate.CreateDelegate(typeof(Func<object, object>), firstArgument2, method2);
		}
		return (Func<object, object>)obj;
	}

	private static PropertyHelper CreateInstance(PropertyInfo property)
	{
		return new PropertyHelper(property);
	}

	private static object CallPropertyGetter<TDeclaringType, TValue>(Func<TDeclaringType, TValue> getter, object @this)
	{
		return getter((TDeclaringType)@this);
	}

	private static object CallPropertyGetterByReference<TDeclaringType, TValue>(ByRefFunc<TDeclaringType, TValue> getter, object @this)
	{
		TDeclaringType arg = (TDeclaringType)@this;
		return getter(ref arg);
	}

	private static void CallPropertySetter<TDeclaringType, TValue>(Action<TDeclaringType, TValue> setter, object @this, object value)
	{
		setter((TDeclaringType)@this, (TValue)value);
	}

	protected static PropertyHelper[] GetProperties(object instance, Func<PropertyInfo, PropertyHelper> createPropertyHelper, ConcurrentDictionary<Type, PropertyHelper[]> cache)
	{
		Type type = instance.GetType();
		if (!cache.TryGetValue(type, out var value))
		{
			IEnumerable<PropertyInfo> enumerable = from prop in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
				where prop.GetIndexParameters().Length == 0 && prop.GetMethod != null
				select prop;
			List<PropertyHelper> list = new List<PropertyHelper>();
			foreach (PropertyInfo item2 in enumerable)
			{
				PropertyHelper item = createPropertyHelper(item2);
				list.Add(item);
			}
			value = list.ToArray();
			cache.TryAdd(type, value);
		}
		return value;
	}
}
