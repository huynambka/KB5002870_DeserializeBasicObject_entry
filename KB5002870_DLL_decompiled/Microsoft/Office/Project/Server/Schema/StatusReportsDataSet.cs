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
[XmlRoot("StatusReportsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class StatusReportsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ReportsRowChangeEventHandler(object sender, ReportsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void FrequenciesRowChangeEventHandler(object sender, FrequenciesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RequestsRowChangeEventHandler(object sender, RequestsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResponsesRowChangeEventHandler(object sender, ResponsesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DistributionRowChangeEventHandler(object sender, DistributionRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SectionsRowChangeEventHandler(object sender, SectionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PeriodsRowChangeEventHandler(object sender, PeriodsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ReportsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSR_UID;

		private DataColumn columnSR_MGR_RES_UID;

		private DataColumn columnSR_NAME;

		private DataColumn columnSR_IS_ENABLED;

		private DataColumn columnSR_IS_UNREQUESTED;

		private DataColumn columnSR_FORMAT;

		private DataColumn columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_UIDColumn => columnSR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_MGR_RES_UIDColumn => columnSR_MGR_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_NAMEColumn => columnSR_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_IS_ENABLEDColumn => columnSR_IS_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_IS_UNREQUESTEDColumn => columnSR_IS_UNREQUESTED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FORMATColumn => columnSR_FORMAT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsRow this[int index] => (ReportsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ReportsRowChangeEventHandler ReportsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ReportsRowChangeEventHandler ReportsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ReportsRowChangeEventHandler ReportsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ReportsRowChangeEventHandler ReportsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsDataTable()
		{
			base.TableName = "Reports";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ReportsDataTable(DataTable table)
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
		protected ReportsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddReportsRow(ReportsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsRow AddReportsRow(Guid SR_UID, Guid SR_MGR_RES_UID, string SR_NAME, bool SR_IS_ENABLED, bool SR_IS_UNREQUESTED, string SR_FORMAT, string RES_NAME)
		{
			ReportsRow reportsRow = (ReportsRow)NewRow();
			object[] itemArray = new object[7] { SR_UID, SR_MGR_RES_UID, SR_NAME, SR_IS_ENABLED, SR_IS_UNREQUESTED, SR_FORMAT, RES_NAME };
			reportsRow.ItemArray = itemArray;
			base.Rows.Add(reportsRow);
			return reportsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsRow FindBySR_UID(Guid SR_UID)
		{
			return (ReportsRow)base.Rows.Find(new object[1] { SR_UID });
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
			ReportsDataTable reportsDataTable = (ReportsDataTable)base.Clone();
			reportsDataTable.InitVars();
			return reportsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ReportsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSR_UID = base.Columns["SR_UID"];
			columnSR_MGR_RES_UID = base.Columns["SR_MGR_RES_UID"];
			columnSR_NAME = base.Columns["SR_NAME"];
			columnSR_IS_ENABLED = base.Columns["SR_IS_ENABLED"];
			columnSR_IS_UNREQUESTED = base.Columns["SR_IS_UNREQUESTED"];
			columnSR_FORMAT = base.Columns["SR_FORMAT"];
			columnRES_NAME = base.Columns["RES_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSR_UID = new DataColumn("SR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_UID);
			columnSR_MGR_RES_UID = new DataColumn("SR_MGR_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_MGR_RES_UID);
			columnSR_NAME = new DataColumn("SR_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSR_NAME);
			columnSR_IS_ENABLED = new DataColumn("SR_IS_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSR_IS_ENABLED);
			columnSR_IS_UNREQUESTED = new DataColumn("SR_IS_UNREQUESTED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSR_IS_UNREQUESTED);
			columnSR_FORMAT = new DataColumn("SR_FORMAT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSR_FORMAT);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			base.Constraints.Add(new UniqueConstraint("StatusReportsDataSetKey1", new DataColumn[1] { columnSR_UID }, isPrimaryKey: true));
			columnSR_UID.AllowDBNull = false;
			columnSR_UID.Unique = true;
			columnSR_IS_ENABLED.DefaultValue = false;
			columnSR_IS_UNREQUESTED.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsRow NewReportsRow()
		{
			return (ReportsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ReportsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ReportsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ReportsRowChanged != null)
			{
				this.ReportsRowChanged(this, new ReportsRowChangeEvent((ReportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ReportsRowChanging != null)
			{
				this.ReportsRowChanging(this, new ReportsRowChangeEvent((ReportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ReportsRowDeleted != null)
			{
				this.ReportsRowDeleted(this, new ReportsRowChangeEvent((ReportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ReportsRowDeleting != null)
			{
				this.ReportsRowDeleting(this, new ReportsRowChangeEvent((ReportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveReportsRow(ReportsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = statusReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ReportsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusReportsDataSet.GetSchemaSerializable();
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
	public class FrequenciesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSR_UID;

		private DataColumn columnSR_START_DATE;

		private DataColumn columnSR_FREQ;

		private DataColumn columnSR_FREQPAR1;

		private DataColumn columnSR_FREQPAR2;

		private DataColumn columnSR_FREQPAR3;

		private DataColumn columnSR_FREQPAR4;

		private DataColumn columnSR_FREQPAR5;

		private DataColumn columnSR_FREQPAR6;

		private DataColumn columnSR_FREQPAR_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_UIDColumn => columnSR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_START_DATEColumn => columnSR_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FREQColumn => columnSR_FREQ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FREQPAR1Column => columnSR_FREQPAR1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FREQPAR2Column => columnSR_FREQPAR2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FREQPAR3Column => columnSR_FREQPAR3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FREQPAR4Column => columnSR_FREQPAR4;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FREQPAR5Column => columnSR_FREQPAR5;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FREQPAR6Column => columnSR_FREQPAR6;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_FREQPAR_DATEColumn => columnSR_FREQPAR_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FrequenciesRow this[int index] => (FrequenciesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FrequenciesRowChangeEventHandler FrequenciesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FrequenciesRowChangeEventHandler FrequenciesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FrequenciesRowChangeEventHandler FrequenciesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FrequenciesRowChangeEventHandler FrequenciesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FrequenciesDataTable()
		{
			base.TableName = "Frequencies";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal FrequenciesDataTable(DataTable table)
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
		protected FrequenciesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddFrequenciesRow(FrequenciesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FrequenciesRow AddFrequenciesRow(ReportsRow parentReportsRowByFK_Reports_Frequencies, DateTime SR_START_DATE, int SR_FREQ, int SR_FREQPAR1, int SR_FREQPAR2, int SR_FREQPAR3, int SR_FREQPAR4, int SR_FREQPAR5, int SR_FREQPAR6, DateTime SR_FREQPAR_DATE)
		{
			FrequenciesRow frequenciesRow = (FrequenciesRow)NewRow();
			object[] array = new object[10] { null, SR_START_DATE, SR_FREQ, SR_FREQPAR1, SR_FREQPAR2, SR_FREQPAR3, SR_FREQPAR4, SR_FREQPAR5, SR_FREQPAR6, SR_FREQPAR_DATE };
			if (parentReportsRowByFK_Reports_Frequencies != null)
			{
				array[0] = parentReportsRowByFK_Reports_Frequencies[0];
			}
			frequenciesRow.ItemArray = array;
			base.Rows.Add(frequenciesRow);
			return frequenciesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FrequenciesRow FindBySR_UIDSR_START_DATE(Guid SR_UID, DateTime SR_START_DATE)
		{
			return (FrequenciesRow)base.Rows.Find(new object[2] { SR_UID, SR_START_DATE });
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
			FrequenciesDataTable frequenciesDataTable = (FrequenciesDataTable)base.Clone();
			frequenciesDataTable.InitVars();
			return frequenciesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new FrequenciesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSR_UID = base.Columns["SR_UID"];
			columnSR_START_DATE = base.Columns["SR_START_DATE"];
			columnSR_FREQ = base.Columns["SR_FREQ"];
			columnSR_FREQPAR1 = base.Columns["SR_FREQPAR1"];
			columnSR_FREQPAR2 = base.Columns["SR_FREQPAR2"];
			columnSR_FREQPAR3 = base.Columns["SR_FREQPAR3"];
			columnSR_FREQPAR4 = base.Columns["SR_FREQPAR4"];
			columnSR_FREQPAR5 = base.Columns["SR_FREQPAR5"];
			columnSR_FREQPAR6 = base.Columns["SR_FREQPAR6"];
			columnSR_FREQPAR_DATE = base.Columns["SR_FREQPAR_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSR_UID = new DataColumn("SR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_UID);
			columnSR_START_DATE = new DataColumn("SR_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSR_START_DATE);
			columnSR_FREQ = new DataColumn("SR_FREQ", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_FREQ);
			columnSR_FREQPAR1 = new DataColumn("SR_FREQPAR1", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_FREQPAR1);
			columnSR_FREQPAR2 = new DataColumn("SR_FREQPAR2", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_FREQPAR2);
			columnSR_FREQPAR3 = new DataColumn("SR_FREQPAR3", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_FREQPAR3);
			columnSR_FREQPAR4 = new DataColumn("SR_FREQPAR4", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_FREQPAR4);
			columnSR_FREQPAR5 = new DataColumn("SR_FREQPAR5", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_FREQPAR5);
			columnSR_FREQPAR6 = new DataColumn("SR_FREQPAR6", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_FREQPAR6);
			columnSR_FREQPAR_DATE = new DataColumn("SR_FREQPAR_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSR_FREQPAR_DATE);
			base.Constraints.Add(new UniqueConstraint("StatusReportsDataSetKey2", new DataColumn[2] { columnSR_UID, columnSR_START_DATE }, isPrimaryKey: true));
			columnSR_UID.AllowDBNull = false;
			columnSR_START_DATE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FrequenciesRow NewFrequenciesRow()
		{
			return (FrequenciesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new FrequenciesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(FrequenciesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.FrequenciesRowChanged != null)
			{
				this.FrequenciesRowChanged(this, new FrequenciesRowChangeEvent((FrequenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.FrequenciesRowChanging != null)
			{
				this.FrequenciesRowChanging(this, new FrequenciesRowChangeEvent((FrequenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.FrequenciesRowDeleted != null)
			{
				this.FrequenciesRowDeleted(this, new FrequenciesRowChangeEvent((FrequenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.FrequenciesRowDeleting != null)
			{
				this.FrequenciesRowDeleting(this, new FrequenciesRowChangeEvent((FrequenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveFrequenciesRow(FrequenciesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = statusReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "FrequenciesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusReportsDataSet.GetSchemaSerializable();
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
	public class RequestsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSR_UID;

		private DataColumn columnSR_REQ_RECEIVER_RES_UID;

		private DataColumn columnSR_REQ_DUE_DATE;

		private DataColumn columnSR_REQ_IS_NEW_REQUEST;

		private DataColumn columnSR_REQ_IS_ENABLED;

		private DataColumn columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_UIDColumn => columnSR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_REQ_RECEIVER_RES_UIDColumn => columnSR_REQ_RECEIVER_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_REQ_DUE_DATEColumn => columnSR_REQ_DUE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_REQ_IS_NEW_REQUESTColumn => columnSR_REQ_IS_NEW_REQUEST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_REQ_IS_ENABLEDColumn => columnSR_REQ_IS_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RequestsRow this[int index] => (RequestsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RequestsRowChangeEventHandler RequestsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RequestsRowChangeEventHandler RequestsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RequestsRowChangeEventHandler RequestsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RequestsRowChangeEventHandler RequestsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RequestsDataTable()
		{
			base.TableName = "Requests";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RequestsDataTable(DataTable table)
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
		protected RequestsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRequestsRow(RequestsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RequestsRow AddRequestsRow(ReportsRow parentReportsRowByFK_Reports_Requests, Guid SR_REQ_RECEIVER_RES_UID, DateTime SR_REQ_DUE_DATE, bool SR_REQ_IS_NEW_REQUEST, bool SR_REQ_IS_ENABLED, string RES_NAME)
		{
			RequestsRow requestsRow = (RequestsRow)NewRow();
			object[] array = new object[6] { null, SR_REQ_RECEIVER_RES_UID, SR_REQ_DUE_DATE, SR_REQ_IS_NEW_REQUEST, SR_REQ_IS_ENABLED, RES_NAME };
			if (parentReportsRowByFK_Reports_Requests != null)
			{
				array[0] = parentReportsRowByFK_Reports_Requests[0];
			}
			requestsRow.ItemArray = array;
			base.Rows.Add(requestsRow);
			return requestsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RequestsRow FindBySR_UIDSR_REQ_RECEIVER_RES_UID(Guid SR_UID, Guid SR_REQ_RECEIVER_RES_UID)
		{
			return (RequestsRow)base.Rows.Find(new object[2] { SR_UID, SR_REQ_RECEIVER_RES_UID });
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
			RequestsDataTable requestsDataTable = (RequestsDataTable)base.Clone();
			requestsDataTable.InitVars();
			return requestsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RequestsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSR_UID = base.Columns["SR_UID"];
			columnSR_REQ_RECEIVER_RES_UID = base.Columns["SR_REQ_RECEIVER_RES_UID"];
			columnSR_REQ_DUE_DATE = base.Columns["SR_REQ_DUE_DATE"];
			columnSR_REQ_IS_NEW_REQUEST = base.Columns["SR_REQ_IS_NEW_REQUEST"];
			columnSR_REQ_IS_ENABLED = base.Columns["SR_REQ_IS_ENABLED"];
			columnRES_NAME = base.Columns["RES_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSR_UID = new DataColumn("SR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_UID);
			columnSR_REQ_RECEIVER_RES_UID = new DataColumn("SR_REQ_RECEIVER_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_REQ_RECEIVER_RES_UID);
			columnSR_REQ_DUE_DATE = new DataColumn("SR_REQ_DUE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSR_REQ_DUE_DATE);
			columnSR_REQ_IS_NEW_REQUEST = new DataColumn("SR_REQ_IS_NEW_REQUEST", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSR_REQ_IS_NEW_REQUEST);
			columnSR_REQ_IS_ENABLED = new DataColumn("SR_REQ_IS_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSR_REQ_IS_ENABLED);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			base.Constraints.Add(new UniqueConstraint("StatusReportsDataSetKey3", new DataColumn[2] { columnSR_UID, columnSR_REQ_RECEIVER_RES_UID }, isPrimaryKey: true));
			columnSR_UID.AllowDBNull = false;
			columnSR_REQ_RECEIVER_RES_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RequestsRow NewRequestsRow()
		{
			return (RequestsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RequestsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RequestsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.RequestsRowChanged != null)
			{
				this.RequestsRowChanged(this, new RequestsRowChangeEvent((RequestsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.RequestsRowChanging != null)
			{
				this.RequestsRowChanging(this, new RequestsRowChangeEvent((RequestsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.RequestsRowDeleted != null)
			{
				this.RequestsRowDeleted(this, new RequestsRowChangeEvent((RequestsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.RequestsRowDeleting != null)
			{
				this.RequestsRowDeleting(this, new RequestsRowChangeEvent((RequestsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRequestsRow(RequestsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = statusReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RequestsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusReportsDataSet.GetSchemaSerializable();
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
	public class ResponsesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSR_RESP_UID;

		private DataColumn columnSR_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnSR_RESP_PERIOD_START_DATE;

		private DataColumn columnSR_RESP_PERIOD_FINISH_DATE;

		private DataColumn columnSR_RESP_SUBMIT_STATUS;

		private DataColumn columnSR_RESP_SUBMIT_DATE;

		private DataColumn columnSR_RESP_SENT_UID;

		private DataColumn columnSR_RESP_NUM_SECTIONS;

		private DataColumn columnSR_RESP_IS_MATCHING;

		private DataColumn columnSR_RESP_IS_NEW_RESPONSE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_UIDColumn => columnSR_RESP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_UIDColumn => columnSR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_PERIOD_START_DATEColumn => columnSR_RESP_PERIOD_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_PERIOD_FINISH_DATEColumn => columnSR_RESP_PERIOD_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_SUBMIT_STATUSColumn => columnSR_RESP_SUBMIT_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_SUBMIT_DATEColumn => columnSR_RESP_SUBMIT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_SENT_UIDColumn => columnSR_RESP_SENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_NUM_SECTIONSColumn => columnSR_RESP_NUM_SECTIONS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_IS_MATCHINGColumn => columnSR_RESP_IS_MATCHING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_IS_NEW_RESPONSEColumn => columnSR_RESP_IS_NEW_RESPONSE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesRow this[int index] => (ResponsesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResponsesRowChangeEventHandler ResponsesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResponsesRowChangeEventHandler ResponsesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResponsesRowChangeEventHandler ResponsesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResponsesRowChangeEventHandler ResponsesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesDataTable()
		{
			base.TableName = "Responses";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResponsesDataTable(DataTable table)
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
		protected ResponsesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResponsesRow(ResponsesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesRow AddResponsesRow(Guid SR_RESP_UID, Guid SR_UID, Guid RES_UID, DateTime SR_RESP_PERIOD_START_DATE, DateTime SR_RESP_PERIOD_FINISH_DATE, int SR_RESP_SUBMIT_STATUS, DateTime SR_RESP_SUBMIT_DATE, Guid SR_RESP_SENT_UID, int SR_RESP_NUM_SECTIONS, bool SR_RESP_IS_MATCHING, bool SR_RESP_IS_NEW_RESPONSE)
		{
			ResponsesRow responsesRow = (ResponsesRow)NewRow();
			object[] itemArray = new object[11]
			{
				SR_RESP_UID, SR_UID, RES_UID, SR_RESP_PERIOD_START_DATE, SR_RESP_PERIOD_FINISH_DATE, SR_RESP_SUBMIT_STATUS, SR_RESP_SUBMIT_DATE, SR_RESP_SENT_UID, SR_RESP_NUM_SECTIONS, SR_RESP_IS_MATCHING,
				SR_RESP_IS_NEW_RESPONSE
			};
			responsesRow.ItemArray = itemArray;
			base.Rows.Add(responsesRow);
			return responsesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesRow FindBySR_RESP_UID(Guid SR_RESP_UID)
		{
			return (ResponsesRow)base.Rows.Find(new object[1] { SR_RESP_UID });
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
			ResponsesDataTable responsesDataTable = (ResponsesDataTable)base.Clone();
			responsesDataTable.InitVars();
			return responsesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResponsesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSR_RESP_UID = base.Columns["SR_RESP_UID"];
			columnSR_UID = base.Columns["SR_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnSR_RESP_PERIOD_START_DATE = base.Columns["SR_RESP_PERIOD_START_DATE"];
			columnSR_RESP_PERIOD_FINISH_DATE = base.Columns["SR_RESP_PERIOD_FINISH_DATE"];
			columnSR_RESP_SUBMIT_STATUS = base.Columns["SR_RESP_SUBMIT_STATUS"];
			columnSR_RESP_SUBMIT_DATE = base.Columns["SR_RESP_SUBMIT_DATE"];
			columnSR_RESP_SENT_UID = base.Columns["SR_RESP_SENT_UID"];
			columnSR_RESP_NUM_SECTIONS = base.Columns["SR_RESP_NUM_SECTIONS"];
			columnSR_RESP_IS_MATCHING = base.Columns["SR_RESP_IS_MATCHING"];
			columnSR_RESP_IS_NEW_RESPONSE = base.Columns["SR_RESP_IS_NEW_RESPONSE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSR_RESP_UID = new DataColumn("SR_RESP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_UID);
			columnSR_UID = new DataColumn("SR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnSR_RESP_PERIOD_START_DATE = new DataColumn("SR_RESP_PERIOD_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_PERIOD_START_DATE);
			columnSR_RESP_PERIOD_FINISH_DATE = new DataColumn("SR_RESP_PERIOD_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_PERIOD_FINISH_DATE);
			columnSR_RESP_SUBMIT_STATUS = new DataColumn("SR_RESP_SUBMIT_STATUS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_SUBMIT_STATUS);
			columnSR_RESP_SUBMIT_DATE = new DataColumn("SR_RESP_SUBMIT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_SUBMIT_DATE);
			columnSR_RESP_SENT_UID = new DataColumn("SR_RESP_SENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_SENT_UID);
			columnSR_RESP_NUM_SECTIONS = new DataColumn("SR_RESP_NUM_SECTIONS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_NUM_SECTIONS);
			columnSR_RESP_IS_MATCHING = new DataColumn("SR_RESP_IS_MATCHING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_IS_MATCHING);
			columnSR_RESP_IS_NEW_RESPONSE = new DataColumn("SR_RESP_IS_NEW_RESPONSE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_IS_NEW_RESPONSE);
			base.Constraints.Add(new UniqueConstraint("StatusReportsDataSetKey4", new DataColumn[1] { columnSR_RESP_UID }, isPrimaryKey: true));
			columnSR_RESP_UID.AllowDBNull = false;
			columnSR_RESP_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesRow NewResponsesRow()
		{
			return (ResponsesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResponsesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResponsesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResponsesRowChanged != null)
			{
				this.ResponsesRowChanged(this, new ResponsesRowChangeEvent((ResponsesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResponsesRowChanging != null)
			{
				this.ResponsesRowChanging(this, new ResponsesRowChangeEvent((ResponsesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResponsesRowDeleted != null)
			{
				this.ResponsesRowDeleted(this, new ResponsesRowChangeEvent((ResponsesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResponsesRowDeleting != null)
			{
				this.ResponsesRowDeleting(this, new ResponsesRowChangeEvent((ResponsesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResponsesRow(ResponsesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = statusReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResponsesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusReportsDataSet.GetSchemaSerializable();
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
	public class DistributionDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSR_DISTR_RECIP_RES_UID;

		private DataColumn columnSR_RESP_UID;

		private DataColumn columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_DISTR_RECIP_RES_UIDColumn => columnSR_DISTR_RECIP_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_UIDColumn => columnSR_RESP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DistributionRow this[int index] => (DistributionRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DistributionRowChangeEventHandler DistributionRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DistributionRowChangeEventHandler DistributionRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DistributionRowChangeEventHandler DistributionRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DistributionRowChangeEventHandler DistributionRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DistributionDataTable()
		{
			base.TableName = "Distribution";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DistributionDataTable(DataTable table)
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
		protected DistributionDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDistributionRow(DistributionRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DistributionRow AddDistributionRow(Guid SR_DISTR_RECIP_RES_UID, ResponsesRow parentResponsesRowByFK_Responses_Distribution, string RES_NAME)
		{
			DistributionRow distributionRow = (DistributionRow)NewRow();
			object[] array = new object[3] { SR_DISTR_RECIP_RES_UID, null, RES_NAME };
			if (parentResponsesRowByFK_Responses_Distribution != null)
			{
				array[1] = parentResponsesRowByFK_Responses_Distribution[0];
			}
			distributionRow.ItemArray = array;
			base.Rows.Add(distributionRow);
			return distributionRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DistributionRow FindBySR_DISTR_RECIP_RES_UIDSR_RESP_UID(Guid SR_DISTR_RECIP_RES_UID, Guid SR_RESP_UID)
		{
			return (DistributionRow)base.Rows.Find(new object[2] { SR_DISTR_RECIP_RES_UID, SR_RESP_UID });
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
			DistributionDataTable distributionDataTable = (DistributionDataTable)base.Clone();
			distributionDataTable.InitVars();
			return distributionDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DistributionDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSR_DISTR_RECIP_RES_UID = base.Columns["SR_DISTR_RECIP_RES_UID"];
			columnSR_RESP_UID = base.Columns["SR_RESP_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSR_DISTR_RECIP_RES_UID = new DataColumn("SR_DISTR_RECIP_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_DISTR_RECIP_RES_UID);
			columnSR_RESP_UID = new DataColumn("SR_RESP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			base.Constraints.Add(new UniqueConstraint("StatusReportsDataSetKey5", new DataColumn[2] { columnSR_DISTR_RECIP_RES_UID, columnSR_RESP_UID }, isPrimaryKey: true));
			columnSR_DISTR_RECIP_RES_UID.AllowDBNull = false;
			columnSR_RESP_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DistributionRow NewDistributionRow()
		{
			return (DistributionRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DistributionRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DistributionRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DistributionRowChanged != null)
			{
				this.DistributionRowChanged(this, new DistributionRowChangeEvent((DistributionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DistributionRowChanging != null)
			{
				this.DistributionRowChanging(this, new DistributionRowChangeEvent((DistributionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DistributionRowDeleted != null)
			{
				this.DistributionRowDeleted(this, new DistributionRowChangeEvent((DistributionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DistributionRowDeleting != null)
			{
				this.DistributionRowDeleting(this, new DistributionRowChangeEvent((DistributionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDistributionRow(DistributionRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = statusReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DistributionDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusReportsDataSet.GetSchemaSerializable();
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
	public class SectionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSR_SECTION_UID;

		private DataColumn columnSR_RESP_UID;

		private DataColumn columnSR_SECTION_TEXT;

		private DataColumn columnSR_SECTION_INDEX;

		private DataColumn columnSR_SECTION_NAME;

		private DataColumn columnSR_SECTION_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_SECTION_UIDColumn => columnSR_SECTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_RESP_UIDColumn => columnSR_RESP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_SECTION_TEXTColumn => columnSR_SECTION_TEXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_SECTION_INDEXColumn => columnSR_SECTION_INDEX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_SECTION_NAMEColumn => columnSR_SECTION_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SR_SECTION_DESCColumn => columnSR_SECTION_DESC;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SectionsRow this[int index] => (SectionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SectionsRowChangeEventHandler SectionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SectionsRowChangeEventHandler SectionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SectionsRowChangeEventHandler SectionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SectionsRowChangeEventHandler SectionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SectionsDataTable()
		{
			base.TableName = "Sections";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SectionsDataTable(DataTable table)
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
		protected SectionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSectionsRow(SectionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SectionsRow AddSectionsRow(Guid SR_SECTION_UID, ResponsesRow parentResponsesRowByFK_Responses_Sections, string SR_SECTION_TEXT, int SR_SECTION_INDEX, string SR_SECTION_NAME, string SR_SECTION_DESC)
		{
			SectionsRow sectionsRow = (SectionsRow)NewRow();
			object[] array = new object[6] { SR_SECTION_UID, null, SR_SECTION_TEXT, SR_SECTION_INDEX, SR_SECTION_NAME, SR_SECTION_DESC };
			if (parentResponsesRowByFK_Responses_Sections != null)
			{
				array[1] = parentResponsesRowByFK_Responses_Sections[0];
			}
			sectionsRow.ItemArray = array;
			base.Rows.Add(sectionsRow);
			return sectionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SectionsRow FindBySR_SECTION_UID(Guid SR_SECTION_UID)
		{
			return (SectionsRow)base.Rows.Find(new object[1] { SR_SECTION_UID });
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
			SectionsDataTable sectionsDataTable = (SectionsDataTable)base.Clone();
			sectionsDataTable.InitVars();
			return sectionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SectionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSR_SECTION_UID = base.Columns["SR_SECTION_UID"];
			columnSR_RESP_UID = base.Columns["SR_RESP_UID"];
			columnSR_SECTION_TEXT = base.Columns["SR_SECTION_TEXT"];
			columnSR_SECTION_INDEX = base.Columns["SR_SECTION_INDEX"];
			columnSR_SECTION_NAME = base.Columns["SR_SECTION_NAME"];
			columnSR_SECTION_DESC = base.Columns["SR_SECTION_DESC"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSR_SECTION_UID = new DataColumn("SR_SECTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_SECTION_UID);
			columnSR_RESP_UID = new DataColumn("SR_RESP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSR_RESP_UID);
			columnSR_SECTION_TEXT = new DataColumn("SR_SECTION_TEXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSR_SECTION_TEXT);
			columnSR_SECTION_INDEX = new DataColumn("SR_SECTION_INDEX", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSR_SECTION_INDEX);
			columnSR_SECTION_NAME = new DataColumn("SR_SECTION_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSR_SECTION_NAME);
			columnSR_SECTION_DESC = new DataColumn("SR_SECTION_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSR_SECTION_DESC);
			base.Constraints.Add(new UniqueConstraint("StatusReportsDataSetKey6", new DataColumn[1] { columnSR_SECTION_UID }, isPrimaryKey: true));
			columnSR_SECTION_UID.AllowDBNull = false;
			columnSR_SECTION_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SectionsRow NewSectionsRow()
		{
			return (SectionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SectionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SectionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SectionsRowChanged != null)
			{
				this.SectionsRowChanged(this, new SectionsRowChangeEvent((SectionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SectionsRowChanging != null)
			{
				this.SectionsRowChanging(this, new SectionsRowChangeEvent((SectionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SectionsRowDeleted != null)
			{
				this.SectionsRowDeleted(this, new SectionsRowChangeEvent((SectionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SectionsRowDeleting != null)
			{
				this.SectionsRowDeleting(this, new SectionsRowChangeEvent((SectionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSectionsRow(SectionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = statusReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SectionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusReportsDataSet.GetSchemaSerializable();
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
	public class PeriodsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnStart;

		private DataColumn columnEnd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn StartColumn => columnStart;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EndColumn => columnEnd;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PeriodsRow this[int index] => (PeriodsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PeriodsRowChangeEventHandler PeriodsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PeriodsRowChangeEventHandler PeriodsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PeriodsRowChangeEventHandler PeriodsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PeriodsRowChangeEventHandler PeriodsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PeriodsDataTable()
		{
			base.TableName = "Periods";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PeriodsDataTable(DataTable table)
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
		protected PeriodsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPeriodsRow(PeriodsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PeriodsRow AddPeriodsRow(DateTime Start, DateTime End)
		{
			PeriodsRow periodsRow = (PeriodsRow)NewRow();
			object[] itemArray = new object[2] { Start, End };
			periodsRow.ItemArray = itemArray;
			base.Rows.Add(periodsRow);
			return periodsRow;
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
			PeriodsDataTable periodsDataTable = (PeriodsDataTable)base.Clone();
			periodsDataTable.InitVars();
			return periodsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PeriodsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnStart = base.Columns["Start"];
			columnEnd = base.Columns["End"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnStart = new DataColumn("Start", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnStart);
			columnEnd = new DataColumn("End", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnEnd);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PeriodsRow NewPeriodsRow()
		{
			return (PeriodsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PeriodsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PeriodsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PeriodsRowChanged != null)
			{
				this.PeriodsRowChanged(this, new PeriodsRowChangeEvent((PeriodsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PeriodsRowChanging != null)
			{
				this.PeriodsRowChanging(this, new PeriodsRowChangeEvent((PeriodsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PeriodsRowDeleted != null)
			{
				this.PeriodsRowDeleted(this, new PeriodsRowChangeEvent((PeriodsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PeriodsRowDeleting != null)
			{
				this.PeriodsRowDeleting(this, new PeriodsRowChangeEvent((PeriodsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePeriodsRow(PeriodsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = statusReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PeriodsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusReportsDataSet.GetSchemaSerializable();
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

	public class ReportsRow : DataRow
	{
		private ReportsDataTable tableReports;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_UID
		{
			get
			{
				return (Guid)base[tableReports.SR_UIDColumn];
			}
			set
			{
				base[tableReports.SR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_MGR_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableReports.SR_MGR_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_MGR_RES_UID' in table 'Reports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReports.SR_MGR_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SR_NAME
		{
			get
			{
				try
				{
					return (string)base[tableReports.SR_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_NAME' in table 'Reports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReports.SR_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SR_IS_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableReports.SR_IS_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_IS_ENABLED' in table 'Reports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReports.SR_IS_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SR_IS_UNREQUESTED
		{
			get
			{
				try
				{
					return (bool)base[tableReports.SR_IS_UNREQUESTEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_IS_UNREQUESTED' in table 'Reports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReports.SR_IS_UNREQUESTEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SR_FORMAT
		{
			get
			{
				try
				{
					return (string)base[tableReports.SR_FORMATColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FORMAT' in table 'Reports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReports.SR_FORMATColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableReports.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'Reports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReports.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ReportsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableReports = (ReportsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_MGR_RES_UIDNull()
		{
			return IsNull(tableReports.SR_MGR_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_MGR_RES_UIDNull()
		{
			base[tableReports.SR_MGR_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_NAMENull()
		{
			return IsNull(tableReports.SR_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_NAMENull()
		{
			base[tableReports.SR_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_IS_ENABLEDNull()
		{
			return IsNull(tableReports.SR_IS_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_IS_ENABLEDNull()
		{
			base[tableReports.SR_IS_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_IS_UNREQUESTEDNull()
		{
			return IsNull(tableReports.SR_IS_UNREQUESTEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_IS_UNREQUESTEDNull()
		{
			base[tableReports.SR_IS_UNREQUESTEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FORMATNull()
		{
			return IsNull(tableReports.SR_FORMATColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FORMATNull()
		{
			base[tableReports.SR_FORMATColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableReports.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableReports.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RequestsRow[] GetRequestsRows()
		{
			if (base.Table.ChildRelations["FK_Reports_Requests"] == null)
			{
				return new RequestsRow[0];
			}
			return (RequestsRow[])GetChildRows(base.Table.ChildRelations["FK_Reports_Requests"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FrequenciesRow[] GetFrequenciesRows()
		{
			if (base.Table.ChildRelations["FK_Reports_Frequencies"] == null)
			{
				return new FrequenciesRow[0];
			}
			return (FrequenciesRow[])GetChildRows(base.Table.ChildRelations["FK_Reports_Frequencies"]);
		}
	}

	public class FrequenciesRow : DataRow
	{
		private FrequenciesDataTable tableFrequencies;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_UID
		{
			get
			{
				return (Guid)base[tableFrequencies.SR_UIDColumn];
			}
			set
			{
				base[tableFrequencies.SR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SR_START_DATE
		{
			get
			{
				return (DateTime)base[tableFrequencies.SR_START_DATEColumn];
			}
			set
			{
				base[tableFrequencies.SR_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_FREQ
		{
			get
			{
				try
				{
					return (int)base[tableFrequencies.SR_FREQColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FREQ' in table 'Frequencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFrequencies.SR_FREQColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_FREQPAR1
		{
			get
			{
				try
				{
					return (int)base[tableFrequencies.SR_FREQPAR1Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FREQPAR1' in table 'Frequencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFrequencies.SR_FREQPAR1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_FREQPAR2
		{
			get
			{
				try
				{
					return (int)base[tableFrequencies.SR_FREQPAR2Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FREQPAR2' in table 'Frequencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFrequencies.SR_FREQPAR2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_FREQPAR3
		{
			get
			{
				try
				{
					return (int)base[tableFrequencies.SR_FREQPAR3Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FREQPAR3' in table 'Frequencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFrequencies.SR_FREQPAR3Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_FREQPAR4
		{
			get
			{
				try
				{
					return (int)base[tableFrequencies.SR_FREQPAR4Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FREQPAR4' in table 'Frequencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFrequencies.SR_FREQPAR4Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_FREQPAR5
		{
			get
			{
				try
				{
					return (int)base[tableFrequencies.SR_FREQPAR5Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FREQPAR5' in table 'Frequencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFrequencies.SR_FREQPAR5Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_FREQPAR6
		{
			get
			{
				try
				{
					return (int)base[tableFrequencies.SR_FREQPAR6Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FREQPAR6' in table 'Frequencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFrequencies.SR_FREQPAR6Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SR_FREQPAR_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableFrequencies.SR_FREQPAR_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_FREQPAR_DATE' in table 'Frequencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableFrequencies.SR_FREQPAR_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsRow ReportsRow
		{
			get
			{
				return (ReportsRow)GetParentRow(base.Table.ParentRelations["FK_Reports_Frequencies"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Reports_Frequencies"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal FrequenciesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableFrequencies = (FrequenciesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FREQNull()
		{
			return IsNull(tableFrequencies.SR_FREQColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FREQNull()
		{
			base[tableFrequencies.SR_FREQColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FREQPAR1Null()
		{
			return IsNull(tableFrequencies.SR_FREQPAR1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FREQPAR1Null()
		{
			base[tableFrequencies.SR_FREQPAR1Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FREQPAR2Null()
		{
			return IsNull(tableFrequencies.SR_FREQPAR2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FREQPAR2Null()
		{
			base[tableFrequencies.SR_FREQPAR2Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FREQPAR3Null()
		{
			return IsNull(tableFrequencies.SR_FREQPAR3Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FREQPAR3Null()
		{
			base[tableFrequencies.SR_FREQPAR3Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FREQPAR4Null()
		{
			return IsNull(tableFrequencies.SR_FREQPAR4Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FREQPAR4Null()
		{
			base[tableFrequencies.SR_FREQPAR4Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FREQPAR5Null()
		{
			return IsNull(tableFrequencies.SR_FREQPAR5Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FREQPAR5Null()
		{
			base[tableFrequencies.SR_FREQPAR5Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FREQPAR6Null()
		{
			return IsNull(tableFrequencies.SR_FREQPAR6Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FREQPAR6Null()
		{
			base[tableFrequencies.SR_FREQPAR6Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_FREQPAR_DATENull()
		{
			return IsNull(tableFrequencies.SR_FREQPAR_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_FREQPAR_DATENull()
		{
			base[tableFrequencies.SR_FREQPAR_DATEColumn] = Convert.DBNull;
		}
	}

	public class RequestsRow : DataRow
	{
		private RequestsDataTable tableRequests;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_UID
		{
			get
			{
				return (Guid)base[tableRequests.SR_UIDColumn];
			}
			set
			{
				base[tableRequests.SR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_REQ_RECEIVER_RES_UID
		{
			get
			{
				return (Guid)base[tableRequests.SR_REQ_RECEIVER_RES_UIDColumn];
			}
			set
			{
				base[tableRequests.SR_REQ_RECEIVER_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SR_REQ_DUE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableRequests.SR_REQ_DUE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_REQ_DUE_DATE' in table 'Requests' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRequests.SR_REQ_DUE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SR_REQ_IS_NEW_REQUEST
		{
			get
			{
				try
				{
					return (bool)base[tableRequests.SR_REQ_IS_NEW_REQUESTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_REQ_IS_NEW_REQUEST' in table 'Requests' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRequests.SR_REQ_IS_NEW_REQUESTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SR_REQ_IS_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableRequests.SR_REQ_IS_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_REQ_IS_ENABLED' in table 'Requests' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRequests.SR_REQ_IS_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableRequests.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'Requests' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRequests.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsRow ReportsRow
		{
			get
			{
				return (ReportsRow)GetParentRow(base.Table.ParentRelations["FK_Reports_Requests"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Reports_Requests"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RequestsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRequests = (RequestsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_REQ_DUE_DATENull()
		{
			return IsNull(tableRequests.SR_REQ_DUE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_REQ_DUE_DATENull()
		{
			base[tableRequests.SR_REQ_DUE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_REQ_IS_NEW_REQUESTNull()
		{
			return IsNull(tableRequests.SR_REQ_IS_NEW_REQUESTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_REQ_IS_NEW_REQUESTNull()
		{
			base[tableRequests.SR_REQ_IS_NEW_REQUESTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_REQ_IS_ENABLEDNull()
		{
			return IsNull(tableRequests.SR_REQ_IS_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_REQ_IS_ENABLEDNull()
		{
			base[tableRequests.SR_REQ_IS_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableRequests.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableRequests.RES_NAMEColumn] = Convert.DBNull;
		}
	}

	public class ResponsesRow : DataRow
	{
		private ResponsesDataTable tableResponses;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_RESP_UID
		{
			get
			{
				return (Guid)base[tableResponses.SR_RESP_UIDColumn];
			}
			set
			{
				base[tableResponses.SR_RESP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableResponses.SR_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_UID' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableResponses.RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_UID' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SR_RESP_PERIOD_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableResponses.SR_RESP_PERIOD_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_PERIOD_START_DATE' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_RESP_PERIOD_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SR_RESP_PERIOD_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableResponses.SR_RESP_PERIOD_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_PERIOD_FINISH_DATE' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_RESP_PERIOD_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_RESP_SUBMIT_STATUS
		{
			get
			{
				try
				{
					return (int)base[tableResponses.SR_RESP_SUBMIT_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_SUBMIT_STATUS' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_RESP_SUBMIT_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SR_RESP_SUBMIT_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableResponses.SR_RESP_SUBMIT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_SUBMIT_DATE' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_RESP_SUBMIT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_RESP_SENT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableResponses.SR_RESP_SENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_SENT_UID' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_RESP_SENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_RESP_NUM_SECTIONS
		{
			get
			{
				try
				{
					return (int)base[tableResponses.SR_RESP_NUM_SECTIONSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_NUM_SECTIONS' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_RESP_NUM_SECTIONSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SR_RESP_IS_MATCHING
		{
			get
			{
				try
				{
					return (bool)base[tableResponses.SR_RESP_IS_MATCHINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_IS_MATCHING' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_RESP_IS_MATCHINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SR_RESP_IS_NEW_RESPONSE
		{
			get
			{
				try
				{
					return (bool)base[tableResponses.SR_RESP_IS_NEW_RESPONSEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_IS_NEW_RESPONSE' in table 'Responses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResponses.SR_RESP_IS_NEW_RESPONSEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResponsesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResponses = (ResponsesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_UIDNull()
		{
			return IsNull(tableResponses.SR_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_UIDNull()
		{
			base[tableResponses.SR_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_UIDNull()
		{
			return IsNull(tableResponses.RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_UIDNull()
		{
			base[tableResponses.RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_PERIOD_START_DATENull()
		{
			return IsNull(tableResponses.SR_RESP_PERIOD_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_PERIOD_START_DATENull()
		{
			base[tableResponses.SR_RESP_PERIOD_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_PERIOD_FINISH_DATENull()
		{
			return IsNull(tableResponses.SR_RESP_PERIOD_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_PERIOD_FINISH_DATENull()
		{
			base[tableResponses.SR_RESP_PERIOD_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_SUBMIT_STATUSNull()
		{
			return IsNull(tableResponses.SR_RESP_SUBMIT_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_SUBMIT_STATUSNull()
		{
			base[tableResponses.SR_RESP_SUBMIT_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_SUBMIT_DATENull()
		{
			return IsNull(tableResponses.SR_RESP_SUBMIT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_SUBMIT_DATENull()
		{
			base[tableResponses.SR_RESP_SUBMIT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_SENT_UIDNull()
		{
			return IsNull(tableResponses.SR_RESP_SENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_SENT_UIDNull()
		{
			base[tableResponses.SR_RESP_SENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_NUM_SECTIONSNull()
		{
			return IsNull(tableResponses.SR_RESP_NUM_SECTIONSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_NUM_SECTIONSNull()
		{
			base[tableResponses.SR_RESP_NUM_SECTIONSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_IS_MATCHINGNull()
		{
			return IsNull(tableResponses.SR_RESP_IS_MATCHINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_IS_MATCHINGNull()
		{
			base[tableResponses.SR_RESP_IS_MATCHINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_IS_NEW_RESPONSENull()
		{
			return IsNull(tableResponses.SR_RESP_IS_NEW_RESPONSEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_IS_NEW_RESPONSENull()
		{
			base[tableResponses.SR_RESP_IS_NEW_RESPONSEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SectionsRow[] GetSectionsRows()
		{
			if (base.Table.ChildRelations["FK_Responses_Sections"] == null)
			{
				return new SectionsRow[0];
			}
			return (SectionsRow[])GetChildRows(base.Table.ChildRelations["FK_Responses_Sections"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DistributionRow[] GetDistributionRows()
		{
			if (base.Table.ChildRelations["FK_Responses_Distribution"] == null)
			{
				return new DistributionRow[0];
			}
			return (DistributionRow[])GetChildRows(base.Table.ChildRelations["FK_Responses_Distribution"]);
		}
	}

	public class DistributionRow : DataRow
	{
		private DistributionDataTable tableDistribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_DISTR_RECIP_RES_UID
		{
			get
			{
				return (Guid)base[tableDistribution.SR_DISTR_RECIP_RES_UIDColumn];
			}
			set
			{
				base[tableDistribution.SR_DISTR_RECIP_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_RESP_UID
		{
			get
			{
				return (Guid)base[tableDistribution.SR_RESP_UIDColumn];
			}
			set
			{
				base[tableDistribution.SR_RESP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableDistribution.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'Distribution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDistribution.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesRow ResponsesRow
		{
			get
			{
				return (ResponsesRow)GetParentRow(base.Table.ParentRelations["FK_Responses_Distribution"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Responses_Distribution"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DistributionRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDistribution = (DistributionDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableDistribution.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableDistribution.RES_NAMEColumn] = Convert.DBNull;
		}
	}

	public class SectionsRow : DataRow
	{
		private SectionsDataTable tableSections;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_SECTION_UID
		{
			get
			{
				return (Guid)base[tableSections.SR_SECTION_UIDColumn];
			}
			set
			{
				base[tableSections.SR_SECTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SR_RESP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableSections.SR_RESP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_RESP_UID' in table 'Sections' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSections.SR_RESP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SR_SECTION_TEXT
		{
			get
			{
				try
				{
					return (string)base[tableSections.SR_SECTION_TEXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_SECTION_TEXT' in table 'Sections' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSections.SR_SECTION_TEXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SR_SECTION_INDEX
		{
			get
			{
				try
				{
					return (int)base[tableSections.SR_SECTION_INDEXColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_SECTION_INDEX' in table 'Sections' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSections.SR_SECTION_INDEXColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SR_SECTION_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSections.SR_SECTION_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_SECTION_NAME' in table 'Sections' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSections.SR_SECTION_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SR_SECTION_DESC
		{
			get
			{
				try
				{
					return (string)base[tableSections.SR_SECTION_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SR_SECTION_DESC' in table 'Sections' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSections.SR_SECTION_DESCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesRow ResponsesRow
		{
			get
			{
				return (ResponsesRow)GetParentRow(base.Table.ParentRelations["FK_Responses_Sections"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Responses_Sections"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SectionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSections = (SectionsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_RESP_UIDNull()
		{
			return IsNull(tableSections.SR_RESP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_RESP_UIDNull()
		{
			base[tableSections.SR_RESP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_SECTION_TEXTNull()
		{
			return IsNull(tableSections.SR_SECTION_TEXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_SECTION_TEXTNull()
		{
			base[tableSections.SR_SECTION_TEXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_SECTION_INDEXNull()
		{
			return IsNull(tableSections.SR_SECTION_INDEXColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_SECTION_INDEXNull()
		{
			base[tableSections.SR_SECTION_INDEXColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_SECTION_NAMENull()
		{
			return IsNull(tableSections.SR_SECTION_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_SECTION_NAMENull()
		{
			base[tableSections.SR_SECTION_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSR_SECTION_DESCNull()
		{
			return IsNull(tableSections.SR_SECTION_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSR_SECTION_DESCNull()
		{
			base[tableSections.SR_SECTION_DESCColumn] = Convert.DBNull;
		}
	}

	public class PeriodsRow : DataRow
	{
		private PeriodsDataTable tablePeriods;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime Start
		{
			get
			{
				try
				{
					return (DateTime)base[tablePeriods.StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Start' in table 'Periods' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePeriods.StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime End
		{
			get
			{
				try
				{
					return (DateTime)base[tablePeriods.EndColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'End' in table 'Periods' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePeriods.EndColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PeriodsRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePeriods = (PeriodsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsStartNull()
		{
			return IsNull(tablePeriods.StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetStartNull()
		{
			base[tablePeriods.StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEndNull()
		{
			return IsNull(tablePeriods.EndColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEndNull()
		{
			base[tablePeriods.EndColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ReportsRowChangeEvent : EventArgs
	{
		private ReportsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReportsRowChangeEvent(ReportsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class FrequenciesRowChangeEvent : EventArgs
	{
		private FrequenciesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FrequenciesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FrequenciesRowChangeEvent(FrequenciesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RequestsRowChangeEvent : EventArgs
	{
		private RequestsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RequestsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RequestsRowChangeEvent(RequestsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResponsesRowChangeEvent : EventArgs
	{
		private ResponsesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResponsesRowChangeEvent(ResponsesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DistributionRowChangeEvent : EventArgs
	{
		private DistributionRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DistributionRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DistributionRowChangeEvent(DistributionRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SectionsRowChangeEvent : EventArgs
	{
		private SectionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SectionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SectionsRowChangeEvent(SectionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PeriodsRowChangeEvent : EventArgs
	{
		private PeriodsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PeriodsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PeriodsRowChangeEvent(PeriodsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ReportsDataTable tableReports;

	private FrequenciesDataTable tableFrequencies;

	private RequestsDataTable tableRequests;

	private ResponsesDataTable tableResponses;

	private DistributionDataTable tableDistribution;

	private SectionsDataTable tableSections;

	private PeriodsDataTable tablePeriods;

	private DataRelation relationFK_Reports_Frequencies;

	private DataRelation relationFK_Reports_Requests;

	private DataRelation relationFK_Responses_Distribution;

	private DataRelation relationFK_Responses_Sections;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportsDataTable Reports => tableReports;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public FrequenciesDataTable Frequencies => tableFrequencies;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public RequestsDataTable Requests => tableRequests;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResponsesDataTable Responses => tableResponses;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DistributionDataTable Distribution => tableDistribution;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SectionsDataTable Sections => tableSections;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PeriodsDataTable Periods => tablePeriods;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Distribution, "SR_DISTR_RECIP_RES_UID", "RES_NAME", "SR_RESP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Requests, "SR_REQ_IS_NEW_REQUEST", "RES_NAME", "SR_REQ_RECEIVER_RES_UID", "SR_UID", "SR_REQ_IS_ENABLED", "SR_REQ_DUE_DATE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Responses, "SR_RESP_IS_MATCHING", "RES_UID", "SR_RESP_SUBMIT_DATE", "SR_RESP_IS_NEW_RESPONSE", "SR_RESP_PERIOD_FINISH_DATE", "SR_UID", "SR_RESP_SUBMIT_STATUS", "SR_RESP_SENT_UID", "SR_RESP_NUM_SECTIONS", "SR_RESP_PERIOD_START_DATE", "SR_RESP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Periods, "End", "Start");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Sections, "SR_SECTION_TEXT", "SR_RESP_UID", "SR_SECTION_NAME", "SR_SECTION_UID", "SR_SECTION_INDEX", "SR_SECTION_DESC");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Frequencies, "SR_FREQPAR4", "SR_FREQPAR2", "SR_FREQPAR5", "SR_UID", "SR_FREQ", "SR_FREQPAR_DATE", "SR_FREQPAR3", "SR_START_DATE", "SR_FREQPAR6", "SR_FREQPAR1");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Reports, "SR_IS_UNREQUESTED", "SR_NAME", "RES_NAME", "SR_FORMAT", "SR_MGR_RES_UID", "SR_UID", "SR_IS_ENABLED");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusReportsDataSet()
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
	protected StatusReportsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Reports"] != null)
			{
				base.Tables.Add(new ReportsDataTable(dataSet.Tables["Reports"]));
			}
			if (dataSet.Tables["Frequencies"] != null)
			{
				base.Tables.Add(new FrequenciesDataTable(dataSet.Tables["Frequencies"]));
			}
			if (dataSet.Tables["Requests"] != null)
			{
				base.Tables.Add(new RequestsDataTable(dataSet.Tables["Requests"]));
			}
			if (dataSet.Tables["Responses"] != null)
			{
				base.Tables.Add(new ResponsesDataTable(dataSet.Tables["Responses"]));
			}
			if (dataSet.Tables["Distribution"] != null)
			{
				base.Tables.Add(new DistributionDataTable(dataSet.Tables["Distribution"]));
			}
			if (dataSet.Tables["Sections"] != null)
			{
				base.Tables.Add(new SectionsDataTable(dataSet.Tables["Sections"]));
			}
			if (dataSet.Tables["Periods"] != null)
			{
				base.Tables.Add(new PeriodsDataTable(dataSet.Tables["Periods"]));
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
		StatusReportsDataSet statusReportsDataSet = (StatusReportsDataSet)base.Clone();
		statusReportsDataSet.InitVars();
		statusReportsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return statusReportsDataSet;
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
			if (dataSet.Tables["Reports"] != null)
			{
				base.Tables.Add(new ReportsDataTable(dataSet.Tables["Reports"]));
			}
			if (dataSet.Tables["Frequencies"] != null)
			{
				base.Tables.Add(new FrequenciesDataTable(dataSet.Tables["Frequencies"]));
			}
			if (dataSet.Tables["Requests"] != null)
			{
				base.Tables.Add(new RequestsDataTable(dataSet.Tables["Requests"]));
			}
			if (dataSet.Tables["Responses"] != null)
			{
				base.Tables.Add(new ResponsesDataTable(dataSet.Tables["Responses"]));
			}
			if (dataSet.Tables["Distribution"] != null)
			{
				base.Tables.Add(new DistributionDataTable(dataSet.Tables["Distribution"]));
			}
			if (dataSet.Tables["Sections"] != null)
			{
				base.Tables.Add(new SectionsDataTable(dataSet.Tables["Sections"]));
			}
			if (dataSet.Tables["Periods"] != null)
			{
				base.Tables.Add(new PeriodsDataTable(dataSet.Tables["Periods"]));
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
		tableReports = (ReportsDataTable)base.Tables["Reports"];
		if (initTable && tableReports != null)
		{
			tableReports.InitVars();
		}
		tableFrequencies = (FrequenciesDataTable)base.Tables["Frequencies"];
		if (initTable && tableFrequencies != null)
		{
			tableFrequencies.InitVars();
		}
		tableRequests = (RequestsDataTable)base.Tables["Requests"];
		if (initTable && tableRequests != null)
		{
			tableRequests.InitVars();
		}
		tableResponses = (ResponsesDataTable)base.Tables["Responses"];
		if (initTable && tableResponses != null)
		{
			tableResponses.InitVars();
		}
		tableDistribution = (DistributionDataTable)base.Tables["Distribution"];
		if (initTable && tableDistribution != null)
		{
			tableDistribution.InitVars();
		}
		tableSections = (SectionsDataTable)base.Tables["Sections"];
		if (initTable && tableSections != null)
		{
			tableSections.InitVars();
		}
		tablePeriods = (PeriodsDataTable)base.Tables["Periods"];
		if (initTable && tablePeriods != null)
		{
			tablePeriods.InitVars();
		}
		relationFK_Reports_Frequencies = Relations["FK_Reports_Frequencies"];
		relationFK_Reports_Requests = Relations["FK_Reports_Requests"];
		relationFK_Responses_Distribution = Relations["FK_Responses_Distribution"];
		relationFK_Responses_Sections = Relations["FK_Responses_Sections"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "StatusReportsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/StatusReportsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableReports = new ReportsDataTable();
		base.Tables.Add(tableReports);
		tableFrequencies = new FrequenciesDataTable();
		base.Tables.Add(tableFrequencies);
		tableRequests = new RequestsDataTable();
		base.Tables.Add(tableRequests);
		tableResponses = new ResponsesDataTable();
		base.Tables.Add(tableResponses);
		tableDistribution = new DistributionDataTable();
		base.Tables.Add(tableDistribution);
		tableSections = new SectionsDataTable();
		base.Tables.Add(tableSections);
		tablePeriods = new PeriodsDataTable();
		base.Tables.Add(tablePeriods);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_Reports_Frequencies", new DataColumn[1] { tableReports.SR_UIDColumn }, new DataColumn[1] { tableFrequencies.SR_UIDColumn });
		tableFrequencies.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Reports_Requests", new DataColumn[1] { tableReports.SR_UIDColumn }, new DataColumn[1] { tableRequests.SR_UIDColumn });
		tableRequests.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Responses_Distribution", new DataColumn[1] { tableResponses.SR_RESP_UIDColumn }, new DataColumn[1] { tableDistribution.SR_RESP_UIDColumn });
		tableDistribution.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Responses_Sections", new DataColumn[1] { tableResponses.SR_RESP_UIDColumn }, new DataColumn[1] { tableSections.SR_RESP_UIDColumn });
		tableSections.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationFK_Reports_Frequencies = new DataRelation("FK_Reports_Frequencies", new DataColumn[1] { tableReports.SR_UIDColumn }, new DataColumn[1] { tableFrequencies.SR_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Reports_Frequencies);
		relationFK_Reports_Requests = new DataRelation("FK_Reports_Requests", new DataColumn[1] { tableReports.SR_UIDColumn }, new DataColumn[1] { tableRequests.SR_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Reports_Requests);
		relationFK_Responses_Distribution = new DataRelation("FK_Responses_Distribution", new DataColumn[1] { tableResponses.SR_RESP_UIDColumn }, new DataColumn[1] { tableDistribution.SR_RESP_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Responses_Distribution);
		relationFK_Responses_Sections = new DataRelation("FK_Responses_Sections", new DataColumn[1] { tableResponses.SR_RESP_UIDColumn }, new DataColumn[1] { tableSections.SR_RESP_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Responses_Sections);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeReports()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeFrequencies()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRequests()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResponses()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDistribution()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSections()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePeriods()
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
		StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = statusReportsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = statusReportsDataSet.GetSchemaSerializable();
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
