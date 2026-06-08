using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;

namespace Microsoft.AnalysisServices.Core;

[Guid("8E07D707-BC6D-4CFD-B1CA-6DC220AB795F")]
internal static class Utils
{
	internal const string LocalDataSourceID = ".";

	internal const int MaxMajorObjectsDepth = 10;

	private const string invalidCharsForServer_UserFriendly = "";

	private const string invalidCharsForDataSource_UserFriendly = ": / \\ * | ? \" ( ) [ ] { } < >";

	private const string invalidCharsForLevelAndAttribute_UserFriendly = ". , ; ' ` : / \\ * | ? \" & % $ ! + = [ ] { } < >";

	private const string invalidCharsForDimensionAndHierarchy_UserFriendly = ". , ; ' ` : / \\ * | ? \" & % $ ! + = ( ) [ ] { } < >";

	private const string invalidChars_UserFriendly = ". , ; ' ` : / \\ * | ? \" & % $ ! + = ( ) [ ] { } < >";

	internal const string PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8";

	internal const string DefaultStringValue = null;

	internal const int DefaultIntegerValue = 0;

	internal const double DefaultDoubleValue = 0.0;

	internal const long DefaultLongValue = 0L;

	internal const bool DefaultBoolValue = false;

	private const string DefaultNameOrID = "A";

	internal const string MeasuresDimensionID = "Measures";

	internal const long LargePartitionWithNoAggsThreshold = 500000L;

	internal const int DimensionsWithSingleAttributeThreshold = 10;

	internal const int MeasureGroupsThreshold = 15;

	internal const long LargeAttributeThreshold = 500000L;

	internal const long LargePartitionEstimatedRowsThreshold = 20000000L;

	internal const long LargePartitionEstimatedSizeThreshold = 262144000L;

	internal const long SmallPartitionEstimatedRowsThreshold = 2000000L;

	internal const long SmallPartitionEstimatedSizeThreshold = 52428800L;

	internal const int SmallPartitionMaxCount = 5;

	internal const int AggregationsPerPartitionThreshold = 500;

	internal const int NonKeyLargeAttributeMembers = 1000000;

	internal const int NonKeyLargeAttributePercent = 95;

	internal const long ParentChildKeyMembersThreshold = 500000L;

	internal const int ParentChildDimsWithOutlineCalcsThreshold = 3;

	private static readonly string[] invalidStrings;

	private static readonly char[] invalidCharsForServer;

	private static readonly char[] invalidCharsForDataSource;

	private static readonly char[] invalidCharsForLevelAndAttribute;

	private static readonly char[] invalidCharsForDimensionAndHierarchy;

	private static readonly char[] invalidChars;

	static Utils()
	{
		invalidStrings = new string[23]
		{
			"AUX", "CLOCK$", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8",
			"COM9", "CON", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8",
			"LPT9", "NUL", "PRN"
		};
		invalidCharsForServer = new char[0];
		invalidCharsForDataSource = new char[15]
		{
			':', '/', '\\', '*', '|', '?', '"', '(', ')', '[',
			']', '{', '}', '<', '>'
		};
		invalidCharsForLevelAndAttribute = new char[24]
		{
			'.', ',', ';', '\'', '`', ':', '/', '\\', '*', '|',
			'?', '"', '&', '%', '$', '!', '+', '=', '[', ']',
			'{', '}', '<', '>'
		};
		invalidCharsForDimensionAndHierarchy = new char[26]
		{
			'.', ',', ';', '\'', '`', ':', '/', '\\', '*', '|',
			'?', '"', '&', '%', '$', '!', '+', '=', '(', ')',
			'[', ']', '{', '}', '<', '>'
		};
		invalidChars = new char[26]
		{
			'.', ',', ';', '\'', '`', ':', '/', '\\', '*', '|',
			'?', '"', '&', '%', '$', '!', '+', '=', '(', ')',
			'[', ']', '{', '}', '<', '>'
		};
		byte[] publicKey = System.Reflection.Assembly.GetExecutingAssembly().GetName().GetPublicKey();
		if ("0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8" != new StrongNamePublicKeyBlob(publicKey).ToString())
		{
			throw new Exception("Internal failure: the AMO public key constant is different than the real public key !");
		}
	}

	internal static bool AreIDsEqual(string id1, string id2)
	{
		id1 = Trim(id1);
		id2 = Trim(id2);
		if (id1 == null || id2 == null)
		{
			return false;
		}
		return string.Compare(id1, id2, ignoreCase: true, CultureInfo.InvariantCulture) == 0;
	}

	internal static StringCollection Copy(StringCollection source, StringCollection dest)
	{
		if (dest == null)
		{
			throw new ArgumentNullException("dest");
		}
		dest.Clear();
		int i = 0;
		for (int count = source.Count; i < count; i++)
		{
			dest.Add(source[i]);
		}
		return dest;
	}

	internal static string Trim(string str)
	{
		if (str != null)
		{
			str = str.Trim();
			if (str.Length == 0)
			{
				str = null;
			}
		}
		return str;
	}

	internal static bool IsSyntacticallyValidName(string name, Type type, out string error)
	{
		return IsSyntacticallyValidName(name, type, ModelType.Multidimensional, 1050, out error);
	}

	internal static bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		int maxLength = 100;
		if (IsRelaxedNameValidation(modelType, compatibilityLevel))
		{
			maxLength = int.MaxValue;
		}
		return IsSyntacticallyValid(name, "Name", type, modelType, compatibilityLevel, maxLength, out error);
	}

	internal static bool IsSyntacticallyValidID(string id, Type type, out string error)
	{
		return IsSyntacticallyValid(id, "ID", type, ModelType.Multidimensional, 1050, 100, out error);
	}

	internal static bool IsRelaxedNameValidation(ModelType modelType, int compatibilityLevel)
	{
		if (modelType == ModelType.Default || compatibilityLevel == 0)
		{
			return true;
		}
		if (modelType == ModelType.Tabular)
		{
			return compatibilityLevel >= 1103;
		}
		return false;
	}

	private static bool IsSyntacticallyValid(string str, string propertyName, Type type, ModelType modelType, int compatibilityLevel, int maxLength, out string error)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		str = Trim(str);
		if (str == null)
		{
			error = SR.ValueIsRequired(propertyName);
			return false;
		}
		if (str.Length > maxLength)
		{
			error = SR.ValueIsTooLong(propertyName, str.Length, maxLength);
			return false;
		}
		char[] array = GetInvalidChars(type, propertyName, modelType, compatibilityLevel);
		if (str.IndexOfAny(array) != -1)
		{
			error = SR.ValueHasInvalidCharacters(propertyName, GetInvalidCharsAsUserFriendlyString(array));
			return false;
		}
		error = null;
		return true;
	}

	internal static bool IsValidName(string name, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection col, out string error)
	{
		return col?.IsValidName(name, type, modelType, compatibilityLevel, out error) ?? IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, out error);
	}

	internal static string GetSyntacticallyValidName(string baseName, Type type, ModelType modelType, int compatibilityLevel)
	{
		return GetSyntacticallyValid(baseName, type, "Name", modelType, compatibilityLevel, 100);
	}

	internal static string GetNewID(string idPrefix, Type itemsType)
	{
		idPrefix = ((idPrefix != null) ? GetSyntacticallyValidID(idPrefix, itemsType) : itemsType.Name);
		if (!IsSyntacticallyValidID(idPrefix, itemsType, out var error))
		{
			StringGenerator stringGenerator = new StringGenerator(idPrefix, 100);
			for (string next = stringGenerator.Next; next != null; next = stringGenerator.Next)
			{
				if (IsSyntacticallyValidID(next, itemsType, out error))
				{
					return next;
				}
			}
			throw new Exception();
		}
		return idPrefix;
	}

	internal static string GetSyntacticallyValidID(string baseID, Type type)
	{
		return GetSyntacticallyValid(baseID, type, "ID", ModelType.Multidimensional, 1050, 100);
	}

	private static string GetSyntacticallyValid(string str, Type type, string propertyName, ModelType modelType, int compatibilityLevel, int maxLength)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		str = Trim(str);
		if (str == null)
		{
			return "A";
		}
		int i = 0;
		for (int length = str.Length; i < length; i++)
		{
			char c = str[i];
			if (char.IsControl(c))
			{
				str = str.Replace(c, ' ');
			}
		}
		char[] array = GetInvalidChars(type, propertyName, modelType, compatibilityLevel);
		int j = 0;
		for (int num = array.Length; j < num; j++)
		{
			str = str.Replace(array[j], ' ');
		}
		str = Trim(str);
		if (str == null)
		{
			return "A";
		}
		if (str.Length > maxLength)
		{
			str = str.Substring(0, maxLength).TrimEnd();
		}
		return str;
	}

	private static char[] GetInvalidChars(Type forType, string propertyName, ModelType modelType, int compatibilityLevel)
	{
		if (forType == typeof(Server) || forType.IsSubclassOf(typeof(Server)))
		{
			return invalidCharsForServer;
		}
		return invalidChars;
	}

	private static string GetInvalidCharsAsUserFriendlyString(char[] chars)
	{
		if (chars == invalidChars)
		{
			return ". , ; ' ` : / \\ * | ? \" & % $ ! + = ( ) [ ] { } < >";
		}
		if (chars == invalidCharsForDataSource)
		{
			return ": / \\ * | ? \" ( ) [ ] { } < >";
		}
		if (chars == invalidCharsForDimensionAndHierarchy)
		{
			return ". , ; ' ` : / \\ * | ? \" & % $ ! + = ( ) [ ] { } < >";
		}
		if (chars == invalidCharsForLevelAndAttribute)
		{
			return ". , ; ' ` : / \\ * | ? \" & % $ ! + = [ ] { } < >";
		}
		if (chars == invalidCharsForServer)
		{
			return "";
		}
		return null;
	}

	internal static XmlException CreateSerializationException(XmlReader xmlReader)
	{
		if (xmlReader is IXmlLineInfo)
		{
			IXmlLineInfo xmlLineInfo = (IXmlLineInfo)xmlReader;
			return new XmlException(SR.Serialization_UnexpectedElement(xmlReader.Name, xmlReader.NamespaceURI), null, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition);
		}
		return new XmlException(SR.Serialization_UnexpectedElement(xmlReader.Name, xmlReader.NamespaceURI));
	}

	internal static AmoException CreateItemNotFoundException(object keyValue, string keyPropertyName, string itemClassName)
	{
		return new AmoException((keyValue == null) ? SR.Collections_KeyIsNull(keyPropertyName, itemClassName) : SR.Collections_KeyNotFound(keyValue.ToString(), keyPropertyName, itemClassName));
	}

	internal static AmoException CreateParentMissingException(ModelComponent obj, Type parentType)
	{
		return new AmoException(SR.Parent_DirectOrIndirectIsMissing(obj.FriendlyName, parentType.Name));
	}

	internal static void CheckValidPath(string path)
	{
		if (path != null && -1 != path.IndexOfAny(Path.GetInvalidPathChars()))
		{
			throw new ArgumentException(SR.InvalidPath(path));
		}
	}
}
