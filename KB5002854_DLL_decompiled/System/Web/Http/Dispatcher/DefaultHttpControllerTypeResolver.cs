using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http.Controllers;

namespace System.Web.Http.Dispatcher;

public class DefaultHttpControllerTypeResolver : IHttpControllerTypeResolver
{
	private readonly Predicate<Type> _isControllerTypePredicate;

	private Func<Assembly, Type[]> _getTypesFunc = GetTypes;

	protected internal virtual Predicate<Type> IsControllerTypePredicate => _isControllerTypePredicate;

	public DefaultHttpControllerTypeResolver()
		: this(IsControllerType)
	{
	}

	public DefaultHttpControllerTypeResolver(Predicate<Type> predicate)
	{
		if (predicate == null)
		{
			throw Error.ArgumentNull("predicate");
		}
		_isControllerTypePredicate = predicate;
	}

	internal static bool IsControllerType(Type t)
	{
		if (t != null && t.IsClass && t.IsVisible && !t.IsAbstract && typeof(IHttpController).IsAssignableFrom(t))
		{
			return HasValidControllerName(t);
		}
		return false;
	}

	public virtual ICollection<Type> GetControllerTypes(IAssembliesResolver assembliesResolver)
	{
		if (assembliesResolver == null)
		{
			throw Error.ArgumentNull("assembliesResolver");
		}
		List<Type> list = new List<Type>();
		ICollection<Assembly> assemblies = assembliesResolver.GetAssemblies();
		foreach (Assembly item in assemblies)
		{
			Type[] array = null;
			if (item == null || item.IsDynamic)
			{
				continue;
			}
			try
			{
				array = _getTypesFunc(item);
			}
			catch (ReflectionTypeLoadException ex)
			{
				array = ex.Types;
			}
			catch
			{
				continue;
			}
			if (array != null)
			{
				list.AddRange(array.Where((Type x) => TypeIsVisible(x) && IsControllerTypePredicate(x)));
			}
		}
		return list;
	}

	internal static Type[] GetTypes(Assembly assembly)
	{
		return assembly.GetTypes();
	}

	internal static bool HasValidControllerName(Type controllerType)
	{
		string controllerSuffix = DefaultHttpControllerSelector.ControllerSuffix;
		if (controllerType.Name.Length > controllerSuffix.Length)
		{
			return controllerType.Name.EndsWith(controllerSuffix, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal void SetGetTypesFunc(Func<Assembly, Type[]> getTypesFunc)
	{
		_getTypesFunc = getTypesFunc;
	}

	private static bool TypeIsVisible(Type type)
	{
		if (type != null)
		{
			return type.IsVisible;
		}
		return false;
	}
}
