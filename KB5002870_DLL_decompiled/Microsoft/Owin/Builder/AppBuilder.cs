using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Owin.Infrastructure;
using Owin;

namespace Microsoft.Owin.Builder;

public class AppBuilder : IAppBuilder
{
	private static readonly Func<IDictionary<string, object>, Task> NotFound = new NotFound().Invoke;

	private readonly IList<Tuple<Type, Delegate, object[]>> _middleware;

	private readonly IDictionary<Tuple<Type, Type>, Delegate> _conversions;

	private readonly IDictionary<string, object> _properties;

	public IDictionary<string, object> Properties => _properties;

	public AppBuilder()
	{
		_properties = new Dictionary<string, object>();
		_conversions = new Dictionary<Tuple<Type, Type>, Delegate>();
		_middleware = new List<Tuple<Type, Delegate, object[]>>();
		_properties["builder.AddSignatureConversion"] = new Action<Delegate>(AddSignatureConversion);
		_properties["builder.DefaultApp"] = NotFound;
		SignatureConversions.AddConversions((IAppBuilder)(object)this);
	}

	internal AppBuilder(IDictionary<Tuple<Type, Type>, Delegate> conversions, IDictionary<string, object> properties)
	{
		_properties = properties;
		_conversions = conversions;
		_middleware = new List<Tuple<Type, Delegate, object[]>>();
	}

	public IAppBuilder Use(object middleware, params object[] args)
	{
		_middleware.Add(ToMiddlewareFactory(middleware, args));
		return (IAppBuilder)(object)this;
	}

	public IAppBuilder New()
	{
		return (IAppBuilder)(object)new AppBuilder(_conversions, _properties);
	}

	public object Build(Type returnType)
	{
		return BuildInternal(returnType);
	}

	private void AddSignatureConversion(Delegate conversion)
	{
		if ((object)conversion == null)
		{
			throw new ArgumentNullException("conversion");
		}
		Type parameterType = GetParameterType(conversion);
		if (parameterType == null)
		{
			throw new ArgumentException(Resources.Exception_ConversionTakesOneParameter, "conversion");
		}
		Tuple<Type, Type> key = Tuple.Create(conversion.Method.ReturnType, parameterType);
		_conversions[key] = conversion;
	}

	private static Type GetParameterType(Delegate function)
	{
		ParameterInfo[] parameters = function.Method.GetParameters();
		if (parameters.Length < 1)
		{
			return null;
		}
		return parameters[0].ParameterType;
	}

	private object BuildInternal(Type signature)
	{
		if (!_properties.TryGetValue("builder.DefaultApp", out var value))
		{
			value = NotFound;
		}
		foreach (Tuple<Type, Delegate, object[]> item4 in _middleware.Reverse())
		{
			Type item = item4.Item1;
			Delegate item2 = item4.Item2;
			object[] item3 = item4.Item3;
			value = Convert(item, value);
			object[] args = new object[1] { value }.Concat(item3).ToArray();
			value = item2.DynamicInvoke(args);
			value = Convert(item, value);
		}
		return Convert(signature, value);
	}

	private object Convert(Type signature, object app)
	{
		if (app == null)
		{
			return null;
		}
		object obj = ConvertOneHop(signature, app);
		if (obj != null)
		{
			return obj;
		}
		object obj2 = ConvertMultiHop(signature, app);
		if (obj2 != null)
		{
			return obj2;
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_NoConversionExists, new object[2]
		{
			app.GetType(),
			signature
		}), "signature");
	}

	private object ConvertMultiHop(Type signature, object app)
	{
		foreach (KeyValuePair<Tuple<Type, Type>, Delegate> conversion in _conversions)
		{
			object obj = ConvertOneHop(conversion.Key.Item2, app);
			if (obj == null)
			{
				continue;
			}
			object obj2 = conversion.Value.DynamicInvoke(obj);
			if (obj2 != null)
			{
				object obj3 = ConvertOneHop(signature, obj2);
				if (obj3 != null)
				{
					return obj3;
				}
			}
		}
		return null;
	}

	private object ConvertOneHop(Type signature, object app)
	{
		if (signature.IsInstanceOfType(app))
		{
			return app;
		}
		if (typeof(Delegate).IsAssignableFrom(signature))
		{
			Delegate obj = ToMemberDelegate(signature, app);
			if ((object)obj != null)
			{
				return obj;
			}
		}
		foreach (KeyValuePair<Tuple<Type, Type>, Delegate> conversion in _conversions)
		{
			Type item = conversion.Key.Item1;
			Type item2 = conversion.Key.Item2;
			if (item2.IsInstanceOfType(app) && signature.IsAssignableFrom(item))
			{
				return conversion.Value.DynamicInvoke(app);
			}
		}
		return null;
	}

	private static Delegate ToMemberDelegate(Type signature, object app)
	{
		MethodInfo method = signature.GetMethod("Invoke");
		ParameterInfo[] parameters = method.GetParameters();
		MethodInfo[] methods = app.GetType().GetMethods();
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			if (!(methodInfo.Name != "Invoke"))
			{
				ParameterInfo[] parameters2 = methodInfo.GetParameters();
				if (parameters2.Length == parameters.Length && !parameters2.Zip(parameters, (ParameterInfo methodParameter, ParameterInfo signatureParameter) => methodParameter.ParameterType.IsAssignableFrom(signatureParameter.ParameterType)).Any((bool compatible) => !compatible) && method.ReturnType.IsAssignableFrom(methodInfo.ReturnType))
				{
					return Delegate.CreateDelegate(signature, app, methodInfo);
				}
			}
		}
		return null;
	}

	private static Tuple<Type, Delegate, object[]> ToMiddlewareFactory(object middlewareObject, object[] args)
	{
		if (middlewareObject == null)
		{
			throw new ArgumentNullException("middlewareObject");
		}
		Delegate middlewareDelegate = middlewareObject as Delegate;
		if ((object)middlewareDelegate != null)
		{
			return Tuple.Create(GetParameterType(middlewareDelegate), middlewareDelegate, args);
		}
		Tuple<Type, Delegate, object[]> tuple = ToInstanceMiddlewareFactory(middlewareObject, args);
		if (tuple != null)
		{
			return tuple;
		}
		tuple = ToGeneratorMiddlewareFactory(middlewareObject, args);
		if (tuple != null)
		{
			return tuple;
		}
		if (middlewareObject is Type)
		{
			return ToConstructorMiddlewareFactory(middlewareObject, args, ref middlewareDelegate);
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_MiddlewareNotSupported, new object[1] { middlewareObject.GetType().FullName }));
	}

	private static Tuple<Type, Delegate, object[]> ToInstanceMiddlewareFactory(object middlewareObject, object[] args)
	{
		MethodInfo[] methods = middlewareObject.GetType().GetMethods();
		MethodInfo[] array = methods;
		foreach (MethodInfo method in array)
		{
			if (method.Name != "Initialize")
			{
				continue;
			}
			ParameterInfo[] parameters = method.GetParameters();
			Type[] array2 = parameters.Select((ParameterInfo p) => p.ParameterType).ToArray();
			if (array2.Length == args.Length + 1 && array2.Skip(1).Zip(args, TestArgForParameter).All((bool x) => x))
			{
				Func<object, object> item = delegate(object app)
				{
					object[] parameters2 = new object[1] { app }.Concat(args).ToArray();
					method.Invoke(middlewareObject, parameters2);
					return middlewareObject;
				};
				return Tuple.Create(parameters[0].ParameterType, (Delegate)item, new object[0]);
			}
		}
		return null;
	}

	private static Tuple<Type, Delegate, object[]> ToGeneratorMiddlewareFactory(object middlewareObject, object[] args)
	{
		MethodInfo[] methods = middlewareObject.GetType().GetMethods();
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			if (!(methodInfo.Name != "Invoke"))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				Type[] array2 = parameters.Select((ParameterInfo p) => p.ParameterType).ToArray();
				if (array2.Length == args.Length + 1 && array2.Skip(1).Zip(args, TestArgForParameter).All((bool x) => x))
				{
					IEnumerable<Type> source = array2.Concat(new Type[1] { methodInfo.ReturnType });
					Type funcType = Expression.GetFuncType(source.ToArray());
					Delegate item = Delegate.CreateDelegate(funcType, middlewareObject, methodInfo);
					return Tuple.Create(parameters[0].ParameterType, item, args);
				}
			}
		}
		return null;
	}

	private static Tuple<Type, Delegate, object[]> ToConstructorMiddlewareFactory(object middlewareObject, object[] args, ref Delegate middlewareDelegate)
	{
		Type type = middlewareObject as Type;
		ConstructorInfo[] constructors = type.GetConstructors();
		ConstructorInfo[] array = constructors;
		foreach (ConstructorInfo constructorInfo in array)
		{
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			Type[] array2 = parameters.Select((ParameterInfo p) => p.ParameterType).ToArray();
			if (array2.Length == args.Length + 1 && array2.Skip(1).Zip(args, TestArgForParameter).All((bool x) => x))
			{
				ParameterExpression[] array3 = parameters.Select((ParameterInfo p) => Expression.Parameter(p.ParameterType, p.Name)).ToArray();
				NewExpression body = Expression.New(constructorInfo, array3);
				middlewareDelegate = Expression.Lambda(body, array3).Compile();
				return Tuple.Create(parameters[0].ParameterType, middlewareDelegate, args);
			}
		}
		throw new MissingMethodException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_NoConstructorFound, new object[2]
		{
			type.FullName,
			args.Length + 1
		}));
	}

	private static bool TestArgForParameter(Type parameterType, object arg)
	{
		if (arg != null || parameterType.IsValueType)
		{
			return parameterType.IsInstanceOfType(arg);
		}
		return true;
	}
}
