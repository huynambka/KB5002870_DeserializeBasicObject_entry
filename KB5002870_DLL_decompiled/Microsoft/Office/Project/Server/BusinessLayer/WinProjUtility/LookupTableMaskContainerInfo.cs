using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class LookupTableMaskContainerInfo : BackEndContainerInfo
{
	internal static readonly WinProjProperty GuidProperty = LookupTableContainerInfo.GuidProperty;

	internal static readonly WinProjProperty MaskLevelProperty = new WinProjProperty(PropertyType.LongEng96, 4, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_MASK_STRUCT_LEVEL", 4, VarEnum.VT_I4, "MSP_PROJECT_LOOKUP_TABLE_MASKS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty MaskTypeProperty = new WinProjProperty(PropertyType.WordEng96, 5, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_MASK_STRUCT_TYPE_ENUM", 2, VarEnum.VT_I2, "MSP_PROJECT_LOOKUP_TABLE_MASKS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty MaskLengthProperty = new WinProjProperty(PropertyType.LongEng96, 6, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_MASK_STRUCT_LENGTH", 2, VarEnum.VT_I4, "MSP_PROJECT_LOOKUP_TABLE_MASKS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty MaskSeparatorProperty = new WinProjProperty(PropertyType.StringEng96, 7, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "LT_MASK_VALUE_SEPARATOR", 512, VarEnum.VT_BSTR, "MSP_PROJECT_LOOKUP_TABLE_MASKS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal override int PIDMask => 0;

	internal override int GuidPid => 1;

	internal override string GuidColName => GuidProperty.DatabaseColumnName;

	internal LookupTableMaskContainerInfo(Guid entityTypeGuid, IPlatformContext context)
		: base(ContainerID.LookupTableMask, entityTypeGuid, context)
	{
	}

	internal override Property GetProperty(int pid)
	{
		return pid switch
		{
			1 => GuidProperty, 
			4 => MaskLevelProperty, 
			5 => MaskTypeProperty, 
			6 => MaskLengthProperty, 
			7 => MaskSeparatorProperty, 
			_ => throw new Exception("Unknown property : " + pid), 
		};
	}
}
