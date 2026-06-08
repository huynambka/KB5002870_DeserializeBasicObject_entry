using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

public class NamedPlugInFactory<T> : INamedPlugInFactory, INamedPlugInResolver<T> where T : NamedPlugIn
{
	private sealed class NamedPlugInFactoryMutex
	{
	}

	private readonly NamedPlugInFactoryMutex mutex = new NamedPlugInFactoryMutex();

	private IDictionary<string, IDictionary<Type, Func<T>>> pluginsBySimpleName = new Dictionary<string, IDictionary<Type, Func<T>>>();

	private IDictionary<string, Func<T>> pluginsByFullName = new Dictionary<string, Func<T>>();

	public Type OutputType => typeof(T);

	public void Register(Type type, Func<T> func)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Pair<string, string> nameAndNamespace = GetNameAndNamespace(type);
		string fullName = GetFullName(nameAndNamespace.First, nameAndNamespace.Second);
		lock (mutex)
		{
			if (!pluginsByFullName.ContainsKey(fullName))
			{
				Dictionary<string, Func<T>> dictionary = new Dictionary<string, Func<T>>(pluginsByFullName);
				dictionary.Add(fullName, func);
				Dictionary<string, IDictionary<Type, Func<T>>> dictionary2 = new Dictionary<string, IDictionary<Type, Func<T>>>(pluginsBySimpleName);
				if (!dictionary2.TryGetValue(nameAndNamespace.First, out var value))
				{
					value = new Dictionary<Type, Func<T>>();
					dictionary2.Add(nameAndNamespace.First, value);
				}
				else
				{
					value = new Dictionary<Type, Func<T>>(value);
					dictionary2[nameAndNamespace.First] = value;
				}
				value.Add(type, func);
				pluginsByFullName = dictionary;
				pluginsBySimpleName = dictionary2;
			}
			else if (!pluginsByFullName[fullName].Equals(func))
			{
				string[] array = new string[9] { "An operator of type ", null, null, null, null, null, null, null, null };
				T val = Resolve(nameAndNamespace.First, nameAndNamespace.Second);
				array[1] = val.GetType().FullName;
				array[2] = " has already been registered with the name '";
				array[3] = nameAndNamespace.First;
				array[4] = "' in the namespace '";
				array[5] = nameAndNamespace.Second;
				array[6] = "'. Cannot register operator of type ";
				array[7] = type.FullName;
				array[8] = " since it overloads the name and namespace.";
				throw new NamedPlugInOverloadException(string.Concat(array));
			}
		}
	}

	public unsafe void Register(INamedPlugInRegistration<T> builder)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		foreach (Pair<Type, Func<T>> plugIn in builder.PlugIns)
		{
			Register(((Pair<Type, Func<Type>>*)(&plugIn))->First, ((Pair<Type, Func<Type>>*)(&plugIn))->Second);
		}
	}

	private static Pair<string, string> GetNameAndNamespace(Type type)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		object[] customAttributes = type.GetCustomAttributes(typeof(NamedPlugInAttribute), inherit: true);
		if (customAttributes.Length == 0)
		{
			throw new InvalidOperationException(string.Concat(type, " is not annotated with ", typeof(NamedPlugInAttribute)));
		}
		NamedPlugInAttribute namedPlugInAttribute = (NamedPlugInAttribute)customAttributes[0];
		string name = namedPlugInAttribute.Name;
		string text = namedPlugInAttribute.Namespace;
		if (string.IsNullOrEmpty(text))
		{
			text = type.Namespace;
		}
		return new Pair<string, string>(name, text);
	}

	private static string GetFullName(string name, string namespaceValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(namespaceValue).Append('.').Append(name);
		return stringBuilder.ToString();
	}

	public bool Unregister(Type type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Pair<string, string> nameAndNamespace = GetNameAndNamespace(type);
		string fullName = GetFullName(nameAndNamespace.First, nameAndNamespace.Second);
		lock (mutex)
		{
			if (pluginsByFullName.ContainsKey(fullName))
			{
				Dictionary<string, Func<T>> dictionary = new Dictionary<string, Func<T>>(pluginsByFullName);
				if (dictionary.Remove(fullName))
				{
					pluginsByFullName = dictionary;
					if (pluginsBySimpleName.TryGetValue(nameAndNamespace.First, out var value))
					{
						Dictionary<string, IDictionary<Type, Func<T>>> dictionary2 = new Dictionary<string, IDictionary<Type, Func<T>>>(pluginsBySimpleName);
						Dictionary<Type, Func<T>> dictionary3 = new Dictionary<Type, Func<T>>(value);
						dictionary3.Remove(type);
						if (dictionary3.Count > 0)
						{
							dictionary2[nameAndNamespace.First] = dictionary3;
						}
						else
						{
							dictionary2.Remove(nameAndNamespace.First);
						}
						pluginsBySimpleName = dictionary2;
					}
					return true;
				}
			}
		}
		return false;
	}

	public bool Unregister(INamedPlugInRegistration<T> builder)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		foreach (Pair<Type, Func<T>> plugIn in builder.PlugIns)
		{
			flag = Unregister(((Pair<Type, Func<Type>>)plugIn).First) && flag;
		}
		return flag;
	}

	public T Resolve(string name)
	{
		int num = name.LastIndexOf('.');
		if (num != -1)
		{
			string namespaceValue = name.Substring(0, num);
			string name2 = name.Substring(num + 1);
			return Resolve(name2, namespaceValue);
		}
		IDictionary<string, IDictionary<Type, Func<T>>> dictionary = Interlocked.CompareExchange(ref pluginsBySimpleName, pluginsBySimpleName, pluginsBySimpleName);
		if (dictionary.TryGetValue(name, out var value))
		{
			if (value.Count == 1)
			{
				IEnumerator<KeyValuePair<Type, Func<T>>> enumerator = value.GetEnumerator();
				enumerator.MoveNext();
				return enumerator.Current.Value();
			}
			StringBuilder stringBuilder = new StringBuilder("The name '" + name + "' is registered by the following types: ");
			IEnumerator<KeyValuePair<Type, Func<T>>> enumerator2 = value.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				stringBuilder.Append(enumerator2.Current.Key.FullName).Append(' ');
			}
			throw new PlugInNameConflictException(stringBuilder.ToString());
		}
		return null;
	}

	public T Resolve(string name, string namespaceValue)
	{
		if (string.IsNullOrEmpty(namespaceValue))
		{
			return Resolve(name);
		}
		string fullName = GetFullName(name, namespaceValue);
		IDictionary<string, Func<T>> dictionary = Interlocked.CompareExchange(ref pluginsByFullName, pluginsByFullName, pluginsByFullName);
		if (dictionary.TryGetValue(fullName, out var value))
		{
			return value();
		}
		return null;
	}

	public NamedPlugIn CreatePlugIn(string name)
	{
		return Resolve(name);
	}

	public NamedPlugIn CreatePlugIn(string name, string namespaceValue)
	{
		return Resolve(name, namespaceValue);
	}

	public IEnumerator<string> GetAllRegisteredPlugIns()
	{
		IDictionary<string, Func<T>> byFullName = Interlocked.CompareExchange(ref pluginsByFullName, pluginsByFullName, pluginsByFullName);
		foreach (KeyValuePair<string, Func<T>> pair in byFullName)
		{
			KeyValuePair<string, Func<T>> keyValuePair = pair;
			yield return keyValuePair.Key;
		}
	}

	public IEnumerable<Type> GetAllResolvingTypes()
	{
		IDictionary<string, IDictionary<Type, Func<T>>> bySimpleName = Interlocked.CompareExchange(ref pluginsBySimpleName, pluginsBySimpleName, pluginsBySimpleName);
		List<Type> ret = new List<Type>();
		foreach (IDictionary<Type, Func<T>> pair in bySimpleName.Values.ToList())
		{
			foreach (Type type in pair.Values.Select((Func<T> f) => f.Method.DeclaringType).ToList())
			{
				if (!ret.Contains(type))
				{
					ret.Add(type);
					yield return type;
				}
			}
		}
	}

	public override string ToString()
	{
		IDictionary<string, IDictionary<Type, Func<T>>> dictionary = Interlocked.CompareExchange(ref pluginsBySimpleName, pluginsBySimpleName, pluginsBySimpleName);
		return $"[Type: {OutputType.Name}, Plug-ins: {ToStringUtils.ConcatenateToString<string>((IEnumerable<string>)dictionary.Keys.OrderBy((string s) => s))}";
	}
}
