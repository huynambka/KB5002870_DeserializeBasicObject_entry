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
[XmlRoot("ProjectCenterDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ProjectCenterDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectSummariesRowChangeEventHandler(object sender, ProjectSummariesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectSummaryCustomFieldsRowChangeEventHandler(object sender, ProjectSummaryCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void InstrumentationRowChangeEventHandler(object sender, InstrumentationRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectSummariesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTASK_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_PARENT_UID;

		private DataColumn columnWRES_UID;

		private DataColumn columnTASK_ACWP;

		private DataColumn columnTASK_BCWP;

		private DataColumn columnTASK_BCWS;

		private DataColumn columnTASK_BUDGET_WORK;

		private DataColumn columnTASK_BUDGET_COST;

		private DataColumn columnTASK_DUR_VAR;

		private DataColumn columnTASK_FINISH_VAR;

		private DataColumn columnTASK_OUTLINE_NUM;

		private DataColumn columnTASK_START_VAR;

		private DataColumn columnTASK_IS_OVERALLOCATED;

		private DataColumn columnTASK_OVT_WORK;

		private DataColumn columnTASK_VAC;

		private DataColumn columnTASK_REG_WORK;

		private DataColumn columnTASK_TOTAL_SLACK;

		private DataColumn columnTASK_ID;

		private DataColumn columnTASK_HAS_LINKED_FIELDS;

		private DataColumn columnTASK_IS_MILESTONE;

		private DataColumn columnTASK_IS_CRITICAL;

		private DataColumn columnTASK_IS_SUMMARY;

		private DataColumn columnTASK_IS_SUBPROJ;

		private DataColumn columnTASK_IS_MARKED;

		private DataColumn columnTASK_IGNORES_RES_CAL;

		private DataColumn columnTASK_IS_ROLLED_UP;

		private DataColumn columnTASK_IS_FROM_FINISH_SUBPROJ;

		private DataColumn columnTASK_BAR_IS_HIDDEN;

		private DataColumn columnTASK_IS_RECURRING;

		private DataColumn columnTASK_IS_RECURRING_SUMMARY;

		private DataColumn columnTASK_IS_EXTERNAL;

		private DataColumn columnTASK_IS_EFFORT_DRIVEN;

		private DataColumn columnTASK_IS_COLLAPSED;

		private DataColumn columnTASK_HAS_NOTES;

		private DataColumn columnTASK_IS_READONLY_SUBPROJ;

		private DataColumn columnTASK_LEVELING_CAN_SPLIT;

		private DataColumn columnTASK_LEVELING_ADJUSTS_ASSN;

		private DataColumn columnTASK_DUR_IS_EST;

		private DataColumn columnTASK_EARLY_FINISH;

		private DataColumn columnTASK_LATE_START;

		private DataColumn columnTASK_STOP_DATE;

		private DataColumn columnTASK_RESUME_DATE;

		private DataColumn columnTASK_FREE_SLACK;

		private DataColumn columnTASK_OUTLINE_LEVEL;

		private DataColumn columnTASK_DUR;

		private DataColumn columnTASK_SCHED_DUR;

		private DataColumn columnTASK_SCHED_DUR_FMT;

		private DataColumn columnTASK_ACT_DUR;

		private DataColumn columnTASK_REM_DUR;

		private DataColumn columnTASK_BASE_DUR;

		private DataColumn columnTASK_BASE_DUR_FMT;

		private DataColumn columnTASK_CONSTRAINT_TYPE;

		private DataColumn columnTASK_LEVELING_DELAY;

		private DataColumn columnTASK_LEVELING_DELAY_FMT;

		private DataColumn columnTASK_START_DATE;

		private DataColumn columnTASK_FINISH_DATE;

		private DataColumn columnTASK_SCHED_START;

		private DataColumn columnTASK_SCHED_FINISH;

		private DataColumn columnTASK_ACT_START;

		private DataColumn columnTASK_ACT_FINISH;

		private DataColumn columnTASK_BASE_START;

		private DataColumn columnTASK_BASE_FINISH;

		private DataColumn columnTASK_CONSTRAINT_DATE;

		private DataColumn columnTASK_PRIORITY;

		private DataColumn columnTASK_PCT_COMP;

		private DataColumn columnTASK_PCT_WORK_COMP;

		private DataColumn columnTASK_TYPE;

		private DataColumn columnTASK_FIXED_COST_ACCRUAL;

		private DataColumn columnTASK_PRELEVELED_START;

		private DataColumn columnTASK_PRELEVELED_FINISH;

		private DataColumn columnTASK_EARLY_START;

		private DataColumn columnTASK_LATE_FINISH;

		private DataColumn columnTASK_CAL_UID;

		private DataColumn columnTASK_DEADLINE;

		private DataColumn columnTASK_WORK;

		private DataColumn columnTASK_BASE_WORK;

		private DataColumn columnTASK_ACT_WORK;

		private DataColumn columnTASK_REM_WORK;

		private DataColumn columnTASK_COST;

		private DataColumn columnTASK_FIXED_COST;

		private DataColumn columnTASK_ACT_COST;

		private DataColumn columnTASK_REM_COST;

		private DataColumn columnTASK_BASE_COST;

		private DataColumn columnTASK_ACT_OVT_WORK;

		private DataColumn columnTASK_REM_OVT_WORK;

		private DataColumn columnTASK_OVT_COST;

		private DataColumn columnTASK_ACT_OVT_COST;

		private DataColumn columnTASK_REM_OVT_COST;

		private DataColumn columnTASK_WBS;

		private DataColumn columnTASK_WBS_RIGHTMOST_LEVEL;

		private DataColumn columnTASK_RTF_NOTES;

		private DataColumn columnTASK_PHY_PCT_COMP;

		private DataColumn columnTASK_EAC;

		private DataColumn columnTASK_EVMETHOD;

		private DataColumn columnTASK_START_OFFSET;

		private DataColumn columnTASK_OPTINDX;

		private DataColumn columnTASK_SUMMARY_PROGRESS_DATE;

		private DataColumn columnTASK_IS_NULL;

		private DataColumn columnTASK_DELETED_IN_PROJ;

		private DataColumn columnTASK_COST_IS_VALID;

		private DataColumn columnRES_NAME;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_IDENTIFIER;

		private DataColumn columnPROJ_PROP_AUTHOR;

		private DataColumn columnPROJ_PROP_CATEGORY;

		private DataColumn columnPROJ_PROP_COMPANY;

		private DataColumn columnPROJ_PROP_KEYWORDS;

		private DataColumn columnPROJ_PROP_MANAGER;

		private DataColumn columnPROJ_PROP_SUBJECT;

		private DataColumn columnPROJ_PROP_TITLE;

		private DataColumn columnPROJ_VERSION;

		private DataColumn columnPROJ_LAST_SAVED;

		private DataColumn columnPROJ_CHECKOUTBY;

		private DataColumn columnPROJ_CHECKOUTDATE;

		private DataColumn columnPROJ_CHECKEDOUT;

		private DataColumn columnWPROJ_LAST_PUB;

		private DataColumn columnPROJ_TYPE;

		private DataColumn columnPROJ_SUMMARY_TASK_UID;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnWSTS_SERVER_UID;

		private DataColumn columnPROJ_TOTAL_DOC_COUNT;

		private DataColumn columnPROJ_ACTIVE_ISSUE_COUNT;

		private DataColumn columnPROJ_ACTIVE_RISK_COUNT;

		private DataColumn columnPROJ_OPT_CURRENCY_DIGITS;

		private DataColumn columnPROJ_OPT_CURRENCY_POSITION;

		private DataColumn columnPROJ_OPT_CURRENCY_SYMBOL;

		private DataColumn columnTASK_CONTACT;

		private DataColumn columnTASK_COST_VAR;

		private DataColumn columnTASK_CPI;

		private DataColumn columnTASK_CV;

		private DataColumn columnTaskCVP;

		private DataColumn columnTASK_FINISH_SLACK;

		private DataColumn columnTASK_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnTASK_HYPERLINK_ADDRESS;

		private DataColumn columnTASK_HYPERLINK_HREF;

		private DataColumn columnTASK_NOTES;

		private DataColumn columnTASK_SPI;

		private DataColumn columnTASK_SV;

		private DataColumn columnTaskSVP;

		private DataColumn columnTASK_TCPI;

		private DataColumn columnTASK_WORK_VAR;

		private DataColumn columnENTERPRISE_PROJECT_TYPE_NAME;

		private DataColumn columnSTAGE_NAME;

		private DataColumn columnPHASE_NAME;

		private DataColumn columnSTAGE_INFO;

		private DataColumn columnSTAGE_STATUS;

		private DataColumn columnOPTIMIZER_DECISION;

		private DataColumn columnPLANNER_DECISION;

		private DataColumn columnPLANNER_START_DATE;

		private DataColumn columnPLANNER_END_DATE;

		private DataColumn columnOPTIMIZER_DECISION_DATE;

		private DataColumn columnPLANNER_DECISION_DATE;

		private DataColumn columnWORKFLOW_OWNER;

		private DataColumn columnWORKFLOW_INSTANCE_UID;

		private DataColumn columnWORKFLOW_CREATED_DATE;

		private DataColumn columnWORKFLOW_ERROR;

		private DataColumn columnWORKFLOW_ERROR_RESPONSE_CODE;

		private DataColumn columnSUBMITTED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PARENT_UIDColumn => columnTASK_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_UIDColumn => columnWRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACWPColumn => columnTASK_ACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BCWPColumn => columnTASK_BCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BCWSColumn => columnTASK_BCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_WORKColumn => columnTASK_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_COSTColumn => columnTASK_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_VARColumn => columnTASK_DUR_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_VARColumn => columnTASK_FINISH_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_NUMColumn => columnTASK_OUTLINE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_VARColumn => columnTASK_START_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_OVERALLOCATEDColumn => columnTASK_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_WORKColumn => columnTASK_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_VACColumn => columnTASK_VAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REG_WORKColumn => columnTASK_REG_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TOTAL_SLACKColumn => columnTASK_TOTAL_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IDColumn => columnTASK_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HAS_LINKED_FIELDSColumn => columnTASK_HAS_LINKED_FIELDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MILESTONEColumn => columnTASK_IS_MILESTONE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_CRITICALColumn => columnTASK_IS_CRITICAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUMMARYColumn => columnTASK_IS_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUBPROJColumn => columnTASK_IS_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MARKEDColumn => columnTASK_IS_MARKED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IGNORES_RES_CALColumn => columnTASK_IGNORES_RES_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ROLLED_UPColumn => columnTASK_IS_ROLLED_UP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_FROM_FINISH_SUBPROJColumn => columnTASK_IS_FROM_FINISH_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BAR_IS_HIDDENColumn => columnTASK_BAR_IS_HIDDEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_RECURRINGColumn => columnTASK_IS_RECURRING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_RECURRING_SUMMARYColumn => columnTASK_IS_RECURRING_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_EXTERNALColumn => columnTASK_IS_EXTERNAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_EFFORT_DRIVENColumn => columnTASK_IS_EFFORT_DRIVEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_COLLAPSEDColumn => columnTASK_IS_COLLAPSED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HAS_NOTESColumn => columnTASK_HAS_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_READONLY_SUBPROJColumn => columnTASK_IS_READONLY_SUBPROJ;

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
		public DataColumn TASK_EARLY_FINISHColumn => columnTASK_EARLY_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LATE_STARTColumn => columnTASK_LATE_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_STOP_DATEColumn => columnTASK_STOP_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_RESUME_DATEColumn => columnTASK_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FREE_SLACKColumn => columnTASK_FREE_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_LEVELColumn => columnTASK_OUTLINE_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DURColumn => columnTASK_DUR;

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
		public DataColumn TASK_BASE_DURColumn => columnTASK_BASE_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BASE_DUR_FMTColumn => columnTASK_BASE_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONSTRAINT_TYPEColumn => columnTASK_CONSTRAINT_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_DELAYColumn => columnTASK_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_DELAY_FMTColumn => columnTASK_LEVELING_DELAY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_DATEColumn => columnTASK_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_DATEColumn => columnTASK_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_STARTColumn => columnTASK_SCHED_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_FINISHColumn => columnTASK_SCHED_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_STARTColumn => columnTASK_ACT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_FINISHColumn => columnTASK_ACT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BASE_STARTColumn => columnTASK_BASE_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BASE_FINISHColumn => columnTASK_BASE_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONSTRAINT_DATEColumn => columnTASK_CONSTRAINT_DATE;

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
		public DataColumn TASK_PRELEVELED_STARTColumn => columnTASK_PRELEVELED_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PRELEVELED_FINISHColumn => columnTASK_PRELEVELED_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EARLY_STARTColumn => columnTASK_EARLY_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LATE_FINISHColumn => columnTASK_LATE_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CAL_UIDColumn => columnTASK_CAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DEADLINEColumn => columnTASK_DEADLINE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WORKColumn => columnTASK_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BASE_WORKColumn => columnTASK_BASE_WORK;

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
		public DataColumn TASK_ACT_COSTColumn => columnTASK_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_COSTColumn => columnTASK_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BASE_COSTColumn => columnTASK_BASE_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_OVT_WORKColumn => columnTASK_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_WORKColumn => columnTASK_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_COSTColumn => columnTASK_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_OVT_COSTColumn => columnTASK_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_COSTColumn => columnTASK_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WBSColumn => columnTASK_WBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WBS_RIGHTMOST_LEVELColumn => columnTASK_WBS_RIGHTMOST_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_RTF_NOTESColumn => columnTASK_RTF_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PHY_PCT_COMPColumn => columnTASK_PHY_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EACColumn => columnTASK_EAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EVMETHODColumn => columnTASK_EVMETHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_OFFSETColumn => columnTASK_START_OFFSET;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OPTINDXColumn => columnTASK_OPTINDX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SUMMARY_PROGRESS_DATEColumn => columnTASK_SUMMARY_PROGRESS_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_NULLColumn => columnTASK_IS_NULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DELETED_IN_PROJColumn => columnTASK_DELETED_IN_PROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COST_IS_VALIDColumn => columnTASK_COST_IS_VALID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_IDENTIFIERColumn => columnPROJ_IDENTIFIER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_PROP_AUTHORColumn => columnPROJ_PROP_AUTHOR;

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
		public DataColumn PROJ_VERSIONColumn => columnPROJ_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_LAST_SAVEDColumn => columnPROJ_LAST_SAVED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_CHECKOUTBYColumn => columnPROJ_CHECKOUTBY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_CHECKOUTDATEColumn => columnPROJ_CHECKOUTDATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_CHECKEDOUTColumn => columnPROJ_CHECKEDOUT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_LAST_PUBColumn => columnWPROJ_LAST_PUB;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_TYPEColumn => columnPROJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_SUMMARY_TASK_UIDColumn => columnPROJ_SUMMARY_TASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_SERVER_UIDColumn => columnWSTS_SERVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_TOTAL_DOC_COUNTColumn => columnPROJ_TOTAL_DOC_COUNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_ACTIVE_ISSUE_COUNTColumn => columnPROJ_ACTIVE_ISSUE_COUNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_ACTIVE_RISK_COUNTColumn => columnPROJ_ACTIVE_RISK_COUNT;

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
		public DataColumn TASK_FINISH_SLACKColumn => columnTASK_FINISH_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_FRIENDLY_NAMEColumn => columnTASK_HYPERLINK_FRIENDLY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_ADDRESSColumn => columnTASK_HYPERLINK_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_HREFColumn => columnTASK_HYPERLINK_HREF;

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
		public DataColumn ENTERPRISE_PROJECT_TYPE_NAMEColumn => columnENTERPRISE_PROJECT_TYPE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_NAMEColumn => columnSTAGE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PHASE_NAMEColumn => columnPHASE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_INFOColumn => columnSTAGE_INFO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_STATUSColumn => columnSTAGE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OPTIMIZER_DECISIONColumn => columnOPTIMIZER_DECISION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PLANNER_DECISIONColumn => columnPLANNER_DECISION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PLANNER_START_DATEColumn => columnPLANNER_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PLANNER_END_DATEColumn => columnPLANNER_END_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OPTIMIZER_DECISION_DATEColumn => columnOPTIMIZER_DECISION_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PLANNER_DECISION_DATEColumn => columnPLANNER_DECISION_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_OWNERColumn => columnWORKFLOW_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_INSTANCE_UIDColumn => columnWORKFLOW_INSTANCE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_CREATED_DATEColumn => columnWORKFLOW_CREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ERRORColumn => columnWORKFLOW_ERROR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ERROR_RESPONSE_CODEColumn => columnWORKFLOW_ERROR_RESPONSE_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SUBMITTED_DATEColumn => columnSUBMITTED_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummariesRow this[int index] => (ProjectSummariesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectSummariesRowChangeEventHandler ProjectSummariesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectSummariesRowChangeEventHandler ProjectSummariesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectSummariesRowChangeEventHandler ProjectSummariesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectSummariesRowChangeEventHandler ProjectSummariesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummariesDataTable()
		{
			base.TableName = "ProjectSummaries";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectSummariesDataTable(DataTable table)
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
		protected ProjectSummariesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectSummariesRow(ProjectSummariesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummariesRow AddProjectSummariesRow(Guid TASK_UID, Guid PROJ_UID, Guid TASK_PARENT_UID, Guid WRES_UID, decimal TASK_ACWP, decimal TASK_BCWP, decimal TASK_BCWS, double TASK_BUDGET_WORK, double TASK_BUDGET_COST, int TASK_DUR_VAR, int TASK_FINISH_VAR, string TASK_OUTLINE_NUM, int TASK_START_VAR, bool TASK_IS_OVERALLOCATED, decimal TASK_OVT_WORK, decimal TASK_VAC, decimal TASK_REG_WORK, int TASK_TOTAL_SLACK, int TASK_ID, bool TASK_HAS_LINKED_FIELDS, bool TASK_IS_MILESTONE, bool TASK_IS_CRITICAL, bool TASK_IS_SUMMARY, bool TASK_IS_SUBPROJ, bool TASK_IS_MARKED, bool TASK_IGNORES_RES_CAL, bool TASK_IS_ROLLED_UP, bool TASK_IS_FROM_FINISH_SUBPROJ, bool TASK_BAR_IS_HIDDEN, bool TASK_IS_RECURRING, bool TASK_IS_RECURRING_SUMMARY, bool TASK_IS_EXTERNAL, bool TASK_IS_EFFORT_DRIVEN, bool TASK_IS_COLLAPSED, bool TASK_HAS_NOTES, bool TASK_IS_READONLY_SUBPROJ, bool TASK_LEVELING_CAN_SPLIT, bool TASK_LEVELING_ADJUSTS_ASSN, bool TASK_DUR_IS_EST, DateTime TASK_EARLY_FINISH, DateTime TASK_LATE_START, DateTime TASK_STOP_DATE, DateTime TASK_RESUME_DATE, int TASK_FREE_SLACK, short TASK_OUTLINE_LEVEL, int TASK_DUR, int TASK_SCHED_DUR, short TASK_SCHED_DUR_FMT, int TASK_ACT_DUR, int TASK_REM_DUR, int TASK_BASE_DUR, short TASK_BASE_DUR_FMT, short TASK_CONSTRAINT_TYPE, int TASK_LEVELING_DELAY, short TASK_LEVELING_DELAY_FMT, DateTime TASK_START_DATE, DateTime TASK_FINISH_DATE, DateTime TASK_SCHED_START, DateTime TASK_SCHED_FINISH, DateTime TASK_ACT_START, DateTime TASK_ACT_FINISH, DateTime TASK_BASE_START, DateTime TASK_BASE_FINISH, DateTime TASK_CONSTRAINT_DATE, short TASK_PRIORITY, short TASK_PCT_COMP, short TASK_PCT_WORK_COMP, short TASK_TYPE, short TASK_FIXED_COST_ACCRUAL, DateTime TASK_PRELEVELED_START, DateTime TASK_PRELEVELED_FINISH, DateTime TASK_EARLY_START, DateTime TASK_LATE_FINISH, Guid TASK_CAL_UID, DateTime TASK_DEADLINE, double TASK_WORK, decimal TASK_BASE_WORK, decimal TASK_ACT_WORK, decimal TASK_REM_WORK, decimal TASK_COST, decimal TASK_FIXED_COST, decimal TASK_ACT_COST, decimal TASK_REM_COST, decimal TASK_BASE_COST, decimal TASK_ACT_OVT_WORK, decimal TASK_REM_OVT_WORK, decimal TASK_OVT_COST, decimal TASK_ACT_OVT_COST, decimal TASK_REM_OVT_COST, string TASK_WBS, string TASK_WBS_RIGHTMOST_LEVEL, byte[] TASK_RTF_NOTES, short TASK_PHY_PCT_COMP, decimal TASK_EAC, short TASK_EVMETHOD, int TASK_START_OFFSET, decimal TASK_OPTINDX, DateTime TASK_SUMMARY_PROGRESS_DATE, bool TASK_IS_NULL, bool TASK_DELETED_IN_PROJ, bool TASK_COST_IS_VALID, string RES_NAME, string PROJ_NAME, string PROJ_IDENTIFIER, string PROJ_PROP_AUTHOR, string PROJ_PROP_CATEGORY, string PROJ_PROP_COMPANY, string PROJ_PROP_KEYWORDS, string PROJ_PROP_MANAGER, string PROJ_PROP_SUBJECT, string PROJ_PROP_TITLE, string PROJ_VERSION, DateTime PROJ_LAST_SAVED, string PROJ_CHECKOUTBY, DateTime PROJ_CHECKOUTDATE, bool PROJ_CHECKEDOUT, DateTime WPROJ_LAST_PUB, int PROJ_TYPE, Guid PROJ_SUMMARY_TASK_UID, DateTime CREATED_DATE, DateTime MOD_DATE, Guid WSTS_SERVER_UID, int PROJ_TOTAL_DOC_COUNT, int PROJ_ACTIVE_ISSUE_COUNT, int PROJ_ACTIVE_RISK_COUNT, int PROJ_OPT_CURRENCY_DIGITS, int PROJ_OPT_CURRENCY_POSITION, string PROJ_OPT_CURRENCY_SYMBOL, string TASK_CONTACT, double TASK_COST_VAR, double TASK_CPI, double TASK_CV, int TaskCVP, int TASK_FINISH_SLACK, string TASK_HYPERLINK_FRIENDLY_NAME, string TASK_HYPERLINK_ADDRESS, string TASK_HYPERLINK_HREF, string TASK_NOTES, double TASK_SPI, double TASK_SV, int TaskSVP, double TASK_TCPI, double TASK_WORK_VAR, string ENTERPRISE_PROJECT_TYPE_NAME, string STAGE_NAME, string PHASE_NAME, string STAGE_INFO, int STAGE_STATUS, int OPTIMIZER_DECISION, int PLANNER_DECISION, DateTime PLANNER_START_DATE, DateTime PLANNER_END_DATE, DateTime OPTIMIZER_DECISION_DATE, DateTime PLANNER_DECISION_DATE, string WORKFLOW_OWNER, Guid WORKFLOW_INSTANCE_UID, DateTime WORKFLOW_CREATED_DATE, string WORKFLOW_ERROR, int WORKFLOW_ERROR_RESPONSE_CODE, DateTime SUBMITTED_DATE)
		{
			ProjectSummariesRow projectSummariesRow = (ProjectSummariesRow)NewRow();
			object[] itemArray = new object[160]
			{
				TASK_UID, PROJ_UID, TASK_PARENT_UID, WRES_UID, TASK_ACWP, TASK_BCWP, TASK_BCWS, TASK_BUDGET_WORK, TASK_BUDGET_COST, TASK_DUR_VAR,
				TASK_FINISH_VAR, TASK_OUTLINE_NUM, TASK_START_VAR, TASK_IS_OVERALLOCATED, TASK_OVT_WORK, TASK_VAC, TASK_REG_WORK, TASK_TOTAL_SLACK, TASK_ID, TASK_HAS_LINKED_FIELDS,
				TASK_IS_MILESTONE, TASK_IS_CRITICAL, TASK_IS_SUMMARY, TASK_IS_SUBPROJ, TASK_IS_MARKED, TASK_IGNORES_RES_CAL, TASK_IS_ROLLED_UP, TASK_IS_FROM_FINISH_SUBPROJ, TASK_BAR_IS_HIDDEN, TASK_IS_RECURRING,
				TASK_IS_RECURRING_SUMMARY, TASK_IS_EXTERNAL, TASK_IS_EFFORT_DRIVEN, TASK_IS_COLLAPSED, TASK_HAS_NOTES, TASK_IS_READONLY_SUBPROJ, TASK_LEVELING_CAN_SPLIT, TASK_LEVELING_ADJUSTS_ASSN, TASK_DUR_IS_EST, TASK_EARLY_FINISH,
				TASK_LATE_START, TASK_STOP_DATE, TASK_RESUME_DATE, TASK_FREE_SLACK, TASK_OUTLINE_LEVEL, TASK_DUR, TASK_SCHED_DUR, TASK_SCHED_DUR_FMT, TASK_ACT_DUR, TASK_REM_DUR,
				TASK_BASE_DUR, TASK_BASE_DUR_FMT, TASK_CONSTRAINT_TYPE, TASK_LEVELING_DELAY, TASK_LEVELING_DELAY_FMT, TASK_START_DATE, TASK_FINISH_DATE, TASK_SCHED_START, TASK_SCHED_FINISH, TASK_ACT_START,
				TASK_ACT_FINISH, TASK_BASE_START, TASK_BASE_FINISH, TASK_CONSTRAINT_DATE, TASK_PRIORITY, TASK_PCT_COMP, TASK_PCT_WORK_COMP, TASK_TYPE, TASK_FIXED_COST_ACCRUAL, TASK_PRELEVELED_START,
				TASK_PRELEVELED_FINISH, TASK_EARLY_START, TASK_LATE_FINISH, TASK_CAL_UID, TASK_DEADLINE, TASK_WORK, TASK_BASE_WORK, TASK_ACT_WORK, TASK_REM_WORK, TASK_COST,
				TASK_FIXED_COST, TASK_ACT_COST, TASK_REM_COST, TASK_BASE_COST, TASK_ACT_OVT_WORK, TASK_REM_OVT_WORK, TASK_OVT_COST, TASK_ACT_OVT_COST, TASK_REM_OVT_COST, TASK_WBS,
				TASK_WBS_RIGHTMOST_LEVEL, TASK_RTF_NOTES, TASK_PHY_PCT_COMP, TASK_EAC, TASK_EVMETHOD, TASK_START_OFFSET, TASK_OPTINDX, TASK_SUMMARY_PROGRESS_DATE, TASK_IS_NULL, TASK_DELETED_IN_PROJ,
				TASK_COST_IS_VALID, RES_NAME, PROJ_NAME, PROJ_IDENTIFIER, PROJ_PROP_AUTHOR, PROJ_PROP_CATEGORY, PROJ_PROP_COMPANY, PROJ_PROP_KEYWORDS, PROJ_PROP_MANAGER, PROJ_PROP_SUBJECT,
				PROJ_PROP_TITLE, PROJ_VERSION, PROJ_LAST_SAVED, PROJ_CHECKOUTBY, PROJ_CHECKOUTDATE, PROJ_CHECKEDOUT, WPROJ_LAST_PUB, PROJ_TYPE, PROJ_SUMMARY_TASK_UID, CREATED_DATE,
				MOD_DATE, WSTS_SERVER_UID, PROJ_TOTAL_DOC_COUNT, PROJ_ACTIVE_ISSUE_COUNT, PROJ_ACTIVE_RISK_COUNT, PROJ_OPT_CURRENCY_DIGITS, PROJ_OPT_CURRENCY_POSITION, PROJ_OPT_CURRENCY_SYMBOL, TASK_CONTACT, TASK_COST_VAR,
				TASK_CPI, TASK_CV, TaskCVP, TASK_FINISH_SLACK, TASK_HYPERLINK_FRIENDLY_NAME, TASK_HYPERLINK_ADDRESS, TASK_HYPERLINK_HREF, TASK_NOTES, TASK_SPI, TASK_SV,
				TaskSVP, TASK_TCPI, TASK_WORK_VAR, ENTERPRISE_PROJECT_TYPE_NAME, STAGE_NAME, PHASE_NAME, STAGE_INFO, STAGE_STATUS, OPTIMIZER_DECISION, PLANNER_DECISION,
				PLANNER_START_DATE, PLANNER_END_DATE, OPTIMIZER_DECISION_DATE, PLANNER_DECISION_DATE, WORKFLOW_OWNER, WORKFLOW_INSTANCE_UID, WORKFLOW_CREATED_DATE, WORKFLOW_ERROR, WORKFLOW_ERROR_RESPONSE_CODE, SUBMITTED_DATE
			};
			projectSummariesRow.ItemArray = itemArray;
			base.Rows.Add(projectSummariesRow);
			return projectSummariesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummariesRow FindByPROJ_UID(Guid PROJ_UID)
		{
			return (ProjectSummariesRow)base.Rows.Find(new object[1] { PROJ_UID });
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
			ProjectSummariesDataTable projectSummariesDataTable = (ProjectSummariesDataTable)base.Clone();
			projectSummariesDataTable.InitVars();
			return projectSummariesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectSummariesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTASK_UID = base.Columns["TASK_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_PARENT_UID = base.Columns["TASK_PARENT_UID"];
			columnWRES_UID = base.Columns["WRES_UID"];
			columnTASK_ACWP = base.Columns["TASK_ACWP"];
			columnTASK_BCWP = base.Columns["TASK_BCWP"];
			columnTASK_BCWS = base.Columns["TASK_BCWS"];
			columnTASK_BUDGET_WORK = base.Columns["TASK_BUDGET_WORK"];
			columnTASK_BUDGET_COST = base.Columns["TASK_BUDGET_COST"];
			columnTASK_DUR_VAR = base.Columns["TASK_DUR_VAR"];
			columnTASK_FINISH_VAR = base.Columns["TASK_FINISH_VAR"];
			columnTASK_OUTLINE_NUM = base.Columns["TASK_OUTLINE_NUM"];
			columnTASK_START_VAR = base.Columns["TASK_START_VAR"];
			columnTASK_IS_OVERALLOCATED = base.Columns["TASK_IS_OVERALLOCATED"];
			columnTASK_OVT_WORK = base.Columns["TASK_OVT_WORK"];
			columnTASK_VAC = base.Columns["TASK_VAC"];
			columnTASK_REG_WORK = base.Columns["TASK_REG_WORK"];
			columnTASK_TOTAL_SLACK = base.Columns["TASK_TOTAL_SLACK"];
			columnTASK_ID = base.Columns["TASK_ID"];
			columnTASK_HAS_LINKED_FIELDS = base.Columns["TASK_HAS_LINKED_FIELDS"];
			columnTASK_IS_MILESTONE = base.Columns["TASK_IS_MILESTONE"];
			columnTASK_IS_CRITICAL = base.Columns["TASK_IS_CRITICAL"];
			columnTASK_IS_SUMMARY = base.Columns["TASK_IS_SUMMARY"];
			columnTASK_IS_SUBPROJ = base.Columns["TASK_IS_SUBPROJ"];
			columnTASK_IS_MARKED = base.Columns["TASK_IS_MARKED"];
			columnTASK_IGNORES_RES_CAL = base.Columns["TASK_IGNORES_RES_CAL"];
			columnTASK_IS_ROLLED_UP = base.Columns["TASK_IS_ROLLED_UP"];
			columnTASK_IS_FROM_FINISH_SUBPROJ = base.Columns["TASK_IS_FROM_FINISH_SUBPROJ"];
			columnTASK_BAR_IS_HIDDEN = base.Columns["TASK_BAR_IS_HIDDEN"];
			columnTASK_IS_RECURRING = base.Columns["TASK_IS_RECURRING"];
			columnTASK_IS_RECURRING_SUMMARY = base.Columns["TASK_IS_RECURRING_SUMMARY"];
			columnTASK_IS_EXTERNAL = base.Columns["TASK_IS_EXTERNAL"];
			columnTASK_IS_EFFORT_DRIVEN = base.Columns["TASK_IS_EFFORT_DRIVEN"];
			columnTASK_IS_COLLAPSED = base.Columns["TASK_IS_COLLAPSED"];
			columnTASK_HAS_NOTES = base.Columns["TASK_HAS_NOTES"];
			columnTASK_IS_READONLY_SUBPROJ = base.Columns["TASK_IS_READONLY_SUBPROJ"];
			columnTASK_LEVELING_CAN_SPLIT = base.Columns["TASK_LEVELING_CAN_SPLIT"];
			columnTASK_LEVELING_ADJUSTS_ASSN = base.Columns["TASK_LEVELING_ADJUSTS_ASSN"];
			columnTASK_DUR_IS_EST = base.Columns["TASK_DUR_IS_EST"];
			columnTASK_EARLY_FINISH = base.Columns["TASK_EARLY_FINISH"];
			columnTASK_LATE_START = base.Columns["TASK_LATE_START"];
			columnTASK_STOP_DATE = base.Columns["TASK_STOP_DATE"];
			columnTASK_RESUME_DATE = base.Columns["TASK_RESUME_DATE"];
			columnTASK_FREE_SLACK = base.Columns["TASK_FREE_SLACK"];
			columnTASK_OUTLINE_LEVEL = base.Columns["TASK_OUTLINE_LEVEL"];
			columnTASK_DUR = base.Columns["TASK_DUR"];
			columnTASK_SCHED_DUR = base.Columns["TASK_SCHED_DUR"];
			columnTASK_SCHED_DUR_FMT = base.Columns["TASK_SCHED_DUR_FMT"];
			columnTASK_ACT_DUR = base.Columns["TASK_ACT_DUR"];
			columnTASK_REM_DUR = base.Columns["TASK_REM_DUR"];
			columnTASK_BASE_DUR = base.Columns["TASK_BASE_DUR"];
			columnTASK_BASE_DUR_FMT = base.Columns["TASK_BASE_DUR_FMT"];
			columnTASK_CONSTRAINT_TYPE = base.Columns["TASK_CONSTRAINT_TYPE"];
			columnTASK_LEVELING_DELAY = base.Columns["TASK_LEVELING_DELAY"];
			columnTASK_LEVELING_DELAY_FMT = base.Columns["TASK_LEVELING_DELAY_FMT"];
			columnTASK_START_DATE = base.Columns["TASK_START_DATE"];
			columnTASK_FINISH_DATE = base.Columns["TASK_FINISH_DATE"];
			columnTASK_SCHED_START = base.Columns["TASK_SCHED_START"];
			columnTASK_SCHED_FINISH = base.Columns["TASK_SCHED_FINISH"];
			columnTASK_ACT_START = base.Columns["TASK_ACT_START"];
			columnTASK_ACT_FINISH = base.Columns["TASK_ACT_FINISH"];
			columnTASK_BASE_START = base.Columns["TASK_BASE_START"];
			columnTASK_BASE_FINISH = base.Columns["TASK_BASE_FINISH"];
			columnTASK_CONSTRAINT_DATE = base.Columns["TASK_CONSTRAINT_DATE"];
			columnTASK_PRIORITY = base.Columns["TASK_PRIORITY"];
			columnTASK_PCT_COMP = base.Columns["TASK_PCT_COMP"];
			columnTASK_PCT_WORK_COMP = base.Columns["TASK_PCT_WORK_COMP"];
			columnTASK_TYPE = base.Columns["TASK_TYPE"];
			columnTASK_FIXED_COST_ACCRUAL = base.Columns["TASK_FIXED_COST_ACCRUAL"];
			columnTASK_PRELEVELED_START = base.Columns["TASK_PRELEVELED_START"];
			columnTASK_PRELEVELED_FINISH = base.Columns["TASK_PRELEVELED_FINISH"];
			columnTASK_EARLY_START = base.Columns["TASK_EARLY_START"];
			columnTASK_LATE_FINISH = base.Columns["TASK_LATE_FINISH"];
			columnTASK_CAL_UID = base.Columns["TASK_CAL_UID"];
			columnTASK_DEADLINE = base.Columns["TASK_DEADLINE"];
			columnTASK_WORK = base.Columns["TASK_WORK"];
			columnTASK_BASE_WORK = base.Columns["TASK_BASE_WORK"];
			columnTASK_ACT_WORK = base.Columns["TASK_ACT_WORK"];
			columnTASK_REM_WORK = base.Columns["TASK_REM_WORK"];
			columnTASK_COST = base.Columns["TASK_COST"];
			columnTASK_FIXED_COST = base.Columns["TASK_FIXED_COST"];
			columnTASK_ACT_COST = base.Columns["TASK_ACT_COST"];
			columnTASK_REM_COST = base.Columns["TASK_REM_COST"];
			columnTASK_BASE_COST = base.Columns["TASK_BASE_COST"];
			columnTASK_ACT_OVT_WORK = base.Columns["TASK_ACT_OVT_WORK"];
			columnTASK_REM_OVT_WORK = base.Columns["TASK_REM_OVT_WORK"];
			columnTASK_OVT_COST = base.Columns["TASK_OVT_COST"];
			columnTASK_ACT_OVT_COST = base.Columns["TASK_ACT_OVT_COST"];
			columnTASK_REM_OVT_COST = base.Columns["TASK_REM_OVT_COST"];
			columnTASK_WBS = base.Columns["TASK_WBS"];
			columnTASK_WBS_RIGHTMOST_LEVEL = base.Columns["TASK_WBS_RIGHTMOST_LEVEL"];
			columnTASK_RTF_NOTES = base.Columns["TASK_RTF_NOTES"];
			columnTASK_PHY_PCT_COMP = base.Columns["TASK_PHY_PCT_COMP"];
			columnTASK_EAC = base.Columns["TASK_EAC"];
			columnTASK_EVMETHOD = base.Columns["TASK_EVMETHOD"];
			columnTASK_START_OFFSET = base.Columns["TASK_START_OFFSET"];
			columnTASK_OPTINDX = base.Columns["TASK_OPTINDX"];
			columnTASK_SUMMARY_PROGRESS_DATE = base.Columns["TASK_SUMMARY_PROGRESS_DATE"];
			columnTASK_IS_NULL = base.Columns["TASK_IS_NULL"];
			columnTASK_DELETED_IN_PROJ = base.Columns["TASK_DELETED_IN_PROJ"];
			columnTASK_COST_IS_VALID = base.Columns["TASK_COST_IS_VALID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_IDENTIFIER = base.Columns["PROJ_IDENTIFIER"];
			columnPROJ_PROP_AUTHOR = base.Columns["PROJ_PROP_AUTHOR"];
			columnPROJ_PROP_CATEGORY = base.Columns["PROJ_PROP_CATEGORY"];
			columnPROJ_PROP_COMPANY = base.Columns["PROJ_PROP_COMPANY"];
			columnPROJ_PROP_KEYWORDS = base.Columns["PROJ_PROP_KEYWORDS"];
			columnPROJ_PROP_MANAGER = base.Columns["PROJ_PROP_MANAGER"];
			columnPROJ_PROP_SUBJECT = base.Columns["PROJ_PROP_SUBJECT"];
			columnPROJ_PROP_TITLE = base.Columns["PROJ_PROP_TITLE"];
			columnPROJ_VERSION = base.Columns["PROJ_VERSION"];
			columnPROJ_LAST_SAVED = base.Columns["PROJ_LAST_SAVED"];
			columnPROJ_CHECKOUTBY = base.Columns["PROJ_CHECKOUTBY"];
			columnPROJ_CHECKOUTDATE = base.Columns["PROJ_CHECKOUTDATE"];
			columnPROJ_CHECKEDOUT = base.Columns["PROJ_CHECKEDOUT"];
			columnWPROJ_LAST_PUB = base.Columns["WPROJ_LAST_PUB"];
			columnPROJ_TYPE = base.Columns["PROJ_TYPE"];
			columnPROJ_SUMMARY_TASK_UID = base.Columns["PROJ_SUMMARY_TASK_UID"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnWSTS_SERVER_UID = base.Columns["WSTS_SERVER_UID"];
			columnPROJ_TOTAL_DOC_COUNT = base.Columns["PROJ_TOTAL_DOC_COUNT"];
			columnPROJ_ACTIVE_ISSUE_COUNT = base.Columns["PROJ_ACTIVE_ISSUE_COUNT"];
			columnPROJ_ACTIVE_RISK_COUNT = base.Columns["PROJ_ACTIVE_RISK_COUNT"];
			columnPROJ_OPT_CURRENCY_DIGITS = base.Columns["PROJ_OPT_CURRENCY_DIGITS"];
			columnPROJ_OPT_CURRENCY_POSITION = base.Columns["PROJ_OPT_CURRENCY_POSITION"];
			columnPROJ_OPT_CURRENCY_SYMBOL = base.Columns["PROJ_OPT_CURRENCY_SYMBOL"];
			columnTASK_CONTACT = base.Columns["TASK_CONTACT"];
			columnTASK_COST_VAR = base.Columns["TASK_COST_VAR"];
			columnTASK_CPI = base.Columns["TASK_CPI"];
			columnTASK_CV = base.Columns["TASK_CV"];
			columnTaskCVP = base.Columns["TaskCVP"];
			columnTASK_FINISH_SLACK = base.Columns["TASK_FINISH_SLACK"];
			columnTASK_HYPERLINK_FRIENDLY_NAME = base.Columns["TASK_HYPERLINK_FRIENDLY_NAME"];
			columnTASK_HYPERLINK_ADDRESS = base.Columns["TASK_HYPERLINK_ADDRESS"];
			columnTASK_HYPERLINK_HREF = base.Columns["TASK_HYPERLINK_HREF"];
			columnTASK_NOTES = base.Columns["TASK_NOTES"];
			columnTASK_SPI = base.Columns["TASK_SPI"];
			columnTASK_SV = base.Columns["TASK_SV"];
			columnTaskSVP = base.Columns["TaskSVP"];
			columnTASK_TCPI = base.Columns["TASK_TCPI"];
			columnTASK_WORK_VAR = base.Columns["TASK_WORK_VAR"];
			columnENTERPRISE_PROJECT_TYPE_NAME = base.Columns["ENTERPRISE_PROJECT_TYPE_NAME"];
			columnSTAGE_NAME = base.Columns["STAGE_NAME"];
			columnPHASE_NAME = base.Columns["PHASE_NAME"];
			columnSTAGE_INFO = base.Columns["STAGE_INFO"];
			columnSTAGE_STATUS = base.Columns["STAGE_STATUS"];
			columnOPTIMIZER_DECISION = base.Columns["OPTIMIZER_DECISION"];
			columnPLANNER_DECISION = base.Columns["PLANNER_DECISION"];
			columnPLANNER_START_DATE = base.Columns["PLANNER_START_DATE"];
			columnPLANNER_END_DATE = base.Columns["PLANNER_END_DATE"];
			columnOPTIMIZER_DECISION_DATE = base.Columns["OPTIMIZER_DECISION_DATE"];
			columnPLANNER_DECISION_DATE = base.Columns["PLANNER_DECISION_DATE"];
			columnWORKFLOW_OWNER = base.Columns["WORKFLOW_OWNER"];
			columnWORKFLOW_INSTANCE_UID = base.Columns["WORKFLOW_INSTANCE_UID"];
			columnWORKFLOW_CREATED_DATE = base.Columns["WORKFLOW_CREATED_DATE"];
			columnWORKFLOW_ERROR = base.Columns["WORKFLOW_ERROR"];
			columnWORKFLOW_ERROR_RESPONSE_CODE = base.Columns["WORKFLOW_ERROR_RESPONSE_CODE"];
			columnSUBMITTED_DATE = base.Columns["SUBMITTED_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_PARENT_UID = new DataColumn("TASK_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PARENT_UID);
			columnWRES_UID = new DataColumn("WRES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWRES_UID);
			columnTASK_ACWP = new DataColumn("TASK_ACWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACWP);
			columnTASK_BCWP = new DataColumn("TASK_BCWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BCWP);
			columnTASK_BCWS = new DataColumn("TASK_BCWS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BCWS);
			columnTASK_BUDGET_WORK = new DataColumn("TASK_BUDGET_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_WORK);
			columnTASK_BUDGET_COST = new DataColumn("TASK_BUDGET_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_COST);
			columnTASK_DUR_VAR = new DataColumn("TASK_DUR_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_VAR);
			columnTASK_FINISH_VAR = new DataColumn("TASK_FINISH_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_VAR);
			columnTASK_OUTLINE_NUM = new DataColumn("TASK_OUTLINE_NUM", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_NUM);
			columnTASK_START_VAR = new DataColumn("TASK_START_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_VAR);
			columnTASK_IS_OVERALLOCATED = new DataColumn("TASK_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_OVERALLOCATED);
			columnTASK_OVT_WORK = new DataColumn("TASK_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_WORK);
			columnTASK_VAC = new DataColumn("TASK_VAC", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_VAC);
			columnTASK_REG_WORK = new DataColumn("TASK_REG_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REG_WORK);
			columnTASK_TOTAL_SLACK = new DataColumn("TASK_TOTAL_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_TOTAL_SLACK);
			columnTASK_ID = new DataColumn("TASK_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ID);
			columnTASK_HAS_LINKED_FIELDS = new DataColumn("TASK_HAS_LINKED_FIELDS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_HAS_LINKED_FIELDS);
			columnTASK_IS_MILESTONE = new DataColumn("TASK_IS_MILESTONE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MILESTONE);
			columnTASK_IS_CRITICAL = new DataColumn("TASK_IS_CRITICAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_CRITICAL);
			columnTASK_IS_SUMMARY = new DataColumn("TASK_IS_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUMMARY);
			columnTASK_IS_SUBPROJ = new DataColumn("TASK_IS_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUBPROJ);
			columnTASK_IS_MARKED = new DataColumn("TASK_IS_MARKED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MARKED);
			columnTASK_IGNORES_RES_CAL = new DataColumn("TASK_IGNORES_RES_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IGNORES_RES_CAL);
			columnTASK_IS_ROLLED_UP = new DataColumn("TASK_IS_ROLLED_UP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ROLLED_UP);
			columnTASK_IS_FROM_FINISH_SUBPROJ = new DataColumn("TASK_IS_FROM_FINISH_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_FROM_FINISH_SUBPROJ);
			columnTASK_BAR_IS_HIDDEN = new DataColumn("TASK_BAR_IS_HIDDEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_BAR_IS_HIDDEN);
			columnTASK_IS_RECURRING = new DataColumn("TASK_IS_RECURRING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_RECURRING);
			columnTASK_IS_RECURRING_SUMMARY = new DataColumn("TASK_IS_RECURRING_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_RECURRING_SUMMARY);
			columnTASK_IS_EXTERNAL = new DataColumn("TASK_IS_EXTERNAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_EXTERNAL);
			columnTASK_IS_EFFORT_DRIVEN = new DataColumn("TASK_IS_EFFORT_DRIVEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_EFFORT_DRIVEN);
			columnTASK_IS_COLLAPSED = new DataColumn("TASK_IS_COLLAPSED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_COLLAPSED);
			columnTASK_HAS_NOTES = new DataColumn("TASK_HAS_NOTES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_HAS_NOTES);
			columnTASK_IS_READONLY_SUBPROJ = new DataColumn("TASK_IS_READONLY_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_READONLY_SUBPROJ);
			columnTASK_LEVELING_CAN_SPLIT = new DataColumn("TASK_LEVELING_CAN_SPLIT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_CAN_SPLIT);
			columnTASK_LEVELING_ADJUSTS_ASSN = new DataColumn("TASK_LEVELING_ADJUSTS_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_ADJUSTS_ASSN);
			columnTASK_DUR_IS_EST = new DataColumn("TASK_DUR_IS_EST", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_IS_EST);
			columnTASK_EARLY_FINISH = new DataColumn("TASK_EARLY_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_EARLY_FINISH);
			columnTASK_LATE_START = new DataColumn("TASK_LATE_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_LATE_START);
			columnTASK_STOP_DATE = new DataColumn("TASK_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_STOP_DATE);
			columnTASK_RESUME_DATE = new DataColumn("TASK_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_RESUME_DATE);
			columnTASK_FREE_SLACK = new DataColumn("TASK_FREE_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FREE_SLACK);
			columnTASK_OUTLINE_LEVEL = new DataColumn("TASK_OUTLINE_LEVEL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_LEVEL);
			columnTASK_DUR = new DataColumn("TASK_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR);
			columnTASK_SCHED_DUR = new DataColumn("TASK_SCHED_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR);
			columnTASK_SCHED_DUR_FMT = new DataColumn("TASK_SCHED_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR_FMT);
			columnTASK_ACT_DUR = new DataColumn("TASK_ACT_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_DUR);
			columnTASK_REM_DUR = new DataColumn("TASK_REM_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_DUR);
			columnTASK_BASE_DUR = new DataColumn("TASK_BASE_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_BASE_DUR);
			columnTASK_BASE_DUR_FMT = new DataColumn("TASK_BASE_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_BASE_DUR_FMT);
			columnTASK_CONSTRAINT_TYPE = new DataColumn("TASK_CONSTRAINT_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_TYPE);
			columnTASK_LEVELING_DELAY = new DataColumn("TASK_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY);
			columnTASK_LEVELING_DELAY_FMT = new DataColumn("TASK_LEVELING_DELAY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY_FMT);
			columnTASK_START_DATE = new DataColumn("TASK_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_DATE);
			columnTASK_FINISH_DATE = new DataColumn("TASK_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_DATE);
			columnTASK_SCHED_START = new DataColumn("TASK_SCHED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_START);
			columnTASK_SCHED_FINISH = new DataColumn("TASK_SCHED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_FINISH);
			columnTASK_ACT_START = new DataColumn("TASK_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_START);
			columnTASK_ACT_FINISH = new DataColumn("TASK_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_FINISH);
			columnTASK_BASE_START = new DataColumn("TASK_BASE_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_BASE_START);
			columnTASK_BASE_FINISH = new DataColumn("TASK_BASE_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_BASE_FINISH);
			columnTASK_CONSTRAINT_DATE = new DataColumn("TASK_CONSTRAINT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_DATE);
			columnTASK_PRIORITY = new DataColumn("TASK_PRIORITY", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRIORITY);
			columnTASK_PCT_COMP = new DataColumn("TASK_PCT_COMP", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_PCT_COMP);
			columnTASK_PCT_WORK_COMP = new DataColumn("TASK_PCT_WORK_COMP", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_PCT_WORK_COMP);
			columnTASK_TYPE = new DataColumn("TASK_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_TYPE);
			columnTASK_FIXED_COST_ACCRUAL = new DataColumn("TASK_FIXED_COST_ACCRUAL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST_ACCRUAL);
			columnTASK_PRELEVELED_START = new DataColumn("TASK_PRELEVELED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRELEVELED_START);
			columnTASK_PRELEVELED_FINISH = new DataColumn("TASK_PRELEVELED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRELEVELED_FINISH);
			columnTASK_EARLY_START = new DataColumn("TASK_EARLY_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_EARLY_START);
			columnTASK_LATE_FINISH = new DataColumn("TASK_LATE_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_LATE_FINISH);
			columnTASK_CAL_UID = new DataColumn("TASK_CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_CAL_UID);
			columnTASK_DEADLINE = new DataColumn("TASK_DEADLINE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_DEADLINE);
			columnTASK_WORK = new DataColumn("TASK_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK);
			columnTASK_BASE_WORK = new DataColumn("TASK_BASE_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BASE_WORK);
			columnTASK_ACT_WORK = new DataColumn("TASK_ACT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_WORK);
			columnTASK_REM_WORK = new DataColumn("TASK_REM_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_WORK);
			columnTASK_COST = new DataColumn("TASK_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST);
			columnTASK_FIXED_COST = new DataColumn("TASK_FIXED_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST);
			columnTASK_ACT_COST = new DataColumn("TASK_ACT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_COST);
			columnTASK_REM_COST = new DataColumn("TASK_REM_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_COST);
			columnTASK_BASE_COST = new DataColumn("TASK_BASE_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BASE_COST);
			columnTASK_ACT_OVT_WORK = new DataColumn("TASK_ACT_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_WORK);
			columnTASK_REM_OVT_WORK = new DataColumn("TASK_REM_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_WORK);
			columnTASK_OVT_COST = new DataColumn("TASK_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_COST);
			columnTASK_ACT_OVT_COST = new DataColumn("TASK_ACT_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_COST);
			columnTASK_REM_OVT_COST = new DataColumn("TASK_REM_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_COST);
			columnTASK_WBS = new DataColumn("TASK_WBS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_WBS);
			columnTASK_WBS_RIGHTMOST_LEVEL = new DataColumn("TASK_WBS_RIGHTMOST_LEVEL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_WBS_RIGHTMOST_LEVEL);
			columnTASK_RTF_NOTES = new DataColumn("TASK_RTF_NOTES", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnTASK_RTF_NOTES);
			columnTASK_PHY_PCT_COMP = new DataColumn("TASK_PHY_PCT_COMP", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_PHY_PCT_COMP);
			columnTASK_EAC = new DataColumn("TASK_EAC", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_EAC);
			columnTASK_EVMETHOD = new DataColumn("TASK_EVMETHOD", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_EVMETHOD);
			columnTASK_START_OFFSET = new DataColumn("TASK_START_OFFSET", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_OFFSET);
			columnTASK_OPTINDX = new DataColumn("TASK_OPTINDX", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_OPTINDX);
			columnTASK_SUMMARY_PROGRESS_DATE = new DataColumn("TASK_SUMMARY_PROGRESS_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SUMMARY_PROGRESS_DATE);
			columnTASK_IS_NULL = new DataColumn("TASK_IS_NULL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_NULL);
			columnTASK_DELETED_IN_PROJ = new DataColumn("TASK_DELETED_IN_PROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_DELETED_IN_PROJ);
			columnTASK_COST_IS_VALID = new DataColumn("TASK_COST_IS_VALID", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST_IS_VALID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_IDENTIFIER = new DataColumn("PROJ_IDENTIFIER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_IDENTIFIER);
			columnPROJ_PROP_AUTHOR = new DataColumn("PROJ_PROP_AUTHOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_PROP_AUTHOR);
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
			columnPROJ_VERSION = new DataColumn("PROJ_VERSION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_VERSION);
			columnPROJ_LAST_SAVED = new DataColumn("PROJ_LAST_SAVED", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_LAST_SAVED);
			columnPROJ_CHECKOUTBY = new DataColumn("PROJ_CHECKOUTBY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_CHECKOUTBY);
			columnPROJ_CHECKOUTDATE = new DataColumn("PROJ_CHECKOUTDATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_CHECKOUTDATE);
			columnPROJ_CHECKEDOUT = new DataColumn("PROJ_CHECKEDOUT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_CHECKEDOUT);
			columnWPROJ_LAST_PUB = new DataColumn("WPROJ_LAST_PUB", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_LAST_PUB);
			columnPROJ_TYPE = new DataColumn("PROJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TYPE);
			columnPROJ_SUMMARY_TASK_UID = new DataColumn("PROJ_SUMMARY_TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_SUMMARY_TASK_UID);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnWSTS_SERVER_UID = new DataColumn("WSTS_SERVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSTS_SERVER_UID);
			columnPROJ_TOTAL_DOC_COUNT = new DataColumn("PROJ_TOTAL_DOC_COUNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TOTAL_DOC_COUNT);
			columnPROJ_ACTIVE_ISSUE_COUNT = new DataColumn("PROJ_ACTIVE_ISSUE_COUNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_ACTIVE_ISSUE_COUNT);
			columnPROJ_ACTIVE_RISK_COUNT = new DataColumn("PROJ_ACTIVE_RISK_COUNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_ACTIVE_RISK_COUNT);
			columnPROJ_OPT_CURRENCY_DIGITS = new DataColumn("PROJ_OPT_CURRENCY_DIGITS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_DIGITS);
			columnPROJ_OPT_CURRENCY_POSITION = new DataColumn("PROJ_OPT_CURRENCY_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_POSITION);
			columnPROJ_OPT_CURRENCY_SYMBOL = new DataColumn("PROJ_OPT_CURRENCY_SYMBOL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_SYMBOL);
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
			columnTASK_FINISH_SLACK = new DataColumn("TASK_FINISH_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_SLACK);
			columnTASK_HYPERLINK_FRIENDLY_NAME = new DataColumn("TASK_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_FRIENDLY_NAME);
			columnTASK_HYPERLINK_ADDRESS = new DataColumn("TASK_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_ADDRESS);
			columnTASK_HYPERLINK_HREF = new DataColumn("TASK_HYPERLINK_HREF", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_HREF);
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
			columnENTERPRISE_PROJECT_TYPE_NAME = new DataColumn("ENTERPRISE_PROJECT_TYPE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_NAME);
			columnSTAGE_NAME = new DataColumn("STAGE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_NAME);
			columnPHASE_NAME = new DataColumn("PHASE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPHASE_NAME);
			columnSTAGE_INFO = new DataColumn("STAGE_INFO", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_INFO);
			columnSTAGE_STATUS = new DataColumn("STAGE_STATUS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_STATUS);
			columnOPTIMIZER_DECISION = new DataColumn("OPTIMIZER_DECISION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnOPTIMIZER_DECISION);
			columnPLANNER_DECISION = new DataColumn("PLANNER_DECISION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPLANNER_DECISION);
			columnPLANNER_START_DATE = new DataColumn("PLANNER_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPLANNER_START_DATE);
			columnPLANNER_END_DATE = new DataColumn("PLANNER_END_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPLANNER_END_DATE);
			columnOPTIMIZER_DECISION_DATE = new DataColumn("OPTIMIZER_DECISION_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnOPTIMIZER_DECISION_DATE);
			columnPLANNER_DECISION_DATE = new DataColumn("PLANNER_DECISION_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPLANNER_DECISION_DATE);
			columnWORKFLOW_OWNER = new DataColumn("WORKFLOW_OWNER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_OWNER);
			columnWORKFLOW_INSTANCE_UID = new DataColumn("WORKFLOW_INSTANCE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_INSTANCE_UID);
			columnWORKFLOW_CREATED_DATE = new DataColumn("WORKFLOW_CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_CREATED_DATE);
			columnWORKFLOW_ERROR = new DataColumn("WORKFLOW_ERROR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ERROR);
			columnWORKFLOW_ERROR_RESPONSE_CODE = new DataColumn("WORKFLOW_ERROR_RESPONSE_CODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ERROR_RESPONSE_CODE);
			columnSUBMITTED_DATE = new DataColumn("SUBMITTED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSUBMITTED_DATE);
			base.Constraints.Add(new UniqueConstraint("DocumentKey1", new DataColumn[1] { columnPROJ_UID }, isPrimaryKey: true));
			columnTASK_UID.ReadOnly = true;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.Unique = true;
			columnTASK_PARENT_UID.ReadOnly = true;
			columnWRES_UID.ReadOnly = true;
			columnTASK_ACWP.ReadOnly = true;
			columnTASK_BCWP.ReadOnly = true;
			columnTASK_BCWS.ReadOnly = true;
			columnTASK_BUDGET_WORK.ReadOnly = true;
			columnTASK_BUDGET_COST.ReadOnly = true;
			columnTASK_DUR_VAR.ReadOnly = true;
			columnTASK_FINISH_VAR.ReadOnly = true;
			columnTASK_OUTLINE_NUM.ReadOnly = true;
			columnTASK_START_VAR.ReadOnly = true;
			columnTASK_IS_OVERALLOCATED.ReadOnly = true;
			columnTASK_OVT_WORK.ReadOnly = true;
			columnTASK_VAC.ReadOnly = true;
			columnTASK_REG_WORK.ReadOnly = true;
			columnTASK_TOTAL_SLACK.ReadOnly = true;
			columnTASK_ID.ReadOnly = true;
			columnTASK_HAS_LINKED_FIELDS.ReadOnly = true;
			columnTASK_IS_MILESTONE.ReadOnly = true;
			columnTASK_IS_CRITICAL.ReadOnly = true;
			columnTASK_IS_SUMMARY.ReadOnly = true;
			columnTASK_IS_SUBPROJ.ReadOnly = true;
			columnTASK_IS_MARKED.ReadOnly = true;
			columnTASK_IGNORES_RES_CAL.ReadOnly = true;
			columnTASK_IS_ROLLED_UP.ReadOnly = true;
			columnTASK_IS_FROM_FINISH_SUBPROJ.ReadOnly = true;
			columnTASK_BAR_IS_HIDDEN.ReadOnly = true;
			columnTASK_IS_RECURRING.ReadOnly = true;
			columnTASK_IS_RECURRING_SUMMARY.ReadOnly = true;
			columnTASK_IS_EXTERNAL.ReadOnly = true;
			columnTASK_IS_EFFORT_DRIVEN.ReadOnly = true;
			columnTASK_IS_COLLAPSED.ReadOnly = true;
			columnTASK_HAS_NOTES.ReadOnly = true;
			columnTASK_IS_READONLY_SUBPROJ.ReadOnly = true;
			columnTASK_LEVELING_CAN_SPLIT.ReadOnly = true;
			columnTASK_LEVELING_ADJUSTS_ASSN.ReadOnly = true;
			columnTASK_DUR_IS_EST.ReadOnly = true;
			columnTASK_EARLY_FINISH.ReadOnly = true;
			columnTASK_LATE_START.ReadOnly = true;
			columnTASK_STOP_DATE.ReadOnly = true;
			columnTASK_RESUME_DATE.ReadOnly = true;
			columnTASK_FREE_SLACK.ReadOnly = true;
			columnTASK_OUTLINE_LEVEL.ReadOnly = true;
			columnTASK_DUR.ReadOnly = true;
			columnTASK_SCHED_DUR.ReadOnly = true;
			columnTASK_SCHED_DUR_FMT.ReadOnly = true;
			columnTASK_ACT_DUR.ReadOnly = true;
			columnTASK_REM_DUR.ReadOnly = true;
			columnTASK_BASE_DUR.ReadOnly = true;
			columnTASK_BASE_DUR_FMT.ReadOnly = true;
			columnTASK_CONSTRAINT_TYPE.ReadOnly = true;
			columnTASK_LEVELING_DELAY.ReadOnly = true;
			columnTASK_LEVELING_DELAY_FMT.ReadOnly = true;
			columnTASK_START_DATE.ReadOnly = true;
			columnTASK_FINISH_DATE.ReadOnly = true;
			columnTASK_SCHED_START.ReadOnly = true;
			columnTASK_SCHED_FINISH.ReadOnly = true;
			columnTASK_ACT_START.ReadOnly = true;
			columnTASK_ACT_FINISH.ReadOnly = true;
			columnTASK_BASE_START.ReadOnly = true;
			columnTASK_BASE_FINISH.ReadOnly = true;
			columnTASK_CONSTRAINT_DATE.ReadOnly = true;
			columnTASK_PRIORITY.ReadOnly = true;
			columnTASK_PCT_COMP.ReadOnly = true;
			columnTASK_PCT_WORK_COMP.ReadOnly = true;
			columnTASK_TYPE.ReadOnly = true;
			columnTASK_FIXED_COST_ACCRUAL.ReadOnly = true;
			columnTASK_PRELEVELED_START.ReadOnly = true;
			columnTASK_PRELEVELED_FINISH.ReadOnly = true;
			columnTASK_EARLY_START.ReadOnly = true;
			columnTASK_LATE_FINISH.ReadOnly = true;
			columnTASK_CAL_UID.ReadOnly = true;
			columnTASK_DEADLINE.ReadOnly = true;
			columnTASK_WORK.ReadOnly = true;
			columnTASK_BASE_WORK.ReadOnly = true;
			columnTASK_ACT_WORK.ReadOnly = true;
			columnTASK_REM_WORK.ReadOnly = true;
			columnTASK_COST.ReadOnly = true;
			columnTASK_FIXED_COST.ReadOnly = true;
			columnTASK_ACT_COST.ReadOnly = true;
			columnTASK_REM_COST.ReadOnly = true;
			columnTASK_BASE_COST.ReadOnly = true;
			columnTASK_ACT_OVT_WORK.ReadOnly = true;
			columnTASK_REM_OVT_WORK.ReadOnly = true;
			columnTASK_OVT_COST.ReadOnly = true;
			columnTASK_ACT_OVT_COST.ReadOnly = true;
			columnTASK_REM_OVT_COST.ReadOnly = true;
			columnTASK_WBS.ReadOnly = true;
			columnTASK_WBS_RIGHTMOST_LEVEL.ReadOnly = true;
			columnTASK_RTF_NOTES.ReadOnly = true;
			columnTASK_PHY_PCT_COMP.ReadOnly = true;
			columnTASK_EAC.ReadOnly = true;
			columnTASK_EVMETHOD.ReadOnly = true;
			columnTASK_START_OFFSET.ReadOnly = true;
			columnTASK_OPTINDX.ReadOnly = true;
			columnTASK_SUMMARY_PROGRESS_DATE.ReadOnly = true;
			columnTASK_IS_NULL.ReadOnly = true;
			columnTASK_DELETED_IN_PROJ.ReadOnly = true;
			columnTASK_COST_IS_VALID.ReadOnly = true;
			columnRES_NAME.ReadOnly = true;
			columnPROJ_NAME.ReadOnly = true;
			columnPROJ_IDENTIFIER.ReadOnly = true;
			columnPROJ_PROP_AUTHOR.ReadOnly = true;
			columnPROJ_PROP_CATEGORY.ReadOnly = true;
			columnPROJ_PROP_COMPANY.ReadOnly = true;
			columnPROJ_PROP_KEYWORDS.ReadOnly = true;
			columnPROJ_PROP_MANAGER.ReadOnly = true;
			columnPROJ_PROP_SUBJECT.ReadOnly = true;
			columnPROJ_PROP_TITLE.ReadOnly = true;
			columnPROJ_VERSION.ReadOnly = true;
			columnPROJ_LAST_SAVED.ReadOnly = true;
			columnPROJ_CHECKOUTBY.ReadOnly = true;
			columnPROJ_CHECKOUTDATE.ReadOnly = true;
			columnPROJ_CHECKEDOUT.ReadOnly = true;
			columnWPROJ_LAST_PUB.ReadOnly = true;
			columnPROJ_TYPE.ReadOnly = true;
			columnPROJ_SUMMARY_TASK_UID.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnWSTS_SERVER_UID.ReadOnly = true;
			columnPROJ_TOTAL_DOC_COUNT.ReadOnly = true;
			columnPROJ_ACTIVE_ISSUE_COUNT.ReadOnly = true;
			columnPROJ_ACTIVE_RISK_COUNT.ReadOnly = true;
			columnPROJ_OPT_CURRENCY_DIGITS.ReadOnly = true;
			columnPROJ_OPT_CURRENCY_POSITION.ReadOnly = true;
			columnPROJ_OPT_CURRENCY_SYMBOL.ReadOnly = true;
			columnTASK_CONTACT.ReadOnly = true;
			columnTASK_COST_VAR.ReadOnly = true;
			columnTASK_CPI.ReadOnly = true;
			columnTASK_CV.ReadOnly = true;
			columnTaskCVP.ReadOnly = true;
			columnTASK_FINISH_SLACK.ReadOnly = true;
			columnTASK_HYPERLINK_FRIENDLY_NAME.ReadOnly = true;
			columnTASK_HYPERLINK_ADDRESS.ReadOnly = true;
			columnTASK_HYPERLINK_HREF.ReadOnly = true;
			columnTASK_NOTES.ReadOnly = true;
			columnTASK_SPI.ReadOnly = true;
			columnTASK_SV.ReadOnly = true;
			columnTaskSVP.ReadOnly = true;
			columnTASK_TCPI.ReadOnly = true;
			columnTASK_WORK_VAR.ReadOnly = true;
			columnENTERPRISE_PROJECT_TYPE_NAME.ReadOnly = true;
			columnSTAGE_NAME.ReadOnly = true;
			columnPHASE_NAME.ReadOnly = true;
			columnSTAGE_INFO.ReadOnly = true;
			columnSTAGE_STATUS.ReadOnly = true;
			columnOPTIMIZER_DECISION.ReadOnly = true;
			columnPLANNER_DECISION.ReadOnly = true;
			columnPLANNER_START_DATE.ReadOnly = true;
			columnPLANNER_END_DATE.ReadOnly = true;
			columnOPTIMIZER_DECISION_DATE.ReadOnly = true;
			columnPLANNER_DECISION_DATE.ReadOnly = true;
			columnWORKFLOW_OWNER.ReadOnly = true;
			columnWORKFLOW_INSTANCE_UID.ReadOnly = true;
			columnWORKFLOW_CREATED_DATE.ReadOnly = true;
			columnWORKFLOW_ERROR.ReadOnly = true;
			columnWORKFLOW_ERROR_RESPONSE_CODE.ReadOnly = true;
			columnSUBMITTED_DATE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummariesRow NewProjectSummariesRow()
		{
			return (ProjectSummariesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectSummariesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectSummariesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectSummariesRowChanged != null)
			{
				this.ProjectSummariesRowChanged(this, new ProjectSummariesRowChangeEvent((ProjectSummariesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectSummariesRowChanging != null)
			{
				this.ProjectSummariesRowChanging(this, new ProjectSummariesRowChangeEvent((ProjectSummariesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectSummariesRowDeleted != null)
			{
				this.ProjectSummariesRowDeleted(this, new ProjectSummariesRowChangeEvent((ProjectSummariesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectSummariesRowDeleting != null)
			{
				this.ProjectSummariesRowDeleting(this, new ProjectSummariesRowChangeEvent((ProjectSummariesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectSummariesRow(ProjectSummariesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectCenterDataSet projectCenterDataSet = new ProjectCenterDataSet();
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
			xmlSchemaAttribute.FixedValue = projectCenterDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectSummariesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectCenterDataSet.GetSchemaSerializable();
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
	public class ProjectSummaryCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnINDICATOR_VALUE;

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
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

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
		public DataColumn DATE_VALUEColumn => columnDATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn INDICATOR_VALUEColumn => columnINDICATOR_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummaryCustomFieldsRow this[int index] => (ProjectSummaryCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectSummaryCustomFieldsRowChangeEventHandler ProjectSummaryCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectSummaryCustomFieldsRowChangeEventHandler ProjectSummaryCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectSummaryCustomFieldsRowChangeEventHandler ProjectSummaryCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectSummaryCustomFieldsRowChangeEventHandler ProjectSummaryCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummaryCustomFieldsDataTable()
		{
			base.TableName = "ProjectSummaryCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectSummaryCustomFieldsDataTable(DataTable table)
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
		protected ProjectSummaryCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectSummaryCustomFieldsRow(ProjectSummaryCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummaryCustomFieldsRow AddProjectSummaryCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid MD_PROP_UID, int MD_PROP_ID, string MD_PROP_NAME, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, DateTime DATE_VALUE, Guid CODE_VALUE, string TEXT_VALUE, int INDICATOR_VALUE)
		{
			ProjectSummaryCustomFieldsRow projectSummaryCustomFieldsRow = (ProjectSummaryCustomFieldsRow)NewRow();
			object[] itemArray = new object[14]
			{
				CUSTOM_FIELD_UID, PROJ_UID, MD_PROP_UID, MD_PROP_ID, MD_PROP_NAME, FIELD_TYPE_ENUM, FLAG_VALUE, DUR_VALUE, NUM_VALUE, DUR_FMT,
				DATE_VALUE, CODE_VALUE, TEXT_VALUE, INDICATOR_VALUE
			};
			projectSummaryCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(projectSummaryCustomFieldsRow);
			return projectSummaryCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummaryCustomFieldsRow FindByCUSTOM_FIELD_UID(Guid CUSTOM_FIELD_UID)
		{
			return (ProjectSummaryCustomFieldsRow)base.Rows.Find(new object[1] { CUSTOM_FIELD_UID });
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
			ProjectSummaryCustomFieldsDataTable projectSummaryCustomFieldsDataTable = (ProjectSummaryCustomFieldsDataTable)base.Clone();
			projectSummaryCustomFieldsDataTable.InitVars();
			return projectSummaryCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectSummaryCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnDATE_VALUE = new DataColumn("DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDATE_VALUE);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			base.Constraints.Add(new UniqueConstraint("DocumentKey11", new DataColumn[1] { columnCUSTOM_FIELD_UID }, isPrimaryKey: true));
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnMD_PROP_ID.ReadOnly = true;
			columnMD_PROP_NAME.ReadOnly = true;
			columnFIELD_TYPE_ENUM.ReadOnly = true;
			columnFLAG_VALUE.ReadOnly = true;
			columnDUR_VALUE.ReadOnly = true;
			columnNUM_VALUE.ReadOnly = true;
			columnDUR_FMT.ReadOnly = true;
			columnDATE_VALUE.ReadOnly = true;
			columnCODE_VALUE.ReadOnly = true;
			columnTEXT_VALUE.ReadOnly = true;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummaryCustomFieldsRow NewProjectSummaryCustomFieldsRow()
		{
			return (ProjectSummaryCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectSummaryCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectSummaryCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectSummaryCustomFieldsRowChanged != null)
			{
				this.ProjectSummaryCustomFieldsRowChanged(this, new ProjectSummaryCustomFieldsRowChangeEvent((ProjectSummaryCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectSummaryCustomFieldsRowChanging != null)
			{
				this.ProjectSummaryCustomFieldsRowChanging(this, new ProjectSummaryCustomFieldsRowChangeEvent((ProjectSummaryCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectSummaryCustomFieldsRowDeleted != null)
			{
				this.ProjectSummaryCustomFieldsRowDeleted(this, new ProjectSummaryCustomFieldsRowChangeEvent((ProjectSummaryCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectSummaryCustomFieldsRowDeleting != null)
			{
				this.ProjectSummaryCustomFieldsRowDeleting(this, new ProjectSummaryCustomFieldsRowChangeEvent((ProjectSummaryCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectSummaryCustomFieldsRow(ProjectSummaryCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectCenterDataSet projectCenterDataSet = new ProjectCenterDataSet();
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
			xmlSchemaAttribute.FixedValue = projectCenterDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectSummaryCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectCenterDataSet.GetSchemaSerializable();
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
	public class InstrumentationDataTable : DataTable, IEnumerable
	{
		private DataColumn columnDURATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DURATIONColumn => columnDURATION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InstrumentationRow this[int index] => (InstrumentationRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event InstrumentationRowChangeEventHandler InstrumentationRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event InstrumentationRowChangeEventHandler InstrumentationRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event InstrumentationRowChangeEventHandler InstrumentationRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event InstrumentationRowChangeEventHandler InstrumentationRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InstrumentationDataTable()
		{
			base.TableName = "Instrumentation";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal InstrumentationDataTable(DataTable table)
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
		protected InstrumentationDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddInstrumentationRow(InstrumentationRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InstrumentationRow AddInstrumentationRow(int DURATION)
		{
			InstrumentationRow instrumentationRow = (InstrumentationRow)NewRow();
			object[] itemArray = new object[1] { DURATION };
			instrumentationRow.ItemArray = itemArray;
			base.Rows.Add(instrumentationRow);
			return instrumentationRow;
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
			InstrumentationDataTable instrumentationDataTable = (InstrumentationDataTable)base.Clone();
			instrumentationDataTable.InitVars();
			return instrumentationDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new InstrumentationDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnDURATION = base.Columns["DURATION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnDURATION = new DataColumn("DURATION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDURATION);
			columnDURATION.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InstrumentationRow NewInstrumentationRow()
		{
			return (InstrumentationRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new InstrumentationRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(InstrumentationRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.InstrumentationRowChanged != null)
			{
				this.InstrumentationRowChanged(this, new InstrumentationRowChangeEvent((InstrumentationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.InstrumentationRowChanging != null)
			{
				this.InstrumentationRowChanging(this, new InstrumentationRowChangeEvent((InstrumentationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.InstrumentationRowDeleted != null)
			{
				this.InstrumentationRowDeleted(this, new InstrumentationRowChangeEvent((InstrumentationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.InstrumentationRowDeleting != null)
			{
				this.InstrumentationRowDeleting(this, new InstrumentationRowChangeEvent((InstrumentationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveInstrumentationRow(InstrumentationRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectCenterDataSet projectCenterDataSet = new ProjectCenterDataSet();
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
			xmlSchemaAttribute.FixedValue = projectCenterDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "InstrumentationDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectCenterDataSet.GetSchemaSerializable();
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

	public class ProjectSummariesRow : DataRow
	{
		private ProjectSummariesDataTable tableProjectSummaries;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectSummaries.TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_UID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableProjectSummaries.PROJ_UIDColumn];
			}
			set
			{
				base[tableProjectSummaries.PROJ_UIDColumn] = value;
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
					return (Guid)base[tableProjectSummaries.TASK_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PARENT_UID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_PARENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WRES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectSummaries.WRES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_UID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.WRES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_ACWP
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACWP' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_ACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_BCWP
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BCWP' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_BCWS
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BCWS' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BCWSColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BUDGET_WORKColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BUDGET_COSTColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_DUR_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_VAR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_DUR_VARColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_FINISH_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_VAR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_FINISH_VARColumn] = value;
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
					return (string)base[tableProjectSummaries.TASK_OUTLINE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_NUM' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_OUTLINE_NUMColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_START_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_VAR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_START_VARColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_OVERALLOCATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_OVERALLOCATED' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_OVERALLOCATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_OVT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_VAC
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_VAC' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_VACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_REG_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REG_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_REG_WORKColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_TOTAL_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TOTAL_SLACK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_TOTAL_SLACKColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IDColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_HAS_LINKED_FIELDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HAS_LINKED_FIELDS' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_HAS_LINKED_FIELDSColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_MILESTONEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MILESTONE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_MILESTONEColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_CRITICALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_CRITICAL' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_CRITICALColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_SUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_SUMMARY' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_SUMMARYColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_SUBPROJ' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_SUBPROJColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_MARKEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MARKED' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_MARKEDColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IGNORES_RES_CALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IGNORES_RES_CAL' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IGNORES_RES_CALColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_ROLLED_UPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_ROLLED_UP' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_ROLLED_UPColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_FROM_FINISH_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_FROM_FINISH_SUBPROJ' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_FROM_FINISH_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_BAR_IS_HIDDEN
		{
			get
			{
				try
				{
					return (bool)base[tableProjectSummaries.TASK_BAR_IS_HIDDENColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BAR_IS_HIDDEN' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BAR_IS_HIDDENColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_RECURRINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_RECURRING' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_RECURRINGColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_RECURRING_SUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_RECURRING_SUMMARY' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_RECURRING_SUMMARYColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_EXTERNALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_EXTERNAL' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_EXTERNALColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_EFFORT_DRIVENColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_EFFORT_DRIVEN' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_EFFORT_DRIVENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_COLLAPSED
		{
			get
			{
				try
				{
					return (bool)base[tableProjectSummaries.TASK_IS_COLLAPSEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_COLLAPSED' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_COLLAPSEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_HAS_NOTES
		{
			get
			{
				try
				{
					return (bool)base[tableProjectSummaries.TASK_HAS_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HAS_NOTES' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_HAS_NOTESColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_READONLY_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_READONLY_SUBPROJ' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_READONLY_SUBPROJColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_LEVELING_CAN_SPLITColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_CAN_SPLIT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_LEVELING_CAN_SPLITColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_LEVELING_ADJUSTS_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_ADJUSTS_ASSN' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_LEVELING_ADJUSTS_ASSNColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_DUR_IS_ESTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_IS_EST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_DUR_IS_ESTColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_EARLY_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EARLY_FINISH' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_EARLY_FINISHColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_LATE_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LATE_START' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_LATE_STARTColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_STOP_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_STOP_DATEColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_RESUME_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_RESUME_DATEColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_FREE_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FREE_SLACK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_FREE_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_OUTLINE_LEVEL
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_OUTLINE_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_LEVEL' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_OUTLINE_LEVELColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_DURColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_SCHED_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_SCHED_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_SCHED_DUR_FMT
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_SCHED_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR_FMT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_SCHED_DUR_FMTColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_ACT_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_DUR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_ACT_DURColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_REM_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_DUR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_REM_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_BASE_DUR
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.TASK_BASE_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BASE_DUR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BASE_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_BASE_DUR_FMT
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_BASE_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BASE_DUR_FMT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BASE_DUR_FMTColumn] = value;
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
					return (short)base[tableProjectSummaries.TASK_CONSTRAINT_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_TYPE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_CONSTRAINT_TYPEColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_LEVELING_DELAYColumn] = value;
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
					return (short)base[tableProjectSummaries.TASK_LEVELING_DELAY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY_FMT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_LEVELING_DELAY_FMTColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_START_DATEColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_FINISH_DATEColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_SCHED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_START' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_SCHED_STARTColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_SCHED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_FINISH' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_SCHED_FINISHColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_START' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_ACT_STARTColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_FINISH' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_ACT_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_BASE_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectSummaries.TASK_BASE_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BASE_START' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BASE_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_BASE_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectSummaries.TASK_BASE_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BASE_FINISH' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BASE_FINISHColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_CONSTRAINT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_CONSTRAINT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_PRIORITY
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRIORITY' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_PCT_COMP
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_COMP' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_PCT_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_PCT_WORK_COMP
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_PCT_WORK_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_WORK_COMP' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_PCT_WORK_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_TYPE
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TYPE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_TYPEColumn] = value;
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
					return (short)base[tableProjectSummaries.TASK_FIXED_COST_ACCRUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST_ACCRUAL' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_FIXED_COST_ACCRUALColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_PRELEVELED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRELEVELED_START' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_PRELEVELED_STARTColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_PRELEVELED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRELEVELED_FINISH' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_PRELEVELED_FINISHColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_EARLY_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EARLY_START' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_EARLY_STARTColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_LATE_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LATE_FINISH' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_LATE_FINISHColumn] = value;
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
					return (Guid)base[tableProjectSummaries.TASK_CAL_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CAL_UID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_CAL_UIDColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.TASK_DEADLINEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DEADLINE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_DEADLINEColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_BASE_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_BASE_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BASE_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BASE_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_ACT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_REM_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_REM_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_FIXED_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_FIXED_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_FIXED_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_ACT_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_ACT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_REM_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_REM_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_BASE_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_BASE_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BASE_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_BASE_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_ACT_OVT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_ACT_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_REM_OVT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_WORK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_REM_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_OVT_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_ACT_OVT_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_ACT_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_REM_OVT_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_COST' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_REM_OVT_COSTColumn] = value;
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
					return (string)base[tableProjectSummaries.TASK_WBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WBS' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_WBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_WBS_RIGHTMOST_LEVEL
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.TASK_WBS_RIGHTMOST_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WBS_RIGHTMOST_LEVEL' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_WBS_RIGHTMOST_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] TASK_RTF_NOTES
		{
			get
			{
				try
				{
					return (byte[])base[tableProjectSummaries.TASK_RTF_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_RTF_NOTES' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_RTF_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_PHY_PCT_COMP
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_PHY_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PHY_PCT_COMP' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_PHY_PCT_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_EAC
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_EACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EAC' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_EACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_EVMETHOD
		{
			get
			{
				try
				{
					return (short)base[tableProjectSummaries.TASK_EVMETHODColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EVMETHOD' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_EVMETHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_START_OFFSET
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.TASK_START_OFFSETColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_OFFSET' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_START_OFFSETColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_OPTINDX
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectSummaries.TASK_OPTINDXColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OPTINDX' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_OPTINDXColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_SUMMARY_PROGRESS_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectSummaries.TASK_SUMMARY_PROGRESS_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SUMMARY_PROGRESS_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_SUMMARY_PROGRESS_DATEColumn] = value;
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
					return (bool)base[tableProjectSummaries.TASK_IS_NULLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_NULL' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_IS_NULLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_DELETED_IN_PROJ
		{
			get
			{
				try
				{
					return (bool)base[tableProjectSummaries.TASK_DELETED_IN_PROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DELETED_IN_PROJ' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_DELETED_IN_PROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_COST_IS_VALID
		{
			get
			{
				try
				{
					return (bool)base[tableProjectSummaries.TASK_COST_IS_VALIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST_IS_VALID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_COST_IS_VALIDColumn] = value;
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
					return (string)base[tableProjectSummaries.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.RES_NAMEColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_IDENTIFIER
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.PROJ_IDENTIFIERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_IDENTIFIER' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_IDENTIFIERColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_PROP_AUTHORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_AUTHOR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_PROP_AUTHORColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_PROP_CATEGORYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_CATEGORY' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_PROP_CATEGORYColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_PROP_COMPANYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_COMPANY' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_PROP_COMPANYColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_PROP_KEYWORDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_KEYWORDS' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_PROP_KEYWORDSColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_PROP_MANAGERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_MANAGER' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_PROP_MANAGERColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_PROP_SUBJECTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_SUBJECT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_PROP_SUBJECTColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_PROP_TITLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_PROP_TITLE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_PROP_TITLEColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_VERSION' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_VERSIONColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.PROJ_LAST_SAVEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_LAST_SAVED' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_LAST_SAVEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_CHECKOUTBY
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.PROJ_CHECKOUTBYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_CHECKOUTBY' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_CHECKOUTBYColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.PROJ_CHECKOUTDATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_CHECKOUTDATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_CHECKOUTDATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_CHECKEDOUT
		{
			get
			{
				try
				{
					return (bool)base[tableProjectSummaries.PROJ_CHECKEDOUTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_CHECKEDOUT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_CHECKEDOUTColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.WPROJ_LAST_PUBColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_LAST_PUB' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.WPROJ_LAST_PUBColumn] = value;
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
					return (int)base[tableProjectSummaries.PROJ_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_TYPE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_SUMMARY_TASK_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectSummaries.PROJ_SUMMARY_TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_SUMMARY_TASK_UID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_SUMMARY_TASK_UIDColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.MOD_DATEColumn] = value;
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
					return (Guid)base[tableProjectSummaries.WSTS_SERVER_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSTS_SERVER_UID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.WSTS_SERVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_TOTAL_DOC_COUNT
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.PROJ_TOTAL_DOC_COUNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_TOTAL_DOC_COUNT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_TOTAL_DOC_COUNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_ACTIVE_ISSUE_COUNT
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.PROJ_ACTIVE_ISSUE_COUNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_ACTIVE_ISSUE_COUNT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_ACTIVE_ISSUE_COUNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_ACTIVE_RISK_COUNT
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.PROJ_ACTIVE_RISK_COUNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_ACTIVE_RISK_COUNT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_ACTIVE_RISK_COUNTColumn] = value;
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
					return (int)base[tableProjectSummaries.PROJ_OPT_CURRENCY_DIGITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_DIGITS' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_OPT_CURRENCY_DIGITSColumn] = value;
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
					return (int)base[tableProjectSummaries.PROJ_OPT_CURRENCY_POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_POSITION' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_OPT_CURRENCY_POSITIONColumn] = value;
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
					return (string)base[tableProjectSummaries.PROJ_OPT_CURRENCY_SYMBOLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_SYMBOL' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PROJ_OPT_CURRENCY_SYMBOLColumn] = value;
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
					return (string)base[tableProjectSummaries.TASK_CONTACTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONTACT' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_CONTACTColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST_VAR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_COST_VARColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_CPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CPI' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_CPIColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CV' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_CVColumn] = value;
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
					return (int)base[tableProjectSummaries.TaskCVPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCVP' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TaskCVPColumn] = value;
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
					return (int)base[tableProjectSummaries.TASK_FINISH_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_SLACK' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_FINISH_SLACKColumn] = value;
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
					return (string)base[tableProjectSummaries.TASK_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_FRIENDLY_NAME' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_HYPERLINK_FRIENDLY_NAMEColumn] = value;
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
					return (string)base[tableProjectSummaries.TASK_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_ADDRESS' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HYPERLINK_HREF
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.TASK_HYPERLINK_HREFColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_HREF' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_HYPERLINK_HREFColumn] = value;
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
					return (string)base[tableProjectSummaries.TASK_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NOTES' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_NOTESColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_SPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SPI' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_SPIColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SV' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_SVColumn] = value;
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
					return (int)base[tableProjectSummaries.TaskSVPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskSVP' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TaskSVPColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_TCPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TCPI' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_TCPIColumn] = value;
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
					return (double)base[tableProjectSummaries.TASK_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK_VAR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.TASK_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENTERPRISE_PROJECT_TYPE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.ENTERPRISE_PROJECT_TYPE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENTERPRISE_PROJECT_TYPE_NAME' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.ENTERPRISE_PROJECT_TYPE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.STAGE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_NAME' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.STAGE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PHASE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.PHASE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PHASE_NAME' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PHASE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_INFO
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.STAGE_INFOColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_INFO' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.STAGE_INFOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int STAGE_STATUS
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.STAGE_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_STATUS' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.STAGE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int OPTIMIZER_DECISION
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.OPTIMIZER_DECISIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OPTIMIZER_DECISION' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.OPTIMIZER_DECISIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PLANNER_DECISION
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.PLANNER_DECISIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PLANNER_DECISION' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PLANNER_DECISIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PLANNER_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectSummaries.PLANNER_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PLANNER_START_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PLANNER_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PLANNER_END_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectSummaries.PLANNER_END_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PLANNER_END_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PLANNER_END_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime OPTIMIZER_DECISION_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectSummaries.OPTIMIZER_DECISION_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OPTIMIZER_DECISION_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.OPTIMIZER_DECISION_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PLANNER_DECISION_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectSummaries.PLANNER_DECISION_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PLANNER_DECISION_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.PLANNER_DECISION_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WORKFLOW_OWNER
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.WORKFLOW_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_OWNER' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.WORKFLOW_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WORKFLOW_INSTANCE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectSummaries.WORKFLOW_INSTANCE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_INSTANCE_UID' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.WORKFLOW_INSTANCE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WORKFLOW_CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectSummaries.WORKFLOW_CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_CREATED_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.WORKFLOW_CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WORKFLOW_ERROR
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaries.WORKFLOW_ERRORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_ERROR' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.WORKFLOW_ERRORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WORKFLOW_ERROR_RESPONSE_CODE
		{
			get
			{
				try
				{
					return (int)base[tableProjectSummaries.WORKFLOW_ERROR_RESPONSE_CODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_ERROR_RESPONSE_CODE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.WORKFLOW_ERROR_RESPONSE_CODEColumn] = value;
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
					return (DateTime)base[tableProjectSummaries.SUBMITTED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SUBMITTED_DATE' in table 'ProjectSummaries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaries.SUBMITTED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectSummariesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectSummaries = (ProjectSummariesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_UIDNull()
		{
			return IsNull(tableProjectSummaries.TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_UIDNull()
		{
			base[tableProjectSummaries.TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PARENT_UIDNull()
		{
			return IsNull(tableProjectSummaries.TASK_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PARENT_UIDNull()
		{
			base[tableProjectSummaries.TASK_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_UIDNull()
		{
			return IsNull(tableProjectSummaries.WRES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_UIDNull()
		{
			base[tableProjectSummaries.WRES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACWPNull()
		{
			return IsNull(tableProjectSummaries.TASK_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACWPNull()
		{
			base[tableProjectSummaries.TASK_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BCWPNull()
		{
			return IsNull(tableProjectSummaries.TASK_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BCWPNull()
		{
			base[tableProjectSummaries.TASK_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BCWSNull()
		{
			return IsNull(tableProjectSummaries.TASK_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BCWSNull()
		{
			base[tableProjectSummaries.TASK_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_WORKNull()
		{
			base[tableProjectSummaries.TASK_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_COSTNull()
		{
			base[tableProjectSummaries.TASK_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_VARNull()
		{
			return IsNull(tableProjectSummaries.TASK_DUR_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_VARNull()
		{
			base[tableProjectSummaries.TASK_DUR_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_VARNull()
		{
			return IsNull(tableProjectSummaries.TASK_FINISH_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_VARNull()
		{
			base[tableProjectSummaries.TASK_FINISH_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_NUMNull()
		{
			return IsNull(tableProjectSummaries.TASK_OUTLINE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_NUMNull()
		{
			base[tableProjectSummaries.TASK_OUTLINE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_VARNull()
		{
			return IsNull(tableProjectSummaries.TASK_START_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_VARNull()
		{
			base[tableProjectSummaries.TASK_START_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_OVERALLOCATEDNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_OVERALLOCATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_OVERALLOCATEDNull()
		{
			base[tableProjectSummaries.TASK_IS_OVERALLOCATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_WORKNull()
		{
			base[tableProjectSummaries.TASK_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_VACNull()
		{
			return IsNull(tableProjectSummaries.TASK_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_VACNull()
		{
			base[tableProjectSummaries.TASK_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REG_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REG_WORKNull()
		{
			base[tableProjectSummaries.TASK_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TOTAL_SLACKNull()
		{
			return IsNull(tableProjectSummaries.TASK_TOTAL_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TOTAL_SLACKNull()
		{
			base[tableProjectSummaries.TASK_TOTAL_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IDNull()
		{
			return IsNull(tableProjectSummaries.TASK_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IDNull()
		{
			base[tableProjectSummaries.TASK_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HAS_LINKED_FIELDSNull()
		{
			return IsNull(tableProjectSummaries.TASK_HAS_LINKED_FIELDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HAS_LINKED_FIELDSNull()
		{
			base[tableProjectSummaries.TASK_HAS_LINKED_FIELDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MILESTONENull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_MILESTONEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MILESTONENull()
		{
			base[tableProjectSummaries.TASK_IS_MILESTONEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_CRITICALNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_CRITICALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_CRITICALNull()
		{
			base[tableProjectSummaries.TASK_IS_CRITICALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_SUMMARYNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_SUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_SUMMARYNull()
		{
			base[tableProjectSummaries.TASK_IS_SUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_SUBPROJNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_SUBPROJNull()
		{
			base[tableProjectSummaries.TASK_IS_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MARKEDNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_MARKEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MARKEDNull()
		{
			base[tableProjectSummaries.TASK_IS_MARKEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IGNORES_RES_CALNull()
		{
			return IsNull(tableProjectSummaries.TASK_IGNORES_RES_CALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IGNORES_RES_CALNull()
		{
			base[tableProjectSummaries.TASK_IGNORES_RES_CALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_ROLLED_UPNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_ROLLED_UPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_ROLLED_UPNull()
		{
			base[tableProjectSummaries.TASK_IS_ROLLED_UPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_FROM_FINISH_SUBPROJNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_FROM_FINISH_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_FROM_FINISH_SUBPROJNull()
		{
			base[tableProjectSummaries.TASK_IS_FROM_FINISH_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BAR_IS_HIDDENNull()
		{
			return IsNull(tableProjectSummaries.TASK_BAR_IS_HIDDENColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BAR_IS_HIDDENNull()
		{
			base[tableProjectSummaries.TASK_BAR_IS_HIDDENColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_RECURRINGNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_RECURRINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_RECURRINGNull()
		{
			base[tableProjectSummaries.TASK_IS_RECURRINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_RECURRING_SUMMARYNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_RECURRING_SUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_RECURRING_SUMMARYNull()
		{
			base[tableProjectSummaries.TASK_IS_RECURRING_SUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_EXTERNALNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_EXTERNALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_EXTERNALNull()
		{
			base[tableProjectSummaries.TASK_IS_EXTERNALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_EFFORT_DRIVENNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_EFFORT_DRIVENColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_EFFORT_DRIVENNull()
		{
			base[tableProjectSummaries.TASK_IS_EFFORT_DRIVENColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_COLLAPSEDNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_COLLAPSEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_COLLAPSEDNull()
		{
			base[tableProjectSummaries.TASK_IS_COLLAPSEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HAS_NOTESNull()
		{
			return IsNull(tableProjectSummaries.TASK_HAS_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HAS_NOTESNull()
		{
			base[tableProjectSummaries.TASK_HAS_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_READONLY_SUBPROJNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_READONLY_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_READONLY_SUBPROJNull()
		{
			base[tableProjectSummaries.TASK_IS_READONLY_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_CAN_SPLITNull()
		{
			return IsNull(tableProjectSummaries.TASK_LEVELING_CAN_SPLITColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_CAN_SPLITNull()
		{
			base[tableProjectSummaries.TASK_LEVELING_CAN_SPLITColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_ADJUSTS_ASSNNull()
		{
			return IsNull(tableProjectSummaries.TASK_LEVELING_ADJUSTS_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_ADJUSTS_ASSNNull()
		{
			base[tableProjectSummaries.TASK_LEVELING_ADJUSTS_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_IS_ESTNull()
		{
			return IsNull(tableProjectSummaries.TASK_DUR_IS_ESTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_IS_ESTNull()
		{
			base[tableProjectSummaries.TASK_DUR_IS_ESTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EARLY_FINISHNull()
		{
			return IsNull(tableProjectSummaries.TASK_EARLY_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EARLY_FINISHNull()
		{
			base[tableProjectSummaries.TASK_EARLY_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LATE_STARTNull()
		{
			return IsNull(tableProjectSummaries.TASK_LATE_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LATE_STARTNull()
		{
			base[tableProjectSummaries.TASK_LATE_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_STOP_DATENull()
		{
			return IsNull(tableProjectSummaries.TASK_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_STOP_DATENull()
		{
			base[tableProjectSummaries.TASK_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_RESUME_DATENull()
		{
			return IsNull(tableProjectSummaries.TASK_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_RESUME_DATENull()
		{
			base[tableProjectSummaries.TASK_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FREE_SLACKNull()
		{
			return IsNull(tableProjectSummaries.TASK_FREE_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FREE_SLACKNull()
		{
			base[tableProjectSummaries.TASK_FREE_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_LEVELNull()
		{
			return IsNull(tableProjectSummaries.TASK_OUTLINE_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_LEVELNull()
		{
			base[tableProjectSummaries.TASK_OUTLINE_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DURNull()
		{
			return IsNull(tableProjectSummaries.TASK_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DURNull()
		{
			base[tableProjectSummaries.TASK_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DURNull()
		{
			return IsNull(tableProjectSummaries.TASK_SCHED_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DURNull()
		{
			base[tableProjectSummaries.TASK_SCHED_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DUR_FMTNull()
		{
			return IsNull(tableProjectSummaries.TASK_SCHED_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DUR_FMTNull()
		{
			base[tableProjectSummaries.TASK_SCHED_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_DURNull()
		{
			return IsNull(tableProjectSummaries.TASK_ACT_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_DURNull()
		{
			base[tableProjectSummaries.TASK_ACT_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_DURNull()
		{
			return IsNull(tableProjectSummaries.TASK_REM_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_DURNull()
		{
			base[tableProjectSummaries.TASK_REM_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BASE_DURNull()
		{
			return IsNull(tableProjectSummaries.TASK_BASE_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BASE_DURNull()
		{
			base[tableProjectSummaries.TASK_BASE_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BASE_DUR_FMTNull()
		{
			return IsNull(tableProjectSummaries.TASK_BASE_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BASE_DUR_FMTNull()
		{
			base[tableProjectSummaries.TASK_BASE_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_TYPENull()
		{
			return IsNull(tableProjectSummaries.TASK_CONSTRAINT_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_TYPENull()
		{
			base[tableProjectSummaries.TASK_CONSTRAINT_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAYNull()
		{
			return IsNull(tableProjectSummaries.TASK_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAYNull()
		{
			base[tableProjectSummaries.TASK_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAY_FMTNull()
		{
			return IsNull(tableProjectSummaries.TASK_LEVELING_DELAY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAY_FMTNull()
		{
			base[tableProjectSummaries.TASK_LEVELING_DELAY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_DATENull()
		{
			return IsNull(tableProjectSummaries.TASK_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_DATENull()
		{
			base[tableProjectSummaries.TASK_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_DATENull()
		{
			return IsNull(tableProjectSummaries.TASK_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_DATENull()
		{
			base[tableProjectSummaries.TASK_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_STARTNull()
		{
			return IsNull(tableProjectSummaries.TASK_SCHED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_STARTNull()
		{
			base[tableProjectSummaries.TASK_SCHED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_FINISHNull()
		{
			return IsNull(tableProjectSummaries.TASK_SCHED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_FINISHNull()
		{
			base[tableProjectSummaries.TASK_SCHED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_STARTNull()
		{
			return IsNull(tableProjectSummaries.TASK_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_STARTNull()
		{
			base[tableProjectSummaries.TASK_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_FINISHNull()
		{
			return IsNull(tableProjectSummaries.TASK_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_FINISHNull()
		{
			base[tableProjectSummaries.TASK_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BASE_STARTNull()
		{
			return IsNull(tableProjectSummaries.TASK_BASE_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BASE_STARTNull()
		{
			base[tableProjectSummaries.TASK_BASE_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BASE_FINISHNull()
		{
			return IsNull(tableProjectSummaries.TASK_BASE_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BASE_FINISHNull()
		{
			base[tableProjectSummaries.TASK_BASE_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_DATENull()
		{
			return IsNull(tableProjectSummaries.TASK_CONSTRAINT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_DATENull()
		{
			base[tableProjectSummaries.TASK_CONSTRAINT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRIORITYNull()
		{
			return IsNull(tableProjectSummaries.TASK_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRIORITYNull()
		{
			base[tableProjectSummaries.TASK_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_COMPNull()
		{
			return IsNull(tableProjectSummaries.TASK_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_COMPNull()
		{
			base[tableProjectSummaries.TASK_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_WORK_COMPNull()
		{
			return IsNull(tableProjectSummaries.TASK_PCT_WORK_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_WORK_COMPNull()
		{
			base[tableProjectSummaries.TASK_PCT_WORK_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TYPENull()
		{
			return IsNull(tableProjectSummaries.TASK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TYPENull()
		{
			base[tableProjectSummaries.TASK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COST_ACCRUALNull()
		{
			return IsNull(tableProjectSummaries.TASK_FIXED_COST_ACCRUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COST_ACCRUALNull()
		{
			base[tableProjectSummaries.TASK_FIXED_COST_ACCRUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRELEVELED_STARTNull()
		{
			return IsNull(tableProjectSummaries.TASK_PRELEVELED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRELEVELED_STARTNull()
		{
			base[tableProjectSummaries.TASK_PRELEVELED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRELEVELED_FINISHNull()
		{
			return IsNull(tableProjectSummaries.TASK_PRELEVELED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRELEVELED_FINISHNull()
		{
			base[tableProjectSummaries.TASK_PRELEVELED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EARLY_STARTNull()
		{
			return IsNull(tableProjectSummaries.TASK_EARLY_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EARLY_STARTNull()
		{
			base[tableProjectSummaries.TASK_EARLY_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LATE_FINISHNull()
		{
			return IsNull(tableProjectSummaries.TASK_LATE_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LATE_FINISHNull()
		{
			base[tableProjectSummaries.TASK_LATE_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CAL_UIDNull()
		{
			return IsNull(tableProjectSummaries.TASK_CAL_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CAL_UIDNull()
		{
			base[tableProjectSummaries.TASK_CAL_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DEADLINENull()
		{
			return IsNull(tableProjectSummaries.TASK_DEADLINEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DEADLINENull()
		{
			base[tableProjectSummaries.TASK_DEADLINEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORKNull()
		{
			base[tableProjectSummaries.TASK_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BASE_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_BASE_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BASE_WORKNull()
		{
			base[tableProjectSummaries.TASK_BASE_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_WORKNull()
		{
			base[tableProjectSummaries.TASK_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_WORKNull()
		{
			base[tableProjectSummaries.TASK_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COSTNull()
		{
			base[tableProjectSummaries.TASK_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_FIXED_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COSTNull()
		{
			base[tableProjectSummaries.TASK_FIXED_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_COSTNull()
		{
			base[tableProjectSummaries.TASK_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_COSTNull()
		{
			base[tableProjectSummaries.TASK_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BASE_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_BASE_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BASE_COSTNull()
		{
			base[tableProjectSummaries.TASK_BASE_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_WORKNull()
		{
			base[tableProjectSummaries.TASK_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_WORKNull()
		{
			return IsNull(tableProjectSummaries.TASK_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_WORKNull()
		{
			base[tableProjectSummaries.TASK_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_COSTNull()
		{
			base[tableProjectSummaries.TASK_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_COSTNull()
		{
			base[tableProjectSummaries.TASK_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_COSTNull()
		{
			return IsNull(tableProjectSummaries.TASK_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_COSTNull()
		{
			base[tableProjectSummaries.TASK_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WBSNull()
		{
			return IsNull(tableProjectSummaries.TASK_WBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WBSNull()
		{
			base[tableProjectSummaries.TASK_WBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WBS_RIGHTMOST_LEVELNull()
		{
			return IsNull(tableProjectSummaries.TASK_WBS_RIGHTMOST_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WBS_RIGHTMOST_LEVELNull()
		{
			base[tableProjectSummaries.TASK_WBS_RIGHTMOST_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_RTF_NOTESNull()
		{
			return IsNull(tableProjectSummaries.TASK_RTF_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_RTF_NOTESNull()
		{
			base[tableProjectSummaries.TASK_RTF_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PHY_PCT_COMPNull()
		{
			return IsNull(tableProjectSummaries.TASK_PHY_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PHY_PCT_COMPNull()
		{
			base[tableProjectSummaries.TASK_PHY_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EACNull()
		{
			return IsNull(tableProjectSummaries.TASK_EACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EACNull()
		{
			base[tableProjectSummaries.TASK_EACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EVMETHODNull()
		{
			return IsNull(tableProjectSummaries.TASK_EVMETHODColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EVMETHODNull()
		{
			base[tableProjectSummaries.TASK_EVMETHODColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_OFFSETNull()
		{
			return IsNull(tableProjectSummaries.TASK_START_OFFSETColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_OFFSETNull()
		{
			base[tableProjectSummaries.TASK_START_OFFSETColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OPTINDXNull()
		{
			return IsNull(tableProjectSummaries.TASK_OPTINDXColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OPTINDXNull()
		{
			base[tableProjectSummaries.TASK_OPTINDXColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SUMMARY_PROGRESS_DATENull()
		{
			return IsNull(tableProjectSummaries.TASK_SUMMARY_PROGRESS_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SUMMARY_PROGRESS_DATENull()
		{
			base[tableProjectSummaries.TASK_SUMMARY_PROGRESS_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_NULLNull()
		{
			return IsNull(tableProjectSummaries.TASK_IS_NULLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_NULLNull()
		{
			base[tableProjectSummaries.TASK_IS_NULLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DELETED_IN_PROJNull()
		{
			return IsNull(tableProjectSummaries.TASK_DELETED_IN_PROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DELETED_IN_PROJNull()
		{
			base[tableProjectSummaries.TASK_DELETED_IN_PROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COST_IS_VALIDNull()
		{
			return IsNull(tableProjectSummaries.TASK_COST_IS_VALIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COST_IS_VALIDNull()
		{
			base[tableProjectSummaries.TASK_COST_IS_VALIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableProjectSummaries.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableProjectSummaries.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableProjectSummaries.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableProjectSummaries.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_IDENTIFIERNull()
		{
			return IsNull(tableProjectSummaries.PROJ_IDENTIFIERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_IDENTIFIERNull()
		{
			base[tableProjectSummaries.PROJ_IDENTIFIERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_AUTHORNull()
		{
			return IsNull(tableProjectSummaries.PROJ_PROP_AUTHORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_AUTHORNull()
		{
			base[tableProjectSummaries.PROJ_PROP_AUTHORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_CATEGORYNull()
		{
			return IsNull(tableProjectSummaries.PROJ_PROP_CATEGORYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_CATEGORYNull()
		{
			base[tableProjectSummaries.PROJ_PROP_CATEGORYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_COMPANYNull()
		{
			return IsNull(tableProjectSummaries.PROJ_PROP_COMPANYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_COMPANYNull()
		{
			base[tableProjectSummaries.PROJ_PROP_COMPANYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_KEYWORDSNull()
		{
			return IsNull(tableProjectSummaries.PROJ_PROP_KEYWORDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_KEYWORDSNull()
		{
			base[tableProjectSummaries.PROJ_PROP_KEYWORDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_MANAGERNull()
		{
			return IsNull(tableProjectSummaries.PROJ_PROP_MANAGERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_MANAGERNull()
		{
			base[tableProjectSummaries.PROJ_PROP_MANAGERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_SUBJECTNull()
		{
			return IsNull(tableProjectSummaries.PROJ_PROP_SUBJECTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_SUBJECTNull()
		{
			base[tableProjectSummaries.PROJ_PROP_SUBJECTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_PROP_TITLENull()
		{
			return IsNull(tableProjectSummaries.PROJ_PROP_TITLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_PROP_TITLENull()
		{
			base[tableProjectSummaries.PROJ_PROP_TITLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_VERSIONNull()
		{
			return IsNull(tableProjectSummaries.PROJ_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_VERSIONNull()
		{
			base[tableProjectSummaries.PROJ_VERSIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_LAST_SAVEDNull()
		{
			return IsNull(tableProjectSummaries.PROJ_LAST_SAVEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_LAST_SAVEDNull()
		{
			base[tableProjectSummaries.PROJ_LAST_SAVEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_CHECKOUTBYNull()
		{
			return IsNull(tableProjectSummaries.PROJ_CHECKOUTBYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_CHECKOUTBYNull()
		{
			base[tableProjectSummaries.PROJ_CHECKOUTBYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_CHECKOUTDATENull()
		{
			return IsNull(tableProjectSummaries.PROJ_CHECKOUTDATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_CHECKOUTDATENull()
		{
			base[tableProjectSummaries.PROJ_CHECKOUTDATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_CHECKEDOUTNull()
		{
			return IsNull(tableProjectSummaries.PROJ_CHECKEDOUTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_CHECKEDOUTNull()
		{
			base[tableProjectSummaries.PROJ_CHECKEDOUTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_LAST_PUBNull()
		{
			return IsNull(tableProjectSummaries.WPROJ_LAST_PUBColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_LAST_PUBNull()
		{
			base[tableProjectSummaries.WPROJ_LAST_PUBColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_TYPENull()
		{
			return IsNull(tableProjectSummaries.PROJ_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_TYPENull()
		{
			base[tableProjectSummaries.PROJ_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_SUMMARY_TASK_UIDNull()
		{
			return IsNull(tableProjectSummaries.PROJ_SUMMARY_TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_SUMMARY_TASK_UIDNull()
		{
			base[tableProjectSummaries.PROJ_SUMMARY_TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableProjectSummaries.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableProjectSummaries.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableProjectSummaries.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableProjectSummaries.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSTS_SERVER_UIDNull()
		{
			return IsNull(tableProjectSummaries.WSTS_SERVER_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSTS_SERVER_UIDNull()
		{
			base[tableProjectSummaries.WSTS_SERVER_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_TOTAL_DOC_COUNTNull()
		{
			return IsNull(tableProjectSummaries.PROJ_TOTAL_DOC_COUNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_TOTAL_DOC_COUNTNull()
		{
			base[tableProjectSummaries.PROJ_TOTAL_DOC_COUNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_ACTIVE_ISSUE_COUNTNull()
		{
			return IsNull(tableProjectSummaries.PROJ_ACTIVE_ISSUE_COUNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_ACTIVE_ISSUE_COUNTNull()
		{
			base[tableProjectSummaries.PROJ_ACTIVE_ISSUE_COUNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_ACTIVE_RISK_COUNTNull()
		{
			return IsNull(tableProjectSummaries.PROJ_ACTIVE_RISK_COUNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_ACTIVE_RISK_COUNTNull()
		{
			base[tableProjectSummaries.PROJ_ACTIVE_RISK_COUNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_DIGITSNull()
		{
			return IsNull(tableProjectSummaries.PROJ_OPT_CURRENCY_DIGITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_DIGITSNull()
		{
			base[tableProjectSummaries.PROJ_OPT_CURRENCY_DIGITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_POSITIONNull()
		{
			return IsNull(tableProjectSummaries.PROJ_OPT_CURRENCY_POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_POSITIONNull()
		{
			base[tableProjectSummaries.PROJ_OPT_CURRENCY_POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			return IsNull(tableProjectSummaries.PROJ_OPT_CURRENCY_SYMBOLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			base[tableProjectSummaries.PROJ_OPT_CURRENCY_SYMBOLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONTACTNull()
		{
			return IsNull(tableProjectSummaries.TASK_CONTACTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONTACTNull()
		{
			base[tableProjectSummaries.TASK_CONTACTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COST_VARNull()
		{
			return IsNull(tableProjectSummaries.TASK_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COST_VARNull()
		{
			base[tableProjectSummaries.TASK_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CPINull()
		{
			return IsNull(tableProjectSummaries.TASK_CPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CPINull()
		{
			base[tableProjectSummaries.TASK_CPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CVNull()
		{
			return IsNull(tableProjectSummaries.TASK_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CVNull()
		{
			base[tableProjectSummaries.TASK_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCVPNull()
		{
			return IsNull(tableProjectSummaries.TaskCVPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCVPNull()
		{
			base[tableProjectSummaries.TaskCVPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_SLACKNull()
		{
			return IsNull(tableProjectSummaries.TASK_FINISH_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_SLACKNull()
		{
			base[tableProjectSummaries.TASK_FINISH_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableProjectSummaries.TASK_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableProjectSummaries.TASK_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableProjectSummaries.TASK_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_ADDRESSNull()
		{
			base[tableProjectSummaries.TASK_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_HREFNull()
		{
			return IsNull(tableProjectSummaries.TASK_HYPERLINK_HREFColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_HREFNull()
		{
			base[tableProjectSummaries.TASK_HYPERLINK_HREFColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NOTESNull()
		{
			return IsNull(tableProjectSummaries.TASK_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NOTESNull()
		{
			base[tableProjectSummaries.TASK_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SPINull()
		{
			return IsNull(tableProjectSummaries.TASK_SPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SPINull()
		{
			base[tableProjectSummaries.TASK_SPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SVNull()
		{
			return IsNull(tableProjectSummaries.TASK_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SVNull()
		{
			base[tableProjectSummaries.TASK_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskSVPNull()
		{
			return IsNull(tableProjectSummaries.TaskSVPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskSVPNull()
		{
			base[tableProjectSummaries.TaskSVPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TCPINull()
		{
			return IsNull(tableProjectSummaries.TASK_TCPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TCPINull()
		{
			base[tableProjectSummaries.TASK_TCPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORK_VARNull()
		{
			return IsNull(tableProjectSummaries.TASK_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORK_VARNull()
		{
			base[tableProjectSummaries.TASK_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENTERPRISE_PROJECT_TYPE_NAMENull()
		{
			return IsNull(tableProjectSummaries.ENTERPRISE_PROJECT_TYPE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENTERPRISE_PROJECT_TYPE_NAMENull()
		{
			base[tableProjectSummaries.ENTERPRISE_PROJECT_TYPE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_NAMENull()
		{
			return IsNull(tableProjectSummaries.STAGE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_NAMENull()
		{
			base[tableProjectSummaries.STAGE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPHASE_NAMENull()
		{
			return IsNull(tableProjectSummaries.PHASE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPHASE_NAMENull()
		{
			base[tableProjectSummaries.PHASE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_INFONull()
		{
			return IsNull(tableProjectSummaries.STAGE_INFOColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_INFONull()
		{
			base[tableProjectSummaries.STAGE_INFOColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_STATUSNull()
		{
			return IsNull(tableProjectSummaries.STAGE_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_STATUSNull()
		{
			base[tableProjectSummaries.STAGE_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOPTIMIZER_DECISIONNull()
		{
			return IsNull(tableProjectSummaries.OPTIMIZER_DECISIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOPTIMIZER_DECISIONNull()
		{
			base[tableProjectSummaries.OPTIMIZER_DECISIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPLANNER_DECISIONNull()
		{
			return IsNull(tableProjectSummaries.PLANNER_DECISIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPLANNER_DECISIONNull()
		{
			base[tableProjectSummaries.PLANNER_DECISIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPLANNER_START_DATENull()
		{
			return IsNull(tableProjectSummaries.PLANNER_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPLANNER_START_DATENull()
		{
			base[tableProjectSummaries.PLANNER_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPLANNER_END_DATENull()
		{
			return IsNull(tableProjectSummaries.PLANNER_END_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPLANNER_END_DATENull()
		{
			base[tableProjectSummaries.PLANNER_END_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOPTIMIZER_DECISION_DATENull()
		{
			return IsNull(tableProjectSummaries.OPTIMIZER_DECISION_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOPTIMIZER_DECISION_DATENull()
		{
			base[tableProjectSummaries.OPTIMIZER_DECISION_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPLANNER_DECISION_DATENull()
		{
			return IsNull(tableProjectSummaries.PLANNER_DECISION_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPLANNER_DECISION_DATENull()
		{
			base[tableProjectSummaries.PLANNER_DECISION_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_OWNERNull()
		{
			return IsNull(tableProjectSummaries.WORKFLOW_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_OWNERNull()
		{
			base[tableProjectSummaries.WORKFLOW_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_INSTANCE_UIDNull()
		{
			return IsNull(tableProjectSummaries.WORKFLOW_INSTANCE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_INSTANCE_UIDNull()
		{
			base[tableProjectSummaries.WORKFLOW_INSTANCE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_CREATED_DATENull()
		{
			return IsNull(tableProjectSummaries.WORKFLOW_CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_CREATED_DATENull()
		{
			base[tableProjectSummaries.WORKFLOW_CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_ERRORNull()
		{
			return IsNull(tableProjectSummaries.WORKFLOW_ERRORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_ERRORNull()
		{
			base[tableProjectSummaries.WORKFLOW_ERRORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_ERROR_RESPONSE_CODENull()
		{
			return IsNull(tableProjectSummaries.WORKFLOW_ERROR_RESPONSE_CODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_ERROR_RESPONSE_CODENull()
		{
			base[tableProjectSummaries.WORKFLOW_ERROR_RESPONSE_CODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSUBMITTED_DATENull()
		{
			return IsNull(tableProjectSummaries.SUBMITTED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSUBMITTED_DATENull()
		{
			base[tableProjectSummaries.SUBMITTED_DATEColumn] = Convert.DBNull;
		}
	}

	public class ProjectSummaryCustomFieldsRow : DataRow
	{
		private ProjectSummaryCustomFieldsDataTable tableProjectSummaryCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableProjectSummaryCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableProjectSummaryCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableProjectSummaryCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableProjectSummaryCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableProjectSummaryCustomFields.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableProjectSummaryCustomFields.MD_PROP_UIDColumn] = value;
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
					return (int)base[tableProjectSummaryCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectSummaryCustomFields.MD_PROP_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_NAME' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.MD_PROP_NAMEColumn] = value;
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
					return (byte)base[tableProjectSummaryCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.FIELD_TYPE_ENUMColumn] = value;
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
					return (bool)base[tableProjectSummaryCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.FLAG_VALUEColumn] = value;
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
					return (int)base[tableProjectSummaryCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.DUR_VALUEColumn] = value;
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
					return (decimal)base[tableProjectSummaryCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.NUM_VALUEColumn] = value;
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
					return (byte)base[tableProjectSummaryCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.DUR_FMTColumn] = value;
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
					return (DateTime)base[tableProjectSummaryCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.DATE_VALUEColumn] = value;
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
					return (Guid)base[tableProjectSummaryCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.CODE_VALUEColumn] = value;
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
					return (string)base[tableProjectSummaryCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.TEXT_VALUEColumn] = value;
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
					return (int)base[tableProjectSummaryCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'ProjectSummaryCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectSummaryCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectSummaryCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectSummaryCustomFields = (ProjectSummaryCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableProjectSummaryCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableProjectSummaryCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_NAMENull()
		{
			return IsNull(tableProjectSummaryCustomFields.MD_PROP_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_NAMENull()
		{
			base[tableProjectSummaryCustomFields.MD_PROP_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableProjectSummaryCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableProjectSummaryCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableProjectSummaryCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableProjectSummaryCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableProjectSummaryCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableProjectSummaryCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableProjectSummaryCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableProjectSummaryCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableProjectSummaryCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableProjectSummaryCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableProjectSummaryCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableProjectSummaryCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableProjectSummaryCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableProjectSummaryCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableProjectSummaryCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableProjectSummaryCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableProjectSummaryCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableProjectSummaryCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class InstrumentationRow : DataRow
	{
		private InstrumentationDataTable tableInstrumentation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DURATION
		{
			get
			{
				try
				{
					return (int)base[tableInstrumentation.DURATIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DURATION' in table 'Instrumentation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableInstrumentation.DURATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal InstrumentationRow(DataRowBuilder rb)
			: base(rb)
		{
			tableInstrumentation = (InstrumentationDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDURATIONNull()
		{
			return IsNull(tableInstrumentation.DURATIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDURATIONNull()
		{
			base[tableInstrumentation.DURATIONColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectSummariesRowChangeEvent : EventArgs
	{
		private ProjectSummariesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummariesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummariesRowChangeEvent(ProjectSummariesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectSummaryCustomFieldsRowChangeEvent : EventArgs
	{
		private ProjectSummaryCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummaryCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectSummaryCustomFieldsRowChangeEvent(ProjectSummaryCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class InstrumentationRowChangeEvent : EventArgs
	{
		private InstrumentationRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InstrumentationRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InstrumentationRowChangeEvent(InstrumentationRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ProjectSummariesDataTable tableProjectSummaries;

	private ProjectSummaryCustomFieldsDataTable tableProjectSummaryCustomFields;

	private InstrumentationDataTable tableInstrumentation;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectSummariesDataTable ProjectSummaries => tableProjectSummaries;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectSummaryCustomFieldsDataTable ProjectSummaryCustomFields => tableProjectSummaryCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public InstrumentationDataTable Instrumentation => tableInstrumentation;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Instrumentation, "name", "msdata:ReadOnly", "nillable", "type");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectSummaryCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "INDICATOR_VALUE", "TEXT_VALUE", "DUR_FMT", "DATE_VALUE", "MD_PROP_UID", "MD_PROP_ID", "MD_PROP_NAME", "FIELD_TYPE_ENUM", "CODE_VALUE", "PROJ_UID", "DUR_VALUE", "FLAG_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectSummaries, "STAGE_STATUS", "TASK_COST", "TASK_OUTLINE_NUM", "TASK_WORK_VAR", "TASK_OVT_COST", "TASK_HYPERLINK_HREF", "TASK_FREE_SLACK", "PROJ_PROP_CATEGORY", "PLANNER_DECISION", "TASK_LEVELING_DELAY", "TASK_CONSTRAINT_TYPE", "WORKFLOW_CREATED_DATE", "TASK_ACT_OVT_WORK", "TASK_REM_COST", "TASK_CAL_UID", "TASK_BASE_START", "TASK_FINISH_VAR", "TASK_ACWP", "TASK_OPTINDX", "TASK_HYPERLINK_FRIENDLY_NAME", "PROJ_OPT_CURRENCY_POSITION", "TaskCVP", "PROJ_OPT_CURRENCY_SYMBOL", "ENTERPRISE_PROJECT_TYPE_NAME", "TASK_BASE_COST", "TASK_SCHED_START", "TASK_IS_RECURRING", "TASK_IS_FROM_FINISH_SUBPROJ", "TASK_START_DATE", "PROJ_PROP_SUBJECT", "TASK_COST_IS_VALID", "TASK_IS_OVERALLOCATED", "TASK_TYPE", "PROJ_SUMMARY_TASK_UID", "PROJ_UID", "PROJ_VERSION", "PROJ_PROP_KEYWORDS", "TASK_ACT_DUR", "TASK_CPI", "TASK_ACT_COST", "PROJ_CHECKOUTDATE", "TASK_DELETED_IN_PROJ", "TASK_LATE_START", "TASK_HAS_NOTES", "TASK_IS_CRITICAL", "PROJ_CHECKEDOUT", "TASK_SCHED_FINISH", "SUBMITTED_DATE", "TASK_IS_SUBPROJ", "STAGE_INFO", "TASK_OVT_WORK", "PROJ_IDENTIFIER", "TASK_IS_MILESTONE", "MOD_DATE", "TASK_BCWS", "TASK_SCHED_DUR_FMT", "TASK_PARENT_UID", "TASK_DUR_IS_EST", "TASK_NOTES", "TASK_FIXED_COST_ACCRUAL", "TASK_BUDGET_WORK", "TASK_REM_OVT_COST", "TASK_BAR_IS_HIDDEN", "TASK_IS_NULL", "TASK_REM_WORK", "TASK_SUMMARY_PROGRESS_DATE", "TASK_WBS_RIGHTMOST_LEVEL", "TASK_PRIORITY", "TASK_CONSTRAINT_DATE", "TASK_EARLY_FINISH", "TASK_BASE_DUR", "WORKFLOW_ERROR_RESPONSE_CODE", "PHASE_NAME", "TASK_ID", "TASK_IGNORES_RES_CAL", "TASK_SV", "TASK_STOP_DATE", "TASK_LATE_FINISH", "TASK_EAC", "TASK_BCWP", "TASK_ACT_WORK", "PROJ_PROP_TITLE", "TASK_PHY_PCT_COMP", "PROJ_CHECKOUTBY", "WSTS_SERVER_UID", "CREATED_DATE", "TASK_IS_SUMMARY", "TASK_PCT_WORK_COMP", "TASK_REM_OVT_WORK", "PROJ_ACTIVE_RISK_COUNT", "WORKFLOW_OWNER", "TASK_IS_ROLLED_UP", "TASK_BASE_FINISH", "TASK_PRELEVELED_FINISH", "TASK_FINISH_DATE", "TASK_PCT_COMP", "PLANNER_START_DATE", "TASK_SCHED_DUR", "TASK_COST_VAR", "TASK_RTF_NOTES", "TASK_START_OFFSET", "TASK_IS_EFFORT_DRIVEN", "PLANNER_DECISION_DATE", "TASK_LEVELING_ADJUSTS_ASSN", "RES_NAME", "TASK_PRELEVELED_START", "PROJ_TOTAL_DOC_COUNT", "TASK_REM_DUR", "PLANNER_END_DATE", "PROJ_NAME", "TASK_FIXED_COST", "OPTIMIZER_DECISION", "TASK_BUDGET_COST", "TASK_ACT_FINISH", "TASK_VAC", "TASK_RESUME_DATE", "STAGE_NAME", "TASK_START_VAR", "TaskSVP", "TASK_EARLY_START", "TASK_OUTLINE_LEVEL", "TASK_FINISH_SLACK", "TASK_HAS_LINKED_FIELDS", "PROJ_PROP_MANAGER", "PROJ_TYPE", "TASK_ACT_START", "WPROJ_LAST_PUB", "TASK_IS_MARKED", "PROJ_ACTIVE_ISSUE_COUNT", "TASK_BASE_WORK", "TASK_DUR_VAR", "TASK_ACT_OVT_COST", "TASK_BASE_DUR_FMT", "TASK_LEVELING_DELAY_FMT", "TASK_HYPERLINK_ADDRESS", "WRES_UID", "TASK_EVMETHOD", "PROJ_LAST_SAVED", "WORKFLOW_ERROR", "PROJ_OPT_CURRENCY_DIGITS", "PROJ_PROP_AUTHOR", "TASK_LEVELING_CAN_SPLIT", "TASK_IS_RECURRING_SUMMARY", "TASK_WBS", "TASK_DEADLINE", "TASK_WORK", "PROJ_PROP_COMPANY", "TASK_DUR", "WORKFLOW_INSTANCE_UID", "TASK_CONTACT", "TASK_SPI", "TASK_UID", "TASK_REG_WORK", "TASK_IS_EXTERNAL", "TASK_TCPI", "TASK_CV", "TASK_IS_COLLAPSED", "TASK_IS_READONLY_SUBPROJ", "TASK_TOTAL_SLACK", "OPTIMIZER_DECISION_DATE");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectCenterDataSet()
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
	protected ProjectCenterDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ProjectSummaries"] != null)
			{
				base.Tables.Add(new ProjectSummariesDataTable(dataSet.Tables["ProjectSummaries"]));
			}
			if (dataSet.Tables["ProjectSummaryCustomFields"] != null)
			{
				base.Tables.Add(new ProjectSummaryCustomFieldsDataTable(dataSet.Tables["ProjectSummaryCustomFields"]));
			}
			if (dataSet.Tables["Instrumentation"] != null)
			{
				base.Tables.Add(new InstrumentationDataTable(dataSet.Tables["Instrumentation"]));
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
		ProjectCenterDataSet projectCenterDataSet = (ProjectCenterDataSet)base.Clone();
		projectCenterDataSet.InitVars();
		projectCenterDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return projectCenterDataSet;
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
			if (dataSet.Tables["ProjectSummaries"] != null)
			{
				base.Tables.Add(new ProjectSummariesDataTable(dataSet.Tables["ProjectSummaries"]));
			}
			if (dataSet.Tables["ProjectSummaryCustomFields"] != null)
			{
				base.Tables.Add(new ProjectSummaryCustomFieldsDataTable(dataSet.Tables["ProjectSummaryCustomFields"]));
			}
			if (dataSet.Tables["Instrumentation"] != null)
			{
				base.Tables.Add(new InstrumentationDataTable(dataSet.Tables["Instrumentation"]));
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
		tableProjectSummaries = (ProjectSummariesDataTable)base.Tables["ProjectSummaries"];
		if (initTable && tableProjectSummaries != null)
		{
			tableProjectSummaries.InitVars();
		}
		tableProjectSummaryCustomFields = (ProjectSummaryCustomFieldsDataTable)base.Tables["ProjectSummaryCustomFields"];
		if (initTable && tableProjectSummaryCustomFields != null)
		{
			tableProjectSummaryCustomFields.InitVars();
		}
		tableInstrumentation = (InstrumentationDataTable)base.Tables["Instrumentation"];
		if (initTable && tableInstrumentation != null)
		{
			tableInstrumentation.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ProjectCenterDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ProjectCenterDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableProjectSummaries = new ProjectSummariesDataTable();
		base.Tables.Add(tableProjectSummaries);
		tableProjectSummaryCustomFields = new ProjectSummaryCustomFieldsDataTable();
		base.Tables.Add(tableProjectSummaryCustomFields);
		tableInstrumentation = new InstrumentationDataTable();
		base.Tables.Add(tableInstrumentation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectSummaries()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectSummaryCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeInstrumentation()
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
		ProjectCenterDataSet projectCenterDataSet = new ProjectCenterDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = projectCenterDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = projectCenterDataSet.GetSchemaSerializable();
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
