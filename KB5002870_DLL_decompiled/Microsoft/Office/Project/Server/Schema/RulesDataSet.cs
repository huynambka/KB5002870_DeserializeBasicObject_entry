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
[XmlRoot("RulesDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class RulesDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RulesRowChangeEventHandler(object sender, RulesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RulesListsRowChangeEventHandler(object sender, RulesListsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RulesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRULE_UID;

		private DataColumn columnRES_UID_MGR;

		private DataColumn columnRULE_NAME;

		private DataColumn columnRULE_IS_AUTOMATIC;

		private DataColumn columnRULE_AUTOMATIC_PUBLISH;

		private DataColumn columnRULE_TYPE;

		private DataColumn columnRULE_CONDITION_TYPE;

		private DataColumn columnRULE_FIELD1_UID;

		private DataColumn columnRULE_FIELD2_UID;

		private DataColumn columnRULE_OPERATOR;

		private DataColumn columnRULE_VALTYPE;

		private DataColumn columnRULE_INT_VAL;

		private DataColumn columnRULE_DATE_VAL;

		private DataColumn columnRULE_DECIMAL_VAL;

		private DataColumn columnRULE_VARCHAR_VAL;

		private DataColumn columnRULE_IS_EXCL_PROJECT;

		private DataColumn columnRULE_IS_EXCL_RESOURCE;

		private DataColumn columnRULE_IS_EXCL_DELEGATEE;

		private DataColumn columnRULE_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_UIDColumn => columnRULE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UID_MGRColumn => columnRES_UID_MGR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_NAMEColumn => columnRULE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_IS_AUTOMATICColumn => columnRULE_IS_AUTOMATIC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_AUTOMATIC_PUBLISHColumn => columnRULE_AUTOMATIC_PUBLISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_TYPEColumn => columnRULE_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_CONDITION_TYPEColumn => columnRULE_CONDITION_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_FIELD1_UIDColumn => columnRULE_FIELD1_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_FIELD2_UIDColumn => columnRULE_FIELD2_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_OPERATORColumn => columnRULE_OPERATOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_VALTYPEColumn => columnRULE_VALTYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_INT_VALColumn => columnRULE_INT_VAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_DATE_VALColumn => columnRULE_DATE_VAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_DECIMAL_VALColumn => columnRULE_DECIMAL_VAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_VARCHAR_VALColumn => columnRULE_VARCHAR_VAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_IS_EXCL_PROJECTColumn => columnRULE_IS_EXCL_PROJECT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_IS_EXCL_RESOURCEColumn => columnRULE_IS_EXCL_RESOURCE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_IS_EXCL_DELEGATEEColumn => columnRULE_IS_EXCL_DELEGATEE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_DESCRIPTIONColumn => columnRULE_DESCRIPTION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesRow this[int index] => (RulesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RulesRowChangeEventHandler RulesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RulesRowChangeEventHandler RulesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RulesRowChangeEventHandler RulesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RulesRowChangeEventHandler RulesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesDataTable()
		{
			base.TableName = "Rules";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RulesDataTable(DataTable table)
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
		protected RulesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRulesRow(RulesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesRow AddRulesRow(Guid RULE_UID, Guid RES_UID_MGR, string RULE_NAME, bool RULE_IS_AUTOMATIC, bool RULE_AUTOMATIC_PUBLISH, int RULE_TYPE, int RULE_CONDITION_TYPE, Guid RULE_FIELD1_UID, Guid RULE_FIELD2_UID, int RULE_OPERATOR, int RULE_VALTYPE, int RULE_INT_VAL, DateTime RULE_DATE_VAL, decimal RULE_DECIMAL_VAL, string RULE_VARCHAR_VAL, bool RULE_IS_EXCL_PROJECT, bool RULE_IS_EXCL_RESOURCE, bool RULE_IS_EXCL_DELEGATEE, string RULE_DESCRIPTION)
		{
			RulesRow rulesRow = (RulesRow)NewRow();
			object[] itemArray = new object[19]
			{
				RULE_UID, RES_UID_MGR, RULE_NAME, RULE_IS_AUTOMATIC, RULE_AUTOMATIC_PUBLISH, RULE_TYPE, RULE_CONDITION_TYPE, RULE_FIELD1_UID, RULE_FIELD2_UID, RULE_OPERATOR,
				RULE_VALTYPE, RULE_INT_VAL, RULE_DATE_VAL, RULE_DECIMAL_VAL, RULE_VARCHAR_VAL, RULE_IS_EXCL_PROJECT, RULE_IS_EXCL_RESOURCE, RULE_IS_EXCL_DELEGATEE, RULE_DESCRIPTION
			};
			rulesRow.ItemArray = itemArray;
			base.Rows.Add(rulesRow);
			return rulesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesRow FindByRULE_UID(Guid RULE_UID)
		{
			return (RulesRow)base.Rows.Find(new object[1] { RULE_UID });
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
			RulesDataTable rulesDataTable = (RulesDataTable)base.Clone();
			rulesDataTable.InitVars();
			return rulesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RulesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRULE_UID = base.Columns["RULE_UID"];
			columnRES_UID_MGR = base.Columns["RES_UID_MGR"];
			columnRULE_NAME = base.Columns["RULE_NAME"];
			columnRULE_IS_AUTOMATIC = base.Columns["RULE_IS_AUTOMATIC"];
			columnRULE_AUTOMATIC_PUBLISH = base.Columns["RULE_AUTOMATIC_PUBLISH"];
			columnRULE_TYPE = base.Columns["RULE_TYPE"];
			columnRULE_CONDITION_TYPE = base.Columns["RULE_CONDITION_TYPE"];
			columnRULE_FIELD1_UID = base.Columns["RULE_FIELD1_UID"];
			columnRULE_FIELD2_UID = base.Columns["RULE_FIELD2_UID"];
			columnRULE_OPERATOR = base.Columns["RULE_OPERATOR"];
			columnRULE_VALTYPE = base.Columns["RULE_VALTYPE"];
			columnRULE_INT_VAL = base.Columns["RULE_INT_VAL"];
			columnRULE_DATE_VAL = base.Columns["RULE_DATE_VAL"];
			columnRULE_DECIMAL_VAL = base.Columns["RULE_DECIMAL_VAL"];
			columnRULE_VARCHAR_VAL = base.Columns["RULE_VARCHAR_VAL"];
			columnRULE_IS_EXCL_PROJECT = base.Columns["RULE_IS_EXCL_PROJECT"];
			columnRULE_IS_EXCL_RESOURCE = base.Columns["RULE_IS_EXCL_RESOURCE"];
			columnRULE_IS_EXCL_DELEGATEE = base.Columns["RULE_IS_EXCL_DELEGATEE"];
			columnRULE_DESCRIPTION = base.Columns["RULE_DESCRIPTION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRULE_UID = new DataColumn("RULE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRULE_UID);
			columnRES_UID_MGR = new DataColumn("RES_UID_MGR", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID_MGR);
			columnRULE_NAME = new DataColumn("RULE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRULE_NAME);
			columnRULE_IS_AUTOMATIC = new DataColumn("RULE_IS_AUTOMATIC", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRULE_IS_AUTOMATIC);
			columnRULE_AUTOMATIC_PUBLISH = new DataColumn("RULE_AUTOMATIC_PUBLISH", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRULE_AUTOMATIC_PUBLISH);
			columnRULE_TYPE = new DataColumn("RULE_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRULE_TYPE);
			columnRULE_CONDITION_TYPE = new DataColumn("RULE_CONDITION_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRULE_CONDITION_TYPE);
			columnRULE_FIELD1_UID = new DataColumn("RULE_FIELD1_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRULE_FIELD1_UID);
			columnRULE_FIELD2_UID = new DataColumn("RULE_FIELD2_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRULE_FIELD2_UID);
			columnRULE_OPERATOR = new DataColumn("RULE_OPERATOR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRULE_OPERATOR);
			columnRULE_VALTYPE = new DataColumn("RULE_VALTYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRULE_VALTYPE);
			columnRULE_INT_VAL = new DataColumn("RULE_INT_VAL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRULE_INT_VAL);
			columnRULE_DATE_VAL = new DataColumn("RULE_DATE_VAL", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRULE_DATE_VAL);
			columnRULE_DECIMAL_VAL = new DataColumn("RULE_DECIMAL_VAL", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnRULE_DECIMAL_VAL);
			columnRULE_VARCHAR_VAL = new DataColumn("RULE_VARCHAR_VAL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRULE_VARCHAR_VAL);
			columnRULE_IS_EXCL_PROJECT = new DataColumn("RULE_IS_EXCL_PROJECT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRULE_IS_EXCL_PROJECT);
			columnRULE_IS_EXCL_RESOURCE = new DataColumn("RULE_IS_EXCL_RESOURCE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRULE_IS_EXCL_RESOURCE);
			columnRULE_IS_EXCL_DELEGATEE = new DataColumn("RULE_IS_EXCL_DELEGATEE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRULE_IS_EXCL_DELEGATEE);
			columnRULE_DESCRIPTION = new DataColumn("RULE_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRULE_DESCRIPTION);
			base.Constraints.Add(new UniqueConstraint("RulesDataSetKey2", new DataColumn[1] { columnRULE_UID }, isPrimaryKey: true));
			columnRULE_UID.AllowDBNull = false;
			columnRULE_UID.Unique = true;
			columnRES_UID_MGR.AllowDBNull = false;
			columnRULE_NAME.AllowDBNull = false;
			columnRULE_AUTOMATIC_PUBLISH.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesRow NewRulesRow()
		{
			return (RulesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RulesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RulesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.RulesRowChanged != null)
			{
				this.RulesRowChanged(this, new RulesRowChangeEvent((RulesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.RulesRowChanging != null)
			{
				this.RulesRowChanging(this, new RulesRowChangeEvent((RulesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.RulesRowDeleted != null)
			{
				this.RulesRowDeleted(this, new RulesRowChangeEvent((RulesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.RulesRowDeleting != null)
			{
				this.RulesRowDeleting(this, new RulesRowChangeEvent((RulesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRulesRow(RulesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			RulesDataSet rulesDataSet = new RulesDataSet();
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
			xmlSchemaAttribute.FixedValue = rulesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RulesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = rulesDataSet.GetSchemaSerializable();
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
	public class RulesListsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRULE_UID;

		private DataColumn columnITEM_UID;

		private DataColumn columnITEM_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RULE_UIDColumn => columnRULE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ITEM_UIDColumn => columnITEM_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ITEM_TYPEColumn => columnITEM_TYPE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesListsRow this[int index] => (RulesListsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RulesListsRowChangeEventHandler RulesListsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RulesListsRowChangeEventHandler RulesListsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RulesListsRowChangeEventHandler RulesListsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RulesListsRowChangeEventHandler RulesListsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesListsDataTable()
		{
			base.TableName = "RulesLists";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RulesListsDataTable(DataTable table)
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
		protected RulesListsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRulesListsRow(RulesListsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesListsRow AddRulesListsRow(RulesRow parentRulesRowByRulesRulesLists, Guid ITEM_UID, int ITEM_TYPE)
		{
			RulesListsRow rulesListsRow = (RulesListsRow)NewRow();
			object[] array = new object[3] { null, ITEM_UID, ITEM_TYPE };
			if (parentRulesRowByRulesRulesLists != null)
			{
				array[0] = parentRulesRowByRulesRulesLists[0];
			}
			rulesListsRow.ItemArray = array;
			base.Rows.Add(rulesListsRow);
			return rulesListsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesListsRow FindByRULE_UIDITEM_UIDITEM_TYPE(Guid RULE_UID, Guid ITEM_UID, int ITEM_TYPE)
		{
			return (RulesListsRow)base.Rows.Find(new object[3] { RULE_UID, ITEM_UID, ITEM_TYPE });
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
			RulesListsDataTable rulesListsDataTable = (RulesListsDataTable)base.Clone();
			rulesListsDataTable.InitVars();
			return rulesListsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RulesListsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRULE_UID = base.Columns["RULE_UID"];
			columnITEM_UID = base.Columns["ITEM_UID"];
			columnITEM_TYPE = base.Columns["ITEM_TYPE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRULE_UID = new DataColumn("RULE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRULE_UID);
			columnITEM_UID = new DataColumn("ITEM_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnITEM_UID);
			columnITEM_TYPE = new DataColumn("ITEM_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnITEM_TYPE);
			base.Constraints.Add(new UniqueConstraint("RulesDataSetKey3", new DataColumn[3] { columnRULE_UID, columnITEM_UID, columnITEM_TYPE }, isPrimaryKey: true));
			columnRULE_UID.AllowDBNull = false;
			columnITEM_UID.AllowDBNull = false;
			columnITEM_TYPE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesListsRow NewRulesListsRow()
		{
			return (RulesListsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RulesListsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RulesListsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.RulesListsRowChanged != null)
			{
				this.RulesListsRowChanged(this, new RulesListsRowChangeEvent((RulesListsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.RulesListsRowChanging != null)
			{
				this.RulesListsRowChanging(this, new RulesListsRowChangeEvent((RulesListsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.RulesListsRowDeleted != null)
			{
				this.RulesListsRowDeleted(this, new RulesListsRowChangeEvent((RulesListsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.RulesListsRowDeleting != null)
			{
				this.RulesListsRowDeleting(this, new RulesListsRowChangeEvent((RulesListsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRulesListsRow(RulesListsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			RulesDataSet rulesDataSet = new RulesDataSet();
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
			xmlSchemaAttribute.FixedValue = rulesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RulesListsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = rulesDataSet.GetSchemaSerializable();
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

	public class RulesRow : DataRow
	{
		private RulesDataTable tableRules;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RULE_UID
		{
			get
			{
				return (Guid)base[tableRules.RULE_UIDColumn];
			}
			set
			{
				base[tableRules.RULE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID_MGR
		{
			get
			{
				return (Guid)base[tableRules.RES_UID_MGRColumn];
			}
			set
			{
				base[tableRules.RES_UID_MGRColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RULE_NAME
		{
			get
			{
				return (string)base[tableRules.RULE_NAMEColumn];
			}
			set
			{
				base[tableRules.RULE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RULE_IS_AUTOMATIC
		{
			get
			{
				try
				{
					return (bool)base[tableRules.RULE_IS_AUTOMATICColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_IS_AUTOMATIC' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_IS_AUTOMATICColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RULE_AUTOMATIC_PUBLISH
		{
			get
			{
				try
				{
					return (bool)base[tableRules.RULE_AUTOMATIC_PUBLISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_AUTOMATIC_PUBLISH' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_AUTOMATIC_PUBLISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RULE_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableRules.RULE_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_TYPE' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RULE_CONDITION_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableRules.RULE_CONDITION_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_CONDITION_TYPE' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_CONDITION_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RULE_FIELD1_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableRules.RULE_FIELD1_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_FIELD1_UID' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_FIELD1_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RULE_FIELD2_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableRules.RULE_FIELD2_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_FIELD2_UID' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_FIELD2_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RULE_OPERATOR
		{
			get
			{
				try
				{
					return (int)base[tableRules.RULE_OPERATORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_OPERATOR' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_OPERATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RULE_VALTYPE
		{
			get
			{
				try
				{
					return (int)base[tableRules.RULE_VALTYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_VALTYPE' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_VALTYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RULE_INT_VAL
		{
			get
			{
				try
				{
					return (int)base[tableRules.RULE_INT_VALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_INT_VAL' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_INT_VALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RULE_DATE_VAL
		{
			get
			{
				try
				{
					return (DateTime)base[tableRules.RULE_DATE_VALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_DATE_VAL' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_DATE_VALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal RULE_DECIMAL_VAL
		{
			get
			{
				try
				{
					return (decimal)base[tableRules.RULE_DECIMAL_VALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_DECIMAL_VAL' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_DECIMAL_VALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RULE_VARCHAR_VAL
		{
			get
			{
				try
				{
					return (string)base[tableRules.RULE_VARCHAR_VALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_VARCHAR_VAL' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_VARCHAR_VALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RULE_IS_EXCL_PROJECT
		{
			get
			{
				try
				{
					return (bool)base[tableRules.RULE_IS_EXCL_PROJECTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_IS_EXCL_PROJECT' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_IS_EXCL_PROJECTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RULE_IS_EXCL_RESOURCE
		{
			get
			{
				try
				{
					return (bool)base[tableRules.RULE_IS_EXCL_RESOURCEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_IS_EXCL_RESOURCE' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_IS_EXCL_RESOURCEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RULE_IS_EXCL_DELEGATEE
		{
			get
			{
				try
				{
					return (bool)base[tableRules.RULE_IS_EXCL_DELEGATEEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_IS_EXCL_DELEGATEE' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_IS_EXCL_DELEGATEEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RULE_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableRules.RULE_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RULE_DESCRIPTION' in table 'Rules' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRules.RULE_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RulesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRules = (RulesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_IS_AUTOMATICNull()
		{
			return IsNull(tableRules.RULE_IS_AUTOMATICColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_IS_AUTOMATICNull()
		{
			base[tableRules.RULE_IS_AUTOMATICColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_AUTOMATIC_PUBLISHNull()
		{
			return IsNull(tableRules.RULE_AUTOMATIC_PUBLISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_AUTOMATIC_PUBLISHNull()
		{
			base[tableRules.RULE_AUTOMATIC_PUBLISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_TYPENull()
		{
			return IsNull(tableRules.RULE_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_TYPENull()
		{
			base[tableRules.RULE_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_CONDITION_TYPENull()
		{
			return IsNull(tableRules.RULE_CONDITION_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_CONDITION_TYPENull()
		{
			base[tableRules.RULE_CONDITION_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_FIELD1_UIDNull()
		{
			return IsNull(tableRules.RULE_FIELD1_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_FIELD1_UIDNull()
		{
			base[tableRules.RULE_FIELD1_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_FIELD2_UIDNull()
		{
			return IsNull(tableRules.RULE_FIELD2_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_FIELD2_UIDNull()
		{
			base[tableRules.RULE_FIELD2_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_OPERATORNull()
		{
			return IsNull(tableRules.RULE_OPERATORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_OPERATORNull()
		{
			base[tableRules.RULE_OPERATORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_VALTYPENull()
		{
			return IsNull(tableRules.RULE_VALTYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_VALTYPENull()
		{
			base[tableRules.RULE_VALTYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_INT_VALNull()
		{
			return IsNull(tableRules.RULE_INT_VALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_INT_VALNull()
		{
			base[tableRules.RULE_INT_VALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_DATE_VALNull()
		{
			return IsNull(tableRules.RULE_DATE_VALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_DATE_VALNull()
		{
			base[tableRules.RULE_DATE_VALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_DECIMAL_VALNull()
		{
			return IsNull(tableRules.RULE_DECIMAL_VALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_DECIMAL_VALNull()
		{
			base[tableRules.RULE_DECIMAL_VALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_VARCHAR_VALNull()
		{
			return IsNull(tableRules.RULE_VARCHAR_VALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_VARCHAR_VALNull()
		{
			base[tableRules.RULE_VARCHAR_VALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_IS_EXCL_PROJECTNull()
		{
			return IsNull(tableRules.RULE_IS_EXCL_PROJECTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_IS_EXCL_PROJECTNull()
		{
			base[tableRules.RULE_IS_EXCL_PROJECTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_IS_EXCL_RESOURCENull()
		{
			return IsNull(tableRules.RULE_IS_EXCL_RESOURCEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_IS_EXCL_RESOURCENull()
		{
			base[tableRules.RULE_IS_EXCL_RESOURCEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_IS_EXCL_DELEGATEENull()
		{
			return IsNull(tableRules.RULE_IS_EXCL_DELEGATEEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_IS_EXCL_DELEGATEENull()
		{
			base[tableRules.RULE_IS_EXCL_DELEGATEEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRULE_DESCRIPTIONNull()
		{
			return IsNull(tableRules.RULE_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRULE_DESCRIPTIONNull()
		{
			base[tableRules.RULE_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesListsRow[] GetRulesListsRows()
		{
			if (base.Table.ChildRelations["RulesRulesLists"] == null)
			{
				return new RulesListsRow[0];
			}
			return (RulesListsRow[])GetChildRows(base.Table.ChildRelations["RulesRulesLists"]);
		}
	}

	public class RulesListsRow : DataRow
	{
		private RulesListsDataTable tableRulesLists;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RULE_UID
		{
			get
			{
				return (Guid)base[tableRulesLists.RULE_UIDColumn];
			}
			set
			{
				base[tableRulesLists.RULE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ITEM_UID
		{
			get
			{
				return (Guid)base[tableRulesLists.ITEM_UIDColumn];
			}
			set
			{
				base[tableRulesLists.ITEM_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ITEM_TYPE
		{
			get
			{
				return (int)base[tableRulesLists.ITEM_TYPEColumn];
			}
			set
			{
				base[tableRulesLists.ITEM_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesRow RulesRow
		{
			get
			{
				return (RulesRow)GetParentRow(base.Table.ParentRelations["RulesRulesLists"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["RulesRulesLists"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RulesListsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRulesLists = (RulesListsDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RulesRowChangeEvent : EventArgs
	{
		private RulesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesRowChangeEvent(RulesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RulesListsRowChangeEvent : EventArgs
	{
		private RulesListsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesListsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RulesListsRowChangeEvent(RulesListsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private RulesDataTable tableRules;

	private RulesListsDataTable tableRulesLists;

	private DataRelation relationRulesRulesLists;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public RulesDataTable Rules => tableRules;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public RulesListsDataTable RulesLists => tableRulesLists;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Rules, "RULE_DATE_VAL", "RULE_CONDITION_TYPE", "RULE_VARCHAR_VAL", "RULE_IS_EXCL_DELEGATEE", "RULE_NAME", "RULE_TYPE", "RULE_FIELD2_UID", "RULE_UID", "RES_UID_MGR", "RULE_FIELD1_UID", "RULE_DESCRIPTION", "RULE_INT_VAL", "RULE_DECIMAL_VAL", "RULE_AUTOMATIC_PUBLISH", "RULE_IS_EXCL_RESOURCE", "RULE_OPERATOR", "RULE_IS_AUTOMATIC", "RULE_VALTYPE", "RULE_IS_EXCL_PROJECT");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(RulesLists, "ITEM_UID", "RULE_UID", "ITEM_TYPE");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public RulesDataSet()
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
	protected RulesDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Rules"] != null)
			{
				base.Tables.Add(new RulesDataTable(dataSet.Tables["Rules"]));
			}
			if (dataSet.Tables["RulesLists"] != null)
			{
				base.Tables.Add(new RulesListsDataTable(dataSet.Tables["RulesLists"]));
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
		RulesDataSet rulesDataSet = (RulesDataSet)base.Clone();
		rulesDataSet.InitVars();
		rulesDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return rulesDataSet;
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
			if (dataSet.Tables["Rules"] != null)
			{
				base.Tables.Add(new RulesDataTable(dataSet.Tables["Rules"]));
			}
			if (dataSet.Tables["RulesLists"] != null)
			{
				base.Tables.Add(new RulesListsDataTable(dataSet.Tables["RulesLists"]));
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
		tableRules = (RulesDataTable)base.Tables["Rules"];
		if (initTable && tableRules != null)
		{
			tableRules.InitVars();
		}
		tableRulesLists = (RulesListsDataTable)base.Tables["RulesLists"];
		if (initTable && tableRulesLists != null)
		{
			tableRulesLists.InitVars();
		}
		relationRulesRulesLists = Relations["RulesRulesLists"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "RulesDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/RulesDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableRules = new RulesDataTable();
		base.Tables.Add(tableRules);
		tableRulesLists = new RulesListsDataTable();
		base.Tables.Add(tableRulesLists);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("RulesRulesLists", new DataColumn[1] { tableRules.RULE_UIDColumn }, new DataColumn[1] { tableRulesLists.RULE_UIDColumn });
		tableRulesLists.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationRulesRulesLists = new DataRelation("RulesRulesLists", new DataColumn[1] { tableRules.RULE_UIDColumn }, new DataColumn[1] { tableRulesLists.RULE_UIDColumn }, createConstraints: false);
		Relations.Add(relationRulesRulesLists);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRules()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRulesLists()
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
		RulesDataSet rulesDataSet = new RulesDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = rulesDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = rulesDataSet.GetSchemaSerializable();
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
