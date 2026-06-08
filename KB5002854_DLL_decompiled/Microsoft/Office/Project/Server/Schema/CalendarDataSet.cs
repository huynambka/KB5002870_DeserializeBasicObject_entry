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
[XmlRoot("CalendarDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class CalendarDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CalendarsRowChangeEventHandler(object sender, CalendarsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CalendarExceptionsRowChangeEventHandler(object sender, CalendarExceptionsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class CalendarsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCAL_UID;

		private DataColumn columnCAL_NAME;

		private DataColumn columnCAL_IS_STANDARD_CAL;

		private DataColumn columnCAL_CHECKOUTBY;

		private DataColumn columnCAL_CHECKOUTDATE;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCalendarUniqueIdToDuplicate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UIDColumn => columnCAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_NAMEColumn => columnCAL_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_IS_STANDARD_CALColumn => columnCAL_IS_STANDARD_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_CHECKOUTBYColumn => columnCAL_CHECKOUTBY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_CHECKOUTDATEColumn => columnCAL_CHECKOUTDATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CalendarUniqueIdToDuplicateColumn => columnCalendarUniqueIdToDuplicate;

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
		public CalendarsRow AddCalendarsRow(Guid CAL_UID, string CAL_NAME, bool CAL_IS_STANDARD_CAL, Guid CAL_CHECKOUTBY, DateTime CAL_CHECKOUTDATE, DateTime CREATED_DATE, DateTime MOD_DATE, Guid CalendarUniqueIdToDuplicate)
		{
			CalendarsRow calendarsRow = (CalendarsRow)NewRow();
			object[] itemArray = new object[8] { CAL_UID, CAL_NAME, CAL_IS_STANDARD_CAL, CAL_CHECKOUTBY, CAL_CHECKOUTDATE, CREATED_DATE, MOD_DATE, CalendarUniqueIdToDuplicate };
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
			columnCAL_UID = base.Columns["CAL_UID"];
			columnCAL_NAME = base.Columns["CAL_NAME"];
			columnCAL_IS_STANDARD_CAL = base.Columns["CAL_IS_STANDARD_CAL"];
			columnCAL_CHECKOUTBY = base.Columns["CAL_CHECKOUTBY"];
			columnCAL_CHECKOUTDATE = base.Columns["CAL_CHECKOUTDATE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCalendarUniqueIdToDuplicate = base.Columns["CalendarUniqueIdToDuplicate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCAL_UID = new DataColumn("CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID);
			columnCAL_NAME = new DataColumn("CAL_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCAL_NAME);
			columnCAL_IS_STANDARD_CAL = new DataColumn("CAL_IS_STANDARD_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnCAL_IS_STANDARD_CAL);
			columnCAL_CHECKOUTBY = new DataColumn("CAL_CHECKOUTBY", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_CHECKOUTBY);
			columnCAL_CHECKOUTDATE = new DataColumn("CAL_CHECKOUTDATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCAL_CHECKOUTDATE);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCalendarUniqueIdToDuplicate = new DataColumn("CalendarUniqueIdToDuplicate", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCalendarUniqueIdToDuplicate);
			base.Constraints.Add(new UniqueConstraint("CalendarDataSetKey1", new DataColumn[1] { columnCAL_UID }, isPrimaryKey: true));
			columnCAL_UID.AllowDBNull = false;
			columnCAL_UID.Unique = true;
			columnCAL_IS_STANDARD_CAL.ReadOnly = true;
			columnCAL_IS_STANDARD_CAL.DefaultValue = false;
			columnCAL_CHECKOUTBY.ReadOnly = true;
			columnCAL_CHECKOUTDATE.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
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
			CalendarDataSet calendarDataSet = new CalendarDataSet();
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
			xmlSchemaAttribute.FixedValue = calendarDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CalendarsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = calendarDataSet.GetSchemaSerializable();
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
	public class CalendarExceptionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCAL_UID;

		private DataColumn columnName;

		private DataColumn columnStart;

		private DataColumn columnFinish;

		private DataColumn columnShift1Start;

		private DataColumn columnShift1Finish;

		private DataColumn columnShift2Start;

		private DataColumn columnShift2Finish;

		private DataColumn columnShift3Start;

		private DataColumn columnShift3Finish;

		private DataColumn columnShift4Start;

		private DataColumn columnShift4Finish;

		private DataColumn columnShift5Start;

		private DataColumn columnShift5Finish;

		private DataColumn columnRecurrenceType;

		private DataColumn columnRecurrenceFrequency;

		private DataColumn columnRecurrenceDays;

		private DataColumn columnRecurrenceMonthDay;

		private DataColumn columnRecurrenceMonth;

		private DataColumn columnRecurrencePosition;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CAL_UIDColumn => columnCAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NameColumn => columnName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn StartColumn => columnStart;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FinishColumn => columnFinish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift1StartColumn => columnShift1Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift1FinishColumn => columnShift1Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift2StartColumn => columnShift2Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift2FinishColumn => columnShift2Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift3StartColumn => columnShift3Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift3FinishColumn => columnShift3Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift4StartColumn => columnShift4Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift4FinishColumn => columnShift4Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift5StartColumn => columnShift5Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift5FinishColumn => columnShift5Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceTypeColumn => columnRecurrenceType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceFrequencyColumn => columnRecurrenceFrequency;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceDaysColumn => columnRecurrenceDays;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceMonthDayColumn => columnRecurrenceMonthDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceMonthColumn => columnRecurrenceMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrencePositionColumn => columnRecurrencePosition;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow this[int index] => (CalendarExceptionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarExceptionsRowChangeEventHandler CalendarExceptionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarExceptionsRowChangeEventHandler CalendarExceptionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarExceptionsRowChangeEventHandler CalendarExceptionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarExceptionsRowChangeEventHandler CalendarExceptionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsDataTable()
		{
			base.TableName = "CalendarExceptions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalendarExceptionsDataTable(DataTable table)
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
		protected CalendarExceptionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCalendarExceptionsRow(CalendarExceptionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow AddCalendarExceptionsRow(CalendarsRow parentCalendarsRowByCalendarCalendarExceptions, string Name, DateTime Start, DateTime Finish, int Shift1Start, int Shift1Finish, int Shift2Start, int Shift2Finish, int Shift3Start, int Shift3Finish, int Shift4Start, int Shift4Finish, int Shift5Start, int Shift5Finish, int RecurrenceType, int RecurrenceFrequency, int RecurrenceDays, int RecurrenceMonthDay, int RecurrenceMonth, int RecurrencePosition)
		{
			CalendarExceptionsRow calendarExceptionsRow = (CalendarExceptionsRow)NewRow();
			object[] array = new object[20]
			{
				null, Name, Start, Finish, Shift1Start, Shift1Finish, Shift2Start, Shift2Finish, Shift3Start, Shift3Finish,
				Shift4Start, Shift4Finish, Shift5Start, Shift5Finish, RecurrenceType, RecurrenceFrequency, RecurrenceDays, RecurrenceMonthDay, RecurrenceMonth, RecurrencePosition
			};
			if (parentCalendarsRowByCalendarCalendarExceptions != null)
			{
				array[0] = parentCalendarsRowByCalendarCalendarExceptions[0];
			}
			calendarExceptionsRow.ItemArray = array;
			base.Rows.Add(calendarExceptionsRow);
			return calendarExceptionsRow;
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
			CalendarExceptionsDataTable calendarExceptionsDataTable = (CalendarExceptionsDataTable)base.Clone();
			calendarExceptionsDataTable.InitVars();
			return calendarExceptionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CalendarExceptionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCAL_UID = base.Columns["CAL_UID"];
			columnName = base.Columns["Name"];
			columnStart = base.Columns["Start"];
			columnFinish = base.Columns["Finish"];
			columnShift1Start = base.Columns["Shift1Start"];
			columnShift1Finish = base.Columns["Shift1Finish"];
			columnShift2Start = base.Columns["Shift2Start"];
			columnShift2Finish = base.Columns["Shift2Finish"];
			columnShift3Start = base.Columns["Shift3Start"];
			columnShift3Finish = base.Columns["Shift3Finish"];
			columnShift4Start = base.Columns["Shift4Start"];
			columnShift4Finish = base.Columns["Shift4Finish"];
			columnShift5Start = base.Columns["Shift5Start"];
			columnShift5Finish = base.Columns["Shift5Finish"];
			columnRecurrenceType = base.Columns["RecurrenceType"];
			columnRecurrenceFrequency = base.Columns["RecurrenceFrequency"];
			columnRecurrenceDays = base.Columns["RecurrenceDays"];
			columnRecurrenceMonthDay = base.Columns["RecurrenceMonthDay"];
			columnRecurrenceMonth = base.Columns["RecurrenceMonth"];
			columnRecurrencePosition = base.Columns["RecurrencePosition"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCAL_UID = new DataColumn("CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCAL_UID);
			columnName = new DataColumn("Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnName);
			columnStart = new DataColumn("Start", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnStart);
			columnFinish = new DataColumn("Finish", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnFinish);
			columnShift1Start = new DataColumn("Shift1Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift1Start);
			columnShift1Finish = new DataColumn("Shift1Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift1Finish);
			columnShift2Start = new DataColumn("Shift2Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift2Start);
			columnShift2Finish = new DataColumn("Shift2Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift2Finish);
			columnShift3Start = new DataColumn("Shift3Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift3Start);
			columnShift3Finish = new DataColumn("Shift3Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift3Finish);
			columnShift4Start = new DataColumn("Shift4Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift4Start);
			columnShift4Finish = new DataColumn("Shift4Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift4Finish);
			columnShift5Start = new DataColumn("Shift5Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift5Start);
			columnShift5Finish = new DataColumn("Shift5Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift5Finish);
			columnRecurrenceType = new DataColumn("RecurrenceType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceType);
			columnRecurrenceFrequency = new DataColumn("RecurrenceFrequency", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceFrequency);
			columnRecurrenceDays = new DataColumn("RecurrenceDays", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceDays);
			columnRecurrenceMonthDay = new DataColumn("RecurrenceMonthDay", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceMonthDay);
			columnRecurrenceMonth = new DataColumn("RecurrenceMonth", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceMonth);
			columnRecurrencePosition = new DataColumn("RecurrencePosition", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrencePosition);
			columnCAL_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow NewCalendarExceptionsRow()
		{
			return (CalendarExceptionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CalendarExceptionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CalendarExceptionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CalendarExceptionsRowChanged != null)
			{
				this.CalendarExceptionsRowChanged(this, new CalendarExceptionsRowChangeEvent((CalendarExceptionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CalendarExceptionsRowChanging != null)
			{
				this.CalendarExceptionsRowChanging(this, new CalendarExceptionsRowChangeEvent((CalendarExceptionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CalendarExceptionsRowDeleted != null)
			{
				this.CalendarExceptionsRowDeleted(this, new CalendarExceptionsRowChangeEvent((CalendarExceptionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CalendarExceptionsRowDeleting != null)
			{
				this.CalendarExceptionsRowDeleting(this, new CalendarExceptionsRowChangeEvent((CalendarExceptionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCalendarExceptionsRow(CalendarExceptionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CalendarDataSet calendarDataSet = new CalendarDataSet();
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
			xmlSchemaAttribute.FixedValue = calendarDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CalendarExceptionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = calendarDataSet.GetSchemaSerializable();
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

	public class CalendarsRow : DataRow
	{
		private CalendarsDataTable tableCalendars;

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
		public bool CAL_IS_STANDARD_CAL
		{
			get
			{
				try
				{
					return (bool)base[tableCalendars.CAL_IS_STANDARD_CALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_IS_STANDARD_CAL' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CAL_IS_STANDARD_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CAL_CHECKOUTBY
		{
			get
			{
				try
				{
					return (Guid)base[tableCalendars.CAL_CHECKOUTBYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_CHECKOUTBY' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CAL_CHECKOUTBYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CAL_CHECKOUTDATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableCalendars.CAL_CHECKOUTDATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CAL_CHECKOUTDATE' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CAL_CHECKOUTDATEColumn] = value;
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
					return (DateTime)base[tableCalendars.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableCalendars.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CalendarUniqueIdToDuplicate
		{
			get
			{
				try
				{
					return (Guid)base[tableCalendars.CalendarUniqueIdToDuplicateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CalendarUniqueIdToDuplicate' in table 'Calendars' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendars.CalendarUniqueIdToDuplicateColumn] = value;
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
		public bool IsCAL_IS_STANDARD_CALNull()
		{
			return IsNull(tableCalendars.CAL_IS_STANDARD_CALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_IS_STANDARD_CALNull()
		{
			base[tableCalendars.CAL_IS_STANDARD_CALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_CHECKOUTBYNull()
		{
			return IsNull(tableCalendars.CAL_CHECKOUTBYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_CHECKOUTBYNull()
		{
			base[tableCalendars.CAL_CHECKOUTBYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCAL_CHECKOUTDATENull()
		{
			return IsNull(tableCalendars.CAL_CHECKOUTDATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCAL_CHECKOUTDATENull()
		{
			base[tableCalendars.CAL_CHECKOUTDATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableCalendars.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableCalendars.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableCalendars.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableCalendars.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCalendarUniqueIdToDuplicateNull()
		{
			return IsNull(tableCalendars.CalendarUniqueIdToDuplicateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCalendarUniqueIdToDuplicateNull()
		{
			base[tableCalendars.CalendarUniqueIdToDuplicateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow[] GetCalendarExceptionsRows()
		{
			if (base.Table.ChildRelations["CalendarCalendarExceptions"] == null)
			{
				return new CalendarExceptionsRow[0];
			}
			return (CalendarExceptionsRow[])GetChildRows(base.Table.ChildRelations["CalendarCalendarExceptions"]);
		}
	}

	public class CalendarExceptionsRow : DataRow
	{
		private CalendarExceptionsDataTable tableCalendarExceptions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CAL_UID
		{
			get
			{
				return (Guid)base[tableCalendarExceptions.CAL_UIDColumn];
			}
			set
			{
				base[tableCalendarExceptions.CAL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Name
		{
			get
			{
				try
				{
					return (string)base[tableCalendarExceptions.NameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Name' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.NameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime Start
		{
			get
			{
				try
				{
					return (DateTime)base[tableCalendarExceptions.StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime Finish
		{
			get
			{
				try
				{
					return (DateTime)base[tableCalendarExceptions.FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift1Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift1StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift1Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift1StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift1Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift1FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift1Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift1FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift2Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift2StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift2Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift2StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift2Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift2FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift2Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift2FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift3Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift3StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift3Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift3StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift3Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift3FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift3Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift3FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift4Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift4StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift4Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift4StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift4Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift4FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift4Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift4FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift5Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift5StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift5Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift5StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift5Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift5FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift5Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift5FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceType
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrenceTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrenceType' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceFrequency
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrenceFrequencyColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrenceFrequency' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceFrequencyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceDays
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrenceDaysColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrenceDays' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceDaysColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceMonthDay
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrenceMonthDayColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrenceMonthDay' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceMonthDayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceMonth
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrenceMonthColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrenceMonth' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrencePosition
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrencePositionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrencePosition' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrencePositionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarsRow CalendarsRow
		{
			get
			{
				return (CalendarsRow)GetParentRow(base.Table.ParentRelations["CalendarCalendarExceptions"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["CalendarCalendarExceptions"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalendarExceptionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCalendarExceptions = (CalendarExceptionsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNameNull()
		{
			return IsNull(tableCalendarExceptions.NameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNameNull()
		{
			base[tableCalendarExceptions.NameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsStartNull()
		{
			return IsNull(tableCalendarExceptions.StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetStartNull()
		{
			base[tableCalendarExceptions.StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFinishNull()
		{
			return IsNull(tableCalendarExceptions.FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFinishNull()
		{
			base[tableCalendarExceptions.FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift1StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift1StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift1StartNull()
		{
			base[tableCalendarExceptions.Shift1StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift1FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift1FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift1FinishNull()
		{
			base[tableCalendarExceptions.Shift1FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift2StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift2StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift2StartNull()
		{
			base[tableCalendarExceptions.Shift2StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift2FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift2FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift2FinishNull()
		{
			base[tableCalendarExceptions.Shift2FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift3StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift3StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift3StartNull()
		{
			base[tableCalendarExceptions.Shift3StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift3FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift3FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift3FinishNull()
		{
			base[tableCalendarExceptions.Shift3FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift4StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift4StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift4StartNull()
		{
			base[tableCalendarExceptions.Shift4StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift4FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift4FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift4FinishNull()
		{
			base[tableCalendarExceptions.Shift4FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift5StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift5StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift5StartNull()
		{
			base[tableCalendarExceptions.Shift5StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift5FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift5FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift5FinishNull()
		{
			base[tableCalendarExceptions.Shift5FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrenceTypeNull()
		{
			return IsNull(tableCalendarExceptions.RecurrenceTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrenceTypeNull()
		{
			base[tableCalendarExceptions.RecurrenceTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrenceFrequencyNull()
		{
			return IsNull(tableCalendarExceptions.RecurrenceFrequencyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrenceFrequencyNull()
		{
			base[tableCalendarExceptions.RecurrenceFrequencyColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrenceDaysNull()
		{
			return IsNull(tableCalendarExceptions.RecurrenceDaysColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrenceDaysNull()
		{
			base[tableCalendarExceptions.RecurrenceDaysColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrenceMonthDayNull()
		{
			return IsNull(tableCalendarExceptions.RecurrenceMonthDayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrenceMonthDayNull()
		{
			base[tableCalendarExceptions.RecurrenceMonthDayColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrenceMonthNull()
		{
			return IsNull(tableCalendarExceptions.RecurrenceMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrenceMonthNull()
		{
			base[tableCalendarExceptions.RecurrenceMonthColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrencePositionNull()
		{
			return IsNull(tableCalendarExceptions.RecurrencePositionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrencePositionNull()
		{
			base[tableCalendarExceptions.RecurrencePositionColumn] = Convert.DBNull;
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
	public class CalendarExceptionsRowChangeEvent : EventArgs
	{
		private CalendarExceptionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRowChangeEvent(CalendarExceptionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private CalendarsDataTable tableCalendars;

	private CalendarExceptionsDataTable tableCalendarExceptions;

	private DataRelation relationCalendarCalendarExceptions;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CalendarsDataTable Calendars => tableCalendars;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CalendarExceptionsDataTable CalendarExceptions => tableCalendarExceptions;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Calendars, "CAL_IS_STANDARD_CAL", "CREATED_DATE", "CAL_CHECKOUTDATE", "CalendarUniqueIdToDuplicate", "CAL_UID", "CAL_CHECKOUTBY", "MOD_DATE", "CAL_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CalendarExceptions, "Shift1Start", "RecurrenceMonth", "RecurrenceFrequency", "RecurrenceType", "Start", "Shift4Start", "Shift3Finish", "RecurrencePosition", "RecurrenceMonthDay", "Shift1Finish", "RecurrenceDays", "Finish", "Shift2Start", "Shift3Start", "CAL_UID", "Shift5Start", "Name", "Shift4Finish", "Shift2Finish", "Shift5Finish");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CalendarDataSet()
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
	protected CalendarDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Calendars"] != null)
			{
				base.Tables.Add(new CalendarsDataTable(dataSet.Tables["Calendars"]));
			}
			if (dataSet.Tables["CalendarExceptions"] != null)
			{
				base.Tables.Add(new CalendarExceptionsDataTable(dataSet.Tables["CalendarExceptions"]));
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
		CalendarDataSet calendarDataSet = (CalendarDataSet)base.Clone();
		calendarDataSet.InitVars();
		calendarDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return calendarDataSet;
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
			if (dataSet.Tables["Calendars"] != null)
			{
				base.Tables.Add(new CalendarsDataTable(dataSet.Tables["Calendars"]));
			}
			if (dataSet.Tables["CalendarExceptions"] != null)
			{
				base.Tables.Add(new CalendarExceptionsDataTable(dataSet.Tables["CalendarExceptions"]));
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
		tableCalendars = (CalendarsDataTable)base.Tables["Calendars"];
		if (initTable && tableCalendars != null)
		{
			tableCalendars.InitVars();
		}
		tableCalendarExceptions = (CalendarExceptionsDataTable)base.Tables["CalendarExceptions"];
		if (initTable && tableCalendarExceptions != null)
		{
			tableCalendarExceptions.InitVars();
		}
		relationCalendarCalendarExceptions = Relations["CalendarCalendarExceptions"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "CalendarDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CalendarExceptionDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableCalendars = new CalendarsDataTable();
		base.Tables.Add(tableCalendars);
		tableCalendarExceptions = new CalendarExceptionsDataTable();
		base.Tables.Add(tableCalendarExceptions);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("CalendarCalendarExceptions", new DataColumn[1] { tableCalendars.CAL_UIDColumn }, new DataColumn[1] { tableCalendarExceptions.CAL_UIDColumn });
		tableCalendarExceptions.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationCalendarCalendarExceptions = new DataRelation("CalendarCalendarExceptions", new DataColumn[1] { tableCalendars.CAL_UIDColumn }, new DataColumn[1] { tableCalendarExceptions.CAL_UIDColumn }, createConstraints: false);
		Relations.Add(relationCalendarCalendarExceptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCalendars()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCalendarExceptions()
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
		CalendarDataSet calendarDataSet = new CalendarDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = calendarDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = calendarDataSet.GetSchemaSerializable();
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
