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
[XmlRoot("ReportingTimesheetActualDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingTimesheetActualDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetActualDataRowChangeEventHandler(object sender, TimesheetActualDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TimesheetActualDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTimesheetLineUID;

		private DataColumn columnTimeByDay;

		private DataColumn columnTimesheetLineStatus;

		private DataColumn columnActualWorkBillable;

		private DataColumn columnActualWorkNonBillable;

		private DataColumn columnActualOvertimeWorkBillable;

		private DataColumn columnActualOvertimeWorkNonBillable;

		private DataColumn columnPlannedWork;

		private DataColumn columnComment;

		private DataColumn columnTimesheetLineModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineUIDColumn => columnTimesheetLineUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimeByDayColumn => columnTimeByDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineStatusColumn => columnTimesheetLineStatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkBillableColumn => columnActualWorkBillable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkNonBillableColumn => columnActualWorkNonBillable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkBillableColumn => columnActualOvertimeWorkBillable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkNonBillableColumn => columnActualOvertimeWorkNonBillable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannedWorkColumn => columnPlannedWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentColumn => columnComment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineModifiedDateColumn => columnTimesheetLineModifiedDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualDataRow this[int index] => (TimesheetActualDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetActualDataRowChangeEventHandler TimesheetActualDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetActualDataRowChangeEventHandler TimesheetActualDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetActualDataRowChangeEventHandler TimesheetActualDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetActualDataRowChangeEventHandler TimesheetActualDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualDataDataTable()
		{
			base.TableName = "TimesheetActualData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetActualDataDataTable(DataTable table)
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
		protected TimesheetActualDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimesheetActualDataRow(TimesheetActualDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualDataRow AddTimesheetActualDataRow(Guid TimesheetLineUID, DateTime TimeByDay, decimal TimesheetLineStatus, decimal ActualWorkBillable, decimal ActualWorkNonBillable, decimal ActualOvertimeWorkBillable, decimal ActualOvertimeWorkNonBillable, decimal PlannedWork, string Comment, DateTime TimesheetLineModifiedDate)
		{
			TimesheetActualDataRow timesheetActualDataRow = (TimesheetActualDataRow)NewRow();
			object[] itemArray = new object[10] { TimesheetLineUID, TimeByDay, TimesheetLineStatus, ActualWorkBillable, ActualWorkNonBillable, ActualOvertimeWorkBillable, ActualOvertimeWorkNonBillable, PlannedWork, Comment, TimesheetLineModifiedDate };
			timesheetActualDataRow.ItemArray = itemArray;
			base.Rows.Add(timesheetActualDataRow);
			return timesheetActualDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualDataRow FindByTimesheetLineUIDTimeByDay(Guid TimesheetLineUID, DateTime TimeByDay)
		{
			return (TimesheetActualDataRow)base.Rows.Find(new object[2] { TimesheetLineUID, TimeByDay });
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
			TimesheetActualDataDataTable timesheetActualDataDataTable = (TimesheetActualDataDataTable)base.Clone();
			timesheetActualDataDataTable.InitVars();
			return timesheetActualDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimesheetActualDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTimesheetLineUID = base.Columns["TimesheetLineUID"];
			columnTimeByDay = base.Columns["TimeByDay"];
			columnTimesheetLineStatus = base.Columns["TimesheetLineStatus"];
			columnActualWorkBillable = base.Columns["ActualWorkBillable"];
			columnActualWorkNonBillable = base.Columns["ActualWorkNonBillable"];
			columnActualOvertimeWorkBillable = base.Columns["ActualOvertimeWorkBillable"];
			columnActualOvertimeWorkNonBillable = base.Columns["ActualOvertimeWorkNonBillable"];
			columnPlannedWork = base.Columns["PlannedWork"];
			columnComment = base.Columns["Comment"];
			columnTimesheetLineModifiedDate = base.Columns["TimesheetLineModifiedDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTimesheetLineUID = new DataColumn("TimesheetLineUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineUID);
			columnTimeByDay = new DataColumn("TimeByDay", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimeByDay);
			columnTimesheetLineStatus = new DataColumn("TimesheetLineStatus", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineStatus);
			columnActualWorkBillable = new DataColumn("ActualWorkBillable", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkBillable);
			columnActualWorkNonBillable = new DataColumn("ActualWorkNonBillable", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkNonBillable);
			columnActualOvertimeWorkBillable = new DataColumn("ActualOvertimeWorkBillable", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkBillable);
			columnActualOvertimeWorkNonBillable = new DataColumn("ActualOvertimeWorkNonBillable", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkNonBillable);
			columnPlannedWork = new DataColumn("PlannedWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPlannedWork);
			columnComment = new DataColumn("Comment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComment);
			columnTimesheetLineModifiedDate = new DataColumn("TimesheetLineModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineModifiedDate);
			base.Constraints.Add(new UniqueConstraint("ReportingTimesheetActualDataSetKey1", new DataColumn[2] { columnTimesheetLineUID, columnTimeByDay }, isPrimaryKey: true));
			columnTimesheetLineUID.AllowDBNull = false;
			columnTimeByDay.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualDataRow NewTimesheetActualDataRow()
		{
			return (TimesheetActualDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimesheetActualDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimesheetActualDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimesheetActualDataRowChanged != null)
			{
				this.TimesheetActualDataRowChanged(this, new TimesheetActualDataRowChangeEvent((TimesheetActualDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimesheetActualDataRowChanging != null)
			{
				this.TimesheetActualDataRowChanging(this, new TimesheetActualDataRowChangeEvent((TimesheetActualDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimesheetActualDataRowDeleted != null)
			{
				this.TimesheetActualDataRowDeleted(this, new TimesheetActualDataRowChangeEvent((TimesheetActualDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimesheetActualDataRowDeleting != null)
			{
				this.TimesheetActualDataRowDeleting(this, new TimesheetActualDataRowChangeEvent((TimesheetActualDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimesheetActualDataRow(TimesheetActualDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTimesheetActualDataSet reportingTimesheetActualDataSet = new ReportingTimesheetActualDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTimesheetActualDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetActualDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTimesheetActualDataSet.GetSchemaSerializable();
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

	public class TimesheetActualDataRow : DataRow
	{
		private TimesheetActualDataDataTable tableTimesheetActualData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TimesheetLineUID
		{
			get
			{
				return (Guid)base[tableTimesheetActualData.TimesheetLineUIDColumn];
			}
			set
			{
				base[tableTimesheetActualData.TimesheetLineUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TimeByDay
		{
			get
			{
				return (DateTime)base[tableTimesheetActualData.TimeByDayColumn];
			}
			set
			{
				base[tableTimesheetActualData.TimeByDayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TimesheetLineStatus
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualData.TimesheetLineStatusColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineStatus' in table 'TimesheetActualData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualData.TimesheetLineStatusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkBillable
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualData.ActualWorkBillableColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkBillable' in table 'TimesheetActualData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualData.ActualWorkBillableColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkNonBillable
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualData.ActualWorkNonBillableColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkNonBillable' in table 'TimesheetActualData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualData.ActualWorkNonBillableColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkBillable
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualData.ActualOvertimeWorkBillableColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkBillable' in table 'TimesheetActualData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualData.ActualOvertimeWorkBillableColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkNonBillable
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualData.ActualOvertimeWorkNonBillableColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkNonBillable' in table 'TimesheetActualData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualData.ActualOvertimeWorkNonBillableColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal PlannedWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualData.PlannedWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannedWork' in table 'TimesheetActualData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualData.PlannedWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Comment
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetActualData.CommentColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Comment' in table 'TimesheetActualData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualData.CommentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TimesheetLineModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheetActualData.TimesheetLineModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineModifiedDate' in table 'TimesheetActualData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualData.TimesheetLineModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetActualDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimesheetActualData = (TimesheetActualDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineStatusNull()
		{
			return IsNull(tableTimesheetActualData.TimesheetLineStatusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineStatusNull()
		{
			base[tableTimesheetActualData.TimesheetLineStatusColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkBillableNull()
		{
			return IsNull(tableTimesheetActualData.ActualWorkBillableColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkBillableNull()
		{
			base[tableTimesheetActualData.ActualWorkBillableColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkNonBillableNull()
		{
			return IsNull(tableTimesheetActualData.ActualWorkNonBillableColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkNonBillableNull()
		{
			base[tableTimesheetActualData.ActualWorkNonBillableColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkBillableNull()
		{
			return IsNull(tableTimesheetActualData.ActualOvertimeWorkBillableColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkBillableNull()
		{
			base[tableTimesheetActualData.ActualOvertimeWorkBillableColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkNonBillableNull()
		{
			return IsNull(tableTimesheetActualData.ActualOvertimeWorkNonBillableColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkNonBillableNull()
		{
			base[tableTimesheetActualData.ActualOvertimeWorkNonBillableColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannedWorkNull()
		{
			return IsNull(tableTimesheetActualData.PlannedWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannedWorkNull()
		{
			base[tableTimesheetActualData.PlannedWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCommentNull()
		{
			return IsNull(tableTimesheetActualData.CommentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCommentNull()
		{
			base[tableTimesheetActualData.CommentColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineModifiedDateNull()
		{
			return IsNull(tableTimesheetActualData.TimesheetLineModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineModifiedDateNull()
		{
			base[tableTimesheetActualData.TimesheetLineModifiedDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TimesheetActualDataRowChangeEvent : EventArgs
	{
		private TimesheetActualDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualDataRowChangeEvent(TimesheetActualDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TimesheetActualDataDataTable tableTimesheetActualData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetActualDataDataTable TimesheetActualData => tableTimesheetActualData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimesheetActualData, "ActualOvertimeWorkNonBillable", "ActualWorkBillable", "ActualWorkNonBillable", "Comment", "TimesheetLineModifiedDate", "PlannedWork", "TimeByDay", "ActualOvertimeWorkBillable", "TimesheetLineUID", "TimesheetLineStatus");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingTimesheetActualDataSet()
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
	protected ReportingTimesheetActualDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["TimesheetActualData"] != null)
			{
				base.Tables.Add(new TimesheetActualDataDataTable(dataSet.Tables["TimesheetActualData"]));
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
		ReportingTimesheetActualDataSet reportingTimesheetActualDataSet = (ReportingTimesheetActualDataSet)base.Clone();
		reportingTimesheetActualDataSet.InitVars();
		reportingTimesheetActualDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingTimesheetActualDataSet;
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
			if (dataSet.Tables["TimesheetActualData"] != null)
			{
				base.Tables.Add(new TimesheetActualDataDataTable(dataSet.Tables["TimesheetActualData"]));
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
		tableTimesheetActualData = (TimesheetActualDataDataTable)base.Tables["TimesheetActualData"];
		if (initTable && tableTimesheetActualData != null)
		{
			tableTimesheetActualData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingTimesheetActualDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingTimesheetActualDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTimesheetActualData = new TimesheetActualDataDataTable();
		base.Tables.Add(tableTimesheetActualData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheetActualData()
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
		ReportingTimesheetActualDataSet reportingTimesheetActualDataSet = new ReportingTimesheetActualDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingTimesheetActualDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingTimesheetActualDataSet.GetSchemaSerializable();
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
