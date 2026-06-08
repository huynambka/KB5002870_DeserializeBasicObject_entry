using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.Generated;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CustomFields : CustomFieldsBase
{
	private class LocalCustomFieldInfo
	{
		public Guid MdPropUid { get; set; }

		public Guid? MdPropUidSecondary { get; set; }

		public ConversionType ConversionType { get; set; }
	}

	private enum GraphicalIndicatorOperatorType
	{
		ZeroArg,
		OneArg,
		TwoArg
	}

	private const int IsProjectPidMask = 2097152;

	private const int ProjectPidMask = 33554432;

	private const int TaskPidMask = 184549376;

	private const int ProjectSummaryTaskPidMask = 186646528;

	private const int ResourcePidMask = 201326592;

	internal const string md_prop_uids_array_error = "md_prop_uids";

	private const int maxFormulaLength = 4094;

	internal static readonly string _childCountColumnName = "CHILDCOUNT";

	private bool _useWorkingStore;

	private bool _validateRequiredFields;

	private static readonly IEnumerable<LocalCustomFieldInfo> localCustomFieldData = new LocalCustomFieldInfo[260]
	{
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT1,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT2,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT3,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT4,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT5,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT6,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT7,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT8,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT9,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT10,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT11,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT11,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT12,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT12,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT13,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT13,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT14,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT14,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT15,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT15,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT16,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT16,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT17,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT17,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT18,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT18,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT19,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT19,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT20,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT20,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT21,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT21,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT22,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT22,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT23,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT23,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT24,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT24,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT25,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT25,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT26,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT26,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT27,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT27,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT28,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT28,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT29,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT29,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT30,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT30,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE1,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE2,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE3,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE4,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE5,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE6,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE7,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE8,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE9,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE10,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START1,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START2,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START3,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START4,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START5,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START6,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START7,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START8,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START9,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START10,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH1,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH2,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH3,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH4,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH5,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH6,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH7,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH8,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH9,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH10,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG1,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG2,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG3,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG4,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG5,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG6,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG7,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG8,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG9,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG10,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG11,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG11,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG12,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG12,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG13,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG13,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG14,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG14,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG15,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG15,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG16,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG16,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG17,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG17,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG18,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG18,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG19,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG19,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG20,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG20,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER1,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER2,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER3,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER4,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER5,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER6,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER7,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER8,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER9,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER10,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER11,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER11,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER12,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER12,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER13,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER13,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER14,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER14,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER15,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER15,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER16,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER16,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER17,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER17,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER18,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER18,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER19,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER19,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER20,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER20,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION1,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION2,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION3,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION4,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION5,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION6,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION7,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION8,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION9,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION10,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST1,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST2,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST3,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST4,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST5,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST6,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST7,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST8,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST9,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST10,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE1,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE2,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE3,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE4,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE5,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE6,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE7,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE8,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE9,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE10,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT1,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT2,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT3,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT4,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT5,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT6,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT7,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT8,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT9,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT10,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT11,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT11,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT12,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT12,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT13,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT13,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT14,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT14,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT15,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT15,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT16,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT16,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT17,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT17,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT18,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT18,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT19,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT19,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT20,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT20,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT21,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT21,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT22,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT22,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT23,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT23,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT24,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT24,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT25,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT25,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT26,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT26,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT27,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT27,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT28,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT28,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT29,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT29,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT30,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT30,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE1,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE2,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE3,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE4,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE5,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE6,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE7,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE8,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE9,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE10,
			MdPropUidSecondary = null,
			ConversionType = ConversionType.String
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START1,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START2,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START3,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START4,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START5,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START6,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START7,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START8,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START9,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START10,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH1,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH2,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH3,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH4,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH5,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH6,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH7,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH8,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH9,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH10,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG1,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG2,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG3,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG4,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG5,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG6,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG7,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG8,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG9,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG10,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG11,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG11,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG12,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG12,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG13,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG13,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG14,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG14,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG15,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG15,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG16,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG16,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG17,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG17,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG18,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG18,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG19,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG19,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG20,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG20,
			ConversionType = ConversionType.YesNo
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER1,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER2,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER3,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER4,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER5,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER6,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER7,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER8,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER9,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER10,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER11,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER11,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER12,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER12,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER13,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER13,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER14,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER14,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER15,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER15,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER16,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER16,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER17,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER17,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER18,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER18,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER19,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER19,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER20,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER20,
			ConversionType = ConversionType.Number
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION1,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION2,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION3,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION4,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION5,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION6,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION7,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION8,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION9,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION10,
			ConversionType = ConversionType.Duration
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST1,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST2,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST3,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST4,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST5,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST6,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST7,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST8,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST9,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST10,
			ConversionType = ConversionType.Cost
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE1,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE1,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE2,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE2,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE3,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE3,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE4,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE4,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE5,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE5,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE6,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE6,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE7,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE7,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE8,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE8,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE9,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE9,
			ConversionType = ConversionType.Date
		},
		new LocalCustomFieldInfo
		{
			MdPropUid = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE10,
			MdPropUidSecondary = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE10,
			ConversionType = ConversionType.Date
		}
	};

	private static readonly IDictionary<Guid, LocalCustomFieldInfo> localCFMdPropUidToInfoMap = localCustomFieldData.ToDictionary((LocalCustomFieldInfo lcfInfo) => lcfInfo.MdPropUid);

	private static readonly IDictionary<Guid, LocalCustomFieldInfo> localCFSecondaryUidToInfoMap = localCustomFieldData.Where((LocalCustomFieldInfo lcfInfo) => lcfInfo.MdPropUidSecondary.HasValue).ToDictionary((LocalCustomFieldInfo lcfInfo) => lcfInfo.MdPropUidSecondary.Value);

	private static List<Guid> entityLookup = BuildEntityLookup();

	private Dictionary<int, FieldExpression[]> adjacencyList;

	private Dictionary<int, CustomFieldDataSet.CustomFieldsRow> pidToFormula;

	public bool ValidateRequiredFields
	{
		set
		{
			_validateRequiredFields = value;
		}
	}

	internal static List<Guid> EntityLookup => entityLookup;

	public CustomFields(IPlatformContext context)
		: base(context)
	{
		_validateRequiredFields = true;
	}

	public CustomFields(IPlatformContext context, bool useWorkingStore)
		: base(context)
	{
		_useWorkingStore = useWorkingStore;
		_validateRequiredFields = true;
	}

	public override void CheckOutCustomFields(Guid[] array)
	{
		_context.Error.SendTraceTag(959787624u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start checkout of custom fields '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(array),
			_context.ResId
		}));
		if (array == null)
		{
			_context.Error.AddGeneralErrorTag(959787625u, ULSCat.msoulscat_PS_ProjectServerGeneral, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		base.CheckOutCustomFields(array);
		_context.Error.SendTraceTag(959787626u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End checkout of custom fields '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(array),
			_context.ResId
		}));
	}

	public override void CheckInCustomFields(Guid[] array, bool force)
	{
		_context.Error.SendTraceTag(913732981u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start {1} checkin of custom fields '{0}' by resource '{2}'.", new object[3]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(array),
			force ? "force" : "",
			_context.ResId
		}));
		if (array == null)
		{
			_context.Error.AddGeneralErrorTag(959787627u, ULSCat.msoulscat_PS_ProjectServerGeneral, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		base.CheckInCustomFields(array, force);
		if (force && !_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)206, (ProjectEntity)0);
		}
		_context.Error.SendTraceTag(913732982u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End {1} checkin of custom fields '{0}' by resource '{2}'.", new object[3]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(array),
			force ? "force" : "",
			_context.ResId
		}));
	}

	public CustomFieldDataSet ReadCustomFields(string xmlFilter, bool autoCheckOut)
	{
		IEnumerable<string> addedFields;
		return ReadCustomFields(xmlFilter, autoCheckOut, new string[0], out addedFields);
	}

	private CustomFieldDataSet ReadCustomFields(string xmlFilter, bool autoCheckOut, IEnumerable<string> requiredFields, out IEnumerable<string> addedFields)
	{
		CustomFieldDataSet customFieldDataSet = ReadCustomFields(xmlFilter, requiredFields, out addedFields);
		if (customFieldDataSet != null && autoCheckOut && GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(customFieldDataSet.CustomFields, includeFromAddedRows: true, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: true);
			base.CheckOutCustomFields(array);
		}
		return customFieldDataSet;
	}

	private CustomFieldDataSet ReadCustomFields(string xmlFilter, IEnumerable<string> requiredFields, out IEnumerable<string> addedFields)
	{
		CustomFieldDataSet customFieldDataSet = null;
		addedFields = null;
		if (!string.IsNullOrEmpty(xmlFilter))
		{
			return ReadCustomFieldsWithFilters(xmlFilter, requiredFields, out addedFields);
		}
		return _context.Dal.CustomField.ReadCustomFields();
	}

	public LocalCustomFieldDataSet ReadLocalCustomFieldDefinitions(Guid[] projectUids, DataStoreEnum dataStore)
	{
		HashSet<Guid> projectUids2 = projectUids.ToSet();
		return dataStore switch
		{
			DataStoreEnum.WorkingStore => _context.Dal.Working.Project.ReadProjectLocalCustomFields(projectUids2), 
			DataStoreEnum.PublishedStore => _context.Dal.Operational.Project.ReadProjectLocalCustomFields(projectUids2), 
			_ => null, 
		};
	}

	public CustomFieldDataSet ReadCustomFieldsByProjectUidList(Guid[] projectUids)
	{
		if (_context.Security.AccessCheckGlobalAnyOf(new Guid[5]
		{
			PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional,
			PSSecurityGlobalPermission.ManageUsersAndGroups,
			PSSecurityGlobalPermission.ViewResourceCenter,
			PSSecurityGlobalPermission.ManageEnterpriseCustomFields,
			PSSecurityGlobalPermission.NewProject
		}))
		{
			_context.Error.SendTraceTag(16853006u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadCustomFieldsByProjectUidList: High-privileged user");
			return ReadCustomFields2(null, autoCheckOut: false);
		}
		_context.Error.SendTraceTag(16853007u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadCustomFieldsByProjectUidList: Low-privileged user");
		HashSet<Guid> securityTrimmedProjectUIDs = GetSecurityWorkerObject().GetSecurityTrimmedProjectUIDs(projectUids, PSSecurityCategoryPermission.OpenProject);
		CustomFieldDataSet customFieldDataSet = _context.Dal.Metadata.ReadCustomFieldsByProjectUIDList(securityTrimmedProjectUIDs);
		LocalizeFormulaExpressions(customFieldDataSet);
		return customFieldDataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsByResoucesResCanView()
	{
		if (_context.Security.AccessCheckGlobalAnyOf(new Guid[3]
		{
			PSSecurityGlobalPermission.ManageUsersAndGroups,
			PSSecurityGlobalPermission.ManageEnterpriseCustomFields,
			PSSecurityGlobalPermission.NewResource
		}))
		{
			_context.Error.SendTraceTag(18416481u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadCustomFieldsByResoucesResCanView: High-privileged user");
			return ReadCustomFields2(null, autoCheckOut: false);
		}
		_context.Error.SendTraceTag(18416482u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadCustomFieldsByResoucesResCanView: Low-privileged user");
		HashSet<Guid> resourceResCanViewWithAllResourceCategoryPermission = GetSecurityWorkerObject().GetResourceResCanViewWithAllResourceCategoryPermission();
		CustomFieldDataSet customFieldDataSet = _context.Dal.Metadata.ReadCustomFieldsByResourceUIDList(resourceResCanViewWithAllResourceCategoryPermission);
		LocalizeFormulaExpressions(customFieldDataSet);
		return customFieldDataSet;
	}

	private CustomFieldDataSet ReadCustomFieldsWithFilters(string xmlFilter, IEnumerable<string> requiredFields, out IEnumerable<string> addedFields)
	{
		Filter filter = new Filter();
		addedFields = null;
		try
		{
			filter.ReadXml(XmlReader.Create(new StringReader(xmlFilter)));
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(913732983u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex.Message, PSErrorID.CustomFieldFilterInvalid);
			return null;
		}
		HashSet<string> filterFields = filter.Fields.ToSet((Filter.FieldBase field) => field.FieldName);
		List<string> insertedFields = new List<string>();
		requiredFields.Apply(delegate(string fieldName)
		{
			if (!filterFields.Contains(fieldName))
			{
				filter.Fields.Add(new Filter.Field("CustomFields", fieldName));
				insertedFields.Add(fieldName);
			}
		});
		addedFields = insertedFields;
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(customFieldDataSet.CustomFields.TableName, "MSP_CUSTOM_FIELDS");
			_context.Error.SendTraceTag(947350641u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ReadCustomFields");
			DataStoreEnum store = DataStoreEnum.PublishedStore;
			using FilterDal.QueryState queryState = new FilterDal.QueryState(store, customFieldDataSet, filter, null, dictionary, null, _context.EncodedClaims, _context.ResId, _context.Dal);
			FilterDal filterDal = new FilterDal(_context.Dal, store);
			filterDal.FillDataSet(queryState);
			return customFieldDataSet;
		}
		catch (ArgumentException ex2)
		{
			_context.Error.AddGeneralErrorTag(959787628u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex2.Message, PSErrorID.CustomFieldFilterInvalid);
			return null;
		}
	}

	public CustomFieldDataSet ReadCustomFields2(string xmlFilter, bool autoCheckOut)
	{
		List<string> list = new List<string>();
		list.Add("MD_PROP_ID");
		list.Add("MD_PROP_FORMULA");
		list.Add("MD_PROP_GRAPHICAL_INDICATOR");
		list.Add("MD_PROP_SUMM_GRAPHICAL_INDICATOR");
		list.Add("MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR");
		list.Add("MD_PROP_MAX_VALUES");
		List<string> requiredFields = list;
		IEnumerable<string> addedFields;
		CustomFieldDataSet customFieldDataSet = ReadCustomFields(xmlFilter, autoCheckOut, requiredFields, out addedFields);
		if (customFieldDataSet != null)
		{
			LocalizeFormulaExpressions(customFieldDataSet);
			if (addedFields != null)
			{
				foreach (string item in addedFields)
				{
					customFieldDataSet.CustomFields.Columns.Remove(item);
				}
			}
		}
		return customFieldDataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] md_prop_uids, bool autoCheckOut)
	{
		return ReadCustomFieldsByMdPropUids(md_prop_uids, autoCheckOut, enforceAllFound: true);
	}

	public CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] md_prop_uids, bool autoCheckOut, bool enforceAllFound)
	{
		if (md_prop_uids == null)
		{
			_context.Error.AddGeneralErrorTag(896825648u, ULSCat.msoulscat_PS_ProjectServerGeneral, "md_prop_uids", PSErrorID.GeneralParameterCannotBeNull);
		}
		if (autoCheckOut && GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			base.CheckOutCustomFields(md_prop_uids);
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		CustomFieldDataSet customFieldDataSet = null;
		DAL dal = _context.Dal;
		customFieldDataSet = dal.CustomField.ReadCustomFields(md_prop_uids);
		if (enforceAllFound && customFieldDataSet.CustomFields.Count < md_prop_uids.Length)
		{
			foreach (Guid guid in md_prop_uids)
			{
				if (customFieldDataSet.CustomFields.FindByMD_PROP_UID(guid) == null)
				{
					_context.Error.AddArrayItemErrorTag(896825649u, ULSCat.msoulscat_PS_ProjectServerGeneral, guid, "md_prop_uids", PSErrorID.GeneralItemDoesNotExist);
				}
			}
		}
		if (customFieldDataSet.CustomFields.Columns.Contains("MOD_REV_COUNTER"))
		{
			customFieldDataSet.CustomFields.Columns.Remove("MOD_REV_COUNTER");
		}
		return customFieldDataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] md_prop_uids, bool autoCheckOut)
	{
		CustomFieldDataSet customFieldDataSet = ReadCustomFieldsByMdPropUids(md_prop_uids, autoCheckOut);
		LocalizeFormulaExpressions(customFieldDataSet);
		return customFieldDataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsByEntity(Guid entityUid)
	{
		_context.Error.SendTraceTag(1681209137u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Entering ReadCustomFieldsByEntity with entityUid {0}", entityUid);
		if (!entityUid.Equals(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId)) && !entityUid.Equals(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId)) && !entityUid.Equals(new Guid(EntityCollection.Entities.TaskEntity.UniqueId)) && !entityUid.Equals(Microsoft.Office.Project.Server.Library.Optimizer.PROJECT_IMPACT_ENTITY_UID) && !entityUid.Equals(Microsoft.Office.Project.Server.Library.Optimizer.RELATIVE_IMPORTANCE_ENTITY_UID))
		{
			_context.Error.AddGeneralErrorTag(896825650u, ULSCat.msoulscat_PS_ProjectServerGeneral, "entityUid", PSErrorID.CustomFieldInvalidEntityUID);
			return null;
		}
		CustomFieldDataSet customFieldDataSet = null;
		DAL dal = _context.Dal;
		customFieldDataSet = dal.CustomField.ReadCustomFieldsByEntity(entityUid);
		_context.Error.SendTraceTag(1681209138u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Leaving ReadCustomFieldsByEntity");
		return customFieldDataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsByEntity2(Guid entityUid)
	{
		CustomFieldDataSet customFieldDataSet = ReadCustomFieldsByEntity(entityUid);
		LocalizeFormulaExpressions(customFieldDataSet);
		return customFieldDataSet;
	}

	public void CreateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		if (cfds == null)
		{
			_context.Error.AddGeneralErrorTag(896825651u, ULSCat.msoulscat_PS_ProjectServerGeneral, "cfds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		Validation.CheckDataRowStatesForCreate(cfds, _context);
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)195, (ProjectEntity)0);
			ModifyCustomFields(cfds, validateOnly, autoCheckIn);
		}
	}

	public void CreateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		if (cfds == null)
		{
			_context.Error.AddGeneralErrorTag(1768319338u, ULSCat.msoulscat_PS_ProjectServerGeneral, "cfds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		Validation.CheckDataRowStatesForCreate(cfds, _context);
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)195, (ProjectEntity)0);
			ModifyCustomFields(cfds, validateOnly, autoCheckIn, useLanguageDependentFormulae: true);
		}
	}

	public void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		if (cfds == null)
		{
			_context.Error.AddGeneralErrorTag(896825652u, ULSCat.msoulscat_PS_ProjectServerGeneral, "cfds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)197, (ProjectEntity)0);
		ModifyCustomFields(cfds, validateOnly, autoCheckIn);
	}

	public void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		if (cfds == null)
		{
			_context.Error.AddGeneralErrorTag(1768319339u, ULSCat.msoulscat_PS_ProjectServerGeneral, "cfds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)197, (ProjectEntity)0);
		ModifyCustomFields(cfds, validateOnly, autoCheckIn, useLanguageDependentFormulae: true);
	}

	public void DeleteCustomFields(Guid[] CustomFieldIDs)
	{
		if (CustomFieldIDs == null)
		{
			_context.Error.AddGeneralErrorTag(926315879u, ULSCat.msoulscat_PS_ProjectServerGeneral, "CustomFieldIDs", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		CustomFieldDataSet customFieldDataSet = _context.Dal.CustomField.ReadCustomFields(CustomFieldIDs);
		if (_context.Error.HasErrors)
		{
			return;
		}
		customFieldDataSet.AcceptChanges();
		for (int i = 0; i < CustomFieldIDs.Length; i++)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(CustomFieldIDs[i]);
			if (customFieldsRow == null)
			{
				_context.Error.AddArrayItemErrorTag(880375925u, ULSCat.msoulscat_PS_ProjectServerGeneral, CustomFieldIDs[i], "CustomFieldIDs", PSErrorID.GeneralItemDoesNotExist);
			}
			else
			{
				customFieldsRow.Delete();
			}
		}
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)196, (ProjectEntity)0, (ProjectAction)9);
			ModifyCustomFields(customFieldDataSet, validateOnly: false, autoCheckIn: false);
		}
	}

	public DataSet AcquireNextRevisionCounter(string customFields)
	{
		if (_useWorkingStore)
		{
			return _context.Dal.Working.CustomField.AcquireNextRevisionCounter(customFields);
		}
		return _context.Dal.CustomField.AcquireNextRevisionCounter(customFields);
	}

	public void SetCurrentResourceRevisionCounter(DataTable currentRevisionCounterTable)
	{
		if (_useWorkingStore)
		{
			_context.Dal.Working.CustomField.WriteCurrentRevisionCounter(currentRevisionCounterTable);
		}
		else
		{
			_context.Dal.CustomField.WriteCurrentRevisionCounter(currentRevisionCounterTable);
		}
	}

	private DataSet AddRevisionCounterInfoToCustomFieldTables(CustomFieldDataSet cfs)
	{
		int ordinal = cfs.CustomFields.Columns["MD_PROP_UID"].Ordinal;
		Hashtable hashtable = new Hashtable();
		RevisionCounters.AddGuidsToHashTable(hashtable, cfs.CustomFields, ordinal);
		DataSet dataSet = AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(hashtable));
		DataTable dataTable = null;
		if (dataSet.Tables.Count > 0)
		{
			dataTable = dataSet.Tables[0];
			dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		}
		RevisionCounters.MergeRevisionCounterDataSet(cfs.CustomFields, dataTable, ordinal);
		RevisionCounters.RemoveDeletedElementsFromRevsionCounterDataset(dataTable, cfs.CustomFields, ordinal);
		return dataSet;
	}

	public void ModifyCustomFields(CustomFieldDataSet cfdsIN, bool validateOnly, bool autoCheckIn)
	{
		ModifyCustomFields(cfdsIN, validateOnly, autoCheckIn, useLanguageDependentFormulae: false);
	}

	public void ModifyCustomFields(CustomFieldDataSet cfdsIN, bool validateOnly, bool autoCheckIn, bool useLanguageDependentFormulae)
	{
		if (useLanguageDependentFormulae)
		{
			ParseCustomFieldFormulae(cfdsIN);
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(cfdsIN.CustomFields, includeFromAddedRows: false, includeFromModifiedRows: true, includeFromDeletedRows: false, includeFromUnchangedRows: false);
		Guid[] array2 = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(cfdsIN.CustomFields, includeFromAddedRows: false, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: false);
		VerifyCheckedOutCustomFields(array2);
		if (_context.Error.HasErrors)
		{
			return;
		}
		CustomFieldDataSet customFieldDataSet = null;
		customFieldDataSet = ((array2 == null || array2.Length <= 0) ? new CustomFieldDataSet() : _context.Dal.CustomField.ReadCustomFields(array2));
		DataSet dataSet = null;
		dataSet = ((array == null || array.Length <= 0) ? new DataSet() : _context.Dal.CustomField.ReadOlapInformation(array));
		if (_context.Error.HasErrors)
		{
			return;
		}
		try
		{
			customFieldDataSet.Merge(cfdsIN);
		}
		catch (ConstraintException)
		{
			foreach (CustomFieldDataSet.CustomFieldsRow customField in customFieldDataSet.CustomFields)
			{
				if ((Guid)customField["MD_PROP_UID", DataRowVersion.Original] != (Guid)customField["MD_PROP_UID", DataRowVersion.Default])
				{
					_context.Error.AddRowErrorTag(930112100u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidUID, null);
				}
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		LookupTableMultiLangDataSet listOfRelevantLookupTables = GetListOfRelevantLookupTables(customFieldDataSet);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ValidateCustomFields_Shared(customFieldDataSet, listOfRelevantLookupTables, dataSet);
		ValidateCustomFields_Create(customFieldDataSet, onlyConsiderNewRows: true);
		ValidateCustomFields_Modify(customFieldDataSet, listOfRelevantLookupTables);
		ValidateCustomFields_Delete(customFieldDataSet);
		ServerEventManager serverEventManager = null;
		CustomFieldsEventManager.StorePostMethodsToFire storePostMethodsToFire = null;
		Dictionary<Guid, ReportingChangeType> queueEvents = null;
		if (!_context.Error.HasErrors && !validateOnly)
		{
			serverEventManager = ServerEventManager.GetServerEventManager(_context);
			storePostMethodsToFire = HandlePreEventThrowing(customFieldDataSet, serverEventManager, out queueEvents, out var retPreEventArgs);
			if (_context.Error.HasErrors || retPreEventArgs.Exists((IPreEventArgs parg) => parg.Cancel))
			{
				_context.Error.SendTraceTag(2154653u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Pre Event throwing has errors. Context has Errors: {0} PreEvent args Cancel:{1}", _context.Error.HasErrors, retPreEventArgs.Exists((IPreEventArgs parg) => parg.Cancel));
				return;
			}
		}
		if (!_context.Error.HasErrors && !validateOnly)
		{
			DataSet dataSet2 = AddRevisionCounterInfoToCustomFieldTables(customFieldDataSet);
			HandleWorkflowRelatedUpdates(customFieldDataSet);
			bool flag = false;
			try
			{
				DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
				_context.Dal.BeginTransaction();
				if (_useWorkingStore)
				{
					_context.Dal.Working.CustomField.WriteCustomFieldsViaADONET(customFieldDataSet, currentDateTime);
				}
				else
				{
					HandleCustomFieldDeletes(customFieldDataSet);
					_context.Dal.CustomField.WriteCustomFieldsViaADONET(customFieldDataSet, currentDateTime);
				}
				RevisionCounters.PrepareToSetCurrentRevCounter(dataSet2.Tables[0], "MD_PROP_CURRENT_REV_COUNTER", "MD_PROP_CURRENT_REV_RANK");
				SetCurrentResourceRevisionCounter(dataSet2.Tables[0]);
			}
			catch (SqlException exception)
			{
				flag = true;
				if (!exception.IsPrimaryKeyException())
				{
					throw;
				}
				VerifyCheckedOutCustomFields(array2);
				if (!_context.Error.HasErrors)
				{
					ValidateCustomFields_Shared(customFieldDataSet, listOfRelevantLookupTables, dataSet);
					if (!_context.Error.HasErrors)
					{
						ValidateCustomFields_Create(customFieldDataSet, onlyConsiderNewRows: true);
						if (!_context.Error.HasErrors)
						{
							ValidateCustomFields_Modify(customFieldDataSet, listOfRelevantLookupTables);
						}
					}
				}
				_context.Error.FailIfFalseTag(880375926u, ULSCat.msoulscat_PS_ProjectServerGeneral, _context.Error.HasErrors);
			}
			finally
			{
				if (_context.Error.HasErrors || flag)
				{
					_context.Dal.RollbackTransaction();
				}
				else
				{
					_context.Dal.CommitTransaction();
				}
			}
		}
		if (!_context.Error.HasErrors && !validateOnly)
		{
			if (autoCheckIn)
			{
				base.CheckInCustomFields(array, force: false);
			}
			else
			{
				base.CheckOutCustomFields(PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(cfdsIN.CustomFields, includeFromAddedRows: true, includeFromModifiedRows: false, includeFromDeletedRows: false, includeFromUnchangedRows: false));
			}
		}
		if (_context.Error.HasErrors || serverEventManager == null || storePostMethodsToFire == null)
		{
			return;
		}
		storePostMethodsToFire.FireAllStoredPostMethods();
		foreach (Guid key in queueEvents.Keys)
		{
			if (!key.Equals(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID) && !key.Equals(CustomField.PROJECT_IMPACT_MD_PROP_UID))
			{
				QueueSystem.SendReportingCustomFieldMetadataChange(_context, key, queueEvents[key]);
			}
		}
	}

	private void ValidateCustomFields_Shared(CustomFieldDataSet cfds, LookupTableMultiLangDataSet ltSchema, DataSet olapInformation)
	{
		Hashtable hashtable = new Hashtable();
		DepartmentsDataSet departmentsDataSet = null;
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfds.CustomFields)
		{
			if (customField.RowState == DataRowState.Deleted || customField.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (customField.MD_PROP_UID.Equals(Guid.Empty))
			{
				_context.Error.AddRowErrorTag(896825653u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidUID);
			}
			customField.MD_PROP_NAME = customField.MD_PROP_NAME.Trim();
			if (!Microsoft.Office.Project.Server.BusinessLayer.Validate.CheckCustomFieldName(customField.MD_PROP_NAME))
			{
				_context.Error.AddRowErrorTag(880375927u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidName);
			}
			else if (hashtable.ContainsKey(customField.MD_PROP_NAME.ToLowerInvariant()))
			{
				_context.Error.AddRowErrorTag(880375928u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameAlreadyExists);
			}
			else if (_context.Dal.CustomField.IsReservedName(customField.MD_PROP_NAME))
			{
				_context.Error.AddRowErrorTag(959787629u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameIsReservedName);
			}
			else
			{
				bool flag = false;
				CustomField.SummaryRollup cfRollup = CustomField.SummaryRollup.None;
				if (!customField.IsMD_AGGREGATION_TYPE_ENUMNull())
				{
					cfRollup = (CustomField.SummaryRollup)customField.MD_AGGREGATION_TYPE_ENUM;
				}
				int cfMaxValues = 1;
				if (!customField.IsMD_PROP_MAX_VALUESNull())
				{
					cfMaxValues = customField.MD_PROP_MAX_VALUES;
				}
				DataRow[] array = ((olapInformation != null && olapInformation.Tables.Count > 0) ? olapInformation.Tables[0].Select(string.Concat("MD_PROP_UID = '", customField.MD_PROP_UID, "'")) : null);
				if (array != null && array.Length > 0)
				{
					if ((bool)array[0]["MD_LOOKUP_IS_MEASURE"])
					{
						if (_context.Dal.Reporting.ReportingMetadata.ValidateCustomFieldNameAsOlapMeasure(customField.MD_PROP_UID, customField.MD_ENT_TYPE_UID, customField.MD_ENT_TYPE_UID, customField.MD_PROP_NAME) != CBS_CFNames.None)
						{
							_context.Error.AddRowErrorTag(959787630u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameInvalidForOlapMeasure);
							flag = true;
						}
						if (!ReportingMetadataDal.ValidateCustomFieldSettingsAsOlapMeasure(customField.MD_PROP_UID, customField.MD_ENT_TYPE_UID, customField.MD_ENT_TYPE_UID, cfRollup))
						{
							_context.Error.AddRowErrorTag(960000112u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldSettingsInvalidForOlapMeasure);
							flag = true;
						}
					}
					if (!customField.IsMD_PROP_UID_SECONDARYNull() && (bool)array[0]["MD_LOOKUP_IS_MEASURE_SECONDARY"])
					{
						if (_context.Dal.Reporting.ReportingMetadata.ValidateCustomFieldNameAsOlapMeasure(customField.MD_PROP_UID_SECONDARY, new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), customField.MD_ENT_TYPE_UID, customField.MD_PROP_NAME) != CBS_CFNames.None)
						{
							_context.Error.AddRowErrorTag(959787631u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameInvalidForOlapMeasure);
							flag = true;
						}
						if (ReportingMetadataDal.ValidateCustomFieldSettingsAsOlapMeasure(customField.MD_PROP_UID_SECONDARY, new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), customField.MD_ENT_TYPE_UID, cfRollup))
						{
							_context.Error.AddRowErrorTag(960000113u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldSettingsInvalidForOlapMeasure);
							flag = true;
						}
					}
					int num = (int)array[0]["MD_LOOKUP_DIMENSION_MASK"];
					if ((num & 0xF) != 0)
					{
						if (_context.Dal.Reporting.ReportingMetadata.ValidateCustomFieldNameAsOlapDimension(customField.MD_PROP_UID, customField.MD_ENT_TYPE_UID, customField.MD_ENT_TYPE_UID, customField.MD_PROP_NAME) != CBS_CFNames.None)
						{
							_context.Error.AddRowErrorTag(959787632u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameInvalidForOlapDimension);
							flag = true;
						}
						if (!ReportingMetadataDal.ValidateCustomFieldSettingsAsOlapDimension(customField.MD_PROP_UID, customField.MD_ENT_TYPE_UID, customField.MD_ENT_TYPE_UID, cfRollup, cfMaxValues))
						{
							_context.Error.AddRowErrorTag(960000114u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldSettingsInvalidForOlapDimension);
							flag = true;
						}
					}
					if (!customField.IsMD_PROP_UID_SECONDARYNull() && (num & 0x10) != 0)
					{
						if (_context.Dal.Reporting.ReportingMetadata.ValidateCustomFieldNameAsOlapDimension(customField.MD_PROP_UID, new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), customField.MD_ENT_TYPE_UID, customField.MD_PROP_NAME) != CBS_CFNames.None)
						{
							_context.Error.AddRowErrorTag(959787633u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameInvalidForOlapDimension);
							flag = true;
						}
						if (!ReportingMetadataDal.ValidateCustomFieldSettingsAsOlapDimension(customField.MD_PROP_UID, new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), customField.MD_ENT_TYPE_UID, cfRollup, cfMaxValues))
						{
							_context.Error.AddRowErrorTag(960000115u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameInvalidForOlapDimension);
							flag = true;
						}
					}
				}
				if (!flag)
				{
					hashtable.Add(customField.MD_PROP_NAME.ToLowerInvariant(), null);
				}
			}
			if (customField.IsMD_LOOKUP_TABLE_UIDNull())
			{
				if (!customField.IsMD_PROP_DEFAULT_VALUENull() || (!customField.IsMD_PROP_IS_LEAF_NODE_ONLYNull() && customField.MD_PROP_IS_LEAF_NODE_ONLY) || (!customField.IsMD_PROP_MAX_VALUESNull() && customField.MD_PROP_MAX_VALUES != 1) || (!customField.IsMD_PROP_USE_FOR_MATCHINGNull() && customField.MD_PROP_USE_FOR_MATCHING))
				{
					_context.Error.AddRowErrorTag(880376115u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldHasInvalidPropertiesForNonLookupTableCF, null);
				}
			}
			else
			{
				LookupTableMultiLangDataSet.LookupTablesRow lookupTablesRow = ltSchema.LookupTables.FindByLT_UID(customField.MD_LOOKUP_TABLE_UID);
				if (lookupTablesRow == null)
				{
					_context.Error.AddRowErrorTag(880376116u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidLookupTableUID);
				}
				else
				{
					if (!customField.IsMD_PROP_DEFAULT_VALUENull())
					{
						LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow = ltSchema.LookupTableStructures.FindByLT_STRUCT_UID(customField.MD_PROP_DEFAULT_VALUE);
						if (lookupTableStructuresRow == null || lookupTableStructuresRow.LT_UID != customField.MD_LOOKUP_TABLE_UID)
						{
							_context.Error.AddRowErrorTag(880376117u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidDefault, null);
						}
						else if (!customField.IsMD_PROP_IS_LEAF_NODE_ONLYNull() && customField.MD_PROP_IS_LEAF_NODE_ONLY && (int)lookupTableStructuresRow[_childCountColumnName] > 0)
						{
							_context.Error.AddRowErrorTag(880376118u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotHaveNonLeafNodeDefault, null);
						}
					}
					if (customField.MD_PROP_UID.Equals(CustomField.RBS_MD_PROP_UID))
					{
						if (!customField.MD_PROP_MAX_VALUES.Equals(1))
						{
							_context.Error.AddRowErrorTag(880376119u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidMaxValues, null);
						}
					}
					else if (!Enum.IsDefined(typeof(CustomField.AcceptableMaxValues), customField.MD_PROP_MAX_VALUES))
					{
						_context.Error.AddRowErrorTag(892696438u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidMaxValues, null);
					}
					LookupTableMultiLangDataSet.LookupTableMaskStructuresRow[] array2 = (LookupTableMultiLangDataSet.LookupTableMaskStructuresRow[])lookupTablesRow.GetChildRows("LookupTablesLookupTableMaskStructures");
					bool flag2 = false;
					LookupTables.MaskSequence lT_MASK_STRUCT_TYPE_ENUM = (LookupTables.MaskSequence)array2[0].LT_MASK_STRUCT_TYPE_ENUM;
					switch ((CustomField.Type)customField.MD_PROP_TYPE_ENUM)
					{
					case CustomField.Type.TEXT:
						if (lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.NUMBER_TEXT && lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.UPPERCASE && lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.LOWERCASE && lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.CHARACTERS)
						{
							flag2 = true;
						}
						break;
					case CustomField.Type.COST:
						if (lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.COST)
						{
							flag2 = true;
						}
						break;
					case CustomField.Type.NUMBER:
						if (lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.NUMBER_DECIMAL)
						{
							flag2 = true;
						}
						break;
					case CustomField.Type.DURATION:
						if (lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.DURATION)
						{
							flag2 = true;
						}
						break;
					case CustomField.Type.DATE:
						if (lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.DATE)
						{
							flag2 = true;
						}
						break;
					default:
						_context.Error.AddRowErrorTag(880376120u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidPropertyType, null);
						break;
					}
					if (flag2)
					{
						_context.Error.AddRowErrorTag(880376121u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldTypeDoesNotMatchLookupTableMask, null);
					}
				}
			}
			if (!customField.IsMD_PROP_USE_FOR_MATCHINGNull() && customField.MD_PROP_USE_FOR_MATCHING && customField.MD_ENT_TYPE_UID != new Guid(EntityCollection.Entities.ResourceEntity.UniqueId))
			{
				_context.Error.AddRowErrorTag(880376161u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldMatchingOnlyAvailableForResources, null);
			}
			if (!customField.IsMD_AGGREGATION_TYPE_ENUMNull())
			{
				if (!Enum.IsDefined(typeof(CustomField.SummaryRollup), customField.MD_AGGREGATION_TYPE_ENUM))
				{
					_context.Error.AddRowErrorTag(896825654u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidAggregationType, null);
				}
				else if (customField.MD_AGGREGATION_TYPE_ENUM != 10)
				{
					if (!customField.IsMD_LOOKUP_TABLE_UIDNull())
					{
						_context.Error.AddRowErrorTag(959787634u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidAggregationType, null);
					}
					else if (customField.MD_AGGREGATION_TYPE_ENUM == 9)
					{
						if (customField.IsMD_PROP_FORMULANull())
						{
							_context.Error.AddRowErrorTag(946105654u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidAggregationType);
						}
					}
					else
					{
						switch ((CustomField.Type)customField.MD_PROP_TYPE_ENUM)
						{
						case CustomField.Type.TEXT:
							_context.Error.AddRowErrorTag(946105655u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidAggregationType);
							break;
						case CustomField.Type.NUMBER:
							if (customField.MD_AGGREGATION_TYPE_ENUM != 4 && customField.MD_AGGREGATION_TYPE_ENUM != 5 && customField.MD_AGGREGATION_TYPE_ENUM != 2 && customField.MD_AGGREGATION_TYPE_ENUM != 6 && customField.MD_AGGREGATION_TYPE_ENUM != 7 && customField.MD_AGGREGATION_TYPE_ENUM != 0 && customField.MD_AGGREGATION_TYPE_ENUM != 1 && customField.MD_AGGREGATION_TYPE_ENUM != 3)
							{
								_context.Error.AddRowErrorTag(946105656u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidAggregationType);
							}
							break;
						case CustomField.Type.DURATION:
						case CustomField.Type.COST:
							if (customField.MD_AGGREGATION_TYPE_ENUM != 4 && customField.MD_AGGREGATION_TYPE_ENUM != 5 && customField.MD_AGGREGATION_TYPE_ENUM != 0 && customField.MD_AGGREGATION_TYPE_ENUM != 1 && customField.MD_AGGREGATION_TYPE_ENUM != 3)
							{
								_context.Error.AddRowErrorTag(946105657u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidAggregationType);
							}
							break;
						case CustomField.Type.DATE:
							if (customField.MD_AGGREGATION_TYPE_ENUM != 0 && customField.MD_AGGREGATION_TYPE_ENUM != 1)
							{
								_context.Error.AddRowErrorTag(946105697u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidAggregationType);
							}
							break;
						case CustomField.Type.FLAG:
							if (customField.MD_AGGREGATION_TYPE_ENUM != 0 && customField.MD_AGGREGATION_TYPE_ENUM != 1)
							{
								_context.Error.AddRowErrorTag(946105698u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidAggregationType);
							}
							break;
						}
					}
				}
			}
			else
			{
				customField.MD_AGGREGATION_TYPE_ENUM = 10;
			}
			if (!customField.IsMD_PROP_FORMULANull())
			{
				if (!customField.IsMD_PROP_IS_REQUIREDNull() && customField.MD_PROP_IS_REQUIRED)
				{
					_context.Error.AddRowErrorTag(929524336u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldFormulaFieldCannotBeRequired, null);
				}
				if (!customField.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull() && customField.MD_PROP_IS_WORKFLOW_CONTROLLED)
				{
					_context.Error.AddRowErrorTag(842544488u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldFormulaFieldCannotBeWorkflowControlled, null);
				}
				if (!customField.IsMD_PROP_COPY_ON_REASSIGNMENTNull() && customField.MD_PROP_COPY_ON_REASSIGNMENT)
				{
					_context.Error.AddRowErrorTag(846018425u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotSetValueOnFormulaFields, null);
				}
			}
			if (!customField.IsMD_PROP_IS_REQUIREDNull() && customField.MD_PROP_IS_REQUIRED)
			{
				if (customField.MD_PROP_TYPE_ENUM == 17)
				{
					customField.MD_PROP_IS_REQUIRED = false;
				}
				else if (customField.MD_PROP_UID.Equals(CustomField.PROJECT_STATE_MD_PROP_UID))
				{
					_context.Error.AddRowErrorTag(959805041u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotChangeBuiltInFields, null);
				}
				if (!customField.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull() && customField.MD_PROP_IS_WORKFLOW_CONTROLLED)
				{
					_context.Error.AddRowErrorTag(825307247u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotHaveRequiredFlagWhenWorkflowControlledFlagIsSet, null);
				}
			}
			if (!customField.IsMD_PROP_DEPARTMENT_UIDNull())
			{
				if (!CustomField.IsBuiltInCustomField(customField.MD_PROP_UID))
				{
					if (departmentsDataSet == null)
					{
						departmentsDataSet = _context.Dal.Operational.Admin.ReadDepartments(_context.LCID);
					}
					if (departmentsDataSet.Departments.FindByDEPARTMENT_UID(customField.MD_PROP_DEPARTMENT_UID) == null)
					{
						_context.Error.AddRowErrorTag(1953132644u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidDepartmentUid, null);
					}
				}
				else
				{
					_context.Error.AddRowErrorTag(1953132645u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotModifyDepartmentUidOnBuiltinFields, null);
				}
			}
			if (!customField.IsMD_PROP_IS_MULTILINE_TEXTNull() && customField.MD_PROP_IS_MULTILINE_TEXT)
			{
				if (customField.MD_PROP_TYPE_ENUM != 21)
				{
					_context.Error.AddRowErrorTag(2003657575u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldOnlyTextFieldsCanHaveMultilineText, null);
				}
				if (customField.MD_ENT_TYPE_UID != new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
				{
					_context.Error.AddRowErrorTag(2003657576u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldOnlyProjectFieldsCanHaveMultilineText, null);
				}
				if (!customField.IsMD_LOOKUP_TABLE_UIDNull())
				{
					_context.Error.AddRowErrorTag(2003657577u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotHaveBothLookupTableAndMultilineText, null);
				}
				if (!customField.IsMD_PROP_FORMULANull())
				{
					_context.Error.AddRowErrorTag(2003657578u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotHaveBothFormulaAndMultilineText, null);
				}
			}
			if (!customField.IsMD_PROP_DESCRIPTIONNull() && customField.MD_PROP_DESCRIPTION.Length > CustomField.MAX_MD_PROP_DESCRIPTION_LENGTH)
			{
				_context.Error.AddRowErrorTag(2003657579u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldDescriptionExceedsLimit, null);
			}
			if (!customField.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull() && customField.MD_PROP_IS_WORKFLOW_CONTROLLED)
			{
				if (customField.MD_ENT_TYPE_UID != new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
				{
					_context.Error.AddRowErrorTag(2003657580u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotChangeWorkflowControlledBehaviorForNonProjectCustomFields, null);
				}
				else if (CustomField.IsBuiltInCustomField(customField.MD_PROP_UID))
				{
					_context.Error.AddRowErrorTag(842544489u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotChangeBuiltInFields, null);
				}
			}
		}
	}

	private void ValidateCustomFields_Create(CustomFieldDataSet cfds, bool onlyConsiderNewRows)
	{
		int num = 0;
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfds.CustomFields)
		{
			if ((onlyConsiderNewRows && customField.RowState != DataRowState.Added) || customField.RowState == DataRowState.Deleted || customField.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			int num2 = (int)IDPrefixForEntity(customField);
			if (num2 == 1069547520)
			{
				continue;
			}
			bool flag = customField.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ResourceEntity.UniqueId) || customField.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.TaskEntity.UniqueId);
			if (customField.IsMD_PROP_IDNull())
			{
				customField.MD_PROP_ID = 0;
			}
			if (flag && customField.IsMD_PROP_ID_SECONDARYNull())
			{
				customField.MD_PROP_ID_SECONDARY = 0;
			}
			int maxAvailableID = 0;
			int maxAvailableID_Secondary = 0;
			bool matchesIntrinsicFieldName = false;
			int lookupTableUIDCount;
			CustomFieldDataSet customFieldDataSet2 = _context.Dal.CustomField.ReadCustomFieldsWithCriteria(customField.MD_PROP_UID, customField.MD_PROP_ID, customField.MD_PROP_NAME, out lookupTableUIDCount, num2, out maxAvailableID, flag, 255852544, out maxAvailableID_Secondary, customField.IsMD_PROP_UID_SECONDARYNull() ? PSUtility.NewSequentialUid() : customField.MD_PROP_UID_SECONDARY, (!customField.IsMD_PROP_ID_SECONDARYNull()) ? customField.MD_PROP_ID_SECONDARY : 0, out matchesIntrinsicFieldName);
			if (matchesIntrinsicFieldName)
			{
				_context.Error.AddRowErrorTag(880376163u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameMatchesIntrinsicField);
			}
			if (lookupTableUIDCount > 0)
			{
				_context.Error.AddRowErrorTag(880376164u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldUIDCannotMatchLookupTableUID);
			}
			if (_context.Dal.CustomField.CfUidIsInShadowTable(customField.MD_PROP_UID))
			{
				_context.Error.AddRowErrorTag(930112101u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, "MD_PROP_UID", PSErrorID.CustomFieldInvalidUID, null);
			}
			if (customFieldDataSet2.CustomFields.Rows.Count > 0)
			{
				if (customFieldDataSet2.CustomFields.Select(string.Concat("MD_PROP_UID = '", customField.MD_PROP_UID, "' OR MD_PROP_UID_SECONDARY = '", customField.MD_PROP_UID, "'")).Length > 0 || (!customField.IsMD_PROP_UID_SECONDARYNull() && customFieldDataSet2.CustomFields.Select(string.Concat("MD_PROP_UID = '", customField.MD_PROP_UID_SECONDARY, "' OR MD_PROP_UID_SECONDARY = '", customField.MD_PROP_UID_SECONDARY, "'")).Length > 0))
				{
					_context.Error.AddRowErrorTag(880376165u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldUIDAlreadyExists);
				}
				if ((customField.MD_PROP_ID > 0 && customFieldDataSet2.CustomFields.Select("MD_PROP_ID = " + customField.MD_PROP_ID + " OR MD_PROP_ID_SECONDARY = " + customField.MD_PROP_ID).Length > 0) || (!customField.IsMD_PROP_ID_SECONDARYNull() && customField.MD_PROP_ID_SECONDARY > 0 && customFieldDataSet2.CustomFields.Select("MD_PROP_ID = " + customField.MD_PROP_ID_SECONDARY + " OR MD_PROP_ID_SECONDARY = " + customField.MD_PROP_ID_SECONDARY).Length > 0))
				{
					_context.Error.AddRowErrorTag(880376166u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldIDAlreadyExists);
				}
				CustomFieldDataSet.CustomFieldsRow[] array = (CustomFieldDataSet.CustomFieldsRow[])customFieldDataSet2.CustomFields.Select("MD_PROP_NAME = '" + customField.MD_PROP_NAME + "'");
				CustomFieldDataSet.CustomFieldsRow[] array2 = array;
				foreach (CustomFieldDataSet.CustomFieldsRow r in array2)
				{
					if (EntitiesMatch(r, customField))
					{
						_context.Error.AddRowErrorTag(880376167u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameAlreadyExists);
					}
				}
			}
			if (customField.RowState != DataRowState.Added || !(customField.MD_PROP_UID == CustomField.RBS_MD_PROP_UID))
			{
				ArrangeUniqueID(cfds, customField, "MD_PROP_ID", ref maxAvailableID, num2);
				if (flag)
				{
					ArrangeUniqueID(cfds, customField, "MD_PROP_ID_SECONDARY", ref maxAvailableID_Secondary, 255852544);
				}
			}
			if (customField.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
			{
				customField.MD_PROP_ID |= 2097152;
			}
			if (flag)
			{
				if (customField.IsMD_PROP_UID_SECONDARYNull())
				{
					customField.MD_PROP_UID_SECONDARY = PSUtility.NewSequentialUid();
				}
				if (customField.MD_PROP_UID_SECONDARY.Equals(customField.MD_PROP_UID))
				{
					_context.Error.AddRowErrorTag(880376168u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldSecondaryUidCannotEqualUid);
				}
				if (_context.Dal.CustomField.CfUidIsInShadowTable(customField.MD_PROP_UID_SECONDARY))
				{
					_context.Error.AddRowErrorTag(930112102u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, "MD_PROP_UID_SECONDARY", PSErrorID.CustomFieldInvalidUID, null);
				}
			}
			else if (!customField.IsMD_PROP_UID_SECONDARYNull() || (!customField.IsMD_PROP_ID_SECONDARYNull() && customField.MD_PROP_ID_SECONDARY != 0))
			{
				_context.Error.AddRowErrorTag(880376169u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotHaveSecondaryUIDorIDForThisEntityType);
			}
			if (customField.MD_ENT_TYPE_UID.Equals(Microsoft.Office.Project.Server.Library.Optimizer.PROJECT_IMPACT_ENTITY_UID) && !customField.MD_PROP_UID.Equals(CustomField.PROJECT_IMPACT_MD_PROP_UID))
			{
				_context.Error.AddRowErrorTag(1634821990u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotAddProjectImpactField);
			}
			else if (customField.MD_ENT_TYPE_UID.Equals(Microsoft.Office.Project.Server.Library.Optimizer.RELATIVE_IMPORTANCE_ENTITY_UID) && !customField.MD_PROP_UID.Equals(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID))
			{
				_context.Error.AddRowErrorTag(1634821992u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotAddRelativeImportanceField);
			}
			switch ((CustomField.Type)customField.MD_PROP_TYPE_ENUM)
			{
			default:
				_context.Error.AddRowErrorTag(880376170u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidPropertyType);
				break;
			case CustomField.Type.DATE:
			case CustomField.Type.DURATION:
			case CustomField.Type.COST:
			case CustomField.Type.NUMBER:
			case CustomField.Type.FLAG:
			case CustomField.Type.TEXT:
				break;
			}
			customField.AcceptChanges();
			customField.SetAdded();
			if (++num > CustomField.NEW_CF_PER_REQUEST_LIMIT)
			{
				_context.Error.AddGeneralErrorTag(930112103u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Limit of allowed new custom fields per request excedeed.", PSErrorID.CustomFieldNewPerRequestLimitExcedeed);
			}
			if (!customField.IsMD_PROP_UID_SECONDARYNull())
			{
				customFieldDataSet.CustomFields.ImportRow(customField);
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		DataColumn column = cfds.CustomFields.Columns["MD_PROP_ID"];
		DataColumn column2 = customFieldDataSet.CustomFields.Columns["MD_PROP_UID_SECONDARY"];
		DataColumn column3 = customFieldDataSet.CustomFields.Columns["MD_PROP_ID_SECONDARY"];
		try
		{
			cfds.CustomFields.Constraints.Add("MD_PROP_ID", column, primaryKey: false);
			cfds.EnforceConstraints = true;
		}
		catch (ArgumentException)
		{
			_context.Error.AddGeneralErrorTag(926315880u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Multiple rows in the dataset were specified with the same MD_PROP_ID", PSErrorID.CustomFieldIDAlreadyExists);
		}
		try
		{
			customFieldDataSet.CustomFields.Constraints.Add("MD_PROP_UID_SECONDARY", column2, primaryKey: false);
			cfds.EnforceConstraints = true;
		}
		catch (ArgumentException)
		{
			_context.Error.AddGeneralErrorTag(926315881u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Multiple rows in the dataset were specified with the same MD_PROP_UID_SECONDARY", PSErrorID.CustomFieldUIDAlreadyExists);
		}
		try
		{
			customFieldDataSet.CustomFields.Constraints.Add("MD_PROP_ID_SECONDARY", column3, primaryKey: false);
			cfds.EnforceConstraints = true;
		}
		catch (ArgumentException)
		{
			_context.Error.AddGeneralErrorTag(926315882u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Multiple rows in the dataset were specified with the same MD_PROP_ID_SECONDARY", PSErrorID.CustomFieldIDAlreadyExists);
		}
	}

	private void ValidateCustomFields_Modify(CustomFieldDataSet cfds, LookupTableMultiLangDataSet ltSchema)
	{
		DataColumn column = cfds.CustomFields.Columns["MD_PROP_MAX_VALUES"];
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfds.CustomFields)
		{
			if (customField.RowState != DataRowState.Modified)
			{
				continue;
			}
			bool flag = !customField["MD_PROP_NAME", DataRowVersion.Original].Equals(customField["MD_PROP_NAME", DataRowVersion.Current]);
			if (CustomField.IsBuiltInCustomField(customField.MD_PROP_UID))
			{
				if (flag)
				{
					_context.Error.AddRowErrorTag(880376171u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotChangeBuiltInFields);
				}
				string[] columnNames = new string[5] { "MD_AGGREGATION_TYPE_ENUM", "MD_PROP_FORMULA", "MD_PROP_GRAPHICAL_INDICATOR", "MD_PROP_SUMM_GRAPHICAL_INDICATOR", "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR" };
				ValidateImmutableDataRowColumns(customField, columnNames, _context, PSErrorID.CustomFieldCannotChangeBuiltInFields);
				if (!customField.MD_PROP_UID.Equals(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID) && !customField.MD_PROP_UID.Equals(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID))
				{
					ValidateImmutableDataRowColumns(customField, new string[1] { "MD_PROP_MAX_VALUES" }, _context, PSErrorID.CustomFieldCannotChangeBuiltInFields);
				}
				if (customField.MD_PROP_UID.Equals(CustomField.RBS_MD_PROP_UID))
				{
					ValidateImmutableDataRowColumn(customField, "MD_PROP_DEFAULT_VALUE", _context, PSErrorID.CustomFieldCannotChangeBuiltInFields);
				}
				if (customField.MD_PROP_UID.Equals(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID))
				{
					string[] columnNames2 = new string[2] { "MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP", "MD_PROP_ROLLDOWN_TO_ASSN" };
					ValidateImmutableDataRowColumns(customField, columnNames2, _context, PSErrorID.CustomFieldCannotChangeBuiltInFields);
				}
				else if (customField.MD_PROP_UID.Equals(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID))
				{
					string[] columnNames3 = new string[1] { "MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP" };
					ValidateImmutableDataRowColumns(customField, columnNames3, _context, PSErrorID.CustomFieldCannotChangeBuiltInFields);
				}
				Guid guid = (Guid)customField["MD_ENT_TYPE_UID", DataRowVersion.Original];
				Guid guid2 = (Guid)customField["MD_PROP_UID", DataRowVersion.Original];
				if (guid.Equals(Microsoft.Office.Project.Server.Library.Optimizer.PROJECT_IMPACT_ENTITY_UID) && guid2.Equals(CustomField.PROJECT_IMPACT_MD_PROP_UID))
				{
					_context.Error.AddRowErrorTag(862877803u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotChangeBuiltInFields);
				}
				else if (guid.Equals(Microsoft.Office.Project.Server.Library.Optimizer.RELATIVE_IMPORTANCE_ENTITY_UID) && guid2.Equals(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID))
				{
					_context.Error.AddRowErrorTag(862877804u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotChangeBuiltInFields);
				}
			}
			if (flag && HasDuplicateNameInDB(customField))
			{
				_context.Error.AddRowErrorTag(880376172u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldNameAlreadyExists);
			}
			int num = (customField.IsNull(column, DataRowVersion.Original) ? 1 : ((int)customField["MD_PROP_MAX_VALUES", DataRowVersion.Original]));
			int num2 = (int)customField["MD_PROP_MAX_VALUES", DataRowVersion.Current];
			if (num > num2)
			{
				_context.Error.AddRowErrorTag(880376173u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldInvalidMaxValues);
			}
			object obj = customField["MD_LOOKUP_TABLE_UID", DataRowVersion.Original];
			object obj2 = customField["MD_LOOKUP_TABLE_UID", DataRowVersion.Current];
			if ((!customField.MD_PROP_UID.Equals(CustomField.TEAM_MD_PROP_UID) && !obj.Equals(obj2)) || (customField.MD_PROP_UID.Equals(CustomField.TEAM_MD_PROP_UID) && !string.IsNullOrEmpty(obj.ToString()) && !obj.Equals(obj2)))
			{
				_context.Error.AddRowErrorTag(909337962u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotChangeLookupTable);
			}
			string[] columnNames4 = new string[5] { "MD_PROP_ID", "MD_ENT_TYPE_UID", "MD_PROP_TYPE_ENUM", "MD_PROP_ID_SECONDARY", "MD_PROP_UID_SECONDARY" };
			ValidateImmutableDataRowColumns(customField, columnNames4, _context, PSErrorID.CustomFieldCannotModifyCertainValuesOnceDefined);
		}
	}

	private void ValidateCustomFields_Delete(CustomFieldDataSet cfs)
	{
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfs.CustomFields)
		{
			if (customField.RowState == DataRowState.Deleted && CustomField.IsBuiltInCustomField((Guid)customField["MD_PROP_UID", DataRowVersion.Original]))
			{
				_context.Error.AddRowErrorTag(880376175u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField, PSErrorID.CustomFieldCannotChangeBuiltInFields);
			}
		}
	}

	private static void ValidateImmutableDataRowColumns(DataRow row, string[] columnNames, IPlatformContext context, PSErrorID psErrorId)
	{
		foreach (string columnName in columnNames)
		{
			ValidateImmutableDataRowColumn(row, columnName, context, psErrorId);
		}
	}

	private static void ValidateImmutableDataRowColumn(DataRow row, string columnName, IPlatformContext context, PSErrorID psErrorId)
	{
		object obj = row[columnName, DataRowVersion.Original];
		object obj2 = row[columnName, DataRowVersion.Current];
		if (!obj.Equals(obj2))
		{
			context.Error.AddRowErrorTag(1953132646u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, psErrorId, columnName);
		}
	}

	internal CustomFieldDataSet ReadCustomFieldsByMdPropUidsSecondary(Guid[] md_prop_uids_secondary)
	{
		return _context.Dal.CustomField.ReadCustomFieldsSecondary(md_prop_uids_secondary);
	}

	private void ArrangeUniqueID(CustomFieldDataSet cfds, CustomFieldDataSet.CustomFieldsRow row, string colName, ref int maxUsedID, int prefix)
	{
		if ((int)row[colName] == 0)
		{
			while (true)
			{
				if ((0xFFFF & maxUsedID) >= 32768)
				{
					row[colName] = maxUsedID + 1;
				}
				else
				{
					row[colName] = prefix + 32768;
				}
				string filterExpression = colName + " = " + ((int)row[colName] & -2097153) + " OR " + colName + " = " + ((int)row[colName] | 0x200000);
				CustomFieldDataSet.CustomFieldsRow[] array = (CustomFieldDataSet.CustomFieldsRow[])cfds.CustomFields.Select(filterExpression);
				if (array == null || array.Length <= 1)
				{
					break;
				}
				maxUsedID = (int)row[colName];
			}
		}
		if ((0x3FC00000 & (int)row[colName]) != prefix)
		{
			_context.Error.AddRowErrorTag(880376176u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldMaskDoesNotMatchEntityType, colName);
		}
		int num = 0xFFFF & (int)row[colName];
		if (num < 32768 || 65535 < num)
		{
			_context.Error.AddRowErrorTag(880376177u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldLowerOrderBitsOutOfRange, colName);
		}
	}

	private bool HasDuplicateNameInDB(CustomFieldDataSet.CustomFieldsRow row)
	{
		bool matchesIntrinsicFieldName = false;
		int lookupTableUIDCount;
		int maxAvailableID;
		int maxAvailableID_Secondary;
		CustomFieldDataSet customFieldDataSet = _context.Dal.CustomField.ReadCustomFieldsWithCriteria(row.MD_PROP_UID, 0, row.MD_PROP_NAME, out lookupTableUIDCount, (int)IDPrefixForEntity(row), out maxAvailableID, needSecondaryID: false, 0, out maxAvailableID_Secondary, PSUtility.NewSequentialUid(), 0, out matchesIntrinsicFieldName);
		if (matchesIntrinsicFieldName)
		{
			return true;
		}
		CustomFieldDataSet.CustomFieldsRow[] array = (CustomFieldDataSet.CustomFieldsRow[])customFieldDataSet.CustomFields.Select("MD_PROP_NAME = '" + row.MD_PROP_NAME.Replace("'", "''") + "'");
		foreach (CustomFieldDataSet.CustomFieldsRow customFieldsRow in array)
		{
			if (EntitiesMatch(customFieldsRow, row) && !row.MD_PROP_UID.Equals(customFieldsRow.MD_PROP_UID))
			{
				return true;
			}
		}
		return false;
	}

	private LookupTableMultiLangDataSet GetListOfRelevantLookupTables(CustomFieldDataSet cfds)
	{
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		for (int i = 0; i < cfds.CustomFields.Rows.Count; i++)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = (CustomFieldDataSet.CustomFieldsRow)cfds.CustomFields.Rows[i];
			if (customFieldsRow.RowState != DataRowState.Deleted && customFieldsRow.RowState != DataRowState.Unchanged)
			{
				if (!customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
				{
					list.Add(customFieldsRow.MD_LOOKUP_TABLE_UID);
				}
				if (!customFieldsRow.IsMD_PROP_DEFAULT_VALUENull())
				{
					list2.Add(customFieldsRow.MD_PROP_DEFAULT_VALUE);
				}
			}
		}
		if (list.Count > 0 || list2.Count > 0)
		{
			return _context.Dal.LookupTable.ReadLookupTableInfoByUids(list.ToSet(), list2.ToSet());
		}
		return null;
	}

	private bool EntitiesMatch(CustomFieldDataSet.CustomFieldsRow r1, CustomFieldDataSet.CustomFieldsRow r2)
	{
		return IDPrefixForEntity(r1) == IDPrefixForEntity(r2);
	}

	private CustomField.Prefix IDPrefixForEntity(CustomFieldDataSet.CustomFieldsRow row)
	{
		if (row.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
		{
			return CustomField.Prefix.Task_And_Proj;
		}
		if (row.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.TaskEntity.UniqueId))
		{
			return CustomField.Prefix.Task_And_Proj;
		}
		if (row.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ResourceEntity.UniqueId))
		{
			return CustomField.Prefix.Resource;
		}
		if (row.MD_ENT_TYPE_UID == Microsoft.Office.Project.Server.Library.Optimizer.PROJECT_IMPACT_ENTITY_UID)
		{
			return CustomField.Prefix.Impact;
		}
		if (row.MD_ENT_TYPE_UID == Microsoft.Office.Project.Server.Library.Optimizer.RELATIVE_IMPORTANCE_ENTITY_UID)
		{
			return CustomField.Prefix.Relative_Importance;
		}
		_context.Error.AddRowErrorTag(880376178u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldInvalidEntity);
		return CustomField.Prefix.BITWISEMASK;
	}

	private void HandleCustomFieldDeletes(CustomFieldDataSet cfs)
	{
		ArrayList arrayList = new ArrayList();
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfs.CustomFields)
		{
			if (customField.RowState == DataRowState.Deleted)
			{
				arrayList.Add(customField["MD_PROP_UID", DataRowVersion.Original]);
			}
		}
		_context.Dal.BeginTransaction();
		_context.Dal.CustomField.DeleteCustomFieldsPublished((Guid[])arrayList.ToArray(typeof(Guid)));
		if (_context.Error.HasErrors)
		{
			_context.Dal.RollbackTransaction();
		}
		else
		{
			_context.Dal.CommitTransaction();
		}
	}

	private CustomFieldsEventManager.StorePostMethodsToFire HandlePreEventThrowing(CustomFieldDataSet cfs, ServerEventManager sem, out Dictionary<Guid, ReportingChangeType> queueEvents, out List<IPreEventArgs> retPreEventArgs)
	{
		CustomFieldsEventManager.StorePostMethodsToFire storePostMethodsToFire = new CustomFieldsEventManager.StorePostMethodsToFire(_context, sem.CustomFields);
		Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(cfs.CustomFields, includeFromAddedRows: false, includeFromModifiedRows: false, includeFromDeletedRows: true, includeFromUnchangedRows: false);
		bool flag = false;
		bool flag2 = false;
		retPreEventArgs = new List<IPreEventArgs>();
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfs.CustomFields)
		{
			if (customField.RowState == DataRowState.Added)
			{
				flag = true;
			}
			if (customField.RowState == DataRowState.Modified)
			{
				flag2 = true;
			}
			if (flag && flag2)
			{
				break;
			}
		}
		if (flag)
		{
			CustomFieldsPreEventArgs e = new CustomFieldsPreEventArgs(cfs);
			retPreEventArgs.Add(sem.CustomFields.FireCreating(_context, e));
			storePostMethodsToFire.AddPostMethod(CustomFieldsEventManager.CustomFieldsPostEventMethods.FireCreated, e);
		}
		if (flag2)
		{
			CustomFieldsPreEventArgs e2 = new CustomFieldsPreEventArgs(cfs);
			retPreEventArgs.Add(sem.CustomFields.FireUpdating(_context, e2));
			storePostMethodsToFire.AddPostMethod(CustomFieldsEventManager.CustomFieldsPostEventMethods.FireUpdated, e2);
		}
		if (array != null && array.Length > 0)
		{
			CustomFieldsDeletePreEventArgs e3 = new CustomFieldsDeletePreEventArgs(array);
			retPreEventArgs.Add(sem.CustomFields.FireDeleting(_context, e3));
			storePostMethodsToFire.AddPostMethod(CustomFieldsEventManager.CustomFieldsPostEventMethods.FireDeleted, e3);
		}
		queueEvents = new Dictionary<Guid, ReportingChangeType>();
		foreach (CustomFieldDataSet.CustomFieldsRow customField2 in cfs.CustomFields)
		{
			Guid key = ((customField2.RowState == DataRowState.Deleted) ? ((Guid)customField2["MD_PROP_UID", DataRowVersion.Original]) : customField2.MD_PROP_UID);
			switch (customField2.RowState)
			{
			case DataRowState.Added:
				queueEvents.Add(key, ReportingChangeType.Add);
				break;
			case DataRowState.Deleted:
				queueEvents.Add(key, ReportingChangeType.Delete);
				break;
			case DataRowState.Unchanged:
			case DataRowState.Modified:
				queueEvents.Add(key, ReportingChangeType.Alter);
				break;
			case DataRowState.Detached:
				_context.Error.FailNowTag(880376179u, ULSCat.msoulscat_PS_ProjectServerGeneral);
				break;
			}
		}
		return storePostMethodsToFire;
	}

	private void HandleWorkflowRelatedUpdates(CustomFieldDataSet cfs)
	{
		List<Guid> list = new List<Guid>();
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfs.CustomFields)
		{
			if (customField.RowState != DataRowState.Modified && customField.RowState != DataRowState.Deleted)
			{
				continue;
			}
			object obj = customField["MD_PROP_IS_WORKFLOW_CONTROLLED", DataRowVersion.Original];
			bool flag = obj != null && obj != DBNull.Value && (bool)obj;
			if (customField.RowState == DataRowState.Modified)
			{
				if (!customField.MD_PROP_IS_WORKFLOW_CONTROLLED && flag)
				{
					list.Add(customField.MD_PROP_UID);
				}
			}
			else if (customField.RowState == DataRowState.Deleted && flag)
			{
				list.Add((Guid)customField["MD_PROP_UID", DataRowVersion.Original]);
			}
		}
		if (list.Count > 0)
		{
			Workflow workflow = new Workflow(_context);
			workflow.CleanupCustomFieldStages(list.ToArray());
		}
	}

	private static CustomFieldDataSet.CustomFieldsRow FindMatchingRow(CustomFieldDataSet.CustomFieldsDataTable table, Guid cfUID)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = null;
		customFieldsRow = table.FindByMD_PROP_UID(cfUID);
		if (customFieldsRow == null)
		{
			for (int i = 0; i < table.Rows.Count; i++)
			{
				CustomFieldDataSet.CustomFieldsRow customFieldsRow2 = (CustomFieldDataSet.CustomFieldsRow)table.Rows[i];
				if (!customFieldsRow2.IsMD_PROP_UID_SECONDARYNull() && cfUID == customFieldsRow2.MD_PROP_UID_SECONDARY)
				{
					customFieldsRow = customFieldsRow2;
					break;
				}
			}
		}
		return customFieldsRow;
	}

	public void ValidateForProject(DataTable customFieldsTable, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, Guid projectUid)
	{
		Validate(customFieldsTable, entityPrimaryKeyName, parentTable, entityTypeUid, projectUid);
	}

	public void ValidateForProject(DataTable customFieldsTable, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, Guid projectUid, bool fromWinProj)
	{
		Validate(customFieldsTable, entityPrimaryKeyName, parentTable, entityTypeUid, projectUid, deleteCFValuesOnModify: false, fromWinProj, null);
	}

	public void ValidateForProject(DataTable customFieldsTable, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, Guid projectUid, bool fromWinProj, ModifiedDeptEntities modifiedDeptEntities)
	{
		Validate(customFieldsTable, entityPrimaryKeyName, parentTable, entityTypeUid, projectUid, deleteCFValuesOnModify: false, fromWinProj, modifiedDeptEntities);
	}

	public void Validate(DataTable customFieldsTable, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, bool deleteCFValuesOnModify, bool fromWinProj)
	{
		Validate(customFieldsTable, entityPrimaryKeyName, parentTable, entityTypeUid, Guid.Empty, deleteCFValuesOnModify, fromWinProj, null);
	}

	private void Validate(DataTable customFieldsTable, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, Guid projectUid)
	{
		Validate(customFieldsTable, entityPrimaryKeyName, parentTable, entityTypeUid, projectUid, deleteCFValuesOnModify: false, fromWinProj: true, null);
	}

	private void Validate(DataTable customFieldsTable, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, Guid projectUid, bool deleteCFValuesOnModify, bool fromWinProj, ModifiedDeptEntities modifiedDeptEntities)
	{
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Read custom field data: " + customFieldsTable.TableName);
		Guid[] entityPKs;
		BatchResultForQuery<CustomFieldDataSet> customFieldDefinitionsForTable = GetCustomFieldDefinitionsForTable(sqlBatchRequest, customFieldsTable, entityPrimaryKeyName, entityTypeUid, projectUid, out entityPKs);
		sqlBatchRequest.ProcessRequests();
		if (customFieldDefinitionsForTable != null && customFieldDefinitionsForTable.DataSet != null)
		{
			ValidateInternal(customFieldsTable, entityPrimaryKeyName, parentTable, entityTypeUid, projectUid, deleteCFValuesOnModify, fromWinProj, modifiedDeptEntities, customFieldDefinitionsForTable.DataSet, entityPKs);
		}
	}

	internal void ValidateInternal(DataTable customFieldsData, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, Guid projectUid, bool deleteCFValuesOnModify, bool fromWinProj, ModifiedDeptEntities modifiedDeptEntities, CustomFieldDataSet customFieldDefinitions, Guid[] entityPKs, LookupTableMultiLangDataSet ltData = null, Guid? projectSummaryTaskUid = null)
	{
		string propUidColumnName = ((entityTypeUid != new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId)) ? "MD_PROP_UID" : "MD_PROP_UID_SECONDARY");
		string propIdColumnName = ((entityTypeUid != new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId)) ? "MD_PROP_ID" : "MD_PROP_ID_SECONDARY");
		DataColumn[] valueColumns = new DataColumn[6]
		{
			customFieldsData.Columns["FLAG_VALUE"],
			customFieldsData.Columns["TEXT_VALUE"],
			customFieldsData.Columns["DATE_VALUE"],
			customFieldsData.Columns["CODE_VALUE"],
			customFieldsData.Columns["DUR_VALUE"],
			customFieldsData.Columns["NUM_VALUE"]
		};
		DataColumn dcEntityPK = customFieldsData.Columns[entityPrimaryKeyName];
		HashSet<Guid> entityPrimaryKeys = entityPKs.ToSet();
		Hashtable ltUIDs = new Hashtable();
		Hashtable ltStructUIDs = new Hashtable();
		Hashtable cfRowsByCustomFieldUID = new Hashtable();
		if (_context.Error.HasErrors)
		{
			return;
		}
		DataTable dataTable = null;
		if (customFieldDefinitions.Tables.Contains("CustomFieldValues"))
		{
			dataTable = customFieldDefinitions.Tables["CustomFieldValues"];
			dataTable.AcceptChanges();
		}
		int capacity = ((dataTable != null) ? (dataTable.Rows.Count * 2) : 0);
		Hashtable nonLTRowsByUIDandPropUID = new Hashtable(capacity);
		Hashtable ltRowsByUIDandPropUID = new Hashtable(capacity);
		Hashtable rowsByCustomFieldUID = new Hashtable(capacity);
		AddMissingDefaultValues(customFieldsData, entityPrimaryKeyName, parentTable, entityTypeUid, projectUid, customFieldDefinitions, ref ltData, propUidColumnName, propIdColumnName, dcEntityPK);
		if (dataTable != null && !deleteCFValuesOnModify)
		{
			CatalogExistingCFValues(entityPrimaryKeyName, deleteCFValuesOnModify, dataTable, nonLTRowsByUIDandPropUID, rowsByCustomFieldUID);
		}
		HandleDeletedCFRows(customFieldsData, entityPrimaryKeyName, dataTable, nonLTRowsByUIDandPropUID, rowsByCustomFieldUID);
		if (!_context.Error.HasErrors)
		{
			ValidateCustomFieldDefinitions(customFieldsData, entityPrimaryKeyName, deleteCFValuesOnModify, fromWinProj, customFieldDefinitions, propUidColumnName, propIdColumnName, valueColumns, ltUIDs, ltStructUIDs, cfRowsByCustomFieldUID, nonLTRowsByUIDandPropUID, rowsByCustomFieldUID);
			if (!_context.Error.HasErrors)
			{
				ValidateLookupTableCFs(customFieldsData, entityPrimaryKeyName, ltData, ltUIDs, ltStructUIDs, cfRowsByCustomFieldUID, ref ltRowsByUIDandPropUID, rowsByCustomFieldUID);
				ValidateWorkflowControlledCFs(customFieldsData, entityTypeUid, projectUid, customFieldDefinitions);
				EnsureRequiredCustomFields(customFieldsData, entityPrimaryKeyName, parentTable, entityTypeUid, projectUid, fromWinProj, ref modifiedDeptEntities, customFieldDefinitions, entityPrimaryKeys, dataTable, nonLTRowsByUIDandPropUID, ltRowsByUIDandPropUID, projectSummaryTaskUid);
			}
		}
	}

	private void ValidateLookupTableCFs(DataTable customFieldsData, string entityPrimaryKeyName, LookupTableMultiLangDataSet ltData, Hashtable ltUIDs, Hashtable ltStructUIDs, Hashtable cfRowsByCustomFieldUID, ref Hashtable ltRowsByUIDandPropUID, Hashtable rowsByCustomFieldUID)
	{
		if (_context.Error.HasErrors || ltUIDs.Count <= 0 || ltStructUIDs.Count <= 0)
		{
			return;
		}
		ltRowsByUIDandPropUID = new Hashtable(rowsByCustomFieldUID.Count / 2);
		foreach (DataRow value in rowsByCustomFieldUID.Values)
		{
			if (!value.IsNull("CODE_VALUE"))
			{
				ValidateSingleValueLT(customFieldsData, entityPrimaryKeyName, ltData, cfRowsByCustomFieldUID, ltRowsByUIDandPropUID, value);
			}
		}
		foreach (object value2 in ltRowsByUIDandPropUID.Values)
		{
			ValidateMultiValueCFCounts(cfRowsByCustomFieldUID, value2);
		}
	}

	private void ValidateMultiValueCFCounts(Hashtable cfRowsByCustomFieldUID, object obj)
	{
		if (obj.GetType() == typeof(Hashtable))
		{
			Hashtable hashtable = (Hashtable)obj;
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = null;
			foreach (DataRow value in hashtable.Values)
			{
				customFieldsRow = (CustomFieldDataSet.CustomFieldsRow)cfRowsByCustomFieldUID[value["CUSTOM_FIELD_UID"]];
				if (customFieldsRow != null)
				{
					break;
				}
			}
			if (customFieldsRow == null || customFieldsRow.MD_PROP_MAX_VALUES >= hashtable.Count)
			{
				return;
			}
			{
				foreach (DataRow value2 in hashtable.Values)
				{
					if (value2.RowState == DataRowState.Added || value2.RowState == DataRowState.Modified)
					{
						_context.Error.AddRowErrorTag(880376423u, ULSCat.msoulscat_PS_ProjectServerGeneral, value2, PSErrorID.CustomFieldMaxValuesExceeded);
					}
				}
				return;
			}
		}
		_context.Error.FailIfFalseTag(880376424u, ULSCat.msoulscat_PS_ProjectServerGeneral, obj.GetType().BaseType == typeof(DataRow) || obj.GetType() == typeof(DataRow));
	}

	private void ValidateSingleValueLT(DataTable customFieldsData, string entityPrimaryKeyName, LookupTableMultiLangDataSet ltData, Hashtable cfRowsByCustomFieldUID, Hashtable ltRowsByUIDandPropUID, DataRow dr)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = (CustomFieldDataSet.CustomFieldsRow)cfRowsByCustomFieldUID[dr["CUSTOM_FIELD_UID"]];
		_context.Error.FailIfFalseTag(880376376u, ULSCat.msoulscat_PS_ProjectServerGeneral, customFieldsRow == null == (dr.RowState == DataRowState.Unchanged));
		if (customFieldsRow != null)
		{
			LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow = ltData.LookupTableStructures.FindByLT_STRUCT_UID((Guid)dr[customFieldsData.Columns["CODE_VALUE"]]);
			LookupTableMultiLangDataSet.LookupTablesRow lookupTablesRow = ltData.LookupTables.FindByLT_UID(customFieldsRow.MD_LOOKUP_TABLE_UID);
			_context.Error.FailIfFalseTag(880376377u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTablesRow != null);
			if (lookupTableStructuresRow == null || lookupTableStructuresRow.LT_UID != lookupTablesRow.LT_UID)
			{
				_context.Error.AddRowErrorTag(880376417u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldCodeValueDoesNotMatchLookupTable);
			}
			if (!customFieldsRow.IsMD_PROP_IS_LEAF_NODE_ONLYNull() && customFieldsRow.MD_PROP_IS_LEAF_NODE_ONLY && lookupTableStructuresRow != null && (int)lookupTableStructuresRow[_childCountColumnName] > 0)
			{
				_context.Error.AddRowErrorTag(880376418u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldCodeValueIsNotLeafNode);
			}
		}
		string key = PerSlotKey(dr, entityPrimaryKeyName);
		if (ltRowsByUIDandPropUID.ContainsKey(key))
		{
			object obj = ltRowsByUIDandPropUID[key];
			Hashtable hashtable = null;
			if (obj.GetType() == typeof(DataRow) || obj.GetType().BaseType == typeof(DataRow))
			{
				hashtable = new Hashtable(50);
				hashtable.Add(((DataRow)obj)["CODE_VALUE"], obj);
				ltRowsByUIDandPropUID.Remove(key);
				ltRowsByUIDandPropUID.Add(key, hashtable);
			}
			else if (obj.GetType() == typeof(Hashtable))
			{
				hashtable = (Hashtable)obj;
			}
			else
			{
				_context.Error.FailNowTag(880376419u, ULSCat.msoulscat_PS_ProjectServerGeneral);
			}
			if (hashtable.ContainsKey(dr["CODE_VALUE"]))
			{
				DataRow dataRow = (DataRow)hashtable[dr["CODE_VALUE"]];
				bool testCase = false;
				if (dataRow.RowState == DataRowState.Added || dataRow.RowState == DataRowState.Modified)
				{
					testCase = true;
					_context.Error.AddRowErrorTag(880376420u, ULSCat.msoulscat_PS_ProjectServerGeneral, dataRow, PSErrorID.CustomFieldCodeValueAlreadyUsed);
				}
				if (dr.RowState == DataRowState.Added || dr.RowState == DataRowState.Modified)
				{
					testCase = true;
					_context.Error.AddRowErrorTag(880376421u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldCodeValueAlreadyUsed);
				}
				_context.Error.FailIfFalseTag(880376422u, ULSCat.msoulscat_PS_ProjectServerGeneral, testCase);
			}
			else
			{
				hashtable.Add(dr["CODE_VALUE"], dr);
			}
		}
		else
		{
			ltRowsByUIDandPropUID.Add(key, dr);
		}
	}

	private void EnsureRequiredCustomFields(DataTable customFieldsData, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, Guid projectUid, bool fromWinProj, ref ModifiedDeptEntities modifiedDeptEntities, CustomFieldDataSet customFieldDefinitions, HashSet<Guid> entityPrimaryKeys, DataTable existingDataTable, Hashtable nonLTRowsByUIDandPropUID, Hashtable ltRowsByUIDandPropUID, Guid? projectSummaryTaskUid)
	{
		if (_context.Error.HasErrors || fromWinProj)
		{
			return;
		}
		DataColumn column = parentTable.Columns[entityPrimaryKeyName];
		foreach (DataRow row in parentTable.Rows)
		{
			if (row.RowState != DataRowState.Deleted)
			{
				if (!entityPrimaryKeys.Contains((Guid)row[column]))
				{
					entityPrimaryKeys.Add((Guid)row[column]);
				}
				continue;
			}
			Guid item = (Guid)row[column, DataRowVersion.Original];
			if (entityPrimaryKeys.Contains(item))
			{
				entityPrimaryKeys.Remove(item);
			}
		}
		RemoveSummaryTaskKeys(entityTypeUid, projectUid, entityPrimaryKeys, projectSummaryTaskUid);
		DepartmentEntityMap departmentEntityMap = null;
		if (entityTypeUid == new Guid(EntityCollection.Entities.TaskEntity.UniqueId))
		{
			if (modifiedDeptEntities == null)
			{
				throw new ArgumentException("Modified Departments are expected for Task CFs", "modifiedDepartments");
			}
			departmentEntityMap = DepartmentHelper.CreateDepartmentEntityMap(customFieldsData);
		}
		else
		{
			modifiedDeptEntities = DepartmentHelper.GetModifiedDeptEntities(customFieldsData, entityPrimaryKeyName, entityTypeUid);
		}
		DepartmentHelper departmentHelper = new DepartmentHelper(_context, entityTypeUid, modifiedDeptEntities, departmentEntityMap);
		if (!_validateRequiredFields)
		{
			return;
		}
		foreach (CustomFieldDataSet.CustomFieldsRow cfr in customFieldDefinitions.CustomFields)
		{
			if (!cfr.MD_PROP_IS_REQUIRED || (!cfr.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull() && cfr.MD_PROP_IS_WORKFLOW_CONTROLLED))
			{
				continue;
			}
			foreach (Guid primaryKey in entityPrimaryKeys)
			{
				if (ignoreRequiredCheck(parentTable, primaryKey, cfr) || !departmentHelper.IsCustomFieldRequiredForEntity(cfr, primaryKey))
				{
					continue;
				}
				Hashtable hashtable = ((cfr.IsMD_LOOKUP_TABLE_UIDNull() || cfr.MD_LOOKUP_TABLE_UID.Equals(Guid.Empty)) ? nonLTRowsByUIDandPropUID : ltRowsByUIDandPropUID);
				Guid guid = primaryKey;
				string key = guid.ToString(string.Empty, CultureInfo.InvariantCulture) + cfr.MD_PROP_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
				DataRow[] array = new DataRow[0];
				if (existingDataTable != null)
				{
					array = (from r in existingDataTable.AsEnumerable()
						where r.Field<Guid>("MD_PROP_UID") == cfr.MD_PROP_UID && r.Field<Guid>(entityPrimaryKeyName) == primaryKey
						where projectUid == Guid.Empty || r.Field<Guid>("PROJ_UID") == projectUid
						select r).ToArray();
				}
				if (array.Length == 0 && (hashtable == null || !hashtable.ContainsKey(key)))
				{
					DataRow[] array2 = (from r in parentTable.AsEnumerable()
						where r.RowState != DataRowState.Deleted
						where r.Field<Guid>(entityPrimaryKeyName) == primaryKey
						select r).ToArray();
					if (array2.Length > 0)
					{
						_context.Error.AddRowErrorTag(926315885u, ULSCat.msoulscat_PS_ProjectServerGeneral, array2[0], PSErrorID.CustomFieldRequiredValueNotProvided, cfr.MD_PROP_UID.ToString(string.Empty, CultureInfo.InvariantCulture));
						continue;
					}
					IPSError error = _context.Error;
					ULSCat msoulscat_PS_ProjectServerGeneral = ULSCat.msoulscat_PS_ProjectServerGeneral;
					Guid guid2 = primaryKey;
					error.AddGeneralErrorTag(926315886u, msoulscat_PS_ProjectServerGeneral, guid2.ToString(string.Empty, CultureInfo.InvariantCulture), PSErrorID.CustomFieldRequiredValueNotProvided);
				}
			}
		}
	}

	private void RemoveSummaryTaskKeys(Guid entityTypeUid, Guid projectUid, HashSet<Guid> entityPrimaryKeys, Guid? projectSummaryTaskUid)
	{
		if (_context.Error.HasErrors || !(entityTypeUid == new Guid(EntityCollection.Entities.TaskEntity.UniqueId)) || !_validateRequiredFields)
		{
			return;
		}
		if (!projectSummaryTaskUid.HasValue)
		{
			Guid projectSummaryTask = Guid.Empty;
			if (_useWorkingStore)
			{
				_context.Dal.Working.Project.GetProjectSummaryTask(projectUid, ref projectSummaryTask);
			}
			else
			{
				_context.Dal.Project.GetProjectSummaryTask(projectUid, ref projectSummaryTask);
			}
			projectSummaryTaskUid = projectSummaryTask;
		}
		if (entityPrimaryKeys.Contains(projectSummaryTaskUid.Value))
		{
			entityPrimaryKeys.Remove(projectSummaryTaskUid.Value);
		}
	}

	private void ValidateWorkflowControlledCFs(DataTable customFieldsData, Guid entityTypeUid, Guid projectUid, CustomFieldDataSet customFieldDefinitions)
	{
		if (_context.Error.HasErrors || !(entityTypeUid == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId)))
		{
			return;
		}
		Workflow workflow = new Workflow(_context);
		foreach (DataRow row in customFieldsData.Rows)
		{
			DataRowVersion version;
			if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified)
			{
				version = DataRowVersion.Current;
			}
			else
			{
				if (row.RowState != DataRowState.Deleted)
				{
					continue;
				}
				version = DataRowVersion.Original;
			}
			Guid guid = (Guid)row[customFieldsData.Columns["MD_PROP_UID"], version];
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = FindMatchingRow(customFieldDefinitions.CustomFields, guid);
			if (customFieldsRow != null && !customFieldsRow.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull() && customFieldsRow.MD_PROP_IS_WORKFLOW_CONTROLLED && !workflow.IsProjectCustomFieldValueUpdateAllowed(projectUid, guid))
			{
				_context.Error.AddRowErrorTag(2003657581u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldIsWorkflowControlledAndCannotBeChanged);
			}
		}
	}

	private void ValidateCustomFieldDefinitions(DataTable customFieldsData, string entityPrimaryKeyName, bool deleteCFValuesOnModify, bool fromWinProj, CustomFieldDataSet customFieldDefinitions, string propUidColumnName, string propIdColumnName, DataColumn[] valueColumns, Hashtable ltUIDs, Hashtable ltStructUIDs, Hashtable cfRowsByCustomFieldUID, Hashtable nonLTRowsByUIDandPropUID, Hashtable rowsByCustomFieldUID)
	{
		foreach (DataRow dr in customFieldsData.Rows)
		{
			if (dr.RowState == DataRowState.Deleted || dr.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			bool flag = !dr.IsNull("MD_PROP_ID");
			bool flag2 = !dr.IsNull("MD_PROP_UID");
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = null;
			if (flag2)
			{
				customFieldsRow = (from f in customFieldDefinitions.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
					where f.Field<Guid>(propUidColumnName) == dr.Field<Guid>("MD_PROP_UID")
					select f).FirstOrDefault();
				if (customFieldsRow == null)
				{
					if (fromWinProj)
					{
						dr.AcceptChanges();
						continue;
					}
					_context.Error.AddRowErrorTag(880376184u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldInvalidUID);
					break;
				}
				if (dr.IsNull("MD_PROP_ID"))
				{
					dr["MD_PROP_ID"] = customFieldsRow[propIdColumnName];
				}
				else if (dr.Field<int>("MD_PROP_ID") != customFieldsRow.Field<int>(propIdColumnName))
				{
					_context.Error.AddRowErrorTag(19248032u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldInvalidID);
				}
			}
			else
			{
				if (!flag)
				{
					_context.Error.AddRowErrorTag(19248033u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldMustSpecifyEitherIDorUID);
					break;
				}
				customFieldsRow = (from f in customFieldDefinitions.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
					where f.Field<int>(propIdColumnName) == dr.Field<int>("MD_PROP_ID")
					select f).FirstOrDefault();
				if (customFieldsRow == null)
				{
					if (fromWinProj)
					{
						dr.AcceptChanges();
						continue;
					}
					_context.Error.AddRowErrorTag(880376186u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldInvalidID);
				}
				else if (dr.IsNull("MD_PROP_UID"))
				{
					dr["MD_PROP_UID"] = customFieldsRow[propUidColumnName];
				}
				else if (dr.Field<Guid>("MD_PROP_UID") != customFieldsRow.Field<Guid>(propUidColumnName))
				{
					_context.Error.AddRowErrorTag(880376368u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldInvalidUID);
				}
			}
			if (!_context.Error.HasErrors)
			{
				if (dr.IsNull("FIELD_TYPE_ENUM"))
				{
					dr["FIELD_TYPE_ENUM"] = customFieldsRow.MD_PROP_TYPE_ENUM;
				}
				else if (dr.Field<byte>("FIELD_TYPE_ENUM") != customFieldsRow.MD_PROP_TYPE_ENUM)
				{
					_context.Error.AddRowErrorTag(880376369u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldInvalidType);
				}
			}
			if (_context.Error.HasErrors)
			{
				continue;
			}
			if (!customFieldsRow.IsNull("MD_LOOKUP_TABLE_UID") && customFieldsRow.MD_LOOKUP_TABLE_UID != Guid.Empty)
			{
				if (!VerifyAllFieldsNullExceptSpecified(dr, valueColumns, customFieldsData.Columns["CODE_VALUE"]))
				{
					continue;
				}
				if (!ltUIDs.ContainsKey(customFieldsRow.MD_LOOKUP_TABLE_UID))
				{
					ltUIDs.Add(customFieldsRow.MD_LOOKUP_TABLE_UID, null);
				}
				if (!ltStructUIDs.ContainsKey(dr[customFieldsData.Columns["CODE_VALUE"]]))
				{
					ltStructUIDs.Add(dr[customFieldsData.Columns["CODE_VALUE"]], null);
				}
				cfRowsByCustomFieldUID.Add(dr[customFieldsData.Columns["CUSTOM_FIELD_UID"]], customFieldsRow);
				DataRow dataRow = (DataRow)rowsByCustomFieldUID[dr[customFieldsData.Columns["CUSTOM_FIELD_UID"]]];
				if (dr.RowState == DataRowState.Added)
				{
					if (dataRow != null)
					{
						_context.Error.AddRowErrorTag(880376370u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldRowAlreadyExists);
					}
					else
					{
						rowsByCustomFieldUID.Add(dr[customFieldsData.Columns["CUSTOM_FIELD_UID"]], dr);
					}
				}
				else if (dr.RowState == DataRowState.Modified)
				{
					if (dataRow == null || !dataRow["MD_PROP_UID"].Equals(dr[customFieldsData.Columns["MD_PROP_UID"]]))
					{
						_context.Error.AddRowErrorTag(880376371u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldRowDoesNotMatchCorrespondingDefinitionInDB);
						continue;
					}
					DataRow dataRow2 = (DataRow)rowsByCustomFieldUID[dr[customFieldsData.Columns["CUSTOM_FIELD_UID"]]];
					_context.Error.FailIfFalseTag(880376372u, ULSCat.msoulscat_PS_ProjectServerGeneral, dataRow2["MD_PROP_UID"].Equals(dr["MD_PROP_UID"]) && dataRow2[entityPrimaryKeyName].Equals(dr[entityPrimaryKeyName]));
					rowsByCustomFieldUID.Remove(dr[customFieldsData.Columns["CUSTOM_FIELD_UID"]]);
					rowsByCustomFieldUID.Add(dr[customFieldsData.Columns["CUSTOM_FIELD_UID"]], dr);
				}
				continue;
			}
			string key = PerSlotKey(dr, entityPrimaryKeyName);
			DataRow dataRow3 = (DataRow)nonLTRowsByUIDandPropUID[key];
			DataRow dataRow4 = (DataRow)rowsByCustomFieldUID[dr[customFieldsData.Columns["CUSTOM_FIELD_UID"]]];
			if (dr.RowState == DataRowState.Added)
			{
				if (dataRow4 != null || dataRow3 != null)
				{
					_context.Error.AddRowErrorTag(880376373u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldRowAlreadyExists);
				}
				else
				{
					nonLTRowsByUIDandPropUID.Add(key, dr);
				}
			}
			else if (dr.RowState == DataRowState.Modified)
			{
				if (dataRow4 == null || dataRow3 == null || dataRow4 != dataRow3)
				{
					_context.Error.AddRowErrorTag(880376374u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldRowDoesNotMatchCorrespondingDefinitionInDB);
				}
				else
				{
					nonLTRowsByUIDandPropUID.Remove(key);
					nonLTRowsByUIDandPropUID.Add(key, dr);
				}
			}
			if (!customFieldsRow.IsMD_PROP_FORMULANull() && !fromWinProj && !deleteCFValuesOnModify)
			{
				_context.Error.AddRowErrorTag(929524338u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldCannotSetValueOnFormulaFields, null);
			}
			switch ((byte)dr[customFieldsData.Columns["FIELD_TYPE_ENUM"]])
			{
			case 21:
				VerifyAllFieldsNullExceptSpecified(dr, valueColumns, customFieldsData.Columns["TEXT_VALUE"]);
				break;
			case 9:
				if (VerifyAllFieldsNullExceptSpecified(dr, valueColumns, customFieldsData.Columns["NUM_VALUE"]) && ((decimal)dr[customFieldsData.Columns["NUM_VALUE"]] < ValidationConst.MinProjectCost || (decimal)dr[customFieldsData.Columns["NUM_VALUE"]] > ValidationConst.MaxProjectCost))
				{
					_context.Error.AddRowErrorTag(930112104u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.GeneralCostInvalid);
				}
				break;
			case 15:
				if (VerifyAllFieldsNullExceptSpecified(dr, valueColumns, customFieldsData.Columns["NUM_VALUE"]) && ((decimal)dr[customFieldsData.Columns["NUM_VALUE"]] < ValidationConst.MinProjectCost || (decimal)dr[customFieldsData.Columns["NUM_VALUE"]] > ValidationConst.MaxProjectCost))
				{
					_context.Error.AddRowErrorTag(930112105u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.GeneralNumberInvalid);
				}
				break;
			case 6:
				if (VerifyAllFieldsNullExceptSpecified(dr, valueColumns, customFieldsData.Columns["DUR_VALUE"]) && ((double)(int)dr[customFieldsData.Columns["DUR_VALUE"]] < -1.0 * ValidationConst.MaxProjectDuration || (double)(int)dr[customFieldsData.Columns["DUR_VALUE"]] > ValidationConst.MaxProjectDuration))
				{
					_context.Error.AddRowErrorTag(930112106u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.GeneralDurationInvalid);
				}
				break;
			case 17:
				VerifyAllFieldsNullExceptSpecified(dr, valueColumns, customFieldsData.Columns["FLAG_VALUE"]);
				break;
			case 4:
			case 27:
			case 57:
				if (VerifyAllFieldsNullExceptSpecified(dr, valueColumns, customFieldsData.Columns["DATE_VALUE"]) && ((DateTime)dr[customFieldsData.Columns["DATE_VALUE"]] < ValidationConst.MinProjectDate || (DateTime)dr[customFieldsData.Columns["DATE_VALUE"]] > ValidationConst.MaxProjectDate))
				{
					_context.Error.AddRowErrorTag(930112107u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.GeneralDateNotValid);
				}
				break;
			default:
				_context.Error.FailNowTag(880376375u, ULSCat.msoulscat_PS_ProjectServerGeneral);
				break;
			}
		}
	}

	private void HandleDeletedCFRows(DataTable customFieldsData, string entityPrimaryKeyName, DataTable existingDataTable, Hashtable nonLTRowsByUIDandPropUID, Hashtable rowsByCustomFieldUID)
	{
		customFieldsData.DataSet.EnforceConstraints = false;
		if (!_context.Error.HasErrors)
		{
			foreach (DataRow row2 in customFieldsData.Rows)
			{
				if (row2.RowState != DataRowState.Deleted)
				{
					continue;
				}
				Guid customFieldUid = row2.Field<Guid>(customFieldsData.Columns["CUSTOM_FIELD_UID"], DataRowVersion.Original);
				if (rowsByCustomFieldUID.ContainsKey(customFieldUid))
				{
					if (((DataRow)rowsByCustomFieldUID[row2[customFieldsData.Columns["CUSTOM_FIELD_UID"], DataRowVersion.Original]]).IsNull("CODE_VALUE"))
					{
						nonLTRowsByUIDandPropUID.Remove(PerSlotKey(row2, entityPrimaryKeyName));
					}
					rowsByCustomFieldUID.Remove(row2[customFieldsData.Columns["CUSTOM_FIELD_UID"], DataRowVersion.Original]);
				}
				DataRow[] array = (from r in existingDataTable.AsEnumerable()
					where r.Field<Guid>("CUSTOM_FIELD_UID") == customFieldUid
					select r).ToArray();
				if (array != null && array.Length > 0)
				{
					DataRow[] array2 = array;
					foreach (DataRow row in array2)
					{
						existingDataTable.Rows.Remove(row);
					}
				}
			}
		}
		customFieldsData.DataSet.EnforceConstraints = true;
	}

	private void CatalogExistingCFValues(string entityPrimaryKeyName, bool deleteCFValuesOnModify, DataTable existingDataTable, Hashtable nonLTRowsByUIDandPropUID, Hashtable rowsByCustomFieldUID)
	{
		if (_context.Error.HasErrors)
		{
			return;
		}
		foreach (DataRow row in existingDataTable.Rows)
		{
			_context.Error.FailIfFalseTag(880376182u, ULSCat.msoulscat_PS_ProjectServerGeneral, row.RowState == DataRowState.Unchanged);
			rowsByCustomFieldUID.Add(row["CUSTOM_FIELD_UID"], row);
			if (row.IsNull("CODE_VALUE") && !nonLTRowsByUIDandPropUID.ContainsKey(PerSlotKey(row, entityPrimaryKeyName)))
			{
				nonLTRowsByUIDandPropUID.Add(PerSlotKey(row, entityPrimaryKeyName), row);
			}
		}
	}

	private void AddMissingDefaultValues(DataTable customFieldsData, string entityPrimaryKeyName, DataTable parentTable, Guid entityTypeUid, Guid projectUid, CustomFieldDataSet customFieldDefinitions, ref LookupTableMultiLangDataSet ltData, string propUidColumnName, string propIdColumnName, DataColumn dcEntityPK)
	{
		customFieldsData.DataSet.EnforceConstraints = false;
		if (ltData == null)
		{
			IEnumerable<Guid> validUidFieldValues = GetValidUidFieldValues(customFieldDefinitions.CustomFields, "MD_LOOKUP_TABLE_UID");
			IEnumerable<Guid> enumerable = GetValidUidFieldValues(customFieldDefinitions.CustomFields, "MD_PROP_DEFAULT_VALUE").Concat(GetValidUidFieldValues(customFieldsData, "CODE_VALUE"));
			ltData = _context.Dal.LookupTable.ReadLocalAndEnterpriseLookupTableInfoByUIDs(validUidFieldValues.ToSet(), enumerable.ToSet(), projectUid);
		}
		DataView dataView = ((projectUid == Guid.Empty) ? new DataView(customFieldsData, "", "MD_PROP_UID," + entityPrimaryKeyName, DataViewRowState.Added) : new DataView(customFieldsData, "", "MD_PROP_UID," + entityPrimaryKeyName + ", PROJ_UID", DataViewRowState.Added));
		DataView dataView2 = new DataView(parentTable, "", entityPrimaryKeyName, DataViewRowState.Added);
		foreach (CustomFieldDataSet.CustomFieldsRow customField in customFieldDefinitions.CustomFields)
		{
			if (customField.IsMD_LOOKUP_TABLE_UIDNull() || customField.MD_PROP_IS_REQUIRED || customField.IsMD_PROP_DEFAULT_VALUENull() || (entityTypeUid == new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId) && (customField.IsMD_PROP_ROLLDOWN_TO_ASSNNull() || !customField.MD_PROP_ROLLDOWN_TO_ASSN)))
			{
				continue;
			}
			foreach (DataRowView item in dataView2)
			{
				if (!(projectUid == Guid.Empty) && !((Guid)item["PROJ_UID"] == projectUid))
				{
					continue;
				}
				object[] key = ((projectUid == Guid.Empty) ? new object[2]
				{
					customField.MD_PROP_UID,
					item[entityPrimaryKeyName]
				} : new object[3]
				{
					customField.MD_PROP_UID,
					item[entityPrimaryKeyName],
					projectUid
				});
				DataRowView[] array = dataView.FindRows(key);
				if (array.Length != 0)
				{
					continue;
				}
				LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow = ltData.LookupTableStructures.FindByLT_STRUCT_UID(customField.MD_PROP_DEFAULT_VALUE);
				if (lookupTableStructuresRow != null && lookupTableStructuresRow.LT_UID == customField.MD_LOOKUP_TABLE_UID)
				{
					DataRow dataRow = customFieldsData.NewRow();
					dataRow[customFieldsData.Columns["CUSTOM_FIELD_UID"]] = PSUtility.NewSequentialUid();
					dataRow[customFieldsData.Columns["MD_PROP_UID"]] = customField[propUidColumnName];
					dataRow[customFieldsData.Columns["MD_PROP_ID"]] = customField[propIdColumnName];
					if (projectUid != Guid.Empty)
					{
						dataRow[customFieldsData.Columns["PROJ_UID"]] = projectUid;
					}
					dataRow[customFieldsData.Columns["FIELD_TYPE_ENUM"]] = customField.MD_PROP_TYPE_ENUM;
					dataRow[dcEntityPK] = item[entityPrimaryKeyName];
					dataRow[customFieldsData.Columns["CODE_VALUE"]] = customField.MD_PROP_DEFAULT_VALUE;
					customFieldsData.Rows.Add(dataRow);
				}
			}
		}
		customFieldsData.DataSet.EnforceConstraints = true;
	}

	internal IReadOnlyCollection<Guid> GetValidUidFieldValues(DataTable table, string fieldName)
	{
		return (IReadOnlyCollection<Guid>)(object)(from r in table.AsEnumerable()
			where r.RowState != DataRowState.Deleted && r.RowState != DataRowState.Detached
			where !r.IsNull(fieldName) && r.Field<Guid>(fieldName) != Guid.Empty
			select r.Field<Guid>(fieldName)).ToArray();
	}

	internal BatchResultForQuery<CustomFieldDataSet> GetCustomFieldDefinitionsForTable(ISqlBatchRequest batch, DataTable customFieldsTable, string entityPrimaryKeyName, Guid entityTypeUid, Guid projectUid, out Guid[] entityPKs)
	{
		DataColumn propIdColumn = customFieldsTable.Columns["MD_PROP_ID"];
		DataColumn propUidColumn = customFieldsTable.Columns["MD_PROP_UID"];
		IEnumerable<DataRow> enumerable = customFieldsTable.AsEnumerable();
		DataRow[] source = enumerable.Where((DataRow r) => r.RowState == DataRowState.Deleted).ToArray();
		DataRow[] source2 = enumerable.Where((DataRow r) => r.RowState == DataRowState.Added || r.RowState == DataRowState.Modified).ToArray();
		enumerable.Apply(delegate(DataRow r)
		{
			_context.Error.FailIfFalseTag(880376180u, ULSCat.msoulscat_PS_ProjectServerGeneral, r.RowState != DataRowState.Detached);
		});
		source2.Where((DataRow r) => r.IsNull("MD_PROP_ID") && r.IsNull("MD_PROP_UID")).Apply(delegate(DataRow r)
		{
			_context.Error.AddRowErrorTag(880376181u, ULSCat.msoulscat_PS_ProjectServerGeneral, r, PSErrorID.CustomFieldMustSpecifyEitherIDorUID);
		});
		if (_context.Error.HasErrors)
		{
			entityPKs = new Guid[0];
			return null;
		}
		IEnumerable<Guid> first = source.Select((DataRow r) => (Guid)r[entityPrimaryKeyName, DataRowVersion.Original]);
		IEnumerable<Guid> first2 = source.Select((DataRow r) => (Guid)r["CUSTOM_FIELD_UID", DataRowVersion.Original]);
		IEnumerable<Guid> second = source2.Select((DataRow r) => (Guid)r[entityPrimaryKeyName]);
		IEnumerable<Guid> second2 = source2.Select((DataRow r) => (Guid)r["CUSTOM_FIELD_UID"]);
		IEnumerable<int> first3 = from r in source2
			where !r.IsNull(propIdColumn)
			select (int)r[propIdColumn];
		IEnumerable<int> second3 = from r in source
			where !r.IsNull(propIdColumn, DataRowVersion.Original)
			select (int)r[propIdColumn, DataRowVersion.Original];
		IEnumerable<Guid> first4 = from r in source2
			where r.IsNull(propIdColumn) && !r.IsNull(propUidColumn)
			select (Guid)r[propUidColumn];
		IEnumerable<Guid> second4 = from r in source
			where r.IsNull(propIdColumn, DataRowVersion.Original) && !r.IsNull(propUidColumn, DataRowVersion.Original)
			select (Guid)r[propUidColumn, DataRowVersion.Original];
		entityPKs = first.Union(second).ToArray();
		Guid[] cfUIDs = first2.Union(second2).ToArray();
		int[] cfIds = first3.Union(second3).ToArray();
		Guid[] cfGuids = first4.Union(second4).ToArray();
		if (_useWorkingStore)
		{
			return _context.Dal.Working.CustomField.ReadCustomFieldsForValidate(batch, cfGuids, cfIds, entityTypeUid, entityPKs, cfUIDs, projectUid);
		}
		return _context.Dal.CustomField.ReadCustomFieldsForValidate(batch, cfGuids, cfIds, entityTypeUid, entityPKs, cfUIDs, Guid.Empty);
	}

	private bool VerifyAllFieldsNullExceptSpecified(DataRow dr, DataColumn[] fields, DataColumn required)
	{
		bool result = true;
		foreach (DataColumn dataColumn in fields)
		{
			if (!dr.IsNull(dataColumn) && dataColumn != required)
			{
				_context.Error.AddRowErrorTag(880376426u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldInvalidTypeColumnFilledIn);
				result = false;
			}
		}
		if (dr.IsNull(required))
		{
			_context.Error.AddRowErrorTag(896825656u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.CustomFieldRequiredValueNotProvided);
			result = false;
		}
		return result;
	}

	private static string PerSlotKey(DataRow dr, string entityPrimaryKeyName)
	{
		if (dr.RowState == DataRowState.Deleted)
		{
			return dr[entityPrimaryKeyName, DataRowVersion.Original].ToString() + dr["MD_PROP_UID", DataRowVersion.Original].ToString();
		}
		return dr[entityPrimaryKeyName].ToString() + dr["MD_PROP_UID"].ToString();
	}

	private static bool ignoreRequiredCheck(DataTable parentTable, Guid primaryKey, CustomFieldDataSet.CustomFieldsRow cfr)
	{
		DataRow[] array = parentTable.Select(string.Concat(parentTable.PrimaryKey[0].ColumnName, "='", primaryKey, "'"));
		if (array.Length > 0 && parentTable.Columns.Contains("RES_TYPE"))
		{
			int num = (int)array[0]["RES_TYPE"] % 100;
			if (num >= 50 && cfr.MD_PROP_UID.Equals(CustomField.TEAM_MD_PROP_UID))
			{
				return true;
			}
		}
		return false;
	}

	internal bool TryParse(string propertyId, out int propId, out int secondaryPropId, out ConversionType convType)
	{
		propId = 0;
		secondaryPropId = 0;
		convType = ConversionType.Invalid;
		if (Guid.TryParse(propertyId, out var result))
		{
			if (IsLocalCustomField(result))
			{
				LocalCustomFieldInfo localCustomFieldDefinition = GetLocalCustomFieldDefinition(result);
				convType = localCustomFieldDefinition.ConversionType;
				propId = ConvertMdPropUidToMdPropId(localCustomFieldDefinition.MdPropUid);
				if (localCustomFieldDefinition.MdPropUidSecondary.HasValue)
				{
					secondaryPropId = ConvertMdPropUidToMdPropId(localCustomFieldDefinition.MdPropUidSecondary.Value);
				}
				return true;
			}
			EnterpriseCustomViewField customField = _context.GetCustomField(propertyId);
			if (customField != null)
			{
				propId = customField.PropId;
				if (customField.SecondaryPropId.HasValue)
				{
					secondaryPropId = customField.SecondaryPropId.Value;
				}
				if (customField.ConvType.HasValue)
				{
					convType = customField.ConvType.Value;
					return true;
				}
				return false;
			}
		}
		return false;
	}

	internal static int ConvertMdPropUidToMdPropId(Guid propUid)
	{
		if (HasLocalCustomFieldMask(propUid))
		{
			byte[] array = propUid.ToByteArray();
			return (array[12] << 24) + (array[13] << 16) + (array[14] << 8) + array[15];
		}
		return -1;
	}

	internal static Guid ConvertMdPropIdToMdPropUId(int pid)
	{
		byte[] array = new byte[16]
		{
			183, 57, 0, 0, 190, 139, 235, 76, 130, 196,
			250, 140, 0, 0, 0, 0
		};
		array[12] = (byte)((pid & 0xFF000000u) >> 24);
		array[13] = (byte)((pid & 0xFF0000) >> 16);
		array[14] = (byte)((pid & 0xFF00) >> 8);
		array[15] = (byte)(pid & 0xFF);
		return new Guid(array);
	}

	internal static bool IsResourceAssignmentLocalCustomField(int pid)
	{
		if (pid < 255868928)
		{
			return IsAssignmentLocalCustomField(pid);
		}
		return false;
	}

	internal static bool IsTaskAssignmentLocalCustomField(int pid)
	{
		if (pid >= 255868928)
		{
			return IsAssignmentLocalCustomField(pid);
		}
		return false;
	}

	internal static CustomFieldEntityType GetLocalCustomFieldType(Guid mdPropUid)
	{
		if (!IsLocalCustomField(mdPropUid))
		{
			throw new InvalidOperationException("key does not correspond to a local custom field.");
		}
		if (!IsTaskLocalCustomField(mdPropUid))
		{
			if (!IsResourceLocalCustomField(mdPropUid))
			{
				if (!IsAssignmentLocalCustomField(mdPropUid))
				{
					return CustomFieldEntityType.Project;
				}
				return CustomFieldEntityType.Assignment;
			}
			return CustomFieldEntityType.Resource;
		}
		return CustomFieldEntityType.Task;
	}

	internal static CustomFieldEntityType GetCustomFieldTypeFromTableUid(Guid tableUid)
	{
		if (!tableUid.Equals(ViewConstants.ViewTaskTableUid))
		{
			if (!tableUid.Equals(ViewConstants.ViewResourceTableUid))
			{
				if (!tableUid.Equals(ViewConstants.ViewAssignmentTableUid))
				{
					if (!tableUid.Equals(ViewConstants.ViewProjectTableUid))
					{
						return CustomFieldEntityType.None;
					}
					return CustomFieldEntityType.Project;
				}
				return CustomFieldEntityType.Assignment;
			}
			return CustomFieldEntityType.Resource;
		}
		return CustomFieldEntityType.Task;
	}

	internal static bool HasLocalCustomFieldMask(Guid propUid)
	{
		byte[] array = propUid.ToByteArray();
		array[12] = 0;
		array[13] = 0;
		array[14] = 0;
		array[15] = 0;
		Guid g = new Guid(array);
		return CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_PREFIX.Equals(g);
	}

	public static bool IsTaskLocalCustomField(Guid propUid)
	{
		if (HasLocalCustomFieldMask(propUid))
		{
			return IsTaskLocalCustomField(ConvertMdPropUidToMdPropId(propUid));
		}
		return false;
	}

	public static bool IsResourceLocalCustomField(Guid propUid)
	{
		if (HasLocalCustomFieldMask(propUid))
		{
			return IsResourceLocalCustomField(ConvertMdPropUidToMdPropId(propUid));
		}
		return false;
	}

	public static bool IsAssignmentLocalCustomField(Guid propUid)
	{
		if (HasLocalCustomFieldMask(propUid))
		{
			return IsAssignmentLocalCustomField(ConvertMdPropUidToMdPropId(propUid));
		}
		return false;
	}

	internal static bool IsResourceAssignmentLocalCustomField(Guid propUid)
	{
		if (HasLocalCustomFieldMask(propUid))
		{
			return IsResourceAssignmentLocalCustomField(ConvertMdPropUidToMdPropId(propUid));
		}
		return false;
	}

	internal static bool IsTaskAssignmentLocalCustomField(Guid propUid)
	{
		if (HasLocalCustomFieldMask(propUid))
		{
			return IsTaskAssignmentLocalCustomField(ConvertMdPropUidToMdPropId(propUid));
		}
		return false;
	}

	public static Guid GetTaskCustomFieldGuidForAssignmentLocalField(Guid propUid)
	{
		if (IsTaskAssignmentLocalCustomField(propUid))
		{
			int pid = ConvertMdPropUidToMdPropId(propUid);
			int taskCustomFieldIdForAssignmentLocalField = GetTaskCustomFieldIdForAssignmentLocalField(pid);
			if (-1 != taskCustomFieldIdForAssignmentLocalField)
			{
				return ConvertMdPropIdToMdPropUId(taskCustomFieldIdForAssignmentLocalField);
			}
		}
		return Guid.Empty;
	}

	public static Guid GetResourceCustomFieldGuidForAssignmentLocalField(Guid propUid)
	{
		if (IsResourceAssignmentLocalCustomField(propUid))
		{
			int pid = ConvertMdPropUidToMdPropId(propUid);
			int resourceCustomFieldIdForAssignmentLocalField = GetResourceCustomFieldIdForAssignmentLocalField(pid);
			if (-1 != resourceCustomFieldIdForAssignmentLocalField)
			{
				return ConvertMdPropIdToMdPropUId(resourceCustomFieldIdForAssignmentLocalField);
			}
		}
		return Guid.Empty;
	}

	public static Guid GetAssignmentCustomFieldGuidForTaskLocalField(Guid propUid)
	{
		if (IsTaskLocalCustomField(propUid))
		{
			int pid = ConvertMdPropUidToMdPropId(propUid);
			int assignmentCustomFieldIdForTaskLocalField = GetAssignmentCustomFieldIdForTaskLocalField(pid);
			if (-1 != assignmentCustomFieldIdForTaskLocalField)
			{
				return ConvertMdPropIdToMdPropUId(assignmentCustomFieldIdForTaskLocalField);
			}
		}
		return Guid.Empty;
	}

	public static Guid GetAssignmentCustomFieldGuidForResourceLocalField(Guid propUid)
	{
		if (IsResourceLocalCustomField(propUid))
		{
			int pid = ConvertMdPropUidToMdPropId(propUid);
			int assignmentCustomFieldIdForResourceLocalField = GetAssignmentCustomFieldIdForResourceLocalField(pid);
			if (-1 != assignmentCustomFieldIdForResourceLocalField)
			{
				return ConvertMdPropIdToMdPropUId(assignmentCustomFieldIdForResourceLocalField);
			}
		}
		return Guid.Empty;
	}

	public static CustomField.LocalType GetResourceLocalCustomFieldType(Guid propUid)
	{
		if (IsResourceLocalCustomField(propUid))
		{
			return GetResourceLocalCustomFieldType(ConvertMdPropUidToMdPropId(propUid));
		}
		return (CustomField.LocalType)(-1);
	}

	public static CustomField.LocalType GetTaskLocalCustomFieldType(Guid propUid)
	{
		if (IsTaskLocalCustomField(propUid))
		{
			return GetTaskLocalCustomFieldType(ConvertMdPropUidToMdPropId(propUid));
		}
		return (CustomField.LocalType)(-1);
	}

	internal static bool IsTrueEnterpriseCustomField(int pid)
	{
		ushort num = (ushort)(pid & 0xFFFF);
		if (32768 <= num)
		{
			return ushort.MaxValue >= num;
		}
		return false;
	}

	internal static bool IsEnterpriseCustomField(int pid)
	{
		if (!IsTrueEnterpriseCustomField(pid))
		{
			return P11FieldInfo.IsP11EnterpriseCustomField(pid);
		}
		return true;
	}

	internal static bool IsFormulaReferenceableTaskField(int pid)
	{
		if (IsTaskLocalCustomField(pid))
		{
			return true;
		}
		if (IsEnterpriseCustomField(pid) && !IsTrueEnterpriseCustomField(pid))
		{
			return false;
		}
		if ((pid & 0xB000000) == 184549376)
		{
			return (pid & 0x200000) != 2097152;
		}
		return false;
	}

	internal static bool IsFormulaReferenceableResourceField(int pid)
	{
		if (IsResourceLocalCustomField(pid))
		{
			return true;
		}
		if (IsEnterpriseCustomField(pid) && !IsTrueEnterpriseCustomField(pid))
		{
			return false;
		}
		return (pid & 0xC000000) == 201326592;
	}

	internal static bool IsFormulaReferenceableProjectField(int pid)
	{
		if (IsEnterpriseCustomField(pid) && !IsTrueEnterpriseCustomField(pid))
		{
			return false;
		}
		if ((pid & 0x2000000) != 33554432)
		{
			return (pid & 0xB200000) == 186646528;
		}
		return true;
	}

	internal static bool IsLocalCustomField(int pid)
	{
		if (!IsTaskLocalCustomField(pid) && !IsResourceLocalCustomField(pid))
		{
			return IsAssignmentLocalCustomField(pid);
		}
		return true;
	}

	internal static bool IsDateField(int fieldType)
	{
		if (fieldType != 27 && fieldType != 57)
		{
			return fieldType == 4;
		}
		return true;
	}

	internal static bool IsOutlineCodeCustomField(int pid)
	{
		if ((pid >= 188744096 && pid <= 188744114) || (pid >= 188744419 && pid <= 188744477) || (pid >= 205521174 && pid <= 205521192) || (pid >= 205521482 && pid <= 205521540) || (pid >= 188744589 && pid <= 188744618) || (pid >= 188744769 && pid <= 188744798))
		{
			return true;
		}
		return false;
	}

	public static Guid? GetLocalCFMdPropUidFromSeconaryUid(Guid secondary)
	{
		if (!localCFSecondaryUidToInfoMap.ContainsKey(secondary))
		{
			return null;
		}
		return localCFSecondaryUidToInfoMap[secondary].MdPropUid;
	}

	public static bool IsLocalCustomField(Guid mdPropUid)
	{
		return GetLocalCustomFieldDefinition(mdPropUid) != null;
	}

	public static Guid? GetLocalCFComplementUid(Guid propUid)
	{
		LocalCustomFieldInfo localCustomFieldDefinition = GetLocalCustomFieldDefinition(propUid);
		if (localCustomFieldDefinition != null)
		{
			if (!(localCustomFieldDefinition.MdPropUid == propUid))
			{
				return localCustomFieldDefinition.MdPropUid;
			}
			return localCustomFieldDefinition.MdPropUidSecondary;
		}
		return null;
	}

	private static LocalCustomFieldInfo GetLocalCustomFieldDefinition(Guid propUid)
	{
		if (!localCFSecondaryUidToInfoMap.ContainsKey(propUid))
		{
			if (!localCFMdPropUidToInfoMap.ContainsKey(propUid))
			{
				return null;
			}
			return localCFMdPropUidToInfoMap[propUid];
		}
		return localCFSecondaryUidToInfoMap[propUid];
	}

	public static ConversionType? GetConversionTypeForLocalCustomField(Guid mdPropUid)
	{
		ConversionType? result = null;
		LocalCustomFieldInfo localCustomFieldDefinition = GetLocalCustomFieldDefinition(mdPropUid);
		if (localCustomFieldDefinition != null)
		{
			result = localCustomFieldDefinition.ConversionType;
		}
		return result;
	}

	internal static bool IsTaskLocalCustomField(int pid)
	{
		switch (pid)
		{
		default:
			switch (pid)
			{
			case 188743938:
			case 188743939:
			case 188743940:
			case 188743941:
			case 188743942:
			case 188743943:
			case 188743944:
			case 188743945:
			case 188743946:
			case 188743947:
			case 188743948:
			case 188743949:
			case 188743950:
			case 188743951:
			case 188743952:
			case 188743953:
			case 188743954:
			case 188743955:
			case 188743956:
			case 188743957:
			case 188743958:
			case 188743959:
			case 188743960:
			case 188743961:
			case 188743962:
			case 188743963:
			case 188743964:
			case 188743965:
			case 188743966:
			case 188743967:
			case 188743968:
			case 188743969:
			case 188743970:
			case 188743971:
			case 188743972:
			case 188743973:
			case 188743974:
			case 188743975:
			case 188743976:
			case 188743977:
			case 188743978:
			case 188743979:
			case 188743980:
			case 188743981:
			case 188743982:
			case 188743983:
			case 188743984:
			case 188743985:
			case 188743986:
			case 188743987:
			case 188743988:
			case 188743989:
			case 188743990:
			case 188743991:
			case 188743992:
			case 188743993:
			case 188743994:
			case 188743995:
			case 188743996:
			case 188743997:
			case 188743998:
			case 188743999:
			case 188744000:
			case 188744001:
			case 188744002:
			case 188744003:
			case 188744004:
			case 188744005:
			case 188744006:
			case 188744007:
			case 188744008:
			case 188744009:
			case 188744010:
			case 188744011:
			case 188744012:
			case 188744013:
			case 188744014:
			case 188744015:
			case 188744016:
			case 188744096:
			case 188744098:
			case 188744100:
			case 188744102:
			case 188744104:
			case 188744106:
			case 188744108:
			case 188744110:
			case 188744112:
			case 188744114:
				break;
			default:
				goto end_IL_0009;
			}
			goto case 188743731;
		case 188743731:
		case 188743732:
		case 188743733:
		case 188743734:
		case 188743735:
		case 188743736:
		case 188743737:
		case 188743738:
		case 188743739:
		case 188743740:
		case 188743741:
		case 188743742:
		case 188743743:
		case 188743744:
		case 188743745:
		case 188743746:
		case 188743747:
		case 188743748:
		case 188743749:
		case 188743750:
		case 188743752:
		case 188743753:
		case 188743754:
		case 188743755:
		case 188743756:
		case 188743757:
		case 188743758:
		case 188743759:
		case 188743760:
		case 188743761:
		case 188743767:
		case 188743768:
		case 188743769:
		case 188743770:
		case 188743771:
		case 188743783:
		case 188743784:
		case 188743785:
		case 188743786:
		case 188743787:
		case 188743788:
			return true;
		case 188743751:
		case 188743762:
		case 188743763:
		case 188743764:
		case 188743765:
		case 188743766:
		case 188743772:
		case 188743773:
		case 188743774:
		case 188743775:
		case 188743776:
		case 188743777:
		case 188743778:
		case 188743779:
		case 188743780:
		case 188743781:
		case 188743782:
			break;
			end_IL_0009:
			break;
		}
		return false;
	}

	internal static bool IsResourceLocalCustomField(int pid)
	{
		switch (pid)
		{
		default:
			switch (pid)
			{
			case 205521174:
			case 205521176:
			case 205521178:
			case 205521180:
			case 205521182:
			case 205521184:
			case 205521186:
			case 205521188:
			case 205521190:
			case 205521192:
				break;
			default:
				goto end_IL_0009;
			}
			goto case 205520904;
		case 205520904:
		case 205520905:
		case 205520926:
		case 205520927:
		case 205520928:
		case 205520993:
		case 205520994:
		case 205520995:
		case 205520996:
		case 205520997:
		case 205520998:
		case 205520999:
		case 205521000:
		case 205521001:
		case 205521002:
		case 205521003:
		case 205521004:
		case 205521005:
		case 205521006:
		case 205521007:
		case 205521008:
		case 205521009:
		case 205521010:
		case 205521011:
		case 205521012:
		case 205521013:
		case 205521014:
		case 205521015:
		case 205521019:
		case 205521020:
		case 205521021:
		case 205521022:
		case 205521023:
		case 205521024:
		case 205521025:
		case 205521026:
		case 205521027:
		case 205521028:
		case 205521029:
		case 205521030:
		case 205521031:
		case 205521062:
		case 205521063:
		case 205521064:
		case 205521065:
		case 205521066:
		case 205521067:
		case 205521068:
		case 205521069:
		case 205521070:
		case 205521071:
		case 205521072:
		case 205521073:
		case 205521074:
		case 205521075:
		case 205521076:
		case 205521077:
		case 205521078:
		case 205521079:
		case 205521080:
		case 205521081:
		case 205521082:
		case 205521083:
		case 205521084:
		case 205521085:
		case 205521086:
		case 205521087:
		case 205521088:
		case 205521089:
		case 205521090:
		case 205521091:
		case 205521092:
		case 205521093:
		case 205521094:
		case 205521095:
		case 205521096:
		case 205521097:
		case 205521098:
		case 205521099:
		case 205521100:
		case 205521101:
		case 205521102:
		case 205521103:
		case 205521104:
		case 205521105:
		case 205521106:
		case 205521107:
		case 205521108:
		case 205521109:
		case 205521110:
		case 205521111:
		case 205521112:
		case 205521113:
		case 205521114:
		case 205521115:
		case 205521116:
		case 205521117:
		case 205521118:
		case 205521119:
		case 205521120:
		case 205521121:
		case 205521122:
		case 205521123:
		case 205521124:
		case 205521125:
		case 205521126:
		case 205521127:
		case 205521128:
		case 205521129:
		case 205521130:
		case 205521131:
		case 205521132:
		case 205521133:
		case 205521134:
		case 205521135:
		case 205521136:
		case 205521137:
		case 205521138:
		case 205521139:
		case 205521140:
			return true;
		case 205520906:
		case 205520907:
		case 205520908:
		case 205520909:
		case 205520910:
		case 205520911:
		case 205520912:
		case 205520913:
		case 205520914:
		case 205520915:
		case 205520916:
		case 205520917:
		case 205520918:
		case 205520919:
		case 205520920:
		case 205520921:
		case 205520922:
		case 205520923:
		case 205520924:
		case 205520925:
		case 205520929:
		case 205520930:
		case 205520931:
		case 205520932:
		case 205520933:
		case 205520934:
		case 205520935:
		case 205520936:
		case 205520937:
		case 205520938:
		case 205520939:
		case 205520940:
		case 205520941:
		case 205520942:
		case 205520943:
		case 205520944:
		case 205520945:
		case 205520946:
		case 205520947:
		case 205520948:
		case 205520949:
		case 205520950:
		case 205520951:
		case 205520952:
		case 205520953:
		case 205520954:
		case 205520955:
		case 205520956:
		case 205520957:
		case 205520958:
		case 205520959:
		case 205520960:
		case 205520961:
		case 205520962:
		case 205520963:
		case 205520964:
		case 205520965:
		case 205520966:
		case 205520967:
		case 205520968:
		case 205520969:
		case 205520970:
		case 205520971:
		case 205520972:
		case 205520973:
		case 205520974:
		case 205520975:
		case 205520976:
		case 205520977:
		case 205520978:
		case 205520979:
		case 205520980:
		case 205520981:
		case 205520982:
		case 205520983:
		case 205520984:
		case 205520985:
		case 205520986:
		case 205520987:
		case 205520988:
		case 205520989:
		case 205520990:
		case 205520991:
		case 205520992:
		case 205521016:
		case 205521017:
		case 205521018:
		case 205521032:
		case 205521033:
		case 205521034:
		case 205521035:
		case 205521036:
		case 205521037:
		case 205521038:
		case 205521039:
		case 205521040:
		case 205521041:
		case 205521042:
		case 205521043:
		case 205521044:
		case 205521045:
		case 205521046:
		case 205521047:
		case 205521048:
		case 205521049:
		case 205521050:
		case 205521051:
		case 205521052:
		case 205521053:
		case 205521054:
		case 205521055:
		case 205521056:
		case 205521057:
		case 205521058:
		case 205521059:
		case 205521060:
		case 205521061:
			break;
			end_IL_0009:
			break;
		}
		return false;
	}

	internal static bool IsAssignmentLocalCustomField(int pid)
	{
		switch (pid)
		{
		case 255852632:
		case 255852633:
		case 255852634:
		case 255852635:
		case 255852636:
		case 255852637:
		case 255852638:
		case 255852639:
		case 255852640:
		case 255852641:
		case 255852642:
		case 255852643:
		case 255852644:
		case 255852645:
		case 255852646:
		case 255852647:
		case 255852648:
		case 255852649:
		case 255852650:
		case 255852651:
		case 255852652:
		case 255852653:
		case 255852654:
		case 255852655:
		case 255852656:
		case 255852657:
		case 255852658:
		case 255852659:
		case 255852663:
		case 255852664:
		case 255852665:
		case 255852666:
		case 255852667:
		case 255852668:
		case 255852669:
		case 255852670:
		case 255852671:
		case 255852672:
		case 255852673:
		case 255852674:
		case 255852675:
		case 255852703:
		case 255852704:
		case 255852705:
		case 255852706:
		case 255852707:
		case 255852708:
		case 255852709:
		case 255852710:
		case 255852711:
		case 255852712:
		case 255852713:
		case 255852714:
		case 255852715:
		case 255852716:
		case 255852717:
		case 255852718:
		case 255852719:
		case 255852720:
		case 255852721:
		case 255852722:
		case 255852723:
		case 255852724:
		case 255852725:
		case 255852726:
		case 255852727:
		case 255852728:
		case 255852729:
		case 255852730:
		case 255852731:
		case 255852732:
		case 255852733:
		case 255852734:
		case 255852735:
		case 255852736:
		case 255852737:
		case 255852738:
		case 255852739:
		case 255852740:
		case 255852741:
		case 255852742:
		case 255852743:
		case 255852744:
		case 255852745:
		case 255852746:
		case 255852747:
		case 255852748:
		case 255852749:
		case 255852750:
		case 255852751:
		case 255852752:
		case 255852753:
		case 255852754:
		case 255852755:
		case 255852756:
		case 255852757:
		case 255852758:
		case 255852759:
		case 255852760:
		case 255852761:
		case 255852762:
		case 255852763:
		case 255852764:
		case 255852765:
		case 255852766:
		case 255852767:
		case 255852768:
		case 255852769:
		case 255852770:
		case 255852771:
		case 255852772:
		case 255852773:
		case 255852774:
		case 255852775:
		case 255852776:
		case 255852777:
		case 255852778:
		case 255852779:
		case 255852780:
		case 255852781:
			return true;
		default:
			if (255868928 <= pid)
			{
				return 255869057 >= pid;
			}
			return false;
		}
	}

	internal static CustomField.LocalType GetTaskLocalCustomFieldType(int pid)
	{
		switch (pid)
		{
		case 188743786:
		case 188743787:
		case 188743788:
		case 188743938:
		case 188743939:
		case 188743940:
		case 188743941:
		case 188743942:
		case 188743943:
		case 188743944:
			return CustomField.LocalType.Cost;
		case 188743945:
		case 188743946:
		case 188743947:
		case 188743948:
		case 188743949:
		case 188743950:
		case 188743951:
		case 188743952:
		case 188743953:
		case 188743954:
			return CustomField.LocalType.Date;
		case 188743783:
		case 188743784:
		case 188743785:
		case 188743955:
		case 188743956:
		case 188743957:
		case 188743958:
		case 188743959:
		case 188743960:
		case 188743961:
			return CustomField.LocalType.Duration;
		case 188743732:
		case 188743735:
		case 188743738:
		case 188743741:
		case 188743744:
		case 188743962:
		case 188743964:
		case 188743966:
		case 188743968:
		case 188743970:
			return CustomField.LocalType.StartDate;
		case 188743733:
		case 188743736:
		case 188743739:
		case 188743742:
		case 188743745:
		case 188743963:
		case 188743965:
		case 188743967:
		case 188743969:
		case 188743971:
			return CustomField.LocalType.FinishDate;
		case 188743767:
		case 188743768:
		case 188743769:
		case 188743770:
		case 188743771:
		case 188743982:
		case 188743983:
		case 188743984:
		case 188743985:
		case 188743986:
		case 188743987:
		case 188743988:
		case 188743989:
		case 188743990:
		case 188743991:
		case 188743992:
		case 188743993:
		case 188743994:
		case 188743995:
		case 188743996:
			return CustomField.LocalType.Number;
		case 188743752:
		case 188743753:
		case 188743754:
		case 188743755:
		case 188743756:
		case 188743757:
		case 188743758:
		case 188743759:
		case 188743760:
		case 188743761:
		case 188743972:
		case 188743973:
		case 188743974:
		case 188743975:
		case 188743976:
		case 188743977:
		case 188743978:
		case 188743979:
		case 188743980:
		case 188743981:
			return CustomField.LocalType.Flag;
		case 188744096:
		case 188744098:
		case 188744100:
		case 188744102:
		case 188744104:
		case 188744106:
		case 188744108:
		case 188744110:
		case 188744112:
		case 188744114:
			return CustomField.LocalType.Text;
		case 188743731:
		case 188743734:
		case 188743737:
		case 188743740:
		case 188743743:
		case 188743746:
		case 188743747:
		case 188743748:
		case 188743749:
		case 188743750:
		case 188743997:
		case 188743998:
		case 188743999:
		case 188744000:
		case 188744001:
		case 188744002:
		case 188744003:
		case 188744004:
		case 188744005:
		case 188744006:
		case 188744007:
		case 188744008:
		case 188744009:
		case 188744010:
		case 188744011:
		case 188744012:
		case 188744013:
		case 188744014:
		case 188744015:
		case 188744016:
			return CustomField.LocalType.Text;
		default:
			throw new ArgumentException("Unknown local task pid: " + pid);
		}
	}

	internal static CustomField.LocalType GetResourceLocalCustomFieldType(int pid)
	{
		switch (pid)
		{
		case 205521019:
		case 205521020:
		case 205521021:
		case 205521062:
		case 205521063:
		case 205521064:
		case 205521065:
		case 205521066:
		case 205521067:
		case 205521068:
			return CustomField.LocalType.Cost;
		case 205521069:
		case 205521070:
		case 205521071:
		case 205521072:
		case 205521073:
		case 205521074:
		case 205521075:
		case 205521076:
		case 205521077:
		case 205521078:
			return CustomField.LocalType.Date;
		case 205521013:
		case 205521014:
		case 205521015:
		case 205521079:
		case 205521080:
		case 205521081:
		case 205521082:
		case 205521083:
		case 205521084:
		case 205521085:
			return CustomField.LocalType.Duration;
		case 205520998:
		case 205520999:
		case 205521000:
		case 205521001:
		case 205521002:
		case 205521116:
		case 205521117:
		case 205521118:
		case 205521119:
		case 205521120:
			return CustomField.LocalType.StartDate;
		case 205521003:
		case 205521004:
		case 205521005:
		case 205521006:
		case 205521007:
		case 205521086:
		case 205521087:
		case 205521088:
		case 205521089:
		case 205521090:
			return CustomField.LocalType.FinishDate;
		case 205521008:
		case 205521009:
		case 205521010:
		case 205521011:
		case 205521012:
		case 205521101:
		case 205521102:
		case 205521103:
		case 205521104:
		case 205521105:
		case 205521106:
		case 205521107:
		case 205521108:
		case 205521109:
		case 205521110:
		case 205521111:
		case 205521112:
		case 205521113:
		case 205521114:
		case 205521115:
			return CustomField.LocalType.Number;
		case 205521022:
		case 205521023:
		case 205521024:
		case 205521025:
		case 205521026:
		case 205521027:
		case 205521028:
		case 205521029:
		case 205521030:
		case 205521031:
		case 205521091:
		case 205521092:
		case 205521093:
		case 205521094:
		case 205521095:
		case 205521096:
		case 205521097:
		case 205521098:
		case 205521099:
		case 205521100:
			return CustomField.LocalType.Flag;
		case 205521174:
		case 205521176:
		case 205521178:
		case 205521180:
		case 205521182:
		case 205521184:
		case 205521186:
		case 205521188:
		case 205521190:
		case 205521192:
			return CustomField.LocalType.Text;
		case 205520904:
		case 205520905:
		case 205520926:
		case 205520927:
		case 205520928:
		case 205520993:
		case 205520994:
		case 205520995:
		case 205520996:
		case 205520997:
		case 205521121:
		case 205521122:
		case 205521123:
		case 205521124:
		case 205521125:
		case 205521126:
		case 205521127:
		case 205521128:
		case 205521129:
		case 205521130:
		case 205521131:
		case 205521132:
		case 205521133:
		case 205521134:
		case 205521135:
		case 205521136:
		case 205521137:
		case 205521138:
		case 205521139:
		case 205521140:
			return CustomField.LocalType.Text;
		default:
			throw new ArgumentException("Unknown local resource pid: " + pid);
		}
	}

	internal static CustomField.LocalType GetAssignmentLocalCustomFieldType(int pid)
	{
		switch (pid)
		{
		case 255852663:
		case 255852664:
		case 255852665:
		case 255852703:
		case 255852704:
		case 255852705:
		case 255852706:
		case 255852707:
		case 255852708:
		case 255852709:
			return CustomField.LocalType.Cost;
		case 255852710:
		case 255852711:
		case 255852712:
		case 255852713:
		case 255852714:
		case 255852715:
		case 255852716:
		case 255852717:
		case 255852718:
		case 255852719:
			return CustomField.LocalType.Date;
		case 255852657:
		case 255852658:
		case 255852659:
		case 255852720:
		case 255852721:
		case 255852722:
		case 255852723:
		case 255852724:
		case 255852725:
		case 255852726:
			return CustomField.LocalType.Duration;
		case 255852642:
		case 255852643:
		case 255852644:
		case 255852645:
		case 255852646:
		case 255852757:
		case 255852758:
		case 255852759:
		case 255852760:
		case 255852761:
			return CustomField.LocalType.StartDate;
		case 255852647:
		case 255852648:
		case 255852649:
		case 255852650:
		case 255852651:
		case 255852727:
		case 255852728:
		case 255852729:
		case 255852730:
		case 255852731:
			return CustomField.LocalType.FinishDate;
		case 255852652:
		case 255852653:
		case 255852654:
		case 255852655:
		case 255852656:
		case 255852742:
		case 255852743:
		case 255852744:
		case 255852745:
		case 255852746:
		case 255852747:
		case 255852748:
		case 255852749:
		case 255852750:
		case 255852751:
		case 255852752:
		case 255852753:
		case 255852754:
		case 255852755:
		case 255852756:
			return CustomField.LocalType.Number;
		case 255852666:
		case 255852667:
		case 255852668:
		case 255852669:
		case 255852670:
		case 255852671:
		case 255852672:
		case 255852673:
		case 255852674:
		case 255852675:
		case 255852732:
		case 255852733:
		case 255852734:
		case 255852735:
		case 255852736:
		case 255852737:
		case 255852738:
		case 255852739:
		case 255852740:
		case 255852741:
			return CustomField.LocalType.Flag;
		case 255852632:
		case 255852633:
		case 255852634:
		case 255852635:
		case 255852636:
		case 255852637:
		case 255852638:
		case 255852639:
		case 255852640:
		case 255852641:
		case 255852762:
		case 255852763:
		case 255852764:
		case 255852765:
		case 255852766:
		case 255852767:
		case 255852768:
		case 255852769:
		case 255852770:
		case 255852771:
		case 255852772:
		case 255852773:
		case 255852774:
		case 255852775:
		case 255852776:
		case 255852777:
		case 255852778:
		case 255852779:
		case 255852780:
		case 255852781:
			return CustomField.LocalType.Text;
		default:
			if (255868928 <= pid && 255868937 >= pid)
			{
				return CustomField.LocalType.Date;
			}
			if (255868938 <= pid && 255868957 >= pid)
			{
				return CustomField.LocalType.Flag;
			}
			if (255868958 <= pid && 255868967 >= pid)
			{
				return CustomField.LocalType.Cost;
			}
			if (255868968 <= pid && 255868977 >= pid)
			{
				return CustomField.LocalType.Duration;
			}
			if (255868978 <= pid && 255868987 >= pid)
			{
				return CustomField.LocalType.FinishDate;
			}
			if (255868988 <= pid && 255869007 >= pid)
			{
				return CustomField.LocalType.Number;
			}
			if (255869008 <= pid && 255869017 >= pid)
			{
				return CustomField.LocalType.Text;
			}
			if (255869018 <= pid && 255869027 >= pid)
			{
				return CustomField.LocalType.StartDate;
			}
			if (255869028 <= pid && 255869057 >= pid)
			{
				return CustomField.LocalType.Text;
			}
			throw new ArgumentException("Unknown local assignment pid: " + pid);
		}
	}

	internal static int GetAssignmentCustomFieldIdForTaskLocalField(int pid)
	{
		return pid switch
		{
			188743786 => 255868958, 
			188743787 => 255868959, 
			188743788 => 255868960, 
			188743938 => 255868961, 
			188743939 => 255868962, 
			188743940 => 255868963, 
			188743941 => 255868964, 
			188743942 => 255868965, 
			188743943 => 255868966, 
			188743944 => 255868967, 
			188743945 => 255868928, 
			188743946 => 255868929, 
			188743947 => 255868930, 
			188743948 => 255868931, 
			188743949 => 255868932, 
			188743950 => 255868933, 
			188743951 => 255868934, 
			188743952 => 255868935, 
			188743953 => 255868936, 
			188743954 => 255868937, 
			188743783 => 255868968, 
			188743784 => 255868969, 
			188743785 => 255868970, 
			188743955 => 255868971, 
			188743956 => 255868972, 
			188743957 => 255868973, 
			188743958 => 255868974, 
			188743959 => 255868975, 
			188743960 => 255868976, 
			188743961 => 255868977, 
			188743732 => 255869018, 
			188743735 => 255869019, 
			188743738 => 255869020, 
			188743741 => 255869021, 
			188743744 => 255869022, 
			188743962 => 255869023, 
			188743964 => 255869024, 
			188743966 => 255869025, 
			188743968 => 255869026, 
			188743970 => 255869027, 
			188743733 => 255868978, 
			188743736 => 255868979, 
			188743739 => 255868980, 
			188743742 => 255868981, 
			188743745 => 255868982, 
			188743963 => 255868983, 
			188743965 => 255868984, 
			188743967 => 255868985, 
			188743969 => 255868986, 
			188743971 => 255868987, 
			188743767 => 255868988, 
			188743768 => 255868989, 
			188743769 => 255868990, 
			188743770 => 255868991, 
			188743771 => 255868992, 
			188743982 => 255868993, 
			188743983 => 255868994, 
			188743984 => 255868995, 
			188743985 => 255868996, 
			188743986 => 255868997, 
			188743987 => 255868998, 
			188743988 => 255868999, 
			188743989 => 255869000, 
			188743990 => 255869001, 
			188743991 => 255869002, 
			188743992 => 255869003, 
			188743993 => 255869004, 
			188743994 => 255869005, 
			188743995 => 255869006, 
			188743996 => 255869007, 
			188743752 => 255868938, 
			188743753 => 255868939, 
			188743754 => 255868940, 
			188743755 => 255868941, 
			188743756 => 255868942, 
			188743757 => 255868943, 
			188743758 => 255868944, 
			188743759 => 255868945, 
			188743760 => 255868946, 
			188743761 => 255868947, 
			188743972 => 255868948, 
			188743973 => 255868949, 
			188743974 => 255868950, 
			188743975 => 255868951, 
			188743976 => 255868952, 
			188743977 => 255868953, 
			188743978 => 255868954, 
			188743979 => 255868955, 
			188743980 => 255868956, 
			188743981 => 255868957, 
			188743731 => 255869028, 
			188743734 => 255869029, 
			188743737 => 255869030, 
			188743740 => 255869031, 
			188743743 => 255869032, 
			188743746 => 255869033, 
			188743747 => 255869034, 
			188743748 => 255869035, 
			188743749 => 255869036, 
			188743750 => 255869037, 
			188743997 => 255869038, 
			188743998 => 255869039, 
			188743999 => 255869040, 
			188744000 => 255869041, 
			188744001 => 255869042, 
			188744002 => 255869043, 
			188744003 => 255869044, 
			188744004 => 255869045, 
			188744005 => 255869046, 
			188744006 => 255869047, 
			188744007 => 255869048, 
			188744008 => 255869049, 
			188744009 => 255869050, 
			188744010 => 255869051, 
			188744011 => 255869052, 
			188744012 => 255869053, 
			188744013 => 255869054, 
			188744014 => 255869055, 
			188744015 => 255869056, 
			188744016 => 255869057, 
			188744096 => 255869008, 
			188744098 => 255869009, 
			188744100 => 255869010, 
			188744102 => 255869011, 
			188744104 => 255869012, 
			188744106 => 255869013, 
			188744108 => 255869014, 
			188744110 => 255869015, 
			188744112 => 255869016, 
			188744114 => 255869017, 
			_ => -1, 
		};
	}

	internal static int GetAssignmentCustomFieldIdForResourceLocalField(int pid)
	{
		return pid switch
		{
			205521019 => 255852663, 
			205521020 => 255852664, 
			205521021 => 255852665, 
			205521062 => 255852703, 
			205521063 => 255852704, 
			205521064 => 255852705, 
			205521065 => 255852706, 
			205521066 => 255852707, 
			205521067 => 255852708, 
			205521068 => 255852709, 
			205521069 => 255852710, 
			205521070 => 255852711, 
			205521071 => 255852712, 
			205521072 => 255852713, 
			205521073 => 255852714, 
			205521074 => 255852715, 
			205521075 => 255852716, 
			205521076 => 255852717, 
			205521077 => 255852718, 
			205521078 => 255852719, 
			205521013 => 255852657, 
			205521014 => 255852658, 
			205521015 => 255852659, 
			205521079 => 255852720, 
			205521080 => 255852721, 
			205521081 => 255852722, 
			205521082 => 255852723, 
			205521083 => 255852724, 
			205521084 => 255852725, 
			205521085 => 255852726, 
			205520998 => 255852642, 
			205520999 => 255852643, 
			205521000 => 255852644, 
			205521001 => 255852645, 
			205521002 => 255852646, 
			205521116 => 255852757, 
			205521117 => 255852758, 
			205521118 => 255852759, 
			205521119 => 255852760, 
			205521120 => 255852761, 
			205521003 => 255852647, 
			205521004 => 255852648, 
			205521005 => 255852649, 
			205521006 => 255852650, 
			205521007 => 255852651, 
			205521086 => 255852727, 
			205521087 => 255852728, 
			205521088 => 255852729, 
			205521089 => 255852730, 
			205521090 => 255852731, 
			205521008 => 255852652, 
			205521009 => 255852653, 
			205521010 => 255852654, 
			205521011 => 255852655, 
			205521012 => 255852656, 
			205521101 => 255852742, 
			205521102 => 255852743, 
			205521103 => 255852744, 
			205521104 => 255852745, 
			205521105 => 255852746, 
			205521106 => 255852747, 
			205521107 => 255852748, 
			205521108 => 255852749, 
			205521109 => 255852750, 
			205521110 => 255852751, 
			205521111 => 255852752, 
			205521112 => 255852753, 
			205521113 => 255852754, 
			205521114 => 255852755, 
			205521115 => 255852756, 
			205521023 => 255852667, 
			205521024 => 255852668, 
			205521025 => 255852669, 
			205521026 => 255852670, 
			205521027 => 255852671, 
			205521028 => 255852672, 
			205521029 => 255852673, 
			205521030 => 255852674, 
			205521031 => 255852675, 
			205521022 => 255852666, 
			205521091 => 255852732, 
			205521092 => 255852733, 
			205521093 => 255852734, 
			205521094 => 255852735, 
			205521095 => 255852736, 
			205521096 => 255852737, 
			205521097 => 255852738, 
			205521098 => 255852739, 
			205521099 => 255852740, 
			205521100 => 255852741, 
			205520904 => 255852632, 
			205520905 => 255852633, 
			205520926 => 255852634, 
			205520927 => 255852635, 
			205520928 => 255852636, 
			205520993 => 255852637, 
			205520994 => 255852638, 
			205520995 => 255852639, 
			205520996 => 255852640, 
			205520997 => 255852641, 
			205521121 => 255852762, 
			205521122 => 255852763, 
			205521123 => 255852764, 
			205521124 => 255852765, 
			205521125 => 255852766, 
			205521126 => 255852767, 
			205521127 => 255852768, 
			205521128 => 255852769, 
			205521129 => 255852770, 
			205521130 => 255852771, 
			205521131 => 255852772, 
			205521132 => 255852773, 
			205521133 => 255852774, 
			205521134 => 255852775, 
			205521135 => 255852776, 
			205521136 => 255852777, 
			205521137 => 255852778, 
			205521138 => 255852779, 
			205521139 => 255852780, 
			205521140 => 255852781, 
			_ => -1, 
		};
	}

	internal static int GetResourceCustomFieldIdForAssignmentLocalField(int pid)
	{
		return pid switch
		{
			255852663 => 205521019, 
			255852664 => 205521020, 
			255852665 => 205521021, 
			255852703 => 205521062, 
			255852704 => 205521063, 
			255852705 => 205521064, 
			255852706 => 205521065, 
			255852707 => 205521066, 
			255852708 => 205521067, 
			255852709 => 205521068, 
			255852710 => 205521069, 
			255852711 => 205521070, 
			255852712 => 205521071, 
			255852713 => 205521072, 
			255852714 => 205521073, 
			255852715 => 205521074, 
			255852716 => 205521075, 
			255852717 => 205521076, 
			255852718 => 205521077, 
			255852719 => 205521078, 
			255852657 => 205521013, 
			255852658 => 205521014, 
			255852659 => 205521015, 
			255852720 => 205521079, 
			255852721 => 205521080, 
			255852722 => 205521081, 
			255852723 => 205521082, 
			255852724 => 205521083, 
			255852725 => 205521084, 
			255852726 => 205521085, 
			255852642 => 205520998, 
			255852643 => 205520999, 
			255852644 => 205521000, 
			255852645 => 205521001, 
			255852646 => 205521002, 
			255852757 => 205521116, 
			255852758 => 205521117, 
			255852759 => 205521118, 
			255852760 => 205521119, 
			255852761 => 205521120, 
			255852647 => 205521003, 
			255852648 => 205521004, 
			255852649 => 205521005, 
			255852650 => 205521006, 
			255852651 => 205521007, 
			255852727 => 205521086, 
			255852728 => 205521087, 
			255852729 => 205521088, 
			255852730 => 205521089, 
			255852731 => 205521090, 
			255852652 => 205521008, 
			255852653 => 205521009, 
			255852654 => 205521010, 
			255852655 => 205521011, 
			255852656 => 205521012, 
			255852742 => 205521101, 
			255852743 => 205521102, 
			255852744 => 205521103, 
			255852745 => 205521104, 
			255852746 => 205521105, 
			255852747 => 205521106, 
			255852748 => 205521107, 
			255852749 => 205521108, 
			255852750 => 205521109, 
			255852751 => 205521110, 
			255852752 => 205521111, 
			255852753 => 205521112, 
			255852754 => 205521113, 
			255852755 => 205521114, 
			255852756 => 205521115, 
			255852667 => 205521023, 
			255852668 => 205521024, 
			255852669 => 205521025, 
			255852670 => 205521026, 
			255852671 => 205521027, 
			255852672 => 205521028, 
			255852673 => 205521029, 
			255852674 => 205521030, 
			255852675 => 205521031, 
			255852666 => 205521022, 
			255852732 => 205521091, 
			255852733 => 205521092, 
			255852734 => 205521093, 
			255852735 => 205521094, 
			255852736 => 205521095, 
			255852737 => 205521096, 
			255852738 => 205521097, 
			255852739 => 205521098, 
			255852740 => 205521099, 
			255852741 => 205521100, 
			255852632 => 205520904, 
			255852633 => 205520905, 
			255852634 => 205520926, 
			255852635 => 205520927, 
			255852636 => 205520928, 
			255852637 => 205520993, 
			255852638 => 205520994, 
			255852639 => 205520995, 
			255852640 => 205520996, 
			255852641 => 205520997, 
			255852762 => 205521121, 
			255852763 => 205521122, 
			255852764 => 205521123, 
			255852765 => 205521124, 
			255852766 => 205521125, 
			255852767 => 205521126, 
			255852768 => 205521127, 
			255852769 => 205521128, 
			255852770 => 205521129, 
			255852771 => 205521130, 
			255852772 => 205521131, 
			255852773 => 205521132, 
			255852774 => 205521133, 
			255852775 => 205521134, 
			255852776 => 205521135, 
			255852777 => 205521136, 
			255852778 => 205521137, 
			255852779 => 205521138, 
			255852780 => 205521139, 
			255852781 => 205521140, 
			_ => -1, 
		};
	}

	internal static int GetTaskCustomFieldIdForAssignmentLocalField(int pid)
	{
		return pid switch
		{
			255868958 => 188743786, 
			255868959 => 188743787, 
			255868960 => 188743788, 
			255868961 => 188743938, 
			255868962 => 188743939, 
			255868963 => 188743940, 
			255868964 => 188743941, 
			255868965 => 188743942, 
			255868966 => 188743943, 
			255868967 => 188743944, 
			255868928 => 188743945, 
			255868929 => 188743946, 
			255868930 => 188743947, 
			255868931 => 188743948, 
			255868932 => 188743949, 
			255868933 => 188743950, 
			255868934 => 188743951, 
			255868935 => 188743952, 
			255868936 => 188743953, 
			255868937 => 188743954, 
			255868968 => 188743783, 
			255868969 => 188743784, 
			255868970 => 188743785, 
			255868971 => 188743955, 
			255868972 => 188743956, 
			255868973 => 188743957, 
			255868974 => 188743958, 
			255868975 => 188743959, 
			255868976 => 188743960, 
			255868977 => 188743961, 
			255869018 => 188743732, 
			255869019 => 188743735, 
			255869020 => 188743738, 
			255869021 => 188743741, 
			255869022 => 188743744, 
			255869023 => 188743962, 
			255869024 => 188743964, 
			255869025 => 188743966, 
			255869026 => 188743968, 
			255869027 => 188743970, 
			255868978 => 188743733, 
			255868979 => 188743736, 
			255868980 => 188743739, 
			255868981 => 188743742, 
			255868982 => 188743745, 
			255868983 => 188743963, 
			255868984 => 188743965, 
			255868985 => 188743967, 
			255868986 => 188743969, 
			255868987 => 188743971, 
			255868988 => 188743767, 
			255868989 => 188743768, 
			255868990 => 188743769, 
			255868991 => 188743770, 
			255868992 => 188743771, 
			255868993 => 188743982, 
			255868994 => 188743983, 
			255868995 => 188743984, 
			255868996 => 188743985, 
			255868997 => 188743986, 
			255868998 => 188743987, 
			255868999 => 188743988, 
			255869000 => 188743989, 
			255869001 => 188743990, 
			255869002 => 188743991, 
			255869003 => 188743992, 
			255869004 => 188743993, 
			255869005 => 188743994, 
			255869006 => 188743995, 
			255869007 => 188743996, 
			255868938 => 188743752, 
			255868939 => 188743753, 
			255868940 => 188743754, 
			255868941 => 188743755, 
			255868942 => 188743756, 
			255868943 => 188743757, 
			255868944 => 188743758, 
			255868945 => 188743759, 
			255868946 => 188743760, 
			255868947 => 188743761, 
			255868948 => 188743972, 
			255868949 => 188743973, 
			255868950 => 188743974, 
			255868951 => 188743975, 
			255868952 => 188743976, 
			255868953 => 188743977, 
			255868954 => 188743978, 
			255868955 => 188743979, 
			255868956 => 188743980, 
			255868957 => 188743981, 
			255869028 => 188743731, 
			255869029 => 188743734, 
			255869030 => 188743737, 
			255869031 => 188743740, 
			255869032 => 188743743, 
			255869033 => 188743746, 
			255869034 => 188743747, 
			255869035 => 188743748, 
			255869036 => 188743749, 
			255869037 => 188743750, 
			255869038 => 188743997, 
			255869039 => 188743998, 
			255869040 => 188743999, 
			255869041 => 188744000, 
			255869042 => 188744001, 
			255869043 => 188744002, 
			255869044 => 188744003, 
			255869045 => 188744004, 
			255869046 => 188744005, 
			255869047 => 188744006, 
			255869048 => 188744007, 
			255869049 => 188744008, 
			255869050 => 188744009, 
			255869051 => 188744010, 
			255869052 => 188744011, 
			255869053 => 188744012, 
			255869054 => 188744013, 
			255869055 => 188744014, 
			255869056 => 188744015, 
			255869057 => 188744016, 
			255869008 => 188744096, 
			255869009 => 188744098, 
			255869010 => 188744100, 
			255869011 => 188744102, 
			255869012 => 188744104, 
			255869013 => 188744106, 
			255869014 => 188744108, 
			255869015 => 188744110, 
			255869016 => 188744112, 
			255869017 => 188744114, 
			_ => -1, 
		};
	}

	internal static bool IsP11EnterpriseResourceCustomField(int pid)
	{
		switch (pid)
		{
		case 205521342:
		case 205521343:
		case 205521344:
		case 205521345:
		case 205521346:
		case 205521347:
		case 205521348:
		case 205521349:
		case 205521350:
		case 205521351:
		case 205521352:
		case 205521353:
		case 205521354:
		case 205521355:
		case 205521356:
		case 205521357:
		case 205521358:
		case 205521359:
		case 205521360:
		case 205521361:
		case 205521362:
		case 205521363:
		case 205521364:
		case 205521365:
		case 205521366:
		case 205521367:
		case 205521368:
		case 205521369:
		case 205521370:
		case 205521371:
		case 205521372:
		case 205521373:
		case 205521374:
		case 205521375:
		case 205521376:
		case 205521377:
		case 205521378:
		case 205521379:
		case 205521380:
		case 205521381:
		case 205521382:
		case 205521383:
		case 205521384:
		case 205521385:
		case 205521386:
		case 205521387:
		case 205521388:
		case 205521389:
		case 205521390:
		case 205521391:
		case 205521402:
		case 205521403:
		case 205521404:
		case 205521405:
		case 205521406:
		case 205521407:
		case 205521408:
		case 205521409:
		case 205521410:
		case 205521411:
		case 205521412:
		case 205521413:
		case 205521414:
		case 205521415:
		case 205521416:
		case 205521417:
		case 205521418:
		case 205521419:
		case 205521420:
		case 205521421:
		case 205521442:
		case 205521443:
		case 205521444:
		case 205521445:
		case 205521446:
		case 205521447:
		case 205521448:
		case 205521449:
		case 205521450:
		case 205521451:
		case 205521452:
		case 205521453:
		case 205521454:
		case 205521455:
		case 205521456:
		case 205521457:
		case 205521458:
		case 205521459:
		case 205521460:
		case 205521461:
		case 205521462:
		case 205521463:
		case 205521464:
		case 205521465:
		case 205521466:
		case 205521467:
		case 205521468:
		case 205521469:
		case 205521470:
		case 205521471:
		case 205521472:
		case 205521473:
		case 205521474:
		case 205521475:
		case 205521476:
		case 205521477:
		case 205521478:
		case 205521479:
		case 205521480:
		case 205521481:
		case 205521482:
		case 205521484:
		case 205521486:
		case 205521488:
		case 205521490:
		case 205521492:
		case 205521494:
		case 205521496:
		case 205521498:
		case 205521500:
		case 205521502:
		case 205521504:
		case 205521506:
		case 205521508:
		case 205521510:
		case 205521512:
		case 205521514:
		case 205521516:
		case 205521518:
		case 205521520:
		case 205521522:
		case 205521524:
		case 205521526:
		case 205521528:
		case 205521530:
		case 205521532:
		case 205521534:
		case 205521536:
		case 205521538:
		case 205521540:
		case 205521542:
		case 205521543:
		case 205521544:
		case 205521545:
		case 205521546:
		case 205521547:
		case 205521548:
		case 205521549:
		case 205521550:
		case 205521551:
		case 205521552:
		case 205521553:
		case 205521554:
		case 205521555:
		case 205521556:
		case 205521557:
		case 205521558:
		case 205521559:
		case 205521560:
		case 205521561:
		case 205521562:
		case 205521563:
		case 205521564:
		case 205521565:
		case 205521566:
		case 205521567:
		case 205521568:
		case 205521569:
		case 205521570:
		case 205521571:
		case 205521572:
		case 205521573:
		case 205521574:
		case 205521575:
		case 205521576:
		case 205521577:
		case 205521578:
		case 205521579:
		case 205521580:
		case 205521581:
		case 205521596:
		case 205521598:
		case 205521600:
		case 205521602:
		case 205521604:
		case 205521606:
		case 205521608:
		case 205521610:
		case 205521612:
		case 205521614:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsP11EnterpriseTaskCustomField(int pid)
	{
		switch (pid)
		{
		case 188744279:
		case 188744280:
		case 188744281:
		case 188744282:
		case 188744283:
		case 188744284:
		case 188744285:
		case 188744286:
		case 188744287:
		case 188744288:
		case 188744289:
		case 188744290:
		case 188744291:
		case 188744292:
		case 188744293:
		case 188744294:
		case 188744295:
		case 188744296:
		case 188744297:
		case 188744298:
		case 188744299:
		case 188744300:
		case 188744301:
		case 188744302:
		case 188744303:
		case 188744304:
		case 188744305:
		case 188744306:
		case 188744307:
		case 188744308:
		case 188744309:
		case 188744310:
		case 188744311:
		case 188744312:
		case 188744313:
		case 188744314:
		case 188744315:
		case 188744316:
		case 188744317:
		case 188744318:
		case 188744319:
		case 188744320:
		case 188744321:
		case 188744322:
		case 188744323:
		case 188744324:
		case 188744325:
		case 188744326:
		case 188744327:
		case 188744328:
		case 188744339:
		case 188744340:
		case 188744341:
		case 188744342:
		case 188744343:
		case 188744344:
		case 188744345:
		case 188744346:
		case 188744347:
		case 188744348:
		case 188744349:
		case 188744350:
		case 188744351:
		case 188744352:
		case 188744353:
		case 188744354:
		case 188744355:
		case 188744356:
		case 188744357:
		case 188744358:
		case 188744379:
		case 188744380:
		case 188744381:
		case 188744382:
		case 188744383:
		case 188744384:
		case 188744385:
		case 188744386:
		case 188744387:
		case 188744388:
		case 188744389:
		case 188744390:
		case 188744391:
		case 188744392:
		case 188744393:
		case 188744394:
		case 188744395:
		case 188744396:
		case 188744397:
		case 188744398:
		case 188744399:
		case 188744400:
		case 188744401:
		case 188744402:
		case 188744403:
		case 188744404:
		case 188744405:
		case 188744406:
		case 188744407:
		case 188744408:
		case 188744409:
		case 188744410:
		case 188744411:
		case 188744412:
		case 188744413:
		case 188744414:
		case 188744415:
		case 188744416:
		case 188744417:
		case 188744418:
		case 188744419:
		case 188744421:
		case 188744423:
		case 188744425:
		case 188744427:
		case 188744429:
		case 188744431:
		case 188744433:
		case 188744435:
		case 188744437:
		case 188744439:
		case 188744441:
		case 188744443:
		case 188744445:
		case 188744447:
		case 188744449:
		case 188744451:
		case 188744453:
		case 188744455:
		case 188744457:
		case 188744459:
		case 188744461:
		case 188744463:
		case 188744465:
		case 188744467:
		case 188744469:
		case 188744471:
		case 188744473:
		case 188744475:
		case 188744477:
		case 188744479:
		case 188744480:
		case 188744481:
		case 188744482:
		case 188744483:
		case 188744484:
		case 188744485:
		case 188744486:
		case 188744487:
		case 188744488:
		case 188744489:
		case 188744490:
		case 188744491:
		case 188744492:
		case 188744493:
		case 188744494:
		case 188744495:
		case 188744496:
		case 188744497:
		case 188744498:
		case 188744499:
		case 188744500:
		case 188744501:
		case 188744502:
		case 188744503:
		case 188744504:
		case 188744505:
		case 188744506:
		case 188744507:
		case 188744508:
		case 188744509:
		case 188744510:
		case 188744511:
		case 188744512:
		case 188744513:
		case 188744514:
		case 188744515:
		case 188744516:
		case 188744517:
		case 188744518:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsP11EnterpriseAssignmentCustomField(int pid)
	{
		switch (pid)
		{
		case 255852925:
		case 255852926:
		case 255852927:
		case 255852928:
		case 255852929:
		case 255852930:
		case 255852931:
		case 255852932:
		case 255852933:
		case 255852934:
		case 255852935:
		case 255852936:
		case 255852937:
		case 255852938:
		case 255852939:
		case 255852940:
		case 255852941:
		case 255852942:
		case 255852943:
		case 255852944:
		case 255852945:
		case 255852946:
		case 255852947:
		case 255852948:
		case 255852949:
		case 255852950:
		case 255852951:
		case 255852952:
		case 255852953:
		case 255852954:
		case 255852955:
		case 255852956:
		case 255852957:
		case 255852958:
		case 255852959:
		case 255852960:
		case 255852961:
		case 255852962:
		case 255852963:
		case 255852964:
		case 255852965:
		case 255852966:
		case 255852967:
		case 255852968:
		case 255852969:
		case 255852970:
		case 255852971:
		case 255852972:
		case 255852973:
		case 255852974:
		case 255852985:
		case 255852986:
		case 255852987:
		case 255852988:
		case 255852989:
		case 255852990:
		case 255852991:
		case 255852992:
		case 255852993:
		case 255852994:
		case 255852995:
		case 255852996:
		case 255852997:
		case 255852998:
		case 255852999:
		case 255853000:
		case 255853001:
		case 255853002:
		case 255853003:
		case 255853004:
		case 255853005:
		case 255853006:
		case 255853007:
		case 255853008:
		case 255853009:
		case 255853010:
		case 255853011:
		case 255853012:
		case 255853013:
		case 255853014:
		case 255853015:
		case 255853016:
		case 255853017:
		case 255853018:
		case 255853019:
		case 255853020:
		case 255853021:
		case 255853022:
		case 255853023:
		case 255853024:
		case 255853025:
		case 255853026:
		case 255853027:
		case 255853028:
		case 255853029:
		case 255853030:
		case 255853031:
		case 255853032:
		case 255853033:
		case 255853034:
		case 255853035:
		case 255853036:
		case 255853037:
		case 255853038:
		case 255853039:
		case 255853040:
		case 255853041:
		case 255853042:
		case 255853043:
		case 255853044:
		case 255853045:
		case 255853046:
		case 255853047:
		case 255853048:
		case 255853049:
		case 255853050:
		case 255853051:
		case 255853052:
		case 255853053:
		case 255853054:
		case 255853055:
		case 255853056:
		case 255853057:
		case 255853058:
		case 255853059:
		case 255853060:
		case 255853061:
		case 255853062:
		case 255853063:
		case 255853064:
		case 255853065:
		case 255853066:
		case 255853067:
		case 255853068:
		case 255853069:
		case 255853070:
		case 255853071:
		case 255853072:
		case 255853073:
		case 255853074:
		case 255853075:
		case 255853076:
		case 255853077:
		case 255853078:
		case 255853079:
		case 255853080:
		case 255853081:
		case 255853082:
		case 255853083:
		case 255853084:
		case 255853089:
		case 255853090:
		case 255853091:
		case 255853092:
		case 255853093:
		case 255853094:
		case 255853095:
		case 255853096:
		case 255853097:
		case 255853098:
		case 255853099:
		case 255853100:
		case 255853101:
		case 255853102:
		case 255853103:
		case 255853104:
		case 255853105:
		case 255853106:
		case 255853107:
		case 255853108:
		case 255853109:
		case 255853110:
		case 255853111:
		case 255853112:
		case 255853113:
		case 255853114:
		case 255853115:
		case 255853116:
		case 255853117:
		case 255853118:
		case 255853154:
		case 255853156:
		case 255853158:
		case 255853160:
		case 255853162:
		case 255853164:
		case 255853166:
		case 255853168:
		case 255853170:
		case 255853172:
			return true;
		default:
			return false;
		}
	}

	private static List<Guid> BuildEntityLookup()
	{
		List<Guid> list = new List<Guid>();
		list.Add(new Guid(EntityCollection.Entities.TaskEntity.UniqueId));
		list.Add(new Guid(EntityCollection.Entities.CalendarEntity.UniqueId));
		list.Add(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId));
		list.Add(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId));
		list.Add(new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId));
		list.Add(new Guid(EntityCollection.Entities.ConstraintEntity.UniqueId));
		list.Add(new Guid("72B73CB9-1C15-44da-9369-CB1006118DE4"));
		return list;
	}

	private void SetupEnterpriseCFAdjacencyList()
	{
		SetupEnterpriseCFAdjacencyList(_context.Dal.CustomField.ReadEnterpriseFormulaCustomFields());
	}

	private void SetupEnterpriseCFAdjacencyList(CustomFieldDataSet.CustomFieldsDataTable entCustomFieldsTable)
	{
		pidToFormula = (from t in entCustomFieldsTable.AsEnumerable()
			where t["MD_PROP_FORMULA"] != DBNull.Value || t["MD_PROP_GRAPHICAL_INDICATOR"] != DBNull.Value || t["MD_PROP_SUMM_GRAPHICAL_INDICATOR"] != DBNull.Value || t["MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR"] != DBNull.Value
			select t).ToDictionary((DataRow t) => (int)t["MD_PROP_ID"], (DataRow t) => t as CustomFieldDataSet.CustomFieldsRow);
		adjacencyList = new Dictionary<int, FieldExpression[]>();
	}

	private GraphicalIndicatorOperatorType GetIndicatorOperatorType(string operatorString)
	{
		switch (operatorString)
		{
		case "ANY":
			return GraphicalIndicatorOperatorType.ZeroArg;
		case "==":
		case "!=":
		case ">=":
		case "<=":
		case ">":
		case "<":
		case "Contains":
		case "DoesntContain":
		case "ContainsExactly":
			return GraphicalIndicatorOperatorType.OneArg;
		case "Between":
		case "NotBetween":
			return GraphicalIndicatorOperatorType.TwoArg;
		default:
			throw new ParseException(string.Format(CultureInfo.InvariantCulture, "Invalid graphical indicator operator: {0}", new object[1] { operatorString }));
		}
	}

	private static bool CheckGraphicalIndicatorCompatibleOperator(string operatorString, int fieldType, bool multiValued)
	{
		if (string.Equals(operatorString, "ANY", StringComparison.Ordinal) || string.Equals(operatorString, "==", StringComparison.Ordinal) || string.Equals(operatorString, "!=", StringComparison.Ordinal))
		{
			return true;
		}
		if (multiValued && fieldType != 21)
		{
			return false;
		}
		switch (fieldType)
		{
		case 4:
		case 6:
		case 9:
		case 15:
			if (!operatorString.Equals(">=") && !operatorString.Equals("<=") && !operatorString.Equals(">") && !operatorString.Equals("<") && !operatorString.Equals("Between"))
			{
				return operatorString.Equals("NotBetween");
			}
			return true;
		case 21:
			if (!operatorString.Equals("Contains") && !operatorString.Equals("DoesntContain"))
			{
				return operatorString.Equals("ContainsExactly");
			}
			return true;
		case 17:
			return false;
		default:
			return false;
		}
	}

	private static string GetWord(string formula, ref int currentPosition, Func<char, bool> isTerminal)
	{
		if (string.IsNullOrEmpty(formula))
		{
			throw new ArgumentNullException();
		}
		int num = currentPosition;
		while (currentPosition < formula.Length && !isTerminal(formula[currentPosition]))
		{
			currentPosition++;
		}
		return formula.Substring(num, currentPosition - num);
	}

	private static void Match(string formula, string toFind, ref int currentPosition)
	{
		if (currentPosition + toFind.Length > formula.Length || !formula.Substring(currentPosition, toFind.Length).Equals(toFind))
		{
			throw new ParseException(string.Format(CultureInfo.InvariantCulture, "Expecting '{0}' in the graphical indicator definition at position {1}", new object[2] { toFind, currentPosition }));
		}
		currentPosition += toFind.Length;
	}

	private string ParseCustomFieldFormula(DataRow row, ExpressionParser parser, ExpressionParser localeIndependantParser, string customFieldFormulaText, Guid entityUid, int propId)
	{
		if (parser == null)
		{
			throw new ArgumentNullException("parser");
		}
		if (customFieldFormulaText == null)
		{
			throw new ArgumentNullException("customFieldFormulaText");
		}
		int entityId = EntityLookup.IndexOf(entityUid);
		Expression expression;
		try
		{
			if (customFieldFormulaText.Length > 4094)
			{
				throw new ParseException("Formula is too long, limit it to 4094 characters");
			}
			expression = parser.Parse(entityId, customFieldFormulaText);
			if (expression == null)
			{
				_context.Error.AddRowErrorTag(963262578u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldFormulaContainsErrors);
				return null;
			}
			FieldTranslationVisitor fieldTranslationVisitor = new FieldTranslationVisitor(_context, EntityLookup, entityUid);
			expression = fieldTranslationVisitor.Visit(expression);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(929134200u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Failed to parse formula in {0}: {1}", row.Field<string>("MD_PROP_NAME"), ex.ToString());
			if (ex is ParseException)
			{
				_context.Error.AddRowErrorTag(929134196u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldFormulaContainsErrors);
			}
			else
			{
				if (!(ex is EnterpriseCustomFieldNotFoundException) && !(ex is EntityPropertyNotFoundException) && !(ex is UseOfP11PropertyException))
				{
					throw;
				}
				_context.Error.AddRowErrorTag(929134199u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldFormulaContainsInvalidFieldReference);
			}
			return null;
		}
		FormulaWritingVisitor formulaWritingVisitor = new FormulaWritingVisitor();
		expression = formulaWritingVisitor.Visit(expression);
		if (propId == 0)
		{
			return formulaWritingVisitor.Formula;
		}
		if (adjacencyList == null)
		{
			SetupEnterpriseCFAdjacencyList();
		}
		if (FormulaCreatesCircularReference(entityId, propId, localeIndependantParser, expression))
		{
			_context.Error.AddRowErrorTag(929134201u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldFormulaCreatesCircularReference);
			return null;
		}
		adjacencyList[propId] = expression.GetDependentFields();
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = new CustomFieldDataSet().CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_ID = propId;
		customFieldsRow.MD_PROP_FORMULA = customFieldFormulaText;
		pidToFormula[propId] = customFieldsRow;
		return formulaWritingVisitor.Formula;
	}

	private bool FormulaCreatesCircularReference(int entityId, int propId, ExpressionParser localeIndependantParser, Expression expr)
	{
		Dictionary<int, object> dictionary = new Dictionary<int, object>();
		Queue<int> queue = new Queue<int>();
		FieldExpression[] dependentFields = expr.GetDependentFields();
		foreach (FieldExpression fieldExpression in dependentFields)
		{
			int fieldId = fieldExpression.FieldInfo.FieldId;
			if (!dictionary.ContainsKey(fieldId))
			{
				queue.Enqueue(fieldId);
				dictionary.Add(fieldId, null);
			}
		}
		while (queue.Count > 0)
		{
			int num = queue.Dequeue();
			if (num == propId)
			{
				return true;
			}
			if (!pidToFormula.ContainsKey(num) || pidToFormula[num].IsMD_PROP_FORMULANull())
			{
				continue;
			}
			if (!adjacencyList.ContainsKey(num))
			{
				string mD_PROP_FORMULA = pidToFormula[num].MD_PROP_FORMULA;
				expr = localeIndependantParser.Parse(entityId, mD_PROP_FORMULA);
				adjacencyList[num] = expr.GetDependentFields();
			}
			int[] dependentPIDs = GetDependentPIDs(adjacencyList[num], num, pidToFormula[num].MD_PROP_FORMULA);
			int[] array = dependentPIDs;
			foreach (int num2 in array)
			{
				if (!dictionary.ContainsKey(num2))
				{
					queue.Enqueue(num2);
					dictionary.Add(num2, null);
				}
			}
		}
		return false;
	}

	private int[] GetDependentPIDs(IEnumerable<FieldExpression> curDependencies, int curPid, string curFormula)
	{
		List<int> list = new List<int>();
		foreach (FieldExpression curDependency in curDependencies)
		{
			string name = curDependency.FieldInfo.Name;
			Regex regex = new Regex("(?<Pid>(MSPJ\\d+))", RegexOptions.Compiled);
			Match match = regex.Match(name);
			if (!match.Success)
			{
				_context.Error.SendTraceTag(929134202u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "The saved Custom Field <{0}> formula is corrupted: {1}", curPid, curFormula);
			}
			else
			{
				list.Add(int.Parse(match.Groups["Pid"].Value.Substring(4), CultureInfo.InvariantCulture));
			}
		}
		return list.ToArray();
	}

	private string ParseGraphicalIndicatorFormula(DataRow row, ExpressionParser parser, string graphicalIndicatorFormulaText, Guid entityUid, int fieldType, bool multiValued, CultureInfo userCulture)
	{
		if (parser == null)
		{
			throw new ArgumentNullException("parser");
		}
		if (string.IsNullOrEmpty(graphicalIndicatorFormulaText))
		{
			throw new ArgumentNullException("graphicalIndicatorFormulaText");
		}
		FieldTranslationVisitor translationVisitor = new FieldTranslationVisitor(_context, EntityLookup, entityUid);
		try
		{
			IEnumerable<FieldExpression> referencedPids;
			return ParseGraphicalIndicatorFormula(parser, graphicalIndicatorFormulaText, translationVisitor, fieldType, entityUid, multiValued, userCulture, out referencedPids, doValidation: true);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1647406384u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Graphical Indicator Parse Failed: {0}", ex);
			if (ex is ParseException || ex is GraphicalIndicatorParseException)
			{
				_context.Error.AddRowErrorTag(1647406200u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldGraphicalIndicatorContainsErrors);
			}
			else if (ex is EnterpriseCustomFieldNotFoundException || ex is UseOfP11PropertyException)
			{
				_context.Error.AddRowErrorTag(1647406201u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldGraphicalIndicatorContainsInvalidFieldReference);
			}
			else
			{
				if (!(ex is CustomFieldTypeMismatchException))
				{
					throw;
				}
				_context.Error.AddRowErrorTag(1647406202u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.CustomFieldGraphicalIndicatorTypeMismatch);
			}
			return null;
		}
	}

	private string ParseGraphicalIndicatorFormula(ExpressionParser parser, string graphicalIndicatorFormulaText, FieldTranslationVisitor translationVisitor, int fieldType, Guid entityUid, bool multiValued, CultureInfo userCulture, out IEnumerable<FieldExpression> referencedPids, bool doValidation)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int entityId = EntityLookup.IndexOf(entityUid);
		graphicalIndicatorFormulaText = graphicalIndicatorFormulaText.Trim();
		int currentPosition = 0;
		List<FieldExpression> list = new List<FieldExpression>();
		do
		{
			Match(graphicalIndicatorFormulaText, "[[", ref currentPosition);
			string word = GetWord(graphicalIndicatorFormulaText, ref currentPosition, (char c) => c == '\t' || c == ']');
			if (doValidation && !CheckGraphicalIndicatorCompatibleOperator(word, fieldType, multiValued))
			{
				throw new ParseException("Incompatible Operator for this field type");
			}
			switch (GetIndicatorOperatorType(word))
			{
			case GraphicalIndicatorOperatorType.ZeroArg:
			{
				if (currentPosition < graphicalIndicatorFormulaText.Length && graphicalIndicatorFormulaText[currentPosition] == ']')
				{
					Match(graphicalIndicatorFormulaText, "][", ref currentPosition);
				}
				else
				{
					Match(graphicalIndicatorFormulaText, "\t", ref currentPosition);
					GetWord(graphicalIndicatorFormulaText, ref currentPosition, (char c) => c == '\t');
					Match(graphicalIndicatorFormulaText, "\t\t][", ref currentPosition);
				}
				string word4 = GetWord(graphicalIndicatorFormulaText, ref currentPosition, (char c) => c == ']');
				Match(graphicalIndicatorFormulaText, "]]", ref currentPosition);
				stringBuilder.AppendFormat("[[ANY][{0}]]", word4);
				break;
			}
			case GraphicalIndicatorOperatorType.OneArg:
			{
				Match(graphicalIndicatorFormulaText, "\t", ref currentPosition);
				string word5 = GetWord(graphicalIndicatorFormulaText, ref currentPosition, (char c) => c == '\t');
				Match(graphicalIndicatorFormulaText, "\t\t][", ref currentPosition);
				if (!multiValued)
				{
					Expression expression2 = parser.ParseGI(entityUid, entityId, word5, fieldType, doValidation);
					if (doValidation)
					{
						expression2 = translationVisitor.Visit(expression2);
					}
					list.AddRange(expression2.GetDependentFields());
					stringBuilder.AppendFormat("[[{0}\t{1}\t\t]", word, new FormulaWritingVisitor().VisitGI(expression2));
				}
				else
				{
					string[] array = word5.Split(userCulture.TextInfo.ListSeparator[0]);
					for (int num = 0; num < array.Length; num++)
					{
						array[num] = array[num].Trim();
					}
					Array.Sort(array);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[[{0}\t{1}", new object[2]
					{
						word,
						array[0]
					});
					for (int num2 = 1; num2 < array.Length; num2++)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0}", new object[1] { array[num2] });
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\t\t]");
				}
				string word6 = GetWord(graphicalIndicatorFormulaText, ref currentPosition, (char c) => c == ']');
				Match(graphicalIndicatorFormulaText, "]]", ref currentPosition);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0}]]", new object[1] { word6 });
				break;
			}
			case GraphicalIndicatorOperatorType.TwoArg:
			{
				Match(graphicalIndicatorFormulaText, "\t", ref currentPosition);
				string word2 = GetWord(graphicalIndicatorFormulaText, ref currentPosition, (char c) => c == userCulture.TextInfo.ListSeparator[0]);
				Expression expression = parser.ParseGI(entityUid, entityId, word2, fieldType, doValidation);
				if (doValidation)
				{
					expression = translationVisitor.Visit(expression);
				}
				list.AddRange(expression.GetDependentFields());
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[[{0}\t{1},", new object[2]
				{
					word,
					new FormulaWritingVisitor().VisitGI(expression)
				});
				Match(graphicalIndicatorFormulaText, userCulture.TextInfo.ListSeparator[0].ToString(), ref currentPosition);
				word2 = GetWord(graphicalIndicatorFormulaText, ref currentPosition, (char c) => c == '\t');
				expression = parser.ParseGI(entityUid, entityId, word2, fieldType, doValidation);
				if (doValidation)
				{
					expression = translationVisitor.Visit(expression);
				}
				list.AddRange(expression.GetDependentFields());
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}\t\t]", new object[1] { new FormulaWritingVisitor().VisitGI(expression) });
				Match(graphicalIndicatorFormulaText, "\t\t][", ref currentPosition);
				string word3 = GetWord(graphicalIndicatorFormulaText, ref currentPosition, (char c) => c == ']');
				Match(graphicalIndicatorFormulaText, "]]", ref currentPosition);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0}]]", new object[1] { word3 });
				break;
			}
			}
		}
		while (currentPosition < graphicalIndicatorFormulaText.Length);
		referencedPids = list;
		return stringBuilder.ToString();
	}

	internal void ParseCustomFieldFormulae(CustomFieldDataSet cfds)
	{
		if (cfds == null)
		{
			throw new ArgumentNullException("cfds");
		}
		ExpressionParser localeIndependantParser = new ExpressionParser(new TranslationFormulaDataProvider(_context), new BasicParseInfoProvider(CultureInfo.InvariantCulture));
		CultureInfo localeCulture = _context.LocaleCulture;
		ExpressionParser parser = new ExpressionParser(new TranslationFormulaDataProvider(_context), new BasicParseInfoProvider(localeCulture));
		foreach (CustomFieldDataSet.CustomFieldsRow row in cfds.Tables[0].Rows)
		{
			if (DataRowState.Added == row.RowState || DataRowState.Modified == row.RowState)
			{
				if (!row.IsMD_PROP_FORMULANull())
				{
					int propId = ((!row.IsMD_PROP_IDNull()) ? row.MD_PROP_ID : 0);
					row.MD_PROP_FORMULA = ParseCustomFieldFormula(row, parser, localeIndependantParser, row.MD_PROP_FORMULA, row.MD_ENT_TYPE_UID, propId);
				}
				if (!row.IsMD_PROP_GRAPHICAL_INDICATORNull())
				{
					row.MD_PROP_GRAPHICAL_INDICATOR = ParseGraphicalIndicatorFormula(row, parser, row.MD_PROP_GRAPHICAL_INDICATOR, row.MD_ENT_TYPE_UID, row.MD_PROP_TYPE_ENUM, row.MD_PROP_MAX_VALUES > 1, localeCulture);
				}
				if (!row.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull())
				{
					row.MD_PROP_SUMM_GRAPHICAL_INDICATOR = ParseGraphicalIndicatorFormula(row, parser, row.MD_PROP_SUMM_GRAPHICAL_INDICATOR, row.MD_ENT_TYPE_UID, row.MD_PROP_TYPE_ENUM, row.MD_PROP_MAX_VALUES > 1, localeCulture);
				}
				if (!row.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull())
				{
					row.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = ParseGraphicalIndicatorFormula(row, parser, row.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR, row.MD_ENT_TYPE_UID, row.MD_PROP_TYPE_ENUM, row.MD_PROP_MAX_VALUES > 1, localeCulture);
				}
				if (_context.Error.HasErrors)
				{
					break;
				}
			}
		}
	}

	internal void LocalizeFormulaExpressions(CustomFieldDataSet cfds)
	{
		if (cfds == null)
		{
			return;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfds.CustomFields)
		{
			dictionary.Add(customField.MD_PROP_ID, customField.MD_PROP_NAME);
		}
		Dictionary<string, string>[] array = new Dictionary<string, string>[EntityLookup.Count];
		for (int i = 0; i < EntityLookup.Count; i++)
		{
			array[i] = new Dictionary<string, string>();
		}
		char listSeparator = _context.LocaleCulture.TextInfo.ListSeparator[0];
		BasicParseInfoProvider parseInfo = new BasicParseInfoProvider(new CultureInfo("en-us"));
		ExpressionParser parser = new ExpressionParser(new TranslationFormulaDataProvider(_context, useRegionalSettings: false), parseInfo);
		TextConverter textConverter = new TranslationFormulaDataProvider(_context).TextConverter;
		TextConverter textConverter2 = new TranslationFormulaDataProvider(_context, useRegionalSettings: false).TextConverter;
		foreach (CustomFieldDataSet.CustomFieldsRow customField2 in cfds.CustomFields)
		{
			try
			{
				if (!customField2.IsMD_PROP_FORMULANull())
				{
					customField2.MD_PROP_FORMULA = TranslateFormula(customField2.MD_PROP_FORMULA, parser, EntityLookup.IndexOf(customField2.MD_ENT_TYPE_UID));
					customField2.MD_PROP_FORMULA = ReplaceFieldReferences(customField2.MD_PROP_FORMULA, customField2.MD_ENT_TYPE_UID, dictionary, array);
				}
				if (!customField2.IsMD_PROP_GRAPHICAL_INDICATORNull())
				{
					customField2.MD_PROP_GRAPHICAL_INDICATOR = TranslateGI(customField2.MD_PROP_GRAPHICAL_INDICATOR, customField2.MD_PROP_TYPE_ENUM, customField2.MD_PROP_MAX_VALUES > 1, listSeparator);
					customField2.MD_PROP_GRAPHICAL_INDICATOR = ReplaceGIConstants(customField2.MD_PROP_GRAPHICAL_INDICATOR, customField2.MD_PROP_TYPE_ENUM, textConverter2, textConverter);
					customField2.MD_PROP_GRAPHICAL_INDICATOR = ReplaceFieldReferences(customField2.MD_PROP_GRAPHICAL_INDICATOR, customField2.MD_ENT_TYPE_UID, dictionary, array);
				}
				if (!customField2.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull())
				{
					customField2.MD_PROP_SUMM_GRAPHICAL_INDICATOR = TranslateGI(customField2.MD_PROP_SUMM_GRAPHICAL_INDICATOR, customField2.MD_PROP_TYPE_ENUM, customField2.MD_PROP_MAX_VALUES > 1, listSeparator);
					customField2.MD_PROP_SUMM_GRAPHICAL_INDICATOR = ReplaceGIConstants(customField2.MD_PROP_SUMM_GRAPHICAL_INDICATOR, customField2.MD_PROP_TYPE_ENUM, textConverter2, textConverter);
					customField2.MD_PROP_SUMM_GRAPHICAL_INDICATOR = ReplaceFieldReferences(customField2.MD_PROP_SUMM_GRAPHICAL_INDICATOR, customField2.MD_ENT_TYPE_UID, dictionary, array);
				}
				if (!customField2.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull())
				{
					customField2.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = TranslateGI(customField2.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR, customField2.MD_PROP_TYPE_ENUM, customField2.MD_PROP_MAX_VALUES > 1, listSeparator);
					customField2.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = ReplaceGIConstants(customField2.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR, customField2.MD_PROP_TYPE_ENUM, textConverter2, textConverter);
					customField2.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = ReplaceFieldReferences(customField2.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR, customField2.MD_ENT_TYPE_UID, dictionary, array);
				}
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(1647406386u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Graphical Indicator Parse Failed: {0}", ex);
				if (ex is GraphicalIndicatorParseException || ex is ParseException)
				{
					_context.Error.AddRowErrorTag(1647406385u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField2, PSErrorID.CustomFieldGraphicalIndicatorContainsErrors);
					return;
				}
				throw;
			}
		}
		cfds.AcceptChanges();
	}

	private static string TranslateGI(string formula, int fieldType, bool multiValued, char listSeparator)
	{
		switch (fieldType)
		{
		case 21:
			if (!multiValued)
			{
				return formula;
			}
			return formula.Replace(',', listSeparator);
		case 4:
		case 6:
		case 9:
		case 15:
			return formula.Replace(',', listSeparator);
		default:
			return formula;
		}
	}

	private string TranslateFormula(string formula, ExpressionParser parser, int entityId)
	{
		return parser.TranslateFormula(formula, parser, _context, entityId);
	}

	private string ReplaceGIConstants(string giFormula, int fieldType, TextConverter fromTextConv, TextConverter toTextConv)
	{
		if (string.IsNullOrEmpty(giFormula))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		int currentPosition = 0;
		try
		{
			do
			{
				Match(giFormula, "[[", ref currentPosition);
				string word = GetWord(giFormula, ref currentPosition, (char c) => c == '\t' || c == ']');
				switch (GetIndicatorOperatorType(word))
				{
				case GraphicalIndicatorOperatorType.ZeroArg:
				{
					if (currentPosition < giFormula.Length && giFormula[currentPosition] == ']')
					{
						Match(giFormula, "][", ref currentPosition);
					}
					else
					{
						Match(giFormula, "\t<All>\t\t][", ref currentPosition);
					}
					string word5 = GetWord(giFormula, ref currentPosition, (char c) => c == ']');
					Match(giFormula, "]]", ref currentPosition);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[[ANY][{0}]]", new object[1] { word5 });
					break;
				}
				case GraphicalIndicatorOperatorType.OneArg:
				{
					Match(giFormula, "\t", ref currentPosition);
					string word6 = GetWord(giFormula, ref currentPosition, (char c) => c == '\t');
					word6 = ConvertGIConstant(word6, fieldType, fromTextConv, toTextConv);
					Match(giFormula, "\t\t][", ref currentPosition);
					string word7 = GetWord(giFormula, ref currentPosition, (char c) => c == ']');
					Match(giFormula, "]]", ref currentPosition);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[[{0}\t{1}\t\t][{2}]]", new object[3] { word, word6, word7 });
					break;
				}
				case GraphicalIndicatorOperatorType.TwoArg:
				{
					Match(giFormula, "\t", ref currentPosition);
					string word2 = GetWord(giFormula, ref currentPosition, (char c) => c == _context.LocaleCulture.TextInfo.ListSeparator[0]);
					word2 = ConvertGIConstant(word2, fieldType, fromTextConv, toTextConv);
					Match(giFormula, _context.LocaleCulture.TextInfo.ListSeparator[0].ToString(), ref currentPosition);
					string word3 = GetWord(giFormula, ref currentPosition, (char c) => c == '\t');
					word3 = ConvertGIConstant(word3, fieldType, fromTextConv, toTextConv);
					Match(giFormula, "\t\t][", ref currentPosition);
					string word4 = GetWord(giFormula, ref currentPosition, (char c) => c == ']');
					Match(giFormula, "]]", ref currentPosition);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[[{0}\t{1}{2}{3}\t\t][{4}]]", word, word2, _context.LocaleCulture.TextInfo.ListSeparator[0], word3, word4);
					break;
				}
				}
			}
			while (currentPosition < giFormula.Length);
		}
		catch (ParseException ex)
		{
			_context.Error.SendTraceTag(1664117882u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Graphical Indicator contains errors and could not be parsed. {0}", giFormula);
			_context.Error.SendTraceTag(1664118064u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "{0}", ex);
			return PSResourceManager.PSI.GetString("CUSTFLD_ERROR_IN_REFERENCE", CultureInfo.GetCultureInfo(_context.DefaultLCID));
		}
		return stringBuilder.ToString();
	}

	private string ConvertGIConstant(string expression, int fieldType, TextConverter fromTextConv, TextConverter toTextConv)
	{
		if (!string.IsNullOrEmpty(expression) && expression[0] != '[')
		{
			switch (fieldType)
			{
			case 9:
			{
				if (fromTextConv.Number.TryParse(expression, out var result3))
				{
					result3 /= 100.0;
					return toTextConv.Cost.ToString(result3);
				}
				break;
			}
			case 6:
				if (expression.StartsWith("PT", StringComparison.Ordinal))
				{
					string[] array = expression.Substring(2).Split("HMS".ToCharArray());
					TimeSpan timeSpan = new TimeSpan(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
					bool valid = true;
					timeSpan = FormulaConvert.ToDuration(fromTextConv, timeSpan, alignToProjectResolution: true, ref valid);
					if (valid)
					{
						return toTextConv.Duration.ToString(timeSpan);
					}
				}
				break;
			case 4:
			case 27:
			case 57:
			{
				DateTime dateTime = DateTime.Parse(expression, fromTextConv.LocaleCulture);
				Microsoft.Office.Project.Conversion.Utilities.ConvertToDateTime(dateTime, out var result4, toTextConv.LocaleCulture);
				if (!result4.Equals(result4.Date))
				{
					return result4.ToString(toTextConv.DateFormat);
				}
				return result4.ToString(toTextConv.DateFormat.ShortDatePattern);
			}
			case 17:
			{
				if (fromTextConv.YesNo.TryParse(expression, out var result2))
				{
					return toTextConv.YesNo.ToString(result2);
				}
				break;
			}
			case 15:
			{
				if (fromTextConv.Number.TryParse(expression, out var result))
				{
					return toTextConv.Number.ToString(result);
				}
				break;
			}
			}
		}
		return expression;
	}

	private string ReplaceFieldReferences(string customFieldFormula, Guid entityUid, Dictionary<int, string> cfPidToFieldNameCache, Dictionary<string, string>[] intrinsicPidToFieldNameCache)
	{
		if (string.IsNullOrEmpty(customFieldFormula))
		{
			return customFieldFormula;
		}
		if (Guid.Empty == entityUid)
		{
			throw new ArgumentException("entityUid");
		}
		Regex regex = new Regex("(?<Pid>(MSPJ\\d+))", RegexOptions.Compiled);
		Match match = regex.Match(customFieldFormula);
		char quoteChar = ' ';
		int startPos = 0;
		while (match.Success)
		{
			if (ExpressionParser.IsInsideTextConstant(customFieldFormula, startPos, match.Index, ref quoteChar))
			{
				startPos = match.Index + 1;
				match = regex.Match(customFieldFormula, match.Index + 1);
				continue;
			}
			startPos = match.Index;
			int num = int.Parse(match.Groups["Pid"].Value.Substring(4), CultureInfo.InvariantCulture);
			Guid entityUid2 = entityUid;
			string text = string.Empty;
			bool flag = false;
			string value;
			if (P11FieldInfo.IsP11EnterpriseCustomField(num))
			{
				if (!cfPidToFieldNameCache.ContainsKey(num))
				{
					value = _context.Dal.Operational.CustomField.ReadEnterpriseCustomFieldByPropId(num, out var foundField);
					if (foundField)
					{
						cfPidToFieldNameCache.Add(num, value);
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				num = UnfilterFreeformFields(num);
				text = FindSqlFieldNameByPropId(num, ref entityUid2);
			}
			if (!flag && !string.IsNullOrEmpty(text))
			{
				int num2 = EntityLookup.IndexOf(entityUid2);
				if (!intrinsicPidToFieldNameCache[num2].ContainsKey(text))
				{
					value = _context.Dal.Operational.CustomField.ReadSqlColumnNameByPropId(text, entityUid2, _context.LCID, out var foundField2);
					if (!foundField2)
					{
						value = PSResourceManager.PSI.GetString("CUSTFLD_ERROR_IN_REFERENCE", CultureInfo.GetCultureInfo(_context.LCID));
					}
					intrinsicPidToFieldNameCache[num2].Add(text, value);
				}
				else
				{
					value = intrinsicPidToFieldNameCache[num2][text];
				}
			}
			else if (!cfPidToFieldNameCache.ContainsKey(num))
			{
				value = _context.Dal.Operational.CustomField.ReadEnterpriseCustomFieldByPropId(num, out var foundField3);
				if (!foundField3)
				{
					value = PSResourceManager.PSI.GetString("CUSTFLD_ERROR_IN_REFERENCE", CultureInfo.GetCultureInfo(_context.DefaultLCID));
				}
				cfPidToFieldNameCache.Add(num, value);
			}
			else
			{
				value = cfPidToFieldNameCache[num];
			}
			customFieldFormula = regex.Replace(customFieldFormula, value, 1, match.Index);
			startPos += value.Length;
			match = regex.Match(customFieldFormula, match.Index);
		}
		return customFieldFormula;
	}

	private static int UnfilterFreeformFields(int propId)
	{
		return propId switch
		{
			188744967 => 188744968, 
			188744966 => 188744964, 
			188744965 => 188744963, 
			_ => propId, 
		};
	}

	private string FindSqlFieldNameByPropId(int propId, ref Guid entityUid)
	{
		if (Guid.Empty == entityUid)
		{
			throw new ArgumentException("entityUid");
		}
		int num = EntityLookup.IndexOf(entityUid);
		if (-1 == num)
		{
			throw new EntityNotFoundException(propId.ToString(), entityUid);
		}
		int pid = propId;
		IWinProjProjectData winProjProjectData = WinProjProjectDataFactory.GetWinProjProjectData(new System.Version(14, 0));
		int num2 = WinProjProjectData.ConvertBaselineFreeformPidToScheduled(propId);
		if (num2 != -1)
		{
			propId = num2;
		}
		Property property = EntityCollection.Entities[num].GetProperty(propId);
		if (property != null)
		{
			if (!winProjProjectData.IsBaselineScheduledPidWithEstimateCounterpart(_context.Dal, pid))
			{
				return property.DatabaseColumnName;
			}
			return winProjProjectData.GetBaselineEstimateFromScheduledField(_context.Dal, property.DatabaseColumnName);
		}
		Guid guid = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);
		if (entityUid.Equals(guid))
		{
			property = EntityCollection.Entities.TaskEntity.GetProperty(propId);
			if (property != null)
			{
				entityUid = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);
				if (!winProjProjectData.IsBaselineScheduledPidWithEstimateCounterpart(_context.Dal, pid))
				{
					return property.DatabaseColumnName;
				}
				return winProjProjectData.GetBaselineEstimateFromScheduledField(_context.Dal, property.DatabaseColumnName);
			}
		}
		else
		{
			property = EntityCollection.Entities.ProjectEntity.GetProperty(propId);
			if (property != null)
			{
				entityUid = guid;
				return property.DatabaseColumnName;
			}
		}
		return string.Empty;
	}
}
