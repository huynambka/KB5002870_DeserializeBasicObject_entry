using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class PropMigrationData
{
	[Flags]
	internal enum EPropertyFlags
	{
		DateOnly = 2,
		Empty = 0,
		RichText = 1,
		Url = 4
	}

	internal EPropertyFlags Flags;

	internal Property Prop;

	internal LocalizedStringManager WSSDisplayName;

	internal string WSSDisplayNameDefaultLanguage;

	internal SPFieldType WSSFieldType;

	internal PropMigrationData(Property prop, SPFieldType ftWSS, EPropertyFlags flags)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.PropMigrationData CreateSinglePropMigrationData(PropertyDataTypeCollection pdtcol, Property prop)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
