using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

internal class SettingDefinition
{
	public string SettingName { get; private set; }

	public int DefaultValue { get; private set; }

	public int MinValue { get; private set; }

	public int MaxValue { get; private set; }

	public bool IsPrivate { get; private set; }

	public bool IsConst { get; private set; }

	protected SettingDefinition(string name, int defaultValue, int minValue, int maxValue, bool isPrivate, bool isConst)
	{
		SettingName = name;
		DefaultValue = defaultValue;
		MinValue = minValue;
		MaxValue = maxValue;
		IsPrivate = isPrivate;
		IsConst = isConst;
	}

	public bool ConstrainIntValue(int inputValue, out int outputValue)
	{
		bool result = false;
		outputValue = inputValue;
		if (inputValue < MinValue)
		{
			outputValue = MinValue;
			result = true;
		}
		else if (inputValue > MaxValue)
		{
			outputValue = MaxValue;
			result = true;
		}
		return result;
	}

	internal static T GetDefaultSetting<T>(string name) where T : SettingDefinition
	{
		if (TryGetStaticField<T>(name, out var result))
		{
			return result;
		}
		ULS.SendTraceTag(2883617u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "could not find a field definition for {0}", name);
		return null;
	}

	public static IReadOnlyDictionary<string, T> GetAllDefaultSettings<T>() where T : SettingDefinition
	{
		Dictionary<string, T> dictionary = new Dictionary<string, T>();
		if (TryGetAllStaticFields(out List<T> result))
		{
			foreach (T item in result)
			{
				T current = item;
				dictionary[current.SettingName] = current;
			}
		}
		else
		{
			ULS.SendTraceTag(2883618u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "could not find the default values for the settings");
		}
		return dictionary;
	}

	private static bool TryGetStaticField<T>(string name, out T result) where T : SettingDefinition
	{
		Type typeFromHandle = typeof(T);
		FieldInfo field = typeFromHandle.GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
		if (field == null)
		{
			ULS.SendTraceTag(2883619u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "could not find a static field {0} in the type {1}", name, typeFromHandle.Name);
			result = null;
			return false;
		}
		result = field.GetValue(null) as T;
		return true;
	}

	private static bool TryGetAllStaticFields<T>(out List<T> result) where T : SettingDefinition
	{
		Type typeFromHandle = typeof(T);
		FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
		if (fields == null || fields.Length == 0)
		{
			ULS.SendTraceTag(2883648u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "could not find the list of static fields in the type {0}", typeFromHandle.Name);
			result = null;
			return false;
		}
		List<T> list = new List<T>();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			T item = fieldInfo.GetValue(null) as T;
			list.Add(item);
		}
		result = list;
		return true;
	}
}
