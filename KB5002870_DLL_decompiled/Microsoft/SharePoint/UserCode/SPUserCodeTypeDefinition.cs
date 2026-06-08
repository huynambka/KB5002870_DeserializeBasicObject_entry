using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeTypeDefinition : SPAutoSerializingObject, IEquatable<SPUserCodeTypeDefinition>
{
	private const string SharePointAssemblyFullyQualifiedName = "Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	[Persisted]
	private string m_moduleFileName;

	[Persisted]
	private string m_typeName;

	[Persisted]
	private string m_typeNamespace;

	[Persisted]
	private bool m_isSafe;

	[Persisted]
	private bool m_shouldIgnore;

	private static Dictionary<string, string> s_supportedIgnoredModules;

	public string TypeNamespace => m_typeNamespace;

	public string TypeName => m_typeName;

	public string ModuleFileName => m_moduleFileName;

	public bool IsSafe => m_isSafe;

	public bool ShouldIgnore => m_shouldIgnore;

	internal bool IsWildCard => TypeNameIsWildCard(m_typeName);

	private static Dictionary<string, string> SupportedIgnoredModules
	{
		get
		{
			if (s_supportedIgnoredModules == null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				dictionary.Add("mscorlib.dll", null);
				dictionary.Add("Microsoft.SharePoint.dll", "Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				Interlocked.CompareExchange(ref s_supportedIgnoredModules, dictionary, null);
			}
			return s_supportedIgnoredModules;
		}
	}

	public SPUserCodeTypeDefinition()
	{
	}

	public bool Equals(SPUserCodeTypeDefinition typeDefinition)
	{
		if (object.ReferenceEquals(typeDefinition, null))
		{
			return false;
		}
		if (string.Compare(typeDefinition.ModuleFileName, m_moduleFileName, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(typeDefinition.TypeNamespace, m_typeNamespace, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(typeDefinition.TypeName, m_typeName, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	public static bool operator ==(SPUserCodeTypeDefinition typeDefinition1, SPUserCodeTypeDefinition typeDefinition2)
	{
		if (object.ReferenceEquals(typeDefinition1, null) && object.ReferenceEquals(typeDefinition2, null))
		{
			return true;
		}
		if (object.ReferenceEquals(typeDefinition1, null))
		{
			return false;
		}
		return typeDefinition1.Equals(typeDefinition2);
	}

	public static bool operator !=(SPUserCodeTypeDefinition typeDefinition1, SPUserCodeTypeDefinition typeDefinition2)
	{
		return !(typeDefinition1 == typeDefinition2);
	}

	public override bool Equals(object typeDefintionObject)
	{
		SPUserCodeTypeDefinition sPUserCodeTypeDefinition = typeDefintionObject as SPUserCodeTypeDefinition;
		if (object.ReferenceEquals(sPUserCodeTypeDefinition, null))
		{
			return false;
		}
		return Equals(sPUserCodeTypeDefinition);
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	private static void Validate(string moduleFileName, string typeNamespace, string typeName, bool shouldIgnore)
	{
		char[] anyOf = new char[2] { '|', '*' };
		int num = 0;
		num = moduleFileName.IndexOfAny(anyOf);
		if (-1 != num)
		{
			throw new ArgumentException(SPResource.GetString("ContainsIllegalChar", moduleFileName, moduleFileName[num]));
		}
		num = typeNamespace.IndexOfAny(anyOf);
		if (-1 != num)
		{
			throw new ArgumentException(SPResource.GetString("ContainsIllegalChar", typeNamespace, typeNamespace[num]));
		}
		num = typeName.IndexOfAny(new char[1] { '|' });
		if (-1 != num)
		{
			throw new ArgumentException(SPResource.GetString("ContainsIllegalChar", typeName, typeName[num]));
		}
		if (!moduleFileName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(SPResource.GetString("SPUserCodeTypeDefinitionModuleFilenNameMustEndWithDll"));
		}
		if (shouldIgnore)
		{
			if (TypeNameIsWildCard(typeName))
			{
				throw new ArgumentException(SPResource.GetString("SPUserCodeTypeDefinitionCannotIgnoreWildcard"));
			}
			LoadType(moduleFileName, typeNamespace, typeName);
		}
	}

	public SPUserCodeTypeDefinition(string moduleFileName, string typeNamespace, string typeName, bool isSafe)
	{
		Initialize(moduleFileName, typeNamespace, typeName, isSafe, shouldIgnore: false);
	}

	public SPUserCodeTypeDefinition(string moduleFileName, string typeNamespace, string typeName, bool isSafe, bool shouldIgnore)
	{
		Initialize(moduleFileName, typeNamespace, typeName, isSafe, shouldIgnore);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Module=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"{3}\" Ignore=\"{4}\"", m_moduleFileName, m_typeNamespace, m_typeName, m_isSafe, m_shouldIgnore);
	}

	internal string ConvertToString()
	{
		if (string.IsNullOrEmpty(m_moduleFileName) || string.IsNullOrEmpty(m_typeNamespace) || string.IsNullOrEmpty(m_typeName))
		{
			return null;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}", m_moduleFileName, m_typeNamespace, m_typeName, m_isSafe, m_shouldIgnore);
	}

	internal static string[] ConvertToArray(List<SPUserCodeTypeDefinition> typeDefinitions)
	{
		string[] array = null;
		if (typeDefinitions == null || typeDefinitions.Count == 0)
		{
			ULS.SendTraceTag(4813186u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "No SPUserCodeTypeDefinition(s) to serialize.");
			return null;
		}
		array = new string[typeDefinitions.Count];
		int num = 0;
		foreach (SPUserCodeTypeDefinition typeDefinition in typeDefinitions)
		{
			string text = typeDefinition.ConvertToString();
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(4813187u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Converted SPUserCodeTypeDefinition {0} to serialized format, but a field could not be serialized. The type definition will be ignored.", typeDefinition.ToString());
				continue;
			}
			array[num] = text;
			ULS.SendTraceTag(4813188u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Converted SPUserCodeTypeDefinition {0} to serialized format: {1}.", typeDefinition.ToString(), text);
			num++;
		}
		return array;
	}

	internal static List<SPUserCodeTypeDefinition> ConvertFromArray(string[] serializedFormat)
	{
		List<SPUserCodeTypeDefinition> list = null;
		if (serializedFormat == null || serializedFormat.Length == 0)
		{
			ULS.SendTraceTag(17118740u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "No serialized formatted SPUserCodeTypeDefinition(s) to convert.");
			return null;
		}
		char[] separator = new char[1] { '|' };
		list = new List<SPUserCodeTypeDefinition>();
		foreach (string text in serializedFormat)
		{
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(17118741u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Unable to convert serialized format {0} to a new SPUserCodeTypeDefinition object because the serialized item is empty or null.");
				continue;
			}
			string[] array = text.Split(separator, 5, StringSplitOptions.RemoveEmptyEntries);
			if (array != null && 5 == array.Length)
			{
				bool isSafe = false;
				if (string.Compare("True", array[3], StringComparison.OrdinalIgnoreCase) == 0)
				{
					isSafe = true;
				}
				bool shouldIgnore = false;
				if (string.Compare("True", array[4], StringComparison.OrdinalIgnoreCase) == 0)
				{
					shouldIgnore = true;
				}
				SPUserCodeTypeDefinition sPUserCodeTypeDefinition = new SPUserCodeTypeDefinition(array[0], array[1], array[2], isSafe, shouldIgnore);
				ULS.SendTraceTag(17118742u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Converted serialized format {0} to a new SPUserCodeTypeDefinition {1}.", text, sPUserCodeTypeDefinition.ToString());
				list.Add(sPUserCodeTypeDefinition);
			}
			else
			{
				ULS.SendTraceTag(17118743u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Unable to convert serialized format {0} to a new SPUserCodeTypeDefinition object.", text);
			}
		}
		return list;
	}

	internal static string GenerateTypeDefinitionKey(SPUserCodeTypeDefinition typeDefinitionToGetKeyFrom)
	{
		if (null == typeDefinitionToGetKeyFrom)
		{
			throw new ArgumentNullException("typeDefinitionToGetKeyFrom");
		}
		return typeDefinitionToGetKeyFrom.ModuleFileName + "." + typeDefinitionToGetKeyFrom.TypeNamespace + "." + typeDefinitionToGetKeyFrom.TypeName;
	}

	internal static string GenerateTypeDefinitionKey(Type typeToGetKeyFrom)
	{
		if (null == typeToGetKeyFrom)
		{
			throw new ArgumentNullException("typeToGetKeyFrom");
		}
		return typeToGetKeyFrom.Module.Name + "." + typeToGetKeyFrom.Namespace + "." + typeToGetKeyFrom.Name;
	}

	internal static Type LoadType(string module, string typeNamespace, string typeName)
	{
		Type type = null;
		if (string.IsNullOrEmpty(module))
		{
			throw new ArgumentNullException("module");
		}
		if (string.IsNullOrEmpty(typeNamespace))
		{
			throw new ArgumentNullException("typeNamespace");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentNullException("typeName");
		}
		string fullyQualifiedAssemblyName = null;
		if (!IsSupportedIgnoredModule(module, out fullyQualifiedAssemblyName))
		{
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<string, string> supportedIgnoredModules = SupportedIgnoredModules;
			foreach (KeyValuePair<string, string> item in supportedIgnoredModules)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[1] { item.Key });
			}
			throw new ArgumentException(SPResource.GetString("SPUserCodeTypeDefinitionCannotIgnoreAssemblyNotSupported", stringBuilder));
		}
		string text = typeNamespace + "." + typeName;
		if (!string.IsNullOrEmpty(fullyQualifiedAssemblyName))
		{
			text = text + "," + fullyQualifiedAssemblyName;
		}
		return Type.GetType(text, throwOnError: true, ignoreCase: true);
	}

	private void Initialize(string moduleFileName, string typeNamespace, string typeName, bool isSafe, bool shouldIgnore)
	{
		if (string.IsNullOrEmpty(moduleFileName))
		{
			throw new ArgumentNullException("moduleFileName");
		}
		if (string.IsNullOrEmpty(typeNamespace))
		{
			throw new ArgumentNullException("typeNamespace");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentNullException("typeName");
		}
		string moduleFileName2 = moduleFileName.Trim();
		string typeNamespace2 = typeNamespace.Trim();
		string typeName2 = typeName.Trim();
		Validate(moduleFileName2, typeNamespace2, typeName2, shouldIgnore);
		m_moduleFileName = moduleFileName2;
		m_typeNamespace = typeNamespace2;
		m_typeName = typeName2;
		m_isSafe = isSafe;
		m_shouldIgnore = shouldIgnore;
	}

	private static bool TypeNameIsWildCard(string typeName)
	{
		if (string.IsNullOrWhiteSpace(typeName))
		{
			return false;
		}
		return typeName.Equals("*", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsSupportedIgnoredModule(string moduleName, out string fullyQualifiedAssemblyName)
	{
		fullyQualifiedAssemblyName = null;
		if (string.IsNullOrEmpty(moduleName))
		{
			throw new ArgumentNullException("moduleName");
		}
		Dictionary<string, string> supportedIgnoredModules = SupportedIgnoredModules;
		foreach (KeyValuePair<string, string> item in supportedIgnoredModules)
		{
			if (moduleName.Equals(item.Key, StringComparison.OrdinalIgnoreCase))
			{
				fullyQualifiedAssemblyName = item.Value;
				return true;
			}
		}
		return false;
	}
}
