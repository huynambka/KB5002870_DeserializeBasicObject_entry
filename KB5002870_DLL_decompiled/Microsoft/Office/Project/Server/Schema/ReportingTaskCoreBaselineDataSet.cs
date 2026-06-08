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
[XmlRoot("ReportingTaskCoreBaselineDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingTaskCoreBaselineDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskBaselineDataRowChangeEventHandler(object sender, TaskBaselineDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TaskBaselineDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnBaselineNumber;

		private DataColumn columnTaskUID;

		private DataColumn columnProjectUID;

		private DataColumn columnTaskBaselineCost;

		private DataColumn columnTaskBaselineFixedCost;

		private DataColumn columnTaskBaselineWork;

		private DataColumn columnTaskBaselineStartDate;

		private DataColumn columnTaskBaselineStartDateString;

		private DataColumn columnTaskBaselineFinishDate;

		private DataColumn columnTaskBaselineFinishDateString;

		private DataColumn columnTaskBaselineDuration;

		private DataColumn columnTaskBaselineDurationString;

		private DataColumn columnTaskBaselineModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BaselineNumberColumn => columnBaselineNumber;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineCostColumn => columnTaskBaselineCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineFixedCostColumn => columnTaskBaselineFixedCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineWorkColumn => columnTaskBaselineWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineStartDateColumn => columnTaskBaselineStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineStartDateStringColumn => columnTaskBaselineStartDateString;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineFinishDateColumn => columnTaskBaselineFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineFinishDateStringColumn => columnTaskBaselineFinishDateString;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineDurationColumn => columnTaskBaselineDuration;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineDurationStringColumn => columnTaskBaselineDurationString;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBaselineModifiedDateColumn => columnTaskBaselineModifiedDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskBaselineDataRow this[int index] => (TaskBaselineDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskBaselineDataRowChangeEventHandler TaskBaselineDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskBaselineDataRowChangeEventHandler TaskBaselineDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskBaselineDataRowChangeEventHandler TaskBaselineDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskBaselineDataRowChangeEventHandler TaskBaselineDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskBaselineDataDataTable()
		{
			base.TableName = "TaskBaselineData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskBaselineDataDataTable(DataTable table)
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
		protected TaskBaselineDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTaskBaselineDataRow(TaskBaselineDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskBaselineDataRow AddTaskBaselineDataRow(int BaselineNumber, Guid TaskUID, Guid ProjectUID, decimal TaskBaselineCost, decimal TaskBaselineFixedCost, decimal TaskBaselineWork, DateTime TaskBaselineStartDate, string TaskBaselineStartDateString, DateTime TaskBaselineFinishDate, string TaskBaselineFinishDateString, decimal TaskBaselineDuration, string TaskBaselineDurationString, DateTime TaskBaselineModifiedDate)
		{
			TaskBaselineDataRow taskBaselineDataRow = (TaskBaselineDataRow)NewRow();
			object[] itemArray = new object[13]
			{
				BaselineNumber, TaskUID, ProjectUID, TaskBaselineCost, TaskBaselineFixedCost, TaskBaselineWork, TaskBaselineStartDate, TaskBaselineStartDateString, TaskBaselineFinishDate, TaskBaselineFinishDateString,
				TaskBaselineDuration, TaskBaselineDurationString, TaskBaselineModifiedDate
			};
			taskBaselineDataRow.ItemArray = itemArray;
			base.Rows.Add(taskBaselineDataRow);
			return taskBaselineDataRow;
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
			TaskBaselineDataDataTable taskBaselineDataDataTable = (TaskBaselineDataDataTable)base.Clone();
			taskBaselineDataDataTable.InitVars();
			return taskBaselineDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TaskBaselineDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnBaselineNumber = base.Columns["BaselineNumber"];
			columnTaskUID = base.Columns["TaskUID"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnTaskBaselineCost = base.Columns["TaskBaselineCost"];
			columnTaskBaselineFixedCost = base.Columns["TaskBaselineFixedCost"];
			columnTaskBaselineWork = base.Columns["TaskBaselineWork"];
			columnTaskBaselineStartDate = base.Columns["TaskBaselineStartDate"];
			columnTaskBaselineStartDateString = base.Columns["TaskBaselineStartDateString"];
			columnTaskBaselineFinishDate = base.Columns["TaskBaselineFinishDate"];
			columnTaskBaselineFinishDateString = base.Columns["TaskBaselineFinishDateString"];
			columnTaskBaselineDuration = base.Columns["TaskBaselineDuration"];
			columnTaskBaselineDurationString = base.Columns["TaskBaselineDurationString"];
			columnTaskBaselineModifiedDate = base.Columns["TaskBaselineModifiedDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnBaselineNumber = new DataColumn("BaselineNumber", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnBaselineNumber);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnTaskBaselineCost = new DataColumn("TaskBaselineCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineCost);
			columnTaskBaselineFixedCost = new DataColumn("TaskBaselineFixedCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineFixedCost);
			columnTaskBaselineWork = new DataColumn("TaskBaselineWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineWork);
			columnTaskBaselineStartDate = new DataColumn("TaskBaselineStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineStartDate);
			columnTaskBaselineStartDateString = new DataColumn("TaskBaselineStartDateString", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineStartDateString);
			columnTaskBaselineFinishDate = new DataColumn("TaskBaselineFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineFinishDate);
			columnTaskBaselineFinishDateString = new DataColumn("TaskBaselineFinishDateString", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineFinishDateString);
			columnTaskBaselineDuration = new DataColumn("TaskBaselineDuration", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineDuration);
			columnTaskBaselineDurationString = new DataColumn("TaskBaselineDurationString", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineDurationString);
			columnTaskBaselineModifiedDate = new DataColumn("TaskBaselineModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskBaselineModifiedDate);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskBaselineDataRow NewTaskBaselineDataRow()
		{
			return (TaskBaselineDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TaskBaselineDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TaskBaselineDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TaskBaselineDataRowChanged != null)
			{
				this.TaskBaselineDataRowChanged(this, new TaskBaselineDataRowChangeEvent((TaskBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TaskBaselineDataRowChanging != null)
			{
				this.TaskBaselineDataRowChanging(this, new TaskBaselineDataRowChangeEvent((TaskBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TaskBaselineDataRowDeleted != null)
			{
				this.TaskBaselineDataRowDeleted(this, new TaskBaselineDataRowChangeEvent((TaskBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TaskBaselineDataRowDeleting != null)
			{
				this.TaskBaselineDataRowDeleting(this, new TaskBaselineDataRowChangeEvent((TaskBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTaskBaselineDataRow(TaskBaselineDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTaskCoreBaselineDataSet reportingTaskCoreBaselineDataSet = new ReportingTaskCoreBaselineDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTaskCoreBaselineDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskBaselineDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTaskCoreBaselineDataSet.GetSchemaSerializable();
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

	public class TaskBaselineDataRow : DataRow
	{
		private TaskBaselineDataDataTable tableTaskBaselineData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int BaselineNumber
		{
			get
			{
				try
				{
					return (int)base[tableTaskBaselineData.BaselineNumberColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'BaselineNumber' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.BaselineNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TaskUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskBaselineData.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskBaselineData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBaselineCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskBaselineData.TaskBaselineCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineCost' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBaselineFixedCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskBaselineData.TaskBaselineFixedCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineFixedCost' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineFixedCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBaselineWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskBaselineData.TaskBaselineWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineWork' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskBaselineStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskBaselineData.TaskBaselineStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineStartDate' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskBaselineStartDateString
		{
			get
			{
				try
				{
					return (string)base[tableTaskBaselineData.TaskBaselineStartDateStringColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineStartDateString' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineStartDateStringColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskBaselineFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskBaselineData.TaskBaselineFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineFinishDate' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskBaselineFinishDateString
		{
			get
			{
				try
				{
					return (string)base[tableTaskBaselineData.TaskBaselineFinishDateStringColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineFinishDateString' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineFinishDateStringColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBaselineDuration
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskBaselineData.TaskBaselineDurationColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineDuration' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineDurationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskBaselineDurationString
		{
			get
			{
				try
				{
					return (string)base[tableTaskBaselineData.TaskBaselineDurationStringColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineDurationString' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineDurationStringColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskBaselineModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskBaselineData.TaskBaselineModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBaselineModifiedDate' in table 'TaskBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskBaselineData.TaskBaselineModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskBaselineDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTaskBaselineData = (TaskBaselineDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBaselineNumberNull()
		{
			return IsNull(tableTaskBaselineData.BaselineNumberColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBaselineNumberNull()
		{
			base[tableTaskBaselineData.BaselineNumberColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableTaskBaselineData.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableTaskBaselineData.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableTaskBaselineData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableTaskBaselineData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineCostNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineCostNull()
		{
			base[tableTaskBaselineData.TaskBaselineCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineFixedCostNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineFixedCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineFixedCostNull()
		{
			base[tableTaskBaselineData.TaskBaselineFixedCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineWorkNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineWorkNull()
		{
			base[tableTaskBaselineData.TaskBaselineWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineStartDateNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineStartDateNull()
		{
			base[tableTaskBaselineData.TaskBaselineStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineStartDateStringNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineStartDateStringColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineStartDateStringNull()
		{
			base[tableTaskBaselineData.TaskBaselineStartDateStringColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineFinishDateNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineFinishDateNull()
		{
			base[tableTaskBaselineData.TaskBaselineFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineFinishDateStringNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineFinishDateStringColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineFinishDateStringNull()
		{
			base[tableTaskBaselineData.TaskBaselineFinishDateStringColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineDurationNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineDurationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineDurationNull()
		{
			base[tableTaskBaselineData.TaskBaselineDurationColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineDurationStringNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineDurationStringColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineDurationStringNull()
		{
			base[tableTaskBaselineData.TaskBaselineDurationStringColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBaselineModifiedDateNull()
		{
			return IsNull(tableTaskBaselineData.TaskBaselineModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBaselineModifiedDateNull()
		{
			base[tableTaskBaselineData.TaskBaselineModifiedDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TaskBaselineDataRowChangeEvent : EventArgs
	{
		private TaskBaselineDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskBaselineDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskBaselineDataRowChangeEvent(TaskBaselineDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TaskBaselineDataDataTable tableTaskBaselineData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskBaselineDataDataTable TaskBaselineData => tableTaskBaselineData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TaskBaselineData, "TaskBaselineStartDate", "TaskBaselineWork", "TaskBaselineDuration", "TaskBaselineStartDateString", "TaskBaselineCost", "TaskUID", "TaskBaselineFinishDate", "TaskBaselineFixedCost", "TaskBaselineFinishDateString", "ProjectUID", "TaskBaselineModifiedDate", "BaselineNumber", "TaskBaselineDurationString");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingTaskCoreBaselineDataSet()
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
	protected ReportingTaskCoreBaselineDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["TaskBaselineData"] != null)
			{
				base.Tables.Add(new TaskBaselineDataDataTable(dataSet.Tables["TaskBaselineData"]));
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
		ReportingTaskCoreBaselineDataSet reportingTaskCoreBaselineDataSet = (ReportingTaskCoreBaselineDataSet)base.Clone();
		reportingTaskCoreBaselineDataSet.InitVars();
		reportingTaskCoreBaselineDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingTaskCoreBaselineDataSet;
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
			if (dataSet.Tables["TaskBaselineData"] != null)
			{
				base.Tables.Add(new TaskBaselineDataDataTable(dataSet.Tables["TaskBaselineData"]));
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
		tableTaskBaselineData = (TaskBaselineDataDataTable)base.Tables["TaskBaselineData"];
		if (initTable && tableTaskBaselineData != null)
		{
			tableTaskBaselineData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingTaskCoreBaselineDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingTaskCoreBaselineDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTaskBaselineData = new TaskBaselineDataDataTable();
		base.Tables.Add(tableTaskBaselineData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTaskBaselineData()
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
		ReportingTaskCoreBaselineDataSet reportingTaskCoreBaselineDataSet = new ReportingTaskCoreBaselineDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingTaskCoreBaselineDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingTaskCoreBaselineDataSet.GetSchemaSerializable();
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
