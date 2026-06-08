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
[XmlRoot("StatusingDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class StatusingDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentsRowChangeEventHandler(object sender, AssignmentsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TasksRowChangeEventHandler(object sender, TasksRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectsRowChangeEventHandler(object sender, ProjectsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourcesRowChangeEventHandler(object sender, ResourcesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CalendarsRowChangeEventHandler(object sender, CalendarsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LocalBaseCalendarsRowChangeEventHandler(object sender, LocalBaseCalendarsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskCustomFieldsRowChangeEventHandler(object sender, TaskCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssnCustomFieldsRowChangeEventHandler(object sender, AssnCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourceCustomFieldsRowChangeEventHandler(object sender, ResourceCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LocalCustomFieldMetadataRowChangeEventHandler(object sender, LocalCustomFieldMetadataRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EnterpriseCustomFieldMetadataRowChangeEventHandler(object sender, EnterpriseCustomFieldMetadataRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LocalLookupTableFullValuesRowChangeEventHandler(object sender, LocalLookupTableFullValuesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EnterpriseLookupTableFullValuesRowChangeEventHandler(object sender, EnterpriseLookupTableFullValuesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GroupedFieldAccessInfoRowChangeEventHandler(object sender, GroupedFieldAccessInfoRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EnterpriseCustomFieldAccessInfoRowChangeEventHandler(object sender, EnterpriseCustomFieldAccessInfoRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AssignmentsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTASK_NAME;

		private DataColumn columnRES_UID;

		private DataColumn columnWRES_UID_MANAGER;

		private DataColumn columnRES_UID_OWNER;

		private DataColumn columnTASK_UID;

		private DataColumn columnASSN_WORK;

		private DataColumn columnASSN_REG_WORK;

		private DataColumn columnASSN_OVT_WORK;

		private DataColumn columnASSN_REM_WORK;

		private DataColumn columnASSN_REM_OVT_WORK;

		private DataColumn columnASSN_ACT_WORK;

		private DataColumn columnASSN_ACT_OVT_WORK;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnASSN_STOP_DATE;

		private DataColumn columnASSN_RESUME_DATE;

		private DataColumn columnASSN_ACT_START;

		private DataColumn columnASSN_ACT_FINISH;

		private DataColumn columnASSN_DELAY;

		private DataColumn columnASSN_COST;

		private DataColumn columnASSN_OVT_COST;

		private DataColumn columnASSN_REM_COST;

		private DataColumn columnASSN_REM_OVT_COST;

		private DataColumn columnASSN_ACT_COST;

		private DataColumn columnASSN_ACT_OVT_COST;

		private DataColumn columnASSN_BUDGET_WORK;

		private DataColumn columnASSN_BUDGET_COST;

		private DataColumn columnASSN_CONTOUR_DATA;

		private DataColumn columnWASSN_DELEG_PENDING;

		private DataColumn columnASSN_TASK_MANAGEMENT_FLAGS;

		private DataColumn columnWASSN_UPDATE_TRACKING_MODE;

		private DataColumn columnASSN_PCT_WORK_COMPLETE;

		private DataColumn columnASSN_UNITS;

		private DataColumn columnASSN_LEVELING_DELAY;

		private DataColumn columnASSN_COST_RATE_TABLE;

		private DataColumn columnWASSN_SEND_UPDATE_DATE;

		private DataColumn columnASSN_IS_CONFIRMED;

		private DataColumn columnASSN_COST_IS_VALID;

		private DataColumn columnWASSN_DELETED_IN_PROJ;

		private DataColumn columnWASSN_IS_NEW_ASSN;

		private DataColumn columnASSN_RESPONSE_PENDING;

		private DataColumn columnWASSN_ACTUALS_PENDING;

		private DataColumn columnWASSN_SEND_UPDATE_NEEDED;

		private DataColumn columnMOD_DATE;

		private DataColumn columnWASSN_COMMENTS;

		private DataColumn columnWASSN_MGR_UPDATED;

		private DataColumn columnWASSN_UPDATE_CONFLICT;

		private DataColumn columnWASSN_REMOVED_BY_RES;

		private DataColumn columnWASSN_LOCKDOWN_BY_MANAGER;

		private DataColumn columnASSN_IS_CONFIRMED1;

		private DataColumn columnASSN_SYS_IGNORE_RES_CAL;

		private DataColumn columnASSN_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnTASK_IS_SUMMARY;

		private DataColumn columnPROJ_TYPE;

		private DataColumn columnAB_BASE_BUDGET_WORK;

		private DataColumn columnAB_BASE_BUDGET_COST;

		private DataColumn columnAB_BASE_FINISH;

		private DataColumn columnAB_BASE_WORK;

		private DataColumn columnAB_BASE_COST;

		private DataColumn columnAB_BASE_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_UID_MANAGERColumn => columnWRES_UID_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UID_OWNERColumn => columnRES_UID_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORKColumn => columnASSN_WORK;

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
		public DataColumn ASSN_REM_OVT_WORKColumn => columnASSN_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_WORKColumn => columnASSN_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_WORKColumn => columnASSN_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_DATEColumn => columnASSN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_DATEColumn => columnASSN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_STOP_DATEColumn => columnASSN_STOP_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RESUME_DATEColumn => columnASSN_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_STARTColumn => columnASSN_ACT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_FINISHColumn => columnASSN_ACT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DELAYColumn => columnASSN_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COSTColumn => columnASSN_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OVT_COSTColumn => columnASSN_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_COSTColumn => columnASSN_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_OVT_COSTColumn => columnASSN_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_COSTColumn => columnASSN_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_COSTColumn => columnASSN_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BUDGET_WORKColumn => columnASSN_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BUDGET_COSTColumn => columnASSN_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_CONTOUR_DATAColumn => columnASSN_CONTOUR_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_DELEG_PENDINGColumn => columnWASSN_DELEG_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TASK_MANAGEMENT_FLAGSColumn => columnASSN_TASK_MANAGEMENT_FLAGS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_TRACKING_MODEColumn => columnWASSN_UPDATE_TRACKING_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PCT_WORK_COMPLETEColumn => columnASSN_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UNITSColumn => columnASSN_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_LEVELING_DELAYColumn => columnASSN_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_RATE_TABLEColumn => columnASSN_COST_RATE_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_SEND_UPDATE_DATEColumn => columnWASSN_SEND_UPDATE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_CONFIRMEDColumn => columnASSN_IS_CONFIRMED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_IS_VALIDColumn => columnASSN_COST_IS_VALID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_DELETED_IN_PROJColumn => columnWASSN_DELETED_IN_PROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_IS_NEW_ASSNColumn => columnWASSN_IS_NEW_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RESPONSE_PENDINGColumn => columnASSN_RESPONSE_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_ACTUALS_PENDINGColumn => columnWASSN_ACTUALS_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_SEND_UPDATE_NEEDEDColumn => columnWASSN_SEND_UPDATE_NEEDED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_COMMENTSColumn => columnWASSN_COMMENTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_MGR_UPDATEDColumn => columnWASSN_MGR_UPDATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_CONFLICTColumn => columnWASSN_UPDATE_CONFLICT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_REMOVED_BY_RESColumn => columnWASSN_REMOVED_BY_RES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_LOCKDOWN_BY_MANAGERColumn => columnWASSN_LOCKDOWN_BY_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_CONFIRMED1Column => columnASSN_IS_CONFIRMED1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_SYS_IGNORE_RES_CALColumn => columnASSN_SYS_IGNORE_RES_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUMMARYColumn => columnTASK_IS_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_TYPEColumn => columnPROJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_BASE_BUDGET_WORKColumn => columnAB_BASE_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_BASE_BUDGET_COSTColumn => columnAB_BASE_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_BASE_FINISHColumn => columnAB_BASE_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_BASE_WORKColumn => columnAB_BASE_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_BASE_COSTColumn => columnAB_BASE_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_BASE_STARTColumn => columnAB_BASE_START;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentsRow this[int index] => (AssignmentsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentsRowChangeEventHandler AssignmentsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentsRowChangeEventHandler AssignmentsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentsRowChangeEventHandler AssignmentsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentsRowChangeEventHandler AssignmentsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentsDataTable()
		{
			base.TableName = "Assignments";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentsDataTable(DataTable table)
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
		protected AssignmentsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentsRow(AssignmentsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentsRow AddAssignmentsRow(string TASK_NAME, Guid RES_UID, Guid WRES_UID_MANAGER, Guid RES_UID_OWNER, Guid TASK_UID, decimal ASSN_WORK, decimal ASSN_REG_WORK, decimal ASSN_OVT_WORK, decimal ASSN_REM_WORK, decimal ASSN_REM_OVT_WORK, decimal ASSN_ACT_WORK, decimal ASSN_ACT_OVT_WORK, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, DateTime ASSN_STOP_DATE, DateTime ASSN_RESUME_DATE, DateTime ASSN_ACT_START, DateTime ASSN_ACT_FINISH, int ASSN_DELAY, decimal ASSN_COST, decimal ASSN_OVT_COST, decimal ASSN_REM_COST, decimal ASSN_REM_OVT_COST, decimal ASSN_ACT_COST, decimal ASSN_ACT_OVT_COST, decimal ASSN_BUDGET_WORK, decimal ASSN_BUDGET_COST, byte[] ASSN_CONTOUR_DATA, bool WASSN_DELEG_PENDING, int ASSN_TASK_MANAGEMENT_FLAGS, int WASSN_UPDATE_TRACKING_MODE, short ASSN_PCT_WORK_COMPLETE, decimal ASSN_UNITS, int ASSN_LEVELING_DELAY, short ASSN_COST_RATE_TABLE, DateTime WASSN_SEND_UPDATE_DATE, bool ASSN_IS_CONFIRMED, bool ASSN_COST_IS_VALID, bool WASSN_DELETED_IN_PROJ, bool WASSN_IS_NEW_ASSN, bool ASSN_RESPONSE_PENDING, byte WASSN_ACTUALS_PENDING, bool WASSN_SEND_UPDATE_NEEDED, DateTime MOD_DATE, string WASSN_COMMENTS, bool WASSN_MGR_UPDATED, bool WASSN_UPDATE_CONFLICT, byte WASSN_REMOVED_BY_RES, bool WASSN_LOCKDOWN_BY_MANAGER, bool ASSN_IS_CONFIRMED1, bool ASSN_SYS_IGNORE_RES_CAL, Guid ASSN_UID, Guid PROJ_UID, string PROJ_NAME, bool TASK_IS_SUMMARY, int PROJ_TYPE, decimal AB_BASE_BUDGET_WORK, decimal AB_BASE_BUDGET_COST, DateTime AB_BASE_FINISH, decimal AB_BASE_WORK, decimal AB_BASE_COST, DateTime AB_BASE_START)
		{
			AssignmentsRow assignmentsRow = (AssignmentsRow)NewRow();
			object[] itemArray = new object[62]
			{
				TASK_NAME, RES_UID, WRES_UID_MANAGER, RES_UID_OWNER, TASK_UID, ASSN_WORK, ASSN_REG_WORK, ASSN_OVT_WORK, ASSN_REM_WORK, ASSN_REM_OVT_WORK,
				ASSN_ACT_WORK, ASSN_ACT_OVT_WORK, ASSN_START_DATE, ASSN_FINISH_DATE, ASSN_STOP_DATE, ASSN_RESUME_DATE, ASSN_ACT_START, ASSN_ACT_FINISH, ASSN_DELAY, ASSN_COST,
				ASSN_OVT_COST, ASSN_REM_COST, ASSN_REM_OVT_COST, ASSN_ACT_COST, ASSN_ACT_OVT_COST, ASSN_BUDGET_WORK, ASSN_BUDGET_COST, ASSN_CONTOUR_DATA, WASSN_DELEG_PENDING, ASSN_TASK_MANAGEMENT_FLAGS,
				WASSN_UPDATE_TRACKING_MODE, ASSN_PCT_WORK_COMPLETE, ASSN_UNITS, ASSN_LEVELING_DELAY, ASSN_COST_RATE_TABLE, WASSN_SEND_UPDATE_DATE, ASSN_IS_CONFIRMED, ASSN_COST_IS_VALID, WASSN_DELETED_IN_PROJ, WASSN_IS_NEW_ASSN,
				ASSN_RESPONSE_PENDING, WASSN_ACTUALS_PENDING, WASSN_SEND_UPDATE_NEEDED, MOD_DATE, WASSN_COMMENTS, WASSN_MGR_UPDATED, WASSN_UPDATE_CONFLICT, WASSN_REMOVED_BY_RES, WASSN_LOCKDOWN_BY_MANAGER, ASSN_IS_CONFIRMED1,
				ASSN_SYS_IGNORE_RES_CAL, ASSN_UID, PROJ_UID, PROJ_NAME, TASK_IS_SUMMARY, PROJ_TYPE, AB_BASE_BUDGET_WORK, AB_BASE_BUDGET_COST, AB_BASE_FINISH, AB_BASE_WORK,
				AB_BASE_COST, AB_BASE_START
			};
			assignmentsRow.ItemArray = itemArray;
			base.Rows.Add(assignmentsRow);
			return assignmentsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentsRow FindByASSN_UID(Guid ASSN_UID)
		{
			return (AssignmentsRow)base.Rows.Find(new object[1] { ASSN_UID });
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
			AssignmentsDataTable assignmentsDataTable = (AssignmentsDataTable)base.Clone();
			assignmentsDataTable.InitVars();
			return assignmentsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnRES_UID = base.Columns["RES_UID"];
			columnWRES_UID_MANAGER = base.Columns["WRES_UID_MANAGER"];
			columnRES_UID_OWNER = base.Columns["RES_UID_OWNER"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnASSN_REG_WORK = base.Columns["ASSN_REG_WORK"];
			columnASSN_OVT_WORK = base.Columns["ASSN_OVT_WORK"];
			columnASSN_REM_WORK = base.Columns["ASSN_REM_WORK"];
			columnASSN_REM_OVT_WORK = base.Columns["ASSN_REM_OVT_WORK"];
			columnASSN_ACT_WORK = base.Columns["ASSN_ACT_WORK"];
			columnASSN_ACT_OVT_WORK = base.Columns["ASSN_ACT_OVT_WORK"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnASSN_STOP_DATE = base.Columns["ASSN_STOP_DATE"];
			columnASSN_RESUME_DATE = base.Columns["ASSN_RESUME_DATE"];
			columnASSN_ACT_START = base.Columns["ASSN_ACT_START"];
			columnASSN_ACT_FINISH = base.Columns["ASSN_ACT_FINISH"];
			columnASSN_DELAY = base.Columns["ASSN_DELAY"];
			columnASSN_COST = base.Columns["ASSN_COST"];
			columnASSN_OVT_COST = base.Columns["ASSN_OVT_COST"];
			columnASSN_REM_COST = base.Columns["ASSN_REM_COST"];
			columnASSN_REM_OVT_COST = base.Columns["ASSN_REM_OVT_COST"];
			columnASSN_ACT_COST = base.Columns["ASSN_ACT_COST"];
			columnASSN_ACT_OVT_COST = base.Columns["ASSN_ACT_OVT_COST"];
			columnASSN_BUDGET_WORK = base.Columns["ASSN_BUDGET_WORK"];
			columnASSN_BUDGET_COST = base.Columns["ASSN_BUDGET_COST"];
			columnASSN_CONTOUR_DATA = base.Columns["ASSN_CONTOUR_DATA"];
			columnWASSN_DELEG_PENDING = base.Columns["WASSN_DELEG_PENDING"];
			columnASSN_TASK_MANAGEMENT_FLAGS = base.Columns["ASSN_TASK_MANAGEMENT_FLAGS"];
			columnWASSN_UPDATE_TRACKING_MODE = base.Columns["WASSN_UPDATE_TRACKING_MODE"];
			columnASSN_PCT_WORK_COMPLETE = base.Columns["ASSN_PCT_WORK_COMPLETE"];
			columnASSN_UNITS = base.Columns["ASSN_UNITS"];
			columnASSN_LEVELING_DELAY = base.Columns["ASSN_LEVELING_DELAY"];
			columnASSN_COST_RATE_TABLE = base.Columns["ASSN_COST_RATE_TABLE"];
			columnWASSN_SEND_UPDATE_DATE = base.Columns["WASSN_SEND_UPDATE_DATE"];
			columnASSN_IS_CONFIRMED = base.Columns["ASSN_IS_CONFIRMED"];
			columnASSN_COST_IS_VALID = base.Columns["ASSN_COST_IS_VALID"];
			columnWASSN_DELETED_IN_PROJ = base.Columns["WASSN_DELETED_IN_PROJ"];
			columnWASSN_IS_NEW_ASSN = base.Columns["WASSN_IS_NEW_ASSN"];
			columnASSN_RESPONSE_PENDING = base.Columns["ASSN_RESPONSE_PENDING"];
			columnWASSN_ACTUALS_PENDING = base.Columns["WASSN_ACTUALS_PENDING"];
			columnWASSN_SEND_UPDATE_NEEDED = base.Columns["WASSN_SEND_UPDATE_NEEDED"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnWASSN_COMMENTS = base.Columns["WASSN_COMMENTS"];
			columnWASSN_MGR_UPDATED = base.Columns["WASSN_MGR_UPDATED"];
			columnWASSN_UPDATE_CONFLICT = base.Columns["WASSN_UPDATE_CONFLICT"];
			columnWASSN_REMOVED_BY_RES = base.Columns["WASSN_REMOVED_BY_RES"];
			columnWASSN_LOCKDOWN_BY_MANAGER = base.Columns["WASSN_LOCKDOWN_BY_MANAGER"];
			columnASSN_IS_CONFIRMED1 = base.Columns["ASSN_IS_CONFIRMED1"];
			columnASSN_SYS_IGNORE_RES_CAL = base.Columns["ASSN_SYS_IGNORE_RES_CAL"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnTASK_IS_SUMMARY = base.Columns["TASK_IS_SUMMARY"];
			columnPROJ_TYPE = base.Columns["PROJ_TYPE"];
			columnAB_BASE_BUDGET_WORK = base.Columns["AB_BASE_BUDGET_WORK"];
			columnAB_BASE_BUDGET_COST = base.Columns["AB_BASE_BUDGET_COST"];
			columnAB_BASE_FINISH = base.Columns["AB_BASE_FINISH"];
			columnAB_BASE_WORK = base.Columns["AB_BASE_WORK"];
			columnAB_BASE_COST = base.Columns["AB_BASE_COST"];
			columnAB_BASE_START = base.Columns["AB_BASE_START"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnWRES_UID_MANAGER = new DataColumn("WRES_UID_MANAGER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWRES_UID_MANAGER);
			columnRES_UID_OWNER = new DataColumn("RES_UID_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID_OWNER);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnASSN_WORK = new DataColumn("ASSN_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK);
			columnASSN_REG_WORK = new DataColumn("ASSN_REG_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REG_WORK);
			columnASSN_OVT_WORK = new DataColumn("ASSN_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_OVT_WORK);
			columnASSN_REM_WORK = new DataColumn("ASSN_REM_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_WORK);
			columnASSN_REM_OVT_WORK = new DataColumn("ASSN_REM_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_WORK);
			columnASSN_ACT_WORK = new DataColumn("ASSN_ACT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_WORK);
			columnASSN_ACT_OVT_WORK = new DataColumn("ASSN_ACT_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_WORK);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnASSN_STOP_DATE = new DataColumn("ASSN_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_STOP_DATE);
			columnASSN_RESUME_DATE = new DataColumn("ASSN_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESUME_DATE);
			columnASSN_ACT_START = new DataColumn("ASSN_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_START);
			columnASSN_ACT_FINISH = new DataColumn("ASSN_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_FINISH);
			columnASSN_DELAY = new DataColumn("ASSN_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_DELAY);
			columnASSN_COST = new DataColumn("ASSN_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST);
			columnASSN_OVT_COST = new DataColumn("ASSN_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_OVT_COST);
			columnASSN_REM_COST = new DataColumn("ASSN_REM_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_COST);
			columnASSN_REM_OVT_COST = new DataColumn("ASSN_REM_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_COST);
			columnASSN_ACT_COST = new DataColumn("ASSN_ACT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_COST);
			columnASSN_ACT_OVT_COST = new DataColumn("ASSN_ACT_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_COST);
			columnASSN_BUDGET_WORK = new DataColumn("ASSN_BUDGET_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_BUDGET_WORK);
			columnASSN_BUDGET_COST = new DataColumn("ASSN_BUDGET_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_BUDGET_COST);
			columnASSN_CONTOUR_DATA = new DataColumn("ASSN_CONTOUR_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnASSN_CONTOUR_DATA);
			columnWASSN_DELEG_PENDING = new DataColumn("WASSN_DELEG_PENDING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_DELEG_PENDING);
			columnASSN_TASK_MANAGEMENT_FLAGS = new DataColumn("ASSN_TASK_MANAGEMENT_FLAGS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_TASK_MANAGEMENT_FLAGS);
			columnWASSN_UPDATE_TRACKING_MODE = new DataColumn("WASSN_UPDATE_TRACKING_MODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_TRACKING_MODE);
			columnASSN_PCT_WORK_COMPLETE = new DataColumn("ASSN_PCT_WORK_COMPLETE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_PCT_WORK_COMPLETE);
			columnASSN_UNITS = new DataColumn("ASSN_UNITS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_UNITS);
			columnASSN_LEVELING_DELAY = new DataColumn("ASSN_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_LEVELING_DELAY);
			columnASSN_COST_RATE_TABLE = new DataColumn("ASSN_COST_RATE_TABLE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_RATE_TABLE);
			columnWASSN_SEND_UPDATE_DATE = new DataColumn("WASSN_SEND_UPDATE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWASSN_SEND_UPDATE_DATE);
			columnASSN_IS_CONFIRMED = new DataColumn("ASSN_IS_CONFIRMED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_CONFIRMED);
			columnASSN_COST_IS_VALID = new DataColumn("ASSN_COST_IS_VALID", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_IS_VALID);
			columnWASSN_DELETED_IN_PROJ = new DataColumn("WASSN_DELETED_IN_PROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_DELETED_IN_PROJ);
			columnWASSN_IS_NEW_ASSN = new DataColumn("WASSN_IS_NEW_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_IS_NEW_ASSN);
			columnASSN_RESPONSE_PENDING = new DataColumn("ASSN_RESPONSE_PENDING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESPONSE_PENDING);
			columnWASSN_ACTUALS_PENDING = new DataColumn("WASSN_ACTUALS_PENDING", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWASSN_ACTUALS_PENDING);
			columnWASSN_SEND_UPDATE_NEEDED = new DataColumn("WASSN_SEND_UPDATE_NEEDED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_SEND_UPDATE_NEEDED);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnWASSN_COMMENTS = new DataColumn("WASSN_COMMENTS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWASSN_COMMENTS);
			columnWASSN_MGR_UPDATED = new DataColumn("WASSN_MGR_UPDATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_MGR_UPDATED);
			columnWASSN_UPDATE_CONFLICT = new DataColumn("WASSN_UPDATE_CONFLICT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_CONFLICT);
			columnWASSN_REMOVED_BY_RES = new DataColumn("WASSN_REMOVED_BY_RES", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWASSN_REMOVED_BY_RES);
			columnWASSN_LOCKDOWN_BY_MANAGER = new DataColumn("WASSN_LOCKDOWN_BY_MANAGER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_LOCKDOWN_BY_MANAGER);
			columnASSN_IS_CONFIRMED1 = new DataColumn("ASSN_IS_CONFIRMED1", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_CONFIRMED1);
			columnASSN_SYS_IGNORE_RES_CAL = new DataColumn("ASSN_SYS_IGNORE_RES_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_SYS_IGNORE_RES_CAL);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnTASK_IS_SUMMARY = new DataColumn("TASK_IS_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUMMARY);
			columnPROJ_TYPE = new DataColumn("PROJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TYPE);
			columnAB_BASE_BUDGET_WORK = new DataColumn("AB_BASE_BUDGET_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAB_BASE_BUDGET_WORK);
			columnAB_BASE_BUDGET_COST = new DataColumn("AB_BASE_BUDGET_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAB_BASE_BUDGET_COST);
			columnAB_BASE_FINISH = new DataColumn("AB_BASE_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAB_BASE_FINISH);
			columnAB_BASE_WORK = new DataColumn("AB_BASE_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAB_BASE_WORK);
			columnAB_BASE_COST = new DataColumn("AB_BASE_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAB_BASE_COST);
			columnAB_BASE_START = new DataColumn("AB_BASE_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAB_BASE_START);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnASSN_UID }, isPrimaryKey: true));
			columnTASK_NAME.MaxLength = 255;
			columnRES_UID.AllowDBNull = false;
			columnWRES_UID_MANAGER.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnASSN_BUDGET_WORK.ReadOnly = true;
			columnASSN_BUDGET_COST.ReadOnly = true;
			columnWASSN_ACTUALS_PENDING.DefaultValue = (byte)0;
			columnMOD_DATE.ReadOnly = true;
			columnWASSN_COMMENTS.MaxLength = 1073741823;
			columnASSN_UID.AllowDBNull = false;
			columnASSN_UID.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_NAME.MaxLength = 255;
			columnPROJ_TYPE.AllowDBNull = false;
			columnAB_BASE_BUDGET_WORK.ReadOnly = true;
			columnAB_BASE_BUDGET_COST.ReadOnly = true;
			columnAB_BASE_FINISH.ReadOnly = true;
			columnAB_BASE_WORK.ReadOnly = true;
			columnAB_BASE_COST.ReadOnly = true;
			columnAB_BASE_START.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentsRow NewAssignmentsRow()
		{
			return (AssignmentsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentsRowChanged != null)
			{
				this.AssignmentsRowChanged(this, new AssignmentsRowChangeEvent((AssignmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentsRowChanging != null)
			{
				this.AssignmentsRowChanging(this, new AssignmentsRowChangeEvent((AssignmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentsRowDeleted != null)
			{
				this.AssignmentsRowDeleted(this, new AssignmentsRowChangeEvent((AssignmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentsRowDeleting != null)
			{
				this.AssignmentsRowDeleting(this, new AssignmentsRowChangeEvent((AssignmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentsRow(AssignmentsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class TasksDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTASK_CAL_UID;

		private DataColumn columnTASK_WORK;

		private DataColumn columnTASK_REG_WORK;

		private DataColumn columnTASK_OVT_WORK;

		private DataColumn columnTASK_REM_WORK;

		private DataColumn columnTASK_REM_OVT_WORK;

		private DataColumn columnTASK_ACT_WORK;

		private DataColumn columnTASK_ACT_OVT_WORK;

		private DataColumn columnTASK_SCHED_START;

		private DataColumn columnTASK_SCHED_FINISH;

		private DataColumn columnTASK_STOP_DATE;

		private DataColumn columnTASK_RESUME_DATE;

		private DataColumn columnTASK_ACT_START;

		private DataColumn columnTASK_ACT_FINISH;

		private DataColumn columnTASK_CONSTRAINT_DATE;

		private DataColumn columnTASK_DEADLINE;

		private DataColumn columnTASK_SCHED_DUR;

		private DataColumn columnTASK_ACT_DUR;

		private DataColumn columnTASK_REM_DUR;

		private DataColumn columnTASK_LEVELING_DELAY;

		private DataColumn columnTASK_COST;

		private DataColumn columnTASK_OVT_COST;

		private DataColumn columnTASK_REM_COST;

		private DataColumn columnTASK_REM_OVT_COST;

		private DataColumn columnTASK_ACT_COST;

		private DataColumn columnTASK_ACT_OVT_COST;

		private DataColumn columnTASK_BUDGET_WORK;

		private DataColumn columnTASK_BUDGET_COST;

		private DataColumn columnTASK_CONSTRAINT_TYPE;

		private DataColumn columnTASK_NAME;

		private DataColumn columnTASK_OPTINDX;

		private DataColumn columnTASK_IS_SUMMARY;

		private DataColumn columnTASK_TYPE;

		private DataColumn columnTASK_IS_SUBPROJ;

		private DataColumn columnTASK_IS_MILESTONE;

		private DataColumn columnTASK_SCHED_DUR_FMT;

		private DataColumn columnTASK_PARENT_UID;

		private DataColumn columnTASK_PCT_COMP;

		private DataColumn columnTASK_PCT_WORK_COMP;

		private DataColumn columnTASK_PHY_PCT_COMP;

		private DataColumn columnTASK_IS_ROLLUP_ASSN;

		private DataColumn columnTASK_COST_IS_VALID;

		private DataColumn columnTASK_FIXED_COST;

		private DataColumn columnTASK_FIXED_COST_ACCRUAL;

		private DataColumn columnTASK_RTF_NOTES;

		private DataColumn columnTASK_PUBLISHED_UID;

		private DataColumn columnTASK_IS_MARKED;

		private DataColumn columnTASK_OUTLINE_LEVEL;

		private DataColumn columnTASK_OUTLINE_NUM;

		private DataColumn columnTASK_ID;

		private DataColumn columnTASK_WINPROJ_UNIQUE_ID;

		private DataColumn columnTASK_WBS;

		private DataColumn columnWOBJ_ISSUE_REF_CNT;

		private DataColumn columnWOBJ_DOC_REF_CNT;

		private DataColumn columnWOBJ_RISK_REF_CNT;

		private DataColumn columnWOBJ_OTHER_REF_CNT;

		private DataColumn columnTASK_IGNORES_RES_CAL;

		private DataColumn columnTASK_PRIORITY;

		private DataColumn columnTASK_IS_ROLLED_UP;

		private DataColumn columnTASK_IS_EFFORT_DRIVEN;

		private DataColumn columnTASK_IS_EXTERNAL;

		private DataColumn columnTASK_LEVELING_ADJUSTS_ASSN;

		private DataColumn columnTASK_IS_ACTIVE;

		private DataColumn columnTASK_IS_MANUAL;

		private DataColumn columnTASK_START_DATE;

		private DataColumn columnTASK_FINISH_DATE;

		private DataColumn columnTASK_DUR;

		private DataColumn columnTASK_DUR_FMT;

		private DataColumn columnTASK_START_TXT;

		private DataColumn columnTASK_FINISH_TXT;

		private DataColumn columnTASK_DUR_TXT;

		private DataColumn columnTASK_HIERARCHY;

		private DataColumn columnTASK_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTB_BASE_COST;

		private DataColumn columnTB_BASE_BUDGET_WORK;

		private DataColumn columnTB_BASE_BUDGET_COST;

		private DataColumn columnTB_BASE_DUR;

		private DataColumn columnTB_BASE_FINISH;

		private DataColumn columnTB_BASE_START;

		private DataColumn columnTB_BASE_COMMITMENT_FINISH;

		private DataColumn columnTB_BASE_COMMITMENT_START;

		private DataColumn columnTB_BASE_WORK;

		private DataColumn columnWSS_LISTITEM_UID;

		private DataColumn columnSTATUS_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CAL_UIDColumn => columnTASK_CAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WORKColumn => columnTASK_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REG_WORKColumn => columnTASK_REG_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_WORKColumn => columnTASK_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_WORKColumn => columnTASK_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_WORKColumn => columnTASK_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_WORKColumn => columnTASK_ACT_WORK;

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
		public DataColumn TASK_ACT_STARTColumn => columnTASK_ACT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_FINISHColumn => columnTASK_ACT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONSTRAINT_DATEColumn => columnTASK_CONSTRAINT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DEADLINEColumn => columnTASK_DEADLINE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_DURColumn => columnTASK_SCHED_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_DURColumn => columnTASK_ACT_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_DURColumn => columnTASK_REM_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_DELAYColumn => columnTASK_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COSTColumn => columnTASK_COST;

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
		public DataColumn TASK_BUDGET_WORKColumn => columnTASK_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_COSTColumn => columnTASK_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONSTRAINT_TYPEColumn => columnTASK_CONSTRAINT_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OPTINDXColumn => columnTASK_OPTINDX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUMMARYColumn => columnTASK_IS_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TYPEColumn => columnTASK_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUBPROJColumn => columnTASK_IS_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MILESTONEColumn => columnTASK_IS_MILESTONE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_DUR_FMTColumn => columnTASK_SCHED_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PARENT_UIDColumn => columnTASK_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PCT_COMPColumn => columnTASK_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PCT_WORK_COMPColumn => columnTASK_PCT_WORK_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PHY_PCT_COMPColumn => columnTASK_PHY_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ROLLUP_ASSNColumn => columnTASK_IS_ROLLUP_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COST_IS_VALIDColumn => columnTASK_COST_IS_VALID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FIXED_COSTColumn => columnTASK_FIXED_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FIXED_COST_ACCRUALColumn => columnTASK_FIXED_COST_ACCRUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_RTF_NOTESColumn => columnTASK_RTF_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PUBLISHED_UIDColumn => columnTASK_PUBLISHED_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MARKEDColumn => columnTASK_IS_MARKED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_LEVELColumn => columnTASK_OUTLINE_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_NUMColumn => columnTASK_OUTLINE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IDColumn => columnTASK_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WINPROJ_UNIQUE_IDColumn => columnTASK_WINPROJ_UNIQUE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WBSColumn => columnTASK_WBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_ISSUE_REF_CNTColumn => columnWOBJ_ISSUE_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_DOC_REF_CNTColumn => columnWOBJ_DOC_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_RISK_REF_CNTColumn => columnWOBJ_RISK_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_OTHER_REF_CNTColumn => columnWOBJ_OTHER_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IGNORES_RES_CALColumn => columnTASK_IGNORES_RES_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PRIORITYColumn => columnTASK_PRIORITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ROLLED_UPColumn => columnTASK_IS_ROLLED_UP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_EFFORT_DRIVENColumn => columnTASK_IS_EFFORT_DRIVEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_EXTERNALColumn => columnTASK_IS_EXTERNAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_ADJUSTS_ASSNColumn => columnTASK_LEVELING_ADJUSTS_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ACTIVEColumn => columnTASK_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MANUALColumn => columnTASK_IS_MANUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_DATEColumn => columnTASK_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_DATEColumn => columnTASK_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DURColumn => columnTASK_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_FMTColumn => columnTASK_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_TXTColumn => columnTASK_START_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_TXTColumn => columnTASK_FINISH_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_TXTColumn => columnTASK_DUR_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HIERARCHYColumn => columnTASK_HIERARCHY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_COSTColumn => columnTB_BASE_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_BUDGET_WORKColumn => columnTB_BASE_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_BUDGET_COSTColumn => columnTB_BASE_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_DURColumn => columnTB_BASE_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_FINISHColumn => columnTB_BASE_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_STARTColumn => columnTB_BASE_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_COMMITMENT_FINISHColumn => columnTB_BASE_COMMITMENT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_COMMITMENT_STARTColumn => columnTB_BASE_COMMITMENT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_WORKColumn => columnTB_BASE_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_LISTITEM_UIDColumn => columnWSS_LISTITEM_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STATUS_MANAGERColumn => columnSTATUS_MANAGER;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TasksRow this[int index] => (TasksRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TasksRowChangeEventHandler TasksRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TasksRowChangeEventHandler TasksRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TasksRowChangeEventHandler TasksRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TasksRowChangeEventHandler TasksRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TasksDataTable()
		{
			base.TableName = "Tasks";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TasksDataTable(DataTable table)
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
		protected TasksDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTasksRow(TasksRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TasksRow AddTasksRow(Guid TASK_CAL_UID, decimal TASK_WORK, decimal TASK_REG_WORK, decimal TASK_OVT_WORK, decimal TASK_REM_WORK, decimal TASK_REM_OVT_WORK, decimal TASK_ACT_WORK, decimal TASK_ACT_OVT_WORK, DateTime TASK_SCHED_START, DateTime TASK_SCHED_FINISH, DateTime TASK_STOP_DATE, DateTime TASK_RESUME_DATE, DateTime TASK_ACT_START, DateTime TASK_ACT_FINISH, DateTime TASK_CONSTRAINT_DATE, DateTime TASK_DEADLINE, int TASK_SCHED_DUR, int TASK_ACT_DUR, int TASK_REM_DUR, int TASK_LEVELING_DELAY, decimal TASK_COST, decimal TASK_OVT_COST, decimal TASK_REM_COST, decimal TASK_REM_OVT_COST, decimal TASK_ACT_COST, decimal TASK_ACT_OVT_COST, decimal TASK_BUDGET_WORK, decimal TASK_BUDGET_COST, short TASK_CONSTRAINT_TYPE, string TASK_NAME, decimal TASK_OPTINDX, bool TASK_IS_SUMMARY, short TASK_TYPE, bool TASK_IS_SUBPROJ, bool TASK_IS_MILESTONE, short TASK_SCHED_DUR_FMT, Guid TASK_PARENT_UID, short TASK_PCT_COMP, short TASK_PCT_WORK_COMP, short TASK_PHY_PCT_COMP, bool TASK_IS_ROLLUP_ASSN, bool TASK_COST_IS_VALID, decimal TASK_FIXED_COST, short TASK_FIXED_COST_ACCRUAL, byte[] TASK_RTF_NOTES, Guid TASK_PUBLISHED_UID, bool TASK_IS_MARKED, short TASK_OUTLINE_LEVEL, string TASK_OUTLINE_NUM, int TASK_ID, int TASK_WINPROJ_UNIQUE_ID, string TASK_WBS, int WOBJ_ISSUE_REF_CNT, int WOBJ_DOC_REF_CNT, int WOBJ_RISK_REF_CNT, int WOBJ_OTHER_REF_CNT, bool TASK_IGNORES_RES_CAL, int TASK_PRIORITY, bool TASK_IS_ROLLED_UP, bool TASK_IS_EFFORT_DRIVEN, bool TASK_IS_EXTERNAL, bool TASK_LEVELING_ADJUSTS_ASSN, bool TASK_IS_ACTIVE, bool TASK_IS_MANUAL, DateTime TASK_START_DATE, DateTime TASK_FINISH_DATE, int TASK_DUR, short TASK_DUR_FMT, string TASK_START_TXT, string TASK_FINISH_TXT, string TASK_DUR_TXT, string TASK_HIERARCHY, Guid TASK_UID, Guid PROJ_UID, decimal TB_BASE_COST, decimal TB_BASE_BUDGET_WORK, decimal TB_BASE_BUDGET_COST, int TB_BASE_DUR, DateTime TB_BASE_FINISH, DateTime TB_BASE_START, DateTime TB_BASE_COMMITMENT_FINISH, DateTime TB_BASE_COMMITMENT_START, decimal TB_BASE_WORK, Guid WSS_LISTITEM_UID, Guid STATUS_MANAGER)
		{
			TasksRow tasksRow = (TasksRow)NewRow();
			object[] itemArray = new object[85]
			{
				TASK_CAL_UID, TASK_WORK, TASK_REG_WORK, TASK_OVT_WORK, TASK_REM_WORK, TASK_REM_OVT_WORK, TASK_ACT_WORK, TASK_ACT_OVT_WORK, TASK_SCHED_START, TASK_SCHED_FINISH,
				TASK_STOP_DATE, TASK_RESUME_DATE, TASK_ACT_START, TASK_ACT_FINISH, TASK_CONSTRAINT_DATE, TASK_DEADLINE, TASK_SCHED_DUR, TASK_ACT_DUR, TASK_REM_DUR, TASK_LEVELING_DELAY,
				TASK_COST, TASK_OVT_COST, TASK_REM_COST, TASK_REM_OVT_COST, TASK_ACT_COST, TASK_ACT_OVT_COST, TASK_BUDGET_WORK, TASK_BUDGET_COST, TASK_CONSTRAINT_TYPE, TASK_NAME,
				TASK_OPTINDX, TASK_IS_SUMMARY, TASK_TYPE, TASK_IS_SUBPROJ, TASK_IS_MILESTONE, TASK_SCHED_DUR_FMT, TASK_PARENT_UID, TASK_PCT_COMP, TASK_PCT_WORK_COMP, TASK_PHY_PCT_COMP,
				TASK_IS_ROLLUP_ASSN, TASK_COST_IS_VALID, TASK_FIXED_COST, TASK_FIXED_COST_ACCRUAL, TASK_RTF_NOTES, TASK_PUBLISHED_UID, TASK_IS_MARKED, TASK_OUTLINE_LEVEL, TASK_OUTLINE_NUM, TASK_ID,
				TASK_WINPROJ_UNIQUE_ID, TASK_WBS, WOBJ_ISSUE_REF_CNT, WOBJ_DOC_REF_CNT, WOBJ_RISK_REF_CNT, WOBJ_OTHER_REF_CNT, TASK_IGNORES_RES_CAL, TASK_PRIORITY, TASK_IS_ROLLED_UP, TASK_IS_EFFORT_DRIVEN,
				TASK_IS_EXTERNAL, TASK_LEVELING_ADJUSTS_ASSN, TASK_IS_ACTIVE, TASK_IS_MANUAL, TASK_START_DATE, TASK_FINISH_DATE, TASK_DUR, TASK_DUR_FMT, TASK_START_TXT, TASK_FINISH_TXT,
				TASK_DUR_TXT, TASK_HIERARCHY, TASK_UID, PROJ_UID, TB_BASE_COST, TB_BASE_BUDGET_WORK, TB_BASE_BUDGET_COST, TB_BASE_DUR, TB_BASE_FINISH, TB_BASE_START,
				TB_BASE_COMMITMENT_FINISH, TB_BASE_COMMITMENT_START, TB_BASE_WORK, WSS_LISTITEM_UID, STATUS_MANAGER
			};
			tasksRow.ItemArray = itemArray;
			base.Rows.Add(tasksRow);
			return tasksRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TasksRow FindByPROJ_UIDTASK_UID(Guid PROJ_UID, Guid TASK_UID)
		{
			return (TasksRow)base.Rows.Find(new object[2] { PROJ_UID, TASK_UID });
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
			TasksDataTable tasksDataTable = (TasksDataTable)base.Clone();
			tasksDataTable.InitVars();
			return tasksDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TasksDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTASK_CAL_UID = base.Columns["TASK_CAL_UID"];
			columnTASK_WORK = base.Columns["TASK_WORK"];
			columnTASK_REG_WORK = base.Columns["TASK_REG_WORK"];
			columnTASK_OVT_WORK = base.Columns["TASK_OVT_WORK"];
			columnTASK_REM_WORK = base.Columns["TASK_REM_WORK"];
			columnTASK_REM_OVT_WORK = base.Columns["TASK_REM_OVT_WORK"];
			columnTASK_ACT_WORK = base.Columns["TASK_ACT_WORK"];
			columnTASK_ACT_OVT_WORK = base.Columns["TASK_ACT_OVT_WORK"];
			columnTASK_SCHED_START = base.Columns["TASK_SCHED_START"];
			columnTASK_SCHED_FINISH = base.Columns["TASK_SCHED_FINISH"];
			columnTASK_STOP_DATE = base.Columns["TASK_STOP_DATE"];
			columnTASK_RESUME_DATE = base.Columns["TASK_RESUME_DATE"];
			columnTASK_ACT_START = base.Columns["TASK_ACT_START"];
			columnTASK_ACT_FINISH = base.Columns["TASK_ACT_FINISH"];
			columnTASK_CONSTRAINT_DATE = base.Columns["TASK_CONSTRAINT_DATE"];
			columnTASK_DEADLINE = base.Columns["TASK_DEADLINE"];
			columnTASK_SCHED_DUR = base.Columns["TASK_SCHED_DUR"];
			columnTASK_ACT_DUR = base.Columns["TASK_ACT_DUR"];
			columnTASK_REM_DUR = base.Columns["TASK_REM_DUR"];
			columnTASK_LEVELING_DELAY = base.Columns["TASK_LEVELING_DELAY"];
			columnTASK_COST = base.Columns["TASK_COST"];
			columnTASK_OVT_COST = base.Columns["TASK_OVT_COST"];
			columnTASK_REM_COST = base.Columns["TASK_REM_COST"];
			columnTASK_REM_OVT_COST = base.Columns["TASK_REM_OVT_COST"];
			columnTASK_ACT_COST = base.Columns["TASK_ACT_COST"];
			columnTASK_ACT_OVT_COST = base.Columns["TASK_ACT_OVT_COST"];
			columnTASK_BUDGET_WORK = base.Columns["TASK_BUDGET_WORK"];
			columnTASK_BUDGET_COST = base.Columns["TASK_BUDGET_COST"];
			columnTASK_CONSTRAINT_TYPE = base.Columns["TASK_CONSTRAINT_TYPE"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnTASK_OPTINDX = base.Columns["TASK_OPTINDX"];
			columnTASK_IS_SUMMARY = base.Columns["TASK_IS_SUMMARY"];
			columnTASK_TYPE = base.Columns["TASK_TYPE"];
			columnTASK_IS_SUBPROJ = base.Columns["TASK_IS_SUBPROJ"];
			columnTASK_IS_MILESTONE = base.Columns["TASK_IS_MILESTONE"];
			columnTASK_SCHED_DUR_FMT = base.Columns["TASK_SCHED_DUR_FMT"];
			columnTASK_PARENT_UID = base.Columns["TASK_PARENT_UID"];
			columnTASK_PCT_COMP = base.Columns["TASK_PCT_COMP"];
			columnTASK_PCT_WORK_COMP = base.Columns["TASK_PCT_WORK_COMP"];
			columnTASK_PHY_PCT_COMP = base.Columns["TASK_PHY_PCT_COMP"];
			columnTASK_IS_ROLLUP_ASSN = base.Columns["TASK_IS_ROLLUP_ASSN"];
			columnTASK_COST_IS_VALID = base.Columns["TASK_COST_IS_VALID"];
			columnTASK_FIXED_COST = base.Columns["TASK_FIXED_COST"];
			columnTASK_FIXED_COST_ACCRUAL = base.Columns["TASK_FIXED_COST_ACCRUAL"];
			columnTASK_RTF_NOTES = base.Columns["TASK_RTF_NOTES"];
			columnTASK_PUBLISHED_UID = base.Columns["TASK_PUBLISHED_UID"];
			columnTASK_IS_MARKED = base.Columns["TASK_IS_MARKED"];
			columnTASK_OUTLINE_LEVEL = base.Columns["TASK_OUTLINE_LEVEL"];
			columnTASK_OUTLINE_NUM = base.Columns["TASK_OUTLINE_NUM"];
			columnTASK_ID = base.Columns["TASK_ID"];
			columnTASK_WINPROJ_UNIQUE_ID = base.Columns["TASK_WINPROJ_UNIQUE_ID"];
			columnTASK_WBS = base.Columns["TASK_WBS"];
			columnWOBJ_ISSUE_REF_CNT = base.Columns["WOBJ_ISSUE_REF_CNT"];
			columnWOBJ_DOC_REF_CNT = base.Columns["WOBJ_DOC_REF_CNT"];
			columnWOBJ_RISK_REF_CNT = base.Columns["WOBJ_RISK_REF_CNT"];
			columnWOBJ_OTHER_REF_CNT = base.Columns["WOBJ_OTHER_REF_CNT"];
			columnTASK_IGNORES_RES_CAL = base.Columns["TASK_IGNORES_RES_CAL"];
			columnTASK_PRIORITY = base.Columns["TASK_PRIORITY"];
			columnTASK_IS_ROLLED_UP = base.Columns["TASK_IS_ROLLED_UP"];
			columnTASK_IS_EFFORT_DRIVEN = base.Columns["TASK_IS_EFFORT_DRIVEN"];
			columnTASK_IS_EXTERNAL = base.Columns["TASK_IS_EXTERNAL"];
			columnTASK_LEVELING_ADJUSTS_ASSN = base.Columns["TASK_LEVELING_ADJUSTS_ASSN"];
			columnTASK_IS_ACTIVE = base.Columns["TASK_IS_ACTIVE"];
			columnTASK_IS_MANUAL = base.Columns["TASK_IS_MANUAL"];
			columnTASK_START_DATE = base.Columns["TASK_START_DATE"];
			columnTASK_FINISH_DATE = base.Columns["TASK_FINISH_DATE"];
			columnTASK_DUR = base.Columns["TASK_DUR"];
			columnTASK_DUR_FMT = base.Columns["TASK_DUR_FMT"];
			columnTASK_START_TXT = base.Columns["TASK_START_TXT"];
			columnTASK_FINISH_TXT = base.Columns["TASK_FINISH_TXT"];
			columnTASK_DUR_TXT = base.Columns["TASK_DUR_TXT"];
			columnTASK_HIERARCHY = base.Columns["TASK_HIERARCHY"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTB_BASE_COST = base.Columns["TB_BASE_COST"];
			columnTB_BASE_BUDGET_WORK = base.Columns["TB_BASE_BUDGET_WORK"];
			columnTB_BASE_BUDGET_COST = base.Columns["TB_BASE_BUDGET_COST"];
			columnTB_BASE_DUR = base.Columns["TB_BASE_DUR"];
			columnTB_BASE_FINISH = base.Columns["TB_BASE_FINISH"];
			columnTB_BASE_START = base.Columns["TB_BASE_START"];
			columnTB_BASE_COMMITMENT_FINISH = base.Columns["TB_BASE_COMMITMENT_FINISH"];
			columnTB_BASE_COMMITMENT_START = base.Columns["TB_BASE_COMMITMENT_START"];
			columnTB_BASE_WORK = base.Columns["TB_BASE_WORK"];
			columnWSS_LISTITEM_UID = base.Columns["WSS_LISTITEM_UID"];
			columnSTATUS_MANAGER = base.Columns["STATUS_MANAGER"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTASK_CAL_UID = new DataColumn("TASK_CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_CAL_UID);
			columnTASK_WORK = new DataColumn("TASK_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK);
			columnTASK_REG_WORK = new DataColumn("TASK_REG_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REG_WORK);
			columnTASK_OVT_WORK = new DataColumn("TASK_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_WORK);
			columnTASK_REM_WORK = new DataColumn("TASK_REM_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_WORK);
			columnTASK_REM_OVT_WORK = new DataColumn("TASK_REM_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_WORK);
			columnTASK_ACT_WORK = new DataColumn("TASK_ACT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_WORK);
			columnTASK_ACT_OVT_WORK = new DataColumn("TASK_ACT_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_WORK);
			columnTASK_SCHED_START = new DataColumn("TASK_SCHED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_START);
			columnTASK_SCHED_FINISH = new DataColumn("TASK_SCHED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_FINISH);
			columnTASK_STOP_DATE = new DataColumn("TASK_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_STOP_DATE);
			columnTASK_RESUME_DATE = new DataColumn("TASK_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_RESUME_DATE);
			columnTASK_ACT_START = new DataColumn("TASK_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_START);
			columnTASK_ACT_FINISH = new DataColumn("TASK_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_FINISH);
			columnTASK_CONSTRAINT_DATE = new DataColumn("TASK_CONSTRAINT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_DATE);
			columnTASK_DEADLINE = new DataColumn("TASK_DEADLINE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_DEADLINE);
			columnTASK_SCHED_DUR = new DataColumn("TASK_SCHED_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR);
			columnTASK_ACT_DUR = new DataColumn("TASK_ACT_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_DUR);
			columnTASK_REM_DUR = new DataColumn("TASK_REM_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_DUR);
			columnTASK_LEVELING_DELAY = new DataColumn("TASK_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY);
			columnTASK_COST = new DataColumn("TASK_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST);
			columnTASK_OVT_COST = new DataColumn("TASK_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_COST);
			columnTASK_REM_COST = new DataColumn("TASK_REM_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_COST);
			columnTASK_REM_OVT_COST = new DataColumn("TASK_REM_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_COST);
			columnTASK_ACT_COST = new DataColumn("TASK_ACT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_COST);
			columnTASK_ACT_OVT_COST = new DataColumn("TASK_ACT_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_COST);
			columnTASK_BUDGET_WORK = new DataColumn("TASK_BUDGET_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_WORK);
			columnTASK_BUDGET_COST = new DataColumn("TASK_BUDGET_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_COST);
			columnTASK_CONSTRAINT_TYPE = new DataColumn("TASK_CONSTRAINT_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_TYPE);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnTASK_OPTINDX = new DataColumn("TASK_OPTINDX", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_OPTINDX);
			columnTASK_IS_SUMMARY = new DataColumn("TASK_IS_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUMMARY);
			columnTASK_TYPE = new DataColumn("TASK_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_TYPE);
			columnTASK_IS_SUBPROJ = new DataColumn("TASK_IS_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUBPROJ);
			columnTASK_IS_MILESTONE = new DataColumn("TASK_IS_MILESTONE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MILESTONE);
			columnTASK_SCHED_DUR_FMT = new DataColumn("TASK_SCHED_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR_FMT);
			columnTASK_PARENT_UID = new DataColumn("TASK_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PARENT_UID);
			columnTASK_PCT_COMP = new DataColumn("TASK_PCT_COMP", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_PCT_COMP);
			columnTASK_PCT_WORK_COMP = new DataColumn("TASK_PCT_WORK_COMP", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_PCT_WORK_COMP);
			columnTASK_PHY_PCT_COMP = new DataColumn("TASK_PHY_PCT_COMP", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_PHY_PCT_COMP);
			columnTASK_IS_ROLLUP_ASSN = new DataColumn("TASK_IS_ROLLUP_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ROLLUP_ASSN);
			columnTASK_COST_IS_VALID = new DataColumn("TASK_COST_IS_VALID", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST_IS_VALID);
			columnTASK_FIXED_COST = new DataColumn("TASK_FIXED_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST);
			columnTASK_FIXED_COST_ACCRUAL = new DataColumn("TASK_FIXED_COST_ACCRUAL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST_ACCRUAL);
			columnTASK_RTF_NOTES = new DataColumn("TASK_RTF_NOTES", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnTASK_RTF_NOTES);
			columnTASK_PUBLISHED_UID = new DataColumn("TASK_PUBLISHED_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PUBLISHED_UID);
			columnTASK_IS_MARKED = new DataColumn("TASK_IS_MARKED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MARKED);
			columnTASK_OUTLINE_LEVEL = new DataColumn("TASK_OUTLINE_LEVEL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_LEVEL);
			columnTASK_OUTLINE_NUM = new DataColumn("TASK_OUTLINE_NUM", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_NUM);
			columnTASK_ID = new DataColumn("TASK_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ID);
			columnTASK_WINPROJ_UNIQUE_ID = new DataColumn("TASK_WINPROJ_UNIQUE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_WINPROJ_UNIQUE_ID);
			columnTASK_WBS = new DataColumn("TASK_WBS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_WBS);
			columnWOBJ_ISSUE_REF_CNT = new DataColumn("WOBJ_ISSUE_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_ISSUE_REF_CNT);
			columnWOBJ_DOC_REF_CNT = new DataColumn("WOBJ_DOC_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_DOC_REF_CNT);
			columnWOBJ_RISK_REF_CNT = new DataColumn("WOBJ_RISK_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_RISK_REF_CNT);
			columnWOBJ_OTHER_REF_CNT = new DataColumn("WOBJ_OTHER_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_OTHER_REF_CNT);
			columnTASK_IGNORES_RES_CAL = new DataColumn("TASK_IGNORES_RES_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IGNORES_RES_CAL);
			columnTASK_PRIORITY = new DataColumn("TASK_PRIORITY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRIORITY);
			columnTASK_IS_ROLLED_UP = new DataColumn("TASK_IS_ROLLED_UP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ROLLED_UP);
			columnTASK_IS_EFFORT_DRIVEN = new DataColumn("TASK_IS_EFFORT_DRIVEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_EFFORT_DRIVEN);
			columnTASK_IS_EXTERNAL = new DataColumn("TASK_IS_EXTERNAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_EXTERNAL);
			columnTASK_LEVELING_ADJUSTS_ASSN = new DataColumn("TASK_LEVELING_ADJUSTS_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_ADJUSTS_ASSN);
			columnTASK_IS_ACTIVE = new DataColumn("TASK_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ACTIVE);
			columnTASK_IS_MANUAL = new DataColumn("TASK_IS_MANUAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MANUAL);
			columnTASK_START_DATE = new DataColumn("TASK_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_DATE);
			columnTASK_FINISH_DATE = new DataColumn("TASK_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_DATE);
			columnTASK_DUR = new DataColumn("TASK_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR);
			columnTASK_DUR_FMT = new DataColumn("TASK_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_FMT);
			columnTASK_START_TXT = new DataColumn("TASK_START_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_TXT);
			columnTASK_FINISH_TXT = new DataColumn("TASK_FINISH_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_TXT);
			columnTASK_DUR_TXT = new DataColumn("TASK_DUR_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_TXT);
			columnTASK_HIERARCHY = new DataColumn("TASK_HIERARCHY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HIERARCHY);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTB_BASE_COST = new DataColumn("TB_BASE_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_COST);
			columnTB_BASE_BUDGET_WORK = new DataColumn("TB_BASE_BUDGET_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_BUDGET_WORK);
			columnTB_BASE_BUDGET_COST = new DataColumn("TB_BASE_BUDGET_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_BUDGET_COST);
			columnTB_BASE_DUR = new DataColumn("TB_BASE_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_DUR);
			columnTB_BASE_FINISH = new DataColumn("TB_BASE_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_FINISH);
			columnTB_BASE_START = new DataColumn("TB_BASE_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_START);
			columnTB_BASE_COMMITMENT_FINISH = new DataColumn("TB_BASE_COMMITMENT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_COMMITMENT_FINISH);
			columnTB_BASE_COMMITMENT_START = new DataColumn("TB_BASE_COMMITMENT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_COMMITMENT_START);
			columnTB_BASE_WORK = new DataColumn("TB_BASE_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_WORK);
			columnWSS_LISTITEM_UID = new DataColumn("WSS_LISTITEM_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSS_LISTITEM_UID);
			columnSTATUS_MANAGER = new DataColumn("STATUS_MANAGER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTATUS_MANAGER);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnPROJ_UID, columnTASK_UID }, isPrimaryKey: true));
			columnTASK_BUDGET_WORK.ReadOnly = true;
			columnTASK_BUDGET_COST.ReadOnly = true;
			columnTASK_NAME.MaxLength = 255;
			columnTASK_IS_SUMMARY.AllowDBNull = false;
			columnTASK_IS_SUBPROJ.AllowDBNull = false;
			columnTASK_IS_MILESTONE.AllowDBNull = false;
			columnTASK_IS_ROLLUP_ASSN.AllowDBNull = false;
			columnTASK_PUBLISHED_UID.AllowDBNull = false;
			columnTASK_IS_MARKED.AllowDBNull = false;
			columnTASK_OUTLINE_NUM.MaxLength = 255;
			columnTASK_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnTB_BASE_COST.ReadOnly = true;
			columnTB_BASE_BUDGET_WORK.ReadOnly = true;
			columnTB_BASE_BUDGET_COST.ReadOnly = true;
			columnTB_BASE_DUR.ReadOnly = true;
			columnTB_BASE_FINISH.ReadOnly = true;
			columnTB_BASE_START.ReadOnly = true;
			columnTB_BASE_COMMITMENT_FINISH.ReadOnly = true;
			columnTB_BASE_COMMITMENT_START.ReadOnly = true;
			columnTB_BASE_WORK.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TasksRow NewTasksRow()
		{
			return (TasksRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TasksRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TasksRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TasksRowChanged != null)
			{
				this.TasksRowChanged(this, new TasksRowChangeEvent((TasksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TasksRowChanging != null)
			{
				this.TasksRowChanging(this, new TasksRowChangeEvent((TasksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TasksRowDeleted != null)
			{
				this.TasksRowDeleted(this, new TasksRowChangeEvent((TasksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TasksRowDeleting != null)
			{
				this.TasksRowDeleting(this, new TasksRowChangeEvent((TasksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTasksRow(TasksRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TasksDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class ProjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_TYPE;

		private DataColumn columnPROJ_INFO_SCHED_FROM;

		private DataColumn columnPROJ_INFO_START_DATE;

		private DataColumn columnPROJ_INFO_CURRENT_DATE;

		private DataColumn columnPROJ_INFO_STATUS_DATE;

		private DataColumn columnPROJ_INFO_FINISH_DATE;

		private DataColumn columnCAL_UID;

		private DataColumn columnPROJ_OPT_MINUTES_PER_DAY;

		private DataColumn columnPROJ_OPT_MINUTES_PER_WEEK;

		private DataColumn columnPROJ_OPT_DAYS_PER_MONTH;

		private DataColumn columnPROJ_OPT_DEF_START_TIME;

		private DataColumn columnPROJ_OPT_DEF_FINISH_TIME;

		private DataColumn columnPROJ_MOVE_ACTUAL_IF_LATER;

		private DataColumn columnPROJ_MOVE_REMAINING_TO_STATUS;

		private DataColumn columnPROJ_MOVE_REMAINING_IF_EARLIER;

		private DataColumn columnPROJ_MOVE_ACTUAL_TO_STATUS;

		private DataColumn columnPROJ_NEW_TASKS_ARE_MANUAL;

		private DataColumn columnPROJ_DEF_CAL;

		private DataColumn columnPROJ_OPT_DEF_FIX_COST_ACCRUAL;

		private DataColumn columnPROJ_OPT_DEF_TASK_TYPE;

		private DataColumn columnPROJ_OPT_DUR_ENTRY_FMT;

		private DataColumn columnPROJ_OPT_NEW_TASK_EST;

		private DataColumn columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN;

		private DataColumn columnCAL_UID_BASELINE;

		private DataColumn columnPROJ_OPT_WORK_ENTRY_FMT;

		private DataColumn columnPROJ_OPT_CALC_ACT_COSTS;

		private DataColumn columnPROJ_OPT_SPREAD_ACT_COSTS;

		private DataColumn columnPROJ_OPT_CURRENCY_SYMBOL;

		private DataColumn columnPROJ_OPT_CURRENCY_DIGITS;

		private DataColumn columnPROJ_OPT_CURRENCY_POSITION;

		private DataColumn columnPROJ_OPT_CURRENCY_CODE;

		private DataColumn columnPROJ_OPT_HONOR_CONSTRAINTS;

		private DataColumn columnWPROJ_TRACKING_METHOD;

		private DataColumn columnWRES_UID;

		private DataColumn columnPROJ_IS_VISIBILITY_MODE;

		private DataColumn columnPROJ_UID;

		private DataColumn columnWSS_SITE_UID;

		private DataColumn columnWSS_SUBWEB_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_TYPEColumn => columnPROJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_SCHED_FROMColumn => columnPROJ_INFO_SCHED_FROM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_START_DATEColumn => columnPROJ_INFO_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_CURRENT_DATEColumn => columnPROJ_INFO_CURRENT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_STATUS_DATEColumn => columnPROJ_INFO_STATUS_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_INFO_FINISH_DATEColumn => columnPROJ_INFO_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UIDColumn => columnCAL_UID;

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
		public DataColumn PROJ_OPT_DEF_START_TIMEColumn => columnPROJ_OPT_DEF_START_TIME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_FINISH_TIMEColumn => columnPROJ_OPT_DEF_FINISH_TIME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_MOVE_ACTUAL_IF_LATERColumn => columnPROJ_MOVE_ACTUAL_IF_LATER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_MOVE_REMAINING_TO_STATUSColumn => columnPROJ_MOVE_REMAINING_TO_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_MOVE_REMAINING_IF_EARLIERColumn => columnPROJ_MOVE_REMAINING_IF_EARLIER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_MOVE_ACTUAL_TO_STATUSColumn => columnPROJ_MOVE_ACTUAL_TO_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NEW_TASKS_ARE_MANUALColumn => columnPROJ_NEW_TASKS_ARE_MANUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_DEF_CALColumn => columnPROJ_DEF_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_FIX_COST_ACCRUALColumn => columnPROJ_OPT_DEF_FIX_COST_ACCRUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DEF_TASK_TYPEColumn => columnPROJ_OPT_DEF_TASK_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DUR_ENTRY_FMTColumn => columnPROJ_OPT_DUR_ENTRY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_NEW_TASK_ESTColumn => columnPROJ_OPT_NEW_TASK_EST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENColumn => columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UID_BASELINEColumn => columnCAL_UID_BASELINE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_WORK_ENTRY_FMTColumn => columnPROJ_OPT_WORK_ENTRY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CALC_ACT_COSTSColumn => columnPROJ_OPT_CALC_ACT_COSTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_SPREAD_ACT_COSTSColumn => columnPROJ_OPT_SPREAD_ACT_COSTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_SYMBOLColumn => columnPROJ_OPT_CURRENCY_SYMBOL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_DIGITSColumn => columnPROJ_OPT_CURRENCY_DIGITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_POSITIONColumn => columnPROJ_OPT_CURRENCY_POSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_CODEColumn => columnPROJ_OPT_CURRENCY_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_HONOR_CONSTRAINTSColumn => columnPROJ_OPT_HONOR_CONSTRAINTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_TRACKING_METHODColumn => columnWPROJ_TRACKING_METHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_UIDColumn => columnWRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_IS_VISIBILITY_MODEColumn => columnPROJ_IS_VISIBILITY_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_SITE_UIDColumn => columnWSS_SITE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_SUBWEB_NAMEColumn => columnWSS_SUBWEB_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectsRow this[int index] => (ProjectsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectsRowChangeEventHandler ProjectsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectsRowChangeEventHandler ProjectsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectsRowChangeEventHandler ProjectsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectsRowChangeEventHandler ProjectsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectsDataTable()
		{
			base.TableName = "Projects";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectsDataTable(DataTable table)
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
		protected ProjectsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectsRow(ProjectsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectsRow AddProjectsRow(string PROJ_NAME, int PROJ_TYPE, bool PROJ_INFO_SCHED_FROM, DateTime PROJ_INFO_START_DATE, DateTime PROJ_INFO_CURRENT_DATE, DateTime PROJ_INFO_STATUS_DATE, DateTime PROJ_INFO_FINISH_DATE, Guid CAL_UID, int PROJ_OPT_MINUTES_PER_DAY, int PROJ_OPT_MINUTES_PER_WEEK, short PROJ_OPT_DAYS_PER_MONTH, DateTime PROJ_OPT_DEF_START_TIME, DateTime PROJ_OPT_DEF_FINISH_TIME, bool PROJ_MOVE_ACTUAL_IF_LATER, bool PROJ_MOVE_REMAINING_TO_STATUS, bool PROJ_MOVE_REMAINING_IF_EARLIER, bool PROJ_MOVE_ACTUAL_TO_STATUS, bool PROJ_NEW_TASKS_ARE_MANUAL, byte[] PROJ_DEF_CAL, short PROJ_OPT_DEF_FIX_COST_ACCRUAL, short PROJ_OPT_DEF_TASK_TYPE, short PROJ_OPT_DUR_ENTRY_FMT, bool PROJ_OPT_NEW_TASK_EST, bool PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN, Guid CAL_UID_BASELINE, short PROJ_OPT_WORK_ENTRY_FMT, bool PROJ_OPT_CALC_ACT_COSTS, bool PROJ_OPT_SPREAD_ACT_COSTS, string PROJ_OPT_CURRENCY_SYMBOL, int PROJ_OPT_CURRENCY_DIGITS, int PROJ_OPT_CURRENCY_POSITION, string PROJ_OPT_CURRENCY_CODE, bool PROJ_OPT_HONOR_CONSTRAINTS, int WPROJ_TRACKING_METHOD, Guid WRES_UID, bool PROJ_IS_VISIBILITY_MODE, Guid PROJ_UID, Guid WSS_SITE_UID, string WSS_SUBWEB_NAME)
		{
			ProjectsRow projectsRow = (ProjectsRow)NewRow();
			object[] itemArray = new object[39]
			{
				PROJ_NAME, PROJ_TYPE, PROJ_INFO_SCHED_FROM, PROJ_INFO_START_DATE, PROJ_INFO_CURRENT_DATE, PROJ_INFO_STATUS_DATE, PROJ_INFO_FINISH_DATE, CAL_UID, PROJ_OPT_MINUTES_PER_DAY, PROJ_OPT_MINUTES_PER_WEEK,
				PROJ_OPT_DAYS_PER_MONTH, PROJ_OPT_DEF_START_TIME, PROJ_OPT_DEF_FINISH_TIME, PROJ_MOVE_ACTUAL_IF_LATER, PROJ_MOVE_REMAINING_TO_STATUS, PROJ_MOVE_REMAINING_IF_EARLIER, PROJ_MOVE_ACTUAL_TO_STATUS, PROJ_NEW_TASKS_ARE_MANUAL, PROJ_DEF_CAL, PROJ_OPT_DEF_FIX_COST_ACCRUAL,
				PROJ_OPT_DEF_TASK_TYPE, PROJ_OPT_DUR_ENTRY_FMT, PROJ_OPT_NEW_TASK_EST, PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN, CAL_UID_BASELINE, PROJ_OPT_WORK_ENTRY_FMT, PROJ_OPT_CALC_ACT_COSTS, PROJ_OPT_SPREAD_ACT_COSTS, PROJ_OPT_CURRENCY_SYMBOL, PROJ_OPT_CURRENCY_DIGITS,
				PROJ_OPT_CURRENCY_POSITION, PROJ_OPT_CURRENCY_CODE, PROJ_OPT_HONOR_CONSTRAINTS, WPROJ_TRACKING_METHOD, WRES_UID, PROJ_IS_VISIBILITY_MODE, PROJ_UID, WSS_SITE_UID, WSS_SUBWEB_NAME
			};
			projectsRow.ItemArray = itemArray;
			base.Rows.Add(projectsRow);
			return projectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectsRow FindByPROJ_UID(Guid PROJ_UID)
		{
			return (ProjectsRow)base.Rows.Find(new object[1] { PROJ_UID });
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
			ProjectsDataTable projectsDataTable = (ProjectsDataTable)base.Clone();
			projectsDataTable.InitVars();
			return projectsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_TYPE = base.Columns["PROJ_TYPE"];
			columnPROJ_INFO_SCHED_FROM = base.Columns["PROJ_INFO_SCHED_FROM"];
			columnPROJ_INFO_START_DATE = base.Columns["PROJ_INFO_START_DATE"];
			columnPROJ_INFO_CURRENT_DATE = base.Columns["PROJ_INFO_CURRENT_DATE"];
			columnPROJ_INFO_STATUS_DATE = base.Columns["PROJ_INFO_STATUS_DATE"];
			columnPROJ_INFO_FINISH_DATE = base.Columns["PROJ_INFO_FINISH_DATE"];
			columnCAL_UID = base.Columns["CAL_UID"];
			columnPROJ_OPT_MINUTES_PER_DAY = base.Columns["PROJ_OPT_MINUTES_PER_DAY"];
			columnPROJ_OPT_MINUTES_PER_WEEK = base.Columns["PROJ_OPT_MINUTES_PER_WEEK"];
			columnPROJ_OPT_DAYS_PER_MONTH = base.Columns["PROJ_OPT_DAYS_PER_MONTH"];
			columnPROJ_OPT_DEF_START_TIME = base.Columns["PROJ_OPT_DEF_START_TIME"];
			columnPROJ_OPT_DEF_FINISH_TIME = base.Columns["PROJ_OPT_DEF_FINISH_TIME"];
			columnPROJ_MOVE_ACTUAL_IF_LATER = base.Columns["PROJ_MOVE_ACTUAL_IF_LATER"];
			columnPROJ_MOVE_REMAINING_TO_STATUS = base.Columns["PROJ_MOVE_REMAINING_TO_STATUS"];
			columnPROJ_MOVE_REMAINING_IF_EARLIER = base.Columns["PROJ_MOVE_REMAINING_IF_EARLIER"];
			columnPROJ_MOVE_ACTUAL_TO_STATUS = base.Columns["PROJ_MOVE_ACTUAL_TO_STATUS"];
			columnPROJ_NEW_TASKS_ARE_MANUAL = base.Columns["PROJ_NEW_TASKS_ARE_MANUAL"];
			columnPROJ_DEF_CAL = base.Columns["PROJ_DEF_CAL"];
			columnPROJ_OPT_DEF_FIX_COST_ACCRUAL = base.Columns["PROJ_OPT_DEF_FIX_COST_ACCRUAL"];
			columnPROJ_OPT_DEF_TASK_TYPE = base.Columns["PROJ_OPT_DEF_TASK_TYPE"];
			columnPROJ_OPT_DUR_ENTRY_FMT = base.Columns["PROJ_OPT_DUR_ENTRY_FMT"];
			columnPROJ_OPT_NEW_TASK_EST = base.Columns["PROJ_OPT_NEW_TASK_EST"];
			columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN = base.Columns["PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN"];
			columnCAL_UID_BASELINE = base.Columns["CAL_UID_BASELINE"];
			columnPROJ_OPT_WORK_ENTRY_FMT = base.Columns["PROJ_OPT_WORK_ENTRY_FMT"];
			columnPROJ_OPT_CALC_ACT_COSTS = base.Columns["PROJ_OPT_CALC_ACT_COSTS"];
			columnPROJ_OPT_SPREAD_ACT_COSTS = base.Columns["PROJ_OPT_SPREAD_ACT_COSTS"];
			columnPROJ_OPT_CURRENCY_SYMBOL = base.Columns["PROJ_OPT_CURRENCY_SYMBOL"];
			columnPROJ_OPT_CURRENCY_DIGITS = base.Columns["PROJ_OPT_CURRENCY_DIGITS"];
			columnPROJ_OPT_CURRENCY_POSITION = base.Columns["PROJ_OPT_CURRENCY_POSITION"];
			columnPROJ_OPT_CURRENCY_CODE = base.Columns["PROJ_OPT_CURRENCY_CODE"];
			columnPROJ_OPT_HONOR_CONSTRAINTS = base.Columns["PROJ_OPT_HONOR_CONSTRAINTS"];
			columnWPROJ_TRACKING_METHOD = base.Columns["WPROJ_TRACKING_METHOD"];
			columnWRES_UID = base.Columns["WRES_UID"];
			columnPROJ_IS_VISIBILITY_MODE = base.Columns["PROJ_IS_VISIBILITY_MODE"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnWSS_SITE_UID = base.Columns["WSS_SITE_UID"];
			columnWSS_SUBWEB_NAME = base.Columns["WSS_SUBWEB_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_TYPE = new DataColumn("PROJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TYPE);
			columnPROJ_INFO_SCHED_FROM = new DataColumn("PROJ_INFO_SCHED_FROM", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_SCHED_FROM);
			columnPROJ_INFO_START_DATE = new DataColumn("PROJ_INFO_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_START_DATE);
			columnPROJ_INFO_CURRENT_DATE = new DataColumn("PROJ_INFO_CURRENT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_CURRENT_DATE);
			columnPROJ_INFO_STATUS_DATE = new DataColumn("PROJ_INFO_STATUS_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_STATUS_DATE);
			columnPROJ_INFO_FINISH_DATE = new DataColumn("PROJ_INFO_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_INFO_FINISH_DATE);
			columnCAL_UID = new DataColumn("CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID);
			columnPROJ_OPT_MINUTES_PER_DAY = new DataColumn("PROJ_OPT_MINUTES_PER_DAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MINUTES_PER_DAY);
			columnPROJ_OPT_MINUTES_PER_WEEK = new DataColumn("PROJ_OPT_MINUTES_PER_WEEK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MINUTES_PER_WEEK);
			columnPROJ_OPT_DAYS_PER_MONTH = new DataColumn("PROJ_OPT_DAYS_PER_MONTH", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DAYS_PER_MONTH);
			columnPROJ_OPT_DEF_START_TIME = new DataColumn("PROJ_OPT_DEF_START_TIME", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_START_TIME);
			columnPROJ_OPT_DEF_FINISH_TIME = new DataColumn("PROJ_OPT_DEF_FINISH_TIME", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_FINISH_TIME);
			columnPROJ_MOVE_ACTUAL_IF_LATER = new DataColumn("PROJ_MOVE_ACTUAL_IF_LATER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_MOVE_ACTUAL_IF_LATER);
			columnPROJ_MOVE_REMAINING_TO_STATUS = new DataColumn("PROJ_MOVE_REMAINING_TO_STATUS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_MOVE_REMAINING_TO_STATUS);
			columnPROJ_MOVE_REMAINING_IF_EARLIER = new DataColumn("PROJ_MOVE_REMAINING_IF_EARLIER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_MOVE_REMAINING_IF_EARLIER);
			columnPROJ_MOVE_ACTUAL_TO_STATUS = new DataColumn("PROJ_MOVE_ACTUAL_TO_STATUS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_MOVE_ACTUAL_TO_STATUS);
			columnPROJ_NEW_TASKS_ARE_MANUAL = new DataColumn("PROJ_NEW_TASKS_ARE_MANUAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NEW_TASKS_ARE_MANUAL);
			columnPROJ_DEF_CAL = new DataColumn("PROJ_DEF_CAL", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnPROJ_DEF_CAL);
			columnPROJ_OPT_DEF_FIX_COST_ACCRUAL = new DataColumn("PROJ_OPT_DEF_FIX_COST_ACCRUAL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_FIX_COST_ACCRUAL);
			columnPROJ_OPT_DEF_TASK_TYPE = new DataColumn("PROJ_OPT_DEF_TASK_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DEF_TASK_TYPE);
			columnPROJ_OPT_DUR_ENTRY_FMT = new DataColumn("PROJ_OPT_DUR_ENTRY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DUR_ENTRY_FMT);
			columnPROJ_OPT_NEW_TASK_EST = new DataColumn("PROJ_OPT_NEW_TASK_EST", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_NEW_TASK_EST);
			columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN = new DataColumn("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN);
			columnCAL_UID_BASELINE = new DataColumn("CAL_UID_BASELINE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID_BASELINE);
			columnPROJ_OPT_WORK_ENTRY_FMT = new DataColumn("PROJ_OPT_WORK_ENTRY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_WORK_ENTRY_FMT);
			columnPROJ_OPT_CALC_ACT_COSTS = new DataColumn("PROJ_OPT_CALC_ACT_COSTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CALC_ACT_COSTS);
			columnPROJ_OPT_SPREAD_ACT_COSTS = new DataColumn("PROJ_OPT_SPREAD_ACT_COSTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_SPREAD_ACT_COSTS);
			columnPROJ_OPT_CURRENCY_SYMBOL = new DataColumn("PROJ_OPT_CURRENCY_SYMBOL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_SYMBOL);
			columnPROJ_OPT_CURRENCY_DIGITS = new DataColumn("PROJ_OPT_CURRENCY_DIGITS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_DIGITS);
			columnPROJ_OPT_CURRENCY_POSITION = new DataColumn("PROJ_OPT_CURRENCY_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_POSITION);
			columnPROJ_OPT_CURRENCY_CODE = new DataColumn("PROJ_OPT_CURRENCY_CODE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_CODE);
			columnPROJ_OPT_HONOR_CONSTRAINTS = new DataColumn("PROJ_OPT_HONOR_CONSTRAINTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_HONOR_CONSTRAINTS);
			columnWPROJ_TRACKING_METHOD = new DataColumn("WPROJ_TRACKING_METHOD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_TRACKING_METHOD);
			columnWRES_UID = new DataColumn("WRES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWRES_UID);
			columnPROJ_IS_VISIBILITY_MODE = new DataColumn("PROJ_IS_VISIBILITY_MODE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPROJ_IS_VISIBILITY_MODE);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnWSS_SITE_UID = new DataColumn("WSS_SITE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSS_SITE_UID);
			columnWSS_SUBWEB_NAME = new DataColumn("WSS_SUBWEB_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSS_SUBWEB_NAME);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnPROJ_UID }, isPrimaryKey: true));
			columnPROJ_NAME.MaxLength = 255;
			columnPROJ_TYPE.AllowDBNull = false;
			columnPROJ_OPT_NEW_TASK_EST.AllowDBNull = false;
			columnPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN.AllowDBNull = false;
			columnPROJ_OPT_CALC_ACT_COSTS.AllowDBNull = false;
			columnPROJ_OPT_SPREAD_ACT_COSTS.AllowDBNull = false;
			columnPROJ_OPT_CURRENCY_SYMBOL.MaxLength = 255;
			columnPROJ_OPT_CURRENCY_CODE.MaxLength = 255;
			columnWRES_UID.AllowDBNull = false;
			columnPROJ_IS_VISIBILITY_MODE.ReadOnly = true;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.Unique = true;
			columnWSS_SUBWEB_NAME.MaxLength = 255;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectsRow NewProjectsRow()
		{
			return (ProjectsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectsRowChanged != null)
			{
				this.ProjectsRowChanged(this, new ProjectsRowChangeEvent((ProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectsRowChanging != null)
			{
				this.ProjectsRowChanging(this, new ProjectsRowChangeEvent((ProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectsRowDeleted != null)
			{
				this.ProjectsRowDeleted(this, new ProjectsRowChangeEvent((ProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectsRowDeleting != null)
			{
				this.ProjectsRowDeleting(this, new ProjectsRowChangeEvent((ProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectsRow(ProjectsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class ResourcesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRES_DEF_ASSN_OWNER;

		private DataColumn columnRES_AVAIL_FROM;

		private DataColumn columnRES_AVAIL_TO;

		private DataColumn columnRES_STD_RATE;

		private DataColumn columnRES_OVT_RATE;

		private DataColumn columnRES_COST_PER_USE;

		private DataColumn columnRES_MAX_UNITS;

		private DataColumn columnRES_RATES_TABLE;

		private DataColumn columnRES_AVAILABILITY;

		private DataColumn columnRES_ACCRUE_AT;

		private DataColumn columnRES_NAME;

		private DataColumn columnWRES_EMAIL;

		private DataColumn columnRES_MATERIAL_LABEL;

		private DataColumn columnRES_TYPE;

		private DataColumn columnRES_IS_TEAM;

		private DataColumn columnRES_BOOKING_TYPE;

		private DataColumn columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_DEF_ASSN_OWNERColumn => columnRES_DEF_ASSN_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AVAIL_FROMColumn => columnRES_AVAIL_FROM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AVAIL_TOColumn => columnRES_AVAIL_TO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_STD_RATEColumn => columnRES_STD_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_OVT_RATEColumn => columnRES_OVT_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_PER_USEColumn => columnRES_COST_PER_USE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_MAX_UNITSColumn => columnRES_MAX_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_RATES_TABLEColumn => columnRES_RATES_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AVAILABILITYColumn => columnRES_AVAILABILITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACCRUE_ATColumn => columnRES_ACCRUE_AT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAILColumn => columnWRES_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_MATERIAL_LABELColumn => columnRES_MATERIAL_LABEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TYPEColumn => columnRES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IS_TEAMColumn => columnRES_IS_TEAM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BOOKING_TYPEColumn => columnRES_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow this[int index] => (ResourcesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesDataTable()
		{
			base.TableName = "Resources";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourcesDataTable(DataTable table)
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
		protected ResourcesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourcesRow(ResourcesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow AddResourcesRow(Guid RES_DEF_ASSN_OWNER, DateTime RES_AVAIL_FROM, DateTime RES_AVAIL_TO, double RES_STD_RATE, double RES_OVT_RATE, double RES_COST_PER_USE, double RES_MAX_UNITS, byte[] RES_RATES_TABLE, byte[] RES_AVAILABILITY, short RES_ACCRUE_AT, string RES_NAME, string WRES_EMAIL, string RES_MATERIAL_LABEL, short RES_TYPE, bool RES_IS_TEAM, byte RES_BOOKING_TYPE, Guid RES_UID)
		{
			ResourcesRow resourcesRow = (ResourcesRow)NewRow();
			object[] itemArray = new object[17]
			{
				RES_DEF_ASSN_OWNER, RES_AVAIL_FROM, RES_AVAIL_TO, RES_STD_RATE, RES_OVT_RATE, RES_COST_PER_USE, RES_MAX_UNITS, RES_RATES_TABLE, RES_AVAILABILITY, RES_ACCRUE_AT,
				RES_NAME, WRES_EMAIL, RES_MATERIAL_LABEL, RES_TYPE, RES_IS_TEAM, RES_BOOKING_TYPE, RES_UID
			};
			resourcesRow.ItemArray = itemArray;
			base.Rows.Add(resourcesRow);
			return resourcesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow FindByRES_UID(Guid RES_UID)
		{
			return (ResourcesRow)base.Rows.Find(new object[1] { RES_UID });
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
			ResourcesDataTable resourcesDataTable = (ResourcesDataTable)base.Clone();
			resourcesDataTable.InitVars();
			return resourcesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourcesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRES_DEF_ASSN_OWNER = base.Columns["RES_DEF_ASSN_OWNER"];
			columnRES_AVAIL_FROM = base.Columns["RES_AVAIL_FROM"];
			columnRES_AVAIL_TO = base.Columns["RES_AVAIL_TO"];
			columnRES_STD_RATE = base.Columns["RES_STD_RATE"];
			columnRES_OVT_RATE = base.Columns["RES_OVT_RATE"];
			columnRES_COST_PER_USE = base.Columns["RES_COST_PER_USE"];
			columnRES_MAX_UNITS = base.Columns["RES_MAX_UNITS"];
			columnRES_RATES_TABLE = base.Columns["RES_RATES_TABLE"];
			columnRES_AVAILABILITY = base.Columns["RES_AVAILABILITY"];
			columnRES_ACCRUE_AT = base.Columns["RES_ACCRUE_AT"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnWRES_EMAIL = base.Columns["WRES_EMAIL"];
			columnRES_MATERIAL_LABEL = base.Columns["RES_MATERIAL_LABEL"];
			columnRES_TYPE = base.Columns["RES_TYPE"];
			columnRES_IS_TEAM = base.Columns["RES_IS_TEAM"];
			columnRES_BOOKING_TYPE = base.Columns["RES_BOOKING_TYPE"];
			columnRES_UID = base.Columns["RES_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_DEF_ASSN_OWNER = new DataColumn("RES_DEF_ASSN_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_DEF_ASSN_OWNER);
			columnRES_AVAIL_FROM = new DataColumn("RES_AVAIL_FROM", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_FROM);
			columnRES_AVAIL_TO = new DataColumn("RES_AVAIL_TO", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_TO);
			columnRES_STD_RATE = new DataColumn("RES_STD_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_STD_RATE);
			columnRES_OVT_RATE = new DataColumn("RES_OVT_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_RATE);
			columnRES_COST_PER_USE = new DataColumn("RES_COST_PER_USE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_PER_USE);
			columnRES_MAX_UNITS = new DataColumn("RES_MAX_UNITS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_MAX_UNITS);
			columnRES_RATES_TABLE = new DataColumn("RES_RATES_TABLE", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnRES_RATES_TABLE);
			columnRES_AVAILABILITY = new DataColumn("RES_AVAILABILITY", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAILABILITY);
			columnRES_ACCRUE_AT = new DataColumn("RES_ACCRUE_AT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnRES_ACCRUE_AT);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnWRES_EMAIL = new DataColumn("WRES_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL);
			columnRES_MATERIAL_LABEL = new DataColumn("RES_MATERIAL_LABEL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_MATERIAL_LABEL);
			columnRES_TYPE = new DataColumn("RES_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnRES_TYPE);
			columnRES_IS_TEAM = new DataColumn("RES_IS_TEAM", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_IS_TEAM);
			columnRES_BOOKING_TYPE = new DataColumn("RES_BOOKING_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnRES_BOOKING_TYPE);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnRES_UID }, isPrimaryKey: true));
			columnRES_ACCRUE_AT.AllowDBNull = false;
			columnRES_NAME.MaxLength = 255;
			columnWRES_EMAIL.MaxLength = 255;
			columnRES_MATERIAL_LABEL.MaxLength = 255;
			columnRES_TYPE.AllowDBNull = false;
			columnRES_IS_TEAM.DefaultValue = false;
			columnRES_UID.AllowDBNull = false;
			columnRES_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow NewResourcesRow()
		{
			return (ResourcesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourcesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourcesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourcesRowChanged != null)
			{
				this.ResourcesRowChanged(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourcesRowChanging != null)
			{
				this.ResourcesRowChanging(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourcesRowDeleted != null)
			{
				this.ResourcesRowDeleted(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourcesRowDeleting != null)
			{
				this.ResourcesRowDeleting(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourcesRow(ResourcesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourcesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class CalendarsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCAL_NAME;

		private DataColumn columnCAL_BASE_UID;

		private DataColumn columnCAL_IS_BASE_CAL;

		private DataColumn columnCAL_BINARY_DATA;

		private DataColumn columnCAL_INFO;

		private DataColumn columnCAL_UID;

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
		public DataColumn CAL_BINARY_DATAColumn => columnCAL_BINARY_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_INFOColumn => columnCAL_INFO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UIDColumn => columnCAL_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarsRow this[int index] => (CalendarsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarsRowChangeEventHandler CalendarsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarsRowChangeEventHandler CalendarsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarsRowChangeEventHandler CalendarsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarsRowChangeEventHandler CalendarsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarsDataTable()
		{
			base.TableName = "Calendars";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalendarsDataTable(DataTable table)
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
		protected CalendarsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCalendarsRow(CalendarsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarsRow AddCalendarsRow(string CAL_NAME, Guid CAL_BASE_UID, bool CAL_IS_BASE_CAL, byte[] CAL_BINARY_DATA, byte[] CAL_INFO, Guid CAL_UID)
		{
			CalendarsRow calendarsRow = (CalendarsRow)NewRow();
			object[] itemArray = new object[6] { CAL_NAME, CAL_BASE_UID, CAL_IS_BASE_CAL, CAL_BINARY_DATA, CAL_INFO, CAL_UID };
			calendarsRow.ItemArray = itemArray;
			base.Rows.Add(calendarsRow);
			return calendarsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarsRow FindByCAL_UID(Guid CAL_UID)
		{
			return (CalendarsRow)base.Rows.Find(new object[1] { CAL_UID });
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
			CalendarsDataTable calendarsDataTable = (CalendarsDataTable)base.Clone();
			calendarsDataTable.InitVars();
			return calendarsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CalendarsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCAL_NAME = base.Columns["CAL_NAME"];
			columnCAL_BASE_UID = base.Columns["CAL_BASE_UID"];
			columnCAL_IS_BASE_CAL = base.Columns["CAL_IS_BASE_CAL"];
			columnCAL_BINARY_DATA = base.Columns["CAL_BINARY_DATA"];
			columnCAL_INFO = base.Columns["CAL_INFO"];
			columnCAL_UID = base.Columns["CAL_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCAL_NAME = new DataColumn("CAL_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCAL_NAME);
			columnCAL_BASE_UID = new DataColumn("CAL_BASE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_BASE_UID);
			columnCAL_IS_BASE_CAL = new DataColumn("CAL_IS_BASE_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnCAL_IS_BASE_CAL);
			columnCAL_BINARY_DATA = new DataColumn("CAL_BINARY_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnCAL_BINARY_DATA);
			columnCAL_INFO = new DataColumn("CAL_INFO", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnCAL_INFO);
			columnCAL_UID = new DataColumn("CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnCAL_UID }, isPrimaryKey: true));
			columnCAL_NAME.MaxLength = 255;
			columnCAL_IS_BASE_CAL.AllowDBNull = false;
			columnCAL_UID.AllowDBNull = false;
			columnCAL_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarsRow NewCalendarsRow()
		{
			return (CalendarsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CalendarsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CalendarsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CalendarsRowChanged != null)
			{
				this.CalendarsRowChanged(this, new CalendarsRowChangeEvent((CalendarsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CalendarsRowChanging != null)
			{
				this.CalendarsRowChanging(this, new CalendarsRowChangeEvent((CalendarsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CalendarsRowDeleted != null)
			{
				this.CalendarsRowDeleted(this, new CalendarsRowChangeEvent((CalendarsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CalendarsRowDeleting != null)
			{
				this.CalendarsRowDeleting(this, new CalendarsRowChangeEvent((CalendarsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCalendarsRow(CalendarsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CalendarsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class LocalBaseCalendarsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCAL_NAME;

		private DataColumn columnCAL_BASE_UID;

		private DataColumn columnCAL_IS_BASE_CAL;

		private DataColumn columnCAL_BINARY_DATA;

		private DataColumn columnCAL_INFO;

		private DataColumn columnCAL_UID;

		private DataColumn columnPROJ_UID;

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
		public DataColumn CAL_BINARY_DATAColumn => columnCAL_BINARY_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_INFOColumn => columnCAL_INFO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UIDColumn => columnCAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalBaseCalendarsRow this[int index] => (LocalBaseCalendarsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalBaseCalendarsRowChangeEventHandler LocalBaseCalendarsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalBaseCalendarsRowChangeEventHandler LocalBaseCalendarsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalBaseCalendarsRowChangeEventHandler LocalBaseCalendarsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalBaseCalendarsRowChangeEventHandler LocalBaseCalendarsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalBaseCalendarsDataTable()
		{
			base.TableName = "LocalBaseCalendars";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LocalBaseCalendarsDataTable(DataTable table)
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
		protected LocalBaseCalendarsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLocalBaseCalendarsRow(LocalBaseCalendarsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalBaseCalendarsRow AddLocalBaseCalendarsRow(string CAL_NAME, Guid CAL_BASE_UID, bool CAL_IS_BASE_CAL, byte[] CAL_BINARY_DATA, byte[] CAL_INFO, Guid CAL_UID, Guid PROJ_UID)
		{
			LocalBaseCalendarsRow localBaseCalendarsRow = (LocalBaseCalendarsRow)NewRow();
			object[] itemArray = new object[7] { CAL_NAME, CAL_BASE_UID, CAL_IS_BASE_CAL, CAL_BINARY_DATA, CAL_INFO, CAL_UID, PROJ_UID };
			localBaseCalendarsRow.ItemArray = itemArray;
			base.Rows.Add(localBaseCalendarsRow);
			return localBaseCalendarsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalBaseCalendarsRow FindByPROJ_UIDCAL_UID(Guid PROJ_UID, Guid CAL_UID)
		{
			return (LocalBaseCalendarsRow)base.Rows.Find(new object[2] { PROJ_UID, CAL_UID });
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
			LocalBaseCalendarsDataTable localBaseCalendarsDataTable = (LocalBaseCalendarsDataTable)base.Clone();
			localBaseCalendarsDataTable.InitVars();
			return localBaseCalendarsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LocalBaseCalendarsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCAL_NAME = base.Columns["CAL_NAME"];
			columnCAL_BASE_UID = base.Columns["CAL_BASE_UID"];
			columnCAL_IS_BASE_CAL = base.Columns["CAL_IS_BASE_CAL"];
			columnCAL_BINARY_DATA = base.Columns["CAL_BINARY_DATA"];
			columnCAL_INFO = base.Columns["CAL_INFO"];
			columnCAL_UID = base.Columns["CAL_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCAL_NAME = new DataColumn("CAL_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCAL_NAME);
			columnCAL_BASE_UID = new DataColumn("CAL_BASE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_BASE_UID);
			columnCAL_IS_BASE_CAL = new DataColumn("CAL_IS_BASE_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnCAL_IS_BASE_CAL);
			columnCAL_BINARY_DATA = new DataColumn("CAL_BINARY_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnCAL_BINARY_DATA);
			columnCAL_INFO = new DataColumn("CAL_INFO", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnCAL_INFO);
			columnCAL_UID = new DataColumn("CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnPROJ_UID, columnCAL_UID }, isPrimaryKey: true));
			columnCAL_NAME.MaxLength = 255;
			columnCAL_IS_BASE_CAL.AllowDBNull = false;
			columnCAL_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalBaseCalendarsRow NewLocalBaseCalendarsRow()
		{
			return (LocalBaseCalendarsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LocalBaseCalendarsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LocalBaseCalendarsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LocalBaseCalendarsRowChanged != null)
			{
				this.LocalBaseCalendarsRowChanged(this, new LocalBaseCalendarsRowChangeEvent((LocalBaseCalendarsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LocalBaseCalendarsRowChanging != null)
			{
				this.LocalBaseCalendarsRowChanging(this, new LocalBaseCalendarsRowChangeEvent((LocalBaseCalendarsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LocalBaseCalendarsRowDeleted != null)
			{
				this.LocalBaseCalendarsRowDeleted(this, new LocalBaseCalendarsRowChangeEvent((LocalBaseCalendarsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LocalBaseCalendarsRowDeleting != null)
			{
				this.LocalBaseCalendarsRowDeleting(this, new LocalBaseCalendarsRowChangeEvent((LocalBaseCalendarsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLocalBaseCalendarsRow(LocalBaseCalendarsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LocalBaseCalendarsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnMD_PROP_UID;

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
		public TaskCustomFieldsRow AddTaskCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid TASK_UID, Guid MD_PROP_UID, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			TaskCustomFieldsRow taskCustomFieldsRow = (TaskCustomFieldsRow)NewRow();
			object[] itemArray = new object[14]
			{
				CUSTOM_FIELD_UID, PROJ_UID, TASK_UID, MD_PROP_UID, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE, DATE_VALUE, CODE_VALUE,
				DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			taskCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(taskCustomFieldsRow);
			return taskCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow FindByCUSTOM_FIELD_UID(Guid CUSTOM_FIELD_UID)
		{
			return (TaskCustomFieldsRow)base.Rows.Find(new object[1] { CUSTOM_FIELD_UID });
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
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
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
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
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
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnCUSTOM_FIELD_UID }, isPrimaryKey: true));
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnTEXT_VALUE.MaxLength = 255;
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
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class AssnCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnMD_PROP_UID;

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
		public AssnCustomFieldsRow this[int index] => (AssnCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssnCustomFieldsRowChangeEventHandler AssnCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssnCustomFieldsRowChangeEventHandler AssnCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssnCustomFieldsRowChangeEventHandler AssnCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssnCustomFieldsRowChangeEventHandler AssnCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssnCustomFieldsDataTable()
		{
			base.TableName = "AssnCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssnCustomFieldsDataTable(DataTable table)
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
		protected AssnCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssnCustomFieldsRow(AssnCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssnCustomFieldsRow AddAssnCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid ASSN_UID, Guid MD_PROP_UID, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			AssnCustomFieldsRow assnCustomFieldsRow = (AssnCustomFieldsRow)NewRow();
			object[] itemArray = new object[14]
			{
				CUSTOM_FIELD_UID, PROJ_UID, ASSN_UID, MD_PROP_UID, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE, DATE_VALUE, CODE_VALUE,
				DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			assnCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(assnCustomFieldsRow);
			return assnCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssnCustomFieldsRow FindByCUSTOM_FIELD_UID(Guid CUSTOM_FIELD_UID)
		{
			return (AssnCustomFieldsRow)base.Rows.Find(new object[1] { CUSTOM_FIELD_UID });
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
			AssnCustomFieldsDataTable assnCustomFieldsDataTable = (AssnCustomFieldsDataTable)base.Clone();
			assnCustomFieldsDataTable.InitVars();
			return assnCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssnCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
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
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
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
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnCUSTOM_FIELD_UID }, isPrimaryKey: true));
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnASSN_UID.AllowDBNull = false;
			columnTEXT_VALUE.MaxLength = 255;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssnCustomFieldsRow NewAssnCustomFieldsRow()
		{
			return (AssnCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssnCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssnCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssnCustomFieldsRowChanged != null)
			{
				this.AssnCustomFieldsRowChanged(this, new AssnCustomFieldsRowChangeEvent((AssnCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssnCustomFieldsRowChanging != null)
			{
				this.AssnCustomFieldsRowChanging(this, new AssnCustomFieldsRowChangeEvent((AssnCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssnCustomFieldsRowDeleted != null)
			{
				this.AssnCustomFieldsRowDeleted(this, new AssnCustomFieldsRowChangeEvent((AssnCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssnCustomFieldsRowDeleting != null)
			{
				this.AssnCustomFieldsRowDeleting(this, new AssnCustomFieldsRowChangeEvent((AssnCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssnCustomFieldsRow(AssnCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssnCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class ResourceCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnMD_PROP_UID;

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
		public ResourceCustomFieldsRow this[int index] => (ResourceCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceCustomFieldsRowChangeEventHandler ResourceCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceCustomFieldsRowChangeEventHandler ResourceCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceCustomFieldsRowChangeEventHandler ResourceCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceCustomFieldsRowChangeEventHandler ResourceCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsDataTable()
		{
			base.TableName = "ResourceCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceCustomFieldsDataTable(DataTable table)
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
		protected ResourceCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourceCustomFieldsRow(ResourceCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow AddResourceCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid RES_UID, Guid MD_PROP_UID, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			ResourceCustomFieldsRow resourceCustomFieldsRow = (ResourceCustomFieldsRow)NewRow();
			object[] itemArray = new object[14]
			{
				CUSTOM_FIELD_UID, PROJ_UID, RES_UID, MD_PROP_UID, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE, DATE_VALUE, CODE_VALUE,
				DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			resourceCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(resourceCustomFieldsRow);
			return resourceCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow FindByCUSTOM_FIELD_UIDPROJ_UID(Guid CUSTOM_FIELD_UID, Guid PROJ_UID)
		{
			return (ResourceCustomFieldsRow)base.Rows.Find(new object[2] { CUSTOM_FIELD_UID, PROJ_UID });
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
			ResourceCustomFieldsDataTable resourceCustomFieldsDataTable = (ResourceCustomFieldsDataTable)base.Clone();
			resourceCustomFieldsDataTable.InitVars();
			return resourceCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourceCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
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
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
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
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnCUSTOM_FIELD_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnTEXT_VALUE.MaxLength = 255;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow NewResourceCustomFieldsRow()
		{
			return (ResourceCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourceCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourceCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourceCustomFieldsRowChanged != null)
			{
				this.ResourceCustomFieldsRowChanged(this, new ResourceCustomFieldsRowChangeEvent((ResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourceCustomFieldsRowChanging != null)
			{
				this.ResourceCustomFieldsRowChanging(this, new ResourceCustomFieldsRowChangeEvent((ResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourceCustomFieldsRowDeleted != null)
			{
				this.ResourceCustomFieldsRowDeleted(this, new ResourceCustomFieldsRowChangeEvent((ResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourceCustomFieldsRowDeleting != null)
			{
				this.ResourceCustomFieldsRowDeleting(this, new ResourceCustomFieldsRowChangeEvent((ResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourceCustomFieldsRow(ResourceCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourceCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class LocalCustomFieldMetadataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_UID_SECONDARY;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnMD_PROP_ID_SECONDARY;

		private DataColumn columnMD_PROP_DEFAULT_VALUE;

		private DataColumn columnMD_ENT_TYPE_UID;

		private DataColumn columnMD_LOOKUP_TABLE_UID;

		private DataColumn columnMD_PROP_MAX_VALUES;

		private DataColumn columnMD_PROP_ROLLDOWN_TO_ASSN;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnMD_PROP_TYPE_ENUM;

		private DataColumn columnMD_PROP_IS_REQUIRED;

		private DataColumn columnMD_PROP_IS_LEAF_NODE_ONLY;

		private DataColumn columnMD_PROP_HAS_FORMULA;

		private DataColumn columnMD_PROP_HAS_GRAPHICAL_INDICATOR;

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
		public DataColumn MD_PROP_ID_SECONDARYColumn => columnMD_PROP_ID_SECONDARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_DEFAULT_VALUEColumn => columnMD_PROP_DEFAULT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_ENT_TYPE_UIDColumn => columnMD_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_LOOKUP_TABLE_UIDColumn => columnMD_LOOKUP_TABLE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_MAX_VALUESColumn => columnMD_PROP_MAX_VALUES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_ROLLDOWN_TO_ASSNColumn => columnMD_PROP_ROLLDOWN_TO_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_TYPE_ENUMColumn => columnMD_PROP_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IS_REQUIREDColumn => columnMD_PROP_IS_REQUIRED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IS_LEAF_NODE_ONLYColumn => columnMD_PROP_IS_LEAF_NODE_ONLY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_HAS_FORMULAColumn => columnMD_PROP_HAS_FORMULA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_HAS_GRAPHICAL_INDICATORColumn => columnMD_PROP_HAS_GRAPHICAL_INDICATOR;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldMetadataRow this[int index] => (LocalCustomFieldMetadataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalCustomFieldMetadataRowChangeEventHandler LocalCustomFieldMetadataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalCustomFieldMetadataRowChangeEventHandler LocalCustomFieldMetadataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalCustomFieldMetadataRowChangeEventHandler LocalCustomFieldMetadataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalCustomFieldMetadataRowChangeEventHandler LocalCustomFieldMetadataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldMetadataDataTable()
		{
			base.TableName = "LocalCustomFieldMetadata";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LocalCustomFieldMetadataDataTable(DataTable table)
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
		protected LocalCustomFieldMetadataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLocalCustomFieldMetadataRow(LocalCustomFieldMetadataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldMetadataRow AddLocalCustomFieldMetadataRow(Guid PROJ_UID, Guid MD_PROP_UID, Guid MD_PROP_UID_SECONDARY, int MD_PROP_ID, int MD_PROP_ID_SECONDARY, Guid MD_PROP_DEFAULT_VALUE, Guid MD_ENT_TYPE_UID, Guid MD_LOOKUP_TABLE_UID, int MD_PROP_MAX_VALUES, bool MD_PROP_ROLLDOWN_TO_ASSN, string MD_PROP_NAME, byte MD_PROP_TYPE_ENUM, bool MD_PROP_IS_REQUIRED, bool MD_PROP_IS_LEAF_NODE_ONLY, bool MD_PROP_HAS_FORMULA, bool MD_PROP_HAS_GRAPHICAL_INDICATOR)
		{
			LocalCustomFieldMetadataRow localCustomFieldMetadataRow = (LocalCustomFieldMetadataRow)NewRow();
			object[] itemArray = new object[16]
			{
				PROJ_UID, MD_PROP_UID, MD_PROP_UID_SECONDARY, MD_PROP_ID, MD_PROP_ID_SECONDARY, MD_PROP_DEFAULT_VALUE, MD_ENT_TYPE_UID, MD_LOOKUP_TABLE_UID, MD_PROP_MAX_VALUES, MD_PROP_ROLLDOWN_TO_ASSN,
				MD_PROP_NAME, MD_PROP_TYPE_ENUM, MD_PROP_IS_REQUIRED, MD_PROP_IS_LEAF_NODE_ONLY, MD_PROP_HAS_FORMULA, MD_PROP_HAS_GRAPHICAL_INDICATOR
			};
			localCustomFieldMetadataRow.ItemArray = itemArray;
			base.Rows.Add(localCustomFieldMetadataRow);
			return localCustomFieldMetadataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldMetadataRow FindByPROJ_UIDMD_PROP_UID(Guid PROJ_UID, Guid MD_PROP_UID)
		{
			return (LocalCustomFieldMetadataRow)base.Rows.Find(new object[2] { PROJ_UID, MD_PROP_UID });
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
			LocalCustomFieldMetadataDataTable localCustomFieldMetadataDataTable = (LocalCustomFieldMetadataDataTable)base.Clone();
			localCustomFieldMetadataDataTable.InitVars();
			return localCustomFieldMetadataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LocalCustomFieldMetadataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_UID_SECONDARY = base.Columns["MD_PROP_UID_SECONDARY"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnMD_PROP_ID_SECONDARY = base.Columns["MD_PROP_ID_SECONDARY"];
			columnMD_PROP_DEFAULT_VALUE = base.Columns["MD_PROP_DEFAULT_VALUE"];
			columnMD_ENT_TYPE_UID = base.Columns["MD_ENT_TYPE_UID"];
			columnMD_LOOKUP_TABLE_UID = base.Columns["MD_LOOKUP_TABLE_UID"];
			columnMD_PROP_MAX_VALUES = base.Columns["MD_PROP_MAX_VALUES"];
			columnMD_PROP_ROLLDOWN_TO_ASSN = base.Columns["MD_PROP_ROLLDOWN_TO_ASSN"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnMD_PROP_TYPE_ENUM = base.Columns["MD_PROP_TYPE_ENUM"];
			columnMD_PROP_IS_REQUIRED = base.Columns["MD_PROP_IS_REQUIRED"];
			columnMD_PROP_IS_LEAF_NODE_ONLY = base.Columns["MD_PROP_IS_LEAF_NODE_ONLY"];
			columnMD_PROP_HAS_FORMULA = base.Columns["MD_PROP_HAS_FORMULA"];
			columnMD_PROP_HAS_GRAPHICAL_INDICATOR = base.Columns["MD_PROP_HAS_GRAPHICAL_INDICATOR"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_UID_SECONDARY = new DataColumn("MD_PROP_UID_SECONDARY", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID_SECONDARY);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnMD_PROP_ID_SECONDARY = new DataColumn("MD_PROP_ID_SECONDARY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID_SECONDARY);
			columnMD_PROP_DEFAULT_VALUE = new DataColumn("MD_PROP_DEFAULT_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_DEFAULT_VALUE);
			columnMD_ENT_TYPE_UID = new DataColumn("MD_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_ENT_TYPE_UID);
			columnMD_LOOKUP_TABLE_UID = new DataColumn("MD_LOOKUP_TABLE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_LOOKUP_TABLE_UID);
			columnMD_PROP_MAX_VALUES = new DataColumn("MD_PROP_MAX_VALUES", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_MAX_VALUES);
			columnMD_PROP_ROLLDOWN_TO_ASSN = new DataColumn("MD_PROP_ROLLDOWN_TO_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ROLLDOWN_TO_ASSN);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnMD_PROP_TYPE_ENUM = new DataColumn("MD_PROP_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_TYPE_ENUM);
			columnMD_PROP_IS_REQUIRED = new DataColumn("MD_PROP_IS_REQUIRED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_IS_REQUIRED);
			columnMD_PROP_IS_LEAF_NODE_ONLY = new DataColumn("MD_PROP_IS_LEAF_NODE_ONLY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_IS_LEAF_NODE_ONLY);
			columnMD_PROP_HAS_FORMULA = new DataColumn("MD_PROP_HAS_FORMULA", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_HAS_FORMULA);
			columnMD_PROP_HAS_GRAPHICAL_INDICATOR = new DataColumn("MD_PROP_HAS_GRAPHICAL_INDICATOR", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_HAS_GRAPHICAL_INDICATOR);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnPROJ_UID, columnMD_PROP_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnMD_ENT_TYPE_UID.AllowDBNull = false;
			columnMD_PROP_NAME.AllowDBNull = false;
			columnMD_PROP_NAME.MaxLength = 255;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldMetadataRow NewLocalCustomFieldMetadataRow()
		{
			return (LocalCustomFieldMetadataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LocalCustomFieldMetadataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LocalCustomFieldMetadataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LocalCustomFieldMetadataRowChanged != null)
			{
				this.LocalCustomFieldMetadataRowChanged(this, new LocalCustomFieldMetadataRowChangeEvent((LocalCustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LocalCustomFieldMetadataRowChanging != null)
			{
				this.LocalCustomFieldMetadataRowChanging(this, new LocalCustomFieldMetadataRowChangeEvent((LocalCustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LocalCustomFieldMetadataRowDeleted != null)
			{
				this.LocalCustomFieldMetadataRowDeleted(this, new LocalCustomFieldMetadataRowChangeEvent((LocalCustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LocalCustomFieldMetadataRowDeleting != null)
			{
				this.LocalCustomFieldMetadataRowDeleting(this, new LocalCustomFieldMetadataRowChangeEvent((LocalCustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLocalCustomFieldMetadataRow(LocalCustomFieldMetadataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LocalCustomFieldMetadataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class EnterpriseCustomFieldMetadataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_UID_SECONDARY;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnMD_PROP_ID_SECONDARY;

		private DataColumn columnMD_PROP_DEFAULT_VALUE;

		private DataColumn columnMD_ENT_TYPE_UID;

		private DataColumn columnMD_LOOKUP_TABLE_UID;

		private DataColumn columnMD_PROP_MAX_VALUES;

		private DataColumn columnMD_PROP_ROLLDOWN_TO_ASSN;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnMD_PROP_TYPE_ENUM;

		private DataColumn columnMD_PROP_IS_REQUIRED;

		private DataColumn columnMD_PROP_IS_LEAF_NODE_ONLY;

		private DataColumn columnMD_PROP_HAS_FORMULA;

		private DataColumn columnMD_PROP_HAS_GRAPHICAL_INDICATOR;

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
		public DataColumn MD_PROP_ID_SECONDARYColumn => columnMD_PROP_ID_SECONDARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_DEFAULT_VALUEColumn => columnMD_PROP_DEFAULT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_ENT_TYPE_UIDColumn => columnMD_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_LOOKUP_TABLE_UIDColumn => columnMD_LOOKUP_TABLE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_MAX_VALUESColumn => columnMD_PROP_MAX_VALUES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_ROLLDOWN_TO_ASSNColumn => columnMD_PROP_ROLLDOWN_TO_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_TYPE_ENUMColumn => columnMD_PROP_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IS_REQUIREDColumn => columnMD_PROP_IS_REQUIRED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IS_LEAF_NODE_ONLYColumn => columnMD_PROP_IS_LEAF_NODE_ONLY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_HAS_FORMULAColumn => columnMD_PROP_HAS_FORMULA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_HAS_GRAPHICAL_INDICATORColumn => columnMD_PROP_HAS_GRAPHICAL_INDICATOR;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldMetadataRow this[int index] => (EnterpriseCustomFieldMetadataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldMetadataRowChangeEventHandler EnterpriseCustomFieldMetadataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldMetadataRowChangeEventHandler EnterpriseCustomFieldMetadataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldMetadataRowChangeEventHandler EnterpriseCustomFieldMetadataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldMetadataRowChangeEventHandler EnterpriseCustomFieldMetadataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldMetadataDataTable()
		{
			base.TableName = "EnterpriseCustomFieldMetadata";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseCustomFieldMetadataDataTable(DataTable table)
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
		protected EnterpriseCustomFieldMetadataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEnterpriseCustomFieldMetadataRow(EnterpriseCustomFieldMetadataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldMetadataRow AddEnterpriseCustomFieldMetadataRow(Guid MD_PROP_UID, Guid MD_PROP_UID_SECONDARY, int MD_PROP_ID, int MD_PROP_ID_SECONDARY, Guid MD_PROP_DEFAULT_VALUE, Guid MD_ENT_TYPE_UID, Guid MD_LOOKUP_TABLE_UID, int MD_PROP_MAX_VALUES, bool MD_PROP_ROLLDOWN_TO_ASSN, string MD_PROP_NAME, byte MD_PROP_TYPE_ENUM, bool MD_PROP_IS_REQUIRED, bool MD_PROP_IS_LEAF_NODE_ONLY, bool MD_PROP_HAS_FORMULA, bool MD_PROP_HAS_GRAPHICAL_INDICATOR)
		{
			EnterpriseCustomFieldMetadataRow enterpriseCustomFieldMetadataRow = (EnterpriseCustomFieldMetadataRow)NewRow();
			object[] itemArray = new object[15]
			{
				MD_PROP_UID, MD_PROP_UID_SECONDARY, MD_PROP_ID, MD_PROP_ID_SECONDARY, MD_PROP_DEFAULT_VALUE, MD_ENT_TYPE_UID, MD_LOOKUP_TABLE_UID, MD_PROP_MAX_VALUES, MD_PROP_ROLLDOWN_TO_ASSN, MD_PROP_NAME,
				MD_PROP_TYPE_ENUM, MD_PROP_IS_REQUIRED, MD_PROP_IS_LEAF_NODE_ONLY, MD_PROP_HAS_FORMULA, MD_PROP_HAS_GRAPHICAL_INDICATOR
			};
			enterpriseCustomFieldMetadataRow.ItemArray = itemArray;
			base.Rows.Add(enterpriseCustomFieldMetadataRow);
			return enterpriseCustomFieldMetadataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldMetadataRow FindByMD_PROP_UID(Guid MD_PROP_UID)
		{
			return (EnterpriseCustomFieldMetadataRow)base.Rows.Find(new object[1] { MD_PROP_UID });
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
			EnterpriseCustomFieldMetadataDataTable enterpriseCustomFieldMetadataDataTable = (EnterpriseCustomFieldMetadataDataTable)base.Clone();
			enterpriseCustomFieldMetadataDataTable.InitVars();
			return enterpriseCustomFieldMetadataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EnterpriseCustomFieldMetadataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_UID_SECONDARY = base.Columns["MD_PROP_UID_SECONDARY"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnMD_PROP_ID_SECONDARY = base.Columns["MD_PROP_ID_SECONDARY"];
			columnMD_PROP_DEFAULT_VALUE = base.Columns["MD_PROP_DEFAULT_VALUE"];
			columnMD_ENT_TYPE_UID = base.Columns["MD_ENT_TYPE_UID"];
			columnMD_LOOKUP_TABLE_UID = base.Columns["MD_LOOKUP_TABLE_UID"];
			columnMD_PROP_MAX_VALUES = base.Columns["MD_PROP_MAX_VALUES"];
			columnMD_PROP_ROLLDOWN_TO_ASSN = base.Columns["MD_PROP_ROLLDOWN_TO_ASSN"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnMD_PROP_TYPE_ENUM = base.Columns["MD_PROP_TYPE_ENUM"];
			columnMD_PROP_IS_REQUIRED = base.Columns["MD_PROP_IS_REQUIRED"];
			columnMD_PROP_IS_LEAF_NODE_ONLY = base.Columns["MD_PROP_IS_LEAF_NODE_ONLY"];
			columnMD_PROP_HAS_FORMULA = base.Columns["MD_PROP_HAS_FORMULA"];
			columnMD_PROP_HAS_GRAPHICAL_INDICATOR = base.Columns["MD_PROP_HAS_GRAPHICAL_INDICATOR"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_UID_SECONDARY = new DataColumn("MD_PROP_UID_SECONDARY", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID_SECONDARY);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnMD_PROP_ID_SECONDARY = new DataColumn("MD_PROP_ID_SECONDARY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID_SECONDARY);
			columnMD_PROP_DEFAULT_VALUE = new DataColumn("MD_PROP_DEFAULT_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_DEFAULT_VALUE);
			columnMD_ENT_TYPE_UID = new DataColumn("MD_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_ENT_TYPE_UID);
			columnMD_LOOKUP_TABLE_UID = new DataColumn("MD_LOOKUP_TABLE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_LOOKUP_TABLE_UID);
			columnMD_PROP_MAX_VALUES = new DataColumn("MD_PROP_MAX_VALUES", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_MAX_VALUES);
			columnMD_PROP_ROLLDOWN_TO_ASSN = new DataColumn("MD_PROP_ROLLDOWN_TO_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ROLLDOWN_TO_ASSN);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnMD_PROP_TYPE_ENUM = new DataColumn("MD_PROP_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_TYPE_ENUM);
			columnMD_PROP_IS_REQUIRED = new DataColumn("MD_PROP_IS_REQUIRED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_IS_REQUIRED);
			columnMD_PROP_IS_LEAF_NODE_ONLY = new DataColumn("MD_PROP_IS_LEAF_NODE_ONLY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_IS_LEAF_NODE_ONLY);
			columnMD_PROP_HAS_FORMULA = new DataColumn("MD_PROP_HAS_FORMULA", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_HAS_FORMULA);
			columnMD_PROP_HAS_GRAPHICAL_INDICATOR = new DataColumn("MD_PROP_HAS_GRAPHICAL_INDICATOR", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_HAS_GRAPHICAL_INDICATOR);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMD_PROP_UID }, isPrimaryKey: true));
			columnMD_PROP_UID.AllowDBNull = false;
			columnMD_PROP_UID.Unique = true;
			columnMD_ENT_TYPE_UID.AllowDBNull = false;
			columnMD_PROP_NAME.AllowDBNull = false;
			columnMD_PROP_NAME.MaxLength = 255;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldMetadataRow NewEnterpriseCustomFieldMetadataRow()
		{
			return (EnterpriseCustomFieldMetadataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EnterpriseCustomFieldMetadataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EnterpriseCustomFieldMetadataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EnterpriseCustomFieldMetadataRowChanged != null)
			{
				this.EnterpriseCustomFieldMetadataRowChanged(this, new EnterpriseCustomFieldMetadataRowChangeEvent((EnterpriseCustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EnterpriseCustomFieldMetadataRowChanging != null)
			{
				this.EnterpriseCustomFieldMetadataRowChanging(this, new EnterpriseCustomFieldMetadataRowChangeEvent((EnterpriseCustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EnterpriseCustomFieldMetadataRowDeleted != null)
			{
				this.EnterpriseCustomFieldMetadataRowDeleted(this, new EnterpriseCustomFieldMetadataRowChangeEvent((EnterpriseCustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EnterpriseCustomFieldMetadataRowDeleting != null)
			{
				this.EnterpriseCustomFieldMetadataRowDeleting(this, new EnterpriseCustomFieldMetadataRowChangeEvent((EnterpriseCustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEnterpriseCustomFieldMetadataRow(EnterpriseCustomFieldMetadataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EnterpriseCustomFieldMetadataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class LocalLookupTableFullValuesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnLT_VALUE_FULL;

		private DataColumn columnLT_VALUE_DUR;

		private DataColumn columnLT_VALUE_NUM;

		private DataColumn columnLT_VALUE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_FULLColumn => columnLT_VALUE_FULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DURColumn => columnLT_VALUE_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_NUMColumn => columnLT_VALUE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DATEColumn => columnLT_VALUE_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalLookupTableFullValuesRow this[int index] => (LocalLookupTableFullValuesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalLookupTableFullValuesRowChangeEventHandler LocalLookupTableFullValuesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalLookupTableFullValuesRowChangeEventHandler LocalLookupTableFullValuesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalLookupTableFullValuesRowChangeEventHandler LocalLookupTableFullValuesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalLookupTableFullValuesRowChangeEventHandler LocalLookupTableFullValuesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalLookupTableFullValuesDataTable()
		{
			base.TableName = "LocalLookupTableFullValues";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LocalLookupTableFullValuesDataTable(DataTable table)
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
		protected LocalLookupTableFullValuesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLocalLookupTableFullValuesRow(LocalLookupTableFullValuesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalLookupTableFullValuesRow AddLocalLookupTableFullValuesRow(Guid PROJ_UID, Guid MD_PROP_UID, Guid CODE_VALUE, string LT_VALUE_FULL, int LT_VALUE_DUR, decimal LT_VALUE_NUM, DateTime LT_VALUE_DATE)
		{
			LocalLookupTableFullValuesRow localLookupTableFullValuesRow = (LocalLookupTableFullValuesRow)NewRow();
			object[] itemArray = new object[7] { PROJ_UID, MD_PROP_UID, CODE_VALUE, LT_VALUE_FULL, LT_VALUE_DUR, LT_VALUE_NUM, LT_VALUE_DATE };
			localLookupTableFullValuesRow.ItemArray = itemArray;
			base.Rows.Add(localLookupTableFullValuesRow);
			return localLookupTableFullValuesRow;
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
			LocalLookupTableFullValuesDataTable localLookupTableFullValuesDataTable = (LocalLookupTableFullValuesDataTable)base.Clone();
			localLookupTableFullValuesDataTable.InitVars();
			return localLookupTableFullValuesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LocalLookupTableFullValuesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnLT_VALUE_FULL = base.Columns["LT_VALUE_FULL"];
			columnLT_VALUE_DUR = base.Columns["LT_VALUE_DUR"];
			columnLT_VALUE_NUM = base.Columns["LT_VALUE_NUM"];
			columnLT_VALUE_DATE = base.Columns["LT_VALUE_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnLT_VALUE_FULL = new DataColumn("LT_VALUE_FULL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_FULL);
			columnLT_VALUE_DUR = new DataColumn("LT_VALUE_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DUR);
			columnLT_VALUE_NUM = new DataColumn("LT_VALUE_NUM", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_NUM);
			columnLT_VALUE_DATE = new DataColumn("LT_VALUE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DATE);
			columnPROJ_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnCODE_VALUE.AllowDBNull = false;
			columnLT_VALUE_FULL.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalLookupTableFullValuesRow NewLocalLookupTableFullValuesRow()
		{
			return (LocalLookupTableFullValuesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LocalLookupTableFullValuesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LocalLookupTableFullValuesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LocalLookupTableFullValuesRowChanged != null)
			{
				this.LocalLookupTableFullValuesRowChanged(this, new LocalLookupTableFullValuesRowChangeEvent((LocalLookupTableFullValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LocalLookupTableFullValuesRowChanging != null)
			{
				this.LocalLookupTableFullValuesRowChanging(this, new LocalLookupTableFullValuesRowChangeEvent((LocalLookupTableFullValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LocalLookupTableFullValuesRowDeleted != null)
			{
				this.LocalLookupTableFullValuesRowDeleted(this, new LocalLookupTableFullValuesRowChangeEvent((LocalLookupTableFullValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LocalLookupTableFullValuesRowDeleting != null)
			{
				this.LocalLookupTableFullValuesRowDeleting(this, new LocalLookupTableFullValuesRowChangeEvent((LocalLookupTableFullValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLocalLookupTableFullValuesRow(LocalLookupTableFullValuesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LocalLookupTableFullValuesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class EnterpriseLookupTableFullValuesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnMD_PROP_UID;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnLT_VALUE_FULL;

		private DataColumn columnLT_VALUE_DUR;

		private DataColumn columnLT_VALUE_NUM;

		private DataColumn columnLT_VALUE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_FULLColumn => columnLT_VALUE_FULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DURColumn => columnLT_VALUE_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_NUMColumn => columnLT_VALUE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DATEColumn => columnLT_VALUE_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseLookupTableFullValuesRow this[int index] => (EnterpriseLookupTableFullValuesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseLookupTableFullValuesRowChangeEventHandler EnterpriseLookupTableFullValuesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseLookupTableFullValuesRowChangeEventHandler EnterpriseLookupTableFullValuesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseLookupTableFullValuesRowChangeEventHandler EnterpriseLookupTableFullValuesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseLookupTableFullValuesRowChangeEventHandler EnterpriseLookupTableFullValuesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseLookupTableFullValuesDataTable()
		{
			base.TableName = "EnterpriseLookupTableFullValues";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseLookupTableFullValuesDataTable(DataTable table)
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
		protected EnterpriseLookupTableFullValuesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEnterpriseLookupTableFullValuesRow(EnterpriseLookupTableFullValuesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseLookupTableFullValuesRow AddEnterpriseLookupTableFullValuesRow(Guid MD_PROP_UID, Guid CODE_VALUE, string LT_VALUE_FULL, int LT_VALUE_DUR, decimal LT_VALUE_NUM, DateTime LT_VALUE_DATE)
		{
			EnterpriseLookupTableFullValuesRow enterpriseLookupTableFullValuesRow = (EnterpriseLookupTableFullValuesRow)NewRow();
			object[] itemArray = new object[6] { MD_PROP_UID, CODE_VALUE, LT_VALUE_FULL, LT_VALUE_DUR, LT_VALUE_NUM, LT_VALUE_DATE };
			enterpriseLookupTableFullValuesRow.ItemArray = itemArray;
			base.Rows.Add(enterpriseLookupTableFullValuesRow);
			return enterpriseLookupTableFullValuesRow;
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
			EnterpriseLookupTableFullValuesDataTable enterpriseLookupTableFullValuesDataTable = (EnterpriseLookupTableFullValuesDataTable)base.Clone();
			enterpriseLookupTableFullValuesDataTable.InitVars();
			return enterpriseLookupTableFullValuesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EnterpriseLookupTableFullValuesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnLT_VALUE_FULL = base.Columns["LT_VALUE_FULL"];
			columnLT_VALUE_DUR = base.Columns["LT_VALUE_DUR"];
			columnLT_VALUE_NUM = base.Columns["LT_VALUE_NUM"];
			columnLT_VALUE_DATE = base.Columns["LT_VALUE_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnLT_VALUE_FULL = new DataColumn("LT_VALUE_FULL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_FULL);
			columnLT_VALUE_DUR = new DataColumn("LT_VALUE_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DUR);
			columnLT_VALUE_NUM = new DataColumn("LT_VALUE_NUM", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_NUM);
			columnLT_VALUE_DATE = new DataColumn("LT_VALUE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DATE);
			columnMD_PROP_UID.AllowDBNull = false;
			columnCODE_VALUE.AllowDBNull = false;
			columnLT_VALUE_FULL.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseLookupTableFullValuesRow NewEnterpriseLookupTableFullValuesRow()
		{
			return (EnterpriseLookupTableFullValuesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EnterpriseLookupTableFullValuesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EnterpriseLookupTableFullValuesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EnterpriseLookupTableFullValuesRowChanged != null)
			{
				this.EnterpriseLookupTableFullValuesRowChanged(this, new EnterpriseLookupTableFullValuesRowChangeEvent((EnterpriseLookupTableFullValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EnterpriseLookupTableFullValuesRowChanging != null)
			{
				this.EnterpriseLookupTableFullValuesRowChanging(this, new EnterpriseLookupTableFullValuesRowChangeEvent((EnterpriseLookupTableFullValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EnterpriseLookupTableFullValuesRowDeleted != null)
			{
				this.EnterpriseLookupTableFullValuesRowDeleted(this, new EnterpriseLookupTableFullValuesRowChangeEvent((EnterpriseLookupTableFullValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EnterpriseLookupTableFullValuesRowDeleting != null)
			{
				this.EnterpriseLookupTableFullValuesRowDeleting(this, new EnterpriseLookupTableFullValuesRowChangeEvent((EnterpriseLookupTableFullValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEnterpriseLookupTableFullValuesRow(EnterpriseLookupTableFullValuesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EnterpriseLookupTableFullValuesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class GroupedFieldAccessInfoDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnWFIELD_GROUP;

		private DataColumn columnWFAC_FIELD_ACCESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_GROUPColumn => columnWFIELD_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFAC_FIELD_ACCESSColumn => columnWFAC_FIELD_ACCESS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessInfoRow this[int index] => (GroupedFieldAccessInfoRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupedFieldAccessInfoRowChangeEventHandler GroupedFieldAccessInfoRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupedFieldAccessInfoRowChangeEventHandler GroupedFieldAccessInfoRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupedFieldAccessInfoRowChangeEventHandler GroupedFieldAccessInfoRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupedFieldAccessInfoRowChangeEventHandler GroupedFieldAccessInfoRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessInfoDataTable()
		{
			base.TableName = "GroupedFieldAccessInfo";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupedFieldAccessInfoDataTable(DataTable table)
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
		protected GroupedFieldAccessInfoDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGroupedFieldAccessInfoRow(GroupedFieldAccessInfoRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessInfoRow AddGroupedFieldAccessInfoRow(Guid PROJ_UID, int WFIELD_GROUP, int WFAC_FIELD_ACCESS)
		{
			GroupedFieldAccessInfoRow groupedFieldAccessInfoRow = (GroupedFieldAccessInfoRow)NewRow();
			object[] itemArray = new object[3] { PROJ_UID, WFIELD_GROUP, WFAC_FIELD_ACCESS };
			groupedFieldAccessInfoRow.ItemArray = itemArray;
			base.Rows.Add(groupedFieldAccessInfoRow);
			return groupedFieldAccessInfoRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessInfoRow FindByPROJ_UIDWFIELD_GROUP(Guid PROJ_UID, int WFIELD_GROUP)
		{
			return (GroupedFieldAccessInfoRow)base.Rows.Find(new object[2] { PROJ_UID, WFIELD_GROUP });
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
			GroupedFieldAccessInfoDataTable groupedFieldAccessInfoDataTable = (GroupedFieldAccessInfoDataTable)base.Clone();
			groupedFieldAccessInfoDataTable.InitVars();
			return groupedFieldAccessInfoDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GroupedFieldAccessInfoDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnWFIELD_GROUP = base.Columns["WFIELD_GROUP"];
			columnWFAC_FIELD_ACCESS = base.Columns["WFAC_FIELD_ACCESS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnWFIELD_GROUP = new DataColumn("WFIELD_GROUP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_GROUP);
			columnWFAC_FIELD_ACCESS = new DataColumn("WFAC_FIELD_ACCESS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFAC_FIELD_ACCESS);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnPROJ_UID, columnWFIELD_GROUP }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnWFIELD_GROUP.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessInfoRow NewGroupedFieldAccessInfoRow()
		{
			return (GroupedFieldAccessInfoRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GroupedFieldAccessInfoRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GroupedFieldAccessInfoRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GroupedFieldAccessInfoRowChanged != null)
			{
				this.GroupedFieldAccessInfoRowChanged(this, new GroupedFieldAccessInfoRowChangeEvent((GroupedFieldAccessInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GroupedFieldAccessInfoRowChanging != null)
			{
				this.GroupedFieldAccessInfoRowChanging(this, new GroupedFieldAccessInfoRowChangeEvent((GroupedFieldAccessInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GroupedFieldAccessInfoRowDeleted != null)
			{
				this.GroupedFieldAccessInfoRowDeleted(this, new GroupedFieldAccessInfoRowChangeEvent((GroupedFieldAccessInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GroupedFieldAccessInfoRowDeleting != null)
			{
				this.GroupedFieldAccessInfoRowDeleting(this, new GroupedFieldAccessInfoRowChangeEvent((GroupedFieldAccessInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGroupedFieldAccessInfoRow(GroupedFieldAccessInfoRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GroupedFieldAccessInfoDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
	public class EnterpriseCustomFieldAccessInfoDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnWFAC_FIELD_ACCESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFAC_FIELD_ACCESSColumn => columnWFAC_FIELD_ACCESS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessInfoRow this[int index] => (EnterpriseCustomFieldAccessInfoRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldAccessInfoRowChangeEventHandler EnterpriseCustomFieldAccessInfoRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldAccessInfoRowChangeEventHandler EnterpriseCustomFieldAccessInfoRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldAccessInfoRowChangeEventHandler EnterpriseCustomFieldAccessInfoRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldAccessInfoRowChangeEventHandler EnterpriseCustomFieldAccessInfoRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessInfoDataTable()
		{
			base.TableName = "EnterpriseCustomFieldAccessInfo";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseCustomFieldAccessInfoDataTable(DataTable table)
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
		protected EnterpriseCustomFieldAccessInfoDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEnterpriseCustomFieldAccessInfoRow(EnterpriseCustomFieldAccessInfoRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessInfoRow AddEnterpriseCustomFieldAccessInfoRow(Guid PROJ_UID, Guid MD_PROP_UID, int WFAC_FIELD_ACCESS)
		{
			EnterpriseCustomFieldAccessInfoRow enterpriseCustomFieldAccessInfoRow = (EnterpriseCustomFieldAccessInfoRow)NewRow();
			object[] itemArray = new object[3] { PROJ_UID, MD_PROP_UID, WFAC_FIELD_ACCESS };
			enterpriseCustomFieldAccessInfoRow.ItemArray = itemArray;
			base.Rows.Add(enterpriseCustomFieldAccessInfoRow);
			return enterpriseCustomFieldAccessInfoRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessInfoRow FindByPROJ_UIDMD_PROP_UID(Guid PROJ_UID, Guid MD_PROP_UID)
		{
			return (EnterpriseCustomFieldAccessInfoRow)base.Rows.Find(new object[2] { PROJ_UID, MD_PROP_UID });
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
			EnterpriseCustomFieldAccessInfoDataTable enterpriseCustomFieldAccessInfoDataTable = (EnterpriseCustomFieldAccessInfoDataTable)base.Clone();
			enterpriseCustomFieldAccessInfoDataTable.InitVars();
			return enterpriseCustomFieldAccessInfoDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EnterpriseCustomFieldAccessInfoDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnWFAC_FIELD_ACCESS = base.Columns["WFAC_FIELD_ACCESS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnWFAC_FIELD_ACCESS = new DataColumn("WFAC_FIELD_ACCESS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFAC_FIELD_ACCESS);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnPROJ_UID, columnMD_PROP_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessInfoRow NewEnterpriseCustomFieldAccessInfoRow()
		{
			return (EnterpriseCustomFieldAccessInfoRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EnterpriseCustomFieldAccessInfoRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EnterpriseCustomFieldAccessInfoRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EnterpriseCustomFieldAccessInfoRowChanged != null)
			{
				this.EnterpriseCustomFieldAccessInfoRowChanged(this, new EnterpriseCustomFieldAccessInfoRowChangeEvent((EnterpriseCustomFieldAccessInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EnterpriseCustomFieldAccessInfoRowChanging != null)
			{
				this.EnterpriseCustomFieldAccessInfoRowChanging(this, new EnterpriseCustomFieldAccessInfoRowChangeEvent((EnterpriseCustomFieldAccessInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EnterpriseCustomFieldAccessInfoRowDeleted != null)
			{
				this.EnterpriseCustomFieldAccessInfoRowDeleted(this, new EnterpriseCustomFieldAccessInfoRowChangeEvent((EnterpriseCustomFieldAccessInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EnterpriseCustomFieldAccessInfoRowDeleting != null)
			{
				this.EnterpriseCustomFieldAccessInfoRowDeleting(this, new EnterpriseCustomFieldAccessInfoRowChangeEvent((EnterpriseCustomFieldAccessInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEnterpriseCustomFieldAccessInfoRow(EnterpriseCustomFieldAccessInfoRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingDataSet statusingDataSet = new StatusingDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EnterpriseCustomFieldAccessInfoDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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

	public class AssignmentsRow : DataRow
	{
		private AssignmentsDataTable tableAssignments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignments.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.TASK_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableAssignments.RES_UIDColumn];
			}
			set
			{
				base[tableAssignments.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WRES_UID_MANAGER
		{
			get
			{
				return (Guid)base[tableAssignments.WRES_UID_MANAGERColumn];
			}
			set
			{
				base[tableAssignments.WRES_UID_MANAGERColumn] = value;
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
					return (Guid)base[tableAssignments.RES_UID_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_UID_OWNER' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.RES_UID_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableAssignments.TASK_UIDColumn];
			}
			set
			{
				base[tableAssignments.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_REG_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REG_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_REG_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_OVT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_REM_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_REM_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_REM_OVT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_REM_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_ACT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_ACT_OVT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_ACT_OVT_WORKColumn] = value;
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
					return (DateTime)base[tableAssignments.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_START_DATEColumn] = value;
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
					return (DateTime)base[tableAssignments.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_FINISH_DATEColumn] = value;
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
					return (DateTime)base[tableAssignments.ASSN_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_STOP_DATE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_STOP_DATEColumn] = value;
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
					return (DateTime)base[tableAssignments.ASSN_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESUME_DATE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_RESUME_DATEColumn] = value;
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
					return (DateTime)base[tableAssignments.ASSN_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_START' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_ACT_STARTColumn] = value;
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
					return (DateTime)base[tableAssignments.ASSN_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_FINISH' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_ACT_FINISHColumn] = value;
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
					return (int)base[tableAssignments.ASSN_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DELAY' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_DELAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_OVT_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_REM_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_REM_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_REM_OVT_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_REM_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_ACT_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_ACT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_ACT_OVT_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_ACT_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_BUDGET_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BUDGET_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_BUDGET_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_BUDGET_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BUDGET_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] ASSN_CONTOUR_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableAssignments.ASSN_CONTOUR_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CONTOUR_DATA' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_CONTOUR_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_DELEG_PENDING
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.WASSN_DELEG_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_DELEG_PENDING' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_DELEG_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_TASK_MANAGEMENT_FLAGS
		{
			get
			{
				try
				{
					return (int)base[tableAssignments.ASSN_TASK_MANAGEMENT_FLAGSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TASK_MANAGEMENT_FLAGS' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_TASK_MANAGEMENT_FLAGSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_UPDATE_TRACKING_MODE
		{
			get
			{
				try
				{
					return (int)base[tableAssignments.WASSN_UPDATE_TRACKING_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_TRACKING_MODE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_UPDATE_TRACKING_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_PCT_WORK_COMPLETE
		{
			get
			{
				try
				{
					return (short)base[tableAssignments.ASSN_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PCT_WORK_COMPLETE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_PCT_WORK_COMPLETEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_UNITS
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.ASSN_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UNITS' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_UNITSColumn] = value;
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
					return (int)base[tableAssignments.ASSN_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_LEVELING_DELAY' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_LEVELING_DELAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_COST_RATE_TABLE
		{
			get
			{
				try
				{
					return (short)base[tableAssignments.ASSN_COST_RATE_TABLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_RATE_TABLE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_COST_RATE_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WASSN_SEND_UPDATE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignments.WASSN_SEND_UPDATE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_SEND_UPDATE_DATE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_SEND_UPDATE_DATEColumn] = value;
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
					return (bool)base[tableAssignments.ASSN_IS_CONFIRMEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_CONFIRMED' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_IS_CONFIRMEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_COST_IS_VALID
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.ASSN_COST_IS_VALIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_IS_VALID' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_COST_IS_VALIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_DELETED_IN_PROJ
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.WASSN_DELETED_IN_PROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_DELETED_IN_PROJ' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_DELETED_IN_PROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_IS_NEW_ASSN
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.WASSN_IS_NEW_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_IS_NEW_ASSN' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_IS_NEW_ASSNColumn] = value;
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
					return (bool)base[tableAssignments.ASSN_RESPONSE_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESPONSE_PENDING' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_RESPONSE_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WASSN_ACTUALS_PENDING
		{
			get
			{
				try
				{
					return (byte)base[tableAssignments.WASSN_ACTUALS_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_ACTUALS_PENDING' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_ACTUALS_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_SEND_UPDATE_NEEDED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.WASSN_SEND_UPDATE_NEEDEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_SEND_UPDATE_NEEDED' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_SEND_UPDATE_NEEDEDColumn] = value;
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
					return (DateTime)base[tableAssignments.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WASSN_COMMENTS
		{
			get
			{
				try
				{
					return (string)base[tableAssignments.WASSN_COMMENTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_COMMENTS' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_COMMENTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_MGR_UPDATED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.WASSN_MGR_UPDATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_MGR_UPDATED' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_MGR_UPDATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_UPDATE_CONFLICT
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.WASSN_UPDATE_CONFLICTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_CONFLICT' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_UPDATE_CONFLICTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WASSN_REMOVED_BY_RES
		{
			get
			{
				try
				{
					return (byte)base[tableAssignments.WASSN_REMOVED_BY_RESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_REMOVED_BY_RES' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_REMOVED_BY_RESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_LOCKDOWN_BY_MANAGER
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.WASSN_LOCKDOWN_BY_MANAGERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_LOCKDOWN_BY_MANAGER' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.WASSN_LOCKDOWN_BY_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_IS_CONFIRMED1
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.ASSN_IS_CONFIRMED1Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_CONFIRMED1' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_IS_CONFIRMED1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_SYS_IGNORE_RES_CAL
		{
			get
			{
				try
				{
					return (bool)base[tableAssignments.ASSN_SYS_IGNORE_RES_CALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_SYS_IGNORE_RES_CAL' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.ASSN_SYS_IGNORE_RES_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableAssignments.ASSN_UIDColumn];
			}
			set
			{
				base[tableAssignments.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAssignments.PROJ_UIDColumn];
			}
			set
			{
				base[tableAssignments.PROJ_UIDColumn] = value;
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
					return (string)base[tableAssignments.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.PROJ_NAMEColumn] = value;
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
					return (bool)base[tableAssignments.TASK_IS_SUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_SUMMARY' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.TASK_IS_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_TYPE
		{
			get
			{
				return (int)base[tableAssignments.PROJ_TYPEColumn];
			}
			set
			{
				base[tableAssignments.PROJ_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AB_BASE_BUDGET_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.AB_BASE_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_BASE_BUDGET_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.AB_BASE_BUDGET_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AB_BASE_BUDGET_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.AB_BASE_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_BASE_BUDGET_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.AB_BASE_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AB_BASE_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignments.AB_BASE_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_BASE_FINISH' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.AB_BASE_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AB_BASE_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.AB_BASE_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_BASE_WORK' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.AB_BASE_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AB_BASE_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignments.AB_BASE_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_BASE_COST' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.AB_BASE_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AB_BASE_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignments.AB_BASE_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_BASE_START' in table 'Assignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignments.AB_BASE_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignments = (AssignmentsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableAssignments.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableAssignments.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_UID_OWNERNull()
		{
			return IsNull(tableAssignments.RES_UID_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_UID_OWNERNull()
		{
			base[tableAssignments.RES_UID_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tableAssignments.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tableAssignments.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REG_WORKNull()
		{
			return IsNull(tableAssignments.ASSN_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REG_WORKNull()
		{
			base[tableAssignments.ASSN_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_WORKNull()
		{
			return IsNull(tableAssignments.ASSN_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_WORKNull()
		{
			base[tableAssignments.ASSN_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_WORKNull()
		{
			return IsNull(tableAssignments.ASSN_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_WORKNull()
		{
			base[tableAssignments.ASSN_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_WORKNull()
		{
			return IsNull(tableAssignments.ASSN_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_WORKNull()
		{
			base[tableAssignments.ASSN_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_WORKNull()
		{
			return IsNull(tableAssignments.ASSN_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_WORKNull()
		{
			base[tableAssignments.ASSN_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_WORKNull()
		{
			return IsNull(tableAssignments.ASSN_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_WORKNull()
		{
			base[tableAssignments.ASSN_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tableAssignments.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tableAssignments.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tableAssignments.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tableAssignments.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_STOP_DATENull()
		{
			return IsNull(tableAssignments.ASSN_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_STOP_DATENull()
		{
			base[tableAssignments.ASSN_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESUME_DATENull()
		{
			return IsNull(tableAssignments.ASSN_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESUME_DATENull()
		{
			base[tableAssignments.ASSN_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_STARTNull()
		{
			return IsNull(tableAssignments.ASSN_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_STARTNull()
		{
			base[tableAssignments.ASSN_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_FINISHNull()
		{
			return IsNull(tableAssignments.ASSN_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_FINISHNull()
		{
			base[tableAssignments.ASSN_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DELAYNull()
		{
			return IsNull(tableAssignments.ASSN_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DELAYNull()
		{
			base[tableAssignments.ASSN_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COSTNull()
		{
			return IsNull(tableAssignments.ASSN_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COSTNull()
		{
			base[tableAssignments.ASSN_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_COSTNull()
		{
			return IsNull(tableAssignments.ASSN_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_COSTNull()
		{
			base[tableAssignments.ASSN_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_COSTNull()
		{
			return IsNull(tableAssignments.ASSN_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_COSTNull()
		{
			base[tableAssignments.ASSN_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_COSTNull()
		{
			return IsNull(tableAssignments.ASSN_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_COSTNull()
		{
			base[tableAssignments.ASSN_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_COSTNull()
		{
			return IsNull(tableAssignments.ASSN_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_COSTNull()
		{
			base[tableAssignments.ASSN_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_COSTNull()
		{
			return IsNull(tableAssignments.ASSN_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_COSTNull()
		{
			base[tableAssignments.ASSN_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BUDGET_WORKNull()
		{
			return IsNull(tableAssignments.ASSN_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BUDGET_WORKNull()
		{
			base[tableAssignments.ASSN_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BUDGET_COSTNull()
		{
			return IsNull(tableAssignments.ASSN_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BUDGET_COSTNull()
		{
			base[tableAssignments.ASSN_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CONTOUR_DATANull()
		{
			return IsNull(tableAssignments.ASSN_CONTOUR_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CONTOUR_DATANull()
		{
			base[tableAssignments.ASSN_CONTOUR_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_DELEG_PENDINGNull()
		{
			return IsNull(tableAssignments.WASSN_DELEG_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_DELEG_PENDINGNull()
		{
			base[tableAssignments.WASSN_DELEG_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TASK_MANAGEMENT_FLAGSNull()
		{
			return IsNull(tableAssignments.ASSN_TASK_MANAGEMENT_FLAGSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TASK_MANAGEMENT_FLAGSNull()
		{
			base[tableAssignments.ASSN_TASK_MANAGEMENT_FLAGSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_TRACKING_MODENull()
		{
			return IsNull(tableAssignments.WASSN_UPDATE_TRACKING_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_TRACKING_MODENull()
		{
			base[tableAssignments.WASSN_UPDATE_TRACKING_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PCT_WORK_COMPLETENull()
		{
			return IsNull(tableAssignments.ASSN_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PCT_WORK_COMPLETENull()
		{
			base[tableAssignments.ASSN_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UNITSNull()
		{
			return IsNull(tableAssignments.ASSN_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UNITSNull()
		{
			base[tableAssignments.ASSN_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_LEVELING_DELAYNull()
		{
			return IsNull(tableAssignments.ASSN_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_LEVELING_DELAYNull()
		{
			base[tableAssignments.ASSN_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_RATE_TABLENull()
		{
			return IsNull(tableAssignments.ASSN_COST_RATE_TABLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_RATE_TABLENull()
		{
			base[tableAssignments.ASSN_COST_RATE_TABLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_SEND_UPDATE_DATENull()
		{
			return IsNull(tableAssignments.WASSN_SEND_UPDATE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_SEND_UPDATE_DATENull()
		{
			base[tableAssignments.WASSN_SEND_UPDATE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_CONFIRMEDNull()
		{
			return IsNull(tableAssignments.ASSN_IS_CONFIRMEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_CONFIRMEDNull()
		{
			base[tableAssignments.ASSN_IS_CONFIRMEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_IS_VALIDNull()
		{
			return IsNull(tableAssignments.ASSN_COST_IS_VALIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_IS_VALIDNull()
		{
			base[tableAssignments.ASSN_COST_IS_VALIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_DELETED_IN_PROJNull()
		{
			return IsNull(tableAssignments.WASSN_DELETED_IN_PROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_DELETED_IN_PROJNull()
		{
			base[tableAssignments.WASSN_DELETED_IN_PROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_IS_NEW_ASSNNull()
		{
			return IsNull(tableAssignments.WASSN_IS_NEW_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_IS_NEW_ASSNNull()
		{
			base[tableAssignments.WASSN_IS_NEW_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESPONSE_PENDINGNull()
		{
			return IsNull(tableAssignments.ASSN_RESPONSE_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESPONSE_PENDINGNull()
		{
			base[tableAssignments.ASSN_RESPONSE_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_ACTUALS_PENDINGNull()
		{
			return IsNull(tableAssignments.WASSN_ACTUALS_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_ACTUALS_PENDINGNull()
		{
			base[tableAssignments.WASSN_ACTUALS_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_SEND_UPDATE_NEEDEDNull()
		{
			return IsNull(tableAssignments.WASSN_SEND_UPDATE_NEEDEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_SEND_UPDATE_NEEDEDNull()
		{
			base[tableAssignments.WASSN_SEND_UPDATE_NEEDEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableAssignments.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableAssignments.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_COMMENTSNull()
		{
			return IsNull(tableAssignments.WASSN_COMMENTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_COMMENTSNull()
		{
			base[tableAssignments.WASSN_COMMENTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_MGR_UPDATEDNull()
		{
			return IsNull(tableAssignments.WASSN_MGR_UPDATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_MGR_UPDATEDNull()
		{
			base[tableAssignments.WASSN_MGR_UPDATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_CONFLICTNull()
		{
			return IsNull(tableAssignments.WASSN_UPDATE_CONFLICTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_CONFLICTNull()
		{
			base[tableAssignments.WASSN_UPDATE_CONFLICTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_REMOVED_BY_RESNull()
		{
			return IsNull(tableAssignments.WASSN_REMOVED_BY_RESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_REMOVED_BY_RESNull()
		{
			base[tableAssignments.WASSN_REMOVED_BY_RESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_LOCKDOWN_BY_MANAGERNull()
		{
			return IsNull(tableAssignments.WASSN_LOCKDOWN_BY_MANAGERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_LOCKDOWN_BY_MANAGERNull()
		{
			base[tableAssignments.WASSN_LOCKDOWN_BY_MANAGERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_CONFIRMED1Null()
		{
			return IsNull(tableAssignments.ASSN_IS_CONFIRMED1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_CONFIRMED1Null()
		{
			base[tableAssignments.ASSN_IS_CONFIRMED1Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_SYS_IGNORE_RES_CALNull()
		{
			return IsNull(tableAssignments.ASSN_SYS_IGNORE_RES_CALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_SYS_IGNORE_RES_CALNull()
		{
			base[tableAssignments.ASSN_SYS_IGNORE_RES_CALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableAssignments.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableAssignments.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_SUMMARYNull()
		{
			return IsNull(tableAssignments.TASK_IS_SUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_SUMMARYNull()
		{
			base[tableAssignments.TASK_IS_SUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_BASE_BUDGET_WORKNull()
		{
			return IsNull(tableAssignments.AB_BASE_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_BASE_BUDGET_WORKNull()
		{
			base[tableAssignments.AB_BASE_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_BASE_BUDGET_COSTNull()
		{
			return IsNull(tableAssignments.AB_BASE_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_BASE_BUDGET_COSTNull()
		{
			base[tableAssignments.AB_BASE_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_BASE_FINISHNull()
		{
			return IsNull(tableAssignments.AB_BASE_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_BASE_FINISHNull()
		{
			base[tableAssignments.AB_BASE_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_BASE_WORKNull()
		{
			return IsNull(tableAssignments.AB_BASE_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_BASE_WORKNull()
		{
			base[tableAssignments.AB_BASE_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_BASE_COSTNull()
		{
			return IsNull(tableAssignments.AB_BASE_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_BASE_COSTNull()
		{
			base[tableAssignments.AB_BASE_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_BASE_STARTNull()
		{
			return IsNull(tableAssignments.AB_BASE_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_BASE_STARTNull()
		{
			base[tableAssignments.AB_BASE_STARTColumn] = Convert.DBNull;
		}
	}

	public class TasksRow : DataRow
	{
		private TasksDataTable tableTasks;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_CAL_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTasks.TASK_CAL_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CAL_UID' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_CAL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableTasks.TASK_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_WORKColumn] = value;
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
					return (decimal)base[tableTasks.TASK_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REG_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_REG_WORKColumn] = value;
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
					return (decimal)base[tableTasks.TASK_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_OVT_WORKColumn] = value;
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
					return (decimal)base[tableTasks.TASK_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_REM_WORKColumn] = value;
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
					return (decimal)base[tableTasks.TASK_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_REM_OVT_WORKColumn] = value;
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
					return (decimal)base[tableTasks.TASK_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_ACT_WORKColumn] = value;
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
					return (decimal)base[tableTasks.TASK_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_ACT_OVT_WORKColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_SCHED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_START' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_SCHED_STARTColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_SCHED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_FINISH' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_SCHED_FINISHColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_STOP_DATE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_STOP_DATEColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_RESUME_DATE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_RESUME_DATEColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_START' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_ACT_STARTColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_FINISH' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_ACT_FINISHColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_CONSTRAINT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_DATE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_CONSTRAINT_DATEColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_DEADLINEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DEADLINE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_DEADLINEColumn] = value;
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
					return (int)base[tableTasks.TASK_SCHED_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_SCHED_DURColumn] = value;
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
					return (int)base[tableTasks.TASK_ACT_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_DUR' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_ACT_DURColumn] = value;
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
					return (int)base[tableTasks.TASK_REM_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_DUR' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_REM_DURColumn] = value;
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
					return (int)base[tableTasks.TASK_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_LEVELING_DELAYColumn] = value;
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
					return (decimal)base[tableTasks.TASK_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_COSTColumn] = value;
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
					return (decimal)base[tableTasks.TASK_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_OVT_COSTColumn] = value;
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
					return (decimal)base[tableTasks.TASK_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_REM_COSTColumn] = value;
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
					return (decimal)base[tableTasks.TASK_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_REM_OVT_COSTColumn] = value;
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
					return (decimal)base[tableTasks.TASK_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_ACT_COSTColumn] = value;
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
					return (decimal)base[tableTasks.TASK_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_ACT_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_BUDGET_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableTasks.TASK_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_BUDGET_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_BUDGET_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableTasks.TASK_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_BUDGET_COSTColumn] = value;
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
					return (short)base[tableTasks.TASK_CONSTRAINT_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_TYPE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_CONSTRAINT_TYPEColumn] = value;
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
					return (string)base[tableTasks.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_NAMEColumn] = value;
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
					return (decimal)base[tableTasks.TASK_OPTINDXColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OPTINDX' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_OPTINDXColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUMMARY
		{
			get
			{
				return (bool)base[tableTasks.TASK_IS_SUMMARYColumn];
			}
			set
			{
				base[tableTasks.TASK_IS_SUMMARYColumn] = value;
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
					return (short)base[tableTasks.TASK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TYPE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUBPROJ
		{
			get
			{
				return (bool)base[tableTasks.TASK_IS_SUBPROJColumn];
			}
			set
			{
				base[tableTasks.TASK_IS_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MILESTONE
		{
			get
			{
				return (bool)base[tableTasks.TASK_IS_MILESTONEColumn];
			}
			set
			{
				base[tableTasks.TASK_IS_MILESTONEColumn] = value;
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
					return (short)base[tableTasks.TASK_SCHED_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR_FMT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_SCHED_DUR_FMTColumn] = value;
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
					return (Guid)base[tableTasks.TASK_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PARENT_UID' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_PARENT_UIDColumn] = value;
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
					return (short)base[tableTasks.TASK_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_COMP' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_PCT_COMPColumn] = value;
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
					return (short)base[tableTasks.TASK_PCT_WORK_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_WORK_COMP' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_PCT_WORK_COMPColumn] = value;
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
					return (short)base[tableTasks.TASK_PHY_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PHY_PCT_COMP' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_PHY_PCT_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_ROLLUP_ASSN
		{
			get
			{
				return (bool)base[tableTasks.TASK_IS_ROLLUP_ASSNColumn];
			}
			set
			{
				base[tableTasks.TASK_IS_ROLLUP_ASSNColumn] = value;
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
					return (bool)base[tableTasks.TASK_COST_IS_VALIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST_IS_VALID' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_COST_IS_VALIDColumn] = value;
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
					return (decimal)base[tableTasks.TASK_FIXED_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_FIXED_COSTColumn] = value;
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
					return (short)base[tableTasks.TASK_FIXED_COST_ACCRUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST_ACCRUAL' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_FIXED_COST_ACCRUALColumn] = value;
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
					return (byte[])base[tableTasks.TASK_RTF_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_RTF_NOTES' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_RTF_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_PUBLISHED_UID
		{
			get
			{
				return (Guid)base[tableTasks.TASK_PUBLISHED_UIDColumn];
			}
			set
			{
				base[tableTasks.TASK_PUBLISHED_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MARKED
		{
			get
			{
				return (bool)base[tableTasks.TASK_IS_MARKEDColumn];
			}
			set
			{
				base[tableTasks.TASK_IS_MARKEDColumn] = value;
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
					return (short)base[tableTasks.TASK_OUTLINE_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_LEVEL' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_OUTLINE_LEVELColumn] = value;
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
					return (string)base[tableTasks.TASK_OUTLINE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_NUM' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_OUTLINE_NUMColumn] = value;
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
					return (int)base[tableTasks.TASK_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ID' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_WINPROJ_UNIQUE_ID
		{
			get
			{
				try
				{
					return (int)base[tableTasks.TASK_WINPROJ_UNIQUE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WINPROJ_UNIQUE_ID' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_WINPROJ_UNIQUE_IDColumn] = value;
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
					return (string)base[tableTasks.TASK_WBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WBS' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_WBSColumn] = value;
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
					return (int)base[tableTasks.WOBJ_ISSUE_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_ISSUE_REF_CNT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.WOBJ_ISSUE_REF_CNTColumn] = value;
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
					return (int)base[tableTasks.WOBJ_DOC_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_DOC_REF_CNT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.WOBJ_DOC_REF_CNTColumn] = value;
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
					return (int)base[tableTasks.WOBJ_RISK_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_RISK_REF_CNT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.WOBJ_RISK_REF_CNTColumn] = value;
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
					return (int)base[tableTasks.WOBJ_OTHER_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_OTHER_REF_CNT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.WOBJ_OTHER_REF_CNTColumn] = value;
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
					return (bool)base[tableTasks.TASK_IGNORES_RES_CALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IGNORES_RES_CAL' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_IGNORES_RES_CALColumn] = value;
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
					return (int)base[tableTasks.TASK_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRIORITY' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_PRIORITYColumn] = value;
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
					return (bool)base[tableTasks.TASK_IS_ROLLED_UPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_ROLLED_UP' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_IS_ROLLED_UPColumn] = value;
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
					return (bool)base[tableTasks.TASK_IS_EFFORT_DRIVENColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_EFFORT_DRIVEN' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_IS_EFFORT_DRIVENColumn] = value;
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
					return (bool)base[tableTasks.TASK_IS_EXTERNALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_EXTERNAL' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_IS_EXTERNALColumn] = value;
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
					return (bool)base[tableTasks.TASK_LEVELING_ADJUSTS_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_ADJUSTS_ASSN' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_LEVELING_ADJUSTS_ASSNColumn] = value;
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
					return (bool)base[tableTasks.TASK_IS_ACTIVEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_ACTIVE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_IS_ACTIVEColumn] = value;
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
					return (bool)base[tableTasks.TASK_IS_MANUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MANUAL' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_IS_MANUALColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_DATE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_START_DATEColumn] = value;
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
					return (DateTime)base[tableTasks.TASK_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_DATE' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_FINISH_DATEColumn] = value;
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
					return (int)base[tableTasks.TASK_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_DURColumn] = value;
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
					return (short)base[tableTasks.TASK_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_FMT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_DUR_FMTColumn] = value;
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
					return (string)base[tableTasks.TASK_START_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_TXT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_START_TXTColumn] = value;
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
					return (string)base[tableTasks.TASK_FINISH_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_TXT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_FINISH_TXTColumn] = value;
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
					return (string)base[tableTasks.TASK_DUR_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_TXT' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_DUR_TXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HIERARCHY
		{
			get
			{
				try
				{
					return (string)base[tableTasks.TASK_HIERARCHYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HIERARCHY' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TASK_HIERARCHYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableTasks.TASK_UIDColumn];
			}
			set
			{
				base[tableTasks.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableTasks.PROJ_UIDColumn];
			}
			set
			{
				base[tableTasks.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TB_BASE_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableTasks.TB_BASE_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TB_BASE_BUDGET_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableTasks.TB_BASE_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_BUDGET_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_BUDGET_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TB_BASE_BUDGET_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableTasks.TB_BASE_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_BUDGET_COST' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TB_BASE_DUR
		{
			get
			{
				try
				{
					return (int)base[tableTasks.TB_BASE_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_DUR' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TB_BASE_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTasks.TB_BASE_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_FINISH' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TB_BASE_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableTasks.TB_BASE_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_START' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TB_BASE_COMMITMENT_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableTasks.TB_BASE_COMMITMENT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_COMMITMENT_FINISH' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_COMMITMENT_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TB_BASE_COMMITMENT_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableTasks.TB_BASE_COMMITMENT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_COMMITMENT_START' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_COMMITMENT_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TB_BASE_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableTasks.TB_BASE_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_WORK' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.TB_BASE_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSS_LISTITEM_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTasks.WSS_LISTITEM_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_LISTITEM_UID' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.WSS_LISTITEM_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STATUS_MANAGER
		{
			get
			{
				try
				{
					return (Guid)base[tableTasks.STATUS_MANAGERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STATUS_MANAGER' in table 'Tasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTasks.STATUS_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TasksRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTasks = (TasksDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CAL_UIDNull()
		{
			return IsNull(tableTasks.TASK_CAL_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CAL_UIDNull()
		{
			base[tableTasks.TASK_CAL_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORKNull()
		{
			return IsNull(tableTasks.TASK_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORKNull()
		{
			base[tableTasks.TASK_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REG_WORKNull()
		{
			return IsNull(tableTasks.TASK_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REG_WORKNull()
		{
			base[tableTasks.TASK_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_WORKNull()
		{
			return IsNull(tableTasks.TASK_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_WORKNull()
		{
			base[tableTasks.TASK_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_WORKNull()
		{
			return IsNull(tableTasks.TASK_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_WORKNull()
		{
			base[tableTasks.TASK_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_WORKNull()
		{
			return IsNull(tableTasks.TASK_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_WORKNull()
		{
			base[tableTasks.TASK_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_WORKNull()
		{
			return IsNull(tableTasks.TASK_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_WORKNull()
		{
			base[tableTasks.TASK_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_WORKNull()
		{
			return IsNull(tableTasks.TASK_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_WORKNull()
		{
			base[tableTasks.TASK_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_STARTNull()
		{
			return IsNull(tableTasks.TASK_SCHED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_STARTNull()
		{
			base[tableTasks.TASK_SCHED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_FINISHNull()
		{
			return IsNull(tableTasks.TASK_SCHED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_FINISHNull()
		{
			base[tableTasks.TASK_SCHED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_STOP_DATENull()
		{
			return IsNull(tableTasks.TASK_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_STOP_DATENull()
		{
			base[tableTasks.TASK_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_RESUME_DATENull()
		{
			return IsNull(tableTasks.TASK_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_RESUME_DATENull()
		{
			base[tableTasks.TASK_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_STARTNull()
		{
			return IsNull(tableTasks.TASK_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_STARTNull()
		{
			base[tableTasks.TASK_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_FINISHNull()
		{
			return IsNull(tableTasks.TASK_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_FINISHNull()
		{
			base[tableTasks.TASK_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_DATENull()
		{
			return IsNull(tableTasks.TASK_CONSTRAINT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_DATENull()
		{
			base[tableTasks.TASK_CONSTRAINT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DEADLINENull()
		{
			return IsNull(tableTasks.TASK_DEADLINEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DEADLINENull()
		{
			base[tableTasks.TASK_DEADLINEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DURNull()
		{
			return IsNull(tableTasks.TASK_SCHED_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DURNull()
		{
			base[tableTasks.TASK_SCHED_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_DURNull()
		{
			return IsNull(tableTasks.TASK_ACT_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_DURNull()
		{
			base[tableTasks.TASK_ACT_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_DURNull()
		{
			return IsNull(tableTasks.TASK_REM_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_DURNull()
		{
			base[tableTasks.TASK_REM_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAYNull()
		{
			return IsNull(tableTasks.TASK_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAYNull()
		{
			base[tableTasks.TASK_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COSTNull()
		{
			return IsNull(tableTasks.TASK_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COSTNull()
		{
			base[tableTasks.TASK_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_COSTNull()
		{
			return IsNull(tableTasks.TASK_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_COSTNull()
		{
			base[tableTasks.TASK_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_COSTNull()
		{
			return IsNull(tableTasks.TASK_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_COSTNull()
		{
			base[tableTasks.TASK_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_COSTNull()
		{
			return IsNull(tableTasks.TASK_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_COSTNull()
		{
			base[tableTasks.TASK_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_COSTNull()
		{
			return IsNull(tableTasks.TASK_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_COSTNull()
		{
			base[tableTasks.TASK_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_COSTNull()
		{
			return IsNull(tableTasks.TASK_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_COSTNull()
		{
			base[tableTasks.TASK_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_WORKNull()
		{
			return IsNull(tableTasks.TASK_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_WORKNull()
		{
			base[tableTasks.TASK_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_COSTNull()
		{
			return IsNull(tableTasks.TASK_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_COSTNull()
		{
			base[tableTasks.TASK_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_TYPENull()
		{
			return IsNull(tableTasks.TASK_CONSTRAINT_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_TYPENull()
		{
			base[tableTasks.TASK_CONSTRAINT_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableTasks.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableTasks.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OPTINDXNull()
		{
			return IsNull(tableTasks.TASK_OPTINDXColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OPTINDXNull()
		{
			base[tableTasks.TASK_OPTINDXColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TYPENull()
		{
			return IsNull(tableTasks.TASK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TYPENull()
		{
			base[tableTasks.TASK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DUR_FMTNull()
		{
			return IsNull(tableTasks.TASK_SCHED_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DUR_FMTNull()
		{
			base[tableTasks.TASK_SCHED_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PARENT_UIDNull()
		{
			return IsNull(tableTasks.TASK_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PARENT_UIDNull()
		{
			base[tableTasks.TASK_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_COMPNull()
		{
			return IsNull(tableTasks.TASK_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_COMPNull()
		{
			base[tableTasks.TASK_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_WORK_COMPNull()
		{
			return IsNull(tableTasks.TASK_PCT_WORK_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_WORK_COMPNull()
		{
			base[tableTasks.TASK_PCT_WORK_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PHY_PCT_COMPNull()
		{
			return IsNull(tableTasks.TASK_PHY_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PHY_PCT_COMPNull()
		{
			base[tableTasks.TASK_PHY_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COST_IS_VALIDNull()
		{
			return IsNull(tableTasks.TASK_COST_IS_VALIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COST_IS_VALIDNull()
		{
			base[tableTasks.TASK_COST_IS_VALIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COSTNull()
		{
			return IsNull(tableTasks.TASK_FIXED_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COSTNull()
		{
			base[tableTasks.TASK_FIXED_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COST_ACCRUALNull()
		{
			return IsNull(tableTasks.TASK_FIXED_COST_ACCRUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COST_ACCRUALNull()
		{
			base[tableTasks.TASK_FIXED_COST_ACCRUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_RTF_NOTESNull()
		{
			return IsNull(tableTasks.TASK_RTF_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_RTF_NOTESNull()
		{
			base[tableTasks.TASK_RTF_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_LEVELNull()
		{
			return IsNull(tableTasks.TASK_OUTLINE_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_LEVELNull()
		{
			base[tableTasks.TASK_OUTLINE_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_NUMNull()
		{
			return IsNull(tableTasks.TASK_OUTLINE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_NUMNull()
		{
			base[tableTasks.TASK_OUTLINE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IDNull()
		{
			return IsNull(tableTasks.TASK_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IDNull()
		{
			base[tableTasks.TASK_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WINPROJ_UNIQUE_IDNull()
		{
			return IsNull(tableTasks.TASK_WINPROJ_UNIQUE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WINPROJ_UNIQUE_IDNull()
		{
			base[tableTasks.TASK_WINPROJ_UNIQUE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WBSNull()
		{
			return IsNull(tableTasks.TASK_WBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WBSNull()
		{
			base[tableTasks.TASK_WBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_ISSUE_REF_CNTNull()
		{
			return IsNull(tableTasks.WOBJ_ISSUE_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_ISSUE_REF_CNTNull()
		{
			base[tableTasks.WOBJ_ISSUE_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_DOC_REF_CNTNull()
		{
			return IsNull(tableTasks.WOBJ_DOC_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_DOC_REF_CNTNull()
		{
			base[tableTasks.WOBJ_DOC_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_RISK_REF_CNTNull()
		{
			return IsNull(tableTasks.WOBJ_RISK_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_RISK_REF_CNTNull()
		{
			base[tableTasks.WOBJ_RISK_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_OTHER_REF_CNTNull()
		{
			return IsNull(tableTasks.WOBJ_OTHER_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_OTHER_REF_CNTNull()
		{
			base[tableTasks.WOBJ_OTHER_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IGNORES_RES_CALNull()
		{
			return IsNull(tableTasks.TASK_IGNORES_RES_CALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IGNORES_RES_CALNull()
		{
			base[tableTasks.TASK_IGNORES_RES_CALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRIORITYNull()
		{
			return IsNull(tableTasks.TASK_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRIORITYNull()
		{
			base[tableTasks.TASK_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_ROLLED_UPNull()
		{
			return IsNull(tableTasks.TASK_IS_ROLLED_UPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_ROLLED_UPNull()
		{
			base[tableTasks.TASK_IS_ROLLED_UPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_EFFORT_DRIVENNull()
		{
			return IsNull(tableTasks.TASK_IS_EFFORT_DRIVENColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_EFFORT_DRIVENNull()
		{
			base[tableTasks.TASK_IS_EFFORT_DRIVENColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_EXTERNALNull()
		{
			return IsNull(tableTasks.TASK_IS_EXTERNALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_EXTERNALNull()
		{
			base[tableTasks.TASK_IS_EXTERNALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_ADJUSTS_ASSNNull()
		{
			return IsNull(tableTasks.TASK_LEVELING_ADJUSTS_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_ADJUSTS_ASSNNull()
		{
			base[tableTasks.TASK_LEVELING_ADJUSTS_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_ACTIVENull()
		{
			return IsNull(tableTasks.TASK_IS_ACTIVEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_ACTIVENull()
		{
			base[tableTasks.TASK_IS_ACTIVEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MANUALNull()
		{
			return IsNull(tableTasks.TASK_IS_MANUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MANUALNull()
		{
			base[tableTasks.TASK_IS_MANUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_DATENull()
		{
			return IsNull(tableTasks.TASK_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_DATENull()
		{
			base[tableTasks.TASK_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_DATENull()
		{
			return IsNull(tableTasks.TASK_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_DATENull()
		{
			base[tableTasks.TASK_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DURNull()
		{
			return IsNull(tableTasks.TASK_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DURNull()
		{
			base[tableTasks.TASK_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_FMTNull()
		{
			return IsNull(tableTasks.TASK_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_FMTNull()
		{
			base[tableTasks.TASK_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_TXTNull()
		{
			return IsNull(tableTasks.TASK_START_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_TXTNull()
		{
			base[tableTasks.TASK_START_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_TXTNull()
		{
			return IsNull(tableTasks.TASK_FINISH_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_TXTNull()
		{
			base[tableTasks.TASK_FINISH_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_TXTNull()
		{
			return IsNull(tableTasks.TASK_DUR_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_TXTNull()
		{
			base[tableTasks.TASK_DUR_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HIERARCHYNull()
		{
			return IsNull(tableTasks.TASK_HIERARCHYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HIERARCHYNull()
		{
			base[tableTasks.TASK_HIERARCHYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_COSTNull()
		{
			return IsNull(tableTasks.TB_BASE_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_COSTNull()
		{
			base[tableTasks.TB_BASE_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_BUDGET_WORKNull()
		{
			return IsNull(tableTasks.TB_BASE_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_BUDGET_WORKNull()
		{
			base[tableTasks.TB_BASE_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_BUDGET_COSTNull()
		{
			return IsNull(tableTasks.TB_BASE_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_BUDGET_COSTNull()
		{
			base[tableTasks.TB_BASE_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_DURNull()
		{
			return IsNull(tableTasks.TB_BASE_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_DURNull()
		{
			base[tableTasks.TB_BASE_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_FINISHNull()
		{
			return IsNull(tableTasks.TB_BASE_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_FINISHNull()
		{
			base[tableTasks.TB_BASE_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_STARTNull()
		{
			return IsNull(tableTasks.TB_BASE_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_STARTNull()
		{
			base[tableTasks.TB_BASE_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_COMMITMENT_FINISHNull()
		{
			return IsNull(tableTasks.TB_BASE_COMMITMENT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_COMMITMENT_FINISHNull()
		{
			base[tableTasks.TB_BASE_COMMITMENT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_COMMITMENT_STARTNull()
		{
			return IsNull(tableTasks.TB_BASE_COMMITMENT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_COMMITMENT_STARTNull()
		{
			base[tableTasks.TB_BASE_COMMITMENT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_WORKNull()
		{
			return IsNull(tableTasks.TB_BASE_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_WORKNull()
		{
			base[tableTasks.TB_BASE_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_LISTITEM_UIDNull()
		{
			return IsNull(tableTasks.WSS_LISTITEM_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_LISTITEM_UIDNull()
		{
			base[tableTasks.WSS_LISTITEM_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTATUS_MANAGERNull()
		{
			return IsNull(tableTasks.STATUS_MANAGERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTATUS_MANAGERNull()
		{
			base[tableTasks.STATUS_MANAGERColumn] = Convert.DBNull;
		}
	}

	public class ProjectsRow : DataRow
	{
		private ProjectsDataTable tableProjects;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjects.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_TYPE
		{
			get
			{
				return (int)base[tableProjects.PROJ_TYPEColumn];
			}
			set
			{
				base[tableProjects.PROJ_TYPEColumn] = value;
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
					return (bool)base[tableProjects.PROJ_INFO_SCHED_FROMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_SCHED_FROM' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_INFO_SCHED_FROMColumn] = value;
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
					return (DateTime)base[tableProjects.PROJ_INFO_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_START_DATE' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_INFO_START_DATEColumn] = value;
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
					return (DateTime)base[tableProjects.PROJ_INFO_CURRENT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_CURRENT_DATE' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_INFO_CURRENT_DATEColumn] = value;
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
					return (DateTime)base[tableProjects.PROJ_INFO_STATUS_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_STATUS_DATE' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_INFO_STATUS_DATEColumn] = value;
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
					return (DateTime)base[tableProjects.PROJ_INFO_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_INFO_FINISH_DATE' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_INFO_FINISH_DATEColumn] = value;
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
					return (Guid)base[tableProjects.CAL_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_UID' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.CAL_UIDColumn] = value;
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
					return (int)base[tableProjects.PROJ_OPT_MINUTES_PER_DAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MINUTES_PER_DAY' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_MINUTES_PER_DAYColumn] = value;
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
					return (int)base[tableProjects.PROJ_OPT_MINUTES_PER_WEEKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MINUTES_PER_WEEK' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_MINUTES_PER_WEEKColumn] = value;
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
					return (short)base[tableProjects.PROJ_OPT_DAYS_PER_MONTHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DAYS_PER_MONTH' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_DAYS_PER_MONTHColumn] = value;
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
					return (DateTime)base[tableProjects.PROJ_OPT_DEF_START_TIMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_START_TIME' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_DEF_START_TIMEColumn] = value;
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
					return (DateTime)base[tableProjects.PROJ_OPT_DEF_FINISH_TIMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_FINISH_TIME' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_DEF_FINISH_TIMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_MOVE_ACTUAL_IF_LATER
		{
			get
			{
				try
				{
					return (bool)base[tableProjects.PROJ_MOVE_ACTUAL_IF_LATERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_MOVE_ACTUAL_IF_LATER' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_MOVE_ACTUAL_IF_LATERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_MOVE_REMAINING_TO_STATUS
		{
			get
			{
				try
				{
					return (bool)base[tableProjects.PROJ_MOVE_REMAINING_TO_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_MOVE_REMAINING_TO_STATUS' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_MOVE_REMAINING_TO_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_MOVE_REMAINING_IF_EARLIER
		{
			get
			{
				try
				{
					return (bool)base[tableProjects.PROJ_MOVE_REMAINING_IF_EARLIERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_MOVE_REMAINING_IF_EARLIER' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_MOVE_REMAINING_IF_EARLIERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_MOVE_ACTUAL_TO_STATUS
		{
			get
			{
				try
				{
					return (bool)base[tableProjects.PROJ_MOVE_ACTUAL_TO_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_MOVE_ACTUAL_TO_STATUS' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_MOVE_ACTUAL_TO_STATUSColumn] = value;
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
					return (bool)base[tableProjects.PROJ_NEW_TASKS_ARE_MANUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NEW_TASKS_ARE_MANUAL' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_NEW_TASKS_ARE_MANUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] PROJ_DEF_CAL
		{
			get
			{
				try
				{
					return (byte[])base[tableProjects.PROJ_DEF_CALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_DEF_CAL' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_DEF_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short PROJ_OPT_DEF_FIX_COST_ACCRUAL
		{
			get
			{
				try
				{
					return (short)base[tableProjects.PROJ_OPT_DEF_FIX_COST_ACCRUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_FIX_COST_ACCRUAL' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_DEF_FIX_COST_ACCRUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short PROJ_OPT_DEF_TASK_TYPE
		{
			get
			{
				try
				{
					return (short)base[tableProjects.PROJ_OPT_DEF_TASK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DEF_TASK_TYPE' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_DEF_TASK_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short PROJ_OPT_DUR_ENTRY_FMT
		{
			get
			{
				try
				{
					return (short)base[tableProjects.PROJ_OPT_DUR_ENTRY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DUR_ENTRY_FMT' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_DUR_ENTRY_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_NEW_TASK_EST
		{
			get
			{
				return (bool)base[tableProjects.PROJ_OPT_NEW_TASK_ESTColumn];
			}
			set
			{
				base[tableProjects.PROJ_OPT_NEW_TASK_ESTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN
		{
			get
			{
				return (bool)base[tableProjects.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENColumn];
			}
			set
			{
				base[tableProjects.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CAL_UID_BASELINE
		{
			get
			{
				try
				{
					return (Guid)base[tableProjects.CAL_UID_BASELINEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_UID_BASELINE' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.CAL_UID_BASELINEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short PROJ_OPT_WORK_ENTRY_FMT
		{
			get
			{
				try
				{
					return (short)base[tableProjects.PROJ_OPT_WORK_ENTRY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_WORK_ENTRY_FMT' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_WORK_ENTRY_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_CALC_ACT_COSTS
		{
			get
			{
				return (bool)base[tableProjects.PROJ_OPT_CALC_ACT_COSTSColumn];
			}
			set
			{
				base[tableProjects.PROJ_OPT_CALC_ACT_COSTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_OPT_SPREAD_ACT_COSTS
		{
			get
			{
				return (bool)base[tableProjects.PROJ_OPT_SPREAD_ACT_COSTSColumn];
			}
			set
			{
				base[tableProjects.PROJ_OPT_SPREAD_ACT_COSTSColumn] = value;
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
					return (string)base[tableProjects.PROJ_OPT_CURRENCY_SYMBOLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_SYMBOL' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_CURRENCY_SYMBOLColumn] = value;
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
					return (int)base[tableProjects.PROJ_OPT_CURRENCY_DIGITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_DIGITS' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_CURRENCY_DIGITSColumn] = value;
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
					return (int)base[tableProjects.PROJ_OPT_CURRENCY_POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_POSITION' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_CURRENCY_POSITIONColumn] = value;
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
					return (string)base[tableProjects.PROJ_OPT_CURRENCY_CODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_CODE' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_CURRENCY_CODEColumn] = value;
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
					return (bool)base[tableProjects.PROJ_OPT_HONOR_CONSTRAINTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_HONOR_CONSTRAINTS' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_OPT_HONOR_CONSTRAINTSColumn] = value;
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
					return (int)base[tableProjects.WPROJ_TRACKING_METHODColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_TRACKING_METHOD' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.WPROJ_TRACKING_METHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WRES_UID
		{
			get
			{
				return (Guid)base[tableProjects.WRES_UIDColumn];
			}
			set
			{
				base[tableProjects.WRES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PROJ_IS_VISIBILITY_MODE
		{
			get
			{
				try
				{
					return (bool)base[tableProjects.PROJ_IS_VISIBILITY_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_IS_VISIBILITY_MODE' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.PROJ_IS_VISIBILITY_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableProjects.PROJ_UIDColumn];
			}
			set
			{
				base[tableProjects.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSS_SITE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjects.WSS_SITE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_SITE_UID' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.WSS_SITE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSS_SUBWEB_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjects.WSS_SUBWEB_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_SUBWEB_NAME' in table 'Projects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjects.WSS_SUBWEB_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjects = (ProjectsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableProjects.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableProjects.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_SCHED_FROMNull()
		{
			return IsNull(tableProjects.PROJ_INFO_SCHED_FROMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_SCHED_FROMNull()
		{
			base[tableProjects.PROJ_INFO_SCHED_FROMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_START_DATENull()
		{
			return IsNull(tableProjects.PROJ_INFO_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_START_DATENull()
		{
			base[tableProjects.PROJ_INFO_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_CURRENT_DATENull()
		{
			return IsNull(tableProjects.PROJ_INFO_CURRENT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_CURRENT_DATENull()
		{
			base[tableProjects.PROJ_INFO_CURRENT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_STATUS_DATENull()
		{
			return IsNull(tableProjects.PROJ_INFO_STATUS_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_STATUS_DATENull()
		{
			base[tableProjects.PROJ_INFO_STATUS_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_INFO_FINISH_DATENull()
		{
			return IsNull(tableProjects.PROJ_INFO_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_INFO_FINISH_DATENull()
		{
			base[tableProjects.PROJ_INFO_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_UIDNull()
		{
			return IsNull(tableProjects.CAL_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_UIDNull()
		{
			base[tableProjects.CAL_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MINUTES_PER_DAYNull()
		{
			return IsNull(tableProjects.PROJ_OPT_MINUTES_PER_DAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MINUTES_PER_DAYNull()
		{
			base[tableProjects.PROJ_OPT_MINUTES_PER_DAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MINUTES_PER_WEEKNull()
		{
			return IsNull(tableProjects.PROJ_OPT_MINUTES_PER_WEEKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MINUTES_PER_WEEKNull()
		{
			base[tableProjects.PROJ_OPT_MINUTES_PER_WEEKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DAYS_PER_MONTHNull()
		{
			return IsNull(tableProjects.PROJ_OPT_DAYS_PER_MONTHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DAYS_PER_MONTHNull()
		{
			base[tableProjects.PROJ_OPT_DAYS_PER_MONTHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_START_TIMENull()
		{
			return IsNull(tableProjects.PROJ_OPT_DEF_START_TIMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_START_TIMENull()
		{
			base[tableProjects.PROJ_OPT_DEF_START_TIMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_FINISH_TIMENull()
		{
			return IsNull(tableProjects.PROJ_OPT_DEF_FINISH_TIMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_FINISH_TIMENull()
		{
			base[tableProjects.PROJ_OPT_DEF_FINISH_TIMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_MOVE_ACTUAL_IF_LATERNull()
		{
			return IsNull(tableProjects.PROJ_MOVE_ACTUAL_IF_LATERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_MOVE_ACTUAL_IF_LATERNull()
		{
			base[tableProjects.PROJ_MOVE_ACTUAL_IF_LATERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_MOVE_REMAINING_TO_STATUSNull()
		{
			return IsNull(tableProjects.PROJ_MOVE_REMAINING_TO_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_MOVE_REMAINING_TO_STATUSNull()
		{
			base[tableProjects.PROJ_MOVE_REMAINING_TO_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_MOVE_REMAINING_IF_EARLIERNull()
		{
			return IsNull(tableProjects.PROJ_MOVE_REMAINING_IF_EARLIERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_MOVE_REMAINING_IF_EARLIERNull()
		{
			base[tableProjects.PROJ_MOVE_REMAINING_IF_EARLIERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_MOVE_ACTUAL_TO_STATUSNull()
		{
			return IsNull(tableProjects.PROJ_MOVE_ACTUAL_TO_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_MOVE_ACTUAL_TO_STATUSNull()
		{
			base[tableProjects.PROJ_MOVE_ACTUAL_TO_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NEW_TASKS_ARE_MANUALNull()
		{
			return IsNull(tableProjects.PROJ_NEW_TASKS_ARE_MANUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NEW_TASKS_ARE_MANUALNull()
		{
			base[tableProjects.PROJ_NEW_TASKS_ARE_MANUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_DEF_CALNull()
		{
			return IsNull(tableProjects.PROJ_DEF_CALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_DEF_CALNull()
		{
			base[tableProjects.PROJ_DEF_CALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_FIX_COST_ACCRUALNull()
		{
			return IsNull(tableProjects.PROJ_OPT_DEF_FIX_COST_ACCRUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_FIX_COST_ACCRUALNull()
		{
			base[tableProjects.PROJ_OPT_DEF_FIX_COST_ACCRUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DEF_TASK_TYPENull()
		{
			return IsNull(tableProjects.PROJ_OPT_DEF_TASK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DEF_TASK_TYPENull()
		{
			base[tableProjects.PROJ_OPT_DEF_TASK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DUR_ENTRY_FMTNull()
		{
			return IsNull(tableProjects.PROJ_OPT_DUR_ENTRY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DUR_ENTRY_FMTNull()
		{
			base[tableProjects.PROJ_OPT_DUR_ENTRY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_UID_BASELINENull()
		{
			return IsNull(tableProjects.CAL_UID_BASELINEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_UID_BASELINENull()
		{
			base[tableProjects.CAL_UID_BASELINEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_WORK_ENTRY_FMTNull()
		{
			return IsNull(tableProjects.PROJ_OPT_WORK_ENTRY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_WORK_ENTRY_FMTNull()
		{
			base[tableProjects.PROJ_OPT_WORK_ENTRY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			return IsNull(tableProjects.PROJ_OPT_CURRENCY_SYMBOLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			base[tableProjects.PROJ_OPT_CURRENCY_SYMBOLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_DIGITSNull()
		{
			return IsNull(tableProjects.PROJ_OPT_CURRENCY_DIGITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_DIGITSNull()
		{
			base[tableProjects.PROJ_OPT_CURRENCY_DIGITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_POSITIONNull()
		{
			return IsNull(tableProjects.PROJ_OPT_CURRENCY_POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_POSITIONNull()
		{
			base[tableProjects.PROJ_OPT_CURRENCY_POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_CODENull()
		{
			return IsNull(tableProjects.PROJ_OPT_CURRENCY_CODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_CODENull()
		{
			base[tableProjects.PROJ_OPT_CURRENCY_CODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_HONOR_CONSTRAINTSNull()
		{
			return IsNull(tableProjects.PROJ_OPT_HONOR_CONSTRAINTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_HONOR_CONSTRAINTSNull()
		{
			base[tableProjects.PROJ_OPT_HONOR_CONSTRAINTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_TRACKING_METHODNull()
		{
			return IsNull(tableProjects.WPROJ_TRACKING_METHODColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_TRACKING_METHODNull()
		{
			base[tableProjects.WPROJ_TRACKING_METHODColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_IS_VISIBILITY_MODENull()
		{
			return IsNull(tableProjects.PROJ_IS_VISIBILITY_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_IS_VISIBILITY_MODENull()
		{
			base[tableProjects.PROJ_IS_VISIBILITY_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_SITE_UIDNull()
		{
			return IsNull(tableProjects.WSS_SITE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_SITE_UIDNull()
		{
			base[tableProjects.WSS_SITE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_SUBWEB_NAMENull()
		{
			return IsNull(tableProjects.WSS_SUBWEB_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_SUBWEB_NAMENull()
		{
			base[tableProjects.WSS_SUBWEB_NAMEColumn] = Convert.DBNull;
		}
	}

	public class ResourcesRow : DataRow
	{
		private ResourcesDataTable tableResources;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_DEF_ASSN_OWNER
		{
			get
			{
				try
				{
					return (Guid)base[tableResources.RES_DEF_ASSN_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_DEF_ASSN_OWNER' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_DEF_ASSN_OWNERColumn] = value;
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
					return (DateTime)base[tableResources.RES_AVAIL_FROMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AVAIL_FROM' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_AVAIL_FROMColumn] = value;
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
					return (DateTime)base[tableResources.RES_AVAIL_TOColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AVAIL_TO' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_AVAIL_TOColumn] = value;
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
					return (double)base[tableResources.RES_STD_RATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_STD_RATE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_STD_RATEColumn] = value;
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
					return (double)base[tableResources.RES_OVT_RATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_OVT_RATE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_OVT_RATEColumn] = value;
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
					return (double)base[tableResources.RES_COST_PER_USEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST_PER_USE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_COST_PER_USEColumn] = value;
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
					return (double)base[tableResources.RES_MAX_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_MAX_UNITS' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_MAX_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] RES_RATES_TABLE
		{
			get
			{
				try
				{
					return (byte[])base[tableResources.RES_RATES_TABLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_RATES_TABLE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_RATES_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] RES_AVAILABILITY
		{
			get
			{
				try
				{
					return (byte[])base[tableResources.RES_AVAILABILITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AVAILABILITY' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_AVAILABILITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short RES_ACCRUE_AT
		{
			get
			{
				return (short)base[tableResources.RES_ACCRUE_ATColumn];
			}
			set
			{
				base[tableResources.RES_ACCRUE_ATColumn] = value;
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
					return (string)base[tableResources.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_NAMEColumn] = value;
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
					return (string)base[tableResources.WRES_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.WRES_EMAILColumn] = value;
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
					return (string)base[tableResources.RES_MATERIAL_LABELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_MATERIAL_LABEL' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_MATERIAL_LABELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short RES_TYPE
		{
			get
			{
				return (short)base[tableResources.RES_TYPEColumn];
			}
			set
			{
				base[tableResources.RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_IS_TEAM
		{
			get
			{
				try
				{
					return (bool)base[tableResources.RES_IS_TEAMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_IS_TEAM' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_IS_TEAMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte RES_BOOKING_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableResources.RES_BOOKING_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BOOKING_TYPE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_BOOKING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableResources.RES_UIDColumn];
			}
			set
			{
				base[tableResources.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourcesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResources = (ResourcesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_DEF_ASSN_OWNERNull()
		{
			return IsNull(tableResources.RES_DEF_ASSN_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_DEF_ASSN_OWNERNull()
		{
			base[tableResources.RES_DEF_ASSN_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AVAIL_FROMNull()
		{
			return IsNull(tableResources.RES_AVAIL_FROMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AVAIL_FROMNull()
		{
			base[tableResources.RES_AVAIL_FROMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AVAIL_TONull()
		{
			return IsNull(tableResources.RES_AVAIL_TOColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AVAIL_TONull()
		{
			base[tableResources.RES_AVAIL_TOColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_STD_RATENull()
		{
			return IsNull(tableResources.RES_STD_RATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_STD_RATENull()
		{
			base[tableResources.RES_STD_RATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_OVT_RATENull()
		{
			return IsNull(tableResources.RES_OVT_RATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_OVT_RATENull()
		{
			base[tableResources.RES_OVT_RATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COST_PER_USENull()
		{
			return IsNull(tableResources.RES_COST_PER_USEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COST_PER_USENull()
		{
			base[tableResources.RES_COST_PER_USEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_MAX_UNITSNull()
		{
			return IsNull(tableResources.RES_MAX_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_MAX_UNITSNull()
		{
			base[tableResources.RES_MAX_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_RATES_TABLENull()
		{
			return IsNull(tableResources.RES_RATES_TABLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_RATES_TABLENull()
		{
			base[tableResources.RES_RATES_TABLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AVAILABILITYNull()
		{
			return IsNull(tableResources.RES_AVAILABILITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AVAILABILITYNull()
		{
			base[tableResources.RES_AVAILABILITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableResources.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableResources.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAILNull()
		{
			return IsNull(tableResources.WRES_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAILNull()
		{
			base[tableResources.WRES_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_MATERIAL_LABELNull()
		{
			return IsNull(tableResources.RES_MATERIAL_LABELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_MATERIAL_LABELNull()
		{
			base[tableResources.RES_MATERIAL_LABELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IS_TEAMNull()
		{
			return IsNull(tableResources.RES_IS_TEAMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IS_TEAMNull()
		{
			base[tableResources.RES_IS_TEAMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BOOKING_TYPENull()
		{
			return IsNull(tableResources.RES_BOOKING_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BOOKING_TYPENull()
		{
			base[tableResources.RES_BOOKING_TYPEColumn] = Convert.DBNull;
		}
	}

	public class CalendarsRow : DataRow
	{
		private CalendarsDataTable tableCalendars;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CAL_NAME
		{
			get
			{
				try
				{
					return (string)base[tableCalendars.CAL_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_NAME' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CAL_NAMEColumn] = value;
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
					return (Guid)base[tableCalendars.CAL_BASE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_BASE_UID' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CAL_BASE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool CAL_IS_BASE_CAL
		{
			get
			{
				return (bool)base[tableCalendars.CAL_IS_BASE_CALColumn];
			}
			set
			{
				base[tableCalendars.CAL_IS_BASE_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] CAL_BINARY_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableCalendars.CAL_BINARY_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_BINARY_DATA' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CAL_BINARY_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] CAL_INFO
		{
			get
			{
				try
				{
					return (byte[])base[tableCalendars.CAL_INFOColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_INFO' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CAL_INFOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CAL_UID
		{
			get
			{
				return (Guid)base[tableCalendars.CAL_UIDColumn];
			}
			set
			{
				base[tableCalendars.CAL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalendarsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCalendars = (CalendarsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_NAMENull()
		{
			return IsNull(tableCalendars.CAL_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_NAMENull()
		{
			base[tableCalendars.CAL_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_BASE_UIDNull()
		{
			return IsNull(tableCalendars.CAL_BASE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_BASE_UIDNull()
		{
			base[tableCalendars.CAL_BASE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_BINARY_DATANull()
		{
			return IsNull(tableCalendars.CAL_BINARY_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_BINARY_DATANull()
		{
			base[tableCalendars.CAL_BINARY_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_INFONull()
		{
			return IsNull(tableCalendars.CAL_INFOColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_INFONull()
		{
			base[tableCalendars.CAL_INFOColumn] = Convert.DBNull;
		}
	}

	public class LocalBaseCalendarsRow : DataRow
	{
		private LocalBaseCalendarsDataTable tableLocalBaseCalendars;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CAL_NAME
		{
			get
			{
				try
				{
					return (string)base[tableLocalBaseCalendars.CAL_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_NAME' in table 'LocalBaseCalendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalBaseCalendars.CAL_NAMEColumn] = value;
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
					return (Guid)base[tableLocalBaseCalendars.CAL_BASE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_BASE_UID' in table 'LocalBaseCalendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalBaseCalendars.CAL_BASE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool CAL_IS_BASE_CAL
		{
			get
			{
				return (bool)base[tableLocalBaseCalendars.CAL_IS_BASE_CALColumn];
			}
			set
			{
				base[tableLocalBaseCalendars.CAL_IS_BASE_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] CAL_BINARY_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableLocalBaseCalendars.CAL_BINARY_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_BINARY_DATA' in table 'LocalBaseCalendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalBaseCalendars.CAL_BINARY_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] CAL_INFO
		{
			get
			{
				try
				{
					return (byte[])base[tableLocalBaseCalendars.CAL_INFOColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_INFO' in table 'LocalBaseCalendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalBaseCalendars.CAL_INFOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CAL_UID
		{
			get
			{
				return (Guid)base[tableLocalBaseCalendars.CAL_UIDColumn];
			}
			set
			{
				base[tableLocalBaseCalendars.CAL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableLocalBaseCalendars.PROJ_UIDColumn];
			}
			set
			{
				base[tableLocalBaseCalendars.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LocalBaseCalendarsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLocalBaseCalendars = (LocalBaseCalendarsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_NAMENull()
		{
			return IsNull(tableLocalBaseCalendars.CAL_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_NAMENull()
		{
			base[tableLocalBaseCalendars.CAL_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_BASE_UIDNull()
		{
			return IsNull(tableLocalBaseCalendars.CAL_BASE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_BASE_UIDNull()
		{
			base[tableLocalBaseCalendars.CAL_BASE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_BINARY_DATANull()
		{
			return IsNull(tableLocalBaseCalendars.CAL_BINARY_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_BINARY_DATANull()
		{
			base[tableLocalBaseCalendars.CAL_BINARY_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_INFONull()
		{
			return IsNull(tableLocalBaseCalendars.CAL_INFOColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_INFONull()
		{
			base[tableLocalBaseCalendars.CAL_INFOColumn] = Convert.DBNull;
		}
	}

	public class TaskCustomFieldsRow : DataRow
	{
		private TaskCustomFieldsDataTable tableTaskCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableTaskCustomFields.CUSTOM_FIELD_UIDColumn];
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

	public class AssnCustomFieldsRow : DataRow
	{
		private AssnCustomFieldsDataTable tableAssnCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableAssnCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableAssnCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAssnCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableAssnCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableAssnCustomFields.ASSN_UIDColumn];
			}
			set
			{
				base[tableAssnCustomFields.ASSN_UIDColumn] = value;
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
					return (Guid)base[tableAssnCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.MD_PROP_UIDColumn] = value;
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
					return (int)base[tableAssnCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.MD_PROP_IDColumn] = value;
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
					return (byte)base[tableAssnCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.FIELD_TYPE_ENUMColumn] = value;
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
					return (bool)base[tableAssnCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.FLAG_VALUEColumn] = value;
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
					return (string)base[tableAssnCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.TEXT_VALUEColumn] = value;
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
					return (DateTime)base[tableAssnCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.DATE_VALUEColumn] = value;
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
					return (Guid)base[tableAssnCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.CODE_VALUEColumn] = value;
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
					return (int)base[tableAssnCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.DUR_VALUEColumn] = value;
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
					return (decimal)base[tableAssnCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.NUM_VALUEColumn] = value;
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
					return (byte)base[tableAssnCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.DUR_FMTColumn] = value;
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
					return (int)base[tableAssnCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'AssnCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssnCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssnCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssnCustomFields = (AssnCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableAssnCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableAssnCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableAssnCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableAssnCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableAssnCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableAssnCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableAssnCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableAssnCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableAssnCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableAssnCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableAssnCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableAssnCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableAssnCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableAssnCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableAssnCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableAssnCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableAssnCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableAssnCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableAssnCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableAssnCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableAssnCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableAssnCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class ResourceCustomFieldsRow : DataRow
	{
		private ResourceCustomFieldsDataTable tableResourceCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableResourceCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableResourceCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableResourceCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableResourceCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableResourceCustomFields.RES_UIDColumn];
			}
			set
			{
				base[tableResourceCustomFields.RES_UIDColumn] = value;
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
					return (Guid)base[tableResourceCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.MD_PROP_UIDColumn] = value;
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
					return (int)base[tableResourceCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.MD_PROP_IDColumn] = value;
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
					return (byte)base[tableResourceCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.FIELD_TYPE_ENUMColumn] = value;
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
					return (bool)base[tableResourceCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.FLAG_VALUEColumn] = value;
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
					return (string)base[tableResourceCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.TEXT_VALUEColumn] = value;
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
					return (DateTime)base[tableResourceCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.DATE_VALUEColumn] = value;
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
					return (Guid)base[tableResourceCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.CODE_VALUEColumn] = value;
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
					return (int)base[tableResourceCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.DUR_VALUEColumn] = value;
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
					return (decimal)base[tableResourceCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.NUM_VALUEColumn] = value;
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
					return (byte)base[tableResourceCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.DUR_FMTColumn] = value;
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
					return (int)base[tableResourceCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResourceCustomFields = (ResourceCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableResourceCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableResourceCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableResourceCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableResourceCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableResourceCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableResourceCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableResourceCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableResourceCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableResourceCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableResourceCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableResourceCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableResourceCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableResourceCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableResourceCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableResourceCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableResourceCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableResourceCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableResourceCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableResourceCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableResourceCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableResourceCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableResourceCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class LocalCustomFieldMetadataRow : DataRow
	{
		private LocalCustomFieldMetadataDataTable tableLocalCustomFieldMetadata;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableLocalCustomFieldMetadata.PROJ_UIDColumn];
			}
			set
			{
				base[tableLocalCustomFieldMetadata.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableLocalCustomFieldMetadata.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID_SECONDARY
		{
			get
			{
				try
				{
					return (Guid)base[tableLocalCustomFieldMetadata.MD_PROP_UID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID_SECONDARY' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_UID_SECONDARYColumn] = value;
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
					return (int)base[tableLocalCustomFieldMetadata.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID_SECONDARY
		{
			get
			{
				try
				{
					return (int)base[tableLocalCustomFieldMetadata.MD_PROP_ID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID_SECONDARY' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_ID_SECONDARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_DEFAULT_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableLocalCustomFieldMetadata.MD_PROP_DEFAULT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_DEFAULT_VALUE' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_DEFAULT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableLocalCustomFieldMetadata.MD_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_LOOKUP_TABLE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLocalCustomFieldMetadata.MD_LOOKUP_TABLE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_LOOKUP_TABLE_UID' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_LOOKUP_TABLE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_MAX_VALUES
		{
			get
			{
				try
				{
					return (int)base[tableLocalCustomFieldMetadata.MD_PROP_MAX_VALUESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_MAX_VALUES' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_MAX_VALUESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_ROLLDOWN_TO_ASSN
		{
			get
			{
				try
				{
					return (bool)base[tableLocalCustomFieldMetadata.MD_PROP_ROLLDOWN_TO_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ROLLDOWN_TO_ASSN' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_ROLLDOWN_TO_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				return (string)base[tableLocalCustomFieldMetadata.MD_PROP_NAMEColumn];
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte MD_PROP_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableLocalCustomFieldMetadata.MD_PROP_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_TYPE_ENUM' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_IS_REQUIRED
		{
			get
			{
				try
				{
					return (bool)base[tableLocalCustomFieldMetadata.MD_PROP_IS_REQUIREDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_IS_REQUIRED' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_IS_REQUIREDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_IS_LEAF_NODE_ONLY
		{
			get
			{
				try
				{
					return (bool)base[tableLocalCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_IS_LEAF_NODE_ONLY' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_HAS_FORMULA
		{
			get
			{
				try
				{
					return (bool)base[tableLocalCustomFieldMetadata.MD_PROP_HAS_FORMULAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_HAS_FORMULA' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_HAS_FORMULAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_HAS_GRAPHICAL_INDICATOR
		{
			get
			{
				try
				{
					return (bool)base[tableLocalCustomFieldMetadata.MD_PROP_HAS_GRAPHICAL_INDICATORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_HAS_GRAPHICAL_INDICATOR' in table 'LocalCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalCustomFieldMetadata.MD_PROP_HAS_GRAPHICAL_INDICATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LocalCustomFieldMetadataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLocalCustomFieldMetadata = (LocalCustomFieldMetadataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UID_SECONDARYNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_UID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UID_SECONDARYNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_UID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_ID_SECONDARYNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_ID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_ID_SECONDARYNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_ID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_DEFAULT_VALUENull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_DEFAULT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_DEFAULT_VALUENull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_DEFAULT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_LOOKUP_TABLE_UIDNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_LOOKUP_TABLE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_LOOKUP_TABLE_UIDNull()
		{
			base[tableLocalCustomFieldMetadata.MD_LOOKUP_TABLE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_MAX_VALUESNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_MAX_VALUESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_MAX_VALUESNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_MAX_VALUESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_ROLLDOWN_TO_ASSNNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_ROLLDOWN_TO_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_ROLLDOWN_TO_ASSNNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_ROLLDOWN_TO_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_TYPE_ENUMNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_TYPE_ENUMNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IS_REQUIREDNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_IS_REQUIREDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IS_REQUIREDNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_IS_REQUIREDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IS_LEAF_NODE_ONLYNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IS_LEAF_NODE_ONLYNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_HAS_FORMULANull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_HAS_FORMULAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_HAS_FORMULANull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_HAS_FORMULAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_HAS_GRAPHICAL_INDICATORNull()
		{
			return IsNull(tableLocalCustomFieldMetadata.MD_PROP_HAS_GRAPHICAL_INDICATORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_HAS_GRAPHICAL_INDICATORNull()
		{
			base[tableLocalCustomFieldMetadata.MD_PROP_HAS_GRAPHICAL_INDICATORColumn] = Convert.DBNull;
		}
	}

	public class EnterpriseCustomFieldMetadataRow : DataRow
	{
		private EnterpriseCustomFieldMetadataDataTable tableEnterpriseCustomFieldMetadata;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseCustomFieldMetadata.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID_SECONDARY
		{
			get
			{
				try
				{
					return (Guid)base[tableEnterpriseCustomFieldMetadata.MD_PROP_UID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID_SECONDARY' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_UID_SECONDARYColumn] = value;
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
					return (int)base[tableEnterpriseCustomFieldMetadata.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID_SECONDARY
		{
			get
			{
				try
				{
					return (int)base[tableEnterpriseCustomFieldMetadata.MD_PROP_ID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID_SECONDARY' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_ID_SECONDARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_DEFAULT_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableEnterpriseCustomFieldMetadata.MD_PROP_DEFAULT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_DEFAULT_VALUE' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_DEFAULT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseCustomFieldMetadata.MD_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_LOOKUP_TABLE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableEnterpriseCustomFieldMetadata.MD_LOOKUP_TABLE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_LOOKUP_TABLE_UID' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_LOOKUP_TABLE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_MAX_VALUES
		{
			get
			{
				try
				{
					return (int)base[tableEnterpriseCustomFieldMetadata.MD_PROP_MAX_VALUESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_MAX_VALUES' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_MAX_VALUESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_ROLLDOWN_TO_ASSN
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseCustomFieldMetadata.MD_PROP_ROLLDOWN_TO_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ROLLDOWN_TO_ASSN' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_ROLLDOWN_TO_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				return (string)base[tableEnterpriseCustomFieldMetadata.MD_PROP_NAMEColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte MD_PROP_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableEnterpriseCustomFieldMetadata.MD_PROP_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_TYPE_ENUM' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_IS_REQUIRED
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseCustomFieldMetadata.MD_PROP_IS_REQUIREDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_IS_REQUIRED' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_IS_REQUIREDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_IS_LEAF_NODE_ONLY
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_IS_LEAF_NODE_ONLY' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_HAS_FORMULA
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseCustomFieldMetadata.MD_PROP_HAS_FORMULAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_HAS_FORMULA' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_HAS_FORMULAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_HAS_GRAPHICAL_INDICATOR
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseCustomFieldMetadata.MD_PROP_HAS_GRAPHICAL_INDICATORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_HAS_GRAPHICAL_INDICATOR' in table 'EnterpriseCustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldMetadata.MD_PROP_HAS_GRAPHICAL_INDICATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseCustomFieldMetadataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEnterpriseCustomFieldMetadata = (EnterpriseCustomFieldMetadataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UID_SECONDARYNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_UID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UID_SECONDARYNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_UID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_ID_SECONDARYNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_ID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_ID_SECONDARYNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_ID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_DEFAULT_VALUENull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_DEFAULT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_DEFAULT_VALUENull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_DEFAULT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_LOOKUP_TABLE_UIDNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_LOOKUP_TABLE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_LOOKUP_TABLE_UIDNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_LOOKUP_TABLE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_MAX_VALUESNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_MAX_VALUESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_MAX_VALUESNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_MAX_VALUESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_ROLLDOWN_TO_ASSNNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_ROLLDOWN_TO_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_ROLLDOWN_TO_ASSNNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_ROLLDOWN_TO_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_TYPE_ENUMNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_TYPE_ENUMNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IS_REQUIREDNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_IS_REQUIREDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IS_REQUIREDNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_IS_REQUIREDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IS_LEAF_NODE_ONLYNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IS_LEAF_NODE_ONLYNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_HAS_FORMULANull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_HAS_FORMULAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_HAS_FORMULANull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_HAS_FORMULAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_HAS_GRAPHICAL_INDICATORNull()
		{
			return IsNull(tableEnterpriseCustomFieldMetadata.MD_PROP_HAS_GRAPHICAL_INDICATORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_HAS_GRAPHICAL_INDICATORNull()
		{
			base[tableEnterpriseCustomFieldMetadata.MD_PROP_HAS_GRAPHICAL_INDICATORColumn] = Convert.DBNull;
		}
	}

	public class LocalLookupTableFullValuesRow : DataRow
	{
		private LocalLookupTableFullValuesDataTable tableLocalLookupTableFullValues;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableLocalLookupTableFullValues.PROJ_UIDColumn];
			}
			set
			{
				base[tableLocalLookupTableFullValues.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableLocalLookupTableFullValues.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableLocalLookupTableFullValues.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				return (Guid)base[tableLocalLookupTableFullValues.CODE_VALUEColumn];
			}
			set
			{
				base[tableLocalLookupTableFullValues.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_FULL
		{
			get
			{
				return (string)base[tableLocalLookupTableFullValues.LT_VALUE_FULLColumn];
			}
			set
			{
				base[tableLocalLookupTableFullValues.LT_VALUE_FULLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_VALUE_DUR
		{
			get
			{
				try
				{
					return (int)base[tableLocalLookupTableFullValues.LT_VALUE_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DUR' in table 'LocalLookupTableFullValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalLookupTableFullValues.LT_VALUE_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal LT_VALUE_NUM
		{
			get
			{
				try
				{
					return (decimal)base[tableLocalLookupTableFullValues.LT_VALUE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_NUM' in table 'LocalLookupTableFullValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalLookupTableFullValues.LT_VALUE_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime LT_VALUE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableLocalLookupTableFullValues.LT_VALUE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DATE' in table 'LocalLookupTableFullValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLocalLookupTableFullValues.LT_VALUE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LocalLookupTableFullValuesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLocalLookupTableFullValues = (LocalLookupTableFullValuesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DURNull()
		{
			return IsNull(tableLocalLookupTableFullValues.LT_VALUE_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DURNull()
		{
			base[tableLocalLookupTableFullValues.LT_VALUE_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_NUMNull()
		{
			return IsNull(tableLocalLookupTableFullValues.LT_VALUE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_NUMNull()
		{
			base[tableLocalLookupTableFullValues.LT_VALUE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DATENull()
		{
			return IsNull(tableLocalLookupTableFullValues.LT_VALUE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DATENull()
		{
			base[tableLocalLookupTableFullValues.LT_VALUE_DATEColumn] = Convert.DBNull;
		}
	}

	public class EnterpriseLookupTableFullValuesRow : DataRow
	{
		private EnterpriseLookupTableFullValuesDataTable tableEnterpriseLookupTableFullValues;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseLookupTableFullValues.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableEnterpriseLookupTableFullValues.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				return (Guid)base[tableEnterpriseLookupTableFullValues.CODE_VALUEColumn];
			}
			set
			{
				base[tableEnterpriseLookupTableFullValues.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_FULL
		{
			get
			{
				return (string)base[tableEnterpriseLookupTableFullValues.LT_VALUE_FULLColumn];
			}
			set
			{
				base[tableEnterpriseLookupTableFullValues.LT_VALUE_FULLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_VALUE_DUR
		{
			get
			{
				try
				{
					return (int)base[tableEnterpriseLookupTableFullValues.LT_VALUE_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DUR' in table 'EnterpriseLookupTableFullValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseLookupTableFullValues.LT_VALUE_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal LT_VALUE_NUM
		{
			get
			{
				try
				{
					return (decimal)base[tableEnterpriseLookupTableFullValues.LT_VALUE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_NUM' in table 'EnterpriseLookupTableFullValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseLookupTableFullValues.LT_VALUE_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime LT_VALUE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEnterpriseLookupTableFullValues.LT_VALUE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DATE' in table 'EnterpriseLookupTableFullValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseLookupTableFullValues.LT_VALUE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseLookupTableFullValuesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEnterpriseLookupTableFullValues = (EnterpriseLookupTableFullValuesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DURNull()
		{
			return IsNull(tableEnterpriseLookupTableFullValues.LT_VALUE_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DURNull()
		{
			base[tableEnterpriseLookupTableFullValues.LT_VALUE_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_NUMNull()
		{
			return IsNull(tableEnterpriseLookupTableFullValues.LT_VALUE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_NUMNull()
		{
			base[tableEnterpriseLookupTableFullValues.LT_VALUE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DATENull()
		{
			return IsNull(tableEnterpriseLookupTableFullValues.LT_VALUE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DATENull()
		{
			base[tableEnterpriseLookupTableFullValues.LT_VALUE_DATEColumn] = Convert.DBNull;
		}
	}

	public class GroupedFieldAccessInfoRow : DataRow
	{
		private GroupedFieldAccessInfoDataTable tableGroupedFieldAccessInfo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableGroupedFieldAccessInfo.PROJ_UIDColumn];
			}
			set
			{
				base[tableGroupedFieldAccessInfo.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_GROUP
		{
			get
			{
				return (int)base[tableGroupedFieldAccessInfo.WFIELD_GROUPColumn];
			}
			set
			{
				base[tableGroupedFieldAccessInfo.WFIELD_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFAC_FIELD_ACCESS
		{
			get
			{
				try
				{
					return (int)base[tableGroupedFieldAccessInfo.WFAC_FIELD_ACCESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFAC_FIELD_ACCESS' in table 'GroupedFieldAccessInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupedFieldAccessInfo.WFAC_FIELD_ACCESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupedFieldAccessInfoRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGroupedFieldAccessInfo = (GroupedFieldAccessInfoDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFAC_FIELD_ACCESSNull()
		{
			return IsNull(tableGroupedFieldAccessInfo.WFAC_FIELD_ACCESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFAC_FIELD_ACCESSNull()
		{
			base[tableGroupedFieldAccessInfo.WFAC_FIELD_ACCESSColumn] = Convert.DBNull;
		}
	}

	public class EnterpriseCustomFieldAccessInfoRow : DataRow
	{
		private EnterpriseCustomFieldAccessInfoDataTable tableEnterpriseCustomFieldAccessInfo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseCustomFieldAccessInfo.PROJ_UIDColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldAccessInfo.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseCustomFieldAccessInfo.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldAccessInfo.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFAC_FIELD_ACCESS
		{
			get
			{
				try
				{
					return (int)base[tableEnterpriseCustomFieldAccessInfo.WFAC_FIELD_ACCESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFAC_FIELD_ACCESS' in table 'EnterpriseCustomFieldAccessInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseCustomFieldAccessInfo.WFAC_FIELD_ACCESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseCustomFieldAccessInfoRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEnterpriseCustomFieldAccessInfo = (EnterpriseCustomFieldAccessInfoDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFAC_FIELD_ACCESSNull()
		{
			return IsNull(tableEnterpriseCustomFieldAccessInfo.WFAC_FIELD_ACCESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFAC_FIELD_ACCESSNull()
		{
			base[tableEnterpriseCustomFieldAccessInfo.WFAC_FIELD_ACCESSColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentsRowChangeEvent : EventArgs
	{
		private AssignmentsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentsRowChangeEvent(AssignmentsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TasksRowChangeEvent : EventArgs
	{
		private TasksRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TasksRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TasksRowChangeEvent(TasksRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectsRowChangeEvent : EventArgs
	{
		private ProjectsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectsRowChangeEvent(ProjectsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourcesRowChangeEvent : EventArgs
	{
		private ResourcesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRowChangeEvent(ResourcesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CalendarsRowChangeEvent : EventArgs
	{
		private CalendarsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarsRowChangeEvent(CalendarsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LocalBaseCalendarsRowChangeEvent : EventArgs
	{
		private LocalBaseCalendarsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalBaseCalendarsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalBaseCalendarsRowChangeEvent(LocalBaseCalendarsRow row, DataRowAction action)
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
	public class AssnCustomFieldsRowChangeEvent : EventArgs
	{
		private AssnCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssnCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssnCustomFieldsRowChangeEvent(AssnCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourceCustomFieldsRowChangeEvent : EventArgs
	{
		private ResourceCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRowChangeEvent(ResourceCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LocalCustomFieldMetadataRowChangeEvent : EventArgs
	{
		private LocalCustomFieldMetadataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldMetadataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldMetadataRowChangeEvent(LocalCustomFieldMetadataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EnterpriseCustomFieldMetadataRowChangeEvent : EventArgs
	{
		private EnterpriseCustomFieldMetadataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldMetadataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldMetadataRowChangeEvent(EnterpriseCustomFieldMetadataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LocalLookupTableFullValuesRowChangeEvent : EventArgs
	{
		private LocalLookupTableFullValuesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalLookupTableFullValuesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalLookupTableFullValuesRowChangeEvent(LocalLookupTableFullValuesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EnterpriseLookupTableFullValuesRowChangeEvent : EventArgs
	{
		private EnterpriseLookupTableFullValuesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseLookupTableFullValuesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseLookupTableFullValuesRowChangeEvent(EnterpriseLookupTableFullValuesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class GroupedFieldAccessInfoRowChangeEvent : EventArgs
	{
		private GroupedFieldAccessInfoRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessInfoRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessInfoRowChangeEvent(GroupedFieldAccessInfoRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EnterpriseCustomFieldAccessInfoRowChangeEvent : EventArgs
	{
		private EnterpriseCustomFieldAccessInfoRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessInfoRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessInfoRowChangeEvent(EnterpriseCustomFieldAccessInfoRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private AssignmentsDataTable tableAssignments;

	private TasksDataTable tableTasks;

	private ProjectsDataTable tableProjects;

	private ResourcesDataTable tableResources;

	private CalendarsDataTable tableCalendars;

	private LocalBaseCalendarsDataTable tableLocalBaseCalendars;

	private TaskCustomFieldsDataTable tableTaskCustomFields;

	private AssnCustomFieldsDataTable tableAssnCustomFields;

	private ResourceCustomFieldsDataTable tableResourceCustomFields;

	private LocalCustomFieldMetadataDataTable tableLocalCustomFieldMetadata;

	private EnterpriseCustomFieldMetadataDataTable tableEnterpriseCustomFieldMetadata;

	private LocalLookupTableFullValuesDataTable tableLocalLookupTableFullValues;

	private EnterpriseLookupTableFullValuesDataTable tableEnterpriseLookupTableFullValues;

	private GroupedFieldAccessInfoDataTable tableGroupedFieldAccessInfo;

	private EnterpriseCustomFieldAccessInfoDataTable tableEnterpriseCustomFieldAccessInfo;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentsDataTable Assignments => tableAssignments;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TasksDataTable Tasks => tableTasks;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectsDataTable Projects => tableProjects;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourcesDataTable Resources => tableResources;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CalendarsDataTable Calendars => tableCalendars;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LocalBaseCalendarsDataTable LocalBaseCalendars => tableLocalBaseCalendars;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskCustomFieldsDataTable TaskCustomFields => tableTaskCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssnCustomFieldsDataTable AssnCustomFields => tableAssnCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceCustomFieldsDataTable ResourceCustomFields => tableResourceCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LocalCustomFieldMetadataDataTable LocalCustomFieldMetadata => tableLocalCustomFieldMetadata;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EnterpriseCustomFieldMetadataDataTable EnterpriseCustomFieldMetadata => tableEnterpriseCustomFieldMetadata;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LocalLookupTableFullValuesDataTable LocalLookupTableFullValues => tableLocalLookupTableFullValues;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EnterpriseLookupTableFullValuesDataTable EnterpriseLookupTableFullValues => tableEnterpriseLookupTableFullValues;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GroupedFieldAccessInfoDataTable GroupedFieldAccessInfo => tableGroupedFieldAccessInfo;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EnterpriseCustomFieldAccessInfoDataTable EnterpriseCustomFieldAccessInfo => tableEnterpriseCustomFieldAccessInfo;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Tasks, "TASK_PHY_PCT_COMP", "TASK_COST", "TASK_OUTLINE_NUM", "TASK_IS_SUMMARY", "TASK_PCT_WORK_COMP", "TASK_REM_OVT_WORK", "WOBJ_OTHER_REF_CNT", "TASK_OVT_COST", "TASK_IS_ROLLED_UP", "TASK_FINISH_DATE", "TASK_WINPROJ_UNIQUE_ID", "TASK_PCT_COMP", "TASK_LEVELING_DELAY", "TASK_CONSTRAINT_TYPE", "TASK_ACT_OVT_WORK", "TASK_REM_COST", "TASK_SCHED_DUR", "TASK_CAL_UID", "TB_BASE_WORK", "TASK_RTF_NOTES", "TB_BASE_COMMITMENT_FINISH", "TASK_DUR_TXT", "TASK_IS_EFFORT_DRIVEN", "TASK_OPTINDX", "TASK_LEVELING_ADJUSTS_ASSN", "TB_BASE_COST", "TB_BASE_BUDGET_COST", "TASK_REM_DUR", "TASK_FIXED_COST", "TB_BASE_BUDGET_WORK", "TASK_SCHED_START", "TASK_IS_ROLLUP_ASSN", "WSS_LISTITEM_UID", "TB_BASE_COMMITMENT_START", "TASK_START_DATE", "TASK_COST_IS_VALID", "WOBJ_DOC_REF_CNT", "TASK_BUDGET_COST", "TASK_ACT_FINISH", "TASK_RESUME_DATE", "TASK_IS_MANUAL", "TASK_TYPE", "PROJ_UID", "TB_BASE_START", "TASK_OUTLINE_LEVEL", "TASK_ACT_DUR", "TASK_ACT_COST", "TASK_FINISH_TXT", "TASK_HIERARCHY", "TASK_ACT_START", "WOBJ_RISK_REF_CNT", "TASK_IS_MARKED", "TASK_SCHED_FINISH", "TASK_ACT_OVT_COST", "TASK_IS_SUBPROJ", "TASK_NAME", "TASK_PUBLISHED_UID", "TASK_OVT_WORK", "TASK_IS_MILESTONE", "TASK_SCHED_DUR_FMT", "TB_BASE_FINISH", "TASK_PARENT_UID", "TASK_FIXED_COST_ACCRUAL", "TASK_IS_ACTIVE", "TASK_BUDGET_WORK", "TASK_WBS", "TASK_REM_OVT_COST", "TASK_DEADLINE", "TASK_WORK", "TASK_DUR", "TB_BASE_DUR", "TASK_REM_WORK", "WOBJ_ISSUE_REF_CNT", "TASK_UID", "STATUS_MANAGER", "TASK_CONSTRAINT_DATE", "TASK_PRIORITY", "TASK_ID", "TASK_REG_WORK", "TASK_IGNORES_RES_CAL", "TASK_STOP_DATE", "TASK_IS_EXTERNAL", "TASK_DUR_FMT", "TASK_START_TXT", "TASK_ACT_WORK");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Assignments, "AB_BASE_WORK", "ASSN_COST_IS_VALID", "WASSN_COMMENTS", "ASSN_BUDGET_COST", "AB_BASE_COST", "TASK_IS_SUMMARY", "WASSN_MGR_UPDATED", "ASSN_ACT_FINISH", "PROJ_TYPE", "ASSN_REM_COST", "ASSN_REM_WORK", "ASSN_OVT_COST", "ASSN_LEVELING_DELAY", "ASSN_OVT_WORK", "WASSN_SEND_UPDATE_DATE", "ASSN_RESUME_DATE", "WRES_UID_MANAGER", "RES_UID_OWNER", "ASSN_WORK", "ASSN_ACT_OVT_COST", "TASK_NAME", "AB_BASE_FINISH", "WASSN_UPDATE_TRACKING_MODE", "ASSN_DELAY", "WASSN_LOCKDOWN_BY_MANAGER", "MOD_DATE", "ASSN_START_DATE", "AB_BASE_BUDGET_WORK", "ASSN_SYS_IGNORE_RES_CAL", "ASSN_BUDGET_WORK", "ASSN_STOP_DATE", "WASSN_IS_NEW_ASSN", "ASSN_FINISH_DATE", "ASSN_CONTOUR_DATA", "WASSN_DELEG_PENDING", "AB_BASE_START", "AB_BASE_BUDGET_COST", "WASSN_REMOVED_BY_RES", "ASSN_COST_RATE_TABLE", "RES_UID", "PROJ_NAME", "WASSN_DELETED_IN_PROJ", "WASSN_UPDATE_CONFLICT", "ASSN_ACT_START", "ASSN_COST", "ASSN_UID", "WASSN_ACTUALS_PENDING", "ASSN_ACT_COST", "TASK_UID", "ASSN_RESPONSE_PENDING", "ASSN_ACT_OVT_WORK", "ASSN_REM_OVT_COST", "ASSN_ACT_WORK", "ASSN_PCT_WORK_COMPLETE", "ASSN_REG_WORK", "WASSN_SEND_UPDATE_NEEDED", "ASSN_IS_CONFIRMED", "ASSN_REM_OVT_WORK", "ASSN_TASK_MANAGEMENT_FLAGS", "PROJ_UID", "ASSN_IS_CONFIRMED1", "ASSN_UNITS");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EnterpriseLookupTableFullValues, "LT_VALUE_DATE", "LT_VALUE_NUM", "MD_PROP_UID", "LT_VALUE_DUR", "LT_VALUE_FULL", "CODE_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Calendars, "CAL_UID", "CAL_IS_BASE_CAL", "CAL_NAME", "CAL_INFO", "CAL_BINARY_DATA", "CAL_BASE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LocalCustomFieldMetadata, "MD_PROP_HAS_GRAPHICAL_INDICATOR", "MD_PROP_TYPE_ENUM", "MD_PROP_IS_REQUIRED", "MD_PROP_UID_SECONDARY", "MD_PROP_MAX_VALUES", "MD_PROP_ROLLDOWN_TO_ASSN", "MD_ENT_TYPE_UID", "MD_PROP_DEFAULT_VALUE", "MD_PROP_IS_LEAF_NODE_ONLY", "MD_PROP_ID", "MD_PROP_UID", "MD_PROP_NAME", "MD_PROP_ID_SECONDARY", "MD_PROP_HAS_FORMULA", "PROJ_UID", "MD_LOOKUP_TABLE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LocalBaseCalendars, "CAL_UID", "CAL_IS_BASE_CAL", "PROJ_UID", "CAL_NAME", "CAL_INFO", "CAL_BINARY_DATA", "CAL_BASE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EnterpriseCustomFieldAccessInfo, "MD_PROP_UID", "WFAC_FIELD_ACCESS", "PROJ_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssnCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "INDICATOR_VALUE", "TEXT_VALUE", "DUR_FMT", "ASSN_UID", "DATE_VALUE", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "DUR_VALUE", "CODE_VALUE", "PROJ_UID", "FLAG_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ResourceCustomFields, "NUM_VALUE", "RES_UID", "CUSTOM_FIELD_UID", "INDICATOR_VALUE", "TEXT_VALUE", "DUR_FMT", "DATE_VALUE", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "DUR_VALUE", "CODE_VALUE", "PROJ_UID", "FLAG_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Projects, "PROJ_INFO_SCHED_FROM", "PROJ_OPT_HONOR_CONSTRAINTS", "PROJ_TYPE", "PROJ_OPT_CALC_ACT_COSTS", "CAL_UID_BASELINE", "PROJ_OPT_MINUTES_PER_WEEK", "PROJ_OPT_MINUTES_PER_DAY", "PROJ_OPT_NEW_TASK_EST", "PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN", "PROJ_OPT_DEF_FINISH_TIME", "PROJ_OPT_DEF_TASK_TYPE", "PROJ_OPT_CURRENCY_POSITION", "PROJ_DEF_CAL", "WSS_SITE_UID", "CAL_UID", "PROJ_INFO_STATUS_DATE", "PROJ_IS_VISIBILITY_MODE", "PROJ_INFO_CURRENT_DATE", "WRES_UID", "PROJ_OPT_DEF_FIX_COST_ACCRUAL", "PROJ_OPT_CURRENCY_SYMBOL", "PROJ_NAME", "PROJ_OPT_CURRENCY_DIGITS", "PROJ_OPT_CURRENCY_CODE", "WPROJ_TRACKING_METHOD", "PROJ_INFO_FINISH_DATE", "PROJ_OPT_DEF_START_TIME", "PROJ_MOVE_ACTUAL_IF_LATER", "PROJ_OPT_WORK_ENTRY_FMT", "PROJ_MOVE_REMAINING_IF_EARLIER", "PROJ_MOVE_ACTUAL_TO_STATUS", "PROJ_INFO_START_DATE", "PROJ_OPT_DAYS_PER_MONTH", "PROJ_OPT_DUR_ENTRY_FMT", "PROJ_UID", "PROJ_MOVE_REMAINING_TO_STATUS", "WSS_SUBWEB_NAME", "PROJ_OPT_SPREAD_ACT_COSTS", "PROJ_NEW_TASKS_ARE_MANUAL");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Resources, "WRES_EMAIL", "RES_UID", "RES_DEF_ASSN_OWNER", "RES_STD_RATE", "RES_ACCRUE_AT", "RES_COST_PER_USE", "RES_RATES_TABLE", "RES_IS_TEAM", "RES_MAX_UNITS", "RES_AVAIL_TO", "RES_AVAILABILITY", "RES_OVT_RATE", "RES_NAME", "RES_MATERIAL_LABEL", "RES_TYPE", "RES_AVAIL_FROM", "RES_BOOKING_TYPE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LocalLookupTableFullValues, "LT_VALUE_DATE", "LT_VALUE_NUM", "MD_PROP_UID", "LT_VALUE_DUR", "LT_VALUE_FULL", "CODE_VALUE", "PROJ_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TaskCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "INDICATOR_VALUE", "TEXT_VALUE", "DUR_FMT", "DATE_VALUE", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "DUR_VALUE", "CODE_VALUE", "PROJ_UID", "TASK_UID", "FLAG_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EnterpriseCustomFieldMetadata, "MD_PROP_HAS_GRAPHICAL_INDICATOR", "MD_PROP_TYPE_ENUM", "MD_PROP_IS_REQUIRED", "MD_PROP_MAX_VALUES", "MD_PROP_ROLLDOWN_TO_ASSN", "MD_ENT_TYPE_UID", "MD_PROP_UID_SECONDARY", "MD_PROP_IS_LEAF_NODE_ONLY", "MD_PROP_DEFAULT_VALUE", "MD_PROP_NAME", "MD_PROP_UID", "MD_PROP_ID", "MD_PROP_HAS_FORMULA", "MD_PROP_ID_SECONDARY", "MD_LOOKUP_TABLE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GroupedFieldAccessInfo, "WFAC_FIELD_ACCESS", "PROJ_UID", "WFIELD_GROUP");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusingDataSet()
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
	protected StatusingDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Assignments"] != null)
			{
				base.Tables.Add(new AssignmentsDataTable(dataSet.Tables["Assignments"]));
			}
			if (dataSet.Tables["Tasks"] != null)
			{
				base.Tables.Add(new TasksDataTable(dataSet.Tables["Tasks"]));
			}
			if (dataSet.Tables["Projects"] != null)
			{
				base.Tables.Add(new ProjectsDataTable(dataSet.Tables["Projects"]));
			}
			if (dataSet.Tables["Resources"] != null)
			{
				base.Tables.Add(new ResourcesDataTable(dataSet.Tables["Resources"]));
			}
			if (dataSet.Tables["Calendars"] != null)
			{
				base.Tables.Add(new CalendarsDataTable(dataSet.Tables["Calendars"]));
			}
			if (dataSet.Tables["LocalBaseCalendars"] != null)
			{
				base.Tables.Add(new LocalBaseCalendarsDataTable(dataSet.Tables["LocalBaseCalendars"]));
			}
			if (dataSet.Tables["TaskCustomFields"] != null)
			{
				base.Tables.Add(new TaskCustomFieldsDataTable(dataSet.Tables["TaskCustomFields"]));
			}
			if (dataSet.Tables["AssnCustomFields"] != null)
			{
				base.Tables.Add(new AssnCustomFieldsDataTable(dataSet.Tables["AssnCustomFields"]));
			}
			if (dataSet.Tables["ResourceCustomFields"] != null)
			{
				base.Tables.Add(new ResourceCustomFieldsDataTable(dataSet.Tables["ResourceCustomFields"]));
			}
			if (dataSet.Tables["LocalCustomFieldMetadata"] != null)
			{
				base.Tables.Add(new LocalCustomFieldMetadataDataTable(dataSet.Tables["LocalCustomFieldMetadata"]));
			}
			if (dataSet.Tables["EnterpriseCustomFieldMetadata"] != null)
			{
				base.Tables.Add(new EnterpriseCustomFieldMetadataDataTable(dataSet.Tables["EnterpriseCustomFieldMetadata"]));
			}
			if (dataSet.Tables["LocalLookupTableFullValues"] != null)
			{
				base.Tables.Add(new LocalLookupTableFullValuesDataTable(dataSet.Tables["LocalLookupTableFullValues"]));
			}
			if (dataSet.Tables["EnterpriseLookupTableFullValues"] != null)
			{
				base.Tables.Add(new EnterpriseLookupTableFullValuesDataTable(dataSet.Tables["EnterpriseLookupTableFullValues"]));
			}
			if (dataSet.Tables["GroupedFieldAccessInfo"] != null)
			{
				base.Tables.Add(new GroupedFieldAccessInfoDataTable(dataSet.Tables["GroupedFieldAccessInfo"]));
			}
			if (dataSet.Tables["EnterpriseCustomFieldAccessInfo"] != null)
			{
				base.Tables.Add(new EnterpriseCustomFieldAccessInfoDataTable(dataSet.Tables["EnterpriseCustomFieldAccessInfo"]));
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
		StatusingDataSet statusingDataSet = (StatusingDataSet)base.Clone();
		statusingDataSet.InitVars();
		statusingDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return statusingDataSet;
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
			if (dataSet.Tables["Assignments"] != null)
			{
				base.Tables.Add(new AssignmentsDataTable(dataSet.Tables["Assignments"]));
			}
			if (dataSet.Tables["Tasks"] != null)
			{
				base.Tables.Add(new TasksDataTable(dataSet.Tables["Tasks"]));
			}
			if (dataSet.Tables["Projects"] != null)
			{
				base.Tables.Add(new ProjectsDataTable(dataSet.Tables["Projects"]));
			}
			if (dataSet.Tables["Resources"] != null)
			{
				base.Tables.Add(new ResourcesDataTable(dataSet.Tables["Resources"]));
			}
			if (dataSet.Tables["Calendars"] != null)
			{
				base.Tables.Add(new CalendarsDataTable(dataSet.Tables["Calendars"]));
			}
			if (dataSet.Tables["LocalBaseCalendars"] != null)
			{
				base.Tables.Add(new LocalBaseCalendarsDataTable(dataSet.Tables["LocalBaseCalendars"]));
			}
			if (dataSet.Tables["TaskCustomFields"] != null)
			{
				base.Tables.Add(new TaskCustomFieldsDataTable(dataSet.Tables["TaskCustomFields"]));
			}
			if (dataSet.Tables["AssnCustomFields"] != null)
			{
				base.Tables.Add(new AssnCustomFieldsDataTable(dataSet.Tables["AssnCustomFields"]));
			}
			if (dataSet.Tables["ResourceCustomFields"] != null)
			{
				base.Tables.Add(new ResourceCustomFieldsDataTable(dataSet.Tables["ResourceCustomFields"]));
			}
			if (dataSet.Tables["LocalCustomFieldMetadata"] != null)
			{
				base.Tables.Add(new LocalCustomFieldMetadataDataTable(dataSet.Tables["LocalCustomFieldMetadata"]));
			}
			if (dataSet.Tables["EnterpriseCustomFieldMetadata"] != null)
			{
				base.Tables.Add(new EnterpriseCustomFieldMetadataDataTable(dataSet.Tables["EnterpriseCustomFieldMetadata"]));
			}
			if (dataSet.Tables["LocalLookupTableFullValues"] != null)
			{
				base.Tables.Add(new LocalLookupTableFullValuesDataTable(dataSet.Tables["LocalLookupTableFullValues"]));
			}
			if (dataSet.Tables["EnterpriseLookupTableFullValues"] != null)
			{
				base.Tables.Add(new EnterpriseLookupTableFullValuesDataTable(dataSet.Tables["EnterpriseLookupTableFullValues"]));
			}
			if (dataSet.Tables["GroupedFieldAccessInfo"] != null)
			{
				base.Tables.Add(new GroupedFieldAccessInfoDataTable(dataSet.Tables["GroupedFieldAccessInfo"]));
			}
			if (dataSet.Tables["EnterpriseCustomFieldAccessInfo"] != null)
			{
				base.Tables.Add(new EnterpriseCustomFieldAccessInfoDataTable(dataSet.Tables["EnterpriseCustomFieldAccessInfo"]));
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
		tableAssignments = (AssignmentsDataTable)base.Tables["Assignments"];
		if (initTable && tableAssignments != null)
		{
			tableAssignments.InitVars();
		}
		tableTasks = (TasksDataTable)base.Tables["Tasks"];
		if (initTable && tableTasks != null)
		{
			tableTasks.InitVars();
		}
		tableProjects = (ProjectsDataTable)base.Tables["Projects"];
		if (initTable && tableProjects != null)
		{
			tableProjects.InitVars();
		}
		tableResources = (ResourcesDataTable)base.Tables["Resources"];
		if (initTable && tableResources != null)
		{
			tableResources.InitVars();
		}
		tableCalendars = (CalendarsDataTable)base.Tables["Calendars"];
		if (initTable && tableCalendars != null)
		{
			tableCalendars.InitVars();
		}
		tableLocalBaseCalendars = (LocalBaseCalendarsDataTable)base.Tables["LocalBaseCalendars"];
		if (initTable && tableLocalBaseCalendars != null)
		{
			tableLocalBaseCalendars.InitVars();
		}
		tableTaskCustomFields = (TaskCustomFieldsDataTable)base.Tables["TaskCustomFields"];
		if (initTable && tableTaskCustomFields != null)
		{
			tableTaskCustomFields.InitVars();
		}
		tableAssnCustomFields = (AssnCustomFieldsDataTable)base.Tables["AssnCustomFields"];
		if (initTable && tableAssnCustomFields != null)
		{
			tableAssnCustomFields.InitVars();
		}
		tableResourceCustomFields = (ResourceCustomFieldsDataTable)base.Tables["ResourceCustomFields"];
		if (initTable && tableResourceCustomFields != null)
		{
			tableResourceCustomFields.InitVars();
		}
		tableLocalCustomFieldMetadata = (LocalCustomFieldMetadataDataTable)base.Tables["LocalCustomFieldMetadata"];
		if (initTable && tableLocalCustomFieldMetadata != null)
		{
			tableLocalCustomFieldMetadata.InitVars();
		}
		tableEnterpriseCustomFieldMetadata = (EnterpriseCustomFieldMetadataDataTable)base.Tables["EnterpriseCustomFieldMetadata"];
		if (initTable && tableEnterpriseCustomFieldMetadata != null)
		{
			tableEnterpriseCustomFieldMetadata.InitVars();
		}
		tableLocalLookupTableFullValues = (LocalLookupTableFullValuesDataTable)base.Tables["LocalLookupTableFullValues"];
		if (initTable && tableLocalLookupTableFullValues != null)
		{
			tableLocalLookupTableFullValues.InitVars();
		}
		tableEnterpriseLookupTableFullValues = (EnterpriseLookupTableFullValuesDataTable)base.Tables["EnterpriseLookupTableFullValues"];
		if (initTable && tableEnterpriseLookupTableFullValues != null)
		{
			tableEnterpriseLookupTableFullValues.InitVars();
		}
		tableGroupedFieldAccessInfo = (GroupedFieldAccessInfoDataTable)base.Tables["GroupedFieldAccessInfo"];
		if (initTable && tableGroupedFieldAccessInfo != null)
		{
			tableGroupedFieldAccessInfo.InitVars();
		}
		tableEnterpriseCustomFieldAccessInfo = (EnterpriseCustomFieldAccessInfoDataTable)base.Tables["EnterpriseCustomFieldAccessInfo"];
		if (initTable && tableEnterpriseCustomFieldAccessInfo != null)
		{
			tableEnterpriseCustomFieldAccessInfo.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "StatusingDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/StatusingDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableAssignments = new AssignmentsDataTable();
		base.Tables.Add(tableAssignments);
		tableTasks = new TasksDataTable();
		base.Tables.Add(tableTasks);
		tableProjects = new ProjectsDataTable();
		base.Tables.Add(tableProjects);
		tableResources = new ResourcesDataTable();
		base.Tables.Add(tableResources);
		tableCalendars = new CalendarsDataTable();
		base.Tables.Add(tableCalendars);
		tableLocalBaseCalendars = new LocalBaseCalendarsDataTable();
		base.Tables.Add(tableLocalBaseCalendars);
		tableTaskCustomFields = new TaskCustomFieldsDataTable();
		base.Tables.Add(tableTaskCustomFields);
		tableAssnCustomFields = new AssnCustomFieldsDataTable();
		base.Tables.Add(tableAssnCustomFields);
		tableResourceCustomFields = new ResourceCustomFieldsDataTable();
		base.Tables.Add(tableResourceCustomFields);
		tableLocalCustomFieldMetadata = new LocalCustomFieldMetadataDataTable();
		base.Tables.Add(tableLocalCustomFieldMetadata);
		tableEnterpriseCustomFieldMetadata = new EnterpriseCustomFieldMetadataDataTable();
		base.Tables.Add(tableEnterpriseCustomFieldMetadata);
		tableLocalLookupTableFullValues = new LocalLookupTableFullValuesDataTable();
		base.Tables.Add(tableLocalLookupTableFullValues);
		tableEnterpriseLookupTableFullValues = new EnterpriseLookupTableFullValuesDataTable();
		base.Tables.Add(tableEnterpriseLookupTableFullValues);
		tableGroupedFieldAccessInfo = new GroupedFieldAccessInfoDataTable();
		base.Tables.Add(tableGroupedFieldAccessInfo);
		tableEnterpriseCustomFieldAccessInfo = new EnterpriseCustomFieldAccessInfoDataTable();
		base.Tables.Add(tableEnterpriseCustomFieldAccessInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignments()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTasks()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjects()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResources()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCalendars()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLocalBaseCalendars()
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
	private bool ShouldSerializeAssnCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResourceCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLocalCustomFieldMetadata()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEnterpriseCustomFieldMetadata()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLocalLookupTableFullValues()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEnterpriseLookupTableFullValues()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeGroupedFieldAccessInfo()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEnterpriseCustomFieldAccessInfo()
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
		StatusingDataSet statusingDataSet = new StatusingDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = statusingDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = statusingDataSet.GetSchemaSerializable();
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
