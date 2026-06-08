using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("140A51B7-0409-4bf2-B6FE-06408F517C3F")]
public static class Utils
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

	internal static readonly int AttributeTypeCategorySize;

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
		AttributeTypeCategorySize = Enum.GetValues(typeof(DimensionType)).Length;
		byte[] publicKey = System.Reflection.Assembly.GetExecutingAssembly().GetName().GetPublicKey();
		if ("0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8" != new StrongNamePublicKeyBlob(publicKey).ToString())
		{
			throw new Exception("Internal failure: the AMO public key constant is different than the real public key !");
		}
	}

	internal static bool IsEnterpriseEdition(ServerEdition serverEdition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if ((int)serverEdition != 2 && (int)serverEdition != 3 && (int)serverEdition != 4 && (int)serverEdition != 5 && (int)serverEdition != 10 && (int)serverEdition != 11 && (int)serverEdition != 12 && (int)serverEdition != 13 && (int)serverEdition != 6)
		{
			return (int)serverEdition == 7;
		}
		return true;
	}

	internal static bool IsStandardEdition(ServerEdition serverEdition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if ((int)serverEdition != 0)
		{
			return (int)serverEdition == 1;
		}
		return true;
	}

	internal static bool AreIDsEqual(string id1, string id2)
	{
		return Utils.AreIDsEqual(id1, id2);
	}

	internal static bool AreTrimmedIDsEqual(string id1, string id2)
	{
		if (id1 == null || id2 == null)
		{
			return false;
		}
		return string.Compare(id1, id2, ignoreCase: true, CultureInfo.InvariantCulture) == 0;
	}

	internal static BindingTestingResult TestBinding(DataTableCollection tables, string tableName, string columnName)
	{
		if (tableName == null)
		{
			return BindingTestingResult.InvalidTable;
		}
		if (!tables.Contains(tableName))
		{
			return BindingTestingResult.InvalidTable;
		}
		if (columnName == null)
		{
			return BindingTestingResult.InvalidColumn;
		}
		if (!tables[tableName].Columns.Contains(columnName))
		{
			return BindingTestingResult.InvalidColumn;
		}
		return BindingTestingResult.Success;
	}

	public static bool IsSyntacticallyValidName(string name, Type type, out string error)
	{
		return IsSyntacticallyValidName(name, type, (ModelType)0, 1050, out error);
	}

	public static bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		int maxLength = 100;
		if (type == typeof(Server) && IsRelaxedNameValidation(modelType, compatibilityLevel))
		{
			maxLength = int.MaxValue;
		}
		return IsSyntacticallyValid(name, "Name", type, modelType, compatibilityLevel, maxLength, out error);
	}

	public static bool IsSyntacticallyValidID(string id, Type type, out string error)
	{
		return IsSyntacticallyValid(id, "ID", type, (ModelType)0, 1050, 100, out error);
	}

	private static bool IsRelaxedNameValidation(ModelType modelType, int compatibilityLevel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsRelaxedNameValidation(modelType, compatibilityLevel);
	}

	private static bool IsSyntacticallyValid(string str, string propertyName, Type type, ModelType modelType, int compatibilityLevel, int maxLength, out string error)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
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
		if (str == "." && type.IsSubclassOf(typeof(DataSource)))
		{
			error = SR.ValueCannotBeReservedString(propertyName, ".");
			return false;
		}
		if ((type == typeof(Dimension) || type == typeof(CubeDimension)) && AreIDsEqual(str, "Measures"))
		{
			error = SR.ValueCannotBeReservedString(propertyName, "Measures");
			return false;
		}
		if (string.CompareOrdinal(propertyName, "Name") != 0 || !IsRelaxedNameValidation(modelType, compatibilityLevel) || (type != typeof(Level) && type != typeof(Hierarchy) && type != typeof(DimensionAttribute) && type != typeof(AttributeRelationship) && type != typeof(Measure) && type != typeof(Kpi)))
		{
			int i = 0;
			for (int num = invalidStrings.Length; i < num; i++)
			{
				if (string.Compare(str, invalidStrings[i], ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					error = SR.ValueCannotBeReservedString(propertyName, invalidStrings[i]);
					return false;
				}
			}
		}
		char[] array = GetInvalidChars(type, propertyName, modelType, compatibilityLevel);
		if (str.IndexOfAny(array) != -1)
		{
			error = SR.ValueHasInvalidCharacters(propertyName, GetInvalidCharsAsUserFriendlyString(array));
			return false;
		}
		if (type == typeof(AttributeRelationship) && propertyName == "Name")
		{
			switch (str.ToUpper(CultureInfo.InvariantCulture))
			{
			case ".":
			case "KEY":
			case "(ALL)":
			case "NAME":
			case "ID":
			case "CHILDREN_CARDINALITY":
			case "DIMENSION_UNIQUE_NAME":
			case "HIERARCHY_UNIQUE_NAME":
			case "IS_DATAMEMBER":
			case "LEVEL_NUMBER":
			case "LEVEL_UNIQUE_NAME":
			case "MEMBER_CAPTION":
			case "MEMBER_NAME":
			case "MEMBER_TYPE":
			case "MEMBER_UNIQUE_NAME":
			case "PARENT_COUNT":
			case "PARENT_LEVEL":
			case "SKIPPED_LEVELS":
			case "UNIQUE_NAME":
			case "UNARY_OPERATOR":
			case "PARENT_UNIQUE_NAME":
			case "LCID":
			case "CUSTOM_ROLLUP":
			case "CUSTOM_ROLLUP_PROPERTIES":
			case "ACTION_TYPE":
			case "MEMBER_VALUE":
				error = SR.ValueCannotBeReservedString(propertyName, str);
				return false;
			}
		}
		error = null;
		return true;
	}

	internal static bool IsValidName(string name, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection col, out string error)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (col == null)
		{
			return IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, out error);
		}
		return col.IsValidName(name, type, modelType, compatibilityLevel, ref error);
	}

	public static string GetSyntacticallyValidName(string baseName, Type type)
	{
		return GetSyntacticallyValidName(baseName, type, (ModelType)0, 1050);
	}

	public static string GetSyntacticallyValidName(string baseName, Type type, ModelType modelType, int compatibilityLevel)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		string syntacticallyValid = GetSyntacticallyValid(baseName, type, "Name", modelType, compatibilityLevel, 100);
		if (type == typeof(AttributeRelationship))
		{
			switch (syntacticallyValid.ToUpper(CultureInfo.InvariantCulture))
			{
			case ".":
				return SR.AttributeRelationship;
			case "KEY":
			case "(ALL)":
			case "NAME":
			case "ID":
			case "CHILDREN_CARDINALITY":
			case "DIMENSION_UNIQUE_NAME":
			case "HIERARCHY_UNIQUE_NAME":
			case "IS_DATAMEMBER":
			case "LEVEL_NUMBER":
			case "LEVEL_UNIQUE_NAME":
			case "MEMBER_CAPTION":
			case "MEMBER_NAME":
			case "MEMBER_TYPE":
			case "MEMBER_UNIQUE_NAME":
			case "PARENT_COUNT":
			case "PARENT_LEVEL":
			case "SKIPPED_LEVELS":
			case "UNIQUE_NAME":
			case "UNARY_OPERATOR":
			case "PARENT_UNIQUE_NAME":
			case "LCID":
			case "CUSTOM_ROLLUP":
			case "CUSTOM_ROLLUP_PROPERTIES":
			case "ACTION_TYPE":
			case "MEMBER_VALUE":
				return SR.AttributeRelationshipNameFromReservedName(syntacticallyValid);
			default:
				return syntacticallyValid;
			}
		}
		return syntacticallyValid;
	}

	internal static string GetNewID(string idPrefix, Type itemsType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		idPrefix = ((idPrefix != null) ? GetSyntacticallyValidID(idPrefix, itemsType) : itemsType.Name);
		if (!IsSyntacticallyValidID(idPrefix, itemsType, out var error))
		{
			StringGenerator val = new StringGenerator(idPrefix, 100);
			for (string next = val.Next; next != null; next = val.Next)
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

	public static string GetSyntacticallyValidID(string baseID, Type type)
	{
		return GetSyntacticallyValid(baseID, type, "ID", (ModelType)0, 1050, 100);
	}

	private static string GetSyntacticallyValid(string str, Type type, string propertyName, ModelType modelType, int compatibilityLevel, int maxLength)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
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
		if (str == "." && type.IsSubclassOf(typeof(DataSource)))
		{
			return "A";
		}
		if (string.CompareOrdinal(propertyName, "Name") != 0 || !IsRelaxedNameValidation(modelType, compatibilityLevel) || (type != typeof(Level) && type != typeof(Hierarchy) && type != typeof(DimensionAttribute) && type != typeof(AttributeRelationship) && type != typeof(Measure) && type != typeof(Kpi)))
		{
			switch (str.ToUpper(CultureInfo.InvariantCulture))
			{
			case "AUX":
				return "AUXIL";
			case "CLOCK$":
				return "CLOCK";
			case "CON":
				return "CONS";
			case "NUL":
				return "NULL";
			case "PRN":
				return "PRNT";
			}
			for (int k = 1; k <= 9; k++)
			{
				if (string.Compare(str, "COM" + k, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return "COM " + k;
				}
				if (string.Compare(str, "LPT" + k, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return "LPT " + k;
				}
			}
		}
		if (str.Length > maxLength)
		{
			str = str.Substring(0, maxLength).TrimEnd();
		}
		if ((type == typeof(Dimension) || type == typeof(CubeDimension)) && AreIDsEqual(str, "Measures"))
		{
			return "A";
		}
		return str;
	}

	private static char[] GetInvalidChars(Type forType, string propertyName, ModelType modelType, int compatibilityLevel)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (forType == typeof(Server))
		{
			return invalidCharsForServer;
		}
		if (forType == typeof(DataSource) || forType.IsSubclassOf(typeof(DataSource)))
		{
			return invalidCharsForDataSource;
		}
		if (forType == typeof(Dimension) || forType == typeof(CubeDimension))
		{
			return invalidCharsForDimensionAndHierarchy;
		}
		if (string.CompareOrdinal(propertyName, "Name") == 0 && IsRelaxedNameValidation(modelType, compatibilityLevel))
		{
			if (forType == typeof(Level) || forType == typeof(Hierarchy) || forType == typeof(DimensionAttribute) || forType == typeof(AttributeRelationship) || forType == typeof(Measure) || forType == typeof(Kpi))
			{
				return new char[0];
			}
		}
		else
		{
			if (forType == typeof(Level) || forType == typeof(Hierarchy) || forType == typeof(DimensionAttribute))
			{
				return invalidCharsForLevelAndAttribute;
			}
			if (forType == typeof(Measure) || forType == typeof(Kpi))
			{
				return invalidChars;
			}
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

	internal static StringCollection GetCollectionFromArray(string[] a)
	{
		StringCollection stringCollection = new StringCollection();
		stringCollection.AddRange(a);
		return stringCollection;
	}

	internal static string GetLocalizedList(StringCollection items)
	{
		if (items == null)
		{
			throw new ArgumentNullException();
		}
		int count = items.Count;
		string text = null;
		if (count == 0)
		{
			return null;
		}
		text = ValidationSR.ListStart(items[0]);
		for (int i = 1; i < count; i++)
		{
			text = ValidationSR.List(text, items[i]);
		}
		return text;
	}

	internal static string GetLocalizedList(ArrayList namedComponents)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (namedComponents == null)
		{
			throw new ArgumentNullException();
		}
		int count = namedComponents.Count;
		string text = null;
		if (count == 0)
		{
			return null;
		}
		text = ValidationSR.ListStart(((NamedComponent)namedComponents[0]).Name);
		for (int i = 1; i < count; i++)
		{
			text = ValidationSR.List(text, ((NamedComponent)namedComponents[i]).Name);
		}
		return text;
	}

	internal static string GetLocalizedList(params Type[] types)
	{
		if (types == null || types.Length == 0)
		{
			return string.Empty;
		}
		int num = types.Length;
		string text = null;
		text = ValidationSR.ListStart(types[0].Name);
		for (int i = 1; i < num; i++)
		{
			text = ValidationSR.List(text, types[i].Name);
		}
		return text;
	}

	internal static void RemoveIdFromCollection(StringCollection col, string id)
	{
		for (int num = col.Count - 1; num >= 0; num--)
		{
			if (string.Compare(Trim(col[num]), id, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				col.RemoveAt(num);
			}
		}
	}

	public static void Serialize(XmlWriter xmlWriter, MajorObject obj, bool writeReadOnlyProperties)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		SerializationUtil.Utility.GetSerializer(writeMajorChildren: true, writeReadOnlyProperties).SerializeComponent(xmlWriter, ((IMajorObject)obj).BaseType, (IComponent)obj);
	}

	public static MajorObject Deserialize(XmlReader xmlReader, MajorObject obj)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		XmlaReader val = new XmlaReader(xmlReader, (XmlaClient)null, new NamespacesMgr());
		MajorObject val2 = (MajorObject)SerializationUtil.Utility.GetSerializerFullWithReadOnly().DeserializeComponent((IDesignerSerializationManager)null, (XmlReader)(object)val, ((IMajorObject)obj).BaseType);
		if (val2 == null)
		{
			return null;
		}
		val2.CopyTo(obj, true);
		return obj;
	}

	internal static void ValidateColumnBinding(ValidationErrorCollection errors, IModelComponent obj, ColumnBinding binding, DataTableCollection tables, string propertyName, int index)
	{
		if (tables == null)
		{
			return;
		}
		if (binding.TableID == null)
		{
			if (index == -1)
			{
				errors.Add(obj, ValidationSR.DataItem_Source_UndefinedTable(propertyName));
			}
			else
			{
				errors.Add(obj, ValidationSR.DataItems_Source_UndefinedTable(propertyName, index));
			}
			return;
		}
		if (binding.ColumnID == null)
		{
			if (index == -1)
			{
				errors.Add(obj, ValidationSR.DataItem_Source_UndefinedColumn(propertyName));
			}
			else
			{
				errors.Add(obj, ValidationSR.DataItems_Source_UndefinedColumn(propertyName, index));
			}
			return;
		}
		DataTable dataTable = tables[binding.TableID];
		if (dataTable == null)
		{
			if (index == -1)
			{
				errors.Add(obj, ValidationSR.DataItem_Source_InvalidTable(propertyName, binding.TableID));
			}
			else
			{
				errors.Add(obj, ValidationSR.DataItems_Source_InvalidTable(propertyName, index, binding.TableID));
			}
		}
		else if (!dataTable.Columns.Contains(binding.ColumnID))
		{
			if (index == -1)
			{
				errors.Add(obj, ValidationSR.DataItem_Source_InvalidColumn(propertyName, binding.TableID, binding.ColumnID));
			}
			else
			{
				errors.Add(obj, ValidationSR.DataItems_Source_InvalidColumn(propertyName, index, binding.TableID, binding.ColumnID));
			}
		}
	}

	internal static bool ValidateDataItems(ValidationErrorCollection errors, IModelComponent obj, string propertyName, DataItemCollection dataItems, DataTableCollection tables, out bool allDataItemsAreInTheSameTable, out string dataItemsTableName)
	{
		int count = errors.Count;
		allDataItemsAreInTheSameTable = true;
		dataItemsTableName = null;
		int i = 0;
		for (int count2 = dataItems.Count; i < count2; i++)
		{
			DataItem dataItem = dataItems[i];
			Binding source = dataItem.Source;
			if (dataItem.DataType == OleDbType.Binary)
			{
				errors.Add(obj, ValidationSR.DataItems_DataType_IsInvalid(propertyName, i, dataItem.DataType.ToString()));
			}
			if (source == null)
			{
				errors.Add(obj, ValidationSR.DataItems_Source_NotSpecified(propertyName, i));
			}
			else if (source is ColumnBinding)
			{
				if (dataItemsTableName == null)
				{
					dataItemsTableName = ((ColumnBinding)source).TableID;
				}
				else if (string.Compare(dataItemsTableName, ((ColumnBinding)source).TableID, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
				{
					allDataItemsAreInTheSameTable = false;
				}
				ValidateColumnBinding(errors, obj, (ColumnBinding)source, tables, propertyName, i);
			}
			else
			{
				string localizedList = GetLocalizedList(AllowedBindingsHelper.GetAllowedBindingTypes(obj, propertyName));
				errors.Add(obj, ValidationSR.DataItems_Source_InvalidType(propertyName, i, source.GetType().Name, localizedList));
			}
		}
		if (!allDataItemsAreInTheSameTable)
		{
			dataItemsTableName = null;
			errors.Add(obj, ValidationSR.DataItems_AllNeedToBeInTheSameTable(propertyName));
		}
		return count == errors.Count;
	}

	internal static PathSearchResult CheckIfPathExists(DataTableCollection tables, string fromTable, string toTable)
	{
		return CheckIfPathExists(tables[fromTable], tables[toTable]);
	}

	internal static PathSearchResult CheckIfPathExists(DataTable from, DataTable to)
	{
		if (from == null || to == null)
		{
			return PathSearchResult.InexistentTable;
		}
		if (from == to)
		{
			return PathSearchResult.SameTable;
		}
		DataSet dataSet = from.DataSet;
		if (dataSet == null || dataSet.Relations.Count == 0)
		{
			return PathSearchResult.None;
		}
		DataRelationCollection[] array = new DataRelationCollection[dataSet.Relations.Count + 1];
		int[] array2 = new int[array.Length];
		Hashtable hashtable = new Hashtable(array.Length);
		int num = 0;
		DataRelationCollection dataRelationCollection = null;
		dataRelationCollection = (array[0] = from.ParentRelations);
		array2[0] = 0;
		int num2 = 0;
		int num3 = 0;
		while (true)
		{
			if (dataRelationCollection.Count <= num3)
			{
				num2--;
				if (num2 < 0)
				{
					break;
				}
				dataRelationCollection = array[num2];
				num3 = array2[num2];
				hashtable.Remove(dataRelationCollection[num3]);
				num3++;
				continue;
			}
			DataRelation dataRelation = dataRelationCollection[num3];
			if (dataRelation.ParentTable == to)
			{
				num3++;
				num++;
				continue;
			}
			if (hashtable.Contains(dataRelation))
			{
				num3++;
				continue;
			}
			hashtable.Add(dataRelation, null);
			array2[num2] = num3;
			num2++;
			num3 = (array2[num2] = 0);
			dataRelationCollection = (array[num2] = dataRelation.ParentTable.ParentRelations);
		}
		return num switch
		{
			0 => PathSearchResult.None, 
			1 => PathSearchResult.Unique, 
			_ => PathSearchResult.Multiple, 
		};
	}

	internal static void CheckThePathsBetweenTheKeyAndTheOtherColumns(ValidationErrorCollection errors, ScalarMiningStructureColumn key, ArrayList otherColumns, DataSourceView dsv)
	{
		if (dsv != null)
		{
			DataSet schema = dsv.Schema;
			if (schema != null)
			{
				CheckThePathsBetweenTheKeyAndTheOtherColumns(errors, key, otherColumns, schema.Tables);
			}
		}
	}

	internal static void CheckThePathsBetweenTheKeyAndTheOtherColumns(ValidationErrorCollection errors, ScalarMiningStructureColumn key, ArrayList otherColumns, DataTableCollection tables)
	{
		DataTable dataTable = tables[GetTableID(key.KeyColumns)];
		if (dataTable == null)
		{
			return;
		}
		ListDictionary listDictionary = new ListDictionary();
		foreach (ScalarMiningStructureColumn otherColumn in otherColumns)
		{
			DataTable dataTable2 = tables[GetTableID(otherColumn.KeyColumns)];
			if (dataTable2 != null && !listDictionary.Contains(dataTable2))
			{
				listDictionary.Add(dataTable2, null);
				switch (CheckIfPathExists(dataTable, dataTable2))
				{
				case PathSearchResult.None:
					errors.Add(((ModelComponent)key).Parent, ValidationSR.MiningStructureColumns_NoPathFromKeyToColumn(dataTable.TableName, dataTable2.TableName, ((NamedComponent)otherColumn).Name));
					break;
				case PathSearchResult.Multiple:
					errors.Add(((ModelComponent)key).Parent, ValidationSR.MiningStructureColumns_MultiPathsFromKeyToColumn(dataTable.TableName, dataTable2.TableName, ((NamedComponent)otherColumn).Name));
					break;
				}
			}
		}
	}

	internal static string GetTableID(DataItemCollection dataItems)
	{
		if (dataItems == null || dataItems.Count == 0)
		{
			return null;
		}
		if (dataItems[0].Source is ColumnBinding columnBinding)
		{
			return columnBinding.TableID;
		}
		return null;
	}

	internal static AmoException CreateItemNotFoundException(object keyValue, string keyPropertyName, string itemClassName)
	{
		return Utils.CreateItemNotFoundException(keyValue, keyPropertyName, itemClassName);
	}

	internal static string Trim(string str)
	{
		return Utils.Trim(str);
	}

	internal static ErrorConfiguration ChangeValue(MajorObject obj, ErrorConfiguration oldValue, ErrorConfiguration newValue)
	{
		if (oldValue != newValue)
		{
			if (oldValue != null)
			{
				oldValue.parent = null;
			}
			if (newValue != null)
			{
				newValue.parent = obj;
			}
		}
		return newValue;
	}
}
