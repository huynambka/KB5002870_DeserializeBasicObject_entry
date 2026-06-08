using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class SPSerializationBinderBase : SerializationBinder
{
	private bool m_controlCompatMode;

	private static Dictionary<string, string> s_tokenHandledDictionary;

	internal bool ControlCompatMode => m_controlCompatMode;

	internal SPSerializationBinderBase()
	{
		m_controlCompatMode = SafeModeSettings.SafeModeDefaults.ControlCompatMode;
	}

	protected abstract void IsAllowedType(Type type);

	public override Type BindToType(string assemblyName, string typeName)
	{
		Type type = null;
		if (!string.IsNullOrEmpty(assemblyName))
		{
			Assembly assembly = Assembly.Load(assemblyName);
			type = assembly.GetType(typeName, throwOnError: true);
		}
		else
		{
			type = Type.GetType(typeName, throwOnError: true);
		}
		CheckIfAllowedType(type);
		return type;
	}

	public override void BindToName(Type serializedType, out string assembly, out string typeName)
	{
		assembly = null;
		typeName = null;
		CheckIfAllowedType(serializedType);
	}

	private void CheckIfAllowedType(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (!type.IsEnum && !IsTokenHandledType(type))
		{
			IsAllowedType(type);
		}
	}

	private bool IsTokenHandledType(Type type)
	{
		Dictionary<string, string> tokenHandledTypeDictionary = GetTokenHandledTypeDictionary();
		if (tokenHandledTypeDictionary != null)
		{
			string key = MakeTypeInfoCacheKey(type);
			if (tokenHandledTypeDictionary.TryGetValue(key, out var _))
			{
				return true;
			}
		}
		return false;
	}

	private static Dictionary<string, string> GetTokenHandledTypeDictionary()
	{
		if (s_tokenHandledDictionary == null)
		{
			s_tokenHandledDictionary = BuildTokenHandledTypeDictionary();
		}
		return s_tokenHandledDictionary;
	}

	private static Dictionary<string, string> BuildTokenHandledTypeDictionary()
	{
		Type[] array = new Type[23]
		{
			typeof(object),
			typeof(short),
			typeof(int),
			typeof(string),
			typeof(bool),
			typeof(byte),
			typeof(char),
			typeof(DateTime),
			typeof(double),
			typeof(float),
			typeof(Color),
			typeof(Pair),
			typeof(Triplet),
			typeof(Array),
			typeof(ArrayList),
			typeof(Hashtable),
			typeof(HybridDictionary),
			typeof(Unit),
			typeof(IndexedString),
			typeof(Type),
			typeof(Nullable),
			typeof(Nullable<>),
			typeof(Guid)
		};
		Dictionary<string, string> dictionary = new Dictionary<string, string>(array.Length);
		Type[] array2 = array;
		foreach (Type type in array2)
		{
			dictionary.Add(MakeTypeInfoCacheKey(type), null);
		}
		new ReflectionPermission(PermissionState.Unrestricted).Assert();
		try
		{
			Assembly assembly = typeof(string).Assembly;
			AddInternalAssemblyTypeToTokens(dictionary, assembly, "System.RuntimeType");
			AddInternalAssemblyTypeToTokens(dictionary, assembly, "System.UnitySerializationHolder");
			return dictionary;
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
	}

	private static string MakeTypeInfoCacheKey(Type type)
	{
		return type.Assembly.FullName + '|' + type.Namespace + '|' + type.Name;
	}

	private static void AddInternalAssemblyTypeToTokens(Dictionary<string, string> tokenDictionary, Assembly assembly, string typeFullName)
	{
		Type type = assembly.GetType(typeFullName, throwOnError: false);
		if (null == type)
		{
			ULS.SendTraceTag(3981592u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Failed to GetType to Add to serialization token dictionary for type. {0}", typeFullName);
		}
		else
		{
			tokenDictionary.Add(MakeTypeInfoCacheKey(type), null);
		}
	}
}
