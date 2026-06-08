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
[XmlRoot("LocalLookupTableDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class LocalLookupTableDataSet : DataSet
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
		private DataColumn columnPROJ_UID;

		private DataColumn columnLT_UID;

		private DataColumn columnLT_SORT_ORDER_ENUM;

		private DataColumn columnLT_PRIMARY_LCID;

		private DataColumn columnLT_FILL_ALL_LEVELS;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_REV_COUNTER;

		private DataColumn columnMOD_REV_COUNTER;

		private DataColumn columnLT_ONLY_ALLOW_CODES_IN_TABLE;

		private DataColumn columnLT_ONLY_ALLOW_LEAF_NODES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_UIDColumn => columnLT_UID;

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
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_REV_COUNTERColumn => columnCREATED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_REV_COUNTERColumn => columnMOD_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_ONLY_ALLOW_CODES_IN_TABLEColumn => columnLT_ONLY_ALLOW_CODES_IN_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_ONLY_ALLOW_LEAF_NODESColumn => columnLT_ONLY_ALLOW_LEAF_NODES;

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
		public LookupTablesRow AddLookupTablesRow(Guid PROJ_UID, Guid LT_UID, byte LT_SORT_ORDER_ENUM, int LT_PRIMARY_LCID, bool LT_FILL_ALL_LEVELS, DateTime CREATED_DATE, DateTime MOD_DATE, int CREATED_REV_COUNTER, int MOD_REV_COUNTER, bool LT_ONLY_ALLOW_CODES_IN_TABLE, bool LT_ONLY_ALLOW_LEAF_NODES)
		{
			LookupTablesRow lookupTablesRow = (LookupTablesRow)NewRow();
			object[] itemArray = new object[11]
			{
				PROJ_UID, LT_UID, LT_SORT_ORDER_ENUM, LT_PRIMARY_LCID, LT_FILL_ALL_LEVELS, CREATED_DATE, MOD_DATE, CREATED_REV_COUNTER, MOD_REV_COUNTER, LT_ONLY_ALLOW_CODES_IN_TABLE,
				LT_ONLY_ALLOW_LEAF_NODES
			};
			lookupTablesRow.ItemArray = itemArray;
			base.Rows.Add(lookupTablesRow);
			return lookupTablesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow FindByPROJ_UIDLT_UID(Guid PROJ_UID, Guid LT_UID)
		{
			return (LookupTablesRow)base.Rows.Find(new object[2] { PROJ_UID, LT_UID });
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
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_SORT_ORDER_ENUM = base.Columns["LT_SORT_ORDER_ENUM"];
			columnLT_PRIMARY_LCID = base.Columns["LT_PRIMARY_LCID"];
			columnLT_FILL_ALL_LEVELS = base.Columns["LT_FILL_ALL_LEVELS"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_REV_COUNTER = base.Columns["CREATED_REV_COUNTER"];
			columnMOD_REV_COUNTER = base.Columns["MOD_REV_COUNTER"];
			columnLT_ONLY_ALLOW_CODES_IN_TABLE = base.Columns["LT_ONLY_ALLOW_CODES_IN_TABLE"];
			columnLT_ONLY_ALLOW_LEAF_NODES = base.Columns["LT_ONLY_ALLOW_LEAF_NODES"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnLT_UID = new DataColumn("LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_UID);
			columnLT_SORT_ORDER_ENUM = new DataColumn("LT_SORT_ORDER_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnLT_SORT_ORDER_ENUM);
			columnLT_PRIMARY_LCID = new DataColumn("LT_PRIMARY_LCID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_PRIMARY_LCID);
			columnLT_FILL_ALL_LEVELS = new DataColumn("LT_FILL_ALL_LEVELS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnLT_FILL_ALL_LEVELS);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_REV_COUNTER = new DataColumn("CREATED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCREATED_REV_COUNTER);
			columnMOD_REV_COUNTER = new DataColumn("MOD_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMOD_REV_COUNTER);
			columnLT_ONLY_ALLOW_CODES_IN_TABLE = new DataColumn("LT_ONLY_ALLOW_CODES_IN_TABLE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnLT_ONLY_ALLOW_CODES_IN_TABLE);
			columnLT_ONLY_ALLOW_LEAF_NODES = new DataColumn("LT_ONLY_ALLOW_LEAF_NODES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnLT_ONLY_ALLOW_LEAF_NODES);
			base.Constraints.Add(new UniqueConstraint("LocalLookupTableDataSetKey1", new DataColumn[2] { columnPROJ_UID, columnLT_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnLT_UID.AllowDBNull = false;
			columnLT_SORT_ORDER_ENUM.DefaultValue = (byte)0;
			columnLT_FILL_ALL_LEVELS.DefaultValue = false;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnLT_ONLY_ALLOW_CODES_IN_TABLE.DefaultValue = false;
			columnLT_ONLY_ALLOW_LEAF_NODES.DefaultValue = false;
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
			LocalLookupTableDataSet localLookupTableDataSet = new LocalLookupTableDataSet();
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
			xmlSchemaAttribute.FixedValue = localLookupTableDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTablesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = localLookupTableDataSet.GetSchemaSerializable();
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
		private DataColumn columnPROJ_UID;

		private DataColumn columnLT_UID;

		private DataColumn columnLT_MASK_STRUCT_LEVEL;

		private DataColumn columnLT_MASK_STRUCT_TYPE_ENUM;

		private DataColumn columnLT_MASK_STRUCT_LENGTH;

		private DataColumn columnLT_MASK_VALUE_SEPARATOR;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_REV_COUNTER;

		private DataColumn columnMOD_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_REV_COUNTERColumn => columnCREATED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_REV_COUNTERColumn => columnMOD_REV_COUNTER;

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
		public LookupTableMasksRow AddLookupTableMasksRow(Guid PROJ_UID, Guid LT_UID, int LT_MASK_STRUCT_LEVEL, byte LT_MASK_STRUCT_TYPE_ENUM, int LT_MASK_STRUCT_LENGTH, string LT_MASK_VALUE_SEPARATOR, DateTime CREATED_DATE, DateTime MOD_DATE, int CREATED_REV_COUNTER, int MOD_REV_COUNTER)
		{
			LookupTableMasksRow lookupTableMasksRow = (LookupTableMasksRow)NewRow();
			object[] itemArray = new object[10] { PROJ_UID, LT_UID, LT_MASK_STRUCT_LEVEL, LT_MASK_STRUCT_TYPE_ENUM, LT_MASK_STRUCT_LENGTH, LT_MASK_VALUE_SEPARATOR, CREATED_DATE, MOD_DATE, CREATED_REV_COUNTER, MOD_REV_COUNTER };
			lookupTableMasksRow.ItemArray = itemArray;
			base.Rows.Add(lookupTableMasksRow);
			return lookupTableMasksRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRow FindByPROJ_UIDLT_UIDLT_MASK_STRUCT_LEVEL(Guid PROJ_UID, Guid LT_UID, int LT_MASK_STRUCT_LEVEL)
		{
			return (LookupTableMasksRow)base.Rows.Find(new object[3] { PROJ_UID, LT_UID, LT_MASK_STRUCT_LEVEL });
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
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_MASK_STRUCT_LEVEL = base.Columns["LT_MASK_STRUCT_LEVEL"];
			columnLT_MASK_STRUCT_TYPE_ENUM = base.Columns["LT_MASK_STRUCT_TYPE_ENUM"];
			columnLT_MASK_STRUCT_LENGTH = base.Columns["LT_MASK_STRUCT_LENGTH"];
			columnLT_MASK_VALUE_SEPARATOR = base.Columns["LT_MASK_VALUE_SEPARATOR"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_REV_COUNTER = base.Columns["CREATED_REV_COUNTER"];
			columnMOD_REV_COUNTER = base.Columns["MOD_REV_COUNTER"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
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
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_REV_COUNTER = new DataColumn("CREATED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCREATED_REV_COUNTER);
			columnMOD_REV_COUNTER = new DataColumn("MOD_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMOD_REV_COUNTER);
			base.Constraints.Add(new UniqueConstraint("LocalLookupTableDataSetKey2", new DataColumn[3] { columnPROJ_UID, columnLT_UID, columnLT_MASK_STRUCT_LEVEL }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnLT_UID.AllowDBNull = false;
			columnLT_MASK_STRUCT_LEVEL.AllowDBNull = false;
			columnLT_MASK_STRUCT_LENGTH.DefaultValue = 0;
			columnLT_MASK_VALUE_SEPARATOR.DefaultValue = "";
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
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
			LocalLookupTableDataSet localLookupTableDataSet = new LocalLookupTableDataSet();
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
			xmlSchemaAttribute.FixedValue = localLookupTableDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableMasksDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = localLookupTableDataSet.GetSchemaSerializable();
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
		private DataColumn columnPROJ_UID;

		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnLT_UID;

		private DataColumn columnLT_PARENT_STRUCT_UID;

		private DataColumn columnLT_STRUCT_COOKIE;

		private DataColumn columnLT_VALUE_LOCALIZED_COOKIE;

		private DataColumn columnLT_VALUE_DUR;

		private DataColumn columnLT_VALUE_DUR_FMT;

		private DataColumn columnLT_VALUE_NUM;

		private DataColumn columnLT_VALUE_DATE;

		private DataColumn columnLT_VALUE_TEXT;

		private DataColumn columnLT_VALUE_FULL;

		private DataColumn columnLT_VALUE_PHONETIC;

		private DataColumn columnLT_VALUE_DESC;

		private DataColumn columnLT_VALUE_SORT_INDEX;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_REV_COUNTER;

		private DataColumn columnMOD_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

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
		public DataColumn LT_VALUE_LOCALIZED_COOKIEColumn => columnLT_VALUE_LOCALIZED_COOKIE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DURColumn => columnLT_VALUE_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DUR_FMTColumn => columnLT_VALUE_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_NUMColumn => columnLT_VALUE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DATEColumn => columnLT_VALUE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_TEXTColumn => columnLT_VALUE_TEXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_FULLColumn => columnLT_VALUE_FULL;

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
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_REV_COUNTERColumn => columnCREATED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_REV_COUNTERColumn => columnMOD_REV_COUNTER;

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
		public LookupTableTreesRow AddLookupTableTreesRow(Guid PROJ_UID, Guid LT_STRUCT_UID, Guid LT_UID, Guid LT_PARENT_STRUCT_UID, string LT_STRUCT_COOKIE, string LT_VALUE_LOCALIZED_COOKIE, int LT_VALUE_DUR, byte LT_VALUE_DUR_FMT, decimal LT_VALUE_NUM, DateTime LT_VALUE_DATE, string LT_VALUE_TEXT, string LT_VALUE_FULL, string LT_VALUE_PHONETIC, string LT_VALUE_DESC, decimal LT_VALUE_SORT_INDEX, DateTime CREATED_DATE, DateTime MOD_DATE, int CREATED_REV_COUNTER, int MOD_REV_COUNTER)
		{
			LookupTableTreesRow lookupTableTreesRow = (LookupTableTreesRow)NewRow();
			object[] itemArray = new object[19]
			{
				PROJ_UID, LT_STRUCT_UID, LT_UID, LT_PARENT_STRUCT_UID, LT_STRUCT_COOKIE, LT_VALUE_LOCALIZED_COOKIE, LT_VALUE_DUR, LT_VALUE_DUR_FMT, LT_VALUE_NUM, LT_VALUE_DATE,
				LT_VALUE_TEXT, LT_VALUE_FULL, LT_VALUE_PHONETIC, LT_VALUE_DESC, LT_VALUE_SORT_INDEX, CREATED_DATE, MOD_DATE, CREATED_REV_COUNTER, MOD_REV_COUNTER
			};
			lookupTableTreesRow.ItemArray = itemArray;
			base.Rows.Add(lookupTableTreesRow);
			return lookupTableTreesRow;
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
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnLT_UID = base.Columns["LT_UID"];
			columnLT_PARENT_STRUCT_UID = base.Columns["LT_PARENT_STRUCT_UID"];
			columnLT_STRUCT_COOKIE = base.Columns["LT_STRUCT_COOKIE"];
			columnLT_VALUE_LOCALIZED_COOKIE = base.Columns["LT_VALUE_LOCALIZED_COOKIE"];
			columnLT_VALUE_DUR = base.Columns["LT_VALUE_DUR"];
			columnLT_VALUE_DUR_FMT = base.Columns["LT_VALUE_DUR_FMT"];
			columnLT_VALUE_NUM = base.Columns["LT_VALUE_NUM"];
			columnLT_VALUE_DATE = base.Columns["LT_VALUE_DATE"];
			columnLT_VALUE_TEXT = base.Columns["LT_VALUE_TEXT"];
			columnLT_VALUE_FULL = base.Columns["LT_VALUE_FULL"];
			columnLT_VALUE_PHONETIC = base.Columns["LT_VALUE_PHONETIC"];
			columnLT_VALUE_DESC = base.Columns["LT_VALUE_DESC"];
			columnLT_VALUE_SORT_INDEX = base.Columns["LT_VALUE_SORT_INDEX"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_REV_COUNTER = base.Columns["CREATED_REV_COUNTER"];
			columnMOD_REV_COUNTER = base.Columns["MOD_REV_COUNTER"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnLT_UID = new DataColumn("LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_UID);
			columnLT_PARENT_STRUCT_UID = new DataColumn("LT_PARENT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_PARENT_STRUCT_UID);
			columnLT_STRUCT_COOKIE = new DataColumn("LT_STRUCT_COOKIE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_COOKIE);
			columnLT_VALUE_LOCALIZED_COOKIE = new DataColumn("LT_VALUE_LOCALIZED_COOKIE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_LOCALIZED_COOKIE);
			columnLT_VALUE_DUR = new DataColumn("LT_VALUE_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DUR);
			columnLT_VALUE_DUR_FMT = new DataColumn("LT_VALUE_DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DUR_FMT);
			columnLT_VALUE_NUM = new DataColumn("LT_VALUE_NUM", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_NUM);
			columnLT_VALUE_DATE = new DataColumn("LT_VALUE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DATE);
			columnLT_VALUE_TEXT = new DataColumn("LT_VALUE_TEXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_TEXT);
			columnLT_VALUE_FULL = new DataColumn("LT_VALUE_FULL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_FULL);
			columnLT_VALUE_PHONETIC = new DataColumn("LT_VALUE_PHONETIC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_PHONETIC);
			columnLT_VALUE_DESC = new DataColumn("LT_VALUE_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DESC);
			columnLT_VALUE_SORT_INDEX = new DataColumn("LT_VALUE_SORT_INDEX", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_SORT_INDEX);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_REV_COUNTER = new DataColumn("CREATED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCREATED_REV_COUNTER);
			columnMOD_REV_COUNTER = new DataColumn("MOD_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMOD_REV_COUNTER);
			columnPROJ_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_UID.AllowDBNull = false;
			columnLT_VALUE_FULL.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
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
			LocalLookupTableDataSet localLookupTableDataSet = new LocalLookupTableDataSet();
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
			xmlSchemaAttribute.FixedValue = localLookupTableDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LookupTableTreesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = localLookupTableDataSet.GetSchemaSerializable();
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
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableLookupTables.PROJ_UIDColumn];
			}
			set
			{
				base[tableLookupTables.PROJ_UIDColumn] = value;
			}
		}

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
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableLookupTables.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.CREATED_DATEColumn] = value;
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
		public int CREATED_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableLookupTables.CREATED_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_REV_COUNTER' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.CREATED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MOD_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableLookupTables.MOD_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_REV_COUNTER' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.MOD_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool LT_ONLY_ALLOW_CODES_IN_TABLE
		{
			get
			{
				try
				{
					return (bool)base[tableLookupTables.LT_ONLY_ALLOW_CODES_IN_TABLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_ONLY_ALLOW_CODES_IN_TABLE' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.LT_ONLY_ALLOW_CODES_IN_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool LT_ONLY_ALLOW_LEAF_NODES
		{
			get
			{
				try
				{
					return (bool)base[tableLookupTables.LT_ONLY_ALLOW_LEAF_NODESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_ONLY_ALLOW_LEAF_NODES' in table 'LookupTables' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTables.LT_ONLY_ALLOW_LEAF_NODESColumn] = value;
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
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableLookupTables.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableLookupTables.CREATED_DATEColumn] = Convert.DBNull;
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
		public bool IsCREATED_REV_COUNTERNull()
		{
			return IsNull(tableLookupTables.CREATED_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_REV_COUNTERNull()
		{
			base[tableLookupTables.CREATED_REV_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_REV_COUNTERNull()
		{
			return IsNull(tableLookupTables.MOD_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_REV_COUNTERNull()
		{
			base[tableLookupTables.MOD_REV_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_ONLY_ALLOW_CODES_IN_TABLENull()
		{
			return IsNull(tableLookupTables.LT_ONLY_ALLOW_CODES_IN_TABLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_ONLY_ALLOW_CODES_IN_TABLENull()
		{
			base[tableLookupTables.LT_ONLY_ALLOW_CODES_IN_TABLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_ONLY_ALLOW_LEAF_NODESNull()
		{
			return IsNull(tableLookupTables.LT_ONLY_ALLOW_LEAF_NODESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_ONLY_ALLOW_LEAF_NODESNull()
		{
			base[tableLookupTables.LT_ONLY_ALLOW_LEAF_NODESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableMasksRow[] GetLookupTableMasksRows()
		{
			if (base.Table.ChildRelations["LocalLookupTablesLookupTableMasks"] == null)
			{
				return new LookupTableMasksRow[0];
			}
			return (LookupTableMasksRow[])GetChildRows(base.Table.ChildRelations["LocalLookupTablesLookupTableMasks"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTableTreesRow[] GetLookupTableTreesRows()
		{
			if (base.Table.ChildRelations["LocalLookupTablesLookupTableTrees"] == null)
			{
				return new LookupTableTreesRow[0];
			}
			return (LookupTableTreesRow[])GetChildRows(base.Table.ChildRelations["LocalLookupTablesLookupTableTrees"]);
		}
	}

	public class LookupTableMasksRow : DataRow
	{
		private LookupTableMasksDataTable tableLookupTableMasks;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableLookupTableMasks.PROJ_UIDColumn];
			}
			set
			{
				base[tableLookupTableMasks.PROJ_UIDColumn] = value;
			}
		}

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
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableLookupTableMasks.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'LookupTableMasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMasks.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableLookupTableMasks.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'LookupTableMasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMasks.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CREATED_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableLookupTableMasks.CREATED_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_REV_COUNTER' in table 'LookupTableMasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMasks.CREATED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MOD_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableLookupTableMasks.MOD_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_REV_COUNTER' in table 'LookupTableMasks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableMasks.MOD_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow LookupTablesRowParent
		{
			get
			{
				return (LookupTablesRow)GetParentRow(base.Table.ParentRelations["LocalLookupTablesLookupTableMasks"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LocalLookupTablesLookupTableMasks"]);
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableLookupTableMasks.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableLookupTableMasks.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableLookupTableMasks.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableLookupTableMasks.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_REV_COUNTERNull()
		{
			return IsNull(tableLookupTableMasks.CREATED_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_REV_COUNTERNull()
		{
			base[tableLookupTableMasks.CREATED_REV_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_REV_COUNTERNull()
		{
			return IsNull(tableLookupTableMasks.MOD_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_REV_COUNTERNull()
		{
			base[tableLookupTableMasks.MOD_REV_COUNTERColumn] = Convert.DBNull;
		}
	}

	public class LookupTableTreesRow : DataRow
	{
		private LookupTableTreesDataTable tableLookupTableTrees;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableLookupTableTrees.PROJ_UIDColumn];
			}
			set
			{
				base[tableLookupTableTrees.PROJ_UIDColumn] = value;
			}
		}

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
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableLookupTableTrees.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableLookupTableTrees.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CREATED_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableLookupTableTrees.CREATED_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_REV_COUNTER' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.CREATED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MOD_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableLookupTableTrees.MOD_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_REV_COUNTER' in table 'LookupTableTrees' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLookupTableTrees.MOD_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LookupTablesRow LookupTablesRowParent
		{
			get
			{
				return (LookupTablesRow)GetParentRow(base.Table.ParentRelations["LocalLookupTablesLookupTableTrees"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["LocalLookupTablesLookupTableTrees"]);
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
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableLookupTableTrees.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableLookupTableTrees.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableLookupTableTrees.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableLookupTableTrees.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_REV_COUNTERNull()
		{
			return IsNull(tableLookupTableTrees.CREATED_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_REV_COUNTERNull()
		{
			base[tableLookupTableTrees.CREATED_REV_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_REV_COUNTERNull()
		{
			return IsNull(tableLookupTableTrees.MOD_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_REV_COUNTERNull()
		{
			base[tableLookupTableTrees.MOD_REV_COUNTERColumn] = Convert.DBNull;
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

	private DataRelation relationLocalLookupTablesLookupTableMasks;

	private DataRelation relationLocalLookupTablesLookupTableTrees;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableTrees, "CREATED_DATE", "MOD_REV_COUNTER", "LT_VALUE_TEXT", "LT_VALUE_DUR", "LT_VALUE_PHONETIC", "LT_VALUE_SORT_INDEX", "LT_STRUCT_UID", "LT_VALUE_DESC", "LT_VALUE_DATE", "LT_VALUE_FULL", "LT_PARENT_STRUCT_UID", "CREATED_REV_COUNTER", "LT_VALUE_LOCALIZED_COOKIE", "LT_VALUE_NUM", "MOD_DATE", "PROJ_UID", "LT_STRUCT_COOKIE", "LT_VALUE_DUR_FMT", "LT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTableMasks, "CREATED_DATE", "LT_MASK_VALUE_SEPARATOR", "LT_MASK_STRUCT_LEVEL", "MOD_REV_COUNTER", "CREATED_REV_COUNTER", "MOD_DATE", "PROJ_UID", "LT_MASK_STRUCT_LENGTH", "LT_UID", "LT_MASK_STRUCT_TYPE_ENUM");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LookupTables, "LT_ONLY_ALLOW_CODES_IN_TABLE", "CREATED_DATE", "LT_PRIMARY_LCID", "MOD_REV_COUNTER", "LT_SORT_ORDER_ENUM", "CREATED_REV_COUNTER", "LT_FILL_ALL_LEVELS", "MOD_DATE", "PROJ_UID", "LT_ONLY_ALLOW_LEAF_NODES", "LT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LocalLookupTableDataSet()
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
	protected LocalLookupTableDataSet(SerializationInfo info, StreamingContext context)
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
		LocalLookupTableDataSet localLookupTableDataSet = (LocalLookupTableDataSet)base.Clone();
		localLookupTableDataSet.InitVars();
		localLookupTableDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return localLookupTableDataSet;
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
		relationLocalLookupTablesLookupTableMasks = Relations["LocalLookupTablesLookupTableMasks"];
		relationLocalLookupTablesLookupTableTrees = Relations["LocalLookupTablesLookupTableTrees"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "LocalLookupTableDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/LocalLookupTableDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableLookupTables = new LookupTablesDataTable();
		base.Tables.Add(tableLookupTables);
		tableLookupTableMasks = new LookupTableMasksDataTable();
		base.Tables.Add(tableLookupTableMasks);
		tableLookupTableTrees = new LookupTableTreesDataTable();
		base.Tables.Add(tableLookupTableTrees);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("LocalLookupTablesLookupTableMasks", new DataColumn[2] { tableLookupTables.PROJ_UIDColumn, tableLookupTables.LT_UIDColumn }, new DataColumn[2] { tableLookupTableMasks.PROJ_UIDColumn, tableLookupTableMasks.LT_UIDColumn });
		tableLookupTableMasks.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("LocalLookupTablesLookupTableTrees", new DataColumn[2] { tableLookupTables.PROJ_UIDColumn, tableLookupTables.LT_UIDColumn }, new DataColumn[2] { tableLookupTableTrees.PROJ_UIDColumn, tableLookupTableTrees.LT_UIDColumn });
		tableLookupTableTrees.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationLocalLookupTablesLookupTableMasks = new DataRelation("LocalLookupTablesLookupTableMasks", new DataColumn[2] { tableLookupTables.PROJ_UIDColumn, tableLookupTables.LT_UIDColumn }, new DataColumn[2] { tableLookupTableMasks.PROJ_UIDColumn, tableLookupTableMasks.LT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLocalLookupTablesLookupTableMasks);
		relationLocalLookupTablesLookupTableTrees = new DataRelation("LocalLookupTablesLookupTableTrees", new DataColumn[2] { tableLookupTables.PROJ_UIDColumn, tableLookupTables.LT_UIDColumn }, new DataColumn[2] { tableLookupTableTrees.PROJ_UIDColumn, tableLookupTableTrees.LT_UIDColumn }, createConstraints: false);
		Relations.Add(relationLocalLookupTablesLookupTableTrees);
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
		LocalLookupTableDataSet localLookupTableDataSet = new LocalLookupTableDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = localLookupTableDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = localLookupTableDataSet.GetSchemaSerializable();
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
