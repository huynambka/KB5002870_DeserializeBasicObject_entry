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
[XmlRoot("ReportingAssignmentBaselineTimephasedDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingAssignmentBaselineTimephasedDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentTimephasedBaselineDataRowChangeEventHandler(object sender, AssignmentTimephasedBaselineDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AssignmentTimephasedBaselineDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnBaselineNumber;

		private DataColumn columnAssignmentUID;

		private DataColumn columnTimeByDay;

		private DataColumn columnProjectUID;

		private DataColumn columnTaskUID;

		private DataColumn columnAssignmentBaselineCost;

		private DataColumn columnAssignmentBaselineWork;

		private DataColumn columnAssignmentBaselineMaterialWork;

		private DataColumn columnAssignmentBaselineBudgetCost;

		private DataColumn columnAssignmentBaselineBudgetWork;

		private DataColumn columnAssignmentBaselineBudgetMaterialWork;

		private DataColumn columnAssignmentBaselineModifiedDate;

		private DataColumn columnFiscalPeriodUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BaselineNumberColumn => columnBaselineNumber;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentUIDColumn => columnAssignmentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimeByDayColumn => columnTimeByDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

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
		public DataColumn AssignmentBaselineModifiedDateColumn => columnAssignmentBaselineModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FiscalPeriodUIDColumn => columnFiscalPeriodUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedBaselineDataRow this[int index] => (AssignmentTimephasedBaselineDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentTimephasedBaselineDataRowChangeEventHandler AssignmentTimephasedBaselineDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentTimephasedBaselineDataRowChangeEventHandler AssignmentTimephasedBaselineDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentTimephasedBaselineDataRowChangeEventHandler AssignmentTimephasedBaselineDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentTimephasedBaselineDataRowChangeEventHandler AssignmentTimephasedBaselineDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedBaselineDataDataTable()
		{
			base.TableName = "AssignmentTimephasedBaselineData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentTimephasedBaselineDataDataTable(DataTable table)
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
		protected AssignmentTimephasedBaselineDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentTimephasedBaselineDataRow(AssignmentTimephasedBaselineDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedBaselineDataRow AddAssignmentTimephasedBaselineDataRow(int BaselineNumber, Guid AssignmentUID, DateTime TimeByDay, Guid ProjectUID, Guid TaskUID, decimal AssignmentBaselineCost, decimal AssignmentBaselineWork, decimal AssignmentBaselineMaterialWork, decimal AssignmentBaselineBudgetCost, decimal AssignmentBaselineBudgetWork, decimal AssignmentBaselineBudgetMaterialWork, DateTime AssignmentBaselineModifiedDate, Guid FiscalPeriodUID)
		{
			AssignmentTimephasedBaselineDataRow assignmentTimephasedBaselineDataRow = (AssignmentTimephasedBaselineDataRow)NewRow();
			object[] itemArray = new object[13]
			{
				BaselineNumber, AssignmentUID, TimeByDay, ProjectUID, TaskUID, AssignmentBaselineCost, AssignmentBaselineWork, AssignmentBaselineMaterialWork, AssignmentBaselineBudgetCost, AssignmentBaselineBudgetWork,
				AssignmentBaselineBudgetMaterialWork, AssignmentBaselineModifiedDate, FiscalPeriodUID
			};
			assignmentTimephasedBaselineDataRow.ItemArray = itemArray;
			base.Rows.Add(assignmentTimephasedBaselineDataRow);
			return assignmentTimephasedBaselineDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedBaselineDataRow FindByAssignmentUIDTimeByDayBaselineNumber(Guid AssignmentUID, DateTime TimeByDay, int BaselineNumber)
		{
			return (AssignmentTimephasedBaselineDataRow)base.Rows.Find(new object[3] { AssignmentUID, TimeByDay, BaselineNumber });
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
			AssignmentTimephasedBaselineDataDataTable assignmentTimephasedBaselineDataDataTable = (AssignmentTimephasedBaselineDataDataTable)base.Clone();
			assignmentTimephasedBaselineDataDataTable.InitVars();
			return assignmentTimephasedBaselineDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentTimephasedBaselineDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnBaselineNumber = base.Columns["BaselineNumber"];
			columnAssignmentUID = base.Columns["AssignmentUID"];
			columnTimeByDay = base.Columns["TimeByDay"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnTaskUID = base.Columns["TaskUID"];
			columnAssignmentBaselineCost = base.Columns["AssignmentBaselineCost"];
			columnAssignmentBaselineWork = base.Columns["AssignmentBaselineWork"];
			columnAssignmentBaselineMaterialWork = base.Columns["AssignmentBaselineMaterialWork"];
			columnAssignmentBaselineBudgetCost = base.Columns["AssignmentBaselineBudgetCost"];
			columnAssignmentBaselineBudgetWork = base.Columns["AssignmentBaselineBudgetWork"];
			columnAssignmentBaselineBudgetMaterialWork = base.Columns["AssignmentBaselineBudgetMaterialWork"];
			columnAssignmentBaselineModifiedDate = base.Columns["AssignmentBaselineModifiedDate"];
			columnFiscalPeriodUID = base.Columns["FiscalPeriodUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnBaselineNumber = new DataColumn("BaselineNumber", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnBaselineNumber);
			columnAssignmentUID = new DataColumn("AssignmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAssignmentUID);
			columnTimeByDay = new DataColumn("TimeByDay", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimeByDay);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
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
			columnAssignmentBaselineModifiedDate = new DataColumn("AssignmentBaselineModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBaselineModifiedDate);
			columnFiscalPeriodUID = new DataColumn("FiscalPeriodUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFiscalPeriodUID);
			base.Constraints.Add(new UniqueConstraint("ReportingAssignmentBaselineTimephasedDataSetKey1", new DataColumn[3] { columnAssignmentUID, columnTimeByDay, columnBaselineNumber }, isPrimaryKey: true));
			columnBaselineNumber.AllowDBNull = false;
			columnAssignmentUID.AllowDBNull = false;
			columnTimeByDay.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedBaselineDataRow NewAssignmentTimephasedBaselineDataRow()
		{
			return (AssignmentTimephasedBaselineDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentTimephasedBaselineDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentTimephasedBaselineDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentTimephasedBaselineDataRowChanged != null)
			{
				this.AssignmentTimephasedBaselineDataRowChanged(this, new AssignmentTimephasedBaselineDataRowChangeEvent((AssignmentTimephasedBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentTimephasedBaselineDataRowChanging != null)
			{
				this.AssignmentTimephasedBaselineDataRowChanging(this, new AssignmentTimephasedBaselineDataRowChangeEvent((AssignmentTimephasedBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentTimephasedBaselineDataRowDeleted != null)
			{
				this.AssignmentTimephasedBaselineDataRowDeleted(this, new AssignmentTimephasedBaselineDataRowChangeEvent((AssignmentTimephasedBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentTimephasedBaselineDataRowDeleting != null)
			{
				this.AssignmentTimephasedBaselineDataRowDeleting(this, new AssignmentTimephasedBaselineDataRowChangeEvent((AssignmentTimephasedBaselineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentTimephasedBaselineDataRow(AssignmentTimephasedBaselineDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingAssignmentBaselineTimephasedDataSet reportingAssignmentBaselineTimephasedDataSet = new ReportingAssignmentBaselineTimephasedDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingAssignmentBaselineTimephasedDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentTimephasedBaselineDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingAssignmentBaselineTimephasedDataSet.GetSchemaSerializable();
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

	public class AssignmentTimephasedBaselineDataRow : DataRow
	{
		private AssignmentTimephasedBaselineDataDataTable tableAssignmentTimephasedBaselineData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int BaselineNumber
		{
			get
			{
				return (int)base[tableAssignmentTimephasedBaselineData.BaselineNumberColumn];
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.BaselineNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AssignmentUID
		{
			get
			{
				return (Guid)base[tableAssignmentTimephasedBaselineData.AssignmentUIDColumn];
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.AssignmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TimeByDay
		{
			get
			{
				return (DateTime)base[tableAssignmentTimephasedBaselineData.TimeByDayColumn];
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.TimeByDayColumn] = value;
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
					return (Guid)base[tableAssignmentTimephasedBaselineData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.ProjectUIDColumn] = value;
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
					return (Guid)base[tableAssignmentTimephasedBaselineData.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.TaskUIDColumn] = value;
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
					return (decimal)base[tableAssignmentTimephasedBaselineData.AssignmentBaselineCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineCost' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.AssignmentBaselineCostColumn] = value;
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
					return (decimal)base[tableAssignmentTimephasedBaselineData.AssignmentBaselineWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineWork' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.AssignmentBaselineWorkColumn] = value;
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
					return (decimal)base[tableAssignmentTimephasedBaselineData.AssignmentBaselineMaterialWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineMaterialWork' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.AssignmentBaselineMaterialWorkColumn] = value;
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
					return (decimal)base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineBudgetCost' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetCostColumn] = value;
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
					return (decimal)base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineBudgetWork' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetWorkColumn] = value;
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
					return (decimal)base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetMaterialWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineBudgetMaterialWork' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetMaterialWorkColumn] = value;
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
					return (DateTime)base[tableAssignmentTimephasedBaselineData.AssignmentBaselineModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBaselineModifiedDate' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.AssignmentBaselineModifiedDateColumn] = value;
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
					return (Guid)base[tableAssignmentTimephasedBaselineData.FiscalPeriodUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FiscalPeriodUID' in table 'AssignmentTimephasedBaselineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedBaselineData.FiscalPeriodUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentTimephasedBaselineDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentTimephasedBaselineData = (AssignmentTimephasedBaselineDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableAssignmentTimephasedBaselineData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableAssignmentTimephasedBaselineData.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineCostNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.AssignmentBaselineCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineCostNull()
		{
			base[tableAssignmentTimephasedBaselineData.AssignmentBaselineCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineWorkNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.AssignmentBaselineWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineWorkNull()
		{
			base[tableAssignmentTimephasedBaselineData.AssignmentBaselineWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineMaterialWorkNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.AssignmentBaselineMaterialWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineMaterialWorkNull()
		{
			base[tableAssignmentTimephasedBaselineData.AssignmentBaselineMaterialWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineBudgetCostNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineBudgetCostNull()
		{
			base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineBudgetWorkNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineBudgetWorkNull()
		{
			base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineBudgetMaterialWorkNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetMaterialWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineBudgetMaterialWorkNull()
		{
			base[tableAssignmentTimephasedBaselineData.AssignmentBaselineBudgetMaterialWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBaselineModifiedDateNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.AssignmentBaselineModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBaselineModifiedDateNull()
		{
			base[tableAssignmentTimephasedBaselineData.AssignmentBaselineModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFiscalPeriodUIDNull()
		{
			return IsNull(tableAssignmentTimephasedBaselineData.FiscalPeriodUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFiscalPeriodUIDNull()
		{
			base[tableAssignmentTimephasedBaselineData.FiscalPeriodUIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentTimephasedBaselineDataRowChangeEvent : EventArgs
	{
		private AssignmentTimephasedBaselineDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedBaselineDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedBaselineDataRowChangeEvent(AssignmentTimephasedBaselineDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private AssignmentTimephasedBaselineDataDataTable tableAssignmentTimephasedBaselineData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentTimephasedBaselineDataDataTable AssignmentTimephasedBaselineData => tableAssignmentTimephasedBaselineData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentTimephasedBaselineData, "FiscalPeriodUID", "AssignmentBaselineBudgetWork", "AssignmentBaselineModifiedDate", "AssignmentBaselineCost", "AssignmentBaselineWork", "AssignmentBaselineMaterialWork", "AssignmentBaselineBudgetMaterialWork", "TaskUID", "AssignmentBaselineBudgetCost", "ProjectUID", "TimeByDay", "AssignmentUID", "BaselineNumber");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingAssignmentBaselineTimephasedDataSet()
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
	protected ReportingAssignmentBaselineTimephasedDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["AssignmentTimephasedBaselineData"] != null)
			{
				base.Tables.Add(new AssignmentTimephasedBaselineDataDataTable(dataSet.Tables["AssignmentTimephasedBaselineData"]));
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
		ReportingAssignmentBaselineTimephasedDataSet reportingAssignmentBaselineTimephasedDataSet = (ReportingAssignmentBaselineTimephasedDataSet)base.Clone();
		reportingAssignmentBaselineTimephasedDataSet.InitVars();
		reportingAssignmentBaselineTimephasedDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingAssignmentBaselineTimephasedDataSet;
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
			if (dataSet.Tables["AssignmentTimephasedBaselineData"] != null)
			{
				base.Tables.Add(new AssignmentTimephasedBaselineDataDataTable(dataSet.Tables["AssignmentTimephasedBaselineData"]));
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
		tableAssignmentTimephasedBaselineData = (AssignmentTimephasedBaselineDataDataTable)base.Tables["AssignmentTimephasedBaselineData"];
		if (initTable && tableAssignmentTimephasedBaselineData != null)
		{
			tableAssignmentTimephasedBaselineData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingAssignmentBaselineTimephasedDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingAssignmentBaselineTimephasedDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableAssignmentTimephasedBaselineData = new AssignmentTimephasedBaselineDataDataTable();
		base.Tables.Add(tableAssignmentTimephasedBaselineData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentTimephasedBaselineData()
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
		ReportingAssignmentBaselineTimephasedDataSet reportingAssignmentBaselineTimephasedDataSet = new ReportingAssignmentBaselineTimephasedDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingAssignmentBaselineTimephasedDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingAssignmentBaselineTimephasedDataSet.GetSchemaSerializable();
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
