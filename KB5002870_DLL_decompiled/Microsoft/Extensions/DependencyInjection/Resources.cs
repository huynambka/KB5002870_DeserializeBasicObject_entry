using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.Extensions.DependencyInjection;

internal static class Resources
{
	private static readonly ResourceManager _resourceManager = new ResourceManager("Microsoft.Extensions.DependencyInjection.Resources", typeof(Resources).GetTypeInfo().Assembly);

	internal static string AmbigiousConstructorException => GetString("AmbigiousConstructorException");

	internal static string CannotResolveService => GetString("CannotResolveService");

	internal static string CircularDependencyException => GetString("CircularDependencyException");

	internal static string UnableToActivateTypeException => GetString("UnableToActivateTypeException");

	internal static string OpenGenericServiceRequiresOpenGenericImplementation => GetString("OpenGenericServiceRequiresOpenGenericImplementation");

	internal static string TypeCannotBeActivated => GetString("TypeCannotBeActivated");

	internal static string NoConstructorMatch => GetString("NoConstructorMatch");

	internal static string FormatAmbigiousConstructorException(object p0)
	{
		return string.Format(CultureInfo.CurrentCulture, GetString("AmbigiousConstructorException"), new object[1] { p0 });
	}

	internal static string FormatCannotResolveService(object p0, object p1)
	{
		return string.Format(CultureInfo.CurrentCulture, GetString("CannotResolveService"), new object[2] { p0, p1 });
	}

	internal static string FormatCircularDependencyException(object p0)
	{
		return string.Format(CultureInfo.CurrentCulture, GetString("CircularDependencyException"), new object[1] { p0 });
	}

	internal static string FormatUnableToActivateTypeException(object p0)
	{
		return string.Format(CultureInfo.CurrentCulture, GetString("UnableToActivateTypeException"), new object[1] { p0 });
	}

	internal static string FormatOpenGenericServiceRequiresOpenGenericImplementation(object p0)
	{
		return string.Format(CultureInfo.CurrentCulture, GetString("OpenGenericServiceRequiresOpenGenericImplementation"), new object[1] { p0 });
	}

	internal static string FormatTypeCannotBeActivated(object p0, object p1)
	{
		return string.Format(CultureInfo.CurrentCulture, GetString("TypeCannotBeActivated"), new object[2] { p0, p1 });
	}

	internal static string FormatNoConstructorMatch(object p0)
	{
		return string.Format(CultureInfo.CurrentCulture, GetString("NoConstructorMatch"), new object[1] { p0 });
	}

	private static string GetString(string name, params string[] formatterNames)
	{
		string text = _resourceManager.GetString(name);
		if (formatterNames != null)
		{
			for (int i = 0; i < formatterNames.Length; i++)
			{
				text = text.Replace("{" + formatterNames[i] + "}", "{" + i + "}");
			}
		}
		return text;
	}
}
