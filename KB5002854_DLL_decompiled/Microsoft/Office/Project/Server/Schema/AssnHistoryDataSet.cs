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
[XmlRoot("AssnHistoryDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class AssnHistoryDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void HistoryRowChangeEventHandler(object sender, HistoryRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CustomFieldsRowChangeEventHandler(object sender, CustomFieldsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class HistoryDataTable : DataTable, IEnumerable
	{
		private DataColumn columnASSN_TRANS_UID;

		private DataColumn columnASSN_TRANS_TYPE_ENUM;

		private DataColumn columnASSN_TRANS_ACTION_ENUM;

		private DataColumn columnASSN_TRANS_UPDATE_DATE;

		private DataColumn columnASSN_TRANS_SUBMIT_DATE;

		private DataColumn columnASSN_CHANGE_DATA;

		private DataColumn columnTASK_CHANGE_DATA;

		private DataColumn columnASSN_TRANS_COMMENT;

		private DataColumn columnASSN_TRANS_COMMENT_TYPE_ENUM;

		private DataColumn columnASSN_TRANS_AUTHOR_RES_UID;

		private DataColumn columnRES_NAME;

		private DataColumn columnRES_NAME_DELEGATEE;

		private DataColumn columnASSN_TRANS_DATE_ENTERED;

		private DataColumn columnASSN_TRANS_DELEGATE_DATE;

		private DataColumn columnWASSN_UPDATE_TRACKING_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_UIDColumn => columnASSN_TRANS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_TYPE_ENUMColumn => columnASSN_TRANS_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_ACTION_ENUMColumn => columnASSN_TRANS_ACTION_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_UPDATE_DATEColumn => columnASSN_TRANS_UPDATE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_SUBMIT_DATEColumn => columnASSN_TRANS_SUBMIT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_CHANGE_DATAColumn => columnASSN_CHANGE_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CHANGE_DATAColumn => columnTASK_CHANGE_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_COMMENTColumn => columnASSN_TRANS_COMMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_COMMENT_TYPE_ENUMColumn => columnASSN_TRANS_COMMENT_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_AUTHOR_RES_UIDColumn => columnASSN_TRANS_AUTHOR_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAME_DELEGATEEColumn => columnRES_NAME_DELEGATEE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_DATE_ENTEREDColumn => columnASSN_TRANS_DATE_ENTERED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_DELEGATE_DATEColumn => columnASSN_TRANS_DELEGATE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_TRACKING_MODEColumn => columnWASSN_UPDATE_TRACKING_MODE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HistoryRow this[int index] => (HistoryRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event HistoryRowChangeEventHandler HistoryRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event HistoryRowChangeEventHandler HistoryRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event HistoryRowChangeEventHandler HistoryRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event HistoryRowChangeEventHandler HistoryRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HistoryDataTable()
		{
			base.TableName = "History";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal HistoryDataTable(DataTable table)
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
		protected HistoryDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddHistoryRow(HistoryRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HistoryRow AddHistoryRow(Guid ASSN_TRANS_UID, byte ASSN_TRANS_TYPE_ENUM, byte ASSN_TRANS_ACTION_ENUM, DateTime ASSN_TRANS_UPDATE_DATE, DateTime ASSN_TRANS_SUBMIT_DATE, byte[] ASSN_CHANGE_DATA, byte[] TASK_CHANGE_DATA, string ASSN_TRANS_COMMENT, byte ASSN_TRANS_COMMENT_TYPE_ENUM, Guid ASSN_TRANS_AUTHOR_RES_UID, string RES_NAME, string RES_NAME_DELEGATEE, DateTime ASSN_TRANS_DATE_ENTERED, DateTime ASSN_TRANS_DELEGATE_DATE, int WASSN_UPDATE_TRACKING_MODE)
		{
			HistoryRow historyRow = (HistoryRow)NewRow();
			object[] itemArray = new object[15]
			{
				ASSN_TRANS_UID, ASSN_TRANS_TYPE_ENUM, ASSN_TRANS_ACTION_ENUM, ASSN_TRANS_UPDATE_DATE, ASSN_TRANS_SUBMIT_DATE, ASSN_CHANGE_DATA, TASK_CHANGE_DATA, ASSN_TRANS_COMMENT, ASSN_TRANS_COMMENT_TYPE_ENUM, ASSN_TRANS_AUTHOR_RES_UID,
				RES_NAME, RES_NAME_DELEGATEE, ASSN_TRANS_DATE_ENTERED, ASSN_TRANS_DELEGATE_DATE, WASSN_UPDATE_TRACKING_MODE
			};
			historyRow.ItemArray = itemArray;
			base.Rows.Add(historyRow);
			return historyRow;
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
			HistoryDataTable historyDataTable = (HistoryDataTable)base.Clone();
			historyDataTable.InitVars();
			return historyDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new HistoryDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnASSN_TRANS_UID = base.Columns["ASSN_TRANS_UID"];
			columnASSN_TRANS_TYPE_ENUM = base.Columns["ASSN_TRANS_TYPE_ENUM"];
			columnASSN_TRANS_ACTION_ENUM = base.Columns["ASSN_TRANS_ACTION_ENUM"];
			columnASSN_TRANS_UPDATE_DATE = base.Columns["ASSN_TRANS_UPDATE_DATE"];
			columnASSN_TRANS_SUBMIT_DATE = base.Columns["ASSN_TRANS_SUBMIT_DATE"];
			columnASSN_CHANGE_DATA = base.Columns["ASSN_CHANGE_DATA"];
			columnTASK_CHANGE_DATA = base.Columns["TASK_CHANGE_DATA"];
			columnASSN_TRANS_COMMENT = base.Columns["ASSN_TRANS_COMMENT"];
			columnASSN_TRANS_COMMENT_TYPE_ENUM = base.Columns["ASSN_TRANS_COMMENT_TYPE_ENUM"];
			columnASSN_TRANS_AUTHOR_RES_UID = base.Columns["ASSN_TRANS_AUTHOR_RES_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnRES_NAME_DELEGATEE = base.Columns["RES_NAME_DELEGATEE"];
			columnASSN_TRANS_DATE_ENTERED = base.Columns["ASSN_TRANS_DATE_ENTERED"];
			columnASSN_TRANS_DELEGATE_DATE = base.Columns["ASSN_TRANS_DELEGATE_DATE"];
			columnWASSN_UPDATE_TRACKING_MODE = base.Columns["WASSN_UPDATE_TRACKING_MODE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnASSN_TRANS_UID = new DataColumn("ASSN_TRANS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_UID);
			columnASSN_TRANS_TYPE_ENUM = new DataColumn("ASSN_TRANS_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_TYPE_ENUM);
			columnASSN_TRANS_ACTION_ENUM = new DataColumn("ASSN_TRANS_ACTION_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_ACTION_ENUM);
			columnASSN_TRANS_UPDATE_DATE = new DataColumn("ASSN_TRANS_UPDATE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_UPDATE_DATE);
			columnASSN_TRANS_SUBMIT_DATE = new DataColumn("ASSN_TRANS_SUBMIT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_SUBMIT_DATE);
			columnASSN_CHANGE_DATA = new DataColumn("ASSN_CHANGE_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnASSN_CHANGE_DATA);
			columnTASK_CHANGE_DATA = new DataColumn("TASK_CHANGE_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnTASK_CHANGE_DATA);
			columnASSN_TRANS_COMMENT = new DataColumn("ASSN_TRANS_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_COMMENT);
			columnASSN_TRANS_COMMENT_TYPE_ENUM = new DataColumn("ASSN_TRANS_COMMENT_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_COMMENT_TYPE_ENUM);
			columnASSN_TRANS_AUTHOR_RES_UID = new DataColumn("ASSN_TRANS_AUTHOR_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_AUTHOR_RES_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnRES_NAME_DELEGATEE = new DataColumn("RES_NAME_DELEGATEE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME_DELEGATEE);
			columnASSN_TRANS_DATE_ENTERED = new DataColumn("ASSN_TRANS_DATE_ENTERED", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_DATE_ENTERED);
			columnASSN_TRANS_DELEGATE_DATE = new DataColumn("ASSN_TRANS_DELEGATE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_DELEGATE_DATE);
			columnWASSN_UPDATE_TRACKING_MODE = new DataColumn("WASSN_UPDATE_TRACKING_MODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_TRACKING_MODE);
			columnASSN_TRANS_UID.AllowDBNull = false;
			columnASSN_TRANS_TYPE_ENUM.AllowDBNull = false;
			columnASSN_TRANS_ACTION_ENUM.AllowDBNull = false;
			columnASSN_TRANS_SUBMIT_DATE.AllowDBNull = false;
			columnASSN_TRANS_COMMENT.MaxLength = 1000;
			columnASSN_TRANS_COMMENT_TYPE_ENUM.AllowDBNull = false;
			columnRES_NAME.AllowDBNull = false;
			columnRES_NAME.MaxLength = 255;
			columnRES_NAME_DELEGATEE.MaxLength = 255;
			columnASSN_TRANS_DATE_ENTERED.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HistoryRow NewHistoryRow()
		{
			return (HistoryRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new HistoryRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(HistoryRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.HistoryRowChanged != null)
			{
				this.HistoryRowChanged(this, new HistoryRowChangeEvent((HistoryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.HistoryRowChanging != null)
			{
				this.HistoryRowChanging(this, new HistoryRowChangeEvent((HistoryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.HistoryRowDeleted != null)
			{
				this.HistoryRowDeleted(this, new HistoryRowChangeEvent((HistoryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.HistoryRowDeleting != null)
			{
				this.HistoryRowDeleting(this, new HistoryRowChangeEvent((HistoryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveHistoryRow(HistoryRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AssnHistoryDataSet assnHistoryDataSet = new AssnHistoryDataSet();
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
			xmlSchemaAttribute.FixedValue = assnHistoryDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "HistoryDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = assnHistoryDataSet.GetSchemaSerializable();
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
	public class CustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnMD_PROP_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_TYPE_ENUMColumn => columnMD_PROP_TYPE_ENUM;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow this[int index] => (CustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsDataTable()
		{
			base.TableName = "CustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldsDataTable(DataTable table)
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
		protected CustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCustomFieldsRow(CustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow AddCustomFieldsRow(Guid MD_PROP_UID, string MD_PROP_NAME, byte MD_PROP_TYPE_ENUM)
		{
			CustomFieldsRow customFieldsRow = (CustomFieldsRow)NewRow();
			object[] itemArray = new object[3] { MD_PROP_UID, MD_PROP_NAME, MD_PROP_TYPE_ENUM };
			customFieldsRow.ItemArray = itemArray;
			base.Rows.Add(customFieldsRow);
			return customFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow FindByMD_PROP_UID(Guid MD_PROP_UID)
		{
			return (CustomFieldsRow)base.Rows.Find(new object[1] { MD_PROP_UID });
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
			CustomFieldsDataTable customFieldsDataTable = (CustomFieldsDataTable)base.Clone();
			customFieldsDataTable.InitVars();
			return customFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnMD_PROP_TYPE_ENUM = base.Columns["MD_PROP_TYPE_ENUM"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnMD_PROP_TYPE_ENUM = new DataColumn("MD_PROP_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_TYPE_ENUM);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMD_PROP_UID }, isPrimaryKey: true));
			columnMD_PROP_UID.AllowDBNull = false;
			columnMD_PROP_UID.Unique = true;
			columnMD_PROP_NAME.AllowDBNull = false;
			columnMD_PROP_NAME.MaxLength = 255;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow NewCustomFieldsRow()
		{
			return (CustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CustomFieldsRowChanged != null)
			{
				this.CustomFieldsRowChanged(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CustomFieldsRowChanging != null)
			{
				this.CustomFieldsRowChanging(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CustomFieldsRowDeleted != null)
			{
				this.CustomFieldsRowDeleted(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CustomFieldsRowDeleting != null)
			{
				this.CustomFieldsRowDeleting(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCustomFieldsRow(CustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AssnHistoryDataSet assnHistoryDataSet = new AssnHistoryDataSet();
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
			xmlSchemaAttribute.FixedValue = assnHistoryDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = assnHistoryDataSet.GetSchemaSerializable();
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

	public class HistoryRow : DataRow
	{
		private HistoryDataTable tableHistory;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_TRANS_UID
		{
			get
			{
				return (Guid)base[tableHistory.ASSN_TRANS_UIDColumn];
			}
			set
			{
				base[tableHistory.ASSN_TRANS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_TRANS_TYPE_ENUM
		{
			get
			{
				return (byte)base[tableHistory.ASSN_TRANS_TYPE_ENUMColumn];
			}
			set
			{
				base[tableHistory.ASSN_TRANS_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_TRANS_ACTION_ENUM
		{
			get
			{
				return (byte)base[tableHistory.ASSN_TRANS_ACTION_ENUMColumn];
			}
			set
			{
				base[tableHistory.ASSN_TRANS_ACTION_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_TRANS_UPDATE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableHistory.ASSN_TRANS_UPDATE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_UPDATE_DATE' in table 'History' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHistory.ASSN_TRANS_UPDATE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_TRANS_SUBMIT_DATE
		{
			get
			{
				return (DateTime)base[tableHistory.ASSN_TRANS_SUBMIT_DATEColumn];
			}
			set
			{
				base[tableHistory.ASSN_TRANS_SUBMIT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] ASSN_CHANGE_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableHistory.ASSN_CHANGE_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CHANGE_DATA' in table 'History' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHistory.ASSN_CHANGE_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] TASK_CHANGE_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableHistory.TASK_CHANGE_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CHANGE_DATA' in table 'History' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHistory.TASK_CHANGE_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_TRANS_COMMENT
		{
			get
			{
				try
				{
					return (string)base[tableHistory.ASSN_TRANS_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_COMMENT' in table 'History' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHistory.ASSN_TRANS_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_TRANS_COMMENT_TYPE_ENUM
		{
			get
			{
				return (byte)base[tableHistory.ASSN_TRANS_COMMENT_TYPE_ENUMColumn];
			}
			set
			{
				base[tableHistory.ASSN_TRANS_COMMENT_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_TRANS_AUTHOR_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableHistory.ASSN_TRANS_AUTHOR_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_AUTHOR_RES_UID' in table 'History' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHistory.ASSN_TRANS_AUTHOR_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				return (string)base[tableHistory.RES_NAMEColumn];
			}
			set
			{
				base[tableHistory.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME_DELEGATEE
		{
			get
			{
				try
				{
					return (string)base[tableHistory.RES_NAME_DELEGATEEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME_DELEGATEE' in table 'History' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHistory.RES_NAME_DELEGATEEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_TRANS_DATE_ENTERED
		{
			get
			{
				return (DateTime)base[tableHistory.ASSN_TRANS_DATE_ENTEREDColumn];
			}
			set
			{
				base[tableHistory.ASSN_TRANS_DATE_ENTEREDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_TRANS_DELEGATE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableHistory.ASSN_TRANS_DELEGATE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_DELEGATE_DATE' in table 'History' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHistory.ASSN_TRANS_DELEGATE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_UPDATE_TRACKING_MODE
		{
			get
			{
				try
				{
					return (int)base[tableHistory.WASSN_UPDATE_TRACKING_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_TRACKING_MODE' in table 'History' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHistory.WASSN_UPDATE_TRACKING_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal HistoryRow(DataRowBuilder rb)
			: base(rb)
		{
			tableHistory = (HistoryDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_UPDATE_DATENull()
		{
			return IsNull(tableHistory.ASSN_TRANS_UPDATE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_UPDATE_DATENull()
		{
			base[tableHistory.ASSN_TRANS_UPDATE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CHANGE_DATANull()
		{
			return IsNull(tableHistory.ASSN_CHANGE_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CHANGE_DATANull()
		{
			base[tableHistory.ASSN_CHANGE_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CHANGE_DATANull()
		{
			return IsNull(tableHistory.TASK_CHANGE_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CHANGE_DATANull()
		{
			base[tableHistory.TASK_CHANGE_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_COMMENTNull()
		{
			return IsNull(tableHistory.ASSN_TRANS_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_COMMENTNull()
		{
			base[tableHistory.ASSN_TRANS_COMMENTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_AUTHOR_RES_UIDNull()
		{
			return IsNull(tableHistory.ASSN_TRANS_AUTHOR_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_AUTHOR_RES_UIDNull()
		{
			base[tableHistory.ASSN_TRANS_AUTHOR_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAME_DELEGATEENull()
		{
			return IsNull(tableHistory.RES_NAME_DELEGATEEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAME_DELEGATEENull()
		{
			base[tableHistory.RES_NAME_DELEGATEEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_DELEGATE_DATENull()
		{
			return IsNull(tableHistory.ASSN_TRANS_DELEGATE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_DELEGATE_DATENull()
		{
			base[tableHistory.ASSN_TRANS_DELEGATE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_TRACKING_MODENull()
		{
			return IsNull(tableHistory.WASSN_UPDATE_TRACKING_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_TRACKING_MODENull()
		{
			base[tableHistory.WASSN_UPDATE_TRACKING_MODEColumn] = Convert.DBNull;
		}
	}

	public class CustomFieldsRow : DataRow
	{
		private CustomFieldsDataTable tableCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				return (string)base[tableCustomFields.MD_PROP_NAMEColumn];
			}
			set
			{
				base[tableCustomFields.MD_PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte MD_PROP_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableCustomFields.MD_PROP_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_TYPE_ENUM' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCustomFields = (CustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_TYPE_ENUMNull()
		{
			return IsNull(tableCustomFields.MD_PROP_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_TYPE_ENUMNull()
		{
			base[tableCustomFields.MD_PROP_TYPE_ENUMColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class HistoryRowChangeEvent : EventArgs
	{
		private HistoryRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HistoryRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HistoryRowChangeEvent(HistoryRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CustomFieldsRowChangeEvent : EventArgs
	{
		private CustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRowChangeEvent(CustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private HistoryDataTable tableHistory;

	private CustomFieldsDataTable tableCustomFields;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public HistoryDataTable History => tableHistory;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CustomFieldsDataTable CustomFields => tableCustomFields;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(History, "ASSN_TRANS_UID", "ASSN_TRANS_AUTHOR_RES_UID", "TASK_CHANGE_DATA", "ASSN_TRANS_DATE_ENTERED", "ASSN_TRANS_UPDATE_DATE", "WASSN_UPDATE_TRACKING_MODE", "ASSN_TRANS_DELEGATE_DATE", "ASSN_TRANS_ACTION_ENUM", "RES_NAME_DELEGATEE", "ASSN_CHANGE_DATA", "RES_NAME", "ASSN_TRANS_COMMENT_TYPE_ENUM", "ASSN_TRANS_TYPE_ENUM", "ASSN_TRANS_COMMENT", "ASSN_TRANS_SUBMIT_DATE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CustomFields, "MD_PROP_TYPE_ENUM", "MD_PROP_NAME", "MD_PROP_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssnHistoryDataSet()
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
	protected AssnHistoryDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["History"] != null)
			{
				base.Tables.Add(new HistoryDataTable(dataSet.Tables["History"]));
			}
			if (dataSet.Tables["CustomFields"] != null)
			{
				base.Tables.Add(new CustomFieldsDataTable(dataSet.Tables["CustomFields"]));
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
		AssnHistoryDataSet assnHistoryDataSet = (AssnHistoryDataSet)base.Clone();
		assnHistoryDataSet.InitVars();
		assnHistoryDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return assnHistoryDataSet;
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
			if (dataSet.Tables["History"] != null)
			{
				base.Tables.Add(new HistoryDataTable(dataSet.Tables["History"]));
			}
			if (dataSet.Tables["CustomFields"] != null)
			{
				base.Tables.Add(new CustomFieldsDataTable(dataSet.Tables["CustomFields"]));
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
		tableHistory = (HistoryDataTable)base.Tables["History"];
		if (initTable && tableHistory != null)
		{
			tableHistory.InitVars();
		}
		tableCustomFields = (CustomFieldsDataTable)base.Tables["CustomFields"];
		if (initTable && tableCustomFields != null)
		{
			tableCustomFields.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "AssnHistoryDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/AssnHistoryDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableHistory = new HistoryDataTable();
		base.Tables.Add(tableHistory);
		tableCustomFields = new CustomFieldsDataTable();
		base.Tables.Add(tableCustomFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeHistory()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCustomFields()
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
		AssnHistoryDataSet assnHistoryDataSet = new AssnHistoryDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = assnHistoryDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = assnHistoryDataSet.GetSchemaSerializable();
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
