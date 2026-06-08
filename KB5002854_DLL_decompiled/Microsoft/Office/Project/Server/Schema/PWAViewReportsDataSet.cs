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
[XmlRoot("PWAViewReportsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class PWAViewReportsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SecurityCategoryObjectsRowChangeEventHandler(object sender, SecurityCategoryObjectsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ViewReportsRowChangeEventHandler(object sender, ViewReportsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ViewReportFieldsRowChangeEventHandler(object sender, ViewReportFieldsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SecurityCategoryObjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWSEC_OBJ_TYPE_UID;

		private DataColumn columnWSEC_OBJ_UID;

		private DataColumn columnWSEC_CAT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_OBJ_TYPE_UIDColumn => columnWSEC_OBJ_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_OBJ_UIDColumn => columnWSEC_OBJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_NAMEColumn => columnWSEC_CAT_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryObjectsRow this[int index] => (SecurityCategoryObjectsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoryObjectsRowChangeEventHandler SecurityCategoryObjectsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoryObjectsRowChangeEventHandler SecurityCategoryObjectsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoryObjectsRowChangeEventHandler SecurityCategoryObjectsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoryObjectsRowChangeEventHandler SecurityCategoryObjectsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryObjectsDataTable()
		{
			base.TableName = "SecurityCategoryObjects";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityCategoryObjectsDataTable(DataTable table)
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
		protected SecurityCategoryObjectsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSecurityCategoryObjectsRow(SecurityCategoryObjectsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryObjectsRow AddSecurityCategoryObjectsRow(Guid WSEC_CAT_UID, Guid WSEC_OBJ_TYPE_UID, Guid WSEC_OBJ_UID, string WSEC_CAT_NAME)
		{
			SecurityCategoryObjectsRow securityCategoryObjectsRow = (SecurityCategoryObjectsRow)NewRow();
			object[] itemArray = new object[4] { WSEC_CAT_UID, WSEC_OBJ_TYPE_UID, WSEC_OBJ_UID, WSEC_CAT_NAME };
			securityCategoryObjectsRow.ItemArray = itemArray;
			base.Rows.Add(securityCategoryObjectsRow);
			return securityCategoryObjectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryObjectsRow FindByWSEC_CAT_UIDWSEC_OBJ_TYPE_UIDWSEC_OBJ_UID(Guid WSEC_CAT_UID, Guid WSEC_OBJ_TYPE_UID, Guid WSEC_OBJ_UID)
		{
			return (SecurityCategoryObjectsRow)base.Rows.Find(new object[3] { WSEC_CAT_UID, WSEC_OBJ_TYPE_UID, WSEC_OBJ_UID });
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
			SecurityCategoryObjectsDataTable securityCategoryObjectsDataTable = (SecurityCategoryObjectsDataTable)base.Clone();
			securityCategoryObjectsDataTable.InitVars();
			return securityCategoryObjectsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SecurityCategoryObjectsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWSEC_OBJ_TYPE_UID = base.Columns["WSEC_OBJ_TYPE_UID"];
			columnWSEC_OBJ_UID = base.Columns["WSEC_OBJ_UID"];
			columnWSEC_CAT_NAME = base.Columns["WSEC_CAT_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWSEC_OBJ_TYPE_UID = new DataColumn("WSEC_OBJ_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_OBJ_TYPE_UID);
			columnWSEC_OBJ_UID = new DataColumn("WSEC_OBJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_OBJ_UID);
			columnWSEC_CAT_NAME = new DataColumn("WSEC_CAT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_NAME);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[3] { columnWSEC_CAT_UID, columnWSEC_OBJ_TYPE_UID, columnWSEC_OBJ_UID }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnWSEC_OBJ_TYPE_UID.AllowDBNull = false;
			columnWSEC_OBJ_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryObjectsRow NewSecurityCategoryObjectsRow()
		{
			return (SecurityCategoryObjectsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SecurityCategoryObjectsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SecurityCategoryObjectsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SecurityCategoryObjectsRowChanged != null)
			{
				this.SecurityCategoryObjectsRowChanged(this, new SecurityCategoryObjectsRowChangeEvent((SecurityCategoryObjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SecurityCategoryObjectsRowChanging != null)
			{
				this.SecurityCategoryObjectsRowChanging(this, new SecurityCategoryObjectsRowChangeEvent((SecurityCategoryObjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SecurityCategoryObjectsRowDeleted != null)
			{
				this.SecurityCategoryObjectsRowDeleted(this, new SecurityCategoryObjectsRowChangeEvent((SecurityCategoryObjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SecurityCategoryObjectsRowDeleting != null)
			{
				this.SecurityCategoryObjectsRowDeleting(this, new SecurityCategoryObjectsRowChangeEvent((SecurityCategoryObjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSecurityCategoryObjectsRow(SecurityCategoryObjectsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PWAViewReportsDataSet pWAViewReportsDataSet = new PWAViewReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = pWAViewReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SecurityCategoryObjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = pWAViewReportsDataSet.GetSchemaSerializable();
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
	public class ViewReportsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWVIEW_UID;

		private DataColumn columnWVIEW_NAME;

		private DataColumn columnWVIEW_DESCRIPTION;

		private DataColumn columnWVIEW_TYPE;

		private DataColumn columnWVIEW_DISPLAY_TYPE;

		private DataColumn columnWGANTT_SCHEME_UID;

		private DataColumn columnWTABLE_UID;

		private DataColumn columnWVIEW_FILTER;

		private DataColumn columnWVIEW_PATH;

		private DataColumn columnWGROUP_SCHEME_UID;

		private DataColumn columnWVIEW_TIMESTAMP;

		private DataColumn columnWVIEW_GROUPING_SORTING_PARAMS;

		private DataColumn columnWVIEW_FILTER_BY_RBS;

		private DataColumn columnWVIEW_OUTLINE_LEVEL;

		private DataColumn columnWVIEW_SPLITTER_POS;

		private DataColumn columnWVIEW_DEFAULT_LAYOUT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_UIDColumn => columnWVIEW_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_NAMEColumn => columnWVIEW_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_DESCRIPTIONColumn => columnWVIEW_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_TYPEColumn => columnWVIEW_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_DISPLAY_TYPEColumn => columnWVIEW_DISPLAY_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_SCHEME_UIDColumn => columnWGANTT_SCHEME_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WTABLE_UIDColumn => columnWTABLE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_FILTERColumn => columnWVIEW_FILTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_PATHColumn => columnWVIEW_PATH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_SCHEME_UIDColumn => columnWGROUP_SCHEME_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_TIMESTAMPColumn => columnWVIEW_TIMESTAMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_GROUPING_SORTING_PARAMSColumn => columnWVIEW_GROUPING_SORTING_PARAMS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_FILTER_BY_RBSColumn => columnWVIEW_FILTER_BY_RBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_OUTLINE_LEVELColumn => columnWVIEW_OUTLINE_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_SPLITTER_POSColumn => columnWVIEW_SPLITTER_POS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_DEFAULT_LAYOUTColumn => columnWVIEW_DEFAULT_LAYOUT;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportsRow this[int index] => (ViewReportsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewReportsRowChangeEventHandler ViewReportsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewReportsRowChangeEventHandler ViewReportsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewReportsRowChangeEventHandler ViewReportsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewReportsRowChangeEventHandler ViewReportsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportsDataTable()
		{
			base.TableName = "ViewReports";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ViewReportsDataTable(DataTable table)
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
		protected ViewReportsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddViewReportsRow(ViewReportsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportsRow AddViewReportsRow(Guid WVIEW_UID, string WVIEW_NAME, string WVIEW_DESCRIPTION, int WVIEW_TYPE, int WVIEW_DISPLAY_TYPE, Guid WGANTT_SCHEME_UID, Guid WTABLE_UID, string WVIEW_FILTER, string WVIEW_PATH, Guid WGROUP_SCHEME_UID, Guid WVIEW_TIMESTAMP, string WVIEW_GROUPING_SORTING_PARAMS, byte WVIEW_FILTER_BY_RBS, short WVIEW_OUTLINE_LEVEL, int WVIEW_SPLITTER_POS, short WVIEW_DEFAULT_LAYOUT)
		{
			ViewReportsRow viewReportsRow = (ViewReportsRow)NewRow();
			object[] itemArray = new object[16]
			{
				WVIEW_UID, WVIEW_NAME, WVIEW_DESCRIPTION, WVIEW_TYPE, WVIEW_DISPLAY_TYPE, WGANTT_SCHEME_UID, WTABLE_UID, WVIEW_FILTER, WVIEW_PATH, WGROUP_SCHEME_UID,
				WVIEW_TIMESTAMP, WVIEW_GROUPING_SORTING_PARAMS, WVIEW_FILTER_BY_RBS, WVIEW_OUTLINE_LEVEL, WVIEW_SPLITTER_POS, WVIEW_DEFAULT_LAYOUT
			};
			viewReportsRow.ItemArray = itemArray;
			base.Rows.Add(viewReportsRow);
			return viewReportsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportsRow FindByWVIEW_UID(Guid WVIEW_UID)
		{
			return (ViewReportsRow)base.Rows.Find(new object[1] { WVIEW_UID });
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
			ViewReportsDataTable viewReportsDataTable = (ViewReportsDataTable)base.Clone();
			viewReportsDataTable.InitVars();
			return viewReportsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ViewReportsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWVIEW_UID = base.Columns["WVIEW_UID"];
			columnWVIEW_NAME = base.Columns["WVIEW_NAME"];
			columnWVIEW_DESCRIPTION = base.Columns["WVIEW_DESCRIPTION"];
			columnWVIEW_TYPE = base.Columns["WVIEW_TYPE"];
			columnWVIEW_DISPLAY_TYPE = base.Columns["WVIEW_DISPLAY_TYPE"];
			columnWGANTT_SCHEME_UID = base.Columns["WGANTT_SCHEME_UID"];
			columnWTABLE_UID = base.Columns["WTABLE_UID"];
			columnWVIEW_FILTER = base.Columns["WVIEW_FILTER"];
			columnWVIEW_PATH = base.Columns["WVIEW_PATH"];
			columnWGROUP_SCHEME_UID = base.Columns["WGROUP_SCHEME_UID"];
			columnWVIEW_TIMESTAMP = base.Columns["WVIEW_TIMESTAMP"];
			columnWVIEW_GROUPING_SORTING_PARAMS = base.Columns["WVIEW_GROUPING_SORTING_PARAMS"];
			columnWVIEW_FILTER_BY_RBS = base.Columns["WVIEW_FILTER_BY_RBS"];
			columnWVIEW_OUTLINE_LEVEL = base.Columns["WVIEW_OUTLINE_LEVEL"];
			columnWVIEW_SPLITTER_POS = base.Columns["WVIEW_SPLITTER_POS"];
			columnWVIEW_DEFAULT_LAYOUT = base.Columns["WVIEW_DEFAULT_LAYOUT"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWVIEW_UID = new DataColumn("WVIEW_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_UID);
			columnWVIEW_NAME = new DataColumn("WVIEW_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_NAME);
			columnWVIEW_DESCRIPTION = new DataColumn("WVIEW_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_DESCRIPTION);
			columnWVIEW_TYPE = new DataColumn("WVIEW_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_TYPE);
			columnWVIEW_DISPLAY_TYPE = new DataColumn("WVIEW_DISPLAY_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_DISPLAY_TYPE);
			columnWGANTT_SCHEME_UID = new DataColumn("WGANTT_SCHEME_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_SCHEME_UID);
			columnWTABLE_UID = new DataColumn("WTABLE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWTABLE_UID);
			columnWVIEW_FILTER = new DataColumn("WVIEW_FILTER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_FILTER);
			columnWVIEW_PATH = new DataColumn("WVIEW_PATH", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_PATH);
			columnWGROUP_SCHEME_UID = new DataColumn("WGROUP_SCHEME_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_SCHEME_UID);
			columnWVIEW_TIMESTAMP = new DataColumn("WVIEW_TIMESTAMP", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_TIMESTAMP);
			columnWVIEW_GROUPING_SORTING_PARAMS = new DataColumn("WVIEW_GROUPING_SORTING_PARAMS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_GROUPING_SORTING_PARAMS);
			columnWVIEW_FILTER_BY_RBS = new DataColumn("WVIEW_FILTER_BY_RBS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_FILTER_BY_RBS);
			columnWVIEW_OUTLINE_LEVEL = new DataColumn("WVIEW_OUTLINE_LEVEL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_OUTLINE_LEVEL);
			columnWVIEW_SPLITTER_POS = new DataColumn("WVIEW_SPLITTER_POS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_SPLITTER_POS);
			columnWVIEW_DEFAULT_LAYOUT = new DataColumn("WVIEW_DEFAULT_LAYOUT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_DEFAULT_LAYOUT);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnWVIEW_UID }, isPrimaryKey: true));
			columnWVIEW_UID.AllowDBNull = false;
			columnWVIEW_UID.Unique = true;
			columnWVIEW_NAME.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportsRow NewViewReportsRow()
		{
			return (ViewReportsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ViewReportsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ViewReportsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ViewReportsRowChanged != null)
			{
				this.ViewReportsRowChanged(this, new ViewReportsRowChangeEvent((ViewReportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ViewReportsRowChanging != null)
			{
				this.ViewReportsRowChanging(this, new ViewReportsRowChangeEvent((ViewReportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ViewReportsRowDeleted != null)
			{
				this.ViewReportsRowDeleted(this, new ViewReportsRowChangeEvent((ViewReportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ViewReportsRowDeleting != null)
			{
				this.ViewReportsRowDeleting(this, new ViewReportsRowChangeEvent((ViewReportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveViewReportsRow(ViewReportsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PWAViewReportsDataSet pWAViewReportsDataSet = new PWAViewReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = pWAViewReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ViewReportsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = pWAViewReportsDataSet.GetSchemaSerializable();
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
	public class ViewReportFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWFIELD_UID;

		private DataColumn columnWVIEW_UID;

		private DataColumn columnWVIEW_FIELD_ORDER;

		private DataColumn columnWVIEW_FIELD_WIDTH;

		private DataColumn columnWVIEW_FIELD_AUTOSIZE;

		private DataColumn columnWVIEW_FIELD_CUSTOM_LABEL;

		private DataColumn columnWVIEW_FIELD_IS_READ_ONLY;

		private DataColumn columnCONV_STRING;

		private DataColumn columnWFIELD_TEXTCONV_TYPE;

		private DataColumn columnWFIELD_NAME_SQL;

		private DataColumn columnWFIELD_NAME_CONV_VALUE;

		private DataColumn columnWFIELD_IS_CUSTOM_FIELD;

		private DataColumn columnWFIELD_IS_FORMULA;

		private DataColumn columnWFIELD_GROUP;

		private DataColumn columnWFIELD_IS_MULTI_VALUE;

		private DataColumn columnWFIELD_LOOKUP_TABLE_UID;

		private DataColumn columnWVIEW_FIELD_IS_HIDDEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_UIDColumn => columnWFIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_UIDColumn => columnWVIEW_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_FIELD_ORDERColumn => columnWVIEW_FIELD_ORDER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_FIELD_WIDTHColumn => columnWVIEW_FIELD_WIDTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_FIELD_AUTOSIZEColumn => columnWVIEW_FIELD_AUTOSIZE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_FIELD_CUSTOM_LABELColumn => columnWVIEW_FIELD_CUSTOM_LABEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_FIELD_IS_READ_ONLYColumn => columnWVIEW_FIELD_IS_READ_ONLY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CONV_STRINGColumn => columnCONV_STRING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_TEXTCONV_TYPEColumn => columnWFIELD_TEXTCONV_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_NAME_SQLColumn => columnWFIELD_NAME_SQL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_NAME_CONV_VALUEColumn => columnWFIELD_NAME_CONV_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IS_CUSTOM_FIELDColumn => columnWFIELD_IS_CUSTOM_FIELD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IS_FORMULAColumn => columnWFIELD_IS_FORMULA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_GROUPColumn => columnWFIELD_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_IS_MULTI_VALUEColumn => columnWFIELD_IS_MULTI_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_LOOKUP_TABLE_UIDColumn => columnWFIELD_LOOKUP_TABLE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WVIEW_FIELD_IS_HIDDENColumn => columnWVIEW_FIELD_IS_HIDDEN;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportFieldsRow this[int index] => (ViewReportFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewReportFieldsRowChangeEventHandler ViewReportFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewReportFieldsRowChangeEventHandler ViewReportFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewReportFieldsRowChangeEventHandler ViewReportFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ViewReportFieldsRowChangeEventHandler ViewReportFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportFieldsDataTable()
		{
			base.TableName = "ViewReportFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ViewReportFieldsDataTable(DataTable table)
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
		protected ViewReportFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddViewReportFieldsRow(ViewReportFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportFieldsRow AddViewReportFieldsRow(Guid WFIELD_UID, Guid WVIEW_UID, int WVIEW_FIELD_ORDER, int WVIEW_FIELD_WIDTH, byte WVIEW_FIELD_AUTOSIZE, string WVIEW_FIELD_CUSTOM_LABEL, byte WVIEW_FIELD_IS_READ_ONLY, string CONV_STRING, int WFIELD_TEXTCONV_TYPE, string WFIELD_NAME_SQL, int WFIELD_NAME_CONV_VALUE, int WFIELD_IS_CUSTOM_FIELD, int WFIELD_IS_FORMULA, byte WFIELD_GROUP, bool WFIELD_IS_MULTI_VALUE, Guid WFIELD_LOOKUP_TABLE_UID, bool WVIEW_FIELD_IS_HIDDEN)
		{
			ViewReportFieldsRow viewReportFieldsRow = (ViewReportFieldsRow)NewRow();
			object[] itemArray = new object[17]
			{
				WFIELD_UID, WVIEW_UID, WVIEW_FIELD_ORDER, WVIEW_FIELD_WIDTH, WVIEW_FIELD_AUTOSIZE, WVIEW_FIELD_CUSTOM_LABEL, WVIEW_FIELD_IS_READ_ONLY, CONV_STRING, WFIELD_TEXTCONV_TYPE, WFIELD_NAME_SQL,
				WFIELD_NAME_CONV_VALUE, WFIELD_IS_CUSTOM_FIELD, WFIELD_IS_FORMULA, WFIELD_GROUP, WFIELD_IS_MULTI_VALUE, WFIELD_LOOKUP_TABLE_UID, WVIEW_FIELD_IS_HIDDEN
			};
			viewReportFieldsRow.ItemArray = itemArray;
			base.Rows.Add(viewReportFieldsRow);
			return viewReportFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportFieldsRow FindByWFIELD_UIDWVIEW_UID(Guid WFIELD_UID, Guid WVIEW_UID)
		{
			return (ViewReportFieldsRow)base.Rows.Find(new object[2] { WFIELD_UID, WVIEW_UID });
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
			ViewReportFieldsDataTable viewReportFieldsDataTable = (ViewReportFieldsDataTable)base.Clone();
			viewReportFieldsDataTable.InitVars();
			return viewReportFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ViewReportFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWFIELD_UID = base.Columns["WFIELD_UID"];
			columnWVIEW_UID = base.Columns["WVIEW_UID"];
			columnWVIEW_FIELD_ORDER = base.Columns["WVIEW_FIELD_ORDER"];
			columnWVIEW_FIELD_WIDTH = base.Columns["WVIEW_FIELD_WIDTH"];
			columnWVIEW_FIELD_AUTOSIZE = base.Columns["WVIEW_FIELD_AUTOSIZE"];
			columnWVIEW_FIELD_CUSTOM_LABEL = base.Columns["WVIEW_FIELD_CUSTOM_LABEL"];
			columnWVIEW_FIELD_IS_READ_ONLY = base.Columns["WVIEW_FIELD_IS_READ_ONLY"];
			columnCONV_STRING = base.Columns["CONV_STRING"];
			columnWFIELD_TEXTCONV_TYPE = base.Columns["WFIELD_TEXTCONV_TYPE"];
			columnWFIELD_NAME_SQL = base.Columns["WFIELD_NAME_SQL"];
			columnWFIELD_NAME_CONV_VALUE = base.Columns["WFIELD_NAME_CONV_VALUE"];
			columnWFIELD_IS_CUSTOM_FIELD = base.Columns["WFIELD_IS_CUSTOM_FIELD"];
			columnWFIELD_IS_FORMULA = base.Columns["WFIELD_IS_FORMULA"];
			columnWFIELD_GROUP = base.Columns["WFIELD_GROUP"];
			columnWFIELD_IS_MULTI_VALUE = base.Columns["WFIELD_IS_MULTI_VALUE"];
			columnWFIELD_LOOKUP_TABLE_UID = base.Columns["WFIELD_LOOKUP_TABLE_UID"];
			columnWVIEW_FIELD_IS_HIDDEN = base.Columns["WVIEW_FIELD_IS_HIDDEN"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWFIELD_UID = new DataColumn("WFIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_UID);
			columnWVIEW_UID = new DataColumn("WVIEW_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_UID);
			columnWVIEW_FIELD_ORDER = new DataColumn("WVIEW_FIELD_ORDER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_FIELD_ORDER);
			columnWVIEW_FIELD_WIDTH = new DataColumn("WVIEW_FIELD_WIDTH", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_FIELD_WIDTH);
			columnWVIEW_FIELD_AUTOSIZE = new DataColumn("WVIEW_FIELD_AUTOSIZE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_FIELD_AUTOSIZE);
			columnWVIEW_FIELD_CUSTOM_LABEL = new DataColumn("WVIEW_FIELD_CUSTOM_LABEL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_FIELD_CUSTOM_LABEL);
			columnWVIEW_FIELD_IS_READ_ONLY = new DataColumn("WVIEW_FIELD_IS_READ_ONLY", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_FIELD_IS_READ_ONLY);
			columnCONV_STRING = new DataColumn("CONV_STRING", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCONV_STRING);
			columnWFIELD_TEXTCONV_TYPE = new DataColumn("WFIELD_TEXTCONV_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_TEXTCONV_TYPE);
			columnWFIELD_NAME_SQL = new DataColumn("WFIELD_NAME_SQL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_NAME_SQL);
			columnWFIELD_NAME_CONV_VALUE = new DataColumn("WFIELD_NAME_CONV_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_NAME_CONV_VALUE);
			columnWFIELD_IS_CUSTOM_FIELD = new DataColumn("WFIELD_IS_CUSTOM_FIELD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IS_CUSTOM_FIELD);
			columnWFIELD_IS_FORMULA = new DataColumn("WFIELD_IS_FORMULA", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IS_FORMULA);
			columnWFIELD_GROUP = new DataColumn("WFIELD_GROUP", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_GROUP);
			columnWFIELD_IS_MULTI_VALUE = new DataColumn("WFIELD_IS_MULTI_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_IS_MULTI_VALUE);
			columnWFIELD_LOOKUP_TABLE_UID = new DataColumn("WFIELD_LOOKUP_TABLE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_LOOKUP_TABLE_UID);
			columnWVIEW_FIELD_IS_HIDDEN = new DataColumn("WVIEW_FIELD_IS_HIDDEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWVIEW_FIELD_IS_HIDDEN);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnWFIELD_UID, columnWVIEW_UID }, isPrimaryKey: true));
			columnWFIELD_UID.AllowDBNull = false;
			columnWVIEW_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportFieldsRow NewViewReportFieldsRow()
		{
			return (ViewReportFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ViewReportFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ViewReportFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ViewReportFieldsRowChanged != null)
			{
				this.ViewReportFieldsRowChanged(this, new ViewReportFieldsRowChangeEvent((ViewReportFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ViewReportFieldsRowChanging != null)
			{
				this.ViewReportFieldsRowChanging(this, new ViewReportFieldsRowChangeEvent((ViewReportFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ViewReportFieldsRowDeleted != null)
			{
				this.ViewReportFieldsRowDeleted(this, new ViewReportFieldsRowChangeEvent((ViewReportFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ViewReportFieldsRowDeleting != null)
			{
				this.ViewReportFieldsRowDeleting(this, new ViewReportFieldsRowChangeEvent((ViewReportFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveViewReportFieldsRow(ViewReportFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PWAViewReportsDataSet pWAViewReportsDataSet = new PWAViewReportsDataSet();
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
			xmlSchemaAttribute.FixedValue = pWAViewReportsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ViewReportFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = pWAViewReportsDataSet.GetSchemaSerializable();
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

	public class SecurityCategoryObjectsRow : DataRow
	{
		private SecurityCategoryObjectsDataTable tableSecurityCategoryObjects;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableSecurityCategoryObjects.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableSecurityCategoryObjects.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_OBJ_TYPE_UID
		{
			get
			{
				return (Guid)base[tableSecurityCategoryObjects.WSEC_OBJ_TYPE_UIDColumn];
			}
			set
			{
				base[tableSecurityCategoryObjects.WSEC_OBJ_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_OBJ_UID
		{
			get
			{
				return (Guid)base[tableSecurityCategoryObjects.WSEC_OBJ_UIDColumn];
			}
			set
			{
				base[tableSecurityCategoryObjects.WSEC_OBJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSEC_CAT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSecurityCategoryObjects.WSEC_CAT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSEC_CAT_NAME' in table 'SecurityCategoryObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSecurityCategoryObjects.WSEC_CAT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityCategoryObjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSecurityCategoryObjects = (SecurityCategoryObjectsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSEC_CAT_NAMENull()
		{
			return IsNull(tableSecurityCategoryObjects.WSEC_CAT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSEC_CAT_NAMENull()
		{
			base[tableSecurityCategoryObjects.WSEC_CAT_NAMEColumn] = Convert.DBNull;
		}
	}

	public class ViewReportsRow : DataRow
	{
		private ViewReportsDataTable tableViewReports;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WVIEW_UID
		{
			get
			{
				return (Guid)base[tableViewReports.WVIEW_UIDColumn];
			}
			set
			{
				base[tableViewReports.WVIEW_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WVIEW_NAME
		{
			get
			{
				return (string)base[tableViewReports.WVIEW_NAMEColumn];
			}
			set
			{
				base[tableViewReports.WVIEW_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WVIEW_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableViewReports.WVIEW_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_DESCRIPTION' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WVIEW_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableViewReports.WVIEW_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_TYPE' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WVIEW_DISPLAY_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableViewReports.WVIEW_DISPLAY_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_DISPLAY_TYPE' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_DISPLAY_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WGANTT_SCHEME_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableViewReports.WGANTT_SCHEME_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_SCHEME_UID' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WGANTT_SCHEME_UIDColumn] = value;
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
					return (Guid)base[tableViewReports.WTABLE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WTABLE_UID' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WTABLE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WVIEW_FILTER
		{
			get
			{
				try
				{
					return (string)base[tableViewReports.WVIEW_FILTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_FILTER' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_FILTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WVIEW_PATH
		{
			get
			{
				try
				{
					return (string)base[tableViewReports.WVIEW_PATHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_PATH' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_PATHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WGROUP_SCHEME_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableViewReports.WGROUP_SCHEME_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_SCHEME_UID' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WGROUP_SCHEME_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WVIEW_TIMESTAMP
		{
			get
			{
				try
				{
					return (Guid)base[tableViewReports.WVIEW_TIMESTAMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_TIMESTAMP' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_TIMESTAMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WVIEW_GROUPING_SORTING_PARAMS
		{
			get
			{
				try
				{
					return (string)base[tableViewReports.WVIEW_GROUPING_SORTING_PARAMSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_GROUPING_SORTING_PARAMS' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_GROUPING_SORTING_PARAMSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WVIEW_FILTER_BY_RBS
		{
			get
			{
				try
				{
					return (byte)base[tableViewReports.WVIEW_FILTER_BY_RBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_FILTER_BY_RBS' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_FILTER_BY_RBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short WVIEW_OUTLINE_LEVEL
		{
			get
			{
				try
				{
					return (short)base[tableViewReports.WVIEW_OUTLINE_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_OUTLINE_LEVEL' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_OUTLINE_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WVIEW_SPLITTER_POS
		{
			get
			{
				try
				{
					return (int)base[tableViewReports.WVIEW_SPLITTER_POSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_SPLITTER_POS' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_SPLITTER_POSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short WVIEW_DEFAULT_LAYOUT
		{
			get
			{
				try
				{
					return (short)base[tableViewReports.WVIEW_DEFAULT_LAYOUTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_DEFAULT_LAYOUT' in table 'ViewReports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReports.WVIEW_DEFAULT_LAYOUTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ViewReportsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableViewReports = (ViewReportsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_DESCRIPTIONNull()
		{
			return IsNull(tableViewReports.WVIEW_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_DESCRIPTIONNull()
		{
			base[tableViewReports.WVIEW_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_TYPENull()
		{
			return IsNull(tableViewReports.WVIEW_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_TYPENull()
		{
			base[tableViewReports.WVIEW_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_DISPLAY_TYPENull()
		{
			return IsNull(tableViewReports.WVIEW_DISPLAY_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_DISPLAY_TYPENull()
		{
			base[tableViewReports.WVIEW_DISPLAY_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_SCHEME_UIDNull()
		{
			return IsNull(tableViewReports.WGANTT_SCHEME_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_SCHEME_UIDNull()
		{
			base[tableViewReports.WGANTT_SCHEME_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWTABLE_UIDNull()
		{
			return IsNull(tableViewReports.WTABLE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWTABLE_UIDNull()
		{
			base[tableViewReports.WTABLE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_FILTERNull()
		{
			return IsNull(tableViewReports.WVIEW_FILTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_FILTERNull()
		{
			base[tableViewReports.WVIEW_FILTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_PATHNull()
		{
			return IsNull(tableViewReports.WVIEW_PATHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_PATHNull()
		{
			base[tableViewReports.WVIEW_PATHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_SCHEME_UIDNull()
		{
			return IsNull(tableViewReports.WGROUP_SCHEME_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_SCHEME_UIDNull()
		{
			base[tableViewReports.WGROUP_SCHEME_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_TIMESTAMPNull()
		{
			return IsNull(tableViewReports.WVIEW_TIMESTAMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_TIMESTAMPNull()
		{
			base[tableViewReports.WVIEW_TIMESTAMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_GROUPING_SORTING_PARAMSNull()
		{
			return IsNull(tableViewReports.WVIEW_GROUPING_SORTING_PARAMSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_GROUPING_SORTING_PARAMSNull()
		{
			base[tableViewReports.WVIEW_GROUPING_SORTING_PARAMSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_FILTER_BY_RBSNull()
		{
			return IsNull(tableViewReports.WVIEW_FILTER_BY_RBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_FILTER_BY_RBSNull()
		{
			base[tableViewReports.WVIEW_FILTER_BY_RBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_OUTLINE_LEVELNull()
		{
			return IsNull(tableViewReports.WVIEW_OUTLINE_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_OUTLINE_LEVELNull()
		{
			base[tableViewReports.WVIEW_OUTLINE_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_SPLITTER_POSNull()
		{
			return IsNull(tableViewReports.WVIEW_SPLITTER_POSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_SPLITTER_POSNull()
		{
			base[tableViewReports.WVIEW_SPLITTER_POSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_DEFAULT_LAYOUTNull()
		{
			return IsNull(tableViewReports.WVIEW_DEFAULT_LAYOUTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_DEFAULT_LAYOUTNull()
		{
			base[tableViewReports.WVIEW_DEFAULT_LAYOUTColumn] = Convert.DBNull;
		}
	}

	public class ViewReportFieldsRow : DataRow
	{
		private ViewReportFieldsDataTable tableViewReportFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WFIELD_UID
		{
			get
			{
				return (Guid)base[tableViewReportFields.WFIELD_UIDColumn];
			}
			set
			{
				base[tableViewReportFields.WFIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WVIEW_UID
		{
			get
			{
				return (Guid)base[tableViewReportFields.WVIEW_UIDColumn];
			}
			set
			{
				base[tableViewReportFields.WVIEW_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WVIEW_FIELD_ORDER
		{
			get
			{
				try
				{
					return (int)base[tableViewReportFields.WVIEW_FIELD_ORDERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_FIELD_ORDER' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WVIEW_FIELD_ORDERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WVIEW_FIELD_WIDTH
		{
			get
			{
				try
				{
					return (int)base[tableViewReportFields.WVIEW_FIELD_WIDTHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_FIELD_WIDTH' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WVIEW_FIELD_WIDTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WVIEW_FIELD_AUTOSIZE
		{
			get
			{
				try
				{
					return (byte)base[tableViewReportFields.WVIEW_FIELD_AUTOSIZEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_FIELD_AUTOSIZE' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WVIEW_FIELD_AUTOSIZEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WVIEW_FIELD_CUSTOM_LABEL
		{
			get
			{
				try
				{
					return (string)base[tableViewReportFields.WVIEW_FIELD_CUSTOM_LABELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_FIELD_CUSTOM_LABEL' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WVIEW_FIELD_CUSTOM_LABELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WVIEW_FIELD_IS_READ_ONLY
		{
			get
			{
				try
				{
					return (byte)base[tableViewReportFields.WVIEW_FIELD_IS_READ_ONLYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_FIELD_IS_READ_ONLY' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WVIEW_FIELD_IS_READ_ONLYColumn] = value;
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
					return (string)base[tableViewReportFields.CONV_STRINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CONV_STRING' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.CONV_STRINGColumn] = value;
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
					return (int)base[tableViewReportFields.WFIELD_TEXTCONV_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_TEXTCONV_TYPE' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WFIELD_TEXTCONV_TYPEColumn] = value;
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
					return (string)base[tableViewReportFields.WFIELD_NAME_SQLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_NAME_SQL' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WFIELD_NAME_SQLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_NAME_CONV_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableViewReportFields.WFIELD_NAME_CONV_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_NAME_CONV_VALUE' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WFIELD_NAME_CONV_VALUEColumn] = value;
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
					return (int)base[tableViewReportFields.WFIELD_IS_CUSTOM_FIELDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IS_CUSTOM_FIELD' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WFIELD_IS_CUSTOM_FIELDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_IS_FORMULA
		{
			get
			{
				try
				{
					return (int)base[tableViewReportFields.WFIELD_IS_FORMULAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IS_FORMULA' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WFIELD_IS_FORMULAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WFIELD_GROUP
		{
			get
			{
				try
				{
					return (byte)base[tableViewReportFields.WFIELD_GROUPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_GROUP' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WFIELD_GROUPColumn] = value;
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
					return (bool)base[tableViewReportFields.WFIELD_IS_MULTI_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_IS_MULTI_VALUE' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WFIELD_IS_MULTI_VALUEColumn] = value;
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
					return (Guid)base[tableViewReportFields.WFIELD_LOOKUP_TABLE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WFIELD_LOOKUP_TABLE_UID' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WFIELD_LOOKUP_TABLE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WVIEW_FIELD_IS_HIDDEN
		{
			get
			{
				try
				{
					return (bool)base[tableViewReportFields.WVIEW_FIELD_IS_HIDDENColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WVIEW_FIELD_IS_HIDDEN' in table 'ViewReportFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableViewReportFields.WVIEW_FIELD_IS_HIDDENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ViewReportFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableViewReportFields = (ViewReportFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_FIELD_ORDERNull()
		{
			return IsNull(tableViewReportFields.WVIEW_FIELD_ORDERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_FIELD_ORDERNull()
		{
			base[tableViewReportFields.WVIEW_FIELD_ORDERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_FIELD_WIDTHNull()
		{
			return IsNull(tableViewReportFields.WVIEW_FIELD_WIDTHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_FIELD_WIDTHNull()
		{
			base[tableViewReportFields.WVIEW_FIELD_WIDTHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_FIELD_AUTOSIZENull()
		{
			return IsNull(tableViewReportFields.WVIEW_FIELD_AUTOSIZEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_FIELD_AUTOSIZENull()
		{
			base[tableViewReportFields.WVIEW_FIELD_AUTOSIZEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_FIELD_CUSTOM_LABELNull()
		{
			return IsNull(tableViewReportFields.WVIEW_FIELD_CUSTOM_LABELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_FIELD_CUSTOM_LABELNull()
		{
			base[tableViewReportFields.WVIEW_FIELD_CUSTOM_LABELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_FIELD_IS_READ_ONLYNull()
		{
			return IsNull(tableViewReportFields.WVIEW_FIELD_IS_READ_ONLYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_FIELD_IS_READ_ONLYNull()
		{
			base[tableViewReportFields.WVIEW_FIELD_IS_READ_ONLYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCONV_STRINGNull()
		{
			return IsNull(tableViewReportFields.CONV_STRINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCONV_STRINGNull()
		{
			base[tableViewReportFields.CONV_STRINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_TEXTCONV_TYPENull()
		{
			return IsNull(tableViewReportFields.WFIELD_TEXTCONV_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_TEXTCONV_TYPENull()
		{
			base[tableViewReportFields.WFIELD_TEXTCONV_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_NAME_SQLNull()
		{
			return IsNull(tableViewReportFields.WFIELD_NAME_SQLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_NAME_SQLNull()
		{
			base[tableViewReportFields.WFIELD_NAME_SQLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_NAME_CONV_VALUENull()
		{
			return IsNull(tableViewReportFields.WFIELD_NAME_CONV_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_NAME_CONV_VALUENull()
		{
			base[tableViewReportFields.WFIELD_NAME_CONV_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IS_CUSTOM_FIELDNull()
		{
			return IsNull(tableViewReportFields.WFIELD_IS_CUSTOM_FIELDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IS_CUSTOM_FIELDNull()
		{
			base[tableViewReportFields.WFIELD_IS_CUSTOM_FIELDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IS_FORMULANull()
		{
			return IsNull(tableViewReportFields.WFIELD_IS_FORMULAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IS_FORMULANull()
		{
			base[tableViewReportFields.WFIELD_IS_FORMULAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_GROUPNull()
		{
			return IsNull(tableViewReportFields.WFIELD_GROUPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_GROUPNull()
		{
			base[tableViewReportFields.WFIELD_GROUPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_IS_MULTI_VALUENull()
		{
			return IsNull(tableViewReportFields.WFIELD_IS_MULTI_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_IS_MULTI_VALUENull()
		{
			base[tableViewReportFields.WFIELD_IS_MULTI_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWFIELD_LOOKUP_TABLE_UIDNull()
		{
			return IsNull(tableViewReportFields.WFIELD_LOOKUP_TABLE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWFIELD_LOOKUP_TABLE_UIDNull()
		{
			base[tableViewReportFields.WFIELD_LOOKUP_TABLE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWVIEW_FIELD_IS_HIDDENNull()
		{
			return IsNull(tableViewReportFields.WVIEW_FIELD_IS_HIDDENColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWVIEW_FIELD_IS_HIDDENNull()
		{
			base[tableViewReportFields.WVIEW_FIELD_IS_HIDDENColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SecurityCategoryObjectsRowChangeEvent : EventArgs
	{
		private SecurityCategoryObjectsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryObjectsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryObjectsRowChangeEvent(SecurityCategoryObjectsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ViewReportsRowChangeEvent : EventArgs
	{
		private ViewReportsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportsRowChangeEvent(ViewReportsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ViewReportFieldsRowChangeEvent : EventArgs
	{
		private ViewReportFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ViewReportFieldsRowChangeEvent(ViewReportFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private SecurityCategoryObjectsDataTable tableSecurityCategoryObjects;

	private ViewReportsDataTable tableViewReports;

	private ViewReportFieldsDataTable tableViewReportFields;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityCategoryObjectsDataTable SecurityCategoryObjects => tableSecurityCategoryObjects;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ViewReportsDataTable ViewReports => tableViewReports;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ViewReportFieldsDataTable ViewReportFields => tableViewReportFields;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ViewReportFields, "CONV_STRING", "WVIEW_FIELD_AUTOSIZE", "WVIEW_FIELD_IS_HIDDEN", "WFIELD_IS_CUSTOM_FIELD", "WFIELD_TEXTCONV_TYPE", "WFIELD_NAME_CONV_VALUE", "WFIELD_GROUP", "WVIEW_UID", "WFIELD_IS_FORMULA", "WFIELD_NAME_SQL", "WVIEW_FIELD_WIDTH", "WVIEW_FIELD_CUSTOM_LABEL", "WVIEW_FIELD_IS_READ_ONLY", "WFIELD_LOOKUP_TABLE_UID", "WVIEW_FIELD_ORDER", "WFIELD_UID", "WFIELD_IS_MULTI_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SecurityCategoryObjects, "WSEC_CAT_NAME", "WSEC_OBJ_UID", "WSEC_CAT_UID", "WSEC_OBJ_TYPE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ViewReports, "WTABLE_UID", "WVIEW_TYPE", "WVIEW_UID", "WVIEW_OUTLINE_LEVEL", "WVIEW_FILTER", "WVIEW_DESCRIPTION", "WGANTT_SCHEME_UID", "WVIEW_FILTER_BY_RBS", "WVIEW_PATH", "WVIEW_DEFAULT_LAYOUT", "WGROUP_SCHEME_UID", "WVIEW_GROUPING_SORTING_PARAMS", "WVIEW_DISPLAY_TYPE", "WVIEW_SPLITTER_POS", "WVIEW_NAME", "WVIEW_TIMESTAMP");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PWAViewReportsDataSet()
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
	protected PWAViewReportsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["SecurityCategoryObjects"] != null)
			{
				base.Tables.Add(new SecurityCategoryObjectsDataTable(dataSet.Tables["SecurityCategoryObjects"]));
			}
			if (dataSet.Tables["ViewReports"] != null)
			{
				base.Tables.Add(new ViewReportsDataTable(dataSet.Tables["ViewReports"]));
			}
			if (dataSet.Tables["ViewReportFields"] != null)
			{
				base.Tables.Add(new ViewReportFieldsDataTable(dataSet.Tables["ViewReportFields"]));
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
		PWAViewReportsDataSet pWAViewReportsDataSet = (PWAViewReportsDataSet)base.Clone();
		pWAViewReportsDataSet.InitVars();
		pWAViewReportsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return pWAViewReportsDataSet;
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
			if (dataSet.Tables["SecurityCategoryObjects"] != null)
			{
				base.Tables.Add(new SecurityCategoryObjectsDataTable(dataSet.Tables["SecurityCategoryObjects"]));
			}
			if (dataSet.Tables["ViewReports"] != null)
			{
				base.Tables.Add(new ViewReportsDataTable(dataSet.Tables["ViewReports"]));
			}
			if (dataSet.Tables["ViewReportFields"] != null)
			{
				base.Tables.Add(new ViewReportFieldsDataTable(dataSet.Tables["ViewReportFields"]));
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
		tableSecurityCategoryObjects = (SecurityCategoryObjectsDataTable)base.Tables["SecurityCategoryObjects"];
		if (initTable && tableSecurityCategoryObjects != null)
		{
			tableSecurityCategoryObjects.InitVars();
		}
		tableViewReports = (ViewReportsDataTable)base.Tables["ViewReports"];
		if (initTable && tableViewReports != null)
		{
			tableViewReports.InitVars();
		}
		tableViewReportFields = (ViewReportFieldsDataTable)base.Tables["ViewReportFields"];
		if (initTable && tableViewReportFields != null)
		{
			tableViewReportFields.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "PWAViewReportsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PWAViewReportsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSecurityCategoryObjects = new SecurityCategoryObjectsDataTable();
		base.Tables.Add(tableSecurityCategoryObjects);
		tableViewReports = new ViewReportsDataTable();
		base.Tables.Add(tableViewReports);
		tableViewReportFields = new ViewReportFieldsDataTable();
		base.Tables.Add(tableViewReportFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSecurityCategoryObjects()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeViewReports()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeViewReportFields()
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
		PWAViewReportsDataSet pWAViewReportsDataSet = new PWAViewReportsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = pWAViewReportsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = pWAViewReportsDataSet.GetSchemaSerializable();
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
