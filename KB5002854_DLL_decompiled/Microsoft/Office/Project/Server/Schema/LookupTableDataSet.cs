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
[XmlRoot("LookupTableDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class LookupTableDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTablesRowChangeEventHandler(object sender, LookupTablesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTableMasksRowChangeEventHandler(object sender, LookupTableMasksRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTableTreesRowChangeEventHandler(object sender, LookupTableTreesRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class LookupTablesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLT_UID;

		private DataColumn columnLT_NAME;

		private DataColumn columnLT_SORT_ORDER_ENUM;

		private DataColumn columnLT_PRIMARY_LCID;

		private DataColumn columnLT_FILL_ALL_LEVELS;

		private DataColumn columnLT_CHECKOUTBY;

		private DataColumn columnLT_CHECKOUTDATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnAPP_ENTITY_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_UIDColumn => columnLT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_NAMEColumn => columnLT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_SORT_ORDER_ENUMColumn => columnLT_SORT_ORDER_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_PRIMARY_LCIDColumn => columnLT_PRIMARY_LCID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_FILL_ALL_LEVELSColumn => columnLT_FILL_ALL_LEVELS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_CHECKOUTBYColumn => columnLT_CHECKOUTBY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_CHECKOUTDATEColumn => columnLT_CHECKOUTDATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn APP_ENTITY_UIDColumn => columnAPP_ENTITY_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow this[int index] => (LookupTablesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTablesRowChangeEventHandler LookupTablesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTablesRowChangeEventHandler LookupTablesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTablesRowChangeEventHandler LookupTablesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTablesRowChangeEventHandler LookupTablesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesDataTable()
		{
			base.TableName = "LookupTables";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTablesDataTable(DataTable table)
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
		protected LookupTablesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLookupTablesRow(LookupTablesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow AddLookupTablesRow(Guid LT_UID, string LT_NAME, byte LT_SORT_ORDER_ENUM, int LT_PRIMARY_LCID, bool LT_FILL_ALL_LEVELS, Guid LT_CHECKOUTBY, DateTime LT_CHECKOUTDATE, DateTime MOD_DATE, Guid APP_ENTITY_UID)
		{
			LookupTablesRow lookupTablesRow = (LookupTablesRow)NewRow();
			object[] itemArray = new object[9] { LT_UID, LT_NAME, LT_SORT_ORDER_ENUM, LT_PRIMARY_LCID, LT_FILL_ALL_LEVELS, LT_CHECKOUTBY, LT_CHECKOUTDATE, MOD_DATE, APP_ENTITY_UID };
			lookupTablesRow.ItemArray = itemArray;
			base.Rows.Add(lookupTablesRow);
			return lookupTablesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow FindByLT_UID(Guid LT_UID)
		{
			return (LookupTablesRow)base.Rows.Find(new object[1] { LT_UID });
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
			LookupTablesDataTable lookupTablesDataTable = (LookupTablesDataTable)base.Clone();
			lookupTablesDataTable.InitVars();
			return lookupTablesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LookupTablesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_NAME = base.Columns["LT_NAME"];
			columnLT_SORT_ORDER_ENUM = base.Columns["LT_SORT_ORDER_ENUM"];
			columnLT_PRIMARY_LCID = base.Columns["LT_PRIMARY_LCID"];
			columnLT_FILL_ALL_LEVELS = base.Columns["LT_FILL_ALL_LEVELS"];
			columnLT_CHECKOUTBY = base.Columns["LT_CHECKOUTBY"];
			columnLT_CHECKOUTDATE = base.Columns["LT_CHECKOUTDATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnAPP_ENTITY_UID = base.Columns["APP_ENTITY_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnLT_UID = new DataColumn("LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_UID);
			columnLT_NAME = new DataColumn("LT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_NAME);
			columnLT_SORT_ORDER_ENUM = new DataColumn("LT_SORT_ORDER_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnLT_SORT_ORDER_ENUM);
			columnLT_PRIMARY_LCID = new DataColumn("LT_PRIMARY_LCID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_PRIMARY_LCID);
			columnLT_FILL_ALL_LEVELS = new DataColumn("LT_FILL_ALL_LEVELS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnLT_FILL_ALL_LEVELS);
			columnLT_CHECKOUTBY = new DataColumn("LT_CHECKOUTBY", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_CHECKOUTBY);
			columnLT_CHECKOUTDATE = new DataColumn("LT_CHECKOUTDATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnLT_CHECKOUTDATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnAPP_ENTITY_UID = new DataColumn("APP_ENTITY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAPP_ENTITY_UID);
			base.Constraints.Add(new UniqueConstraint("LookupTableDataSetKey1", new DataColumn[1] { columnLT_UID }, isPrimaryKey: true));
			columnLT_UID.AllowDBNull = false;
			columnLT_UID.Unique = true;
			columnLT_NAME.AllowDBNull = false;
			columnLT_SORT_ORDER_ENUM.DefaultValue = (byte)0;
			columnLT_FILL_ALL_LEVELS.DefaultValue = false;
			columnLT_CHECKOUTBY.ReadOnly = true;
			columnLT_CHECKOUTDATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow NewLookupTablesRow()
		{
			return (LookupTablesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LookupTablesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LookupTablesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LookupTablesRowChanged != null)
			{
				this.LookupTablesRowChanged(this, new LookupTablesRowChangeEvent((LookupTablesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LookupTablesRowChanging != null)
			{
				this.LookupTablesRowChanging(this, new LookupTablesRowChangeEvent((LookupTablesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LookupTablesRowDeleted != null)
			{
				this.LookupTablesRowDeleted(this, new LookupTablesRowChangeEvent((LookupTablesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LookupTablesRowDeleting != null)
			{
				this.LookupTablesRowDeleting(this, new LookupTablesRowChangeEvent((LookupTablesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLookupTablesRow(LookupTablesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTablesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableDataSet.GetSchemaSerializable();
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
	public class LookupTableMasksDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLT_UID;

		private DataColumn columnLT_MASK_STRUCT_LEVEL;

		private DataColumn columnLT_MASK_STRUCT_TYPE_ENUM;

		private DataColumn columnLT_MASK_STRUCT_LENGTH;

		private DataColumn columnLT_MASK_VALUE_SEPARATOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_UIDColumn => columnLT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_MASK_STRUCT_LEVELColumn => columnLT_MASK_STRUCT_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_MASK_STRUCT_TYPE_ENUMColumn => columnLT_MASK_STRUCT_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_MASK_STRUCT_LENGTHColumn => columnLT_MASK_STRUCT_LENGTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_MASK_VALUE_SEPARATORColumn => columnLT_MASK_VALUE_SEPARATOR;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRow this[int index] => (LookupTableMasksRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMasksRowChangeEventHandler LookupTableMasksRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMasksRowChangeEventHandler LookupTableMasksRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMasksRowChangeEventHandler LookupTableMasksRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMasksRowChangeEventHandler LookupTableMasksRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksDataTable()
		{
			base.TableName = "LookupTableMasks";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableMasksDataTable(DataTable table)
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
		protected LookupTableMasksDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLookupTableMasksRow(LookupTableMasksRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRow AddLookupTableMasksRow(LookupTablesRow parentLookupTablesRowByLookupTablesLookupTableMasks, int LT_MASK_STRUCT_LEVEL, byte LT_MASK_STRUCT_TYPE_ENUM, int LT_MASK_STRUCT_LENGTH, string LT_MASK_VALUE_SEPARATOR)
		{
			LookupTableMasksRow lookupTableMasksRow = (LookupTableMasksRow)NewRow();
			object[] array = new object[5] { null, LT_MASK_STRUCT_LEVEL, LT_MASK_STRUCT_TYPE_ENUM, LT_MASK_STRUCT_LENGTH, LT_MASK_VALUE_SEPARATOR };
			if (parentLookupTablesRowByLookupTablesLookupTableMasks != null)
			{
				array[0] = parentLookupTablesRowByLookupTablesLookupTableMasks[0];
			}
			lookupTableMasksRow.ItemArray = array;
			base.Rows.Add(lookupTableMasksRow);
			return lookupTableMasksRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRow FindByLT_UIDLT_MASK_STRUCT_LEVEL(Guid LT_UID, int LT_MASK_STRUCT_LEVEL)
		{
			return (LookupTableMasksRow)base.Rows.Find(new object[2] { LT_UID, LT_MASK_STRUCT_LEVEL });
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
			LookupTableMasksDataTable lookupTableMasksDataTable = (LookupTableMasksDataTable)base.Clone();
			lookupTableMasksDataTable.InitVars();
			return lookupTableMasksDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LookupTableMasksDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_MASK_STRUCT_LEVEL = base.Columns["LT_MASK_STRUCT_LEVEL"];
			columnLT_MASK_STRUCT_TYPE_ENUM = base.Columns["LT_MASK_STRUCT_TYPE_ENUM"];
			columnLT_MASK_STRUCT_LENGTH = base.Columns["LT_MASK_STRUCT_LENGTH"];
			columnLT_MASK_VALUE_SEPARATOR = base.Columns["LT_MASK_VALUE_SEPARATOR"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnLT_UID = new DataColumn("LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_UID);
			columnLT_MASK_STRUCT_LEVEL = new DataColumn("LT_MASK_STRUCT_LEVEL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_MASK_STRUCT_LEVEL);
			columnLT_MASK_STRUCT_TYPE_ENUM = new DataColumn("LT_MASK_STRUCT_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnLT_MASK_STRUCT_TYPE_ENUM);
			columnLT_MASK_STRUCT_LENGTH = new DataColumn("LT_MASK_STRUCT_LENGTH", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_MASK_STRUCT_LENGTH);
			columnLT_MASK_VALUE_SEPARATOR = new DataColumn("LT_MASK_VALUE_SEPARATOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_MASK_VALUE_SEPARATOR);
			base.Constraints.Add(new UniqueConstraint("LookupTableDataSetKey2", new DataColumn[2] { columnLT_UID, columnLT_MASK_STRUCT_LEVEL }, isPrimaryKey: true));
			columnLT_UID.AllowDBNull = false;
			columnLT_MASK_STRUCT_LEVEL.AllowDBNull = false;
			columnLT_MASK_STRUCT_LENGTH.DefaultValue = 0;
			columnLT_MASK_VALUE_SEPARATOR.DefaultValue = "";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRow NewLookupTableMasksRow()
		{
			return (LookupTableMasksRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LookupTableMasksRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LookupTableMasksRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LookupTableMasksRowChanged != null)
			{
				this.LookupTableMasksRowChanged(this, new LookupTableMasksRowChangeEvent((LookupTableMasksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LookupTableMasksRowChanging != null)
			{
				this.LookupTableMasksRowChanging(this, new LookupTableMasksRowChangeEvent((LookupTableMasksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LookupTableMasksRowDeleted != null)
			{
				this.LookupTableMasksRowDeleted(this, new LookupTableMasksRowChangeEvent((LookupTableMasksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LookupTableMasksRowDeleting != null)
			{
				this.LookupTableMasksRowDeleting(this, new LookupTableMasksRowChangeEvent((LookupTableMasksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLookupTableMasksRow(LookupTableMasksRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableMasksDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableDataSet.GetSchemaSerializable();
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
	public class LookupTableTreesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnLT_UID;

		private DataColumn columnLT_PARENT_STRUCT_UID;

		private DataColumn columnLT_VALUE_DUR;

		private DataColumn columnLT_VALUE_NUM;

		private DataColumn columnLT_VALUE_DUR_FMT;

		private DataColumn columnLT_VALUE_DATE;

		private DataColumn columnLT_VALUE_TEXT;

		private DataColumn columnLT_VALUE_DEFAULT_WEIGHT;

		private DataColumn columnLT_VALUE_DEFAULT_BACK_COLOR;

		private DataColumn columnLT_VALUE_DEFAULT_FORE_COLOR;

		private DataColumn columnLT_VALUE_PHONETIC;

		private DataColumn columnLT_VALUE_DESC;

		private DataColumn columnLT_VALUE_SORT_INDEX;

		private DataColumn columnLT_VALUE_LOCALIZED_COOKIE;

		private DataColumn columnLT_STRUCT_COOKIE;

		private DataColumn columnLT_VALUE_FULL;

		private DataColumn columnAPP_ENTITY_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_UIDColumn => columnLT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_PARENT_STRUCT_UIDColumn => columnLT_PARENT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DURColumn => columnLT_VALUE_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_NUMColumn => columnLT_VALUE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DUR_FMTColumn => columnLT_VALUE_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DATEColumn => columnLT_VALUE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_TEXTColumn => columnLT_VALUE_TEXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DEFAULT_WEIGHTColumn => columnLT_VALUE_DEFAULT_WEIGHT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DEFAULT_BACK_COLORColumn => columnLT_VALUE_DEFAULT_BACK_COLOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DEFAULT_FORE_COLORColumn => columnLT_VALUE_DEFAULT_FORE_COLOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_PHONETICColumn => columnLT_VALUE_PHONETIC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DESCColumn => columnLT_VALUE_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_SORT_INDEXColumn => columnLT_VALUE_SORT_INDEX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_LOCALIZED_COOKIEColumn => columnLT_VALUE_LOCALIZED_COOKIE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_COOKIEColumn => columnLT_STRUCT_COOKIE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_FULLColumn => columnLT_VALUE_FULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn APP_ENTITY_UIDColumn => columnAPP_ENTITY_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow this[int index] => (LookupTableTreesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableTreesRowChangeEventHandler LookupTableTreesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableTreesRowChangeEventHandler LookupTableTreesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableTreesRowChangeEventHandler LookupTableTreesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableTreesRowChangeEventHandler LookupTableTreesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesDataTable()
		{
			base.TableName = "LookupTableTrees";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableTreesDataTable(DataTable table)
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
		protected LookupTableTreesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLookupTableTreesRow(LookupTableTreesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow AddLookupTableTreesRow(Guid LT_STRUCT_UID, LookupTablesRow parentLookupTablesRowByLookupTablesLookupTableTrees, LookupTableTreesRow parentLookupTableTreesRowByLookupTableTreesLookupTableTrees, int LT_VALUE_DUR, decimal LT_VALUE_NUM, byte LT_VALUE_DUR_FMT, DateTime LT_VALUE_DATE, string LT_VALUE_TEXT, double LT_VALUE_DEFAULT_WEIGHT, int LT_VALUE_DEFAULT_BACK_COLOR, int LT_VALUE_DEFAULT_FORE_COLOR, string LT_VALUE_PHONETIC, string LT_VALUE_DESC, decimal LT_VALUE_SORT_INDEX, string LT_VALUE_LOCALIZED_COOKIE, string LT_STRUCT_COOKIE, string LT_VALUE_FULL, Guid APP_ENTITY_UID)
		{
			LookupTableTreesRow lookupTableTreesRow = (LookupTableTreesRow)NewRow();
			object[] array = new object[18]
			{
				LT_STRUCT_UID, null, null, LT_VALUE_DUR, LT_VALUE_NUM, LT_VALUE_DUR_FMT, LT_VALUE_DATE, LT_VALUE_TEXT, LT_VALUE_DEFAULT_WEIGHT, LT_VALUE_DEFAULT_BACK_COLOR,
				LT_VALUE_DEFAULT_FORE_COLOR, LT_VALUE_PHONETIC, LT_VALUE_DESC, LT_VALUE_SORT_INDEX, LT_VALUE_LOCALIZED_COOKIE, LT_STRUCT_COOKIE, LT_VALUE_FULL, APP_ENTITY_UID
			};
			if (parentLookupTablesRowByLookupTablesLookupTableTrees != null)
			{
				array[1] = parentLookupTablesRowByLookupTablesLookupTableTrees[0];
			}
			if (parentLookupTableTreesRowByLookupTableTreesLookupTableTrees != null)
			{
				array[2] = parentLookupTableTreesRowByLookupTableTreesLookupTableTrees[0];
			}
			lookupTableTreesRow.ItemArray = array;
			base.Rows.Add(lookupTableTreesRow);
			return lookupTableTreesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow FindByLT_STRUCT_UID(Guid LT_STRUCT_UID)
		{
			return (LookupTableTreesRow)base.Rows.Find(new object[1] { LT_STRUCT_UID });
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
			LookupTableTreesDataTable lookupTableTreesDataTable = (LookupTableTreesDataTable)base.Clone();
			lookupTableTreesDataTable.InitVars();
			return lookupTableTreesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LookupTableTreesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_PARENT_STRUCT_UID = base.Columns["LT_PARENT_STRUCT_UID"];
			columnLT_VALUE_DUR = base.Columns["LT_VALUE_DUR"];
			columnLT_VALUE_NUM = base.Columns["LT_VALUE_NUM"];
			columnLT_VALUE_DUR_FMT = base.Columns["LT_VALUE_DUR_FMT"];
			columnLT_VALUE_DATE = base.Columns["LT_VALUE_DATE"];
			columnLT_VALUE_TEXT = base.Columns["LT_VALUE_TEXT"];
			columnLT_VALUE_DEFAULT_WEIGHT = base.Columns["LT_VALUE_DEFAULT_WEIGHT"];
			columnLT_VALUE_DEFAULT_BACK_COLOR = base.Columns["LT_VALUE_DEFAULT_BACK_COLOR"];
			columnLT_VALUE_DEFAULT_FORE_COLOR = base.Columns["LT_VALUE_DEFAULT_FORE_COLOR"];
			columnLT_VALUE_PHONETIC = base.Columns["LT_VALUE_PHONETIC"];
			columnLT_VALUE_DESC = base.Columns["LT_VALUE_DESC"];
			columnLT_VALUE_SORT_INDEX = base.Columns["LT_VALUE_SORT_INDEX"];
			columnLT_VALUE_LOCALIZED_COOKIE = base.Columns["LT_VALUE_LOCALIZED_COOKIE"];
			columnLT_STRUCT_COOKIE = base.Columns["LT_STRUCT_COOKIE"];
			columnLT_VALUE_FULL = base.Columns["LT_VALUE_FULL"];
			columnAPP_ENTITY_UID = base.Columns["APP_ENTITY_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnLT_UID = new DataColumn("LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_UID);
			columnLT_PARENT_STRUCT_UID = new DataColumn("LT_PARENT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_PARENT_STRUCT_UID);
			columnLT_VALUE_DUR = new DataColumn("LT_VALUE_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DUR);
			columnLT_VALUE_NUM = new DataColumn("LT_VALUE_NUM", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_NUM);
			columnLT_VALUE_DUR_FMT = new DataColumn("LT_VALUE_DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DUR_FMT);
			columnLT_VALUE_DATE = new DataColumn("LT_VALUE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DATE);
			columnLT_VALUE_TEXT = new DataColumn("LT_VALUE_TEXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_TEXT);
			columnLT_VALUE_DEFAULT_WEIGHT = new DataColumn("LT_VALUE_DEFAULT_WEIGHT", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DEFAULT_WEIGHT);
			columnLT_VALUE_DEFAULT_BACK_COLOR = new DataColumn("LT_VALUE_DEFAULT_BACK_COLOR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DEFAULT_BACK_COLOR);
			columnLT_VALUE_DEFAULT_FORE_COLOR = new DataColumn("LT_VALUE_DEFAULT_FORE_COLOR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DEFAULT_FORE_COLOR);
			columnLT_VALUE_PHONETIC = new DataColumn("LT_VALUE_PHONETIC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_PHONETIC);
			columnLT_VALUE_DESC = new DataColumn("LT_VALUE_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DESC);
			columnLT_VALUE_SORT_INDEX = new DataColumn("LT_VALUE_SORT_INDEX", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_SORT_INDEX);
			columnLT_VALUE_LOCALIZED_COOKIE = new DataColumn("LT_VALUE_LOCALIZED_COOKIE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_LOCALIZED_COOKIE);
			columnLT_STRUCT_COOKIE = new DataColumn("LT_STRUCT_COOKIE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_COOKIE);
			columnLT_VALUE_FULL = new DataColumn("LT_VALUE_FULL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_FULL);
			columnAPP_ENTITY_UID = new DataColumn("APP_ENTITY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAPP_ENTITY_UID);
			base.Constraints.Add(new UniqueConstraint("key1", new DataColumn[1] { columnLT_STRUCT_UID }, isPrimaryKey: true));
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.Unique = true;
			columnLT_UID.AllowDBNull = false;
			columnLT_VALUE_FULL.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow NewLookupTableTreesRow()
		{
			return (LookupTableTreesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LookupTableTreesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LookupTableTreesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LookupTableTreesRowChanged != null)
			{
				this.LookupTableTreesRowChanged(this, new LookupTableTreesRowChangeEvent((LookupTableTreesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LookupTableTreesRowChanging != null)
			{
				this.LookupTableTreesRowChanging(this, new LookupTableTreesRowChangeEvent((LookupTableTreesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LookupTableTreesRowDeleted != null)
			{
				this.LookupTableTreesRowDeleted(this, new LookupTableTreesRowChangeEvent((LookupTableTreesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LookupTableTreesRowDeleting != null)
			{
				this.LookupTableTreesRowDeleting(this, new LookupTableTreesRowChangeEvent((LookupTableTreesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLookupTableTreesRow(LookupTableTreesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableTreesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableDataSet.GetSchemaSerializable();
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

	public class LookupTablesRow : DataRow
	{
		private LookupTablesDataTable tableLookupTables;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_UID
		{
			get
			{
				return (Guid)base[tableLookupTables.LT_UIDColumn];
			}
			set
			{
				base[tableLookupTables.LT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_NAME
		{
			get
			{
				return (string)base[tableLookupTables.LT_NAMEColumn];
			}
			set
			{
				base[tableLookupTables.LT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte LT_SORT_ORDER_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableLookupTables.LT_SORT_ORDER_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_SORT_ORDER_ENUM' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.LT_SORT_ORDER_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_PRIMARY_LCID
		{
			get
			{
				try
				{
					return (int)base[tableLookupTables.LT_PRIMARY_LCIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_PRIMARY_LCID' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.LT_PRIMARY_LCIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool LT_FILL_ALL_LEVELS
		{
			get
			{
				try
				{
					return (bool)base[tableLookupTables.LT_FILL_ALL_LEVELSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_FILL_ALL_LEVELS' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.LT_FILL_ALL_LEVELSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_CHECKOUTBY
		{
			get
			{
				try
				{
					return (Guid)base[tableLookupTables.LT_CHECKOUTBYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_CHECKOUTBY' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.LT_CHECKOUTBYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime LT_CHECKOUTDATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableLookupTables.LT_CHECKOUTDATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_CHECKOUTDATE' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.LT_CHECKOUTDATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableLookupTables.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid APP_ENTITY_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLookupTables.APP_ENTITY_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'APP_ENTITY_UID' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.APP_ENTITY_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTablesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLookupTables = (LookupTablesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_SORT_ORDER_ENUMNull()
		{
			return IsNull(tableLookupTables.LT_SORT_ORDER_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_SORT_ORDER_ENUMNull()
		{
			base[tableLookupTables.LT_SORT_ORDER_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_PRIMARY_LCIDNull()
		{
			return IsNull(tableLookupTables.LT_PRIMARY_LCIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_PRIMARY_LCIDNull()
		{
			base[tableLookupTables.LT_PRIMARY_LCIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_FILL_ALL_LEVELSNull()
		{
			return IsNull(tableLookupTables.LT_FILL_ALL_LEVELSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_FILL_ALL_LEVELSNull()
		{
			base[tableLookupTables.LT_FILL_ALL_LEVELSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_CHECKOUTBYNull()
		{
			return IsNull(tableLookupTables.LT_CHECKOUTBYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_CHECKOUTBYNull()
		{
			base[tableLookupTables.LT_CHECKOUTBYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_CHECKOUTDATENull()
		{
			return IsNull(tableLookupTables.LT_CHECKOUTDATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_CHECKOUTDATENull()
		{
			base[tableLookupTables.LT_CHECKOUTDATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableLookupTables.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableLookupTables.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAPP_ENTITY_UIDNull()
		{
			return IsNull(tableLookupTables.APP_ENTITY_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAPP_ENTITY_UIDNull()
		{
			base[tableLookupTables.APP_ENTITY_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRow[] GetLookupTableMasksRows()
		{
			if (base.Table.ChildRelations["LookupTablesLookupTableMasks"] == null)
			{
				return new LookupTableMasksRow[0];
			}
			return (LookupTableMasksRow[])GetChildRows(base.Table.ChildRelations["LookupTablesLookupTableMasks"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow[] GetLookupTableTreesRows()
		{
			if (base.Table.ChildRelations["LookupTablesLookupTableTrees"] == null)
			{
				return new LookupTableTreesRow[0];
			}
			return (LookupTableTreesRow[])GetChildRows(base.Table.ChildRelations["LookupTablesLookupTableTrees"]);
		}
	}

	public class LookupTableMasksRow : DataRow
	{
		private LookupTableMasksDataTable tableLookupTableMasks;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableMasks.LT_UIDColumn];
			}
			set
			{
				base[tableLookupTableMasks.LT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_MASK_STRUCT_LEVEL
		{
			get
			{
				return (int)base[tableLookupTableMasks.LT_MASK_STRUCT_LEVELColumn];
			}
			set
			{
				base[tableLookupTableMasks.LT_MASK_STRUCT_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte LT_MASK_STRUCT_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableLookupTableMasks.LT_MASK_STRUCT_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_MASK_STRUCT_TYPE_ENUM' in table 'LookupTableMasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMasks.LT_MASK_STRUCT_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_MASK_STRUCT_LENGTH
		{
			get
			{
				try
				{
					return (int)base[tableLookupTableMasks.LT_MASK_STRUCT_LENGTHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_MASK_STRUCT_LENGTH' in table 'LookupTableMasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMasks.LT_MASK_STRUCT_LENGTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_MASK_VALUE_SEPARATOR
		{
			get
			{
				try
				{
					return (string)base[tableLookupTableMasks.LT_MASK_VALUE_SEPARATORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_MASK_VALUE_SEPARATOR' in table 'LookupTableMasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMasks.LT_MASK_VALUE_SEPARATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow LookupTablesRow
		{
			get
			{
				return (LookupTablesRow)GetParentRow(base.Table.ParentRelations["LookupTablesLookupTableMasks"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTablesLookupTableMasks"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableMasksRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLookupTableMasks = (LookupTableMasksDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_MASK_STRUCT_TYPE_ENUMNull()
		{
			return IsNull(tableLookupTableMasks.LT_MASK_STRUCT_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_MASK_STRUCT_TYPE_ENUMNull()
		{
			base[tableLookupTableMasks.LT_MASK_STRUCT_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_MASK_STRUCT_LENGTHNull()
		{
			return IsNull(tableLookupTableMasks.LT_MASK_STRUCT_LENGTHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_MASK_STRUCT_LENGTHNull()
		{
			base[tableLookupTableMasks.LT_MASK_STRUCT_LENGTHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_MASK_VALUE_SEPARATORNull()
		{
			return IsNull(tableLookupTableMasks.LT_MASK_VALUE_SEPARATORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_MASK_VALUE_SEPARATORNull()
		{
			base[tableLookupTableMasks.LT_MASK_VALUE_SEPARATORColumn] = Convert.DBNull;
		}
	}

	public class LookupTableTreesRow : DataRow
	{
		private LookupTableTreesDataTable tableLookupTableTrees;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableTrees.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableLookupTableTrees.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableTrees.LT_UIDColumn];
			}
			set
			{
				base[tableLookupTableTrees.LT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_PARENT_STRUCT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLookupTableTrees.LT_PARENT_STRUCT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_PARENT_STRUCT_UID' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_PARENT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_VALUE_DUR
		{
			get
			{
				try
				{
					return (int)base[tableLookupTableTrees.LT_VALUE_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DUR' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal LT_VALUE_NUM
		{
			get
			{
				try
				{
					return (decimal)base[tableLookupTableTrees.LT_VALUE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_NUM' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte LT_VALUE_DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableLookupTableTrees.LT_VALUE_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DUR_FMT' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime LT_VALUE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableLookupTableTrees.LT_VALUE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DATE' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_TEXT
		{
			get
			{
				try
				{
					return (string)base[tableLookupTableTrees.LT_VALUE_TEXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_TEXT' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_TEXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double LT_VALUE_DEFAULT_WEIGHT
		{
			get
			{
				try
				{
					return (double)base[tableLookupTableTrees.LT_VALUE_DEFAULT_WEIGHTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DEFAULT_WEIGHT' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_DEFAULT_WEIGHTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_VALUE_DEFAULT_BACK_COLOR
		{
			get
			{
				try
				{
					return (int)base[tableLookupTableTrees.LT_VALUE_DEFAULT_BACK_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DEFAULT_BACK_COLOR' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_DEFAULT_BACK_COLORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_VALUE_DEFAULT_FORE_COLOR
		{
			get
			{
				try
				{
					return (int)base[tableLookupTableTrees.LT_VALUE_DEFAULT_FORE_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DEFAULT_FORE_COLOR' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_DEFAULT_FORE_COLORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_PHONETIC
		{
			get
			{
				try
				{
					return (string)base[tableLookupTableTrees.LT_VALUE_PHONETICColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_PHONETIC' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_PHONETICColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_DESC
		{
			get
			{
				try
				{
					return (string)base[tableLookupTableTrees.LT_VALUE_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DESC' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_DESCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal LT_VALUE_SORT_INDEX
		{
			get
			{
				try
				{
					return (decimal)base[tableLookupTableTrees.LT_VALUE_SORT_INDEXColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_SORT_INDEX' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_SORT_INDEXColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_LOCALIZED_COOKIE
		{
			get
			{
				try
				{
					return (string)base[tableLookupTableTrees.LT_VALUE_LOCALIZED_COOKIEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_LOCALIZED_COOKIE' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_LOCALIZED_COOKIEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_STRUCT_COOKIE
		{
			get
			{
				try
				{
					return (string)base[tableLookupTableTrees.LT_STRUCT_COOKIEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_STRUCT_COOKIE' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_STRUCT_COOKIEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_FULL
		{
			get
			{
				try
				{
					return (string)base[tableLookupTableTrees.LT_VALUE_FULLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_FULL' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.LT_VALUE_FULLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid APP_ENTITY_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLookupTableTrees.APP_ENTITY_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'APP_ENTITY_UID' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.APP_ENTITY_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow LookupTablesRow
		{
			get
			{
				return (LookupTablesRow)GetParentRow(base.Table.ParentRelations["LookupTablesLookupTableTrees"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTablesLookupTableTrees"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow LookupTableTreesRowParent
		{
			get
			{
				return (LookupTableTreesRow)GetParentRow(base.Table.ParentRelations["LookupTableTreesLookupTableTrees"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTableTreesLookupTableTrees"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableTreesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLookupTableTrees = (LookupTableTreesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_PARENT_STRUCT_UIDNull()
		{
			return IsNull(tableLookupTableTrees.LT_PARENT_STRUCT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_PARENT_STRUCT_UIDNull()
		{
			base[tableLookupTableTrees.LT_PARENT_STRUCT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DURNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DURNull()
		{
			base[tableLookupTableTrees.LT_VALUE_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_NUMNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_NUMNull()
		{
			base[tableLookupTableTrees.LT_VALUE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DUR_FMTNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DUR_FMTNull()
		{
			base[tableLookupTableTrees.LT_VALUE_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DATENull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DATENull()
		{
			base[tableLookupTableTrees.LT_VALUE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_TEXTNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_TEXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_TEXTNull()
		{
			base[tableLookupTableTrees.LT_VALUE_TEXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DEFAULT_WEIGHTNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_DEFAULT_WEIGHTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DEFAULT_WEIGHTNull()
		{
			base[tableLookupTableTrees.LT_VALUE_DEFAULT_WEIGHTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DEFAULT_BACK_COLORNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_DEFAULT_BACK_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DEFAULT_BACK_COLORNull()
		{
			base[tableLookupTableTrees.LT_VALUE_DEFAULT_BACK_COLORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DEFAULT_FORE_COLORNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_DEFAULT_FORE_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DEFAULT_FORE_COLORNull()
		{
			base[tableLookupTableTrees.LT_VALUE_DEFAULT_FORE_COLORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_PHONETICNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_PHONETICColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_PHONETICNull()
		{
			base[tableLookupTableTrees.LT_VALUE_PHONETICColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DESCNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DESCNull()
		{
			base[tableLookupTableTrees.LT_VALUE_DESCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_SORT_INDEXNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_SORT_INDEXColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_SORT_INDEXNull()
		{
			base[tableLookupTableTrees.LT_VALUE_SORT_INDEXColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_LOCALIZED_COOKIENull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_LOCALIZED_COOKIEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_LOCALIZED_COOKIENull()
		{
			base[tableLookupTableTrees.LT_VALUE_LOCALIZED_COOKIEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_STRUCT_COOKIENull()
		{
			return IsNull(tableLookupTableTrees.LT_STRUCT_COOKIEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_STRUCT_COOKIENull()
		{
			base[tableLookupTableTrees.LT_STRUCT_COOKIEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_FULLNull()
		{
			return IsNull(tableLookupTableTrees.LT_VALUE_FULLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_FULLNull()
		{
			base[tableLookupTableTrees.LT_VALUE_FULLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAPP_ENTITY_UIDNull()
		{
			return IsNull(tableLookupTableTrees.APP_ENTITY_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAPP_ENTITY_UIDNull()
		{
			base[tableLookupTableTrees.APP_ENTITY_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow[] GetLookupTableTreesRows()
		{
			if (base.Table.ChildRelations["LookupTableTreesLookupTableTrees"] == null)
			{
				return new LookupTableTreesRow[0];
			}
			return (LookupTableTreesRow[])GetChildRows(base.Table.ChildRelations["LookupTableTreesLookupTableTrees"]);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LookupTablesRowChangeEvent : EventArgs
	{
		private LookupTablesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRowChangeEvent(LookupTablesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LookupTableMasksRowChangeEvent : EventArgs
	{
		private LookupTableMasksRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRowChangeEvent(LookupTableMasksRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LookupTableTreesRowChangeEvent : EventArgs
	{
		private LookupTableTreesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRowChangeEvent(LookupTableTreesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private LookupTablesDataTable tableLookupTables;

	private LookupTableMasksDataTable tableLookupTableMasks;

	private LookupTableTreesDataTable tableLookupTableTrees;

	private DataRelation relationLookupTablesLookupTableMasks;

	private DataRelation relationLookupTablesLookupTableTrees;

	private DataRelation relationLookupTableTreesLookupTableTrees;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTablesDataTable LookupTables => tableLookupTables;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTableMasksDataTable LookupTableMasks => tableLookupTableMasks;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTableTreesDataTable LookupTableTrees => tableLookupTableTrees;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableTrees, "LT_VALUE_DUR", "LT_VALUE_TEXT", "LT_VALUE_PHONETIC", "LT_VALUE_SORT_INDEX", "LT_VALUE_DEFAULT_BACK_COLOR", "LT_STRUCT_UID", "LT_VALUE_DESC", "LT_VALUE_DATE", "LT_VALUE_FULL", "LT_VALUE_DEFAULT_FORE_COLOR", "APP_ENTITY_UID", "LT_PARENT_STRUCT_UID", "LT_VALUE_NUM", "LT_VALUE_LOCALIZED_COOKIE", "LT_STRUCT_COOKIE", "LT_VALUE_DEFAULT_WEIGHT", "LT_VALUE_DUR_FMT", "LT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableMasks, "LT_MASK_VALUE_SEPARATOR", "LT_MASK_STRUCT_LEVEL", "LT_MASK_STRUCT_LENGTH", "LT_MASK_STRUCT_TYPE_ENUM", "LT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTables, "LT_PRIMARY_LCID", "APP_ENTITY_UID", "LT_SORT_ORDER_ENUM", "LT_FILL_ALL_LEVELS", "LT_CHECKOUTBY", "MOD_DATE", "LT_CHECKOUTDATE", "LT_NAME", "LT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTableDataSet()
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
	protected LookupTableDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["LookupTables"] != null)
			{
				base.Tables.Add(new LookupTablesDataTable(dataSet.Tables["LookupTables"]));
			}
			if (dataSet.Tables["LookupTableMasks"] != null)
			{
				base.Tables.Add(new LookupTableMasksDataTable(dataSet.Tables["LookupTableMasks"]));
			}
			if (dataSet.Tables["LookupTableTrees"] != null)
			{
				base.Tables.Add(new LookupTableTreesDataTable(dataSet.Tables["LookupTableTrees"]));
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
		LookupTableDataSet lookupTableDataSet = (LookupTableDataSet)base.Clone();
		lookupTableDataSet.InitVars();
		lookupTableDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return lookupTableDataSet;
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
			if (dataSet.Tables["LookupTables"] != null)
			{
				base.Tables.Add(new LookupTablesDataTable(dataSet.Tables["LookupTables"]));
			}
			if (dataSet.Tables["LookupTableMasks"] != null)
			{
				base.Tables.Add(new LookupTableMasksDataTable(dataSet.Tables["LookupTableMasks"]));
			}
			if (dataSet.Tables["LookupTableTrees"] != null)
			{
				base.Tables.Add(new LookupTableTreesDataTable(dataSet.Tables["LookupTableTrees"]));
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
		tableLookupTables = (LookupTablesDataTable)base.Tables["LookupTables"];
		if (initTable && tableLookupTables != null)
		{
			tableLookupTables.InitVars();
		}
		tableLookupTableMasks = (LookupTableMasksDataTable)base.Tables["LookupTableMasks"];
		if (initTable && tableLookupTableMasks != null)
		{
			tableLookupTableMasks.InitVars();
		}
		tableLookupTableTrees = (LookupTableTreesDataTable)base.Tables["LookupTableTrees"];
		if (initTable && tableLookupTableTrees != null)
		{
			tableLookupTableTrees.InitVars();
		}
		relationLookupTablesLookupTableMasks = Relations["LookupTablesLookupTableMasks"];
		relationLookupTablesLookupTableTrees = Relations["LookupTablesLookupTableTrees"];
		relationLookupTableTreesLookupTableTrees = Relations["LookupTableTreesLookupTableTrees"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "LookupTableDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/LookupTableDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableLookupTables = new LookupTablesDataTable();
		base.Tables.Add(tableLookupTables);
		tableLookupTableMasks = new LookupTableMasksDataTable();
		base.Tables.Add(tableLookupTableMasks);
		tableLookupTableTrees = new LookupTableTreesDataTable();
		base.Tables.Add(tableLookupTableTrees);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("LookupTablesLookupTableMasks", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableMasks.LT_UIDColumn });
		tableLookupTableMasks.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("LookupTablesLookupTableTrees", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableTrees.LT_UIDColumn });
		tableLookupTableTrees.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("LookupTableTreesLookupTableTrees", new DataColumn[1] { tableLookupTableTrees.LT_STRUCT_UIDColumn }, new DataColumn[1] { tableLookupTableTrees.LT_PARENT_STRUCT_UIDColumn });
		tableLookupTableTrees.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationLookupTablesLookupTableMasks = new DataRelation("LookupTablesLookupTableMasks", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableMasks.LT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLookupTablesLookupTableMasks);
		relationLookupTablesLookupTableTrees = new DataRelation("LookupTablesLookupTableTrees", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableTrees.LT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLookupTablesLookupTableTrees);
		relationLookupTableTreesLookupTableTrees = new DataRelation("LookupTableTreesLookupTableTrees", new DataColumn[1] { tableLookupTableTrees.LT_STRUCT_UIDColumn }, new DataColumn[1] { tableLookupTableTrees.LT_PARENT_STRUCT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLookupTableTreesLookupTableTrees);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTableMasks()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTableTrees()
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
		LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = lookupTableDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = lookupTableDataSet.GetSchemaSerializable();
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
