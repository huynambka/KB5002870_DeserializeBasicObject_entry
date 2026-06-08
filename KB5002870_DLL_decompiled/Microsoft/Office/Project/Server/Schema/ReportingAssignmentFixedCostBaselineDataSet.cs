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
[XmlRoot("ReportingAssignmentFixedCostBaselineDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingAssignmentFixedCostBaselineDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentFixedCostBaselineDataRowChangeEventHandler(object sender, AssignmentFixedCostBaselineDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AssignmentFixedCostBaselineDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnProjectUID;

		private DataColumn columnTaskUID;

		private DataColumn columnBaselineNumber;

		private DataColumn columnAssignmentBaselineCost;

		private DataColumn columnAssignmentBaselineStartDate;

		private DataColumn columnAssignmentBaselineFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BaselineNumberColumn => columnBaselineNumber;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineCostColumn => columnAssignmentBaselineCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineStartDateColumn => columnAssignmentBaselineStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineFinishDateColumn => columnAssignmentBaselineFinishDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentFixedCostBaselineDataRow this[int index] => (AssignmentFixedCostBaselineDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentFixedCostBaselineDataRowChangeEventHandler AssignmentFixedCostBaselineDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentFixedCostBaselineDataRowChangeEventHandler AssignmentFixedCostBaselineDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentFixedCostBaselineDataRowChangeEventHandler AssignmentFixedCostBaselineDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentFixedCostBaselineDataRowChangeEventHandler AssignmentFixedCostBaselineDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentFixedCostBaselineDataDataTable()
		{
			base.TableName = "AssignmentFixedCostBaselineData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentFixedCostBaselineDataDataTable(DataTable table)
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
		protected AssignmentFixedCostBaselineDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentFixedCostBaselineDataRow(AssignmentFixedCostBaselineDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentFixedCostBaselineDataRow AddAssignmentFixedCostBaselineDataRow(Guid ProjectUID, Guid TaskUID, int BaselineNumber, decimal AssignmentBaselineCost, DateTime AssignmentBaselineStartDate, DateTime AssignmentBaselineFinishDate)
		{
			AssignmentFixedCostBaselineDataRow assignmentFixedCostBaselineDataRow = (AssignmentFixedCostBaselineDataRow)NewRow();
			object[] itemArray = new object[6] { ProjectUID, TaskUID, BaselineNumber, AssignmentBaselineCost, AssignmentBaselineStartDate, AssignmentBaselineFinishDate };
			assignmentFixedCostBaselineDataRow.ItemArray = itemArray;
			base.Rows.Add(assignmentFixedCostBaselineDataRow);
			return assignmentFixedCostBaselineDataRow;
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
			AssignmentFixedCostBaselineDataDataTable assignmentFixedCostBaselineDataDataTable = (AssignmentFixedCostBaselineDataDataTable)base.Clone();
			assignmentFixedCostBaselineDataDataTable.InitVars();
			return assignmentFixedCostBaselineDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentFixedCostBaselineDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnProjectUID = base.Columns["ProjectUID"];
			columnTaskUID = base.Columns["TaskUID"];
			columnBaselineNumber = base.Columns["BaselineNumber"];
			columnAssignmentBaselineCost = base.Columns["AssignmentBaselineCost"];
			columnAssignmentBaselineStartDate = base.Columns["AssignmentBaselineStartDate"];
			columnAssignmentBaselineFinishDate = base.Columns["AssignmentBaselineFinishDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnBaselineNumber = new DataColumn("BaselineNumber", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnBaselineNumber);
			columnAssignmentBaselineCost = new DataColumn("AssignmentBaselineCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineCost);
			columnAssignmentBaselineStartDate = new DataColumn("AssignmentBaselineStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineStartDate);
			columnAssignmentBaselineFinishDate = new DataColumn("AssignmentBaselineFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineFinishDate);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentFixedCostBaselineDataRow NewAssignmentFixedCostBaselineDataRow()
		{
			return (AssignmentFixedCostBaselineDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentFixedCostBaselineDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentFixedCostBaselineDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentFixedCostBaselineDataRowChanged != null)
			{
				this.AssignmentFixedCostBaselineDataRowChanged(this, new AssignmentFixedCostBaselineDataRowChangeEvent((AssignmentFixedCostBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentFixedCostBaselineDataRowChanging != null)
			{
				this.AssignmentFixedCostBaselineDataRowChanging(this, new AssignmentFixedCostBaselineDataRowChangeEvent((AssignmentFixedCostBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentFixedCostBaselineDataRowDeleted != null)
			{
				this.AssignmentFixedCostBaselineDataRowDeleted(this, new AssignmentFixedCostBaselineDataRowChangeEvent((AssignmentFixedCostBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentFixedCostBaselineDataRowDeleting != null)
			{
				this.AssignmentFixedCostBaselineDataRowDeleting(this, new AssignmentFixedCostBaselineDataRowChangeEvent((AssignmentFixedCostBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentFixedCostBaselineDataRow(AssignmentFixedCostBaselineDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingAssignmentFixedCostBaselineDataSet reportingAssignmentFixedCostBaselineDataSet = new ReportingAssignmentFixedCostBaselineDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingAssignmentFixedCostBaselineDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentFixedCostBaselineDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingAssignmentFixedCostBaselineDataSet.GetSchemaSerializable();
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

	public class AssignmentFixedCostBaselineDataRow : DataRow
	{
		private AssignmentFixedCostBaselineDataDataTable tableAssignmentFixedCostBaselineData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentFixedCostBaselineData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'AssignmentFixedCostBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentFixedCostBaselineData.ProjectUIDColumn] = value;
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
					return (Guid)base[tableAssignmentFixedCostBaselineData.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'AssignmentFixedCostBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentFixedCostBaselineData.TaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int BaselineNumber
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentFixedCostBaselineData.BaselineNumberColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'BaselineNumber' in table 'AssignmentFixedCostBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentFixedCostBaselineData.BaselineNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBaselineCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentFixedCostBaselineData.AssignmentBaselineCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineCost' in table 'AssignmentFixedCostBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentFixedCostBaselineData.AssignmentBaselineCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentBaselineStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentFixedCostBaselineData.AssignmentBaselineStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineStartDate' in table 'AssignmentFixedCostBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentFixedCostBaselineData.AssignmentBaselineStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentBaselineFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentFixedCostBaselineData.AssignmentBaselineFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineFinishDate' in table 'AssignmentFixedCostBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentFixedCostBaselineData.AssignmentBaselineFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentFixedCostBaselineDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentFixedCostBaselineData = (AssignmentFixedCostBaselineDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableAssignmentFixedCostBaselineData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableAssignmentFixedCostBaselineData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableAssignmentFixedCostBaselineData.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableAssignmentFixedCostBaselineData.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBaselineNumberNull()
		{
			return IsNull(tableAssignmentFixedCostBaselineData.BaselineNumberColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBaselineNumberNull()
		{
			base[tableAssignmentFixedCostBaselineData.BaselineNumberColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineCostNull()
		{
			return IsNull(tableAssignmentFixedCostBaselineData.AssignmentBaselineCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineCostNull()
		{
			base[tableAssignmentFixedCostBaselineData.AssignmentBaselineCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineStartDateNull()
		{
			return IsNull(tableAssignmentFixedCostBaselineData.AssignmentBaselineStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineStartDateNull()
		{
			base[tableAssignmentFixedCostBaselineData.AssignmentBaselineStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineFinishDateNull()
		{
			return IsNull(tableAssignmentFixedCostBaselineData.AssignmentBaselineFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineFinishDateNull()
		{
			base[tableAssignmentFixedCostBaselineData.AssignmentBaselineFinishDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentFixedCostBaselineDataRowChangeEvent : EventArgs
	{
		private AssignmentFixedCostBaselineDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentFixedCostBaselineDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentFixedCostBaselineDataRowChangeEvent(AssignmentFixedCostBaselineDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private AssignmentFixedCostBaselineDataDataTable tableAssignmentFixedCostBaselineData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentFixedCostBaselineDataDataTable AssignmentFixedCostBaselineData => tableAssignmentFixedCostBaselineData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentFixedCostBaselineData, "TaskUID", "ProjectUID", "AssignmentBaselineStartDate", "AssignmentBaselineCost", "AssignmentBaselineFinishDate", "BaselineNumber");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingAssignmentFixedCostBaselineDataSet()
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
	protected ReportingAssignmentFixedCostBaselineDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["AssignmentFixedCostBaselineData"] != null)
			{
				base.Tables.Add(new AssignmentFixedCostBaselineDataDataTable(dataSet.Tables["AssignmentFixedCostBaselineData"]));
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
		ReportingAssignmentFixedCostBaselineDataSet reportingAssignmentFixedCostBaselineDataSet = (ReportingAssignmentFixedCostBaselineDataSet)base.Clone();
		reportingAssignmentFixedCostBaselineDataSet.InitVars();
		reportingAssignmentFixedCostBaselineDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingAssignmentFixedCostBaselineDataSet;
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
			if (dataSet.Tables["AssignmentFixedCostBaselineData"] != null)
			{
				base.Tables.Add(new AssignmentFixedCostBaselineDataDataTable(dataSet.Tables["AssignmentFixedCostBaselineData"]));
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
		tableAssignmentFixedCostBaselineData = (AssignmentFixedCostBaselineDataDataTable)base.Tables["AssignmentFixedCostBaselineData"];
		if (initTable && tableAssignmentFixedCostBaselineData != null)
		{
			tableAssignmentFixedCostBaselineData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingAssignmentFixedCostBaselineDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingAssignmentFixedCostBaselineDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableAssignmentFixedCostBaselineData = new AssignmentFixedCostBaselineDataDataTable();
		base.Tables.Add(tableAssignmentFixedCostBaselineData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentFixedCostBaselineData()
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
		ReportingAssignmentFixedCostBaselineDataSet reportingAssignmentFixedCostBaselineDataSet = new ReportingAssignmentFixedCostBaselineDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingAssignmentFixedCostBaselineDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingAssignmentFixedCostBaselineDataSet.GetSchemaSerializable();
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
