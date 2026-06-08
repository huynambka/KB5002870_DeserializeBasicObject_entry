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
[XmlRoot("ReportingTaskBudgetBaselineTimephasedDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingTaskBudgetBaselineTimephasedDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskTimephasedBaselineDataRowChangeEventHandler(object sender, TaskTimephasedBaselineDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TaskTimephasedBaselineDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnProjectUID;

		private DataColumn columnTaskUID;

		private DataColumn columnTimeByDay;

		private DataColumn columnBaselineNumber;

		private DataColumn columnTaskBaselineBudgetCost;

		private DataColumn columnTaskBaselineBudgetWork;

		private DataColumn columnTaskBaselineBudgetModifiedDate;

		private DataColumn columnFiscalPeriodUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimeByDayColumn => columnTimeByDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BaselineNumberColumn => columnBaselineNumber;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineBudgetCostColumn => columnTaskBaselineBudgetCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineBudgetWorkColumn => columnTaskBaselineBudgetWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineBudgetModifiedDateColumn => columnTaskBaselineBudgetModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FiscalPeriodUIDColumn => columnFiscalPeriodUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskTimephasedBaselineDataRow this[int index] => (TaskTimephasedBaselineDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskTimephasedBaselineDataRowChangeEventHandler TaskTimephasedBaselineDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskTimephasedBaselineDataRowChangeEventHandler TaskTimephasedBaselineDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskTimephasedBaselineDataRowChangeEventHandler TaskTimephasedBaselineDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskTimephasedBaselineDataRowChangeEventHandler TaskTimephasedBaselineDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskTimephasedBaselineDataDataTable()
		{
			base.TableName = "TaskTimephasedBaselineData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskTimephasedBaselineDataDataTable(DataTable table)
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
		protected TaskTimephasedBaselineDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTaskTimephasedBaselineDataRow(TaskTimephasedBaselineDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskTimephasedBaselineDataRow AddTaskTimephasedBaselineDataRow(Guid ProjectUID, Guid TaskUID, DateTime TimeByDay, int BaselineNumber, decimal TaskBaselineBudgetCost, decimal TaskBaselineBudgetWork, DateTime TaskBaselineBudgetModifiedDate, Guid FiscalPeriodUID)
		{
			TaskTimephasedBaselineDataRow taskTimephasedBaselineDataRow = (TaskTimephasedBaselineDataRow)NewRow();
			object[] itemArray = new object[8] { ProjectUID, TaskUID, TimeByDay, BaselineNumber, TaskBaselineBudgetCost, TaskBaselineBudgetWork, TaskBaselineBudgetModifiedDate, FiscalPeriodUID };
			taskTimephasedBaselineDataRow.ItemArray = itemArray;
			base.Rows.Add(taskTimephasedBaselineDataRow);
			return taskTimephasedBaselineDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskTimephasedBaselineDataRow FindByTaskUIDTimeByDayBaselineNumber(Guid TaskUID, DateTime TimeByDay, int BaselineNumber)
		{
			return (TaskTimephasedBaselineDataRow)base.Rows.Find(new object[3] { TaskUID, TimeByDay, BaselineNumber });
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
			TaskTimephasedBaselineDataDataTable taskTimephasedBaselineDataDataTable = (TaskTimephasedBaselineDataDataTable)base.Clone();
			taskTimephasedBaselineDataDataTable.InitVars();
			return taskTimephasedBaselineDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TaskTimephasedBaselineDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnProjectUID = base.Columns["ProjectUID"];
			columnTaskUID = base.Columns["TaskUID"];
			columnTimeByDay = base.Columns["TimeByDay"];
			columnBaselineNumber = base.Columns["BaselineNumber"];
			columnTaskBaselineBudgetCost = base.Columns["TaskBaselineBudgetCost"];
			columnTaskBaselineBudgetWork = base.Columns["TaskBaselineBudgetWork"];
			columnTaskBaselineBudgetModifiedDate = base.Columns["TaskBaselineBudgetModifiedDate"];
			columnFiscalPeriodUID = base.Columns["FiscalPeriodUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnTimeByDay = new DataColumn("TimeByDay", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimeByDay);
			columnBaselineNumber = new DataColumn("BaselineNumber", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnBaselineNumber);
			columnTaskBaselineBudgetCost = new DataColumn("TaskBaselineBudgetCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineBudgetCost);
			columnTaskBaselineBudgetWork = new DataColumn("TaskBaselineBudgetWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineBudgetWork);
			columnTaskBaselineBudgetModifiedDate = new DataColumn("TaskBaselineBudgetModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineBudgetModifiedDate);
			columnFiscalPeriodUID = new DataColumn("FiscalPeriodUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFiscalPeriodUID);
			base.Constraints.Add(new UniqueConstraint("ReportingTaskBudgetBaselineTimephasedDataSetKey1", new DataColumn[3] { columnTaskUID, columnTimeByDay, columnBaselineNumber }, isPrimaryKey: true));
			columnTaskUID.AllowDBNull = false;
			columnTimeByDay.AllowDBNull = false;
			columnBaselineNumber.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskTimephasedBaselineDataRow NewTaskTimephasedBaselineDataRow()
		{
			return (TaskTimephasedBaselineDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TaskTimephasedBaselineDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TaskTimephasedBaselineDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TaskTimephasedBaselineDataRowChanged != null)
			{
				this.TaskTimephasedBaselineDataRowChanged(this, new TaskTimephasedBaselineDataRowChangeEvent((TaskTimephasedBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TaskTimephasedBaselineDataRowChanging != null)
			{
				this.TaskTimephasedBaselineDataRowChanging(this, new TaskTimephasedBaselineDataRowChangeEvent((TaskTimephasedBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TaskTimephasedBaselineDataRowDeleted != null)
			{
				this.TaskTimephasedBaselineDataRowDeleted(this, new TaskTimephasedBaselineDataRowChangeEvent((TaskTimephasedBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TaskTimephasedBaselineDataRowDeleting != null)
			{
				this.TaskTimephasedBaselineDataRowDeleting(this, new TaskTimephasedBaselineDataRowChangeEvent((TaskTimephasedBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTaskTimephasedBaselineDataRow(TaskTimephasedBaselineDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTaskBudgetBaselineTimephasedDataSet reportingTaskBudgetBaselineTimephasedDataSet = new ReportingTaskBudgetBaselineTimephasedDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTaskBudgetBaselineTimephasedDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskTimephasedBaselineDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTaskBudgetBaselineTimephasedDataSet.GetSchemaSerializable();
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

	public class TaskTimephasedBaselineDataRow : DataRow
	{
		private TaskTimephasedBaselineDataDataTable tableTaskTimephasedBaselineData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskTimephasedBaselineData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'TaskTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskTimephasedBaselineData.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TaskUID
		{
			get
			{
				return (Guid)base[tableTaskTimephasedBaselineData.TaskUIDColumn];
			}
			set
			{
				base[tableTaskTimephasedBaselineData.TaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TimeByDay
		{
			get
			{
				return (DateTime)base[tableTaskTimephasedBaselineData.TimeByDayColumn];
			}
			set
			{
				base[tableTaskTimephasedBaselineData.TimeByDayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int BaselineNumber
		{
			get
			{
				return (int)base[tableTaskTimephasedBaselineData.BaselineNumberColumn];
			}
			set
			{
				base[tableTaskTimephasedBaselineData.BaselineNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBaselineBudgetCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskTimephasedBaselineData.TaskBaselineBudgetCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineBudgetCost' in table 'TaskTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskTimephasedBaselineData.TaskBaselineBudgetCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBaselineBudgetWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskTimephasedBaselineData.TaskBaselineBudgetWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineBudgetWork' in table 'TaskTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskTimephasedBaselineData.TaskBaselineBudgetWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskBaselineBudgetModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskTimephasedBaselineData.TaskBaselineBudgetModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineBudgetModifiedDate' in table 'TaskTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskTimephasedBaselineData.TaskBaselineBudgetModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FiscalPeriodUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskTimephasedBaselineData.FiscalPeriodUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FiscalPeriodUID' in table 'TaskTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskTimephasedBaselineData.FiscalPeriodUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskTimephasedBaselineDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTaskTimephasedBaselineData = (TaskTimephasedBaselineDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableTaskTimephasedBaselineData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableTaskTimephasedBaselineData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineBudgetCostNull()
		{
			return IsNull(tableTaskTimephasedBaselineData.TaskBaselineBudgetCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineBudgetCostNull()
		{
			base[tableTaskTimephasedBaselineData.TaskBaselineBudgetCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineBudgetWorkNull()
		{
			return IsNull(tableTaskTimephasedBaselineData.TaskBaselineBudgetWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineBudgetWorkNull()
		{
			base[tableTaskTimephasedBaselineData.TaskBaselineBudgetWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineBudgetModifiedDateNull()
		{
			return IsNull(tableTaskTimephasedBaselineData.TaskBaselineBudgetModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineBudgetModifiedDateNull()
		{
			base[tableTaskTimephasedBaselineData.TaskBaselineBudgetModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFiscalPeriodUIDNull()
		{
			return IsNull(tableTaskTimephasedBaselineData.FiscalPeriodUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFiscalPeriodUIDNull()
		{
			base[tableTaskTimephasedBaselineData.FiscalPeriodUIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TaskTimephasedBaselineDataRowChangeEvent : EventArgs
	{
		private TaskTimephasedBaselineDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskTimephasedBaselineDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskTimephasedBaselineDataRowChangeEvent(TaskTimephasedBaselineDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TaskTimephasedBaselineDataDataTable tableTaskTimephasedBaselineData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskTimephasedBaselineDataDataTable TaskTimephasedBaselineData => tableTaskTimephasedBaselineData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TaskTimephasedBaselineData, "FiscalPeriodUID", "TaskBaselineBudgetWork", "TaskBaselineBudgetModifiedDate", "TaskBaselineBudgetCost", "TaskUID", "ProjectUID", "TimeByDay", "BaselineNumber");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingTaskBudgetBaselineTimephasedDataSet()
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
	protected ReportingTaskBudgetBaselineTimephasedDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["TaskTimephasedBaselineData"] != null)
			{
				base.Tables.Add(new TaskTimephasedBaselineDataDataTable(dataSet.Tables["TaskTimephasedBaselineData"]));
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
		ReportingTaskBudgetBaselineTimephasedDataSet reportingTaskBudgetBaselineTimephasedDataSet = (ReportingTaskBudgetBaselineTimephasedDataSet)base.Clone();
		reportingTaskBudgetBaselineTimephasedDataSet.InitVars();
		reportingTaskBudgetBaselineTimephasedDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingTaskBudgetBaselineTimephasedDataSet;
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
			if (dataSet.Tables["TaskTimephasedBaselineData"] != null)
			{
				base.Tables.Add(new TaskTimephasedBaselineDataDataTable(dataSet.Tables["TaskTimephasedBaselineData"]));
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
		tableTaskTimephasedBaselineData = (TaskTimephasedBaselineDataDataTable)base.Tables["TaskTimephasedBaselineData"];
		if (initTable && tableTaskTimephasedBaselineData != null)
		{
			tableTaskTimephasedBaselineData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingTaskBudgetBaselineTimephasedDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingTaskBudgetBaselineTimephasedDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTaskTimephasedBaselineData = new TaskTimephasedBaselineDataDataTable();
		base.Tables.Add(tableTaskTimephasedBaselineData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTaskTimephasedBaselineData()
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
		ReportingTaskBudgetBaselineTimephasedDataSet reportingTaskBudgetBaselineTimephasedDataSet = new ReportingTaskBudgetBaselineTimephasedDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingTaskBudgetBaselineTimephasedDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingTaskBudgetBaselineTimephasedDataSet.GetSchemaSerializable();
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
