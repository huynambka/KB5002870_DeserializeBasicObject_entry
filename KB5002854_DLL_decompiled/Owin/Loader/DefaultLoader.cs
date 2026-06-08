using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using SharedResourceNamespace;

namespace Owin.Loader;

internal class DefaultLoader
{
	private class AssemblyDirScanner : IEnumerable<Assembly>, IEnumerable
	{
		public IEnumerator<Assembly> GetEnumerator()
		{
			AppDomainSetup info = AppDomain.CurrentDomain.SetupInformation;
			IEnumerable<string> searchPaths = new string[0];
			if (info.PrivateBinPathProbe == null || string.IsNullOrWhiteSpace(info.PrivateBinPath))
			{
				searchPaths = searchPaths.Concat(new string[1] { string.Empty });
			}
			if (!string.IsNullOrWhiteSpace(info.PrivateBinPath))
			{
				searchPaths = searchPaths.Concat(info.PrivateBinPath.Split(';'));
			}
			using IEnumerator<string> enumerator = searchPaths.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string assembliesPath = Path.Combine(path2: enumerator.Current, path1: info.ApplicationBase);
				if (!Directory.Exists(assembliesPath))
				{
					continue;
				}
				IEnumerable<string> files = Directory.GetFiles(assembliesPath, "*.dll").Concat(Directory.GetFiles(assembliesPath, "*.exe"));
				foreach (string file in files)
				{
					Assembly assembly;
					try
					{
						assembly = Assembly.Load(AssemblyName.GetAssemblyName(file));
					}
					catch (BadImageFormatException)
					{
						continue;
					}
					yield return assembly;
				}
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private readonly Func<string, IList<string>, Action<IAppBuilder>> _next;

	private readonly Func<Type, object> _activator;

	private readonly IEnumerable<Assembly> _referencedAssemblies;

	public DefaultLoader()
		: this(null, null, null)
	{
	}

	public DefaultLoader(IEnumerable<Assembly> referencedAssemblies)
		: this(null, null, referencedAssemblies)
	{
	}

	public DefaultLoader(Func<string, IList<string>, Action<IAppBuilder>> next)
		: this(next, null, null)
	{
	}

	public DefaultLoader(Func<string, IList<string>, Action<IAppBuilder>> next, Func<Type, object> activator)
		: this(next, activator, null)
	{
	}

	public DefaultLoader(Func<string, IList<string>, Action<IAppBuilder>> next, Func<Type, object> activator, IEnumerable<Assembly> referencedAssemblies)
	{
		_next = next ?? NullLoader.Instance;
		_activator = activator ?? new Func<Type, object>(Activator.CreateInstance);
		_referencedAssemblies = referencedAssemblies ?? new AssemblyDirScanner();
	}

	public Action<IAppBuilder> Load(string startupName, IList<string> errorDetails)
	{
		return LoadImplementation(startupName, errorDetails) ?? _next(startupName, errorDetails);
	}

	private Action<IAppBuilder> LoadImplementation(string startupName, IList<string> errorDetails)
	{
		Tuple<Type, string> tuple = null;
		startupName = startupName ?? string.Empty;
		if (!startupName.Contains(','))
		{
			tuple = GetDefaultConfiguration(startupName, errorDetails);
		}
		if (tuple == null && !string.IsNullOrWhiteSpace(startupName))
		{
			tuple = GetTypeAndMethodNameForConfigurationString(startupName, errorDetails);
		}
		if (tuple == null)
		{
			return null;
		}
		Type type = tuple.Item1;
		string methodName = ((!string.IsNullOrWhiteSpace(tuple.Item2)) ? tuple.Item2 : "Configuration");
		Action<IAppBuilder> startup = MakeDelegate(type, methodName, errorDetails);
		if (startup == null)
		{
			return null;
		}
		return delegate(IAppBuilder builder)
		{
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			if (!builder.Properties.TryGetValue("host.AppName", out var value) || string.IsNullOrWhiteSpace(Convert.ToString(value, CultureInfo.InvariantCulture)))
			{
				builder.Properties["host.AppName"] = type.FullName;
			}
			startup(builder);
		};
	}

	private Tuple<Type, string> GetTypeAndMethodNameForConfigurationString(string configuration, IList<string> errors)
	{
		Tuple<string, Assembly> tuple = HuntForAssembly(configuration, errors);
		if (tuple == null)
		{
			return null;
		}
		string item = tuple.Item1;
		Assembly item2 = tuple.Item2;
		foreach (string item4 in DotByDot(item).Take(2))
		{
			Type type = item2.GetType(item4, throwOnError: false);
			if (type == null)
			{
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.ClassNotFoundInAssembly, new object[3] { configuration, item4, item2.FullName }));
				continue;
			}
			string item3 = ((item4 == item) ? null : item.Substring(item4.Length + 1));
			return new Tuple<Type, string>(type, item3);
		}
		return null;
	}

	private Tuple<Type, string> GetDefaultConfiguration(string friendlyName, IList<string> errors)
	{
		friendlyName = friendlyName ?? string.Empty;
		bool conflict = false;
		Tuple<Type, string> tuple = SearchForStartupAttribute(friendlyName, errors, ref conflict);
		if (tuple == null && !conflict && string.IsNullOrEmpty(friendlyName))
		{
			tuple = SearchForStartupConvention(errors);
		}
		return tuple;
	}

	private Tuple<Type, string> SearchForStartupAttribute(string friendlyName, IList<string> errors, ref bool conflict)
	{
		friendlyName = friendlyName ?? string.Empty;
		bool flag = false;
		Tuple<Type, string> tuple = null;
		Assembly assembly = null;
		foreach (Assembly referencedAssembly in _referencedAssemblies)
		{
			object[] customAttributes;
			try
			{
				customAttributes = referencedAssembly.GetCustomAttributes(inherit: false);
			}
			catch (CustomAttributeFormatException)
			{
				continue;
			}
			foreach (object item2 in customAttributes.Where((object attribute) => attribute.GetType().Name.Equals("OwinStartupAttribute", StringComparison.Ordinal)))
			{
				Type type = item2.GetType();
				flag = true;
				PropertyInfo property = type.GetProperty("StartupType", typeof(Type));
				if (property == null)
				{
					errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.StartupTypePropertyMissing, new object[2] { type.AssemblyQualifiedName, referencedAssembly.FullName }));
					continue;
				}
				Type type2 = property.GetValue(item2, null) as Type;
				if (type2 == null)
				{
					errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.StartupTypePropertyEmpty, new object[1] { referencedAssembly.FullName }));
					continue;
				}
				string text = string.Empty;
				PropertyInfo property2 = type.GetProperty("FriendlyName", typeof(string));
				if (property2 != null)
				{
					text = (property2.GetValue(item2, null) as string) ?? string.Empty;
				}
				if (!string.Equals(friendlyName, text, StringComparison.OrdinalIgnoreCase))
				{
					errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.FriendlyNameMismatch, new object[3] { text, friendlyName, referencedAssembly.FullName }));
					continue;
				}
				string item = string.Empty;
				PropertyInfo property3 = type.GetProperty("MethodName", typeof(string));
				if (property3 != null)
				{
					item = (property3.GetValue(item2, null) as string) ?? string.Empty;
				}
				if (tuple != null)
				{
					conflict = true;
					errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.Exception_AttributeNameConflict, assembly.GetName().Name, tuple.Item1, referencedAssembly.GetName().Name, type2, friendlyName));
				}
				else
				{
					tuple = new Tuple<Type, string>(type2, item);
					assembly = referencedAssembly;
				}
			}
		}
		if (!flag)
		{
			errors.Add(LoaderResources.NoOwinStartupAttribute);
		}
		if (conflict)
		{
			return null;
		}
		return tuple;
	}

	private Tuple<Type, string> SearchForStartupConvention(IList<string> errors)
	{
		Type matchedType = null;
		bool conflict = false;
		foreach (Assembly referencedAssembly in _referencedAssemblies)
		{
			CheckForStartupType("Startup", referencedAssembly, ref matchedType, ref conflict, errors);
			CheckForStartupType(referencedAssembly.GetName().Name + ".Startup", referencedAssembly, ref matchedType, ref conflict, errors);
		}
		if (matchedType == null)
		{
			errors.Add(LoaderResources.NoAssemblyWithStartupClass);
			return null;
		}
		if (conflict)
		{
			return null;
		}
		if (!matchedType.GetMethods().Any((MethodInfo methodInfo) => methodInfo.Name.Equals("Configuration")))
		{
			errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.MethodNotFoundInClass, new object[2] { "Configuration", matchedType.AssemblyQualifiedName }));
			return null;
		}
		return new Tuple<Type, string>(matchedType, "Configuration");
	}

	private static void CheckForStartupType(string startupName, Assembly assembly, ref Type matchedType, ref bool conflict, IList<string> errors)
	{
		Type type = assembly.GetType(startupName, throwOnError: false);
		if (type != null)
		{
			if (matchedType != null)
			{
				conflict = true;
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.Exception_StartupTypeConflict, new object[2] { matchedType.AssemblyQualifiedName, type.AssemblyQualifiedName }));
			}
			else
			{
				matchedType = type;
			}
		}
	}

	private Tuple<string, Assembly> HuntForAssembly(string configuration, IList<string> errors)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		int num = configuration.IndexOf(',');
		if (num >= 0)
		{
			string item = DotByDot(configuration.Substring(0, num)).FirstOrDefault();
			string text = configuration.Substring(num + 1).Trim();
			Assembly assembly = TryAssemblyLoad(text);
			if (assembly == null)
			{
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.AssemblyNotFound, new object[2] { configuration, text }));
				return null;
			}
			return Tuple.Create(item, assembly);
		}
		foreach (Assembly referencedAssembly in _referencedAssemblies)
		{
			foreach (string item2 in DotByDot(configuration).Take(2))
			{
				if (referencedAssembly.GetType(item2, throwOnError: false) != null)
				{
					return Tuple.Create(configuration, referencedAssembly);
				}
			}
		}
		errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.TypeOrMethodNotFound, new object[1] { configuration }));
		return null;
	}

	private static Assembly TryAssemblyLoad(string assemblyName)
	{
		try
		{
			return Assembly.Load(assemblyName);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (FileLoadException)
		{
			return null;
		}
	}

	public static IEnumerable<string> DotByDot(string text)
	{
		if (text != null)
		{
			text = text.Trim('.');
			for (int length = text.Length; length > 0; length = text.LastIndexOf('.', length - 1, length - 1))
			{
				yield return text.Substring(0, length);
			}
		}
	}

	private Action<IAppBuilder> MakeDelegate(Type type, string methodName, IList<string> errors)
	{
		MethodInfo methodInfo = null;
		MethodInfo[] methods = type.GetMethods();
		foreach (MethodInfo methodInfo2 in methods)
		{
			if (!methodInfo2.Name.Equals(methodName))
			{
				continue;
			}
			if (Matches(methodInfo2, false, typeof(IAppBuilder)))
			{
				object instance = (methodInfo2.IsStatic ? null : _activator(type));
				return delegate(IAppBuilder builder)
				{
					methodInfo2.Invoke(instance, (object[])(object)new IAppBuilder[1] { builder });
				};
			}
			if (Matches(methodInfo2, true, typeof(IDictionary<string, object>)))
			{
				object instance2 = (methodInfo2.IsStatic ? null : _activator(type));
				return delegate(IAppBuilder builder)
				{
					builder.Use((object)(Func<object, object>)((object _) => methodInfo2.Invoke(instance2, new object[1] { builder.Properties })), new object[0]);
				};
			}
			if (Matches(methodInfo2, true))
			{
				object instance3 = (methodInfo2.IsStatic ? null : _activator(type));
				return delegate(IAppBuilder builder)
				{
					builder.Use((object)(Func<object, object>)((object _) => methodInfo2.Invoke(instance3, new object[0])), new object[0]);
				};
			}
			methodInfo = methodInfo ?? methodInfo2;
		}
		if (methodInfo == null)
		{
			errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.MethodNotFoundInClass, new object[2] { methodName, type.AssemblyQualifiedName }));
		}
		else
		{
			errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.UnexpectedMethodSignature, new object[2] { methodName, type.AssemblyQualifiedName }));
		}
		return null;
	}

	private static bool Matches(MethodInfo methodInfo, bool hasReturnValue, params Type[] parameterTypes)
	{
		bool flag = methodInfo.ReturnType != typeof(void);
		if (hasReturnValue != flag)
		{
			return false;
		}
		ParameterInfo[] parameters = methodInfo.GetParameters();
		if (parameters.Length != parameterTypes.Length)
		{
			return false;
		}
		return parameters.Zip(parameterTypes, (ParameterInfo pi, Type t) => pi.ParameterType == t).All((bool b) => b);
	}
}
