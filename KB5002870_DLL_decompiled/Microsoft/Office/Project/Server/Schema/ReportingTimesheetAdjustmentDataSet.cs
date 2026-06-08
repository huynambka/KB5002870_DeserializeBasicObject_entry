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
[XmlRoot("ReportingTimesheetAdjustmentDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingTimesheetAdjustmentDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetAdjustmentDataRowChangeEventHandler(object sender, TimesheetAdjustmentDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TimesheetAdjustmentDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnAdjustmentUID;

		private DataColumn columnTimesheetLineUID;

		private DataColumn columnTimeByDay;

		private DataColumn columnSubmitterResourceUID;

		private DataColumn columnSubmitterResourceName;

		private DataColumn columnCreatedDate;

		private DataColumn columnTimesheetLineModifiedDate;

		private DataColumn columnActualWorkBillableAdd;

		private DataColumn columnActualWorkNonBillableAdd;

		private DataColumn columnActualOvertimeWorkBillableAdd;

		private DataColumn columnActualOvertimeWorkNonBillableAdd;

		private DataColumn columnActualWorkBillableDel;

		private DataColumn columnActualWorkNonBillableDel;

		private DataColumn columnActualOvertimeWorkBillableDel;

		private DataColumn columnActualOvertimeWorkNonBillableDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AdjustmentUIDColumn => columnAdjustmentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineUIDColumn => columnTimesheetLineUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimeByDayColumn => columnTimeByDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SubmitterResourceUIDColumn => columnSubmitterResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SubmitterResourceNameColumn => columnSubmitterResourceName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CreatedDateColumn => columnCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineModifiedDateColumn => columnTimesheetLineModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkBillableAddColumn => columnActualWorkBillableAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkNonBillableAddColumn => columnActualWorkNonBillableAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkBillableAddColumn => columnActualOvertimeWorkBillableAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkNonBillableAddColumn => columnActualOvertimeWorkNonBillableAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkBillableDelColumn => columnActualWorkBillableDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkNonBillableDelColumn => columnActualWorkNonBillableDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkBillableDelColumn => columnActualOvertimeWorkBillableDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkNonBillableDelColumn => columnActualOvertimeWorkNonBillableDel;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustmentDataRow this[int index] => (TimesheetAdjustmentDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetAdjustmentDataRowChangeEventHandler TimesheetAdjustmentDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetAdjustmentDataRowChangeEventHandler TimesheetAdjustmentDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetAdjustmentDataRowChangeEventHandler TimesheetAdjustmentDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetAdjustmentDataRowChangeEventHandler TimesheetAdjustmentDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustmentDataDataTable()
		{
			base.TableName = "TimesheetAdjustmentData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetAdjustmentDataDataTable(DataTable table)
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
		protected TimesheetAdjustmentDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimesheetAdjustmentDataRow(TimesheetAdjustmentDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustmentDataRow AddTimesheetAdjustmentDataRow(Guid AdjustmentUID, Guid TimesheetLineUID, DateTime TimeByDay, Guid SubmitterResourceUID, string SubmitterResourceName, DateTime CreatedDate, DateTime TimesheetLineModifiedDate, decimal ActualWorkBillableAdd, decimal ActualWorkNonBillableAdd, decimal ActualOvertimeWorkBillableAdd, decimal ActualOvertimeWorkNonBillableAdd, decimal ActualWorkBillableDel, decimal ActualWorkNonBillableDel, decimal ActualOvertimeWorkBillableDel, decimal ActualOvertimeWorkNonBillableDel)
		{
			TimesheetAdjustmentDataRow timesheetAdjustmentDataRow = (TimesheetAdjustmentDataRow)NewRow();
			object[] itemArray = new object[15]
			{
				AdjustmentUID, TimesheetLineUID, TimeByDay, SubmitterResourceUID, SubmitterResourceName, CreatedDate, TimesheetLineModifiedDate, ActualWorkBillableAdd, ActualWorkNonBillableAdd, ActualOvertimeWorkBillableAdd,
				ActualOvertimeWorkNonBillableAdd, ActualWorkBillableDel, ActualWorkNonBillableDel, ActualOvertimeWorkBillableDel, ActualOvertimeWorkNonBillableDel
			};
			timesheetAdjustmentDataRow.ItemArray = itemArray;
			base.Rows.Add(timesheetAdjustmentDataRow);
			return timesheetAdjustmentDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustmentDataRow FindByAdjustmentUIDTimesheetLineUIDTimeByDay(Guid AdjustmentUID, Guid TimesheetLineUID, DateTime TimeByDay)
		{
			return (TimesheetAdjustmentDataRow)base.Rows.Find(new object[3] { AdjustmentUID, TimesheetLineUID, TimeByDay });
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
			TimesheetAdjustmentDataDataTable timesheetAdjustmentDataDataTable = (TimesheetAdjustmentDataDataTable)base.Clone();
			timesheetAdjustmentDataDataTable.InitVars();
			return timesheetAdjustmentDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimesheetAdjustmentDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnAdjustmentUID = base.Columns["AdjustmentUID"];
			columnTimesheetLineUID = base.Columns["TimesheetLineUID"];
			columnTimeByDay = base.Columns["TimeByDay"];
			columnSubmitterResourceUID = base.Columns["SubmitterResourceUID"];
			columnSubmitterResourceName = base.Columns["SubmitterResourceName"];
			columnCreatedDate = base.Columns["CreatedDate"];
			columnTimesheetLineModifiedDate = base.Columns["TimesheetLineModifiedDate"];
			columnActualWorkBillableAdd = base.Columns["ActualWorkBillableAdd"];
			columnActualWorkNonBillableAdd = base.Columns["ActualWorkNonBillableAdd"];
			columnActualOvertimeWorkBillableAdd = base.Columns["ActualOvertimeWorkBillableAdd"];
			columnActualOvertimeWorkNonBillableAdd = base.Columns["ActualOvertimeWorkNonBillableAdd"];
			columnActualWorkBillableDel = base.Columns["ActualWorkBillableDel"];
			columnActualWorkNonBillableDel = base.Columns["ActualWorkNonBillableDel"];
			columnActualOvertimeWorkBillableDel = base.Columns["ActualOvertimeWorkBillableDel"];
			columnActualOvertimeWorkNonBillableDel = base.Columns["ActualOvertimeWorkNonBillableDel"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnAdjustmentUID = new DataColumn("AdjustmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAdjustmentUID);
			columnTimesheetLineUID = new DataColumn("TimesheetLineUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineUID);
			columnTimeByDay = new DataColumn("TimeByDay", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimeByDay);
			columnSubmitterResourceUID = new DataColumn("SubmitterResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSubmitterResourceUID);
			columnSubmitterResourceName = new DataColumn("SubmitterResourceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSubmitterResourceName);
			columnCreatedDate = new DataColumn("CreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCreatedDate);
			columnTimesheetLineModifiedDate = new DataColumn("TimesheetLineModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineModifiedDate);
			columnActualWorkBillableAdd = new DataColumn("ActualWorkBillableAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkBillableAdd);
			columnActualWorkNonBillableAdd = new DataColumn("ActualWorkNonBillableAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkNonBillableAdd);
			columnActualOvertimeWorkBillableAdd = new DataColumn("ActualOvertimeWorkBillableAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkBillableAdd);
			columnActualOvertimeWorkNonBillableAdd = new DataColumn("ActualOvertimeWorkNonBillableAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkNonBillableAdd);
			columnActualWorkBillableDel = new DataColumn("ActualWorkBillableDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkBillableDel);
			columnActualWorkNonBillableDel = new DataColumn("ActualWorkNonBillableDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkNonBillableDel);
			columnActualOvertimeWorkBillableDel = new DataColumn("ActualOvertimeWorkBillableDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkBillableDel);
			columnActualOvertimeWorkNonBillableDel = new DataColumn("ActualOvertimeWorkNonBillableDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkNonBillableDel);
			base.Constraints.Add(new UniqueConstraint("ReportingTimesheetAdjustmentDataSetKey1", new DataColumn[3] { columnAdjustmentUID, columnTimesheetLineUID, columnTimeByDay }, isPrimaryKey: true));
			columnAdjustmentUID.AllowDBNull = false;
			columnTimesheetLineUID.AllowDBNull = false;
			columnTimeByDay.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustmentDataRow NewTimesheetAdjustmentDataRow()
		{
			return (TimesheetAdjustmentDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimesheetAdjustmentDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimesheetAdjustmentDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimesheetAdjustmentDataRowChanged != null)
			{
				this.TimesheetAdjustmentDataRowChanged(this, new TimesheetAdjustmentDataRowChangeEvent((TimesheetAdjustmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimesheetAdjustmentDataRowChanging != null)
			{
				this.TimesheetAdjustmentDataRowChanging(this, new TimesheetAdjustmentDataRowChangeEvent((TimesheetAdjustmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimesheetAdjustmentDataRowDeleted != null)
			{
				this.TimesheetAdjustmentDataRowDeleted(this, new TimesheetAdjustmentDataRowChangeEvent((TimesheetAdjustmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimesheetAdjustmentDataRowDeleting != null)
			{
				this.TimesheetAdjustmentDataRowDeleting(this, new TimesheetAdjustmentDataRowChangeEvent((TimesheetAdjustmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimesheetAdjustmentDataRow(TimesheetAdjustmentDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTimesheetAdjustmentDataSet reportingTimesheetAdjustmentDataSet = new ReportingTimesheetAdjustmentDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTimesheetAdjustmentDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetAdjustmentDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTimesheetAdjustmentDataSet.GetSchemaSerializable();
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

	public class TimesheetAdjustmentDataRow : DataRow
	{
		private TimesheetAdjustmentDataDataTable tableTimesheetAdjustmentData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AdjustmentUID
		{
			get
			{
				return (Guid)base[tableTimesheetAdjustmentData.AdjustmentUIDColumn];
			}
			set
			{
				base[tableTimesheetAdjustmentData.AdjustmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TimesheetLineUID
		{
			get
			{
				return (Guid)base[tableTimesheetAdjustmentData.TimesheetLineUIDColumn];
			}
			set
			{
				base[tableTimesheetAdjustmentData.TimesheetLineUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TimeByDay
		{
			get
			{
				return (DateTime)base[tableTimesheetAdjustmentData.TimeByDayColumn];
			}
			set
			{
				base[tableTimesheetAdjustmentData.TimeByDayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SubmitterResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetAdjustmentData.SubmitterResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SubmitterResourceUID' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.SubmitterResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SubmitterResourceName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetAdjustmentData.SubmitterResourceNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SubmitterResourceName' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.SubmitterResourceNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheetAdjustmentData.CreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CreatedDate' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.CreatedDateColumn] = value;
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
					return (DateTime)base[tableTimesheetAdjustmentData.TimesheetLineModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineModifiedDate' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.TimesheetLineModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkBillableAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustmentData.ActualWorkBillableAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkBillableAdd' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.ActualWorkBillableAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkNonBillableAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustmentData.ActualWorkNonBillableAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkNonBillableAdd' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.ActualWorkNonBillableAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkBillableAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustmentData.ActualOvertimeWorkBillableAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkBillableAdd' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.ActualOvertimeWorkBillableAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkNonBillableAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustmentData.ActualOvertimeWorkNonBillableAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkNonBillableAdd' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.ActualOvertimeWorkNonBillableAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkBillableDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustmentData.ActualWorkBillableDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkBillableDel' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.ActualWorkBillableDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkNonBillableDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustmentData.ActualWorkNonBillableDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkNonBillableDel' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.ActualWorkNonBillableDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkBillableDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustmentData.ActualOvertimeWorkBillableDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkBillableDel' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.ActualOvertimeWorkBillableDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkNonBillableDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustmentData.ActualOvertimeWorkNonBillableDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkNonBillableDel' in table 'TimesheetAdjustmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustmentData.ActualOvertimeWorkNonBillableDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetAdjustmentDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimesheetAdjustmentData = (TimesheetAdjustmentDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSubmitterResourceUIDNull()
		{
			return IsNull(tableTimesheetAdjustmentData.SubmitterResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSubmitterResourceUIDNull()
		{
			base[tableTimesheetAdjustmentData.SubmitterResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSubmitterResourceNameNull()
		{
			return IsNull(tableTimesheetAdjustmentData.SubmitterResourceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSubmitterResourceNameNull()
		{
			base[tableTimesheetAdjustmentData.SubmitterResourceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCreatedDateNull()
		{
			return IsNull(tableTimesheetAdjustmentData.CreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCreatedDateNull()
		{
			base[tableTimesheetAdjustmentData.CreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineModifiedDateNull()
		{
			return IsNull(tableTimesheetAdjustmentData.TimesheetLineModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineModifiedDateNull()
		{
			base[tableTimesheetAdjustmentData.TimesheetLineModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkBillableAddNull()
		{
			return IsNull(tableTimesheetAdjustmentData.ActualWorkBillableAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkBillableAddNull()
		{
			base[tableTimesheetAdjustmentData.ActualWorkBillableAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkNonBillableAddNull()
		{
			return IsNull(tableTimesheetAdjustmentData.ActualWorkNonBillableAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkNonBillableAddNull()
		{
			base[tableTimesheetAdjustmentData.ActualWorkNonBillableAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkBillableAddNull()
		{
			return IsNull(tableTimesheetAdjustmentData.ActualOvertimeWorkBillableAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkBillableAddNull()
		{
			base[tableTimesheetAdjustmentData.ActualOvertimeWorkBillableAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkNonBillableAddNull()
		{
			return IsNull(tableTimesheetAdjustmentData.ActualOvertimeWorkNonBillableAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkNonBillableAddNull()
		{
			base[tableTimesheetAdjustmentData.ActualOvertimeWorkNonBillableAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkBillableDelNull()
		{
			return IsNull(tableTimesheetAdjustmentData.ActualWorkBillableDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkBillableDelNull()
		{
			base[tableTimesheetAdjustmentData.ActualWorkBillableDelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkNonBillableDelNull()
		{
			return IsNull(tableTimesheetAdjustmentData.ActualWorkNonBillableDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkNonBillableDelNull()
		{
			base[tableTimesheetAdjustmentData.ActualWorkNonBillableDelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkBillableDelNull()
		{
			return IsNull(tableTimesheetAdjustmentData.ActualOvertimeWorkBillableDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkBillableDelNull()
		{
			base[tableTimesheetAdjustmentData.ActualOvertimeWorkBillableDelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkNonBillableDelNull()
		{
			return IsNull(tableTimesheetAdjustmentData.ActualOvertimeWorkNonBillableDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkNonBillableDelNull()
		{
			base[tableTimesheetAdjustmentData.ActualOvertimeWorkNonBillableDelColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TimesheetAdjustmentDataRowChangeEvent : EventArgs
	{
		private TimesheetAdjustmentDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustmentDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustmentDataRowChangeEvent(TimesheetAdjustmentDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TimesheetAdjustmentDataDataTable tableTimesheetAdjustmentData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetAdjustmentDataDataTable TimesheetAdjustmentData => tableTimesheetAdjustmentData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimesheetAdjustmentData, "ActualOvertimeWorkNonBillableDel", "ActualWorkNonBillableAdd", "TimesheetLineModifiedDate", "ActualOvertimeWorkBillableDel", "CreatedDate", "ActualWorkBillableDel", "ActualOvertimeWorkNonBillableAdd", "AdjustmentUID", "SubmitterResourceName", "TimeByDay", "ActualWorkBillableAdd", "SubmitterResourceUID", "ActualWorkNonBillableDel", "ActualOvertimeWorkBillableAdd", "TimesheetLineUID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingTimesheetAdjustmentDataSet()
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
	protected ReportingTimesheetAdjustmentDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["TimesheetAdjustmentData"] != null)
			{
				base.Tables.Add(new TimesheetAdjustmentDataDataTable(dataSet.Tables["TimesheetAdjustmentData"]));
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
		ReportingTimesheetAdjustmentDataSet reportingTimesheetAdjustmentDataSet = (ReportingTimesheetAdjustmentDataSet)base.Clone();
		reportingTimesheetAdjustmentDataSet.InitVars();
		reportingTimesheetAdjustmentDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingTimesheetAdjustmentDataSet;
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
			if (dataSet.Tables["TimesheetAdjustmentData"] != null)
			{
				base.Tables.Add(new TimesheetAdjustmentDataDataTable(dataSet.Tables["TimesheetAdjustmentData"]));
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
		tableTimesheetAdjustmentData = (TimesheetAdjustmentDataDataTable)base.Tables["TimesheetAdjustmentData"];
		if (initTable && tableTimesheetAdjustmentData != null)
		{
			tableTimesheetAdjustmentData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingTimesheetAdjustmentDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingTimesheetAdjustmentDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTimesheetAdjustmentData = new TimesheetAdjustmentDataDataTable();
		base.Tables.Add(tableTimesheetAdjustmentData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheetAdjustmentData()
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
		ReportingTimesheetAdjustmentDataSet reportingTimesheetAdjustmentDataSet = new ReportingTimesheetAdjustmentDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingTimesheetAdjustmentDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingTimesheetAdjustmentDataSet.GetSchemaSerializable();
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
