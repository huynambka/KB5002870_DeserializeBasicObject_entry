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
[XmlRoot("FiscalPeriodDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class FiscalPeriodDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void FiscalPeriodsRowChangeEventHandler(object sender, FiscalPeriodsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class FiscalPeriodsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWFISCAL_PERIOD_UID;

		private DataColumn columnWFISCAL_MONTH;

		private DataColumn columnWFISCAL_QUARTER;

		private DataColumn columnWFISCAL_YEAR;

		private DataColumn columnWFISCAL_PERIOD_START_DATE;

		private DataColumn columnWFISCAL_PERIOD_FINISH_DATE;

		private DataColumn columnWFISCAL_PERIOD_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFISCAL_PERIOD_UIDColumn => columnWFISCAL_PERIOD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFISCAL_MONTHColumn => columnWFISCAL_MONTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFISCAL_QUARTERColumn => columnWFISCAL_QUARTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFISCAL_YEARColumn => columnWFISCAL_YEAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFISCAL_PERIOD_START_DATEColumn => columnWFISCAL_PERIOD_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFISCAL_PERIOD_FINISH_DATEColumn => columnWFISCAL_PERIOD_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFISCAL_PERIOD_NAMEColumn => columnWFISCAL_PERIOD_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FiscalPeriodsRow this[int index] => (FiscalPeriodsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FiscalPeriodsRowChangeEventHandler FiscalPeriodsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FiscalPeriodsRowChangeEventHandler FiscalPeriodsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FiscalPeriodsRowChangeEventHandler FiscalPeriodsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event FiscalPeriodsRowChangeEventHandler FiscalPeriodsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FiscalPeriodsDataTable()
		{
			base.TableName = "FiscalPeriods";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal FiscalPeriodsDataTable(DataTable table)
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
		protected FiscalPeriodsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddFiscalPeriodsRow(FiscalPeriodsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FiscalPeriodsRow AddFiscalPeriodsRow(Guid WFISCAL_PERIOD_UID, int WFISCAL_MONTH, int WFISCAL_QUARTER, int WFISCAL_YEAR, DateTime WFISCAL_PERIOD_START_DATE, DateTime WFISCAL_PERIOD_FINISH_DATE, string WFISCAL_PERIOD_NAME)
		{
			FiscalPeriodsRow fiscalPeriodsRow = (FiscalPeriodsRow)NewRow();
			object[] itemArray = new object[7] { WFISCAL_PERIOD_UID, WFISCAL_MONTH, WFISCAL_QUARTER, WFISCAL_YEAR, WFISCAL_PERIOD_START_DATE, WFISCAL_PERIOD_FINISH_DATE, WFISCAL_PERIOD_NAME };
			fiscalPeriodsRow.ItemArray = itemArray;
			base.Rows.Add(fiscalPeriodsRow);
			return fiscalPeriodsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FiscalPeriodsRow FindByWFISCAL_PERIOD_UID(Guid WFISCAL_PERIOD_UID)
		{
			return (FiscalPeriodsRow)base.Rows.Find(new object[1] { WFISCAL_PERIOD_UID });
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
			FiscalPeriodsDataTable fiscalPeriodsDataTable = (FiscalPeriodsDataTable)base.Clone();
			fiscalPeriodsDataTable.InitVars();
			return fiscalPeriodsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new FiscalPeriodsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWFISCAL_PERIOD_UID = base.Columns["WFISCAL_PERIOD_UID"];
			columnWFISCAL_MONTH = base.Columns["WFISCAL_MONTH"];
			columnWFISCAL_QUARTER = base.Columns["WFISCAL_QUARTER"];
			columnWFISCAL_YEAR = base.Columns["WFISCAL_YEAR"];
			columnWFISCAL_PERIOD_START_DATE = base.Columns["WFISCAL_PERIOD_START_DATE"];
			columnWFISCAL_PERIOD_FINISH_DATE = base.Columns["WFISCAL_PERIOD_FINISH_DATE"];
			columnWFISCAL_PERIOD_NAME = base.Columns["WFISCAL_PERIOD_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWFISCAL_PERIOD_UID = new DataColumn("WFISCAL_PERIOD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWFISCAL_PERIOD_UID);
			columnWFISCAL_MONTH = new DataColumn("WFISCAL_MONTH", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFISCAL_MONTH);
			columnWFISCAL_QUARTER = new DataColumn("WFISCAL_QUARTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFISCAL_QUARTER);
			columnWFISCAL_YEAR = new DataColumn("WFISCAL_YEAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFISCAL_YEAR);
			columnWFISCAL_PERIOD_START_DATE = new DataColumn("WFISCAL_PERIOD_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWFISCAL_PERIOD_START_DATE);
			columnWFISCAL_PERIOD_FINISH_DATE = new DataColumn("WFISCAL_PERIOD_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWFISCAL_PERIOD_FINISH_DATE);
			columnWFISCAL_PERIOD_NAME = new DataColumn("WFISCAL_PERIOD_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWFISCAL_PERIOD_NAME);
			base.Constraints.Add(new UniqueConstraint("Constraint2", new DataColumn[1] { columnWFISCAL_PERIOD_UID }, isPrimaryKey: true));
			columnWFISCAL_PERIOD_UID.AllowDBNull = false;
			columnWFISCAL_PERIOD_UID.Unique = true;
			columnWFISCAL_MONTH.AllowDBNull = false;
			columnWFISCAL_QUARTER.AllowDBNull = false;
			columnWFISCAL_YEAR.AllowDBNull = false;
			columnWFISCAL_PERIOD_START_DATE.AllowDBNull = false;
			columnWFISCAL_PERIOD_FINISH_DATE.AllowDBNull = false;
			columnWFISCAL_PERIOD_NAME.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FiscalPeriodsRow NewFiscalPeriodsRow()
		{
			return (FiscalPeriodsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new FiscalPeriodsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(FiscalPeriodsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.FiscalPeriodsRowChanged != null)
			{
				this.FiscalPeriodsRowChanged(this, new FiscalPeriodsRowChangeEvent((FiscalPeriodsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.FiscalPeriodsRowChanging != null)
			{
				this.FiscalPeriodsRowChanging(this, new FiscalPeriodsRowChangeEvent((FiscalPeriodsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.FiscalPeriodsRowDeleted != null)
			{
				this.FiscalPeriodsRowDeleted(this, new FiscalPeriodsRowChangeEvent((FiscalPeriodsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.FiscalPeriodsRowDeleting != null)
			{
				this.FiscalPeriodsRowDeleting(this, new FiscalPeriodsRowChangeEvent((FiscalPeriodsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveFiscalPeriodsRow(FiscalPeriodsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			FiscalPeriodDataSet fiscalPeriodDataSet = new FiscalPeriodDataSet();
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
			xmlSchemaAttribute.FixedValue = fiscalPeriodDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "FiscalPeriodsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = fiscalPeriodDataSet.GetSchemaSerializable();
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

	public class FiscalPeriodsRow : DataRow
	{
		private FiscalPeriodsDataTable tableFiscalPeriods;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WFISCAL_PERIOD_UID
		{
			get
			{
				return (Guid)base[tableFiscalPeriods.WFISCAL_PERIOD_UIDColumn];
			}
			set
			{
				base[tableFiscalPeriods.WFISCAL_PERIOD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFISCAL_MONTH
		{
			get
			{
				return (int)base[tableFiscalPeriods.WFISCAL_MONTHColumn];
			}
			set
			{
				base[tableFiscalPeriods.WFISCAL_MONTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFISCAL_QUARTER
		{
			get
			{
				return (int)base[tableFiscalPeriods.WFISCAL_QUARTERColumn];
			}
			set
			{
				base[tableFiscalPeriods.WFISCAL_QUARTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFISCAL_YEAR
		{
			get
			{
				return (int)base[tableFiscalPeriods.WFISCAL_YEARColumn];
			}
			set
			{
				base[tableFiscalPeriods.WFISCAL_YEARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WFISCAL_PERIOD_START_DATE
		{
			get
			{
				return (DateTime)base[tableFiscalPeriods.WFISCAL_PERIOD_START_DATEColumn];
			}
			set
			{
				base[tableFiscalPeriods.WFISCAL_PERIOD_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WFISCAL_PERIOD_FINISH_DATE
		{
			get
			{
				return (DateTime)base[tableFiscalPeriods.WFISCAL_PERIOD_FINISH_DATEColumn];
			}
			set
			{
				base[tableFiscalPeriods.WFISCAL_PERIOD_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WFISCAL_PERIOD_NAME
		{
			get
			{
				return (string)base[tableFiscalPeriods.WFISCAL_PERIOD_NAMEColumn];
			}
			set
			{
				base[tableFiscalPeriods.WFISCAL_PERIOD_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal FiscalPeriodsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableFiscalPeriods = (FiscalPeriodsDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class FiscalPeriodsRowChangeEvent : EventArgs
	{
		private FiscalPeriodsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FiscalPeriodsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public FiscalPeriodsRowChangeEvent(FiscalPeriodsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private FiscalPeriodsDataTable tableFiscalPeriods;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public FiscalPeriodsDataTable FiscalPeriods => tableFiscalPeriods;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(FiscalPeriods, "WFISCAL_PERIOD_NAME", "WFISCAL_PERIOD_UID", "WFISCAL_YEAR", "WFISCAL_PERIOD_FINISH_DATE", "WFISCAL_PERIOD_START_DATE", "WFISCAL_QUARTER", "WFISCAL_MONTH");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public FiscalPeriodDataSet()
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
	protected FiscalPeriodDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["FiscalPeriods"] != null)
			{
				base.Tables.Add(new FiscalPeriodsDataTable(dataSet.Tables["FiscalPeriods"]));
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
		FiscalPeriodDataSet fiscalPeriodDataSet = (FiscalPeriodDataSet)base.Clone();
		fiscalPeriodDataSet.InitVars();
		fiscalPeriodDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return fiscalPeriodDataSet;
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
			if (dataSet.Tables["FiscalPeriods"] != null)
			{
				base.Tables.Add(new FiscalPeriodsDataTable(dataSet.Tables["FiscalPeriods"]));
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
		tableFiscalPeriods = (FiscalPeriodsDataTable)base.Tables["FiscalPeriods"];
		if (initTable && tableFiscalPeriods != null)
		{
			tableFiscalPeriods.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "FiscalPeriodDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/FiscalPeriod/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableFiscalPeriods = new FiscalPeriodsDataTable();
		base.Tables.Add(tableFiscalPeriods);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeFiscalPeriods()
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
		FiscalPeriodDataSet fiscalPeriodDataSet = new FiscalPeriodDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = fiscalPeriodDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = fiscalPeriodDataSet.GetSchemaSerializable();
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
