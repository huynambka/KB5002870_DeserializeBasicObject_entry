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
[XmlRoot("ReportingAssignmentFixedCostDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingAssignmentFixedCostDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void FixedCostAssignmentDataRowChangeEventHandler(object sender, FixedCostAssignmentDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class FixedCostAssignmentDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnProjectUID;

		private DataColumn columnResourceUID;

		private DataColumn columnTaskUID;

		private DataColumn columnAssignmentCost;

		private DataColumn columnAssignmentActualCost;

		private DataColumn columnAssignmentStartDate;

		private DataColumn columnAssignmentFinishDate;

		private DataColumn columnAssignmentActualStartDate;

		private DataColumn columnAssignmentActualFinishDate;

		private DataColumn columnAssignmentStartVariance;

		private DataColumn columnAssignmentFinishVariance;

		private DataColumn columnAssignmentCreatedRevisionCounter;

		private DataColumn columnAssignmentModifiedRevisionCounter;

		private DataColumn columnAssignmentCreatedDate;

		private DataColumn columnAssignmentModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceUIDColumn => columnResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentCostColumn => columnAssignmentCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualCostColumn => columnAssignmentActualCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentStartDateColumn => columnAssignmentStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentFinishDateColumn => columnAssignmentFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualStartDateColumn => columnAssignmentActualStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualFinishDateColumn => columnAssignmentActualFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentStartVarianceColumn => columnAssignmentStartVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentFinishVarianceColumn => columnAssignmentFinishVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentCreatedRevisionCounterColumn => columnAssignmentCreatedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentModifiedRevisionCounterColumn => columnAssignmentModifiedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentCreatedDateColumn => columnAssignmentCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentModifiedDateColumn => columnAssignmentModifiedDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FixedCostAssignmentDataRow this[int index] => (FixedCostAssignmentDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FixedCostAssignmentDataRowChangeEventHandler FixedCostAssignmentDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FixedCostAssignmentDataRowChangeEventHandler FixedCostAssignmentDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FixedCostAssignmentDataRowChangeEventHandler FixedCostAssignmentDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FixedCostAssignmentDataRowChangeEventHandler FixedCostAssignmentDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FixedCostAssignmentDataDataTable()
		{
			base.TableName = "FixedCostAssignmentData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal FixedCostAssignmentDataDataTable(DataTable table)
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
		protected FixedCostAssignmentDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddFixedCostAssignmentDataRow(FixedCostAssignmentDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FixedCostAssignmentDataRow AddFixedCostAssignmentDataRow(Guid ProjectUID, Guid ResourceUID, Guid TaskUID, decimal AssignmentCost, decimal AssignmentActualCost, DateTime AssignmentStartDate, DateTime AssignmentFinishDate, DateTime AssignmentActualStartDate, DateTime AssignmentActualFinishDate, decimal AssignmentStartVariance, decimal AssignmentFinishVariance, int AssignmentCreatedRevisionCounter, int AssignmentModifiedRevisionCounter, DateTime AssignmentCreatedDate, DateTime AssignmentModifiedDate)
		{
			FixedCostAssignmentDataRow fixedCostAssignmentDataRow = (FixedCostAssignmentDataRow)NewRow();
			object[] itemArray = new object[15]
			{
				ProjectUID, ResourceUID, TaskUID, AssignmentCost, AssignmentActualCost, AssignmentStartDate, AssignmentFinishDate, AssignmentActualStartDate, AssignmentActualFinishDate, AssignmentStartVariance,
				AssignmentFinishVariance, AssignmentCreatedRevisionCounter, AssignmentModifiedRevisionCounter, AssignmentCreatedDate, AssignmentModifiedDate
			};
			fixedCostAssignmentDataRow.ItemArray = itemArray;
			base.Rows.Add(fixedCostAssignmentDataRow);
			return fixedCostAssignmentDataRow;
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
			FixedCostAssignmentDataDataTable fixedCostAssignmentDataDataTable = (FixedCostAssignmentDataDataTable)base.Clone();
			fixedCostAssignmentDataDataTable.InitVars();
			return fixedCostAssignmentDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new FixedCostAssignmentDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnProjectUID = base.Columns["ProjectUID"];
			columnResourceUID = base.Columns["ResourceUID"];
			columnTaskUID = base.Columns["TaskUID"];
			columnAssignmentCost = base.Columns["AssignmentCost"];
			columnAssignmentActualCost = base.Columns["AssignmentActualCost"];
			columnAssignmentStartDate = base.Columns["AssignmentStartDate"];
			columnAssignmentFinishDate = base.Columns["AssignmentFinishDate"];
			columnAssignmentActualStartDate = base.Columns["AssignmentActualStartDate"];
			columnAssignmentActualFinishDate = base.Columns["AssignmentActualFinishDate"];
			columnAssignmentStartVariance = base.Columns["AssignmentStartVariance"];
			columnAssignmentFinishVariance = base.Columns["AssignmentFinishVariance"];
			columnAssignmentCreatedRevisionCounter = base.Columns["AssignmentCreatedRevisionCounter"];
			columnAssignmentModifiedRevisionCounter = base.Columns["AssignmentModifiedRevisionCounter"];
			columnAssignmentCreatedDate = base.Columns["AssignmentCreatedDate"];
			columnAssignmentModifiedDate = base.Columns["AssignmentModifiedDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnResourceUID = new DataColumn("ResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceUID);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnAssignmentCost = new DataColumn("AssignmentCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCost);
			columnAssignmentActualCost = new DataColumn("AssignmentActualCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualCost);
			columnAssignmentStartDate = new DataColumn("AssignmentStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentStartDate);
			columnAssignmentFinishDate = new DataColumn("AssignmentFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentFinishDate);
			columnAssignmentActualStartDate = new DataColumn("AssignmentActualStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualStartDate);
			columnAssignmentActualFinishDate = new DataColumn("AssignmentActualFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualFinishDate);
			columnAssignmentStartVariance = new DataColumn("AssignmentStartVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentStartVariance);
			columnAssignmentFinishVariance = new DataColumn("AssignmentFinishVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentFinishVariance);
			columnAssignmentCreatedRevisionCounter = new DataColumn("AssignmentCreatedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCreatedRevisionCounter);
			columnAssignmentModifiedRevisionCounter = new DataColumn("AssignmentModifiedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAssignmentModifiedRevisionCounter);
			columnAssignmentCreatedDate = new DataColumn("AssignmentCreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCreatedDate);
			columnAssignmentModifiedDate = new DataColumn("AssignmentModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentModifiedDate);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FixedCostAssignmentDataRow NewFixedCostAssignmentDataRow()
		{
			return (FixedCostAssignmentDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new FixedCostAssignmentDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(FixedCostAssignmentDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.FixedCostAssignmentDataRowChanged != null)
			{
				this.FixedCostAssignmentDataRowChanged(this, new FixedCostAssignmentDataRowChangeEvent((FixedCostAssignmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.FixedCostAssignmentDataRowChanging != null)
			{
				this.FixedCostAssignmentDataRowChanging(this, new FixedCostAssignmentDataRowChangeEvent((FixedCostAssignmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.FixedCostAssignmentDataRowDeleted != null)
			{
				this.FixedCostAssignmentDataRowDeleted(this, new FixedCostAssignmentDataRowChangeEvent((FixedCostAssignmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.FixedCostAssignmentDataRowDeleting != null)
			{
				this.FixedCostAssignmentDataRowDeleting(this, new FixedCostAssignmentDataRowChangeEvent((FixedCostAssignmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveFixedCostAssignmentDataRow(FixedCostAssignmentDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingAssignmentFixedCostDataSet reportingAssignmentFixedCostDataSet = new ReportingAssignmentFixedCostDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingAssignmentFixedCostDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "FixedCostAssignmentDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingAssignmentFixedCostDataSet.GetSchemaSerializable();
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

	public class FixedCostAssignmentDataRow : DataRow
	{
		private FixedCostAssignmentDataDataTable tableFixedCostAssignmentData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableFixedCostAssignmentData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableFixedCostAssignmentData.ResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceUID' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.ResourceUIDColumn] = value;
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
					return (Guid)base[tableFixedCostAssignmentData.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.TaskUIDColumn] = value;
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
					return (decimal)base[tableFixedCostAssignmentData.AssignmentCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCost' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentCostColumn] = value;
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
					return (decimal)base[tableFixedCostAssignmentData.AssignmentActualCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualCost' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentActualCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableFixedCostAssignmentData.AssignmentStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentStartDate' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableFixedCostAssignmentData.AssignmentFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentFinishDate' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentActualStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableFixedCostAssignmentData.AssignmentActualStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualStartDate' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentActualStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentActualFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableFixedCostAssignmentData.AssignmentActualFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualFinishDate' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentActualFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentStartVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableFixedCostAssignmentData.AssignmentStartVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentStartVariance' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentStartVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentFinishVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableFixedCostAssignmentData.AssignmentFinishVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentFinishVariance' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentFinishVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AssignmentCreatedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableFixedCostAssignmentData.AssignmentCreatedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCreatedRevisionCounter' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentCreatedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AssignmentModifiedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableFixedCostAssignmentData.AssignmentModifiedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentModifiedRevisionCounter' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentModifiedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentCreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableFixedCostAssignmentData.AssignmentCreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCreatedDate' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentCreatedDateColumn] = value;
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
					return (DateTime)base[tableFixedCostAssignmentData.AssignmentModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentModifiedDate' in table 'FixedCostAssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFixedCostAssignmentData.AssignmentModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal FixedCostAssignmentDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableFixedCostAssignmentData = (FixedCostAssignmentDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableFixedCostAssignmentData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableFixedCostAssignmentData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceUIDNull()
		{
			return IsNull(tableFixedCostAssignmentData.ResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceUIDNull()
		{
			base[tableFixedCostAssignmentData.ResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableFixedCostAssignmentData.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableFixedCostAssignmentData.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCostNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCostNull()
		{
			base[tableFixedCostAssignmentData.AssignmentCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualCostNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentActualCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualCostNull()
		{
			base[tableFixedCostAssignmentData.AssignmentActualCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentStartDateNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentStartDateNull()
		{
			base[tableFixedCostAssignmentData.AssignmentStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentFinishDateNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentFinishDateNull()
		{
			base[tableFixedCostAssignmentData.AssignmentFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualStartDateNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentActualStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualStartDateNull()
		{
			base[tableFixedCostAssignmentData.AssignmentActualStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualFinishDateNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentActualFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualFinishDateNull()
		{
			base[tableFixedCostAssignmentData.AssignmentActualFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentStartVarianceNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentStartVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentStartVarianceNull()
		{
			base[tableFixedCostAssignmentData.AssignmentStartVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentFinishVarianceNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentFinishVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentFinishVarianceNull()
		{
			base[tableFixedCostAssignmentData.AssignmentFinishVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCreatedRevisionCounterNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentCreatedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCreatedRevisionCounterNull()
		{
			base[tableFixedCostAssignmentData.AssignmentCreatedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentModifiedRevisionCounterNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentModifiedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentModifiedRevisionCounterNull()
		{
			base[tableFixedCostAssignmentData.AssignmentModifiedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCreatedDateNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentCreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCreatedDateNull()
		{
			base[tableFixedCostAssignmentData.AssignmentCreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentModifiedDateNull()
		{
			return IsNull(tableFixedCostAssignmentData.AssignmentModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentModifiedDateNull()
		{
			base[tableFixedCostAssignmentData.AssignmentModifiedDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class FixedCostAssignmentDataRowChangeEvent : EventArgs
	{
		private FixedCostAssignmentDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FixedCostAssignmentDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FixedCostAssignmentDataRowChangeEvent(FixedCostAssignmentDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private FixedCostAssignmentDataDataTable tableFixedCostAssignmentData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public FixedCostAssignmentDataDataTable FixedCostAssignmentData => tableFixedCostAssignmentData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(FixedCostAssignmentData, "AssignmentCost", "AssignmentStartVariance", "AssignmentFinishDate", "AssignmentStartDate", "AssignmentActualCost", "AssignmentActualStartDate", "AssignmentModifiedDate", "TaskUID", "AssignmentCreatedRevisionCounter", "ProjectUID", "AssignmentCreatedDate", "AssignmentActualFinishDate", "ResourceUID", "AssignmentModifiedRevisionCounter", "AssignmentFinishVariance");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingAssignmentFixedCostDataSet()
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
	protected ReportingAssignmentFixedCostDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["FixedCostAssignmentData"] != null)
			{
				base.Tables.Add(new FixedCostAssignmentDataDataTable(dataSet.Tables["FixedCostAssignmentData"]));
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
		ReportingAssignmentFixedCostDataSet reportingAssignmentFixedCostDataSet = (ReportingAssignmentFixedCostDataSet)base.Clone();
		reportingAssignmentFixedCostDataSet.InitVars();
		reportingAssignmentFixedCostDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingAssignmentFixedCostDataSet;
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
			if (dataSet.Tables["FixedCostAssignmentData"] != null)
			{
				base.Tables.Add(new FixedCostAssignmentDataDataTable(dataSet.Tables["FixedCostAssignmentData"]));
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
		tableFixedCostAssignmentData = (FixedCostAssignmentDataDataTable)base.Tables["FixedCostAssignmentData"];
		if (initTable && tableFixedCostAssignmentData != null)
		{
			tableFixedCostAssignmentData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingAssignmentFixedCostDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingAssignmentFixedCostDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableFixedCostAssignmentData = new FixedCostAssignmentDataDataTable();
		base.Tables.Add(tableFixedCostAssignmentData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeFixedCostAssignmentData()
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
		ReportingAssignmentFixedCostDataSet reportingAssignmentFixedCostDataSet = new ReportingAssignmentFixedCostDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingAssignmentFixedCostDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingAssignmentFixedCostDataSet.GetSchemaSerializable();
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
