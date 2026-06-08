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
[XmlRoot("EngagementDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class EngagementDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EngagementsRowChangeEventHandler(object sender, EngagementsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EngagementSegmentsRowChangeEventHandler(object sender, EngagementSegmentsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EngagementCommentsRowChangeEventHandler(object sender, EngagementCommentsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class EngagementsDataTable : DataTable, IEnumerable
	{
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

		private DataColumn columnSTART_DATE;

		private DataColumn columnFINISH_DATE;

		private DataColumn columnMAX_UNITS;

		private DataColumn columnWORK;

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

		private DataColumn columnEGMT_DRAFT_CUSTOM_CONTOUR;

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
		public DataColumn START_DATEColumn => columnSTART_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FINISH_DATEColumn => columnFINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MAX_UNITSColumn => columnMAX_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKColumn => columnWORK;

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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EGMT_DRAFT_CUSTOM_CONTOURColumn => columnEGMT_DRAFT_CUSTOM_CONTOUR;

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
		public EngagementsRow AddEngagementsRow(Guid EGMT_UID, string EGMT_NAME, Guid PROJ_UID, string PROJ_NAME, Guid RES_UID, string RES_NAME, Guid LAST_MODIFIED_BY_RES_UID, string LAST_MODIFIED_BY_RES_NAME, Guid SUBMITTER_RES_UID, string SUBMITTER_RES_NAME, Guid REVIEWER_RES_UID, string REVIEWER_RES_NAME, DateTime CREATED_DATE, DateTime SUBMITTED_DATE, DateTime REVIEWED_DATE, DateTime LAST_MODIFIED_DATE, DateTime START_DATE, DateTime FINISH_DATE, decimal MAX_UNITS, decimal WORK, DateTime DRAFT_START_DATE, DateTime DRAFT_FINISH_DATE, decimal DRAFT_MAX_UNITS, decimal DRAFT_WORK, DateTime PROPOSED_START_DATE, DateTime PROPOSED_FINISH_DATE, decimal PROPOSED_MAX_UNITS, decimal PROPOSED_WORK, DateTime COMMITTED_START_DATE, DateTime COMMITTED_FINISH_DATE, decimal COMMITTED_MAX_UNITS, decimal COMMITTED_WORK, byte STATUS, int DRAFT_REV_COUNTER, int PROPOSED_REV_COUNTER, int COMMITTED_REV_COUNTER, bool EGMT_PROPOSED_CUSTOM_CONTOUR, bool EGMT_COMMITTED_CUSTOM_CONTOUR, bool EGMT_DRAFT_CUSTOM_CONTOUR)
		{
			EngagementsRow engagementsRow = (EngagementsRow)NewRow();
			object[] itemArray = new object[39]
			{
				EGMT_UID, EGMT_NAME, PROJ_UID, PROJ_NAME, RES_UID, RES_NAME, LAST_MODIFIED_BY_RES_UID, LAST_MODIFIED_BY_RES_NAME, SUBMITTER_RES_UID, SUBMITTER_RES_NAME,
				REVIEWER_RES_UID, REVIEWER_RES_NAME, CREATED_DATE, SUBMITTED_DATE, REVIEWED_DATE, LAST_MODIFIED_DATE, START_DATE, FINISH_DATE, MAX_UNITS, WORK,
				DRAFT_START_DATE, DRAFT_FINISH_DATE, DRAFT_MAX_UNITS, DRAFT_WORK, PROPOSED_START_DATE, PROPOSED_FINISH_DATE, PROPOSED_MAX_UNITS, PROPOSED_WORK, COMMITTED_START_DATE, COMMITTED_FINISH_DATE,
				COMMITTED_MAX_UNITS, COMMITTED_WORK, STATUS, DRAFT_REV_COUNTER, PROPOSED_REV_COUNTER, COMMITTED_REV_COUNTER, EGMT_PROPOSED_CUSTOM_CONTOUR, EGMT_COMMITTED_CUSTOM_CONTOUR, EGMT_DRAFT_CUSTOM_CONTOUR
			};
			engagementsRow.ItemArray = itemArray;
			base.Rows.Add(engagementsRow);
			return engagementsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsRow FindByEGMT_UID(Guid EGMT_UID)
		{
			return (EngagementsRow)base.Rows.Find(new object[1] { EGMT_UID });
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
			columnSTART_DATE = base.Columns["START_DATE"];
			columnFINISH_DATE = base.Columns["FINISH_DATE"];
			columnMAX_UNITS = base.Columns["MAX_UNITS"];
			columnWORK = base.Columns["WORK"];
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
			columnEGMT_DRAFT_CUSTOM_CONTOUR = base.Columns["EGMT_DRAFT_CUSTOM_CONTOUR"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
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
			columnSTART_DATE = new DataColumn("START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSTART_DATE);
			columnFINISH_DATE = new DataColumn("FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnFINISH_DATE);
			columnMAX_UNITS = new DataColumn("MAX_UNITS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMAX_UNITS);
			columnWORK = new DataColumn("WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWORK);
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
			columnEGMT_DRAFT_CUSTOM_CONTOUR = new DataColumn("EGMT_DRAFT_CUSTOM_CONTOUR", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnEGMT_DRAFT_CUSTOM_CONTOUR);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnEGMT_UID }, isPrimaryKey: true));
			columnEGMT_UID.AllowDBNull = false;
			columnEGMT_UID.ReadOnly = true;
			columnEGMT_UID.Unique = true;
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
			columnSTART_DATE.ReadOnly = true;
			columnFINISH_DATE.ReadOnly = true;
			columnMAX_UNITS.ReadOnly = true;
			columnWORK.ReadOnly = true;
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
			columnSTATUS.AllowDBNull = false;
			columnDRAFT_REV_COUNTER.AllowDBNull = false;
			columnDRAFT_REV_COUNTER.ReadOnly = true;
			columnDRAFT_REV_COUNTER.DefaultValue = 0;
			columnPROPOSED_REV_COUNTER.AllowDBNull = false;
			columnPROPOSED_REV_COUNTER.ReadOnly = true;
			columnPROPOSED_REV_COUNTER.DefaultValue = 0;
			columnCOMMITTED_REV_COUNTER.AllowDBNull = false;
			columnCOMMITTED_REV_COUNTER.ReadOnly = true;
			columnCOMMITTED_REV_COUNTER.DefaultValue = 0;
			columnEGMT_PROPOSED_CUSTOM_CONTOUR.DefaultValue = false;
			columnEGMT_COMMITTED_CUSTOM_CONTOUR.DefaultValue = false;
			columnEGMT_DRAFT_CUSTOM_CONTOUR.DefaultValue = false;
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
			EngagementDataSet engagementDataSet = new EngagementDataSet();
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
			xmlSchemaAttribute.FixedValue = engagementDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EngagementsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = engagementDataSet.GetSchemaSerializable();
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
	public class EngagementSegmentsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnEGMT_UID;

		private DataColumn columnSEGMENT_TYPE;

		private DataColumn columnSEGMENT_START_DATE;

		private DataColumn columnSEGMENT_FINISH_DATE;

		private DataColumn columnSEGMENT_MAX_UNITS;

		private DataColumn columnSEGMENT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EGMT_UIDColumn => columnEGMT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SEGMENT_TYPEColumn => columnSEGMENT_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SEGMENT_START_DATEColumn => columnSEGMENT_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SEGMENT_FINISH_DATEColumn => columnSEGMENT_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SEGMENT_MAX_UNITSColumn => columnSEGMENT_MAX_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SEGMENT_WORKColumn => columnSEGMENT_WORK;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementSegmentsRow this[int index] => (EngagementSegmentsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementSegmentsRowChangeEventHandler EngagementSegmentsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementSegmentsRowChangeEventHandler EngagementSegmentsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementSegmentsRowChangeEventHandler EngagementSegmentsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementSegmentsRowChangeEventHandler EngagementSegmentsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementSegmentsDataTable()
		{
			base.TableName = "EngagementSegments";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EngagementSegmentsDataTable(DataTable table)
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
		protected EngagementSegmentsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEngagementSegmentsRow(EngagementSegmentsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementSegmentsRow AddEngagementSegmentsRow(EngagementsRow parentEngagementsRowByFK_Engagements_EngagementSegments, byte SEGMENT_TYPE, DateTime SEGMENT_START_DATE, DateTime SEGMENT_FINISH_DATE, decimal SEGMENT_MAX_UNITS, decimal SEGMENT_WORK)
		{
			EngagementSegmentsRow engagementSegmentsRow = (EngagementSegmentsRow)NewRow();
			object[] array = new object[6] { null, SEGMENT_TYPE, SEGMENT_START_DATE, SEGMENT_FINISH_DATE, SEGMENT_MAX_UNITS, SEGMENT_WORK };
			if (parentEngagementsRowByFK_Engagements_EngagementSegments != null)
			{
				array[0] = parentEngagementsRowByFK_Engagements_EngagementSegments[0];
			}
			engagementSegmentsRow.ItemArray = array;
			base.Rows.Add(engagementSegmentsRow);
			return engagementSegmentsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementSegmentsRow FindByEGMT_UIDSEGMENT_TYPESEGMENT_START_DATE(Guid EGMT_UID, byte SEGMENT_TYPE, DateTime SEGMENT_START_DATE)
		{
			return (EngagementSegmentsRow)base.Rows.Find(new object[3] { EGMT_UID, SEGMENT_TYPE, SEGMENT_START_DATE });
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
			EngagementSegmentsDataTable engagementSegmentsDataTable = (EngagementSegmentsDataTable)base.Clone();
			engagementSegmentsDataTable.InitVars();
			return engagementSegmentsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EngagementSegmentsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnEGMT_UID = base.Columns["EGMT_UID"];
			columnSEGMENT_TYPE = base.Columns["SEGMENT_TYPE"];
			columnSEGMENT_START_DATE = base.Columns["SEGMENT_START_DATE"];
			columnSEGMENT_FINISH_DATE = base.Columns["SEGMENT_FINISH_DATE"];
			columnSEGMENT_MAX_UNITS = base.Columns["SEGMENT_MAX_UNITS"];
			columnSEGMENT_WORK = base.Columns["SEGMENT_WORK"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnEGMT_UID = new DataColumn("EGMT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEGMT_UID);
			columnSEGMENT_TYPE = new DataColumn("SEGMENT_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnSEGMENT_TYPE);
			columnSEGMENT_START_DATE = new DataColumn("SEGMENT_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSEGMENT_START_DATE);
			columnSEGMENT_FINISH_DATE = new DataColumn("SEGMENT_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSEGMENT_FINISH_DATE);
			columnSEGMENT_MAX_UNITS = new DataColumn("SEGMENT_MAX_UNITS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSEGMENT_MAX_UNITS);
			columnSEGMENT_WORK = new DataColumn("SEGMENT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSEGMENT_WORK);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[3] { columnEGMT_UID, columnSEGMENT_TYPE, columnSEGMENT_START_DATE }, isPrimaryKey: true));
			columnEGMT_UID.AllowDBNull = false;
			columnEGMT_UID.ReadOnly = true;
			columnSEGMENT_TYPE.AllowDBNull = false;
			columnSEGMENT_TYPE.ReadOnly = true;
			columnSEGMENT_START_DATE.AllowDBNull = false;
			columnSEGMENT_FINISH_DATE.AllowDBNull = false;
			columnSEGMENT_MAX_UNITS.AllowDBNull = false;
			columnSEGMENT_WORK.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementSegmentsRow NewEngagementSegmentsRow()
		{
			return (EngagementSegmentsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EngagementSegmentsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EngagementSegmentsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EngagementSegmentsRowChanged != null)
			{
				this.EngagementSegmentsRowChanged(this, new EngagementSegmentsRowChangeEvent((EngagementSegmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EngagementSegmentsRowChanging != null)
			{
				this.EngagementSegmentsRowChanging(this, new EngagementSegmentsRowChangeEvent((EngagementSegmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EngagementSegmentsRowDeleted != null)
			{
				this.EngagementSegmentsRowDeleted(this, new EngagementSegmentsRowChangeEvent((EngagementSegmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EngagementSegmentsRowDeleting != null)
			{
				this.EngagementSegmentsRowDeleting(this, new EngagementSegmentsRowChangeEvent((EngagementSegmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEngagementSegmentsRow(EngagementSegmentsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			EngagementDataSet engagementDataSet = new EngagementDataSet();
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
			xmlSchemaAttribute.FixedValue = engagementDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EngagementSegmentsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = engagementDataSet.GetSchemaSerializable();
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
	public class EngagementCommentsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnEGMT_UID;

		private DataColumn columnCOMMENT_UID;

		private DataColumn columnCOMMENT_MESSAGE;

		private DataColumn columnCOMMENT_CREATED_DATE;

		private DataColumn columnCOMMENT_AUTHOR_RES_UID;

		private DataColumn columnCOMMENT_AUTHOR_RES_NAME;

		private DataColumn columnCOMMENT_AUTHOR_WRES_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EGMT_UIDColumn => columnEGMT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMENT_UIDColumn => columnCOMMENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMENT_MESSAGEColumn => columnCOMMENT_MESSAGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMENT_CREATED_DATEColumn => columnCOMMENT_CREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMENT_AUTHOR_RES_UIDColumn => columnCOMMENT_AUTHOR_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMENT_AUTHOR_RES_NAMEColumn => columnCOMMENT_AUTHOR_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn COMMENT_AUTHOR_WRES_EMAILColumn => columnCOMMENT_AUTHOR_WRES_EMAIL;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementCommentsRow this[int index] => (EngagementCommentsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementCommentsRowChangeEventHandler EngagementCommentsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementCommentsRowChangeEventHandler EngagementCommentsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementCommentsRowChangeEventHandler EngagementCommentsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EngagementCommentsRowChangeEventHandler EngagementCommentsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementCommentsDataTable()
		{
			base.TableName = "EngagementComments";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EngagementCommentsDataTable(DataTable table)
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
		protected EngagementCommentsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEngagementCommentsRow(EngagementCommentsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementCommentsRow AddEngagementCommentsRow(EngagementsRow parentEngagementsRowByFK_Engagements_EngagementComments, Guid COMMENT_UID, string COMMENT_MESSAGE, DateTime COMMENT_CREATED_DATE, Guid COMMENT_AUTHOR_RES_UID, string COMMENT_AUTHOR_RES_NAME, string COMMENT_AUTHOR_WRES_EMAIL)
		{
			EngagementCommentsRow engagementCommentsRow = (EngagementCommentsRow)NewRow();
			object[] array = new object[7] { null, COMMENT_UID, COMMENT_MESSAGE, COMMENT_CREATED_DATE, COMMENT_AUTHOR_RES_UID, COMMENT_AUTHOR_RES_NAME, COMMENT_AUTHOR_WRES_EMAIL };
			if (parentEngagementsRowByFK_Engagements_EngagementComments != null)
			{
				array[0] = parentEngagementsRowByFK_Engagements_EngagementComments[0];
			}
			engagementCommentsRow.ItemArray = array;
			base.Rows.Add(engagementCommentsRow);
			return engagementCommentsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementCommentsRow FindByCOMMENT_UID(Guid COMMENT_UID)
		{
			return (EngagementCommentsRow)base.Rows.Find(new object[1] { COMMENT_UID });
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
			EngagementCommentsDataTable engagementCommentsDataTable = (EngagementCommentsDataTable)base.Clone();
			engagementCommentsDataTable.InitVars();
			return engagementCommentsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EngagementCommentsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnEGMT_UID = base.Columns["EGMT_UID"];
			columnCOMMENT_UID = base.Columns["COMMENT_UID"];
			columnCOMMENT_MESSAGE = base.Columns["COMMENT_MESSAGE"];
			columnCOMMENT_CREATED_DATE = base.Columns["COMMENT_CREATED_DATE"];
			columnCOMMENT_AUTHOR_RES_UID = base.Columns["COMMENT_AUTHOR_RES_UID"];
			columnCOMMENT_AUTHOR_RES_NAME = base.Columns["COMMENT_AUTHOR_RES_NAME"];
			columnCOMMENT_AUTHOR_WRES_EMAIL = base.Columns["COMMENT_AUTHOR_WRES_EMAIL"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnEGMT_UID = new DataColumn("EGMT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEGMT_UID);
			columnCOMMENT_UID = new DataColumn("COMMENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCOMMENT_UID);
			columnCOMMENT_MESSAGE = new DataColumn("COMMENT_MESSAGE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCOMMENT_MESSAGE);
			columnCOMMENT_CREATED_DATE = new DataColumn("COMMENT_CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCOMMENT_CREATED_DATE);
			columnCOMMENT_AUTHOR_RES_UID = new DataColumn("COMMENT_AUTHOR_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCOMMENT_AUTHOR_RES_UID);
			columnCOMMENT_AUTHOR_RES_NAME = new DataColumn("COMMENT_AUTHOR_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCOMMENT_AUTHOR_RES_NAME);
			columnCOMMENT_AUTHOR_WRES_EMAIL = new DataColumn("COMMENT_AUTHOR_WRES_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCOMMENT_AUTHOR_WRES_EMAIL);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnCOMMENT_UID }, isPrimaryKey: true));
			columnEGMT_UID.AllowDBNull = false;
			columnEGMT_UID.ReadOnly = true;
			columnCOMMENT_UID.AllowDBNull = false;
			columnCOMMENT_UID.ReadOnly = true;
			columnCOMMENT_UID.Unique = true;
			columnCOMMENT_MESSAGE.AllowDBNull = false;
			columnCOMMENT_MESSAGE.ReadOnly = true;
			columnCOMMENT_CREATED_DATE.ReadOnly = true;
			columnCOMMENT_AUTHOR_RES_UID.ReadOnly = true;
			columnCOMMENT_AUTHOR_RES_NAME.ReadOnly = true;
			columnCOMMENT_AUTHOR_WRES_EMAIL.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementCommentsRow NewEngagementCommentsRow()
		{
			return (EngagementCommentsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EngagementCommentsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EngagementCommentsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EngagementCommentsRowChanged != null)
			{
				this.EngagementCommentsRowChanged(this, new EngagementCommentsRowChangeEvent((EngagementCommentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EngagementCommentsRowChanging != null)
			{
				this.EngagementCommentsRowChanging(this, new EngagementCommentsRowChangeEvent((EngagementCommentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EngagementCommentsRowDeleted != null)
			{
				this.EngagementCommentsRowDeleted(this, new EngagementCommentsRowChangeEvent((EngagementCommentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EngagementCommentsRowDeleting != null)
			{
				this.EngagementCommentsRowDeleting(this, new EngagementCommentsRowChangeEvent((EngagementCommentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEngagementCommentsRow(EngagementCommentsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			EngagementDataSet engagementDataSet = new EngagementDataSet();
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
			xmlSchemaAttribute.FixedValue = engagementDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EngagementCommentsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = engagementDataSet.GetSchemaSerializable();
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

	public class EngagementsRow : DataRow
	{
		private EngagementsDataTable tableEngagements;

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
		public DateTime START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'START_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagements.FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FINISH_DATE' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal MAX_UNITS
		{
			get
			{
				try
				{
					return (decimal)base[tableEngagements.MAX_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MAX_UNITS' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.MAX_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableEngagements.WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORK' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.WORKColumn] = value;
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
				return (byte)base[tableEngagements.STATUSColumn];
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
				return (int)base[tableEngagements.DRAFT_REV_COUNTERColumn];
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
				return (int)base[tableEngagements.PROPOSED_REV_COUNTERColumn];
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
				return (int)base[tableEngagements.COMMITTED_REV_COUNTERColumn];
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
		public bool EGMT_DRAFT_CUSTOM_CONTOUR
		{
			get
			{
				try
				{
					return (bool)base[tableEngagements.EGMT_DRAFT_CUSTOM_CONTOURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EGMT_DRAFT_CUSTOM_CONTOUR' in table 'Engagements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagements.EGMT_DRAFT_CUSTOM_CONTOURColumn] = value;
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
		public bool IsSTART_DATENull()
		{
			return IsNull(tableEngagements.START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTART_DATENull()
		{
			base[tableEngagements.START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFINISH_DATENull()
		{
			return IsNull(tableEngagements.FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFINISH_DATENull()
		{
			base[tableEngagements.FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMAX_UNITSNull()
		{
			return IsNull(tableEngagements.MAX_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMAX_UNITSNull()
		{
			base[tableEngagements.MAX_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKNull()
		{
			return IsNull(tableEngagements.WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKNull()
		{
			base[tableEngagements.WORKColumn] = Convert.DBNull;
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEGMT_DRAFT_CUSTOM_CONTOURNull()
		{
			return IsNull(tableEngagements.EGMT_DRAFT_CUSTOM_CONTOURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEGMT_DRAFT_CUSTOM_CONTOURNull()
		{
			base[tableEngagements.EGMT_DRAFT_CUSTOM_CONTOURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementCommentsRow[] GetEngagementCommentsRows()
		{
			if (base.Table.ChildRelations["FK_Engagements_EngagementComments"] == null)
			{
				return new EngagementCommentsRow[0];
			}
			return (EngagementCommentsRow[])GetChildRows(base.Table.ChildRelations["FK_Engagements_EngagementComments"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementSegmentsRow[] GetEngagementSegmentsRows()
		{
			if (base.Table.ChildRelations["FK_Engagements_EngagementSegments"] == null)
			{
				return new EngagementSegmentsRow[0];
			}
			return (EngagementSegmentsRow[])GetChildRows(base.Table.ChildRelations["FK_Engagements_EngagementSegments"]);
		}
	}

	public class EngagementSegmentsRow : DataRow
	{
		private EngagementSegmentsDataTable tableEngagementSegments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EGMT_UID
		{
			get
			{
				return (Guid)base[tableEngagementSegments.EGMT_UIDColumn];
			}
			set
			{
				base[tableEngagementSegments.EGMT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte SEGMENT_TYPE
		{
			get
			{
				return (byte)base[tableEngagementSegments.SEGMENT_TYPEColumn];
			}
			set
			{
				base[tableEngagementSegments.SEGMENT_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SEGMENT_START_DATE
		{
			get
			{
				return (DateTime)base[tableEngagementSegments.SEGMENT_START_DATEColumn];
			}
			set
			{
				base[tableEngagementSegments.SEGMENT_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SEGMENT_FINISH_DATE
		{
			get
			{
				return (DateTime)base[tableEngagementSegments.SEGMENT_FINISH_DATEColumn];
			}
			set
			{
				base[tableEngagementSegments.SEGMENT_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal SEGMENT_MAX_UNITS
		{
			get
			{
				return (decimal)base[tableEngagementSegments.SEGMENT_MAX_UNITSColumn];
			}
			set
			{
				base[tableEngagementSegments.SEGMENT_MAX_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal SEGMENT_WORK
		{
			get
			{
				return (decimal)base[tableEngagementSegments.SEGMENT_WORKColumn];
			}
			set
			{
				base[tableEngagementSegments.SEGMENT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsRow EngagementsRow
		{
			get
			{
				return (EngagementsRow)GetParentRow(base.Table.ParentRelations["FK_Engagements_EngagementSegments"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Engagements_EngagementSegments"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EngagementSegmentsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEngagementSegments = (EngagementSegmentsDataTable)base.Table;
		}
	}

	public class EngagementCommentsRow : DataRow
	{
		private EngagementCommentsDataTable tableEngagementComments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EGMT_UID
		{
			get
			{
				return (Guid)base[tableEngagementComments.EGMT_UIDColumn];
			}
			set
			{
				base[tableEngagementComments.EGMT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid COMMENT_UID
		{
			get
			{
				return (Guid)base[tableEngagementComments.COMMENT_UIDColumn];
			}
			set
			{
				base[tableEngagementComments.COMMENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string COMMENT_MESSAGE
		{
			get
			{
				return (string)base[tableEngagementComments.COMMENT_MESSAGEColumn];
			}
			set
			{
				base[tableEngagementComments.COMMENT_MESSAGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime COMMENT_CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableEngagementComments.COMMENT_CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMENT_CREATED_DATE' in table 'EngagementComments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagementComments.COMMENT_CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid COMMENT_AUTHOR_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableEngagementComments.COMMENT_AUTHOR_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMENT_AUTHOR_RES_UID' in table 'EngagementComments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagementComments.COMMENT_AUTHOR_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string COMMENT_AUTHOR_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEngagementComments.COMMENT_AUTHOR_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMENT_AUTHOR_RES_NAME' in table 'EngagementComments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagementComments.COMMENT_AUTHOR_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string COMMENT_AUTHOR_WRES_EMAIL
		{
			get
			{
				try
				{
					return (string)base[tableEngagementComments.COMMENT_AUTHOR_WRES_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'COMMENT_AUTHOR_WRES_EMAIL' in table 'EngagementComments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEngagementComments.COMMENT_AUTHOR_WRES_EMAILColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementsRow EngagementsRow
		{
			get
			{
				return (EngagementsRow)GetParentRow(base.Table.ParentRelations["FK_Engagements_EngagementComments"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Engagements_EngagementComments"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EngagementCommentsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEngagementComments = (EngagementCommentsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMENT_CREATED_DATENull()
		{
			return IsNull(tableEngagementComments.COMMENT_CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMENT_CREATED_DATENull()
		{
			base[tableEngagementComments.COMMENT_CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMENT_AUTHOR_RES_UIDNull()
		{
			return IsNull(tableEngagementComments.COMMENT_AUTHOR_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMENT_AUTHOR_RES_UIDNull()
		{
			base[tableEngagementComments.COMMENT_AUTHOR_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMENT_AUTHOR_RES_NAMENull()
		{
			return IsNull(tableEngagementComments.COMMENT_AUTHOR_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMENT_AUTHOR_RES_NAMENull()
		{
			base[tableEngagementComments.COMMENT_AUTHOR_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCOMMENT_AUTHOR_WRES_EMAILNull()
		{
			return IsNull(tableEngagementComments.COMMENT_AUTHOR_WRES_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCOMMENT_AUTHOR_WRES_EMAILNull()
		{
			base[tableEngagementComments.COMMENT_AUTHOR_WRES_EMAILColumn] = Convert.DBNull;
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
	public class EngagementSegmentsRowChangeEvent : EventArgs
	{
		private EngagementSegmentsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementSegmentsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementSegmentsRowChangeEvent(EngagementSegmentsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EngagementCommentsRowChangeEvent : EventArgs
	{
		private EngagementCommentsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementCommentsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EngagementCommentsRowChangeEvent(EngagementCommentsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private EngagementsDataTable tableEngagements;

	private EngagementSegmentsDataTable tableEngagementSegments;

	private EngagementCommentsDataTable tableEngagementComments;

	private DataRelation relationFK_Engagements_EngagementSegments;

	private DataRelation relationFK_Engagements_EngagementComments;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EngagementsDataTable Engagements => tableEngagements;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EngagementSegmentsDataTable EngagementSegments => tableEngagementSegments;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EngagementCommentsDataTable EngagementComments => tableEngagementComments;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EngagementComments, "COMMENT_AUTHOR_WRES_EMAIL", "COMMENT_AUTHOR_RES_UID", "COMMENT_MESSAGE", "COMMENT_AUTHOR_RES_NAME", "COMMENT_CREATED_DATE", "EGMT_UID", "COMMENT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EngagementSegments, "SEGMENT_TYPE", "SEGMENT_WORK", "SEGMENT_FINISH_DATE", "SEGMENT_START_DATE", "EGMT_UID", "SEGMENT_MAX_UNITS");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Engagements, "CREATED_DATE", "LAST_MODIFIED_BY_RES_UID", "EGMT_PROPOSED_CUSTOM_CONTOUR", "PROPOSED_REV_COUNTER", "STATUS", "EGMT_COMMITTED_CUSTOM_CONTOUR", "PROPOSED_START_DATE", "COMMITTED_FINISH_DATE", "WORK", "EGMT_NAME", "PROPOSED_MAX_UNITS", "SUBMITTED_DATE", "MAX_UNITS", "FINISH_DATE", "RES_NAME", "DRAFT_FINISH_DATE", "REVIEWED_DATE", "RES_UID", "EGMT_DRAFT_CUSTOM_CONTOUR", "PROJ_NAME", "COMMITTED_START_DATE", "REVIEWER_RES_UID", "COMMITTED_WORK", "PROPOSED_FINISH_DATE", "COMMITTED_REV_COUNTER", "DRAFT_REV_COUNTER", "SUBMITTER_RES_UID", "DRAFT_MAX_UNITS", "LAST_MODIFIED_BY_RES_NAME", "DRAFT_START_DATE", "REVIEWER_RES_NAME", "DRAFT_WORK", "START_DATE", "PROPOSED_WORK", "SUBMITTER_RES_NAME", "PROJ_UID", "EGMT_UID", "LAST_MODIFIED_DATE", "COMMITTED_MAX_UNITS");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EngagementDataSet()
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
	protected EngagementDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Engagements"] != null)
			{
				base.Tables.Add(new EngagementsDataTable(dataSet.Tables["Engagements"]));
			}
			if (dataSet.Tables["EngagementSegments"] != null)
			{
				base.Tables.Add(new EngagementSegmentsDataTable(dataSet.Tables["EngagementSegments"]));
			}
			if (dataSet.Tables["EngagementComments"] != null)
			{
				base.Tables.Add(new EngagementCommentsDataTable(dataSet.Tables["EngagementComments"]));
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
		EngagementDataSet engagementDataSet = (EngagementDataSet)base.Clone();
		engagementDataSet.InitVars();
		engagementDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return engagementDataSet;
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
			if (dataSet.Tables["Engagements"] != null)
			{
				base.Tables.Add(new EngagementsDataTable(dataSet.Tables["Engagements"]));
			}
			if (dataSet.Tables["EngagementSegments"] != null)
			{
				base.Tables.Add(new EngagementSegmentsDataTable(dataSet.Tables["EngagementSegments"]));
			}
			if (dataSet.Tables["EngagementComments"] != null)
			{
				base.Tables.Add(new EngagementCommentsDataTable(dataSet.Tables["EngagementComments"]));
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
		tableEngagements = (EngagementsDataTable)base.Tables["Engagements"];
		if (initTable && tableEngagements != null)
		{
			tableEngagements.InitVars();
		}
		tableEngagementSegments = (EngagementSegmentsDataTable)base.Tables["EngagementSegments"];
		if (initTable && tableEngagementSegments != null)
		{
			tableEngagementSegments.InitVars();
		}
		tableEngagementComments = (EngagementCommentsDataTable)base.Tables["EngagementComments"];
		if (initTable && tableEngagementComments != null)
		{
			tableEngagementComments.InitVars();
		}
		relationFK_Engagements_EngagementSegments = Relations["FK_Engagements_EngagementSegments"];
		relationFK_Engagements_EngagementComments = Relations["FK_Engagements_EngagementComments"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "EngagementDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/EngagementDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableEngagements = new EngagementsDataTable();
		base.Tables.Add(tableEngagements);
		tableEngagementSegments = new EngagementSegmentsDataTable();
		base.Tables.Add(tableEngagementSegments);
		tableEngagementComments = new EngagementCommentsDataTable();
		base.Tables.Add(tableEngagementComments);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_Engagements_EngagementSegments", new DataColumn[1] { tableEngagements.EGMT_UIDColumn }, new DataColumn[1] { tableEngagementSegments.EGMT_UIDColumn });
		tableEngagementSegments.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Engagements_EngagementComments", new DataColumn[1] { tableEngagements.EGMT_UIDColumn }, new DataColumn[1] { tableEngagementComments.EGMT_UIDColumn });
		tableEngagementComments.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationFK_Engagements_EngagementSegments = new DataRelation("FK_Engagements_EngagementSegments", new DataColumn[1] { tableEngagements.EGMT_UIDColumn }, new DataColumn[1] { tableEngagementSegments.EGMT_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Engagements_EngagementSegments);
		relationFK_Engagements_EngagementComments = new DataRelation("FK_Engagements_EngagementComments", new DataColumn[1] { tableEngagements.EGMT_UIDColumn }, new DataColumn[1] { tableEngagementComments.EGMT_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Engagements_EngagementComments);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEngagements()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEngagementSegments()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEngagementComments()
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
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = engagementDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = engagementDataSet.GetSchemaSerializable();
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
