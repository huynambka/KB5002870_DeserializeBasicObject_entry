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
[XmlRoot("ViewFieldsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ViewFieldsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ViewFieldsRowChangeEventHandler(object sender, ViewFieldsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ViewFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWFIELD_UID;

		private DataColumn columnCONV_STRING;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnWFIELD_TEXTCONV_TYPE;

		private DataColumn columnWTABLE_UID;

		private DataColumn columnWFIELD_IS_CUSTOM_FIELD;

		private DataColumn columnWFIELD_NAME_SQL;

		private DataColumn columnWFIELD_IS_MULTI_VALUE;

		private DataColumn columnWFIELD_LOOKUP_TABLE_UID;

		private DataColumn columnWFIELD_IS_MULTILINE_TEXT;

		private DataColumn columnWFIELD_IN_PROJECT_VIEW;

		private DataColumn columnWFIELD_IN_PORTFOLIO_VIEW;

		private DataColumn columnWFIELD_IN_WEBCLIENT_VIEW;

		private DataColumn columnWFIELD_IN_RESPLAN_VIEW;

		private DataColumn columnWFIELD_IS_GANTT_DEFAULT;

		private DataColumn columnWFIELD_IS_ENTRES_FIELD;

		private DataColumn columnWFIELD_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_UIDColumn => columnWFIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CONV_STRINGColumn => columnCONV_STRING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_TEXTCONV_TYPEColumn => columnWFIELD_TEXTCONV_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WTABLE_UIDColumn => columnWTABLE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IS_CUSTOM_FIELDColumn => columnWFIELD_IS_CUSTOM_FIELD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_NAME_SQLColumn => columnWFIELD_NAME_SQL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IS_MULTI_VALUEColumn => columnWFIELD_IS_MULTI_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_LOOKUP_TABLE_UIDColumn => columnWFIELD_LOOKUP_TABLE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IS_MULTILINE_TEXTColumn => columnWFIELD_IS_MULTILINE_TEXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IN_PROJECT_VIEWColumn => columnWFIELD_IN_PROJECT_VIEW;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IN_PORTFOLIO_VIEWColumn => columnWFIELD_IN_PORTFOLIO_VIEW;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IN_WEBCLIENT_VIEWColumn => columnWFIELD_IN_WEBCLIENT_VIEW;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IN_RESPLAN_VIEWColumn => columnWFIELD_IN_RESPLAN_VIEW;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IS_GANTT_DEFAULTColumn => columnWFIELD_IS_GANTT_DEFAULT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IS_ENTRES_FIELDColumn => columnWFIELD_IS_ENTRES_FIELD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_GROUPColumn => columnWFIELD_GROUP;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewFieldsRow this[int index] => (ViewFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewFieldsRowChangeEventHandler ViewFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewFieldsRowChangeEventHandler ViewFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewFieldsRowChangeEventHandler ViewFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewFieldsRowChangeEventHandler ViewFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewFieldsDataTable()
		{
			base.TableName = "ViewFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ViewFieldsDataTable(DataTable table)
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
		protected ViewFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddViewFieldsRow(ViewFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewFieldsRow AddViewFieldsRow(Guid WFIELD_UID, string CONV_STRING, string MD_PROP_NAME, int WFIELD_TEXTCONV_TYPE, Guid WTABLE_UID, int WFIELD_IS_CUSTOM_FIELD, string WFIELD_NAME_SQL, bool WFIELD_IS_MULTI_VALUE, Guid WFIELD_LOOKUP_TABLE_UID, bool WFIELD_IS_MULTILINE_TEXT, int WFIELD_IN_PROJECT_VIEW, int WFIELD_IN_PORTFOLIO_VIEW, int WFIELD_IN_WEBCLIENT_VIEW, int WFIELD_IN_RESPLAN_VIEW, int WFIELD_IS_GANTT_DEFAULT, int WFIELD_IS_ENTRES_FIELD, int WFIELD_GROUP)
		{
			ViewFieldsRow viewFieldsRow = (ViewFieldsRow)NewRow();
			object[] itemArray = new object[17]
			{
				WFIELD_UID, CONV_STRING, MD_PROP_NAME, WFIELD_TEXTCONV_TYPE, WTABLE_UID, WFIELD_IS_CUSTOM_FIELD, WFIELD_NAME_SQL, WFIELD_IS_MULTI_VALUE, WFIELD_LOOKUP_TABLE_UID, WFIELD_IS_MULTILINE_TEXT,
				WFIELD_IN_PROJECT_VIEW, WFIELD_IN_PORTFOLIO_VIEW, WFIELD_IN_WEBCLIENT_VIEW, WFIELD_IN_RESPLAN_VIEW, WFIELD_IS_GANTT_DEFAULT, WFIELD_IS_ENTRES_FIELD, WFIELD_GROUP
			};
			viewFieldsRow.ItemArray = itemArray;
			base.Rows.Add(viewFieldsRow);
			return viewFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewFieldsRow FindByWFIELD_UID(Guid WFIELD_UID)
		{
			return (ViewFieldsRow)base.Rows.Find(new object[1] { WFIELD_UID });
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
			ViewFieldsDataTable viewFieldsDataTable = (ViewFieldsDataTable)base.Clone();
			viewFieldsDataTable.InitVars();
			return viewFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ViewFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWFIELD_UID = base.Columns["WFIELD_UID"];
			columnCONV_STRING = base.Columns["CONV_STRING"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnWFIELD_TEXTCONV_TYPE = base.Columns["WFIELD_TEXTCONV_TYPE"];
			columnWTABLE_UID = base.Columns["WTABLE_UID"];
			columnWFIELD_IS_CUSTOM_FIELD = base.Columns["WFIELD_IS_CUSTOM_FIELD"];
			columnWFIELD_NAME_SQL = base.Columns["WFIELD_NAME_SQL"];
			columnWFIELD_IS_MULTI_VALUE = base.Columns["WFIELD_IS_MULTI_VALUE"];
			columnWFIELD_LOOKUP_TABLE_UID = base.Columns["WFIELD_LOOKUP_TABLE_UID"];
			columnWFIELD_IS_MULTILINE_TEXT = base.Columns["WFIELD_IS_MULTILINE_TEXT"];
			columnWFIELD_IN_PROJECT_VIEW = base.Columns["WFIELD_IN_PROJECT_VIEW"];
			columnWFIELD_IN_PORTFOLIO_VIEW = base.Columns["WFIELD_IN_PORTFOLIO_VIEW"];
			columnWFIELD_IN_WEBCLIENT_VIEW = base.Columns["WFIELD_IN_WEBCLIENT_VIEW"];
			columnWFIELD_IN_RESPLAN_VIEW = base.Columns["WFIELD_IN_RESPLAN_VIEW"];
			columnWFIELD_IS_GANTT_DEFAULT = base.Columns["WFIELD_IS_GANTT_DEFAULT"];
			columnWFIELD_IS_ENTRES_FIELD = base.Columns["WFIELD_IS_ENTRES_FIELD"];
			columnWFIELD_GROUP = base.Columns["WFIELD_GROUP"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWFIELD_UID = new DataColumn("WFIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_UID);
			columnCONV_STRING = new DataColumn("CONV_STRING", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCONV_STRING);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnWFIELD_TEXTCONV_TYPE = new DataColumn("WFIELD_TEXTCONV_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_TEXTCONV_TYPE);
			columnWTABLE_UID = new DataColumn("WTABLE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWTABLE_UID);
			columnWFIELD_IS_CUSTOM_FIELD = new DataColumn("WFIELD_IS_CUSTOM_FIELD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IS_CUSTOM_FIELD);
			columnWFIELD_NAME_SQL = new DataColumn("WFIELD_NAME_SQL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_NAME_SQL);
			columnWFIELD_IS_MULTI_VALUE = new DataColumn("WFIELD_IS_MULTI_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IS_MULTI_VALUE);
			columnWFIELD_LOOKUP_TABLE_UID = new DataColumn("WFIELD_LOOKUP_TABLE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_LOOKUP_TABLE_UID);
			columnWFIELD_IS_MULTILINE_TEXT = new DataColumn("WFIELD_IS_MULTILINE_TEXT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IS_MULTILINE_TEXT);
			columnWFIELD_IN_PROJECT_VIEW = new DataColumn("WFIELD_IN_PROJECT_VIEW", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IN_PROJECT_VIEW);
			columnWFIELD_IN_PORTFOLIO_VIEW = new DataColumn("WFIELD_IN_PORTFOLIO_VIEW", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IN_PORTFOLIO_VIEW);
			columnWFIELD_IN_WEBCLIENT_VIEW = new DataColumn("WFIELD_IN_WEBCLIENT_VIEW", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IN_WEBCLIENT_VIEW);
			columnWFIELD_IN_RESPLAN_VIEW = new DataColumn("WFIELD_IN_RESPLAN_VIEW", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IN_RESPLAN_VIEW);
			columnWFIELD_IS_GANTT_DEFAULT = new DataColumn("WFIELD_IS_GANTT_DEFAULT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IS_GANTT_DEFAULT);
			columnWFIELD_IS_ENTRES_FIELD = new DataColumn("WFIELD_IS_ENTRES_FIELD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IS_ENTRES_FIELD);
			columnWFIELD_GROUP = new DataColumn("WFIELD_GROUP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_GROUP);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnWFIELD_UID }, isPrimaryKey: true));
			columnWFIELD_UID.AllowDBNull = false;
			columnWFIELD_UID.Unique = true;
			columnWFIELD_IS_MULTILINE_TEXT.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewFieldsRow NewViewFieldsRow()
		{
			return (ViewFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ViewFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ViewFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ViewFieldsRowChanged != null)
			{
				this.ViewFieldsRowChanged(this, new ViewFieldsRowChangeEvent((ViewFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ViewFieldsRowChanging != null)
			{
				this.ViewFieldsRowChanging(this, new ViewFieldsRowChangeEvent((ViewFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ViewFieldsRowDeleted != null)
			{
				this.ViewFieldsRowDeleted(this, new ViewFieldsRowChangeEvent((ViewFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ViewFieldsRowDeleting != null)
			{
				this.ViewFieldsRowDeleting(this, new ViewFieldsRowChangeEvent((ViewFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveViewFieldsRow(ViewFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ViewFieldsDataSet viewFieldsDataSet = new ViewFieldsDataSet();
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
			xmlSchemaAttribute.FixedValue = viewFieldsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ViewFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = viewFieldsDataSet.GetSchemaSerializable();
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

	public class ViewFieldsRow : DataRow
	{
		private ViewFieldsDataTable tableViewFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WFIELD_UID
		{
			get
			{
				return (Guid)base[tableViewFields.WFIELD_UIDColumn];
			}
			set
			{
				base[tableViewFields.WFIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CONV_STRING
		{
			get
			{
				try
				{
					return (string)base[tableViewFields.CONV_STRINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CONV_STRING' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.CONV_STRINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				try
				{
					return (string)base[tableViewFields.MD_PROP_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_NAME' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.MD_PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_TEXTCONV_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_TEXTCONV_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_TEXTCONV_TYPE' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_TEXTCONV_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WTABLE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableViewFields.WTABLE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WTABLE_UID' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WTABLE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_IS_CUSTOM_FIELD
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_IS_CUSTOM_FIELDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IS_CUSTOM_FIELD' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IS_CUSTOM_FIELDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WFIELD_NAME_SQL
		{
			get
			{
				try
				{
					return (string)base[tableViewFields.WFIELD_NAME_SQLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_NAME_SQL' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_NAME_SQLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WFIELD_IS_MULTI_VALUE
		{
			get
			{
				try
				{
					return (bool)base[tableViewFields.WFIELD_IS_MULTI_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IS_MULTI_VALUE' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IS_MULTI_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WFIELD_LOOKUP_TABLE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableViewFields.WFIELD_LOOKUP_TABLE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_LOOKUP_TABLE_UID' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_LOOKUP_TABLE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WFIELD_IS_MULTILINE_TEXT
		{
			get
			{
				try
				{
					return (bool)base[tableViewFields.WFIELD_IS_MULTILINE_TEXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IS_MULTILINE_TEXT' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IS_MULTILINE_TEXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_IN_PROJECT_VIEW
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_IN_PROJECT_VIEWColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IN_PROJECT_VIEW' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IN_PROJECT_VIEWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_IN_PORTFOLIO_VIEW
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_IN_PORTFOLIO_VIEWColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IN_PORTFOLIO_VIEW' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IN_PORTFOLIO_VIEWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_IN_WEBCLIENT_VIEW
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_IN_WEBCLIENT_VIEWColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IN_WEBCLIENT_VIEW' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IN_WEBCLIENT_VIEWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_IN_RESPLAN_VIEW
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_IN_RESPLAN_VIEWColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IN_RESPLAN_VIEW' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IN_RESPLAN_VIEWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_IS_GANTT_DEFAULT
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_IS_GANTT_DEFAULTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IS_GANTT_DEFAULT' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IS_GANTT_DEFAULTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_IS_ENTRES_FIELD
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_IS_ENTRES_FIELDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IS_ENTRES_FIELD' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_IS_ENTRES_FIELDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_GROUP
		{
			get
			{
				try
				{
					return (int)base[tableViewFields.WFIELD_GROUPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_GROUP' in table 'ViewFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewFields.WFIELD_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ViewFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableViewFields = (ViewFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCONV_STRINGNull()
		{
			return IsNull(tableViewFields.CONV_STRINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCONV_STRINGNull()
		{
			base[tableViewFields.CONV_STRINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_NAMENull()
		{
			return IsNull(tableViewFields.MD_PROP_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_NAMENull()
		{
			base[tableViewFields.MD_PROP_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_TEXTCONV_TYPENull()
		{
			return IsNull(tableViewFields.WFIELD_TEXTCONV_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_TEXTCONV_TYPENull()
		{
			base[tableViewFields.WFIELD_TEXTCONV_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWTABLE_UIDNull()
		{
			return IsNull(tableViewFields.WTABLE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWTABLE_UIDNull()
		{
			base[tableViewFields.WTABLE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IS_CUSTOM_FIELDNull()
		{
			return IsNull(tableViewFields.WFIELD_IS_CUSTOM_FIELDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IS_CUSTOM_FIELDNull()
		{
			base[tableViewFields.WFIELD_IS_CUSTOM_FIELDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_NAME_SQLNull()
		{
			return IsNull(tableViewFields.WFIELD_NAME_SQLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_NAME_SQLNull()
		{
			base[tableViewFields.WFIELD_NAME_SQLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IS_MULTI_VALUENull()
		{
			return IsNull(tableViewFields.WFIELD_IS_MULTI_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IS_MULTI_VALUENull()
		{
			base[tableViewFields.WFIELD_IS_MULTI_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_LOOKUP_TABLE_UIDNull()
		{
			return IsNull(tableViewFields.WFIELD_LOOKUP_TABLE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_LOOKUP_TABLE_UIDNull()
		{
			base[tableViewFields.WFIELD_LOOKUP_TABLE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IS_MULTILINE_TEXTNull()
		{
			return IsNull(tableViewFields.WFIELD_IS_MULTILINE_TEXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IS_MULTILINE_TEXTNull()
		{
			base[tableViewFields.WFIELD_IS_MULTILINE_TEXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IN_PROJECT_VIEWNull()
		{
			return IsNull(tableViewFields.WFIELD_IN_PROJECT_VIEWColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IN_PROJECT_VIEWNull()
		{
			base[tableViewFields.WFIELD_IN_PROJECT_VIEWColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IN_PORTFOLIO_VIEWNull()
		{
			return IsNull(tableViewFields.WFIELD_IN_PORTFOLIO_VIEWColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IN_PORTFOLIO_VIEWNull()
		{
			base[tableViewFields.WFIELD_IN_PORTFOLIO_VIEWColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IN_WEBCLIENT_VIEWNull()
		{
			return IsNull(tableViewFields.WFIELD_IN_WEBCLIENT_VIEWColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IN_WEBCLIENT_VIEWNull()
		{
			base[tableViewFields.WFIELD_IN_WEBCLIENT_VIEWColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IN_RESPLAN_VIEWNull()
		{
			return IsNull(tableViewFields.WFIELD_IN_RESPLAN_VIEWColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IN_RESPLAN_VIEWNull()
		{
			base[tableViewFields.WFIELD_IN_RESPLAN_VIEWColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IS_GANTT_DEFAULTNull()
		{
			return IsNull(tableViewFields.WFIELD_IS_GANTT_DEFAULTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IS_GANTT_DEFAULTNull()
		{
			base[tableViewFields.WFIELD_IS_GANTT_DEFAULTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IS_ENTRES_FIELDNull()
		{
			return IsNull(tableViewFields.WFIELD_IS_ENTRES_FIELDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IS_ENTRES_FIELDNull()
		{
			base[tableViewFields.WFIELD_IS_ENTRES_FIELDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_GROUPNull()
		{
			return IsNull(tableViewFields.WFIELD_GROUPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_GROUPNull()
		{
			base[tableViewFields.WFIELD_GROUPColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ViewFieldsRowChangeEvent : EventArgs
	{
		private ViewFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewFieldsRowChangeEvent(ViewFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ViewFieldsDataTable tableViewFields;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ViewFieldsDataTable ViewFields => tableViewFields;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ViewFields, "WTABLE_UID", "WFIELD_IN_PROJECT_VIEW", "CONV_STRING", "WFIELD_IS_CUSTOM_FIELD", "WFIELD_TEXTCONV_TYPE", "WFIELD_GROUP", "WFIELD_IS_GANTT_DEFAULT", "WFIELD_IN_RESPLAN_VIEW", "WFIELD_IN_WEBCLIENT_VIEW", "WFIELD_NAME_SQL", "WFIELD_IS_MULTILINE_TEXT", "WFIELD_IS_ENTRES_FIELD", "MD_PROP_NAME", "WFIELD_LOOKUP_TABLE_UID", "WFIELD_IN_PORTFOLIO_VIEW", "WFIELD_IS_MULTI_VALUE", "WFIELD_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ViewFieldsDataSet()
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
	protected ViewFieldsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ViewFields"] != null)
			{
				base.Tables.Add(new ViewFieldsDataTable(dataSet.Tables["ViewFields"]));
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
		ViewFieldsDataSet viewFieldsDataSet = (ViewFieldsDataSet)base.Clone();
		viewFieldsDataSet.InitVars();
		viewFieldsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return viewFieldsDataSet;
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
			if (dataSet.Tables["ViewFields"] != null)
			{
				base.Tables.Add(new ViewFieldsDataTable(dataSet.Tables["ViewFields"]));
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
		tableViewFields = (ViewFieldsDataTable)base.Tables["ViewFields"];
		if (initTable && tableViewFields != null)
		{
			tableViewFields.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ViewFieldsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ViewFieldsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableViewFields = new ViewFieldsDataTable();
		base.Tables.Add(tableViewFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeViewFields()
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
		ViewFieldsDataSet viewFieldsDataSet = new ViewFieldsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = viewFieldsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = viewFieldsDataSet.GetSchemaSerializable();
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
