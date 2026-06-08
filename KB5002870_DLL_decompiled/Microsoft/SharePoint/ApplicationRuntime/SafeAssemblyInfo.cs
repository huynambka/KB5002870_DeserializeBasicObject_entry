using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeAssemblyInfo
{
	private abstract class EnumSafeTypeCallback
	{
		internal abstract bool IsTypeSafe(Type type, SafeTypeData safeTypeData);

		internal abstract void AddSafeType(Type type, SafeTypeData safeTypeData);

		internal abstract void AddUnSafeType(Type type, SafeTypeData safeTypeData);
	}

	private class InitializeTypeIdsCallback : EnumSafeTypeCallback
	{
		private Dictionary<Guid, GuidMapToTypeEntry> _guidToSafeControl;

		private Dictionary<Guid, GuidMapToTypeEntry> _guidToUnsafeControl;

		private SafeAssemblyInfo _safeAssemblyInfo;

		private MD5HashProvider _md5Provider;

		internal InitializeTypeIdsCallback(SafeAssemblyInfo safeAssemblyInfo, MD5HashProvider md5Provider, Dictionary<Guid, GuidMapToTypeEntry> guidToSafeControl, Dictionary<Guid, GuidMapToTypeEntry> guidToUnsafeControl)
		{
			_md5Provider = md5Provider;
			_safeAssemblyInfo = safeAssemblyInfo;
			_guidToSafeControl = guidToSafeControl;
			_guidToUnsafeControl = guidToUnsafeControl;
		}

		internal override bool IsTypeSafe(Type type, SafeTypeData safeTypeData)
		{
			return safeTypeData.IsSafe;
		}

		internal override void AddSafeType(Type type, SafeTypeData safeTypeData)
		{
			if (safeTypeData.IsSafe)
			{
				if (!_safeAssemblyInfo._assemblyHasSafeControl && typeof(Control).IsAssignableFrom(type))
				{
					_safeAssemblyInfo._assemblyHasSafeControl = true;
				}
				_safeAssemblyInfo.AddSafeControlTypeId(_md5Provider, _guidToSafeControl, safeTypeData, type);
			}
		}

		internal override void AddUnSafeType(Type type, SafeTypeData safeTypeData)
		{
			if (safeTypeData.UnsafeErrorMessage != null)
			{
				_safeAssemblyInfo.AddSafeControlTypeId(_md5Provider, _guidToUnsafeControl, safeTypeData, type);
			}
		}
	}

	private class InitializeCustomControlListCallback : EnumSafeTypeCallback
	{
		private DataTable _dt;

		private SafeAssemblyInfo _safeAssemblyInfo;

		internal InitializeCustomControlListCallback(SafeAssemblyInfo safeAssemblyInfo, DataTable dt)
		{
			_safeAssemblyInfo = safeAssemblyInfo;
			_dt = dt;
		}

		internal override bool IsTypeSafe(Type type, SafeTypeData safeTypeData)
		{
			if (safeTypeData.IsSafe)
			{
				return safeTypeData.AllowRemoteDesigner;
			}
			return false;
		}

		internal override void AddSafeType(Type type, SafeTypeData safeTypeData)
		{
			if (type.IsSubclassOf(typeof(Microsoft.SharePoint.WebPartPages.WebPart)) || !type.IsSubclassOf(typeof(Control)))
			{
				return;
			}
			string text = type.Namespace;
			if (!(text.Substring(0, 7) != "System."))
			{
				return;
			}
			object[] customAttributes = type.GetCustomAttributes(typeof(ToolboxDataAttribute), inherit: false);
			if (customAttributes.Length == 0)
			{
				return;
			}
			DataRow dataRow = _dt.NewRow();
			dataRow["FullName"] = type.FullName;
			dataRow["Name"] = type.Name;
			dataRow["AssemblyName"] = type.Assembly.FullName;
			dataRow["Namespace"] = type.Namespace;
			dataRow["TagPrefix"] = string.Empty;
			ToolboxDataAttribute[] array = (ToolboxDataAttribute[])customAttributes;
			dataRow["Template"] = array[0].Data;
			TagPrefixAttribute[] array2 = (TagPrefixAttribute[])type.Assembly.GetCustomAttributes(typeof(TagPrefixAttribute), inherit: false);
			if (array2 != null && array2.Length != 0)
			{
				for (int i = 0; i < array2.Length; i++)
				{
					if (string.Compare(array2[i].NamespaceName, type.Namespace, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						dataRow["TagPrefix"] = array2[i].TagPrefix;
						break;
					}
				}
			}
			_dt.Rows.Add(dataRow);
		}

		internal override void AddUnSafeType(Type type, SafeTypeData safeTypeData)
		{
		}
	}

	private Dictionary<string, SafeTypeData> _typeInfoDictionary;

	private Dictionary<string, SafeTypeData> _wildCardNamespacesDictionary;

	private Assembly _assembly;

	private bool _assemblyHasSafeControl;

	private bool _hasSafeWildcardNamepace;

	internal Dictionary<string, SafeTypeData> TypeInfoDictionary => _typeInfoDictionary;

	internal Dictionary<string, SafeTypeData> WildCardNamespacesDictionary => _wildCardNamespacesDictionary;

	internal Assembly Assembly
	{
		get
		{
			return _assembly;
		}
		set
		{
			_assembly = value;
		}
	}

	internal bool AssemblyHasSafeControl => _assemblyHasSafeControl;

	internal SafeAssemblyInfo()
	{
		_typeInfoDictionary = new Dictionary<string, SafeTypeData>();
		_wildCardNamespacesDictionary = new Dictionary<string, SafeTypeData>();
	}

	internal void AddSafeControlConfigEntry(SafeControlConfigTypeEntry safeConfigTypeEntry)
	{
		Dictionary<string, SafeTypeData> dictionary;
		string key;
		if ("*" == safeConfigTypeEntry.TypeName)
		{
			dictionary = WildCardNamespacesDictionary;
			key = safeConfigTypeEntry.Namespace;
			if (safeConfigTypeEntry.IsSafe)
			{
				_hasSafeWildcardNamepace = true;
			}
		}
		else
		{
			dictionary = TypeInfoDictionary;
			key = safeConfigTypeEntry.Namespace + "." + safeConfigTypeEntry.TypeName;
		}
		if (dictionary.TryGetValue(key, out var value))
		{
			value.SafeControlConfigTypeEntries.Add(safeConfigTypeEntry);
			if (!safeConfigTypeEntry.IsSafe)
			{
				value.IsSafe = false;
				value.UnsafeErrorMessage = safeConfigTypeEntry.UnsafeErrorMessage;
			}
			if (!safeConfigTypeEntry.SafeForAppWeb)
			{
				value.SafeForAppWeb = false;
			}
			if (!safeConfigTypeEntry.AllowRemoteDesigner)
			{
				value.AllowRemoteDesigner = false;
			}
			if (!safeConfigTypeEntry.SafeAgainstScript)
			{
				value.SafeAgainstScript = false;
			}
			if (!safeConfigTypeEntry.AllowPropertiesTraversal)
			{
				value.AllowPropertiesTraversal = false;
			}
		}
		else
		{
			value = new SafeTypeData();
			value.SafeControlConfigTypeEntries = new List<SafeControlConfigTypeEntry>(2);
			value.SafeControlConfigTypeEntries.Add(safeConfigTypeEntry);
			value.IsSafe = safeConfigTypeEntry.IsSafe;
			value.SafeForAppWeb = safeConfigTypeEntry.SafeForAppWeb;
			value.AllowRemoteDesigner = safeConfigTypeEntry.AllowRemoteDesigner;
			value.SafeAgainstScript = safeConfigTypeEntry.SafeAgainstScript;
			value.AllowPropertiesTraversal = safeConfigTypeEntry.AllowPropertiesTraversal;
			value.UnsafeErrorMessage = safeConfigTypeEntry.UnsafeErrorMessage;
			dictionary[key] = value;
		}
	}

	internal void InitializeTypeIds(MD5HashProvider md5Provider, Dictionary<Guid, GuidMapToTypeEntry> guidToSafeControl, Dictionary<Guid, GuidMapToTypeEntry> guidToUnSafeControl)
	{
		InitializeTypeIdsCallback addSafeTypeCallback = new InitializeTypeIdsCallback(this, md5Provider, guidToSafeControl, guidToUnSafeControl);
		EnumAssemblyTypes(addSafeTypeCallback, logExceptions: true);
	}

	internal void InitializeCustomControlList(DataTable dt)
	{
		InitializeCustomControlListCallback addSafeTypeCallback = new InitializeCustomControlListCallback(this, dt);
		EnumAssemblyTypes(addSafeTypeCallback, logExceptions: false);
	}

	private void EnumAssemblyTypes(EnumSafeTypeCallback addSafeTypeCallback, bool logExceptions)
	{
		if (!(null != Assembly))
		{
			return;
		}
		Dictionary<Type, string> dictionary = null;
		foreach (string key in TypeInfoDictionary.Keys)
		{
			SafeTypeData safeTypeData = TypeInfoDictionary[key];
			try
			{
				Type type = Assembly.GetType(key, throwOnError: true, ignoreCase: false);
				if (dictionary == null)
				{
					dictionary = new Dictionary<Type, string>();
				}
				dictionary[type] = null;
				if (addSafeTypeCallback.IsTypeSafe(type, safeTypeData))
				{
					addSafeTypeCallback.AddSafeType(type, safeTypeData);
				}
				else
				{
					addSafeTypeCallback.AddUnSafeType(type, safeTypeData);
				}
			}
			catch (Exception ex)
			{
				try
				{
					if (logExceptions)
					{
						ULS.SendTraceTag(1701671988u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Error initializing Safe control - Assembly:" + Assembly.FullName + " TypeName: " + key + " Error: " + ex.Message);
					}
				}
				catch
				{
				}
				if (safeTypeData != null && !safeTypeData.IsSafe)
				{
					throw new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize"));
				}
			}
		}
		if (!_hasSafeWildcardNamepace)
		{
			return;
		}
		Type[] array = null;
		try
		{
			array = Assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex2)
		{
			array = ex2.Types;
			if (logExceptions)
			{
				Exception[] loaderExceptions = ex2.LoaderExceptions;
				foreach (Exception ex3 in loaderExceptions)
				{
					ULS.SendTraceTag(1701671989u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, string.Concat("SafeControl load exception:", Assembly, " Exception: ", ex3.Message));
				}
			}
		}
		if (array == null)
		{
			return;
		}
		Type[] array2 = array;
		foreach (Type type2 in array2)
		{
			SafeTypeData value = null;
			try
			{
				if (null != type2 && type2.Namespace != null && WildCardNamespacesDictionary.TryGetValue(type2.Namespace, out value) && (dictionary == null || !dictionary.ContainsKey(type2)))
				{
					if (addSafeTypeCallback.IsTypeSafe(type2, value))
					{
						addSafeTypeCallback.AddSafeType(type2, value);
					}
					else
					{
						addSafeTypeCallback.AddUnSafeType(type2, value);
					}
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (Exception ex5)
			{
				try
				{
					if (logExceptions)
					{
						ULS.SendTraceTag(1701671990u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Error initializing Safe control - Assembly:" + Assembly.FullName + " TypeName: " + type2.FullName + " Error: " + ex5.Message);
					}
				}
				catch
				{
				}
				if (value != null && !value.IsSafe)
				{
					throw new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize"));
				}
			}
		}
	}

	internal SafeTypeData FindTypeEntryInfo(Type type)
	{
		return FindTypeEntryInfo(type.FullName, type.Namespace);
	}

	internal SafeTypeData FindTypeEntryInfo(string typeFullName, string typeNamespace)
	{
		SafeTypeData value = null;
		if (!TypeInfoDictionary.TryGetValue(typeFullName, out value))
		{
			WildCardNamespacesDictionary.TryGetValue(typeNamespace, out value);
		}
		return value;
	}

	internal void AddSafeControlTypeId(MD5HashProvider md5Provider, Dictionary<Guid, GuidMapToTypeEntry> guidTable, SafeTypeData safeTypeData, Type type)
	{
		if (!type.IsPublic || type.IsAbstract || !typeof(System.Web.UI.WebControls.WebParts.WebPart).IsAssignableFrom(type) || !(type.GetConstructor(Type.EmptyTypes) != null) || type.Equals(typeof(SPUserCodeWebPart)))
		{
			return;
		}
		Guid typeId = SafeControls.GetTypeId(md5Provider, type, type.Assembly.FullName);
		if (guidTable.TryGetValue(typeId, out var value) && !type.Equals(value.Type))
		{
			throw new WebPartPageUserException(SPResource.GetString("BadGuid", type.FullName, type.Assembly.FullName, value.Type.FullName, value.Type.Assembly.FullName));
		}
		GuidMapToTypeEntry value2 = (guidTable[typeId] = new GuidMapToTypeEntry(type, safeTypeData.SafeForAppWeb));
		List<string> list = new List<string>();
		foreach (SafeControlConfigTypeEntry safeControlConfigTypeEntry in safeTypeData.SafeControlConfigTypeEntries)
		{
			string assemblyNormalizedName = safeControlConfigTypeEntry.GetAssemblyNormalizedName();
			if (list.Contains(assemblyNormalizedName))
			{
				continue;
			}
			list.Add(assemblyNormalizedName);
			if (string.Compare(assemblyNormalizedName, type.Assembly.FullName, StringComparison.Ordinal) != 0)
			{
				typeId = SafeControls.GetTypeId(md5Provider, type, assemblyNormalizedName);
				if (guidTable.TryGetValue(typeId, out value))
				{
					throw new WebPartPageUserException(SPResource.GetString("BadGuid", type.FullName, type.Assembly.FullName, value.Type.FullName, value.Type.Assembly.FullName));
				}
				guidTable[typeId] = value2;
			}
		}
	}
}
