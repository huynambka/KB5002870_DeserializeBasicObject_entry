using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class LookupTableContainerInfo : BackEndContainerInfo
{
	internal static readonly WinProjProperty GuidProperty = new WinProjProperty(PropertyType.GuidEng96, 1, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_UID", 16, VarEnum.VT_CLSID, "MSP_PROJECT_LOOKUP_TABLES", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty FillAllLevelsProperty = new WinProjProperty(PropertyType.WordEng96, 2, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_FILL_ALL_LEVELS", 2, VarEnum.VT_I2, "MSP_PROJECT_LOOKUP_TABLES", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty AllowCodesProperty = new WinProjProperty(PropertyType.WordEng96, 9, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_ONLY_ALLOW_CODES_IN_TABLE", 2, VarEnum.VT_I2, "MSP_PROJECT_LOOKUP_TABLES", Classification.Core, isFixedLength: true, mayDefer: false, true);

	internal static readonly WinProjProperty AllowLeafProperty = new WinProjProperty(PropertyType.WordEng96, 10, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_ONLY_ALLOW_LEAF_NODES", 2, VarEnum.VT_I2, "MSP_PROJECT_LOOKUP_TABLES", Classification.Core, isFixedLength: true, mayDefer: false, false);

	internal static readonly WinProjProperty PrimaryLCIDProperty = new WinProjProperty(PropertyType.LongEng96, 3, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_PRIMARY_LCID", 4, VarEnum.VT_I4, "MSP_PROJECT_LOOKUP_TABLES", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty SortOrderProperty = new WinProjProperty(PropertyType.WordEng96, 8, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_SORT_ORDER_ENUM", 2, VarEnum.VT_I2, "MSP_PROJECT_LOOKUP_TABLES", Classification.Core, isFixedLength: true, mayDefer: false);

	internal override int PIDMask => 0;

	internal override int GuidPid => 1;

	internal override string GuidColName => GuidProperty.DatabaseColumnName;

	internal LookupTableContainerInfo(Guid entityTypeGuid, IPlatformContext context)
		: base(ContainerID.LookupTable, entityTypeGuid, context)
	{
	}

	internal override Property GetProperty(int pid)
	{
		return pid switch
		{
			1 => GuidProperty, 
			2 => FillAllLevelsProperty, 
			9 => AllowCodesProperty, 
			10 => AllowLeafProperty, 
			3 => PrimaryLCIDProperty, 
			8 => SortOrderProperty, 
			_ => throw new Exception("Unknown property : " + pid), 
		};
	}
}
