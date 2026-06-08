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
[XmlRoot("TimesheetListDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class TimesheetListDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetsRowChangeEventHandler(object sender, TimesheetsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TimesheetsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnTS_CREATOR_RES_UID;

		private DataColumn columnTS_NAME;

		private DataColumn columnTLastActionComment;

		private DataColumn columnTLastActionCachedResName;

		private DataColumn columnWPRD_UID;

		private DataColumn columnWPRD_NAME;

		private DataColumn columnWPRD_START_DATE;

		private DataColumn columnWPRD_FINISH_DATE;

		private DataColumn columnTS_CACHED_RES_NAME;

		private DataColumn columnTS_STATUS_ENUM;

		private DataColumn columnTS_TOTAL_ACT_VALUE;

		private DataColumn columnTS_TOTAL_ACT_OVT_VALUE;

		private DataColumn columnTS_TOTAL_ACT_NON_BILLABLE_VALUE;

		private DataColumn columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE;

		private DataColumn columnTS_GRAND_TOTAL_ACT_VALUE;

		private DataColumn columnRES_TIMESHEET_MGR_UID;

		private DataColumn columnTS_QUEUE_COUNTER;

		private DataColumn columnTS_JOB_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_UIDColumn => columnTS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_CREATOR_RES_UIDColumn => columnTS_CREATOR_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_NAMEColumn => columnTS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TLastActionCommentColumn => columnTLastActionComment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TLastActionCachedResNameColumn => columnTLastActionCachedResName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_UIDColumn => columnWPRD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_NAMEColumn => columnWPRD_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_START_DATEColumn => columnWPRD_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_FINISH_DATEColumn => columnWPRD_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_CACHED_RES_NAMEColumn => columnTS_CACHED_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_STATUS_ENUMColumn => columnTS_STATUS_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_TOTAL_ACT_VALUEColumn => columnTS_TOTAL_ACT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_TOTAL_ACT_OVT_VALUEColumn => columnTS_TOTAL_ACT_OVT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn => columnTS_TOTAL_ACT_NON_BILLABLE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn => columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_GRAND_TOTAL_ACT_VALUEColumn => columnTS_GRAND_TOTAL_ACT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TIMESHEET_MGR_UIDColumn => columnRES_TIMESHEET_MGR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_QUEUE_COUNTERColumn => columnTS_QUEUE_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_JOB_UIDColumn => columnTS_JOB_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetsRow this[int index] => (TimesheetsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetsRowChangeEventHandler TimesheetsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetsRowChangeEventHandler TimesheetsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetsRowChangeEventHandler TimesheetsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetsRowChangeEventHandler TimesheetsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetsDataTable()
		{
			base.TableName = "Timesheets";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetsDataTable(DataTable table)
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
		protected TimesheetsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimesheetsRow(TimesheetsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetsRow AddTimesheetsRow(Guid TS_UID, Guid RES_UID, Guid TS_CREATOR_RES_UID, string TS_NAME, string TLastActionComment, string TLastActionCachedResName, Guid WPRD_UID, string WPRD_NAME, DateTime WPRD_START_DATE, DateTime WPRD_FINISH_DATE, string TS_CACHED_RES_NAME, byte TS_STATUS_ENUM, decimal TS_TOTAL_ACT_VALUE, decimal TS_TOTAL_ACT_OVT_VALUE, decimal TS_TOTAL_ACT_NON_BILLABLE_VALUE, decimal TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE, decimal TS_GRAND_TOTAL_ACT_VALUE, Guid RES_TIMESHEET_MGR_UID, int TS_QUEUE_COUNTER, Guid TS_JOB_UID)
		{
			TimesheetsRow timesheetsRow = (TimesheetsRow)NewRow();
			object[] itemArray = new object[20]
			{
				TS_UID, RES_UID, TS_CREATOR_RES_UID, TS_NAME, TLastActionComment, TLastActionCachedResName, WPRD_UID, WPRD_NAME, WPRD_START_DATE, WPRD_FINISH_DATE,
				TS_CACHED_RES_NAME, TS_STATUS_ENUM, TS_TOTAL_ACT_VALUE, TS_TOTAL_ACT_OVT_VALUE, TS_TOTAL_ACT_NON_BILLABLE_VALUE, TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE, TS_GRAND_TOTAL_ACT_VALUE, RES_TIMESHEET_MGR_UID, TS_QUEUE_COUNTER, TS_JOB_UID
			};
			timesheetsRow.ItemArray = itemArray;
			base.Rows.Add(timesheetsRow);
			return timesheetsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetsRow FindByRES_UIDWPRD_UID(Guid RES_UID, Guid WPRD_UID)
		{
			return (TimesheetsRow)base.Rows.Find(new object[2] { RES_UID, WPRD_UID });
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
			TimesheetsDataTable timesheetsDataTable = (TimesheetsDataTable)base.Clone();
			timesheetsDataTable.InitVars();
			return timesheetsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimesheetsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_UID = base.Columns["TS_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnTS_CREATOR_RES_UID = base.Columns["TS_CREATOR_RES_UID"];
			columnTS_NAME = base.Columns["TS_NAME"];
			columnTLastActionComment = base.Columns["TLastActionComment"];
			columnTLastActionCachedResName = base.Columns["TLastActionCachedResName"];
			columnWPRD_UID = base.Columns["WPRD_UID"];
			columnWPRD_NAME = base.Columns["WPRD_NAME"];
			columnWPRD_START_DATE = base.Columns["WPRD_START_DATE"];
			columnWPRD_FINISH_DATE = base.Columns["WPRD_FINISH_DATE"];
			columnTS_CACHED_RES_NAME = base.Columns["TS_CACHED_RES_NAME"];
			columnTS_STATUS_ENUM = base.Columns["TS_STATUS_ENUM"];
			columnTS_TOTAL_ACT_VALUE = base.Columns["TS_TOTAL_ACT_VALUE"];
			columnTS_TOTAL_ACT_OVT_VALUE = base.Columns["TS_TOTAL_ACT_OVT_VALUE"];
			columnTS_TOTAL_ACT_NON_BILLABLE_VALUE = base.Columns["TS_TOTAL_ACT_NON_BILLABLE_VALUE"];
			columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE = base.Columns["TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE"];
			columnTS_GRAND_TOTAL_ACT_VALUE = base.Columns["TS_GRAND_TOTAL_ACT_VALUE"];
			columnRES_TIMESHEET_MGR_UID = base.Columns["RES_TIMESHEET_MGR_UID"];
			columnTS_QUEUE_COUNTER = base.Columns["TS_QUEUE_COUNTER"];
			columnTS_JOB_UID = base.Columns["TS_JOB_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_UID = new DataColumn("TS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnTS_CREATOR_RES_UID = new DataColumn("TS_CREATOR_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_CREATOR_RES_UID);
			columnTS_NAME = new DataColumn("TS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_NAME);
			columnTLastActionComment = new DataColumn("TLastActionComment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTLastActionComment);
			columnTLastActionCachedResName = new DataColumn("TLastActionCachedResName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTLastActionCachedResName);
			columnWPRD_UID = new DataColumn("WPRD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWPRD_UID);
			columnWPRD_NAME = new DataColumn("WPRD_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWPRD_NAME);
			columnWPRD_START_DATE = new DataColumn("WPRD_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWPRD_START_DATE);
			columnWPRD_FINISH_DATE = new DataColumn("WPRD_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWPRD_FINISH_DATE);
			columnTS_CACHED_RES_NAME = new DataColumn("TS_CACHED_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_CACHED_RES_NAME);
			columnTS_STATUS_ENUM = new DataColumn("TS_STATUS_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_STATUS_ENUM);
			columnTS_TOTAL_ACT_VALUE = new DataColumn("TS_TOTAL_ACT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_TOTAL_ACT_VALUE);
			columnTS_TOTAL_ACT_OVT_VALUE = new DataColumn("TS_TOTAL_ACT_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_TOTAL_ACT_OVT_VALUE);
			columnTS_TOTAL_ACT_NON_BILLABLE_VALUE = new DataColumn("TS_TOTAL_ACT_NON_BILLABLE_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_TOTAL_ACT_NON_BILLABLE_VALUE);
			columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE = new DataColumn("TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE);
			columnTS_GRAND_TOTAL_ACT_VALUE = new DataColumn("TS_GRAND_TOTAL_ACT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_GRAND_TOTAL_ACT_VALUE);
			columnRES_TIMESHEET_MGR_UID = new DataColumn("RES_TIMESHEET_MGR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_TIMESHEET_MGR_UID);
			columnTS_QUEUE_COUNTER = new DataColumn("TS_QUEUE_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTS_QUEUE_COUNTER);
			columnTS_JOB_UID = new DataColumn("TS_JOB_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_JOB_UID);
			base.Constraints.Add(new UniqueConstraint("TimesheetsKey1", new DataColumn[2] { columnRES_UID, columnWPRD_UID }, isPrimaryKey: true));
			columnRES_UID.AllowDBNull = false;
			columnTLastActionCachedResName.ReadOnly = true;
			columnWPRD_UID.AllowDBNull = false;
			columnTS_CACHED_RES_NAME.ReadOnly = true;
			columnTS_STATUS_ENUM.ReadOnly = true;
			columnTS_TOTAL_ACT_VALUE.ReadOnly = true;
			columnTS_TOTAL_ACT_OVT_VALUE.ReadOnly = true;
			columnTS_TOTAL_ACT_NON_BILLABLE_VALUE.ReadOnly = true;
			columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE.ReadOnly = true;
			columnTS_GRAND_TOTAL_ACT_VALUE.ReadOnly = true;
			columnTS_QUEUE_COUNTER.ReadOnly = true;
			columnTS_JOB_UID.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetsRow NewTimesheetsRow()
		{
			return (TimesheetsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimesheetsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimesheetsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimesheetsRowChanged != null)
			{
				this.TimesheetsRowChanged(this, new TimesheetsRowChangeEvent((TimesheetsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimesheetsRowChanging != null)
			{
				this.TimesheetsRowChanging(this, new TimesheetsRowChangeEvent((TimesheetsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimesheetsRowDeleted != null)
			{
				this.TimesheetsRowDeleted(this, new TimesheetsRowChangeEvent((TimesheetsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimesheetsRowDeleting != null)
			{
				this.TimesheetsRowDeleting(this, new TimesheetsRowChangeEvent((TimesheetsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimesheetsRow(TimesheetsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetListDataSet timesheetListDataSet = new TimesheetListDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetListDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetListDataSet.GetSchemaSerializable();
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

	public class TimesheetsRow : DataRow
	{
		private TimesheetsDataTable tableTimesheets;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheets.TS_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_UID' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableTimesheets.RES_UIDColumn];
			}
			set
			{
				base[tableTimesheets.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_CREATOR_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheets.TS_CREATOR_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_CREATOR_RES_UID' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_CREATOR_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_NAME
		{
			get
			{
				try
				{
					return (string)base[tableTimesheets.TS_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_NAME' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TLastActionComment
		{
			get
			{
				try
				{
					return (string)base[tableTimesheets.TLastActionCommentColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TLastActionComment' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TLastActionCommentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TLastActionCachedResName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheets.TLastActionCachedResNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TLastActionCachedResName' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TLastActionCachedResNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WPRD_UID
		{
			get
			{
				return (Guid)base[tableTimesheets.WPRD_UIDColumn];
			}
			set
			{
				base[tableTimesheets.WPRD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WPRD_NAME
		{
			get
			{
				try
				{
					return (string)base[tableTimesheets.WPRD_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPRD_NAME' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.WPRD_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WPRD_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheets.WPRD_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPRD_START_DATE' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.WPRD_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WPRD_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheets.WPRD_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPRD_FINISH_DATE' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.WPRD_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_CACHED_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableTimesheets.TS_CACHED_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_CACHED_RES_NAME' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_CACHED_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_STATUS_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableTimesheets.TS_STATUS_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_STATUS_ENUM' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_STATUS_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_TOTAL_ACT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheets.TS_TOTAL_ACT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_TOTAL_ACT_VALUE' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_TOTAL_ACT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_TOTAL_ACT_OVT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheets.TS_TOTAL_ACT_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_TOTAL_ACT_OVT_VALUE' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_TOTAL_ACT_OVT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_TOTAL_ACT_NON_BILLABLE_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheets.TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_TOTAL_ACT_NON_BILLABLE_VALUE' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheets.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_GRAND_TOTAL_ACT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheets.TS_GRAND_TOTAL_ACT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_GRAND_TOTAL_ACT_VALUE' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_GRAND_TOTAL_ACT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_TIMESHEET_MGR_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheets.RES_TIMESHEET_MGR_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TIMESHEET_MGR_UID' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.RES_TIMESHEET_MGR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TS_QUEUE_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableTimesheets.TS_QUEUE_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_QUEUE_COUNTER' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_QUEUE_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_JOB_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheets.TS_JOB_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_JOB_UID' in table 'Timesheets' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheets.TS_JOB_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimesheets = (TimesheetsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_UIDNull()
		{
			return IsNull(tableTimesheets.TS_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_UIDNull()
		{
			base[tableTimesheets.TS_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_CREATOR_RES_UIDNull()
		{
			return IsNull(tableTimesheets.TS_CREATOR_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_CREATOR_RES_UIDNull()
		{
			base[tableTimesheets.TS_CREATOR_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_NAMENull()
		{
			return IsNull(tableTimesheets.TS_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_NAMENull()
		{
			base[tableTimesheets.TS_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTLastActionCommentNull()
		{
			return IsNull(tableTimesheets.TLastActionCommentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTLastActionCommentNull()
		{
			base[tableTimesheets.TLastActionCommentColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTLastActionCachedResNameNull()
		{
			return IsNull(tableTimesheets.TLastActionCachedResNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTLastActionCachedResNameNull()
		{
			base[tableTimesheets.TLastActionCachedResNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPRD_NAMENull()
		{
			return IsNull(tableTimesheets.WPRD_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPRD_NAMENull()
		{
			base[tableTimesheets.WPRD_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPRD_START_DATENull()
		{
			return IsNull(tableTimesheets.WPRD_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPRD_START_DATENull()
		{
			base[tableTimesheets.WPRD_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPRD_FINISH_DATENull()
		{
			return IsNull(tableTimesheets.WPRD_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPRD_FINISH_DATENull()
		{
			base[tableTimesheets.WPRD_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_CACHED_RES_NAMENull()
		{
			return IsNull(tableTimesheets.TS_CACHED_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_CACHED_RES_NAMENull()
		{
			base[tableTimesheets.TS_CACHED_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_STATUS_ENUMNull()
		{
			return IsNull(tableTimesheets.TS_STATUS_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_STATUS_ENUMNull()
		{
			base[tableTimesheets.TS_STATUS_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_TOTAL_ACT_VALUENull()
		{
			return IsNull(tableTimesheets.TS_TOTAL_ACT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_TOTAL_ACT_VALUENull()
		{
			base[tableTimesheets.TS_TOTAL_ACT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_TOTAL_ACT_OVT_VALUENull()
		{
			return IsNull(tableTimesheets.TS_TOTAL_ACT_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_TOTAL_ACT_OVT_VALUENull()
		{
			base[tableTimesheets.TS_TOTAL_ACT_OVT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_TOTAL_ACT_NON_BILLABLE_VALUENull()
		{
			return IsNull(tableTimesheets.TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_TOTAL_ACT_NON_BILLABLE_VALUENull()
		{
			base[tableTimesheets.TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			return IsNull(tableTimesheets.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			base[tableTimesheets.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_GRAND_TOTAL_ACT_VALUENull()
		{
			return IsNull(tableTimesheets.TS_GRAND_TOTAL_ACT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_GRAND_TOTAL_ACT_VALUENull()
		{
			base[tableTimesheets.TS_GRAND_TOTAL_ACT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TIMESHEET_MGR_UIDNull()
		{
			return IsNull(tableTimesheets.RES_TIMESHEET_MGR_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TIMESHEET_MGR_UIDNull()
		{
			base[tableTimesheets.RES_TIMESHEET_MGR_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_QUEUE_COUNTERNull()
		{
			return IsNull(tableTimesheets.TS_QUEUE_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_QUEUE_COUNTERNull()
		{
			base[tableTimesheets.TS_QUEUE_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_JOB_UIDNull()
		{
			return IsNull(tableTimesheets.TS_JOB_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_JOB_UIDNull()
		{
			base[tableTimesheets.TS_JOB_UIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TimesheetsRowChangeEvent : EventArgs
	{
		private TimesheetsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetsRowChangeEvent(TimesheetsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TimesheetsDataTable tableTimesheets;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetsDataTable Timesheets => tableTimesheets;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Timesheets, "TLastActionCachedResName", "RES_UID", "WPRD_NAME", "TS_QUEUE_COUNTER", "RES_TIMESHEET_MGR_UID", "TS_GRAND_TOTAL_ACT_VALUE", "TS_TOTAL_ACT_OVT_VALUE", "TLastActionComment", "TS_JOB_UID", "WPRD_UID", "WPRD_FINISH_DATE", "TS_TOTAL_ACT_VALUE", "TS_CREATOR_RES_UID", "TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE", "WPRD_START_DATE", "TS_STATUS_ENUM", "TS_CACHED_RES_NAME", "TS_TOTAL_ACT_NON_BILLABLE_VALUE", "TS_NAME", "TS_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetListDataSet()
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
	protected TimesheetListDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Timesheets"] != null)
			{
				base.Tables.Add(new TimesheetsDataTable(dataSet.Tables["Timesheets"]));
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
		TimesheetListDataSet timesheetListDataSet = (TimesheetListDataSet)base.Clone();
		timesheetListDataSet.InitVars();
		timesheetListDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return timesheetListDataSet;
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
			if (dataSet.Tables["Timesheets"] != null)
			{
				base.Tables.Add(new TimesheetsDataTable(dataSet.Tables["Timesheets"]));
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
		tableTimesheets = (TimesheetsDataTable)base.Tables["Timesheets"];
		if (initTable && tableTimesheets != null)
		{
			tableTimesheets.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "TimesheetListDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/TimesheetListDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTimesheets = new TimesheetsDataTable();
		base.Tables.Add(tableTimesheets);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheets()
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
		TimesheetListDataSet timesheetListDataSet = new TimesheetListDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = timesheetListDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = timesheetListDataSet.GetSchemaSerializable();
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
