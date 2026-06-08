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
[XmlRoot("ReportingAssignmentTimephasedDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingAssignmentTimephasedDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentTimephasedDataRowChangeEventHandler(object sender, AssignmentTimephasedDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AssignmentTimephasedDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnAssignmentUID;

		private DataColumn columnTimeByDay;

		private DataColumn columnProjectUID;

		private DataColumn columnTaskUID;

		private DataColumn columnAssignmentCost;

		private DataColumn columnAssignmentOvertimeCost;

		private DataColumn columnAssignmentActualCost;

		private DataColumn columnAssignmentActualOvertimeCost;

		private DataColumn columnAssignmentWork;

		private DataColumn columnAssignmentOvertimeWork;

		private DataColumn columnAssignmentActualWork;

		private DataColumn columnAssignmentActualOvertimeWork;

		private DataColumn columnAssignmentMaterialWork;

		private DataColumn columnAssignmentMaterialActualWork;

		private DataColumn columnAssignmentBudgetCost;

		private DataColumn columnAssignmentBudgetWork;

		private DataColumn columnAssignmentBudgetMaterialWork;

		private DataColumn columnAssignmentResourcePlanWork;

		private DataColumn columnTaskIsActive;

		private DataColumn columnAssignmentModifiedDate;

		private DataColumn columnFiscalPeriodUID;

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
		public DataColumn AssignmentCostColumn => columnAssignmentCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentOvertimeCostColumn => columnAssignmentOvertimeCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualCostColumn => columnAssignmentActualCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualOvertimeCostColumn => columnAssignmentActualOvertimeCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentWorkColumn => columnAssignmentWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentOvertimeWorkColumn => columnAssignmentOvertimeWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualWorkColumn => columnAssignmentActualWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualOvertimeWorkColumn => columnAssignmentActualOvertimeWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentMaterialWorkColumn => columnAssignmentMaterialWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentMaterialActualWorkColumn => columnAssignmentMaterialActualWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBudgetCostColumn => columnAssignmentBudgetCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBudgetWorkColumn => columnAssignmentBudgetWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBudgetMaterialWorkColumn => columnAssignmentBudgetMaterialWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentResourcePlanWorkColumn => columnAssignmentResourcePlanWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsActiveColumn => columnTaskIsActive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentModifiedDateColumn => columnAssignmentModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FiscalPeriodUIDColumn => columnFiscalPeriodUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedDataRow this[int index] => (AssignmentTimephasedDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentTimephasedDataRowChangeEventHandler AssignmentTimephasedDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentTimephasedDataRowChangeEventHandler AssignmentTimephasedDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentTimephasedDataRowChangeEventHandler AssignmentTimephasedDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentTimephasedDataRowChangeEventHandler AssignmentTimephasedDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedDataDataTable()
		{
			base.TableName = "AssignmentTimephasedData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentTimephasedDataDataTable(DataTable table)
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
		protected AssignmentTimephasedDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentTimephasedDataRow(AssignmentTimephasedDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedDataRow AddAssignmentTimephasedDataRow(Guid AssignmentUID, DateTime TimeByDay, Guid ProjectUID, Guid TaskUID, decimal AssignmentCost, decimal AssignmentOvertimeCost, decimal AssignmentActualCost, decimal AssignmentActualOvertimeCost, decimal AssignmentWork, decimal AssignmentOvertimeWork, decimal AssignmentActualWork, decimal AssignmentActualOvertimeWork, decimal AssignmentMaterialWork, decimal AssignmentMaterialActualWork, decimal AssignmentBudgetCost, decimal AssignmentBudgetWork, decimal AssignmentBudgetMaterialWork, decimal AssignmentResourcePlanWork, bool TaskIsActive, DateTime AssignmentModifiedDate, Guid FiscalPeriodUID)
		{
			AssignmentTimephasedDataRow assignmentTimephasedDataRow = (AssignmentTimephasedDataRow)NewRow();
			object[] itemArray = new object[21]
			{
				AssignmentUID, TimeByDay, ProjectUID, TaskUID, AssignmentCost, AssignmentOvertimeCost, AssignmentActualCost, AssignmentActualOvertimeCost, AssignmentWork, AssignmentOvertimeWork,
				AssignmentActualWork, AssignmentActualOvertimeWork, AssignmentMaterialWork, AssignmentMaterialActualWork, AssignmentBudgetCost, AssignmentBudgetWork, AssignmentBudgetMaterialWork, AssignmentResourcePlanWork, TaskIsActive, AssignmentModifiedDate,
				FiscalPeriodUID
			};
			assignmentTimephasedDataRow.ItemArray = itemArray;
			base.Rows.Add(assignmentTimephasedDataRow);
			return assignmentTimephasedDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedDataRow FindByAssignmentUIDTimeByDay(Guid AssignmentUID, DateTime TimeByDay)
		{
			return (AssignmentTimephasedDataRow)base.Rows.Find(new object[2] { AssignmentUID, TimeByDay });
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
			AssignmentTimephasedDataDataTable assignmentTimephasedDataDataTable = (AssignmentTimephasedDataDataTable)base.Clone();
			assignmentTimephasedDataDataTable.InitVars();
			return assignmentTimephasedDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentTimephasedDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnAssignmentUID = base.Columns["AssignmentUID"];
			columnTimeByDay = base.Columns["TimeByDay"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnTaskUID = base.Columns["TaskUID"];
			columnAssignmentCost = base.Columns["AssignmentCost"];
			columnAssignmentOvertimeCost = base.Columns["AssignmentOvertimeCost"];
			columnAssignmentActualCost = base.Columns["AssignmentActualCost"];
			columnAssignmentActualOvertimeCost = base.Columns["AssignmentActualOvertimeCost"];
			columnAssignmentWork = base.Columns["AssignmentWork"];
			columnAssignmentOvertimeWork = base.Columns["AssignmentOvertimeWork"];
			columnAssignmentActualWork = base.Columns["AssignmentActualWork"];
			columnAssignmentActualOvertimeWork = base.Columns["AssignmentActualOvertimeWork"];
			columnAssignmentMaterialWork = base.Columns["AssignmentMaterialWork"];
			columnAssignmentMaterialActualWork = base.Columns["AssignmentMaterialActualWork"];
			columnAssignmentBudgetCost = base.Columns["AssignmentBudgetCost"];
			columnAssignmentBudgetWork = base.Columns["AssignmentBudgetWork"];
			columnAssignmentBudgetMaterialWork = base.Columns["AssignmentBudgetMaterialWork"];
			columnAssignmentResourcePlanWork = base.Columns["AssignmentResourcePlanWork"];
			columnTaskIsActive = base.Columns["TaskIsActive"];
			columnAssignmentModifiedDate = base.Columns["AssignmentModifiedDate"];
			columnFiscalPeriodUID = base.Columns["FiscalPeriodUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnAssignmentUID = new DataColumn("AssignmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAssignmentUID);
			columnTimeByDay = new DataColumn("TimeByDay", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimeByDay);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnAssignmentCost = new DataColumn("AssignmentCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCost);
			columnAssignmentOvertimeCost = new DataColumn("AssignmentOvertimeCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentOvertimeCost);
			columnAssignmentActualCost = new DataColumn("AssignmentActualCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualCost);
			columnAssignmentActualOvertimeCost = new DataColumn("AssignmentActualOvertimeCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualOvertimeCost);
			columnAssignmentWork = new DataColumn("AssignmentWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentWork);
			columnAssignmentOvertimeWork = new DataColumn("AssignmentOvertimeWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentOvertimeWork);
			columnAssignmentActualWork = new DataColumn("AssignmentActualWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualWork);
			columnAssignmentActualOvertimeWork = new DataColumn("AssignmentActualOvertimeWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualOvertimeWork);
			columnAssignmentMaterialWork = new DataColumn("AssignmentMaterialWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentMaterialWork);
			columnAssignmentMaterialActualWork = new DataColumn("AssignmentMaterialActualWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentMaterialActualWork);
			columnAssignmentBudgetCost = new DataColumn("AssignmentBudgetCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBudgetCost);
			columnAssignmentBudgetWork = new DataColumn("AssignmentBudgetWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBudgetWork);
			columnAssignmentBudgetMaterialWork = new DataColumn("AssignmentBudgetMaterialWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBudgetMaterialWork);
			columnAssignmentResourcePlanWork = new DataColumn("AssignmentResourcePlanWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentResourcePlanWork);
			columnTaskIsActive = new DataColumn("TaskIsActive", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsActive);
			columnAssignmentModifiedDate = new DataColumn("AssignmentModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentModifiedDate);
			columnFiscalPeriodUID = new DataColumn("FiscalPeriodUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFiscalPeriodUID);
			base.Constraints.Add(new UniqueConstraint("ReportingAssignmentTimephasedDataSetKey1", new DataColumn[2] { columnAssignmentUID, columnTimeByDay }, isPrimaryKey: true));
			columnAssignmentUID.AllowDBNull = false;
			columnTimeByDay.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedDataRow NewAssignmentTimephasedDataRow()
		{
			return (AssignmentTimephasedDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentTimephasedDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentTimephasedDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentTimephasedDataRowChanged != null)
			{
				this.AssignmentTimephasedDataRowChanged(this, new AssignmentTimephasedDataRowChangeEvent((AssignmentTimephasedDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentTimephasedDataRowChanging != null)
			{
				this.AssignmentTimephasedDataRowChanging(this, new AssignmentTimephasedDataRowChangeEvent((AssignmentTimephasedDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentTimephasedDataRowDeleted != null)
			{
				this.AssignmentTimephasedDataRowDeleted(this, new AssignmentTimephasedDataRowChangeEvent((AssignmentTimephasedDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentTimephasedDataRowDeleting != null)
			{
				this.AssignmentTimephasedDataRowDeleting(this, new AssignmentTimephasedDataRowChangeEvent((AssignmentTimephasedDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentTimephasedDataRow(AssignmentTimephasedDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingAssignmentTimephasedDataSet reportingAssignmentTimephasedDataSet = new ReportingAssignmentTimephasedDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingAssignmentTimephasedDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentTimephasedDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingAssignmentTimephasedDataSet.GetSchemaSerializable();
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

	public class AssignmentTimephasedDataRow : DataRow
	{
		private AssignmentTimephasedDataDataTable tableAssignmentTimephasedData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AssignmentUID
		{
			get
			{
				return (Guid)base[tableAssignmentTimephasedData.AssignmentUIDColumn];
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TimeByDay
		{
			get
			{
				return (DateTime)base[tableAssignmentTimephasedData.TimeByDayColumn];
			}
			set
			{
				base[tableAssignmentTimephasedData.TimeByDayColumn] = value;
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
					return (Guid)base[tableAssignmentTimephasedData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.ProjectUIDColumn] = value;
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
					return (Guid)base[tableAssignmentTimephasedData.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.TaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCost' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentOvertimeCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentOvertimeCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentOvertimeCost' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentOvertimeCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentActualCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentActualCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualCost' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentActualCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentActualOvertimeCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentActualOvertimeCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualOvertimeCost' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentActualOvertimeCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentOvertimeWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentOvertimeWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentOvertimeWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentOvertimeWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentActualWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentActualWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentActualWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentActualOvertimeWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentActualOvertimeWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualOvertimeWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentActualOvertimeWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentMaterialWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentMaterialWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentMaterialWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentMaterialWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentMaterialActualWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentMaterialActualWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentMaterialActualWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentMaterialActualWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBudgetCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentBudgetCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBudgetCost' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentBudgetCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBudgetWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentBudgetWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBudgetWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentBudgetWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBudgetMaterialWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentBudgetMaterialWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBudgetMaterialWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentBudgetMaterialWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentResourcePlanWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentTimephasedData.AssignmentResourcePlanWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentResourcePlanWork' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentResourcePlanWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsActive
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentTimephasedData.TaskIsActiveColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsActive' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.TaskIsActiveColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentTimephasedData.AssignmentModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentModifiedDate' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.AssignmentModifiedDateColumn] = value;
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
					return (Guid)base[tableAssignmentTimephasedData.FiscalPeriodUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FiscalPeriodUID' in table 'AssignmentTimephasedData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentTimephasedData.FiscalPeriodUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentTimephasedDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentTimephasedData = (AssignmentTimephasedDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableAssignmentTimephasedData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableAssignmentTimephasedData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableAssignmentTimephasedData.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableAssignmentTimephasedData.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCostNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCostNull()
		{
			base[tableAssignmentTimephasedData.AssignmentCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentOvertimeCostNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentOvertimeCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentOvertimeCostNull()
		{
			base[tableAssignmentTimephasedData.AssignmentOvertimeCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualCostNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentActualCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualCostNull()
		{
			base[tableAssignmentTimephasedData.AssignmentActualCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualOvertimeCostNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentActualOvertimeCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualOvertimeCostNull()
		{
			base[tableAssignmentTimephasedData.AssignmentActualOvertimeCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentOvertimeWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentOvertimeWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentOvertimeWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentOvertimeWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentActualWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentActualWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualOvertimeWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentActualOvertimeWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualOvertimeWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentActualOvertimeWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentMaterialWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentMaterialWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentMaterialWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentMaterialWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentMaterialActualWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentMaterialActualWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentMaterialActualWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentMaterialActualWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBudgetCostNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentBudgetCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBudgetCostNull()
		{
			base[tableAssignmentTimephasedData.AssignmentBudgetCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBudgetWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentBudgetWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBudgetWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentBudgetWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBudgetMaterialWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentBudgetMaterialWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBudgetMaterialWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentBudgetMaterialWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentResourcePlanWorkNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentResourcePlanWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentResourcePlanWorkNull()
		{
			base[tableAssignmentTimephasedData.AssignmentResourcePlanWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsActiveNull()
		{
			return IsNull(tableAssignmentTimephasedData.TaskIsActiveColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsActiveNull()
		{
			base[tableAssignmentTimephasedData.TaskIsActiveColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentModifiedDateNull()
		{
			return IsNull(tableAssignmentTimephasedData.AssignmentModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentModifiedDateNull()
		{
			base[tableAssignmentTimephasedData.AssignmentModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFiscalPeriodUIDNull()
		{
			return IsNull(tableAssignmentTimephasedData.FiscalPeriodUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFiscalPeriodUIDNull()
		{
			base[tableAssignmentTimephasedData.FiscalPeriodUIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentTimephasedDataRowChangeEvent : EventArgs
	{
		private AssignmentTimephasedDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentTimephasedDataRowChangeEvent(AssignmentTimephasedDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private AssignmentTimephasedDataDataTable tableAssignmentTimephasedData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentTimephasedDataDataTable AssignmentTimephasedData => tableAssignmentTimephasedData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentTimephasedData, "FiscalPeriodUID", "AssignmentCost", "AssignmentResourcePlanWork", "AssignmentActualWork", "AssignmentActualCost", "AssignmentActualOvertimeWork", "AssignmentBudgetCost", "AssignmentMaterialActualWork", "TaskUID", "AssignmentOvertimeCost", "ProjectUID", "AssignmentActualOvertimeCost", "AssignmentBudgetMaterialWork", "AssignmentModifiedDate", "AssignmentWork", "AssignmentBudgetWork", "TimeByDay", "AssignmentOvertimeWork", "AssignmentUID", "TaskIsActive", "AssignmentMaterialWork");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingAssignmentTimephasedDataSet()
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
	protected ReportingAssignmentTimephasedDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["AssignmentTimephasedData"] != null)
			{
				base.Tables.Add(new AssignmentTimephasedDataDataTable(dataSet.Tables["AssignmentTimephasedData"]));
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
		ReportingAssignmentTimephasedDataSet reportingAssignmentTimephasedDataSet = (ReportingAssignmentTimephasedDataSet)base.Clone();
		reportingAssignmentTimephasedDataSet.InitVars();
		reportingAssignmentTimephasedDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingAssignmentTimephasedDataSet;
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
			if (dataSet.Tables["AssignmentTimephasedData"] != null)
			{
				base.Tables.Add(new AssignmentTimephasedDataDataTable(dataSet.Tables["AssignmentTimephasedData"]));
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
		tableAssignmentTimephasedData = (AssignmentTimephasedDataDataTable)base.Tables["AssignmentTimephasedData"];
		if (initTable && tableAssignmentTimephasedData != null)
		{
			tableAssignmentTimephasedData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingAssignmentTimephasedDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingAssignmentTimephasedDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableAssignmentTimephasedData = new AssignmentTimephasedDataDataTable();
		base.Tables.Add(tableAssignmentTimephasedData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentTimephasedData()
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
		ReportingAssignmentTimephasedDataSet reportingAssignmentTimephasedDataSet = new ReportingAssignmentTimephasedDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingAssignmentTimephasedDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingAssignmentTimephasedDataSet.GetSchemaSerializable();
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
