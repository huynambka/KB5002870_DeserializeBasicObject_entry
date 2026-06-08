using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class CustomFieldContainerInfo : BackEndContainerInfo
{
	private const string ContainerTypeColName = "ContainerType";

	internal static readonly WinProjProperty GuidProperty = new WinProjProperty(PropertyType.GuidEng96, 80, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_UID", 16, VarEnum.VT_CLSID, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty PidProperty = new WinProjProperty(PropertyType.LongEng96, 1, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_ID", 4, VarEnum.VT_I4, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty AliasNameProperty = new WinProjProperty(PropertyType.StringEng96, 44, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_NAME", 512, VarEnum.VT_BSTR, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: false, mayDefer: true);

	internal static readonly WinProjProperty PropTypeProperty = new WinProjProperty(PropertyType.YesNoEng96, 77, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_TYPE_ENUM", 2, VarEnum.VT_BOOL, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty EntityTypeProperty = new WinProjProperty(PropertyType.GuidEng96, 32767, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_ENT_TYPE_UID", 16, VarEnum.VT_CLSID, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty FormulaProperty = new WinProjProperty(PropertyType.StringEng96, 62, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_FORMULA", 512, VarEnum.VT_BSTR, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: false, mayDefer: true);

	internal static readonly WinProjProperty ContainerTypeProperty = new WinProjProperty(PropertyType.YesNoEng96, 13107, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "ContainerType", 2, VarEnum.VT_BOOL, null, Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty DefaultValueProperty = new WinProjProperty(PropertyType.GuidEng96, 13, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_DEFAULT_VALUE", 16, VarEnum.VT_CLSID, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty LookupTableGuidProperty = new WinProjProperty(PropertyType.GuidEng96, 81, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_LOOKUP_TABLE_UID", 16, VarEnum.VT_CLSID, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty IsRequiredProperty = new WinProjProperty(PropertyType.YesNoEng96, 76, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_IS_REQUIRED", 2, VarEnum.VT_BOOL, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty MaxValuesProperty = new WinProjProperty(PropertyType.WordEng96, 79, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_MAX_VALUES", 2, VarEnum.VT_I2, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty AutoRolldownToAssnProperty = new WinProjProperty(PropertyType.YesNoEng96, 82, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_ROLLDOWN_TO_ASSN", 2, VarEnum.VT_BOOL, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty SecondaryGuidProperty = new WinProjProperty(PropertyType.GuidEng96, 83, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_UID_SECONDARY", 16, VarEnum.VT_CLSID, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty SecondaryPidProperty = new WinProjProperty(PropertyType.LongEng96, 84, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_ID_SECONDARY", 4, VarEnum.VT_I4, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty GraphicalIndicatorProperty = new WinProjProperty(PropertyType.StringEng96, 72, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_GRAPHICAL_INDICATOR", 512, VarEnum.VT_BSTR, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: false, mayDefer: true);

	internal static readonly WinProjProperty SummaryGraphicalIndicatorProperty = new WinProjProperty(PropertyType.StringEng96, 73, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_SUMM_GRAPHICAL_INDICATOR", 512, VarEnum.VT_BSTR, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: false, mayDefer: true);

	internal static readonly WinProjProperty ProjectSummaryGraphicalIndicatorProperty = new WinProjProperty(PropertyType.StringEng96, 74, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR", 512, VarEnum.VT_BSTR, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: false, mayDefer: true);

	internal static readonly WinProjProperty GraphicalIndicatorTooltipProperty = new WinProjProperty(PropertyType.YesNoEng96, 72, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP", 2, VarEnum.VT_BOOL, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: true);

	internal static readonly WinProjProperty SummaryRollupProperty = new WinProjProperty(PropertyType.WordEng96, 71, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_AGGREGATION_TYPE_ENUM", 2, VarEnum.VT_I2, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: true);

	internal static readonly WinProjProperty UseForMatchingProperty = new WinProjProperty(PropertyType.YesNoEng96, 85, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_USE_FOR_MATCHING", 2, VarEnum.VT_BOOL, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty AllowOnlyLeafLTValuesProperty = new WinProjProperty(PropertyType.YesNoEng96, 86, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_IS_LEAF_NODE_ONLY", 2, VarEnum.VT_BOOL, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty CopyOnReassignmentProperty = new WinProjProperty(PropertyType.YesNoEng96, 87, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_COPY_ON_REASSIGNMENT", 2, VarEnum.VT_BOOL, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty DepartmentGuidProperty = new WinProjProperty(PropertyType.GuidEng96, 89, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_DEPARTMENT_UID", 16, VarEnum.VT_CLSID, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal static readonly WinProjProperty WfControlledProperty = new WinProjProperty(PropertyType.YesNoEng96, 90, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_PROP_IS_WORKFLOW_CONTROLLED", 2, VarEnum.VT_BOOL, "MSP_PROJECT_CUSTOM_FIELDS", Classification.Core, isFixedLength: true, mayDefer: false);

	internal override int PIDMask => 0;

	internal override int GuidPid => 80;

	internal override string GuidColName => GuidProperty.DatabaseColumnName;

	internal CustomFieldContainerInfo(Guid entityTypeGuid, IPlatformContext context)
		: base(ContainerID.CustomField, entityTypeGuid, context)
	{
	}

	internal override Property GetProperty(int pid)
	{
		return pid switch
		{
			80 => GuidProperty, 
			1 => PidProperty, 
			44 => AliasNameProperty, 
			77 => PropTypeProperty, 
			32767 => EntityTypeProperty, 
			62 => FormulaProperty, 
			13107 => ContainerTypeProperty, 
			13 => DefaultValueProperty, 
			81 => LookupTableGuidProperty, 
			76 => IsRequiredProperty, 
			79 => MaxValuesProperty, 
			82 => AutoRolldownToAssnProperty, 
			83 => SecondaryGuidProperty, 
			84 => SecondaryPidProperty, 
			72 => GraphicalIndicatorProperty, 
			73 => SummaryGraphicalIndicatorProperty, 
			74 => ProjectSummaryGraphicalIndicatorProperty, 
			65 => GraphicalIndicatorTooltipProperty, 
			71 => SummaryRollupProperty, 
			85 => UseForMatchingProperty, 
			86 => AllowOnlyLeafLTValuesProperty, 
			87 => CopyOnReassignmentProperty, 
			89 => DepartmentGuidProperty, 
			90 => WfControlledProperty, 
			_ => throw new Exception("Unknown property : " + pid), 
		};
	}

	internal static Guid GetPhysicalTableGuid(Guid entityTypeUid)
	{
		if (WinProjConsts.AssignmentEntityTypeGuid == entityTypeUid)
		{
			return WinProjConsts.AssignmentCustomFieldTableGuid;
		}
		if (WinProjConsts.ResourceEntityTypeGuid == entityTypeUid)
		{
			return WinProjConsts.ResourceCustomFieldTableGuid;
		}
		if (WinProjConsts.TaskEntityTypeGuid == entityTypeUid)
		{
			return WinProjConsts.TaskCustomFieldTableGuid;
		}
		if (WinProjConsts.ProjectEntityTypeGuid == entityTypeUid)
		{
			return WinProjConsts.ProjectCustomFieldTableGuid;
		}
		throw new Exception("Unsupported entity type: " + entityTypeUid);
	}
}
