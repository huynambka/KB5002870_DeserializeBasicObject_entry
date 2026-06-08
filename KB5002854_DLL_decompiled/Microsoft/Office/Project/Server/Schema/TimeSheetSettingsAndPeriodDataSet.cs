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
[XmlRoot("TimeSheetSettingsAndPeriodDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class TimeSheetSettingsAndPeriodDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimeSheetSettingsRowChangeEventHandler(object sender, TimeSheetSettingsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimeSheetPeriodRowChangeEventHandler(object sender, TimeSheetPeriodRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TimeSheetSettingsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWADMIN_UIDFAKE;

		private DataColumn columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED;

		private DataColumn columnWADMIN_TS_PROJECT_MANAGER_COORDINATION;

		private DataColumn columnWADMIN_TS_PROJECT_MANAGER_APPROVAL;

		private DataColumn columnWADMIN_TS_IS_AUDIT_ENABLED;

		private DataColumn columnWADMIN_TS_IS_FUTURE_REP_ALLOWED;

		private DataColumn columnWADMIN_TS_FIXED_APPROVAL_ROUTING;

		private DataColumn columnWADMIN_TS_TIED_MODE;

		private DataColumn columnWADMIN_TS_MIN_HR_PER_TS;

		private DataColumn columnWADMIN_TS_MAX_HR_PER_TS;

		private DataColumn columnWADMIN_TS_MAX_HR_PER_DAY;

		private DataColumn columnWADMIN_TS_HOURS_PER_DAY;

		private DataColumn columnWADMIN_TS_HOURS_PER_WEEK;

		private DataColumn columnWADMIN_TS_DEF_DISPLAY_ENUM;

		private DataColumn columnWADMIN_TS_CREATE_MODE_ENUM;

		private DataColumn columnWADMIN_TS_REPORT_UNIT_ENUM;

		private DataColumn columnWADMIN_TS_DEF_ENTRY_MODE_ENUM;

		private DataColumn columnWADMIN_DEFAULT_TRACKING_METHOD;

		private DataColumn columnWADMIN_IS_TRACKING_METHOD_LOCKED;

		private DataColumn columnWADMIN_TS_ALLOW_PROJECT_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UIDFAKEColumn => columnWADMIN_UIDFAKE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn => columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn => columnWADMIN_TS_PROJECT_MANAGER_COORDINATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_PROJECT_MANAGER_APPROVALColumn => columnWADMIN_TS_PROJECT_MANAGER_APPROVAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_IS_AUDIT_ENABLEDColumn => columnWADMIN_TS_IS_AUDIT_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn => columnWADMIN_TS_IS_FUTURE_REP_ALLOWED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn => columnWADMIN_TS_FIXED_APPROVAL_ROUTING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_TIED_MODEColumn => columnWADMIN_TS_TIED_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_MIN_HR_PER_TSColumn => columnWADMIN_TS_MIN_HR_PER_TS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_MAX_HR_PER_TSColumn => columnWADMIN_TS_MAX_HR_PER_TS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_MAX_HR_PER_DAYColumn => columnWADMIN_TS_MAX_HR_PER_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_HOURS_PER_DAYColumn => columnWADMIN_TS_HOURS_PER_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_HOURS_PER_WEEKColumn => columnWADMIN_TS_HOURS_PER_WEEK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_DEF_DISPLAY_ENUMColumn => columnWADMIN_TS_DEF_DISPLAY_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_CREATE_MODE_ENUMColumn => columnWADMIN_TS_CREATE_MODE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_REPORT_UNIT_ENUMColumn => columnWADMIN_TS_REPORT_UNIT_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn => columnWADMIN_TS_DEF_ENTRY_MODE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DEFAULT_TRACKING_METHODColumn => columnWADMIN_DEFAULT_TRACKING_METHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_TRACKING_METHOD_LOCKEDColumn => columnWADMIN_IS_TRACKING_METHOD_LOCKED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_ALLOW_PROJECT_LEVELColumn => columnWADMIN_TS_ALLOW_PROJECT_LEVEL;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetSettingsRow this[int index] => (TimeSheetSettingsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimeSheetSettingsRowChangeEventHandler TimeSheetSettingsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimeSheetSettingsRowChangeEventHandler TimeSheetSettingsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimeSheetSettingsRowChangeEventHandler TimeSheetSettingsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimeSheetSettingsRowChangeEventHandler TimeSheetSettingsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetSettingsDataTable()
		{
			base.TableName = "TimeSheetSettings";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimeSheetSettingsDataTable(DataTable table)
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
		protected TimeSheetSettingsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimeSheetSettingsRow(TimeSheetSettingsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetSettingsRow AddTimeSheetSettingsRow(Guid WADMIN_UIDFAKE, bool WADMIN_TS_IS_UNVERS_TASK_ALLOWED, bool WADMIN_TS_PROJECT_MANAGER_COORDINATION, bool WADMIN_TS_PROJECT_MANAGER_APPROVAL, bool WADMIN_TS_IS_AUDIT_ENABLED, bool WADMIN_TS_IS_FUTURE_REP_ALLOWED, bool WADMIN_TS_FIXED_APPROVAL_ROUTING, bool WADMIN_TS_TIED_MODE, decimal WADMIN_TS_MIN_HR_PER_TS, decimal WADMIN_TS_MAX_HR_PER_TS, decimal WADMIN_TS_MAX_HR_PER_DAY, decimal WADMIN_TS_HOURS_PER_DAY, decimal WADMIN_TS_HOURS_PER_WEEK, byte WADMIN_TS_DEF_DISPLAY_ENUM, byte WADMIN_TS_CREATE_MODE_ENUM, byte WADMIN_TS_REPORT_UNIT_ENUM, byte WADMIN_TS_DEF_ENTRY_MODE_ENUM, int WADMIN_DEFAULT_TRACKING_METHOD, bool WADMIN_IS_TRACKING_METHOD_LOCKED, bool WADMIN_TS_ALLOW_PROJECT_LEVEL)
		{
			TimeSheetSettingsRow timeSheetSettingsRow = (TimeSheetSettingsRow)NewRow();
			object[] itemArray = new object[20]
			{
				WADMIN_UIDFAKE, WADMIN_TS_IS_UNVERS_TASK_ALLOWED, WADMIN_TS_PROJECT_MANAGER_COORDINATION, WADMIN_TS_PROJECT_MANAGER_APPROVAL, WADMIN_TS_IS_AUDIT_ENABLED, WADMIN_TS_IS_FUTURE_REP_ALLOWED, WADMIN_TS_FIXED_APPROVAL_ROUTING, WADMIN_TS_TIED_MODE, WADMIN_TS_MIN_HR_PER_TS, WADMIN_TS_MAX_HR_PER_TS,
				WADMIN_TS_MAX_HR_PER_DAY, WADMIN_TS_HOURS_PER_DAY, WADMIN_TS_HOURS_PER_WEEK, WADMIN_TS_DEF_DISPLAY_ENUM, WADMIN_TS_CREATE_MODE_ENUM, WADMIN_TS_REPORT_UNIT_ENUM, WADMIN_TS_DEF_ENTRY_MODE_ENUM, WADMIN_DEFAULT_TRACKING_METHOD, WADMIN_IS_TRACKING_METHOD_LOCKED, WADMIN_TS_ALLOW_PROJECT_LEVEL
			};
			timeSheetSettingsRow.ItemArray = itemArray;
			base.Rows.Add(timeSheetSettingsRow);
			return timeSheetSettingsRow;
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
			TimeSheetSettingsDataTable timeSheetSettingsDataTable = (TimeSheetSettingsDataTable)base.Clone();
			timeSheetSettingsDataTable.InitVars();
			return timeSheetSettingsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimeSheetSettingsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWADMIN_UIDFAKE = base.Columns["WADMIN_UIDFAKE"];
			columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED = base.Columns["WADMIN_TS_IS_UNVERS_TASK_ALLOWED"];
			columnWADMIN_TS_PROJECT_MANAGER_COORDINATION = base.Columns["WADMIN_TS_PROJECT_MANAGER_COORDINATION"];
			columnWADMIN_TS_PROJECT_MANAGER_APPROVAL = base.Columns["WADMIN_TS_PROJECT_MANAGER_APPROVAL"];
			columnWADMIN_TS_IS_AUDIT_ENABLED = base.Columns["WADMIN_TS_IS_AUDIT_ENABLED"];
			columnWADMIN_TS_IS_FUTURE_REP_ALLOWED = base.Columns["WADMIN_TS_IS_FUTURE_REP_ALLOWED"];
			columnWADMIN_TS_FIXED_APPROVAL_ROUTING = base.Columns["WADMIN_TS_FIXED_APPROVAL_ROUTING"];
			columnWADMIN_TS_TIED_MODE = base.Columns["WADMIN_TS_TIED_MODE"];
			columnWADMIN_TS_MIN_HR_PER_TS = base.Columns["WADMIN_TS_MIN_HR_PER_TS"];
			columnWADMIN_TS_MAX_HR_PER_TS = base.Columns["WADMIN_TS_MAX_HR_PER_TS"];
			columnWADMIN_TS_MAX_HR_PER_DAY = base.Columns["WADMIN_TS_MAX_HR_PER_DAY"];
			columnWADMIN_TS_HOURS_PER_DAY = base.Columns["WADMIN_TS_HOURS_PER_DAY"];
			columnWADMIN_TS_HOURS_PER_WEEK = base.Columns["WADMIN_TS_HOURS_PER_WEEK"];
			columnWADMIN_TS_DEF_DISPLAY_ENUM = base.Columns["WADMIN_TS_DEF_DISPLAY_ENUM"];
			columnWADMIN_TS_CREATE_MODE_ENUM = base.Columns["WADMIN_TS_CREATE_MODE_ENUM"];
			columnWADMIN_TS_REPORT_UNIT_ENUM = base.Columns["WADMIN_TS_REPORT_UNIT_ENUM"];
			columnWADMIN_TS_DEF_ENTRY_MODE_ENUM = base.Columns["WADMIN_TS_DEF_ENTRY_MODE_ENUM"];
			columnWADMIN_DEFAULT_TRACKING_METHOD = base.Columns["WADMIN_DEFAULT_TRACKING_METHOD"];
			columnWADMIN_IS_TRACKING_METHOD_LOCKED = base.Columns["WADMIN_IS_TRACKING_METHOD_LOCKED"];
			columnWADMIN_TS_ALLOW_PROJECT_LEVEL = base.Columns["WADMIN_TS_ALLOW_PROJECT_LEVEL"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWADMIN_UIDFAKE = new DataColumn("WADMIN_UIDFAKE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UIDFAKE);
			columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED = new DataColumn("WADMIN_TS_IS_UNVERS_TASK_ALLOWED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED);
			columnWADMIN_TS_PROJECT_MANAGER_COORDINATION = new DataColumn("WADMIN_TS_PROJECT_MANAGER_COORDINATION", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_PROJECT_MANAGER_COORDINATION);
			columnWADMIN_TS_PROJECT_MANAGER_APPROVAL = new DataColumn("WADMIN_TS_PROJECT_MANAGER_APPROVAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_PROJECT_MANAGER_APPROVAL);
			columnWADMIN_TS_IS_AUDIT_ENABLED = new DataColumn("WADMIN_TS_IS_AUDIT_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_IS_AUDIT_ENABLED);
			columnWADMIN_TS_IS_FUTURE_REP_ALLOWED = new DataColumn("WADMIN_TS_IS_FUTURE_REP_ALLOWED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_IS_FUTURE_REP_ALLOWED);
			columnWADMIN_TS_FIXED_APPROVAL_ROUTING = new DataColumn("WADMIN_TS_FIXED_APPROVAL_ROUTING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_FIXED_APPROVAL_ROUTING);
			columnWADMIN_TS_TIED_MODE = new DataColumn("WADMIN_TS_TIED_MODE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_TIED_MODE);
			columnWADMIN_TS_MIN_HR_PER_TS = new DataColumn("WADMIN_TS_MIN_HR_PER_TS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_MIN_HR_PER_TS);
			columnWADMIN_TS_MAX_HR_PER_TS = new DataColumn("WADMIN_TS_MAX_HR_PER_TS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_MAX_HR_PER_TS);
			columnWADMIN_TS_MAX_HR_PER_DAY = new DataColumn("WADMIN_TS_MAX_HR_PER_DAY", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_MAX_HR_PER_DAY);
			columnWADMIN_TS_HOURS_PER_DAY = new DataColumn("WADMIN_TS_HOURS_PER_DAY", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_HOURS_PER_DAY);
			columnWADMIN_TS_HOURS_PER_WEEK = new DataColumn("WADMIN_TS_HOURS_PER_WEEK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_HOURS_PER_WEEK);
			columnWADMIN_TS_DEF_DISPLAY_ENUM = new DataColumn("WADMIN_TS_DEF_DISPLAY_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_DEF_DISPLAY_ENUM);
			columnWADMIN_TS_CREATE_MODE_ENUM = new DataColumn("WADMIN_TS_CREATE_MODE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_CREATE_MODE_ENUM);
			columnWADMIN_TS_REPORT_UNIT_ENUM = new DataColumn("WADMIN_TS_REPORT_UNIT_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_REPORT_UNIT_ENUM);
			columnWADMIN_TS_DEF_ENTRY_MODE_ENUM = new DataColumn("WADMIN_TS_DEF_ENTRY_MODE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_DEF_ENTRY_MODE_ENUM);
			columnWADMIN_DEFAULT_TRACKING_METHOD = new DataColumn("WADMIN_DEFAULT_TRACKING_METHOD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DEFAULT_TRACKING_METHOD);
			columnWADMIN_IS_TRACKING_METHOD_LOCKED = new DataColumn("WADMIN_IS_TRACKING_METHOD_LOCKED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_TRACKING_METHOD_LOCKED);
			columnWADMIN_TS_ALLOW_PROJECT_LEVEL = new DataColumn("WADMIN_TS_ALLOW_PROJECT_LEVEL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_ALLOW_PROJECT_LEVEL);
			columnWADMIN_UIDFAKE.AllowDBNull = false;
			columnWADMIN_TS_MIN_HR_PER_TS.AllowDBNull = false;
			columnWADMIN_TS_MAX_HR_PER_TS.AllowDBNull = false;
			columnWADMIN_TS_MAX_HR_PER_DAY.AllowDBNull = false;
			columnWADMIN_TS_HOURS_PER_DAY.AllowDBNull = false;
			columnWADMIN_TS_HOURS_PER_WEEK.AllowDBNull = false;
			columnWADMIN_TS_DEF_DISPLAY_ENUM.AllowDBNull = false;
			columnWADMIN_TS_CREATE_MODE_ENUM.AllowDBNull = false;
			columnWADMIN_TS_REPORT_UNIT_ENUM.AllowDBNull = false;
			columnWADMIN_TS_DEF_ENTRY_MODE_ENUM.AllowDBNull = false;
			columnWADMIN_DEFAULT_TRACKING_METHOD.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetSettingsRow NewTimeSheetSettingsRow()
		{
			return (TimeSheetSettingsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimeSheetSettingsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimeSheetSettingsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimeSheetSettingsRowChanged != null)
			{
				this.TimeSheetSettingsRowChanged(this, new TimeSheetSettingsRowChangeEvent((TimeSheetSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimeSheetSettingsRowChanging != null)
			{
				this.TimeSheetSettingsRowChanging(this, new TimeSheetSettingsRowChangeEvent((TimeSheetSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimeSheetSettingsRowDeleted != null)
			{
				this.TimeSheetSettingsRowDeleted(this, new TimeSheetSettingsRowChangeEvent((TimeSheetSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimeSheetSettingsRowDeleting != null)
			{
				this.TimeSheetSettingsRowDeleting(this, new TimeSheetSettingsRowChangeEvent((TimeSheetSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimeSheetSettingsRow(TimeSheetSettingsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimeSheetSettingsAndPeriodDataSet timeSheetSettingsAndPeriodDataSet = new TimeSheetSettingsAndPeriodDataSet();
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
			xmlSchemaAttribute.FixedValue = timeSheetSettingsAndPeriodDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimeSheetSettingsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timeSheetSettingsAndPeriodDataSet.GetSchemaSerializable();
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
	public class TimeSheetPeriodDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWPRD_UID;

		private DataColumn columnWPRD_STATE_ENUM;

		private DataColumn columnWPRD_PREVIOUS_UID;

		private DataColumn columnWPRD_NEXT_UID;

		private DataColumn columnTS_UID;

		private DataColumn columnBASED_ON_REQUESTED_DATA_FLAG;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_UIDColumn => columnWPRD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_STATE_ENUMColumn => columnWPRD_STATE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_PREVIOUS_UIDColumn => columnWPRD_PREVIOUS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_NEXT_UIDColumn => columnWPRD_NEXT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_UIDColumn => columnTS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BASED_ON_REQUESTED_DATA_FLAGColumn => columnBASED_ON_REQUESTED_DATA_FLAG;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetPeriodRow this[int index] => (TimeSheetPeriodRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimeSheetPeriodRowChangeEventHandler TimeSheetPeriodRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimeSheetPeriodRowChangeEventHandler TimeSheetPeriodRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimeSheetPeriodRowChangeEventHandler TimeSheetPeriodRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimeSheetPeriodRowChangeEventHandler TimeSheetPeriodRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetPeriodDataTable()
		{
			base.TableName = "TimeSheetPeriod";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimeSheetPeriodDataTable(DataTable table)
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
		protected TimeSheetPeriodDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimeSheetPeriodRow(TimeSheetPeriodRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetPeriodRow AddTimeSheetPeriodRow(Guid WPRD_UID, int WPRD_STATE_ENUM, Guid WPRD_PREVIOUS_UID, Guid WPRD_NEXT_UID, Guid TS_UID, int BASED_ON_REQUESTED_DATA_FLAG)
		{
			TimeSheetPeriodRow timeSheetPeriodRow = (TimeSheetPeriodRow)NewRow();
			object[] itemArray = new object[6] { WPRD_UID, WPRD_STATE_ENUM, WPRD_PREVIOUS_UID, WPRD_NEXT_UID, TS_UID, BASED_ON_REQUESTED_DATA_FLAG };
			timeSheetPeriodRow.ItemArray = itemArray;
			base.Rows.Add(timeSheetPeriodRow);
			return timeSheetPeriodRow;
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
			TimeSheetPeriodDataTable timeSheetPeriodDataTable = (TimeSheetPeriodDataTable)base.Clone();
			timeSheetPeriodDataTable.InitVars();
			return timeSheetPeriodDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimeSheetPeriodDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWPRD_UID = base.Columns["WPRD_UID"];
			columnWPRD_STATE_ENUM = base.Columns["WPRD_STATE_ENUM"];
			columnWPRD_PREVIOUS_UID = base.Columns["WPRD_PREVIOUS_UID"];
			columnWPRD_NEXT_UID = base.Columns["WPRD_NEXT_UID"];
			columnTS_UID = base.Columns["TS_UID"];
			columnBASED_ON_REQUESTED_DATA_FLAG = base.Columns["BASED_ON_REQUESTED_DATA_FLAG"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWPRD_UID = new DataColumn("WPRD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWPRD_UID);
			columnWPRD_STATE_ENUM = new DataColumn("WPRD_STATE_ENUM", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWPRD_STATE_ENUM);
			columnWPRD_PREVIOUS_UID = new DataColumn("WPRD_PREVIOUS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWPRD_PREVIOUS_UID);
			columnWPRD_NEXT_UID = new DataColumn("WPRD_NEXT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWPRD_NEXT_UID);
			columnTS_UID = new DataColumn("TS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_UID);
			columnBASED_ON_REQUESTED_DATA_FLAG = new DataColumn("BASED_ON_REQUESTED_DATA_FLAG", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnBASED_ON_REQUESTED_DATA_FLAG);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetPeriodRow NewTimeSheetPeriodRow()
		{
			return (TimeSheetPeriodRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimeSheetPeriodRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimeSheetPeriodRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimeSheetPeriodRowChanged != null)
			{
				this.TimeSheetPeriodRowChanged(this, new TimeSheetPeriodRowChangeEvent((TimeSheetPeriodRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimeSheetPeriodRowChanging != null)
			{
				this.TimeSheetPeriodRowChanging(this, new TimeSheetPeriodRowChangeEvent((TimeSheetPeriodRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimeSheetPeriodRowDeleted != null)
			{
				this.TimeSheetPeriodRowDeleted(this, new TimeSheetPeriodRowChangeEvent((TimeSheetPeriodRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimeSheetPeriodRowDeleting != null)
			{
				this.TimeSheetPeriodRowDeleting(this, new TimeSheetPeriodRowChangeEvent((TimeSheetPeriodRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimeSheetPeriodRow(TimeSheetPeriodRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimeSheetSettingsAndPeriodDataSet timeSheetSettingsAndPeriodDataSet = new TimeSheetSettingsAndPeriodDataSet();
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
			xmlSchemaAttribute.FixedValue = timeSheetSettingsAndPeriodDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimeSheetPeriodDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timeSheetSettingsAndPeriodDataSet.GetSchemaSerializable();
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

	public class TimeSheetSettingsRow : DataRow
	{
		private TimeSheetSettingsDataTable tableTimeSheetSettings;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_UIDFAKE
		{
			get
			{
				return (Guid)base[tableTimeSheetSettings.WADMIN_UIDFAKEColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_UIDFAKEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_IS_UNVERS_TASK_ALLOWED
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_IS_UNVERS_TASK_ALLOWED' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_PROJECT_MANAGER_COORDINATION
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_PROJECT_MANAGER_COORDINATION' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_PROJECT_MANAGER_APPROVAL
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_TS_PROJECT_MANAGER_APPROVALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_PROJECT_MANAGER_APPROVAL' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_PROJECT_MANAGER_APPROVALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_IS_AUDIT_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_TS_IS_AUDIT_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_IS_AUDIT_ENABLED' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_IS_AUDIT_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_IS_FUTURE_REP_ALLOWED
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_IS_FUTURE_REP_ALLOWED' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_FIXED_APPROVAL_ROUTING
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_FIXED_APPROVAL_ROUTING' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_TIED_MODE
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_TS_TIED_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_TIED_MODE' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_TIED_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_MIN_HR_PER_TS
		{
			get
			{
				return (decimal)base[tableTimeSheetSettings.WADMIN_TS_MIN_HR_PER_TSColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_MIN_HR_PER_TSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_MAX_HR_PER_TS
		{
			get
			{
				return (decimal)base[tableTimeSheetSettings.WADMIN_TS_MAX_HR_PER_TSColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_MAX_HR_PER_TSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_MAX_HR_PER_DAY
		{
			get
			{
				return (decimal)base[tableTimeSheetSettings.WADMIN_TS_MAX_HR_PER_DAYColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_MAX_HR_PER_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_HOURS_PER_DAY
		{
			get
			{
				return (decimal)base[tableTimeSheetSettings.WADMIN_TS_HOURS_PER_DAYColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_HOURS_PER_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_HOURS_PER_WEEK
		{
			get
			{
				return (decimal)base[tableTimeSheetSettings.WADMIN_TS_HOURS_PER_WEEKColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_HOURS_PER_WEEKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_DEF_DISPLAY_ENUM
		{
			get
			{
				return (byte)base[tableTimeSheetSettings.WADMIN_TS_DEF_DISPLAY_ENUMColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_DEF_DISPLAY_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_CREATE_MODE_ENUM
		{
			get
			{
				return (byte)base[tableTimeSheetSettings.WADMIN_TS_CREATE_MODE_ENUMColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_CREATE_MODE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_REPORT_UNIT_ENUM
		{
			get
			{
				return (byte)base[tableTimeSheetSettings.WADMIN_TS_REPORT_UNIT_ENUMColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_REPORT_UNIT_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_DEF_ENTRY_MODE_ENUM
		{
			get
			{
				return (byte)base[tableTimeSheetSettings.WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_DEFAULT_TRACKING_METHOD
		{
			get
			{
				return (int)base[tableTimeSheetSettings.WADMIN_DEFAULT_TRACKING_METHODColumn];
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_DEFAULT_TRACKING_METHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_TRACKING_METHOD_LOCKED
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_TRACKING_METHOD_LOCKED' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_ALLOW_PROJECT_LEVEL
		{
			get
			{
				try
				{
					return (bool)base[tableTimeSheetSettings.WADMIN_TS_ALLOW_PROJECT_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_ALLOW_PROJECT_LEVEL' in table 'TimeSheetSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetSettings.WADMIN_TS_ALLOW_PROJECT_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimeSheetSettingsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimeSheetSettings = (TimeSheetSettingsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_IS_UNVERS_TASK_ALLOWEDNull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_IS_UNVERS_TASK_ALLOWEDNull()
		{
			base[tableTimeSheetSettings.WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_PROJECT_MANAGER_COORDINATIONNull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_PROJECT_MANAGER_COORDINATIONNull()
		{
			base[tableTimeSheetSettings.WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_PROJECT_MANAGER_APPROVALNull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_TS_PROJECT_MANAGER_APPROVALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_PROJECT_MANAGER_APPROVALNull()
		{
			base[tableTimeSheetSettings.WADMIN_TS_PROJECT_MANAGER_APPROVALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_IS_AUDIT_ENABLEDNull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_TS_IS_AUDIT_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_IS_AUDIT_ENABLEDNull()
		{
			base[tableTimeSheetSettings.WADMIN_TS_IS_AUDIT_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_IS_FUTURE_REP_ALLOWEDNull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_IS_FUTURE_REP_ALLOWEDNull()
		{
			base[tableTimeSheetSettings.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_FIXED_APPROVAL_ROUTINGNull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_FIXED_APPROVAL_ROUTINGNull()
		{
			base[tableTimeSheetSettings.WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_TIED_MODENull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_TS_TIED_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_TIED_MODENull()
		{
			base[tableTimeSheetSettings.WADMIN_TS_TIED_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_TRACKING_METHOD_LOCKEDNull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_TRACKING_METHOD_LOCKEDNull()
		{
			base[tableTimeSheetSettings.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_ALLOW_PROJECT_LEVELNull()
		{
			return IsNull(tableTimeSheetSettings.WADMIN_TS_ALLOW_PROJECT_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_ALLOW_PROJECT_LEVELNull()
		{
			base[tableTimeSheetSettings.WADMIN_TS_ALLOW_PROJECT_LEVELColumn] = Convert.DBNull;
		}
	}

	public class TimeSheetPeriodRow : DataRow
	{
		private TimeSheetPeriodDataTable tableTimeSheetPeriod;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WPRD_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimeSheetPeriod.WPRD_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPRD_UID' in table 'TimeSheetPeriod' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetPeriod.WPRD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WPRD_STATE_ENUM
		{
			get
			{
				try
				{
					return (int)base[tableTimeSheetPeriod.WPRD_STATE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPRD_STATE_ENUM' in table 'TimeSheetPeriod' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetPeriod.WPRD_STATE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WPRD_PREVIOUS_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimeSheetPeriod.WPRD_PREVIOUS_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPRD_PREVIOUS_UID' in table 'TimeSheetPeriod' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetPeriod.WPRD_PREVIOUS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WPRD_NEXT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimeSheetPeriod.WPRD_NEXT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPRD_NEXT_UID' in table 'TimeSheetPeriod' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetPeriod.WPRD_NEXT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimeSheetPeriod.TS_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_UID' in table 'TimeSheetPeriod' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetPeriod.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int BASED_ON_REQUESTED_DATA_FLAG
		{
			get
			{
				try
				{
					return (int)base[tableTimeSheetPeriod.BASED_ON_REQUESTED_DATA_FLAGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'BASED_ON_REQUESTED_DATA_FLAG' in table 'TimeSheetPeriod' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimeSheetPeriod.BASED_ON_REQUESTED_DATA_FLAGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimeSheetPeriodRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimeSheetPeriod = (TimeSheetPeriodDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPRD_UIDNull()
		{
			return IsNull(tableTimeSheetPeriod.WPRD_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPRD_UIDNull()
		{
			base[tableTimeSheetPeriod.WPRD_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPRD_STATE_ENUMNull()
		{
			return IsNull(tableTimeSheetPeriod.WPRD_STATE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPRD_STATE_ENUMNull()
		{
			base[tableTimeSheetPeriod.WPRD_STATE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPRD_PREVIOUS_UIDNull()
		{
			return IsNull(tableTimeSheetPeriod.WPRD_PREVIOUS_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPRD_PREVIOUS_UIDNull()
		{
			base[tableTimeSheetPeriod.WPRD_PREVIOUS_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPRD_NEXT_UIDNull()
		{
			return IsNull(tableTimeSheetPeriod.WPRD_NEXT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPRD_NEXT_UIDNull()
		{
			base[tableTimeSheetPeriod.WPRD_NEXT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_UIDNull()
		{
			return IsNull(tableTimeSheetPeriod.TS_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_UIDNull()
		{
			base[tableTimeSheetPeriod.TS_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBASED_ON_REQUESTED_DATA_FLAGNull()
		{
			return IsNull(tableTimeSheetPeriod.BASED_ON_REQUESTED_DATA_FLAGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBASED_ON_REQUESTED_DATA_FLAGNull()
		{
			base[tableTimeSheetPeriod.BASED_ON_REQUESTED_DATA_FLAGColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TimeSheetSettingsRowChangeEvent : EventArgs
	{
		private TimeSheetSettingsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetSettingsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetSettingsRowChangeEvent(TimeSheetSettingsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TimeSheetPeriodRowChangeEvent : EventArgs
	{
		private TimeSheetPeriodRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetPeriodRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimeSheetPeriodRowChangeEvent(TimeSheetPeriodRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TimeSheetSettingsDataTable tableTimeSheetSettings;

	private TimeSheetPeriodDataTable tableTimeSheetPeriod;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimeSheetSettingsDataTable TimeSheetSettings => tableTimeSheetSettings;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimeSheetPeriodDataTable TimeSheetPeriod => tableTimeSheetPeriod;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimeSheetSettings, "WADMIN_DEFAULT_TRACKING_METHOD", "WADMIN_TS_REPORT_UNIT_ENUM", "WADMIN_TS_IS_UNVERS_TASK_ALLOWED", "WADMIN_IS_TRACKING_METHOD_LOCKED", "WADMIN_TS_PROJECT_MANAGER_APPROVAL", "WADMIN_UIDFAKE", "WADMIN_TS_FIXED_APPROVAL_ROUTING", "WADMIN_TS_TIED_MODE", "WADMIN_TS_DEF_DISPLAY_ENUM", "WADMIN_TS_IS_FUTURE_REP_ALLOWED", "WADMIN_TS_MAX_HR_PER_DAY", "WADMIN_TS_MAX_HR_PER_TS", "WADMIN_TS_HOURS_PER_WEEK", "WADMIN_TS_HOURS_PER_DAY", "WADMIN_TS_CREATE_MODE_ENUM", "WADMIN_TS_DEF_ENTRY_MODE_ENUM", "WADMIN_TS_ALLOW_PROJECT_LEVEL", "WADMIN_TS_PROJECT_MANAGER_COORDINATION", "WADMIN_TS_MIN_HR_PER_TS", "WADMIN_TS_IS_AUDIT_ENABLED");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimeSheetPeriod, "WPRD_UID", "BASED_ON_REQUESTED_DATA_FLAG", "WPRD_NEXT_UID", "WPRD_PREVIOUS_UID", "WPRD_STATE_ENUM", "TS_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimeSheetSettingsAndPeriodDataSet()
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
	protected TimeSheetSettingsAndPeriodDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["TimeSheetSettings"] != null)
			{
				base.Tables.Add(new TimeSheetSettingsDataTable(dataSet.Tables["TimeSheetSettings"]));
			}
			if (dataSet.Tables["TimeSheetPeriod"] != null)
			{
				base.Tables.Add(new TimeSheetPeriodDataTable(dataSet.Tables["TimeSheetPeriod"]));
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
		TimeSheetSettingsAndPeriodDataSet timeSheetSettingsAndPeriodDataSet = (TimeSheetSettingsAndPeriodDataSet)base.Clone();
		timeSheetSettingsAndPeriodDataSet.InitVars();
		timeSheetSettingsAndPeriodDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return timeSheetSettingsAndPeriodDataSet;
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
			if (dataSet.Tables["TimeSheetSettings"] != null)
			{
				base.Tables.Add(new TimeSheetSettingsDataTable(dataSet.Tables["TimeSheetSettings"]));
			}
			if (dataSet.Tables["TimeSheetPeriod"] != null)
			{
				base.Tables.Add(new TimeSheetPeriodDataTable(dataSet.Tables["TimeSheetPeriod"]));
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
		tableTimeSheetSettings = (TimeSheetSettingsDataTable)base.Tables["TimeSheetSettings"];
		if (initTable && tableTimeSheetSettings != null)
		{
			tableTimeSheetSettings.InitVars();
		}
		tableTimeSheetPeriod = (TimeSheetPeriodDataTable)base.Tables["TimeSheetPeriod"];
		if (initTable && tableTimeSheetPeriod != null)
		{
			tableTimeSheetPeriod.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "TimeSheetSettingsAndPeriodDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheetSettingsAndPeriodDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTimeSheetSettings = new TimeSheetSettingsDataTable();
		base.Tables.Add(tableTimeSheetSettings);
		tableTimeSheetPeriod = new TimeSheetPeriodDataTable();
		base.Tables.Add(tableTimeSheetPeriod);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimeSheetSettings()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimeSheetPeriod()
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
		TimeSheetSettingsAndPeriodDataSet timeSheetSettingsAndPeriodDataSet = new TimeSheetSettingsAndPeriodDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = timeSheetSettingsAndPeriodDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = timeSheetSettingsAndPeriodDataSet.GetSchemaSerializable();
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
