using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Schema;

[DesignerCategory("code")]
[HelpKeyword("vs.data.DataSet")]
[Serializable]
[ToolboxItem(true)]
[XmlRoot("ProjectUpdatesDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ProjectUpdatesDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectRowChangeEventHandler(object sender, ProjectRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskRowChangeEventHandler(object sender, TaskRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectResourceRowChangeEventHandler(object sender, ProjectResourceRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentRowChangeEventHandler(object sender, AssignmentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DependencyRowChangeEventHandler(object sender, DependencyRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EngagementsRowChangeEventHandler(object sender, EngagementsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectCustomFieldsRowChangeEventHandler(object sender, ProjectCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskCustomFieldsRowChangeEventHandler(object sender, TaskCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectResourceCustomFieldsRowChangeEventHandler(object sender, ProjectResourceCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentCustomFieldsRowChangeEventHandler(object sender, AssignmentCustomFieldsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_TYPE;

		private DataColumn columnPROJ_PROP_AUTHOR;

		private DataColumn columnCAL_UID;

		private DataColumn columnCAL_NAME;

		private DataColumn columnPROJ_PROP_CATEGORY;

		private DataColumn columnPROJ_PROP_COMPANY;

		private DataColumn columnPROJ_PROP_KEYWORDS;

		private DataColumn columnPROJ_PROP_MANAGER;

		private DataColumn columnPROJ_PROP_SUBJECT;

		private DataColumn columnPROJ_PROP_TITLE;

		private DataColumn columnPROJ_OPT_CALC_ACT_COSTS;

		private DataColumn columnPROJ_OPT_CRITICAL_SLACK_LIMIT;

		private DataColumn columnPROJ_OPT_CURRENCY_DIGITS;

		private DataColumn columnPROJ_OPT_CURRENCY_POSITION;

		private DataColumn columnPROJ_OPT_CURRENCY_SYMBOL;

		private DataColumn columnPROJ_OPT_CURRENCY_CODE;

		private DataColumn columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN;

		private DataColumn columnPROJ_NEW_TASKS_ARE_MANUAL;

		private DataColumn columnPROJ_INFO_CURRENT_DATE;

		private DataColumn columnPROJ_OPT_DEF_FINISH_TIME;

		private DataColumn columnPROJ_OPT_DEF_FIX_COST_ACCRUAL;

		private DataColumn columnPROJ_OPT_DEF_OVT_RATE;

		private DataColumn columnPROJ_OPT_DEF_STD_RATE;

		private DataColumn columnPROJ_OPT_DEF_START_TIME;

		private DataColumn columnPROJ_OPT_DEF_TASK_TYPE;

		private DataColumn columnWPROJ_TRACKING_METHOD;

		private DataColumn columnPROJ_OPT_DUR_ENTRY_FMT;

		private DataColumn columnPROJ_INFO_FINISH_DATE;

		private DataColumn columnPROJ_OPT_HONOR_CONSTRAINTS;

		private DataColumn columnPROJ_OPT_MULT_CRITICAL_PATHS;

		private DataColumn columnPROJ_INFO_SCHED_FROM;

		private DataColumn columnPROJ_OPT_SPLIT_IN_PROGRESS;

		private DataColumn columnPROJ_OPT_SPREAD_ACT_COSTS;

		private DataColumn columnPROJ_OPT_SPREAD_PCT_COMP;

		private DataColumn columnPROJ_INFO_START_DATE;

		private DataColumn columnPROJ_INFO_STATUS_DATE;

		private DataColumn columnPROJ_OPT_TASK_UPDATES_RES;

		private DataColumn columnPROJ_OPT_WORK_ENTRY_FMT;

		private DataColumn columnPROJ_OPT_NEW_TASK_EST;

		private DataColumn columnPROJ_PROTECTED_ACTUALS_SYNCH;

		private DataColumn columnProjectOptionDefaultOvertimeRateFormat;

		private DataColumn columnProjectOptionDefaultStandardRateFormat;

		private DataColumn columnPROJ_OPT_FY_START_MONTH;

		private DataColumn columnPROJ_OPT_FY_USE_START_YR;

		private DataColumn columnPROJ_OPT_MINUTES_PER_DAY;

		private DataColumn columnPROJ_OPT_MINUTES_PER_WEEK;

		private DataColumn columnPROJ_OPT_DAYS_PER_MONTH;

		private DataColumn columnPROJ_OPT_MOVE_ACTUAL_IF_LATER;

		private DataColumn columnPROJ_OPT_MOVE_ACTUAL_TO_STATUS;

		private DataColumn columnPROJ_OPT_MOVE_REMAINING_IF_EARLIER;

		private DataColumn columnPROJ_OPT_MOVE_REMAINING_TO_STATUS;

		private DataColumn columnPROJ_OPT_SHOW_EST_DUR;

		private DataColumn columnPROJ_OPT_WEEK_START_DAY;

		private DataColumn columnWPROJ_ISSUE_LIST_NAME;

		private DataColumn columnWPROJ_RISK_LIST_NAME;

		private DataColumn columnWPROJ_STS_SUBWEB_NAME;

		private DataColumn columnWSTS_SERVER_UID;

		private DataColumn columnProjectOwnerID;

		private DataColumn columnPROJ_CHECKOUTBY;

		private DataColumn columnPROJ_CHECKOUTDATE;

		private DataColumn columnPROJ_SESSION_UID;

		private DataColumn columnPROJ_SESSION_DESCRIPTION;

		private DataColumn columnPROJ_STALE_FLAGS;

		private DataColumn columnWPROJ_DESCRIPTION;

		private DataColumn columnWPROJ_LAST_PUB;

		private DataColumn columnPROJ_LAST_SAVED;

		private DataColumn columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_TYPEColumn => columnPROJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_AUTHORColumn => columnPROJ_PROP_AUTHOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UIDColumn => columnCAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_NAMEColumn => columnCAL_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_CATEGORYColumn => columnPROJ_PROP_CATEGORY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_COMPANYColumn => columnPROJ_PROP_COMPANY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_KEYWORDSColumn => columnPROJ_PROP_KEYWORDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_MANAGERColumn => columnPROJ_PROP_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_SUBJECTColumn => columnPROJ_PROP_SUBJECT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_TITLEColumn => columnPROJ_PROP_TITLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CALC_ACT_COSTSColumn => columnPROJ_OPT_CALC_ACT_COSTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CRITICAL_SLACK_LIMITColumn => columnPROJ_OPT_CRITICAL_SLACK_LIMIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_DIGITSColumn => columnPROJ_OPT_CURRENCY_DIGITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_POSITIONColumn => columnPROJ_OPT_CURRENCY_POSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_SYMBOLColumn => columnPROJ_OPT_CURRENCY_SYMBOL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_CODEColumn => columnPROJ_OPT_CURRENCY_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENColumn => columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NEW_TASKS_ARE_MANUALColumn => columnPROJ_NEW_TASKS_ARE_MANUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_CURRENT_DATEColumn => columnPROJ_INFO_CURRENT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_FINISH_TIMEColumn => columnPROJ_OPT_DEF_FINISH_TIME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_FIX_COST_ACCRUALColumn => columnPROJ_OPT_DEF_FIX_COST_ACCRUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_OVT_RATEColumn => columnPROJ_OPT_DEF_OVT_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_STD_RATEColumn => columnPROJ_OPT_DEF_STD_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_START_TIMEColumn => columnPROJ_OPT_DEF_START_TIME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_TASK_TYPEColumn => columnPROJ_OPT_DEF_TASK_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_TRACKING_METHODColumn => columnWPROJ_TRACKING_METHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DUR_ENTRY_FMTColumn => columnPROJ_OPT_DUR_ENTRY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_FINISH_DATEColumn => columnPROJ_INFO_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_HONOR_CONSTRAINTSColumn => columnPROJ_OPT_HONOR_CONSTRAINTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MULT_CRITICAL_PATHSColumn => columnPROJ_OPT_MULT_CRITICAL_PATHS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_SCHED_FROMColumn => columnPROJ_INFO_SCHED_FROM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_SPLIT_IN_PROGRESSColumn => columnPROJ_OPT_SPLIT_IN_PROGRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_SPREAD_ACT_COSTSColumn => columnPROJ_OPT_SPREAD_ACT_COSTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_SPREAD_PCT_COMPColumn => columnPROJ_OPT_SPREAD_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_START_DATEColumn => columnPROJ_INFO_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_STATUS_DATEColumn => columnPROJ_INFO_STATUS_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_TASK_UPDATES_RESColumn => columnPROJ_OPT_TASK_UPDATES_RES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_WORK_ENTRY_FMTColumn => columnPROJ_OPT_WORK_ENTRY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_NEW_TASK_ESTColumn => columnPROJ_OPT_NEW_TASK_EST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROTECTED_ACTUALS_SYNCHColumn => columnPROJ_PROTECTED_ACTUALS_SYNCH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectOptionDefaultOvertimeRateFormatColumn => columnProjectOptionDefaultOvertimeRateFormat;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectOptionDefaultStandardRateFormatColumn => columnProjectOptionDefaultStandardRateFormat;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_FY_START_MONTHColumn => columnPROJ_OPT_FY_START_MONTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_FY_USE_START_YRColumn => columnPROJ_OPT_FY_USE_START_YR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MINUTES_PER_DAYColumn => columnPROJ_OPT_MINUTES_PER_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MINUTES_PER_WEEKColumn => columnPROJ_OPT_MINUTES_PER_WEEK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DAYS_PER_MONTHColumn => columnPROJ_OPT_DAYS_PER_MONTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MOVE_ACTUAL_IF_LATERColumn => columnPROJ_OPT_MOVE_ACTUAL_IF_LATER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MOVE_ACTUAL_TO_STATUSColumn => columnPROJ_OPT_MOVE_ACTUAL_TO_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MOVE_REMAINING_IF_EARLIERColumn => columnPROJ_OPT_MOVE_REMAINING_IF_EARLIER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MOVE_REMAINING_TO_STATUSColumn => columnPROJ_OPT_MOVE_REMAINING_TO_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_SHOW_EST_DURColumn => columnPROJ_OPT_SHOW_EST_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_WEEK_START_DAYColumn => columnPROJ_OPT_WEEK_START_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_ISSUE_LIST_NAMEColumn => columnWPROJ_ISSUE_LIST_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_RISK_LIST_NAMEColumn => columnWPROJ_RISK_LIST_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_STS_SUBWEB_NAMEColumn => columnWPROJ_STS_SUBWEB_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_SERVER_UIDColumn => columnWSTS_SERVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectOwnerIDColumn => columnProjectOwnerID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_CHECKOUTBYColumn => columnPROJ_CHECKOUTBY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_CHECKOUTDATEColumn => columnPROJ_CHECKOUTDATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_SESSION_UIDColumn => columnPROJ_SESSION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_SESSION_DESCRIPTIONColumn => columnPROJ_SESSION_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_STALE_FLAGSColumn => columnPROJ_STALE_FLAGS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_DESCRIPTIONColumn => columnWPROJ_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_LAST_PUBColumn => columnWPROJ_LAST_PUB;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_LAST_SAVEDColumn => columnPROJ_LAST_SAVED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow this[int index] => (ProjectRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectRowChangeEventHandler ProjectRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectRowChangeEventHandler ProjectRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectRowChangeEventHandler ProjectRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectRowChangeEventHandler ProjectRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataTable()
		{
			base.TableName = "Project";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected ProjectDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectRow(ProjectRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow AddProjectRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid PROJ_UID, string PROJ_NAME, int PROJ_TYPE, string PROJ_PROP_AUTHOR, Guid CAL_UID, string CAL_NAME, string PROJ_PROP_CATEGORY, string PROJ_PROP_COMPANY, string PROJ_PROP_KEYWORDS, string PROJ_PROP_MANAGER, string PROJ_PROP_SUBJECT, string PROJ_PROP_TITLE, bool PROJ_OPT_CALC_ACT_COSTS, int PROJ_OPT_CRITICAL_SLACK_LIMIT, int PROJ_OPT_CURRENCY_DIGITS, int PROJ_OPT_CURRENCY_POSITION, string PROJ_OPT_CURRENCY_SYMBOL, string PROJ_OPT_CURRENCY_CODE, bool PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN, bool PROJ_NEW_TASKS_ARE_MANUAL, DateTime PROJ_INFO_CURRENT_DATE, DateTime PROJ_OPT_DEF_FINISH_TIME, int PROJ_OPT_DEF_FIX_COST_ACCRUAL, double PROJ_OPT_DEF_OVT_RATE, double PROJ_OPT_DEF_STD_RATE, DateTime PROJ_OPT_DEF_START_TIME, int PROJ_OPT_DEF_TASK_TYPE, int WPROJ_TRACKING_METHOD, int PROJ_OPT_DUR_ENTRY_FMT, DateTime PROJ_INFO_FINISH_DATE, bool PROJ_OPT_HONOR_CONSTRAINTS, bool PROJ_OPT_MULT_CRITICAL_PATHS, bool PROJ_INFO_SCHED_FROM, bool PROJ_OPT_SPLIT_IN_PROGRESS, bool PROJ_OPT_SPREAD_ACT_COSTS, bool PROJ_OPT_SPREAD_PCT_COMP, DateTime PROJ_INFO_START_DATE, DateTime PROJ_INFO_STATUS_DATE, bool PROJ_OPT_TASK_UPDATES_RES, int PROJ_OPT_WORK_ENTRY_FMT, bool PROJ_OPT_NEW_TASK_EST, bool PROJ_PROTECTED_ACTUALS_SYNCH, short ProjectOptionDefaultOvertimeRateFormat, short ProjectOptionDefaultStandardRateFormat, short PROJ_OPT_FY_START_MONTH, bool PROJ_OPT_FY_USE_START_YR, int PROJ_OPT_MINUTES_PER_DAY, int PROJ_OPT_MINUTES_PER_WEEK, short PROJ_OPT_DAYS_PER_MONTH, bool PROJ_OPT_MOVE_ACTUAL_IF_LATER, bool PROJ_OPT_MOVE_ACTUAL_TO_STATUS, bool PROJ_OPT_MOVE_REMAINING_IF_EARLIER, bool PROJ_OPT_MOVE_REMAINING_TO_STATUS, bool PROJ_OPT_SHOW_EST_DUR, short PROJ_OPT_WEEK_START_DAY, Guid WPROJ_ISSUE_LIST_NAME, Guid WPROJ_RISK_LIST_NAME, string WPROJ_STS_SUBWEB_NAME, Guid WSTS_SERVER_UID, Guid ProjectOwnerID, Guid PROJ_CHECKOUTBY, DateTime PROJ_CHECKOUTDATE, Guid PROJ_SESSION_UID, string PROJ_SESSION_DESCRIPTION, int PROJ_STALE_FLAGS, string WPROJ_DESCRIPTION, DateTime WPROJ_LAST_PUB, DateTime PROJ_LAST_SAVED, DateTime CREATED_DATE)
		{
			ProjectRow projectRow = (ProjectRow)NewRow();
			object[] itemArray = new object[71]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, PROJ_UID, PROJ_NAME, PROJ_TYPE, PROJ_PROP_AUTHOR, CAL_UID, CAL_NAME, PROJ_PROP_CATEGORY, PROJ_PROP_COMPANY,
				PROJ_PROP_KEYWORDS, PROJ_PROP_MANAGER, PROJ_PROP_SUBJECT, PROJ_PROP_TITLE, PROJ_OPT_CALC_ACT_COSTS, PROJ_OPT_CRITICAL_SLACK_LIMIT, PROJ_OPT_CURRENCY_DIGITS, PROJ_OPT_CURRENCY_POSITION, PROJ_OPT_CURRENCY_SYMBOL, PROJ_OPT_CURRENCY_CODE,
				PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN, PROJ_NEW_TASKS_ARE_MANUAL, PROJ_INFO_CURRENT_DATE, PROJ_OPT_DEF_FINISH_TIME, PROJ_OPT_DEF_FIX_COST_ACCRUAL, PROJ_OPT_DEF_OVT_RATE, PROJ_OPT_DEF_STD_RATE, PROJ_OPT_DEF_START_TIME, PROJ_OPT_DEF_TASK_TYPE, WPROJ_TRACKING_METHOD,
				PROJ_OPT_DUR_ENTRY_FMT, PROJ_INFO_FINISH_DATE, PROJ_OPT_HONOR_CONSTRAINTS, PROJ_OPT_MULT_CRITICAL_PATHS, PROJ_INFO_SCHED_FROM, PROJ_OPT_SPLIT_IN_PROGRESS, PROJ_OPT_SPREAD_ACT_COSTS, PROJ_OPT_SPREAD_PCT_COMP, PROJ_INFO_START_DATE, PROJ_INFO_STATUS_DATE,
				PROJ_OPT_TASK_UPDATES_RES, PROJ_OPT_WORK_ENTRY_FMT, PROJ_OPT_NEW_TASK_EST, PROJ_PROTECTED_ACTUALS_SYNCH, ProjectOptionDefaultOvertimeRateFormat, ProjectOptionDefaultStandardRateFormat, PROJ_OPT_FY_START_MONTH, PROJ_OPT_FY_USE_START_YR, PROJ_OPT_MINUTES_PER_DAY, PROJ_OPT_MINUTES_PER_WEEK,
				PROJ_OPT_DAYS_PER_MONTH, PROJ_OPT_MOVE_ACTUAL_IF_LATER, PROJ_OPT_MOVE_ACTUAL_TO_STATUS, PROJ_OPT_MOVE_REMAINING_IF_EARLIER, PROJ_OPT_MOVE_REMAINING_TO_STATUS, PROJ_OPT_SHOW_EST_DUR, PROJ_OPT_WEEK_START_DAY, WPROJ_ISSUE_LIST_NAME, WPROJ_RISK_LIST_NAME, WPROJ_STS_SUBWEB_NAME,
				WSTS_SERVER_UID, ProjectOwnerID, PROJ_CHECKOUTBY, PROJ_CHECKOUTDATE, PROJ_SESSION_UID, PROJ_SESSION_DESCRIPTION, PROJ_STALE_FLAGS, WPROJ_DESCRIPTION, WPROJ_LAST_PUB, PROJ_LAST_SAVED,
				CREATED_DATE
			};
			projectRow.ItemArray = itemArray;
			base.Rows.Add(projectRow);
			return projectRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			ProjectDataTable projectDataTable = (ProjectDataTable)base.Clone();
			projectDataTable.InitVars();
			return projectDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_TYPE = base.Columns["PROJ_TYPE"];
			columnPROJ_PROP_AUTHOR = base.Columns["PROJ_PROP_AUTHOR"];
			columnCAL_UID = base.Columns["CAL_UID"];
			columnCAL_NAME = base.Columns["CAL_NAME"];
			columnPROJ_PROP_CATEGORY = base.Columns["PROJ_PROP_CATEGORY"];
			columnPROJ_PROP_COMPANY = base.Columns["PROJ_PROP_COMPANY"];
			columnPROJ_PROP_KEYWORDS = base.Columns["PROJ_PROP_KEYWORDS"];
			columnPROJ_PROP_MANAGER = base.Columns["PROJ_PROP_MANAGER"];
			columnPROJ_PROP_SUBJECT = base.Columns["PROJ_PROP_SUBJECT"];
			columnPROJ_PROP_TITLE = base.Columns["PROJ_PROP_TITLE"];
			columnPROJ_OPT_CALC_ACT_COSTS = base.Columns["PROJ_OPT_CALC_ACT_COSTS"];
			columnPROJ_OPT_CRITICAL_SLACK_LIMIT = base.Columns["PROJ_OPT_CRITICAL_SLACK_LIMIT"];
			columnPROJ_OPT_CURRENCY_DIGITS = base.Columns["PROJ_OPT_CURRENCY_DIGITS"];
			columnPROJ_OPT_CURRENCY_POSITION = base.Columns["PROJ_OPT_CURRENCY_POSITION"];
			columnPROJ_OPT_CURRENCY_SYMBOL = base.Columns["PROJ_OPT_CURRENCY_SYMBOL"];
			columnPROJ_OPT_CURRENCY_CODE = base.Columns["PROJ_OPT_CURRENCY_CODE"];
			columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN = base.Columns["PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN"];
			columnPROJ_NEW_TASKS_ARE_MANUAL = base.Columns["PROJ_NEW_TASKS_ARE_MANUAL"];
			columnPROJ_INFO_CURRENT_DATE = base.Columns["PROJ_INFO_CURRENT_DATE"];
			columnPROJ_OPT_DEF_FINISH_TIME = base.Columns["PROJ_OPT_DEF_FINISH_TIME"];
			columnPROJ_OPT_DEF_FIX_COST_ACCRUAL = base.Columns["PROJ_OPT_DEF_FIX_COST_ACCRUAL"];
			columnPROJ_OPT_DEF_OVT_RATE = base.Columns["PROJ_OPT_DEF_OVT_RATE"];
			columnPROJ_OPT_DEF_STD_RATE = base.Columns["PROJ_OPT_DEF_STD_RATE"];
			columnPROJ_OPT_DEF_START_TIME = base.Columns["PROJ_OPT_DEF_START_TIME"];
			columnPROJ_OPT_DEF_TASK_TYPE = base.Columns["PROJ_OPT_DEF_TASK_TYPE"];
			columnWPROJ_TRACKING_METHOD = base.Columns["WPROJ_TRACKING_METHOD"];
			columnPROJ_OPT_DUR_ENTRY_FMT = base.Columns["PROJ_OPT_DUR_ENTRY_FMT"];
			columnPROJ_INFO_FINISH_DATE = base.Columns["PROJ_INFO_FINISH_DATE"];
			columnPROJ_OPT_HONOR_CONSTRAINTS = base.Columns["PROJ_OPT_HONOR_CONSTRAINTS"];
			columnPROJ_OPT_MULT_CRITICAL_PATHS = base.Columns["PROJ_OPT_MULT_CRITICAL_PATHS"];
			columnPROJ_INFO_SCHED_FROM = base.Columns["PROJ_INFO_SCHED_FROM"];
			columnPROJ_OPT_SPLIT_IN_PROGRESS = base.Columns["PROJ_OPT_SPLIT_IN_PROGRESS"];
			columnPROJ_OPT_SPREAD_ACT_COSTS = base.Columns["PROJ_OPT_SPREAD_ACT_COSTS"];
			columnPROJ_OPT_SPREAD_PCT_COMP = base.Columns["PROJ_OPT_SPREAD_PCT_COMP"];
			columnPROJ_INFO_START_DATE = base.Columns["PROJ_INFO_START_DATE"];
			columnPROJ_INFO_STATUS_DATE = base.Columns["PROJ_INFO_STATUS_DATE"];
			columnPROJ_OPT_TASK_UPDATES_RES = base.Columns["PROJ_OPT_TASK_UPDATES_RES"];
			columnPROJ_OPT_WORK_ENTRY_FMT = base.Columns["PROJ_OPT_WORK_ENTRY_FMT"];
			columnPROJ_OPT_NEW_TASK_EST = base.Columns["PROJ_OPT_NEW_TASK_EST"];
			columnPROJ_PROTECTED_ACTUALS_SYNCH = base.Columns["PROJ_PROTECTED_ACTUALS_SYNCH"];
			columnProjectOptionDefaultOvertimeRateFormat = base.Columns["ProjectOptionDefaultOvertimeRateFormat"];
			columnProjectOptionDefaultStandardRateFormat = base.Columns["ProjectOptionDefaultStandardRateFormat"];
			columnPROJ_OPT_FY_START_MONTH = base.Columns["PROJ_OPT_FY_START_MONTH"];
			columnPROJ_OPT_FY_USE_START_YR = base.Columns["PROJ_OPT_FY_USE_START_YR"];
			columnPROJ_OPT_MINUTES_PER_DAY = base.Columns["PROJ_OPT_MINUTES_PER_DAY"];
			columnPROJ_OPT_MINUTES_PER_WEEK = base.Columns["PROJ_OPT_MINUTES_PER_WEEK"];
			columnPROJ_OPT_DAYS_PER_MONTH = base.Columns["PROJ_OPT_DAYS_PER_MONTH"];
			columnPROJ_OPT_MOVE_ACTUAL_IF_LATER = base.Columns["PROJ_OPT_MOVE_ACTUAL_IF_LATER"];
			columnPROJ_OPT_MOVE_ACTUAL_TO_STATUS = base.Columns["PROJ_OPT_MOVE_ACTUAL_TO_STATUS"];
			columnPROJ_OPT_MOVE_REMAINING_IF_EARLIER = base.Columns["PROJ_OPT_MOVE_REMAINING_IF_EARLIER"];
			columnPROJ_OPT_MOVE_REMAINING_TO_STATUS = base.Columns["PROJ_OPT_MOVE_REMAINING_TO_STATUS"];
			columnPROJ_OPT_SHOW_EST_DUR = base.Columns["PROJ_OPT_SHOW_EST_DUR"];
			columnPROJ_OPT_WEEK_START_DAY = base.Columns["PROJ_OPT_WEEK_START_DAY"];
			columnWPROJ_ISSUE_LIST_NAME = base.Columns["WPROJ_ISSUE_LIST_NAME"];
			columnWPROJ_RISK_LIST_NAME = base.Columns["WPROJ_RISK_LIST_NAME"];
			columnWPROJ_STS_SUBWEB_NAME = base.Columns["WPROJ_STS_SUBWEB_NAME"];
			columnWSTS_SERVER_UID = base.Columns["WSTS_SERVER_UID"];
			columnProjectOwnerID = base.Columns["ProjectOwnerID"];
			columnPROJ_CHECKOUTBY = base.Columns["PROJ_CHECKOUTBY"];
			columnPROJ_CHECKOUTDATE = base.Columns["PROJ_CHECKOUTDATE"];
			columnPROJ_SESSION_UID = base.Columns["PROJ_SESSION_UID"];
			columnPROJ_SESSION_DESCRIPTION = base.Columns["PROJ_SESSION_DESCRIPTION"];
			columnPROJ_STALE_FLAGS = base.Columns["PROJ_STALE_FLAGS"];
			columnWPROJ_DESCRIPTION = base.Columns["WPROJ_DESCRIPTION"];
			columnWPROJ_LAST_PUB = base.Columns["WPROJ_LAST_PUB"];
			columnPROJ_LAST_SAVED = base.Columns["PROJ_LAST_SAVED"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_TYPE = new DataColumn("PROJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TYPE);
			columnPROJ_PROP_AUTHOR = new DataColumn("PROJ_PROP_AUTHOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_AUTHOR);
			columnCAL_UID = new DataColumn("CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID);
			columnCAL_NAME = new DataColumn("CAL_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCAL_NAME);
			columnPROJ_PROP_CATEGORY = new DataColumn("PROJ_PROP_CATEGORY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_CATEGORY);
			columnPROJ_PROP_COMPANY = new DataColumn("PROJ_PROP_COMPANY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_COMPANY);
			columnPROJ_PROP_KEYWORDS = new DataColumn("PROJ_PROP_KEYWORDS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_KEYWORDS);
			columnPROJ_PROP_MANAGER = new DataColumn("PROJ_PROP_MANAGER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_MANAGER);
			columnPROJ_PROP_SUBJECT = new DataColumn("PROJ_PROP_SUBJECT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_SUBJECT);
			columnPROJ_PROP_TITLE = new DataColumn("PROJ_PROP_TITLE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_TITLE);
			columnPROJ_OPT_CALC_ACT_COSTS = new DataColumn("PROJ_OPT_CALC_ACT_COSTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CALC_ACT_COSTS);
			columnPROJ_OPT_CRITICAL_SLACK_LIMIT = new DataColumn("PROJ_OPT_CRITICAL_SLACK_LIMIT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CRITICAL_SLACK_LIMIT);
			columnPROJ_OPT_CURRENCY_DIGITS = new DataColumn("PROJ_OPT_CURRENCY_DIGITS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_DIGITS);
			columnPROJ_OPT_CURRENCY_POSITION = new DataColumn("PROJ_OPT_CURRENCY_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_POSITION);
			columnPROJ_OPT_CURRENCY_SYMBOL = new DataColumn("PROJ_OPT_CURRENCY_SYMBOL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_SYMBOL);
			columnPROJ_OPT_CURRENCY_CODE = new DataColumn("PROJ_OPT_CURRENCY_CODE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_CODE);
			columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN = new DataColumn("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN);
			columnPROJ_NEW_TASKS_ARE_MANUAL = new DataColumn("PROJ_NEW_TASKS_ARE_MANUAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NEW_TASKS_ARE_MANUAL);
			columnPROJ_INFO_CURRENT_DATE = new DataColumn("PROJ_INFO_CURRENT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_CURRENT_DATE);
			columnPROJ_OPT_DEF_FINISH_TIME = new DataColumn("PROJ_OPT_DEF_FINISH_TIME", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_FINISH_TIME);
			columnPROJ_OPT_DEF_FIX_COST_ACCRUAL = new DataColumn("PROJ_OPT_DEF_FIX_COST_ACCRUAL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_FIX_COST_ACCRUAL);
			columnPROJ_OPT_DEF_OVT_RATE = new DataColumn("PROJ_OPT_DEF_OVT_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_OVT_RATE);
			columnPROJ_OPT_DEF_STD_RATE = new DataColumn("PROJ_OPT_DEF_STD_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_STD_RATE);
			columnPROJ_OPT_DEF_START_TIME = new DataColumn("PROJ_OPT_DEF_START_TIME", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_START_TIME);
			columnPROJ_OPT_DEF_TASK_TYPE = new DataColumn("PROJ_OPT_DEF_TASK_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_TASK_TYPE);
			columnWPROJ_TRACKING_METHOD = new DataColumn("WPROJ_TRACKING_METHOD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_TRACKING_METHOD);
			columnPROJ_OPT_DUR_ENTRY_FMT = new DataColumn("PROJ_OPT_DUR_ENTRY_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DUR_ENTRY_FMT);
			columnPROJ_INFO_FINISH_DATE = new DataColumn("PROJ_INFO_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_FINISH_DATE);
			columnPROJ_OPT_HONOR_CONSTRAINTS = new DataColumn("PROJ_OPT_HONOR_CONSTRAINTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_HONOR_CONSTRAINTS);
			columnPROJ_OPT_MULT_CRITICAL_PATHS = new DataColumn("PROJ_OPT_MULT_CRITICAL_PATHS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MULT_CRITICAL_PATHS);
			columnPROJ_INFO_SCHED_FROM = new DataColumn("PROJ_INFO_SCHED_FROM", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_SCHED_FROM);
			columnPROJ_OPT_SPLIT_IN_PROGRESS = new DataColumn("PROJ_OPT_SPLIT_IN_PROGRESS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_SPLIT_IN_PROGRESS);
			columnPROJ_OPT_SPREAD_ACT_COSTS = new DataColumn("PROJ_OPT_SPREAD_ACT_COSTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_SPREAD_ACT_COSTS);
			columnPROJ_OPT_SPREAD_PCT_COMP = new DataColumn("PROJ_OPT_SPREAD_PCT_COMP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_SPREAD_PCT_COMP);
			columnPROJ_INFO_START_DATE = new DataColumn("PROJ_INFO_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_START_DATE);
			columnPROJ_INFO_STATUS_DATE = new DataColumn("PROJ_INFO_STATUS_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_STATUS_DATE);
			columnPROJ_OPT_TASK_UPDATES_RES = new DataColumn("PROJ_OPT_TASK_UPDATES_RES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_TASK_UPDATES_RES);
			columnPROJ_OPT_WORK_ENTRY_FMT = new DataColumn("PROJ_OPT_WORK_ENTRY_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_WORK_ENTRY_FMT);
			columnPROJ_OPT_NEW_TASK_EST = new DataColumn("PROJ_OPT_NEW_TASK_EST", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_NEW_TASK_EST);
			columnPROJ_PROTECTED_ACTUALS_SYNCH = new DataColumn("PROJ_PROTECTED_ACTUALS_SYNCH", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROTECTED_ACTUALS_SYNCH);
			columnProjectOptionDefaultOvertimeRateFormat = new DataColumn("ProjectOptionDefaultOvertimeRateFormat", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnProjectOptionDefaultOvertimeRateFormat);
			columnProjectOptionDefaultStandardRateFormat = new DataColumn("ProjectOptionDefaultStandardRateFormat", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnProjectOptionDefaultStandardRateFormat);
			columnPROJ_OPT_FY_START_MONTH = new DataColumn("PROJ_OPT_FY_START_MONTH", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_FY_START_MONTH);
			columnPROJ_OPT_FY_USE_START_YR = new DataColumn("PROJ_OPT_FY_USE_START_YR", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_FY_USE_START_YR);
			columnPROJ_OPT_MINUTES_PER_DAY = new DataColumn("PROJ_OPT_MINUTES_PER_DAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MINUTES_PER_DAY);
			columnPROJ_OPT_MINUTES_PER_WEEK = new DataColumn("PROJ_OPT_MINUTES_PER_WEEK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MINUTES_PER_WEEK);
			columnPROJ_OPT_DAYS_PER_MONTH = new DataColumn("PROJ_OPT_DAYS_PER_MONTH", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DAYS_PER_MONTH);
			columnPROJ_OPT_MOVE_ACTUAL_IF_LATER = new DataColumn("PROJ_OPT_MOVE_ACTUAL_IF_LATER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MOVE_ACTUAL_IF_LATER);
			columnPROJ_OPT_MOVE_ACTUAL_TO_STATUS = new DataColumn("PROJ_OPT_MOVE_ACTUAL_TO_STATUS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MOVE_ACTUAL_TO_STATUS);
			columnPROJ_OPT_MOVE_REMAINING_IF_EARLIER = new DataColumn("PROJ_OPT_MOVE_REMAINING_IF_EARLIER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MOVE_REMAINING_IF_EARLIER);
			columnPROJ_OPT_MOVE_REMAINING_TO_STATUS = new DataColumn("PROJ_OPT_MOVE_REMAINING_TO_STATUS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MOVE_REMAINING_TO_STATUS);
			columnPROJ_OPT_SHOW_EST_DUR = new DataColumn("PROJ_OPT_SHOW_EST_DUR", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_SHOW_EST_DUR);
			columnPROJ_OPT_WEEK_START_DAY = new DataColumn("PROJ_OPT_WEEK_START_DAY", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_WEEK_START_DAY);
			columnWPROJ_ISSUE_LIST_NAME = new DataColumn("WPROJ_ISSUE_LIST_NAME", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_ISSUE_LIST_NAME);
			columnWPROJ_RISK_LIST_NAME = new DataColumn("WPROJ_RISK_LIST_NAME", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_RISK_LIST_NAME);
			columnWPROJ_STS_SUBWEB_NAME = new DataColumn("WPROJ_STS_SUBWEB_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_STS_SUBWEB_NAME);
			columnWSTS_SERVER_UID = new DataColumn("WSTS_SERVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSTS_SERVER_UID);
			columnProjectOwnerID = new DataColumn("ProjectOwnerID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectOwnerID);
			columnPROJ_CHECKOUTBY = new DataColumn("PROJ_CHECKOUTBY", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_CHECKOUTBY);
			columnPROJ_CHECKOUTDATE = new DataColumn("PROJ_CHECKOUTDATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_CHECKOUTDATE);
			columnPROJ_SESSION_UID = new DataColumn("PROJ_SESSION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_SESSION_UID);
			columnPROJ_SESSION_DESCRIPTION = new DataColumn("PROJ_SESSION_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_SESSION_DESCRIPTION);
			columnPROJ_STALE_FLAGS = new DataColumn("PROJ_STALE_FLAGS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_STALE_FLAGS);
			columnWPROJ_DESCRIPTION = new DataColumn("WPROJ_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_DESCRIPTION);
			columnWPROJ_LAST_PUB = new DataColumn("WPROJ_LAST_PUB", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_LAST_PUB);
			columnPROJ_LAST_SAVED = new DataColumn("PROJ_LAST_SAVED", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_LAST_SAVED);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnCAL_NAME.ReadOnly = true;
			columnPROJ_OPT_DEF_FINISH_TIME.ReadOnly = true;
			columnPROJ_OPT_DEF_START_TIME.ReadOnly = true;
			columnProjectOptionDefaultOvertimeRateFormat.ReadOnly = true;
			columnProjectOptionDefaultStandardRateFormat.ReadOnly = true;
			columnWPROJ_ISSUE_LIST_NAME.ReadOnly = true;
			columnWPROJ_RISK_LIST_NAME.ReadOnly = true;
			columnWPROJ_STS_SUBWEB_NAME.ReadOnly = true;
			columnWSTS_SERVER_UID.ReadOnly = true;
			columnPROJ_CHECKOUTBY.ReadOnly = true;
			columnPROJ_CHECKOUTDATE.ReadOnly = true;
			columnPROJ_SESSION_UID.ReadOnly = true;
			columnPROJ_SESSION_DESCRIPTION.ReadOnly = true;
			columnPROJ_STALE_FLAGS.ReadOnly = true;
			columnWPROJ_LAST_PUB.ReadOnly = true;
			columnPROJ_LAST_SAVED.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow NewProjectRow()
		{
			return (ProjectRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectRowChanged != null)
			{
				this.ProjectRowChanged(this, new ProjectRowChangeEvent((ProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectRowChanging != null)
			{
				this.ProjectRowChanging(this, new ProjectRowChangeEvent((ProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectRowDeleted != null)
			{
				this.ProjectRowDeleted(this, new ProjectRowChangeEvent((ProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectRowDeleting != null)
			{
				this.ProjectRowDeleting(this, new ProjectRowChangeEvent((ProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectRow(ProjectRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TaskDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnTASK_PARENT_UID;

		private DataColumn columnTASK_NAME;

		private DataColumn columnTASK_ID;

		private DataColumn columnTASK_OPTINDX;

		private DataColumn columnTASK_IS_MILESTONE;

		private DataColumn columnTASK_IS_SUMMARY;

		private DataColumn columnTASK_IS_MARKED;

		private DataColumn columnTASK_IGNORES_RES_CAL;

		private DataColumn columnTASK_IS_EFFORT_DRIVEN;

		private DataColumn columnTASK_IS_CRITICAL;

		private DataColumn columnTASK_IS_EXTERNAL;

		private DataColumn columnTASK_IS_FROM_FINISH_SUBPROJ;

		private DataColumn columnTASK_IS_OVERALLOCATED;

		private DataColumn columnTASK_IS_RECURRING;

		private DataColumn columnTASK_IS_RECURRING_SUMMARY;

		private DataColumn columnTASK_IS_SUBPROJ;

		private DataColumn columnTASK_IS_READONLY_SUBPROJ;

		private DataColumn columnTASK_LOCKDOWN_BY_MANAGER;

		private DataColumn columnTASK_LEVELING_DELAY;

		private DataColumn columnTASK_LEVELING_DELAY_FMT;

		private DataColumn columnTASK_LEVELING_CAN_SPLIT;

		private DataColumn columnTASK_LEVELING_ADJUSTS_ASSN;

		private DataColumn columnTASK_DUR_IS_EST;

		private DataColumn columnTASK_SCHED_DUR;

		private DataColumn columnTASK_SCHED_DUR_FMT;

		private DataColumn columnTASK_DUR_VAR;

		private DataColumn columnTASK_EAC;

		private DataColumn columnTASK_VAC;

		private DataColumn columnTASK_ACT_DUR;

		private DataColumn columnTASK_REM_DUR;

		private DataColumn columnTASK_CONSTRAINT_TYPE;

		private DataColumn columnTASK_CONSTRAINT_DATE;

		private DataColumn columnTASK_ACT_START;

		private DataColumn columnTASK_ACT_FINISH;

		private DataColumn columnTASK_PRIORITY;

		private DataColumn columnTASK_PCT_COMP;

		private DataColumn columnTASK_PCT_WORK_COMP;

		private DataColumn columnTASK_TYPE;

		private DataColumn columnTASK_FIXED_COST_ACCRUAL;

		private DataColumn columnTASK_DEADLINE;

		private DataColumn columnTASK_WORK;

		private DataColumn columnTASK_OVT_WORK;

		private DataColumn columnTASK_REG_WORK;

		private DataColumn columnTASK_ACT_WORK;

		private DataColumn columnTASK_ACT_OVT_WORK;

		private DataColumn columnTASK_REM_WORK;

		private DataColumn columnTASK_REM_OVT_WORK;

		private DataColumn columnTASK_COST;

		private DataColumn columnTASK_OVT_COST;

		private DataColumn columnTASK_FIXED_COST;

		private DataColumn columnTASK_ACT_COST;

		private DataColumn columnTASK_ACT_OVT_COST;

		private DataColumn columnTASK_REM_COST;

		private DataColumn columnTASK_REM_OVT_COST;

		private DataColumn columnTASK_PHY_PCT_COMP;

		private DataColumn columnTASK_EVMETHOD;

		private DataColumn columnTASK_OUTLINE_LEVEL;

		private DataColumn columnTASK_OUTLINE_NUM;

		private DataColumn columnTASK_CAL_UID;

		private DataColumn columnTASK_SCHED_START;

		private DataColumn columnTASK_START_VAR;

		private DataColumn columnTASK_SCHED_FINISH;

		private DataColumn columnTASK_FINISH_VAR;

		private DataColumn columnTASK_RESUME_DATE;

		private DataColumn columnTASK_COMPLETE_THROUGH;

		private DataColumn columnTASK_STOP_DATE;

		private DataColumn columnTASK_PRELEVELED_START;

		private DataColumn columnTASK_PRELEVELED_FINISH;

		private DataColumn columnTASK_EARLY_START;

		private DataColumn columnTASK_EARLY_FINISH;

		private DataColumn columnTASK_LATE_START;

		private DataColumn columnTASK_LATE_FINISH;

		private DataColumn columnTB_START;

		private DataColumn columnTB_FINISH;

		private DataColumn columnTB_COST;

		private DataColumn columnTB_WORK;

		private DataColumn columnTB_DUR;

		private DataColumn columnTB_DUR_FMT;

		private DataColumn columnTASK_BCWS;

		private DataColumn columnTASK_BCWP;

		private DataColumn columnTASK_ACWP;

		private DataColumn columnTASK_FREE_SLACK;

		private DataColumn columnTASK_TOTAL_SLACK;

		private DataColumn columnTASK_HAS_LINKED_FIELDS;

		private DataColumn columnTASK_WBS;

		private DataColumn columnAddPosition;

		private DataColumn columnAddAfterTaskUID;

		private DataColumn columnIndent;

		private DataColumn columnWOBJ_DOC_REF_CNT;

		private DataColumn columnWOBJ_ISSUE_REF_CNT;

		private DataColumn columnWOBJ_RISK_REF_CNT;

		private DataColumn columnWOBJ_OTHER_REF_CNT;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_TYPE;

		private DataColumn columnTASK_EXT_PROJ_UID;

		private DataColumn columnTASK_BUDGET_COST;

		private DataColumn columnTASK_IS_NULL;

		private DataColumn columnTASK_BUDGET_WORK;

		private DataColumn columnTASK_CONTACT;

		private DataColumn columnTASK_COST_VAR;

		private DataColumn columnTASK_CPI;

		private DataColumn columnTASK_CV;

		private DataColumn columnTaskCVP;

		private DataColumn columnTASK_START_SLACK;

		private DataColumn columnTASK_FINISH_SLACK;

		private DataColumn columnTASK_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnTASK_HYPERLINK_ADDRESS;

		private DataColumn columnTASK_HYPERLINK_SUB_ADDRESS;

		private DataColumn columnTASK_IS_ROLLED_UP;

		private DataColumn columnTASK_NOTES;

		private DataColumn columnTASK_SPI;

		private DataColumn columnTASK_SV;

		private DataColumn columnTaskSVP;

		private DataColumn columnTASK_TCPI;

		private DataColumn columnTASK_WORK_VAR;

		private DataColumn columnTASK_IS_MANUAL;

		private DataColumn columnTASK_IS_ACTIVE;

		private DataColumn columnTASK_IS_DISPSUMMARY;

		private DataColumn columnTASK_START_VALUE;

		private DataColumn columnTASK_FINISH_VALUE;

		private DataColumn columnTASK_DUR_VALUE;

		private DataColumn columnTASK_START_DATE;

		private DataColumn columnTASK_FINISH_DATE;

		private DataColumn columnTASK_START_TXT;

		private DataColumn columnTASK_FINISH_TXT;

		private DataColumn columnTASK_DUR;

		private DataColumn columnTASK_DUR_FMT;

		private DataColumn columnTASK_DUR_TXT;

		private DataColumn columnStatusManager;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PARENT_UIDColumn => columnTASK_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IDColumn => columnTASK_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OPTINDXColumn => columnTASK_OPTINDX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MILESTONEColumn => columnTASK_IS_MILESTONE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUMMARYColumn => columnTASK_IS_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MARKEDColumn => columnTASK_IS_MARKED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IGNORES_RES_CALColumn => columnTASK_IGNORES_RES_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_EFFORT_DRIVENColumn => columnTASK_IS_EFFORT_DRIVEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_CRITICALColumn => columnTASK_IS_CRITICAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_EXTERNALColumn => columnTASK_IS_EXTERNAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_FROM_FINISH_SUBPROJColumn => columnTASK_IS_FROM_FINISH_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_OVERALLOCATEDColumn => columnTASK_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_RECURRINGColumn => columnTASK_IS_RECURRING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_RECURRING_SUMMARYColumn => columnTASK_IS_RECURRING_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUBPROJColumn => columnTASK_IS_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_READONLY_SUBPROJColumn => columnTASK_IS_READONLY_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LOCKDOWN_BY_MANAGERColumn => columnTASK_LOCKDOWN_BY_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_DELAYColumn => columnTASK_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_DELAY_FMTColumn => columnTASK_LEVELING_DELAY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_CAN_SPLITColumn => columnTASK_LEVELING_CAN_SPLIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_ADJUSTS_ASSNColumn => columnTASK_LEVELING_ADJUSTS_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_IS_ESTColumn => columnTASK_DUR_IS_EST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_DURColumn => columnTASK_SCHED_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_DUR_FMTColumn => columnTASK_SCHED_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_VARColumn => columnTASK_DUR_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EACColumn => columnTASK_EAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_VACColumn => columnTASK_VAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_DURColumn => columnTASK_ACT_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_DURColumn => columnTASK_REM_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONSTRAINT_TYPEColumn => columnTASK_CONSTRAINT_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONSTRAINT_DATEColumn => columnTASK_CONSTRAINT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_STARTColumn => columnTASK_ACT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_FINISHColumn => columnTASK_ACT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PRIORITYColumn => columnTASK_PRIORITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PCT_COMPColumn => columnTASK_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PCT_WORK_COMPColumn => columnTASK_PCT_WORK_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TYPEColumn => columnTASK_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FIXED_COST_ACCRUALColumn => columnTASK_FIXED_COST_ACCRUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DEADLINEColumn => columnTASK_DEADLINE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WORKColumn => columnTASK_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_WORKColumn => columnTASK_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REG_WORKColumn => columnTASK_REG_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_WORKColumn => columnTASK_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_OVT_WORKColumn => columnTASK_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_WORKColumn => columnTASK_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_WORKColumn => columnTASK_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COSTColumn => columnTASK_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_COSTColumn => columnTASK_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FIXED_COSTColumn => columnTASK_FIXED_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_COSTColumn => columnTASK_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_OVT_COSTColumn => columnTASK_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_COSTColumn => columnTASK_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_COSTColumn => columnTASK_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PHY_PCT_COMPColumn => columnTASK_PHY_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EVMETHODColumn => columnTASK_EVMETHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_LEVELColumn => columnTASK_OUTLINE_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_NUMColumn => columnTASK_OUTLINE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CAL_UIDColumn => columnTASK_CAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_STARTColumn => columnTASK_SCHED_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_VARColumn => columnTASK_START_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_FINISHColumn => columnTASK_SCHED_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_VARColumn => columnTASK_FINISH_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_RESUME_DATEColumn => columnTASK_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COMPLETE_THROUGHColumn => columnTASK_COMPLETE_THROUGH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_STOP_DATEColumn => columnTASK_STOP_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PRELEVELED_STARTColumn => columnTASK_PRELEVELED_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PRELEVELED_FINISHColumn => columnTASK_PRELEVELED_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EARLY_STARTColumn => columnTASK_EARLY_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EARLY_FINISHColumn => columnTASK_EARLY_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LATE_STARTColumn => columnTASK_LATE_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LATE_FINISHColumn => columnTASK_LATE_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_STARTColumn => columnTB_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_FINISHColumn => columnTB_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_COSTColumn => columnTB_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_WORKColumn => columnTB_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_DURColumn => columnTB_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_DUR_FMTColumn => columnTB_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BCWSColumn => columnTASK_BCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BCWPColumn => columnTASK_BCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACWPColumn => columnTASK_ACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FREE_SLACKColumn => columnTASK_FREE_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TOTAL_SLACKColumn => columnTASK_TOTAL_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HAS_LINKED_FIELDSColumn => columnTASK_HAS_LINKED_FIELDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WBSColumn => columnTASK_WBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AddPositionColumn => columnAddPosition;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AddAfterTaskUIDColumn => columnAddAfterTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IndentColumn => columnIndent;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_DOC_REF_CNTColumn => columnWOBJ_DOC_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_ISSUE_REF_CNTColumn => columnWOBJ_ISSUE_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_RISK_REF_CNTColumn => columnWOBJ_RISK_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_OTHER_REF_CNTColumn => columnWOBJ_OTHER_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_TYPEColumn => columnPROJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EXT_PROJ_UIDColumn => columnTASK_EXT_PROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_COSTColumn => columnTASK_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_NULLColumn => columnTASK_IS_NULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_WORKColumn => columnTASK_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONTACTColumn => columnTASK_CONTACT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COST_VARColumn => columnTASK_COST_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CPIColumn => columnTASK_CPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CVColumn => columnTASK_CV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskCVPColumn => columnTaskCVP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_SLACKColumn => columnTASK_START_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_SLACKColumn => columnTASK_FINISH_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_FRIENDLY_NAMEColumn => columnTASK_HYPERLINK_FRIENDLY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_ADDRESSColumn => columnTASK_HYPERLINK_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_SUB_ADDRESSColumn => columnTASK_HYPERLINK_SUB_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ROLLED_UPColumn => columnTASK_IS_ROLLED_UP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NOTESColumn => columnTASK_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SPIColumn => columnTASK_SPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SVColumn => columnTASK_SV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskSVPColumn => columnTaskSVP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TCPIColumn => columnTASK_TCPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WORK_VARColumn => columnTASK_WORK_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MANUALColumn => columnTASK_IS_MANUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ACTIVEColumn => columnTASK_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_DISPSUMMARYColumn => columnTASK_IS_DISPSUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_VALUEColumn => columnTASK_START_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_VALUEColumn => columnTASK_FINISH_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_VALUEColumn => columnTASK_DUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_DATEColumn => columnTASK_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_DATEColumn => columnTASK_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_TXTColumn => columnTASK_START_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_TXTColumn => columnTASK_FINISH_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DURColumn => columnTASK_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_FMTColumn => columnTASK_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_TXTColumn => columnTASK_DUR_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn StatusManagerColumn => columnStatusManager;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskRow this[int index] => (TaskRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskRowChangeEventHandler TaskRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskRowChangeEventHandler TaskRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskRowChangeEventHandler TaskRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskRowChangeEventHandler TaskRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDataTable()
		{
			base.TableName = "Task";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected TaskDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTaskRow(TaskRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskRow AddTaskRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid PROJ_UID, Guid TASK_UID, Guid TASK_PARENT_UID, string TASK_NAME, int TASK_ID, double TASK_OPTINDX, bool TASK_IS_MILESTONE, bool TASK_IS_SUMMARY, bool TASK_IS_MARKED, bool TASK_IGNORES_RES_CAL, bool TASK_IS_EFFORT_DRIVEN, bool TASK_IS_CRITICAL, bool TASK_IS_EXTERNAL, bool TASK_IS_FROM_FINISH_SUBPROJ, bool TASK_IS_OVERALLOCATED, bool TASK_IS_RECURRING, bool TASK_IS_RECURRING_SUMMARY, bool TASK_IS_SUBPROJ, bool TASK_IS_READONLY_SUBPROJ, bool TASK_LOCKDOWN_BY_MANAGER, int TASK_LEVELING_DELAY, short TASK_LEVELING_DELAY_FMT, bool TASK_LEVELING_CAN_SPLIT, bool TASK_LEVELING_ADJUSTS_ASSN, bool TASK_DUR_IS_EST, int TASK_SCHED_DUR, int TASK_SCHED_DUR_FMT, int TASK_DUR_VAR, double TASK_EAC, double TASK_VAC, int TASK_ACT_DUR, int TASK_REM_DUR, short TASK_CONSTRAINT_TYPE, DateTime TASK_CONSTRAINT_DATE, DateTime TASK_ACT_START, DateTime TASK_ACT_FINISH, int TASK_PRIORITY, int TASK_PCT_COMP, int TASK_PCT_WORK_COMP, int TASK_TYPE, short TASK_FIXED_COST_ACCRUAL, DateTime TASK_DEADLINE, double TASK_WORK, double TASK_OVT_WORK, double TASK_REG_WORK, double TASK_ACT_WORK, double TASK_ACT_OVT_WORK, double TASK_REM_WORK, double TASK_REM_OVT_WORK, double TASK_COST, double TASK_OVT_COST, double TASK_FIXED_COST, double TASK_ACT_COST, double TASK_ACT_OVT_COST, double TASK_REM_COST, double TASK_REM_OVT_COST, int TASK_PHY_PCT_COMP, int TASK_EVMETHOD, int TASK_OUTLINE_LEVEL, string TASK_OUTLINE_NUM, Guid TASK_CAL_UID, DateTime TASK_SCHED_START, int TASK_START_VAR, DateTime TASK_SCHED_FINISH, int TASK_FINISH_VAR, DateTime TASK_RESUME_DATE, DateTime TASK_COMPLETE_THROUGH, DateTime TASK_STOP_DATE, DateTime TASK_PRELEVELED_START, DateTime TASK_PRELEVELED_FINISH, DateTime TASK_EARLY_START, DateTime TASK_EARLY_FINISH, DateTime TASK_LATE_START, DateTime TASK_LATE_FINISH, DateTime TB_START, DateTime TB_FINISH, double TB_COST, double TB_WORK, int TB_DUR, short TB_DUR_FMT, double TASK_BCWS, double TASK_BCWP, double TASK_ACWP, int TASK_FREE_SLACK, int TASK_TOTAL_SLACK, bool TASK_HAS_LINKED_FIELDS, string TASK_WBS, int AddPosition, Guid AddAfterTaskUID, int Indent, int WOBJ_DOC_REF_CNT, int WOBJ_ISSUE_REF_CNT, int WOBJ_RISK_REF_CNT, int WOBJ_OTHER_REF_CNT, DateTime CREATED_DATE, DateTime MOD_DATE, string PROJ_NAME, int PROJ_TYPE, Guid TASK_EXT_PROJ_UID, double TASK_BUDGET_COST, bool TASK_IS_NULL, double TASK_BUDGET_WORK, string TASK_CONTACT, double TASK_COST_VAR, double TASK_CPI, double TASK_CV, int TaskCVP, int TASK_START_SLACK, int TASK_FINISH_SLACK, string TASK_HYPERLINK_FRIENDLY_NAME, string TASK_HYPERLINK_ADDRESS, string TASK_HYPERLINK_SUB_ADDRESS, bool TASK_IS_ROLLED_UP, string TASK_NOTES, double TASK_SPI, double TASK_SV, int TaskSVP, double TASK_TCPI, double TASK_WORK_VAR, bool TASK_IS_MANUAL, bool TASK_IS_ACTIVE, bool TASK_IS_DISPSUMMARY, object TASK_START_VALUE, object TASK_FINISH_VALUE, object TASK_DUR_VALUE, DateTime TASK_START_DATE, DateTime TASK_FINISH_DATE, string TASK_START_TXT, string TASK_FINISH_TXT, int TASK_DUR, short TASK_DUR_FMT, string TASK_DUR_TXT, Guid StatusManager)
		{
			TaskRow taskRow = (TaskRow)NewRow();
			object[] itemArray = new object[135]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, PROJ_UID, TASK_UID, TASK_PARENT_UID, TASK_NAME, TASK_ID, TASK_OPTINDX, TASK_IS_MILESTONE, TASK_IS_SUMMARY,
				TASK_IS_MARKED, TASK_IGNORES_RES_CAL, TASK_IS_EFFORT_DRIVEN, TASK_IS_CRITICAL, TASK_IS_EXTERNAL, TASK_IS_FROM_FINISH_SUBPROJ, TASK_IS_OVERALLOCATED, TASK_IS_RECURRING, TASK_IS_RECURRING_SUMMARY, TASK_IS_SUBPROJ,
				TASK_IS_READONLY_SUBPROJ, TASK_LOCKDOWN_BY_MANAGER, TASK_LEVELING_DELAY, TASK_LEVELING_DELAY_FMT, TASK_LEVELING_CAN_SPLIT, TASK_LEVELING_ADJUSTS_ASSN, TASK_DUR_IS_EST, TASK_SCHED_DUR, TASK_SCHED_DUR_FMT, TASK_DUR_VAR,
				TASK_EAC, TASK_VAC, TASK_ACT_DUR, TASK_REM_DUR, TASK_CONSTRAINT_TYPE, TASK_CONSTRAINT_DATE, TASK_ACT_START, TASK_ACT_FINISH, TASK_PRIORITY, TASK_PCT_COMP,
				TASK_PCT_WORK_COMP, TASK_TYPE, TASK_FIXED_COST_ACCRUAL, TASK_DEADLINE, TASK_WORK, TASK_OVT_WORK, TASK_REG_WORK, TASK_ACT_WORK, TASK_ACT_OVT_WORK, TASK_REM_WORK,
				TASK_REM_OVT_WORK, TASK_COST, TASK_OVT_COST, TASK_FIXED_COST, TASK_ACT_COST, TASK_ACT_OVT_COST, TASK_REM_COST, TASK_REM_OVT_COST, TASK_PHY_PCT_COMP, TASK_EVMETHOD,
				TASK_OUTLINE_LEVEL, TASK_OUTLINE_NUM, TASK_CAL_UID, TASK_SCHED_START, TASK_START_VAR, TASK_SCHED_FINISH, TASK_FINISH_VAR, TASK_RESUME_DATE, TASK_COMPLETE_THROUGH, TASK_STOP_DATE,
				TASK_PRELEVELED_START, TASK_PRELEVELED_FINISH, TASK_EARLY_START, TASK_EARLY_FINISH, TASK_LATE_START, TASK_LATE_FINISH, TB_START, TB_FINISH, TB_COST, TB_WORK,
				TB_DUR, TB_DUR_FMT, TASK_BCWS, TASK_BCWP, TASK_ACWP, TASK_FREE_SLACK, TASK_TOTAL_SLACK, TASK_HAS_LINKED_FIELDS, TASK_WBS, AddPosition,
				AddAfterTaskUID, Indent, WOBJ_DOC_REF_CNT, WOBJ_ISSUE_REF_CNT, WOBJ_RISK_REF_CNT, WOBJ_OTHER_REF_CNT, CREATED_DATE, MOD_DATE, PROJ_NAME, PROJ_TYPE,
				TASK_EXT_PROJ_UID, TASK_BUDGET_COST, TASK_IS_NULL, TASK_BUDGET_WORK, TASK_CONTACT, TASK_COST_VAR, TASK_CPI, TASK_CV, TaskCVP, TASK_START_SLACK,
				TASK_FINISH_SLACK, TASK_HYPERLINK_FRIENDLY_NAME, TASK_HYPERLINK_ADDRESS, TASK_HYPERLINK_SUB_ADDRESS, TASK_IS_ROLLED_UP, TASK_NOTES, TASK_SPI, TASK_SV, TaskSVP, TASK_TCPI,
				TASK_WORK_VAR, TASK_IS_MANUAL, TASK_IS_ACTIVE, TASK_IS_DISPSUMMARY, TASK_START_VALUE, TASK_FINISH_VALUE, TASK_DUR_VALUE, TASK_START_DATE, TASK_FINISH_DATE, TASK_START_TXT,
				TASK_FINISH_TXT, TASK_DUR, TASK_DUR_FMT, TASK_DUR_TXT, StatusManager
			};
			taskRow.ItemArray = itemArray;
			base.Rows.Add(taskRow);
			return taskRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			TaskDataTable taskDataTable = (TaskDataTable)base.Clone();
			taskDataTable.InitVars();
			return taskDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TaskDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnTASK_PARENT_UID = base.Columns["TASK_PARENT_UID"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnTASK_ID = base.Columns["TASK_ID"];
			columnTASK_OPTINDX = base.Columns["TASK_OPTINDX"];
			columnTASK_IS_MILESTONE = base.Columns["TASK_IS_MILESTONE"];
			columnTASK_IS_SUMMARY = base.Columns["TASK_IS_SUMMARY"];
			columnTASK_IS_MARKED = base.Columns["TASK_IS_MARKED"];
			columnTASK_IGNORES_RES_CAL = base.Columns["TASK_IGNORES_RES_CAL"];
			columnTASK_IS_EFFORT_DRIVEN = base.Columns["TASK_IS_EFFORT_DRIVEN"];
			columnTASK_IS_CRITICAL = base.Columns["TASK_IS_CRITICAL"];
			columnTASK_IS_EXTERNAL = base.Columns["TASK_IS_EXTERNAL"];
			columnTASK_IS_FROM_FINISH_SUBPROJ = base.Columns["TASK_IS_FROM_FINISH_SUBPROJ"];
			columnTASK_IS_OVERALLOCATED = base.Columns["TASK_IS_OVERALLOCATED"];
			columnTASK_IS_RECURRING = base.Columns["TASK_IS_RECURRING"];
			columnTASK_IS_RECURRING_SUMMARY = base.Columns["TASK_IS_RECURRING_SUMMARY"];
			columnTASK_IS_SUBPROJ = base.Columns["TASK_IS_SUBPROJ"];
			columnTASK_IS_READONLY_SUBPROJ = base.Columns["TASK_IS_READONLY_SUBPROJ"];
			columnTASK_LOCKDOWN_BY_MANAGER = base.Columns["TASK_LOCKDOWN_BY_MANAGER"];
			columnTASK_LEVELING_DELAY = base.Columns["TASK_LEVELING_DELAY"];
			columnTASK_LEVELING_DELAY_FMT = base.Columns["TASK_LEVELING_DELAY_FMT"];
			columnTASK_LEVELING_CAN_SPLIT = base.Columns["TASK_LEVELING_CAN_SPLIT"];
			columnTASK_LEVELING_ADJUSTS_ASSN = base.Columns["TASK_LEVELING_ADJUSTS_ASSN"];
			columnTASK_DUR_IS_EST = base.Columns["TASK_DUR_IS_EST"];
			columnTASK_SCHED_DUR = base.Columns["TASK_SCHED_DUR"];
			columnTASK_SCHED_DUR_FMT = base.Columns["TASK_SCHED_DUR_FMT"];
			columnTASK_DUR_VAR = base.Columns["TASK_DUR_VAR"];
			columnTASK_EAC = base.Columns["TASK_EAC"];
			columnTASK_VAC = base.Columns["TASK_VAC"];
			columnTASK_ACT_DUR = base.Columns["TASK_ACT_DUR"];
			columnTASK_REM_DUR = base.Columns["TASK_REM_DUR"];
			columnTASK_CONSTRAINT_TYPE = base.Columns["TASK_CONSTRAINT_TYPE"];
			columnTASK_CONSTRAINT_DATE = base.Columns["TASK_CONSTRAINT_DATE"];
			columnTASK_ACT_START = base.Columns["TASK_ACT_START"];
			columnTASK_ACT_FINISH = base.Columns["TASK_ACT_FINISH"];
			columnTASK_PRIORITY = base.Columns["TASK_PRIORITY"];
			columnTASK_PCT_COMP = base.Columns["TASK_PCT_COMP"];
			columnTASK_PCT_WORK_COMP = base.Columns["TASK_PCT_WORK_COMP"];
			columnTASK_TYPE = base.Columns["TASK_TYPE"];
			columnTASK_FIXED_COST_ACCRUAL = base.Columns["TASK_FIXED_COST_ACCRUAL"];
			columnTASK_DEADLINE = base.Columns["TASK_DEADLINE"];
			columnTASK_WORK = base.Columns["TASK_WORK"];
			columnTASK_OVT_WORK = base.Columns["TASK_OVT_WORK"];
			columnTASK_REG_WORK = base.Columns["TASK_REG_WORK"];
			columnTASK_ACT_WORK = base.Columns["TASK_ACT_WORK"];
			columnTASK_ACT_OVT_WORK = base.Columns["TASK_ACT_OVT_WORK"];
			columnTASK_REM_WORK = base.Columns["TASK_REM_WORK"];
			columnTASK_REM_OVT_WORK = base.Columns["TASK_REM_OVT_WORK"];
			columnTASK_COST = base.Columns["TASK_COST"];
			columnTASK_OVT_COST = base.Columns["TASK_OVT_COST"];
			columnTASK_FIXED_COST = base.Columns["TASK_FIXED_COST"];
			columnTASK_ACT_COST = base.Columns["TASK_ACT_COST"];
			columnTASK_ACT_OVT_COST = base.Columns["TASK_ACT_OVT_COST"];
			columnTASK_REM_COST = base.Columns["TASK_REM_COST"];
			columnTASK_REM_OVT_COST = base.Columns["TASK_REM_OVT_COST"];
			columnTASK_PHY_PCT_COMP = base.Columns["TASK_PHY_PCT_COMP"];
			columnTASK_EVMETHOD = base.Columns["TASK_EVMETHOD"];
			columnTASK_OUTLINE_LEVEL = base.Columns["TASK_OUTLINE_LEVEL"];
			columnTASK_OUTLINE_NUM = base.Columns["TASK_OUTLINE_NUM"];
			columnTASK_CAL_UID = base.Columns["TASK_CAL_UID"];
			columnTASK_SCHED_START = base.Columns["TASK_SCHED_START"];
			columnTASK_START_VAR = base.Columns["TASK_START_VAR"];
			columnTASK_SCHED_FINISH = base.Columns["TASK_SCHED_FINISH"];
			columnTASK_FINISH_VAR = base.Columns["TASK_FINISH_VAR"];
			columnTASK_RESUME_DATE = base.Columns["TASK_RESUME_DATE"];
			columnTASK_COMPLETE_THROUGH = base.Columns["TASK_COMPLETE_THROUGH"];
			columnTASK_STOP_DATE = base.Columns["TASK_STOP_DATE"];
			columnTASK_PRELEVELED_START = base.Columns["TASK_PRELEVELED_START"];
			columnTASK_PRELEVELED_FINISH = base.Columns["TASK_PRELEVELED_FINISH"];
			columnTASK_EARLY_START = base.Columns["TASK_EARLY_START"];
			columnTASK_EARLY_FINISH = base.Columns["TASK_EARLY_FINISH"];
			columnTASK_LATE_START = base.Columns["TASK_LATE_START"];
			columnTASK_LATE_FINISH = base.Columns["TASK_LATE_FINISH"];
			columnTB_START = base.Columns["TB_START"];
			columnTB_FINISH = base.Columns["TB_FINISH"];
			columnTB_COST = base.Columns["TB_COST"];
			columnTB_WORK = base.Columns["TB_WORK"];
			columnTB_DUR = base.Columns["TB_DUR"];
			columnTB_DUR_FMT = base.Columns["TB_DUR_FMT"];
			columnTASK_BCWS = base.Columns["TASK_BCWS"];
			columnTASK_BCWP = base.Columns["TASK_BCWP"];
			columnTASK_ACWP = base.Columns["TASK_ACWP"];
			columnTASK_FREE_SLACK = base.Columns["TASK_FREE_SLACK"];
			columnTASK_TOTAL_SLACK = base.Columns["TASK_TOTAL_SLACK"];
			columnTASK_HAS_LINKED_FIELDS = base.Columns["TASK_HAS_LINKED_FIELDS"];
			columnTASK_WBS = base.Columns["TASK_WBS"];
			columnAddPosition = base.Columns["AddPosition"];
			columnAddAfterTaskUID = base.Columns["AddAfterTaskUID"];
			columnIndent = base.Columns["Indent"];
			columnWOBJ_DOC_REF_CNT = base.Columns["WOBJ_DOC_REF_CNT"];
			columnWOBJ_ISSUE_REF_CNT = base.Columns["WOBJ_ISSUE_REF_CNT"];
			columnWOBJ_RISK_REF_CNT = base.Columns["WOBJ_RISK_REF_CNT"];
			columnWOBJ_OTHER_REF_CNT = base.Columns["WOBJ_OTHER_REF_CNT"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_TYPE = base.Columns["PROJ_TYPE"];
			columnTASK_EXT_PROJ_UID = base.Columns["TASK_EXT_PROJ_UID"];
			columnTASK_BUDGET_COST = base.Columns["TASK_BUDGET_COST"];
			columnTASK_IS_NULL = base.Columns["TASK_IS_NULL"];
			columnTASK_BUDGET_WORK = base.Columns["TASK_BUDGET_WORK"];
			columnTASK_CONTACT = base.Columns["TASK_CONTACT"];
			columnTASK_COST_VAR = base.Columns["TASK_COST_VAR"];
			columnTASK_CPI = base.Columns["TASK_CPI"];
			columnTASK_CV = base.Columns["TASK_CV"];
			columnTaskCVP = base.Columns["TaskCVP"];
			columnTASK_START_SLACK = base.Columns["TASK_START_SLACK"];
			columnTASK_FINISH_SLACK = base.Columns["TASK_FINISH_SLACK"];
			columnTASK_HYPERLINK_FRIENDLY_NAME = base.Columns["TASK_HYPERLINK_FRIENDLY_NAME"];
			columnTASK_HYPERLINK_ADDRESS = base.Columns["TASK_HYPERLINK_ADDRESS"];
			columnTASK_HYPERLINK_SUB_ADDRESS = base.Columns["TASK_HYPERLINK_SUB_ADDRESS"];
			columnTASK_IS_ROLLED_UP = base.Columns["TASK_IS_ROLLED_UP"];
			columnTASK_NOTES = base.Columns["TASK_NOTES"];
			columnTASK_SPI = base.Columns["TASK_SPI"];
			columnTASK_SV = base.Columns["TASK_SV"];
			columnTaskSVP = base.Columns["TaskSVP"];
			columnTASK_TCPI = base.Columns["TASK_TCPI"];
			columnTASK_WORK_VAR = base.Columns["TASK_WORK_VAR"];
			columnTASK_IS_MANUAL = base.Columns["TASK_IS_MANUAL"];
			columnTASK_IS_ACTIVE = base.Columns["TASK_IS_ACTIVE"];
			columnTASK_IS_DISPSUMMARY = base.Columns["TASK_IS_DISPSUMMARY"];
			columnTASK_START_VALUE = base.Columns["TASK_START_VALUE"];
			columnTASK_FINISH_VALUE = base.Columns["TASK_FINISH_VALUE"];
			columnTASK_DUR_VALUE = base.Columns["TASK_DUR_VALUE"];
			columnTASK_START_DATE = base.Columns["TASK_START_DATE"];
			columnTASK_FINISH_DATE = base.Columns["TASK_FINISH_DATE"];
			columnTASK_START_TXT = base.Columns["TASK_START_TXT"];
			columnTASK_FINISH_TXT = base.Columns["TASK_FINISH_TXT"];
			columnTASK_DUR = base.Columns["TASK_DUR"];
			columnTASK_DUR_FMT = base.Columns["TASK_DUR_FMT"];
			columnTASK_DUR_TXT = base.Columns["TASK_DUR_TXT"];
			columnStatusManager = base.Columns["StatusManager"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnTASK_PARENT_UID = new DataColumn("TASK_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PARENT_UID);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnTASK_ID = new DataColumn("TASK_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ID);
			columnTASK_OPTINDX = new DataColumn("TASK_OPTINDX", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_OPTINDX);
			columnTASK_IS_MILESTONE = new DataColumn("TASK_IS_MILESTONE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MILESTONE);
			columnTASK_IS_SUMMARY = new DataColumn("TASK_IS_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUMMARY);
			columnTASK_IS_MARKED = new DataColumn("TASK_IS_MARKED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MARKED);
			columnTASK_IGNORES_RES_CAL = new DataColumn("TASK_IGNORES_RES_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IGNORES_RES_CAL);
			columnTASK_IS_EFFORT_DRIVEN = new DataColumn("TASK_IS_EFFORT_DRIVEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_EFFORT_DRIVEN);
			columnTASK_IS_CRITICAL = new DataColumn("TASK_IS_CRITICAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_CRITICAL);
			columnTASK_IS_EXTERNAL = new DataColumn("TASK_IS_EXTERNAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_EXTERNAL);
			columnTASK_IS_FROM_FINISH_SUBPROJ = new DataColumn("TASK_IS_FROM_FINISH_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_FROM_FINISH_SUBPROJ);
			columnTASK_IS_OVERALLOCATED = new DataColumn("TASK_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_OVERALLOCATED);
			columnTASK_IS_RECURRING = new DataColumn("TASK_IS_RECURRING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_RECURRING);
			columnTASK_IS_RECURRING_SUMMARY = new DataColumn("TASK_IS_RECURRING_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_RECURRING_SUMMARY);
			columnTASK_IS_SUBPROJ = new DataColumn("TASK_IS_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUBPROJ);
			columnTASK_IS_READONLY_SUBPROJ = new DataColumn("TASK_IS_READONLY_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_READONLY_SUBPROJ);
			columnTASK_LOCKDOWN_BY_MANAGER = new DataColumn("TASK_LOCKDOWN_BY_MANAGER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LOCKDOWN_BY_MANAGER);
			columnTASK_LEVELING_DELAY = new DataColumn("TASK_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY);
			columnTASK_LEVELING_DELAY_FMT = new DataColumn("TASK_LEVELING_DELAY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY_FMT);
			columnTASK_LEVELING_CAN_SPLIT = new DataColumn("TASK_LEVELING_CAN_SPLIT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_CAN_SPLIT);
			columnTASK_LEVELING_ADJUSTS_ASSN = new DataColumn("TASK_LEVELING_ADJUSTS_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_ADJUSTS_ASSN);
			columnTASK_DUR_IS_EST = new DataColumn("TASK_DUR_IS_EST", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_IS_EST);
			columnTASK_SCHED_DUR = new DataColumn("TASK_SCHED_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR);
			columnTASK_SCHED_DUR_FMT = new DataColumn("TASK_SCHED_DUR_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR_FMT);
			columnTASK_DUR_VAR = new DataColumn("TASK_DUR_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_VAR);
			columnTASK_EAC = new DataColumn("TASK_EAC", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_EAC);
			columnTASK_VAC = new DataColumn("TASK_VAC", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_VAC);
			columnTASK_ACT_DUR = new DataColumn("TASK_ACT_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_DUR);
			columnTASK_REM_DUR = new DataColumn("TASK_REM_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_DUR);
			columnTASK_CONSTRAINT_TYPE = new DataColumn("TASK_CONSTRAINT_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_TYPE);
			columnTASK_CONSTRAINT_DATE = new DataColumn("TASK_CONSTRAINT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_DATE);
			columnTASK_ACT_START = new DataColumn("TASK_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_START);
			columnTASK_ACT_FINISH = new DataColumn("TASK_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_FINISH);
			columnTASK_PRIORITY = new DataColumn("TASK_PRIORITY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRIORITY);
			columnTASK_PCT_COMP = new DataColumn("TASK_PCT_COMP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PCT_COMP);
			columnTASK_PCT_WORK_COMP = new DataColumn("TASK_PCT_WORK_COMP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PCT_WORK_COMP);
			columnTASK_TYPE = new DataColumn("TASK_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_TYPE);
			columnTASK_FIXED_COST_ACCRUAL = new DataColumn("TASK_FIXED_COST_ACCRUAL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST_ACCRUAL);
			columnTASK_DEADLINE = new DataColumn("TASK_DEADLINE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_DEADLINE);
			columnTASK_WORK = new DataColumn("TASK_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK);
			columnTASK_OVT_WORK = new DataColumn("TASK_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_WORK);
			columnTASK_REG_WORK = new DataColumn("TASK_REG_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REG_WORK);
			columnTASK_ACT_WORK = new DataColumn("TASK_ACT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_WORK);
			columnTASK_ACT_OVT_WORK = new DataColumn("TASK_ACT_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_WORK);
			columnTASK_REM_WORK = new DataColumn("TASK_REM_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_WORK);
			columnTASK_REM_OVT_WORK = new DataColumn("TASK_REM_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_WORK);
			columnTASK_COST = new DataColumn("TASK_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST);
			columnTASK_OVT_COST = new DataColumn("TASK_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_COST);
			columnTASK_FIXED_COST = new DataColumn("TASK_FIXED_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST);
			columnTASK_ACT_COST = new DataColumn("TASK_ACT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_COST);
			columnTASK_ACT_OVT_COST = new DataColumn("TASK_ACT_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_COST);
			columnTASK_REM_COST = new DataColumn("TASK_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_COST);
			columnTASK_REM_OVT_COST = new DataColumn("TASK_REM_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_COST);
			columnTASK_PHY_PCT_COMP = new DataColumn("TASK_PHY_PCT_COMP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PHY_PCT_COMP);
			columnTASK_EVMETHOD = new DataColumn("TASK_EVMETHOD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_EVMETHOD);
			columnTASK_OUTLINE_LEVEL = new DataColumn("TASK_OUTLINE_LEVEL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_LEVEL);
			columnTASK_OUTLINE_NUM = new DataColumn("TASK_OUTLINE_NUM", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_NUM);
			columnTASK_CAL_UID = new DataColumn("TASK_CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_CAL_UID);
			columnTASK_SCHED_START = new DataColumn("TASK_SCHED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_START);
			columnTASK_START_VAR = new DataColumn("TASK_START_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_VAR);
			columnTASK_SCHED_FINISH = new DataColumn("TASK_SCHED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_FINISH);
			columnTASK_FINISH_VAR = new DataColumn("TASK_FINISH_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_VAR);
			columnTASK_RESUME_DATE = new DataColumn("TASK_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_RESUME_DATE);
			columnTASK_COMPLETE_THROUGH = new DataColumn("TASK_COMPLETE_THROUGH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_COMPLETE_THROUGH);
			columnTASK_STOP_DATE = new DataColumn("TASK_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_STOP_DATE);
			columnTASK_PRELEVELED_START = new DataColumn("TASK_PRELEVELED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRELEVELED_START);
			columnTASK_PRELEVELED_FINISH = new DataColumn("TASK_PRELEVELED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRELEVELED_FINISH);
			columnTASK_EARLY_START = new DataColumn("TASK_EARLY_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_EARLY_START);
			columnTASK_EARLY_FINISH = new DataColumn("TASK_EARLY_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_EARLY_FINISH);
			columnTASK_LATE_START = new DataColumn("TASK_LATE_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_LATE_START);
			columnTASK_LATE_FINISH = new DataColumn("TASK_LATE_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_LATE_FINISH);
			columnTB_START = new DataColumn("TB_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTB_START);
			columnTB_FINISH = new DataColumn("TB_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTB_FINISH);
			columnTB_COST = new DataColumn("TB_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTB_COST);
			columnTB_WORK = new DataColumn("TB_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTB_WORK);
			columnTB_DUR = new DataColumn("TB_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTB_DUR);
			columnTB_DUR_FMT = new DataColumn("TB_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTB_DUR_FMT);
			columnTASK_BCWS = new DataColumn("TASK_BCWS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BCWS);
			columnTASK_BCWP = new DataColumn("TASK_BCWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BCWP);
			columnTASK_ACWP = new DataColumn("TASK_ACWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACWP);
			columnTASK_FREE_SLACK = new DataColumn("TASK_FREE_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FREE_SLACK);
			columnTASK_TOTAL_SLACK = new DataColumn("TASK_TOTAL_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_TOTAL_SLACK);
			columnTASK_HAS_LINKED_FIELDS = new DataColumn("TASK_HAS_LINKED_FIELDS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_HAS_LINKED_FIELDS);
			columnTASK_WBS = new DataColumn("TASK_WBS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_WBS);
			columnAddPosition = new DataColumn("AddPosition", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAddPosition);
			columnAddAfterTaskUID = new DataColumn("AddAfterTaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAddAfterTaskUID);
			columnIndent = new DataColumn("Indent", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnIndent);
			columnWOBJ_DOC_REF_CNT = new DataColumn("WOBJ_DOC_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_DOC_REF_CNT);
			columnWOBJ_ISSUE_REF_CNT = new DataColumn("WOBJ_ISSUE_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_ISSUE_REF_CNT);
			columnWOBJ_RISK_REF_CNT = new DataColumn("WOBJ_RISK_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_RISK_REF_CNT);
			columnWOBJ_OTHER_REF_CNT = new DataColumn("WOBJ_OTHER_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_OTHER_REF_CNT);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_TYPE = new DataColumn("PROJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TYPE);
			columnTASK_EXT_PROJ_UID = new DataColumn("TASK_EXT_PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_EXT_PROJ_UID);
			columnTASK_BUDGET_COST = new DataColumn("TASK_BUDGET_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_COST);
			columnTASK_IS_NULL = new DataColumn("TASK_IS_NULL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_NULL);
			columnTASK_BUDGET_WORK = new DataColumn("TASK_BUDGET_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_WORK);
			columnTASK_CONTACT = new DataColumn("TASK_CONTACT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONTACT);
			columnTASK_COST_VAR = new DataColumn("TASK_COST_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST_VAR);
			columnTASK_CPI = new DataColumn("TASK_CPI", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_CPI);
			columnTASK_CV = new DataColumn("TASK_CV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_CV);
			columnTaskCVP = new DataColumn("TaskCVP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTaskCVP);
			columnTASK_START_SLACK = new DataColumn("TASK_START_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_SLACK);
			columnTASK_FINISH_SLACK = new DataColumn("TASK_FINISH_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_SLACK);
			columnTASK_HYPERLINK_FRIENDLY_NAME = new DataColumn("TASK_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_FRIENDLY_NAME);
			columnTASK_HYPERLINK_ADDRESS = new DataColumn("TASK_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_ADDRESS);
			columnTASK_HYPERLINK_SUB_ADDRESS = new DataColumn("TASK_HYPERLINK_SUB_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_SUB_ADDRESS);
			columnTASK_IS_ROLLED_UP = new DataColumn("TASK_IS_ROLLED_UP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ROLLED_UP);
			columnTASK_NOTES = new DataColumn("TASK_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NOTES);
			columnTASK_SPI = new DataColumn("TASK_SPI", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_SPI);
			columnTASK_SV = new DataColumn("TASK_SV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_SV);
			columnTaskSVP = new DataColumn("TaskSVP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTaskSVP);
			columnTASK_TCPI = new DataColumn("TASK_TCPI", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_TCPI);
			columnTASK_WORK_VAR = new DataColumn("TASK_WORK_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK_VAR);
			columnTASK_IS_MANUAL = new DataColumn("TASK_IS_MANUAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MANUAL);
			columnTASK_IS_ACTIVE = new DataColumn("TASK_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ACTIVE);
			columnTASK_IS_DISPSUMMARY = new DataColumn("TASK_IS_DISPSUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_DISPSUMMARY);
			columnTASK_START_VALUE = new DataColumn("TASK_START_VALUE", typeof(object), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_VALUE);
			columnTASK_FINISH_VALUE = new DataColumn("TASK_FINISH_VALUE", typeof(object), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_VALUE);
			columnTASK_DUR_VALUE = new DataColumn("TASK_DUR_VALUE", typeof(object), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_VALUE);
			columnTASK_START_DATE = new DataColumn("TASK_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_DATE);
			columnTASK_FINISH_DATE = new DataColumn("TASK_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_DATE);
			columnTASK_START_TXT = new DataColumn("TASK_START_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_TXT);
			columnTASK_FINISH_TXT = new DataColumn("TASK_FINISH_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_TXT);
			columnTASK_DUR = new DataColumn("TASK_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR);
			columnTASK_DUR_FMT = new DataColumn("TASK_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_FMT);
			columnTASK_DUR_TXT = new DataColumn("TASK_DUR_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_TXT);
			columnStatusManager = new DataColumn("StatusManager", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnStatusManager);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnTASK_PARENT_UID.ReadOnly = true;
			columnTASK_ID.ReadOnly = true;
			columnTASK_OPTINDX.ReadOnly = true;
			columnTASK_IS_SUMMARY.ReadOnly = true;
			columnTASK_IGNORES_RES_CAL.ReadOnly = true;
			columnTASK_IS_CRITICAL.ReadOnly = true;
			columnTASK_IS_EXTERNAL.ReadOnly = true;
			columnTASK_IS_FROM_FINISH_SUBPROJ.ReadOnly = true;
			columnTASK_IS_OVERALLOCATED.ReadOnly = true;
			columnTASK_IS_RECURRING.ReadOnly = true;
			columnTASK_IS_RECURRING_SUMMARY.ReadOnly = true;
			columnTASK_IS_SUBPROJ.ReadOnly = true;
			columnTASK_IS_READONLY_SUBPROJ.ReadOnly = true;
			columnTASK_LOCKDOWN_BY_MANAGER.AllowDBNull = false;
			columnTASK_LOCKDOWN_BY_MANAGER.DefaultValue = false;
			columnTASK_LEVELING_DELAY_FMT.ReadOnly = true;
			columnTASK_DUR_VAR.ReadOnly = true;
			columnTASK_EAC.ReadOnly = true;
			columnTASK_VAC.ReadOnly = true;
			columnTASK_ACT_DUR.ReadOnly = true;
			columnTASK_OVT_WORK.ReadOnly = true;
			columnTASK_REG_WORK.ReadOnly = true;
			columnTASK_ACT_OVT_WORK.ReadOnly = true;
			columnTASK_REM_OVT_WORK.ReadOnly = true;
			columnTASK_OVT_COST.ReadOnly = true;
			columnTASK_ACT_OVT_COST.ReadOnly = true;
			columnTASK_REM_COST.ReadOnly = true;
			columnTASK_REM_OVT_COST.ReadOnly = true;
			columnTASK_OUTLINE_NUM.ReadOnly = true;
			columnTASK_CAL_UID.ReadOnly = true;
			columnTASK_START_VAR.ReadOnly = true;
			columnTASK_FINISH_VAR.ReadOnly = true;
			columnTASK_RESUME_DATE.ReadOnly = true;
			columnTASK_COMPLETE_THROUGH.ReadOnly = true;
			columnTASK_STOP_DATE.ReadOnly = true;
			columnTASK_PRELEVELED_START.ReadOnly = true;
			columnTASK_PRELEVELED_FINISH.ReadOnly = true;
			columnTASK_EARLY_START.ReadOnly = true;
			columnTASK_EARLY_FINISH.ReadOnly = true;
			columnTASK_LATE_START.ReadOnly = true;
			columnTASK_LATE_FINISH.ReadOnly = true;
			columnTB_START.ReadOnly = true;
			columnTB_FINISH.ReadOnly = true;
			columnTB_COST.ReadOnly = true;
			columnTB_WORK.ReadOnly = true;
			columnTB_DUR.ReadOnly = true;
			columnTB_DUR_FMT.ReadOnly = true;
			columnTASK_BCWS.ReadOnly = true;
			columnTASK_BCWP.ReadOnly = true;
			columnTASK_ACWP.ReadOnly = true;
			columnTASK_FREE_SLACK.ReadOnly = true;
			columnTASK_TOTAL_SLACK.ReadOnly = true;
			columnTASK_HAS_LINKED_FIELDS.ReadOnly = true;
			columnTASK_WBS.ReadOnly = true;
			columnWOBJ_DOC_REF_CNT.ReadOnly = true;
			columnWOBJ_ISSUE_REF_CNT.ReadOnly = true;
			columnWOBJ_RISK_REF_CNT.ReadOnly = true;
			columnWOBJ_OTHER_REF_CNT.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnPROJ_NAME.ReadOnly = true;
			columnPROJ_TYPE.ReadOnly = true;
			columnTASK_EXT_PROJ_UID.ReadOnly = true;
			columnTASK_BUDGET_COST.ReadOnly = true;
			columnTASK_IS_NULL.ReadOnly = true;
			columnTASK_BUDGET_WORK.ReadOnly = true;
			columnTASK_CONTACT.ReadOnly = true;
			columnTASK_COST_VAR.ReadOnly = true;
			columnTASK_CPI.ReadOnly = true;
			columnTASK_CV.ReadOnly = true;
			columnTaskCVP.ReadOnly = true;
			columnTASK_START_SLACK.ReadOnly = true;
			columnTASK_FINISH_SLACK.ReadOnly = true;
			columnTASK_HYPERLINK_FRIENDLY_NAME.ReadOnly = true;
			columnTASK_HYPERLINK_ADDRESS.ReadOnly = true;
			columnTASK_HYPERLINK_SUB_ADDRESS.ReadOnly = true;
			columnTASK_IS_ROLLED_UP.ReadOnly = true;
			columnTASK_NOTES.ReadOnly = true;
			columnTASK_SPI.ReadOnly = true;
			columnTASK_SV.ReadOnly = true;
			columnTaskSVP.ReadOnly = true;
			columnTASK_TCPI.ReadOnly = true;
			columnTASK_WORK_VAR.ReadOnly = true;
			columnTASK_START_VALUE.ReadOnly = true;
			columnTASK_FINISH_VALUE.ReadOnly = true;
			columnTASK_DUR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskRow NewTaskRow()
		{
			return (TaskRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TaskRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TaskRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TaskRowChanged != null)
			{
				this.TaskRowChanged(this, new TaskRowChangeEvent((TaskRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TaskRowChanging != null)
			{
				this.TaskRowChanging(this, new TaskRowChangeEvent((TaskRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TaskRowDeleted != null)
			{
				this.TaskRowDeleted(this, new TaskRowChangeEvent((TaskRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TaskRowDeleting != null)
			{
				this.TaskRowDeleting(this, new TaskRowChangeEvent((TaskRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTaskRow(TaskRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectResourceDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnPROJ_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_AD_GUID;

		private DataColumn columnRES_NAME;

		private DataColumn columnRES_ID;

		private DataColumn columnRES_INITIALS;

		private DataColumn columnRES_PHONETICS;

		private DataColumn columnRES_CODE;

		private DataColumn columnRES_GROUP;

		private DataColumn columnRES_HYPERLINK_ADDRESS;

		private DataColumn columnRES_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnRES_HYPERLINK_SUB_ADDRESS;

		private DataColumn columnRES_TYPE;

		private DataColumn columnRES_BOOKING_TYPE;

		private DataColumn columnRES_MATERIAL_LABEL;

		private DataColumn columnRES_STD_RATE;

		private DataColumn columnRES_STD_RATE_FMT;

		private DataColumn columnRES_PEAK;

		private DataColumn columnRES_COST;

		private DataColumn columnRES_OVT_COST;

		private DataColumn columnRES_OVT_RATE;

		private DataColumn columnRES_OVT_RATE_FMT;

		private DataColumn columnRES_COST_PER_USE;

		private DataColumn columnRES_ACT_COST;

		private DataColumn columnRES_ACT_OVT_COST;

		private DataColumn columnRES_REM_COST;

		private DataColumn columnRES_REM_OVT_COST;

		private DataColumn columnRES_WORK;

		private DataColumn columnRES_ACT_WORK;

		private DataColumn columnRES_ACT_OVT_WORK;

		private DataColumn columnRES_OVT_WORK;

		private DataColumn columnRES_REM_WORK;

		private DataColumn columnRES_REM_OVT_WORK;

		private DataColumn columnRES_REG_WORK;

		private DataColumn columnRES_ACCRUE_AT;

		private DataColumn columnRES_AVAIL_FROM;

		private DataColumn columnRES_AVAIL_TO;

		private DataColumn columnRES_MAX_UNITS;

		private DataColumn columnRES_HAS_NOTES;

		private DataColumn columnWRES_ACCOUNT;

		private DataColumn columnWRES_EMAIL;

		private DataColumn columnRES_ASSN_START;

		private DataColumn columnRES_ASSN_FINISH;

		private DataColumn columnRES_ACWP;

		private DataColumn columnRES_BCWP;

		private DataColumn columnRES_BCWS;

		private DataColumn columnRES_PCT_WORK_COMPLETE;

		private DataColumn columnRES_CAN_LEVEL;

		private DataColumn columnRES_HAS_LINKED_FIELDS;

		private DataColumn columnRES_IS_OVERALLOCATED;

		private DataColumn columnRES_IS_ENTERPRISE_RESOURCE;

		private DataColumn columnRES_DEF_ASSN_OWNER;

		private DataColumn columnResourceIsBudget;

		private DataColumn columnRES_BUDGET_COST;

		private DataColumn columnRES_BUDGET_WORK;

		private DataColumn columnRES_COST_CENTER;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_OPT_CURRENCY_DIGITS;

		private DataColumn columnPROJ_OPT_CURRENCY_POSITION;

		private DataColumn columnPROJ_OPT_CURRENCY_SYMBOL;

		private DataColumn columnRES_NOTES;

		private DataColumn columnRES_COST_VAR;

		private DataColumn columnRES_CV;

		private DataColumn columnResourceIsGeneric;

		private DataColumn columnRES_SV;

		private DataColumn columnRES_VAC;

		private DataColumn columnRES_WORK_VAR;

		private DataColumn columnRB_BASE_WORK;

		private DataColumn columnRB_BASE_COST;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AD_GUIDColumn => columnRES_AD_GUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IDColumn => columnRES_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_INITIALSColumn => columnRES_INITIALS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_PHONETICSColumn => columnRES_PHONETICS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CODEColumn => columnRES_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_GROUPColumn => columnRES_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HYPERLINK_ADDRESSColumn => columnRES_HYPERLINK_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HYPERLINK_FRIENDLY_NAMEColumn => columnRES_HYPERLINK_FRIENDLY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HYPERLINK_SUB_ADDRESSColumn => columnRES_HYPERLINK_SUB_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TYPEColumn => columnRES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BOOKING_TYPEColumn => columnRES_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_MATERIAL_LABELColumn => columnRES_MATERIAL_LABEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_STD_RATEColumn => columnRES_STD_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_STD_RATE_FMTColumn => columnRES_STD_RATE_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_PEAKColumn => columnRES_PEAK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COSTColumn => columnRES_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_OVT_COSTColumn => columnRES_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_OVT_RATEColumn => columnRES_OVT_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_OVT_RATE_FMTColumn => columnRES_OVT_RATE_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_PER_USEColumn => columnRES_COST_PER_USE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACT_COSTColumn => columnRES_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACT_OVT_COSTColumn => columnRES_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REM_COSTColumn => columnRES_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REM_OVT_COSTColumn => columnRES_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_WORKColumn => columnRES_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACT_WORKColumn => columnRES_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACT_OVT_WORKColumn => columnRES_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_OVT_WORKColumn => columnRES_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REM_WORKColumn => columnRES_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REM_OVT_WORKColumn => columnRES_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REG_WORKColumn => columnRES_REG_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACCRUE_ATColumn => columnRES_ACCRUE_AT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AVAIL_FROMColumn => columnRES_AVAIL_FROM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AVAIL_TOColumn => columnRES_AVAIL_TO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_MAX_UNITSColumn => columnRES_MAX_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HAS_NOTESColumn => columnRES_HAS_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_ACCOUNTColumn => columnWRES_ACCOUNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAILColumn => columnWRES_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ASSN_STARTColumn => columnRES_ASSN_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ASSN_FINISHColumn => columnRES_ASSN_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACWPColumn => columnRES_ACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BCWPColumn => columnRES_BCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BCWSColumn => columnRES_BCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_PCT_WORK_COMPLETEColumn => columnRES_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CAN_LEVELColumn => columnRES_CAN_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HAS_LINKED_FIELDSColumn => columnRES_HAS_LINKED_FIELDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IS_OVERALLOCATEDColumn => columnRES_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IS_ENTERPRISE_RESOURCEColumn => columnRES_IS_ENTERPRISE_RESOURCE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_DEF_ASSN_OWNERColumn => columnRES_DEF_ASSN_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceIsBudgetColumn => columnResourceIsBudget;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BUDGET_COSTColumn => columnRES_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BUDGET_WORKColumn => columnRES_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_CENTERColumn => columnRES_COST_CENTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_DIGITSColumn => columnPROJ_OPT_CURRENCY_DIGITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_POSITIONColumn => columnPROJ_OPT_CURRENCY_POSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_SYMBOLColumn => columnPROJ_OPT_CURRENCY_SYMBOL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NOTESColumn => columnRES_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_VARColumn => columnRES_COST_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CVColumn => columnRES_CV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceIsGenericColumn => columnResourceIsGeneric;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_SVColumn => columnRES_SV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_VACColumn => columnRES_VAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_WORK_VARColumn => columnRES_WORK_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RB_BASE_WORKColumn => columnRB_BASE_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RB_BASE_COSTColumn => columnRB_BASE_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceRow this[int index] => (ProjectResourceRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectResourceRowChangeEventHandler ProjectResourceRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectResourceRowChangeEventHandler ProjectResourceRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectResourceRowChangeEventHandler ProjectResourceRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectResourceRowChangeEventHandler ProjectResourceRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceDataTable()
		{
			base.TableName = "ProjectResource";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectResourceDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected ProjectResourceDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectResourceRow(ProjectResourceRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceRow AddProjectResourceRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid PROJ_UID, Guid RES_UID, Guid RES_AD_GUID, string RES_NAME, int RES_ID, string RES_INITIALS, string RES_PHONETICS, string RES_CODE, string RES_GROUP, string RES_HYPERLINK_ADDRESS, string RES_HYPERLINK_FRIENDLY_NAME, string RES_HYPERLINK_SUB_ADDRESS, int RES_TYPE, int RES_BOOKING_TYPE, string RES_MATERIAL_LABEL, double RES_STD_RATE, int RES_STD_RATE_FMT, double RES_PEAK, double RES_COST, double RES_OVT_COST, double RES_OVT_RATE, int RES_OVT_RATE_FMT, double RES_COST_PER_USE, double RES_ACT_COST, double RES_ACT_OVT_COST, double RES_REM_COST, double RES_REM_OVT_COST, double RES_WORK, double RES_ACT_WORK, double RES_ACT_OVT_WORK, double RES_OVT_WORK, double RES_REM_WORK, double RES_REM_OVT_WORK, double RES_REG_WORK, short RES_ACCRUE_AT, DateTime RES_AVAIL_FROM, DateTime RES_AVAIL_TO, double RES_MAX_UNITS, bool RES_HAS_NOTES, string WRES_ACCOUNT, string WRES_EMAIL, DateTime RES_ASSN_START, DateTime RES_ASSN_FINISH, double RES_ACWP, double RES_BCWP, double RES_BCWS, int RES_PCT_WORK_COMPLETE, bool RES_CAN_LEVEL, bool RES_HAS_LINKED_FIELDS, bool RES_IS_OVERALLOCATED, bool RES_IS_ENTERPRISE_RESOURCE, Guid RES_DEF_ASSN_OWNER, bool ResourceIsBudget, double RES_BUDGET_COST, double RES_BUDGET_WORK, string RES_COST_CENTER, string PROJ_NAME, int PROJ_OPT_CURRENCY_DIGITS, int PROJ_OPT_CURRENCY_POSITION, string PROJ_OPT_CURRENCY_SYMBOL, string RES_NOTES, double RES_COST_VAR, double RES_CV, bool ResourceIsGeneric, double RES_SV, double RES_VAC, double RES_WORK_VAR, double RB_BASE_WORK, double RB_BASE_COST, DateTime MOD_DATE, DateTime CREATED_DATE)
		{
			ProjectResourceRow projectResourceRow = (ProjectResourceRow)NewRow();
			object[] itemArray = new object[73]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, PROJ_UID, RES_UID, RES_AD_GUID, RES_NAME, RES_ID, RES_INITIALS, RES_PHONETICS, RES_CODE,
				RES_GROUP, RES_HYPERLINK_ADDRESS, RES_HYPERLINK_FRIENDLY_NAME, RES_HYPERLINK_SUB_ADDRESS, RES_TYPE, RES_BOOKING_TYPE, RES_MATERIAL_LABEL, RES_STD_RATE, RES_STD_RATE_FMT, RES_PEAK,
				RES_COST, RES_OVT_COST, RES_OVT_RATE, RES_OVT_RATE_FMT, RES_COST_PER_USE, RES_ACT_COST, RES_ACT_OVT_COST, RES_REM_COST, RES_REM_OVT_COST, RES_WORK,
				RES_ACT_WORK, RES_ACT_OVT_WORK, RES_OVT_WORK, RES_REM_WORK, RES_REM_OVT_WORK, RES_REG_WORK, RES_ACCRUE_AT, RES_AVAIL_FROM, RES_AVAIL_TO, RES_MAX_UNITS,
				RES_HAS_NOTES, WRES_ACCOUNT, WRES_EMAIL, RES_ASSN_START, RES_ASSN_FINISH, RES_ACWP, RES_BCWP, RES_BCWS, RES_PCT_WORK_COMPLETE, RES_CAN_LEVEL,
				RES_HAS_LINKED_FIELDS, RES_IS_OVERALLOCATED, RES_IS_ENTERPRISE_RESOURCE, RES_DEF_ASSN_OWNER, ResourceIsBudget, RES_BUDGET_COST, RES_BUDGET_WORK, RES_COST_CENTER, PROJ_NAME, PROJ_OPT_CURRENCY_DIGITS,
				PROJ_OPT_CURRENCY_POSITION, PROJ_OPT_CURRENCY_SYMBOL, RES_NOTES, RES_COST_VAR, RES_CV, ResourceIsGeneric, RES_SV, RES_VAC, RES_WORK_VAR, RB_BASE_WORK,
				RB_BASE_COST, MOD_DATE, CREATED_DATE
			};
			projectResourceRow.ItemArray = itemArray;
			base.Rows.Add(projectResourceRow);
			return projectResourceRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			ProjectResourceDataTable projectResourceDataTable = (ProjectResourceDataTable)base.Clone();
			projectResourceDataTable.InitVars();
			return projectResourceDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectResourceDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_AD_GUID = base.Columns["RES_AD_GUID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnRES_ID = base.Columns["RES_ID"];
			columnRES_INITIALS = base.Columns["RES_INITIALS"];
			columnRES_PHONETICS = base.Columns["RES_PHONETICS"];
			columnRES_CODE = base.Columns["RES_CODE"];
			columnRES_GROUP = base.Columns["RES_GROUP"];
			columnRES_HYPERLINK_ADDRESS = base.Columns["RES_HYPERLINK_ADDRESS"];
			columnRES_HYPERLINK_FRIENDLY_NAME = base.Columns["RES_HYPERLINK_FRIENDLY_NAME"];
			columnRES_HYPERLINK_SUB_ADDRESS = base.Columns["RES_HYPERLINK_SUB_ADDRESS"];
			columnRES_TYPE = base.Columns["RES_TYPE"];
			columnRES_BOOKING_TYPE = base.Columns["RES_BOOKING_TYPE"];
			columnRES_MATERIAL_LABEL = base.Columns["RES_MATERIAL_LABEL"];
			columnRES_STD_RATE = base.Columns["RES_STD_RATE"];
			columnRES_STD_RATE_FMT = base.Columns["RES_STD_RATE_FMT"];
			columnRES_PEAK = base.Columns["RES_PEAK"];
			columnRES_COST = base.Columns["RES_COST"];
			columnRES_OVT_COST = base.Columns["RES_OVT_COST"];
			columnRES_OVT_RATE = base.Columns["RES_OVT_RATE"];
			columnRES_OVT_RATE_FMT = base.Columns["RES_OVT_RATE_FMT"];
			columnRES_COST_PER_USE = base.Columns["RES_COST_PER_USE"];
			columnRES_ACT_COST = base.Columns["RES_ACT_COST"];
			columnRES_ACT_OVT_COST = base.Columns["RES_ACT_OVT_COST"];
			columnRES_REM_COST = base.Columns["RES_REM_COST"];
			columnRES_REM_OVT_COST = base.Columns["RES_REM_OVT_COST"];
			columnRES_WORK = base.Columns["RES_WORK"];
			columnRES_ACT_WORK = base.Columns["RES_ACT_WORK"];
			columnRES_ACT_OVT_WORK = base.Columns["RES_ACT_OVT_WORK"];
			columnRES_OVT_WORK = base.Columns["RES_OVT_WORK"];
			columnRES_REM_WORK = base.Columns["RES_REM_WORK"];
			columnRES_REM_OVT_WORK = base.Columns["RES_REM_OVT_WORK"];
			columnRES_REG_WORK = base.Columns["RES_REG_WORK"];
			columnRES_ACCRUE_AT = base.Columns["RES_ACCRUE_AT"];
			columnRES_AVAIL_FROM = base.Columns["RES_AVAIL_FROM"];
			columnRES_AVAIL_TO = base.Columns["RES_AVAIL_TO"];
			columnRES_MAX_UNITS = base.Columns["RES_MAX_UNITS"];
			columnRES_HAS_NOTES = base.Columns["RES_HAS_NOTES"];
			columnWRES_ACCOUNT = base.Columns["WRES_ACCOUNT"];
			columnWRES_EMAIL = base.Columns["WRES_EMAIL"];
			columnRES_ASSN_START = base.Columns["RES_ASSN_START"];
			columnRES_ASSN_FINISH = base.Columns["RES_ASSN_FINISH"];
			columnRES_ACWP = base.Columns["RES_ACWP"];
			columnRES_BCWP = base.Columns["RES_BCWP"];
			columnRES_BCWS = base.Columns["RES_BCWS"];
			columnRES_PCT_WORK_COMPLETE = base.Columns["RES_PCT_WORK_COMPLETE"];
			columnRES_CAN_LEVEL = base.Columns["RES_CAN_LEVEL"];
			columnRES_HAS_LINKED_FIELDS = base.Columns["RES_HAS_LINKED_FIELDS"];
			columnRES_IS_OVERALLOCATED = base.Columns["RES_IS_OVERALLOCATED"];
			columnRES_IS_ENTERPRISE_RESOURCE = base.Columns["RES_IS_ENTERPRISE_RESOURCE"];
			columnRES_DEF_ASSN_OWNER = base.Columns["RES_DEF_ASSN_OWNER"];
			columnResourceIsBudget = base.Columns["ResourceIsBudget"];
			columnRES_BUDGET_COST = base.Columns["RES_BUDGET_COST"];
			columnRES_BUDGET_WORK = base.Columns["RES_BUDGET_WORK"];
			columnRES_COST_CENTER = base.Columns["RES_COST_CENTER"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_OPT_CURRENCY_DIGITS = base.Columns["PROJ_OPT_CURRENCY_DIGITS"];
			columnPROJ_OPT_CURRENCY_POSITION = base.Columns["PROJ_OPT_CURRENCY_POSITION"];
			columnPROJ_OPT_CURRENCY_SYMBOL = base.Columns["PROJ_OPT_CURRENCY_SYMBOL"];
			columnRES_NOTES = base.Columns["RES_NOTES"];
			columnRES_COST_VAR = base.Columns["RES_COST_VAR"];
			columnRES_CV = base.Columns["RES_CV"];
			columnResourceIsGeneric = base.Columns["ResourceIsGeneric"];
			columnRES_SV = base.Columns["RES_SV"];
			columnRES_VAC = base.Columns["RES_VAC"];
			columnRES_WORK_VAR = base.Columns["RES_WORK_VAR"];
			columnRB_BASE_WORK = base.Columns["RB_BASE_WORK"];
			columnRB_BASE_COST = base.Columns["RB_BASE_COST"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_AD_GUID = new DataColumn("RES_AD_GUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_AD_GUID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnRES_ID = new DataColumn("RES_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_ID);
			columnRES_INITIALS = new DataColumn("RES_INITIALS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_INITIALS);
			columnRES_PHONETICS = new DataColumn("RES_PHONETICS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_PHONETICS);
			columnRES_CODE = new DataColumn("RES_CODE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_CODE);
			columnRES_GROUP = new DataColumn("RES_GROUP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_GROUP);
			columnRES_HYPERLINK_ADDRESS = new DataColumn("RES_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_ADDRESS);
			columnRES_HYPERLINK_FRIENDLY_NAME = new DataColumn("RES_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_FRIENDLY_NAME);
			columnRES_HYPERLINK_SUB_ADDRESS = new DataColumn("RES_HYPERLINK_SUB_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_SUB_ADDRESS);
			columnRES_TYPE = new DataColumn("RES_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_TYPE);
			columnRES_BOOKING_TYPE = new DataColumn("RES_BOOKING_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_BOOKING_TYPE);
			columnRES_MATERIAL_LABEL = new DataColumn("RES_MATERIAL_LABEL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_MATERIAL_LABEL);
			columnRES_STD_RATE = new DataColumn("RES_STD_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_STD_RATE);
			columnRES_STD_RATE_FMT = new DataColumn("RES_STD_RATE_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_STD_RATE_FMT);
			columnRES_PEAK = new DataColumn("RES_PEAK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_PEAK);
			columnRES_COST = new DataColumn("RES_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_COST);
			columnRES_OVT_COST = new DataColumn("RES_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_COST);
			columnRES_OVT_RATE = new DataColumn("RES_OVT_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_RATE);
			columnRES_OVT_RATE_FMT = new DataColumn("RES_OVT_RATE_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_RATE_FMT);
			columnRES_COST_PER_USE = new DataColumn("RES_COST_PER_USE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_PER_USE);
			columnRES_ACT_COST = new DataColumn("RES_ACT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACT_COST);
			columnRES_ACT_OVT_COST = new DataColumn("RES_ACT_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACT_OVT_COST);
			columnRES_REM_COST = new DataColumn("RES_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_COST);
			columnRES_REM_OVT_COST = new DataColumn("RES_REM_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_OVT_COST);
			columnRES_WORK = new DataColumn("RES_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_WORK);
			columnRES_ACT_WORK = new DataColumn("RES_ACT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACT_WORK);
			columnRES_ACT_OVT_WORK = new DataColumn("RES_ACT_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACT_OVT_WORK);
			columnRES_OVT_WORK = new DataColumn("RES_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_WORK);
			columnRES_REM_WORK = new DataColumn("RES_REM_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_WORK);
			columnRES_REM_OVT_WORK = new DataColumn("RES_REM_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_OVT_WORK);
			columnRES_REG_WORK = new DataColumn("RES_REG_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REG_WORK);
			columnRES_ACCRUE_AT = new DataColumn("RES_ACCRUE_AT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnRES_ACCRUE_AT);
			columnRES_AVAIL_FROM = new DataColumn("RES_AVAIL_FROM", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_FROM);
			columnRES_AVAIL_TO = new DataColumn("RES_AVAIL_TO", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_TO);
			columnRES_MAX_UNITS = new DataColumn("RES_MAX_UNITS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_MAX_UNITS);
			columnRES_HAS_NOTES = new DataColumn("RES_HAS_NOTES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_HAS_NOTES);
			columnWRES_ACCOUNT = new DataColumn("WRES_ACCOUNT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_ACCOUNT);
			columnWRES_EMAIL = new DataColumn("WRES_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL);
			columnRES_ASSN_START = new DataColumn("RES_ASSN_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_ASSN_START);
			columnRES_ASSN_FINISH = new DataColumn("RES_ASSN_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_ASSN_FINISH);
			columnRES_ACWP = new DataColumn("RES_ACWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACWP);
			columnRES_BCWP = new DataColumn("RES_BCWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_BCWP);
			columnRES_BCWS = new DataColumn("RES_BCWS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_BCWS);
			columnRES_PCT_WORK_COMPLETE = new DataColumn("RES_PCT_WORK_COMPLETE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_PCT_WORK_COMPLETE);
			columnRES_CAN_LEVEL = new DataColumn("RES_CAN_LEVEL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_CAN_LEVEL);
			columnRES_HAS_LINKED_FIELDS = new DataColumn("RES_HAS_LINKED_FIELDS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_HAS_LINKED_FIELDS);
			columnRES_IS_OVERALLOCATED = new DataColumn("RES_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_IS_OVERALLOCATED);
			columnRES_IS_ENTERPRISE_RESOURCE = new DataColumn("RES_IS_ENTERPRISE_RESOURCE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_IS_ENTERPRISE_RESOURCE);
			columnRES_DEF_ASSN_OWNER = new DataColumn("RES_DEF_ASSN_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_DEF_ASSN_OWNER);
			columnResourceIsBudget = new DataColumn("ResourceIsBudget", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceIsBudget);
			columnRES_BUDGET_COST = new DataColumn("RES_BUDGET_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_BUDGET_COST);
			columnRES_BUDGET_WORK = new DataColumn("RES_BUDGET_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_BUDGET_WORK);
			columnRES_COST_CENTER = new DataColumn("RES_COST_CENTER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_CENTER);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_OPT_CURRENCY_DIGITS = new DataColumn("PROJ_OPT_CURRENCY_DIGITS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_DIGITS);
			columnPROJ_OPT_CURRENCY_POSITION = new DataColumn("PROJ_OPT_CURRENCY_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_POSITION);
			columnPROJ_OPT_CURRENCY_SYMBOL = new DataColumn("PROJ_OPT_CURRENCY_SYMBOL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_SYMBOL);
			columnRES_NOTES = new DataColumn("RES_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NOTES);
			columnRES_COST_VAR = new DataColumn("RES_COST_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_VAR);
			columnRES_CV = new DataColumn("RES_CV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_CV);
			columnResourceIsGeneric = new DataColumn("ResourceIsGeneric", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceIsGeneric);
			columnRES_SV = new DataColumn("RES_SV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_SV);
			columnRES_VAC = new DataColumn("RES_VAC", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_VAC);
			columnRES_WORK_VAR = new DataColumn("RES_WORK_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_WORK_VAR);
			columnRB_BASE_WORK = new DataColumn("RB_BASE_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRB_BASE_WORK);
			columnRB_BASE_COST = new DataColumn("RB_BASE_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRB_BASE_COST);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnRES_AD_GUID.ReadOnly = true;
			columnRES_ID.ReadOnly = true;
			columnRES_PEAK.ReadOnly = true;
			columnRES_COST.ReadOnly = true;
			columnRES_OVT_COST.ReadOnly = true;
			columnRES_ACT_COST.ReadOnly = true;
			columnRES_ACT_OVT_COST.ReadOnly = true;
			columnRES_REM_COST.ReadOnly = true;
			columnRES_REM_OVT_COST.ReadOnly = true;
			columnRES_WORK.ReadOnly = true;
			columnRES_ACT_WORK.ReadOnly = true;
			columnRES_ACT_OVT_WORK.ReadOnly = true;
			columnRES_OVT_WORK.ReadOnly = true;
			columnRES_REM_WORK.ReadOnly = true;
			columnRES_REM_OVT_WORK.ReadOnly = true;
			columnRES_REG_WORK.ReadOnly = true;
			columnRES_AVAIL_FROM.ReadOnly = true;
			columnRES_AVAIL_TO.ReadOnly = true;
			columnRES_HAS_NOTES.ReadOnly = true;
			columnRES_ASSN_START.ReadOnly = true;
			columnRES_ASSN_FINISH.ReadOnly = true;
			columnRES_ACWP.ReadOnly = true;
			columnRES_BCWP.ReadOnly = true;
			columnRES_BCWS.ReadOnly = true;
			columnRES_PCT_WORK_COMPLETE.ReadOnly = true;
			columnRES_HAS_LINKED_FIELDS.ReadOnly = true;
			columnRES_IS_OVERALLOCATED.ReadOnly = true;
			columnRES_IS_ENTERPRISE_RESOURCE.ReadOnly = true;
			columnResourceIsBudget.ReadOnly = true;
			columnRES_BUDGET_COST.ReadOnly = true;
			columnRES_BUDGET_WORK.ReadOnly = true;
			columnPROJ_NAME.ReadOnly = true;
			columnRES_NOTES.ReadOnly = true;
			columnRES_COST_VAR.ReadOnly = true;
			columnRES_CV.ReadOnly = true;
			columnResourceIsGeneric.ReadOnly = true;
			columnRES_SV.ReadOnly = true;
			columnRES_VAC.ReadOnly = true;
			columnRES_WORK_VAR.ReadOnly = true;
			columnRB_BASE_WORK.ReadOnly = true;
			columnRB_BASE_COST.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceRow NewProjectResourceRow()
		{
			return (ProjectResourceRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectResourceRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectResourceRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectResourceRowChanged != null)
			{
				this.ProjectResourceRowChanged(this, new ProjectResourceRowChangeEvent((ProjectResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectResourceRowChanging != null)
			{
				this.ProjectResourceRowChanging(this, new ProjectResourceRowChangeEvent((ProjectResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectResourceRowDeleted != null)
			{
				this.ProjectResourceRowDeleted(this, new ProjectResourceRowChangeEvent((ProjectResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectResourceRowDeleting != null)
			{
				this.ProjectResourceRowDeleting(this, new ProjectResourceRowChangeEvent((ProjectResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectResourceRow(ProjectResourceRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectResourceDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AssignmentDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnASSN_PARENT_UID;

		private DataColumn columnASSN_ACT_START;

		private DataColumn columnASSN_ACT_FINISH;

		private DataColumn columnASSN_WORK_CONTOUR;

		private DataColumn columnASSN_DELAY;

		private DataColumn columnASSN_LEVELING_DELAY;

		private DataColumn columnASSN_COST_RATE_TABLE;

		private DataColumn columnASSN_UNITS;

		private DataColumn columnASSN_WORK;

		private DataColumn columnASSN_ACT_WORK;

		private DataColumn columnASSN_REG_WORK;

		private DataColumn columnASSN_OVT_WORK;

		private DataColumn columnASSN_REM_WORK;

		private DataColumn columnASSN_ACT_OVT_WORK;

		private DataColumn columnASSN_REM_OVT_WORK;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnAB_WORK;

		private DataColumn columnAB_START;

		private DataColumn columnAB_FINISH;

		private DataColumn columnAB_COST_PER_USE;

		private DataColumn columnAB_COST;

		private DataColumn columnASSN_RESUME_DATE;

		private DataColumn columnASSN_STOP_DATE;

		private DataColumn columnASSN_ENTSUMPROJID;

		private DataColumn columnASSN_COST;

		private DataColumn columnASSN_ACT_COST;

		private DataColumn columnASSN_ACT_OVT_COST;

		private DataColumn columnASSN_REM_COST;

		private DataColumn columnASSN_REM_OVT_COST;

		private DataColumn columnASSN_OVT_COST;

		private DataColumn columnTASK_NAME;

		private DataColumn columnRES_NAME;

		private DataColumn columnASSN_PCT_WORK_COMPLETE;

		private DataColumn columnASSN_ACWP;

		private DataColumn columnASSN_BCWP;

		private DataColumn columnASSN_BCWS;

		private DataColumn columnASSN_BOOKING_TYPE;

		private DataColumn columnASSN_DEMAND_REQ;

		private DataColumn columnASSN_MATERIAL_RATE_FMT;

		private DataColumn columnASSN_DELAY_FMT;

		private DataColumn columnASSN_START_VAR;

		private DataColumn columnASSN_FINISH_VAR;

		private DataColumn columnASSN_HAS_LINKED_FIELDS;

		private DataColumn columnWASSN_LOCKDOWN_BY_MANAGER;

		private DataColumn columnWASSN_IS_NEW_ASSN;

		private DataColumn columnASSN_IS_CONFIRMED;

		private DataColumn columnASSN_IS_PUBLISHED;

		private DataColumn columnASSN_IS_OVERALLOCATED;

		private DataColumn columnASSN_RES_TYPE;

		private DataColumn columnASSN_RESPONSE_PENDING;

		private DataColumn columnASSN_UPDATE_NEEDED;

		private DataColumn columnRES_UID_OWNER;

		private DataColumn columnASSN_BUDGET_COST;

		private DataColumn columnASSN_BUDGET_WORK;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_OPT_CURRENCY_DIGITS;

		private DataColumn columnPROJ_OPT_CURRENCY_POSITION;

		private DataColumn columnPROJ_OPT_CURRENCY_SYMBOL;

		private DataColumn columnASSN_COST_VAR;

		private DataColumn columnASSN_CV;

		private DataColumn columnASSN_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnASSN_HYPERLINK_ADDRESS;

		private DataColumn columnAssignmentHyperlinkHref;

		private DataColumn columnASSN_NOTES;

		private DataColumn columnASSN_SV;

		private DataColumn columnASSN_VAC;

		private DataColumn columnASSN_WORK_VAR;

		private DataColumn columnRES_MATERIAL_LABEL;

		private DataColumn columnRES_BOOKING_TYPE;

		private DataColumn columnRES_TYPE;

		private DataColumn columnRES_GROUP;

		private DataColumn columnResourceIsGeneric;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PARENT_UIDColumn => columnASSN_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_STARTColumn => columnASSN_ACT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_FINISHColumn => columnASSN_ACT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORK_CONTOURColumn => columnASSN_WORK_CONTOUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DELAYColumn => columnASSN_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_LEVELING_DELAYColumn => columnASSN_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_RATE_TABLEColumn => columnASSN_COST_RATE_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UNITSColumn => columnASSN_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORKColumn => columnASSN_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_WORKColumn => columnASSN_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REG_WORKColumn => columnASSN_REG_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OVT_WORKColumn => columnASSN_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_WORKColumn => columnASSN_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_WORKColumn => columnASSN_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_OVT_WORKColumn => columnASSN_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_DATEColumn => columnASSN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_DATEColumn => columnASSN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_WORKColumn => columnAB_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_STARTColumn => columnAB_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_FINISHColumn => columnAB_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_COST_PER_USEColumn => columnAB_COST_PER_USE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_COSTColumn => columnAB_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RESUME_DATEColumn => columnASSN_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_STOP_DATEColumn => columnASSN_STOP_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ENTSUMPROJIDColumn => columnASSN_ENTSUMPROJID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COSTColumn => columnASSN_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_COSTColumn => columnASSN_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_COSTColumn => columnASSN_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_COSTColumn => columnASSN_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_OVT_COSTColumn => columnASSN_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OVT_COSTColumn => columnASSN_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PCT_WORK_COMPLETEColumn => columnASSN_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACWPColumn => columnASSN_ACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BCWPColumn => columnASSN_BCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BCWSColumn => columnASSN_BCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BOOKING_TYPEColumn => columnASSN_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DEMAND_REQColumn => columnASSN_DEMAND_REQ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_MATERIAL_RATE_FMTColumn => columnASSN_MATERIAL_RATE_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DELAY_FMTColumn => columnASSN_DELAY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_VARColumn => columnASSN_START_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_VARColumn => columnASSN_FINISH_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_HAS_LINKED_FIELDSColumn => columnASSN_HAS_LINKED_FIELDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_LOCKDOWN_BY_MANAGERColumn => columnWASSN_LOCKDOWN_BY_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_IS_NEW_ASSNColumn => columnWASSN_IS_NEW_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_CONFIRMEDColumn => columnASSN_IS_CONFIRMED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_PUBLISHEDColumn => columnASSN_IS_PUBLISHED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_OVERALLOCATEDColumn => columnASSN_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RES_TYPEColumn => columnASSN_RES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RESPONSE_PENDINGColumn => columnASSN_RESPONSE_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UPDATE_NEEDEDColumn => columnASSN_UPDATE_NEEDED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UID_OWNERColumn => columnRES_UID_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BUDGET_COSTColumn => columnASSN_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BUDGET_WORKColumn => columnASSN_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_DIGITSColumn => columnPROJ_OPT_CURRENCY_DIGITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_POSITIONColumn => columnPROJ_OPT_CURRENCY_POSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_SYMBOLColumn => columnPROJ_OPT_CURRENCY_SYMBOL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_VARColumn => columnASSN_COST_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_CVColumn => columnASSN_CV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_HYPERLINK_FRIENDLY_NAMEColumn => columnASSN_HYPERLINK_FRIENDLY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_HYPERLINK_ADDRESSColumn => columnASSN_HYPERLINK_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentHyperlinkHrefColumn => columnAssignmentHyperlinkHref;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_NOTESColumn => columnASSN_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_SVColumn => columnASSN_SV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_VACColumn => columnASSN_VAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORK_VARColumn => columnASSN_WORK_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_MATERIAL_LABELColumn => columnRES_MATERIAL_LABEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BOOKING_TYPEColumn => columnRES_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TYPEColumn => columnRES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_GROUPColumn => columnRES_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceIsGenericColumn => columnResourceIsGeneric;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow this[int index] => (AssignmentRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentRowChangeEventHandler AssignmentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentRowChangeEventHandler AssignmentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentRowChangeEventHandler AssignmentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentRowChangeEventHandler AssignmentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDataTable()
		{
			base.TableName = "Assignment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected AssignmentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentRow(AssignmentRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow AddAssignmentRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid PROJ_UID, Guid TASK_UID, Guid ASSN_UID, Guid RES_UID, Guid ASSN_PARENT_UID, DateTime ASSN_ACT_START, DateTime ASSN_ACT_FINISH, int ASSN_WORK_CONTOUR, int ASSN_DELAY, int ASSN_LEVELING_DELAY, int ASSN_COST_RATE_TABLE, double ASSN_UNITS, double ASSN_WORK, double ASSN_ACT_WORK, double ASSN_REG_WORK, double ASSN_OVT_WORK, double ASSN_REM_WORK, double ASSN_ACT_OVT_WORK, double ASSN_REM_OVT_WORK, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, double AB_WORK, DateTime AB_START, DateTime AB_FINISH, double AB_COST_PER_USE, double AB_COST, DateTime ASSN_RESUME_DATE, DateTime ASSN_STOP_DATE, int ASSN_ENTSUMPROJID, double ASSN_COST, double ASSN_ACT_COST, double ASSN_ACT_OVT_COST, double ASSN_REM_COST, double ASSN_REM_OVT_COST, double ASSN_OVT_COST, string TASK_NAME, string RES_NAME, int ASSN_PCT_WORK_COMPLETE, double ASSN_ACWP, double ASSN_BCWP, double ASSN_BCWS, short ASSN_BOOKING_TYPE, byte ASSN_DEMAND_REQ, short ASSN_MATERIAL_RATE_FMT, short ASSN_DELAY_FMT, int ASSN_START_VAR, int ASSN_FINISH_VAR, bool ASSN_HAS_LINKED_FIELDS, bool WASSN_LOCKDOWN_BY_MANAGER, bool WASSN_IS_NEW_ASSN, bool ASSN_IS_CONFIRMED, bool ASSN_IS_PUBLISHED, bool ASSN_IS_OVERALLOCATED, bool ASSN_RES_TYPE, bool ASSN_RESPONSE_PENDING, bool ASSN_UPDATE_NEEDED, Guid RES_UID_OWNER, double ASSN_BUDGET_COST, double ASSN_BUDGET_WORK, string PROJ_NAME, int PROJ_OPT_CURRENCY_DIGITS, int PROJ_OPT_CURRENCY_POSITION, string PROJ_OPT_CURRENCY_SYMBOL, double ASSN_COST_VAR, double ASSN_CV, string ASSN_HYPERLINK_FRIENDLY_NAME, string ASSN_HYPERLINK_ADDRESS, string AssignmentHyperlinkHref, string ASSN_NOTES, double ASSN_SV, double ASSN_VAC, double ASSN_WORK_VAR, string RES_MATERIAL_LABEL, int RES_BOOKING_TYPE, int RES_TYPE, string RES_GROUP, bool ResourceIsGeneric, DateTime MOD_DATE, DateTime CREATED_DATE)
		{
			AssignmentRow assignmentRow = (AssignmentRow)NewRow();
			object[] itemArray = new object[81]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, PROJ_UID, TASK_UID, ASSN_UID, RES_UID, ASSN_PARENT_UID, ASSN_ACT_START, ASSN_ACT_FINISH, ASSN_WORK_CONTOUR,
				ASSN_DELAY, ASSN_LEVELING_DELAY, ASSN_COST_RATE_TABLE, ASSN_UNITS, ASSN_WORK, ASSN_ACT_WORK, ASSN_REG_WORK, ASSN_OVT_WORK, ASSN_REM_WORK, ASSN_ACT_OVT_WORK,
				ASSN_REM_OVT_WORK, ASSN_START_DATE, ASSN_FINISH_DATE, AB_WORK, AB_START, AB_FINISH, AB_COST_PER_USE, AB_COST, ASSN_RESUME_DATE, ASSN_STOP_DATE,
				ASSN_ENTSUMPROJID, ASSN_COST, ASSN_ACT_COST, ASSN_ACT_OVT_COST, ASSN_REM_COST, ASSN_REM_OVT_COST, ASSN_OVT_COST, TASK_NAME, RES_NAME, ASSN_PCT_WORK_COMPLETE,
				ASSN_ACWP, ASSN_BCWP, ASSN_BCWS, ASSN_BOOKING_TYPE, ASSN_DEMAND_REQ, ASSN_MATERIAL_RATE_FMT, ASSN_DELAY_FMT, ASSN_START_VAR, ASSN_FINISH_VAR, ASSN_HAS_LINKED_FIELDS,
				WASSN_LOCKDOWN_BY_MANAGER, WASSN_IS_NEW_ASSN, ASSN_IS_CONFIRMED, ASSN_IS_PUBLISHED, ASSN_IS_OVERALLOCATED, ASSN_RES_TYPE, ASSN_RESPONSE_PENDING, ASSN_UPDATE_NEEDED, RES_UID_OWNER, ASSN_BUDGET_COST,
				ASSN_BUDGET_WORK, PROJ_NAME, PROJ_OPT_CURRENCY_DIGITS, PROJ_OPT_CURRENCY_POSITION, PROJ_OPT_CURRENCY_SYMBOL, ASSN_COST_VAR, ASSN_CV, ASSN_HYPERLINK_FRIENDLY_NAME, ASSN_HYPERLINK_ADDRESS, AssignmentHyperlinkHref,
				ASSN_NOTES, ASSN_SV, ASSN_VAC, ASSN_WORK_VAR, RES_MATERIAL_LABEL, RES_BOOKING_TYPE, RES_TYPE, RES_GROUP, ResourceIsGeneric, MOD_DATE,
				CREATED_DATE
			};
			assignmentRow.ItemArray = itemArray;
			base.Rows.Add(assignmentRow);
			return assignmentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			AssignmentDataTable assignmentDataTable = (AssignmentDataTable)base.Clone();
			assignmentDataTable.InitVars();
			return assignmentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnASSN_PARENT_UID = base.Columns["ASSN_PARENT_UID"];
			columnASSN_ACT_START = base.Columns["ASSN_ACT_START"];
			columnASSN_ACT_FINISH = base.Columns["ASSN_ACT_FINISH"];
			columnASSN_WORK_CONTOUR = base.Columns["ASSN_WORK_CONTOUR"];
			columnASSN_DELAY = base.Columns["ASSN_DELAY"];
			columnASSN_LEVELING_DELAY = base.Columns["ASSN_LEVELING_DELAY"];
			columnASSN_COST_RATE_TABLE = base.Columns["ASSN_COST_RATE_TABLE"];
			columnASSN_UNITS = base.Columns["ASSN_UNITS"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnASSN_ACT_WORK = base.Columns["ASSN_ACT_WORK"];
			columnASSN_REG_WORK = base.Columns["ASSN_REG_WORK"];
			columnASSN_OVT_WORK = base.Columns["ASSN_OVT_WORK"];
			columnASSN_REM_WORK = base.Columns["ASSN_REM_WORK"];
			columnASSN_ACT_OVT_WORK = base.Columns["ASSN_ACT_OVT_WORK"];
			columnASSN_REM_OVT_WORK = base.Columns["ASSN_REM_OVT_WORK"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnAB_WORK = base.Columns["AB_WORK"];
			columnAB_START = base.Columns["AB_START"];
			columnAB_FINISH = base.Columns["AB_FINISH"];
			columnAB_COST_PER_USE = base.Columns["AB_COST_PER_USE"];
			columnAB_COST = base.Columns["AB_COST"];
			columnASSN_RESUME_DATE = base.Columns["ASSN_RESUME_DATE"];
			columnASSN_STOP_DATE = base.Columns["ASSN_STOP_DATE"];
			columnASSN_ENTSUMPROJID = base.Columns["ASSN_ENTSUMPROJID"];
			columnASSN_COST = base.Columns["ASSN_COST"];
			columnASSN_ACT_COST = base.Columns["ASSN_ACT_COST"];
			columnASSN_ACT_OVT_COST = base.Columns["ASSN_ACT_OVT_COST"];
			columnASSN_REM_COST = base.Columns["ASSN_REM_COST"];
			columnASSN_REM_OVT_COST = base.Columns["ASSN_REM_OVT_COST"];
			columnASSN_OVT_COST = base.Columns["ASSN_OVT_COST"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnASSN_PCT_WORK_COMPLETE = base.Columns["ASSN_PCT_WORK_COMPLETE"];
			columnASSN_ACWP = base.Columns["ASSN_ACWP"];
			columnASSN_BCWP = base.Columns["ASSN_BCWP"];
			columnASSN_BCWS = base.Columns["ASSN_BCWS"];
			columnASSN_BOOKING_TYPE = base.Columns["ASSN_BOOKING_TYPE"];
			columnASSN_DEMAND_REQ = base.Columns["ASSN_DEMAND_REQ"];
			columnASSN_MATERIAL_RATE_FMT = base.Columns["ASSN_MATERIAL_RATE_FMT"];
			columnASSN_DELAY_FMT = base.Columns["ASSN_DELAY_FMT"];
			columnASSN_START_VAR = base.Columns["ASSN_START_VAR"];
			columnASSN_FINISH_VAR = base.Columns["ASSN_FINISH_VAR"];
			columnASSN_HAS_LINKED_FIELDS = base.Columns["ASSN_HAS_LINKED_FIELDS"];
			columnWASSN_LOCKDOWN_BY_MANAGER = base.Columns["WASSN_LOCKDOWN_BY_MANAGER"];
			columnWASSN_IS_NEW_ASSN = base.Columns["WASSN_IS_NEW_ASSN"];
			columnASSN_IS_CONFIRMED = base.Columns["ASSN_IS_CONFIRMED"];
			columnASSN_IS_PUBLISHED = base.Columns["ASSN_IS_PUBLISHED"];
			columnASSN_IS_OVERALLOCATED = base.Columns["ASSN_IS_OVERALLOCATED"];
			columnASSN_RES_TYPE = base.Columns["ASSN_RES_TYPE"];
			columnASSN_RESPONSE_PENDING = base.Columns["ASSN_RESPONSE_PENDING"];
			columnASSN_UPDATE_NEEDED = base.Columns["ASSN_UPDATE_NEEDED"];
			columnRES_UID_OWNER = base.Columns["RES_UID_OWNER"];
			columnASSN_BUDGET_COST = base.Columns["ASSN_BUDGET_COST"];
			columnASSN_BUDGET_WORK = base.Columns["ASSN_BUDGET_WORK"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_OPT_CURRENCY_DIGITS = base.Columns["PROJ_OPT_CURRENCY_DIGITS"];
			columnPROJ_OPT_CURRENCY_POSITION = base.Columns["PROJ_OPT_CURRENCY_POSITION"];
			columnPROJ_OPT_CURRENCY_SYMBOL = base.Columns["PROJ_OPT_CURRENCY_SYMBOL"];
			columnASSN_COST_VAR = base.Columns["ASSN_COST_VAR"];
			columnASSN_CV = base.Columns["ASSN_CV"];
			columnASSN_HYPERLINK_FRIENDLY_NAME = base.Columns["ASSN_HYPERLINK_FRIENDLY_NAME"];
			columnASSN_HYPERLINK_ADDRESS = base.Columns["ASSN_HYPERLINK_ADDRESS"];
			columnAssignmentHyperlinkHref = base.Columns["AssignmentHyperlinkHref"];
			columnASSN_NOTES = base.Columns["ASSN_NOTES"];
			columnASSN_SV = base.Columns["ASSN_SV"];
			columnASSN_VAC = base.Columns["ASSN_VAC"];
			columnASSN_WORK_VAR = base.Columns["ASSN_WORK_VAR"];
			columnRES_MATERIAL_LABEL = base.Columns["RES_MATERIAL_LABEL"];
			columnRES_BOOKING_TYPE = base.Columns["RES_BOOKING_TYPE"];
			columnRES_TYPE = base.Columns["RES_TYPE"];
			columnRES_GROUP = base.Columns["RES_GROUP"];
			columnResourceIsGeneric = base.Columns["ResourceIsGeneric"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnASSN_PARENT_UID = new DataColumn("ASSN_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_PARENT_UID);
			columnASSN_ACT_START = new DataColumn("ASSN_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_START);
			columnASSN_ACT_FINISH = new DataColumn("ASSN_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_FINISH);
			columnASSN_WORK_CONTOUR = new DataColumn("ASSN_WORK_CONTOUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK_CONTOUR);
			columnASSN_DELAY = new DataColumn("ASSN_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_DELAY);
			columnASSN_LEVELING_DELAY = new DataColumn("ASSN_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_LEVELING_DELAY);
			columnASSN_COST_RATE_TABLE = new DataColumn("ASSN_COST_RATE_TABLE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_RATE_TABLE);
			columnASSN_UNITS = new DataColumn("ASSN_UNITS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_UNITS);
			columnASSN_WORK = new DataColumn("ASSN_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK);
			columnASSN_ACT_WORK = new DataColumn("ASSN_ACT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_WORK);
			columnASSN_REG_WORK = new DataColumn("ASSN_REG_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REG_WORK);
			columnASSN_OVT_WORK = new DataColumn("ASSN_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_OVT_WORK);
			columnASSN_REM_WORK = new DataColumn("ASSN_REM_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_WORK);
			columnASSN_ACT_OVT_WORK = new DataColumn("ASSN_ACT_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_WORK);
			columnASSN_REM_OVT_WORK = new DataColumn("ASSN_REM_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_WORK);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnAB_WORK = new DataColumn("AB_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnAB_WORK);
			columnAB_START = new DataColumn("AB_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAB_START);
			columnAB_FINISH = new DataColumn("AB_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAB_FINISH);
			columnAB_COST_PER_USE = new DataColumn("AB_COST_PER_USE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnAB_COST_PER_USE);
			columnAB_COST = new DataColumn("AB_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnAB_COST);
			columnASSN_RESUME_DATE = new DataColumn("ASSN_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESUME_DATE);
			columnASSN_STOP_DATE = new DataColumn("ASSN_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_STOP_DATE);
			columnASSN_ENTSUMPROJID = new DataColumn("ASSN_ENTSUMPROJID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_ENTSUMPROJID);
			columnASSN_COST = new DataColumn("ASSN_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST);
			columnASSN_ACT_COST = new DataColumn("ASSN_ACT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_COST);
			columnASSN_ACT_OVT_COST = new DataColumn("ASSN_ACT_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_COST);
			columnASSN_REM_COST = new DataColumn("ASSN_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_COST);
			columnASSN_REM_OVT_COST = new DataColumn("ASSN_REM_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_COST);
			columnASSN_OVT_COST = new DataColumn("ASSN_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_OVT_COST);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnASSN_PCT_WORK_COMPLETE = new DataColumn("ASSN_PCT_WORK_COMPLETE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_PCT_WORK_COMPLETE);
			columnASSN_ACWP = new DataColumn("ASSN_ACWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACWP);
			columnASSN_BCWP = new DataColumn("ASSN_BCWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_BCWP);
			columnASSN_BCWS = new DataColumn("ASSN_BCWS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_BCWS);
			columnASSN_BOOKING_TYPE = new DataColumn("ASSN_BOOKING_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_BOOKING_TYPE);
			columnASSN_DEMAND_REQ = new DataColumn("ASSN_DEMAND_REQ", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_DEMAND_REQ);
			columnASSN_MATERIAL_RATE_FMT = new DataColumn("ASSN_MATERIAL_RATE_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_MATERIAL_RATE_FMT);
			columnASSN_DELAY_FMT = new DataColumn("ASSN_DELAY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_DELAY_FMT);
			columnASSN_START_VAR = new DataColumn("ASSN_START_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_VAR);
			columnASSN_FINISH_VAR = new DataColumn("ASSN_FINISH_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_VAR);
			columnASSN_HAS_LINKED_FIELDS = new DataColumn("ASSN_HAS_LINKED_FIELDS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_HAS_LINKED_FIELDS);
			columnWASSN_LOCKDOWN_BY_MANAGER = new DataColumn("WASSN_LOCKDOWN_BY_MANAGER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_LOCKDOWN_BY_MANAGER);
			columnWASSN_IS_NEW_ASSN = new DataColumn("WASSN_IS_NEW_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_IS_NEW_ASSN);
			columnASSN_IS_CONFIRMED = new DataColumn("ASSN_IS_CONFIRMED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_CONFIRMED);
			columnASSN_IS_PUBLISHED = new DataColumn("ASSN_IS_PUBLISHED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_PUBLISHED);
			columnASSN_IS_OVERALLOCATED = new DataColumn("ASSN_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_OVERALLOCATED);
			columnASSN_RES_TYPE = new DataColumn("ASSN_RES_TYPE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_RES_TYPE);
			columnASSN_RESPONSE_PENDING = new DataColumn("ASSN_RESPONSE_PENDING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESPONSE_PENDING);
			columnASSN_UPDATE_NEEDED = new DataColumn("ASSN_UPDATE_NEEDED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_UPDATE_NEEDED);
			columnRES_UID_OWNER = new DataColumn("RES_UID_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID_OWNER);
			columnASSN_BUDGET_COST = new DataColumn("ASSN_BUDGET_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_BUDGET_COST);
			columnASSN_BUDGET_WORK = new DataColumn("ASSN_BUDGET_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_BUDGET_WORK);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_OPT_CURRENCY_DIGITS = new DataColumn("PROJ_OPT_CURRENCY_DIGITS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_DIGITS);
			columnPROJ_OPT_CURRENCY_POSITION = new DataColumn("PROJ_OPT_CURRENCY_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_POSITION);
			columnPROJ_OPT_CURRENCY_SYMBOL = new DataColumn("PROJ_OPT_CURRENCY_SYMBOL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_SYMBOL);
			columnASSN_COST_VAR = new DataColumn("ASSN_COST_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_VAR);
			columnASSN_CV = new DataColumn("ASSN_CV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_CV);
			columnASSN_HYPERLINK_FRIENDLY_NAME = new DataColumn("ASSN_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_HYPERLINK_FRIENDLY_NAME);
			columnASSN_HYPERLINK_ADDRESS = new DataColumn("ASSN_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_HYPERLINK_ADDRESS);
			columnAssignmentHyperlinkHref = new DataColumn("AssignmentHyperlinkHref", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAssignmentHyperlinkHref);
			columnASSN_NOTES = new DataColumn("ASSN_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_NOTES);
			columnASSN_SV = new DataColumn("ASSN_SV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_SV);
			columnASSN_VAC = new DataColumn("ASSN_VAC", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_VAC);
			columnASSN_WORK_VAR = new DataColumn("ASSN_WORK_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK_VAR);
			columnRES_MATERIAL_LABEL = new DataColumn("RES_MATERIAL_LABEL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_MATERIAL_LABEL);
			columnRES_BOOKING_TYPE = new DataColumn("RES_BOOKING_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_BOOKING_TYPE);
			columnRES_TYPE = new DataColumn("RES_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_TYPE);
			columnRES_GROUP = new DataColumn("RES_GROUP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_GROUP);
			columnResourceIsGeneric = new DataColumn("ResourceIsGeneric", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceIsGeneric);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnASSN_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnASSN_PARENT_UID.ReadOnly = true;
			columnASSN_WORK_CONTOUR.ReadOnly = true;
			columnASSN_DELAY.ReadOnly = true;
			columnASSN_LEVELING_DELAY.ReadOnly = true;
			columnASSN_START_DATE.ReadOnly = true;
			columnASSN_FINISH_DATE.ReadOnly = true;
			columnAB_WORK.ReadOnly = true;
			columnAB_START.ReadOnly = true;
			columnAB_FINISH.ReadOnly = true;
			columnAB_COST_PER_USE.ReadOnly = true;
			columnAB_COST.ReadOnly = true;
			columnASSN_RESUME_DATE.ReadOnly = true;
			columnASSN_STOP_DATE.ReadOnly = true;
			columnASSN_ENTSUMPROJID.ReadOnly = true;
			columnASSN_REM_COST.ReadOnly = true;
			columnASSN_REM_OVT_COST.ReadOnly = true;
			columnASSN_OVT_COST.ReadOnly = true;
			columnTASK_NAME.ReadOnly = true;
			columnRES_NAME.ReadOnly = true;
			columnASSN_ACWP.ReadOnly = true;
			columnASSN_BCWP.ReadOnly = true;
			columnASSN_BCWS.ReadOnly = true;
			columnASSN_DELAY_FMT.ReadOnly = true;
			columnASSN_START_VAR.ReadOnly = true;
			columnASSN_FINISH_VAR.ReadOnly = true;
			columnWASSN_LOCKDOWN_BY_MANAGER.AllowDBNull = false;
			columnWASSN_LOCKDOWN_BY_MANAGER.DefaultValue = false;
			columnWASSN_IS_NEW_ASSN.AllowDBNull = false;
			columnWASSN_IS_NEW_ASSN.DefaultValue = false;
			columnASSN_IS_CONFIRMED.ReadOnly = true;
			columnASSN_IS_PUBLISHED.ReadOnly = true;
			columnASSN_IS_OVERALLOCATED.ReadOnly = true;
			columnASSN_RESPONSE_PENDING.ReadOnly = true;
			columnASSN_UPDATE_NEEDED.ReadOnly = true;
			columnPROJ_NAME.ReadOnly = true;
			columnASSN_COST_VAR.ReadOnly = true;
			columnASSN_CV.ReadOnly = true;
			columnASSN_HYPERLINK_FRIENDLY_NAME.ReadOnly = true;
			columnASSN_HYPERLINK_ADDRESS.ReadOnly = true;
			columnAssignmentHyperlinkHref.ReadOnly = true;
			columnASSN_NOTES.ReadOnly = true;
			columnASSN_SV.ReadOnly = true;
			columnASSN_VAC.ReadOnly = true;
			columnASSN_WORK_VAR.ReadOnly = true;
			columnResourceIsGeneric.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow NewAssignmentRow()
		{
			return (AssignmentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentRowChanged != null)
			{
				this.AssignmentRowChanged(this, new AssignmentRowChangeEvent((AssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentRowChanging != null)
			{
				this.AssignmentRowChanging(this, new AssignmentRowChangeEvent((AssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentRowDeleted != null)
			{
				this.AssignmentRowDeleted(this, new AssignmentRowChangeEvent((AssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentRowDeleting != null)
			{
				this.AssignmentRowDeleting(this, new AssignmentRowChangeEvent((AssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentRow(AssignmentRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class DependencyDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnLINK_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnLINK_PRED_UID;

		private DataColumn columnLINK_SUCC_UID;

		private DataColumn columnLINK_TYPE;

		private DataColumn columnLINK_LAG;

		private DataColumn columnLINK_LAG_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_UIDColumn => columnLINK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_PRED_UIDColumn => columnLINK_PRED_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_SUCC_UIDColumn => columnLINK_SUCC_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_TYPEColumn => columnLINK_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_LAGColumn => columnLINK_LAG;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_LAG_FMTColumn => columnLINK_LAG_FMT;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DependencyRow this[int index] => (DependencyRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DependencyRowChangeEventHandler DependencyRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DependencyRowChangeEventHandler DependencyRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DependencyRowChangeEventHandler DependencyRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DependencyRowChangeEventHandler DependencyRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DependencyDataTable()
		{
			base.TableName = "Dependency";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DependencyDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected DependencyDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDependencyRow(DependencyRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DependencyRow AddDependencyRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid LINK_UID, Guid PROJ_UID, Guid LINK_PRED_UID, Guid LINK_SUCC_UID, int LINK_TYPE, int LINK_LAG, int LINK_LAG_FMT)
		{
			DependencyRow dependencyRow = (DependencyRow)NewRow();
			object[] itemArray = new object[9] { UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, LINK_UID, PROJ_UID, LINK_PRED_UID, LINK_SUCC_UID, LINK_TYPE, LINK_LAG, LINK_LAG_FMT };
			dependencyRow.ItemArray = itemArray;
			base.Rows.Add(dependencyRow);
			return dependencyRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			DependencyDataTable dependencyDataTable = (DependencyDataTable)base.Clone();
			dependencyDataTable.InitVars();
			return dependencyDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DependencyDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnLINK_UID = base.Columns["LINK_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnLINK_PRED_UID = base.Columns["LINK_PRED_UID"];
			columnLINK_SUCC_UID = base.Columns["LINK_SUCC_UID"];
			columnLINK_TYPE = base.Columns["LINK_TYPE"];
			columnLINK_LAG = base.Columns["LINK_LAG"];
			columnLINK_LAG_FMT = base.Columns["LINK_LAG_FMT"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnLINK_UID = new DataColumn("LINK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLINK_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnLINK_PRED_UID = new DataColumn("LINK_PRED_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLINK_PRED_UID);
			columnLINK_SUCC_UID = new DataColumn("LINK_SUCC_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLINK_SUCC_UID);
			columnLINK_TYPE = new DataColumn("LINK_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLINK_TYPE);
			columnLINK_LAG = new DataColumn("LINK_LAG", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLINK_LAG);
			columnLINK_LAG_FMT = new DataColumn("LINK_LAG_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLINK_LAG_FMT);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnLINK_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DependencyRow NewDependencyRow()
		{
			return (DependencyRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DependencyRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DependencyRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DependencyRowChanged != null)
			{
				this.DependencyRowChanged(this, new DependencyRowChangeEvent((DependencyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DependencyRowChanging != null)
			{
				this.DependencyRowChanging(this, new DependencyRowChangeEvent((DependencyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DependencyRowDeleted != null)
			{
				this.DependencyRowDeleted(this, new DependencyRowChangeEvent((DependencyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DependencyRowDeleting != null)
			{
				this.DependencyRowDeleting(this, new DependencyRowChangeEvent((DependencyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDependencyRow(DependencyRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DependencyDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class EngagementsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnEGMT_UID;

		private DataColumn columnEGMT_NAME;

		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_NAME;

		private DataColumn columnLAST_MODIFIED_BY_RES_UID;

		private DataColumn columnLAST_MODIFIED_BY_RES_NAME;

		private DataColumn columnSUBMITTER_RES_UID;

		private DataColumn columnSUBMITTER_RES_NAME;

		private DataColumn columnREVIEWER_RES_UID;

		private DataColumn columnREVIEWER_RES_NAME;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnSUBMITTED_DATE;

		private DataColumn columnREVIEWED_DATE;

		private DataColumn columnLAST_MODIFIED_DATE;

		private DataColumn columnDRAFT_START_DATE;

		private DataColumn columnDRAFT_FINISH_DATE;

		private DataColumn columnDRAFT_MAX_UNITS;

		private DataColumn columnDRAFT_WORK;

		private DataColumn columnPROPOSED_START_DATE;

		private DataColumn columnPROPOSED_FINISH_DATE;

		private DataColumn columnPROPOSED_MAX_UNITS;

		private DataColumn columnPROPOSED_WORK;

		private DataColumn columnCOMMITTED_START_DATE;

		private DataColumn columnCOMMITTED_FINISH_DATE;

		private DataColumn columnCOMMITTED_MAX_UNITS;

		private DataColumn columnCOMMITTED_WORK;

		private DataColumn columnSTATUS;

		private DataColumn columnDRAFT_REV_COUNTER;

		private DataColumn columnPROPOSED_REV_COUNTER;

		private DataColumn columnCOMMITTED_REV_COUNTER;

		private DataColumn columnEGMT_PROPOSED_CUSTOM_CONTOUR;

		private DataColumn columnEGMT_COMMITTED_CUSTOM_CONTOUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EGMT_UIDColumn => columnEGMT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EGMT_NAMEColumn => columnEGMT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_MODIFIED_BY_RES_UIDColumn => columnLAST_MODIFIED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_MODIFIED_BY_RES_NAMEColumn => columnLAST_MODIFIED_BY_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SUBMITTER_RES_UIDColumn => columnSUBMITTER_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SUBMITTER_RES_NAMEColumn => columnSUBMITTER_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REVIEWER_RES_UIDColumn => columnREVIEWER_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REVIEWER_RES_NAMEColumn => columnREVIEWER_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SUBMITTED_DATEColumn => columnSUBMITTED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REVIEWED_DATEColumn => columnREVIEWED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_MODIFIED_DATEColumn => columnLAST_MODIFIED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRAFT_START_DATEColumn => columnDRAFT_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRAFT_FINISH_DATEColumn => columnDRAFT_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRAFT_MAX_UNITSColumn => columnDRAFT_MAX_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRAFT_WORKColumn => columnDRAFT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROPOSED_START_DATEColumn => columnPROPOSED_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROPOSED_FINISH_DATEColumn => columnPROPOSED_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROPOSED_MAX_UNITSColumn => columnPROPOSED_MAX_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROPOSED_WORKColumn => columnPROPOSED_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMITTED_START_DATEColumn => columnCOMMITTED_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMITTED_FINISH_DATEColumn => columnCOMMITTED_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMITTED_MAX_UNITSColumn => columnCOMMITTED_MAX_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMITTED_WORKColumn => columnCOMMITTED_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STATUSColumn => columnSTATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRAFT_REV_COUNTERColumn => columnDRAFT_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROPOSED_REV_COUNTERColumn => columnPROPOSED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMITTED_REV_COUNTERColumn => columnCOMMITTED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EGMT_PROPOSED_CUSTOM_CONTOURColumn => columnEGMT_PROPOSED_CUSTOM_CONTOUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EGMT_COMMITTED_CUSTOM_CONTOURColumn => columnEGMT_COMMITTED_CUSTOM_CONTOUR;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsRow this[int index] => (EngagementsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementsRowChangeEventHandler EngagementsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementsRowChangeEventHandler EngagementsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementsRowChangeEventHandler EngagementsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementsRowChangeEventHandler EngagementsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsDataTable()
		{
			base.TableName = "Engagements";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EngagementsDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected EngagementsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEngagementsRow(EngagementsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsRow AddEngagementsRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid EGMT_UID, string EGMT_NAME, Guid PROJ_UID, string PROJ_NAME, Guid RES_UID, string RES_NAME, Guid LAST_MODIFIED_BY_RES_UID, string LAST_MODIFIED_BY_RES_NAME, Guid SUBMITTER_RES_UID, string SUBMITTER_RES_NAME, Guid REVIEWER_RES_UID, string REVIEWER_RES_NAME, DateTime CREATED_DATE, DateTime SUBMITTED_DATE, DateTime REVIEWED_DATE, DateTime LAST_MODIFIED_DATE, DateTime DRAFT_START_DATE, DateTime DRAFT_FINISH_DATE, decimal DRAFT_MAX_UNITS, decimal DRAFT_WORK, DateTime PROPOSED_START_DATE, DateTime PROPOSED_FINISH_DATE, decimal PROPOSED_MAX_UNITS, decimal PROPOSED_WORK, DateTime COMMITTED_START_DATE, DateTime COMMITTED_FINISH_DATE, decimal COMMITTED_MAX_UNITS, decimal COMMITTED_WORK, byte STATUS, int DRAFT_REV_COUNTER, int PROPOSED_REV_COUNTER, int COMMITTED_REV_COUNTER, bool EGMT_PROPOSED_CUSTOM_CONTOUR, bool EGMT_COMMITTED_CUSTOM_CONTOUR)
		{
			EngagementsRow engagementsRow = (EngagementsRow)NewRow();
			object[] itemArray = new object[36]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, EGMT_UID, EGMT_NAME, PROJ_UID, PROJ_NAME, RES_UID, RES_NAME, LAST_MODIFIED_BY_RES_UID, LAST_MODIFIED_BY_RES_NAME,
				SUBMITTER_RES_UID, SUBMITTER_RES_NAME, REVIEWER_RES_UID, REVIEWER_RES_NAME, CREATED_DATE, SUBMITTED_DATE, REVIEWED_DATE, LAST_MODIFIED_DATE, DRAFT_START_DATE, DRAFT_FINISH_DATE,
				DRAFT_MAX_UNITS, DRAFT_WORK, PROPOSED_START_DATE, PROPOSED_FINISH_DATE, PROPOSED_MAX_UNITS, PROPOSED_WORK, COMMITTED_START_DATE, COMMITTED_FINISH_DATE, COMMITTED_MAX_UNITS, COMMITTED_WORK,
				STATUS, DRAFT_REV_COUNTER, PROPOSED_REV_COUNTER, COMMITTED_REV_COUNTER, EGMT_PROPOSED_CUSTOM_CONTOUR, EGMT_COMMITTED_CUSTOM_CONTOUR
			};
			engagementsRow.ItemArray = itemArray;
			base.Rows.Add(engagementsRow);
			return engagementsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			EngagementsDataTable engagementsDataTable = (EngagementsDataTable)base.Clone();
			engagementsDataTable.InitVars();
			return engagementsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EngagementsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnEGMT_UID = base.Columns["EGMT_UID"];
			columnEGMT_NAME = base.Columns["EGMT_NAME"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnLAST_MODIFIED_BY_RES_UID = base.Columns["LAST_MODIFIED_BY_RES_UID"];
			columnLAST_MODIFIED_BY_RES_NAME = base.Columns["LAST_MODIFIED_BY_RES_NAME"];
			columnSUBMITTER_RES_UID = base.Columns["SUBMITTER_RES_UID"];
			columnSUBMITTER_RES_NAME = base.Columns["SUBMITTER_RES_NAME"];
			columnREVIEWER_RES_UID = base.Columns["REVIEWER_RES_UID"];
			columnREVIEWER_RES_NAME = base.Columns["REVIEWER_RES_NAME"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnSUBMITTED_DATE = base.Columns["SUBMITTED_DATE"];
			columnREVIEWED_DATE = base.Columns["REVIEWED_DATE"];
			columnLAST_MODIFIED_DATE = base.Columns["LAST_MODIFIED_DATE"];
			columnDRAFT_START_DATE = base.Columns["DRAFT_START_DATE"];
			columnDRAFT_FINISH_DATE = base.Columns["DRAFT_FINISH_DATE"];
			columnDRAFT_MAX_UNITS = base.Columns["DRAFT_MAX_UNITS"];
			columnDRAFT_WORK = base.Columns["DRAFT_WORK"];
			columnPROPOSED_START_DATE = base.Columns["PROPOSED_START_DATE"];
			columnPROPOSED_FINISH_DATE = base.Columns["PROPOSED_FINISH_DATE"];
			columnPROPOSED_MAX_UNITS = base.Columns["PROPOSED_MAX_UNITS"];
			columnPROPOSED_WORK = base.Columns["PROPOSED_WORK"];
			columnCOMMITTED_START_DATE = base.Columns["COMMITTED_START_DATE"];
			columnCOMMITTED_FINISH_DATE = base.Columns["COMMITTED_FINISH_DATE"];
			columnCOMMITTED_MAX_UNITS = base.Columns["COMMITTED_MAX_UNITS"];
			columnCOMMITTED_WORK = base.Columns["COMMITTED_WORK"];
			columnSTATUS = base.Columns["STATUS"];
			columnDRAFT_REV_COUNTER = base.Columns["DRAFT_REV_COUNTER"];
			columnPROPOSED_REV_COUNTER = base.Columns["PROPOSED_REV_COUNTER"];
			columnCOMMITTED_REV_COUNTER = base.Columns["COMMITTED_REV_COUNTER"];
			columnEGMT_PROPOSED_CUSTOM_CONTOUR = base.Columns["EGMT_PROPOSED_CUSTOM_CONTOUR"];
			columnEGMT_COMMITTED_CUSTOM_CONTOUR = base.Columns["EGMT_COMMITTED_CUSTOM_CONTOUR"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnEGMT_UID = new DataColumn("EGMT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEGMT_UID);
			columnEGMT_NAME = new DataColumn("EGMT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEGMT_NAME);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnLAST_MODIFIED_BY_RES_UID = new DataColumn("LAST_MODIFIED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLAST_MODIFIED_BY_RES_UID);
			columnLAST_MODIFIED_BY_RES_NAME = new DataColumn("LAST_MODIFIED_BY_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLAST_MODIFIED_BY_RES_NAME);
			columnSUBMITTER_RES_UID = new DataColumn("SUBMITTER_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSUBMITTER_RES_UID);
			columnSUBMITTER_RES_NAME = new DataColumn("SUBMITTER_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSUBMITTER_RES_NAME);
			columnREVIEWER_RES_UID = new DataColumn("REVIEWER_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnREVIEWER_RES_UID);
			columnREVIEWER_RES_NAME = new DataColumn("REVIEWER_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnREVIEWER_RES_NAME);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnSUBMITTED_DATE = new DataColumn("SUBMITTED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSUBMITTED_DATE);
			columnREVIEWED_DATE = new DataColumn("REVIEWED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnREVIEWED_DATE);
			columnLAST_MODIFIED_DATE = new DataColumn("LAST_MODIFIED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnLAST_MODIFIED_DATE);
			columnDRAFT_START_DATE = new DataColumn("DRAFT_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDRAFT_START_DATE);
			columnDRAFT_FINISH_DATE = new DataColumn("DRAFT_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDRAFT_FINISH_DATE);
			columnDRAFT_MAX_UNITS = new DataColumn("DRAFT_MAX_UNITS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnDRAFT_MAX_UNITS);
			columnDRAFT_WORK = new DataColumn("DRAFT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnDRAFT_WORK);
			columnPROPOSED_START_DATE = new DataColumn("PROPOSED_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROPOSED_START_DATE);
			columnPROPOSED_FINISH_DATE = new DataColumn("PROPOSED_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROPOSED_FINISH_DATE);
			columnPROPOSED_MAX_UNITS = new DataColumn("PROPOSED_MAX_UNITS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPROPOSED_MAX_UNITS);
			columnPROPOSED_WORK = new DataColumn("PROPOSED_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPROPOSED_WORK);
			columnCOMMITTED_START_DATE = new DataColumn("COMMITTED_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCOMMITTED_START_DATE);
			columnCOMMITTED_FINISH_DATE = new DataColumn("COMMITTED_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCOMMITTED_FINISH_DATE);
			columnCOMMITTED_MAX_UNITS = new DataColumn("COMMITTED_MAX_UNITS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCOMMITTED_MAX_UNITS);
			columnCOMMITTED_WORK = new DataColumn("COMMITTED_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCOMMITTED_WORK);
			columnSTATUS = new DataColumn("STATUS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnSTATUS);
			columnDRAFT_REV_COUNTER = new DataColumn("DRAFT_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDRAFT_REV_COUNTER);
			columnPROPOSED_REV_COUNTER = new DataColumn("PROPOSED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROPOSED_REV_COUNTER);
			columnCOMMITTED_REV_COUNTER = new DataColumn("COMMITTED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCOMMITTED_REV_COUNTER);
			columnEGMT_PROPOSED_CUSTOM_CONTOUR = new DataColumn("EGMT_PROPOSED_CUSTOM_CONTOUR", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnEGMT_PROPOSED_CUSTOM_CONTOUR);
			columnEGMT_COMMITTED_CUSTOM_CONTOUR = new DataColumn("EGMT_COMMITTED_CUSTOM_CONTOUR", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnEGMT_COMMITTED_CUSTOM_CONTOUR);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnEGMT_UID.AllowDBNull = false;
			columnEGMT_UID.ReadOnly = true;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.ReadOnly = true;
			columnPROJ_NAME.ReadOnly = true;
			columnRES_UID.AllowDBNull = false;
			columnRES_NAME.ReadOnly = true;
			columnLAST_MODIFIED_BY_RES_UID.ReadOnly = true;
			columnLAST_MODIFIED_BY_RES_NAME.ReadOnly = true;
			columnSUBMITTER_RES_NAME.ReadOnly = true;
			columnREVIEWER_RES_NAME.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnSUBMITTED_DATE.ReadOnly = true;
			columnREVIEWED_DATE.ReadOnly = true;
			columnLAST_MODIFIED_DATE.ReadOnly = true;
			columnDRAFT_START_DATE.ReadOnly = true;
			columnDRAFT_FINISH_DATE.ReadOnly = true;
			columnDRAFT_MAX_UNITS.ReadOnly = true;
			columnDRAFT_WORK.ReadOnly = true;
			columnPROPOSED_START_DATE.ReadOnly = true;
			columnPROPOSED_FINISH_DATE.ReadOnly = true;
			columnPROPOSED_MAX_UNITS.ReadOnly = true;
			columnPROPOSED_WORK.ReadOnly = true;
			columnCOMMITTED_START_DATE.ReadOnly = true;
			columnCOMMITTED_FINISH_DATE.ReadOnly = true;
			columnCOMMITTED_MAX_UNITS.ReadOnly = true;
			columnCOMMITTED_WORK.ReadOnly = true;
			columnEGMT_PROPOSED_CUSTOM_CONTOUR.DefaultValue = false;
			columnEGMT_COMMITTED_CUSTOM_CONTOUR.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsRow NewEngagementsRow()
		{
			return (EngagementsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EngagementsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EngagementsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EngagementsRowChanged != null)
			{
				this.EngagementsRowChanged(this, new EngagementsRowChangeEvent((EngagementsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EngagementsRowChanging != null)
			{
				this.EngagementsRowChanging(this, new EngagementsRowChangeEvent((EngagementsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EngagementsRowDeleted != null)
			{
				this.EngagementsRowDeleted(this, new EngagementsRowChangeEvent((EngagementsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EngagementsRowDeleting != null)
			{
				this.EngagementsRowDeleting(this, new EngagementsRowChangeEvent((EngagementsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEngagementsRow(EngagementsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EngagementsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_UID_SECONDARY;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UID_SECONDARYColumn => columnMD_PROP_UID_SECONDARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DATE_VALUEColumn => columnDATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_VALUEColumn => columnDUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NUM_VALUEColumn => columnNUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_FMTColumn => columnDUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn INDICATOR_VALUEColumn => columnINDICATOR_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCustomFieldsRow this[int index] => (ProjectCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectCustomFieldsRowChangeEventHandler ProjectCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectCustomFieldsRowChangeEventHandler ProjectCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectCustomFieldsRowChangeEventHandler ProjectCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectCustomFieldsRowChangeEventHandler ProjectCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCustomFieldsDataTable()
		{
			base.TableName = "ProjectCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectCustomFieldsDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected ProjectCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectCustomFieldsRow(ProjectCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCustomFieldsRow AddProjectCustomFieldsRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid MD_PROP_UID, int MD_PROP_UID_SECONDARY, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			ProjectCustomFieldsRow projectCustomFieldsRow = (ProjectCustomFieldsRow)NewRow();
			object[] itemArray = new object[16]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, CUSTOM_FIELD_UID, PROJ_UID, MD_PROP_UID, MD_PROP_UID_SECONDARY, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE,
				DATE_VALUE, CODE_VALUE, DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			projectCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(projectCustomFieldsRow);
			return projectCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			ProjectCustomFieldsDataTable projectCustomFieldsDataTable = (ProjectCustomFieldsDataTable)base.Clone();
			projectCustomFieldsDataTable.InitVars();
			return projectCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_UID_SECONDARY = base.Columns["MD_PROP_UID_SECONDARY"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_UID_SECONDARY = new DataColumn("MD_PROP_UID_SECONDARY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID_SECONDARY);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnDATE_VALUE = new DataColumn("DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDATE_VALUE);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCustomFieldsRow NewProjectCustomFieldsRow()
		{
			return (ProjectCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectCustomFieldsRowChanged != null)
			{
				this.ProjectCustomFieldsRowChanged(this, new ProjectCustomFieldsRowChangeEvent((ProjectCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectCustomFieldsRowChanging != null)
			{
				this.ProjectCustomFieldsRowChanging(this, new ProjectCustomFieldsRowChangeEvent((ProjectCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectCustomFieldsRowDeleted != null)
			{
				this.ProjectCustomFieldsRowDeleted(this, new ProjectCustomFieldsRowChangeEvent((ProjectCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectCustomFieldsRowDeleting != null)
			{
				this.ProjectCustomFieldsRowDeleting(this, new ProjectCustomFieldsRowChangeEvent((ProjectCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectCustomFieldsRow(ProjectCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TaskCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_UID_SECONDARY;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UID_SECONDARYColumn => columnMD_PROP_UID_SECONDARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DATE_VALUEColumn => columnDATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_VALUEColumn => columnDUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NUM_VALUEColumn => columnNUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_FMTColumn => columnDUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn INDICATOR_VALUEColumn => columnINDICATOR_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow this[int index] => (TaskCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskCustomFieldsRowChangeEventHandler TaskCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskCustomFieldsRowChangeEventHandler TaskCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskCustomFieldsRowChangeEventHandler TaskCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskCustomFieldsRowChangeEventHandler TaskCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsDataTable()
		{
			base.TableName = "TaskCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskCustomFieldsDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected TaskCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTaskCustomFieldsRow(TaskCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow AddTaskCustomFieldsRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid TASK_UID, Guid MD_PROP_UID, int MD_PROP_UID_SECONDARY, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			TaskCustomFieldsRow taskCustomFieldsRow = (TaskCustomFieldsRow)NewRow();
			object[] itemArray = new object[17]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, CUSTOM_FIELD_UID, PROJ_UID, TASK_UID, MD_PROP_UID, MD_PROP_UID_SECONDARY, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE,
				TEXT_VALUE, DATE_VALUE, CODE_VALUE, DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			taskCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(taskCustomFieldsRow);
			return taskCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			TaskCustomFieldsDataTable taskCustomFieldsDataTable = (TaskCustomFieldsDataTable)base.Clone();
			taskCustomFieldsDataTable.InitVars();
			return taskCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TaskCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_UID_SECONDARY = base.Columns["MD_PROP_UID_SECONDARY"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_UID_SECONDARY = new DataColumn("MD_PROP_UID_SECONDARY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID_SECONDARY);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnDATE_VALUE = new DataColumn("DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDATE_VALUE);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow NewTaskCustomFieldsRow()
		{
			return (TaskCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TaskCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TaskCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TaskCustomFieldsRowChanged != null)
			{
				this.TaskCustomFieldsRowChanged(this, new TaskCustomFieldsRowChangeEvent((TaskCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TaskCustomFieldsRowChanging != null)
			{
				this.TaskCustomFieldsRowChanging(this, new TaskCustomFieldsRowChangeEvent((TaskCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TaskCustomFieldsRowDeleted != null)
			{
				this.TaskCustomFieldsRowDeleted(this, new TaskCustomFieldsRowChangeEvent((TaskCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TaskCustomFieldsRowDeleting != null)
			{
				this.TaskCustomFieldsRowDeleting(this, new TaskCustomFieldsRowChangeEvent((TaskCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTaskCustomFieldsRow(TaskCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectResourceCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_UID_SECONDARY;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UID_SECONDARYColumn => columnMD_PROP_UID_SECONDARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DATE_VALUEColumn => columnDATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_VALUEColumn => columnDUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NUM_VALUEColumn => columnNUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_FMTColumn => columnDUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn INDICATOR_VALUEColumn => columnINDICATOR_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceCustomFieldsRow this[int index] => (ProjectResourceCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectResourceCustomFieldsRowChangeEventHandler ProjectResourceCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectResourceCustomFieldsRowChangeEventHandler ProjectResourceCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectResourceCustomFieldsRowChangeEventHandler ProjectResourceCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectResourceCustomFieldsRowChangeEventHandler ProjectResourceCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceCustomFieldsDataTable()
		{
			base.TableName = "ProjectResourceCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectResourceCustomFieldsDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected ProjectResourceCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectResourceCustomFieldsRow(ProjectResourceCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceCustomFieldsRow AddProjectResourceCustomFieldsRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid RES_UID, Guid MD_PROP_UID, int MD_PROP_UID_SECONDARY, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			ProjectResourceCustomFieldsRow projectResourceCustomFieldsRow = (ProjectResourceCustomFieldsRow)NewRow();
			object[] itemArray = new object[17]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, CUSTOM_FIELD_UID, PROJ_UID, RES_UID, MD_PROP_UID, MD_PROP_UID_SECONDARY, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE,
				TEXT_VALUE, DATE_VALUE, CODE_VALUE, DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			projectResourceCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(projectResourceCustomFieldsRow);
			return projectResourceCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			ProjectResourceCustomFieldsDataTable projectResourceCustomFieldsDataTable = (ProjectResourceCustomFieldsDataTable)base.Clone();
			projectResourceCustomFieldsDataTable.InitVars();
			return projectResourceCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectResourceCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_UID_SECONDARY = base.Columns["MD_PROP_UID_SECONDARY"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_UID_SECONDARY = new DataColumn("MD_PROP_UID_SECONDARY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID_SECONDARY);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnDATE_VALUE = new DataColumn("DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDATE_VALUE);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceCustomFieldsRow NewProjectResourceCustomFieldsRow()
		{
			return (ProjectResourceCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectResourceCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectResourceCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectResourceCustomFieldsRowChanged != null)
			{
				this.ProjectResourceCustomFieldsRowChanged(this, new ProjectResourceCustomFieldsRowChangeEvent((ProjectResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectResourceCustomFieldsRowChanging != null)
			{
				this.ProjectResourceCustomFieldsRowChanging(this, new ProjectResourceCustomFieldsRowChangeEvent((ProjectResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectResourceCustomFieldsRowDeleted != null)
			{
				this.ProjectResourceCustomFieldsRowDeleted(this, new ProjectResourceCustomFieldsRowChangeEvent((ProjectResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectResourceCustomFieldsRowDeleting != null)
			{
				this.ProjectResourceCustomFieldsRowDeleting(this, new ProjectResourceCustomFieldsRowChangeEvent((ProjectResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectResourceCustomFieldsRow(ProjectResourceCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectResourceCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AssignmentCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUPDATE_SEQUENCE_NUMBER;

		private DataColumn columnUPDATE_COLUMN_NAMES;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_UID_SECONDARY;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_SEQUENCE_NUMBERColumn => columnUPDATE_SEQUENCE_NUMBER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UPDATE_COLUMN_NAMESColumn => columnUPDATE_COLUMN_NAMES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UID_SECONDARYColumn => columnMD_PROP_UID_SECONDARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DATE_VALUEColumn => columnDATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_VALUEColumn => columnDUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NUM_VALUEColumn => columnNUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_FMTColumn => columnDUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn INDICATOR_VALUEColumn => columnINDICATOR_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow this[int index] => (AssignmentCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentCustomFieldsRowChangeEventHandler AssignmentCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentCustomFieldsRowChangeEventHandler AssignmentCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentCustomFieldsRowChangeEventHandler AssignmentCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentCustomFieldsRowChangeEventHandler AssignmentCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsDataTable()
		{
			base.TableName = "AssignmentCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentCustomFieldsDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected AssignmentCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentCustomFieldsRow(AssignmentCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow AddAssignmentCustomFieldsRow(int UPDATE_SEQUENCE_NUMBER, string UPDATE_COLUMN_NAMES, Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid ASSN_UID, Guid MD_PROP_UID, int MD_PROP_UID_SECONDARY, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			AssignmentCustomFieldsRow assignmentCustomFieldsRow = (AssignmentCustomFieldsRow)NewRow();
			object[] itemArray = new object[17]
			{
				UPDATE_SEQUENCE_NUMBER, UPDATE_COLUMN_NAMES, CUSTOM_FIELD_UID, PROJ_UID, ASSN_UID, MD_PROP_UID, MD_PROP_UID_SECONDARY, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE,
				TEXT_VALUE, DATE_VALUE, CODE_VALUE, DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			assignmentCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(assignmentCustomFieldsRow);
			return assignmentCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow FindByUPDATE_SEQUENCE_NUMBER(int UPDATE_SEQUENCE_NUMBER)
		{
			return (AssignmentCustomFieldsRow)base.Rows.Find(new object[1] { UPDATE_SEQUENCE_NUMBER });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			AssignmentCustomFieldsDataTable assignmentCustomFieldsDataTable = (AssignmentCustomFieldsDataTable)base.Clone();
			assignmentCustomFieldsDataTable.InitVars();
			return assignmentCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUPDATE_SEQUENCE_NUMBER = base.Columns["UPDATE_SEQUENCE_NUMBER"];
			columnUPDATE_COLUMN_NAMES = base.Columns["UPDATE_COLUMN_NAMES"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_UID_SECONDARY = base.Columns["MD_PROP_UID_SECONDARY"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUPDATE_SEQUENCE_NUMBER = new DataColumn("UPDATE_SEQUENCE_NUMBER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_SEQUENCE_NUMBER);
			columnUPDATE_COLUMN_NAMES = new DataColumn("UPDATE_COLUMN_NAMES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUPDATE_COLUMN_NAMES);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_UID_SECONDARY = new DataColumn("MD_PROP_UID_SECONDARY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID_SECONDARY);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnDATE_VALUE = new DataColumn("DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDATE_VALUE);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			base.Constraints.Add(new UniqueConstraint("ChangeNumber", new DataColumn[1] { columnUPDATE_SEQUENCE_NUMBER }, isPrimaryKey: true));
			columnUPDATE_SEQUENCE_NUMBER.AllowDBNull = false;
			columnUPDATE_SEQUENCE_NUMBER.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnASSN_UID.AllowDBNull = false;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow NewAssignmentCustomFieldsRow()
		{
			return (AssignmentCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentCustomFieldsRowChanged != null)
			{
				this.AssignmentCustomFieldsRowChanged(this, new AssignmentCustomFieldsRowChangeEvent((AssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentCustomFieldsRowChanging != null)
			{
				this.AssignmentCustomFieldsRowChanging(this, new AssignmentCustomFieldsRowChangeEvent((AssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentCustomFieldsRowDeleted != null)
			{
				this.AssignmentCustomFieldsRowDeleted(this, new AssignmentCustomFieldsRowChangeEvent((AssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentCustomFieldsRowDeleting != null)
			{
				this.AssignmentCustomFieldsRowDeleting(this, new AssignmentCustomFieldsRowChangeEvent((AssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentCustomFieldsRow(AssignmentCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = projectUpdatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public class ProjectRow : DataRow
	{
		private ProjectDataTable tableProject;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableProject.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableProject.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableProject.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableProject.PROJ_UIDColumn];
			}
			set
			{
				base[tableProject.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_TYPE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_PROP_AUTHOR
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_PROP_AUTHORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_AUTHOR' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_PROP_AUTHORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CAL_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProject.CAL_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_UID' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.CAL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CAL_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProject.CAL_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_NAME' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.CAL_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_PROP_CATEGORY
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_PROP_CATEGORYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_CATEGORY' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_PROP_CATEGORYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_PROP_COMPANY
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_PROP_COMPANYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_COMPANY' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_PROP_COMPANYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_PROP_KEYWORDS
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_PROP_KEYWORDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_KEYWORDS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_PROP_KEYWORDSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_PROP_MANAGER
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_PROP_MANAGERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_MANAGER' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_PROP_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_PROP_SUBJECT
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_PROP_SUBJECTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_SUBJECT' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_PROP_SUBJECTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_PROP_TITLE
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_PROP_TITLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_TITLE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_PROP_TITLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_CALC_ACT_COSTS
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_CALC_ACT_COSTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CALC_ACT_COSTS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CALC_ACT_COSTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CRITICAL_SLACK_LIMIT
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_CRITICAL_SLACK_LIMITColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CRITICAL_SLACK_LIMIT' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CRITICAL_SLACK_LIMITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_DIGITS
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_CURRENCY_DIGITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_DIGITS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CURRENCY_DIGITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_POSITION
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_CURRENCY_POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_POSITION' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CURRENCY_POSITIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_OPT_CURRENCY_SYMBOL
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_OPT_CURRENCY_SYMBOLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_SYMBOL' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CURRENCY_SYMBOLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_OPT_CURRENCY_CODE
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_OPT_CURRENCY_CODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_CODE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CURRENCY_CODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_NEW_TASKS_ARE_MANUAL
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_NEW_TASKS_ARE_MANUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NEW_TASKS_ARE_MANUAL' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_NEW_TASKS_ARE_MANUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_INFO_CURRENT_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.PROJ_INFO_CURRENT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_CURRENT_DATE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_INFO_CURRENT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_OPT_DEF_FINISH_TIME
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.PROJ_OPT_DEF_FINISH_TIMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_FINISH_TIME' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_DEF_FINISH_TIMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_DEF_FIX_COST_ACCRUAL
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_DEF_FIX_COST_ACCRUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_FIX_COST_ACCRUAL' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_DEF_FIX_COST_ACCRUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PROJ_OPT_DEF_OVT_RATE
		{
			get
			{
				try
				{
					return (double)base[tableProject.PROJ_OPT_DEF_OVT_RATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_OVT_RATE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_DEF_OVT_RATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PROJ_OPT_DEF_STD_RATE
		{
			get
			{
				try
				{
					return (double)base[tableProject.PROJ_OPT_DEF_STD_RATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_STD_RATE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_DEF_STD_RATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_OPT_DEF_START_TIME
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.PROJ_OPT_DEF_START_TIMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_START_TIME' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_DEF_START_TIMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_DEF_TASK_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_DEF_TASK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_TASK_TYPE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_DEF_TASK_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WPROJ_TRACKING_METHOD
		{
			get
			{
				try
				{
					return (int)base[tableProject.WPROJ_TRACKING_METHODColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_TRACKING_METHOD' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.WPROJ_TRACKING_METHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_DUR_ENTRY_FMT
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_DUR_ENTRY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DUR_ENTRY_FMT' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_DUR_ENTRY_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_INFO_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.PROJ_INFO_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_FINISH_DATE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_INFO_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_HONOR_CONSTRAINTS
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_HONOR_CONSTRAINTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_HONOR_CONSTRAINTS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_HONOR_CONSTRAINTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_MULT_CRITICAL_PATHS
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_MULT_CRITICAL_PATHSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MULT_CRITICAL_PATHS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_MULT_CRITICAL_PATHSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_INFO_SCHED_FROM
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_INFO_SCHED_FROMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_SCHED_FROM' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_INFO_SCHED_FROMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_SPLIT_IN_PROGRESS
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_SPLIT_IN_PROGRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_SPLIT_IN_PROGRESS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_SPLIT_IN_PROGRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_SPREAD_ACT_COSTS
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_SPREAD_ACT_COSTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_SPREAD_ACT_COSTS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_SPREAD_ACT_COSTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_SPREAD_PCT_COMP
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_SPREAD_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_SPREAD_PCT_COMP' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_SPREAD_PCT_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_INFO_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.PROJ_INFO_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_START_DATE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_INFO_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_INFO_STATUS_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.PROJ_INFO_STATUS_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_STATUS_DATE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_INFO_STATUS_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_TASK_UPDATES_RES
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_TASK_UPDATES_RESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_TASK_UPDATES_RES' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_TASK_UPDATES_RESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_WORK_ENTRY_FMT
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_WORK_ENTRY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_WORK_ENTRY_FMT' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_WORK_ENTRY_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_NEW_TASK_EST
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_NEW_TASK_ESTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_NEW_TASK_EST' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_NEW_TASK_ESTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_PROTECTED_ACTUALS_SYNCH
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_PROTECTED_ACTUALS_SYNCHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROTECTED_ACTUALS_SYNCH' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_PROTECTED_ACTUALS_SYNCHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ProjectOptionDefaultOvertimeRateFormat
		{
			get
			{
				try
				{
					return (short)base[tableProject.ProjectOptionDefaultOvertimeRateFormatColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectOptionDefaultOvertimeRateFormat' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.ProjectOptionDefaultOvertimeRateFormatColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ProjectOptionDefaultStandardRateFormat
		{
			get
			{
				try
				{
					return (short)base[tableProject.ProjectOptionDefaultStandardRateFormatColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectOptionDefaultStandardRateFormat' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.ProjectOptionDefaultStandardRateFormatColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short PROJ_OPT_FY_START_MONTH
		{
			get
			{
				try
				{
					return (short)base[tableProject.PROJ_OPT_FY_START_MONTHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_FY_START_MONTH' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_FY_START_MONTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_FY_USE_START_YR
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_FY_USE_START_YRColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_FY_USE_START_YR' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_FY_USE_START_YRColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_MINUTES_PER_DAY
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_MINUTES_PER_DAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MINUTES_PER_DAY' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_MINUTES_PER_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_MINUTES_PER_WEEK
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_MINUTES_PER_WEEKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MINUTES_PER_WEEK' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_MINUTES_PER_WEEKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short PROJ_OPT_DAYS_PER_MONTH
		{
			get
			{
				try
				{
					return (short)base[tableProject.PROJ_OPT_DAYS_PER_MONTHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DAYS_PER_MONTH' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_DAYS_PER_MONTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_MOVE_ACTUAL_IF_LATER
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_MOVE_ACTUAL_IF_LATERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MOVE_ACTUAL_IF_LATER' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_MOVE_ACTUAL_IF_LATERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_MOVE_ACTUAL_TO_STATUS
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_MOVE_ACTUAL_TO_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MOVE_ACTUAL_TO_STATUS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_MOVE_ACTUAL_TO_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_MOVE_REMAINING_IF_EARLIER
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_MOVE_REMAINING_IF_EARLIERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MOVE_REMAINING_IF_EARLIER' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_MOVE_REMAINING_IF_EARLIERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_MOVE_REMAINING_TO_STATUS
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_MOVE_REMAINING_TO_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MOVE_REMAINING_TO_STATUS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_MOVE_REMAINING_TO_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_SHOW_EST_DUR
		{
			get
			{
				try
				{
					return (bool)base[tableProject.PROJ_OPT_SHOW_EST_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_SHOW_EST_DUR' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_SHOW_EST_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short PROJ_OPT_WEEK_START_DAY
		{
			get
			{
				try
				{
					return (short)base[tableProject.PROJ_OPT_WEEK_START_DAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_WEEK_START_DAY' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_WEEK_START_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WPROJ_ISSUE_LIST_NAME
		{
			get
			{
				try
				{
					return (Guid)base[tableProject.WPROJ_ISSUE_LIST_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_ISSUE_LIST_NAME' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.WPROJ_ISSUE_LIST_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WPROJ_RISK_LIST_NAME
		{
			get
			{
				try
				{
					return (Guid)base[tableProject.WPROJ_RISK_LIST_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_RISK_LIST_NAME' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.WPROJ_RISK_LIST_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WPROJ_STS_SUBWEB_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProject.WPROJ_STS_SUBWEB_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_STS_SUBWEB_NAME' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.WPROJ_STS_SUBWEB_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSTS_SERVER_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProject.WSTS_SERVER_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSTS_SERVER_UID' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.WSTS_SERVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectOwnerID
		{
			get
			{
				try
				{
					return (Guid)base[tableProject.ProjectOwnerIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectOwnerID' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.ProjectOwnerIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_CHECKOUTBY
		{
			get
			{
				try
				{
					return (Guid)base[tableProject.PROJ_CHECKOUTBYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_CHECKOUTBY' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_CHECKOUTBYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_CHECKOUTDATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.PROJ_CHECKOUTDATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_CHECKOUTDATE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_CHECKOUTDATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_SESSION_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProject.PROJ_SESSION_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_SESSION_UID' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_SESSION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_SESSION_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_SESSION_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_SESSION_DESCRIPTION' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_SESSION_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_STALE_FLAGS
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_STALE_FLAGSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_STALE_FLAGS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_STALE_FLAGSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WPROJ_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableProject.WPROJ_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_DESCRIPTION' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.WPROJ_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WPROJ_LAST_PUB
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.WPROJ_LAST_PUBColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_LAST_PUB' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.WPROJ_LAST_PUBColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_LAST_SAVED
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.PROJ_LAST_SAVEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_LAST_SAVED' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_LAST_SAVEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProject.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProject = (ProjectDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableProject.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableProject.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableProject.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableProject.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_TYPENull()
		{
			return IsNull(tableProject.PROJ_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_TYPENull()
		{
			base[tableProject.PROJ_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_AUTHORNull()
		{
			return IsNull(tableProject.PROJ_PROP_AUTHORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_AUTHORNull()
		{
			base[tableProject.PROJ_PROP_AUTHORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_UIDNull()
		{
			return IsNull(tableProject.CAL_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_UIDNull()
		{
			base[tableProject.CAL_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_NAMENull()
		{
			return IsNull(tableProject.CAL_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_NAMENull()
		{
			base[tableProject.CAL_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_CATEGORYNull()
		{
			return IsNull(tableProject.PROJ_PROP_CATEGORYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_CATEGORYNull()
		{
			base[tableProject.PROJ_PROP_CATEGORYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_COMPANYNull()
		{
			return IsNull(tableProject.PROJ_PROP_COMPANYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_COMPANYNull()
		{
			base[tableProject.PROJ_PROP_COMPANYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_KEYWORDSNull()
		{
			return IsNull(tableProject.PROJ_PROP_KEYWORDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_KEYWORDSNull()
		{
			base[tableProject.PROJ_PROP_KEYWORDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_MANAGERNull()
		{
			return IsNull(tableProject.PROJ_PROP_MANAGERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_MANAGERNull()
		{
			base[tableProject.PROJ_PROP_MANAGERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_SUBJECTNull()
		{
			return IsNull(tableProject.PROJ_PROP_SUBJECTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_SUBJECTNull()
		{
			base[tableProject.PROJ_PROP_SUBJECTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_TITLENull()
		{
			return IsNull(tableProject.PROJ_PROP_TITLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_TITLENull()
		{
			base[tableProject.PROJ_PROP_TITLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CALC_ACT_COSTSNull()
		{
			return IsNull(tableProject.PROJ_OPT_CALC_ACT_COSTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CALC_ACT_COSTSNull()
		{
			base[tableProject.PROJ_OPT_CALC_ACT_COSTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CRITICAL_SLACK_LIMITNull()
		{
			return IsNull(tableProject.PROJ_OPT_CRITICAL_SLACK_LIMITColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CRITICAL_SLACK_LIMITNull()
		{
			base[tableProject.PROJ_OPT_CRITICAL_SLACK_LIMITColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_DIGITSNull()
		{
			return IsNull(tableProject.PROJ_OPT_CURRENCY_DIGITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_DIGITSNull()
		{
			base[tableProject.PROJ_OPT_CURRENCY_DIGITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_POSITIONNull()
		{
			return IsNull(tableProject.PROJ_OPT_CURRENCY_POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_POSITIONNull()
		{
			base[tableProject.PROJ_OPT_CURRENCY_POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			return IsNull(tableProject.PROJ_OPT_CURRENCY_SYMBOLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			base[tableProject.PROJ_OPT_CURRENCY_SYMBOLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_CODENull()
		{
			return IsNull(tableProject.PROJ_OPT_CURRENCY_CODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_CODENull()
		{
			base[tableProject.PROJ_OPT_CURRENCY_CODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENNull()
		{
			return IsNull(tableProject.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENNull()
		{
			base[tableProject.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NEW_TASKS_ARE_MANUALNull()
		{
			return IsNull(tableProject.PROJ_NEW_TASKS_ARE_MANUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NEW_TASKS_ARE_MANUALNull()
		{
			base[tableProject.PROJ_NEW_TASKS_ARE_MANUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_CURRENT_DATENull()
		{
			return IsNull(tableProject.PROJ_INFO_CURRENT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_CURRENT_DATENull()
		{
			base[tableProject.PROJ_INFO_CURRENT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_FINISH_TIMENull()
		{
			return IsNull(tableProject.PROJ_OPT_DEF_FINISH_TIMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_FINISH_TIMENull()
		{
			base[tableProject.PROJ_OPT_DEF_FINISH_TIMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_FIX_COST_ACCRUALNull()
		{
			return IsNull(tableProject.PROJ_OPT_DEF_FIX_COST_ACCRUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_FIX_COST_ACCRUALNull()
		{
			base[tableProject.PROJ_OPT_DEF_FIX_COST_ACCRUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_OVT_RATENull()
		{
			return IsNull(tableProject.PROJ_OPT_DEF_OVT_RATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_OVT_RATENull()
		{
			base[tableProject.PROJ_OPT_DEF_OVT_RATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_STD_RATENull()
		{
			return IsNull(tableProject.PROJ_OPT_DEF_STD_RATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_STD_RATENull()
		{
			base[tableProject.PROJ_OPT_DEF_STD_RATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_START_TIMENull()
		{
			return IsNull(tableProject.PROJ_OPT_DEF_START_TIMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_START_TIMENull()
		{
			base[tableProject.PROJ_OPT_DEF_START_TIMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_TASK_TYPENull()
		{
			return IsNull(tableProject.PROJ_OPT_DEF_TASK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_TASK_TYPENull()
		{
			base[tableProject.PROJ_OPT_DEF_TASK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_TRACKING_METHODNull()
		{
			return IsNull(tableProject.WPROJ_TRACKING_METHODColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_TRACKING_METHODNull()
		{
			base[tableProject.WPROJ_TRACKING_METHODColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DUR_ENTRY_FMTNull()
		{
			return IsNull(tableProject.PROJ_OPT_DUR_ENTRY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DUR_ENTRY_FMTNull()
		{
			base[tableProject.PROJ_OPT_DUR_ENTRY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_FINISH_DATENull()
		{
			return IsNull(tableProject.PROJ_INFO_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_FINISH_DATENull()
		{
			base[tableProject.PROJ_INFO_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_HONOR_CONSTRAINTSNull()
		{
			return IsNull(tableProject.PROJ_OPT_HONOR_CONSTRAINTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_HONOR_CONSTRAINTSNull()
		{
			base[tableProject.PROJ_OPT_HONOR_CONSTRAINTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MULT_CRITICAL_PATHSNull()
		{
			return IsNull(tableProject.PROJ_OPT_MULT_CRITICAL_PATHSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MULT_CRITICAL_PATHSNull()
		{
			base[tableProject.PROJ_OPT_MULT_CRITICAL_PATHSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_SCHED_FROMNull()
		{
			return IsNull(tableProject.PROJ_INFO_SCHED_FROMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_SCHED_FROMNull()
		{
			base[tableProject.PROJ_INFO_SCHED_FROMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_SPLIT_IN_PROGRESSNull()
		{
			return IsNull(tableProject.PROJ_OPT_SPLIT_IN_PROGRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_SPLIT_IN_PROGRESSNull()
		{
			base[tableProject.PROJ_OPT_SPLIT_IN_PROGRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_SPREAD_ACT_COSTSNull()
		{
			return IsNull(tableProject.PROJ_OPT_SPREAD_ACT_COSTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_SPREAD_ACT_COSTSNull()
		{
			base[tableProject.PROJ_OPT_SPREAD_ACT_COSTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_SPREAD_PCT_COMPNull()
		{
			return IsNull(tableProject.PROJ_OPT_SPREAD_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_SPREAD_PCT_COMPNull()
		{
			base[tableProject.PROJ_OPT_SPREAD_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_START_DATENull()
		{
			return IsNull(tableProject.PROJ_INFO_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_START_DATENull()
		{
			base[tableProject.PROJ_INFO_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_STATUS_DATENull()
		{
			return IsNull(tableProject.PROJ_INFO_STATUS_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_STATUS_DATENull()
		{
			base[tableProject.PROJ_INFO_STATUS_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_TASK_UPDATES_RESNull()
		{
			return IsNull(tableProject.PROJ_OPT_TASK_UPDATES_RESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_TASK_UPDATES_RESNull()
		{
			base[tableProject.PROJ_OPT_TASK_UPDATES_RESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_WORK_ENTRY_FMTNull()
		{
			return IsNull(tableProject.PROJ_OPT_WORK_ENTRY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_WORK_ENTRY_FMTNull()
		{
			base[tableProject.PROJ_OPT_WORK_ENTRY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_NEW_TASK_ESTNull()
		{
			return IsNull(tableProject.PROJ_OPT_NEW_TASK_ESTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_NEW_TASK_ESTNull()
		{
			base[tableProject.PROJ_OPT_NEW_TASK_ESTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROTECTED_ACTUALS_SYNCHNull()
		{
			return IsNull(tableProject.PROJ_PROTECTED_ACTUALS_SYNCHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROTECTED_ACTUALS_SYNCHNull()
		{
			base[tableProject.PROJ_PROTECTED_ACTUALS_SYNCHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectOptionDefaultOvertimeRateFormatNull()
		{
			return IsNull(tableProject.ProjectOptionDefaultOvertimeRateFormatColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectOptionDefaultOvertimeRateFormatNull()
		{
			base[tableProject.ProjectOptionDefaultOvertimeRateFormatColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectOptionDefaultStandardRateFormatNull()
		{
			return IsNull(tableProject.ProjectOptionDefaultStandardRateFormatColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectOptionDefaultStandardRateFormatNull()
		{
			base[tableProject.ProjectOptionDefaultStandardRateFormatColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_FY_START_MONTHNull()
		{
			return IsNull(tableProject.PROJ_OPT_FY_START_MONTHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_FY_START_MONTHNull()
		{
			base[tableProject.PROJ_OPT_FY_START_MONTHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_FY_USE_START_YRNull()
		{
			return IsNull(tableProject.PROJ_OPT_FY_USE_START_YRColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_FY_USE_START_YRNull()
		{
			base[tableProject.PROJ_OPT_FY_USE_START_YRColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MINUTES_PER_DAYNull()
		{
			return IsNull(tableProject.PROJ_OPT_MINUTES_PER_DAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MINUTES_PER_DAYNull()
		{
			base[tableProject.PROJ_OPT_MINUTES_PER_DAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MINUTES_PER_WEEKNull()
		{
			return IsNull(tableProject.PROJ_OPT_MINUTES_PER_WEEKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MINUTES_PER_WEEKNull()
		{
			base[tableProject.PROJ_OPT_MINUTES_PER_WEEKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DAYS_PER_MONTHNull()
		{
			return IsNull(tableProject.PROJ_OPT_DAYS_PER_MONTHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DAYS_PER_MONTHNull()
		{
			base[tableProject.PROJ_OPT_DAYS_PER_MONTHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MOVE_ACTUAL_IF_LATERNull()
		{
			return IsNull(tableProject.PROJ_OPT_MOVE_ACTUAL_IF_LATERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MOVE_ACTUAL_IF_LATERNull()
		{
			base[tableProject.PROJ_OPT_MOVE_ACTUAL_IF_LATERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MOVE_ACTUAL_TO_STATUSNull()
		{
			return IsNull(tableProject.PROJ_OPT_MOVE_ACTUAL_TO_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MOVE_ACTUAL_TO_STATUSNull()
		{
			base[tableProject.PROJ_OPT_MOVE_ACTUAL_TO_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MOVE_REMAINING_IF_EARLIERNull()
		{
			return IsNull(tableProject.PROJ_OPT_MOVE_REMAINING_IF_EARLIERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MOVE_REMAINING_IF_EARLIERNull()
		{
			base[tableProject.PROJ_OPT_MOVE_REMAINING_IF_EARLIERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MOVE_REMAINING_TO_STATUSNull()
		{
			return IsNull(tableProject.PROJ_OPT_MOVE_REMAINING_TO_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MOVE_REMAINING_TO_STATUSNull()
		{
			base[tableProject.PROJ_OPT_MOVE_REMAINING_TO_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_SHOW_EST_DURNull()
		{
			return IsNull(tableProject.PROJ_OPT_SHOW_EST_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_SHOW_EST_DURNull()
		{
			base[tableProject.PROJ_OPT_SHOW_EST_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_WEEK_START_DAYNull()
		{
			return IsNull(tableProject.PROJ_OPT_WEEK_START_DAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_WEEK_START_DAYNull()
		{
			base[tableProject.PROJ_OPT_WEEK_START_DAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_ISSUE_LIST_NAMENull()
		{
			return IsNull(tableProject.WPROJ_ISSUE_LIST_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_ISSUE_LIST_NAMENull()
		{
			base[tableProject.WPROJ_ISSUE_LIST_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_RISK_LIST_NAMENull()
		{
			return IsNull(tableProject.WPROJ_RISK_LIST_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_RISK_LIST_NAMENull()
		{
			base[tableProject.WPROJ_RISK_LIST_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_STS_SUBWEB_NAMENull()
		{
			return IsNull(tableProject.WPROJ_STS_SUBWEB_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_STS_SUBWEB_NAMENull()
		{
			base[tableProject.WPROJ_STS_SUBWEB_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSTS_SERVER_UIDNull()
		{
			return IsNull(tableProject.WSTS_SERVER_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSTS_SERVER_UIDNull()
		{
			base[tableProject.WSTS_SERVER_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectOwnerIDNull()
		{
			return IsNull(tableProject.ProjectOwnerIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectOwnerIDNull()
		{
			base[tableProject.ProjectOwnerIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_CHECKOUTBYNull()
		{
			return IsNull(tableProject.PROJ_CHECKOUTBYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_CHECKOUTBYNull()
		{
			base[tableProject.PROJ_CHECKOUTBYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_CHECKOUTDATENull()
		{
			return IsNull(tableProject.PROJ_CHECKOUTDATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_CHECKOUTDATENull()
		{
			base[tableProject.PROJ_CHECKOUTDATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_SESSION_UIDNull()
		{
			return IsNull(tableProject.PROJ_SESSION_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_SESSION_UIDNull()
		{
			base[tableProject.PROJ_SESSION_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_SESSION_DESCRIPTIONNull()
		{
			return IsNull(tableProject.PROJ_SESSION_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_SESSION_DESCRIPTIONNull()
		{
			base[tableProject.PROJ_SESSION_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_STALE_FLAGSNull()
		{
			return IsNull(tableProject.PROJ_STALE_FLAGSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_STALE_FLAGSNull()
		{
			base[tableProject.PROJ_STALE_FLAGSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_DESCRIPTIONNull()
		{
			return IsNull(tableProject.WPROJ_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_DESCRIPTIONNull()
		{
			base[tableProject.WPROJ_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_LAST_PUBNull()
		{
			return IsNull(tableProject.WPROJ_LAST_PUBColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_LAST_PUBNull()
		{
			base[tableProject.WPROJ_LAST_PUBColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_LAST_SAVEDNull()
		{
			return IsNull(tableProject.PROJ_LAST_SAVEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_LAST_SAVEDNull()
		{
			base[tableProject.PROJ_LAST_SAVEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableProject.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableProject.CREATED_DATEColumn] = Convert.DBNull;
		}
	}

	public class TaskRow : DataRow
	{
		private TaskDataTable tableTask;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableTask.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableTask.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableTask.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableTask.PROJ_UIDColumn];
			}
			set
			{
				base[tableTask.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableTask.TASK_UIDColumn];
			}
			set
			{
				base[tableTask.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_PARENT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTask.TASK_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PARENT_UID' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_PARENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_NAME
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_ID
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ID' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_OPTINDX
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_OPTINDXColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OPTINDX' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_OPTINDXColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MILESTONE
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_MILESTONEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MILESTONE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_MILESTONEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUMMARY
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_SUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_SUMMARY' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MARKED
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_MARKEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MARKED' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_MARKEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IGNORES_RES_CAL
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IGNORES_RES_CALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IGNORES_RES_CAL' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IGNORES_RES_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_EFFORT_DRIVEN
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_EFFORT_DRIVENColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_EFFORT_DRIVEN' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_EFFORT_DRIVENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_CRITICAL
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_CRITICALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_CRITICAL' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_CRITICALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_EXTERNAL
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_EXTERNALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_EXTERNAL' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_EXTERNALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_FROM_FINISH_SUBPROJ
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_FROM_FINISH_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_FROM_FINISH_SUBPROJ' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_FROM_FINISH_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_OVERALLOCATED
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_OVERALLOCATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_OVERALLOCATED' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_OVERALLOCATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_RECURRING
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_RECURRINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_RECURRING' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_RECURRINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_RECURRING_SUMMARY
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_RECURRING_SUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_RECURRING_SUMMARY' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_RECURRING_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUBPROJ
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_SUBPROJ' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_READONLY_SUBPROJ
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_READONLY_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_READONLY_SUBPROJ' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_READONLY_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LOCKDOWN_BY_MANAGER
		{
			get
			{
				return (bool)base[tableTask.TASK_LOCKDOWN_BY_MANAGERColumn];
			}
			set
			{
				base[tableTask.TASK_LOCKDOWN_BY_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_LEVELING_DELAY
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_LEVELING_DELAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_LEVELING_DELAY_FMT
		{
			get
			{
				try
				{
					return (short)base[tableTask.TASK_LEVELING_DELAY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY_FMT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_LEVELING_DELAY_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LEVELING_CAN_SPLIT
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_LEVELING_CAN_SPLITColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_CAN_SPLIT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_LEVELING_CAN_SPLITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LEVELING_ADJUSTS_ASSN
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_LEVELING_ADJUSTS_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_ADJUSTS_ASSN' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_LEVELING_ADJUSTS_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_DUR_IS_EST
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_DUR_IS_ESTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_IS_EST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_DUR_IS_ESTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_SCHED_DUR
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_SCHED_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_SCHED_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_SCHED_DUR_FMT
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_SCHED_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR_FMT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_SCHED_DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_DUR_VAR
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_DUR_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_VAR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_DUR_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_EAC
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_EACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EAC' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_EACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_VAC
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_VAC' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_VACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_ACT_DUR
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_ACT_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_DUR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_ACT_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_REM_DUR
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_REM_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_DUR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_REM_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_CONSTRAINT_TYPE
		{
			get
			{
				try
				{
					return (short)base[tableTask.TASK_CONSTRAINT_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_TYPE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_CONSTRAINT_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_CONSTRAINT_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_CONSTRAINT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_DATE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_CONSTRAINT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_ACT_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_START' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_ACT_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_ACT_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_FINISH' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_ACT_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_PRIORITY
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRIORITY' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_PCT_COMP
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_COMP' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_PCT_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_PCT_WORK_COMP
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_PCT_WORK_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_WORK_COMP' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_PCT_WORK_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TYPE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_FIXED_COST_ACCRUAL
		{
			get
			{
				try
				{
					return (short)base[tableTask.TASK_FIXED_COST_ACCRUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST_ACCRUAL' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_FIXED_COST_ACCRUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_DEADLINE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_DEADLINEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DEADLINE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_DEADLINEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REG_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REG_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_REG_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACT_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_ACT_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REM_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_REM_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REM_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_REM_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_FIXED_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_FIXED_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_FIXED_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACT_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_ACT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACT_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_ACT_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REM_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_REM_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REM_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_REM_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_PHY_PCT_COMP
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_PHY_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PHY_PCT_COMP' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_PHY_PCT_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_EVMETHOD
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_EVMETHODColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EVMETHOD' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_EVMETHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_OUTLINE_LEVEL
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_OUTLINE_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_LEVEL' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_OUTLINE_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_OUTLINE_NUM
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_OUTLINE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_NUM' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_OUTLINE_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_CAL_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTask.TASK_CAL_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CAL_UID' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_CAL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_SCHED_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_SCHED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_START' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_SCHED_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_START_VAR
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_START_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_VAR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_START_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_SCHED_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_SCHED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_FINISH' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_SCHED_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_FINISH_VAR
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_FINISH_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_VAR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_FINISH_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_RESUME_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_RESUME_DATE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_RESUME_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_COMPLETE_THROUGH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_COMPLETE_THROUGHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COMPLETE_THROUGH' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_COMPLETE_THROUGHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_STOP_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_STOP_DATE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_STOP_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_PRELEVELED_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_PRELEVELED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRELEVELED_START' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_PRELEVELED_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_PRELEVELED_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_PRELEVELED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRELEVELED_FINISH' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_PRELEVELED_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_EARLY_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_EARLY_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EARLY_START' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_EARLY_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_EARLY_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_EARLY_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EARLY_FINISH' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_EARLY_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_LATE_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_LATE_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LATE_START' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_LATE_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_LATE_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_LATE_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LATE_FINISH' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_LATE_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TB_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TB_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_START' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TB_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TB_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TB_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_FINISH' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TB_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TB_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TB_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TB_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TB_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TB_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TB_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TB_DUR
		{
			get
			{
				try
				{
					return (int)base[tableTask.TB_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_DUR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TB_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TB_DUR_FMT
		{
			get
			{
				try
				{
					return (short)base[tableTask.TB_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_DUR_FMT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TB_DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_BCWS
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BCWS' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_BCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_BCWP
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BCWP' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_BCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACWP
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACWP' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_ACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_FREE_SLACK
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_FREE_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FREE_SLACK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_FREE_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_TOTAL_SLACK
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_TOTAL_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TOTAL_SLACK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_TOTAL_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_HAS_LINKED_FIELDS
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_HAS_LINKED_FIELDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HAS_LINKED_FIELDS' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_HAS_LINKED_FIELDSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_WBS
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_WBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WBS' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_WBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AddPosition
		{
			get
			{
				try
				{
					return (int)base[tableTask.AddPositionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AddPosition' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.AddPositionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AddAfterTaskUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTask.AddAfterTaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AddAfterTaskUID' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.AddAfterTaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Indent
		{
			get
			{
				try
				{
					return (int)base[tableTask.IndentColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Indent' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.IndentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_DOC_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableTask.WOBJ_DOC_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_DOC_REF_CNT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.WOBJ_DOC_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_ISSUE_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableTask.WOBJ_ISSUE_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_ISSUE_REF_CNT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.WOBJ_ISSUE_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_RISK_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableTask.WOBJ_RISK_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_RISK_REF_CNT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.WOBJ_RISK_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_OTHER_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableTask.WOBJ_OTHER_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_OTHER_REF_CNT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.WOBJ_OTHER_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableTask.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableTask.PROJ_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_TYPE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.PROJ_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_EXT_PROJ_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTask.TASK_EXT_PROJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EXT_PROJ_UID' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_EXT_PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_BUDGET_COST
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_COST' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_NULL
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_NULLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_NULL' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_NULLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_BUDGET_WORK
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_WORK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_BUDGET_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_CONTACT
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_CONTACTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONTACT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_CONTACTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_COST_VAR
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST_VAR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_COST_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_CPI
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_CPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CPI' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_CPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_CV
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CV' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_CVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TaskCVP
		{
			get
			{
				try
				{
					return (int)base[tableTask.TaskCVPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCVP' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TaskCVPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_START_SLACK
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_START_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_SLACK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_START_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_FINISH_SLACK
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_FINISH_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_SLACK' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_FINISH_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HYPERLINK_FRIENDLY_NAME
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_FRIENDLY_NAME' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_HYPERLINK_FRIENDLY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HYPERLINK_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_ADDRESS' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HYPERLINK_SUB_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_HYPERLINK_SUB_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_SUB_ADDRESS' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_HYPERLINK_SUB_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_ROLLED_UP
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_ROLLED_UPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_ROLLED_UP' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_ROLLED_UPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_NOTES
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NOTES' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_SPI
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_SPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SPI' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_SPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_SV
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SV' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_SVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TaskSVP
		{
			get
			{
				try
				{
					return (int)base[tableTask.TaskSVPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskSVP' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TaskSVPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_TCPI
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_TCPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TCPI' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_TCPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_WORK_VAR
		{
			get
			{
				try
				{
					return (double)base[tableTask.TASK_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK_VAR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MANUAL
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_MANUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MANUAL' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_MANUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_ACTIVE
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_ACTIVEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_ACTIVE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_ACTIVEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_DISPSUMMARY
		{
			get
			{
				try
				{
					return (bool)base[tableTask.TASK_IS_DISPSUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_DISPSUMMARY' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_IS_DISPSUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public object TASK_START_VALUE
		{
			get
			{
				try
				{
					return base[tableTask.TASK_START_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_VALUE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_START_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public object TASK_FINISH_VALUE
		{
			get
			{
				try
				{
					return base[tableTask.TASK_FINISH_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_VALUE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_FINISH_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public object TASK_DUR_VALUE
		{
			get
			{
				try
				{
					return base[tableTask.TASK_DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_VALUE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_DATE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTask.TASK_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_DATE' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_START_TXT
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_START_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_TXT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_START_TXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_FINISH_TXT
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_FINISH_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_TXT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_FINISH_TXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_DUR
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_DUR_FMT
		{
			get
			{
				try
				{
					return (short)base[tableTask.TASK_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_FMT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_DUR_TXT
		{
			get
			{
				try
				{
					return (string)base[tableTask.TASK_DUR_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_TXT' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.TASK_DUR_TXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid StatusManager
		{
			get
			{
				try
				{
					return (Guid)base[tableTask.StatusManagerColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'StatusManager' in table 'Task' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTask.StatusManagerColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTask = (TaskDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableTask.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableTask.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PARENT_UIDNull()
		{
			return IsNull(tableTask.TASK_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PARENT_UIDNull()
		{
			base[tableTask.TASK_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableTask.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableTask.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IDNull()
		{
			return IsNull(tableTask.TASK_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IDNull()
		{
			base[tableTask.TASK_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OPTINDXNull()
		{
			return IsNull(tableTask.TASK_OPTINDXColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OPTINDXNull()
		{
			base[tableTask.TASK_OPTINDXColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MILESTONENull()
		{
			return IsNull(tableTask.TASK_IS_MILESTONEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MILESTONENull()
		{
			base[tableTask.TASK_IS_MILESTONEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_SUMMARYNull()
		{
			return IsNull(tableTask.TASK_IS_SUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_SUMMARYNull()
		{
			base[tableTask.TASK_IS_SUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MARKEDNull()
		{
			return IsNull(tableTask.TASK_IS_MARKEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MARKEDNull()
		{
			base[tableTask.TASK_IS_MARKEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IGNORES_RES_CALNull()
		{
			return IsNull(tableTask.TASK_IGNORES_RES_CALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IGNORES_RES_CALNull()
		{
			base[tableTask.TASK_IGNORES_RES_CALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_EFFORT_DRIVENNull()
		{
			return IsNull(tableTask.TASK_IS_EFFORT_DRIVENColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_EFFORT_DRIVENNull()
		{
			base[tableTask.TASK_IS_EFFORT_DRIVENColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_CRITICALNull()
		{
			return IsNull(tableTask.TASK_IS_CRITICALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_CRITICALNull()
		{
			base[tableTask.TASK_IS_CRITICALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_EXTERNALNull()
		{
			return IsNull(tableTask.TASK_IS_EXTERNALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_EXTERNALNull()
		{
			base[tableTask.TASK_IS_EXTERNALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_FROM_FINISH_SUBPROJNull()
		{
			return IsNull(tableTask.TASK_IS_FROM_FINISH_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_FROM_FINISH_SUBPROJNull()
		{
			base[tableTask.TASK_IS_FROM_FINISH_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_OVERALLOCATEDNull()
		{
			return IsNull(tableTask.TASK_IS_OVERALLOCATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_OVERALLOCATEDNull()
		{
			base[tableTask.TASK_IS_OVERALLOCATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_RECURRINGNull()
		{
			return IsNull(tableTask.TASK_IS_RECURRINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_RECURRINGNull()
		{
			base[tableTask.TASK_IS_RECURRINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_RECURRING_SUMMARYNull()
		{
			return IsNull(tableTask.TASK_IS_RECURRING_SUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_RECURRING_SUMMARYNull()
		{
			base[tableTask.TASK_IS_RECURRING_SUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_SUBPROJNull()
		{
			return IsNull(tableTask.TASK_IS_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_SUBPROJNull()
		{
			base[tableTask.TASK_IS_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_READONLY_SUBPROJNull()
		{
			return IsNull(tableTask.TASK_IS_READONLY_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_READONLY_SUBPROJNull()
		{
			base[tableTask.TASK_IS_READONLY_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAYNull()
		{
			return IsNull(tableTask.TASK_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAYNull()
		{
			base[tableTask.TASK_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAY_FMTNull()
		{
			return IsNull(tableTask.TASK_LEVELING_DELAY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAY_FMTNull()
		{
			base[tableTask.TASK_LEVELING_DELAY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_CAN_SPLITNull()
		{
			return IsNull(tableTask.TASK_LEVELING_CAN_SPLITColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_CAN_SPLITNull()
		{
			base[tableTask.TASK_LEVELING_CAN_SPLITColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_ADJUSTS_ASSNNull()
		{
			return IsNull(tableTask.TASK_LEVELING_ADJUSTS_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_ADJUSTS_ASSNNull()
		{
			base[tableTask.TASK_LEVELING_ADJUSTS_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_IS_ESTNull()
		{
			return IsNull(tableTask.TASK_DUR_IS_ESTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_IS_ESTNull()
		{
			base[tableTask.TASK_DUR_IS_ESTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DURNull()
		{
			return IsNull(tableTask.TASK_SCHED_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DURNull()
		{
			base[tableTask.TASK_SCHED_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DUR_FMTNull()
		{
			return IsNull(tableTask.TASK_SCHED_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DUR_FMTNull()
		{
			base[tableTask.TASK_SCHED_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_VARNull()
		{
			return IsNull(tableTask.TASK_DUR_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_VARNull()
		{
			base[tableTask.TASK_DUR_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EACNull()
		{
			return IsNull(tableTask.TASK_EACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EACNull()
		{
			base[tableTask.TASK_EACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_VACNull()
		{
			return IsNull(tableTask.TASK_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_VACNull()
		{
			base[tableTask.TASK_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_DURNull()
		{
			return IsNull(tableTask.TASK_ACT_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_DURNull()
		{
			base[tableTask.TASK_ACT_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_DURNull()
		{
			return IsNull(tableTask.TASK_REM_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_DURNull()
		{
			base[tableTask.TASK_REM_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_TYPENull()
		{
			return IsNull(tableTask.TASK_CONSTRAINT_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_TYPENull()
		{
			base[tableTask.TASK_CONSTRAINT_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_DATENull()
		{
			return IsNull(tableTask.TASK_CONSTRAINT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_DATENull()
		{
			base[tableTask.TASK_CONSTRAINT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_STARTNull()
		{
			return IsNull(tableTask.TASK_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_STARTNull()
		{
			base[tableTask.TASK_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_FINISHNull()
		{
			return IsNull(tableTask.TASK_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_FINISHNull()
		{
			base[tableTask.TASK_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRIORITYNull()
		{
			return IsNull(tableTask.TASK_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRIORITYNull()
		{
			base[tableTask.TASK_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_COMPNull()
		{
			return IsNull(tableTask.TASK_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_COMPNull()
		{
			base[tableTask.TASK_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_WORK_COMPNull()
		{
			return IsNull(tableTask.TASK_PCT_WORK_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_WORK_COMPNull()
		{
			base[tableTask.TASK_PCT_WORK_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TYPENull()
		{
			return IsNull(tableTask.TASK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TYPENull()
		{
			base[tableTask.TASK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COST_ACCRUALNull()
		{
			return IsNull(tableTask.TASK_FIXED_COST_ACCRUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COST_ACCRUALNull()
		{
			base[tableTask.TASK_FIXED_COST_ACCRUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DEADLINENull()
		{
			return IsNull(tableTask.TASK_DEADLINEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DEADLINENull()
		{
			base[tableTask.TASK_DEADLINEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORKNull()
		{
			return IsNull(tableTask.TASK_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORKNull()
		{
			base[tableTask.TASK_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_WORKNull()
		{
			return IsNull(tableTask.TASK_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_WORKNull()
		{
			base[tableTask.TASK_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REG_WORKNull()
		{
			return IsNull(tableTask.TASK_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REG_WORKNull()
		{
			base[tableTask.TASK_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_WORKNull()
		{
			return IsNull(tableTask.TASK_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_WORKNull()
		{
			base[tableTask.TASK_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_WORKNull()
		{
			return IsNull(tableTask.TASK_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_WORKNull()
		{
			base[tableTask.TASK_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_WORKNull()
		{
			return IsNull(tableTask.TASK_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_WORKNull()
		{
			base[tableTask.TASK_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_WORKNull()
		{
			return IsNull(tableTask.TASK_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_WORKNull()
		{
			base[tableTask.TASK_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COSTNull()
		{
			return IsNull(tableTask.TASK_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COSTNull()
		{
			base[tableTask.TASK_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_COSTNull()
		{
			return IsNull(tableTask.TASK_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_COSTNull()
		{
			base[tableTask.TASK_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COSTNull()
		{
			return IsNull(tableTask.TASK_FIXED_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COSTNull()
		{
			base[tableTask.TASK_FIXED_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_COSTNull()
		{
			return IsNull(tableTask.TASK_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_COSTNull()
		{
			base[tableTask.TASK_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_COSTNull()
		{
			return IsNull(tableTask.TASK_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_COSTNull()
		{
			base[tableTask.TASK_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_COSTNull()
		{
			return IsNull(tableTask.TASK_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_COSTNull()
		{
			base[tableTask.TASK_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_COSTNull()
		{
			return IsNull(tableTask.TASK_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_COSTNull()
		{
			base[tableTask.TASK_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PHY_PCT_COMPNull()
		{
			return IsNull(tableTask.TASK_PHY_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PHY_PCT_COMPNull()
		{
			base[tableTask.TASK_PHY_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EVMETHODNull()
		{
			return IsNull(tableTask.TASK_EVMETHODColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EVMETHODNull()
		{
			base[tableTask.TASK_EVMETHODColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_LEVELNull()
		{
			return IsNull(tableTask.TASK_OUTLINE_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_LEVELNull()
		{
			base[tableTask.TASK_OUTLINE_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_NUMNull()
		{
			return IsNull(tableTask.TASK_OUTLINE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_NUMNull()
		{
			base[tableTask.TASK_OUTLINE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CAL_UIDNull()
		{
			return IsNull(tableTask.TASK_CAL_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CAL_UIDNull()
		{
			base[tableTask.TASK_CAL_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_STARTNull()
		{
			return IsNull(tableTask.TASK_SCHED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_STARTNull()
		{
			base[tableTask.TASK_SCHED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_VARNull()
		{
			return IsNull(tableTask.TASK_START_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_VARNull()
		{
			base[tableTask.TASK_START_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_FINISHNull()
		{
			return IsNull(tableTask.TASK_SCHED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_FINISHNull()
		{
			base[tableTask.TASK_SCHED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_VARNull()
		{
			return IsNull(tableTask.TASK_FINISH_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_VARNull()
		{
			base[tableTask.TASK_FINISH_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_RESUME_DATENull()
		{
			return IsNull(tableTask.TASK_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_RESUME_DATENull()
		{
			base[tableTask.TASK_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COMPLETE_THROUGHNull()
		{
			return IsNull(tableTask.TASK_COMPLETE_THROUGHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COMPLETE_THROUGHNull()
		{
			base[tableTask.TASK_COMPLETE_THROUGHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_STOP_DATENull()
		{
			return IsNull(tableTask.TASK_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_STOP_DATENull()
		{
			base[tableTask.TASK_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRELEVELED_STARTNull()
		{
			return IsNull(tableTask.TASK_PRELEVELED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRELEVELED_STARTNull()
		{
			base[tableTask.TASK_PRELEVELED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRELEVELED_FINISHNull()
		{
			return IsNull(tableTask.TASK_PRELEVELED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRELEVELED_FINISHNull()
		{
			base[tableTask.TASK_PRELEVELED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EARLY_STARTNull()
		{
			return IsNull(tableTask.TASK_EARLY_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EARLY_STARTNull()
		{
			base[tableTask.TASK_EARLY_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EARLY_FINISHNull()
		{
			return IsNull(tableTask.TASK_EARLY_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EARLY_FINISHNull()
		{
			base[tableTask.TASK_EARLY_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LATE_STARTNull()
		{
			return IsNull(tableTask.TASK_LATE_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LATE_STARTNull()
		{
			base[tableTask.TASK_LATE_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LATE_FINISHNull()
		{
			return IsNull(tableTask.TASK_LATE_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LATE_FINISHNull()
		{
			base[tableTask.TASK_LATE_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_STARTNull()
		{
			return IsNull(tableTask.TB_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_STARTNull()
		{
			base[tableTask.TB_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_FINISHNull()
		{
			return IsNull(tableTask.TB_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_FINISHNull()
		{
			base[tableTask.TB_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_COSTNull()
		{
			return IsNull(tableTask.TB_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_COSTNull()
		{
			base[tableTask.TB_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_WORKNull()
		{
			return IsNull(tableTask.TB_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_WORKNull()
		{
			base[tableTask.TB_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_DURNull()
		{
			return IsNull(tableTask.TB_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_DURNull()
		{
			base[tableTask.TB_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_DUR_FMTNull()
		{
			return IsNull(tableTask.TB_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_DUR_FMTNull()
		{
			base[tableTask.TB_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BCWSNull()
		{
			return IsNull(tableTask.TASK_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BCWSNull()
		{
			base[tableTask.TASK_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BCWPNull()
		{
			return IsNull(tableTask.TASK_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BCWPNull()
		{
			base[tableTask.TASK_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACWPNull()
		{
			return IsNull(tableTask.TASK_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACWPNull()
		{
			base[tableTask.TASK_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FREE_SLACKNull()
		{
			return IsNull(tableTask.TASK_FREE_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FREE_SLACKNull()
		{
			base[tableTask.TASK_FREE_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TOTAL_SLACKNull()
		{
			return IsNull(tableTask.TASK_TOTAL_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TOTAL_SLACKNull()
		{
			base[tableTask.TASK_TOTAL_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HAS_LINKED_FIELDSNull()
		{
			return IsNull(tableTask.TASK_HAS_LINKED_FIELDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HAS_LINKED_FIELDSNull()
		{
			base[tableTask.TASK_HAS_LINKED_FIELDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WBSNull()
		{
			return IsNull(tableTask.TASK_WBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WBSNull()
		{
			base[tableTask.TASK_WBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAddPositionNull()
		{
			return IsNull(tableTask.AddPositionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAddPositionNull()
		{
			base[tableTask.AddPositionColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAddAfterTaskUIDNull()
		{
			return IsNull(tableTask.AddAfterTaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAddAfterTaskUIDNull()
		{
			base[tableTask.AddAfterTaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIndentNull()
		{
			return IsNull(tableTask.IndentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIndentNull()
		{
			base[tableTask.IndentColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_DOC_REF_CNTNull()
		{
			return IsNull(tableTask.WOBJ_DOC_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_DOC_REF_CNTNull()
		{
			base[tableTask.WOBJ_DOC_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_ISSUE_REF_CNTNull()
		{
			return IsNull(tableTask.WOBJ_ISSUE_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_ISSUE_REF_CNTNull()
		{
			base[tableTask.WOBJ_ISSUE_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_RISK_REF_CNTNull()
		{
			return IsNull(tableTask.WOBJ_RISK_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_RISK_REF_CNTNull()
		{
			base[tableTask.WOBJ_RISK_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_OTHER_REF_CNTNull()
		{
			return IsNull(tableTask.WOBJ_OTHER_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_OTHER_REF_CNTNull()
		{
			base[tableTask.WOBJ_OTHER_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableTask.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableTask.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableTask.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableTask.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableTask.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableTask.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_TYPENull()
		{
			return IsNull(tableTask.PROJ_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_TYPENull()
		{
			base[tableTask.PROJ_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EXT_PROJ_UIDNull()
		{
			return IsNull(tableTask.TASK_EXT_PROJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EXT_PROJ_UIDNull()
		{
			base[tableTask.TASK_EXT_PROJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_COSTNull()
		{
			return IsNull(tableTask.TASK_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_COSTNull()
		{
			base[tableTask.TASK_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_NULLNull()
		{
			return IsNull(tableTask.TASK_IS_NULLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_NULLNull()
		{
			base[tableTask.TASK_IS_NULLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_WORKNull()
		{
			return IsNull(tableTask.TASK_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_WORKNull()
		{
			base[tableTask.TASK_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONTACTNull()
		{
			return IsNull(tableTask.TASK_CONTACTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONTACTNull()
		{
			base[tableTask.TASK_CONTACTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COST_VARNull()
		{
			return IsNull(tableTask.TASK_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COST_VARNull()
		{
			base[tableTask.TASK_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CPINull()
		{
			return IsNull(tableTask.TASK_CPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CPINull()
		{
			base[tableTask.TASK_CPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CVNull()
		{
			return IsNull(tableTask.TASK_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CVNull()
		{
			base[tableTask.TASK_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCVPNull()
		{
			return IsNull(tableTask.TaskCVPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCVPNull()
		{
			base[tableTask.TaskCVPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_SLACKNull()
		{
			return IsNull(tableTask.TASK_START_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_SLACKNull()
		{
			base[tableTask.TASK_START_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_SLACKNull()
		{
			return IsNull(tableTask.TASK_FINISH_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_SLACKNull()
		{
			base[tableTask.TASK_FINISH_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableTask.TASK_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableTask.TASK_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableTask.TASK_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_ADDRESSNull()
		{
			base[tableTask.TASK_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_SUB_ADDRESSNull()
		{
			return IsNull(tableTask.TASK_HYPERLINK_SUB_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_SUB_ADDRESSNull()
		{
			base[tableTask.TASK_HYPERLINK_SUB_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_ROLLED_UPNull()
		{
			return IsNull(tableTask.TASK_IS_ROLLED_UPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_ROLLED_UPNull()
		{
			base[tableTask.TASK_IS_ROLLED_UPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NOTESNull()
		{
			return IsNull(tableTask.TASK_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NOTESNull()
		{
			base[tableTask.TASK_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SPINull()
		{
			return IsNull(tableTask.TASK_SPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SPINull()
		{
			base[tableTask.TASK_SPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SVNull()
		{
			return IsNull(tableTask.TASK_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SVNull()
		{
			base[tableTask.TASK_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskSVPNull()
		{
			return IsNull(tableTask.TaskSVPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskSVPNull()
		{
			base[tableTask.TaskSVPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TCPINull()
		{
			return IsNull(tableTask.TASK_TCPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TCPINull()
		{
			base[tableTask.TASK_TCPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORK_VARNull()
		{
			return IsNull(tableTask.TASK_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORK_VARNull()
		{
			base[tableTask.TASK_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MANUALNull()
		{
			return IsNull(tableTask.TASK_IS_MANUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MANUALNull()
		{
			base[tableTask.TASK_IS_MANUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_ACTIVENull()
		{
			return IsNull(tableTask.TASK_IS_ACTIVEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_ACTIVENull()
		{
			base[tableTask.TASK_IS_ACTIVEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_DISPSUMMARYNull()
		{
			return IsNull(tableTask.TASK_IS_DISPSUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_DISPSUMMARYNull()
		{
			base[tableTask.TASK_IS_DISPSUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_VALUENull()
		{
			return IsNull(tableTask.TASK_START_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_VALUENull()
		{
			base[tableTask.TASK_START_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_VALUENull()
		{
			return IsNull(tableTask.TASK_FINISH_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_VALUENull()
		{
			base[tableTask.TASK_FINISH_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_VALUENull()
		{
			return IsNull(tableTask.TASK_DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_VALUENull()
		{
			base[tableTask.TASK_DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_DATENull()
		{
			return IsNull(tableTask.TASK_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_DATENull()
		{
			base[tableTask.TASK_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_DATENull()
		{
			return IsNull(tableTask.TASK_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_DATENull()
		{
			base[tableTask.TASK_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_TXTNull()
		{
			return IsNull(tableTask.TASK_START_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_TXTNull()
		{
			base[tableTask.TASK_START_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_TXTNull()
		{
			return IsNull(tableTask.TASK_FINISH_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_TXTNull()
		{
			base[tableTask.TASK_FINISH_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DURNull()
		{
			return IsNull(tableTask.TASK_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DURNull()
		{
			base[tableTask.TASK_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_FMTNull()
		{
			return IsNull(tableTask.TASK_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_FMTNull()
		{
			base[tableTask.TASK_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_TXTNull()
		{
			return IsNull(tableTask.TASK_DUR_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_TXTNull()
		{
			base[tableTask.TASK_DUR_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsStatusManagerNull()
		{
			return IsNull(tableTask.StatusManagerColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetStatusManagerNull()
		{
			base[tableTask.StatusManagerColumn] = Convert.DBNull;
		}
	}

	public class ProjectResourceRow : DataRow
	{
		private ProjectResourceDataTable tableProjectResource;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableProjectResource.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableProjectResource.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableProjectResource.PROJ_UIDColumn];
			}
			set
			{
				base[tableProjectResource.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableProjectResource.RES_UIDColumn];
			}
			set
			{
				base[tableProjectResource.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_AD_GUID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectResource.RES_AD_GUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AD_GUID' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_AD_GUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.RES_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ID' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_INITIALS
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_INITIALSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_INITIALS' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_INITIALSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_PHONETICS
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_PHONETICSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_PHONETICS' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_PHONETICSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_CODE
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_CODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CODE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_CODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_GROUP
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_GROUPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_GROUP' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_HYPERLINK_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_ADDRESS' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_HYPERLINK_FRIENDLY_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_FRIENDLY_NAME' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_HYPERLINK_FRIENDLY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_HYPERLINK_SUB_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_HYPERLINK_SUB_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_SUB_ADDRESS' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_HYPERLINK_SUB_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.RES_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TYPE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_BOOKING_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.RES_BOOKING_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BOOKING_TYPE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_BOOKING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_MATERIAL_LABEL
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_MATERIAL_LABELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_MATERIAL_LABEL' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_MATERIAL_LABELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_STD_RATE
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_STD_RATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_STD_RATE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_STD_RATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_STD_RATE_FMT
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.RES_STD_RATE_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_STD_RATE_FMT' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_STD_RATE_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_PEAK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_PEAKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_PEAK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_PEAKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_COST
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_OVT_COST' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_OVT_RATE
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_OVT_RATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_OVT_RATE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_OVT_RATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_OVT_RATE_FMT
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.RES_OVT_RATE_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_OVT_RATE_FMT' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_OVT_RATE_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_COST_PER_USE
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_COST_PER_USEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST_PER_USE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_COST_PER_USEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_ACT_COST
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ACT_COST' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_ACT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_ACT_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ACT_OVT_COST' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_ACT_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_REM_COST
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_REM_COST' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_REM_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_REM_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_REM_OVT_COST' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_REM_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_ACT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ACT_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_ACT_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ACT_OVT_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_ACT_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_OVT_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_REM_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_REM_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_REM_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_REM_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_REM_OVT_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_REM_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_REG_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_REG_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_REG_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short RES_ACCRUE_AT
		{
			get
			{
				try
				{
					return (short)base[tableProjectResource.RES_ACCRUE_ATColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ACCRUE_AT' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_ACCRUE_ATColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_AVAIL_FROM
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectResource.RES_AVAIL_FROMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AVAIL_FROM' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_AVAIL_FROMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_AVAIL_TO
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectResource.RES_AVAIL_TOColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AVAIL_TO' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_AVAIL_TOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_MAX_UNITS
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_MAX_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_MAX_UNITS' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_MAX_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_HAS_NOTES
		{
			get
			{
				try
				{
					return (bool)base[tableProjectResource.RES_HAS_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HAS_NOTES' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_HAS_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WRES_ACCOUNT
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.WRES_ACCOUNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_ACCOUNT' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.WRES_ACCOUNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WRES_EMAIL
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.WRES_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.WRES_EMAILColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_ASSN_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectResource.RES_ASSN_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ASSN_START' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_ASSN_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_ASSN_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectResource.RES_ASSN_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ASSN_FINISH' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_ASSN_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_ACWP
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ACWP' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_ACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_BCWP
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BCWP' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_BCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_BCWS
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BCWS' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_BCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_PCT_WORK_COMPLETE
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.RES_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_PCT_WORK_COMPLETE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_PCT_WORK_COMPLETEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_CAN_LEVEL
		{
			get
			{
				try
				{
					return (bool)base[tableProjectResource.RES_CAN_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CAN_LEVEL' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_CAN_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_HAS_LINKED_FIELDS
		{
			get
			{
				try
				{
					return (bool)base[tableProjectResource.RES_HAS_LINKED_FIELDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HAS_LINKED_FIELDS' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_HAS_LINKED_FIELDSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_IS_OVERALLOCATED
		{
			get
			{
				try
				{
					return (bool)base[tableProjectResource.RES_IS_OVERALLOCATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_IS_OVERALLOCATED' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_IS_OVERALLOCATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_IS_ENTERPRISE_RESOURCE
		{
			get
			{
				try
				{
					return (bool)base[tableProjectResource.RES_IS_ENTERPRISE_RESOURCEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_IS_ENTERPRISE_RESOURCE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_IS_ENTERPRISE_RESOURCEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_DEF_ASSN_OWNER
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectResource.RES_DEF_ASSN_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_DEF_ASSN_OWNER' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_DEF_ASSN_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceIsBudget
		{
			get
			{
				try
				{
					return (bool)base[tableProjectResource.ResourceIsBudgetColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceIsBudget' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.ResourceIsBudgetColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_BUDGET_COST
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BUDGET_COST' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_BUDGET_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BUDGET_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_BUDGET_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_COST_CENTER
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_COST_CENTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST_CENTER' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_COST_CENTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_DIGITS
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.PROJ_OPT_CURRENCY_DIGITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_DIGITS' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.PROJ_OPT_CURRENCY_DIGITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_POSITION
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.PROJ_OPT_CURRENCY_POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_POSITION' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.PROJ_OPT_CURRENCY_POSITIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_OPT_CURRENCY_SYMBOL
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.PROJ_OPT_CURRENCY_SYMBOLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_SYMBOL' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.PROJ_OPT_CURRENCY_SYMBOLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NOTES
		{
			get
			{
				try
				{
					return (string)base[tableProjectResource.RES_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NOTES' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_COST_VAR
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST_VAR' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_COST_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_CV
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CV' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_CVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceIsGeneric
		{
			get
			{
				try
				{
					return (bool)base[tableProjectResource.ResourceIsGenericColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceIsGeneric' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.ResourceIsGenericColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_SV
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_SV' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_SVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_VAC
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_VAC' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_VACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_WORK_VAR
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RES_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_WORK_VAR' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RES_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RB_BASE_WORK
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RB_BASE_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RB_BASE_WORK' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RB_BASE_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RB_BASE_COST
		{
			get
			{
				try
				{
					return (double)base[tableProjectResource.RB_BASE_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RB_BASE_COST' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.RB_BASE_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectResource.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectResource.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'ProjectResource' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResource.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectResourceRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectResource = (ProjectResourceDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableProjectResource.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableProjectResource.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AD_GUIDNull()
		{
			return IsNull(tableProjectResource.RES_AD_GUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AD_GUIDNull()
		{
			base[tableProjectResource.RES_AD_GUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableProjectResource.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableProjectResource.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IDNull()
		{
			return IsNull(tableProjectResource.RES_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IDNull()
		{
			base[tableProjectResource.RES_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_INITIALSNull()
		{
			return IsNull(tableProjectResource.RES_INITIALSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_INITIALSNull()
		{
			base[tableProjectResource.RES_INITIALSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_PHONETICSNull()
		{
			return IsNull(tableProjectResource.RES_PHONETICSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_PHONETICSNull()
		{
			base[tableProjectResource.RES_PHONETICSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CODENull()
		{
			return IsNull(tableProjectResource.RES_CODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CODENull()
		{
			base[tableProjectResource.RES_CODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_GROUPNull()
		{
			return IsNull(tableProjectResource.RES_GROUPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_GROUPNull()
		{
			base[tableProjectResource.RES_GROUPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableProjectResource.RES_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_ADDRESSNull()
		{
			base[tableProjectResource.RES_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableProjectResource.RES_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableProjectResource.RES_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_SUB_ADDRESSNull()
		{
			return IsNull(tableProjectResource.RES_HYPERLINK_SUB_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_SUB_ADDRESSNull()
		{
			base[tableProjectResource.RES_HYPERLINK_SUB_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TYPENull()
		{
			return IsNull(tableProjectResource.RES_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TYPENull()
		{
			base[tableProjectResource.RES_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BOOKING_TYPENull()
		{
			return IsNull(tableProjectResource.RES_BOOKING_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BOOKING_TYPENull()
		{
			base[tableProjectResource.RES_BOOKING_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_MATERIAL_LABELNull()
		{
			return IsNull(tableProjectResource.RES_MATERIAL_LABELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_MATERIAL_LABELNull()
		{
			base[tableProjectResource.RES_MATERIAL_LABELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_STD_RATENull()
		{
			return IsNull(tableProjectResource.RES_STD_RATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_STD_RATENull()
		{
			base[tableProjectResource.RES_STD_RATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_STD_RATE_FMTNull()
		{
			return IsNull(tableProjectResource.RES_STD_RATE_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_STD_RATE_FMTNull()
		{
			base[tableProjectResource.RES_STD_RATE_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_PEAKNull()
		{
			return IsNull(tableProjectResource.RES_PEAKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_PEAKNull()
		{
			base[tableProjectResource.RES_PEAKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COSTNull()
		{
			return IsNull(tableProjectResource.RES_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COSTNull()
		{
			base[tableProjectResource.RES_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_OVT_COSTNull()
		{
			return IsNull(tableProjectResource.RES_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_OVT_COSTNull()
		{
			base[tableProjectResource.RES_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_OVT_RATENull()
		{
			return IsNull(tableProjectResource.RES_OVT_RATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_OVT_RATENull()
		{
			base[tableProjectResource.RES_OVT_RATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_OVT_RATE_FMTNull()
		{
			return IsNull(tableProjectResource.RES_OVT_RATE_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_OVT_RATE_FMTNull()
		{
			base[tableProjectResource.RES_OVT_RATE_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COST_PER_USENull()
		{
			return IsNull(tableProjectResource.RES_COST_PER_USEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COST_PER_USENull()
		{
			base[tableProjectResource.RES_COST_PER_USEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ACT_COSTNull()
		{
			return IsNull(tableProjectResource.RES_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ACT_COSTNull()
		{
			base[tableProjectResource.RES_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ACT_OVT_COSTNull()
		{
			return IsNull(tableProjectResource.RES_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ACT_OVT_COSTNull()
		{
			base[tableProjectResource.RES_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_REM_COSTNull()
		{
			return IsNull(tableProjectResource.RES_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_REM_COSTNull()
		{
			base[tableProjectResource.RES_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_REM_OVT_COSTNull()
		{
			return IsNull(tableProjectResource.RES_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_REM_OVT_COSTNull()
		{
			base[tableProjectResource.RES_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_WORKNull()
		{
			return IsNull(tableProjectResource.RES_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_WORKNull()
		{
			base[tableProjectResource.RES_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ACT_WORKNull()
		{
			return IsNull(tableProjectResource.RES_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ACT_WORKNull()
		{
			base[tableProjectResource.RES_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ACT_OVT_WORKNull()
		{
			return IsNull(tableProjectResource.RES_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ACT_OVT_WORKNull()
		{
			base[tableProjectResource.RES_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_OVT_WORKNull()
		{
			return IsNull(tableProjectResource.RES_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_OVT_WORKNull()
		{
			base[tableProjectResource.RES_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_REM_WORKNull()
		{
			return IsNull(tableProjectResource.RES_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_REM_WORKNull()
		{
			base[tableProjectResource.RES_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_REM_OVT_WORKNull()
		{
			return IsNull(tableProjectResource.RES_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_REM_OVT_WORKNull()
		{
			base[tableProjectResource.RES_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_REG_WORKNull()
		{
			return IsNull(tableProjectResource.RES_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_REG_WORKNull()
		{
			base[tableProjectResource.RES_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ACCRUE_ATNull()
		{
			return IsNull(tableProjectResource.RES_ACCRUE_ATColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ACCRUE_ATNull()
		{
			base[tableProjectResource.RES_ACCRUE_ATColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AVAIL_FROMNull()
		{
			return IsNull(tableProjectResource.RES_AVAIL_FROMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AVAIL_FROMNull()
		{
			base[tableProjectResource.RES_AVAIL_FROMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AVAIL_TONull()
		{
			return IsNull(tableProjectResource.RES_AVAIL_TOColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AVAIL_TONull()
		{
			base[tableProjectResource.RES_AVAIL_TOColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_MAX_UNITSNull()
		{
			return IsNull(tableProjectResource.RES_MAX_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_MAX_UNITSNull()
		{
			base[tableProjectResource.RES_MAX_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HAS_NOTESNull()
		{
			return IsNull(tableProjectResource.RES_HAS_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HAS_NOTESNull()
		{
			base[tableProjectResource.RES_HAS_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_ACCOUNTNull()
		{
			return IsNull(tableProjectResource.WRES_ACCOUNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_ACCOUNTNull()
		{
			base[tableProjectResource.WRES_ACCOUNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAILNull()
		{
			return IsNull(tableProjectResource.WRES_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAILNull()
		{
			base[tableProjectResource.WRES_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ASSN_STARTNull()
		{
			return IsNull(tableProjectResource.RES_ASSN_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ASSN_STARTNull()
		{
			base[tableProjectResource.RES_ASSN_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ASSN_FINISHNull()
		{
			return IsNull(tableProjectResource.RES_ASSN_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ASSN_FINISHNull()
		{
			base[tableProjectResource.RES_ASSN_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ACWPNull()
		{
			return IsNull(tableProjectResource.RES_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ACWPNull()
		{
			base[tableProjectResource.RES_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BCWPNull()
		{
			return IsNull(tableProjectResource.RES_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BCWPNull()
		{
			base[tableProjectResource.RES_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BCWSNull()
		{
			return IsNull(tableProjectResource.RES_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BCWSNull()
		{
			base[tableProjectResource.RES_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_PCT_WORK_COMPLETENull()
		{
			return IsNull(tableProjectResource.RES_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_PCT_WORK_COMPLETENull()
		{
			base[tableProjectResource.RES_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CAN_LEVELNull()
		{
			return IsNull(tableProjectResource.RES_CAN_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CAN_LEVELNull()
		{
			base[tableProjectResource.RES_CAN_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HAS_LINKED_FIELDSNull()
		{
			return IsNull(tableProjectResource.RES_HAS_LINKED_FIELDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HAS_LINKED_FIELDSNull()
		{
			base[tableProjectResource.RES_HAS_LINKED_FIELDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IS_OVERALLOCATEDNull()
		{
			return IsNull(tableProjectResource.RES_IS_OVERALLOCATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IS_OVERALLOCATEDNull()
		{
			base[tableProjectResource.RES_IS_OVERALLOCATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IS_ENTERPRISE_RESOURCENull()
		{
			return IsNull(tableProjectResource.RES_IS_ENTERPRISE_RESOURCEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IS_ENTERPRISE_RESOURCENull()
		{
			base[tableProjectResource.RES_IS_ENTERPRISE_RESOURCEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_DEF_ASSN_OWNERNull()
		{
			return IsNull(tableProjectResource.RES_DEF_ASSN_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_DEF_ASSN_OWNERNull()
		{
			base[tableProjectResource.RES_DEF_ASSN_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceIsBudgetNull()
		{
			return IsNull(tableProjectResource.ResourceIsBudgetColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceIsBudgetNull()
		{
			base[tableProjectResource.ResourceIsBudgetColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BUDGET_COSTNull()
		{
			return IsNull(tableProjectResource.RES_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BUDGET_COSTNull()
		{
			base[tableProjectResource.RES_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BUDGET_WORKNull()
		{
			return IsNull(tableProjectResource.RES_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BUDGET_WORKNull()
		{
			base[tableProjectResource.RES_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COST_CENTERNull()
		{
			return IsNull(tableProjectResource.RES_COST_CENTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COST_CENTERNull()
		{
			base[tableProjectResource.RES_COST_CENTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableProjectResource.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableProjectResource.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_DIGITSNull()
		{
			return IsNull(tableProjectResource.PROJ_OPT_CURRENCY_DIGITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_DIGITSNull()
		{
			base[tableProjectResource.PROJ_OPT_CURRENCY_DIGITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_POSITIONNull()
		{
			return IsNull(tableProjectResource.PROJ_OPT_CURRENCY_POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_POSITIONNull()
		{
			base[tableProjectResource.PROJ_OPT_CURRENCY_POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			return IsNull(tableProjectResource.PROJ_OPT_CURRENCY_SYMBOLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			base[tableProjectResource.PROJ_OPT_CURRENCY_SYMBOLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NOTESNull()
		{
			return IsNull(tableProjectResource.RES_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NOTESNull()
		{
			base[tableProjectResource.RES_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COST_VARNull()
		{
			return IsNull(tableProjectResource.RES_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COST_VARNull()
		{
			base[tableProjectResource.RES_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CVNull()
		{
			return IsNull(tableProjectResource.RES_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CVNull()
		{
			base[tableProjectResource.RES_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceIsGenericNull()
		{
			return IsNull(tableProjectResource.ResourceIsGenericColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceIsGenericNull()
		{
			base[tableProjectResource.ResourceIsGenericColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_SVNull()
		{
			return IsNull(tableProjectResource.RES_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_SVNull()
		{
			base[tableProjectResource.RES_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_VACNull()
		{
			return IsNull(tableProjectResource.RES_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_VACNull()
		{
			base[tableProjectResource.RES_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_WORK_VARNull()
		{
			return IsNull(tableProjectResource.RES_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_WORK_VARNull()
		{
			base[tableProjectResource.RES_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRB_BASE_WORKNull()
		{
			return IsNull(tableProjectResource.RB_BASE_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRB_BASE_WORKNull()
		{
			base[tableProjectResource.RB_BASE_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRB_BASE_COSTNull()
		{
			return IsNull(tableProjectResource.RB_BASE_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRB_BASE_COSTNull()
		{
			base[tableProjectResource.RB_BASE_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableProjectResource.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableProjectResource.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableProjectResource.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableProjectResource.CREATED_DATEColumn] = Convert.DBNull;
		}
	}

	public class AssignmentRow : DataRow
	{
		private AssignmentDataTable tableAssignment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableAssignment.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableAssignment.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAssignment.PROJ_UIDColumn];
			}
			set
			{
				base[tableAssignment.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableAssignment.TASK_UIDColumn];
			}
			set
			{
				base[tableAssignment.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableAssignment.ASSN_UIDColumn];
			}
			set
			{
				base[tableAssignment.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableAssignment.RES_UIDColumn];
			}
			set
			{
				base[tableAssignment.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_PARENT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.ASSN_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PARENT_UID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_PARENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_ACT_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_ACT_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_WORK_CONTOUR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_WORK_CONTOURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK_CONTOUR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_WORK_CONTOURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_DELAY
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DELAY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_DELAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_LEVELING_DELAY
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_LEVELING_DELAY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_LEVELING_DELAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_COST_RATE_TABLE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_COST_RATE_TABLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_RATE_TABLE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_COST_RATE_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_UNITS
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UNITS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REG_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REG_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REG_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REM_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REM_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACT_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REM_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REM_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double AB_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.AB_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AB_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.AB_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AB_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.AB_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double AB_COST_PER_USE
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.AB_COST_PER_USEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_COST_PER_USE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_COST_PER_USEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double AB_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.AB_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_RESUME_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESUME_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_RESUME_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_STOP_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_STOP_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_STOP_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_ENTSUMPROJID
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_ENTSUMPROJIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ENTSUMPROJID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ENTSUMPROJIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACT_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REM_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REM_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REM_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REM_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_PCT_WORK_COMPLETE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PCT_WORK_COMPLETE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_PCT_WORK_COMPLETEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACWP
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACWP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_BCWP
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BCWP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_BCWS
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BCWS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_BOOKING_TYPE
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.ASSN_BOOKING_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BOOKING_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BOOKING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_DEMAND_REQ
		{
			get
			{
				try
				{
					return (byte)base[tableAssignment.ASSN_DEMAND_REQColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DEMAND_REQ' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_DEMAND_REQColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_MATERIAL_RATE_FMT
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.ASSN_MATERIAL_RATE_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_MATERIAL_RATE_FMT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_MATERIAL_RATE_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_DELAY_FMT
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.ASSN_DELAY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DELAY_FMT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_DELAY_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_START_VAR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_START_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_START_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_FINISH_VAR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_FINISH_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_FINISH_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_HAS_LINKED_FIELDS
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_HAS_LINKED_FIELDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HAS_LINKED_FIELDS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_HAS_LINKED_FIELDSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_LOCKDOWN_BY_MANAGER
		{
			get
			{
				return (bool)base[tableAssignment.WASSN_LOCKDOWN_BY_MANAGERColumn];
			}
			set
			{
				base[tableAssignment.WASSN_LOCKDOWN_BY_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_IS_NEW_ASSN
		{
			get
			{
				return (bool)base[tableAssignment.WASSN_IS_NEW_ASSNColumn];
			}
			set
			{
				base[tableAssignment.WASSN_IS_NEW_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_IS_CONFIRMED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_IS_CONFIRMEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_CONFIRMED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_IS_CONFIRMEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_IS_PUBLISHED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_IS_PUBLISHEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_PUBLISHED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_IS_PUBLISHEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_IS_OVERALLOCATED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_IS_OVERALLOCATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_OVERALLOCATED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_IS_OVERALLOCATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_RES_TYPE
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_RES_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RES_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_RESPONSE_PENDING
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_RESPONSE_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESPONSE_PENDING' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_RESPONSE_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_UPDATE_NEEDED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_UPDATE_NEEDEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UPDATE_NEEDED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_UPDATE_NEEDEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID_OWNER
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.RES_UID_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_UID_OWNER' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_UID_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_BUDGET_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BUDGET_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_BUDGET_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BUDGET_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BUDGET_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_DIGITS
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.PROJ_OPT_CURRENCY_DIGITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_DIGITS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_CURRENCY_DIGITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_POSITION
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.PROJ_OPT_CURRENCY_POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_POSITION' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_CURRENCY_POSITIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_OPT_CURRENCY_SYMBOL
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.PROJ_OPT_CURRENCY_SYMBOLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_SYMBOL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_CURRENCY_SYMBOLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_COST_VAR
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_COST_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_CV
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CV' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_CVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_HYPERLINK_FRIENDLY_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.ASSN_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HYPERLINK_FRIENDLY_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_HYPERLINK_FRIENDLY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_HYPERLINK_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.ASSN_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HYPERLINK_ADDRESS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string AssignmentHyperlinkHref
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.AssignmentHyperlinkHrefColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentHyperlinkHref' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AssignmentHyperlinkHrefColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_NOTES
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.ASSN_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_NOTES' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_SV
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_SV' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_SVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_VAC
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_VAC' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_VACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_WORK_VAR
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_MATERIAL_LABEL
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.RES_MATERIAL_LABELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_MATERIAL_LABEL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_MATERIAL_LABELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_BOOKING_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.RES_BOOKING_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BOOKING_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_BOOKING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.RES_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_GROUP
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.RES_GROUPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_GROUP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceIsGeneric
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ResourceIsGenericColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceIsGeneric' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ResourceIsGenericColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignment = (AssignmentDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableAssignment.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableAssignment.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PARENT_UIDNull()
		{
			return IsNull(tableAssignment.ASSN_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PARENT_UIDNull()
		{
			base[tableAssignment.ASSN_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_STARTNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_STARTNull()
		{
			base[tableAssignment.ASSN_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_FINISHNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_FINISHNull()
		{
			base[tableAssignment.ASSN_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORK_CONTOURNull()
		{
			return IsNull(tableAssignment.ASSN_WORK_CONTOURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORK_CONTOURNull()
		{
			base[tableAssignment.ASSN_WORK_CONTOURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DELAYNull()
		{
			return IsNull(tableAssignment.ASSN_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DELAYNull()
		{
			base[tableAssignment.ASSN_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_LEVELING_DELAYNull()
		{
			return IsNull(tableAssignment.ASSN_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_LEVELING_DELAYNull()
		{
			base[tableAssignment.ASSN_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_RATE_TABLENull()
		{
			return IsNull(tableAssignment.ASSN_COST_RATE_TABLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_RATE_TABLENull()
		{
			base[tableAssignment.ASSN_COST_RATE_TABLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UNITSNull()
		{
			return IsNull(tableAssignment.ASSN_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UNITSNull()
		{
			base[tableAssignment.ASSN_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tableAssignment.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_WORKNull()
		{
			base[tableAssignment.ASSN_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REG_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REG_WORKNull()
		{
			base[tableAssignment.ASSN_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_WORKNull()
		{
			base[tableAssignment.ASSN_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_WORKNull()
		{
			base[tableAssignment.ASSN_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_WORKNull()
		{
			base[tableAssignment.ASSN_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_WORKNull()
		{
			base[tableAssignment.ASSN_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tableAssignment.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tableAssignment.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tableAssignment.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tableAssignment.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_WORKNull()
		{
			return IsNull(tableAssignment.AB_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_WORKNull()
		{
			base[tableAssignment.AB_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_STARTNull()
		{
			return IsNull(tableAssignment.AB_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_STARTNull()
		{
			base[tableAssignment.AB_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_FINISHNull()
		{
			return IsNull(tableAssignment.AB_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_FINISHNull()
		{
			base[tableAssignment.AB_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_COST_PER_USENull()
		{
			return IsNull(tableAssignment.AB_COST_PER_USEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_COST_PER_USENull()
		{
			base[tableAssignment.AB_COST_PER_USEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_COSTNull()
		{
			return IsNull(tableAssignment.AB_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_COSTNull()
		{
			base[tableAssignment.AB_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESUME_DATENull()
		{
			return IsNull(tableAssignment.ASSN_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESUME_DATENull()
		{
			base[tableAssignment.ASSN_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_STOP_DATENull()
		{
			return IsNull(tableAssignment.ASSN_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_STOP_DATENull()
		{
			base[tableAssignment.ASSN_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ENTSUMPROJIDNull()
		{
			return IsNull(tableAssignment.ASSN_ENTSUMPROJIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ENTSUMPROJIDNull()
		{
			base[tableAssignment.ASSN_ENTSUMPROJIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COSTNull()
		{
			base[tableAssignment.ASSN_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_COSTNull()
		{
			base[tableAssignment.ASSN_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_COSTNull()
		{
			base[tableAssignment.ASSN_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_COSTNull()
		{
			base[tableAssignment.ASSN_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_COSTNull()
		{
			base[tableAssignment.ASSN_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_COSTNull()
		{
			base[tableAssignment.ASSN_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableAssignment.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableAssignment.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableAssignment.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableAssignment.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PCT_WORK_COMPLETENull()
		{
			return IsNull(tableAssignment.ASSN_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PCT_WORK_COMPLETENull()
		{
			base[tableAssignment.ASSN_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACWPNull()
		{
			return IsNull(tableAssignment.ASSN_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACWPNull()
		{
			base[tableAssignment.ASSN_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BCWPNull()
		{
			return IsNull(tableAssignment.ASSN_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BCWPNull()
		{
			base[tableAssignment.ASSN_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BCWSNull()
		{
			return IsNull(tableAssignment.ASSN_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BCWSNull()
		{
			base[tableAssignment.ASSN_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BOOKING_TYPENull()
		{
			return IsNull(tableAssignment.ASSN_BOOKING_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BOOKING_TYPENull()
		{
			base[tableAssignment.ASSN_BOOKING_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DEMAND_REQNull()
		{
			return IsNull(tableAssignment.ASSN_DEMAND_REQColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DEMAND_REQNull()
		{
			base[tableAssignment.ASSN_DEMAND_REQColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_MATERIAL_RATE_FMTNull()
		{
			return IsNull(tableAssignment.ASSN_MATERIAL_RATE_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_MATERIAL_RATE_FMTNull()
		{
			base[tableAssignment.ASSN_MATERIAL_RATE_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DELAY_FMTNull()
		{
			return IsNull(tableAssignment.ASSN_DELAY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DELAY_FMTNull()
		{
			base[tableAssignment.ASSN_DELAY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_VARNull()
		{
			return IsNull(tableAssignment.ASSN_START_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_VARNull()
		{
			base[tableAssignment.ASSN_START_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_VARNull()
		{
			return IsNull(tableAssignment.ASSN_FINISH_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_VARNull()
		{
			base[tableAssignment.ASSN_FINISH_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HAS_LINKED_FIELDSNull()
		{
			return IsNull(tableAssignment.ASSN_HAS_LINKED_FIELDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HAS_LINKED_FIELDSNull()
		{
			base[tableAssignment.ASSN_HAS_LINKED_FIELDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_CONFIRMEDNull()
		{
			return IsNull(tableAssignment.ASSN_IS_CONFIRMEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_CONFIRMEDNull()
		{
			base[tableAssignment.ASSN_IS_CONFIRMEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_PUBLISHEDNull()
		{
			return IsNull(tableAssignment.ASSN_IS_PUBLISHEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_PUBLISHEDNull()
		{
			base[tableAssignment.ASSN_IS_PUBLISHEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_OVERALLOCATEDNull()
		{
			return IsNull(tableAssignment.ASSN_IS_OVERALLOCATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_OVERALLOCATEDNull()
		{
			base[tableAssignment.ASSN_IS_OVERALLOCATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RES_TYPENull()
		{
			return IsNull(tableAssignment.ASSN_RES_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RES_TYPENull()
		{
			base[tableAssignment.ASSN_RES_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESPONSE_PENDINGNull()
		{
			return IsNull(tableAssignment.ASSN_RESPONSE_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESPONSE_PENDINGNull()
		{
			base[tableAssignment.ASSN_RESPONSE_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UPDATE_NEEDEDNull()
		{
			return IsNull(tableAssignment.ASSN_UPDATE_NEEDEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UPDATE_NEEDEDNull()
		{
			base[tableAssignment.ASSN_UPDATE_NEEDEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_UID_OWNERNull()
		{
			return IsNull(tableAssignment.RES_UID_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_UID_OWNERNull()
		{
			base[tableAssignment.RES_UID_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BUDGET_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BUDGET_COSTNull()
		{
			base[tableAssignment.ASSN_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BUDGET_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BUDGET_WORKNull()
		{
			base[tableAssignment.ASSN_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableAssignment.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableAssignment.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_DIGITSNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_CURRENCY_DIGITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_DIGITSNull()
		{
			base[tableAssignment.PROJ_OPT_CURRENCY_DIGITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_POSITIONNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_CURRENCY_POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_POSITIONNull()
		{
			base[tableAssignment.PROJ_OPT_CURRENCY_POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_CURRENCY_SYMBOLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			base[tableAssignment.PROJ_OPT_CURRENCY_SYMBOLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_VARNull()
		{
			return IsNull(tableAssignment.ASSN_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_VARNull()
		{
			base[tableAssignment.ASSN_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CVNull()
		{
			return IsNull(tableAssignment.ASSN_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CVNull()
		{
			base[tableAssignment.ASSN_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableAssignment.ASSN_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableAssignment.ASSN_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableAssignment.ASSN_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HYPERLINK_ADDRESSNull()
		{
			base[tableAssignment.ASSN_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentHyperlinkHrefNull()
		{
			return IsNull(tableAssignment.AssignmentHyperlinkHrefColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentHyperlinkHrefNull()
		{
			base[tableAssignment.AssignmentHyperlinkHrefColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_NOTESNull()
		{
			return IsNull(tableAssignment.ASSN_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_NOTESNull()
		{
			base[tableAssignment.ASSN_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_SVNull()
		{
			return IsNull(tableAssignment.ASSN_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_SVNull()
		{
			base[tableAssignment.ASSN_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_VACNull()
		{
			return IsNull(tableAssignment.ASSN_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_VACNull()
		{
			base[tableAssignment.ASSN_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORK_VARNull()
		{
			return IsNull(tableAssignment.ASSN_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORK_VARNull()
		{
			base[tableAssignment.ASSN_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_MATERIAL_LABELNull()
		{
			return IsNull(tableAssignment.RES_MATERIAL_LABELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_MATERIAL_LABELNull()
		{
			base[tableAssignment.RES_MATERIAL_LABELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BOOKING_TYPENull()
		{
			return IsNull(tableAssignment.RES_BOOKING_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BOOKING_TYPENull()
		{
			base[tableAssignment.RES_BOOKING_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TYPENull()
		{
			return IsNull(tableAssignment.RES_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TYPENull()
		{
			base[tableAssignment.RES_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_GROUPNull()
		{
			return IsNull(tableAssignment.RES_GROUPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_GROUPNull()
		{
			base[tableAssignment.RES_GROUPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceIsGenericNull()
		{
			return IsNull(tableAssignment.ResourceIsGenericColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceIsGenericNull()
		{
			base[tableAssignment.ResourceIsGenericColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableAssignment.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableAssignment.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableAssignment.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableAssignment.CREATED_DATEColumn] = Convert.DBNull;
		}
	}

	public class DependencyRow : DataRow
	{
		private DependencyDataTable tableDependency;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableDependency.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableDependency.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableDependency.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'Dependency' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDependency.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LINK_UID
		{
			get
			{
				return (Guid)base[tableDependency.LINK_UIDColumn];
			}
			set
			{
				base[tableDependency.LINK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableDependency.PROJ_UIDColumn];
			}
			set
			{
				base[tableDependency.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LINK_PRED_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableDependency.LINK_PRED_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_PRED_UID' in table 'Dependency' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDependency.LINK_PRED_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LINK_SUCC_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableDependency.LINK_SUCC_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_SUCC_UID' in table 'Dependency' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDependency.LINK_SUCC_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LINK_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableDependency.LINK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_TYPE' in table 'Dependency' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDependency.LINK_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LINK_LAG
		{
			get
			{
				try
				{
					return (int)base[tableDependency.LINK_LAGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_LAG' in table 'Dependency' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDependency.LINK_LAGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LINK_LAG_FMT
		{
			get
			{
				try
				{
					return (int)base[tableDependency.LINK_LAG_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_LAG_FMT' in table 'Dependency' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDependency.LINK_LAG_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DependencyRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDependency = (DependencyDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableDependency.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableDependency.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_PRED_UIDNull()
		{
			return IsNull(tableDependency.LINK_PRED_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_PRED_UIDNull()
		{
			base[tableDependency.LINK_PRED_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_SUCC_UIDNull()
		{
			return IsNull(tableDependency.LINK_SUCC_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_SUCC_UIDNull()
		{
			base[tableDependency.LINK_SUCC_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_TYPENull()
		{
			return IsNull(tableDependency.LINK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_TYPENull()
		{
			base[tableDependency.LINK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_LAGNull()
		{
			return IsNull(tableDependency.LINK_LAGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_LAGNull()
		{
			base[tableDependency.LINK_LAGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_LAG_FMTNull()
		{
			return IsNull(tableDependency.LINK_LAG_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_LAG_FMTNull()
		{
			base[tableDependency.LINK_LAG_FMTColumn] = Convert.DBNull;
		}
	}

	public class EngagementsRow : DataRow
	{
		private EngagementsDataTable tableEngagements;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableEngagements.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableEngagements.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableEngagements.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EGMT_UID
		{
			get
			{
				return (Guid)base[tableEngagements.EGMT_UIDColumn];
			}
			set
			{
				base[tableEngagements.EGMT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string EGMT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEngagements.EGMT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EGMT_NAME' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.EGMT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableEngagements.PROJ_UIDColumn];
			}
			set
			{
				base[tableEngagements.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEngagements.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableEngagements.RES_UIDColumn];
			}
			set
			{
				base[tableEngagements.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEngagements.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LAST_MODIFIED_BY_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableEngagements.LAST_MODIFIED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_MODIFIED_BY_RES_UID' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.LAST_MODIFIED_BY_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LAST_MODIFIED_BY_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEngagements.LAST_MODIFIED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_MODIFIED_BY_RES_NAME' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.LAST_MODIFIED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SUBMITTER_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableEngagements.SUBMITTER_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SUBMITTER_RES_UID' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.SUBMITTER_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SUBMITTER_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEngagements.SUBMITTER_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SUBMITTER_RES_NAME' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.SUBMITTER_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid REVIEWER_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableEngagements.REVIEWER_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'REVIEWER_RES_UID' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.REVIEWER_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string REVIEWER_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEngagements.REVIEWER_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'REVIEWER_RES_NAME' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.REVIEWER_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SUBMITTED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.SUBMITTED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SUBMITTED_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.SUBMITTED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime REVIEWED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.REVIEWED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'REVIEWED_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.REVIEWED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime LAST_MODIFIED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.LAST_MODIFIED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_MODIFIED_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.LAST_MODIFIED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DRAFT_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.DRAFT_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRAFT_START_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.DRAFT_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DRAFT_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.DRAFT_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRAFT_FINISH_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.DRAFT_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal DRAFT_MAX_UNITS
		{
			get
			{
				try
				{
					return (decimal)base[tableEngagements.DRAFT_MAX_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRAFT_MAX_UNITS' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.DRAFT_MAX_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal DRAFT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableEngagements.DRAFT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRAFT_WORK' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.DRAFT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROPOSED_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.PROPOSED_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROPOSED_START_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.PROPOSED_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROPOSED_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.PROPOSED_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROPOSED_FINISH_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.PROPOSED_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal PROPOSED_MAX_UNITS
		{
			get
			{
				try
				{
					return (decimal)base[tableEngagements.PROPOSED_MAX_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROPOSED_MAX_UNITS' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.PROPOSED_MAX_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal PROPOSED_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableEngagements.PROPOSED_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROPOSED_WORK' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.PROPOSED_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime COMMITTED_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.COMMITTED_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMITTED_START_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.COMMITTED_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime COMMITTED_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.COMMITTED_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMITTED_FINISH_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.COMMITTED_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal COMMITTED_MAX_UNITS
		{
			get
			{
				try
				{
					return (decimal)base[tableEngagements.COMMITTED_MAX_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMITTED_MAX_UNITS' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.COMMITTED_MAX_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal COMMITTED_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableEngagements.COMMITTED_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMITTED_WORK' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.COMMITTED_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte STATUS
		{
			get
			{
				try
				{
					return (byte)base[tableEngagements.STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STATUS' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DRAFT_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableEngagements.DRAFT_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRAFT_REV_COUNTER' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.DRAFT_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROPOSED_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableEngagements.PROPOSED_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROPOSED_REV_COUNTER' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.PROPOSED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int COMMITTED_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableEngagements.COMMITTED_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMITTED_REV_COUNTER' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.COMMITTED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool EGMT_PROPOSED_CUSTOM_CONTOUR
		{
			get
			{
				try
				{
					return (bool)base[tableEngagements.EGMT_PROPOSED_CUSTOM_CONTOURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EGMT_PROPOSED_CUSTOM_CONTOUR' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.EGMT_PROPOSED_CUSTOM_CONTOURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool EGMT_COMMITTED_CUSTOM_CONTOUR
		{
			get
			{
				try
				{
					return (bool)base[tableEngagements.EGMT_COMMITTED_CUSTOM_CONTOURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EGMT_COMMITTED_CUSTOM_CONTOUR' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.EGMT_COMMITTED_CUSTOM_CONTOURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EngagementsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEngagements = (EngagementsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableEngagements.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableEngagements.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEGMT_NAMENull()
		{
			return IsNull(tableEngagements.EGMT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEGMT_NAMENull()
		{
			base[tableEngagements.EGMT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableEngagements.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableEngagements.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableEngagements.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableEngagements.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_MODIFIED_BY_RES_UIDNull()
		{
			return IsNull(tableEngagements.LAST_MODIFIED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_MODIFIED_BY_RES_UIDNull()
		{
			base[tableEngagements.LAST_MODIFIED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_MODIFIED_BY_RES_NAMENull()
		{
			return IsNull(tableEngagements.LAST_MODIFIED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_MODIFIED_BY_RES_NAMENull()
		{
			base[tableEngagements.LAST_MODIFIED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSUBMITTER_RES_UIDNull()
		{
			return IsNull(tableEngagements.SUBMITTER_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSUBMITTER_RES_UIDNull()
		{
			base[tableEngagements.SUBMITTER_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSUBMITTER_RES_NAMENull()
		{
			return IsNull(tableEngagements.SUBMITTER_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSUBMITTER_RES_NAMENull()
		{
			base[tableEngagements.SUBMITTER_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsREVIEWER_RES_UIDNull()
		{
			return IsNull(tableEngagements.REVIEWER_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetREVIEWER_RES_UIDNull()
		{
			base[tableEngagements.REVIEWER_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsREVIEWER_RES_NAMENull()
		{
			return IsNull(tableEngagements.REVIEWER_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetREVIEWER_RES_NAMENull()
		{
			base[tableEngagements.REVIEWER_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableEngagements.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableEngagements.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSUBMITTED_DATENull()
		{
			return IsNull(tableEngagements.SUBMITTED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSUBMITTED_DATENull()
		{
			base[tableEngagements.SUBMITTED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsREVIEWED_DATENull()
		{
			return IsNull(tableEngagements.REVIEWED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetREVIEWED_DATENull()
		{
			base[tableEngagements.REVIEWED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_MODIFIED_DATENull()
		{
			return IsNull(tableEngagements.LAST_MODIFIED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_MODIFIED_DATENull()
		{
			base[tableEngagements.LAST_MODIFIED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRAFT_START_DATENull()
		{
			return IsNull(tableEngagements.DRAFT_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRAFT_START_DATENull()
		{
			base[tableEngagements.DRAFT_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRAFT_FINISH_DATENull()
		{
			return IsNull(tableEngagements.DRAFT_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRAFT_FINISH_DATENull()
		{
			base[tableEngagements.DRAFT_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRAFT_MAX_UNITSNull()
		{
			return IsNull(tableEngagements.DRAFT_MAX_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRAFT_MAX_UNITSNull()
		{
			base[tableEngagements.DRAFT_MAX_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRAFT_WORKNull()
		{
			return IsNull(tableEngagements.DRAFT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRAFT_WORKNull()
		{
			base[tableEngagements.DRAFT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROPOSED_START_DATENull()
		{
			return IsNull(tableEngagements.PROPOSED_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROPOSED_START_DATENull()
		{
			base[tableEngagements.PROPOSED_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROPOSED_FINISH_DATENull()
		{
			return IsNull(tableEngagements.PROPOSED_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROPOSED_FINISH_DATENull()
		{
			base[tableEngagements.PROPOSED_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROPOSED_MAX_UNITSNull()
		{
			return IsNull(tableEngagements.PROPOSED_MAX_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROPOSED_MAX_UNITSNull()
		{
			base[tableEngagements.PROPOSED_MAX_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROPOSED_WORKNull()
		{
			return IsNull(tableEngagements.PROPOSED_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROPOSED_WORKNull()
		{
			base[tableEngagements.PROPOSED_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMITTED_START_DATENull()
		{
			return IsNull(tableEngagements.COMMITTED_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMITTED_START_DATENull()
		{
			base[tableEngagements.COMMITTED_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMITTED_FINISH_DATENull()
		{
			return IsNull(tableEngagements.COMMITTED_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMITTED_FINISH_DATENull()
		{
			base[tableEngagements.COMMITTED_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMITTED_MAX_UNITSNull()
		{
			return IsNull(tableEngagements.COMMITTED_MAX_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMITTED_MAX_UNITSNull()
		{
			base[tableEngagements.COMMITTED_MAX_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMITTED_WORKNull()
		{
			return IsNull(tableEngagements.COMMITTED_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMITTED_WORKNull()
		{
			base[tableEngagements.COMMITTED_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTATUSNull()
		{
			return IsNull(tableEngagements.STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTATUSNull()
		{
			base[tableEngagements.STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRAFT_REV_COUNTERNull()
		{
			return IsNull(tableEngagements.DRAFT_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRAFT_REV_COUNTERNull()
		{
			base[tableEngagements.DRAFT_REV_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROPOSED_REV_COUNTERNull()
		{
			return IsNull(tableEngagements.PROPOSED_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROPOSED_REV_COUNTERNull()
		{
			base[tableEngagements.PROPOSED_REV_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMITTED_REV_COUNTERNull()
		{
			return IsNull(tableEngagements.COMMITTED_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMITTED_REV_COUNTERNull()
		{
			base[tableEngagements.COMMITTED_REV_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEGMT_PROPOSED_CUSTOM_CONTOURNull()
		{
			return IsNull(tableEngagements.EGMT_PROPOSED_CUSTOM_CONTOURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEGMT_PROPOSED_CUSTOM_CONTOURNull()
		{
			base[tableEngagements.EGMT_PROPOSED_CUSTOM_CONTOURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEGMT_COMMITTED_CUSTOM_CONTOURNull()
		{
			return IsNull(tableEngagements.EGMT_COMMITTED_CUSTOM_CONTOURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEGMT_COMMITTED_CUSTOM_CONTOURNull()
		{
			base[tableEngagements.EGMT_COMMITTED_CUSTOM_CONTOURColumn] = Convert.DBNull;
		}
	}

	public class ProjectCustomFieldsRow : DataRow
	{
		private ProjectCustomFieldsDataTable tableProjectCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableProjectCustomFields.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableProjectCustomFields.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableProjectCustomFields.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectCustomFields.CUSTOM_FIELD_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CUSTOM_FIELD_UID' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableProjectCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableProjectCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_UID_SECONDARY
		{
			get
			{
				try
				{
					return (int)base[tableProjectCustomFields.MD_PROP_UID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID_SECONDARY' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.MD_PROP_UID_SECONDARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjectCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte FIELD_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableProjectCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.FIELD_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FLAG_VALUE
		{
			get
			{
				try
				{
					return (bool)base[tableProjectCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.FLAG_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TEXT_VALUE
		{
			get
			{
				try
				{
					return (string)base[tableProjectCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.TEXT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DATE_VALUE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.DATE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DUR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableProjectCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableProjectCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int INDICATOR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableProjectCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'ProjectCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectCustomFields = (ProjectCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableProjectCustomFields.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableProjectCustomFields.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCUSTOM_FIELD_UIDNull()
		{
			return IsNull(tableProjectCustomFields.CUSTOM_FIELD_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCUSTOM_FIELD_UIDNull()
		{
			base[tableProjectCustomFields.CUSTOM_FIELD_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableProjectCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableProjectCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UID_SECONDARYNull()
		{
			return IsNull(tableProjectCustomFields.MD_PROP_UID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UID_SECONDARYNull()
		{
			base[tableProjectCustomFields.MD_PROP_UID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableProjectCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableProjectCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableProjectCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableProjectCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableProjectCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableProjectCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableProjectCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableProjectCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableProjectCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableProjectCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableProjectCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableProjectCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableProjectCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableProjectCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableProjectCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableProjectCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableProjectCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableProjectCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableProjectCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableProjectCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class TaskCustomFieldsRow : DataRow
	{
		private TaskCustomFieldsDataTable tableTaskCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableTaskCustomFields.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableTaskCustomFields.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableTaskCustomFields.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskCustomFields.CUSTOM_FIELD_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CUSTOM_FIELD_UID' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableTaskCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableTaskCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableTaskCustomFields.TASK_UIDColumn];
			}
			set
			{
				base[tableTaskCustomFields.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_UID_SECONDARY
		{
			get
			{
				try
				{
					return (int)base[tableTaskCustomFields.MD_PROP_UID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID_SECONDARY' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.MD_PROP_UID_SECONDARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableTaskCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte FIELD_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableTaskCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.FIELD_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FLAG_VALUE
		{
			get
			{
				try
				{
					return (bool)base[tableTaskCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.FLAG_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TEXT_VALUE
		{
			get
			{
				try
				{
					return (string)base[tableTaskCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.TEXT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DATE_VALUE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.DATE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DUR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableTaskCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableTaskCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int INDICATOR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableTaskCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTaskCustomFields = (TaskCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableTaskCustomFields.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableTaskCustomFields.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCUSTOM_FIELD_UIDNull()
		{
			return IsNull(tableTaskCustomFields.CUSTOM_FIELD_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCUSTOM_FIELD_UIDNull()
		{
			base[tableTaskCustomFields.CUSTOM_FIELD_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableTaskCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableTaskCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UID_SECONDARYNull()
		{
			return IsNull(tableTaskCustomFields.MD_PROP_UID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UID_SECONDARYNull()
		{
			base[tableTaskCustomFields.MD_PROP_UID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableTaskCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableTaskCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableTaskCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableTaskCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableTaskCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableTaskCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableTaskCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableTaskCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableTaskCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableTaskCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableTaskCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableTaskCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableTaskCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableTaskCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableTaskCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableTaskCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableTaskCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableTaskCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableTaskCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableTaskCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class ProjectResourceCustomFieldsRow : DataRow
	{
		private ProjectResourceCustomFieldsDataTable tableProjectResourceCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableProjectResourceCustomFields.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableProjectResourceCustomFields.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableProjectResourceCustomFields.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectResourceCustomFields.CUSTOM_FIELD_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CUSTOM_FIELD_UID' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableProjectResourceCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableProjectResourceCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableProjectResourceCustomFields.RES_UIDColumn];
			}
			set
			{
				base[tableProjectResourceCustomFields.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectResourceCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_UID_SECONDARY
		{
			get
			{
				try
				{
					return (int)base[tableProjectResourceCustomFields.MD_PROP_UID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID_SECONDARY' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.MD_PROP_UID_SECONDARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjectResourceCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte FIELD_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableProjectResourceCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.FIELD_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FLAG_VALUE
		{
			get
			{
				try
				{
					return (bool)base[tableProjectResourceCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.FLAG_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TEXT_VALUE
		{
			get
			{
				try
				{
					return (string)base[tableProjectResourceCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.TEXT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DATE_VALUE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectResourceCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.DATE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectResourceCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DUR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableProjectResourceCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectResourceCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableProjectResourceCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int INDICATOR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableProjectResourceCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'ProjectResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectResourceCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectResourceCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectResourceCustomFields = (ProjectResourceCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableProjectResourceCustomFields.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableProjectResourceCustomFields.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCUSTOM_FIELD_UIDNull()
		{
			return IsNull(tableProjectResourceCustomFields.CUSTOM_FIELD_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCUSTOM_FIELD_UIDNull()
		{
			base[tableProjectResourceCustomFields.CUSTOM_FIELD_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableProjectResourceCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableProjectResourceCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UID_SECONDARYNull()
		{
			return IsNull(tableProjectResourceCustomFields.MD_PROP_UID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UID_SECONDARYNull()
		{
			base[tableProjectResourceCustomFields.MD_PROP_UID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableProjectResourceCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableProjectResourceCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableProjectResourceCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableProjectResourceCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableProjectResourceCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableProjectResourceCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableProjectResourceCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableProjectResourceCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableProjectResourceCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableProjectResourceCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableProjectResourceCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableProjectResourceCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableProjectResourceCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableProjectResourceCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableProjectResourceCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableProjectResourceCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableProjectResourceCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableProjectResourceCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableProjectResourceCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableProjectResourceCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class AssignmentCustomFieldsRow : DataRow
	{
		private AssignmentCustomFieldsDataTable tableAssignmentCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int UPDATE_SEQUENCE_NUMBER
		{
			get
			{
				return (int)base[tableAssignmentCustomFields.UPDATE_SEQUENCE_NUMBERColumn];
			}
			set
			{
				base[tableAssignmentCustomFields.UPDATE_SEQUENCE_NUMBERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string UPDATE_COLUMN_NAMES
		{
			get
			{
				try
				{
					return (string)base[tableAssignmentCustomFields.UPDATE_COLUMN_NAMESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'UPDATE_COLUMN_NAMES' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.UPDATE_COLUMN_NAMESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentCustomFields.CUSTOM_FIELD_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CUSTOM_FIELD_UID' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAssignmentCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableAssignmentCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableAssignmentCustomFields.ASSN_UIDColumn];
			}
			set
			{
				base[tableAssignmentCustomFields.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_UID_SECONDARY
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentCustomFields.MD_PROP_UID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID_SECONDARY' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.MD_PROP_UID_SECONDARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte FIELD_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableAssignmentCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.FIELD_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FLAG_VALUE
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.FLAG_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TEXT_VALUE
		{
			get
			{
				try
				{
					return (string)base[tableAssignmentCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.TEXT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DATE_VALUE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.DATE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DUR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableAssignmentCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int INDICATOR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentCustomFields = (AssignmentCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUPDATE_COLUMN_NAMESNull()
		{
			return IsNull(tableAssignmentCustomFields.UPDATE_COLUMN_NAMESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUPDATE_COLUMN_NAMESNull()
		{
			base[tableAssignmentCustomFields.UPDATE_COLUMN_NAMESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCUSTOM_FIELD_UIDNull()
		{
			return IsNull(tableAssignmentCustomFields.CUSTOM_FIELD_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCUSTOM_FIELD_UIDNull()
		{
			base[tableAssignmentCustomFields.CUSTOM_FIELD_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableAssignmentCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableAssignmentCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UID_SECONDARYNull()
		{
			return IsNull(tableAssignmentCustomFields.MD_PROP_UID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UID_SECONDARYNull()
		{
			base[tableAssignmentCustomFields.MD_PROP_UID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableAssignmentCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableAssignmentCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableAssignmentCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableAssignmentCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableAssignmentCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableAssignmentCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableAssignmentCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableAssignmentCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableAssignmentCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableAssignmentCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableAssignmentCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableAssignmentCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableAssignmentCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectRowChangeEvent : EventArgs
	{
		private ProjectRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRowChangeEvent(ProjectRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TaskRowChangeEvent : EventArgs
	{
		private TaskRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskRowChangeEvent(TaskRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectResourceRowChangeEvent : EventArgs
	{
		private ProjectResourceRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceRowChangeEvent(ProjectResourceRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentRowChangeEvent : EventArgs
	{
		private AssignmentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRowChangeEvent(AssignmentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DependencyRowChangeEvent : EventArgs
	{
		private DependencyRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DependencyRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DependencyRowChangeEvent(DependencyRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EngagementsRowChangeEvent : EventArgs
	{
		private EngagementsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsRowChangeEvent(EngagementsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectCustomFieldsRowChangeEvent : EventArgs
	{
		private ProjectCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCustomFieldsRowChangeEvent(ProjectCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TaskCustomFieldsRowChangeEvent : EventArgs
	{
		private TaskCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRowChangeEvent(TaskCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectResourceCustomFieldsRowChangeEvent : EventArgs
	{
		private ProjectResourceCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceCustomFieldsRowChangeEvent(ProjectResourceCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentCustomFieldsRowChangeEvent : EventArgs
	{
		private AssignmentCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRowChangeEvent(AssignmentCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ProjectDataTable tableProject;

	private TaskDataTable tableTask;

	private ProjectResourceDataTable tableProjectResource;

	private AssignmentDataTable tableAssignment;

	private DependencyDataTable tableDependency;

	private EngagementsDataTable tableEngagements;

	private ProjectCustomFieldsDataTable tableProjectCustomFields;

	private TaskCustomFieldsDataTable tableTaskCustomFields;

	private ProjectResourceCustomFieldsDataTable tableProjectResourceCustomFields;

	private AssignmentCustomFieldsDataTable tableAssignmentCustomFields;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectDataTable Project => tableProject;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskDataTable Task => tableTask;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectResourceDataTable ProjectResource => tableProjectResource;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentDataTable Assignment => tableAssignment;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DependencyDataTable Dependency => tableDependency;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EngagementsDataTable Engagements => tableEngagements;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectCustomFieldsDataTable ProjectCustomFields => tableProjectCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskCustomFieldsDataTable TaskCustomFields => tableTaskCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectResourceCustomFieldsDataTable ProjectResourceCustomFields => tableProjectResourceCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentCustomFieldsDataTable AssignmentCustomFields => tableAssignmentCustomFields;

	[Browsable(true)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataRelationCollection Relations => base.Relations;

	public new void EndInit()
	{
		base.EndInit();
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Assignment, "CREATED_DATE", "ASSN_BUDGET_COST", "ASSN_IS_PUBLISHED", "ASSN_FINISH_VAR", "UPDATE_SEQUENCE_NUMBER", "ASSN_REM_WORK", "ASSN_LEVELING_DELAY", "RES_UID_OWNER", "ASSN_CV", "ASSN_DELAY", "ASSN_HYPERLINK_ADDRESS", "PROJ_OPT_CURRENCY_POSITION", "RES_TYPE", "RES_NAME", "ASSN_BOOKING_TYPE", "ASSN_BUDGET_WORK", "ASSN_STOP_DATE", "PROJ_OPT_CURRENCY_SYMBOL", "RES_UID", "ASSN_COST_RATE_TABLE", "ASSN_HYPERLINK_FRIENDLY_NAME", "PROJ_NAME", "ASSN_IS_OVERALLOCATED", "ASSN_ACT_START", "ASSN_COST", "ASSN_UID", "ASSN_ACT_COST", "ASSN_START_VAR", "ASSN_VAC", "ASSN_NOTES", "ASSN_REM_OVT_COST", "ASSN_WORK_VAR", "ASSN_ACT_WORK", "ASSN_UPDATE_NEEDED", "ASSN_REG_WORK", "ASSN_IS_CONFIRMED", "ASSN_REM_OVT_WORK", "PROJ_UID", "ASSN_COST_VAR", "ASSN_DEMAND_REQ", "ASSN_UNITS", "RES_BOOKING_TYPE", "ASSN_MATERIAL_RATE_FMT", "ASSN_ACT_FINISH", "RES_GROUP", "ASSN_REM_COST", "ASSN_OVT_COST", "ASSN_OVT_WORK", "AssignmentHyperlinkHref", "ASSN_BCWS", "ASSN_RESUME_DATE", "ASSN_WORK", "ASSN_ACT_OVT_COST", "TASK_NAME", "AB_START", "WASSN_LOCKDOWN_BY_MANAGER", "ASSN_WORK_CONTOUR", "MOD_DATE", "RES_MATERIAL_LABEL", "AB_COST_PER_USE", "ASSN_START_DATE", "ASSN_ENTSUMPROJID", "AB_WORK", "ASSN_HAS_LINKED_FIELDS", "ASSN_FINISH_DATE", "WASSN_IS_NEW_ASSN", "UPDATE_COLUMN_NAMES", "PROJ_OPT_CURRENCY_DIGITS", "ASSN_ACWP", "ASSN_BCWP", "ASSN_DELAY_FMT", "TASK_UID", "ASSN_PARENT_UID", "ASSN_RES_TYPE", "ASSN_RESPONSE_PENDING", "ASSN_ACT_OVT_WORK", "ASSN_PCT_WORK_COMPLETE", "ResourceIsGeneric", "ASSN_SV", "AB_FINISH", "AB_COST");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectResource, "WRES_EMAIL", "RES_PEAK", "RES_DEF_ASSN_OWNER", "CREATED_DATE", "RB_BASE_COST", "RES_SV", "RES_ASSN_START", "RES_REM_OVT_WORK", "UPDATE_SEQUENCE_NUMBER", "RES_NOTES", "RES_REG_WORK", "RES_HAS_LINKED_FIELDS", "RES_HYPERLINK_FRIENDLY_NAME", "PROJ_OPT_CURRENCY_POSITION", "RES_AVAIL_TO", "RES_NAME", "RES_TYPE", "RES_OVT_WORK", "RES_ACT_OVT_WORK", "RES_COST_CENTER", "PROJ_OPT_CURRENCY_SYMBOL", "RES_UID", "RES_OVT_RATE_FMT", "PROJ_NAME", "RES_HYPERLINK_SUB_ADDRESS", "RES_OVT_COST", "RES_INITIALS", "RES_ACWP", "ResourceIsBudget", "RES_REM_COST", "RES_VAC", "RES_BCWS", "RES_PHONETICS", "RES_WORK", "RES_MAX_UNITS", "RES_ACT_COST", "RES_ID", "RES_PCT_WORK_COMPLETE", "PROJ_UID", "RES_AVAIL_FROM", "RES_BOOKING_TYPE", "RES_BUDGET_COST", "RES_GROUP", "RES_CV", "RES_COST_VAR", "RES_CODE", "RES_IS_OVERALLOCATED", "RES_COST_PER_USE", "RES_IS_ENTERPRISE_RESOURCE", "RES_ASSN_FINISH", "RES_STD_RATE_FMT", "RES_ACT_OVT_COST", "RES_COST", "RES_BUDGET_WORK", "MOD_DATE", "RES_WORK_VAR", "RES_MATERIAL_LABEL", "RES_BCWP", "UPDATE_COLUMN_NAMES", "PROJ_OPT_CURRENCY_DIGITS", "RES_STD_RATE", "RES_AD_GUID", "RES_HYPERLINK_ADDRESS", "RES_ACCRUE_AT", "RES_ACT_WORK", "RES_HAS_NOTES", "RES_REM_OVT_COST", "ResourceIsGeneric", "RES_REM_WORK", "RES_CAN_LEVEL", "RB_BASE_WORK", "RES_OVT_RATE", "WRES_ACCOUNT");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Task, "TASK_COST", "TASK_OUTLINE_NUM", "TASK_LOCKDOWN_BY_MANAGER", "TASK_WORK_VAR", "UPDATE_SEQUENCE_NUMBER", "TASK_OVT_COST", "TASK_FREE_SLACK", "TASK_LEVELING_DELAY", "TASK_CONSTRAINT_TYPE", "TASK_ACT_OVT_WORK", "TASK_CAL_UID", "TASK_REM_COST", "TASK_FINISH_VAR", "TASK_ACWP", "TASK_OPTINDX", "TASK_HYPERLINK_SUB_ADDRESS", "TASK_HYPERLINK_FRIENDLY_NAME", "TaskCVP", "TASK_START_SLACK", "TASK_SCHED_START", "TASK_IS_RECURRING", "TASK_IS_FROM_FINISH_SUBPROJ", "TASK_START_DATE", "TASK_IS_OVERALLOCATED", "WOBJ_DOC_REF_CNT", "Indent", "TASK_TYPE", "PROJ_UID", "TASK_ACT_DUR", "TASK_CPI", "TASK_ACT_COST", "TASK_LATE_START", "WOBJ_RISK_REF_CNT", "TASK_IS_CRITICAL", "AddPosition", "TASK_SCHED_FINISH", "TASK_IS_SUBPROJ", "TASK_OVT_WORK", "TASK_IS_MILESTONE", "StatusManager", "MOD_DATE", "TASK_BCWS", "TASK_SCHED_DUR_FMT", "TB_DUR_FMT", "TASK_PARENT_UID", "TASK_DUR_IS_EST", "TB_WORK", "TASK_NOTES", "TASK_FIXED_COST_ACCRUAL", "TASK_IS_ACTIVE", "TASK_BUDGET_WORK", "TASK_REM_OVT_COST", "TASK_DUR_VALUE", "TASK_IS_NULL", "WOBJ_ISSUE_REF_CNT", "TASK_REM_WORK", "TASK_CONSTRAINT_DATE", "TASK_PRIORITY", "TASK_EARLY_FINISH", "TASK_ID", "TASK_IGNORES_RES_CAL", "TASK_SV", "TASK_STOP_DATE", "TASK_DUR_FMT", "TASK_LATE_FINISH", "TASK_START_TXT", "TASK_BCWP", "TASK_EAC", "TASK_ACT_WORK", "TASK_PHY_PCT_COMP", "CREATED_DATE", "TASK_IS_SUMMARY", "TASK_PCT_WORK_COMP", "TASK_REM_OVT_WORK", "WOBJ_OTHER_REF_CNT", "TASK_IS_ROLLED_UP", "TASK_PRELEVELED_FINISH", "TASK_FINISH_DATE", "TASK_PCT_COMP", "TASK_SCHED_DUR", "TASK_IS_DISPSUMMARY", "TASK_COST_VAR", "TASK_DUR_TXT", "TASK_IS_EFFORT_DRIVEN", "TASK_LEVELING_ADJUSTS_ASSN", "TASK_FINISH_VALUE", "TASK_PRELEVELED_START", "TASK_REM_DUR", "PROJ_NAME", "TB_COST", "TASK_FIXED_COST", "TASK_EXT_PROJ_UID", "TB_DUR", "TASK_BUDGET_COST", "TASK_ACT_FINISH", "TASK_VAC", "TASK_RESUME_DATE", "TASK_IS_MANUAL", "TASK_START_VAR", "TASK_EARLY_START", "TaskSVP", "TASK_OUTLINE_LEVEL", "TASK_HAS_LINKED_FIELDS", "TASK_FINISH_SLACK", "TASK_FINISH_TXT", "PROJ_TYPE", "TASK_ACT_START", "TASK_IS_MARKED", "TASK_DUR_VAR", "TASK_ACT_OVT_COST", "TASK_NAME", "TASK_LEVELING_DELAY_FMT", "TASK_HYPERLINK_ADDRESS", "TASK_START_VALUE", "TB_START", "TASK_EVMETHOD", "UPDATE_COLUMN_NAMES", "TB_FINISH", "TASK_LEVELING_CAN_SPLIT", "AddAfterTaskUID", "TASK_IS_RECURRING_SUMMARY", "TASK_WBS", "TASK_WORK", "TASK_DEADLINE", "TASK_DUR", "TASK_CONTACT", "TASK_UID", "TASK_SPI", "TASK_COMPLETE_THROUGH", "TASK_REG_WORK", "TASK_IS_EXTERNAL", "TASK_TCPI", "TASK_CV", "TASK_IS_READONLY_SUBPROJ", "TASK_TOTAL_SLACK");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "UPDATE_COLUMN_NAMES", "DUR_FMT", "MD_PROP_UID_SECONDARY", "UPDATE_SEQUENCE_NUMBER", "FIELD_TYPE_ENUM", "FLAG_VALUE", "TEXT_VALUE", "INDICATOR_VALUE", "DATE_VALUE", "MD_PROP_ID", "MD_PROP_UID", "PROJ_UID", "CODE_VALUE", "DUR_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TaskCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "UPDATE_COLUMN_NAMES", "DUR_FMT", "MD_PROP_UID_SECONDARY", "UPDATE_SEQUENCE_NUMBER", "FIELD_TYPE_ENUM", "TASK_UID", "FLAG_VALUE", "INDICATOR_VALUE", "TEXT_VALUE", "DATE_VALUE", "MD_PROP_ID", "MD_PROP_UID", "PROJ_UID", "CODE_VALUE", "DUR_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Project, "PROJ_PROP_TITLE", "PROJ_CHECKOUTBY", "WSTS_SERVER_UID", "CREATED_DATE", "WPROJ_DESCRIPTION", "PROJ_OPT_SPREAD_PCT_COMP", "PROJ_OPT_HONOR_CONSTRAINTS", "PROJ_OPT_SHOW_EST_DUR", "UPDATE_SEQUENCE_NUMBER", "ProjectOptionDefaultOvertimeRateFormat", "PROJ_PROP_CATEGORY", "PROJ_OPT_MINUTES_PER_WEEK", "PROJ_OPT_MINUTES_PER_DAY", "PROJ_OPT_DEF_FINISH_TIME", "PROJ_OPT_DEF_TASK_TYPE", "PROJ_OPT_CRITICAL_SLACK_LIMIT", "PROJ_OPT_SPLIT_IN_PROGRESS", "PROJ_PROTECTED_ACTUALS_SYNCH", "PROJ_OPT_CURRENCY_POSITION", "PROJ_OPT_WEEK_START_DAY", "ProjectOptionDefaultStandardRateFormat", "CAL_UID", "PROJ_OPT_CURRENCY_SYMBOL", "PROJ_NAME", "WPROJ_STS_SUBWEB_NAME", "PROJ_OPT_DEF_STD_RATE", "PROJ_OPT_DEF_OVT_RATE", "PROJ_OPT_MOVE_ACTUAL_IF_LATER", "PROJ_OPT_TASK_UPDATES_RES", "PROJ_OPT_DEF_START_TIME", "WPROJ_TRACKING_METHOD", "PROJ_INFO_FINISH_DATE", "ProjectOwnerID", "PROJ_PROP_SUBJECT", "PROJ_OPT_DAYS_PER_MONTH", "PROJ_OPT_DUR_ENTRY_FMT", "PROJ_UID", "CAL_NAME", "PROJ_OPT_SPREAD_ACT_COSTS", "PROJ_PROP_KEYWORDS", "PROJ_OPT_MOVE_REMAINING_TO_STATUS", "PROJ_PROP_MANAGER", "PROJ_INFO_SCHED_FROM", "PROJ_CHECKOUTDATE", "PROJ_TYPE", "WPROJ_ISSUE_LIST_NAME", "WPROJ_LAST_PUB", "PROJ_OPT_CALC_ACT_COSTS", "PROJ_OPT_NEW_TASK_EST", "PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN", "PROJ_OPT_MOVE_REMAINING_IF_EARLIER", "PROJ_OPT_MOVE_ACTUAL_TO_STATUS", "PROJ_INFO_STATUS_DATE", "PROJ_INFO_CURRENT_DATE", "WPROJ_RISK_LIST_NAME", "PROJ_OPT_DEF_FIX_COST_ACCRUAL", "PROJ_LAST_SAVED", "UPDATE_COLUMN_NAMES", "PROJ_SESSION_UID", "PROJ_OPT_CURRENCY_DIGITS", "PROJ_PROP_AUTHOR", "PROJ_OPT_FY_USE_START_YR", "PROJ_PROP_COMPANY", "PROJ_SESSION_DESCRIPTION", "PROJ_OPT_FY_START_MONTH", "PROJ_OPT_CURRENCY_CODE", "PROJ_STALE_FLAGS", "PROJ_OPT_WORK_ENTRY_FMT", "PROJ_INFO_START_DATE", "PROJ_NEW_TASKS_ARE_MANUAL", "PROJ_OPT_MULT_CRITICAL_PATHS");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Dependency, "UPDATE_COLUMN_NAMES", "LINK_SUCC_UID", "LINK_LAG_FMT", "UPDATE_SEQUENCE_NUMBER", "LINK_PRED_UID", "LINK_UID", "PROJ_UID", "LINK_TYPE", "LINK_LAG");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "UPDATE_COLUMN_NAMES", "DUR_FMT", "MD_PROP_UID_SECONDARY", "ASSN_UID", "UPDATE_SEQUENCE_NUMBER", "FIELD_TYPE_ENUM", "FLAG_VALUE", "INDICATOR_VALUE", "TEXT_VALUE", "DATE_VALUE", "MD_PROP_ID", "MD_PROP_UID", "PROJ_UID", "CODE_VALUE", "DUR_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Engagements, "CREATED_DATE", "LAST_MODIFIED_BY_RES_UID", "EGMT_PROPOSED_CUSTOM_CONTOUR", "PROPOSED_REV_COUNTER", "STATUS", "EGMT_COMMITTED_CUSTOM_CONTOUR", "PROPOSED_START_DATE", "UPDATE_SEQUENCE_NUMBER", "COMMITTED_FINISH_DATE", "EGMT_NAME", "PROPOSED_MAX_UNITS", "SUBMITTED_DATE", "RES_NAME", "DRAFT_FINISH_DATE", "REVIEWED_DATE", "UPDATE_COLUMN_NAMES", "RES_UID", "PROJ_NAME", "COMMITTED_START_DATE", "REVIEWER_RES_UID", "COMMITTED_WORK", "PROPOSED_FINISH_DATE", "COMMITTED_REV_COUNTER", "SUBMITTER_RES_UID", "DRAFT_MAX_UNITS", "DRAFT_REV_COUNTER", "LAST_MODIFIED_BY_RES_NAME", "DRAFT_START_DATE", "REVIEWER_RES_NAME", "DRAFT_WORK", "PROPOSED_WORK", "SUBMITTER_RES_NAME", "PROJ_UID", "EGMT_UID", "LAST_MODIFIED_DATE", "COMMITTED_MAX_UNITS");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectResourceCustomFields, "NUM_VALUE", "RES_UID", "CUSTOM_FIELD_UID", "UPDATE_COLUMN_NAMES", "DUR_FMT", "MD_PROP_UID_SECONDARY", "UPDATE_SEQUENCE_NUMBER", "FIELD_TYPE_ENUM", "FLAG_VALUE", "INDICATOR_VALUE", "TEXT_VALUE", "DATE_VALUE", "MD_PROP_ID", "MD_PROP_UID", "PROJ_UID", "CODE_VALUE", "DUR_VALUE");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectUpdatesDataSet()
	{
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected ProjectUpdatesDataSet(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = (string)info.GetValue("XmlSchema", typeof(string));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["Project"] != null)
			{
				base.Tables.Add(new ProjectDataTable(dataSet.Tables["Project"]));
			}
			if (dataSet.Tables["Task"] != null)
			{
				base.Tables.Add(new TaskDataTable(dataSet.Tables["Task"]));
			}
			if (dataSet.Tables["ProjectResource"] != null)
			{
				base.Tables.Add(new ProjectResourceDataTable(dataSet.Tables["ProjectResource"]));
			}
			if (dataSet.Tables["Assignment"] != null)
			{
				base.Tables.Add(new AssignmentDataTable(dataSet.Tables["Assignment"]));
			}
			if (dataSet.Tables["Dependency"] != null)
			{
				base.Tables.Add(new DependencyDataTable(dataSet.Tables["Dependency"]));
			}
			if (dataSet.Tables["Engagements"] != null)
			{
				base.Tables.Add(new EngagementsDataTable(dataSet.Tables["Engagements"]));
			}
			if (dataSet.Tables["ProjectCustomFields"] != null)
			{
				base.Tables.Add(new ProjectCustomFieldsDataTable(dataSet.Tables["ProjectCustomFields"]));
			}
			if (dataSet.Tables["TaskCustomFields"] != null)
			{
				base.Tables.Add(new TaskCustomFieldsDataTable(dataSet.Tables["TaskCustomFields"]));
			}
			if (dataSet.Tables["ProjectResourceCustomFields"] != null)
			{
				base.Tables.Add(new ProjectResourceCustomFieldsDataTable(dataSet.Tables["ProjectResourceCustomFields"]));
			}
			if (dataSet.Tables["AssignmentCustomFields"] != null)
			{
				base.Tables.Add(new AssignmentCustomFieldsDataTable(dataSet.Tables["AssignmentCustomFields"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override DataSet Clone()
	{
		ProjectUpdatesDataSet projectUpdatesDataSet = (ProjectUpdatesDataSet)base.Clone();
		projectUpdatesDataSet.InitVars();
		projectUpdatesDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return projectUpdatesDataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["Project"] != null)
			{
				base.Tables.Add(new ProjectDataTable(dataSet.Tables["Project"]));
			}
			if (dataSet.Tables["Task"] != null)
			{
				base.Tables.Add(new TaskDataTable(dataSet.Tables["Task"]));
			}
			if (dataSet.Tables["ProjectResource"] != null)
			{
				base.Tables.Add(new ProjectResourceDataTable(dataSet.Tables["ProjectResource"]));
			}
			if (dataSet.Tables["Assignment"] != null)
			{
				base.Tables.Add(new AssignmentDataTable(dataSet.Tables["Assignment"]));
			}
			if (dataSet.Tables["Dependency"] != null)
			{
				base.Tables.Add(new DependencyDataTable(dataSet.Tables["Dependency"]));
			}
			if (dataSet.Tables["Engagements"] != null)
			{
				base.Tables.Add(new EngagementsDataTable(dataSet.Tables["Engagements"]));
			}
			if (dataSet.Tables["ProjectCustomFields"] != null)
			{
				base.Tables.Add(new ProjectCustomFieldsDataTable(dataSet.Tables["ProjectCustomFields"]));
			}
			if (dataSet.Tables["TaskCustomFields"] != null)
			{
				base.Tables.Add(new TaskCustomFieldsDataTable(dataSet.Tables["TaskCustomFields"]));
			}
			if (dataSet.Tables["ProjectResourceCustomFields"] != null)
			{
				base.Tables.Add(new ProjectResourceCustomFieldsDataTable(dataSet.Tables["ProjectResourceCustomFields"]));
			}
			if (dataSet.Tables["AssignmentCustomFields"] != null)
			{
				base.Tables.Add(new AssignmentCustomFieldsDataTable(dataSet.Tables["AssignmentCustomFields"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableProject = (ProjectDataTable)base.Tables["Project"];
		if (initTable && tableProject != null)
		{
			tableProject.InitVars();
		}
		tableTask = (TaskDataTable)base.Tables["Task"];
		if (initTable && tableTask != null)
		{
			tableTask.InitVars();
		}
		tableProjectResource = (ProjectResourceDataTable)base.Tables["ProjectResource"];
		if (initTable && tableProjectResource != null)
		{
			tableProjectResource.InitVars();
		}
		tableAssignment = (AssignmentDataTable)base.Tables["Assignment"];
		if (initTable && tableAssignment != null)
		{
			tableAssignment.InitVars();
		}
		tableDependency = (DependencyDataTable)base.Tables["Dependency"];
		if (initTable && tableDependency != null)
		{
			tableDependency.InitVars();
		}
		tableEngagements = (EngagementsDataTable)base.Tables["Engagements"];
		if (initTable && tableEngagements != null)
		{
			tableEngagements.InitVars();
		}
		tableProjectCustomFields = (ProjectCustomFieldsDataTable)base.Tables["ProjectCustomFields"];
		if (initTable && tableProjectCustomFields != null)
		{
			tableProjectCustomFields.InitVars();
		}
		tableTaskCustomFields = (TaskCustomFieldsDataTable)base.Tables["TaskCustomFields"];
		if (initTable && tableTaskCustomFields != null)
		{
			tableTaskCustomFields.InitVars();
		}
		tableProjectResourceCustomFields = (ProjectResourceCustomFieldsDataTable)base.Tables["ProjectResourceCustomFields"];
		if (initTable && tableProjectResourceCustomFields != null)
		{
			tableProjectResourceCustomFields.InitVars();
		}
		tableAssignmentCustomFields = (AssignmentCustomFieldsDataTable)base.Tables["AssignmentCustomFields"];
		if (initTable && tableAssignmentCustomFields != null)
		{
			tableAssignmentCustomFields.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ProjectUpdatesDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ProjectUpdatesDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableProject = new ProjectDataTable();
		base.Tables.Add(tableProject);
		tableTask = new TaskDataTable();
		base.Tables.Add(tableTask);
		tableProjectResource = new ProjectResourceDataTable();
		base.Tables.Add(tableProjectResource);
		tableAssignment = new AssignmentDataTable();
		base.Tables.Add(tableAssignment);
		tableDependency = new DependencyDataTable();
		base.Tables.Add(tableDependency);
		tableEngagements = new EngagementsDataTable();
		base.Tables.Add(tableEngagements);
		tableProjectCustomFields = new ProjectCustomFieldsDataTable();
		base.Tables.Add(tableProjectCustomFields);
		tableTaskCustomFields = new TaskCustomFieldsDataTable();
		base.Tables.Add(tableTaskCustomFields);
		tableProjectResourceCustomFields = new ProjectResourceCustomFieldsDataTable();
		base.Tables.Add(tableProjectResourceCustomFields);
		tableAssignmentCustomFields = new AssignmentCustomFieldsDataTable();
		base.Tables.Add(tableAssignmentCustomFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProject()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTask()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectResource()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDependency()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEngagements()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTaskCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectResourceCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = projectUpdatesDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = projectUpdatesDataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
