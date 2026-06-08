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
[XmlRoot("StatusApprovalDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class StatusApprovalDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void StatusApprovalsRowChangeEventHandler(object sender, StatusApprovalsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class StatusApprovalsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnTASK_PARENT_UID;

		private DataColumn columnTASK_ID;

		private DataColumn columnTASK_IS_SUMMARY;

		private DataColumn columnIS_ASSN;

		private DataColumn columnASSN_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_UID_OWNER;

		private DataColumn columnASSN_TRANS_UID;

		private DataColumn columnASSN_TRANS_ACTION_ENUM;

		private DataColumn columnASSN_TRANS_TYPE_ENUM;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnTASK_NAME;

		private DataColumn columnRES_NAME;

		private DataColumn columnRES_NAME_OWNER;

		private DataColumn columnRES_NAME_MANAGER;

		private DataColumn columnRES_NAME_DELEGATEE;

		private DataColumn columnRES_NAME_SUBMITTER;

		private DataColumn columnRES_TYPE;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnASSN_WORK;

		private DataColumn columnASSN_REM_WORK;

		private DataColumn columnASSN_PCT_WORK_COMPLETE;

		private DataColumn columnASSN_ACT_WORK;

		private DataColumn columnASSN_TEAM_STATUS_PENDING;

		private DataColumn columnWASSN_IS_NEW_ASSN;

		private DataColumn columnWASSN_REMOVED_BY_RES;

		private DataColumn columnWOBJ_ISSUE_REF_CNT;

		private DataColumn columnWOBJ_DOC_REF_CNT;

		private DataColumn columnWOBJ_RISK_REF_CNT;

		private DataColumn columnWOBJ_OTHER_REF_CNT;

		private DataColumn columnWASSN_NOTE_STATUS;

		private DataColumn columnASSN_TRANS_SUBMIT_DATE;

		private DataColumn columnASSN_TRANS_UPDATE_DATE;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnASSN_ERROR_STATUS;

		private DataColumn columnASSN_ERROR_TOOLTIP;

		private DataColumn columnMOD_DATE;

		private DataColumn columnASSN_CHANGE_DATA;

		private DataColumn columnTASK_CHANGE_DATA;

		private DataColumn columnIS_PUBLISHED;

		private DataColumn columnASSN_TRANS_COMMENT;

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
		public DataColumn TASK_IDColumn => columnTASK_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUMMARYColumn => columnTASK_IS_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IS_ASSNColumn => columnIS_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UID_OWNERColumn => columnRES_UID_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_UIDColumn => columnASSN_TRANS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_ACTION_ENUMColumn => columnASSN_TRANS_ACTION_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_TYPE_ENUMColumn => columnASSN_TRANS_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAME_OWNERColumn => columnRES_NAME_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAME_MANAGERColumn => columnRES_NAME_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAME_DELEGATEEColumn => columnRES_NAME_DELEGATEE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAME_SUBMITTERColumn => columnRES_NAME_SUBMITTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TYPEColumn => columnRES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_DATEColumn => columnASSN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_DATEColumn => columnASSN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORKColumn => columnASSN_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_WORKColumn => columnASSN_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PCT_WORK_COMPLETEColumn => columnASSN_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_WORKColumn => columnASSN_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TEAM_STATUS_PENDINGColumn => columnASSN_TEAM_STATUS_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_IS_NEW_ASSNColumn => columnWASSN_IS_NEW_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_REMOVED_BY_RESColumn => columnWASSN_REMOVED_BY_RES;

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
		public DataColumn WASSN_NOTE_STATUSColumn => columnWASSN_NOTE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_SUBMIT_DATEColumn => columnASSN_TRANS_SUBMIT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_UPDATE_DATEColumn => columnASSN_TRANS_UPDATE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ERROR_STATUSColumn => columnASSN_ERROR_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ERROR_TOOLTIPColumn => columnASSN_ERROR_TOOLTIP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_CHANGE_DATAColumn => columnASSN_CHANGE_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CHANGE_DATAColumn => columnTASK_CHANGE_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IS_PUBLISHEDColumn => columnIS_PUBLISHED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_COMMENTColumn => columnASSN_TRANS_COMMENT;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusApprovalsRow this[int index] => (StatusApprovalsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusApprovalsRowChangeEventHandler StatusApprovalsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusApprovalsRowChangeEventHandler StatusApprovalsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusApprovalsRowChangeEventHandler StatusApprovalsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusApprovalsRowChangeEventHandler StatusApprovalsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusApprovalsDataTable()
		{
			base.TableName = "StatusApprovals";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusApprovalsDataTable(DataTable table)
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
		protected StatusApprovalsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddStatusApprovalsRow(StatusApprovalsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusApprovalsRow AddStatusApprovalsRow(Guid PROJ_UID, Guid TASK_UID, Guid TASK_PARENT_UID, int TASK_ID, bool TASK_IS_SUMMARY, bool IS_ASSN, Guid ASSN_UID, Guid RES_UID, Guid RES_UID_OWNER, Guid ASSN_TRANS_UID, short ASSN_TRANS_ACTION_ENUM, short ASSN_TRANS_TYPE_ENUM, string PROJ_NAME, string TASK_NAME, string RES_NAME, string RES_NAME_OWNER, string RES_NAME_MANAGER, string RES_NAME_DELEGATEE, string RES_NAME_SUBMITTER, short RES_TYPE, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, double ASSN_WORK, double ASSN_REM_WORK, int ASSN_PCT_WORK_COMPLETE, double ASSN_ACT_WORK, int ASSN_TEAM_STATUS_PENDING, int WASSN_IS_NEW_ASSN, int WASSN_REMOVED_BY_RES, int WOBJ_ISSUE_REF_CNT, int WOBJ_DOC_REF_CNT, int WOBJ_RISK_REF_CNT, int WOBJ_OTHER_REF_CNT, short WASSN_NOTE_STATUS, DateTime ASSN_TRANS_SUBMIT_DATE, DateTime ASSN_TRANS_UPDATE_DATE, DateTime CREATED_DATE, short ASSN_ERROR_STATUS, string ASSN_ERROR_TOOLTIP, DateTime MOD_DATE, byte[] ASSN_CHANGE_DATA, byte[] TASK_CHANGE_DATA, int IS_PUBLISHED, string ASSN_TRANS_COMMENT)
		{
			StatusApprovalsRow statusApprovalsRow = (StatusApprovalsRow)NewRow();
			object[] itemArray = new object[44]
			{
				PROJ_UID, TASK_UID, TASK_PARENT_UID, TASK_ID, TASK_IS_SUMMARY, IS_ASSN, ASSN_UID, RES_UID, RES_UID_OWNER, ASSN_TRANS_UID,
				ASSN_TRANS_ACTION_ENUM, ASSN_TRANS_TYPE_ENUM, PROJ_NAME, TASK_NAME, RES_NAME, RES_NAME_OWNER, RES_NAME_MANAGER, RES_NAME_DELEGATEE, RES_NAME_SUBMITTER, RES_TYPE,
				ASSN_START_DATE, ASSN_FINISH_DATE, ASSN_WORK, ASSN_REM_WORK, ASSN_PCT_WORK_COMPLETE, ASSN_ACT_WORK, ASSN_TEAM_STATUS_PENDING, WASSN_IS_NEW_ASSN, WASSN_REMOVED_BY_RES, WOBJ_ISSUE_REF_CNT,
				WOBJ_DOC_REF_CNT, WOBJ_RISK_REF_CNT, WOBJ_OTHER_REF_CNT, WASSN_NOTE_STATUS, ASSN_TRANS_SUBMIT_DATE, ASSN_TRANS_UPDATE_DATE, CREATED_DATE, ASSN_ERROR_STATUS, ASSN_ERROR_TOOLTIP, MOD_DATE,
				ASSN_CHANGE_DATA, TASK_CHANGE_DATA, IS_PUBLISHED, ASSN_TRANS_COMMENT
			};
			statusApprovalsRow.ItemArray = itemArray;
			base.Rows.Add(statusApprovalsRow);
			return statusApprovalsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusApprovalsRow FindByASSN_UID(Guid ASSN_UID)
		{
			return (StatusApprovalsRow)base.Rows.Find(new object[1] { ASSN_UID });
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
			StatusApprovalsDataTable statusApprovalsDataTable = (StatusApprovalsDataTable)base.Clone();
			statusApprovalsDataTable.InitVars();
			return statusApprovalsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new StatusApprovalsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnTASK_PARENT_UID = base.Columns["TASK_PARENT_UID"];
			columnTASK_ID = base.Columns["TASK_ID"];
			columnTASK_IS_SUMMARY = base.Columns["TASK_IS_SUMMARY"];
			columnIS_ASSN = base.Columns["IS_ASSN"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_UID_OWNER = base.Columns["RES_UID_OWNER"];
			columnASSN_TRANS_UID = base.Columns["ASSN_TRANS_UID"];
			columnASSN_TRANS_ACTION_ENUM = base.Columns["ASSN_TRANS_ACTION_ENUM"];
			columnASSN_TRANS_TYPE_ENUM = base.Columns["ASSN_TRANS_TYPE_ENUM"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnRES_NAME_OWNER = base.Columns["RES_NAME_OWNER"];
			columnRES_NAME_MANAGER = base.Columns["RES_NAME_MANAGER"];
			columnRES_NAME_DELEGATEE = base.Columns["RES_NAME_DELEGATEE"];
			columnRES_NAME_SUBMITTER = base.Columns["RES_NAME_SUBMITTER"];
			columnRES_TYPE = base.Columns["RES_TYPE"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnASSN_REM_WORK = base.Columns["ASSN_REM_WORK"];
			columnASSN_PCT_WORK_COMPLETE = base.Columns["ASSN_PCT_WORK_COMPLETE"];
			columnASSN_ACT_WORK = base.Columns["ASSN_ACT_WORK"];
			columnASSN_TEAM_STATUS_PENDING = base.Columns["ASSN_TEAM_STATUS_PENDING"];
			columnWASSN_IS_NEW_ASSN = base.Columns["WASSN_IS_NEW_ASSN"];
			columnWASSN_REMOVED_BY_RES = base.Columns["WASSN_REMOVED_BY_RES"];
			columnWOBJ_ISSUE_REF_CNT = base.Columns["WOBJ_ISSUE_REF_CNT"];
			columnWOBJ_DOC_REF_CNT = base.Columns["WOBJ_DOC_REF_CNT"];
			columnWOBJ_RISK_REF_CNT = base.Columns["WOBJ_RISK_REF_CNT"];
			columnWOBJ_OTHER_REF_CNT = base.Columns["WOBJ_OTHER_REF_CNT"];
			columnWASSN_NOTE_STATUS = base.Columns["WASSN_NOTE_STATUS"];
			columnASSN_TRANS_SUBMIT_DATE = base.Columns["ASSN_TRANS_SUBMIT_DATE"];
			columnASSN_TRANS_UPDATE_DATE = base.Columns["ASSN_TRANS_UPDATE_DATE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnASSN_ERROR_STATUS = base.Columns["ASSN_ERROR_STATUS"];
			columnASSN_ERROR_TOOLTIP = base.Columns["ASSN_ERROR_TOOLTIP"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnASSN_CHANGE_DATA = base.Columns["ASSN_CHANGE_DATA"];
			columnTASK_CHANGE_DATA = base.Columns["TASK_CHANGE_DATA"];
			columnIS_PUBLISHED = base.Columns["IS_PUBLISHED"];
			columnASSN_TRANS_COMMENT = base.Columns["ASSN_TRANS_COMMENT"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnTASK_PARENT_UID = new DataColumn("TASK_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PARENT_UID);
			columnTASK_ID = new DataColumn("TASK_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ID);
			columnTASK_IS_SUMMARY = new DataColumn("TASK_IS_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUMMARY);
			columnIS_ASSN = new DataColumn("IS_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIS_ASSN);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_UID_OWNER = new DataColumn("RES_UID_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID_OWNER);
			columnASSN_TRANS_UID = new DataColumn("ASSN_TRANS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_UID);
			columnASSN_TRANS_ACTION_ENUM = new DataColumn("ASSN_TRANS_ACTION_ENUM", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_ACTION_ENUM);
			columnASSN_TRANS_TYPE_ENUM = new DataColumn("ASSN_TRANS_TYPE_ENUM", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_TYPE_ENUM);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnRES_NAME_OWNER = new DataColumn("RES_NAME_OWNER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME_OWNER);
			columnRES_NAME_MANAGER = new DataColumn("RES_NAME_MANAGER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME_MANAGER);
			columnRES_NAME_DELEGATEE = new DataColumn("RES_NAME_DELEGATEE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME_DELEGATEE);
			columnRES_NAME_SUBMITTER = new DataColumn("RES_NAME_SUBMITTER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME_SUBMITTER);
			columnRES_TYPE = new DataColumn("RES_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnRES_TYPE);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnASSN_WORK = new DataColumn("ASSN_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK);
			columnASSN_REM_WORK = new DataColumn("ASSN_REM_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_WORK);
			columnASSN_PCT_WORK_COMPLETE = new DataColumn("ASSN_PCT_WORK_COMPLETE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_PCT_WORK_COMPLETE);
			columnASSN_ACT_WORK = new DataColumn("ASSN_ACT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_WORK);
			columnASSN_TEAM_STATUS_PENDING = new DataColumn("ASSN_TEAM_STATUS_PENDING", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_TEAM_STATUS_PENDING);
			columnWASSN_IS_NEW_ASSN = new DataColumn("WASSN_IS_NEW_ASSN", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_IS_NEW_ASSN);
			columnWASSN_REMOVED_BY_RES = new DataColumn("WASSN_REMOVED_BY_RES", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_REMOVED_BY_RES);
			columnWOBJ_ISSUE_REF_CNT = new DataColumn("WOBJ_ISSUE_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_ISSUE_REF_CNT);
			columnWOBJ_DOC_REF_CNT = new DataColumn("WOBJ_DOC_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_DOC_REF_CNT);
			columnWOBJ_RISK_REF_CNT = new DataColumn("WOBJ_RISK_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_RISK_REF_CNT);
			columnWOBJ_OTHER_REF_CNT = new DataColumn("WOBJ_OTHER_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_OTHER_REF_CNT);
			columnWASSN_NOTE_STATUS = new DataColumn("WASSN_NOTE_STATUS", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnWASSN_NOTE_STATUS);
			columnASSN_TRANS_SUBMIT_DATE = new DataColumn("ASSN_TRANS_SUBMIT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_SUBMIT_DATE);
			columnASSN_TRANS_UPDATE_DATE = new DataColumn("ASSN_TRANS_UPDATE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_UPDATE_DATE);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnASSN_ERROR_STATUS = new DataColumn("ASSN_ERROR_STATUS", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_ERROR_STATUS);
			columnASSN_ERROR_TOOLTIP = new DataColumn("ASSN_ERROR_TOOLTIP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_ERROR_TOOLTIP);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnASSN_CHANGE_DATA = new DataColumn("ASSN_CHANGE_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnASSN_CHANGE_DATA);
			columnTASK_CHANGE_DATA = new DataColumn("TASK_CHANGE_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnTASK_CHANGE_DATA);
			columnIS_PUBLISHED = new DataColumn("IS_PUBLISHED", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnIS_PUBLISHED);
			columnASSN_TRANS_COMMENT = new DataColumn("ASSN_TRANS_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_COMMENT);
			base.Constraints.Add(new UniqueConstraint("StatusApprovalDataSetKey1", new DataColumn[1] { columnASSN_UID }, isPrimaryKey: true));
			columnPROJ_UID.ReadOnly = true;
			columnTASK_UID.ReadOnly = true;
			columnTASK_PARENT_UID.ReadOnly = true;
			columnTASK_ID.AllowDBNull = false;
			columnTASK_ID.ReadOnly = true;
			columnTASK_IS_SUMMARY.AllowDBNull = false;
			columnTASK_IS_SUMMARY.ReadOnly = true;
			columnIS_ASSN.AllowDBNull = false;
			columnIS_ASSN.ReadOnly = true;
			columnASSN_UID.AllowDBNull = false;
			columnASSN_UID.ReadOnly = true;
			columnASSN_UID.Unique = true;
			columnRES_UID.ReadOnly = true;
			columnRES_UID_OWNER.ReadOnly = true;
			columnASSN_TRANS_UID.AllowDBNull = false;
			columnASSN_TRANS_UID.ReadOnly = true;
			columnASSN_TRANS_ACTION_ENUM.AllowDBNull = false;
			columnASSN_TRANS_TYPE_ENUM.AllowDBNull = false;
			columnPROJ_NAME.ReadOnly = true;
			columnTASK_NAME.ReadOnly = true;
			columnRES_NAME.ReadOnly = true;
			columnRES_NAME_OWNER.ReadOnly = true;
			columnRES_NAME_MANAGER.ReadOnly = true;
			columnRES_NAME_DELEGATEE.ReadOnly = true;
			columnRES_NAME_SUBMITTER.ReadOnly = true;
			columnRES_TYPE.ReadOnly = true;
			columnASSN_START_DATE.ReadOnly = true;
			columnASSN_FINISH_DATE.ReadOnly = true;
			columnASSN_WORK.ReadOnly = true;
			columnASSN_REM_WORK.ReadOnly = true;
			columnASSN_PCT_WORK_COMPLETE.ReadOnly = true;
			columnASSN_ACT_WORK.ReadOnly = true;
			columnASSN_TEAM_STATUS_PENDING.ReadOnly = true;
			columnWASSN_IS_NEW_ASSN.AllowDBNull = false;
			columnWASSN_IS_NEW_ASSN.ReadOnly = true;
			columnWASSN_REMOVED_BY_RES.AllowDBNull = false;
			columnWASSN_REMOVED_BY_RES.ReadOnly = true;
			columnWOBJ_ISSUE_REF_CNT.ReadOnly = true;
			columnWOBJ_DOC_REF_CNT.ReadOnly = true;
			columnWOBJ_RISK_REF_CNT.ReadOnly = true;
			columnWOBJ_OTHER_REF_CNT.ReadOnly = true;
			columnWASSN_NOTE_STATUS.AllowDBNull = false;
			columnASSN_TRANS_SUBMIT_DATE.ReadOnly = true;
			columnASSN_TRANS_UPDATE_DATE.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnASSN_ERROR_STATUS.ReadOnly = true;
			columnASSN_ERROR_TOOLTIP.ReadOnly = true;
			columnMOD_DATE.AllowDBNull = false;
			columnMOD_DATE.ReadOnly = true;
			columnIS_PUBLISHED.AllowDBNull = false;
			columnIS_PUBLISHED.ReadOnly = true;
			columnASSN_TRANS_COMMENT.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusApprovalsRow NewStatusApprovalsRow()
		{
			return (StatusApprovalsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new StatusApprovalsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(StatusApprovalsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.StatusApprovalsRowChanged != null)
			{
				this.StatusApprovalsRowChanged(this, new StatusApprovalsRowChangeEvent((StatusApprovalsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.StatusApprovalsRowChanging != null)
			{
				this.StatusApprovalsRowChanging(this, new StatusApprovalsRowChangeEvent((StatusApprovalsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.StatusApprovalsRowDeleted != null)
			{
				this.StatusApprovalsRowDeleted(this, new StatusApprovalsRowChangeEvent((StatusApprovalsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.StatusApprovalsRowDeleting != null)
			{
				this.StatusApprovalsRowDeleting(this, new StatusApprovalsRowChangeEvent((StatusApprovalsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveStatusApprovalsRow(StatusApprovalsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusApprovalDataSet statusApprovalDataSet = new StatusApprovalDataSet();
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
			xmlSchemaAttribute.FixedValue = statusApprovalDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "StatusApprovalsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusApprovalDataSet.GetSchemaSerializable();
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

	public class StatusApprovalsRow : DataRow
	{
		private StatusApprovalsDataTable tableStatusApprovals;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableStatusApprovals.PROJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_UID' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.PROJ_UIDColumn] = value;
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
					return (Guid)base[tableStatusApprovals.TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_UID' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.TASK_UIDColumn] = value;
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
					return (Guid)base[tableStatusApprovals.TASK_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PARENT_UID' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.TASK_PARENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_ID
		{
			get
			{
				return (int)base[tableStatusApprovals.TASK_IDColumn];
			}
			set
			{
				base[tableStatusApprovals.TASK_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUMMARY
		{
			get
			{
				return (bool)base[tableStatusApprovals.TASK_IS_SUMMARYColumn];
			}
			set
			{
				base[tableStatusApprovals.TASK_IS_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IS_ASSN
		{
			get
			{
				return (bool)base[tableStatusApprovals.IS_ASSNColumn];
			}
			set
			{
				base[tableStatusApprovals.IS_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableStatusApprovals.ASSN_UIDColumn];
			}
			set
			{
				base[tableStatusApprovals.ASSN_UIDColumn] = value;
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
					return (Guid)base[tableStatusApprovals.RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_UID' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.RES_UIDColumn] = value;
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
					return (Guid)base[tableStatusApprovals.RES_UID_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_UID_OWNER' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.RES_UID_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_TRANS_UID
		{
			get
			{
				return (Guid)base[tableStatusApprovals.ASSN_TRANS_UIDColumn];
			}
			set
			{
				base[tableStatusApprovals.ASSN_TRANS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_TRANS_ACTION_ENUM
		{
			get
			{
				return (short)base[tableStatusApprovals.ASSN_TRANS_ACTION_ENUMColumn];
			}
			set
			{
				base[tableStatusApprovals.ASSN_TRANS_ACTION_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_TRANS_TYPE_ENUM
		{
			get
			{
				return (short)base[tableStatusApprovals.ASSN_TRANS_TYPE_ENUMColumn];
			}
			set
			{
				base[tableStatusApprovals.ASSN_TRANS_TYPE_ENUMColumn] = value;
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
					return (string)base[tableStatusApprovals.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.PROJ_NAMEColumn] = value;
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
					return (string)base[tableStatusApprovals.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.TASK_NAMEColumn] = value;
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
					return (string)base[tableStatusApprovals.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME_OWNER
		{
			get
			{
				try
				{
					return (string)base[tableStatusApprovals.RES_NAME_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME_OWNER' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.RES_NAME_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME_MANAGER
		{
			get
			{
				try
				{
					return (string)base[tableStatusApprovals.RES_NAME_MANAGERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME_MANAGER' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.RES_NAME_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME_DELEGATEE
		{
			get
			{
				try
				{
					return (string)base[tableStatusApprovals.RES_NAME_DELEGATEEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME_DELEGATEE' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.RES_NAME_DELEGATEEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME_SUBMITTER
		{
			get
			{
				try
				{
					return (string)base[tableStatusApprovals.RES_NAME_SUBMITTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME_SUBMITTER' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.RES_NAME_SUBMITTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short RES_TYPE
		{
			get
			{
				try
				{
					return (short)base[tableStatusApprovals.RES_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TYPE' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.RES_TYPEColumn] = value;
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
					return (DateTime)base[tableStatusApprovals.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_START_DATEColumn] = value;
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
					return (DateTime)base[tableStatusApprovals.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_FINISH_DATEColumn] = value;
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
					return (double)base[tableStatusApprovals.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_WORKColumn] = value;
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
					return (double)base[tableStatusApprovals.ASSN_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_WORK' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_REM_WORKColumn] = value;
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
					return (int)base[tableStatusApprovals.ASSN_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PCT_WORK_COMPLETE' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_PCT_WORK_COMPLETEColumn] = value;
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
					return (double)base[tableStatusApprovals.ASSN_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_WORK' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_TEAM_STATUS_PENDING
		{
			get
			{
				try
				{
					return (int)base[tableStatusApprovals.ASSN_TEAM_STATUS_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TEAM_STATUS_PENDING' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_TEAM_STATUS_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_IS_NEW_ASSN
		{
			get
			{
				return (int)base[tableStatusApprovals.WASSN_IS_NEW_ASSNColumn];
			}
			set
			{
				base[tableStatusApprovals.WASSN_IS_NEW_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_REMOVED_BY_RES
		{
			get
			{
				return (int)base[tableStatusApprovals.WASSN_REMOVED_BY_RESColumn];
			}
			set
			{
				base[tableStatusApprovals.WASSN_REMOVED_BY_RESColumn] = value;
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
					return (int)base[tableStatusApprovals.WOBJ_ISSUE_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_ISSUE_REF_CNT' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.WOBJ_ISSUE_REF_CNTColumn] = value;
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
					return (int)base[tableStatusApprovals.WOBJ_DOC_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_DOC_REF_CNT' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.WOBJ_DOC_REF_CNTColumn] = value;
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
					return (int)base[tableStatusApprovals.WOBJ_RISK_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_RISK_REF_CNT' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.WOBJ_RISK_REF_CNTColumn] = value;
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
					return (int)base[tableStatusApprovals.WOBJ_OTHER_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_OTHER_REF_CNT' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.WOBJ_OTHER_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short WASSN_NOTE_STATUS
		{
			get
			{
				return (short)base[tableStatusApprovals.WASSN_NOTE_STATUSColumn];
			}
			set
			{
				base[tableStatusApprovals.WASSN_NOTE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_TRANS_SUBMIT_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableStatusApprovals.ASSN_TRANS_SUBMIT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_SUBMIT_DATE' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_TRANS_SUBMIT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_TRANS_UPDATE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableStatusApprovals.ASSN_TRANS_UPDATE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_UPDATE_DATE' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_TRANS_UPDATE_DATEColumn] = value;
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
					return (DateTime)base[tableStatusApprovals.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_ERROR_STATUS
		{
			get
			{
				try
				{
					return (short)base[tableStatusApprovals.ASSN_ERROR_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ERROR_STATUS' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_ERROR_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_ERROR_TOOLTIP
		{
			get
			{
				try
				{
					return (string)base[tableStatusApprovals.ASSN_ERROR_TOOLTIPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ERROR_TOOLTIP' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_ERROR_TOOLTIPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				return (DateTime)base[tableStatusApprovals.MOD_DATEColumn];
			}
			set
			{
				base[tableStatusApprovals.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] ASSN_CHANGE_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableStatusApprovals.ASSN_CHANGE_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CHANGE_DATA' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_CHANGE_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] TASK_CHANGE_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableStatusApprovals.TASK_CHANGE_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CHANGE_DATA' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.TASK_CHANGE_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int IS_PUBLISHED
		{
			get
			{
				return (int)base[tableStatusApprovals.IS_PUBLISHEDColumn];
			}
			set
			{
				base[tableStatusApprovals.IS_PUBLISHEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_TRANS_COMMENT
		{
			get
			{
				try
				{
					return (string)base[tableStatusApprovals.ASSN_TRANS_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_COMMENT' in table 'StatusApprovals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusApprovals.ASSN_TRANS_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusApprovalsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableStatusApprovals = (StatusApprovalsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_UIDNull()
		{
			return IsNull(tableStatusApprovals.PROJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_UIDNull()
		{
			base[tableStatusApprovals.PROJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_UIDNull()
		{
			return IsNull(tableStatusApprovals.TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_UIDNull()
		{
			base[tableStatusApprovals.TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PARENT_UIDNull()
		{
			return IsNull(tableStatusApprovals.TASK_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PARENT_UIDNull()
		{
			base[tableStatusApprovals.TASK_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_UIDNull()
		{
			return IsNull(tableStatusApprovals.RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_UIDNull()
		{
			base[tableStatusApprovals.RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_UID_OWNERNull()
		{
			return IsNull(tableStatusApprovals.RES_UID_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_UID_OWNERNull()
		{
			base[tableStatusApprovals.RES_UID_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableStatusApprovals.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableStatusApprovals.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableStatusApprovals.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableStatusApprovals.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableStatusApprovals.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableStatusApprovals.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAME_OWNERNull()
		{
			return IsNull(tableStatusApprovals.RES_NAME_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAME_OWNERNull()
		{
			base[tableStatusApprovals.RES_NAME_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAME_MANAGERNull()
		{
			return IsNull(tableStatusApprovals.RES_NAME_MANAGERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAME_MANAGERNull()
		{
			base[tableStatusApprovals.RES_NAME_MANAGERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAME_DELEGATEENull()
		{
			return IsNull(tableStatusApprovals.RES_NAME_DELEGATEEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAME_DELEGATEENull()
		{
			base[tableStatusApprovals.RES_NAME_DELEGATEEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAME_SUBMITTERNull()
		{
			return IsNull(tableStatusApprovals.RES_NAME_SUBMITTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAME_SUBMITTERNull()
		{
			base[tableStatusApprovals.RES_NAME_SUBMITTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TYPENull()
		{
			return IsNull(tableStatusApprovals.RES_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TYPENull()
		{
			base[tableStatusApprovals.RES_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tableStatusApprovals.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tableStatusApprovals.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tableStatusApprovals.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tableStatusApprovals.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tableStatusApprovals.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tableStatusApprovals.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_WORKNull()
		{
			return IsNull(tableStatusApprovals.ASSN_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_WORKNull()
		{
			base[tableStatusApprovals.ASSN_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PCT_WORK_COMPLETENull()
		{
			return IsNull(tableStatusApprovals.ASSN_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PCT_WORK_COMPLETENull()
		{
			base[tableStatusApprovals.ASSN_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_WORKNull()
		{
			return IsNull(tableStatusApprovals.ASSN_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_WORKNull()
		{
			base[tableStatusApprovals.ASSN_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TEAM_STATUS_PENDINGNull()
		{
			return IsNull(tableStatusApprovals.ASSN_TEAM_STATUS_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TEAM_STATUS_PENDINGNull()
		{
			base[tableStatusApprovals.ASSN_TEAM_STATUS_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_ISSUE_REF_CNTNull()
		{
			return IsNull(tableStatusApprovals.WOBJ_ISSUE_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_ISSUE_REF_CNTNull()
		{
			base[tableStatusApprovals.WOBJ_ISSUE_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_DOC_REF_CNTNull()
		{
			return IsNull(tableStatusApprovals.WOBJ_DOC_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_DOC_REF_CNTNull()
		{
			base[tableStatusApprovals.WOBJ_DOC_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_RISK_REF_CNTNull()
		{
			return IsNull(tableStatusApprovals.WOBJ_RISK_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_RISK_REF_CNTNull()
		{
			base[tableStatusApprovals.WOBJ_RISK_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_OTHER_REF_CNTNull()
		{
			return IsNull(tableStatusApprovals.WOBJ_OTHER_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_OTHER_REF_CNTNull()
		{
			base[tableStatusApprovals.WOBJ_OTHER_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_SUBMIT_DATENull()
		{
			return IsNull(tableStatusApprovals.ASSN_TRANS_SUBMIT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_SUBMIT_DATENull()
		{
			base[tableStatusApprovals.ASSN_TRANS_SUBMIT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_UPDATE_DATENull()
		{
			return IsNull(tableStatusApprovals.ASSN_TRANS_UPDATE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_UPDATE_DATENull()
		{
			base[tableStatusApprovals.ASSN_TRANS_UPDATE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableStatusApprovals.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableStatusApprovals.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ERROR_STATUSNull()
		{
			return IsNull(tableStatusApprovals.ASSN_ERROR_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ERROR_STATUSNull()
		{
			base[tableStatusApprovals.ASSN_ERROR_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ERROR_TOOLTIPNull()
		{
			return IsNull(tableStatusApprovals.ASSN_ERROR_TOOLTIPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ERROR_TOOLTIPNull()
		{
			base[tableStatusApprovals.ASSN_ERROR_TOOLTIPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CHANGE_DATANull()
		{
			return IsNull(tableStatusApprovals.ASSN_CHANGE_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CHANGE_DATANull()
		{
			base[tableStatusApprovals.ASSN_CHANGE_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CHANGE_DATANull()
		{
			return IsNull(tableStatusApprovals.TASK_CHANGE_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CHANGE_DATANull()
		{
			base[tableStatusApprovals.TASK_CHANGE_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_COMMENTNull()
		{
			return IsNull(tableStatusApprovals.ASSN_TRANS_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_COMMENTNull()
		{
			base[tableStatusApprovals.ASSN_TRANS_COMMENTColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class StatusApprovalsRowChangeEvent : EventArgs
	{
		private StatusApprovalsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusApprovalsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusApprovalsRowChangeEvent(StatusApprovalsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private StatusApprovalsDataTable tableStatusApprovals;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusApprovalsDataTable StatusApprovals => tableStatusApprovals;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(StatusApprovals, "TASK_CHANGE_DATA", "CREATED_DATE", "ASSN_TRANS_UPDATE_DATE", "TASK_IS_SUMMARY", "RES_NAME_DELEGATEE", "WOBJ_OTHER_REF_CNT", "ASSN_REM_WORK", "WOBJ_RISK_REF_CNT", "RES_NAME_SUBMITTER", "RES_NAME_MANAGER", "ASSN_TRANS_UID", "ASSN_ERROR_STATUS", "ASSN_WORK", "RES_UID_OWNER", "TASK_NAME", "ASSN_CHANGE_DATA", "MOD_DATE", "RES_TYPE", "RES_NAME", "ASSN_TRANS_COMMENT", "ASSN_START_DATE", "ASSN_ERROR_TOOLTIP", "TASK_PARENT_UID", "ASSN_FINISH_DATE", "WASSN_IS_NEW_ASSN", "RES_UID", "WASSN_REMOVED_BY_RES", "PROJ_NAME", "IS_ASSN", "ASSN_UID", "RES_NAME_OWNER", "WOBJ_ISSUE_REF_CNT", "TASK_UID", "ASSN_TRANS_SUBMIT_DATE", "ASSN_ACT_WORK", "ASSN_PCT_WORK_COMPLETE", "TASK_ID", "WOBJ_DOC_REF_CNT", "ASSN_TRANS_ACTION_ENUM", "ASSN_TEAM_STATUS_PENDING", "IS_PUBLISHED", "WASSN_NOTE_STATUS", "ASSN_TRANS_TYPE_ENUM", "PROJ_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusApprovalDataSet()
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
	protected StatusApprovalDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["StatusApprovals"] != null)
			{
				base.Tables.Add(new StatusApprovalsDataTable(dataSet.Tables["StatusApprovals"]));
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
		StatusApprovalDataSet statusApprovalDataSet = (StatusApprovalDataSet)base.Clone();
		statusApprovalDataSet.InitVars();
		statusApprovalDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return statusApprovalDataSet;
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
			if (dataSet.Tables["StatusApprovals"] != null)
			{
				base.Tables.Add(new StatusApprovalsDataTable(dataSet.Tables["StatusApprovals"]));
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
		tableStatusApprovals = (StatusApprovalsDataTable)base.Tables["StatusApprovals"];
		if (initTable && tableStatusApprovals != null)
		{
			tableStatusApprovals.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "StatusApprovalDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/StatusApprovalDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableStatusApprovals = new StatusApprovalsDataTable();
		base.Tables.Add(tableStatusApprovals);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeStatusApprovals()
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
		StatusApprovalDataSet statusApprovalDataSet = new StatusApprovalDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = statusApprovalDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = statusApprovalDataSet.GetSchemaSerializable();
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
