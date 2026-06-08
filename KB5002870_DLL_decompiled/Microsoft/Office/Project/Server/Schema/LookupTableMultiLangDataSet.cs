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
[XmlRoot("LookupTableMultiLangDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class LookupTableMultiLangDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTablesRowChangeEventHandler(object sender, LookupTablesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTableMaskStructuresRowChangeEventHandler(object sender, LookupTableMaskStructuresRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTableMaskValuesRowChangeEventHandler(object sender, LookupTableMaskValuesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTableStructuresRowChangeEventHandler(object sender, LookupTableStructuresRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTableValuesRowChangeEventHandler(object sender, LookupTableValuesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LookupTableLanguagesRowChangeEventHandler(object sender, LookupTableLanguagesRowChangeEvent e);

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
			base.Constraints.Add(new UniqueConstraint("LookupTableMultiLangDataSetKey1", new DataColumn[1] { columnLT_UID }, isPrimaryKey: true));
			columnLT_UID.AllowDBNull = false;
			columnLT_UID.Unique = true;
			columnLT_NAME.AllowDBNull = false;
			columnLT_PRIMARY_LCID.AllowDBNull = false;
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
			LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableMultiLangDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTablesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableMultiLangDataSet.GetSchemaSerializable();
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
	public class LookupTableMaskStructuresDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLT_UID;

		private DataColumn columnLT_MASK_STRUCT_LEVEL;

		private DataColumn columnLT_MASK_STRUCT_TYPE_ENUM;

		private DataColumn columnLT_MASK_STRUCT_LENGTH;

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

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskStructuresRow this[int index] => (LookupTableMaskStructuresRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMaskStructuresRowChangeEventHandler LookupTableMaskStructuresRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMaskStructuresRowChangeEventHandler LookupTableMaskStructuresRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMaskStructuresRowChangeEventHandler LookupTableMaskStructuresRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMaskStructuresRowChangeEventHandler LookupTableMaskStructuresRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskStructuresDataTable()
		{
			base.TableName = "LookupTableMaskStructures";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableMaskStructuresDataTable(DataTable table)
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
		protected LookupTableMaskStructuresDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLookupTableMaskStructuresRow(LookupTableMaskStructuresRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskStructuresRow AddLookupTableMaskStructuresRow(LookupTablesRow parentLookupTablesRowByLookupTablesLookupTableMaskStructures, int LT_MASK_STRUCT_LEVEL, byte LT_MASK_STRUCT_TYPE_ENUM, int LT_MASK_STRUCT_LENGTH)
		{
			LookupTableMaskStructuresRow lookupTableMaskStructuresRow = (LookupTableMaskStructuresRow)NewRow();
			object[] array = new object[4] { null, LT_MASK_STRUCT_LEVEL, LT_MASK_STRUCT_TYPE_ENUM, LT_MASK_STRUCT_LENGTH };
			if (parentLookupTablesRowByLookupTablesLookupTableMaskStructures != null)
			{
				array[0] = parentLookupTablesRowByLookupTablesLookupTableMaskStructures[0];
			}
			lookupTableMaskStructuresRow.ItemArray = array;
			base.Rows.Add(lookupTableMaskStructuresRow);
			return lookupTableMaskStructuresRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskStructuresRow FindByLT_UIDLT_MASK_STRUCT_LEVEL(Guid LT_UID, int LT_MASK_STRUCT_LEVEL)
		{
			return (LookupTableMaskStructuresRow)base.Rows.Find(new object[2] { LT_UID, LT_MASK_STRUCT_LEVEL });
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
			LookupTableMaskStructuresDataTable lookupTableMaskStructuresDataTable = (LookupTableMaskStructuresDataTable)base.Clone();
			lookupTableMaskStructuresDataTable.InitVars();
			return lookupTableMaskStructuresDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LookupTableMaskStructuresDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_MASK_STRUCT_LEVEL = base.Columns["LT_MASK_STRUCT_LEVEL"];
			columnLT_MASK_STRUCT_TYPE_ENUM = base.Columns["LT_MASK_STRUCT_TYPE_ENUM"];
			columnLT_MASK_STRUCT_LENGTH = base.Columns["LT_MASK_STRUCT_LENGTH"];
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
			base.Constraints.Add(new UniqueConstraint("LookupTableMultiLangDataSetKey2", new DataColumn[2] { columnLT_UID, columnLT_MASK_STRUCT_LEVEL }, isPrimaryKey: true));
			columnLT_UID.AllowDBNull = false;
			columnLT_MASK_STRUCT_LEVEL.AllowDBNull = false;
			columnLT_MASK_STRUCT_LENGTH.DefaultValue = 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskStructuresRow NewLookupTableMaskStructuresRow()
		{
			return (LookupTableMaskStructuresRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LookupTableMaskStructuresRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LookupTableMaskStructuresRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LookupTableMaskStructuresRowChanged != null)
			{
				this.LookupTableMaskStructuresRowChanged(this, new LookupTableMaskStructuresRowChangeEvent((LookupTableMaskStructuresRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LookupTableMaskStructuresRowChanging != null)
			{
				this.LookupTableMaskStructuresRowChanging(this, new LookupTableMaskStructuresRowChangeEvent((LookupTableMaskStructuresRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LookupTableMaskStructuresRowDeleted != null)
			{
				this.LookupTableMaskStructuresRowDeleted(this, new LookupTableMaskStructuresRowChangeEvent((LookupTableMaskStructuresRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LookupTableMaskStructuresRowDeleting != null)
			{
				this.LookupTableMaskStructuresRowDeleting(this, new LookupTableMaskStructuresRowChangeEvent((LookupTableMaskStructuresRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLookupTableMaskStructuresRow(LookupTableMaskStructuresRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableMultiLangDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableMaskStructuresDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableMultiLangDataSet.GetSchemaSerializable();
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
	public class LookupTableMaskValuesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLT_UID;

		private DataColumn columnLT_MASK_VALUE_SEPARATOR;

		private DataColumn columnLT_MASK_STRUCT_LEVEL;

		private DataColumn columnLCID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_UIDColumn => columnLT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_MASK_VALUE_SEPARATORColumn => columnLT_MASK_VALUE_SEPARATOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_MASK_STRUCT_LEVELColumn => columnLT_MASK_STRUCT_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LCIDColumn => columnLCID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskValuesRow this[int index] => (LookupTableMaskValuesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMaskValuesRowChangeEventHandler LookupTableMaskValuesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMaskValuesRowChangeEventHandler LookupTableMaskValuesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMaskValuesRowChangeEventHandler LookupTableMaskValuesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableMaskValuesRowChangeEventHandler LookupTableMaskValuesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskValuesDataTable()
		{
			base.TableName = "LookupTableMaskValues";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableMaskValuesDataTable(DataTable table)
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
		protected LookupTableMaskValuesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLookupTableMaskValuesRow(LookupTableMaskValuesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskValuesRow AddLookupTableMaskValuesRow(Guid LT_UID, string LT_MASK_VALUE_SEPARATOR, int LT_MASK_STRUCT_LEVEL, int LCID)
		{
			LookupTableMaskValuesRow lookupTableMaskValuesRow = (LookupTableMaskValuesRow)NewRow();
			object[] itemArray = new object[4] { LT_UID, LT_MASK_VALUE_SEPARATOR, LT_MASK_STRUCT_LEVEL, LCID };
			lookupTableMaskValuesRow.ItemArray = itemArray;
			base.Rows.Add(lookupTableMaskValuesRow);
			return lookupTableMaskValuesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskValuesRow FindByLT_UIDLT_MASK_STRUCT_LEVELLCID(Guid LT_UID, int LT_MASK_STRUCT_LEVEL, int LCID)
		{
			return (LookupTableMaskValuesRow)base.Rows.Find(new object[3] { LT_UID, LT_MASK_STRUCT_LEVEL, LCID });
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
			LookupTableMaskValuesDataTable lookupTableMaskValuesDataTable = (LookupTableMaskValuesDataTable)base.Clone();
			lookupTableMaskValuesDataTable.InitVars();
			return lookupTableMaskValuesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LookupTableMaskValuesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_MASK_VALUE_SEPARATOR = base.Columns["LT_MASK_VALUE_SEPARATOR"];
			columnLT_MASK_STRUCT_LEVEL = base.Columns["LT_MASK_STRUCT_LEVEL"];
			columnLCID = base.Columns["LCID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnLT_UID = new DataColumn("LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_UID);
			columnLT_MASK_VALUE_SEPARATOR = new DataColumn("LT_MASK_VALUE_SEPARATOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_MASK_VALUE_SEPARATOR);
			columnLT_MASK_STRUCT_LEVEL = new DataColumn("LT_MASK_STRUCT_LEVEL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_MASK_STRUCT_LEVEL);
			columnLCID = new DataColumn("LCID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLCID);
			base.Constraints.Add(new UniqueConstraint("LookupTableMultiLangDataSetKey3", new DataColumn[3] { columnLT_UID, columnLT_MASK_STRUCT_LEVEL, columnLCID }, isPrimaryKey: true));
			columnLT_UID.AllowDBNull = false;
			columnLT_MASK_VALUE_SEPARATOR.DefaultValue = "";
			columnLT_MASK_STRUCT_LEVEL.AllowDBNull = false;
			columnLCID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskValuesRow NewLookupTableMaskValuesRow()
		{
			return (LookupTableMaskValuesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LookupTableMaskValuesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LookupTableMaskValuesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LookupTableMaskValuesRowChanged != null)
			{
				this.LookupTableMaskValuesRowChanged(this, new LookupTableMaskValuesRowChangeEvent((LookupTableMaskValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LookupTableMaskValuesRowChanging != null)
			{
				this.LookupTableMaskValuesRowChanging(this, new LookupTableMaskValuesRowChangeEvent((LookupTableMaskValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LookupTableMaskValuesRowDeleted != null)
			{
				this.LookupTableMaskValuesRowDeleted(this, new LookupTableMaskValuesRowChangeEvent((LookupTableMaskValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LookupTableMaskValuesRowDeleting != null)
			{
				this.LookupTableMaskValuesRowDeleting(this, new LookupTableMaskValuesRowChangeEvent((LookupTableMaskValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLookupTableMaskValuesRow(LookupTableMaskValuesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableMultiLangDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableMaskValuesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableMultiLangDataSet.GetSchemaSerializable();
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
	public class LookupTableStructuresDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnLT_UID;

		private DataColumn columnLT_PARENT_STRUCT_UID;

		private DataColumn columnLT_STRUCT_COOKIE;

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
		public DataColumn LT_STRUCT_COOKIEColumn => columnLT_STRUCT_COOKIE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn APP_ENTITY_UIDColumn => columnAPP_ENTITY_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow this[int index] => (LookupTableStructuresRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableStructuresRowChangeEventHandler LookupTableStructuresRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableStructuresRowChangeEventHandler LookupTableStructuresRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableStructuresRowChangeEventHandler LookupTableStructuresRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableStructuresRowChangeEventHandler LookupTableStructuresRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresDataTable()
		{
			base.TableName = "LookupTableStructures";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableStructuresDataTable(DataTable table)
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
		protected LookupTableStructuresDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLookupTableStructuresRow(LookupTableStructuresRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow AddLookupTableStructuresRow(Guid LT_STRUCT_UID, LookupTablesRow parentLookupTablesRowByLookupTablesLookupTableStructures, LookupTableStructuresRow parentLookupTableStructuresRowByLookupTableStructuresLookupTableStructures, string LT_STRUCT_COOKIE, Guid APP_ENTITY_UID)
		{
			LookupTableStructuresRow lookupTableStructuresRow = (LookupTableStructuresRow)NewRow();
			object[] array = new object[5] { LT_STRUCT_UID, null, null, LT_STRUCT_COOKIE, APP_ENTITY_UID };
			if (parentLookupTablesRowByLookupTablesLookupTableStructures != null)
			{
				array[1] = parentLookupTablesRowByLookupTablesLookupTableStructures[0];
			}
			if (parentLookupTableStructuresRowByLookupTableStructuresLookupTableStructures != null)
			{
				array[2] = parentLookupTableStructuresRowByLookupTableStructuresLookupTableStructures[0];
			}
			lookupTableStructuresRow.ItemArray = array;
			base.Rows.Add(lookupTableStructuresRow);
			return lookupTableStructuresRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow FindByLT_STRUCT_UID(Guid LT_STRUCT_UID)
		{
			return (LookupTableStructuresRow)base.Rows.Find(new object[1] { LT_STRUCT_UID });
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
			LookupTableStructuresDataTable lookupTableStructuresDataTable = (LookupTableStructuresDataTable)base.Clone();
			lookupTableStructuresDataTable.InitVars();
			return lookupTableStructuresDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LookupTableStructuresDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_PARENT_STRUCT_UID = base.Columns["LT_PARENT_STRUCT_UID"];
			columnLT_STRUCT_COOKIE = base.Columns["LT_STRUCT_COOKIE"];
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
			columnLT_STRUCT_COOKIE = new DataColumn("LT_STRUCT_COOKIE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_COOKIE);
			columnAPP_ENTITY_UID = new DataColumn("APP_ENTITY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAPP_ENTITY_UID);
			base.Constraints.Add(new UniqueConstraint("LookupTableMultiLangDataSetKey4", new DataColumn[1] { columnLT_STRUCT_UID }, isPrimaryKey: true));
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.Unique = true;
			columnLT_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow NewLookupTableStructuresRow()
		{
			return (LookupTableStructuresRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LookupTableStructuresRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LookupTableStructuresRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LookupTableStructuresRowChanged != null)
			{
				this.LookupTableStructuresRowChanged(this, new LookupTableStructuresRowChangeEvent((LookupTableStructuresRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LookupTableStructuresRowChanging != null)
			{
				this.LookupTableStructuresRowChanging(this, new LookupTableStructuresRowChangeEvent((LookupTableStructuresRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LookupTableStructuresRowDeleted != null)
			{
				this.LookupTableStructuresRowDeleted(this, new LookupTableStructuresRowChangeEvent((LookupTableStructuresRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LookupTableStructuresRowDeleting != null)
			{
				this.LookupTableStructuresRowDeleting(this, new LookupTableStructuresRowChangeEvent((LookupTableStructuresRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLookupTableStructuresRow(LookupTableStructuresRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableMultiLangDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableStructuresDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableMultiLangDataSet.GetSchemaSerializable();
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
	public class LookupTableValuesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnLCID;

		private DataColumn columnLT_UID;

		private DataColumn columnLT_VALUE_DUR;

		private DataColumn columnLT_VALUE_NUM;

		private DataColumn columnLT_VALUE_DUR_FMT;

		private DataColumn columnLT_VALUE_DATE;

		private DataColumn columnLT_VALUE_TEXT;

		private DataColumn columnLT_VALUE_DEFAULT_WEIGHT;

		private DataColumn columnLT_VALUE_DEFAULT_BACK_COLOR;

		private DataColumn columnLT_VALUE_DEFAULT_FORE_COLOR;

		private DataColumn columnLT_VALUE_PHONETIC;

		private DataColumn columnLT_VALUE_FULL;

		private DataColumn columnLT_VALUE_DESC;

		private DataColumn columnLT_VALUE_SORT_INDEX;

		private DataColumn columnLT_VALUE_LOCALIZED_COOKIE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LCIDColumn => columnLCID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_UIDColumn => columnLT_UID;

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
		public DataColumn LT_VALUE_FULLColumn => columnLT_VALUE_FULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DESCColumn => columnLT_VALUE_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_SORT_INDEXColumn => columnLT_VALUE_SORT_INDEX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_LOCALIZED_COOKIEColumn => columnLT_VALUE_LOCALIZED_COOKIE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableValuesRow this[int index] => (LookupTableValuesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableValuesRowChangeEventHandler LookupTableValuesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableValuesRowChangeEventHandler LookupTableValuesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableValuesRowChangeEventHandler LookupTableValuesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableValuesRowChangeEventHandler LookupTableValuesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableValuesDataTable()
		{
			base.TableName = "LookupTableValues";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableValuesDataTable(DataTable table)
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
		protected LookupTableValuesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLookupTableValuesRow(LookupTableValuesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableValuesRow AddLookupTableValuesRow(LookupTableStructuresRow parentLookupTableStructuresRowByLookupTableStructuresLookupTableValues, int LCID, Guid LT_UID, int LT_VALUE_DUR, decimal LT_VALUE_NUM, byte LT_VALUE_DUR_FMT, DateTime LT_VALUE_DATE, string LT_VALUE_TEXT, double LT_VALUE_DEFAULT_WEIGHT, int LT_VALUE_DEFAULT_BACK_COLOR, int LT_VALUE_DEFAULT_FORE_COLOR, string LT_VALUE_PHONETIC, string LT_VALUE_FULL, string LT_VALUE_DESC, decimal LT_VALUE_SORT_INDEX, string LT_VALUE_LOCALIZED_COOKIE)
		{
			LookupTableValuesRow lookupTableValuesRow = (LookupTableValuesRow)NewRow();
			object[] array = new object[16]
			{
				null, LCID, LT_UID, LT_VALUE_DUR, LT_VALUE_NUM, LT_VALUE_DUR_FMT, LT_VALUE_DATE, LT_VALUE_TEXT, LT_VALUE_DEFAULT_WEIGHT, LT_VALUE_DEFAULT_BACK_COLOR,
				LT_VALUE_DEFAULT_FORE_COLOR, LT_VALUE_PHONETIC, LT_VALUE_FULL, LT_VALUE_DESC, LT_VALUE_SORT_INDEX, LT_VALUE_LOCALIZED_COOKIE
			};
			if (parentLookupTableStructuresRowByLookupTableStructuresLookupTableValues != null)
			{
				array[0] = parentLookupTableStructuresRowByLookupTableStructuresLookupTableValues[0];
			}
			lookupTableValuesRow.ItemArray = array;
			base.Rows.Add(lookupTableValuesRow);
			return lookupTableValuesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableValuesRow FindByLT_STRUCT_UIDLCID(Guid LT_STRUCT_UID, int LCID)
		{
			return (LookupTableValuesRow)base.Rows.Find(new object[2] { LT_STRUCT_UID, LCID });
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
			LookupTableValuesDataTable lookupTableValuesDataTable = (LookupTableValuesDataTable)base.Clone();
			lookupTableValuesDataTable.InitVars();
			return lookupTableValuesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LookupTableValuesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnLCID = base.Columns["LCID"];
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_VALUE_DUR = base.Columns["LT_VALUE_DUR"];
			columnLT_VALUE_NUM = base.Columns["LT_VALUE_NUM"];
			columnLT_VALUE_DUR_FMT = base.Columns["LT_VALUE_DUR_FMT"];
			columnLT_VALUE_DATE = base.Columns["LT_VALUE_DATE"];
			columnLT_VALUE_TEXT = base.Columns["LT_VALUE_TEXT"];
			columnLT_VALUE_DEFAULT_WEIGHT = base.Columns["LT_VALUE_DEFAULT_WEIGHT"];
			columnLT_VALUE_DEFAULT_BACK_COLOR = base.Columns["LT_VALUE_DEFAULT_BACK_COLOR"];
			columnLT_VALUE_DEFAULT_FORE_COLOR = base.Columns["LT_VALUE_DEFAULT_FORE_COLOR"];
			columnLT_VALUE_PHONETIC = base.Columns["LT_VALUE_PHONETIC"];
			columnLT_VALUE_FULL = base.Columns["LT_VALUE_FULL"];
			columnLT_VALUE_DESC = base.Columns["LT_VALUE_DESC"];
			columnLT_VALUE_SORT_INDEX = base.Columns["LT_VALUE_SORT_INDEX"];
			columnLT_VALUE_LOCALIZED_COOKIE = base.Columns["LT_VALUE_LOCALIZED_COOKIE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnLCID = new DataColumn("LCID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLCID);
			columnLT_UID = new DataColumn("LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_UID);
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
			columnLT_VALUE_FULL = new DataColumn("LT_VALUE_FULL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_FULL);
			columnLT_VALUE_DESC = new DataColumn("LT_VALUE_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DESC);
			columnLT_VALUE_SORT_INDEX = new DataColumn("LT_VALUE_SORT_INDEX", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_SORT_INDEX);
			columnLT_VALUE_LOCALIZED_COOKIE = new DataColumn("LT_VALUE_LOCALIZED_COOKIE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_LOCALIZED_COOKIE);
			base.Constraints.Add(new UniqueConstraint("LookupTableMultiLangDataSetKey5", new DataColumn[2] { columnLT_STRUCT_UID, columnLCID }, isPrimaryKey: true));
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLCID.AllowDBNull = false;
			columnLT_VALUE_FULL.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableValuesRow NewLookupTableValuesRow()
		{
			return (LookupTableValuesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LookupTableValuesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LookupTableValuesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LookupTableValuesRowChanged != null)
			{
				this.LookupTableValuesRowChanged(this, new LookupTableValuesRowChangeEvent((LookupTableValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LookupTableValuesRowChanging != null)
			{
				this.LookupTableValuesRowChanging(this, new LookupTableValuesRowChangeEvent((LookupTableValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LookupTableValuesRowDeleted != null)
			{
				this.LookupTableValuesRowDeleted(this, new LookupTableValuesRowChangeEvent((LookupTableValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LookupTableValuesRowDeleting != null)
			{
				this.LookupTableValuesRowDeleting(this, new LookupTableValuesRowChangeEvent((LookupTableValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLookupTableValuesRow(LookupTableValuesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableMultiLangDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableValuesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableMultiLangDataSet.GetSchemaSerializable();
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
	public class LookupTableLanguagesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLT_UID;

		private DataColumn columnLCID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_UIDColumn => columnLT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LCIDColumn => columnLCID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableLanguagesRow this[int index] => (LookupTableLanguagesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableLanguagesRowChangeEventHandler LookupTableLanguagesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableLanguagesRowChangeEventHandler LookupTableLanguagesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableLanguagesRowChangeEventHandler LookupTableLanguagesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LookupTableLanguagesRowChangeEventHandler LookupTableLanguagesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableLanguagesDataTable()
		{
			base.TableName = "LookupTableLanguages";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableLanguagesDataTable(DataTable table)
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
		protected LookupTableLanguagesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLookupTableLanguagesRow(LookupTableLanguagesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableLanguagesRow AddLookupTableLanguagesRow(LookupTablesRow parentLookupTablesRowByLookupTablesLookupTableLanguages, int LCID)
		{
			LookupTableLanguagesRow lookupTableLanguagesRow = (LookupTableLanguagesRow)NewRow();
			object[] array = new object[2] { null, LCID };
			if (parentLookupTablesRowByLookupTablesLookupTableLanguages != null)
			{
				array[0] = parentLookupTablesRowByLookupTablesLookupTableLanguages[0];
			}
			lookupTableLanguagesRow.ItemArray = array;
			base.Rows.Add(lookupTableLanguagesRow);
			return lookupTableLanguagesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableLanguagesRow FindByLT_UIDLCID(Guid LT_UID, int LCID)
		{
			return (LookupTableLanguagesRow)base.Rows.Find(new object[2] { LT_UID, LCID });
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
			LookupTableLanguagesDataTable lookupTableLanguagesDataTable = (LookupTableLanguagesDataTable)base.Clone();
			lookupTableLanguagesDataTable.InitVars();
			return lookupTableLanguagesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LookupTableLanguagesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLT_UID = base.Columns["LT_UID"];
			columnLCID = base.Columns["LCID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnLT_UID = new DataColumn("LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_UID);
			columnLCID = new DataColumn("LCID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLCID);
			base.Constraints.Add(new UniqueConstraint("LookupTableMultiLangDataSetKey6", new DataColumn[2] { columnLT_UID, columnLCID }, isPrimaryKey: true));
			columnLT_UID.AllowDBNull = false;
			columnLCID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableLanguagesRow NewLookupTableLanguagesRow()
		{
			return (LookupTableLanguagesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LookupTableLanguagesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LookupTableLanguagesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LookupTableLanguagesRowChanged != null)
			{
				this.LookupTableLanguagesRowChanged(this, new LookupTableLanguagesRowChangeEvent((LookupTableLanguagesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LookupTableLanguagesRowChanging != null)
			{
				this.LookupTableLanguagesRowChanging(this, new LookupTableLanguagesRowChangeEvent((LookupTableLanguagesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LookupTableLanguagesRowDeleted != null)
			{
				this.LookupTableLanguagesRowDeleted(this, new LookupTableLanguagesRowChangeEvent((LookupTableLanguagesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LookupTableLanguagesRowDeleting != null)
			{
				this.LookupTableLanguagesRowDeleting(this, new LookupTableLanguagesRowChangeEvent((LookupTableLanguagesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLookupTableLanguagesRow(LookupTableLanguagesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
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
			xmlSchemaAttribute.FixedValue = lookupTableMultiLangDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableLanguagesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = lookupTableMultiLangDataSet.GetSchemaSerializable();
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
				return (int)base[tableLookupTables.LT_PRIMARY_LCIDColumn];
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
		public LookupTableMaskStructuresRow[] GetLookupTableMaskStructuresRows()
		{
			if (base.Table.ChildRelations["LookupTablesLookupTableMaskStructures"] == null)
			{
				return new LookupTableMaskStructuresRow[0];
			}
			return (LookupTableMaskStructuresRow[])GetChildRows(base.Table.ChildRelations["LookupTablesLookupTableMaskStructures"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow[] GetLookupTableStructuresRows()
		{
			if (base.Table.ChildRelations["LookupTablesLookupTableStructures"] == null)
			{
				return new LookupTableStructuresRow[0];
			}
			return (LookupTableStructuresRow[])GetChildRows(base.Table.ChildRelations["LookupTablesLookupTableStructures"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableLanguagesRow[] GetLookupTableLanguagesRows()
		{
			if (base.Table.ChildRelations["LookupTablesLookupTableLanguages"] == null)
			{
				return new LookupTableLanguagesRow[0];
			}
			return (LookupTableLanguagesRow[])GetChildRows(base.Table.ChildRelations["LookupTablesLookupTableLanguages"]);
		}
	}

	public class LookupTableMaskStructuresRow : DataRow
	{
		private LookupTableMaskStructuresDataTable tableLookupTableMaskStructures;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableMaskStructures.LT_UIDColumn];
			}
			set
			{
				base[tableLookupTableMaskStructures.LT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_MASK_STRUCT_LEVEL
		{
			get
			{
				return (int)base[tableLookupTableMaskStructures.LT_MASK_STRUCT_LEVELColumn];
			}
			set
			{
				base[tableLookupTableMaskStructures.LT_MASK_STRUCT_LEVELColumn] = value;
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
					return (byte)base[tableLookupTableMaskStructures.LT_MASK_STRUCT_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_MASK_STRUCT_TYPE_ENUM' in table 'LookupTableMaskStructures' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMaskStructures.LT_MASK_STRUCT_TYPE_ENUMColumn] = value;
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
					return (int)base[tableLookupTableMaskStructures.LT_MASK_STRUCT_LENGTHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_MASK_STRUCT_LENGTH' in table 'LookupTableMaskStructures' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMaskStructures.LT_MASK_STRUCT_LENGTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow LookupTablesRow
		{
			get
			{
				return (LookupTablesRow)GetParentRow(base.Table.ParentRelations["LookupTablesLookupTableMaskStructures"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTablesLookupTableMaskStructures"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableMaskStructuresRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLookupTableMaskStructures = (LookupTableMaskStructuresDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_MASK_STRUCT_TYPE_ENUMNull()
		{
			return IsNull(tableLookupTableMaskStructures.LT_MASK_STRUCT_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_MASK_STRUCT_TYPE_ENUMNull()
		{
			base[tableLookupTableMaskStructures.LT_MASK_STRUCT_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_MASK_STRUCT_LENGTHNull()
		{
			return IsNull(tableLookupTableMaskStructures.LT_MASK_STRUCT_LENGTHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_MASK_STRUCT_LENGTHNull()
		{
			base[tableLookupTableMaskStructures.LT_MASK_STRUCT_LENGTHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskValuesRow[] GetLookupTableMaskValuesRows()
		{
			if (base.Table.ChildRelations["LookupTableMaskStructuresLookupTableMaskValues"] == null)
			{
				return new LookupTableMaskValuesRow[0];
			}
			return (LookupTableMaskValuesRow[])GetChildRows(base.Table.ChildRelations["LookupTableMaskStructuresLookupTableMaskValues"]);
		}
	}

	public class LookupTableMaskValuesRow : DataRow
	{
		private LookupTableMaskValuesDataTable tableLookupTableMaskValues;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableMaskValues.LT_UIDColumn];
			}
			set
			{
				base[tableLookupTableMaskValues.LT_UIDColumn] = value;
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
					return (string)base[tableLookupTableMaskValues.LT_MASK_VALUE_SEPARATORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_MASK_VALUE_SEPARATOR' in table 'LookupTableMaskValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMaskValues.LT_MASK_VALUE_SEPARATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_MASK_STRUCT_LEVEL
		{
			get
			{
				return (int)base[tableLookupTableMaskValues.LT_MASK_STRUCT_LEVELColumn];
			}
			set
			{
				base[tableLookupTableMaskValues.LT_MASK_STRUCT_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LCID
		{
			get
			{
				return (int)base[tableLookupTableMaskValues.LCIDColumn];
			}
			set
			{
				base[tableLookupTableMaskValues.LCIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskStructuresRow LookupTableMaskStructuresRowParent
		{
			get
			{
				return (LookupTableMaskStructuresRow)GetParentRow(base.Table.ParentRelations["LookupTableMaskStructuresLookupTableMaskValues"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTableMaskStructuresLookupTableMaskValues"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableMaskValuesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLookupTableMaskValues = (LookupTableMaskValuesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_MASK_VALUE_SEPARATORNull()
		{
			return IsNull(tableLookupTableMaskValues.LT_MASK_VALUE_SEPARATORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_MASK_VALUE_SEPARATORNull()
		{
			base[tableLookupTableMaskValues.LT_MASK_VALUE_SEPARATORColumn] = Convert.DBNull;
		}
	}

	public class LookupTableStructuresRow : DataRow
	{
		private LookupTableStructuresDataTable tableLookupTableStructures;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableStructures.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableLookupTableStructures.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableStructures.LT_UIDColumn];
			}
			set
			{
				base[tableLookupTableStructures.LT_UIDColumn] = value;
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
					return (Guid)base[tableLookupTableStructures.LT_PARENT_STRUCT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_PARENT_STRUCT_UID' in table 'LookupTableStructures' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableStructures.LT_PARENT_STRUCT_UIDColumn] = value;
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
					return (string)base[tableLookupTableStructures.LT_STRUCT_COOKIEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_STRUCT_COOKIE' in table 'LookupTableStructures' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableStructures.LT_STRUCT_COOKIEColumn] = value;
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
					return (Guid)base[tableLookupTableStructures.APP_ENTITY_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'APP_ENTITY_UID' in table 'LookupTableStructures' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableStructures.APP_ENTITY_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow LookupTablesRow
		{
			get
			{
				return (LookupTablesRow)GetParentRow(base.Table.ParentRelations["LookupTablesLookupTableStructures"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTablesLookupTableStructures"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow LookupTableStructuresRowParent
		{
			get
			{
				return (LookupTableStructuresRow)GetParentRow(base.Table.ParentRelations["LookupTableStructuresLookupTableStructures"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTableStructuresLookupTableStructures"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableStructuresRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLookupTableStructures = (LookupTableStructuresDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_PARENT_STRUCT_UIDNull()
		{
			return IsNull(tableLookupTableStructures.LT_PARENT_STRUCT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_PARENT_STRUCT_UIDNull()
		{
			base[tableLookupTableStructures.LT_PARENT_STRUCT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_STRUCT_COOKIENull()
		{
			return IsNull(tableLookupTableStructures.LT_STRUCT_COOKIEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_STRUCT_COOKIENull()
		{
			base[tableLookupTableStructures.LT_STRUCT_COOKIEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAPP_ENTITY_UIDNull()
		{
			return IsNull(tableLookupTableStructures.APP_ENTITY_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAPP_ENTITY_UIDNull()
		{
			base[tableLookupTableStructures.APP_ENTITY_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableValuesRow[] GetLookupTableValuesRows()
		{
			if (base.Table.ChildRelations["LookupTableStructuresLookupTableValues"] == null)
			{
				return new LookupTableValuesRow[0];
			}
			return (LookupTableValuesRow[])GetChildRows(base.Table.ChildRelations["LookupTableStructuresLookupTableValues"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow[] GetLookupTableStructuresRows()
		{
			if (base.Table.ChildRelations["LookupTableStructuresLookupTableStructures"] == null)
			{
				return new LookupTableStructuresRow[0];
			}
			return (LookupTableStructuresRow[])GetChildRows(base.Table.ChildRelations["LookupTableStructuresLookupTableStructures"]);
		}
	}

	public class LookupTableValuesRow : DataRow
	{
		private LookupTableValuesDataTable tableLookupTableValues;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableValues.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableLookupTableValues.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LCID
		{
			get
			{
				return (int)base[tableLookupTableValues.LCIDColumn];
			}
			set
			{
				base[tableLookupTableValues.LCIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLookupTableValues.LT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_UID' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_UIDColumn] = value;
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
					return (int)base[tableLookupTableValues.LT_VALUE_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DUR' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_DURColumn] = value;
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
					return (decimal)base[tableLookupTableValues.LT_VALUE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_NUM' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_NUMColumn] = value;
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
					return (byte)base[tableLookupTableValues.LT_VALUE_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DUR_FMT' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_DUR_FMTColumn] = value;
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
					return (DateTime)base[tableLookupTableValues.LT_VALUE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DATE' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_DATEColumn] = value;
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
					return (string)base[tableLookupTableValues.LT_VALUE_TEXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_TEXT' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_TEXTColumn] = value;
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
					return (double)base[tableLookupTableValues.LT_VALUE_DEFAULT_WEIGHTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DEFAULT_WEIGHT' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_DEFAULT_WEIGHTColumn] = value;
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
					return (int)base[tableLookupTableValues.LT_VALUE_DEFAULT_BACK_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DEFAULT_BACK_COLOR' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_DEFAULT_BACK_COLORColumn] = value;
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
					return (int)base[tableLookupTableValues.LT_VALUE_DEFAULT_FORE_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DEFAULT_FORE_COLOR' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_DEFAULT_FORE_COLORColumn] = value;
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
					return (string)base[tableLookupTableValues.LT_VALUE_PHONETICColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_PHONETIC' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_PHONETICColumn] = value;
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
					return (string)base[tableLookupTableValues.LT_VALUE_FULLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_FULL' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_FULLColumn] = value;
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
					return (string)base[tableLookupTableValues.LT_VALUE_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DESC' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_DESCColumn] = value;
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
					return (decimal)base[tableLookupTableValues.LT_VALUE_SORT_INDEXColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_SORT_INDEX' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_SORT_INDEXColumn] = value;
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
					return (string)base[tableLookupTableValues.LT_VALUE_LOCALIZED_COOKIEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_LOCALIZED_COOKIE' in table 'LookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableValues.LT_VALUE_LOCALIZED_COOKIEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow LookupTableStructuresRow
		{
			get
			{
				return (LookupTableStructuresRow)GetParentRow(base.Table.ParentRelations["LookupTableStructuresLookupTableValues"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTableStructuresLookupTableValues"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableValuesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLookupTableValues = (LookupTableValuesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_UIDNull()
		{
			return IsNull(tableLookupTableValues.LT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_UIDNull()
		{
			base[tableLookupTableValues.LT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DURNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DURNull()
		{
			base[tableLookupTableValues.LT_VALUE_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_NUMNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_NUMNull()
		{
			base[tableLookupTableValues.LT_VALUE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DUR_FMTNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DUR_FMTNull()
		{
			base[tableLookupTableValues.LT_VALUE_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DATENull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DATENull()
		{
			base[tableLookupTableValues.LT_VALUE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_TEXTNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_TEXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_TEXTNull()
		{
			base[tableLookupTableValues.LT_VALUE_TEXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DEFAULT_WEIGHTNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_DEFAULT_WEIGHTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DEFAULT_WEIGHTNull()
		{
			base[tableLookupTableValues.LT_VALUE_DEFAULT_WEIGHTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DEFAULT_BACK_COLORNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_DEFAULT_BACK_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DEFAULT_BACK_COLORNull()
		{
			base[tableLookupTableValues.LT_VALUE_DEFAULT_BACK_COLORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DEFAULT_FORE_COLORNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_DEFAULT_FORE_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DEFAULT_FORE_COLORNull()
		{
			base[tableLookupTableValues.LT_VALUE_DEFAULT_FORE_COLORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_PHONETICNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_PHONETICColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_PHONETICNull()
		{
			base[tableLookupTableValues.LT_VALUE_PHONETICColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_FULLNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_FULLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_FULLNull()
		{
			base[tableLookupTableValues.LT_VALUE_FULLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DESCNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DESCNull()
		{
			base[tableLookupTableValues.LT_VALUE_DESCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_SORT_INDEXNull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_SORT_INDEXColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_SORT_INDEXNull()
		{
			base[tableLookupTableValues.LT_VALUE_SORT_INDEXColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_LOCALIZED_COOKIENull()
		{
			return IsNull(tableLookupTableValues.LT_VALUE_LOCALIZED_COOKIEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_LOCALIZED_COOKIENull()
		{
			base[tableLookupTableValues.LT_VALUE_LOCALIZED_COOKIEColumn] = Convert.DBNull;
		}
	}

	public class LookupTableLanguagesRow : DataRow
	{
		private LookupTableLanguagesDataTable tableLookupTableLanguages;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_UID
		{
			get
			{
				return (Guid)base[tableLookupTableLanguages.LT_UIDColumn];
			}
			set
			{
				base[tableLookupTableLanguages.LT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LCID
		{
			get
			{
				return (int)base[tableLookupTableLanguages.LCIDColumn];
			}
			set
			{
				base[tableLookupTableLanguages.LCIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow LookupTablesRow
		{
			get
			{
				return (LookupTablesRow)GetParentRow(base.Table.ParentRelations["LookupTablesLookupTableLanguages"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LookupTablesLookupTableLanguages"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LookupTableLanguagesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLookupTableLanguages = (LookupTableLanguagesDataTable)base.Table;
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
	public class LookupTableMaskStructuresRowChangeEvent : EventArgs
	{
		private LookupTableMaskStructuresRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskStructuresRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskStructuresRowChangeEvent(LookupTableMaskStructuresRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LookupTableMaskValuesRowChangeEvent : EventArgs
	{
		private LookupTableMaskValuesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskValuesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMaskValuesRowChangeEvent(LookupTableMaskValuesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LookupTableStructuresRowChangeEvent : EventArgs
	{
		private LookupTableStructuresRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableStructuresRowChangeEvent(LookupTableStructuresRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LookupTableValuesRowChangeEvent : EventArgs
	{
		private LookupTableValuesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableValuesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableValuesRowChangeEvent(LookupTableValuesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LookupTableLanguagesRowChangeEvent : EventArgs
	{
		private LookupTableLanguagesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableLanguagesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableLanguagesRowChangeEvent(LookupTableLanguagesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private LookupTablesDataTable tableLookupTables;

	private LookupTableMaskStructuresDataTable tableLookupTableMaskStructures;

	private LookupTableMaskValuesDataTable tableLookupTableMaskValues;

	private LookupTableStructuresDataTable tableLookupTableStructures;

	private LookupTableValuesDataTable tableLookupTableValues;

	private LookupTableLanguagesDataTable tableLookupTableLanguages;

	private DataRelation relationLookupTablesLookupTableMaskStructures;

	private DataRelation relationLookupTableMaskStructuresLookupTableMaskValues;

	private DataRelation relationLookupTablesLookupTableStructures;

	private DataRelation relationLookupTableStructuresLookupTableStructures;

	private DataRelation relationLookupTableStructuresLookupTableValues;

	private DataRelation relationLookupTablesLookupTableLanguages;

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
	public LookupTableMaskStructuresDataTable LookupTableMaskStructures => tableLookupTableMaskStructures;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTableMaskValuesDataTable LookupTableMaskValues => tableLookupTableMaskValues;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTableStructuresDataTable LookupTableStructures => tableLookupTableStructures;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTableValuesDataTable LookupTableValues => tableLookupTableValues;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTableLanguagesDataTable LookupTableLanguages => tableLookupTableLanguages;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableValues, "LCID", "LT_VALUE_DUR", "LT_VALUE_TEXT", "LT_VALUE_PHONETIC", "LT_VALUE_SORT_INDEX", "LT_VALUE_DEFAULT_BACK_COLOR", "LT_STRUCT_UID", "LT_VALUE_DESC", "LT_VALUE_DATE", "LT_VALUE_FULL", "LT_VALUE_DEFAULT_FORE_COLOR", "LT_VALUE_NUM", "LT_VALUE_LOCALIZED_COOKIE", "LT_VALUE_DEFAULT_WEIGHT", "LT_VALUE_DUR_FMT", "LT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableMaskValues, "LT_MASK_VALUE_SEPARATOR", "LT_MASK_STRUCT_LEVEL", "LCID", "LT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTables, "LT_PRIMARY_LCID", "APP_ENTITY_UID", "LT_SORT_ORDER_ENUM", "LT_FILL_ALL_LEVELS", "LT_CHECKOUTBY", "MOD_DATE", "LT_CHECKOUTDATE", "LT_NAME", "LT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableMaskStructures, "LT_MASK_STRUCT_LEVEL", "LT_MASK_STRUCT_LENGTH", "LT_MASK_STRUCT_TYPE_ENUM", "LT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableStructures, "LT_STRUCT_COOKIE", "APP_ENTITY_UID", "LT_STRUCT_UID", "LT_PARENT_STRUCT_UID", "LT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableLanguages, "LCID", "LT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LookupTableMultiLangDataSet()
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
	protected LookupTableMultiLangDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["LookupTableMaskStructures"] != null)
			{
				base.Tables.Add(new LookupTableMaskStructuresDataTable(dataSet.Tables["LookupTableMaskStructures"]));
			}
			if (dataSet.Tables["LookupTableMaskValues"] != null)
			{
				base.Tables.Add(new LookupTableMaskValuesDataTable(dataSet.Tables["LookupTableMaskValues"]));
			}
			if (dataSet.Tables["LookupTableStructures"] != null)
			{
				base.Tables.Add(new LookupTableStructuresDataTable(dataSet.Tables["LookupTableStructures"]));
			}
			if (dataSet.Tables["LookupTableValues"] != null)
			{
				base.Tables.Add(new LookupTableValuesDataTable(dataSet.Tables["LookupTableValues"]));
			}
			if (dataSet.Tables["LookupTableLanguages"] != null)
			{
				base.Tables.Add(new LookupTableLanguagesDataTable(dataSet.Tables["LookupTableLanguages"]));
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
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = (LookupTableMultiLangDataSet)base.Clone();
		lookupTableMultiLangDataSet.InitVars();
		lookupTableMultiLangDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return lookupTableMultiLangDataSet;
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
			if (dataSet.Tables["LookupTableMaskStructures"] != null)
			{
				base.Tables.Add(new LookupTableMaskStructuresDataTable(dataSet.Tables["LookupTableMaskStructures"]));
			}
			if (dataSet.Tables["LookupTableMaskValues"] != null)
			{
				base.Tables.Add(new LookupTableMaskValuesDataTable(dataSet.Tables["LookupTableMaskValues"]));
			}
			if (dataSet.Tables["LookupTableStructures"] != null)
			{
				base.Tables.Add(new LookupTableStructuresDataTable(dataSet.Tables["LookupTableStructures"]));
			}
			if (dataSet.Tables["LookupTableValues"] != null)
			{
				base.Tables.Add(new LookupTableValuesDataTable(dataSet.Tables["LookupTableValues"]));
			}
			if (dataSet.Tables["LookupTableLanguages"] != null)
			{
				base.Tables.Add(new LookupTableLanguagesDataTable(dataSet.Tables["LookupTableLanguages"]));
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
		tableLookupTableMaskStructures = (LookupTableMaskStructuresDataTable)base.Tables["LookupTableMaskStructures"];
		if (initTable && tableLookupTableMaskStructures != null)
		{
			tableLookupTableMaskStructures.InitVars();
		}
		tableLookupTableMaskValues = (LookupTableMaskValuesDataTable)base.Tables["LookupTableMaskValues"];
		if (initTable && tableLookupTableMaskValues != null)
		{
			tableLookupTableMaskValues.InitVars();
		}
		tableLookupTableStructures = (LookupTableStructuresDataTable)base.Tables["LookupTableStructures"];
		if (initTable && tableLookupTableStructures != null)
		{
			tableLookupTableStructures.InitVars();
		}
		tableLookupTableValues = (LookupTableValuesDataTable)base.Tables["LookupTableValues"];
		if (initTable && tableLookupTableValues != null)
		{
			tableLookupTableValues.InitVars();
		}
		tableLookupTableLanguages = (LookupTableLanguagesDataTable)base.Tables["LookupTableLanguages"];
		if (initTable && tableLookupTableLanguages != null)
		{
			tableLookupTableLanguages.InitVars();
		}
		relationLookupTablesLookupTableMaskStructures = Relations["LookupTablesLookupTableMaskStructures"];
		relationLookupTableMaskStructuresLookupTableMaskValues = Relations["LookupTableMaskStructuresLookupTableMaskValues"];
		relationLookupTablesLookupTableStructures = Relations["LookupTablesLookupTableStructures"];
		relationLookupTableStructuresLookupTableStructures = Relations["LookupTableStructuresLookupTableStructures"];
		relationLookupTableStructuresLookupTableValues = Relations["LookupTableStructuresLookupTableValues"];
		relationLookupTablesLookupTableLanguages = Relations["LookupTablesLookupTableLanguages"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "LookupTableMultiLangDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/LookupTableMultiLangDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableLookupTables = new LookupTablesDataTable();
		base.Tables.Add(tableLookupTables);
		tableLookupTableMaskStructures = new LookupTableMaskStructuresDataTable();
		base.Tables.Add(tableLookupTableMaskStructures);
		tableLookupTableMaskValues = new LookupTableMaskValuesDataTable();
		base.Tables.Add(tableLookupTableMaskValues);
		tableLookupTableStructures = new LookupTableStructuresDataTable();
		base.Tables.Add(tableLookupTableStructures);
		tableLookupTableValues = new LookupTableValuesDataTable();
		base.Tables.Add(tableLookupTableValues);
		tableLookupTableLanguages = new LookupTableLanguagesDataTable();
		base.Tables.Add(tableLookupTableLanguages);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("LookupTablesLookupTableMaskStructures", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableMaskStructures.LT_UIDColumn });
		tableLookupTableMaskStructures.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("LookupTableMaskStructuresLookupTableMaskValues", new DataColumn[2] { tableLookupTableMaskStructures.LT_UIDColumn, tableLookupTableMaskStructures.LT_MASK_STRUCT_LEVELColumn }, new DataColumn[2] { tableLookupTableMaskValues.LT_UIDColumn, tableLookupTableMaskValues.LT_MASK_STRUCT_LEVELColumn });
		tableLookupTableMaskValues.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("LookupTablesLookupTableStructures", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableStructures.LT_UIDColumn });
		tableLookupTableStructures.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("LookupTableStructuresLookupTableStructures", new DataColumn[1] { tableLookupTableStructures.LT_STRUCT_UIDColumn }, new DataColumn[1] { tableLookupTableStructures.LT_PARENT_STRUCT_UIDColumn });
		tableLookupTableStructures.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("LookupTableStructuresLookupTableValues", new DataColumn[1] { tableLookupTableStructures.LT_STRUCT_UIDColumn }, new DataColumn[1] { tableLookupTableValues.LT_STRUCT_UIDColumn });
		tableLookupTableValues.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("LookupTablesLookupTableLanguages", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableLanguages.LT_UIDColumn });
		tableLookupTableLanguages.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationLookupTablesLookupTableMaskStructures = new DataRelation("LookupTablesLookupTableMaskStructures", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableMaskStructures.LT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLookupTablesLookupTableMaskStructures);
		relationLookupTableMaskStructuresLookupTableMaskValues = new DataRelation("LookupTableMaskStructuresLookupTableMaskValues", new DataColumn[2] { tableLookupTableMaskStructures.LT_UIDColumn, tableLookupTableMaskStructures.LT_MASK_STRUCT_LEVELColumn }, new DataColumn[2] { tableLookupTableMaskValues.LT_UIDColumn, tableLookupTableMaskValues.LT_MASK_STRUCT_LEVELColumn }, createConstraints: false);
		Relations.Add(relationLookupTableMaskStructuresLookupTableMaskValues);
		relationLookupTablesLookupTableStructures = new DataRelation("LookupTablesLookupTableStructures", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableStructures.LT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLookupTablesLookupTableStructures);
		relationLookupTableStructuresLookupTableStructures = new DataRelation("LookupTableStructuresLookupTableStructures", new DataColumn[1] { tableLookupTableStructures.LT_STRUCT_UIDColumn }, new DataColumn[1] { tableLookupTableStructures.LT_PARENT_STRUCT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLookupTableStructuresLookupTableStructures);
		relationLookupTableStructuresLookupTableValues = new DataRelation("LookupTableStructuresLookupTableValues", new DataColumn[1] { tableLookupTableStructures.LT_STRUCT_UIDColumn }, new DataColumn[1] { tableLookupTableValues.LT_STRUCT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLookupTableStructuresLookupTableValues);
		relationLookupTablesLookupTableLanguages = new DataRelation("LookupTablesLookupTableLanguages", new DataColumn[1] { tableLookupTables.LT_UIDColumn }, new DataColumn[1] { tableLookupTableLanguages.LT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLookupTablesLookupTableLanguages);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTableMaskStructures()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTableMaskValues()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTableStructures()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTableValues()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLookupTableLanguages()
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
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = lookupTableMultiLangDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = lookupTableMultiLangDataSet.GetSchemaSerializable();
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
