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
[XmlRoot("SchedulingDataSetBase")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class SchedulingDataSetBase : DataSet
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
	public delegate void CalendarRowChangeEventHandler(object sender, CalendarRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DependencyRowChangeEventHandler(object sender, DependencyRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_VERSION;

		private DataColumn columnPROJ_PROP_AUTHOR;

		private DataColumn columnPROJ_OPT_CALC_ACT_COSTS;

		private DataColumn columnCAL_UID;

		private DataColumn columnPROJ_PROP_CATEGORY;

		private DataColumn columnPROJ_PROP_COMPANY;

		private DataColumn columnPROJ_OPT_CRITICAL_SLACK_LIMIT;

		private DataColumn columnPROJ_OPT_CURRENCY_DIGITS;

		private DataColumn columnPROJ_OPT_CURRENCY_POSITION;

		private DataColumn columnPROJ_OPT_CURRENCY_SYMBOL;

		private DataColumn columnPROJ_OPT_CURRENCY_CODE;

		private DataColumn columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN;

		private DataColumn columnPROJ_INFO_CURRENT_DATE;

		private DataColumn columnPROJ_OPT_DEF_FINISH_TIME;

		private DataColumn columnPROJ_OPT_DEF_FIX_COST_ACCRUAL;

		private DataColumn columnPROJ_OPT_DEF_OVT_RATE;

		private DataColumn columnPROJ_OPT_DEF_STD_RATE;

		private DataColumn columnPROJ_OPT_DEF_START_TIME;

		private DataColumn columnPROJ_OPT_DEF_TASK_TYPE;

		private DataColumn columnPROJ_OPT_DUR_ENTRY_FMT;

		private DataColumn columnPROJ_INFO_FINISH_DATE;

		private DataColumn columnPROJ_OPT_HONOR_CONSTRAINTS;

		private DataColumn columnPROJ_PROP_KEYWORDS;

		private DataColumn columnPROJ_PROP_MANAGER;

		private DataColumn columnPROJ_OPT_MULT_CRITICAL_PATHS;

		private DataColumn columnPROJ_INFO_SCHED_FROM;

		private DataColumn columnPROJ_OPT_SPLIT_IN_PROGRESS;

		private DataColumn columnPROJ_OPT_SPREAD_ACT_COSTS;

		private DataColumn columnPROJ_OPT_SPREAD_PCT_COMP;

		private DataColumn columnPROJ_INFO_START_DATE;

		private DataColumn columnPROJ_INFO_STATUS_DATE;

		private DataColumn columnPROJ_PROP_SUBJECT;

		private DataColumn columnPROJ_PROP_TITLE;

		private DataColumn columnPROJ_OPT_TASK_UPDATES_RES;

		private DataColumn columnPROJ_OPT_WORK_ENTRY_FMT;

		private DataColumn columnPROJ_OPT_NEW_TASK_EST;

		private DataColumn columnPROJ_TYPE;

		private DataColumn columnPROJ_PROTECTED_ACTUALS_SYNCH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_VERSIONColumn => columnPROJ_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_AUTHORColumn => columnPROJ_PROP_AUTHOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CALC_ACT_COSTSColumn => columnPROJ_OPT_CALC_ACT_COSTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UIDColumn => columnCAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_CATEGORYColumn => columnPROJ_PROP_CATEGORY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_COMPANYColumn => columnPROJ_PROP_COMPANY;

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
		public DataColumn PROJ_OPT_DUR_ENTRY_FMTColumn => columnPROJ_OPT_DUR_ENTRY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_FINISH_DATEColumn => columnPROJ_INFO_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_HONOR_CONSTRAINTSColumn => columnPROJ_OPT_HONOR_CONSTRAINTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_KEYWORDSColumn => columnPROJ_PROP_KEYWORDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_MANAGERColumn => columnPROJ_PROP_MANAGER;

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
		public DataColumn PROJ_PROP_SUBJECTColumn => columnPROJ_PROP_SUBJECT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_TITLEColumn => columnPROJ_PROP_TITLE;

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
		public DataColumn PROJ_TYPEColumn => columnPROJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROTECTED_ACTUALS_SYNCHColumn => columnPROJ_PROTECTED_ACTUALS_SYNCH;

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
		public ProjectRow AddProjectRow(Guid PROJ_UID, string PROJ_NAME, string PROJ_VERSION, string PROJ_PROP_AUTHOR, bool PROJ_OPT_CALC_ACT_COSTS, Guid CAL_UID, string PROJ_PROP_CATEGORY, string PROJ_PROP_COMPANY, int PROJ_OPT_CRITICAL_SLACK_LIMIT, int PROJ_OPT_CURRENCY_DIGITS, int PROJ_OPT_CURRENCY_POSITION, string PROJ_OPT_CURRENCY_SYMBOL, string PROJ_OPT_CURRENCY_CODE, bool PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN, DateTime PROJ_INFO_CURRENT_DATE, DateTime PROJ_OPT_DEF_FINISH_TIME, int PROJ_OPT_DEF_FIX_COST_ACCRUAL, double PROJ_OPT_DEF_OVT_RATE, double PROJ_OPT_DEF_STD_RATE, DateTime PROJ_OPT_DEF_START_TIME, int PROJ_OPT_DEF_TASK_TYPE, int PROJ_OPT_DUR_ENTRY_FMT, DateTime PROJ_INFO_FINISH_DATE, bool PROJ_OPT_HONOR_CONSTRAINTS, string PROJ_PROP_KEYWORDS, string PROJ_PROP_MANAGER, bool PROJ_OPT_MULT_CRITICAL_PATHS, bool PROJ_INFO_SCHED_FROM, bool PROJ_OPT_SPLIT_IN_PROGRESS, bool PROJ_OPT_SPREAD_ACT_COSTS, bool PROJ_OPT_SPREAD_PCT_COMP, DateTime PROJ_INFO_START_DATE, DateTime PROJ_INFO_STATUS_DATE, string PROJ_PROP_SUBJECT, string PROJ_PROP_TITLE, bool PROJ_OPT_TASK_UPDATES_RES, int PROJ_OPT_WORK_ENTRY_FMT, bool PROJ_OPT_NEW_TASK_EST, int PROJ_TYPE, bool PROJ_PROTECTED_ACTUALS_SYNCH)
		{
			ProjectRow projectRow = (ProjectRow)NewRow();
			object[] itemArray = new object[40]
			{
				PROJ_UID, PROJ_NAME, PROJ_VERSION, PROJ_PROP_AUTHOR, PROJ_OPT_CALC_ACT_COSTS, CAL_UID, PROJ_PROP_CATEGORY, PROJ_PROP_COMPANY, PROJ_OPT_CRITICAL_SLACK_LIMIT, PROJ_OPT_CURRENCY_DIGITS,
				PROJ_OPT_CURRENCY_POSITION, PROJ_OPT_CURRENCY_SYMBOL, PROJ_OPT_CURRENCY_CODE, PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN, PROJ_INFO_CURRENT_DATE, PROJ_OPT_DEF_FINISH_TIME, PROJ_OPT_DEF_FIX_COST_ACCRUAL, PROJ_OPT_DEF_OVT_RATE, PROJ_OPT_DEF_STD_RATE, PROJ_OPT_DEF_START_TIME,
				PROJ_OPT_DEF_TASK_TYPE, PROJ_OPT_DUR_ENTRY_FMT, PROJ_INFO_FINISH_DATE, PROJ_OPT_HONOR_CONSTRAINTS, PROJ_PROP_KEYWORDS, PROJ_PROP_MANAGER, PROJ_OPT_MULT_CRITICAL_PATHS, PROJ_INFO_SCHED_FROM, PROJ_OPT_SPLIT_IN_PROGRESS, PROJ_OPT_SPREAD_ACT_COSTS,
				PROJ_OPT_SPREAD_PCT_COMP, PROJ_INFO_START_DATE, PROJ_INFO_STATUS_DATE, PROJ_PROP_SUBJECT, PROJ_PROP_TITLE, PROJ_OPT_TASK_UPDATES_RES, PROJ_OPT_WORK_ENTRY_FMT, PROJ_OPT_NEW_TASK_EST, PROJ_TYPE, PROJ_PROTECTED_ACTUALS_SYNCH
			};
			projectRow.ItemArray = itemArray;
			base.Rows.Add(projectRow);
			return projectRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow FindByPROJ_UID(Guid PROJ_UID)
		{
			return (ProjectRow)base.Rows.Find(new object[1] { PROJ_UID });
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
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_VERSION = base.Columns["PROJ_VERSION"];
			columnPROJ_PROP_AUTHOR = base.Columns["PROJ_PROP_AUTHOR"];
			columnPROJ_OPT_CALC_ACT_COSTS = base.Columns["PROJ_OPT_CALC_ACT_COSTS"];
			columnCAL_UID = base.Columns["CAL_UID"];
			columnPROJ_PROP_CATEGORY = base.Columns["PROJ_PROP_CATEGORY"];
			columnPROJ_PROP_COMPANY = base.Columns["PROJ_PROP_COMPANY"];
			columnPROJ_OPT_CRITICAL_SLACK_LIMIT = base.Columns["PROJ_OPT_CRITICAL_SLACK_LIMIT"];
			columnPROJ_OPT_CURRENCY_DIGITS = base.Columns["PROJ_OPT_CURRENCY_DIGITS"];
			columnPROJ_OPT_CURRENCY_POSITION = base.Columns["PROJ_OPT_CURRENCY_POSITION"];
			columnPROJ_OPT_CURRENCY_SYMBOL = base.Columns["PROJ_OPT_CURRENCY_SYMBOL"];
			columnPROJ_OPT_CURRENCY_CODE = base.Columns["PROJ_OPT_CURRENCY_CODE"];
			columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN = base.Columns["PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN"];
			columnPROJ_INFO_CURRENT_DATE = base.Columns["PROJ_INFO_CURRENT_DATE"];
			columnPROJ_OPT_DEF_FINISH_TIME = base.Columns["PROJ_OPT_DEF_FINISH_TIME"];
			columnPROJ_OPT_DEF_FIX_COST_ACCRUAL = base.Columns["PROJ_OPT_DEF_FIX_COST_ACCRUAL"];
			columnPROJ_OPT_DEF_OVT_RATE = base.Columns["PROJ_OPT_DEF_OVT_RATE"];
			columnPROJ_OPT_DEF_STD_RATE = base.Columns["PROJ_OPT_DEF_STD_RATE"];
			columnPROJ_OPT_DEF_START_TIME = base.Columns["PROJ_OPT_DEF_START_TIME"];
			columnPROJ_OPT_DEF_TASK_TYPE = base.Columns["PROJ_OPT_DEF_TASK_TYPE"];
			columnPROJ_OPT_DUR_ENTRY_FMT = base.Columns["PROJ_OPT_DUR_ENTRY_FMT"];
			columnPROJ_INFO_FINISH_DATE = base.Columns["PROJ_INFO_FINISH_DATE"];
			columnPROJ_OPT_HONOR_CONSTRAINTS = base.Columns["PROJ_OPT_HONOR_CONSTRAINTS"];
			columnPROJ_PROP_KEYWORDS = base.Columns["PROJ_PROP_KEYWORDS"];
			columnPROJ_PROP_MANAGER = base.Columns["PROJ_PROP_MANAGER"];
			columnPROJ_OPT_MULT_CRITICAL_PATHS = base.Columns["PROJ_OPT_MULT_CRITICAL_PATHS"];
			columnPROJ_INFO_SCHED_FROM = base.Columns["PROJ_INFO_SCHED_FROM"];
			columnPROJ_OPT_SPLIT_IN_PROGRESS = base.Columns["PROJ_OPT_SPLIT_IN_PROGRESS"];
			columnPROJ_OPT_SPREAD_ACT_COSTS = base.Columns["PROJ_OPT_SPREAD_ACT_COSTS"];
			columnPROJ_OPT_SPREAD_PCT_COMP = base.Columns["PROJ_OPT_SPREAD_PCT_COMP"];
			columnPROJ_INFO_START_DATE = base.Columns["PROJ_INFO_START_DATE"];
			columnPROJ_INFO_STATUS_DATE = base.Columns["PROJ_INFO_STATUS_DATE"];
			columnPROJ_PROP_SUBJECT = base.Columns["PROJ_PROP_SUBJECT"];
			columnPROJ_PROP_TITLE = base.Columns["PROJ_PROP_TITLE"];
			columnPROJ_OPT_TASK_UPDATES_RES = base.Columns["PROJ_OPT_TASK_UPDATES_RES"];
			columnPROJ_OPT_WORK_ENTRY_FMT = base.Columns["PROJ_OPT_WORK_ENTRY_FMT"];
			columnPROJ_OPT_NEW_TASK_EST = base.Columns["PROJ_OPT_NEW_TASK_EST"];
			columnPROJ_TYPE = base.Columns["PROJ_TYPE"];
			columnPROJ_PROTECTED_ACTUALS_SYNCH = base.Columns["PROJ_PROTECTED_ACTUALS_SYNCH"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_VERSION = new DataColumn("PROJ_VERSION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_VERSION);
			columnPROJ_PROP_AUTHOR = new DataColumn("PROJ_PROP_AUTHOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_AUTHOR);
			columnPROJ_OPT_CALC_ACT_COSTS = new DataColumn("PROJ_OPT_CALC_ACT_COSTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CALC_ACT_COSTS);
			columnCAL_UID = new DataColumn("CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID);
			columnPROJ_PROP_CATEGORY = new DataColumn("PROJ_PROP_CATEGORY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_CATEGORY);
			columnPROJ_PROP_COMPANY = new DataColumn("PROJ_PROP_COMPANY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_COMPANY);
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
			columnPROJ_OPT_DUR_ENTRY_FMT = new DataColumn("PROJ_OPT_DUR_ENTRY_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DUR_ENTRY_FMT);
			columnPROJ_INFO_FINISH_DATE = new DataColumn("PROJ_INFO_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_FINISH_DATE);
			columnPROJ_OPT_HONOR_CONSTRAINTS = new DataColumn("PROJ_OPT_HONOR_CONSTRAINTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_HONOR_CONSTRAINTS);
			columnPROJ_PROP_KEYWORDS = new DataColumn("PROJ_PROP_KEYWORDS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_KEYWORDS);
			columnPROJ_PROP_MANAGER = new DataColumn("PROJ_PROP_MANAGER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_MANAGER);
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
			columnPROJ_PROP_SUBJECT = new DataColumn("PROJ_PROP_SUBJECT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_SUBJECT);
			columnPROJ_PROP_TITLE = new DataColumn("PROJ_PROP_TITLE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_TITLE);
			columnPROJ_OPT_TASK_UPDATES_RES = new DataColumn("PROJ_OPT_TASK_UPDATES_RES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_TASK_UPDATES_RES);
			columnPROJ_OPT_WORK_ENTRY_FMT = new DataColumn("PROJ_OPT_WORK_ENTRY_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_WORK_ENTRY_FMT);
			columnPROJ_OPT_NEW_TASK_EST = new DataColumn("PROJ_OPT_NEW_TASK_EST", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_NEW_TASK_EST);
			columnPROJ_TYPE = new DataColumn("PROJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TYPE);
			columnPROJ_PROTECTED_ACTUALS_SYNCH = new DataColumn("PROJ_PROTECTED_ACTUALS_SYNCH", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROTECTED_ACTUALS_SYNCH);
			base.Constraints.Add(new UniqueConstraint("ProjectKey", new DataColumn[1] { columnPROJ_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.Unique = true;
			columnPROJ_TYPE.AllowDBNull = false;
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
			SchedulingDataSetBase schedulingDataSetBase = new SchedulingDataSetBase();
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
			xmlSchemaAttribute.FixedValue = schedulingDataSetBase.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = schedulingDataSetBase.GetSchemaSerializable();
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
		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnTASK_NAME;

		private DataColumn columnTASK_IS_MILESTONE;

		private DataColumn columnTASK_IS_SUMMARY;

		private DataColumn columnTASK_IS_MARKED;

		private DataColumn columnTASK_IGNORES_RES_CAL;

		private DataColumn columnTASK_IS_EFFORT_DRIVEN;

		private DataColumn columnTASK_LEVELING_DELAY;

		private DataColumn columnTASK_LEVELING_CAN_SPLIT;

		private DataColumn columnTASK_LEVELING_ADJUSTS_ASSN;

		private DataColumn columnTASK_SCHED_DUR;

		private DataColumn columnTASK_SCHED_DUR_FMT;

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

		private DataColumn columnTASK_ACT_WORK;

		private DataColumn columnTASK_REM_WORK;

		private DataColumn columnTASK_COST;

		private DataColumn columnTASK_FIXED_COST;

		private DataColumn columnTASK_PHY_PCT_COMP;

		private DataColumn columnTASK_EVMETHOD;

		private DataColumn columnTASK_CAL_UID;

		private DataColumn columnTASK_OVT_WORK;

		private DataColumn columnTASK_REM_OVT_WORK;

		private DataColumn columnTASK_ACT_OVT_WORK;

		private DataColumn columnTASK_SCHED_START;

		private DataColumn columnTASK_SCHED_FINISH;

		private DataColumn columnTASK_STOP_DATE;

		private DataColumn columnTASK_RESUME_DATE;

		private DataColumn columnTASK_OVT_COST;

		private DataColumn columnTASK_REM_COST;

		private DataColumn columnTASK_REM_OVT_COST;

		private DataColumn columnTASK_ACT_COST;

		private DataColumn columnTASK_ACT_OVT_COST;

		private DataColumn columnTASK_OUTLINE_LEVEL;

		private DataColumn columnTASK_PARENT_UID;

		private DataColumn columnTASK_OPTINDX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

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
		public DataColumn TASK_LEVELING_DELAYColumn => columnTASK_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_CAN_SPLITColumn => columnTASK_LEVELING_CAN_SPLIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_ADJUSTS_ASSNColumn => columnTASK_LEVELING_ADJUSTS_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_DURColumn => columnTASK_SCHED_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_DUR_FMTColumn => columnTASK_SCHED_DUR_FMT;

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
		public DataColumn TASK_ACT_WORKColumn => columnTASK_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_WORKColumn => columnTASK_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COSTColumn => columnTASK_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FIXED_COSTColumn => columnTASK_FIXED_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PHY_PCT_COMPColumn => columnTASK_PHY_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EVMETHODColumn => columnTASK_EVMETHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CAL_UIDColumn => columnTASK_CAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_WORKColumn => columnTASK_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_WORKColumn => columnTASK_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_OVT_WORKColumn => columnTASK_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_STARTColumn => columnTASK_SCHED_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_FINISHColumn => columnTASK_SCHED_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_STOP_DATEColumn => columnTASK_STOP_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_RESUME_DATEColumn => columnTASK_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_COSTColumn => columnTASK_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_COSTColumn => columnTASK_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_COSTColumn => columnTASK_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_COSTColumn => columnTASK_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_OVT_COSTColumn => columnTASK_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_LEVELColumn => columnTASK_OUTLINE_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PARENT_UIDColumn => columnTASK_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OPTINDXColumn => columnTASK_OPTINDX;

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
		public TaskRow AddTaskRow(Guid PROJ_UID, Guid TASK_UID, string TASK_NAME, bool TASK_IS_MILESTONE, bool TASK_IS_SUMMARY, bool TASK_IS_MARKED, bool TASK_IGNORES_RES_CAL, bool TASK_IS_EFFORT_DRIVEN, int TASK_LEVELING_DELAY, bool TASK_LEVELING_CAN_SPLIT, bool TASK_LEVELING_ADJUSTS_ASSN, int TASK_SCHED_DUR, int TASK_SCHED_DUR_FMT, int TASK_ACT_DUR, int TASK_REM_DUR, short TASK_CONSTRAINT_TYPE, DateTime TASK_CONSTRAINT_DATE, DateTime TASK_ACT_START, DateTime TASK_ACT_FINISH, int TASK_PRIORITY, int TASK_PCT_COMP, int TASK_PCT_WORK_COMP, int TASK_TYPE, int TASK_FIXED_COST_ACCRUAL, DateTime TASK_DEADLINE, double TASK_WORK, double TASK_ACT_WORK, double TASK_REM_WORK, double TASK_COST, double TASK_FIXED_COST, int TASK_PHY_PCT_COMP, int TASK_EVMETHOD, Guid TASK_CAL_UID, double TASK_OVT_WORK, double TASK_REM_OVT_WORK, double TASK_ACT_OVT_WORK, DateTime TASK_SCHED_START, DateTime TASK_SCHED_FINISH, DateTime TASK_STOP_DATE, DateTime TASK_RESUME_DATE, double TASK_OVT_COST, double TASK_REM_COST, double TASK_REM_OVT_COST, double TASK_ACT_COST, double TASK_ACT_OVT_COST, int TASK_OUTLINE_LEVEL, Guid TASK_PARENT_UID, double TASK_OPTINDX)
		{
			TaskRow taskRow = (TaskRow)NewRow();
			object[] itemArray = new object[48]
			{
				PROJ_UID, TASK_UID, TASK_NAME, TASK_IS_MILESTONE, TASK_IS_SUMMARY, TASK_IS_MARKED, TASK_IGNORES_RES_CAL, TASK_IS_EFFORT_DRIVEN, TASK_LEVELING_DELAY, TASK_LEVELING_CAN_SPLIT,
				TASK_LEVELING_ADJUSTS_ASSN, TASK_SCHED_DUR, TASK_SCHED_DUR_FMT, TASK_ACT_DUR, TASK_REM_DUR, TASK_CONSTRAINT_TYPE, TASK_CONSTRAINT_DATE, TASK_ACT_START, TASK_ACT_FINISH, TASK_PRIORITY,
				TASK_PCT_COMP, TASK_PCT_WORK_COMP, TASK_TYPE, TASK_FIXED_COST_ACCRUAL, TASK_DEADLINE, TASK_WORK, TASK_ACT_WORK, TASK_REM_WORK, TASK_COST, TASK_FIXED_COST,
				TASK_PHY_PCT_COMP, TASK_EVMETHOD, TASK_CAL_UID, TASK_OVT_WORK, TASK_REM_OVT_WORK, TASK_ACT_OVT_WORK, TASK_SCHED_START, TASK_SCHED_FINISH, TASK_STOP_DATE, TASK_RESUME_DATE,
				TASK_OVT_COST, TASK_REM_COST, TASK_REM_OVT_COST, TASK_ACT_COST, TASK_ACT_OVT_COST, TASK_OUTLINE_LEVEL, TASK_PARENT_UID, TASK_OPTINDX
			};
			taskRow.ItemArray = itemArray;
			base.Rows.Add(taskRow);
			return taskRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskRow FindByTASK_UID(Guid TASK_UID)
		{
			return (TaskRow)base.Rows.Find(new object[1] { TASK_UID });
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
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnTASK_IS_MILESTONE = base.Columns["TASK_IS_MILESTONE"];
			columnTASK_IS_SUMMARY = base.Columns["TASK_IS_SUMMARY"];
			columnTASK_IS_MARKED = base.Columns["TASK_IS_MARKED"];
			columnTASK_IGNORES_RES_CAL = base.Columns["TASK_IGNORES_RES_CAL"];
			columnTASK_IS_EFFORT_DRIVEN = base.Columns["TASK_IS_EFFORT_DRIVEN"];
			columnTASK_LEVELING_DELAY = base.Columns["TASK_LEVELING_DELAY"];
			columnTASK_LEVELING_CAN_SPLIT = base.Columns["TASK_LEVELING_CAN_SPLIT"];
			columnTASK_LEVELING_ADJUSTS_ASSN = base.Columns["TASK_LEVELING_ADJUSTS_ASSN"];
			columnTASK_SCHED_DUR = base.Columns["TASK_SCHED_DUR"];
			columnTASK_SCHED_DUR_FMT = base.Columns["TASK_SCHED_DUR_FMT"];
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
			columnTASK_ACT_WORK = base.Columns["TASK_ACT_WORK"];
			columnTASK_REM_WORK = base.Columns["TASK_REM_WORK"];
			columnTASK_COST = base.Columns["TASK_COST"];
			columnTASK_FIXED_COST = base.Columns["TASK_FIXED_COST"];
			columnTASK_PHY_PCT_COMP = base.Columns["TASK_PHY_PCT_COMP"];
			columnTASK_EVMETHOD = base.Columns["TASK_EVMETHOD"];
			columnTASK_CAL_UID = base.Columns["TASK_CAL_UID"];
			columnTASK_OVT_WORK = base.Columns["TASK_OVT_WORK"];
			columnTASK_REM_OVT_WORK = base.Columns["TASK_REM_OVT_WORK"];
			columnTASK_ACT_OVT_WORK = base.Columns["TASK_ACT_OVT_WORK"];
			columnTASK_SCHED_START = base.Columns["TASK_SCHED_START"];
			columnTASK_SCHED_FINISH = base.Columns["TASK_SCHED_FINISH"];
			columnTASK_STOP_DATE = base.Columns["TASK_STOP_DATE"];
			columnTASK_RESUME_DATE = base.Columns["TASK_RESUME_DATE"];
			columnTASK_OVT_COST = base.Columns["TASK_OVT_COST"];
			columnTASK_REM_COST = base.Columns["TASK_REM_COST"];
			columnTASK_REM_OVT_COST = base.Columns["TASK_REM_OVT_COST"];
			columnTASK_ACT_COST = base.Columns["TASK_ACT_COST"];
			columnTASK_ACT_OVT_COST = base.Columns["TASK_ACT_OVT_COST"];
			columnTASK_OUTLINE_LEVEL = base.Columns["TASK_OUTLINE_LEVEL"];
			columnTASK_PARENT_UID = base.Columns["TASK_PARENT_UID"];
			columnTASK_OPTINDX = base.Columns["TASK_OPTINDX"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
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
			columnTASK_LEVELING_DELAY = new DataColumn("TASK_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY);
			columnTASK_LEVELING_CAN_SPLIT = new DataColumn("TASK_LEVELING_CAN_SPLIT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_CAN_SPLIT);
			columnTASK_LEVELING_ADJUSTS_ASSN = new DataColumn("TASK_LEVELING_ADJUSTS_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_ADJUSTS_ASSN);
			columnTASK_SCHED_DUR = new DataColumn("TASK_SCHED_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR);
			columnTASK_SCHED_DUR_FMT = new DataColumn("TASK_SCHED_DUR_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR_FMT);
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
			columnTASK_FIXED_COST_ACCRUAL = new DataColumn("TASK_FIXED_COST_ACCRUAL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST_ACCRUAL);
			columnTASK_DEADLINE = new DataColumn("TASK_DEADLINE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_DEADLINE);
			columnTASK_WORK = new DataColumn("TASK_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK);
			columnTASK_ACT_WORK = new DataColumn("TASK_ACT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_WORK);
			columnTASK_REM_WORK = new DataColumn("TASK_REM_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_WORK);
			columnTASK_COST = new DataColumn("TASK_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST);
			columnTASK_FIXED_COST = new DataColumn("TASK_FIXED_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST);
			columnTASK_PHY_PCT_COMP = new DataColumn("TASK_PHY_PCT_COMP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PHY_PCT_COMP);
			columnTASK_EVMETHOD = new DataColumn("TASK_EVMETHOD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_EVMETHOD);
			columnTASK_CAL_UID = new DataColumn("TASK_CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_CAL_UID);
			columnTASK_OVT_WORK = new DataColumn("TASK_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_WORK);
			columnTASK_REM_OVT_WORK = new DataColumn("TASK_REM_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_WORK);
			columnTASK_ACT_OVT_WORK = new DataColumn("TASK_ACT_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_WORK);
			columnTASK_SCHED_START = new DataColumn("TASK_SCHED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_START);
			columnTASK_SCHED_FINISH = new DataColumn("TASK_SCHED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_FINISH);
			columnTASK_STOP_DATE = new DataColumn("TASK_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_STOP_DATE);
			columnTASK_RESUME_DATE = new DataColumn("TASK_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_RESUME_DATE);
			columnTASK_OVT_COST = new DataColumn("TASK_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_COST);
			columnTASK_REM_COST = new DataColumn("TASK_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_COST);
			columnTASK_REM_OVT_COST = new DataColumn("TASK_REM_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_COST);
			columnTASK_ACT_COST = new DataColumn("TASK_ACT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_COST);
			columnTASK_ACT_OVT_COST = new DataColumn("TASK_ACT_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_COST);
			columnTASK_OUTLINE_LEVEL = new DataColumn("TASK_OUTLINE_LEVEL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_LEVEL);
			columnTASK_PARENT_UID = new DataColumn("TASK_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PARENT_UID);
			columnTASK_OPTINDX = new DataColumn("TASK_OPTINDX", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_OPTINDX);
			base.Constraints.Add(new UniqueConstraint("TaskKey", new DataColumn[1] { columnTASK_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnTASK_UID.Unique = true;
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
			SchedulingDataSetBase schedulingDataSetBase = new SchedulingDataSetBase();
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
			xmlSchemaAttribute.FixedValue = schedulingDataSetBase.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = schedulingDataSetBase.GetSchemaSerializable();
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
		private DataColumn columnPROJ_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_NAME;

		private DataColumn columnRES_INITIALS;

		private DataColumn columnRES_PHONETICS;

		private DataColumn columnRES_TYPE;

		private DataColumn columnRES_BOOKING_TYPE;

		private DataColumn columnRES_MATERIAL_LABEL;

		private DataColumn columnRES_STD_RATE;

		private DataColumn columnRES_STD_RATE_FMT;

		private DataColumn columnRES_OVT_RATE;

		private DataColumn columnRES_OVT_RATE_FMT;

		private DataColumn columnRES_COST_PER_USE;

		private DataColumn columnRES_ACCRUE_AT;

		private DataColumn columnRES_AVAIL_FROM;

		private DataColumn columnRES_AVAIL_TO;

		private DataColumn columnRES_MAX_UNITS;

		private DataColumn columnRES_WORK;

		private DataColumn columnRES_OVT_WORK;

		private DataColumn columnRES_REM_WORK;

		private DataColumn columnRES_REM_OVT_WORK;

		private DataColumn columnRES_ACT_WORK;

		private DataColumn columnRES_ACT_OVT_WORK;

		private DataColumn columnRES_COST;

		private DataColumn columnRES_OVT_COST;

		private DataColumn columnRES_REM_COST;

		private DataColumn columnRES_REM_OVT_COST;

		private DataColumn columnRES_ACT_COST;

		private DataColumn columnRES_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_INITIALSColumn => columnRES_INITIALS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_PHONETICSColumn => columnRES_PHONETICS;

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
		public DataColumn RES_OVT_RATEColumn => columnRES_OVT_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_OVT_RATE_FMTColumn => columnRES_OVT_RATE_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_PER_USEColumn => columnRES_COST_PER_USE;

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
		public DataColumn RES_WORKColumn => columnRES_WORK;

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
		public DataColumn RES_ACT_WORKColumn => columnRES_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACT_OVT_WORKColumn => columnRES_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COSTColumn => columnRES_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_OVT_COSTColumn => columnRES_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REM_COSTColumn => columnRES_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REM_OVT_COSTColumn => columnRES_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACT_COSTColumn => columnRES_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACT_OVT_COSTColumn => columnRES_ACT_OVT_COST;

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
		public ProjectResourceRow AddProjectResourceRow(Guid PROJ_UID, Guid RES_UID, string RES_NAME, string RES_INITIALS, string RES_PHONETICS, int RES_TYPE, int RES_BOOKING_TYPE, string RES_MATERIAL_LABEL, double RES_STD_RATE, int RES_STD_RATE_FMT, double RES_OVT_RATE, int RES_OVT_RATE_FMT, double RES_COST_PER_USE, int RES_ACCRUE_AT, DateTime RES_AVAIL_FROM, DateTime RES_AVAIL_TO, double RES_MAX_UNITS, double RES_WORK, double RES_OVT_WORK, double RES_REM_WORK, double RES_REM_OVT_WORK, double RES_ACT_WORK, double RES_ACT_OVT_WORK, double RES_COST, double RES_OVT_COST, double RES_REM_COST, double RES_REM_OVT_COST, double RES_ACT_COST, double RES_ACT_OVT_COST)
		{
			ProjectResourceRow projectResourceRow = (ProjectResourceRow)NewRow();
			object[] itemArray = new object[29]
			{
				PROJ_UID, RES_UID, RES_NAME, RES_INITIALS, RES_PHONETICS, RES_TYPE, RES_BOOKING_TYPE, RES_MATERIAL_LABEL, RES_STD_RATE, RES_STD_RATE_FMT,
				RES_OVT_RATE, RES_OVT_RATE_FMT, RES_COST_PER_USE, RES_ACCRUE_AT, RES_AVAIL_FROM, RES_AVAIL_TO, RES_MAX_UNITS, RES_WORK, RES_OVT_WORK, RES_REM_WORK,
				RES_REM_OVT_WORK, RES_ACT_WORK, RES_ACT_OVT_WORK, RES_COST, RES_OVT_COST, RES_REM_COST, RES_REM_OVT_COST, RES_ACT_COST, RES_ACT_OVT_COST
			};
			projectResourceRow.ItemArray = itemArray;
			base.Rows.Add(projectResourceRow);
			return projectResourceRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectResourceRow FindByRES_UID(Guid RES_UID)
		{
			return (ProjectResourceRow)base.Rows.Find(new object[1] { RES_UID });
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
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnRES_INITIALS = base.Columns["RES_INITIALS"];
			columnRES_PHONETICS = base.Columns["RES_PHONETICS"];
			columnRES_TYPE = base.Columns["RES_TYPE"];
			columnRES_BOOKING_TYPE = base.Columns["RES_BOOKING_TYPE"];
			columnRES_MATERIAL_LABEL = base.Columns["RES_MATERIAL_LABEL"];
			columnRES_STD_RATE = base.Columns["RES_STD_RATE"];
			columnRES_STD_RATE_FMT = base.Columns["RES_STD_RATE_FMT"];
			columnRES_OVT_RATE = base.Columns["RES_OVT_RATE"];
			columnRES_OVT_RATE_FMT = base.Columns["RES_OVT_RATE_FMT"];
			columnRES_COST_PER_USE = base.Columns["RES_COST_PER_USE"];
			columnRES_ACCRUE_AT = base.Columns["RES_ACCRUE_AT"];
			columnRES_AVAIL_FROM = base.Columns["RES_AVAIL_FROM"];
			columnRES_AVAIL_TO = base.Columns["RES_AVAIL_TO"];
			columnRES_MAX_UNITS = base.Columns["RES_MAX_UNITS"];
			columnRES_WORK = base.Columns["RES_WORK"];
			columnRES_OVT_WORK = base.Columns["RES_OVT_WORK"];
			columnRES_REM_WORK = base.Columns["RES_REM_WORK"];
			columnRES_REM_OVT_WORK = base.Columns["RES_REM_OVT_WORK"];
			columnRES_ACT_WORK = base.Columns["RES_ACT_WORK"];
			columnRES_ACT_OVT_WORK = base.Columns["RES_ACT_OVT_WORK"];
			columnRES_COST = base.Columns["RES_COST"];
			columnRES_OVT_COST = base.Columns["RES_OVT_COST"];
			columnRES_REM_COST = base.Columns["RES_REM_COST"];
			columnRES_REM_OVT_COST = base.Columns["RES_REM_OVT_COST"];
			columnRES_ACT_COST = base.Columns["RES_ACT_COST"];
			columnRES_ACT_OVT_COST = base.Columns["RES_ACT_OVT_COST"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnRES_INITIALS = new DataColumn("RES_INITIALS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_INITIALS);
			columnRES_PHONETICS = new DataColumn("RES_PHONETICS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_PHONETICS);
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
			columnRES_OVT_RATE = new DataColumn("RES_OVT_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_RATE);
			columnRES_OVT_RATE_FMT = new DataColumn("RES_OVT_RATE_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_RATE_FMT);
			columnRES_COST_PER_USE = new DataColumn("RES_COST_PER_USE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_PER_USE);
			columnRES_ACCRUE_AT = new DataColumn("RES_ACCRUE_AT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_ACCRUE_AT);
			columnRES_AVAIL_FROM = new DataColumn("RES_AVAIL_FROM", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_FROM);
			columnRES_AVAIL_TO = new DataColumn("RES_AVAIL_TO", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_TO);
			columnRES_MAX_UNITS = new DataColumn("RES_MAX_UNITS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_MAX_UNITS);
			columnRES_WORK = new DataColumn("RES_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_WORK);
			columnRES_OVT_WORK = new DataColumn("RES_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_WORK);
			columnRES_REM_WORK = new DataColumn("RES_REM_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_WORK);
			columnRES_REM_OVT_WORK = new DataColumn("RES_REM_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_OVT_WORK);
			columnRES_ACT_WORK = new DataColumn("RES_ACT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACT_WORK);
			columnRES_ACT_OVT_WORK = new DataColumn("RES_ACT_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACT_OVT_WORK);
			columnRES_COST = new DataColumn("RES_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_COST);
			columnRES_OVT_COST = new DataColumn("RES_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_COST);
			columnRES_REM_COST = new DataColumn("RES_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_COST);
			columnRES_REM_OVT_COST = new DataColumn("RES_REM_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_OVT_COST);
			columnRES_ACT_COST = new DataColumn("RES_ACT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACT_COST);
			columnRES_ACT_OVT_COST = new DataColumn("RES_ACT_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACT_OVT_COST);
			base.Constraints.Add(new UniqueConstraint("ResourceKey", new DataColumn[1] { columnRES_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnRES_UID.Unique = true;
			columnRES_TYPE.AllowDBNull = false;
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
			SchedulingDataSetBase schedulingDataSetBase = new SchedulingDataSetBase();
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
			xmlSchemaAttribute.FixedValue = schedulingDataSetBase.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectResourceDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = schedulingDataSetBase.GetSchemaSerializable();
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
		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnASSN_ACT_START;

		private DataColumn columnASSN_ACT_FINISH;

		private DataColumn columnASSN_WORK_CONTOUR;

		private DataColumn columnASSN_DELAY;

		private DataColumn columnASSN_COST_RATE_TABLE;

		private DataColumn columnASSN_UNITS;

		private DataColumn columnASSN_WORK;

		private DataColumn columnASSN_ACT_WORK;

		private DataColumn columnASSN_REG_WORK;

		private DataColumn columnASSN_OVT_WORK;

		private DataColumn columnASSN_REM_WORK;

		private DataColumn columnASSN_ACT_COST;

		private DataColumn columnASSN_ACT_OVT_WORK;

		private DataColumn columnASSN_REM_OVT_WORK;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnASSN_COST;

		private DataColumn columnASSN_REM_COST;

		private DataColumn columnASSN_REM_OVT_COST;

		private DataColumn columnASSN_ACT_OVT_COST;

		private DataColumn columnIsResourceMaterial;

		private DataColumn columnASSN_LEVELING_DELAY;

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
		public DataColumn ASSN_ACT_COSTColumn => columnASSN_ACT_COST;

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
		public DataColumn ASSN_COSTColumn => columnASSN_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_COSTColumn => columnASSN_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_OVT_COSTColumn => columnASSN_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_COSTColumn => columnASSN_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsResourceMaterialColumn => columnIsResourceMaterial;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_LEVELING_DELAYColumn => columnASSN_LEVELING_DELAY;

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
		public AssignmentRow AddAssignmentRow(Guid PROJ_UID, Guid TASK_UID, Guid ASSN_UID, Guid RES_UID, DateTime ASSN_ACT_START, DateTime ASSN_ACT_FINISH, int ASSN_WORK_CONTOUR, int ASSN_DELAY, int ASSN_COST_RATE_TABLE, double ASSN_UNITS, double ASSN_WORK, double ASSN_ACT_WORK, double ASSN_REG_WORK, double ASSN_OVT_WORK, double ASSN_REM_WORK, double ASSN_ACT_COST, double ASSN_ACT_OVT_WORK, double ASSN_REM_OVT_WORK, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, double ASSN_COST, double ASSN_REM_COST, double ASSN_REM_OVT_COST, double ASSN_ACT_OVT_COST, bool IsResourceMaterial, int ASSN_LEVELING_DELAY)
		{
			AssignmentRow assignmentRow = (AssignmentRow)NewRow();
			object[] itemArray = new object[26]
			{
				PROJ_UID, TASK_UID, ASSN_UID, RES_UID, ASSN_ACT_START, ASSN_ACT_FINISH, ASSN_WORK_CONTOUR, ASSN_DELAY, ASSN_COST_RATE_TABLE, ASSN_UNITS,
				ASSN_WORK, ASSN_ACT_WORK, ASSN_REG_WORK, ASSN_OVT_WORK, ASSN_REM_WORK, ASSN_ACT_COST, ASSN_ACT_OVT_WORK, ASSN_REM_OVT_WORK, ASSN_START_DATE, ASSN_FINISH_DATE,
				ASSN_COST, ASSN_REM_COST, ASSN_REM_OVT_COST, ASSN_ACT_OVT_COST, IsResourceMaterial, ASSN_LEVELING_DELAY
			};
			assignmentRow.ItemArray = itemArray;
			base.Rows.Add(assignmentRow);
			return assignmentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow FindByASSN_UID(Guid ASSN_UID)
		{
			return (AssignmentRow)base.Rows.Find(new object[1] { ASSN_UID });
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
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnASSN_ACT_START = base.Columns["ASSN_ACT_START"];
			columnASSN_ACT_FINISH = base.Columns["ASSN_ACT_FINISH"];
			columnASSN_WORK_CONTOUR = base.Columns["ASSN_WORK_CONTOUR"];
			columnASSN_DELAY = base.Columns["ASSN_DELAY"];
			columnASSN_COST_RATE_TABLE = base.Columns["ASSN_COST_RATE_TABLE"];
			columnASSN_UNITS = base.Columns["ASSN_UNITS"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnASSN_ACT_WORK = base.Columns["ASSN_ACT_WORK"];
			columnASSN_REG_WORK = base.Columns["ASSN_REG_WORK"];
			columnASSN_OVT_WORK = base.Columns["ASSN_OVT_WORK"];
			columnASSN_REM_WORK = base.Columns["ASSN_REM_WORK"];
			columnASSN_ACT_COST = base.Columns["ASSN_ACT_COST"];
			columnASSN_ACT_OVT_WORK = base.Columns["ASSN_ACT_OVT_WORK"];
			columnASSN_REM_OVT_WORK = base.Columns["ASSN_REM_OVT_WORK"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnASSN_COST = base.Columns["ASSN_COST"];
			columnASSN_REM_COST = base.Columns["ASSN_REM_COST"];
			columnASSN_REM_OVT_COST = base.Columns["ASSN_REM_OVT_COST"];
			columnASSN_ACT_OVT_COST = base.Columns["ASSN_ACT_OVT_COST"];
			columnIsResourceMaterial = base.Columns["IsResourceMaterial"];
			columnASSN_LEVELING_DELAY = base.Columns["ASSN_LEVELING_DELAY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnASSN_ACT_START = new DataColumn("ASSN_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_START);
			columnASSN_ACT_FINISH = new DataColumn("ASSN_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_FINISH);
			columnASSN_WORK_CONTOUR = new DataColumn("ASSN_WORK_CONTOUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK_CONTOUR);
			columnASSN_DELAY = new DataColumn("ASSN_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_DELAY);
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
			columnASSN_ACT_COST = new DataColumn("ASSN_ACT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_COST);
			columnASSN_ACT_OVT_WORK = new DataColumn("ASSN_ACT_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_WORK);
			columnASSN_REM_OVT_WORK = new DataColumn("ASSN_REM_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_WORK);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnASSN_COST = new DataColumn("ASSN_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST);
			columnASSN_REM_COST = new DataColumn("ASSN_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_COST);
			columnASSN_REM_OVT_COST = new DataColumn("ASSN_REM_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_COST);
			columnASSN_ACT_OVT_COST = new DataColumn("ASSN_ACT_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_COST);
			columnIsResourceMaterial = new DataColumn("IsResourceMaterial", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsResourceMaterial);
			columnASSN_LEVELING_DELAY = new DataColumn("ASSN_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_LEVELING_DELAY);
			base.Constraints.Add(new UniqueConstraint("AssignmentKey", new DataColumn[1] { columnASSN_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnASSN_UID.AllowDBNull = false;
			columnASSN_UID.Unique = true;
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
			SchedulingDataSetBase schedulingDataSetBase = new SchedulingDataSetBase();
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
			xmlSchemaAttribute.FixedValue = schedulingDataSetBase.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = schedulingDataSetBase.GetSchemaSerializable();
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
	public class CalendarDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCAL_UID;

		private DataColumn columnCAL_NAME;

		private DataColumn columnCAL_BASE_UID;

		private DataColumn columnCAL_IS_BASE_CAL;

		private DataColumn columnIsResourceCalendar;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UIDColumn => columnCAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_NAMEColumn => columnCAL_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_BASE_UIDColumn => columnCAL_BASE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_IS_BASE_CALColumn => columnCAL_IS_BASE_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsResourceCalendarColumn => columnIsResourceCalendar;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarRow this[int index] => (CalendarRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarRowChangeEventHandler CalendarRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarRowChangeEventHandler CalendarRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarRowChangeEventHandler CalendarRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarRowChangeEventHandler CalendarRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarDataTable()
		{
			base.TableName = "Calendar";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalendarDataTable(DataTable table)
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
		protected CalendarDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCalendarRow(CalendarRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarRow AddCalendarRow(Guid CAL_UID, string CAL_NAME, Guid CAL_BASE_UID, bool CAL_IS_BASE_CAL, bool IsResourceCalendar)
		{
			CalendarRow calendarRow = (CalendarRow)NewRow();
			object[] itemArray = new object[5] { CAL_UID, CAL_NAME, CAL_BASE_UID, CAL_IS_BASE_CAL, IsResourceCalendar };
			calendarRow.ItemArray = itemArray;
			base.Rows.Add(calendarRow);
			return calendarRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarRow FindByCAL_UID(Guid CAL_UID)
		{
			return (CalendarRow)base.Rows.Find(new object[1] { CAL_UID });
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
			CalendarDataTable calendarDataTable = (CalendarDataTable)base.Clone();
			calendarDataTable.InitVars();
			return calendarDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CalendarDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCAL_UID = base.Columns["CAL_UID"];
			columnCAL_NAME = base.Columns["CAL_NAME"];
			columnCAL_BASE_UID = base.Columns["CAL_BASE_UID"];
			columnCAL_IS_BASE_CAL = base.Columns["CAL_IS_BASE_CAL"];
			columnIsResourceCalendar = base.Columns["IsResourceCalendar"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCAL_UID = new DataColumn("CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID);
			columnCAL_NAME = new DataColumn("CAL_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCAL_NAME);
			columnCAL_BASE_UID = new DataColumn("CAL_BASE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_BASE_UID);
			columnCAL_IS_BASE_CAL = new DataColumn("CAL_IS_BASE_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnCAL_IS_BASE_CAL);
			columnIsResourceCalendar = new DataColumn("IsResourceCalendar", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsResourceCalendar);
			base.Constraints.Add(new UniqueConstraint("CalendarKey", new DataColumn[1] { columnCAL_UID }, isPrimaryKey: true));
			columnCAL_UID.AllowDBNull = false;
			columnCAL_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarRow NewCalendarRow()
		{
			return (CalendarRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CalendarRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CalendarRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CalendarRowChanged != null)
			{
				this.CalendarRowChanged(this, new CalendarRowChangeEvent((CalendarRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CalendarRowChanging != null)
			{
				this.CalendarRowChanging(this, new CalendarRowChangeEvent((CalendarRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CalendarRowDeleted != null)
			{
				this.CalendarRowDeleted(this, new CalendarRowChangeEvent((CalendarRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CalendarRowDeleting != null)
			{
				this.CalendarRowDeleting(this, new CalendarRowChangeEvent((CalendarRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCalendarRow(CalendarRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SchedulingDataSetBase schedulingDataSetBase = new SchedulingDataSetBase();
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
			xmlSchemaAttribute.FixedValue = schedulingDataSetBase.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CalendarDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = schedulingDataSetBase.GetSchemaSerializable();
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
		private DataColumn columnLINK_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnLINK_PRED_UID;

		private DataColumn columnLINK_SUCC_UID;

		private DataColumn columnLINK_TYPE;

		private DataColumn columnLINK_LAG;

		private DataColumn columnLINK_LAG_FMT;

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
		public DependencyRow AddDependencyRow(Guid LINK_UID, Guid PROJ_UID, Guid LINK_PRED_UID, Guid LINK_SUCC_UID, int LINK_TYPE, int LINK_LAG, int LINK_LAG_FMT)
		{
			DependencyRow dependencyRow = (DependencyRow)NewRow();
			object[] itemArray = new object[7] { LINK_UID, PROJ_UID, LINK_PRED_UID, LINK_SUCC_UID, LINK_TYPE, LINK_LAG, LINK_LAG_FMT };
			dependencyRow.ItemArray = itemArray;
			base.Rows.Add(dependencyRow);
			return dependencyRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DependencyRow FindByLINK_UID(Guid LINK_UID)
		{
			return (DependencyRow)base.Rows.Find(new object[1] { LINK_UID });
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
			base.Constraints.Add(new UniqueConstraint("DependencyKey", new DataColumn[1] { columnLINK_UID }, isPrimaryKey: true));
			columnLINK_UID.AllowDBNull = false;
			columnLINK_UID.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnLINK_PRED_UID.AllowDBNull = false;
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
			SchedulingDataSetBase schedulingDataSetBase = new SchedulingDataSetBase();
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
			xmlSchemaAttribute.FixedValue = schedulingDataSetBase.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DependencyDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = schedulingDataSetBase.GetSchemaSerializable();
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
		public string PROJ_VERSION
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_VERSION' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_VERSIONColumn] = value;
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
		public int PROJ_TYPE
		{
			get
			{
				return (int)base[tableProject.PROJ_TYPEColumn];
			}
			set
			{
				base[tableProject.PROJ_TYPEColumn] = value;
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
		internal ProjectRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProject = (ProjectDataTable)base.Table;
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
		public bool IsPROJ_VERSIONNull()
		{
			return IsNull(tableProject.PROJ_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_VERSIONNull()
		{
			base[tableProject.PROJ_VERSIONColumn] = Convert.DBNull;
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
	}

	public class TaskRow : DataRow
	{
		private TaskDataTable tableTask;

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
		public int TASK_FIXED_COST_ACCRUAL
		{
			get
			{
				try
				{
					return (int)base[tableTask.TASK_FIXED_COST_ACCRUALColumn];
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
		internal TaskRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTask = (TaskDataTable)base.Table;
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
	}

	public class ProjectResourceRow : DataRow
	{
		private ProjectResourceDataTable tableProjectResource;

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
		public int RES_TYPE
		{
			get
			{
				return (int)base[tableProjectResource.RES_TYPEColumn];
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
		public int RES_ACCRUE_AT
		{
			get
			{
				try
				{
					return (int)base[tableProjectResource.RES_ACCRUE_ATColumn];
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
		internal ProjectResourceRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectResource = (ProjectResourceDataTable)base.Table;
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
	}

	public class AssignmentRow : DataRow
	{
		private AssignmentDataTable tableAssignment;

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
				try
				{
					return (Guid)base[tableAssignment.TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_UID' in table 'Assignment' is DBNull.", innerException);
				}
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
				try
				{
					return (Guid)base[tableAssignment.RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_UID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_UIDColumn] = value;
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
		public bool IsResourceMaterial
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.IsResourceMaterialColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsResourceMaterial' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.IsResourceMaterialColumn] = value;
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
		internal AssignmentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignment = (AssignmentDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_UIDNull()
		{
			return IsNull(tableAssignment.TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_UIDNull()
		{
			base[tableAssignment.TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_UIDNull()
		{
			return IsNull(tableAssignment.RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_UIDNull()
		{
			base[tableAssignment.RES_UIDColumn] = Convert.DBNull;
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
		public bool IsIsResourceMaterialNull()
		{
			return IsNull(tableAssignment.IsResourceMaterialColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsResourceMaterialNull()
		{
			base[tableAssignment.IsResourceMaterialColumn] = Convert.DBNull;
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
	}

	public class CalendarRow : DataRow
	{
		private CalendarDataTable tableCalendar;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CAL_UID
		{
			get
			{
				return (Guid)base[tableCalendar.CAL_UIDColumn];
			}
			set
			{
				base[tableCalendar.CAL_UIDColumn] = value;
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
					return (string)base[tableCalendar.CAL_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_NAME' in table 'Calendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendar.CAL_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CAL_BASE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableCalendar.CAL_BASE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_BASE_UID' in table 'Calendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendar.CAL_BASE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool CAL_IS_BASE_CAL
		{
			get
			{
				try
				{
					return (bool)base[tableCalendar.CAL_IS_BASE_CALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_IS_BASE_CAL' in table 'Calendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendar.CAL_IS_BASE_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceCalendar
		{
			get
			{
				try
				{
					return (bool)base[tableCalendar.IsResourceCalendarColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsResourceCalendar' in table 'Calendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendar.IsResourceCalendarColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalendarRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCalendar = (CalendarDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_NAMENull()
		{
			return IsNull(tableCalendar.CAL_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_NAMENull()
		{
			base[tableCalendar.CAL_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_BASE_UIDNull()
		{
			return IsNull(tableCalendar.CAL_BASE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_BASE_UIDNull()
		{
			base[tableCalendar.CAL_BASE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_IS_BASE_CALNull()
		{
			return IsNull(tableCalendar.CAL_IS_BASE_CALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_IS_BASE_CALNull()
		{
			base[tableCalendar.CAL_IS_BASE_CALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsResourceCalendarNull()
		{
			return IsNull(tableCalendar.IsResourceCalendarColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsResourceCalendarNull()
		{
			base[tableCalendar.IsResourceCalendarColumn] = Convert.DBNull;
		}
	}

	public class DependencyRow : DataRow
	{
		private DependencyDataTable tableDependency;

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
				return (Guid)base[tableDependency.LINK_PRED_UIDColumn];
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
	public class CalendarRowChangeEvent : EventArgs
	{
		private CalendarRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarRowChangeEvent(CalendarRow row, DataRowAction action)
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

	private ProjectDataTable tableProject;

	private TaskDataTable tableTask;

	private ProjectResourceDataTable tableProjectResource;

	private AssignmentDataTable tableAssignment;

	private CalendarDataTable tableCalendar;

	private DependencyDataTable tableDependency;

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
	public CalendarDataTable Calendar => tableCalendar;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DependencyDataTable Dependency => tableDependency;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Calendar, "IsResourceCalendar", "CAL_IS_BASE_CAL", "CAL_UID", "CAL_NAME", "CAL_BASE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Dependency, "LINK_PRED_UID", "LINK_UID", "LINK_SUCC_UID", "PROJ_UID", "LINK_TYPE", "LINK_LAG", "LINK_LAG_FMT");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Project, "PROJ_PROP_TITLE", "PROJ_INFO_SCHED_FROM", "PROJ_PROP_MANAGER", "PROJ_OPT_SPREAD_PCT_COMP", "PROJ_OPT_HONOR_CONSTRAINTS", "PROJ_TYPE", "PROJ_PROP_CATEGORY", "PROJ_OPT_CALC_ACT_COSTS", "PROJ_OPT_NEW_TASK_EST", "PROJ_OPT_DEF_FINISH_TIME", "PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN", "PROJ_OPT_DEF_TASK_TYPE", "PROJ_OPT_CRITICAL_SLACK_LIMIT", "PROJ_OPT_SPLIT_IN_PROGRESS", "PROJ_PROTECTED_ACTUALS_SYNCH", "PROJ_OPT_CURRENCY_POSITION", "PROJ_INFO_STATUS_DATE", "CAL_UID", "PROJ_INFO_CURRENT_DATE", "PROJ_OPT_DEF_FIX_COST_ACCRUAL", "PROJ_OPT_CURRENCY_SYMBOL", "PROJ_NAME", "PROJ_OPT_CURRENCY_DIGITS", "PROJ_PROP_AUTHOR", "PROJ_OPT_DEF_STD_RATE", "PROJ_PROP_COMPANY", "PROJ_OPT_DEF_OVT_RATE", "PROJ_OPT_CURRENCY_CODE", "PROJ_OPT_TASK_UPDATES_RES", "PROJ_OPT_DEF_START_TIME", "PROJ_INFO_FINISH_DATE", "PROJ_OPT_WORK_ENTRY_FMT", "PROJ_PROP_SUBJECT", "PROJ_INFO_START_DATE", "PROJ_OPT_DUR_ENTRY_FMT", "PROJ_UID", "PROJ_OPT_SPREAD_ACT_COSTS", "PROJ_VERSION", "PROJ_PROP_KEYWORDS", "PROJ_OPT_MULT_CRITICAL_PATHS");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Assignment, "ASSN_FINISH_DATE", "ASSN_COST_RATE_TABLE", "RES_UID", "ASSN_ACT_START", "ASSN_COST", "ASSN_ACT_FINISH", "ASSN_UID", "ASSN_REM_COST", "ASSN_REM_WORK", "ASSN_ACT_COST", "TASK_UID", "ASSN_LEVELING_DELAY", "ASSN_OVT_WORK", "IsResourceMaterial", "ASSN_REM_OVT_COST", "ASSN_ACT_OVT_WORK", "ASSN_WORK", "ASSN_ACT_WORK", "ASSN_REG_WORK", "ASSN_ACT_OVT_COST", "ASSN_REM_OVT_WORK", "ASSN_DELAY", "ASSN_WORK_CONTOUR", "ASSN_START_DATE", "PROJ_UID", "ASSN_UNITS");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectResource, "RES_OVT_RATE_FMT", "RES_UID", "RES_STD_RATE", "RES_OVT_COST", "RES_INITIALS", "RES_REM_OVT_WORK", "RES_ACCRUE_AT", "RES_ACT_WORK", "RES_REM_COST", "RES_COST_PER_USE", "RES_WORK", "RES_PHONETICS", "RES_REM_OVT_COST", "RES_ACT_OVT_COST", "RES_ACT_COST", "RES_MAX_UNITS", "RES_STD_RATE_FMT", "RES_COST", "RES_REM_WORK", "RES_AVAIL_TO", "RES_MATERIAL_LABEL", "RES_TYPE", "RES_NAME", "RES_OVT_RATE", "RES_ACT_OVT_WORK", "RES_OVT_WORK", "PROJ_UID", "RES_AVAIL_FROM", "RES_BOOKING_TYPE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Task, "TASK_PHY_PCT_COMP", "TASK_COST", "TASK_ACT_COST", "TASK_IS_SUMMARY", "TASK_REM_OVT_WORK", "TASK_PCT_WORK_COMP", "TASK_OVT_COST", "TASK_ACT_START", "TASK_PCT_COMP", "TASK_LEVELING_DELAY", "TASK_IS_MARKED", "TASK_CONSTRAINT_TYPE", "TASK_ACT_OVT_WORK", "TASK_REM_COST", "TASK_SCHED_FINISH", "TASK_CAL_UID", "TASK_SCHED_DUR", "TASK_ACT_OVT_COST", "TASK_OPTINDX", "TASK_NAME", "TASK_IS_EFFORT_DRIVEN", "TASK_LEVELING_ADJUSTS_ASSN", "TASK_OVT_WORK", "TASK_IS_MILESTONE", "TASK_SCHED_DUR_FMT", "TASK_PARENT_UID", "TASK_EVMETHOD", "TASK_REM_DUR", "TASK_LEVELING_CAN_SPLIT", "TASK_FIXED_COST_ACCRUAL", "TASK_FIXED_COST", "TASK_REM_OVT_COST", "TASK_DEADLINE", "TASK_WORK", "TASK_SCHED_START", "TASK_REM_WORK", "TASK_UID", "TASK_CONSTRAINT_DATE", "TASK_PRIORITY", "TASK_IGNORES_RES_CAL", "TASK_ACT_FINISH", "TASK_RESUME_DATE", "TASK_STOP_DATE", "TASK_TYPE", "PROJ_UID", "TASK_OUTLINE_LEVEL", "TASK_ACT_DUR", "TASK_ACT_WORK");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SchedulingDataSetBase()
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
	protected SchedulingDataSetBase(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Calendar"] != null)
			{
				base.Tables.Add(new CalendarDataTable(dataSet.Tables["Calendar"]));
			}
			if (dataSet.Tables["Dependency"] != null)
			{
				base.Tables.Add(new DependencyDataTable(dataSet.Tables["Dependency"]));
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
		SchedulingDataSetBase schedulingDataSetBase = (SchedulingDataSetBase)base.Clone();
		schedulingDataSetBase.InitVars();
		schedulingDataSetBase.SchemaSerializationMode = SchemaSerializationMode;
		return schedulingDataSetBase;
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
			if (dataSet.Tables["Calendar"] != null)
			{
				base.Tables.Add(new CalendarDataTable(dataSet.Tables["Calendar"]));
			}
			if (dataSet.Tables["Dependency"] != null)
			{
				base.Tables.Add(new DependencyDataTable(dataSet.Tables["Dependency"]));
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
		tableCalendar = (CalendarDataTable)base.Tables["Calendar"];
		if (initTable && tableCalendar != null)
		{
			tableCalendar.InitVars();
		}
		tableDependency = (DependencyDataTable)base.Tables["Dependency"];
		if (initTable && tableDependency != null)
		{
			tableDependency.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "SchedulingDataSetBase";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/SchedulingDataSetBase/";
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
		tableCalendar = new CalendarDataTable();
		base.Tables.Add(tableCalendar);
		tableDependency = new DependencyDataTable();
		base.Tables.Add(tableDependency);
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
	private bool ShouldSerializeCalendar()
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
		SchedulingDataSetBase schedulingDataSetBase = new SchedulingDataSetBase();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = schedulingDataSetBase.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = schedulingDataSetBase.GetSchemaSerializable();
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
