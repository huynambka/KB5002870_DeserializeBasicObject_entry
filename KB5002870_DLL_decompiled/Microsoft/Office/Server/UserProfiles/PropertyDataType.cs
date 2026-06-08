using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PropertyDataType
{
	internal enum StorageTypes
	{
		BLOB = 2,
		Picture = 3,
		Simple = 0,
		Text = 1
	}

	public bool AllowMultiValue;

	internal bool AllowTaxonomic;

	internal const byte BLOBTYPE_BLOB = 3;

	internal const byte BLOBTYPE_NONE = 0;

	internal const byte BLOBTYPE_NTEXT = 2;

	internal const byte BLOBTYPE_PICTURE = byte.MaxValue;

	internal const byte BLOBTYPE_SEPARATOR = 100;

	internal const byte BLOBTYPE_VARBINARY = 1;

	public const string BigInteger = "big integer";

	public const string Binary = "binary";

	internal byte BlobType;

	public const string Boolean = "boolean";

	internal string DBStorageColumn;

	public const string Date = "date";

	public const string DateNoYear = "datenoyear";

	public const string DateTime = "date time";

	public string DisplayName;

	public const string Email = "Email";

	public const string Float = "float";

	public const string Guid = "unique identifier";

	public const string HTML = "HTML";

	public const string Integer = "integer";

	internal bool IsDefault;

	public bool IsEmail;

	internal bool IsFullTextIndexable;

	public bool IsHTML;

	public bool IsPerson;

	public bool IsURL;

	public int MaxCharCount;

	public string Name;

	public const string Person = "Person";

	internal string SqlType;

	internal StorageTypes StorageType;

	public const string String = "string";

	public const string StringMultiValue = "string (Multi Value)";

	public const string StringSingleValue = "string (Single Value)";

	public const string TimeZone = "timezone";

	internal int TypeID;

	public const string URL = "URL";

	internal const string strDefaultTypeName = "string (Single Value)";

	internal bool IsNumeric
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PropertyDataType(IDataRecord rec)
	{
	}
}
