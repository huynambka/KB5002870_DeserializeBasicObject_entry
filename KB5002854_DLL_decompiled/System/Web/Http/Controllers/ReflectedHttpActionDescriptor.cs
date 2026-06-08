using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers;

public class ReflectedHttpActionDescriptor : HttpActionDescriptor
{
	private sealed class ActionExecutor
	{
		private readonly Func<object, object[], Task<object>> _executor;

		private static MethodInfo _convertOfTMethod = typeof(ActionExecutor).GetMethod("Convert", BindingFlags.Static | BindingFlags.NonPublic);

		public ActionExecutor(MethodInfo methodInfo)
		{
			_executor = GetExecutor(methodInfo);
		}

		public Task<object> Execute(object instance, object[] arguments)
		{
			return _executor(instance, arguments);
		}

		private static Task<object> Convert<T>(object taskAsObject)
		{
			Task<T> task = (Task<T>)taskAsObject;
			return task.CastToObject();
		}

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private static Func<object, Task<object>> CompileGenericTaskConversionDelegate(Type taskValueType)
		{
			return (Func<object, Task<object>>)Delegate.CreateDelegate(typeof(Func<object, Task<object>>), _convertOfTMethod.MakeGenericMethod(taskValueType));
		}

		private static Func<object, object[], Task<object>> GetExecutor(MethodInfo methodInfo)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "instance");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object[]), "parameters");
			List<Expression> list = new List<Expression>();
			ParameterInfo[] parameters = methodInfo.GetParameters();
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				BinaryExpression expression = Expression.ArrayIndex(parameterExpression2, Expression.Constant(i));
				UnaryExpression item = Expression.Convert(expression, parameterInfo.ParameterType);
				list.Add(item);
			}
			UnaryExpression instance = ((!methodInfo.IsStatic) ? Expression.Convert(parameterExpression, methodInfo.ReflectedType) : null);
			MethodCallExpression methodCallExpression = (methodCallExpression = Expression.Call(instance, methodInfo, list));
			if (methodCallExpression.Type == typeof(void))
			{
				Expression<Action<object, object[]>> expression2 = Expression.Lambda<Action<object, object[]>>(methodCallExpression, new ParameterExpression[2] { parameterExpression, parameterExpression2 });
				Action<object, object[]> voidExecutor = expression2.Compile();
				return delegate(object arg, object[] methodParameters)
				{
					voidExecutor(arg, methodParameters);
					return TaskHelpers.NullResult();
				};
			}
			UnaryExpression body = Expression.Convert(methodCallExpression, typeof(object));
			Expression<Func<object, object[], object>> expression3 = Expression.Lambda<Func<object, object[], object>>(body, new ParameterExpression[2] { parameterExpression, parameterExpression2 });
			Func<object, object[], object> compiled = expression3.Compile();
			if (methodCallExpression.Type == typeof(Task))
			{
				return delegate(object arg, object[] methodParameters)
				{
					Task task = (Task)compiled(arg, methodParameters);
					ThrowIfWrappedTaskInstance(methodInfo, task.GetType());
					return task.CastToObject();
				};
			}
			if (typeof(Task).IsAssignableFrom(methodCallExpression.Type))
			{
				Type taskInnerTypeOrNull = TypeHelper.GetTaskInnerTypeOrNull(methodCallExpression.Type);
				Func<object, Task<object>> compiledConversion = CompileGenericTaskConversionDelegate(taskInnerTypeOrNull);
				return delegate(object arg2, object[] methodParameters)
				{
					object arg = compiled(arg2, methodParameters);
					return compiledConversion(arg);
				};
			}
			return delegate(object arg, object[] methodParameters)
			{
				object obj = compiled(arg, methodParameters);
				if (obj is Task)
				{
					throw Error.InvalidOperation(SRResources.ActionExecutor_UnexpectedTaskInstance, methodInfo.Name, methodInfo.DeclaringType.Name);
				}
				return Task.FromResult(obj);
			};
		}

		private static void ThrowIfWrappedTaskInstance(MethodInfo method, Type type)
		{
			if (type != typeof(Task))
			{
				Type taskInnerTypeOrNull = TypeHelper.GetTaskInnerTypeOrNull(type);
				if (taskInnerTypeOrNull != null && typeof(Task).IsAssignableFrom(taskInnerTypeOrNull))
				{
					throw Error.InvalidOperation(SRResources.ActionExecutor_WrappedTaskInstance, method.Name, method.DeclaringType.Name, type.FullName);
				}
			}
		}
	}

	private static readonly object[] _empty = new object[0];

	private readonly Lazy<Collection<HttpParameterDescriptor>> _parameters;

	private ParameterInfo[] _parameterInfos;

	private Lazy<ActionExecutor> _actionExecutor;

	private MethodInfo _methodInfo;

	private Type _returnType;

	private string _actionName;

	private Collection<HttpMethod> _supportedHttpMethods;

	private object[] _attributeCache;

	private object[] _declaredOnlyAttributeCache;

	private static readonly HttpMethod[] _supportedHttpMethodsByConvention = new HttpMethod[7]
	{
		HttpMethod.Get,
		HttpMethod.Post,
		HttpMethod.Put,
		HttpMethod.Delete,
		HttpMethod.Head,
		HttpMethod.Options,
		new HttpMethod("PATCH")
	};

	public override string ActionName => _actionName;

	public override Collection<HttpMethod> SupportedHttpMethods => _supportedHttpMethods;

	public MethodInfo MethodInfo
	{
		get
		{
			return _methodInfo;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			InitializeProperties(value);
		}
	}

	private ParameterInfo[] ParameterInfos
	{
		get
		{
			if (_parameterInfos == null)
			{
				_parameterInfos = _methodInfo.GetParameters();
			}
			return _parameterInfos;
		}
	}

	public override Type ReturnType => _returnType;

	public ReflectedHttpActionDescriptor()
	{
		Func<Collection<HttpParameterDescriptor>> valueFactory = () => InitializeParameterDescriptors();
		_parameters = new Lazy<Collection<HttpParameterDescriptor>>(valueFactory);
		_supportedHttpMethods = new Collection<HttpMethod>();
	}

	public ReflectedHttpActionDescriptor(HttpControllerDescriptor controllerDescriptor, MethodInfo methodInfo)
		: base(controllerDescriptor)
	{
		if (methodInfo == null)
		{
			throw Error.ArgumentNull("methodInfo");
		}
		InitializeProperties(methodInfo);
		_parameters = new Lazy<Collection<HttpParameterDescriptor>>(() => InitializeParameterDescriptors());
	}

	public override Collection<T> GetCustomAttributes<T>(bool inherit)
	{
		object[] objects = (inherit ? _attributeCache : _declaredOnlyAttributeCache);
		return new Collection<T>(TypeHelper.OfType<T>(objects));
	}

	public override Task<object> ExecuteAsync(HttpControllerContext controllerContext, IDictionary<string, object> arguments, CancellationToken cancellationToken)
	{
		if (controllerContext == null)
		{
			throw Error.ArgumentNull("controllerContext");
		}
		if (arguments == null)
		{
			throw Error.ArgumentNull("arguments");
		}
		if (cancellationToken.IsCancellationRequested)
		{
			return TaskHelpers.Canceled<object>();
		}
		try
		{
			object[] arguments2 = PrepareParameters(arguments, controllerContext);
			return _actionExecutor.Value.Execute(controllerContext.Controller, arguments2);
		}
		catch (Exception exception)
		{
			return TaskHelpers.FromError<object>(exception);
		}
	}

	public override Collection<IFilter> GetFilters()
	{
		return new Collection<IFilter>(GetCustomAttributes<IFilter>().Concat(base.GetFilters()).ToList());
	}

	public override Collection<HttpParameterDescriptor> GetParameters()
	{
		return _parameters.Value;
	}

	private void InitializeProperties(MethodInfo methodInfo)
	{
		_methodInfo = methodInfo;
		_parameterInfos = null;
		_returnType = GetReturnType(methodInfo);
		_actionExecutor = new Lazy<ActionExecutor>(() => InitializeActionExecutor(_methodInfo));
		_declaredOnlyAttributeCache = _methodInfo.GetCustomAttributes(inherit: false);
		_attributeCache = _methodInfo.GetCustomAttributes(inherit: true);
		_actionName = GetActionName(_methodInfo, _attributeCache);
		_supportedHttpMethods = GetSupportedHttpMethods(_methodInfo, _attributeCache);
	}

	internal static Type GetReturnType(MethodInfo methodInfo)
	{
		Type type = methodInfo.ReturnType;
		if (typeof(Task).IsAssignableFrom(type))
		{
			type = TypeHelper.GetTaskInnerTypeOrNull(methodInfo.ReturnType);
		}
		if (type == typeof(void))
		{
			type = null;
		}
		return type;
	}

	private Collection<HttpParameterDescriptor> InitializeParameterDescriptors()
	{
		List<HttpParameterDescriptor> list = ((IEnumerable<HttpParameterDescriptor>)ParameterInfos.Select((ParameterInfo item) => new ReflectedHttpParameterDescriptor(this, item))).ToList();
		return new Collection<HttpParameterDescriptor>(list);
	}

	private object[] PrepareParameters(IDictionary<string, object> parameters, HttpControllerContext controllerContext)
	{
		if (_parameters.Value.Count == 0)
		{
			return _empty;
		}
		ParameterInfo[] parameterInfos = ParameterInfos;
		int num = parameterInfos.Length;
		object[] array = new object[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = ExtractParameterFromDictionary(parameterInfos[i], parameters, controllerContext);
		}
		return array;
	}

	private object ExtractParameterFromDictionary(ParameterInfo parameterInfo, IDictionary<string, object> parameters, HttpControllerContext controllerContext)
	{
		if (!parameters.TryGetValue(parameterInfo.Name, out var value))
		{
			throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BadRequest, Error.Format(SRResources.ReflectedActionDescriptor_ParameterNotInDictionary, parameterInfo.Name, parameterInfo.ParameterType, MethodInfo, MethodInfo.DeclaringType)));
		}
		if (value == null && !TypeHelper.TypeAllowsNullValue(parameterInfo.ParameterType))
		{
			throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BadRequest, Error.Format(SRResources.ReflectedActionDescriptor_ParameterCannotBeNull, parameterInfo.Name, parameterInfo.ParameterType, MethodInfo, MethodInfo.DeclaringType)));
		}
		if (value != null && !parameterInfo.ParameterType.IsInstanceOfType(value))
		{
			throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BadRequest, Error.Format(SRResources.ReflectedActionDescriptor_ParameterValueHasWrongType, parameterInfo.Name, MethodInfo, MethodInfo.DeclaringType, value.GetType(), parameterInfo.ParameterType)));
		}
		return value;
	}

	private static string GetActionName(MethodInfo methodInfo, object[] actionAttributes)
	{
		ActionNameAttribute actionNameAttribute = TypeHelper.OfType<ActionNameAttribute>(actionAttributes).FirstOrDefault();
		if (actionNameAttribute == null)
		{
			return methodInfo.Name;
		}
		return actionNameAttribute.Name;
	}

	private static Collection<HttpMethod> GetSupportedHttpMethods(MethodInfo methodInfo, object[] actionAttributes)
	{
		Collection<HttpMethod> collection = new Collection<HttpMethod>();
		ICollection<IActionHttpMethodProvider> collection2 = TypeHelper.OfType<IActionHttpMethodProvider>(actionAttributes);
		if (collection2.Count > 0)
		{
			foreach (IActionHttpMethodProvider item in collection2)
			{
				foreach (HttpMethod httpMethod in item.HttpMethods)
				{
					collection.Add(httpMethod);
				}
			}
		}
		else
		{
			for (int i = 0; i < _supportedHttpMethodsByConvention.Length; i++)
			{
				if (methodInfo.Name.StartsWith(_supportedHttpMethodsByConvention[i].Method, StringComparison.OrdinalIgnoreCase))
				{
					collection.Add(_supportedHttpMethodsByConvention[i]);
					break;
				}
			}
		}
		if (collection.Count == 0)
		{
			collection.Add(HttpMethod.Post);
		}
		return collection;
	}

	public override int GetHashCode()
	{
		if (_methodInfo != null)
		{
			return _methodInfo.GetHashCode();
		}
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (_methodInfo != null)
		{
			if (!(obj is ReflectedHttpActionDescriptor reflectedHttpActionDescriptor))
			{
				return false;
			}
			return _methodInfo.Equals(reflectedHttpActionDescriptor._methodInfo);
		}
		return base.Equals(obj);
	}

	private static ActionExecutor InitializeActionExecutor(MethodInfo methodInfo)
	{
		if (methodInfo.ContainsGenericParameters)
		{
			throw Error.InvalidOperation(SRResources.ReflectedHttpActionDescriptor_CannotCallOpenGenericMethods, methodInfo, methodInfo.ReflectedType.FullName);
		}
		return new ActionExecutor(methodInfo);
	}
}
