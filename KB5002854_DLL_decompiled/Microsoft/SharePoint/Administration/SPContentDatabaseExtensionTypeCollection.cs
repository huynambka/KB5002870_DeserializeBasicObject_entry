using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.SharePoint.Administration;

[Serializable]
public sealed class SPContentDatabaseExtensionTypeCollection : SPAutoSerializingObject, IEnumerable<Type>, IEnumerable
{
	[Persisted]
	private List<Type> m_extensionTypes;

	private List<Type> ExtensionTypes
	{
		get
		{
			if (m_extensionTypes == null)
			{
				m_extensionTypes = new List<Type>();
			}
			return m_extensionTypes;
		}
	}

	IEnumerator<Type> IEnumerable<Type>.GetEnumerator()
	{
		List<Type> nullFilteredList = GetNullFilteredList();
		return ((IEnumerable<Type>)nullFilteredList).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		List<Type> nullFilteredList = GetNullFilteredList();
		return nullFilteredList.GetEnumerator();
	}

	public void EnsureAdded(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		Type typeFromHandle = typeof(SPContentDatabaseExtension);
		if (!type.IsSubclassOf(typeFromHandle))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "TypeIsNotExtensionType", type.FullName, typeFromHandle.FullName));
		}
		if (!(from t in ExtensionTypes
			where t != null
			select t.AssemblyQualifiedName).Contains(type.AssemblyQualifiedName))
		{
			ExtensionTypes.Add(type);
		}
	}

	public void EnsureRemoved(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		ExtensionTypes.RemoveAll((Type t) => t != null && t.AssemblyQualifiedName == type.AssemblyQualifiedName);
	}

	internal bool Contains(Type type)
	{
		return ExtensionTypes.Contains(type);
	}

	internal void LoadDefault(SPFarm farm)
	{
		string value = farm.InitializationSettings.GetValue<string>("DefaultDatabaseExtensionTypes");
		string value2 = farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
		string value3 = farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
		LoadDefault(value, value2, value3);
	}

	internal void LoadDefault(string defaultExtensionTypes, string targetEnvironment, string targetEnvironmentSubtype)
	{
		if (string.IsNullOrEmpty(defaultExtensionTypes))
		{
			return;
		}
		bool flag = false;
		if (string.Equals(targetEnvironment, "DataCenter", StringComparison.OrdinalIgnoreCase) && !string.Equals(targetEnvironmentSubtype, "O365Test", StringComparison.OrdinalIgnoreCase) && !string.Equals(targetEnvironmentSubtype, "EDog", StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
		}
		string[] array = defaultExtensionTypes.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			string[] array2 = text.Split(new char[1] { ';' }, StringSplitOptions.None);
			if (array2.Length != 2)
			{
				throw new InvalidOperationException("Malformed DefaultDatabaseExtensionTypes in unattend.txt");
			}
			string a = array2[0].Trim();
			string typeName = array2[1].Trim();
			bool flag2 = false;
			if (string.Equals(a, "Prod", StringComparison.OrdinalIgnoreCase))
			{
				flag2 = true;
			}
			if (!flag || (flag && flag2))
			{
				EnsureAdded(Type.GetType(typeName));
			}
		}
	}

	private List<Type> GetNullFilteredList()
	{
		List<Type> list = new List<Type>();
		foreach (Type extensionType in ExtensionTypes)
		{
			if (extensionType != null)
			{
				list.Add(extensionType);
			}
		}
		return list;
	}
}
