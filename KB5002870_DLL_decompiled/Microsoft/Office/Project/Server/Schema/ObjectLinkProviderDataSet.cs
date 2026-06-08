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
[XmlRoot("ObjectLinkProviderDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ObjectLinkProviderDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WebObjectLinksRowChangeEventHandler(object sender, WebObjectLinksRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WebObjectsRowChangeEventHandler(object sender, WebObjectsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WebObjectLinksDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWOBJLINK_UID;

		private DataColumn columnWOBJLINK_OBJECT1;

		private DataColumn columnWOBJLINK_OBJECT2;

		private DataColumn columnWOBJLINK_TYPE;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJLINK_UIDColumn => columnWOBJLINK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJLINK_OBJECT1Column => columnWOBJLINK_OBJECT1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJLINK_OBJECT2Column => columnWOBJLINK_OBJECT2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJLINK_TYPEColumn => columnWOBJLINK_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectLinksRow this[int index] => (WebObjectLinksRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebObjectLinksRowChangeEventHandler WebObjectLinksRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebObjectLinksRowChangeEventHandler WebObjectLinksRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebObjectLinksRowChangeEventHandler WebObjectLinksRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebObjectLinksRowChangeEventHandler WebObjectLinksRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectLinksDataTable()
		{
			base.TableName = "WebObjectLinks";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WebObjectLinksDataTable(DataTable table)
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
		protected WebObjectLinksDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWebObjectLinksRow(WebObjectLinksRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectLinksRow AddWebObjectLinksRow(Guid WOBJLINK_UID, Guid WOBJLINK_OBJECT1, Guid WOBJLINK_OBJECT2, int WOBJLINK_TYPE, DateTime CREATED_DATE, DateTime MOD_DATE)
		{
			WebObjectLinksRow webObjectLinksRow = (WebObjectLinksRow)NewRow();
			object[] itemArray = new object[6] { WOBJLINK_UID, WOBJLINK_OBJECT1, WOBJLINK_OBJECT2, WOBJLINK_TYPE, CREATED_DATE, MOD_DATE };
			webObjectLinksRow.ItemArray = itemArray;
			base.Rows.Add(webObjectLinksRow);
			return webObjectLinksRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectLinksRow FindByWOBJLINK_UID(Guid WOBJLINK_UID)
		{
			return (WebObjectLinksRow)base.Rows.Find(new object[1] { WOBJLINK_UID });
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
			WebObjectLinksDataTable webObjectLinksDataTable = (WebObjectLinksDataTable)base.Clone();
			webObjectLinksDataTable.InitVars();
			return webObjectLinksDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WebObjectLinksDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWOBJLINK_UID = base.Columns["WOBJLINK_UID"];
			columnWOBJLINK_OBJECT1 = base.Columns["WOBJLINK_OBJECT1"];
			columnWOBJLINK_OBJECT2 = base.Columns["WOBJLINK_OBJECT2"];
			columnWOBJLINK_TYPE = base.Columns["WOBJLINK_TYPE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWOBJLINK_UID = new DataColumn("WOBJLINK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWOBJLINK_UID);
			columnWOBJLINK_OBJECT1 = new DataColumn("WOBJLINK_OBJECT1", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWOBJLINK_OBJECT1);
			columnWOBJLINK_OBJECT2 = new DataColumn("WOBJLINK_OBJECT2", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWOBJLINK_OBJECT2);
			columnWOBJLINK_TYPE = new DataColumn("WOBJLINK_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJLINK_TYPE);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			base.Constraints.Add(new UniqueConstraint("Dataset1Key1", new DataColumn[1] { columnWOBJLINK_UID }, isPrimaryKey: true));
			columnWOBJLINK_UID.AllowDBNull = false;
			columnWOBJLINK_UID.Unique = true;
			columnWOBJLINK_OBJECT1.AllowDBNull = false;
			columnWOBJLINK_OBJECT2.AllowDBNull = false;
			columnWOBJLINK_TYPE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectLinksRow NewWebObjectLinksRow()
		{
			return (WebObjectLinksRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WebObjectLinksRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WebObjectLinksRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WebObjectLinksRowChanged != null)
			{
				this.WebObjectLinksRowChanged(this, new WebObjectLinksRowChangeEvent((WebObjectLinksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WebObjectLinksRowChanging != null)
			{
				this.WebObjectLinksRowChanging(this, new WebObjectLinksRowChangeEvent((WebObjectLinksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WebObjectLinksRowDeleted != null)
			{
				this.WebObjectLinksRowDeleted(this, new WebObjectLinksRowChangeEvent((WebObjectLinksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WebObjectLinksRowDeleting != null)
			{
				this.WebObjectLinksRowDeleting(this, new WebObjectLinksRowChangeEvent((WebObjectLinksRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWebObjectLinksRow(WebObjectLinksRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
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
			xmlSchemaAttribute.FixedValue = objectLinkProviderDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WebObjectLinksDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = objectLinkProviderDataSet.GetSchemaSerializable();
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
	public class WebObjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWOBJ_UID;

		private DataColumn columnWOBJ_TYPE;

		private DataColumn columnWOBJ_PROJ_UID;

		private DataColumn columnWOBJ_TASK_UID;

		private DataColumn columnWOBJ_TP_ID;

		private DataColumn columnWOBJ_LIST_NAME;

		private DataColumn columnWOBJ_DESC;

		private DataColumn columnWOBJ_DOC_REF_CNT;

		private DataColumn columnWOBJ_ISSUE_REF_CNT;

		private DataColumn columnWOBJ_OTHER_REF_CNT;

		private DataColumn columnWOBJ_RISK_REF_CNT;

		private DataColumn columnWOBJ_SHARED_MILESTONE_REF_CNT;

		private DataColumn columnWOBJ_COMMITMENT_REF_CNT;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_UIDColumn => columnWOBJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_TYPEColumn => columnWOBJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_PROJ_UIDColumn => columnWOBJ_PROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_TASK_UIDColumn => columnWOBJ_TASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_TP_IDColumn => columnWOBJ_TP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_LIST_NAMEColumn => columnWOBJ_LIST_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_DESCColumn => columnWOBJ_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_DOC_REF_CNTColumn => columnWOBJ_DOC_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_ISSUE_REF_CNTColumn => columnWOBJ_ISSUE_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_OTHER_REF_CNTColumn => columnWOBJ_OTHER_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_RISK_REF_CNTColumn => columnWOBJ_RISK_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_SHARED_MILESTONE_REF_CNTColumn => columnWOBJ_SHARED_MILESTONE_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_COMMITMENT_REF_CNTColumn => columnWOBJ_COMMITMENT_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectsRow this[int index] => (WebObjectsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebObjectsRowChangeEventHandler WebObjectsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebObjectsRowChangeEventHandler WebObjectsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebObjectsRowChangeEventHandler WebObjectsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebObjectsRowChangeEventHandler WebObjectsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectsDataTable()
		{
			base.TableName = "WebObjects";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WebObjectsDataTable(DataTable table)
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
		protected WebObjectsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWebObjectsRow(WebObjectsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectsRow AddWebObjectsRow(Guid WOBJ_UID, int WOBJ_TYPE, Guid WOBJ_PROJ_UID, Guid WOBJ_TASK_UID, int WOBJ_TP_ID, Guid WOBJ_LIST_NAME, string WOBJ_DESC, int WOBJ_DOC_REF_CNT, int WOBJ_ISSUE_REF_CNT, int WOBJ_OTHER_REF_CNT, int WOBJ_RISK_REF_CNT, int WOBJ_SHARED_MILESTONE_REF_CNT, int WOBJ_COMMITMENT_REF_CNT, DateTime CREATED_DATE, DateTime MOD_DATE)
		{
			WebObjectsRow webObjectsRow = (WebObjectsRow)NewRow();
			object[] itemArray = new object[15]
			{
				WOBJ_UID, WOBJ_TYPE, WOBJ_PROJ_UID, WOBJ_TASK_UID, WOBJ_TP_ID, WOBJ_LIST_NAME, WOBJ_DESC, WOBJ_DOC_REF_CNT, WOBJ_ISSUE_REF_CNT, WOBJ_OTHER_REF_CNT,
				WOBJ_RISK_REF_CNT, WOBJ_SHARED_MILESTONE_REF_CNT, WOBJ_COMMITMENT_REF_CNT, CREATED_DATE, MOD_DATE
			};
			webObjectsRow.ItemArray = itemArray;
			base.Rows.Add(webObjectsRow);
			return webObjectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectsRow FindByWOBJ_UID(Guid WOBJ_UID)
		{
			return (WebObjectsRow)base.Rows.Find(new object[1] { WOBJ_UID });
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
			WebObjectsDataTable webObjectsDataTable = (WebObjectsDataTable)base.Clone();
			webObjectsDataTable.InitVars();
			return webObjectsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WebObjectsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWOBJ_UID = base.Columns["WOBJ_UID"];
			columnWOBJ_TYPE = base.Columns["WOBJ_TYPE"];
			columnWOBJ_PROJ_UID = base.Columns["WOBJ_PROJ_UID"];
			columnWOBJ_TASK_UID = base.Columns["WOBJ_TASK_UID"];
			columnWOBJ_TP_ID = base.Columns["WOBJ_TP_ID"];
			columnWOBJ_LIST_NAME = base.Columns["WOBJ_LIST_NAME"];
			columnWOBJ_DESC = base.Columns["WOBJ_DESC"];
			columnWOBJ_DOC_REF_CNT = base.Columns["WOBJ_DOC_REF_CNT"];
			columnWOBJ_ISSUE_REF_CNT = base.Columns["WOBJ_ISSUE_REF_CNT"];
			columnWOBJ_OTHER_REF_CNT = base.Columns["WOBJ_OTHER_REF_CNT"];
			columnWOBJ_RISK_REF_CNT = base.Columns["WOBJ_RISK_REF_CNT"];
			columnWOBJ_SHARED_MILESTONE_REF_CNT = base.Columns["WOBJ_SHARED_MILESTONE_REF_CNT"];
			columnWOBJ_COMMITMENT_REF_CNT = base.Columns["WOBJ_COMMITMENT_REF_CNT"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWOBJ_UID = new DataColumn("WOBJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_UID);
			columnWOBJ_TYPE = new DataColumn("WOBJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_TYPE);
			columnWOBJ_PROJ_UID = new DataColumn("WOBJ_PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_PROJ_UID);
			columnWOBJ_TASK_UID = new DataColumn("WOBJ_TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_TASK_UID);
			columnWOBJ_TP_ID = new DataColumn("WOBJ_TP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_TP_ID);
			columnWOBJ_LIST_NAME = new DataColumn("WOBJ_LIST_NAME", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_LIST_NAME);
			columnWOBJ_DESC = new DataColumn("WOBJ_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_DESC);
			columnWOBJ_DOC_REF_CNT = new DataColumn("WOBJ_DOC_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_DOC_REF_CNT);
			columnWOBJ_ISSUE_REF_CNT = new DataColumn("WOBJ_ISSUE_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_ISSUE_REF_CNT);
			columnWOBJ_OTHER_REF_CNT = new DataColumn("WOBJ_OTHER_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_OTHER_REF_CNT);
			columnWOBJ_RISK_REF_CNT = new DataColumn("WOBJ_RISK_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_RISK_REF_CNT);
			columnWOBJ_SHARED_MILESTONE_REF_CNT = new DataColumn("WOBJ_SHARED_MILESTONE_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_SHARED_MILESTONE_REF_CNT);
			columnWOBJ_COMMITMENT_REF_CNT = new DataColumn("WOBJ_COMMITMENT_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_COMMITMENT_REF_CNT);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			base.Constraints.Add(new UniqueConstraint("Dataset1Key2", new DataColumn[1] { columnWOBJ_UID }, isPrimaryKey: true));
			columnWOBJ_UID.AllowDBNull = false;
			columnWOBJ_UID.Unique = true;
			columnWOBJ_TYPE.AllowDBNull = false;
			columnWOBJ_PROJ_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectsRow NewWebObjectsRow()
		{
			return (WebObjectsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WebObjectsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WebObjectsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WebObjectsRowChanged != null)
			{
				this.WebObjectsRowChanged(this, new WebObjectsRowChangeEvent((WebObjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WebObjectsRowChanging != null)
			{
				this.WebObjectsRowChanging(this, new WebObjectsRowChangeEvent((WebObjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WebObjectsRowDeleted != null)
			{
				this.WebObjectsRowDeleted(this, new WebObjectsRowChangeEvent((WebObjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WebObjectsRowDeleting != null)
			{
				this.WebObjectsRowDeleting(this, new WebObjectsRowChangeEvent((WebObjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWebObjectsRow(WebObjectsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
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
			xmlSchemaAttribute.FixedValue = objectLinkProviderDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WebObjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = objectLinkProviderDataSet.GetSchemaSerializable();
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

	public class WebObjectLinksRow : DataRow
	{
		private WebObjectLinksDataTable tableWebObjectLinks;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WOBJLINK_UID
		{
			get
			{
				return (Guid)base[tableWebObjectLinks.WOBJLINK_UIDColumn];
			}
			set
			{
				base[tableWebObjectLinks.WOBJLINK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WOBJLINK_OBJECT1
		{
			get
			{
				return (Guid)base[tableWebObjectLinks.WOBJLINK_OBJECT1Column];
			}
			set
			{
				base[tableWebObjectLinks.WOBJLINK_OBJECT1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WOBJLINK_OBJECT2
		{
			get
			{
				return (Guid)base[tableWebObjectLinks.WOBJLINK_OBJECT2Column];
			}
			set
			{
				base[tableWebObjectLinks.WOBJLINK_OBJECT2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJLINK_TYPE
		{
			get
			{
				return (int)base[tableWebObjectLinks.WOBJLINK_TYPEColumn];
			}
			set
			{
				base[tableWebObjectLinks.WOBJLINK_TYPEColumn] = value;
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
					return (DateTime)base[tableWebObjectLinks.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'WebObjectLinks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjectLinks.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableWebObjectLinks.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'WebObjectLinks' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjectLinks.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WebObjectLinksRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWebObjectLinks = (WebObjectLinksDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableWebObjectLinks.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableWebObjectLinks.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableWebObjectLinks.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableWebObjectLinks.MOD_DATEColumn] = Convert.DBNull;
		}
	}

	public class WebObjectsRow : DataRow
	{
		private WebObjectsDataTable tableWebObjects;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WOBJ_UID
		{
			get
			{
				return (Guid)base[tableWebObjects.WOBJ_UIDColumn];
			}
			set
			{
				base[tableWebObjects.WOBJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_TYPE
		{
			get
			{
				return (int)base[tableWebObjects.WOBJ_TYPEColumn];
			}
			set
			{
				base[tableWebObjects.WOBJ_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WOBJ_PROJ_UID
		{
			get
			{
				return (Guid)base[tableWebObjects.WOBJ_PROJ_UIDColumn];
			}
			set
			{
				base[tableWebObjects.WOBJ_PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WOBJ_TASK_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebObjects.WOBJ_TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_TASK_UID' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_TP_ID
		{
			get
			{
				try
				{
					return (int)base[tableWebObjects.WOBJ_TP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_TP_ID' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_TP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WOBJ_LIST_NAME
		{
			get
			{
				try
				{
					return (Guid)base[tableWebObjects.WOBJ_LIST_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_LIST_NAME' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_LIST_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WOBJ_DESC
		{
			get
			{
				try
				{
					return (string)base[tableWebObjects.WOBJ_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_DESC' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_DESCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_DOC_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableWebObjects.WOBJ_DOC_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_DOC_REF_CNT' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_DOC_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_ISSUE_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableWebObjects.WOBJ_ISSUE_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_ISSUE_REF_CNT' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_ISSUE_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_OTHER_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableWebObjects.WOBJ_OTHER_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_OTHER_REF_CNT' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_OTHER_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_RISK_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableWebObjects.WOBJ_RISK_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_RISK_REF_CNT' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_RISK_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_SHARED_MILESTONE_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableWebObjects.WOBJ_SHARED_MILESTONE_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_SHARED_MILESTONE_REF_CNT' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_SHARED_MILESTONE_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_COMMITMENT_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableWebObjects.WOBJ_COMMITMENT_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_COMMITMENT_REF_CNT' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.WOBJ_COMMITMENT_REF_CNTColumn] = value;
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
					return (DateTime)base[tableWebObjects.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableWebObjects.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'WebObjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebObjects.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WebObjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWebObjects = (WebObjectsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_TASK_UIDNull()
		{
			return IsNull(tableWebObjects.WOBJ_TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_TASK_UIDNull()
		{
			base[tableWebObjects.WOBJ_TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_TP_IDNull()
		{
			return IsNull(tableWebObjects.WOBJ_TP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_TP_IDNull()
		{
			base[tableWebObjects.WOBJ_TP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_LIST_NAMENull()
		{
			return IsNull(tableWebObjects.WOBJ_LIST_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_LIST_NAMENull()
		{
			base[tableWebObjects.WOBJ_LIST_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_DESCNull()
		{
			return IsNull(tableWebObjects.WOBJ_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_DESCNull()
		{
			base[tableWebObjects.WOBJ_DESCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_DOC_REF_CNTNull()
		{
			return IsNull(tableWebObjects.WOBJ_DOC_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_DOC_REF_CNTNull()
		{
			base[tableWebObjects.WOBJ_DOC_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_ISSUE_REF_CNTNull()
		{
			return IsNull(tableWebObjects.WOBJ_ISSUE_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_ISSUE_REF_CNTNull()
		{
			base[tableWebObjects.WOBJ_ISSUE_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_OTHER_REF_CNTNull()
		{
			return IsNull(tableWebObjects.WOBJ_OTHER_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_OTHER_REF_CNTNull()
		{
			base[tableWebObjects.WOBJ_OTHER_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_RISK_REF_CNTNull()
		{
			return IsNull(tableWebObjects.WOBJ_RISK_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_RISK_REF_CNTNull()
		{
			base[tableWebObjects.WOBJ_RISK_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_SHARED_MILESTONE_REF_CNTNull()
		{
			return IsNull(tableWebObjects.WOBJ_SHARED_MILESTONE_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_SHARED_MILESTONE_REF_CNTNull()
		{
			base[tableWebObjects.WOBJ_SHARED_MILESTONE_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_COMMITMENT_REF_CNTNull()
		{
			return IsNull(tableWebObjects.WOBJ_COMMITMENT_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_COMMITMENT_REF_CNTNull()
		{
			base[tableWebObjects.WOBJ_COMMITMENT_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableWebObjects.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableWebObjects.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableWebObjects.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableWebObjects.MOD_DATEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WebObjectLinksRowChangeEvent : EventArgs
	{
		private WebObjectLinksRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectLinksRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectLinksRowChangeEvent(WebObjectLinksRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WebObjectsRowChangeEvent : EventArgs
	{
		private WebObjectsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebObjectsRowChangeEvent(WebObjectsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WebObjectLinksDataTable tableWebObjectLinks;

	private WebObjectsDataTable tableWebObjects;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WebObjectLinksDataTable WebObjectLinks => tableWebObjectLinks;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WebObjectsDataTable WebObjects => tableWebObjects;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WebObjectLinks, "WOBJLINK_OBJECT2", "WOBJLINK_UID", "MOD_DATE", "CREATED_DATE", "WOBJLINK_TYPE", "WOBJLINK_OBJECT1");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WebObjects, "WOBJ_LIST_NAME", "WOBJ_DESC", "WOBJ_TASK_UID", "CREATED_DATE", "WOBJ_SHARED_MILESTONE_REF_CNT", "WOBJ_PROJ_UID", "WOBJ_DOC_REF_CNT", "WOBJ_UID", "WOBJ_COMMITMENT_REF_CNT", "WOBJ_TP_ID", "WOBJ_OTHER_REF_CNT", "WOBJ_TYPE", "MOD_DATE", "WOBJ_RISK_REF_CNT", "WOBJ_ISSUE_REF_CNT");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ObjectLinkProviderDataSet()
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
	protected ObjectLinkProviderDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["WebObjectLinks"] != null)
			{
				base.Tables.Add(new WebObjectLinksDataTable(dataSet.Tables["WebObjectLinks"]));
			}
			if (dataSet.Tables["WebObjects"] != null)
			{
				base.Tables.Add(new WebObjectsDataTable(dataSet.Tables["WebObjects"]));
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
		ObjectLinkProviderDataSet objectLinkProviderDataSet = (ObjectLinkProviderDataSet)base.Clone();
		objectLinkProviderDataSet.InitVars();
		objectLinkProviderDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return objectLinkProviderDataSet;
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
			if (dataSet.Tables["WebObjectLinks"] != null)
			{
				base.Tables.Add(new WebObjectLinksDataTable(dataSet.Tables["WebObjectLinks"]));
			}
			if (dataSet.Tables["WebObjects"] != null)
			{
				base.Tables.Add(new WebObjectsDataTable(dataSet.Tables["WebObjects"]));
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
		tableWebObjectLinks = (WebObjectLinksDataTable)base.Tables["WebObjectLinks"];
		if (initTable && tableWebObjectLinks != null)
		{
			tableWebObjectLinks.InitVars();
		}
		tableWebObjects = (WebObjectsDataTable)base.Tables["WebObjects"];
		if (initTable && tableWebObjects != null)
		{
			tableWebObjects.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ObjectLinkProviderDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProviderDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWebObjectLinks = new WebObjectLinksDataTable();
		base.Tables.Add(tableWebObjectLinks);
		tableWebObjects = new WebObjectsDataTable();
		base.Tables.Add(tableWebObjects);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWebObjectLinks()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWebObjects()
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
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = objectLinkProviderDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = objectLinkProviderDataSet.GetSchemaSerializable();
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
