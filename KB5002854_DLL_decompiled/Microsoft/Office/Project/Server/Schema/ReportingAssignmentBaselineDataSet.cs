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
[XmlRoot("ReportingAssignmentBaselineDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingAssignmentBaselineDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentBaselineDataRowChangeEventHandler(object sender, AssignmentBaselineDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AssignmentBaselineDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnBaselineNumber;

		private DataColumn columnAssignmentUID;

		private DataColumn columnProjectUID;

		private DataColumn columnTaskUID;

		private DataColumn columnAssignmentType;

		private DataColumn columnAssignmentBaselineCost;

		private DataColumn columnAssignmentBaselineWork;

		private DataColumn columnAssignmentBaselineMaterialWork;

		private DataColumn columnAssignmentBaselineBudgetCost;

		private DataColumn columnAssignmentBaselineBudgetWork;

		private DataColumn columnAssignmentBaselineBudgetMaterialWork;

		private DataColumn columnAssignmentBaselineStartDate;

		private DataColumn columnAssignmentBaselineFinishDate;

		private DataColumn columnAssignmentBaselineModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BaselineNumberColumn => columnBaselineNumber;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentUIDColumn => columnAssignmentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentTypeColumn => columnAssignmentType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineCostColumn => columnAssignmentBaselineCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineWorkColumn => columnAssignmentBaselineWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineMaterialWorkColumn => columnAssignmentBaselineMaterialWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineBudgetCostColumn => columnAssignmentBaselineBudgetCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineBudgetWorkColumn => columnAssignmentBaselineBudgetWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineBudgetMaterialWorkColumn => columnAssignmentBaselineBudgetMaterialWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineStartDateColumn => columnAssignmentBaselineStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineFinishDateColumn => columnAssignmentBaselineFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBaselineModifiedDateColumn => columnAssignmentBaselineModifiedDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentBaselineDataRow this[int index] => (AssignmentBaselineDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentBaselineDataRowChangeEventHandler AssignmentBaselineDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentBaselineDataRowChangeEventHandler AssignmentBaselineDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentBaselineDataRowChangeEventHandler AssignmentBaselineDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentBaselineDataRowChangeEventHandler AssignmentBaselineDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentBaselineDataDataTable()
		{
			base.TableName = "AssignmentBaselineData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentBaselineDataDataTable(DataTable table)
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
		protected AssignmentBaselineDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentBaselineDataRow(AssignmentBaselineDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentBaselineDataRow AddAssignmentBaselineDataRow(int BaselineNumber, Guid AssignmentUID, Guid ProjectUID, Guid TaskUID, int AssignmentType, decimal AssignmentBaselineCost, decimal AssignmentBaselineWork, decimal AssignmentBaselineMaterialWork, decimal AssignmentBaselineBudgetCost, decimal AssignmentBaselineBudgetWork, decimal AssignmentBaselineBudgetMaterialWork, DateTime AssignmentBaselineStartDate, DateTime AssignmentBaselineFinishDate, DateTime AssignmentBaselineModifiedDate)
		{
			AssignmentBaselineDataRow assignmentBaselineDataRow = (AssignmentBaselineDataRow)NewRow();
			object[] itemArray = new object[14]
			{
				BaselineNumber, AssignmentUID, ProjectUID, TaskUID, AssignmentType, AssignmentBaselineCost, AssignmentBaselineWork, AssignmentBaselineMaterialWork, AssignmentBaselineBudgetCost, AssignmentBaselineBudgetWork,
				AssignmentBaselineBudgetMaterialWork, AssignmentBaselineStartDate, AssignmentBaselineFinishDate, AssignmentBaselineModifiedDate
			};
			assignmentBaselineDataRow.ItemArray = itemArray;
			base.Rows.Add(assignmentBaselineDataRow);
			return assignmentBaselineDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentBaselineDataRow FindByAssignmentUIDBaselineNumber(Guid AssignmentUID, int BaselineNumber)
		{
			return (AssignmentBaselineDataRow)base.Rows.Find(new object[2] { AssignmentUID, BaselineNumber });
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
			AssignmentBaselineDataDataTable assignmentBaselineDataDataTable = (AssignmentBaselineDataDataTable)base.Clone();
			assignmentBaselineDataDataTable.InitVars();
			return assignmentBaselineDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentBaselineDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnBaselineNumber = base.Columns["BaselineNumber"];
			columnAssignmentUID = base.Columns["AssignmentUID"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnTaskUID = base.Columns["TaskUID"];
			columnAssignmentType = base.Columns["AssignmentType"];
			columnAssignmentBaselineCost = base.Columns["AssignmentBaselineCost"];
			columnAssignmentBaselineWork = base.Columns["AssignmentBaselineWork"];
			columnAssignmentBaselineMaterialWork = base.Columns["AssignmentBaselineMaterialWork"];
			columnAssignmentBaselineBudgetCost = base.Columns["AssignmentBaselineBudgetCost"];
			columnAssignmentBaselineBudgetWork = base.Columns["AssignmentBaselineBudgetWork"];
			columnAssignmentBaselineBudgetMaterialWork = base.Columns["AssignmentBaselineBudgetMaterialWork"];
			columnAssignmentBaselineStartDate = base.Columns["AssignmentBaselineStartDate"];
			columnAssignmentBaselineFinishDate = base.Columns["AssignmentBaselineFinishDate"];
			columnAssignmentBaselineModifiedDate = base.Columns["AssignmentBaselineModifiedDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnBaselineNumber = new DataColumn("BaselineNumber", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnBaselineNumber);
			columnAssignmentUID = new DataColumn("AssignmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAssignmentUID);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnAssignmentType = new DataColumn("AssignmentType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAssignmentType);
			columnAssignmentBaselineCost = new DataColumn("AssignmentBaselineCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineCost);
			columnAssignmentBaselineWork = new DataColumn("AssignmentBaselineWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineWork);
			columnAssignmentBaselineMaterialWork = new DataColumn("AssignmentBaselineMaterialWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineMaterialWork);
			columnAssignmentBaselineBudgetCost = new DataColumn("AssignmentBaselineBudgetCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineBudgetCost);
			columnAssignmentBaselineBudgetWork = new DataColumn("AssignmentBaselineBudgetWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineBudgetWork);
			columnAssignmentBaselineBudgetMaterialWork = new DataColumn("AssignmentBaselineBudgetMaterialWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineBudgetMaterialWork);
			columnAssignmentBaselineStartDate = new DataColumn("AssignmentBaselineStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineStartDate);
			columnAssignmentBaselineFinishDate = new DataColumn("AssignmentBaselineFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineFinishDate);
			columnAssignmentBaselineModifiedDate = new DataColumn("AssignmentBaselineModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineModifiedDate);
			base.Constraints.Add(new UniqueConstraint("ReportingAssignmentBaselineDataSetKey1", new DataColumn[2] { columnAssignmentUID, columnBaselineNumber }, isPrimaryKey: true));
			columnBaselineNumber.AllowDBNull = false;
			columnAssignmentUID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentBaselineDataRow NewAssignmentBaselineDataRow()
		{
			return (AssignmentBaselineDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentBaselineDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentBaselineDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentBaselineDataRowChanged != null)
			{
				this.AssignmentBaselineDataRowChanged(this, new AssignmentBaselineDataRowChangeEvent((AssignmentBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentBaselineDataRowChanging != null)
			{
				this.AssignmentBaselineDataRowChanging(this, new AssignmentBaselineDataRowChangeEvent((AssignmentBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentBaselineDataRowDeleted != null)
			{
				this.AssignmentBaselineDataRowDeleted(this, new AssignmentBaselineDataRowChangeEvent((AssignmentBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentBaselineDataRowDeleting != null)
			{
				this.AssignmentBaselineDataRowDeleting(this, new AssignmentBaselineDataRowChangeEvent((AssignmentBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentBaselineDataRow(AssignmentBaselineDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingAssignmentBaselineDataSet reportingAssignmentBaselineDataSet = new ReportingAssignmentBaselineDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingAssignmentBaselineDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentBaselineDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingAssignmentBaselineDataSet.GetSchemaSerializable();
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

	public class AssignmentBaselineDataRow : DataRow
	{
		private AssignmentBaselineDataDataTable tableAssignmentBaselineData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int BaselineNumber
		{
			get
			{
				return (int)base[tableAssignmentBaselineData.BaselineNumberColumn];
			}
			set
			{
				base[tableAssignmentBaselineData.BaselineNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AssignmentUID
		{
			get
			{
				return (Guid)base[tableAssignmentBaselineData.AssignmentUIDColumn];
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentUIDColumn] = value;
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
					return (Guid)base[tableAssignmentBaselineData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.ProjectUIDColumn] = value;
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
					return (Guid)base[tableAssignmentBaselineData.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.TaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AssignmentType
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentBaselineData.AssignmentTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentType' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentTypeColumn] = value;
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
					return (decimal)base[tableAssignmentBaselineData.AssignmentBaselineCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineCost' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBaselineWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentBaselineData.AssignmentBaselineWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineWork' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBaselineMaterialWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentBaselineData.AssignmentBaselineMaterialWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineMaterialWork' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineMaterialWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBaselineBudgetCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentBaselineData.AssignmentBaselineBudgetCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineBudgetCost' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineBudgetCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBaselineBudgetWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentBaselineData.AssignmentBaselineBudgetWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineBudgetWork' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineBudgetWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBaselineBudgetMaterialWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentBaselineData.AssignmentBaselineBudgetMaterialWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineBudgetMaterialWork' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineBudgetMaterialWorkColumn] = value;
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
					return (DateTime)base[tableAssignmentBaselineData.AssignmentBaselineStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineStartDate' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineStartDateColumn] = value;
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
					return (DateTime)base[tableAssignmentBaselineData.AssignmentBaselineFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineFinishDate' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentBaselineModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentBaselineData.AssignmentBaselineModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineModifiedDate' in table 'AssignmentBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentBaselineData.AssignmentBaselineModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentBaselineDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentBaselineData = (AssignmentBaselineDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableAssignmentBaselineData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableAssignmentBaselineData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableAssignmentBaselineData.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableAssignmentBaselineData.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentTypeNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentTypeNull()
		{
			base[tableAssignmentBaselineData.AssignmentTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineCostNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineCostNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineWorkNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineWorkNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineMaterialWorkNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineMaterialWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineMaterialWorkNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineMaterialWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineBudgetCostNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineBudgetCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineBudgetCostNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineBudgetCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineBudgetWorkNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineBudgetWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineBudgetWorkNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineBudgetWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineBudgetMaterialWorkNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineBudgetMaterialWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineBudgetMaterialWorkNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineBudgetMaterialWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineStartDateNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineStartDateNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineFinishDateNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineFinishDateNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineModifiedDateNull()
		{
			return IsNull(tableAssignmentBaselineData.AssignmentBaselineModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineModifiedDateNull()
		{
			base[tableAssignmentBaselineData.AssignmentBaselineModifiedDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentBaselineDataRowChangeEvent : EventArgs
	{
		private AssignmentBaselineDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentBaselineDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentBaselineDataRowChangeEvent(AssignmentBaselineDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private AssignmentBaselineDataDataTable tableAssignmentBaselineData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentBaselineDataDataTable AssignmentBaselineData => tableAssignmentBaselineData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentBaselineData, "AssignmentBaselineBudgetWork", "AssignmentBaselineModifiedDate", "AssignmentBaselineStartDate", "AssignmentBaselineCost", "AssignmentBaselineWork", "AssignmentBaselineFinishDate", "AssignmentBaselineMaterialWork", "AssignmentBaselineBudgetMaterialWork", "TaskUID", "AssignmentType", "AssignmentBaselineBudgetCost", "ProjectUID", "AssignmentUID", "BaselineNumber");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingAssignmentBaselineDataSet()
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
	protected ReportingAssignmentBaselineDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["AssignmentBaselineData"] != null)
			{
				base.Tables.Add(new AssignmentBaselineDataDataTable(dataSet.Tables["AssignmentBaselineData"]));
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
		ReportingAssignmentBaselineDataSet reportingAssignmentBaselineDataSet = (ReportingAssignmentBaselineDataSet)base.Clone();
		reportingAssignmentBaselineDataSet.InitVars();
		reportingAssignmentBaselineDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingAssignmentBaselineDataSet;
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
			if (dataSet.Tables["AssignmentBaselineData"] != null)
			{
				base.Tables.Add(new AssignmentBaselineDataDataTable(dataSet.Tables["AssignmentBaselineData"]));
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
		tableAssignmentBaselineData = (AssignmentBaselineDataDataTable)base.Tables["AssignmentBaselineData"];
		if (initTable && tableAssignmentBaselineData != null)
		{
			tableAssignmentBaselineData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingAssignmentBaselineDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingAssignmentBaselineDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableAssignmentBaselineData = new AssignmentBaselineDataDataTable();
		base.Tables.Add(tableAssignmentBaselineData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentBaselineData()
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
		ReportingAssignmentBaselineDataSet reportingAssignmentBaselineDataSet = new ReportingAssignmentBaselineDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingAssignmentBaselineDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingAssignmentBaselineDataSet.GetSchemaSerializable();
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
