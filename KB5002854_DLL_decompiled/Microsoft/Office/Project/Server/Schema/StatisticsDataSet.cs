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
[XmlRoot("StatisticsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class StatisticsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void StatisticsRowChangeEventHandler(object sender, StatisticsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourceIndependentRowChangeEventHandler(object sender, ResourceIndependentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LeveledScheduleRowChangeEventHandler(object sender, LeveledScheduleRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class StatisticsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnModelUID;

		private DataColumn columnActualCost;

		private DataColumn columnActualExpense;

		private DataColumn columnStatistics_Id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelUIDColumn => columnModelUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualCostColumn => columnActualCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualExpenseColumn => columnActualExpense;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Statistics_IdColumn => columnStatistics_Id;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatisticsRow this[int index] => (StatisticsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatisticsRowChangeEventHandler StatisticsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatisticsRowChangeEventHandler StatisticsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatisticsRowChangeEventHandler StatisticsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatisticsRowChangeEventHandler StatisticsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatisticsDataTable()
		{
			base.TableName = "Statistics";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatisticsDataTable(DataTable table)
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
		protected StatisticsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddStatisticsRow(StatisticsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatisticsRow AddStatisticsRow(Guid ModelUID, double ActualCost, double ActualExpense)
		{
			StatisticsRow statisticsRow = (StatisticsRow)NewRow();
			object[] itemArray = new object[4] { ModelUID, ActualCost, ActualExpense, null };
			statisticsRow.ItemArray = itemArray;
			base.Rows.Add(statisticsRow);
			return statisticsRow;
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
			StatisticsDataTable statisticsDataTable = (StatisticsDataTable)base.Clone();
			statisticsDataTable.InitVars();
			return statisticsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new StatisticsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnModelUID = base.Columns["ModelUID"];
			columnActualCost = base.Columns["ActualCost"];
			columnActualExpense = base.Columns["ActualExpense"];
			columnStatistics_Id = base.Columns["Statistics_Id"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnModelUID = new DataColumn("ModelUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModelUID);
			columnActualCost = new DataColumn("ActualCost", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnActualCost);
			columnActualExpense = new DataColumn("ActualExpense", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnActualExpense);
			columnStatistics_Id = new DataColumn("Statistics_Id", typeof(int), null, MappingType.Hidden);
			base.Columns.Add(columnStatistics_Id);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnStatistics_Id }, isPrimaryKey: true));
			columnModelUID.AllowDBNull = false;
			columnActualCost.AllowDBNull = false;
			columnActualExpense.AllowDBNull = false;
			columnStatistics_Id.AutoIncrement = true;
			columnStatistics_Id.AllowDBNull = false;
			columnStatistics_Id.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatisticsRow NewStatisticsRow()
		{
			return (StatisticsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new StatisticsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(StatisticsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.StatisticsRowChanged != null)
			{
				this.StatisticsRowChanged(this, new StatisticsRowChangeEvent((StatisticsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.StatisticsRowChanging != null)
			{
				this.StatisticsRowChanging(this, new StatisticsRowChangeEvent((StatisticsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.StatisticsRowDeleted != null)
			{
				this.StatisticsRowDeleted(this, new StatisticsRowChangeEvent((StatisticsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.StatisticsRowDeleting != null)
			{
				this.StatisticsRowDeleting(this, new StatisticsRowChangeEvent((StatisticsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveStatisticsRow(StatisticsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatisticsDataSet statisticsDataSet = new StatisticsDataSet();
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
			xmlSchemaAttribute.FixedValue = statisticsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "StatisticsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statisticsDataSet.GetSchemaSerializable();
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
	public class ResourceIndependentDataTable : DataTable, IEnumerable
	{
		private DataColumn columnStartDate;

		private DataColumn columnFinishDate;

		private DataColumn columnUtilization;

		private DataColumn columnTotalWork;

		private DataColumn columnOverheadWork;

		private DataColumn columnTotalCost;

		private DataColumn columnOverheadCost;

		private DataColumn columnStatistics_Id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn StartDateColumn => columnStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FinishDateColumn => columnFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UtilizationColumn => columnUtilization;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TotalWorkColumn => columnTotalWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OverheadWorkColumn => columnOverheadWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TotalCostColumn => columnTotalCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OverheadCostColumn => columnOverheadCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Statistics_IdColumn => columnStatistics_Id;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceIndependentRow this[int index] => (ResourceIndependentRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceIndependentRowChangeEventHandler ResourceIndependentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceIndependentRowChangeEventHandler ResourceIndependentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceIndependentRowChangeEventHandler ResourceIndependentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceIndependentRowChangeEventHandler ResourceIndependentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceIndependentDataTable()
		{
			base.TableName = "ResourceIndependent";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceIndependentDataTable(DataTable table)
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
		protected ResourceIndependentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourceIndependentRow(ResourceIndependentRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceIndependentRow AddResourceIndependentRow(DateTime StartDate, DateTime FinishDate, long Utilization, double TotalWork, double OverheadWork, double TotalCost, double OverheadCost, StatisticsRow parentStatisticsRowByStatistics_ResourceIndependent)
		{
			ResourceIndependentRow resourceIndependentRow = (ResourceIndependentRow)NewRow();
			object[] array = new object[8] { StartDate, FinishDate, Utilization, TotalWork, OverheadWork, TotalCost, OverheadCost, null };
			if (parentStatisticsRowByStatistics_ResourceIndependent != null)
			{
				array[7] = parentStatisticsRowByStatistics_ResourceIndependent[3];
			}
			resourceIndependentRow.ItemArray = array;
			base.Rows.Add(resourceIndependentRow);
			return resourceIndependentRow;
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
			ResourceIndependentDataTable resourceIndependentDataTable = (ResourceIndependentDataTable)base.Clone();
			resourceIndependentDataTable.InitVars();
			return resourceIndependentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourceIndependentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnStartDate = base.Columns["StartDate"];
			columnFinishDate = base.Columns["FinishDate"];
			columnUtilization = base.Columns["Utilization"];
			columnTotalWork = base.Columns["TotalWork"];
			columnOverheadWork = base.Columns["OverheadWork"];
			columnTotalCost = base.Columns["TotalCost"];
			columnOverheadCost = base.Columns["OverheadCost"];
			columnStatistics_Id = base.Columns["Statistics_Id"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnStartDate = new DataColumn("StartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnStartDate);
			columnFinishDate = new DataColumn("FinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnFinishDate);
			columnUtilization = new DataColumn("Utilization", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnUtilization);
			columnTotalWork = new DataColumn("TotalWork", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTotalWork);
			columnOverheadWork = new DataColumn("OverheadWork", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnOverheadWork);
			columnTotalCost = new DataColumn("TotalCost", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTotalCost);
			columnOverheadCost = new DataColumn("OverheadCost", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnOverheadCost);
			columnStatistics_Id = new DataColumn("Statistics_Id", typeof(int), null, MappingType.Hidden);
			base.Columns.Add(columnStatistics_Id);
			columnStartDate.AllowDBNull = false;
			columnFinishDate.AllowDBNull = false;
			columnUtilization.AllowDBNull = false;
			columnTotalWork.AllowDBNull = false;
			columnOverheadWork.AllowDBNull = false;
			columnTotalCost.AllowDBNull = false;
			columnOverheadCost.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceIndependentRow NewResourceIndependentRow()
		{
			return (ResourceIndependentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourceIndependentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourceIndependentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourceIndependentRowChanged != null)
			{
				this.ResourceIndependentRowChanged(this, new ResourceIndependentRowChangeEvent((ResourceIndependentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourceIndependentRowChanging != null)
			{
				this.ResourceIndependentRowChanging(this, new ResourceIndependentRowChangeEvent((ResourceIndependentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourceIndependentRowDeleted != null)
			{
				this.ResourceIndependentRowDeleted(this, new ResourceIndependentRowChangeEvent((ResourceIndependentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourceIndependentRowDeleting != null)
			{
				this.ResourceIndependentRowDeleting(this, new ResourceIndependentRowChangeEvent((ResourceIndependentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourceIndependentRow(ResourceIndependentRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatisticsDataSet statisticsDataSet = new StatisticsDataSet();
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
			xmlSchemaAttribute.FixedValue = statisticsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourceIndependentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statisticsDataSet.GetSchemaSerializable();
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
	public class LeveledScheduleDataTable : DataTable, IEnumerable
	{
		private DataColumn columnStartDate;

		private DataColumn columnFinishDate;

		private DataColumn columnUtilization;

		private DataColumn columnTotalWork;

		private DataColumn columnOverheadWork;

		private DataColumn columnTotalCost;

		private DataColumn columnOverheadCost;

		private DataColumn columnStatistics_Id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn StartDateColumn => columnStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FinishDateColumn => columnFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UtilizationColumn => columnUtilization;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TotalWorkColumn => columnTotalWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OverheadWorkColumn => columnOverheadWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TotalCostColumn => columnTotalCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OverheadCostColumn => columnOverheadCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Statistics_IdColumn => columnStatistics_Id;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LeveledScheduleRow this[int index] => (LeveledScheduleRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LeveledScheduleRowChangeEventHandler LeveledScheduleRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LeveledScheduleRowChangeEventHandler LeveledScheduleRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LeveledScheduleRowChangeEventHandler LeveledScheduleRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LeveledScheduleRowChangeEventHandler LeveledScheduleRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LeveledScheduleDataTable()
		{
			base.TableName = "LeveledSchedule";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LeveledScheduleDataTable(DataTable table)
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
		protected LeveledScheduleDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLeveledScheduleRow(LeveledScheduleRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LeveledScheduleRow AddLeveledScheduleRow(DateTime StartDate, DateTime FinishDate, long Utilization, double TotalWork, double OverheadWork, double TotalCost, double OverheadCost, StatisticsRow parentStatisticsRowByStatistics_LeveledSchedule)
		{
			LeveledScheduleRow leveledScheduleRow = (LeveledScheduleRow)NewRow();
			object[] array = new object[8] { StartDate, FinishDate, Utilization, TotalWork, OverheadWork, TotalCost, OverheadCost, null };
			if (parentStatisticsRowByStatistics_LeveledSchedule != null)
			{
				array[7] = parentStatisticsRowByStatistics_LeveledSchedule[3];
			}
			leveledScheduleRow.ItemArray = array;
			base.Rows.Add(leveledScheduleRow);
			return leveledScheduleRow;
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
			LeveledScheduleDataTable leveledScheduleDataTable = (LeveledScheduleDataTable)base.Clone();
			leveledScheduleDataTable.InitVars();
			return leveledScheduleDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LeveledScheduleDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnStartDate = base.Columns["StartDate"];
			columnFinishDate = base.Columns["FinishDate"];
			columnUtilization = base.Columns["Utilization"];
			columnTotalWork = base.Columns["TotalWork"];
			columnOverheadWork = base.Columns["OverheadWork"];
			columnTotalCost = base.Columns["TotalCost"];
			columnOverheadCost = base.Columns["OverheadCost"];
			columnStatistics_Id = base.Columns["Statistics_Id"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnStartDate = new DataColumn("StartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnStartDate);
			columnFinishDate = new DataColumn("FinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnFinishDate);
			columnUtilization = new DataColumn("Utilization", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnUtilization);
			columnTotalWork = new DataColumn("TotalWork", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTotalWork);
			columnOverheadWork = new DataColumn("OverheadWork", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnOverheadWork);
			columnTotalCost = new DataColumn("TotalCost", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTotalCost);
			columnOverheadCost = new DataColumn("OverheadCost", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnOverheadCost);
			columnStatistics_Id = new DataColumn("Statistics_Id", typeof(int), null, MappingType.Hidden);
			base.Columns.Add(columnStatistics_Id);
			columnStartDate.AllowDBNull = false;
			columnFinishDate.AllowDBNull = false;
			columnUtilization.AllowDBNull = false;
			columnTotalWork.AllowDBNull = false;
			columnOverheadWork.AllowDBNull = false;
			columnTotalCost.AllowDBNull = false;
			columnOverheadCost.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LeveledScheduleRow NewLeveledScheduleRow()
		{
			return (LeveledScheduleRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LeveledScheduleRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LeveledScheduleRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LeveledScheduleRowChanged != null)
			{
				this.LeveledScheduleRowChanged(this, new LeveledScheduleRowChangeEvent((LeveledScheduleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LeveledScheduleRowChanging != null)
			{
				this.LeveledScheduleRowChanging(this, new LeveledScheduleRowChangeEvent((LeveledScheduleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LeveledScheduleRowDeleted != null)
			{
				this.LeveledScheduleRowDeleted(this, new LeveledScheduleRowChangeEvent((LeveledScheduleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LeveledScheduleRowDeleting != null)
			{
				this.LeveledScheduleRowDeleting(this, new LeveledScheduleRowChangeEvent((LeveledScheduleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLeveledScheduleRow(LeveledScheduleRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatisticsDataSet statisticsDataSet = new StatisticsDataSet();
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
			xmlSchemaAttribute.FixedValue = statisticsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LeveledScheduleDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statisticsDataSet.GetSchemaSerializable();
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

	public class StatisticsRow : DataRow
	{
		private StatisticsDataTable tableStatistics;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModelUID
		{
			get
			{
				return (Guid)base[tableStatistics.ModelUIDColumn];
			}
			set
			{
				base[tableStatistics.ModelUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ActualCost
		{
			get
			{
				return (double)base[tableStatistics.ActualCostColumn];
			}
			set
			{
				base[tableStatistics.ActualCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ActualExpense
		{
			get
			{
				return (double)base[tableStatistics.ActualExpenseColumn];
			}
			set
			{
				base[tableStatistics.ActualExpenseColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Statistics_Id
		{
			get
			{
				return (int)base[tableStatistics.Statistics_IdColumn];
			}
			set
			{
				base[tableStatistics.Statistics_IdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatisticsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableStatistics = (StatisticsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceIndependentRow[] GetResourceIndependentRows()
		{
			if (base.Table.ChildRelations["Statistics_ResourceIndependent"] == null)
			{
				return new ResourceIndependentRow[0];
			}
			return (ResourceIndependentRow[])GetChildRows(base.Table.ChildRelations["Statistics_ResourceIndependent"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LeveledScheduleRow[] GetLeveledScheduleRows()
		{
			if (base.Table.ChildRelations["Statistics_LeveledSchedule"] == null)
			{
				return new LeveledScheduleRow[0];
			}
			return (LeveledScheduleRow[])GetChildRows(base.Table.ChildRelations["Statistics_LeveledSchedule"]);
		}
	}

	public class ResourceIndependentRow : DataRow
	{
		private ResourceIndependentDataTable tableResourceIndependent;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime StartDate
		{
			get
			{
				return (DateTime)base[tableResourceIndependent.StartDateColumn];
			}
			set
			{
				base[tableResourceIndependent.StartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime FinishDate
		{
			get
			{
				return (DateTime)base[tableResourceIndependent.FinishDateColumn];
			}
			set
			{
				base[tableResourceIndependent.FinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long Utilization
		{
			get
			{
				return (long)base[tableResourceIndependent.UtilizationColumn];
			}
			set
			{
				base[tableResourceIndependent.UtilizationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TotalWork
		{
			get
			{
				return (double)base[tableResourceIndependent.TotalWorkColumn];
			}
			set
			{
				base[tableResourceIndependent.TotalWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double OverheadWork
		{
			get
			{
				return (double)base[tableResourceIndependent.OverheadWorkColumn];
			}
			set
			{
				base[tableResourceIndependent.OverheadWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TotalCost
		{
			get
			{
				return (double)base[tableResourceIndependent.TotalCostColumn];
			}
			set
			{
				base[tableResourceIndependent.TotalCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double OverheadCost
		{
			get
			{
				return (double)base[tableResourceIndependent.OverheadCostColumn];
			}
			set
			{
				base[tableResourceIndependent.OverheadCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Statistics_Id
		{
			get
			{
				try
				{
					return (int)base[tableResourceIndependent.Statistics_IdColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Statistics_Id' in table 'ResourceIndependent' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceIndependent.Statistics_IdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatisticsRow StatisticsRow
		{
			get
			{
				return (StatisticsRow)GetParentRow(base.Table.ParentRelations["Statistics_ResourceIndependent"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["Statistics_ResourceIndependent"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceIndependentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResourceIndependent = (ResourceIndependentDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsStatistics_IdNull()
		{
			return IsNull(tableResourceIndependent.Statistics_IdColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetStatistics_IdNull()
		{
			base[tableResourceIndependent.Statistics_IdColumn] = Convert.DBNull;
		}
	}

	public class LeveledScheduleRow : DataRow
	{
		private LeveledScheduleDataTable tableLeveledSchedule;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime StartDate
		{
			get
			{
				return (DateTime)base[tableLeveledSchedule.StartDateColumn];
			}
			set
			{
				base[tableLeveledSchedule.StartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime FinishDate
		{
			get
			{
				return (DateTime)base[tableLeveledSchedule.FinishDateColumn];
			}
			set
			{
				base[tableLeveledSchedule.FinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long Utilization
		{
			get
			{
				return (long)base[tableLeveledSchedule.UtilizationColumn];
			}
			set
			{
				base[tableLeveledSchedule.UtilizationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TotalWork
		{
			get
			{
				return (double)base[tableLeveledSchedule.TotalWorkColumn];
			}
			set
			{
				base[tableLeveledSchedule.TotalWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double OverheadWork
		{
			get
			{
				return (double)base[tableLeveledSchedule.OverheadWorkColumn];
			}
			set
			{
				base[tableLeveledSchedule.OverheadWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TotalCost
		{
			get
			{
				return (double)base[tableLeveledSchedule.TotalCostColumn];
			}
			set
			{
				base[tableLeveledSchedule.TotalCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double OverheadCost
		{
			get
			{
				return (double)base[tableLeveledSchedule.OverheadCostColumn];
			}
			set
			{
				base[tableLeveledSchedule.OverheadCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Statistics_Id
		{
			get
			{
				try
				{
					return (int)base[tableLeveledSchedule.Statistics_IdColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Statistics_Id' in table 'LeveledSchedule' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLeveledSchedule.Statistics_IdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatisticsRow StatisticsRow
		{
			get
			{
				return (StatisticsRow)GetParentRow(base.Table.ParentRelations["Statistics_LeveledSchedule"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["Statistics_LeveledSchedule"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LeveledScheduleRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLeveledSchedule = (LeveledScheduleDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsStatistics_IdNull()
		{
			return IsNull(tableLeveledSchedule.Statistics_IdColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetStatistics_IdNull()
		{
			base[tableLeveledSchedule.Statistics_IdColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class StatisticsRowChangeEvent : EventArgs
	{
		private StatisticsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatisticsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatisticsRowChangeEvent(StatisticsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourceIndependentRowChangeEvent : EventArgs
	{
		private ResourceIndependentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceIndependentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceIndependentRowChangeEvent(ResourceIndependentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LeveledScheduleRowChangeEvent : EventArgs
	{
		private LeveledScheduleRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LeveledScheduleRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LeveledScheduleRowChangeEvent(LeveledScheduleRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private StatisticsDataTable tableStatistics;

	private ResourceIndependentDataTable tableResourceIndependent;

	private LeveledScheduleDataTable tableLeveledSchedule;

	private DataRelation relationStatistics_ResourceIndependent;

	private DataRelation relationStatistics_LeveledSchedule;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatisticsDataTable Statistics => tableStatistics;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceIndependentDataTable ResourceIndependent => tableResourceIndependent;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LeveledScheduleDataTable LeveledSchedule => tableLeveledSchedule;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Statistics, "ActualCost", "LeveledSchedule", "ResourceIndependent", "ActualExpense", "ModelUID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatisticsDataSet()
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
	protected StatisticsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Statistics"] != null)
			{
				base.Tables.Add(new StatisticsDataTable(dataSet.Tables["Statistics"]));
			}
			if (dataSet.Tables["ResourceIndependent"] != null)
			{
				base.Tables.Add(new ResourceIndependentDataTable(dataSet.Tables["ResourceIndependent"]));
			}
			if (dataSet.Tables["LeveledSchedule"] != null)
			{
				base.Tables.Add(new LeveledScheduleDataTable(dataSet.Tables["LeveledSchedule"]));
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
		StatisticsDataSet statisticsDataSet = (StatisticsDataSet)base.Clone();
		statisticsDataSet.InitVars();
		statisticsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return statisticsDataSet;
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
			if (dataSet.Tables["Statistics"] != null)
			{
				base.Tables.Add(new StatisticsDataTable(dataSet.Tables["Statistics"]));
			}
			if (dataSet.Tables["ResourceIndependent"] != null)
			{
				base.Tables.Add(new ResourceIndependentDataTable(dataSet.Tables["ResourceIndependent"]));
			}
			if (dataSet.Tables["LeveledSchedule"] != null)
			{
				base.Tables.Add(new LeveledScheduleDataTable(dataSet.Tables["LeveledSchedule"]));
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
		tableStatistics = (StatisticsDataTable)base.Tables["Statistics"];
		if (initTable && tableStatistics != null)
		{
			tableStatistics.InitVars();
		}
		tableResourceIndependent = (ResourceIndependentDataTable)base.Tables["ResourceIndependent"];
		if (initTable && tableResourceIndependent != null)
		{
			tableResourceIndependent.InitVars();
		}
		tableLeveledSchedule = (LeveledScheduleDataTable)base.Tables["LeveledSchedule"];
		if (initTable && tableLeveledSchedule != null)
		{
			tableLeveledSchedule.InitVars();
		}
		relationStatistics_ResourceIndependent = Relations["Statistics_ResourceIndependent"];
		relationStatistics_LeveledSchedule = Relations["Statistics_LeveledSchedule"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "StatisticsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/StatisticsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableStatistics = new StatisticsDataTable();
		base.Tables.Add(tableStatistics);
		tableResourceIndependent = new ResourceIndependentDataTable();
		base.Tables.Add(tableResourceIndependent);
		tableLeveledSchedule = new LeveledScheduleDataTable();
		base.Tables.Add(tableLeveledSchedule);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("Statistics_ResourceIndependent", new DataColumn[1] { tableStatistics.Statistics_IdColumn }, new DataColumn[1] { tableResourceIndependent.Statistics_IdColumn });
		tableResourceIndependent.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("Statistics_LeveledSchedule", new DataColumn[1] { tableStatistics.Statistics_IdColumn }, new DataColumn[1] { tableLeveledSchedule.Statistics_IdColumn });
		tableLeveledSchedule.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationStatistics_ResourceIndependent = new DataRelation("Statistics_ResourceIndependent", new DataColumn[1] { tableStatistics.Statistics_IdColumn }, new DataColumn[1] { tableResourceIndependent.Statistics_IdColumn }, createConstraints: false);
		relationStatistics_ResourceIndependent.Nested = true;
		Relations.Add(relationStatistics_ResourceIndependent);
		relationStatistics_LeveledSchedule = new DataRelation("Statistics_LeveledSchedule", new DataColumn[1] { tableStatistics.Statistics_IdColumn }, new DataColumn[1] { tableLeveledSchedule.Statistics_IdColumn }, createConstraints: false);
		relationStatistics_LeveledSchedule.Nested = true;
		Relations.Add(relationStatistics_LeveledSchedule);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeStatistics()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResourceIndependent()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLeveledSchedule()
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
		StatisticsDataSet statisticsDataSet = new StatisticsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = statisticsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = statisticsDataSet.GetSchemaSerializable();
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
