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
[XmlRoot("ProjectServiceDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ProjectServiceDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void MSP_ASSIGNMENTSRowChangeEventHandler(object sender, MSP_ASSIGNMENTSRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void MSP_LINKSRowChangeEventHandler(object sender, MSP_LINKSRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void MSP_TASKSRowChangeEventHandler(object sender, MSP_TASKSRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class MSP_ASSIGNMENTSDataTable : DataTable, IEnumerable
	{
		private DataColumn columnASSN_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnRESERVED_DATA;

		private DataColumn columnASSN_ENTSUMPROJID;

		private DataColumn columnASSN_ACT_FINISH;

		private DataColumn columnASSN_ACT_START;

		private DataColumn columnASSN_ACWP;

		private DataColumn columnASSN_BCWP;

		private DataColumn columnASSN_BCWS;

		private DataColumn columnASSN_RES_TYPE;

		private DataColumn columnASSN_IS_OVERALLOCATED;

		private DataColumn columnASSN_WORK_CONTOUR;

		private DataColumn columnASSN_START_VAR;

		private DataColumn columnASSN_FINISH_VAR;

		private DataColumn columnASSN_UPDATE_NEEDED;

		private DataColumn columnASSN_HAS_LINKED_FIELDS;

		private DataColumn columnASSN_IS_CONFIRMED;

		private DataColumn columnASSN_RESPONSE_PENDING;

		private DataColumn columnASSN_HAS_NOTES;

		private DataColumn columnASSN_TEAM_STATUS_PENDING;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnASSN_DELAY;

		private DataColumn columnASSN_DELAY_FMT;

		private DataColumn columnASSN_LEVELING_DELAY;

		private DataColumn columnASSN_COST_RATE_TABLE;

		private DataColumn columnASSN_MATERIAL_RATE_FMT;

		private DataColumn columnASSN_UNITS;

		private DataColumn columnASSN_WORK;

		private DataColumn columnASSN_ACT_WORK;

		private DataColumn columnASSN_REG_WORK;

		private DataColumn columnASSN_REM_WORK;

		private DataColumn columnASSN_COST;

		private DataColumn columnASSN_ACT_COST;

		private DataColumn columnASSN_REM_COST;

		private DataColumn columnASSN_OVT_WORK;

		private DataColumn columnASSN_ACT_OVT_WORK;

		private DataColumn columnASSN_REM_OVT_WORK;

		private DataColumn columnASSN_ACT_OVT_COST;

		private DataColumn columnASSN_REM_OVT_COST;

		private DataColumn columnASSN_RTF_NOTES;

		private DataColumn columnASSN_BOOKING_TYPE;

		private DataColumn columnASSN_PARENT_UID;

		private DataColumn columnWASSN_REMOVED_BY_RES;

		private DataColumn columnTASK_NAME;

		private DataColumn columnWRES_UID_MANAGER;

		private DataColumn columnASSN_LAST_WORK;

		private DataColumn columnWASSN_COMMENTS;

		private DataColumn columnWASSN_HISTORY_NOTES;

		private DataColumn columnWASSN_NOTE_STATUS;

		private DataColumn columnTASK_IS_SUMMARY;

		private DataColumn columnWASSN_IS_CONFIRMED;

		private DataColumn columnWASSN_MGR_UPDATED;

		private DataColumn columnWASSN_LOCKDOWN_BY_MANAGER;

		private DataColumn columnWASSN_CREATED_BY_RES_UID;

		private DataColumn columnWASSN_CURRENT_TRACKING_MODE;

		private DataColumn columnWASSN_UPDATE_TRACKING_MODE;

		private DataColumn columnWASSN_SEND_UPDATE_NEEDED;

		private DataColumn columnWASSN_DELETED_IN_PROJ;

		private DataColumn columnWASSN_RESOURCE_UPDATE;

		private DataColumn columnWASSN_REQUEST_UPDATE;

		private DataColumn columnWASSN_UPDATES_ACCEPTED;

		private DataColumn columnWASSN_ACTUALS_PENDING;

		private DataColumn columnWASSN_DELEG_PENDING;

		private DataColumn columnWASSN_IS_DELEGATED;

		private DataColumn columnWASSN_IS_NEW_ASSN;

		private DataColumn columnWASSN_UPDATE_STATUS;

		private DataColumn columnWASSN_LAST_DELEG_UID;

		private DataColumn columnASSN_PCT_WORK_COMPLETE;

		private DataColumn columnWASSN_SEND_UPDATE_DATE;

		private DataColumn columnWASSN_SUMMARY_PROGRESS;

		private DataColumn columnWRES_TEAM_LEAD_UID;

		private DataColumn columnWNWRK_UID;

		private DataColumn columnWNWORK_ENTRY_UID;

		private DataColumn columnRES_UID_OWNER;

		private DataColumn columnWASSN_ASSIGNED_TO_EXISTING;

		private DataColumn columnRESERVED_DATA1;

		private DataColumn columnRESERVED_DATA2;

		private DataColumn columnRESERVED_DATA3;

		private DataColumn columnASSN_BINARY_DATA;

		private DataColumn columnASSN_CONTOUR_DATA;

		private DataColumn columnASSN_TD_MOD_DATE;

		private DataColumn columnASSN_TD_MOD_COUNTER;

		private DataColumn columnASSN_OVT_COST;

		private DataColumn columnASSN_RESUME_DATE;

		private DataColumn columnASSN_STOP_DATE;

		private DataColumn columnASSN_IS_PUBLISHED;

		private DataColumn columnASSN_DEMAND_REQ;

		private DataColumn columnASSN_COST_IS_VALID;

		private DataColumn columnASSN_COST_IS_EDITED;

		private DataColumn columnASSN_OTHER_TYPE;

		private DataColumn columnWASSN_UPDATE_CONFLICT;

		private DataColumn columnDELETED_FLAG;

		private DataColumn columnASSN_CV;

		private DataColumn columnASSN_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnASSN_HYPERLINK_ADDRESS;

		private DataColumn columnASSN_HYPERLINK_SUB_ADDRESS;

		private DataColumn columnASSN_NOTES;

		private DataColumn columnASSN_VAC;

		private DataColumn columnASSN_SV;

		private DataColumn columnASSN_WORK_VAR;

		private DataColumn columnASSN_COST_VAR;

		private DataColumn columnASSN_BUDGET_WORK;

		private DataColumn columnASSN_BUDGET_COST;

		private DataColumn columnASSN_TASK_MANAGEMENT_FLAGS;

		private DataColumn columnASSN_SYS_IGNORE_RES_CAL;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnASSN_TRANS_ACTION_ENUM;

		private DataColumn columnCREATED_REV_COUNTER;

		private DataColumn columnMOD_REV_COUNTER;

		private DataColumn columnASSN_WINPROJ_UNIQUE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESERVED_DATAColumn => columnRESERVED_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ENTSUMPROJIDColumn => columnASSN_ENTSUMPROJID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_FINISHColumn => columnASSN_ACT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_STARTColumn => columnASSN_ACT_START;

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
		public DataColumn ASSN_RES_TYPEColumn => columnASSN_RES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_OVERALLOCATEDColumn => columnASSN_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORK_CONTOURColumn => columnASSN_WORK_CONTOUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_VARColumn => columnASSN_START_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_VARColumn => columnASSN_FINISH_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UPDATE_NEEDEDColumn => columnASSN_UPDATE_NEEDED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_HAS_LINKED_FIELDSColumn => columnASSN_HAS_LINKED_FIELDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_CONFIRMEDColumn => columnASSN_IS_CONFIRMED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RESPONSE_PENDINGColumn => columnASSN_RESPONSE_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_HAS_NOTESColumn => columnASSN_HAS_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TEAM_STATUS_PENDINGColumn => columnASSN_TEAM_STATUS_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_DATEColumn => columnASSN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_DATEColumn => columnASSN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DELAYColumn => columnASSN_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DELAY_FMTColumn => columnASSN_DELAY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_LEVELING_DELAYColumn => columnASSN_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_RATE_TABLEColumn => columnASSN_COST_RATE_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_MATERIAL_RATE_FMTColumn => columnASSN_MATERIAL_RATE_FMT;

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
		public DataColumn ASSN_REM_WORKColumn => columnASSN_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COSTColumn => columnASSN_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_COSTColumn => columnASSN_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_COSTColumn => columnASSN_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OVT_WORKColumn => columnASSN_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_WORKColumn => columnASSN_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_OVT_WORKColumn => columnASSN_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_COSTColumn => columnASSN_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_OVT_COSTColumn => columnASSN_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RTF_NOTESColumn => columnASSN_RTF_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BOOKING_TYPEColumn => columnASSN_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PARENT_UIDColumn => columnASSN_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_REMOVED_BY_RESColumn => columnWASSN_REMOVED_BY_RES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_UID_MANAGERColumn => columnWRES_UID_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_LAST_WORKColumn => columnASSN_LAST_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_COMMENTSColumn => columnWASSN_COMMENTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_HISTORY_NOTESColumn => columnWASSN_HISTORY_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_NOTE_STATUSColumn => columnWASSN_NOTE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUMMARYColumn => columnTASK_IS_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_IS_CONFIRMEDColumn => columnWASSN_IS_CONFIRMED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_MGR_UPDATEDColumn => columnWASSN_MGR_UPDATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_LOCKDOWN_BY_MANAGERColumn => columnWASSN_LOCKDOWN_BY_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_CREATED_BY_RES_UIDColumn => columnWASSN_CREATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_CURRENT_TRACKING_MODEColumn => columnWASSN_CURRENT_TRACKING_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_TRACKING_MODEColumn => columnWASSN_UPDATE_TRACKING_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_SEND_UPDATE_NEEDEDColumn => columnWASSN_SEND_UPDATE_NEEDED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_DELETED_IN_PROJColumn => columnWASSN_DELETED_IN_PROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_RESOURCE_UPDATEColumn => columnWASSN_RESOURCE_UPDATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_REQUEST_UPDATEColumn => columnWASSN_REQUEST_UPDATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATES_ACCEPTEDColumn => columnWASSN_UPDATES_ACCEPTED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_ACTUALS_PENDINGColumn => columnWASSN_ACTUALS_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_DELEG_PENDINGColumn => columnWASSN_DELEG_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_IS_DELEGATEDColumn => columnWASSN_IS_DELEGATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_IS_NEW_ASSNColumn => columnWASSN_IS_NEW_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_STATUSColumn => columnWASSN_UPDATE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_LAST_DELEG_UIDColumn => columnWASSN_LAST_DELEG_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PCT_WORK_COMPLETEColumn => columnASSN_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_SEND_UPDATE_DATEColumn => columnWASSN_SEND_UPDATE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_SUMMARY_PROGRESSColumn => columnWASSN_SUMMARY_PROGRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_TEAM_LEAD_UIDColumn => columnWRES_TEAM_LEAD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WNWRK_UIDColumn => columnWNWRK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WNWORK_ENTRY_UIDColumn => columnWNWORK_ENTRY_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UID_OWNERColumn => columnRES_UID_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_ASSIGNED_TO_EXISTINGColumn => columnWASSN_ASSIGNED_TO_EXISTING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESERVED_DATA1Column => columnRESERVED_DATA1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESERVED_DATA2Column => columnRESERVED_DATA2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESERVED_DATA3Column => columnRESERVED_DATA3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BINARY_DATAColumn => columnASSN_BINARY_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_CONTOUR_DATAColumn => columnASSN_CONTOUR_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TD_MOD_DATEColumn => columnASSN_TD_MOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TD_MOD_COUNTERColumn => columnASSN_TD_MOD_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OVT_COSTColumn => columnASSN_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RESUME_DATEColumn => columnASSN_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_STOP_DATEColumn => columnASSN_STOP_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_PUBLISHEDColumn => columnASSN_IS_PUBLISHED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DEMAND_REQColumn => columnASSN_DEMAND_REQ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_IS_VALIDColumn => columnASSN_COST_IS_VALID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_IS_EDITEDColumn => columnASSN_COST_IS_EDITED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OTHER_TYPEColumn => columnASSN_OTHER_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_CONFLICTColumn => columnWASSN_UPDATE_CONFLICT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DELETED_FLAGColumn => columnDELETED_FLAG;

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
		public DataColumn ASSN_HYPERLINK_SUB_ADDRESSColumn => columnASSN_HYPERLINK_SUB_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_NOTESColumn => columnASSN_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_VACColumn => columnASSN_VAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_SVColumn => columnASSN_SV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORK_VARColumn => columnASSN_WORK_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_VARColumn => columnASSN_COST_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BUDGET_WORKColumn => columnASSN_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BUDGET_COSTColumn => columnASSN_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TASK_MANAGEMENT_FLAGSColumn => columnASSN_TASK_MANAGEMENT_FLAGS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_SYS_IGNORE_RES_CALColumn => columnASSN_SYS_IGNORE_RES_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_ACTION_ENUMColumn => columnASSN_TRANS_ACTION_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_REV_COUNTERColumn => columnCREATED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_REV_COUNTERColumn => columnMOD_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WINPROJ_UNIQUE_IDColumn => columnASSN_WINPROJ_UNIQUE_ID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_ASSIGNMENTSRow this[int index] => (MSP_ASSIGNMENTSRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_ASSIGNMENTSRowChangeEventHandler MSP_ASSIGNMENTSRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_ASSIGNMENTSRowChangeEventHandler MSP_ASSIGNMENTSRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_ASSIGNMENTSRowChangeEventHandler MSP_ASSIGNMENTSRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_ASSIGNMENTSRowChangeEventHandler MSP_ASSIGNMENTSRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_ASSIGNMENTSDataTable()
		{
			base.TableName = "MSP_ASSIGNMENTS";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_ASSIGNMENTSDataTable(DataTable table)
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
		protected MSP_ASSIGNMENTSDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddMSP_ASSIGNMENTSRow(MSP_ASSIGNMENTSRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_ASSIGNMENTSRow AddMSP_ASSIGNMENTSRow(Guid ASSN_UID, Guid PROJ_UID, Guid TASK_UID, Guid RES_UID, string RESERVED_DATA, int ASSN_ENTSUMPROJID, DateTime ASSN_ACT_FINISH, DateTime ASSN_ACT_START, decimal ASSN_ACWP, decimal ASSN_BCWP, decimal ASSN_BCWS, bool ASSN_RES_TYPE, bool ASSN_IS_OVERALLOCATED, short ASSN_WORK_CONTOUR, int ASSN_START_VAR, int ASSN_FINISH_VAR, bool ASSN_UPDATE_NEEDED, bool ASSN_HAS_LINKED_FIELDS, bool ASSN_IS_CONFIRMED, bool ASSN_RESPONSE_PENDING, bool ASSN_HAS_NOTES, bool ASSN_TEAM_STATUS_PENDING, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, int ASSN_DELAY, short ASSN_DELAY_FMT, int ASSN_LEVELING_DELAY, short ASSN_COST_RATE_TABLE, short ASSN_MATERIAL_RATE_FMT, decimal ASSN_UNITS, decimal ASSN_WORK, decimal ASSN_ACT_WORK, decimal ASSN_REG_WORK, decimal ASSN_REM_WORK, decimal ASSN_COST, decimal ASSN_ACT_COST, decimal ASSN_REM_COST, decimal ASSN_OVT_WORK, decimal ASSN_ACT_OVT_WORK, decimal ASSN_REM_OVT_WORK, decimal ASSN_ACT_OVT_COST, decimal ASSN_REM_OVT_COST, byte[] ASSN_RTF_NOTES, short ASSN_BOOKING_TYPE, Guid ASSN_PARENT_UID, byte WASSN_REMOVED_BY_RES, string TASK_NAME, Guid WRES_UID_MANAGER, decimal ASSN_LAST_WORK, string WASSN_COMMENTS, string WASSN_HISTORY_NOTES, int WASSN_NOTE_STATUS, bool TASK_IS_SUMMARY, bool WASSN_IS_CONFIRMED, bool WASSN_MGR_UPDATED, bool WASSN_LOCKDOWN_BY_MANAGER, Guid WASSN_CREATED_BY_RES_UID, int WASSN_CURRENT_TRACKING_MODE, int WASSN_UPDATE_TRACKING_MODE, bool WASSN_SEND_UPDATE_NEEDED, bool WASSN_DELETED_IN_PROJ, bool WASSN_RESOURCE_UPDATE, bool WASSN_REQUEST_UPDATE, bool WASSN_UPDATES_ACCEPTED, byte WASSN_ACTUALS_PENDING, bool WASSN_DELEG_PENDING, bool WASSN_IS_DELEGATED, bool WASSN_IS_NEW_ASSN, int WASSN_UPDATE_STATUS, Guid WASSN_LAST_DELEG_UID, short ASSN_PCT_WORK_COMPLETE, DateTime WASSN_SEND_UPDATE_DATE, DateTime WASSN_SUMMARY_PROGRESS, Guid WRES_TEAM_LEAD_UID, Guid WNWRK_UID, Guid WNWORK_ENTRY_UID, Guid RES_UID_OWNER, byte WASSN_ASSIGNED_TO_EXISTING, int RESERVED_DATA1, int RESERVED_DATA2, int RESERVED_DATA3, byte[] ASSN_BINARY_DATA, byte[] ASSN_CONTOUR_DATA, DateTime ASSN_TD_MOD_DATE, int ASSN_TD_MOD_COUNTER, decimal ASSN_OVT_COST, DateTime ASSN_RESUME_DATE, DateTime ASSN_STOP_DATE, bool ASSN_IS_PUBLISHED, byte ASSN_DEMAND_REQ, bool ASSN_COST_IS_VALID, bool ASSN_COST_IS_EDITED, byte ASSN_OTHER_TYPE, bool WASSN_UPDATE_CONFLICT, bool DELETED_FLAG, decimal ASSN_CV, string ASSN_HYPERLINK_FRIENDLY_NAME, string ASSN_HYPERLINK_ADDRESS, string ASSN_HYPERLINK_SUB_ADDRESS, string ASSN_NOTES, decimal ASSN_VAC, decimal ASSN_SV, decimal ASSN_WORK_VAR, decimal ASSN_COST_VAR, decimal ASSN_BUDGET_WORK, decimal ASSN_BUDGET_COST, int ASSN_TASK_MANAGEMENT_FLAGS, bool ASSN_SYS_IGNORE_RES_CAL, DateTime CREATED_DATE, DateTime MOD_DATE, byte ASSN_TRANS_ACTION_ENUM, int CREATED_REV_COUNTER, int MOD_REV_COUNTER, int ASSN_WINPROJ_UNIQUE_ID)
		{
			MSP_ASSIGNMENTSRow mSP_ASSIGNMENTSRow = (MSP_ASSIGNMENTSRow)NewRow();
			object[] itemArray = new object[114]
			{
				ASSN_UID, PROJ_UID, TASK_UID, RES_UID, RESERVED_DATA, ASSN_ENTSUMPROJID, ASSN_ACT_FINISH, ASSN_ACT_START, ASSN_ACWP, ASSN_BCWP,
				ASSN_BCWS, ASSN_RES_TYPE, ASSN_IS_OVERALLOCATED, ASSN_WORK_CONTOUR, ASSN_START_VAR, ASSN_FINISH_VAR, ASSN_UPDATE_NEEDED, ASSN_HAS_LINKED_FIELDS, ASSN_IS_CONFIRMED, ASSN_RESPONSE_PENDING,
				ASSN_HAS_NOTES, ASSN_TEAM_STATUS_PENDING, ASSN_START_DATE, ASSN_FINISH_DATE, ASSN_DELAY, ASSN_DELAY_FMT, ASSN_LEVELING_DELAY, ASSN_COST_RATE_TABLE, ASSN_MATERIAL_RATE_FMT, ASSN_UNITS,
				ASSN_WORK, ASSN_ACT_WORK, ASSN_REG_WORK, ASSN_REM_WORK, ASSN_COST, ASSN_ACT_COST, ASSN_REM_COST, ASSN_OVT_WORK, ASSN_ACT_OVT_WORK, ASSN_REM_OVT_WORK,
				ASSN_ACT_OVT_COST, ASSN_REM_OVT_COST, ASSN_RTF_NOTES, ASSN_BOOKING_TYPE, ASSN_PARENT_UID, WASSN_REMOVED_BY_RES, TASK_NAME, WRES_UID_MANAGER, ASSN_LAST_WORK, WASSN_COMMENTS,
				WASSN_HISTORY_NOTES, WASSN_NOTE_STATUS, TASK_IS_SUMMARY, WASSN_IS_CONFIRMED, WASSN_MGR_UPDATED, WASSN_LOCKDOWN_BY_MANAGER, WASSN_CREATED_BY_RES_UID, WASSN_CURRENT_TRACKING_MODE, WASSN_UPDATE_TRACKING_MODE, WASSN_SEND_UPDATE_NEEDED,
				WASSN_DELETED_IN_PROJ, WASSN_RESOURCE_UPDATE, WASSN_REQUEST_UPDATE, WASSN_UPDATES_ACCEPTED, WASSN_ACTUALS_PENDING, WASSN_DELEG_PENDING, WASSN_IS_DELEGATED, WASSN_IS_NEW_ASSN, WASSN_UPDATE_STATUS, WASSN_LAST_DELEG_UID,
				ASSN_PCT_WORK_COMPLETE, WASSN_SEND_UPDATE_DATE, WASSN_SUMMARY_PROGRESS, WRES_TEAM_LEAD_UID, WNWRK_UID, WNWORK_ENTRY_UID, RES_UID_OWNER, WASSN_ASSIGNED_TO_EXISTING, RESERVED_DATA1, RESERVED_DATA2,
				RESERVED_DATA3, ASSN_BINARY_DATA, ASSN_CONTOUR_DATA, ASSN_TD_MOD_DATE, ASSN_TD_MOD_COUNTER, ASSN_OVT_COST, ASSN_RESUME_DATE, ASSN_STOP_DATE, ASSN_IS_PUBLISHED, ASSN_DEMAND_REQ,
				ASSN_COST_IS_VALID, ASSN_COST_IS_EDITED, ASSN_OTHER_TYPE, WASSN_UPDATE_CONFLICT, DELETED_FLAG, ASSN_CV, ASSN_HYPERLINK_FRIENDLY_NAME, ASSN_HYPERLINK_ADDRESS, ASSN_HYPERLINK_SUB_ADDRESS, ASSN_NOTES,
				ASSN_VAC, ASSN_SV, ASSN_WORK_VAR, ASSN_COST_VAR, ASSN_BUDGET_WORK, ASSN_BUDGET_COST, ASSN_TASK_MANAGEMENT_FLAGS, ASSN_SYS_IGNORE_RES_CAL, CREATED_DATE, MOD_DATE,
				ASSN_TRANS_ACTION_ENUM, CREATED_REV_COUNTER, MOD_REV_COUNTER, ASSN_WINPROJ_UNIQUE_ID
			};
			mSP_ASSIGNMENTSRow.ItemArray = itemArray;
			base.Rows.Add(mSP_ASSIGNMENTSRow);
			return mSP_ASSIGNMENTSRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_ASSIGNMENTSRow FindByASSN_UID(Guid ASSN_UID)
		{
			return (MSP_ASSIGNMENTSRow)base.Rows.Find(new object[1] { ASSN_UID });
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
			MSP_ASSIGNMENTSDataTable mSP_ASSIGNMENTSDataTable = (MSP_ASSIGNMENTSDataTable)base.Clone();
			mSP_ASSIGNMENTSDataTable.InitVars();
			return mSP_ASSIGNMENTSDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new MSP_ASSIGNMENTSDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRESERVED_DATA = base.Columns["RESERVED_DATA"];
			columnASSN_ENTSUMPROJID = base.Columns["ASSN_ENTSUMPROJID"];
			columnASSN_ACT_FINISH = base.Columns["ASSN_ACT_FINISH"];
			columnASSN_ACT_START = base.Columns["ASSN_ACT_START"];
			columnASSN_ACWP = base.Columns["ASSN_ACWP"];
			columnASSN_BCWP = base.Columns["ASSN_BCWP"];
			columnASSN_BCWS = base.Columns["ASSN_BCWS"];
			columnASSN_RES_TYPE = base.Columns["ASSN_RES_TYPE"];
			columnASSN_IS_OVERALLOCATED = base.Columns["ASSN_IS_OVERALLOCATED"];
			columnASSN_WORK_CONTOUR = base.Columns["ASSN_WORK_CONTOUR"];
			columnASSN_START_VAR = base.Columns["ASSN_START_VAR"];
			columnASSN_FINISH_VAR = base.Columns["ASSN_FINISH_VAR"];
			columnASSN_UPDATE_NEEDED = base.Columns["ASSN_UPDATE_NEEDED"];
			columnASSN_HAS_LINKED_FIELDS = base.Columns["ASSN_HAS_LINKED_FIELDS"];
			columnASSN_IS_CONFIRMED = base.Columns["ASSN_IS_CONFIRMED"];
			columnASSN_RESPONSE_PENDING = base.Columns["ASSN_RESPONSE_PENDING"];
			columnASSN_HAS_NOTES = base.Columns["ASSN_HAS_NOTES"];
			columnASSN_TEAM_STATUS_PENDING = base.Columns["ASSN_TEAM_STATUS_PENDING"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnASSN_DELAY = base.Columns["ASSN_DELAY"];
			columnASSN_DELAY_FMT = base.Columns["ASSN_DELAY_FMT"];
			columnASSN_LEVELING_DELAY = base.Columns["ASSN_LEVELING_DELAY"];
			columnASSN_COST_RATE_TABLE = base.Columns["ASSN_COST_RATE_TABLE"];
			columnASSN_MATERIAL_RATE_FMT = base.Columns["ASSN_MATERIAL_RATE_FMT"];
			columnASSN_UNITS = base.Columns["ASSN_UNITS"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnASSN_ACT_WORK = base.Columns["ASSN_ACT_WORK"];
			columnASSN_REG_WORK = base.Columns["ASSN_REG_WORK"];
			columnASSN_REM_WORK = base.Columns["ASSN_REM_WORK"];
			columnASSN_COST = base.Columns["ASSN_COST"];
			columnASSN_ACT_COST = base.Columns["ASSN_ACT_COST"];
			columnASSN_REM_COST = base.Columns["ASSN_REM_COST"];
			columnASSN_OVT_WORK = base.Columns["ASSN_OVT_WORK"];
			columnASSN_ACT_OVT_WORK = base.Columns["ASSN_ACT_OVT_WORK"];
			columnASSN_REM_OVT_WORK = base.Columns["ASSN_REM_OVT_WORK"];
			columnASSN_ACT_OVT_COST = base.Columns["ASSN_ACT_OVT_COST"];
			columnASSN_REM_OVT_COST = base.Columns["ASSN_REM_OVT_COST"];
			columnASSN_RTF_NOTES = base.Columns["ASSN_RTF_NOTES"];
			columnASSN_BOOKING_TYPE = base.Columns["ASSN_BOOKING_TYPE"];
			columnASSN_PARENT_UID = base.Columns["ASSN_PARENT_UID"];
			columnWASSN_REMOVED_BY_RES = base.Columns["WASSN_REMOVED_BY_RES"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnWRES_UID_MANAGER = base.Columns["WRES_UID_MANAGER"];
			columnASSN_LAST_WORK = base.Columns["ASSN_LAST_WORK"];
			columnWASSN_COMMENTS = base.Columns["WASSN_COMMENTS"];
			columnWASSN_HISTORY_NOTES = base.Columns["WASSN_HISTORY_NOTES"];
			columnWASSN_NOTE_STATUS = base.Columns["WASSN_NOTE_STATUS"];
			columnTASK_IS_SUMMARY = base.Columns["TASK_IS_SUMMARY"];
			columnWASSN_IS_CONFIRMED = base.Columns["WASSN_IS_CONFIRMED"];
			columnWASSN_MGR_UPDATED = base.Columns["WASSN_MGR_UPDATED"];
			columnWASSN_LOCKDOWN_BY_MANAGER = base.Columns["WASSN_LOCKDOWN_BY_MANAGER"];
			columnWASSN_CREATED_BY_RES_UID = base.Columns["WASSN_CREATED_BY_RES_UID"];
			columnWASSN_CURRENT_TRACKING_MODE = base.Columns["WASSN_CURRENT_TRACKING_MODE"];
			columnWASSN_UPDATE_TRACKING_MODE = base.Columns["WASSN_UPDATE_TRACKING_MODE"];
			columnWASSN_SEND_UPDATE_NEEDED = base.Columns["WASSN_SEND_UPDATE_NEEDED"];
			columnWASSN_DELETED_IN_PROJ = base.Columns["WASSN_DELETED_IN_PROJ"];
			columnWASSN_RESOURCE_UPDATE = base.Columns["WASSN_RESOURCE_UPDATE"];
			columnWASSN_REQUEST_UPDATE = base.Columns["WASSN_REQUEST_UPDATE"];
			columnWASSN_UPDATES_ACCEPTED = base.Columns["WASSN_UPDATES_ACCEPTED"];
			columnWASSN_ACTUALS_PENDING = base.Columns["WASSN_ACTUALS_PENDING"];
			columnWASSN_DELEG_PENDING = base.Columns["WASSN_DELEG_PENDING"];
			columnWASSN_IS_DELEGATED = base.Columns["WASSN_IS_DELEGATED"];
			columnWASSN_IS_NEW_ASSN = base.Columns["WASSN_IS_NEW_ASSN"];
			columnWASSN_UPDATE_STATUS = base.Columns["WASSN_UPDATE_STATUS"];
			columnWASSN_LAST_DELEG_UID = base.Columns["WASSN_LAST_DELEG_UID"];
			columnASSN_PCT_WORK_COMPLETE = base.Columns["ASSN_PCT_WORK_COMPLETE"];
			columnWASSN_SEND_UPDATE_DATE = base.Columns["WASSN_SEND_UPDATE_DATE"];
			columnWASSN_SUMMARY_PROGRESS = base.Columns["WASSN_SUMMARY_PROGRESS"];
			columnWRES_TEAM_LEAD_UID = base.Columns["WRES_TEAM_LEAD_UID"];
			columnWNWRK_UID = base.Columns["WNWRK_UID"];
			columnWNWORK_ENTRY_UID = base.Columns["WNWORK_ENTRY_UID"];
			columnRES_UID_OWNER = base.Columns["RES_UID_OWNER"];
			columnWASSN_ASSIGNED_TO_EXISTING = base.Columns["WASSN_ASSIGNED_TO_EXISTING"];
			columnRESERVED_DATA1 = base.Columns["RESERVED_DATA1"];
			columnRESERVED_DATA2 = base.Columns["RESERVED_DATA2"];
			columnRESERVED_DATA3 = base.Columns["RESERVED_DATA3"];
			columnASSN_BINARY_DATA = base.Columns["ASSN_BINARY_DATA"];
			columnASSN_CONTOUR_DATA = base.Columns["ASSN_CONTOUR_DATA"];
			columnASSN_TD_MOD_DATE = base.Columns["ASSN_TD_MOD_DATE"];
			columnASSN_TD_MOD_COUNTER = base.Columns["ASSN_TD_MOD_COUNTER"];
			columnASSN_OVT_COST = base.Columns["ASSN_OVT_COST"];
			columnASSN_RESUME_DATE = base.Columns["ASSN_RESUME_DATE"];
			columnASSN_STOP_DATE = base.Columns["ASSN_STOP_DATE"];
			columnASSN_IS_PUBLISHED = base.Columns["ASSN_IS_PUBLISHED"];
			columnASSN_DEMAND_REQ = base.Columns["ASSN_DEMAND_REQ"];
			columnASSN_COST_IS_VALID = base.Columns["ASSN_COST_IS_VALID"];
			columnASSN_COST_IS_EDITED = base.Columns["ASSN_COST_IS_EDITED"];
			columnASSN_OTHER_TYPE = base.Columns["ASSN_OTHER_TYPE"];
			columnWASSN_UPDATE_CONFLICT = base.Columns["WASSN_UPDATE_CONFLICT"];
			columnDELETED_FLAG = base.Columns["DELETED_FLAG"];
			columnASSN_CV = base.Columns["ASSN_CV"];
			columnASSN_HYPERLINK_FRIENDLY_NAME = base.Columns["ASSN_HYPERLINK_FRIENDLY_NAME"];
			columnASSN_HYPERLINK_ADDRESS = base.Columns["ASSN_HYPERLINK_ADDRESS"];
			columnASSN_HYPERLINK_SUB_ADDRESS = base.Columns["ASSN_HYPERLINK_SUB_ADDRESS"];
			columnASSN_NOTES = base.Columns["ASSN_NOTES"];
			columnASSN_VAC = base.Columns["ASSN_VAC"];
			columnASSN_SV = base.Columns["ASSN_SV"];
			columnASSN_WORK_VAR = base.Columns["ASSN_WORK_VAR"];
			columnASSN_COST_VAR = base.Columns["ASSN_COST_VAR"];
			columnASSN_BUDGET_WORK = base.Columns["ASSN_BUDGET_WORK"];
			columnASSN_BUDGET_COST = base.Columns["ASSN_BUDGET_COST"];
			columnASSN_TASK_MANAGEMENT_FLAGS = base.Columns["ASSN_TASK_MANAGEMENT_FLAGS"];
			columnASSN_SYS_IGNORE_RES_CAL = base.Columns["ASSN_SYS_IGNORE_RES_CAL"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnASSN_TRANS_ACTION_ENUM = base.Columns["ASSN_TRANS_ACTION_ENUM"];
			columnCREATED_REV_COUNTER = base.Columns["CREATED_REV_COUNTER"];
			columnMOD_REV_COUNTER = base.Columns["MOD_REV_COUNTER"];
			columnASSN_WINPROJ_UNIQUE_ID = base.Columns["ASSN_WINPROJ_UNIQUE_ID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRESERVED_DATA = new DataColumn("RESERVED_DATA", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRESERVED_DATA);
			columnASSN_ENTSUMPROJID = new DataColumn("ASSN_ENTSUMPROJID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_ENTSUMPROJID);
			columnASSN_ACT_FINISH = new DataColumn("ASSN_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_FINISH);
			columnASSN_ACT_START = new DataColumn("ASSN_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_START);
			columnASSN_ACWP = new DataColumn("ASSN_ACWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACWP);
			columnASSN_BCWP = new DataColumn("ASSN_BCWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_BCWP);
			columnASSN_BCWS = new DataColumn("ASSN_BCWS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_BCWS);
			columnASSN_RES_TYPE = new DataColumn("ASSN_RES_TYPE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_RES_TYPE);
			columnASSN_IS_OVERALLOCATED = new DataColumn("ASSN_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_OVERALLOCATED);
			columnASSN_WORK_CONTOUR = new DataColumn("ASSN_WORK_CONTOUR", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK_CONTOUR);
			columnASSN_START_VAR = new DataColumn("ASSN_START_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_VAR);
			columnASSN_FINISH_VAR = new DataColumn("ASSN_FINISH_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_VAR);
			columnASSN_UPDATE_NEEDED = new DataColumn("ASSN_UPDATE_NEEDED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_UPDATE_NEEDED);
			columnASSN_HAS_LINKED_FIELDS = new DataColumn("ASSN_HAS_LINKED_FIELDS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_HAS_LINKED_FIELDS);
			columnASSN_IS_CONFIRMED = new DataColumn("ASSN_IS_CONFIRMED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_CONFIRMED);
			columnASSN_RESPONSE_PENDING = new DataColumn("ASSN_RESPONSE_PENDING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESPONSE_PENDING);
			columnASSN_HAS_NOTES = new DataColumn("ASSN_HAS_NOTES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_HAS_NOTES);
			columnASSN_TEAM_STATUS_PENDING = new DataColumn("ASSN_TEAM_STATUS_PENDING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_TEAM_STATUS_PENDING);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnASSN_DELAY = new DataColumn("ASSN_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_DELAY);
			columnASSN_DELAY_FMT = new DataColumn("ASSN_DELAY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_DELAY_FMT);
			columnASSN_LEVELING_DELAY = new DataColumn("ASSN_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_LEVELING_DELAY);
			columnASSN_COST_RATE_TABLE = new DataColumn("ASSN_COST_RATE_TABLE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_RATE_TABLE);
			columnASSN_MATERIAL_RATE_FMT = new DataColumn("ASSN_MATERIAL_RATE_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_MATERIAL_RATE_FMT);
			columnASSN_UNITS = new DataColumn("ASSN_UNITS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_UNITS);
			columnASSN_WORK = new DataColumn("ASSN_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK);
			columnASSN_ACT_WORK = new DataColumn("ASSN_ACT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_WORK);
			columnASSN_REG_WORK = new DataColumn("ASSN_REG_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REG_WORK);
			columnASSN_REM_WORK = new DataColumn("ASSN_REM_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_WORK);
			columnASSN_COST = new DataColumn("ASSN_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST);
			columnASSN_ACT_COST = new DataColumn("ASSN_ACT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_COST);
			columnASSN_REM_COST = new DataColumn("ASSN_REM_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_COST);
			columnASSN_OVT_WORK = new DataColumn("ASSN_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_OVT_WORK);
			columnASSN_ACT_OVT_WORK = new DataColumn("ASSN_ACT_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_WORK);
			columnASSN_REM_OVT_WORK = new DataColumn("ASSN_REM_OVT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_WORK);
			columnASSN_ACT_OVT_COST = new DataColumn("ASSN_ACT_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_COST);
			columnASSN_REM_OVT_COST = new DataColumn("ASSN_REM_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_COST);
			columnASSN_RTF_NOTES = new DataColumn("ASSN_RTF_NOTES", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnASSN_RTF_NOTES);
			columnASSN_BOOKING_TYPE = new DataColumn("ASSN_BOOKING_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_BOOKING_TYPE);
			columnASSN_PARENT_UID = new DataColumn("ASSN_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_PARENT_UID);
			columnWASSN_REMOVED_BY_RES = new DataColumn("WASSN_REMOVED_BY_RES", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWASSN_REMOVED_BY_RES);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnWRES_UID_MANAGER = new DataColumn("WRES_UID_MANAGER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWRES_UID_MANAGER);
			columnASSN_LAST_WORK = new DataColumn("ASSN_LAST_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_LAST_WORK);
			columnWASSN_COMMENTS = new DataColumn("WASSN_COMMENTS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWASSN_COMMENTS);
			columnWASSN_HISTORY_NOTES = new DataColumn("WASSN_HISTORY_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWASSN_HISTORY_NOTES);
			columnWASSN_NOTE_STATUS = new DataColumn("WASSN_NOTE_STATUS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_NOTE_STATUS);
			columnTASK_IS_SUMMARY = new DataColumn("TASK_IS_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUMMARY);
			columnWASSN_IS_CONFIRMED = new DataColumn("WASSN_IS_CONFIRMED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_IS_CONFIRMED);
			columnWASSN_MGR_UPDATED = new DataColumn("WASSN_MGR_UPDATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_MGR_UPDATED);
			columnWASSN_LOCKDOWN_BY_MANAGER = new DataColumn("WASSN_LOCKDOWN_BY_MANAGER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_LOCKDOWN_BY_MANAGER);
			columnWASSN_CREATED_BY_RES_UID = new DataColumn("WASSN_CREATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWASSN_CREATED_BY_RES_UID);
			columnWASSN_CURRENT_TRACKING_MODE = new DataColumn("WASSN_CURRENT_TRACKING_MODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_CURRENT_TRACKING_MODE);
			columnWASSN_UPDATE_TRACKING_MODE = new DataColumn("WASSN_UPDATE_TRACKING_MODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_TRACKING_MODE);
			columnWASSN_SEND_UPDATE_NEEDED = new DataColumn("WASSN_SEND_UPDATE_NEEDED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_SEND_UPDATE_NEEDED);
			columnWASSN_DELETED_IN_PROJ = new DataColumn("WASSN_DELETED_IN_PROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_DELETED_IN_PROJ);
			columnWASSN_RESOURCE_UPDATE = new DataColumn("WASSN_RESOURCE_UPDATE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_RESOURCE_UPDATE);
			columnWASSN_REQUEST_UPDATE = new DataColumn("WASSN_REQUEST_UPDATE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_REQUEST_UPDATE);
			columnWASSN_UPDATES_ACCEPTED = new DataColumn("WASSN_UPDATES_ACCEPTED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATES_ACCEPTED);
			columnWASSN_ACTUALS_PENDING = new DataColumn("WASSN_ACTUALS_PENDING", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWASSN_ACTUALS_PENDING);
			columnWASSN_DELEG_PENDING = new DataColumn("WASSN_DELEG_PENDING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_DELEG_PENDING);
			columnWASSN_IS_DELEGATED = new DataColumn("WASSN_IS_DELEGATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_IS_DELEGATED);
			columnWASSN_IS_NEW_ASSN = new DataColumn("WASSN_IS_NEW_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_IS_NEW_ASSN);
			columnWASSN_UPDATE_STATUS = new DataColumn("WASSN_UPDATE_STATUS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_STATUS);
			columnWASSN_LAST_DELEG_UID = new DataColumn("WASSN_LAST_DELEG_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWASSN_LAST_DELEG_UID);
			columnASSN_PCT_WORK_COMPLETE = new DataColumn("ASSN_PCT_WORK_COMPLETE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_PCT_WORK_COMPLETE);
			columnWASSN_SEND_UPDATE_DATE = new DataColumn("WASSN_SEND_UPDATE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWASSN_SEND_UPDATE_DATE);
			columnWASSN_SUMMARY_PROGRESS = new DataColumn("WASSN_SUMMARY_PROGRESS", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWASSN_SUMMARY_PROGRESS);
			columnWRES_TEAM_LEAD_UID = new DataColumn("WRES_TEAM_LEAD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWRES_TEAM_LEAD_UID);
			columnWNWRK_UID = new DataColumn("WNWRK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWNWRK_UID);
			columnWNWORK_ENTRY_UID = new DataColumn("WNWORK_ENTRY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWNWORK_ENTRY_UID);
			columnRES_UID_OWNER = new DataColumn("RES_UID_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID_OWNER);
			columnWASSN_ASSIGNED_TO_EXISTING = new DataColumn("WASSN_ASSIGNED_TO_EXISTING", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWASSN_ASSIGNED_TO_EXISTING);
			columnRESERVED_DATA1 = new DataColumn("RESERVED_DATA1", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRESERVED_DATA1);
			columnRESERVED_DATA2 = new DataColumn("RESERVED_DATA2", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRESERVED_DATA2);
			columnRESERVED_DATA3 = new DataColumn("RESERVED_DATA3", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRESERVED_DATA3);
			columnASSN_BINARY_DATA = new DataColumn("ASSN_BINARY_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnASSN_BINARY_DATA);
			columnASSN_CONTOUR_DATA = new DataColumn("ASSN_CONTOUR_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnASSN_CONTOUR_DATA);
			columnASSN_TD_MOD_DATE = new DataColumn("ASSN_TD_MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_TD_MOD_DATE);
			columnASSN_TD_MOD_COUNTER = new DataColumn("ASSN_TD_MOD_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_TD_MOD_COUNTER);
			columnASSN_OVT_COST = new DataColumn("ASSN_OVT_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_OVT_COST);
			columnASSN_RESUME_DATE = new DataColumn("ASSN_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESUME_DATE);
			columnASSN_STOP_DATE = new DataColumn("ASSN_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_STOP_DATE);
			columnASSN_IS_PUBLISHED = new DataColumn("ASSN_IS_PUBLISHED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_PUBLISHED);
			columnASSN_DEMAND_REQ = new DataColumn("ASSN_DEMAND_REQ", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_DEMAND_REQ);
			columnASSN_COST_IS_VALID = new DataColumn("ASSN_COST_IS_VALID", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_IS_VALID);
			columnASSN_COST_IS_EDITED = new DataColumn("ASSN_COST_IS_EDITED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_IS_EDITED);
			columnASSN_OTHER_TYPE = new DataColumn("ASSN_OTHER_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_OTHER_TYPE);
			columnWASSN_UPDATE_CONFLICT = new DataColumn("WASSN_UPDATE_CONFLICT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_CONFLICT);
			columnDELETED_FLAG = new DataColumn("DELETED_FLAG", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnDELETED_FLAG);
			columnASSN_CV = new DataColumn("ASSN_CV", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_CV);
			columnASSN_HYPERLINK_FRIENDLY_NAME = new DataColumn("ASSN_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_HYPERLINK_FRIENDLY_NAME);
			columnASSN_HYPERLINK_ADDRESS = new DataColumn("ASSN_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_HYPERLINK_ADDRESS);
			columnASSN_HYPERLINK_SUB_ADDRESS = new DataColumn("ASSN_HYPERLINK_SUB_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_HYPERLINK_SUB_ADDRESS);
			columnASSN_NOTES = new DataColumn("ASSN_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_NOTES);
			columnASSN_VAC = new DataColumn("ASSN_VAC", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_VAC);
			columnASSN_SV = new DataColumn("ASSN_SV", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_SV);
			columnASSN_WORK_VAR = new DataColumn("ASSN_WORK_VAR", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK_VAR);
			columnASSN_COST_VAR = new DataColumn("ASSN_COST_VAR", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_VAR);
			columnASSN_BUDGET_WORK = new DataColumn("ASSN_BUDGET_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_BUDGET_WORK);
			columnASSN_BUDGET_COST = new DataColumn("ASSN_BUDGET_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_BUDGET_COST);
			columnASSN_TASK_MANAGEMENT_FLAGS = new DataColumn("ASSN_TASK_MANAGEMENT_FLAGS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_TASK_MANAGEMENT_FLAGS);
			columnASSN_SYS_IGNORE_RES_CAL = new DataColumn("ASSN_SYS_IGNORE_RES_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_SYS_IGNORE_RES_CAL);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnASSN_TRANS_ACTION_ENUM = new DataColumn("ASSN_TRANS_ACTION_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_ACTION_ENUM);
			columnCREATED_REV_COUNTER = new DataColumn("CREATED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCREATED_REV_COUNTER);
			columnMOD_REV_COUNTER = new DataColumn("MOD_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMOD_REV_COUNTER);
			columnASSN_WINPROJ_UNIQUE_ID = new DataColumn("ASSN_WINPROJ_UNIQUE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_WINPROJ_UNIQUE_ID);
			base.Constraints.Add(new UniqueConstraint("MSP_ASSIGNMENTS_Constraint1", new DataColumn[1] { columnASSN_UID }, isPrimaryKey: true));
			columnASSN_UID.AllowDBNull = false;
			columnASSN_UID.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnRESERVED_DATA.MaxLength = 1;
			columnASSN_ACWP.DefaultValue = 0m;
			columnASSN_BCWP.DefaultValue = 0m;
			columnASSN_BCWS.DefaultValue = 0m;
			columnASSN_RES_TYPE.AllowDBNull = false;
			columnASSN_RES_TYPE.DefaultValue = false;
			columnASSN_IS_OVERALLOCATED.AllowDBNull = false;
			columnASSN_IS_OVERALLOCATED.DefaultValue = false;
			columnASSN_UPDATE_NEEDED.AllowDBNull = false;
			columnASSN_UPDATE_NEEDED.DefaultValue = false;
			columnASSN_IS_CONFIRMED.DefaultValue = false;
			columnASSN_ACT_WORK.DefaultValue = 0m;
			columnASSN_REG_WORK.DefaultValue = 0m;
			columnASSN_REM_WORK.DefaultValue = 0m;
			columnASSN_BOOKING_TYPE.AllowDBNull = false;
			columnASSN_BOOKING_TYPE.DefaultValue = (short)0;
			columnWASSN_REMOVED_BY_RES.DefaultValue = (byte)0;
			columnTASK_NAME.MaxLength = 255;
			columnWRES_UID_MANAGER.AllowDBNull = false;
			columnWASSN_COMMENTS.MaxLength = 1073741823;
			columnWASSN_HISTORY_NOTES.MaxLength = 1073741823;
			columnWASSN_IS_CONFIRMED.DefaultValue = false;
			columnWASSN_MGR_UPDATED.DefaultValue = false;
			columnWASSN_LOCKDOWN_BY_MANAGER.AllowDBNull = false;
			columnWASSN_LOCKDOWN_BY_MANAGER.DefaultValue = false;
			columnWASSN_SEND_UPDATE_NEEDED.DefaultValue = false;
			columnWASSN_DELETED_IN_PROJ.DefaultValue = false;
			columnWASSN_RESOURCE_UPDATE.DefaultValue = false;
			columnWASSN_REQUEST_UPDATE.DefaultValue = false;
			columnWASSN_UPDATES_ACCEPTED.DefaultValue = false;
			columnWASSN_DELEG_PENDING.DefaultValue = false;
			columnWASSN_IS_DELEGATED.DefaultValue = false;
			columnWASSN_IS_NEW_ASSN.DefaultValue = true;
			columnASSN_PCT_WORK_COMPLETE.DefaultValue = (short)0;
			columnASSN_TD_MOD_DATE.AllowDBNull = false;
			columnASSN_TD_MOD_COUNTER.AllowDBNull = false;
			columnASSN_DEMAND_REQ.AllowDBNull = false;
			columnASSN_DEMAND_REQ.DefaultValue = (byte)0;
			columnASSN_OTHER_TYPE.AllowDBNull = false;
			columnASSN_OTHER_TYPE.DefaultValue = (byte)0;
			columnWASSN_UPDATE_CONFLICT.DefaultValue = false;
			columnDELETED_FLAG.DefaultValue = false;
			columnASSN_HYPERLINK_FRIENDLY_NAME.MaxLength = 255;
			columnASSN_HYPERLINK_ADDRESS.MaxLength = 255;
			columnASSN_HYPERLINK_SUB_ADDRESS.MaxLength = 255;
			columnASSN_NOTES.MaxLength = 255;
			columnASSN_TASK_MANAGEMENT_FLAGS.AllowDBNull = false;
			columnASSN_TASK_MANAGEMENT_FLAGS.DefaultValue = 0;
			columnASSN_SYS_IGNORE_RES_CAL.AllowDBNull = false;
			columnASSN_SYS_IGNORE_RES_CAL.DefaultValue = false;
			columnCREATED_DATE.AllowDBNull = false;
			columnMOD_DATE.AllowDBNull = false;
			columnASSN_TRANS_ACTION_ENUM.AllowDBNull = false;
			columnASSN_TRANS_ACTION_ENUM.DefaultValue = (byte)0;
			columnCREATED_REV_COUNTER.AllowDBNull = false;
			columnMOD_REV_COUNTER.AllowDBNull = false;
			columnASSN_WINPROJ_UNIQUE_ID.AllowDBNull = false;
			columnASSN_WINPROJ_UNIQUE_ID.DefaultValue = -1;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_ASSIGNMENTSRow NewMSP_ASSIGNMENTSRow()
		{
			return (MSP_ASSIGNMENTSRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new MSP_ASSIGNMENTSRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(MSP_ASSIGNMENTSRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.MSP_ASSIGNMENTSRowChanged != null)
			{
				this.MSP_ASSIGNMENTSRowChanged(this, new MSP_ASSIGNMENTSRowChangeEvent((MSP_ASSIGNMENTSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.MSP_ASSIGNMENTSRowChanging != null)
			{
				this.MSP_ASSIGNMENTSRowChanging(this, new MSP_ASSIGNMENTSRowChangeEvent((MSP_ASSIGNMENTSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.MSP_ASSIGNMENTSRowDeleted != null)
			{
				this.MSP_ASSIGNMENTSRowDeleted(this, new MSP_ASSIGNMENTSRowChangeEvent((MSP_ASSIGNMENTSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.MSP_ASSIGNMENTSRowDeleting != null)
			{
				this.MSP_ASSIGNMENTSRowDeleting(this, new MSP_ASSIGNMENTSRowChangeEvent((MSP_ASSIGNMENTSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveMSP_ASSIGNMENTSRow(MSP_ASSIGNMENTSRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectServiceDataSet projectServiceDataSet = new ProjectServiceDataSet();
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
			xmlSchemaAttribute.FixedValue = projectServiceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "MSP_ASSIGNMENTSDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectServiceDataSet.GetSchemaSerializable();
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
	public class MSP_LINKSDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLINK_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnRESERVED_DATA;

		private DataColumn columnLINK_IS_CROSS_PROJ;

		private DataColumn columnLINK_PRED_UID;

		private DataColumn columnLINK_SUCC_UID;

		private DataColumn columnLINK_TYPE;

		private DataColumn columnLINK_LAG_FMT;

		private DataColumn columnLINK_LAG;

		private DataColumn columnLINK_BINARY_DATA;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_REV_COUNTER;

		private DataColumn columnMOD_REV_COUNTER;

		private DataColumn columnLINK_WINPROJ_UNIQUE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_UIDColumn => columnLINK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESERVED_DATAColumn => columnRESERVED_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_IS_CROSS_PROJColumn => columnLINK_IS_CROSS_PROJ;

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
		public DataColumn LINK_LAG_FMTColumn => columnLINK_LAG_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_LAGColumn => columnLINK_LAG;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_BINARY_DATAColumn => columnLINK_BINARY_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_REV_COUNTERColumn => columnCREATED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_REV_COUNTERColumn => columnMOD_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LINK_WINPROJ_UNIQUE_IDColumn => columnLINK_WINPROJ_UNIQUE_ID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_LINKSRow this[int index] => (MSP_LINKSRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_LINKSRowChangeEventHandler MSP_LINKSRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_LINKSRowChangeEventHandler MSP_LINKSRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_LINKSRowChangeEventHandler MSP_LINKSRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_LINKSRowChangeEventHandler MSP_LINKSRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_LINKSDataTable()
		{
			base.TableName = "MSP_LINKS";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_LINKSDataTable(DataTable table)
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
		protected MSP_LINKSDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddMSP_LINKSRow(MSP_LINKSRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_LINKSRow AddMSP_LINKSRow(Guid LINK_UID, Guid PROJ_UID, string RESERVED_DATA, bool LINK_IS_CROSS_PROJ, Guid LINK_PRED_UID, Guid LINK_SUCC_UID, short LINK_TYPE, short LINK_LAG_FMT, int LINK_LAG, byte[] LINK_BINARY_DATA, DateTime CREATED_DATE, DateTime MOD_DATE, int CREATED_REV_COUNTER, int MOD_REV_COUNTER, int LINK_WINPROJ_UNIQUE_ID)
		{
			MSP_LINKSRow mSP_LINKSRow = (MSP_LINKSRow)NewRow();
			object[] itemArray = new object[15]
			{
				LINK_UID, PROJ_UID, RESERVED_DATA, LINK_IS_CROSS_PROJ, LINK_PRED_UID, LINK_SUCC_UID, LINK_TYPE, LINK_LAG_FMT, LINK_LAG, LINK_BINARY_DATA,
				CREATED_DATE, MOD_DATE, CREATED_REV_COUNTER, MOD_REV_COUNTER, LINK_WINPROJ_UNIQUE_ID
			};
			mSP_LINKSRow.ItemArray = itemArray;
			base.Rows.Add(mSP_LINKSRow);
			return mSP_LINKSRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_LINKSRow FindByLINK_UIDPROJ_UID(Guid LINK_UID, Guid PROJ_UID)
		{
			return (MSP_LINKSRow)base.Rows.Find(new object[2] { LINK_UID, PROJ_UID });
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
			MSP_LINKSDataTable mSP_LINKSDataTable = (MSP_LINKSDataTable)base.Clone();
			mSP_LINKSDataTable.InitVars();
			return mSP_LINKSDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new MSP_LINKSDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLINK_UID = base.Columns["LINK_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnRESERVED_DATA = base.Columns["RESERVED_DATA"];
			columnLINK_IS_CROSS_PROJ = base.Columns["LINK_IS_CROSS_PROJ"];
			columnLINK_PRED_UID = base.Columns["LINK_PRED_UID"];
			columnLINK_SUCC_UID = base.Columns["LINK_SUCC_UID"];
			columnLINK_TYPE = base.Columns["LINK_TYPE"];
			columnLINK_LAG_FMT = base.Columns["LINK_LAG_FMT"];
			columnLINK_LAG = base.Columns["LINK_LAG"];
			columnLINK_BINARY_DATA = base.Columns["LINK_BINARY_DATA"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_REV_COUNTER = base.Columns["CREATED_REV_COUNTER"];
			columnMOD_REV_COUNTER = base.Columns["MOD_REV_COUNTER"];
			columnLINK_WINPROJ_UNIQUE_ID = base.Columns["LINK_WINPROJ_UNIQUE_ID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnLINK_UID = new DataColumn("LINK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLINK_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnRESERVED_DATA = new DataColumn("RESERVED_DATA", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRESERVED_DATA);
			columnLINK_IS_CROSS_PROJ = new DataColumn("LINK_IS_CROSS_PROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnLINK_IS_CROSS_PROJ);
			columnLINK_PRED_UID = new DataColumn("LINK_PRED_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLINK_PRED_UID);
			columnLINK_SUCC_UID = new DataColumn("LINK_SUCC_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLINK_SUCC_UID);
			columnLINK_TYPE = new DataColumn("LINK_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnLINK_TYPE);
			columnLINK_LAG_FMT = new DataColumn("LINK_LAG_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnLINK_LAG_FMT);
			columnLINK_LAG = new DataColumn("LINK_LAG", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLINK_LAG);
			columnLINK_BINARY_DATA = new DataColumn("LINK_BINARY_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnLINK_BINARY_DATA);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_REV_COUNTER = new DataColumn("CREATED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCREATED_REV_COUNTER);
			columnMOD_REV_COUNTER = new DataColumn("MOD_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMOD_REV_COUNTER);
			columnLINK_WINPROJ_UNIQUE_ID = new DataColumn("LINK_WINPROJ_UNIQUE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLINK_WINPROJ_UNIQUE_ID);
			base.Constraints.Add(new UniqueConstraint("MSP_LINKS_Constraint1", new DataColumn[2] { columnLINK_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnLINK_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnRESERVED_DATA.MaxLength = 1;
			columnLINK_IS_CROSS_PROJ.AllowDBNull = false;
			columnLINK_IS_CROSS_PROJ.DefaultValue = false;
			columnLINK_PRED_UID.AllowDBNull = false;
			columnCREATED_DATE.AllowDBNull = false;
			columnMOD_DATE.AllowDBNull = false;
			columnCREATED_REV_COUNTER.AllowDBNull = false;
			columnMOD_REV_COUNTER.AllowDBNull = false;
			columnLINK_WINPROJ_UNIQUE_ID.AllowDBNull = false;
			columnLINK_WINPROJ_UNIQUE_ID.DefaultValue = -1;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_LINKSRow NewMSP_LINKSRow()
		{
			return (MSP_LINKSRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new MSP_LINKSRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(MSP_LINKSRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.MSP_LINKSRowChanged != null)
			{
				this.MSP_LINKSRowChanged(this, new MSP_LINKSRowChangeEvent((MSP_LINKSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.MSP_LINKSRowChanging != null)
			{
				this.MSP_LINKSRowChanging(this, new MSP_LINKSRowChangeEvent((MSP_LINKSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.MSP_LINKSRowDeleted != null)
			{
				this.MSP_LINKSRowDeleted(this, new MSP_LINKSRowChangeEvent((MSP_LINKSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.MSP_LINKSRowDeleting != null)
			{
				this.MSP_LINKSRowDeleting(this, new MSP_LINKSRowChangeEvent((MSP_LINKSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveMSP_LINKSRow(MSP_LINKSRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectServiceDataSet projectServiceDataSet = new ProjectServiceDataSet();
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
			xmlSchemaAttribute.FixedValue = projectServiceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "MSP_LINKSDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectServiceDataSet.GetSchemaSerializable();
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
	public class MSP_TASKSDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTASK_UID;

		private DataColumn columnTASK_PUBLISHED_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_PARENT_UID;

		private DataColumn columnTASK_ACWP;

		private DataColumn columnTASK_BCWP;

		private DataColumn columnTASK_BCWS;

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

		private DataColumn columnTASK_COMPLETE_THROUGH;

		private DataColumn columnTASK_FREE_SLACK;

		private DataColumn columnTASK_OUTLINE_LEVEL;

		private DataColumn columnTASK_SCHED_DUR;

		private DataColumn columnTASK_SCHED_DUR_FMT;

		private DataColumn columnTASK_ACT_DUR;

		private DataColumn columnTASK_REM_DUR;

		private DataColumn columnTASK_CONSTRAINT_TYPE;

		private DataColumn columnTASK_LEVELING_DELAY;

		private DataColumn columnTASK_LEVELING_DELAY_FMT;

		private DataColumn columnTASK_SCHED_START;

		private DataColumn columnTASK_SCHED_FINISH;

		private DataColumn columnTASK_ACT_START;

		private DataColumn columnTASK_ACT_FINISH;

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

		private DataColumn columnTASK_ACT_WORK;

		private DataColumn columnTASK_REM_WORK;

		private DataColumn columnTASK_COST;

		private DataColumn columnTASK_FIXED_COST;

		private DataColumn columnTASK_ACT_COST;

		private DataColumn columnTASK_REM_COST;

		private DataColumn columnTASK_ACT_OVT_WORK;

		private DataColumn columnTASK_REM_OVT_WORK;

		private DataColumn columnTASK_OVT_COST;

		private DataColumn columnTASK_ACT_OVT_COST;

		private DataColumn columnTASK_REM_OVT_COST;

		private DataColumn columnTASK_WBS;

		private DataColumn columnTASK_NAME;

		private DataColumn columnTASK_WBS_RIGHTMOST_LEVEL;

		private DataColumn columnTASK_RTF_NOTES;

		private DataColumn columnTASK_PHY_PCT_COMP;

		private DataColumn columnTASK_EAC;

		private DataColumn columnTASK_EVMETHOD;

		private DataColumn columnTASK_CONTOUR_DATA;

		private DataColumn columnTASK_BINARY_DATA;

		private DataColumn columnTASK_TD_MOD_DATE;

		private DataColumn columnTASK_TD_MOD_COUNTER;

		private DataColumn columnTASK_START_OFFSET;

		private DataColumn columnRESERVED_DATA;

		private DataColumn columnTASK_OPTINDX;

		private DataColumn columnTASK_SUMMARY_PROGRESS_DATE;

		private DataColumn columnTASK_IS_NULL;

		private DataColumn columnTASK_DELETED_IN_PROJ;

		private DataColumn columnTASK_COST_IS_VALID;

		private DataColumn columnDELETED_FLAG;

		private DataColumn columnTASK_IS_ROLLUP_ASSN;

		private DataColumn columnTASK_LOCKDOWN_BY_MANAGER;

		private DataColumn columnTASK_EXT_TASK_UID;

		private DataColumn columnTASK_EXT_PROJ_UID;

		private DataColumn columnTASK_CONTACT;

		private DataColumn columnTASK_CPI;

		private DataColumn columnTASK_CV;

		private DataColumn columnTASK_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnTASK_HYPERLINK_ADDRESS;

		private DataColumn columnTASK_HYPERLINK_SUB_ADDRESS;

		private DataColumn columnTASK_NOTES;

		private DataColumn columnTASK_SPI;

		private DataColumn columnTASK_SV;

		private DataColumn columnTASK_TCPI;

		private DataColumn columnTASK_WORK_VAR;

		private DataColumn columnTASK_COST_VAR;

		private DataColumn columnTASK_FINISH_SLACK;

		private DataColumn columnTASK_BUDGET_WORK;

		private DataColumn columnTASK_BUDGET_COST;

		private DataColumn columnTASK_WINPROJ_UNIQUE_ID;

		private DataColumn columnTASK_START_SLACK;

		private DataColumn columnTASK_COMMITMENT_TYPE;

		private DataColumn columnTASK_COMMITMENT_GUID;

		private DataColumn columnTASK_COMMITMENT_START;

		private DataColumn columnTASK_COMMITMENT_FINISH;

		private DataColumn columnTASK_IS_ACTIVE;

		private DataColumn columnTASK_IS_DISPSUMMARY;

		private DataColumn columnTASK_IS_MANUAL;

		private DataColumn columnTASK_DUR;

		private DataColumn columnTASK_DUR_FMT;

		private DataColumn columnTASK_START_DATE;

		private DataColumn columnTASK_FINISH_DATE;

		private DataColumn columnTASK_DUR_TXT;

		private DataColumn columnTASK_FINISH_TXT;

		private DataColumn columnTASK_START_TXT;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_REV_COUNTER;

		private DataColumn columnMOD_REV_COUNTER;

		private DataColumn columnWSS_LISTITEM_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PUBLISHED_UIDColumn => columnTASK_PUBLISHED_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PARENT_UIDColumn => columnTASK_PARENT_UID;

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
		public DataColumn TASK_COMPLETE_THROUGHColumn => columnTASK_COMPLETE_THROUGH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FREE_SLACKColumn => columnTASK_FREE_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_LEVELColumn => columnTASK_OUTLINE_LEVEL;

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
		public DataColumn TASK_LEVELING_DELAYColumn => columnTASK_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_DELAY_FMTColumn => columnTASK_LEVELING_DELAY_FMT;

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
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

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
		public DataColumn TASK_CONTOUR_DATAColumn => columnTASK_CONTOUR_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BINARY_DATAColumn => columnTASK_BINARY_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TD_MOD_DATEColumn => columnTASK_TD_MOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TD_MOD_COUNTERColumn => columnTASK_TD_MOD_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_OFFSETColumn => columnTASK_START_OFFSET;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESERVED_DATAColumn => columnRESERVED_DATA;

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
		public DataColumn DELETED_FLAGColumn => columnDELETED_FLAG;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ROLLUP_ASSNColumn => columnTASK_IS_ROLLUP_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LOCKDOWN_BY_MANAGERColumn => columnTASK_LOCKDOWN_BY_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EXT_TASK_UIDColumn => columnTASK_EXT_TASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EXT_PROJ_UIDColumn => columnTASK_EXT_PROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONTACTColumn => columnTASK_CONTACT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CPIColumn => columnTASK_CPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CVColumn => columnTASK_CV;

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
		public DataColumn TASK_NOTESColumn => columnTASK_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SPIColumn => columnTASK_SPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SVColumn => columnTASK_SV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TCPIColumn => columnTASK_TCPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WORK_VARColumn => columnTASK_WORK_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COST_VARColumn => columnTASK_COST_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_SLACKColumn => columnTASK_FINISH_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_WORKColumn => columnTASK_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_COSTColumn => columnTASK_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WINPROJ_UNIQUE_IDColumn => columnTASK_WINPROJ_UNIQUE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_SLACKColumn => columnTASK_START_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COMMITMENT_TYPEColumn => columnTASK_COMMITMENT_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COMMITMENT_GUIDColumn => columnTASK_COMMITMENT_GUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COMMITMENT_STARTColumn => columnTASK_COMMITMENT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COMMITMENT_FINISHColumn => columnTASK_COMMITMENT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ACTIVEColumn => columnTASK_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_DISPSUMMARYColumn => columnTASK_IS_DISPSUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MANUALColumn => columnTASK_IS_MANUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DURColumn => columnTASK_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_FMTColumn => columnTASK_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_DATEColumn => columnTASK_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_DATEColumn => columnTASK_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_TXTColumn => columnTASK_DUR_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_TXTColumn => columnTASK_FINISH_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_TXTColumn => columnTASK_START_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_REV_COUNTERColumn => columnCREATED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_REV_COUNTERColumn => columnMOD_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_LISTITEM_UIDColumn => columnWSS_LISTITEM_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_TASKSRow this[int index] => (MSP_TASKSRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_TASKSRowChangeEventHandler MSP_TASKSRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_TASKSRowChangeEventHandler MSP_TASKSRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_TASKSRowChangeEventHandler MSP_TASKSRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_TASKSRowChangeEventHandler MSP_TASKSRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_TASKSDataTable()
		{
			base.TableName = "MSP_TASKS";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_TASKSDataTable(DataTable table)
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
		protected MSP_TASKSDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddMSP_TASKSRow(MSP_TASKSRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_TASKSRow AddMSP_TASKSRow(Guid TASK_UID, Guid TASK_PUBLISHED_UID, Guid PROJ_UID, Guid TASK_PARENT_UID, decimal TASK_ACWP, decimal TASK_BCWP, decimal TASK_BCWS, int TASK_DUR_VAR, int TASK_FINISH_VAR, string TASK_OUTLINE_NUM, int TASK_START_VAR, bool TASK_IS_OVERALLOCATED, decimal TASK_OVT_WORK, decimal TASK_VAC, decimal TASK_REG_WORK, int TASK_TOTAL_SLACK, int TASK_ID, bool TASK_HAS_LINKED_FIELDS, bool TASK_IS_MILESTONE, bool TASK_IS_CRITICAL, bool TASK_IS_SUMMARY, bool TASK_IS_SUBPROJ, bool TASK_IS_MARKED, bool TASK_IGNORES_RES_CAL, bool TASK_IS_ROLLED_UP, bool TASK_IS_FROM_FINISH_SUBPROJ, bool TASK_BAR_IS_HIDDEN, bool TASK_IS_RECURRING, bool TASK_IS_RECURRING_SUMMARY, bool TASK_IS_EXTERNAL, bool TASK_IS_EFFORT_DRIVEN, bool TASK_IS_COLLAPSED, bool TASK_HAS_NOTES, bool TASK_IS_READONLY_SUBPROJ, bool TASK_LEVELING_CAN_SPLIT, bool TASK_LEVELING_ADJUSTS_ASSN, bool TASK_DUR_IS_EST, DateTime TASK_EARLY_FINISH, DateTime TASK_LATE_START, DateTime TASK_STOP_DATE, DateTime TASK_RESUME_DATE, DateTime TASK_COMPLETE_THROUGH, int TASK_FREE_SLACK, short TASK_OUTLINE_LEVEL, int TASK_SCHED_DUR, short TASK_SCHED_DUR_FMT, int TASK_ACT_DUR, int TASK_REM_DUR, short TASK_CONSTRAINT_TYPE, int TASK_LEVELING_DELAY, short TASK_LEVELING_DELAY_FMT, DateTime TASK_SCHED_START, DateTime TASK_SCHED_FINISH, DateTime TASK_ACT_START, DateTime TASK_ACT_FINISH, DateTime TASK_CONSTRAINT_DATE, short TASK_PRIORITY, short TASK_PCT_COMP, short TASK_PCT_WORK_COMP, short TASK_TYPE, short TASK_FIXED_COST_ACCRUAL, DateTime TASK_PRELEVELED_START, DateTime TASK_PRELEVELED_FINISH, DateTime TASK_EARLY_START, DateTime TASK_LATE_FINISH, Guid TASK_CAL_UID, DateTime TASK_DEADLINE, decimal TASK_WORK, decimal TASK_ACT_WORK, decimal TASK_REM_WORK, decimal TASK_COST, decimal TASK_FIXED_COST, decimal TASK_ACT_COST, decimal TASK_REM_COST, decimal TASK_ACT_OVT_WORK, decimal TASK_REM_OVT_WORK, decimal TASK_OVT_COST, decimal TASK_ACT_OVT_COST, decimal TASK_REM_OVT_COST, string TASK_WBS, string TASK_NAME, string TASK_WBS_RIGHTMOST_LEVEL, byte[] TASK_RTF_NOTES, short TASK_PHY_PCT_COMP, decimal TASK_EAC, short TASK_EVMETHOD, byte[] TASK_CONTOUR_DATA, byte[] TASK_BINARY_DATA, DateTime TASK_TD_MOD_DATE, int TASK_TD_MOD_COUNTER, int TASK_START_OFFSET, string RESERVED_DATA, decimal TASK_OPTINDX, DateTime TASK_SUMMARY_PROGRESS_DATE, bool TASK_IS_NULL, bool TASK_DELETED_IN_PROJ, bool TASK_COST_IS_VALID, bool DELETED_FLAG, bool TASK_IS_ROLLUP_ASSN, bool TASK_LOCKDOWN_BY_MANAGER, Guid TASK_EXT_TASK_UID, Guid TASK_EXT_PROJ_UID, string TASK_CONTACT, decimal TASK_CPI, decimal TASK_CV, string TASK_HYPERLINK_FRIENDLY_NAME, string TASK_HYPERLINK_ADDRESS, string TASK_HYPERLINK_SUB_ADDRESS, string TASK_NOTES, decimal TASK_SPI, decimal TASK_SV, decimal TASK_TCPI, decimal TASK_WORK_VAR, decimal TASK_COST_VAR, int TASK_FINISH_SLACK, decimal TASK_BUDGET_WORK, decimal TASK_BUDGET_COST, int TASK_WINPROJ_UNIQUE_ID, int TASK_START_SLACK, int TASK_COMMITMENT_TYPE, Guid TASK_COMMITMENT_GUID, DateTime TASK_COMMITMENT_START, DateTime TASK_COMMITMENT_FINISH, bool TASK_IS_ACTIVE, bool TASK_IS_DISPSUMMARY, bool TASK_IS_MANUAL, int TASK_DUR, short TASK_DUR_FMT, DateTime TASK_START_DATE, DateTime TASK_FINISH_DATE, string TASK_DUR_TXT, string TASK_FINISH_TXT, string TASK_START_TXT, DateTime CREATED_DATE, DateTime MOD_DATE, int CREATED_REV_COUNTER, int MOD_REV_COUNTER, Guid WSS_LISTITEM_UID)
		{
			MSP_TASKSRow mSP_TASKSRow = (MSP_TASKSRow)NewRow();
			object[] itemArray = new object[138]
			{
				TASK_UID, TASK_PUBLISHED_UID, PROJ_UID, TASK_PARENT_UID, TASK_ACWP, TASK_BCWP, TASK_BCWS, TASK_DUR_VAR, TASK_FINISH_VAR, TASK_OUTLINE_NUM,
				TASK_START_VAR, TASK_IS_OVERALLOCATED, TASK_OVT_WORK, TASK_VAC, TASK_REG_WORK, TASK_TOTAL_SLACK, TASK_ID, TASK_HAS_LINKED_FIELDS, TASK_IS_MILESTONE, TASK_IS_CRITICAL,
				TASK_IS_SUMMARY, TASK_IS_SUBPROJ, TASK_IS_MARKED, TASK_IGNORES_RES_CAL, TASK_IS_ROLLED_UP, TASK_IS_FROM_FINISH_SUBPROJ, TASK_BAR_IS_HIDDEN, TASK_IS_RECURRING, TASK_IS_RECURRING_SUMMARY, TASK_IS_EXTERNAL,
				TASK_IS_EFFORT_DRIVEN, TASK_IS_COLLAPSED, TASK_HAS_NOTES, TASK_IS_READONLY_SUBPROJ, TASK_LEVELING_CAN_SPLIT, TASK_LEVELING_ADJUSTS_ASSN, TASK_DUR_IS_EST, TASK_EARLY_FINISH, TASK_LATE_START, TASK_STOP_DATE,
				TASK_RESUME_DATE, TASK_COMPLETE_THROUGH, TASK_FREE_SLACK, TASK_OUTLINE_LEVEL, TASK_SCHED_DUR, TASK_SCHED_DUR_FMT, TASK_ACT_DUR, TASK_REM_DUR, TASK_CONSTRAINT_TYPE, TASK_LEVELING_DELAY,
				TASK_LEVELING_DELAY_FMT, TASK_SCHED_START, TASK_SCHED_FINISH, TASK_ACT_START, TASK_ACT_FINISH, TASK_CONSTRAINT_DATE, TASK_PRIORITY, TASK_PCT_COMP, TASK_PCT_WORK_COMP, TASK_TYPE,
				TASK_FIXED_COST_ACCRUAL, TASK_PRELEVELED_START, TASK_PRELEVELED_FINISH, TASK_EARLY_START, TASK_LATE_FINISH, TASK_CAL_UID, TASK_DEADLINE, TASK_WORK, TASK_ACT_WORK, TASK_REM_WORK,
				TASK_COST, TASK_FIXED_COST, TASK_ACT_COST, TASK_REM_COST, TASK_ACT_OVT_WORK, TASK_REM_OVT_WORK, TASK_OVT_COST, TASK_ACT_OVT_COST, TASK_REM_OVT_COST, TASK_WBS,
				TASK_NAME, TASK_WBS_RIGHTMOST_LEVEL, TASK_RTF_NOTES, TASK_PHY_PCT_COMP, TASK_EAC, TASK_EVMETHOD, TASK_CONTOUR_DATA, TASK_BINARY_DATA, TASK_TD_MOD_DATE, TASK_TD_MOD_COUNTER,
				TASK_START_OFFSET, RESERVED_DATA, TASK_OPTINDX, TASK_SUMMARY_PROGRESS_DATE, TASK_IS_NULL, TASK_DELETED_IN_PROJ, TASK_COST_IS_VALID, DELETED_FLAG, TASK_IS_ROLLUP_ASSN, TASK_LOCKDOWN_BY_MANAGER,
				TASK_EXT_TASK_UID, TASK_EXT_PROJ_UID, TASK_CONTACT, TASK_CPI, TASK_CV, TASK_HYPERLINK_FRIENDLY_NAME, TASK_HYPERLINK_ADDRESS, TASK_HYPERLINK_SUB_ADDRESS, TASK_NOTES, TASK_SPI,
				TASK_SV, TASK_TCPI, TASK_WORK_VAR, TASK_COST_VAR, TASK_FINISH_SLACK, TASK_BUDGET_WORK, TASK_BUDGET_COST, TASK_WINPROJ_UNIQUE_ID, TASK_START_SLACK, TASK_COMMITMENT_TYPE,
				TASK_COMMITMENT_GUID, TASK_COMMITMENT_START, TASK_COMMITMENT_FINISH, TASK_IS_ACTIVE, TASK_IS_DISPSUMMARY, TASK_IS_MANUAL, TASK_DUR, TASK_DUR_FMT, TASK_START_DATE, TASK_FINISH_DATE,
				TASK_DUR_TXT, TASK_FINISH_TXT, TASK_START_TXT, CREATED_DATE, MOD_DATE, CREATED_REV_COUNTER, MOD_REV_COUNTER, WSS_LISTITEM_UID
			};
			mSP_TASKSRow.ItemArray = itemArray;
			base.Rows.Add(mSP_TASKSRow);
			return mSP_TASKSRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_TASKSRow FindByTASK_UIDPROJ_UID(Guid TASK_UID, Guid PROJ_UID)
		{
			return (MSP_TASKSRow)base.Rows.Find(new object[2] { TASK_UID, PROJ_UID });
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
			MSP_TASKSDataTable mSP_TASKSDataTable = (MSP_TASKSDataTable)base.Clone();
			mSP_TASKSDataTable.InitVars();
			return mSP_TASKSDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new MSP_TASKSDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTASK_UID = base.Columns["TASK_UID"];
			columnTASK_PUBLISHED_UID = base.Columns["TASK_PUBLISHED_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_PARENT_UID = base.Columns["TASK_PARENT_UID"];
			columnTASK_ACWP = base.Columns["TASK_ACWP"];
			columnTASK_BCWP = base.Columns["TASK_BCWP"];
			columnTASK_BCWS = base.Columns["TASK_BCWS"];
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
			columnTASK_COMPLETE_THROUGH = base.Columns["TASK_COMPLETE_THROUGH"];
			columnTASK_FREE_SLACK = base.Columns["TASK_FREE_SLACK"];
			columnTASK_OUTLINE_LEVEL = base.Columns["TASK_OUTLINE_LEVEL"];
			columnTASK_SCHED_DUR = base.Columns["TASK_SCHED_DUR"];
			columnTASK_SCHED_DUR_FMT = base.Columns["TASK_SCHED_DUR_FMT"];
			columnTASK_ACT_DUR = base.Columns["TASK_ACT_DUR"];
			columnTASK_REM_DUR = base.Columns["TASK_REM_DUR"];
			columnTASK_CONSTRAINT_TYPE = base.Columns["TASK_CONSTRAINT_TYPE"];
			columnTASK_LEVELING_DELAY = base.Columns["TASK_LEVELING_DELAY"];
			columnTASK_LEVELING_DELAY_FMT = base.Columns["TASK_LEVELING_DELAY_FMT"];
			columnTASK_SCHED_START = base.Columns["TASK_SCHED_START"];
			columnTASK_SCHED_FINISH = base.Columns["TASK_SCHED_FINISH"];
			columnTASK_ACT_START = base.Columns["TASK_ACT_START"];
			columnTASK_ACT_FINISH = base.Columns["TASK_ACT_FINISH"];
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
			columnTASK_ACT_WORK = base.Columns["TASK_ACT_WORK"];
			columnTASK_REM_WORK = base.Columns["TASK_REM_WORK"];
			columnTASK_COST = base.Columns["TASK_COST"];
			columnTASK_FIXED_COST = base.Columns["TASK_FIXED_COST"];
			columnTASK_ACT_COST = base.Columns["TASK_ACT_COST"];
			columnTASK_REM_COST = base.Columns["TASK_REM_COST"];
			columnTASK_ACT_OVT_WORK = base.Columns["TASK_ACT_OVT_WORK"];
			columnTASK_REM_OVT_WORK = base.Columns["TASK_REM_OVT_WORK"];
			columnTASK_OVT_COST = base.Columns["TASK_OVT_COST"];
			columnTASK_ACT_OVT_COST = base.Columns["TASK_ACT_OVT_COST"];
			columnTASK_REM_OVT_COST = base.Columns["TASK_REM_OVT_COST"];
			columnTASK_WBS = base.Columns["TASK_WBS"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnTASK_WBS_RIGHTMOST_LEVEL = base.Columns["TASK_WBS_RIGHTMOST_LEVEL"];
			columnTASK_RTF_NOTES = base.Columns["TASK_RTF_NOTES"];
			columnTASK_PHY_PCT_COMP = base.Columns["TASK_PHY_PCT_COMP"];
			columnTASK_EAC = base.Columns["TASK_EAC"];
			columnTASK_EVMETHOD = base.Columns["TASK_EVMETHOD"];
			columnTASK_CONTOUR_DATA = base.Columns["TASK_CONTOUR_DATA"];
			columnTASK_BINARY_DATA = base.Columns["TASK_BINARY_DATA"];
			columnTASK_TD_MOD_DATE = base.Columns["TASK_TD_MOD_DATE"];
			columnTASK_TD_MOD_COUNTER = base.Columns["TASK_TD_MOD_COUNTER"];
			columnTASK_START_OFFSET = base.Columns["TASK_START_OFFSET"];
			columnRESERVED_DATA = base.Columns["RESERVED_DATA"];
			columnTASK_OPTINDX = base.Columns["TASK_OPTINDX"];
			columnTASK_SUMMARY_PROGRESS_DATE = base.Columns["TASK_SUMMARY_PROGRESS_DATE"];
			columnTASK_IS_NULL = base.Columns["TASK_IS_NULL"];
			columnTASK_DELETED_IN_PROJ = base.Columns["TASK_DELETED_IN_PROJ"];
			columnTASK_COST_IS_VALID = base.Columns["TASK_COST_IS_VALID"];
			columnDELETED_FLAG = base.Columns["DELETED_FLAG"];
			columnTASK_IS_ROLLUP_ASSN = base.Columns["TASK_IS_ROLLUP_ASSN"];
			columnTASK_LOCKDOWN_BY_MANAGER = base.Columns["TASK_LOCKDOWN_BY_MANAGER"];
			columnTASK_EXT_TASK_UID = base.Columns["TASK_EXT_TASK_UID"];
			columnTASK_EXT_PROJ_UID = base.Columns["TASK_EXT_PROJ_UID"];
			columnTASK_CONTACT = base.Columns["TASK_CONTACT"];
			columnTASK_CPI = base.Columns["TASK_CPI"];
			columnTASK_CV = base.Columns["TASK_CV"];
			columnTASK_HYPERLINK_FRIENDLY_NAME = base.Columns["TASK_HYPERLINK_FRIENDLY_NAME"];
			columnTASK_HYPERLINK_ADDRESS = base.Columns["TASK_HYPERLINK_ADDRESS"];
			columnTASK_HYPERLINK_SUB_ADDRESS = base.Columns["TASK_HYPERLINK_SUB_ADDRESS"];
			columnTASK_NOTES = base.Columns["TASK_NOTES"];
			columnTASK_SPI = base.Columns["TASK_SPI"];
			columnTASK_SV = base.Columns["TASK_SV"];
			columnTASK_TCPI = base.Columns["TASK_TCPI"];
			columnTASK_WORK_VAR = base.Columns["TASK_WORK_VAR"];
			columnTASK_COST_VAR = base.Columns["TASK_COST_VAR"];
			columnTASK_FINISH_SLACK = base.Columns["TASK_FINISH_SLACK"];
			columnTASK_BUDGET_WORK = base.Columns["TASK_BUDGET_WORK"];
			columnTASK_BUDGET_COST = base.Columns["TASK_BUDGET_COST"];
			columnTASK_WINPROJ_UNIQUE_ID = base.Columns["TASK_WINPROJ_UNIQUE_ID"];
			columnTASK_START_SLACK = base.Columns["TASK_START_SLACK"];
			columnTASK_COMMITMENT_TYPE = base.Columns["TASK_COMMITMENT_TYPE"];
			columnTASK_COMMITMENT_GUID = base.Columns["TASK_COMMITMENT_GUID"];
			columnTASK_COMMITMENT_START = base.Columns["TASK_COMMITMENT_START"];
			columnTASK_COMMITMENT_FINISH = base.Columns["TASK_COMMITMENT_FINISH"];
			columnTASK_IS_ACTIVE = base.Columns["TASK_IS_ACTIVE"];
			columnTASK_IS_DISPSUMMARY = base.Columns["TASK_IS_DISPSUMMARY"];
			columnTASK_IS_MANUAL = base.Columns["TASK_IS_MANUAL"];
			columnTASK_DUR = base.Columns["TASK_DUR"];
			columnTASK_DUR_FMT = base.Columns["TASK_DUR_FMT"];
			columnTASK_START_DATE = base.Columns["TASK_START_DATE"];
			columnTASK_FINISH_DATE = base.Columns["TASK_FINISH_DATE"];
			columnTASK_DUR_TXT = base.Columns["TASK_DUR_TXT"];
			columnTASK_FINISH_TXT = base.Columns["TASK_FINISH_TXT"];
			columnTASK_START_TXT = base.Columns["TASK_START_TXT"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_REV_COUNTER = base.Columns["CREATED_REV_COUNTER"];
			columnMOD_REV_COUNTER = base.Columns["MOD_REV_COUNTER"];
			columnWSS_LISTITEM_UID = base.Columns["WSS_LISTITEM_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnTASK_PUBLISHED_UID = new DataColumn("TASK_PUBLISHED_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PUBLISHED_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_PARENT_UID = new DataColumn("TASK_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PARENT_UID);
			columnTASK_ACWP = new DataColumn("TASK_ACWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACWP);
			columnTASK_BCWP = new DataColumn("TASK_BCWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BCWP);
			columnTASK_BCWS = new DataColumn("TASK_BCWS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BCWS);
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
			columnTASK_COMPLETE_THROUGH = new DataColumn("TASK_COMPLETE_THROUGH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_COMPLETE_THROUGH);
			columnTASK_FREE_SLACK = new DataColumn("TASK_FREE_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FREE_SLACK);
			columnTASK_OUTLINE_LEVEL = new DataColumn("TASK_OUTLINE_LEVEL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_LEVEL);
			columnTASK_SCHED_DUR = new DataColumn("TASK_SCHED_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR);
			columnTASK_SCHED_DUR_FMT = new DataColumn("TASK_SCHED_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR_FMT);
			columnTASK_ACT_DUR = new DataColumn("TASK_ACT_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_DUR);
			columnTASK_REM_DUR = new DataColumn("TASK_REM_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_DUR);
			columnTASK_CONSTRAINT_TYPE = new DataColumn("TASK_CONSTRAINT_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_TYPE);
			columnTASK_LEVELING_DELAY = new DataColumn("TASK_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY);
			columnTASK_LEVELING_DELAY_FMT = new DataColumn("TASK_LEVELING_DELAY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY_FMT);
			columnTASK_SCHED_START = new DataColumn("TASK_SCHED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_START);
			columnTASK_SCHED_FINISH = new DataColumn("TASK_SCHED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_FINISH);
			columnTASK_ACT_START = new DataColumn("TASK_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_START);
			columnTASK_ACT_FINISH = new DataColumn("TASK_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_FINISH);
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
			columnTASK_WORK = new DataColumn("TASK_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK);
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
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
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
			columnTASK_CONTOUR_DATA = new DataColumn("TASK_CONTOUR_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONTOUR_DATA);
			columnTASK_BINARY_DATA = new DataColumn("TASK_BINARY_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnTASK_BINARY_DATA);
			columnTASK_TD_MOD_DATE = new DataColumn("TASK_TD_MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_TD_MOD_DATE);
			columnTASK_TD_MOD_COUNTER = new DataColumn("TASK_TD_MOD_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_TD_MOD_COUNTER);
			columnTASK_START_OFFSET = new DataColumn("TASK_START_OFFSET", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_OFFSET);
			columnRESERVED_DATA = new DataColumn("RESERVED_DATA", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRESERVED_DATA);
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
			columnDELETED_FLAG = new DataColumn("DELETED_FLAG", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnDELETED_FLAG);
			columnTASK_IS_ROLLUP_ASSN = new DataColumn("TASK_IS_ROLLUP_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ROLLUP_ASSN);
			columnTASK_LOCKDOWN_BY_MANAGER = new DataColumn("TASK_LOCKDOWN_BY_MANAGER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LOCKDOWN_BY_MANAGER);
			columnTASK_EXT_TASK_UID = new DataColumn("TASK_EXT_TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_EXT_TASK_UID);
			columnTASK_EXT_PROJ_UID = new DataColumn("TASK_EXT_PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_EXT_PROJ_UID);
			columnTASK_CONTACT = new DataColumn("TASK_CONTACT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONTACT);
			columnTASK_CPI = new DataColumn("TASK_CPI", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_CPI);
			columnTASK_CV = new DataColumn("TASK_CV", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_CV);
			columnTASK_HYPERLINK_FRIENDLY_NAME = new DataColumn("TASK_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_FRIENDLY_NAME);
			columnTASK_HYPERLINK_ADDRESS = new DataColumn("TASK_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_ADDRESS);
			columnTASK_HYPERLINK_SUB_ADDRESS = new DataColumn("TASK_HYPERLINK_SUB_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_SUB_ADDRESS);
			columnTASK_NOTES = new DataColumn("TASK_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NOTES);
			columnTASK_SPI = new DataColumn("TASK_SPI", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_SPI);
			columnTASK_SV = new DataColumn("TASK_SV", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_SV);
			columnTASK_TCPI = new DataColumn("TASK_TCPI", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_TCPI);
			columnTASK_WORK_VAR = new DataColumn("TASK_WORK_VAR", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK_VAR);
			columnTASK_COST_VAR = new DataColumn("TASK_COST_VAR", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST_VAR);
			columnTASK_FINISH_SLACK = new DataColumn("TASK_FINISH_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_SLACK);
			columnTASK_BUDGET_WORK = new DataColumn("TASK_BUDGET_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_WORK);
			columnTASK_BUDGET_COST = new DataColumn("TASK_BUDGET_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_COST);
			columnTASK_WINPROJ_UNIQUE_ID = new DataColumn("TASK_WINPROJ_UNIQUE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_WINPROJ_UNIQUE_ID);
			columnTASK_START_SLACK = new DataColumn("TASK_START_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_SLACK);
			columnTASK_COMMITMENT_TYPE = new DataColumn("TASK_COMMITMENT_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_COMMITMENT_TYPE);
			columnTASK_COMMITMENT_GUID = new DataColumn("TASK_COMMITMENT_GUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_COMMITMENT_GUID);
			columnTASK_COMMITMENT_START = new DataColumn("TASK_COMMITMENT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_COMMITMENT_START);
			columnTASK_COMMITMENT_FINISH = new DataColumn("TASK_COMMITMENT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_COMMITMENT_FINISH);
			columnTASK_IS_ACTIVE = new DataColumn("TASK_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ACTIVE);
			columnTASK_IS_DISPSUMMARY = new DataColumn("TASK_IS_DISPSUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_DISPSUMMARY);
			columnTASK_IS_MANUAL = new DataColumn("TASK_IS_MANUAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MANUAL);
			columnTASK_DUR = new DataColumn("TASK_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR);
			columnTASK_DUR_FMT = new DataColumn("TASK_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_FMT);
			columnTASK_START_DATE = new DataColumn("TASK_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_DATE);
			columnTASK_FINISH_DATE = new DataColumn("TASK_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_DATE);
			columnTASK_DUR_TXT = new DataColumn("TASK_DUR_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_TXT);
			columnTASK_FINISH_TXT = new DataColumn("TASK_FINISH_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_TXT);
			columnTASK_START_TXT = new DataColumn("TASK_START_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_TXT);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_REV_COUNTER = new DataColumn("CREATED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCREATED_REV_COUNTER);
			columnMOD_REV_COUNTER = new DataColumn("MOD_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMOD_REV_COUNTER);
			columnWSS_LISTITEM_UID = new DataColumn("WSS_LISTITEM_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSS_LISTITEM_UID);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnTASK_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnTASK_UID.AllowDBNull = false;
			columnTASK_PUBLISHED_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_ACWP.DefaultValue = 0m;
			columnTASK_BCWP.DefaultValue = 0m;
			columnTASK_BCWS.DefaultValue = 0m;
			columnTASK_OUTLINE_NUM.MaxLength = 255;
			columnTASK_IS_OVERALLOCATED.AllowDBNull = false;
			columnTASK_IS_OVERALLOCATED.DefaultValue = false;
			columnTASK_OVT_WORK.DefaultValue = 0m;
			columnTASK_VAC.DefaultValue = 0m;
			columnTASK_REG_WORK.DefaultValue = 0m;
			columnTASK_HAS_LINKED_FIELDS.AllowDBNull = false;
			columnTASK_HAS_LINKED_FIELDS.DefaultValue = false;
			columnTASK_IS_MILESTONE.AllowDBNull = false;
			columnTASK_IS_MILESTONE.DefaultValue = false;
			columnTASK_IS_CRITICAL.AllowDBNull = false;
			columnTASK_IS_CRITICAL.DefaultValue = false;
			columnTASK_IS_SUMMARY.AllowDBNull = false;
			columnTASK_IS_SUMMARY.DefaultValue = false;
			columnTASK_IS_SUBPROJ.AllowDBNull = false;
			columnTASK_IS_SUBPROJ.DefaultValue = false;
			columnTASK_IS_MARKED.AllowDBNull = false;
			columnTASK_IS_MARKED.DefaultValue = false;
			columnTASK_IGNORES_RES_CAL.AllowDBNull = false;
			columnTASK_IGNORES_RES_CAL.DefaultValue = false;
			columnTASK_IS_ROLLED_UP.AllowDBNull = false;
			columnTASK_IS_ROLLED_UP.DefaultValue = false;
			columnTASK_IS_FROM_FINISH_SUBPROJ.AllowDBNull = false;
			columnTASK_IS_FROM_FINISH_SUBPROJ.DefaultValue = false;
			columnTASK_BAR_IS_HIDDEN.AllowDBNull = false;
			columnTASK_BAR_IS_HIDDEN.DefaultValue = false;
			columnTASK_IS_RECURRING.AllowDBNull = false;
			columnTASK_IS_RECURRING.DefaultValue = false;
			columnTASK_IS_RECURRING_SUMMARY.AllowDBNull = false;
			columnTASK_IS_RECURRING_SUMMARY.DefaultValue = false;
			columnTASK_IS_EXTERNAL.AllowDBNull = false;
			columnTASK_IS_EXTERNAL.DefaultValue = false;
			columnTASK_IS_EFFORT_DRIVEN.AllowDBNull = false;
			columnTASK_IS_EFFORT_DRIVEN.DefaultValue = false;
			columnTASK_IS_COLLAPSED.AllowDBNull = false;
			columnTASK_IS_COLLAPSED.DefaultValue = false;
			columnTASK_HAS_NOTES.AllowDBNull = false;
			columnTASK_HAS_NOTES.DefaultValue = false;
			columnTASK_IS_READONLY_SUBPROJ.AllowDBNull = false;
			columnTASK_IS_READONLY_SUBPROJ.DefaultValue = false;
			columnTASK_LEVELING_CAN_SPLIT.AllowDBNull = false;
			columnTASK_LEVELING_CAN_SPLIT.DefaultValue = false;
			columnTASK_LEVELING_ADJUSTS_ASSN.AllowDBNull = false;
			columnTASK_LEVELING_ADJUSTS_ASSN.DefaultValue = false;
			columnTASK_DUR_IS_EST.AllowDBNull = false;
			columnTASK_DUR_IS_EST.DefaultValue = false;
			columnTASK_PCT_WORK_COMP.DefaultValue = (short)0;
			columnTASK_WORK.DefaultValue = 0m;
			columnTASK_ACT_WORK.DefaultValue = 0m;
			columnTASK_REM_WORK.DefaultValue = 0m;
			columnTASK_COST.DefaultValue = 0m;
			columnTASK_FIXED_COST.DefaultValue = 0m;
			columnTASK_ACT_COST.DefaultValue = 0m;
			columnTASK_REM_COST.DefaultValue = 0m;
			columnTASK_ACT_OVT_WORK.DefaultValue = 0m;
			columnTASK_REM_OVT_WORK.DefaultValue = 0m;
			columnTASK_OVT_COST.DefaultValue = 0m;
			columnTASK_ACT_OVT_COST.DefaultValue = 0m;
			columnTASK_REM_OVT_COST.DefaultValue = 0m;
			columnTASK_WBS.MaxLength = 1073741823;
			columnTASK_NAME.MaxLength = 255;
			columnTASK_WBS_RIGHTMOST_LEVEL.MaxLength = 255;
			columnTASK_PHY_PCT_COMP.DefaultValue = (short)0;
			columnTASK_EAC.DefaultValue = 0m;
			columnTASK_EVMETHOD.DefaultValue = (short)0;
			columnTASK_TD_MOD_DATE.AllowDBNull = false;
			columnTASK_TD_MOD_COUNTER.AllowDBNull = false;
			columnTASK_TD_MOD_COUNTER.DefaultValue = 0;
			columnRESERVED_DATA.MaxLength = 1;
			columnTASK_OPTINDX.AllowDBNull = false;
			columnTASK_OPTINDX.DefaultValue = 0m;
			columnTASK_DELETED_IN_PROJ.DefaultValue = false;
			columnDELETED_FLAG.DefaultValue = false;
			columnTASK_IS_ROLLUP_ASSN.AllowDBNull = false;
			columnTASK_IS_ROLLUP_ASSN.DefaultValue = false;
			columnTASK_LOCKDOWN_BY_MANAGER.AllowDBNull = false;
			columnTASK_LOCKDOWN_BY_MANAGER.DefaultValue = false;
			columnTASK_CONTACT.MaxLength = 255;
			columnTASK_CPI.DefaultValue = 0m;
			columnTASK_CV.DefaultValue = 0m;
			columnTASK_HYPERLINK_FRIENDLY_NAME.MaxLength = 255;
			columnTASK_HYPERLINK_ADDRESS.MaxLength = 255;
			columnTASK_HYPERLINK_SUB_ADDRESS.MaxLength = 255;
			columnTASK_NOTES.MaxLength = 255;
			columnTASK_SPI.DefaultValue = 0m;
			columnTASK_SV.DefaultValue = 0m;
			columnTASK_TCPI.DefaultValue = 0m;
			columnTASK_WORK_VAR.DefaultValue = 0m;
			columnTASK_COST_VAR.DefaultValue = 0m;
			columnTASK_FINISH_SLACK.DefaultValue = 0;
			columnTASK_BUDGET_WORK.DefaultValue = 0m;
			columnTASK_BUDGET_COST.DefaultValue = 0m;
			columnTASK_WINPROJ_UNIQUE_ID.AllowDBNull = false;
			columnTASK_WINPROJ_UNIQUE_ID.DefaultValue = -1;
			columnTASK_IS_ACTIVE.AllowDBNull = false;
			columnTASK_IS_ACTIVE.DefaultValue = true;
			columnTASK_IS_DISPSUMMARY.AllowDBNull = false;
			columnTASK_IS_DISPSUMMARY.DefaultValue = false;
			columnTASK_IS_MANUAL.AllowDBNull = false;
			columnTASK_IS_MANUAL.DefaultValue = false;
			columnTASK_DUR_TXT.MaxLength = 255;
			columnTASK_FINISH_TXT.MaxLength = 255;
			columnTASK_START_TXT.MaxLength = 255;
			columnCREATED_DATE.AllowDBNull = false;
			columnMOD_DATE.AllowDBNull = false;
			columnCREATED_REV_COUNTER.AllowDBNull = false;
			columnMOD_REV_COUNTER.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_TASKSRow NewMSP_TASKSRow()
		{
			return (MSP_TASKSRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new MSP_TASKSRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(MSP_TASKSRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.MSP_TASKSRowChanged != null)
			{
				this.MSP_TASKSRowChanged(this, new MSP_TASKSRowChangeEvent((MSP_TASKSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.MSP_TASKSRowChanging != null)
			{
				this.MSP_TASKSRowChanging(this, new MSP_TASKSRowChangeEvent((MSP_TASKSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.MSP_TASKSRowDeleted != null)
			{
				this.MSP_TASKSRowDeleted(this, new MSP_TASKSRowChangeEvent((MSP_TASKSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.MSP_TASKSRowDeleting != null)
			{
				this.MSP_TASKSRowDeleting(this, new MSP_TASKSRowChangeEvent((MSP_TASKSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveMSP_TASKSRow(MSP_TASKSRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectServiceDataSet projectServiceDataSet = new ProjectServiceDataSet();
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
			xmlSchemaAttribute.FixedValue = projectServiceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "MSP_TASKSDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectServiceDataSet.GetSchemaSerializable();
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

	public class MSP_ASSIGNMENTSRow : DataRow
	{
		private MSP_ASSIGNMENTSDataTable tableMSP_ASSIGNMENTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableMSP_ASSIGNMENTS.ASSN_UIDColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableMSP_ASSIGNMENTS.PROJ_UIDColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableMSP_ASSIGNMENTS.TASK_UIDColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableMSP_ASSIGNMENTS.RES_UIDColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RESERVED_DATA
		{
			get
			{
				try
				{
					return (string)base[tableMSP_ASSIGNMENTS.RESERVED_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESERVED_DATA' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.RESERVED_DATAColumn] = value;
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
					return (int)base[tableMSP_ASSIGNMENTS.ASSN_ENTSUMPROJIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ENTSUMPROJID' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_ENTSUMPROJIDColumn] = value;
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
					return (DateTime)base[tableMSP_ASSIGNMENTS.ASSN_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_FINISH' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_ACT_FINISHColumn] = value;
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
					return (DateTime)base[tableMSP_ASSIGNMENTS.ASSN_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_START' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_ACT_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_ACWP
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACWP' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_ACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_BCWP
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BCWP' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_BCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_BCWS
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BCWS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_BCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_RES_TYPE
		{
			get
			{
				return (bool)base[tableMSP_ASSIGNMENTS.ASSN_RES_TYPEColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_IS_OVERALLOCATED
		{
			get
			{
				return (bool)base[tableMSP_ASSIGNMENTS.ASSN_IS_OVERALLOCATEDColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_IS_OVERALLOCATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_WORK_CONTOUR
		{
			get
			{
				try
				{
					return (short)base[tableMSP_ASSIGNMENTS.ASSN_WORK_CONTOURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK_CONTOUR' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_WORK_CONTOURColumn] = value;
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
					return (int)base[tableMSP_ASSIGNMENTS.ASSN_START_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_VAR' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_START_VARColumn] = value;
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
					return (int)base[tableMSP_ASSIGNMENTS.ASSN_FINISH_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_VAR' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_FINISH_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_UPDATE_NEEDED
		{
			get
			{
				return (bool)base[tableMSP_ASSIGNMENTS.ASSN_UPDATE_NEEDEDColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_UPDATE_NEEDEDColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.ASSN_HAS_LINKED_FIELDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HAS_LINKED_FIELDS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_HAS_LINKED_FIELDSColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.ASSN_IS_CONFIRMEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_CONFIRMED' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_IS_CONFIRMEDColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.ASSN_RESPONSE_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESPONSE_PENDING' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_RESPONSE_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_HAS_NOTES
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.ASSN_HAS_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HAS_NOTES' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_HAS_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_TEAM_STATUS_PENDING
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.ASSN_TEAM_STATUS_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TEAM_STATUS_PENDING' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_TEAM_STATUS_PENDINGColumn] = value;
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
					return (DateTime)base[tableMSP_ASSIGNMENTS.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_START_DATEColumn] = value;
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
					return (DateTime)base[tableMSP_ASSIGNMENTS.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_FINISH_DATEColumn] = value;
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
					return (int)base[tableMSP_ASSIGNMENTS.ASSN_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DELAY' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_DELAYColumn] = value;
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
					return (short)base[tableMSP_ASSIGNMENTS.ASSN_DELAY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DELAY_FMT' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_DELAY_FMTColumn] = value;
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
					return (int)base[tableMSP_ASSIGNMENTS.ASSN_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_LEVELING_DELAY' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_LEVELING_DELAYColumn] = value;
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
					return (short)base[tableMSP_ASSIGNMENTS.ASSN_COST_RATE_TABLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_RATE_TABLE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_COST_RATE_TABLEColumn] = value;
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
					return (short)base[tableMSP_ASSIGNMENTS.ASSN_MATERIAL_RATE_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_MATERIAL_RATE_FMT' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_MATERIAL_RATE_FMTColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UNITS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_UNITSColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_WORKColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_ACT_WORKColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REG_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_REG_WORKColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_REM_WORKColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_COSTColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_COST' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_ACT_COSTColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_COST' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_REM_COSTColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_OVT_WORKColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_ACT_OVT_WORKColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_REM_OVT_WORKColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_COST' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_ACT_OVT_COSTColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_COST' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_REM_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] ASSN_RTF_NOTES
		{
			get
			{
				try
				{
					return (byte[])base[tableMSP_ASSIGNMENTS.ASSN_RTF_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RTF_NOTES' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_RTF_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_BOOKING_TYPE
		{
			get
			{
				return (short)base[tableMSP_ASSIGNMENTS.ASSN_BOOKING_TYPEColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_BOOKING_TYPEColumn] = value;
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
					return (Guid)base[tableMSP_ASSIGNMENTS.ASSN_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PARENT_UID' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_PARENT_UIDColumn] = value;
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
					return (byte)base[tableMSP_ASSIGNMENTS.WASSN_REMOVED_BY_RESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_REMOVED_BY_RES' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_REMOVED_BY_RESColumn] = value;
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
					return (string)base[tableMSP_ASSIGNMENTS.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.TASK_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WRES_UID_MANAGER
		{
			get
			{
				return (Guid)base[tableMSP_ASSIGNMENTS.WRES_UID_MANAGERColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WRES_UID_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_LAST_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_LAST_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_LAST_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_LAST_WORKColumn] = value;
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
					return (string)base[tableMSP_ASSIGNMENTS.WASSN_COMMENTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_COMMENTS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_COMMENTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WASSN_HISTORY_NOTES
		{
			get
			{
				try
				{
					return (string)base[tableMSP_ASSIGNMENTS.WASSN_HISTORY_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_HISTORY_NOTES' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_HISTORY_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_NOTE_STATUS
		{
			get
			{
				try
				{
					return (int)base[tableMSP_ASSIGNMENTS.WASSN_NOTE_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_NOTE_STATUS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_NOTE_STATUSColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.TASK_IS_SUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_SUMMARY' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.TASK_IS_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_IS_CONFIRMED
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_IS_CONFIRMEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_IS_CONFIRMED' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_IS_CONFIRMEDColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_MGR_UPDATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_MGR_UPDATED' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_MGR_UPDATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_LOCKDOWN_BY_MANAGER
		{
			get
			{
				return (bool)base[tableMSP_ASSIGNMENTS.WASSN_LOCKDOWN_BY_MANAGERColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_LOCKDOWN_BY_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WASSN_CREATED_BY_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_ASSIGNMENTS.WASSN_CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_CREATED_BY_RES_UID' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_CREATED_BY_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_CURRENT_TRACKING_MODE
		{
			get
			{
				try
				{
					return (int)base[tableMSP_ASSIGNMENTS.WASSN_CURRENT_TRACKING_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_CURRENT_TRACKING_MODE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_CURRENT_TRACKING_MODEColumn] = value;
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
					return (int)base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_TRACKING_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_TRACKING_MODE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_TRACKING_MODEColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_SEND_UPDATE_NEEDEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_SEND_UPDATE_NEEDED' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_SEND_UPDATE_NEEDEDColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_DELETED_IN_PROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_DELETED_IN_PROJ' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_DELETED_IN_PROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_RESOURCE_UPDATE
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_RESOURCE_UPDATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_RESOURCE_UPDATE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_RESOURCE_UPDATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_REQUEST_UPDATE
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_REQUEST_UPDATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_REQUEST_UPDATE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_REQUEST_UPDATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_UPDATES_ACCEPTED
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_UPDATES_ACCEPTEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATES_ACCEPTED' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_UPDATES_ACCEPTEDColumn] = value;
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
					return (byte)base[tableMSP_ASSIGNMENTS.WASSN_ACTUALS_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_ACTUALS_PENDING' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_ACTUALS_PENDINGColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_DELEG_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_DELEG_PENDING' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_DELEG_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_IS_DELEGATED
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_IS_DELEGATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_IS_DELEGATED' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_IS_DELEGATEDColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_IS_NEW_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_IS_NEW_ASSN' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_IS_NEW_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_UPDATE_STATUS
		{
			get
			{
				try
				{
					return (int)base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_STATUS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WASSN_LAST_DELEG_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_ASSIGNMENTS.WASSN_LAST_DELEG_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_LAST_DELEG_UID' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_LAST_DELEG_UIDColumn] = value;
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
					return (short)base[tableMSP_ASSIGNMENTS.ASSN_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PCT_WORK_COMPLETE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_PCT_WORK_COMPLETEColumn] = value;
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
					return (DateTime)base[tableMSP_ASSIGNMENTS.WASSN_SEND_UPDATE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_SEND_UPDATE_DATE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_SEND_UPDATE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WASSN_SUMMARY_PROGRESS
		{
			get
			{
				try
				{
					return (DateTime)base[tableMSP_ASSIGNMENTS.WASSN_SUMMARY_PROGRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_SUMMARY_PROGRESS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_SUMMARY_PROGRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WRES_TEAM_LEAD_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_ASSIGNMENTS.WRES_TEAM_LEAD_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_TEAM_LEAD_UID' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WRES_TEAM_LEAD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WNWRK_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_ASSIGNMENTS.WNWRK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WNWRK_UID' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WNWRK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WNWORK_ENTRY_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_ASSIGNMENTS.WNWORK_ENTRY_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WNWORK_ENTRY_UID' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WNWORK_ENTRY_UIDColumn] = value;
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
					return (Guid)base[tableMSP_ASSIGNMENTS.RES_UID_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_UID_OWNER' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.RES_UID_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WASSN_ASSIGNED_TO_EXISTING
		{
			get
			{
				try
				{
					return (byte)base[tableMSP_ASSIGNMENTS.WASSN_ASSIGNED_TO_EXISTINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_ASSIGNED_TO_EXISTING' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_ASSIGNED_TO_EXISTINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RESERVED_DATA1
		{
			get
			{
				try
				{
					return (int)base[tableMSP_ASSIGNMENTS.RESERVED_DATA1Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESERVED_DATA1' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.RESERVED_DATA1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RESERVED_DATA2
		{
			get
			{
				try
				{
					return (int)base[tableMSP_ASSIGNMENTS.RESERVED_DATA2Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESERVED_DATA2' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.RESERVED_DATA2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RESERVED_DATA3
		{
			get
			{
				try
				{
					return (int)base[tableMSP_ASSIGNMENTS.RESERVED_DATA3Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESERVED_DATA3' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.RESERVED_DATA3Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] ASSN_BINARY_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableMSP_ASSIGNMENTS.ASSN_BINARY_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BINARY_DATA' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_BINARY_DATAColumn] = value;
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
					return (byte[])base[tableMSP_ASSIGNMENTS.ASSN_CONTOUR_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CONTOUR_DATA' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_CONTOUR_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_TD_MOD_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_ASSIGNMENTS.ASSN_TD_MOD_DATEColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_TD_MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_TD_MOD_COUNTER
		{
			get
			{
				return (int)base[tableMSP_ASSIGNMENTS.ASSN_TD_MOD_COUNTERColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_TD_MOD_COUNTERColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_COST' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_OVT_COSTColumn] = value;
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
					return (DateTime)base[tableMSP_ASSIGNMENTS.ASSN_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESUME_DATE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_RESUME_DATEColumn] = value;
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
					return (DateTime)base[tableMSP_ASSIGNMENTS.ASSN_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_STOP_DATE' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_STOP_DATEColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.ASSN_IS_PUBLISHEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_PUBLISHED' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_IS_PUBLISHEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_DEMAND_REQ
		{
			get
			{
				return (byte)base[tableMSP_ASSIGNMENTS.ASSN_DEMAND_REQColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_DEMAND_REQColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.ASSN_COST_IS_VALIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_IS_VALID' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_COST_IS_VALIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_COST_IS_EDITED
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.ASSN_COST_IS_EDITEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_IS_EDITED' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_COST_IS_EDITEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_OTHER_TYPE
		{
			get
			{
				return (byte)base[tableMSP_ASSIGNMENTS.ASSN_OTHER_TYPEColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_OTHER_TYPEColumn] = value;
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
					return (bool)base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_CONFLICTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_CONFLICT' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_CONFLICTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool DELETED_FLAG
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_ASSIGNMENTS.DELETED_FLAGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DELETED_FLAG' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.DELETED_FLAGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_CV
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CV' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_CVColumn] = value;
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
					return (string)base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HYPERLINK_FRIENDLY_NAME' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_FRIENDLY_NAMEColumn] = value;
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
					return (string)base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HYPERLINK_ADDRESS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_HYPERLINK_SUB_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_SUB_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HYPERLINK_SUB_ADDRESS' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_SUB_ADDRESSColumn] = value;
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
					return (string)base[tableMSP_ASSIGNMENTS.ASSN_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_NOTES' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_VAC
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_VAC' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_VACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_SV
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_SV' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_SVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_WORK_VAR
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK_VAR' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_COST_VAR
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_VAR' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_COST_VARColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BUDGET_WORK' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_BUDGET_WORKColumn] = value;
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
					return (decimal)base[tableMSP_ASSIGNMENTS.ASSN_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BUDGET_COST' in table 'MSP_ASSIGNMENTS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_TASK_MANAGEMENT_FLAGS
		{
			get
			{
				return (int)base[tableMSP_ASSIGNMENTS.ASSN_TASK_MANAGEMENT_FLAGSColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_TASK_MANAGEMENT_FLAGSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_SYS_IGNORE_RES_CAL
		{
			get
			{
				return (bool)base[tableMSP_ASSIGNMENTS.ASSN_SYS_IGNORE_RES_CALColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_SYS_IGNORE_RES_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_ASSIGNMENTS.CREATED_DATEColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_ASSIGNMENTS.MOD_DATEColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_TRANS_ACTION_ENUM
		{
			get
			{
				return (byte)base[tableMSP_ASSIGNMENTS.ASSN_TRANS_ACTION_ENUMColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_TRANS_ACTION_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CREATED_REV_COUNTER
		{
			get
			{
				return (int)base[tableMSP_ASSIGNMENTS.CREATED_REV_COUNTERColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.CREATED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MOD_REV_COUNTER
		{
			get
			{
				return (int)base[tableMSP_ASSIGNMENTS.MOD_REV_COUNTERColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.MOD_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_WINPROJ_UNIQUE_ID
		{
			get
			{
				return (int)base[tableMSP_ASSIGNMENTS.ASSN_WINPROJ_UNIQUE_IDColumn];
			}
			set
			{
				base[tableMSP_ASSIGNMENTS.ASSN_WINPROJ_UNIQUE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_ASSIGNMENTSRow(DataRowBuilder rb)
			: base(rb)
		{
			tableMSP_ASSIGNMENTS = (MSP_ASSIGNMENTSDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESERVED_DATANull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.RESERVED_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESERVED_DATANull()
		{
			base[tableMSP_ASSIGNMENTS.RESERVED_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ENTSUMPROJIDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_ENTSUMPROJIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ENTSUMPROJIDNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_ENTSUMPROJIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_FINISHNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_FINISHNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_STARTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_STARTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACWPNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACWPNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BCWPNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BCWPNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BCWSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BCWSNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORK_CONTOURNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_WORK_CONTOURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORK_CONTOURNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_WORK_CONTOURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_VARNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_START_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_VARNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_START_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_VARNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_FINISH_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_VARNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_FINISH_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HAS_LINKED_FIELDSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_HAS_LINKED_FIELDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HAS_LINKED_FIELDSNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_HAS_LINKED_FIELDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_CONFIRMEDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_IS_CONFIRMEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_CONFIRMEDNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_IS_CONFIRMEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESPONSE_PENDINGNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_RESPONSE_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESPONSE_PENDINGNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_RESPONSE_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HAS_NOTESNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_HAS_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HAS_NOTESNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_HAS_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TEAM_STATUS_PENDINGNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_TEAM_STATUS_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TEAM_STATUS_PENDINGNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_TEAM_STATUS_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DELAYNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DELAYNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DELAY_FMTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_DELAY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DELAY_FMTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_DELAY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_LEVELING_DELAYNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_LEVELING_DELAYNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_RATE_TABLENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_COST_RATE_TABLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_RATE_TABLENull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_COST_RATE_TABLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_MATERIAL_RATE_FMTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_MATERIAL_RATE_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_MATERIAL_RATE_FMTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_MATERIAL_RATE_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UNITSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UNITSNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REG_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REG_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COSTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COSTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_COSTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_COSTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_COSTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_COSTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_COSTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_COSTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_COSTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_COSTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RTF_NOTESNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_RTF_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RTF_NOTESNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_RTF_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PARENT_UIDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PARENT_UIDNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_REMOVED_BY_RESNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_REMOVED_BY_RESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_REMOVED_BY_RESNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_REMOVED_BY_RESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableMSP_ASSIGNMENTS.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_LAST_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_LAST_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_LAST_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_LAST_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_COMMENTSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_COMMENTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_COMMENTSNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_COMMENTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_HISTORY_NOTESNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_HISTORY_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_HISTORY_NOTESNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_HISTORY_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_NOTE_STATUSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_NOTE_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_NOTE_STATUSNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_NOTE_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_SUMMARYNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.TASK_IS_SUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_SUMMARYNull()
		{
			base[tableMSP_ASSIGNMENTS.TASK_IS_SUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_IS_CONFIRMEDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_IS_CONFIRMEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_IS_CONFIRMEDNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_IS_CONFIRMEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_MGR_UPDATEDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_MGR_UPDATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_MGR_UPDATEDNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_MGR_UPDATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_CREATED_BY_RES_UIDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_CREATED_BY_RES_UIDNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_CURRENT_TRACKING_MODENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_CURRENT_TRACKING_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_CURRENT_TRACKING_MODENull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_CURRENT_TRACKING_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_TRACKING_MODENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_UPDATE_TRACKING_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_TRACKING_MODENull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_TRACKING_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_SEND_UPDATE_NEEDEDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_SEND_UPDATE_NEEDEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_SEND_UPDATE_NEEDEDNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_SEND_UPDATE_NEEDEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_DELETED_IN_PROJNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_DELETED_IN_PROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_DELETED_IN_PROJNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_DELETED_IN_PROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_RESOURCE_UPDATENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_RESOURCE_UPDATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_RESOURCE_UPDATENull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_RESOURCE_UPDATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_REQUEST_UPDATENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_REQUEST_UPDATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_REQUEST_UPDATENull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_REQUEST_UPDATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATES_ACCEPTEDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_UPDATES_ACCEPTEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATES_ACCEPTEDNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_UPDATES_ACCEPTEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_ACTUALS_PENDINGNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_ACTUALS_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_ACTUALS_PENDINGNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_ACTUALS_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_DELEG_PENDINGNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_DELEG_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_DELEG_PENDINGNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_DELEG_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_IS_DELEGATEDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_IS_DELEGATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_IS_DELEGATEDNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_IS_DELEGATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_IS_NEW_ASSNNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_IS_NEW_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_IS_NEW_ASSNNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_IS_NEW_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_STATUSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_UPDATE_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_STATUSNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_LAST_DELEG_UIDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_LAST_DELEG_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_LAST_DELEG_UIDNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_LAST_DELEG_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PCT_WORK_COMPLETENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PCT_WORK_COMPLETENull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_SEND_UPDATE_DATENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_SEND_UPDATE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_SEND_UPDATE_DATENull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_SEND_UPDATE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_SUMMARY_PROGRESSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_SUMMARY_PROGRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_SUMMARY_PROGRESSNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_SUMMARY_PROGRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_TEAM_LEAD_UIDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WRES_TEAM_LEAD_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_TEAM_LEAD_UIDNull()
		{
			base[tableMSP_ASSIGNMENTS.WRES_TEAM_LEAD_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWNWRK_UIDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WNWRK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWNWRK_UIDNull()
		{
			base[tableMSP_ASSIGNMENTS.WNWRK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWNWORK_ENTRY_UIDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WNWORK_ENTRY_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWNWORK_ENTRY_UIDNull()
		{
			base[tableMSP_ASSIGNMENTS.WNWORK_ENTRY_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_UID_OWNERNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.RES_UID_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_UID_OWNERNull()
		{
			base[tableMSP_ASSIGNMENTS.RES_UID_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_ASSIGNED_TO_EXISTINGNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_ASSIGNED_TO_EXISTINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_ASSIGNED_TO_EXISTINGNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_ASSIGNED_TO_EXISTINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESERVED_DATA1Null()
		{
			return IsNull(tableMSP_ASSIGNMENTS.RESERVED_DATA1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESERVED_DATA1Null()
		{
			base[tableMSP_ASSIGNMENTS.RESERVED_DATA1Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESERVED_DATA2Null()
		{
			return IsNull(tableMSP_ASSIGNMENTS.RESERVED_DATA2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESERVED_DATA2Null()
		{
			base[tableMSP_ASSIGNMENTS.RESERVED_DATA2Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESERVED_DATA3Null()
		{
			return IsNull(tableMSP_ASSIGNMENTS.RESERVED_DATA3Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESERVED_DATA3Null()
		{
			base[tableMSP_ASSIGNMENTS.RESERVED_DATA3Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BINARY_DATANull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_BINARY_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BINARY_DATANull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_BINARY_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CONTOUR_DATANull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_CONTOUR_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CONTOUR_DATANull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_CONTOUR_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_COSTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_COSTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESUME_DATENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESUME_DATENull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_STOP_DATENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_STOP_DATENull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_PUBLISHEDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_IS_PUBLISHEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_PUBLISHEDNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_IS_PUBLISHEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_IS_VALIDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_COST_IS_VALIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_IS_VALIDNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_COST_IS_VALIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_IS_EDITEDNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_COST_IS_EDITEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_IS_EDITEDNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_COST_IS_EDITEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_CONFLICTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.WASSN_UPDATE_CONFLICTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_CONFLICTNull()
		{
			base[tableMSP_ASSIGNMENTS.WASSN_UPDATE_CONFLICTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDELETED_FLAGNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.DELETED_FLAGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDELETED_FLAGNull()
		{
			base[tableMSP_ASSIGNMENTS.DELETED_FLAGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CVNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CVNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HYPERLINK_ADDRESSNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HYPERLINK_SUB_ADDRESSNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_SUB_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HYPERLINK_SUB_ADDRESSNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_HYPERLINK_SUB_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_NOTESNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_NOTESNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_VACNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_VACNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_SVNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_SVNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORK_VARNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORK_VARNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_VARNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_VARNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BUDGET_WORKNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BUDGET_WORKNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BUDGET_COSTNull()
		{
			return IsNull(tableMSP_ASSIGNMENTS.ASSN_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BUDGET_COSTNull()
		{
			base[tableMSP_ASSIGNMENTS.ASSN_BUDGET_COSTColumn] = Convert.DBNull;
		}
	}

	public class MSP_LINKSRow : DataRow
	{
		private MSP_LINKSDataTable tableMSP_LINKS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LINK_UID
		{
			get
			{
				return (Guid)base[tableMSP_LINKS.LINK_UIDColumn];
			}
			set
			{
				base[tableMSP_LINKS.LINK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableMSP_LINKS.PROJ_UIDColumn];
			}
			set
			{
				base[tableMSP_LINKS.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RESERVED_DATA
		{
			get
			{
				try
				{
					return (string)base[tableMSP_LINKS.RESERVED_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESERVED_DATA' in table 'MSP_LINKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_LINKS.RESERVED_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool LINK_IS_CROSS_PROJ
		{
			get
			{
				return (bool)base[tableMSP_LINKS.LINK_IS_CROSS_PROJColumn];
			}
			set
			{
				base[tableMSP_LINKS.LINK_IS_CROSS_PROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LINK_PRED_UID
		{
			get
			{
				return (Guid)base[tableMSP_LINKS.LINK_PRED_UIDColumn];
			}
			set
			{
				base[tableMSP_LINKS.LINK_PRED_UIDColumn] = value;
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
					return (Guid)base[tableMSP_LINKS.LINK_SUCC_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_SUCC_UID' in table 'MSP_LINKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_LINKS.LINK_SUCC_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short LINK_TYPE
		{
			get
			{
				try
				{
					return (short)base[tableMSP_LINKS.LINK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_TYPE' in table 'MSP_LINKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_LINKS.LINK_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short LINK_LAG_FMT
		{
			get
			{
				try
				{
					return (short)base[tableMSP_LINKS.LINK_LAG_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_LAG_FMT' in table 'MSP_LINKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_LINKS.LINK_LAG_FMTColumn] = value;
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
					return (int)base[tableMSP_LINKS.LINK_LAGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_LAG' in table 'MSP_LINKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_LINKS.LINK_LAGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] LINK_BINARY_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableMSP_LINKS.LINK_BINARY_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LINK_BINARY_DATA' in table 'MSP_LINKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_LINKS.LINK_BINARY_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_LINKS.CREATED_DATEColumn];
			}
			set
			{
				base[tableMSP_LINKS.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_LINKS.MOD_DATEColumn];
			}
			set
			{
				base[tableMSP_LINKS.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CREATED_REV_COUNTER
		{
			get
			{
				return (int)base[tableMSP_LINKS.CREATED_REV_COUNTERColumn];
			}
			set
			{
				base[tableMSP_LINKS.CREATED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MOD_REV_COUNTER
		{
			get
			{
				return (int)base[tableMSP_LINKS.MOD_REV_COUNTERColumn];
			}
			set
			{
				base[tableMSP_LINKS.MOD_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LINK_WINPROJ_UNIQUE_ID
		{
			get
			{
				return (int)base[tableMSP_LINKS.LINK_WINPROJ_UNIQUE_IDColumn];
			}
			set
			{
				base[tableMSP_LINKS.LINK_WINPROJ_UNIQUE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_LINKSRow(DataRowBuilder rb)
			: base(rb)
		{
			tableMSP_LINKS = (MSP_LINKSDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESERVED_DATANull()
		{
			return IsNull(tableMSP_LINKS.RESERVED_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESERVED_DATANull()
		{
			base[tableMSP_LINKS.RESERVED_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_SUCC_UIDNull()
		{
			return IsNull(tableMSP_LINKS.LINK_SUCC_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_SUCC_UIDNull()
		{
			base[tableMSP_LINKS.LINK_SUCC_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_TYPENull()
		{
			return IsNull(tableMSP_LINKS.LINK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_TYPENull()
		{
			base[tableMSP_LINKS.LINK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_LAG_FMTNull()
		{
			return IsNull(tableMSP_LINKS.LINK_LAG_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_LAG_FMTNull()
		{
			base[tableMSP_LINKS.LINK_LAG_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_LAGNull()
		{
			return IsNull(tableMSP_LINKS.LINK_LAGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_LAGNull()
		{
			base[tableMSP_LINKS.LINK_LAGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLINK_BINARY_DATANull()
		{
			return IsNull(tableMSP_LINKS.LINK_BINARY_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLINK_BINARY_DATANull()
		{
			base[tableMSP_LINKS.LINK_BINARY_DATAColumn] = Convert.DBNull;
		}
	}

	public class MSP_TASKSRow : DataRow
	{
		private MSP_TASKSDataTable tableMSP_TASKS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableMSP_TASKS.TASK_UIDColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_PUBLISHED_UID
		{
			get
			{
				return (Guid)base[tableMSP_TASKS.TASK_PUBLISHED_UIDColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_PUBLISHED_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableMSP_TASKS.PROJ_UIDColumn];
			}
			set
			{
				base[tableMSP_TASKS.PROJ_UIDColumn] = value;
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
					return (Guid)base[tableMSP_TASKS.TASK_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PARENT_UID' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_PARENT_UIDColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACWP' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_ACWPColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BCWP' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_BCWPColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BCWS' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_BCWSColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_DUR_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_VAR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_DUR_VARColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_FINISH_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_VAR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_FINISH_VARColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_OUTLINE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_NUM' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_OUTLINE_NUMColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_START_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_VAR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_START_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_OVERALLOCATED
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_OVERALLOCATEDColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_OVERALLOCATEDColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_WORK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_OVT_WORKColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_VAC' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_VACColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REG_WORK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_REG_WORKColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_TOTAL_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TOTAL_SLACK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_TOTAL_SLACKColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ID' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_HAS_LINKED_FIELDS
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_HAS_LINKED_FIELDSColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_HAS_LINKED_FIELDSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MILESTONE
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_MILESTONEColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_MILESTONEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_CRITICAL
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_CRITICALColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_CRITICALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUMMARY
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_SUMMARYColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUBPROJ
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_SUBPROJColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MARKED
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_MARKEDColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_MARKEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IGNORES_RES_CAL
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IGNORES_RES_CALColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IGNORES_RES_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_ROLLED_UP
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_ROLLED_UPColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_ROLLED_UPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_FROM_FINISH_SUBPROJ
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_FROM_FINISH_SUBPROJColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_FROM_FINISH_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_BAR_IS_HIDDEN
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_BAR_IS_HIDDENColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_BAR_IS_HIDDENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_RECURRING
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_RECURRINGColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_RECURRINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_RECURRING_SUMMARY
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_RECURRING_SUMMARYColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_RECURRING_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_EXTERNAL
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_EXTERNALColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_EXTERNALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_EFFORT_DRIVEN
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_EFFORT_DRIVENColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_EFFORT_DRIVENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_COLLAPSED
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_COLLAPSEDColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_COLLAPSEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_HAS_NOTES
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_HAS_NOTESColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_HAS_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_READONLY_SUBPROJ
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_READONLY_SUBPROJColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_READONLY_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LEVELING_CAN_SPLIT
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_LEVELING_CAN_SPLITColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_LEVELING_CAN_SPLITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LEVELING_ADJUSTS_ASSN
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_LEVELING_ADJUSTS_ASSNColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_LEVELING_ADJUSTS_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_DUR_IS_EST
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_DUR_IS_ESTColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_DUR_IS_ESTColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_EARLY_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EARLY_FINISH' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_EARLY_FINISHColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_LATE_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LATE_START' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_LATE_STARTColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_STOP_DATE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_STOP_DATEColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_RESUME_DATE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_RESUME_DATEColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_COMPLETE_THROUGHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COMPLETE_THROUGH' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_COMPLETE_THROUGHColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_FREE_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FREE_SLACK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_FREE_SLACKColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_OUTLINE_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_LEVEL' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_OUTLINE_LEVELColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_SCHED_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_SCHED_DURColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_SCHED_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR_FMT' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_SCHED_DUR_FMTColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_ACT_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_DUR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_ACT_DURColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_REM_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_DUR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_REM_DURColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_CONSTRAINT_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_TYPE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_CONSTRAINT_TYPEColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_LEVELING_DELAYColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_LEVELING_DELAY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY_FMT' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_LEVELING_DELAY_FMTColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_SCHED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_START' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_SCHED_STARTColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_SCHED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_FINISH' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_SCHED_FINISHColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_START' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_ACT_STARTColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_FINISH' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_ACT_FINISHColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_CONSTRAINT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_DATE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_CONSTRAINT_DATEColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRIORITY' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_PRIORITYColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_COMP' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_PCT_COMPColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_PCT_WORK_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_WORK_COMP' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_PCT_WORK_COMPColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TYPE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_TYPEColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_FIXED_COST_ACCRUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST_ACCRUAL' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_FIXED_COST_ACCRUALColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_PRELEVELED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRELEVELED_START' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_PRELEVELED_STARTColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_PRELEVELED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRELEVELED_FINISH' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_PRELEVELED_FINISHColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_EARLY_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EARLY_START' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_EARLY_STARTColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_LATE_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LATE_FINISH' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_LATE_FINISHColumn] = value;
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
					return (Guid)base[tableMSP_TASKS.TASK_CAL_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CAL_UID' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_CAL_UIDColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_DEADLINEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DEADLINE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_DEADLINEColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_WORKColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_WORK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_ACT_WORKColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_WORK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_REM_WORKColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_COSTColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_FIXED_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_FIXED_COSTColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_COST' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_ACT_COSTColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_COST' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_REM_COSTColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_WORK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_ACT_OVT_WORKColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_WORK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_REM_OVT_WORKColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_COST' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_OVT_COSTColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_COST' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_ACT_OVT_COSTColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_COST' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_REM_OVT_COSTColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_WBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WBS' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_WBSColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_NAMEColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_WBS_RIGHTMOST_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WBS_RIGHTMOST_LEVEL' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_WBS_RIGHTMOST_LEVELColumn] = value;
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
					return (byte[])base[tableMSP_TASKS.TASK_RTF_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_RTF_NOTES' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_RTF_NOTESColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_PHY_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PHY_PCT_COMP' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_PHY_PCT_COMPColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_EACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EAC' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_EACColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_EVMETHODColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EVMETHOD' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_EVMETHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] TASK_CONTOUR_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableMSP_TASKS.TASK_CONTOUR_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONTOUR_DATA' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_CONTOUR_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] TASK_BINARY_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableMSP_TASKS.TASK_BINARY_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BINARY_DATA' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_BINARY_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_TD_MOD_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_TASKS.TASK_TD_MOD_DATEColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_TD_MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_TD_MOD_COUNTER
		{
			get
			{
				return (int)base[tableMSP_TASKS.TASK_TD_MOD_COUNTERColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_TD_MOD_COUNTERColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_START_OFFSETColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_OFFSET' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_START_OFFSETColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RESERVED_DATA
		{
			get
			{
				try
				{
					return (string)base[tableMSP_TASKS.RESERVED_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESERVED_DATA' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.RESERVED_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_OPTINDX
		{
			get
			{
				return (decimal)base[tableMSP_TASKS.TASK_OPTINDXColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_OPTINDXColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_SUMMARY_PROGRESS_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SUMMARY_PROGRESS_DATE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_SUMMARY_PROGRESS_DATEColumn] = value;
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
					return (bool)base[tableMSP_TASKS.TASK_IS_NULLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_NULL' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_NULLColumn] = value;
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
					return (bool)base[tableMSP_TASKS.TASK_DELETED_IN_PROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DELETED_IN_PROJ' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_DELETED_IN_PROJColumn] = value;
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
					return (bool)base[tableMSP_TASKS.TASK_COST_IS_VALIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST_IS_VALID' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_COST_IS_VALIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool DELETED_FLAG
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_TASKS.DELETED_FLAGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DELETED_FLAG' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.DELETED_FLAGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_ROLLUP_ASSN
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_ROLLUP_ASSNColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_ROLLUP_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LOCKDOWN_BY_MANAGER
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_LOCKDOWN_BY_MANAGERColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_LOCKDOWN_BY_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_EXT_TASK_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_TASKS.TASK_EXT_TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EXT_TASK_UID' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_EXT_TASK_UIDColumn] = value;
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
					return (Guid)base[tableMSP_TASKS.TASK_EXT_PROJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EXT_PROJ_UID' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_EXT_PROJ_UIDColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_CONTACTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONTACT' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_CONTACTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_CPI
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_TASKS.TASK_CPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CPI' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_CPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_CV
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_TASKS.TASK_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CV' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_CVColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_FRIENDLY_NAME' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_HYPERLINK_FRIENDLY_NAMEColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_ADDRESS' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_HYPERLINK_ADDRESSColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_HYPERLINK_SUB_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_SUB_ADDRESS' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_HYPERLINK_SUB_ADDRESSColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NOTES' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_SPI
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_TASKS.TASK_SPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SPI' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_SPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_SV
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_TASKS.TASK_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SV' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_SVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_TCPI
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_TASKS.TASK_TCPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TCPI' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_TCPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_WORK_VAR
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_TASKS.TASK_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK_VAR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TASK_COST_VAR
		{
			get
			{
				try
				{
					return (decimal)base[tableMSP_TASKS.TASK_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST_VAR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_COST_VARColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_FINISH_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_SLACK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_FINISH_SLACKColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_WORK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_BUDGET_WORKColumn] = value;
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
					return (decimal)base[tableMSP_TASKS.TASK_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_COST' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_WINPROJ_UNIQUE_ID
		{
			get
			{
				return (int)base[tableMSP_TASKS.TASK_WINPROJ_UNIQUE_IDColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_WINPROJ_UNIQUE_IDColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_START_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_SLACK' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_START_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_COMMITMENT_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableMSP_TASKS.TASK_COMMITMENT_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COMMITMENT_TYPE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_COMMITMENT_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_COMMITMENT_GUID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_TASKS.TASK_COMMITMENT_GUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COMMITMENT_GUID' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_COMMITMENT_GUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_COMMITMENT_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableMSP_TASKS.TASK_COMMITMENT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COMMITMENT_START' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_COMMITMENT_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_COMMITMENT_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableMSP_TASKS.TASK_COMMITMENT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COMMITMENT_FINISH' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_COMMITMENT_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_ACTIVE
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_ACTIVEColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_ACTIVEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_DISPSUMMARY
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_DISPSUMMARYColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_DISPSUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MANUAL
		{
			get
			{
				return (bool)base[tableMSP_TASKS.TASK_IS_MANUALColumn];
			}
			set
			{
				base[tableMSP_TASKS.TASK_IS_MANUALColumn] = value;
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
					return (int)base[tableMSP_TASKS.TASK_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_DURColumn] = value;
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
					return (short)base[tableMSP_TASKS.TASK_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_FMT' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_DUR_FMTColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_DATE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_START_DATEColumn] = value;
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
					return (DateTime)base[tableMSP_TASKS.TASK_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_DATE' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_FINISH_DATEColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_DUR_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_TXT' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_DUR_TXTColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_FINISH_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_TXT' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_FINISH_TXTColumn] = value;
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
					return (string)base[tableMSP_TASKS.TASK_START_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_TXT' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.TASK_START_TXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_TASKS.CREATED_DATEColumn];
			}
			set
			{
				base[tableMSP_TASKS.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_TASKS.MOD_DATEColumn];
			}
			set
			{
				base[tableMSP_TASKS.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CREATED_REV_COUNTER
		{
			get
			{
				return (int)base[tableMSP_TASKS.CREATED_REV_COUNTERColumn];
			}
			set
			{
				base[tableMSP_TASKS.CREATED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MOD_REV_COUNTER
		{
			get
			{
				return (int)base[tableMSP_TASKS.MOD_REV_COUNTERColumn];
			}
			set
			{
				base[tableMSP_TASKS.MOD_REV_COUNTERColumn] = value;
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
					return (Guid)base[tableMSP_TASKS.WSS_LISTITEM_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_LISTITEM_UID' in table 'MSP_TASKS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_TASKS.WSS_LISTITEM_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_TASKSRow(DataRowBuilder rb)
			: base(rb)
		{
			tableMSP_TASKS = (MSP_TASKSDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PARENT_UIDNull()
		{
			return IsNull(tableMSP_TASKS.TASK_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PARENT_UIDNull()
		{
			base[tableMSP_TASKS.TASK_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACWPNull()
		{
			return IsNull(tableMSP_TASKS.TASK_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACWPNull()
		{
			base[tableMSP_TASKS.TASK_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BCWPNull()
		{
			return IsNull(tableMSP_TASKS.TASK_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BCWPNull()
		{
			base[tableMSP_TASKS.TASK_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BCWSNull()
		{
			return IsNull(tableMSP_TASKS.TASK_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BCWSNull()
		{
			base[tableMSP_TASKS.TASK_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_VARNull()
		{
			return IsNull(tableMSP_TASKS.TASK_DUR_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_VARNull()
		{
			base[tableMSP_TASKS.TASK_DUR_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_VARNull()
		{
			return IsNull(tableMSP_TASKS.TASK_FINISH_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_VARNull()
		{
			base[tableMSP_TASKS.TASK_FINISH_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_NUMNull()
		{
			return IsNull(tableMSP_TASKS.TASK_OUTLINE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_NUMNull()
		{
			base[tableMSP_TASKS.TASK_OUTLINE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_VARNull()
		{
			return IsNull(tableMSP_TASKS.TASK_START_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_VARNull()
		{
			base[tableMSP_TASKS.TASK_START_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_WORKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_WORKNull()
		{
			base[tableMSP_TASKS.TASK_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_VACNull()
		{
			return IsNull(tableMSP_TASKS.TASK_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_VACNull()
		{
			base[tableMSP_TASKS.TASK_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REG_WORKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REG_WORKNull()
		{
			base[tableMSP_TASKS.TASK_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TOTAL_SLACKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_TOTAL_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TOTAL_SLACKNull()
		{
			base[tableMSP_TASKS.TASK_TOTAL_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IDNull()
		{
			return IsNull(tableMSP_TASKS.TASK_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IDNull()
		{
			base[tableMSP_TASKS.TASK_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EARLY_FINISHNull()
		{
			return IsNull(tableMSP_TASKS.TASK_EARLY_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EARLY_FINISHNull()
		{
			base[tableMSP_TASKS.TASK_EARLY_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LATE_STARTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_LATE_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LATE_STARTNull()
		{
			base[tableMSP_TASKS.TASK_LATE_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_STOP_DATENull()
		{
			return IsNull(tableMSP_TASKS.TASK_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_STOP_DATENull()
		{
			base[tableMSP_TASKS.TASK_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_RESUME_DATENull()
		{
			return IsNull(tableMSP_TASKS.TASK_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_RESUME_DATENull()
		{
			base[tableMSP_TASKS.TASK_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COMPLETE_THROUGHNull()
		{
			return IsNull(tableMSP_TASKS.TASK_COMPLETE_THROUGHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COMPLETE_THROUGHNull()
		{
			base[tableMSP_TASKS.TASK_COMPLETE_THROUGHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FREE_SLACKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_FREE_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FREE_SLACKNull()
		{
			base[tableMSP_TASKS.TASK_FREE_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_LEVELNull()
		{
			return IsNull(tableMSP_TASKS.TASK_OUTLINE_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_LEVELNull()
		{
			base[tableMSP_TASKS.TASK_OUTLINE_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DURNull()
		{
			return IsNull(tableMSP_TASKS.TASK_SCHED_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DURNull()
		{
			base[tableMSP_TASKS.TASK_SCHED_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DUR_FMTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_SCHED_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DUR_FMTNull()
		{
			base[tableMSP_TASKS.TASK_SCHED_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_DURNull()
		{
			return IsNull(tableMSP_TASKS.TASK_ACT_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_DURNull()
		{
			base[tableMSP_TASKS.TASK_ACT_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_DURNull()
		{
			return IsNull(tableMSP_TASKS.TASK_REM_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_DURNull()
		{
			base[tableMSP_TASKS.TASK_REM_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_TYPENull()
		{
			return IsNull(tableMSP_TASKS.TASK_CONSTRAINT_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_TYPENull()
		{
			base[tableMSP_TASKS.TASK_CONSTRAINT_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAYNull()
		{
			return IsNull(tableMSP_TASKS.TASK_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAYNull()
		{
			base[tableMSP_TASKS.TASK_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAY_FMTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_LEVELING_DELAY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAY_FMTNull()
		{
			base[tableMSP_TASKS.TASK_LEVELING_DELAY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_STARTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_SCHED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_STARTNull()
		{
			base[tableMSP_TASKS.TASK_SCHED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_FINISHNull()
		{
			return IsNull(tableMSP_TASKS.TASK_SCHED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_FINISHNull()
		{
			base[tableMSP_TASKS.TASK_SCHED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_STARTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_STARTNull()
		{
			base[tableMSP_TASKS.TASK_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_FINISHNull()
		{
			return IsNull(tableMSP_TASKS.TASK_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_FINISHNull()
		{
			base[tableMSP_TASKS.TASK_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_DATENull()
		{
			return IsNull(tableMSP_TASKS.TASK_CONSTRAINT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_DATENull()
		{
			base[tableMSP_TASKS.TASK_CONSTRAINT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRIORITYNull()
		{
			return IsNull(tableMSP_TASKS.TASK_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRIORITYNull()
		{
			base[tableMSP_TASKS.TASK_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_COMPNull()
		{
			return IsNull(tableMSP_TASKS.TASK_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_COMPNull()
		{
			base[tableMSP_TASKS.TASK_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_WORK_COMPNull()
		{
			return IsNull(tableMSP_TASKS.TASK_PCT_WORK_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_WORK_COMPNull()
		{
			base[tableMSP_TASKS.TASK_PCT_WORK_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TYPENull()
		{
			return IsNull(tableMSP_TASKS.TASK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TYPENull()
		{
			base[tableMSP_TASKS.TASK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COST_ACCRUALNull()
		{
			return IsNull(tableMSP_TASKS.TASK_FIXED_COST_ACCRUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COST_ACCRUALNull()
		{
			base[tableMSP_TASKS.TASK_FIXED_COST_ACCRUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRELEVELED_STARTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_PRELEVELED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRELEVELED_STARTNull()
		{
			base[tableMSP_TASKS.TASK_PRELEVELED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRELEVELED_FINISHNull()
		{
			return IsNull(tableMSP_TASKS.TASK_PRELEVELED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRELEVELED_FINISHNull()
		{
			base[tableMSP_TASKS.TASK_PRELEVELED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EARLY_STARTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_EARLY_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EARLY_STARTNull()
		{
			base[tableMSP_TASKS.TASK_EARLY_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LATE_FINISHNull()
		{
			return IsNull(tableMSP_TASKS.TASK_LATE_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LATE_FINISHNull()
		{
			base[tableMSP_TASKS.TASK_LATE_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CAL_UIDNull()
		{
			return IsNull(tableMSP_TASKS.TASK_CAL_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CAL_UIDNull()
		{
			base[tableMSP_TASKS.TASK_CAL_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DEADLINENull()
		{
			return IsNull(tableMSP_TASKS.TASK_DEADLINEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DEADLINENull()
		{
			base[tableMSP_TASKS.TASK_DEADLINEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORKNull()
		{
			base[tableMSP_TASKS.TASK_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_WORKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_WORKNull()
		{
			base[tableMSP_TASKS.TASK_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_WORKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_WORKNull()
		{
			base[tableMSP_TASKS.TASK_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COSTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COSTNull()
		{
			base[tableMSP_TASKS.TASK_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COSTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_FIXED_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COSTNull()
		{
			base[tableMSP_TASKS.TASK_FIXED_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_COSTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_COSTNull()
		{
			base[tableMSP_TASKS.TASK_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_COSTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_COSTNull()
		{
			base[tableMSP_TASKS.TASK_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_WORKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_WORKNull()
		{
			base[tableMSP_TASKS.TASK_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_WORKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_WORKNull()
		{
			base[tableMSP_TASKS.TASK_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_COSTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_COSTNull()
		{
			base[tableMSP_TASKS.TASK_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_COSTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_COSTNull()
		{
			base[tableMSP_TASKS.TASK_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_COSTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_COSTNull()
		{
			base[tableMSP_TASKS.TASK_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WBSNull()
		{
			return IsNull(tableMSP_TASKS.TASK_WBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WBSNull()
		{
			base[tableMSP_TASKS.TASK_WBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableMSP_TASKS.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableMSP_TASKS.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WBS_RIGHTMOST_LEVELNull()
		{
			return IsNull(tableMSP_TASKS.TASK_WBS_RIGHTMOST_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WBS_RIGHTMOST_LEVELNull()
		{
			base[tableMSP_TASKS.TASK_WBS_RIGHTMOST_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_RTF_NOTESNull()
		{
			return IsNull(tableMSP_TASKS.TASK_RTF_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_RTF_NOTESNull()
		{
			base[tableMSP_TASKS.TASK_RTF_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PHY_PCT_COMPNull()
		{
			return IsNull(tableMSP_TASKS.TASK_PHY_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PHY_PCT_COMPNull()
		{
			base[tableMSP_TASKS.TASK_PHY_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EACNull()
		{
			return IsNull(tableMSP_TASKS.TASK_EACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EACNull()
		{
			base[tableMSP_TASKS.TASK_EACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EVMETHODNull()
		{
			return IsNull(tableMSP_TASKS.TASK_EVMETHODColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EVMETHODNull()
		{
			base[tableMSP_TASKS.TASK_EVMETHODColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONTOUR_DATANull()
		{
			return IsNull(tableMSP_TASKS.TASK_CONTOUR_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONTOUR_DATANull()
		{
			base[tableMSP_TASKS.TASK_CONTOUR_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BINARY_DATANull()
		{
			return IsNull(tableMSP_TASKS.TASK_BINARY_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BINARY_DATANull()
		{
			base[tableMSP_TASKS.TASK_BINARY_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_OFFSETNull()
		{
			return IsNull(tableMSP_TASKS.TASK_START_OFFSETColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_OFFSETNull()
		{
			base[tableMSP_TASKS.TASK_START_OFFSETColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESERVED_DATANull()
		{
			return IsNull(tableMSP_TASKS.RESERVED_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESERVED_DATANull()
		{
			base[tableMSP_TASKS.RESERVED_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SUMMARY_PROGRESS_DATENull()
		{
			return IsNull(tableMSP_TASKS.TASK_SUMMARY_PROGRESS_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SUMMARY_PROGRESS_DATENull()
		{
			base[tableMSP_TASKS.TASK_SUMMARY_PROGRESS_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_NULLNull()
		{
			return IsNull(tableMSP_TASKS.TASK_IS_NULLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_NULLNull()
		{
			base[tableMSP_TASKS.TASK_IS_NULLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DELETED_IN_PROJNull()
		{
			return IsNull(tableMSP_TASKS.TASK_DELETED_IN_PROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DELETED_IN_PROJNull()
		{
			base[tableMSP_TASKS.TASK_DELETED_IN_PROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COST_IS_VALIDNull()
		{
			return IsNull(tableMSP_TASKS.TASK_COST_IS_VALIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COST_IS_VALIDNull()
		{
			base[tableMSP_TASKS.TASK_COST_IS_VALIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDELETED_FLAGNull()
		{
			return IsNull(tableMSP_TASKS.DELETED_FLAGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDELETED_FLAGNull()
		{
			base[tableMSP_TASKS.DELETED_FLAGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EXT_TASK_UIDNull()
		{
			return IsNull(tableMSP_TASKS.TASK_EXT_TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EXT_TASK_UIDNull()
		{
			base[tableMSP_TASKS.TASK_EXT_TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EXT_PROJ_UIDNull()
		{
			return IsNull(tableMSP_TASKS.TASK_EXT_PROJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EXT_PROJ_UIDNull()
		{
			base[tableMSP_TASKS.TASK_EXT_PROJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONTACTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_CONTACTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONTACTNull()
		{
			base[tableMSP_TASKS.TASK_CONTACTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CPINull()
		{
			return IsNull(tableMSP_TASKS.TASK_CPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CPINull()
		{
			base[tableMSP_TASKS.TASK_CPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CVNull()
		{
			return IsNull(tableMSP_TASKS.TASK_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CVNull()
		{
			base[tableMSP_TASKS.TASK_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableMSP_TASKS.TASK_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableMSP_TASKS.TASK_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableMSP_TASKS.TASK_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_ADDRESSNull()
		{
			base[tableMSP_TASKS.TASK_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_SUB_ADDRESSNull()
		{
			return IsNull(tableMSP_TASKS.TASK_HYPERLINK_SUB_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_SUB_ADDRESSNull()
		{
			base[tableMSP_TASKS.TASK_HYPERLINK_SUB_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NOTESNull()
		{
			return IsNull(tableMSP_TASKS.TASK_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NOTESNull()
		{
			base[tableMSP_TASKS.TASK_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SPINull()
		{
			return IsNull(tableMSP_TASKS.TASK_SPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SPINull()
		{
			base[tableMSP_TASKS.TASK_SPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SVNull()
		{
			return IsNull(tableMSP_TASKS.TASK_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SVNull()
		{
			base[tableMSP_TASKS.TASK_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TCPINull()
		{
			return IsNull(tableMSP_TASKS.TASK_TCPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TCPINull()
		{
			base[tableMSP_TASKS.TASK_TCPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORK_VARNull()
		{
			return IsNull(tableMSP_TASKS.TASK_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORK_VARNull()
		{
			base[tableMSP_TASKS.TASK_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COST_VARNull()
		{
			return IsNull(tableMSP_TASKS.TASK_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COST_VARNull()
		{
			base[tableMSP_TASKS.TASK_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_SLACKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_FINISH_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_SLACKNull()
		{
			base[tableMSP_TASKS.TASK_FINISH_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_WORKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_WORKNull()
		{
			base[tableMSP_TASKS.TASK_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_COSTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_COSTNull()
		{
			base[tableMSP_TASKS.TASK_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_SLACKNull()
		{
			return IsNull(tableMSP_TASKS.TASK_START_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_SLACKNull()
		{
			base[tableMSP_TASKS.TASK_START_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COMMITMENT_TYPENull()
		{
			return IsNull(tableMSP_TASKS.TASK_COMMITMENT_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COMMITMENT_TYPENull()
		{
			base[tableMSP_TASKS.TASK_COMMITMENT_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COMMITMENT_GUIDNull()
		{
			return IsNull(tableMSP_TASKS.TASK_COMMITMENT_GUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COMMITMENT_GUIDNull()
		{
			base[tableMSP_TASKS.TASK_COMMITMENT_GUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COMMITMENT_STARTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_COMMITMENT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COMMITMENT_STARTNull()
		{
			base[tableMSP_TASKS.TASK_COMMITMENT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COMMITMENT_FINISHNull()
		{
			return IsNull(tableMSP_TASKS.TASK_COMMITMENT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COMMITMENT_FINISHNull()
		{
			base[tableMSP_TASKS.TASK_COMMITMENT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DURNull()
		{
			return IsNull(tableMSP_TASKS.TASK_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DURNull()
		{
			base[tableMSP_TASKS.TASK_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_FMTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_FMTNull()
		{
			base[tableMSP_TASKS.TASK_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_DATENull()
		{
			return IsNull(tableMSP_TASKS.TASK_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_DATENull()
		{
			base[tableMSP_TASKS.TASK_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_DATENull()
		{
			return IsNull(tableMSP_TASKS.TASK_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_DATENull()
		{
			base[tableMSP_TASKS.TASK_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_TXTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_DUR_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_TXTNull()
		{
			base[tableMSP_TASKS.TASK_DUR_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_TXTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_FINISH_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_TXTNull()
		{
			base[tableMSP_TASKS.TASK_FINISH_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_TXTNull()
		{
			return IsNull(tableMSP_TASKS.TASK_START_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_TXTNull()
		{
			base[tableMSP_TASKS.TASK_START_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_LISTITEM_UIDNull()
		{
			return IsNull(tableMSP_TASKS.WSS_LISTITEM_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_LISTITEM_UIDNull()
		{
			base[tableMSP_TASKS.WSS_LISTITEM_UIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class MSP_ASSIGNMENTSRowChangeEvent : EventArgs
	{
		private MSP_ASSIGNMENTSRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_ASSIGNMENTSRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_ASSIGNMENTSRowChangeEvent(MSP_ASSIGNMENTSRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class MSP_LINKSRowChangeEvent : EventArgs
	{
		private MSP_LINKSRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_LINKSRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_LINKSRowChangeEvent(MSP_LINKSRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class MSP_TASKSRowChangeEvent : EventArgs
	{
		private MSP_TASKSRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_TASKSRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_TASKSRowChangeEvent(MSP_TASKSRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private MSP_ASSIGNMENTSDataTable tableMSP_ASSIGNMENTS;

	private MSP_LINKSDataTable tableMSP_LINKS;

	private MSP_TASKSDataTable tableMSP_TASKS;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public MSP_ASSIGNMENTSDataTable MSP_ASSIGNMENTS => tableMSP_ASSIGNMENTS;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public MSP_LINKSDataTable MSP_LINKS => tableMSP_LINKS;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public MSP_TASKSDataTable MSP_TASKS => tableMSP_TASKS;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(MSP_LINKS, "LINK_WINPROJ_UNIQUE_ID", "CREATED_DATE", "LINK_SUCC_UID", "LINK_BINARY_DATA", "MOD_REV_COUNTER", "LINK_LAG_FMT", "CREATED_REV_COUNTER", "LINK_PRED_UID", "LINK_UID", "MOD_DATE", "PROJ_UID", "LINK_IS_CROSS_PROJ", "LINK_TYPE", "LINK_LAG", "RESERVED_DATA");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(MSP_TASKS, "TASK_COST", "TASK_OUTLINE_NUM", "TASK_LOCKDOWN_BY_MANAGER", "MOD_REV_COUNTER", "TASK_WORK_VAR", "TASK_OVT_COST", "TASK_FREE_SLACK", "TASK_LEVELING_DELAY", "TASK_CONSTRAINT_TYPE", "TASK_ACT_OVT_WORK", "TASK_REM_COST", "TASK_CAL_UID", "TASK_FINISH_VAR", "TASK_ACWP", "TASK_OPTINDX", "TASK_HYPERLINK_SUB_ADDRESS", "TASK_HYPERLINK_FRIENDLY_NAME", "TASK_TD_MOD_COUNTER", "TASK_START_SLACK", "TASK_SCHED_START", "TASK_IS_RECURRING", "TASK_IS_FROM_FINISH_SUBPROJ", "TASK_START_DATE", "TASK_COST_IS_VALID", "TASK_IS_OVERALLOCATED", "DELETED_FLAG", "TASK_TYPE", "PROJ_UID", "TASK_ACT_DUR", "TASK_CPI", "TASK_ACT_COST", "TASK_DELETED_IN_PROJ", "TASK_LATE_START", "TASK_HAS_NOTES", "TASK_COMMITMENT_GUID", "TASK_IS_CRITICAL", "TASK_SCHED_FINISH", "TASK_IS_SUBPROJ", "TASK_OVT_WORK", "TASK_IS_MILESTONE", "MOD_DATE", "TASK_BCWS", "TASK_SCHED_DUR_FMT", "TASK_PARENT_UID", "TASK_DUR_IS_EST", "TASK_NOTES", "TASK_FIXED_COST_ACCRUAL", "TASK_IS_ACTIVE", "TASK_BUDGET_WORK", "TASK_REM_OVT_COST", "TASK_BAR_IS_HIDDEN", "TASK_IS_NULL", "TASK_REM_WORK", "TASK_SUMMARY_PROGRESS_DATE", "TASK_WBS_RIGHTMOST_LEVEL", "TASK_CONSTRAINT_DATE", "TASK_PRIORITY", "TASK_EARLY_FINISH", "TASK_CONTOUR_DATA", "TASK_ID", "TASK_IGNORES_RES_CAL", "TASK_COMMITMENT_START", "TASK_SV", "TASK_STOP_DATE", "TASK_DUR_FMT", "TASK_LATE_FINISH", "TASK_BINARY_DATA", "TASK_START_TXT", "TASK_EAC", "TASK_BCWP", "TASK_ACT_WORK", "TASK_PHY_PCT_COMP", "CREATED_DATE", "TASK_IS_SUMMARY", "TASK_PCT_WORK_COMP", "TASK_REM_OVT_WORK", "TASK_IS_ROLLED_UP", "TASK_PRELEVELED_FINISH", "TASK_FINISH_DATE", "TASK_PCT_COMP", "TASK_WINPROJ_UNIQUE_ID", "TASK_SCHED_DUR", "TASK_IS_DISPSUMMARY", "TASK_COST_VAR", "TASK_RTF_NOTES", "TASK_START_OFFSET", "TASK_DUR_TXT", "TASK_IS_EFFORT_DRIVEN", "TASK_LEVELING_ADJUSTS_ASSN", "TASK_PRELEVELED_START", "TASK_REM_DUR", "TASK_FIXED_COST", "TASK_IS_ROLLUP_ASSN", "TASK_EXT_PROJ_UID", "WSS_LISTITEM_UID", "TASK_TD_MOD_DATE", "TASK_BUDGET_COST", "TASK_ACT_FINISH", "TASK_VAC", "TASK_RESUME_DATE", "TASK_IS_MANUAL", "TASK_START_VAR", "TASK_EARLY_START", "TASK_OUTLINE_LEVEL", "RESERVED_DATA", "TASK_HAS_LINKED_FIELDS", "TASK_FINISH_SLACK", "TASK_FINISH_TXT", "TASK_COMMITMENT_TYPE", "TASK_ACT_START", "TASK_IS_MARKED", "TASK_DUR_VAR", "TASK_ACT_OVT_COST", "TASK_NAME", "TASK_COMMITMENT_FINISH", "TASK_PUBLISHED_UID", "TASK_LEVELING_DELAY_FMT", "TASK_HYPERLINK_ADDRESS", "TASK_EVMETHOD", "TASK_LEVELING_CAN_SPLIT", "TASK_IS_RECURRING_SUMMARY", "TASK_WBS", "TASK_DEADLINE", "TASK_WORK", "TASK_DUR", "TASK_CONTACT", "TASK_UID", "TASK_SPI", "TASK_COMPLETE_THROUGH", "TASK_REG_WORK", "TASK_EXT_TASK_UID", "TASK_IS_EXTERNAL", "CREATED_REV_COUNTER", "TASK_TCPI", "TASK_CV", "TASK_IS_COLLAPSED", "TASK_IS_READONLY_SUBPROJ", "TASK_TOTAL_SLACK");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(MSP_ASSIGNMENTS, "RESERVED_DATA3", "CREATED_DATE", "ASSN_BUDGET_COST", "TASK_IS_SUMMARY", "MOD_REV_COUNTER", "ASSN_IS_PUBLISHED", "ASSN_FINISH_VAR", "ASSN_REM_WORK", "ASSN_COST_IS_EDITED", "ASSN_HYPERLINK_SUB_ADDRESS", "ASSN_LEVELING_DELAY", "WASSN_SEND_UPDATE_DATE", "RES_UID_OWNER", "WASSN_CURRENT_TRACKING_MODE", "ASSN_CV", "ASSN_DELAY", "ASSN_HYPERLINK_ADDRESS", "WASSN_UPDATE_STATUS", "ASSN_RTF_NOTES", "ASSN_BOOKING_TYPE", "ASSN_BUDGET_WORK", "ASSN_STOP_DATE", "WASSN_DELEG_PENDING", "WNWRK_UID", "WASSN_REMOVED_BY_RES", "RES_UID", "ASSN_COST_RATE_TABLE", "ASSN_HYPERLINK_FRIENDLY_NAME", "WASSN_UPDATE_CONFLICT", "WASSN_RESOURCE_UPDATE", "ASSN_IS_OVERALLOCATED", "WASSN_SUMMARY_PROGRESS", "ASSN_ACT_START", "ASSN_TD_MOD_DATE", "ASSN_COST", "WASSN_HISTORY_NOTES", "ASSN_UID", "ASSN_ACT_COST", "ASSN_START_VAR", "ASSN_VAC", "ASSN_NOTES", "ASSN_REM_OVT_COST", "ASSN_WORK_VAR", "ASSN_BINARY_DATA", "ASSN_ACT_WORK", "ASSN_REG_WORK", "ASSN_UPDATE_NEEDED", "DELETED_FLAG", "WASSN_SEND_UPDATE_NEEDED", "ASSN_IS_CONFIRMED", "ASSN_TRANS_ACTION_ENUM", "ASSN_TASK_MANAGEMENT_FLAGS", "ASSN_REM_OVT_WORK", "ASSN_OTHER_TYPE", "WASSN_CREATED_BY_RES_UID", "PROJ_UID", "WASSN_IS_CONFIRMED", "ASSN_COST_VAR", "ASSN_DEMAND_REQ", "RESERVED_DATA", "ASSN_UNITS", "ASSN_COST_IS_VALID", "WASSN_COMMENTS", "ASSN_MATERIAL_RATE_FMT", "WASSN_MGR_UPDATED", "ASSN_ACT_FINISH", "RESERVED_DATA2", "WRES_TEAM_LEAD_UID", "WNWORK_ENTRY_UID", "ASSN_REM_COST", "ASSN_OVT_COST", "WASSN_ASSIGNED_TO_EXISTING", "ASSN_OVT_WORK", "ASSN_BCWS", "ASSN_LAST_WORK", "ASSN_RESUME_DATE", "ASSN_WORK", "WRES_UID_MANAGER", "ASSN_WINPROJ_UNIQUE_ID", "ASSN_ACT_OVT_COST", "TASK_NAME", "WASSN_UPDATE_TRACKING_MODE", "WASSN_LOCKDOWN_BY_MANAGER", "ASSN_WORK_CONTOUR", "MOD_DATE", "ASSN_ENTSUMPROJID", "ASSN_START_DATE", "ASSN_SYS_IGNORE_RES_CAL", "ASSN_HAS_LINKED_FIELDS", "ASSN_CONTOUR_DATA", "WASSN_IS_NEW_ASSN", "ASSN_FINISH_DATE", "WASSN_DELETED_IN_PROJ", "WASSN_LAST_DELEG_UID", "WASSN_REQUEST_UPDATE", "WASSN_UPDATES_ACCEPTED", "ASSN_DELAY_FMT", "ASSN_BCWP", "ASSN_ACWP", "WASSN_ACTUALS_PENDING", "TASK_UID", "ASSN_PARENT_UID", "ASSN_RES_TYPE", "ASSN_RESPONSE_PENDING", "ASSN_HAS_NOTES", "ASSN_ACT_OVT_WORK", "ASSN_PCT_WORK_COMPLETE", "ASSN_SV", "ASSN_TEAM_STATUS_PENDING", "RESERVED_DATA1", "CREATED_REV_COUNTER", "WASSN_NOTE_STATUS", "ASSN_TD_MOD_COUNTER", "WASSN_IS_DELEGATED");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectServiceDataSet()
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
	protected ProjectServiceDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["MSP_ASSIGNMENTS"] != null)
			{
				base.Tables.Add(new MSP_ASSIGNMENTSDataTable(dataSet.Tables["MSP_ASSIGNMENTS"]));
			}
			if (dataSet.Tables["MSP_LINKS"] != null)
			{
				base.Tables.Add(new MSP_LINKSDataTable(dataSet.Tables["MSP_LINKS"]));
			}
			if (dataSet.Tables["MSP_TASKS"] != null)
			{
				base.Tables.Add(new MSP_TASKSDataTable(dataSet.Tables["MSP_TASKS"]));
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
		ProjectServiceDataSet projectServiceDataSet = (ProjectServiceDataSet)base.Clone();
		projectServiceDataSet.InitVars();
		projectServiceDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return projectServiceDataSet;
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
			if (dataSet.Tables["MSP_ASSIGNMENTS"] != null)
			{
				base.Tables.Add(new MSP_ASSIGNMENTSDataTable(dataSet.Tables["MSP_ASSIGNMENTS"]));
			}
			if (dataSet.Tables["MSP_LINKS"] != null)
			{
				base.Tables.Add(new MSP_LINKSDataTable(dataSet.Tables["MSP_LINKS"]));
			}
			if (dataSet.Tables["MSP_TASKS"] != null)
			{
				base.Tables.Add(new MSP_TASKSDataTable(dataSet.Tables["MSP_TASKS"]));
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
		tableMSP_ASSIGNMENTS = (MSP_ASSIGNMENTSDataTable)base.Tables["MSP_ASSIGNMENTS"];
		if (initTable && tableMSP_ASSIGNMENTS != null)
		{
			tableMSP_ASSIGNMENTS.InitVars();
		}
		tableMSP_LINKS = (MSP_LINKSDataTable)base.Tables["MSP_LINKS"];
		if (initTable && tableMSP_LINKS != null)
		{
			tableMSP_LINKS.InitVars();
		}
		tableMSP_TASKS = (MSP_TASKSDataTable)base.Tables["MSP_TASKS"];
		if (initTable && tableMSP_TASKS != null)
		{
			tableMSP_TASKS.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ProjectServiceDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ProjectServiceDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableMSP_ASSIGNMENTS = new MSP_ASSIGNMENTSDataTable();
		base.Tables.Add(tableMSP_ASSIGNMENTS);
		tableMSP_LINKS = new MSP_LINKSDataTable();
		base.Tables.Add(tableMSP_LINKS);
		tableMSP_TASKS = new MSP_TASKSDataTable();
		base.Tables.Add(tableMSP_TASKS);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeMSP_ASSIGNMENTS()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeMSP_LINKS()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeMSP_TASKS()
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
		ProjectServiceDataSet projectServiceDataSet = new ProjectServiceDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = projectServiceDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = projectServiceDataSet.GetSchemaSerializable();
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
