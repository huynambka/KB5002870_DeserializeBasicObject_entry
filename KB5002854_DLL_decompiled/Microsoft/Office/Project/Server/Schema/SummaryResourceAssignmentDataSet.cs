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
[XmlRoot("SummaryResourceAssignmentDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class SummaryResourceAssignmentDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SummaryResourceAssignmentRowChangeEventHandler(object sender, SummaryResourceAssignmentRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SummaryResourceAssignmentDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnASSN_NAME;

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

		private DataColumn columnASSN_RESUME_DATE;

		private DataColumn columnASSN_STOP_DATE;

		private DataColumn columnASSN_COST;

		private DataColumn columnASSN_ACT_COST;

		private DataColumn columnASSN_ACT_OVT_COST;

		private DataColumn columnASSN_REM_COST;

		private DataColumn columnASSN_REM_OVT_COST;

		private DataColumn columnASSN_OVT_COST;

		private DataColumn columnASSN_PCT_WORK_COMPLETE;

		private DataColumn columnASSN_BOOKING_TYPE;

		private DataColumn columnASSN_IS_OVERALLOCATED;

		private DataColumn columnASSN_CONTOUR_DATA;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_NAMEColumn => columnASSN_NAME;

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
		public DataColumn ASSN_RESUME_DATEColumn => columnASSN_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_STOP_DATEColumn => columnASSN_STOP_DATE;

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
		public DataColumn ASSN_PCT_WORK_COMPLETEColumn => columnASSN_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BOOKING_TYPEColumn => columnASSN_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_OVERALLOCATEDColumn => columnASSN_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_CONTOUR_DATAColumn => columnASSN_CONTOUR_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SummaryResourceAssignmentRow this[int index] => (SummaryResourceAssignmentRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SummaryResourceAssignmentRowChangeEventHandler SummaryResourceAssignmentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SummaryResourceAssignmentRowChangeEventHandler SummaryResourceAssignmentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SummaryResourceAssignmentRowChangeEventHandler SummaryResourceAssignmentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SummaryResourceAssignmentRowChangeEventHandler SummaryResourceAssignmentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SummaryResourceAssignmentDataTable()
		{
			base.TableName = "SummaryResourceAssignment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SummaryResourceAssignmentDataTable(DataTable table)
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
		protected SummaryResourceAssignmentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSummaryResourceAssignmentRow(SummaryResourceAssignmentRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SummaryResourceAssignmentRow AddSummaryResourceAssignmentRow(Guid PROJ_UID, Guid ASSN_UID, Guid RES_UID, string ASSN_NAME, DateTime ASSN_ACT_START, DateTime ASSN_ACT_FINISH, int ASSN_WORK_CONTOUR, int ASSN_DELAY, int ASSN_LEVELING_DELAY, int ASSN_COST_RATE_TABLE, double ASSN_UNITS, double ASSN_WORK, double ASSN_ACT_WORK, double ASSN_REG_WORK, double ASSN_OVT_WORK, double ASSN_REM_WORK, double ASSN_ACT_OVT_WORK, double ASSN_REM_OVT_WORK, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, DateTime ASSN_RESUME_DATE, DateTime ASSN_STOP_DATE, double ASSN_COST, double ASSN_ACT_COST, double ASSN_ACT_OVT_COST, double ASSN_REM_COST, double ASSN_REM_OVT_COST, double ASSN_OVT_COST, int ASSN_PCT_WORK_COMPLETE, short ASSN_BOOKING_TYPE, bool ASSN_IS_OVERALLOCATED, byte[] ASSN_CONTOUR_DATA, DateTime CREATED_DATE, DateTime MOD_DATE)
		{
			SummaryResourceAssignmentRow summaryResourceAssignmentRow = (SummaryResourceAssignmentRow)NewRow();
			object[] itemArray = new object[34]
			{
				PROJ_UID, ASSN_UID, RES_UID, ASSN_NAME, ASSN_ACT_START, ASSN_ACT_FINISH, ASSN_WORK_CONTOUR, ASSN_DELAY, ASSN_LEVELING_DELAY, ASSN_COST_RATE_TABLE,
				ASSN_UNITS, ASSN_WORK, ASSN_ACT_WORK, ASSN_REG_WORK, ASSN_OVT_WORK, ASSN_REM_WORK, ASSN_ACT_OVT_WORK, ASSN_REM_OVT_WORK, ASSN_START_DATE, ASSN_FINISH_DATE,
				ASSN_RESUME_DATE, ASSN_STOP_DATE, ASSN_COST, ASSN_ACT_COST, ASSN_ACT_OVT_COST, ASSN_REM_COST, ASSN_REM_OVT_COST, ASSN_OVT_COST, ASSN_PCT_WORK_COMPLETE, ASSN_BOOKING_TYPE,
				ASSN_IS_OVERALLOCATED, ASSN_CONTOUR_DATA, CREATED_DATE, MOD_DATE
			};
			summaryResourceAssignmentRow.ItemArray = itemArray;
			base.Rows.Add(summaryResourceAssignmentRow);
			return summaryResourceAssignmentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SummaryResourceAssignmentRow FindByASSN_UID(Guid ASSN_UID)
		{
			return (SummaryResourceAssignmentRow)base.Rows.Find(new object[1] { ASSN_UID });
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
			SummaryResourceAssignmentDataTable summaryResourceAssignmentDataTable = (SummaryResourceAssignmentDataTable)base.Clone();
			summaryResourceAssignmentDataTable.InitVars();
			return summaryResourceAssignmentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SummaryResourceAssignmentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnASSN_NAME = base.Columns["ASSN_NAME"];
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
			columnASSN_RESUME_DATE = base.Columns["ASSN_RESUME_DATE"];
			columnASSN_STOP_DATE = base.Columns["ASSN_STOP_DATE"];
			columnASSN_COST = base.Columns["ASSN_COST"];
			columnASSN_ACT_COST = base.Columns["ASSN_ACT_COST"];
			columnASSN_ACT_OVT_COST = base.Columns["ASSN_ACT_OVT_COST"];
			columnASSN_REM_COST = base.Columns["ASSN_REM_COST"];
			columnASSN_REM_OVT_COST = base.Columns["ASSN_REM_OVT_COST"];
			columnASSN_OVT_COST = base.Columns["ASSN_OVT_COST"];
			columnASSN_PCT_WORK_COMPLETE = base.Columns["ASSN_PCT_WORK_COMPLETE"];
			columnASSN_BOOKING_TYPE = base.Columns["ASSN_BOOKING_TYPE"];
			columnASSN_IS_OVERALLOCATED = base.Columns["ASSN_IS_OVERALLOCATED"];
			columnASSN_CONTOUR_DATA = base.Columns["ASSN_CONTOUR_DATA"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnASSN_NAME = new DataColumn("ASSN_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_NAME);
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
			columnASSN_RESUME_DATE = new DataColumn("ASSN_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESUME_DATE);
			columnASSN_STOP_DATE = new DataColumn("ASSN_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_STOP_DATE);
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
			columnASSN_PCT_WORK_COMPLETE = new DataColumn("ASSN_PCT_WORK_COMPLETE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_PCT_WORK_COMPLETE);
			columnASSN_BOOKING_TYPE = new DataColumn("ASSN_BOOKING_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_BOOKING_TYPE);
			columnASSN_IS_OVERALLOCATED = new DataColumn("ASSN_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_OVERALLOCATED);
			columnASSN_CONTOUR_DATA = new DataColumn("ASSN_CONTOUR_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnASSN_CONTOUR_DATA);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			base.Constraints.Add(new UniqueConstraint("SummaryResourceAssignmentKey", new DataColumn[1] { columnASSN_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnASSN_UID.AllowDBNull = false;
			columnASSN_UID.Unique = true;
			columnRES_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SummaryResourceAssignmentRow NewSummaryResourceAssignmentRow()
		{
			return (SummaryResourceAssignmentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SummaryResourceAssignmentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SummaryResourceAssignmentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SummaryResourceAssignmentRowChanged != null)
			{
				this.SummaryResourceAssignmentRowChanged(this, new SummaryResourceAssignmentRowChangeEvent((SummaryResourceAssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SummaryResourceAssignmentRowChanging != null)
			{
				this.SummaryResourceAssignmentRowChanging(this, new SummaryResourceAssignmentRowChangeEvent((SummaryResourceAssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SummaryResourceAssignmentRowDeleted != null)
			{
				this.SummaryResourceAssignmentRowDeleted(this, new SummaryResourceAssignmentRowChangeEvent((SummaryResourceAssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SummaryResourceAssignmentRowDeleting != null)
			{
				this.SummaryResourceAssignmentRowDeleting(this, new SummaryResourceAssignmentRowChangeEvent((SummaryResourceAssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSummaryResourceAssignmentRow(SummaryResourceAssignmentRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SummaryResourceAssignmentDataSet summaryResourceAssignmentDataSet = new SummaryResourceAssignmentDataSet();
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
			xmlSchemaAttribute.FixedValue = summaryResourceAssignmentDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SummaryResourceAssignmentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = summaryResourceAssignmentDataSet.GetSchemaSerializable();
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

	public class SummaryResourceAssignmentRow : DataRow
	{
		private SummaryResourceAssignmentDataTable tableSummaryResourceAssignment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableSummaryResourceAssignment.PROJ_UIDColumn];
			}
			set
			{
				base[tableSummaryResourceAssignment.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableSummaryResourceAssignment.ASSN_UIDColumn];
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableSummaryResourceAssignment.RES_UIDColumn];
			}
			set
			{
				base[tableSummaryResourceAssignment.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSummaryResourceAssignment.ASSN_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_NAME' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_NAMEColumn] = value;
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
					return (DateTime)base[tableSummaryResourceAssignment.ASSN_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_START' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_ACT_STARTColumn] = value;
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
					return (DateTime)base[tableSummaryResourceAssignment.ASSN_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_FINISH' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_ACT_FINISHColumn] = value;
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
					return (int)base[tableSummaryResourceAssignment.ASSN_WORK_CONTOURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK_CONTOUR' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_WORK_CONTOURColumn] = value;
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
					return (int)base[tableSummaryResourceAssignment.ASSN_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DELAY' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_DELAYColumn] = value;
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
					return (int)base[tableSummaryResourceAssignment.ASSN_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_LEVELING_DELAY' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_LEVELING_DELAYColumn] = value;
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
					return (int)base[tableSummaryResourceAssignment.ASSN_COST_RATE_TABLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_RATE_TABLE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_COST_RATE_TABLEColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UNITS' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_UNITSColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_WORKColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_WORK' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_ACT_WORKColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REG_WORK' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_REG_WORKColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_WORK' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_OVT_WORKColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_WORK' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_REM_WORKColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_WORK' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_ACT_OVT_WORKColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_WORK' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_REM_OVT_WORKColumn] = value;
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
					return (DateTime)base[tableSummaryResourceAssignment.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_START_DATEColumn] = value;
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
					return (DateTime)base[tableSummaryResourceAssignment.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_FINISH_DATEColumn] = value;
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
					return (DateTime)base[tableSummaryResourceAssignment.ASSN_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESUME_DATE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_RESUME_DATEColumn] = value;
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
					return (DateTime)base[tableSummaryResourceAssignment.ASSN_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_STOP_DATE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_STOP_DATEColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_COSTColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_COST' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_ACT_COSTColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_COST' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_ACT_OVT_COSTColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_COST' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_REM_COSTColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_COST' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_REM_OVT_COSTColumn] = value;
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
					return (double)base[tableSummaryResourceAssignment.ASSN_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_COST' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_OVT_COSTColumn] = value;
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
					return (int)base[tableSummaryResourceAssignment.ASSN_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PCT_WORK_COMPLETE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_PCT_WORK_COMPLETEColumn] = value;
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
					return (short)base[tableSummaryResourceAssignment.ASSN_BOOKING_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BOOKING_TYPE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_BOOKING_TYPEColumn] = value;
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
					return (bool)base[tableSummaryResourceAssignment.ASSN_IS_OVERALLOCATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_OVERALLOCATED' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_IS_OVERALLOCATEDColumn] = value;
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
					return (byte[])base[tableSummaryResourceAssignment.ASSN_CONTOUR_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CONTOUR_DATA' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.ASSN_CONTOUR_DATAColumn] = value;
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
					return (DateTime)base[tableSummaryResourceAssignment.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableSummaryResourceAssignment.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'SummaryResourceAssignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSummaryResourceAssignment.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SummaryResourceAssignmentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSummaryResourceAssignment = (SummaryResourceAssignmentDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_NAMENull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_NAMENull()
		{
			base[tableSummaryResourceAssignment.ASSN_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_STARTNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_STARTNull()
		{
			base[tableSummaryResourceAssignment.ASSN_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_FINISHNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_FINISHNull()
		{
			base[tableSummaryResourceAssignment.ASSN_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORK_CONTOURNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_WORK_CONTOURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORK_CONTOURNull()
		{
			base[tableSummaryResourceAssignment.ASSN_WORK_CONTOURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DELAYNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DELAYNull()
		{
			base[tableSummaryResourceAssignment.ASSN_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_LEVELING_DELAYNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_LEVELING_DELAYNull()
		{
			base[tableSummaryResourceAssignment.ASSN_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_RATE_TABLENull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_COST_RATE_TABLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_RATE_TABLENull()
		{
			base[tableSummaryResourceAssignment.ASSN_COST_RATE_TABLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UNITSNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UNITSNull()
		{
			base[tableSummaryResourceAssignment.ASSN_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tableSummaryResourceAssignment.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_WORKNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_WORKNull()
		{
			base[tableSummaryResourceAssignment.ASSN_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REG_WORKNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REG_WORKNull()
		{
			base[tableSummaryResourceAssignment.ASSN_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_WORKNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_WORKNull()
		{
			base[tableSummaryResourceAssignment.ASSN_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_WORKNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_WORKNull()
		{
			base[tableSummaryResourceAssignment.ASSN_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_WORKNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_WORKNull()
		{
			base[tableSummaryResourceAssignment.ASSN_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_WORKNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_WORKNull()
		{
			base[tableSummaryResourceAssignment.ASSN_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tableSummaryResourceAssignment.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tableSummaryResourceAssignment.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESUME_DATENull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESUME_DATENull()
		{
			base[tableSummaryResourceAssignment.ASSN_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_STOP_DATENull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_STOP_DATENull()
		{
			base[tableSummaryResourceAssignment.ASSN_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COSTNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COSTNull()
		{
			base[tableSummaryResourceAssignment.ASSN_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_COSTNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_COSTNull()
		{
			base[tableSummaryResourceAssignment.ASSN_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_COSTNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_COSTNull()
		{
			base[tableSummaryResourceAssignment.ASSN_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_COSTNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_COSTNull()
		{
			base[tableSummaryResourceAssignment.ASSN_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_COSTNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_COSTNull()
		{
			base[tableSummaryResourceAssignment.ASSN_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_COSTNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_COSTNull()
		{
			base[tableSummaryResourceAssignment.ASSN_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PCT_WORK_COMPLETENull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PCT_WORK_COMPLETENull()
		{
			base[tableSummaryResourceAssignment.ASSN_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BOOKING_TYPENull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_BOOKING_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BOOKING_TYPENull()
		{
			base[tableSummaryResourceAssignment.ASSN_BOOKING_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_OVERALLOCATEDNull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_IS_OVERALLOCATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_OVERALLOCATEDNull()
		{
			base[tableSummaryResourceAssignment.ASSN_IS_OVERALLOCATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CONTOUR_DATANull()
		{
			return IsNull(tableSummaryResourceAssignment.ASSN_CONTOUR_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CONTOUR_DATANull()
		{
			base[tableSummaryResourceAssignment.ASSN_CONTOUR_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableSummaryResourceAssignment.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableSummaryResourceAssignment.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableSummaryResourceAssignment.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableSummaryResourceAssignment.MOD_DATEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SummaryResourceAssignmentRowChangeEvent : EventArgs
	{
		private SummaryResourceAssignmentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SummaryResourceAssignmentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SummaryResourceAssignmentRowChangeEvent(SummaryResourceAssignmentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private SummaryResourceAssignmentDataTable tableSummaryResourceAssignment;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SummaryResourceAssignmentDataTable SummaryResourceAssignment => tableSummaryResourceAssignment;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SummaryResourceAssignment, "CREATED_DATE", "ASSN_ACT_FINISH", "ASSN_REM_COST", "ASSN_REM_WORK", "ASSN_OVT_COST", "ASSN_OVT_WORK", "ASSN_LEVELING_DELAY", "ASSN_RESUME_DATE", "ASSN_WORK", "ASSN_ACT_OVT_COST", "ASSN_DELAY", "ASSN_WORK_CONTOUR", "MOD_DATE", "ASSN_START_DATE", "ASSN_BOOKING_TYPE", "ASSN_STOP_DATE", "ASSN_FINISH_DATE", "ASSN_CONTOUR_DATA", "RES_UID", "ASSN_COST_RATE_TABLE", "ASSN_IS_OVERALLOCATED", "ASSN_ACT_START", "ASSN_COST", "ASSN_UID", "ASSN_NAME", "ASSN_ACT_COST", "ASSN_ACT_OVT_WORK", "ASSN_REM_OVT_COST", "ASSN_ACT_WORK", "ASSN_PCT_WORK_COMPLETE", "ASSN_REG_WORK", "ASSN_REM_OVT_WORK", "PROJ_UID", "ASSN_UNITS");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SummaryResourceAssignmentDataSet()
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
	protected SummaryResourceAssignmentDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["SummaryResourceAssignment"] != null)
			{
				base.Tables.Add(new SummaryResourceAssignmentDataTable(dataSet.Tables["SummaryResourceAssignment"]));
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
		SummaryResourceAssignmentDataSet summaryResourceAssignmentDataSet = (SummaryResourceAssignmentDataSet)base.Clone();
		summaryResourceAssignmentDataSet.InitVars();
		summaryResourceAssignmentDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return summaryResourceAssignmentDataSet;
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
			if (dataSet.Tables["SummaryResourceAssignment"] != null)
			{
				base.Tables.Add(new SummaryResourceAssignmentDataTable(dataSet.Tables["SummaryResourceAssignment"]));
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
		tableSummaryResourceAssignment = (SummaryResourceAssignmentDataTable)base.Tables["SummaryResourceAssignment"];
		if (initTable && tableSummaryResourceAssignment != null)
		{
			tableSummaryResourceAssignment.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "SummaryResourceAssignmentDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/SummaryResourceAssignmentDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSummaryResourceAssignment = new SummaryResourceAssignmentDataTable();
		base.Tables.Add(tableSummaryResourceAssignment);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSummaryResourceAssignment()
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
		SummaryResourceAssignmentDataSet summaryResourceAssignmentDataSet = new SummaryResourceAssignmentDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = summaryResourceAssignmentDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = summaryResourceAssignmentDataSet.GetSchemaSerializable();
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
