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
[XmlRoot("TimesheetDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class TimesheetDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void HeadersRowChangeEventHandler(object sender, HeadersRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LinesRowChangeEventHandler(object sender, LinesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ActualsRowChangeEventHandler(object sender, ActualsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CustomFieldsRowChangeEventHandler(object sender, CustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ActionsRowChangeEventHandler(object sender, ActionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AuditsRowChangeEventHandler(object sender, AuditsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void StatusingChangeLogRowChangeEventHandler(object sender, StatusingChangeLogRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class HeadersDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_UID;

		private DataColumn columnTS_NAME;

		private DataColumn columnWPRD_UID;

		private DataColumn columnTS_COMMENTS;

		private DataColumn columnTS_CREATOR_RES_UID;

		private DataColumn columnTS_ENTRY_MODE_ENUM;

		private DataColumn columnTS_STATUS_ENUM;

		private DataColumn columnTS_WEEK_STARTS_ON;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_TIMESHEET_MGR_UID;

		private DataColumn columnTS_CACHED_RES_NAME;

		private DataColumn columnTS_CACHED_CREATOR_RES_NAME;

		private DataColumn columnTS_IS_PROCESSED;

		private DataColumn columnTS_IS_CONTROLLED_BY_OWNER;

		private DataColumn columnTS_TOTAL_ACT_VALUE;

		private DataColumn columnTS_TOTAL_ACT_OVT_VALUE;

		private DataColumn columnTS_TOTAL_ACT_NON_BILLABLE_VALUE;

		private DataColumn columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE;

		private DataColumn columnTS_GRAND_TOTAL_ACT_VALUE;

		private DataColumn columnTS_PRELOAD_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_UIDColumn => columnTS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_NAMEColumn => columnTS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_UIDColumn => columnWPRD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_COMMENTSColumn => columnTS_COMMENTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_CREATOR_RES_UIDColumn => columnTS_CREATOR_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ENTRY_MODE_ENUMColumn => columnTS_ENTRY_MODE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_STATUS_ENUMColumn => columnTS_STATUS_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_WEEK_STARTS_ONColumn => columnTS_WEEK_STARTS_ON;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TIMESHEET_MGR_UIDColumn => columnRES_TIMESHEET_MGR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_CACHED_RES_NAMEColumn => columnTS_CACHED_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_CACHED_CREATOR_RES_NAMEColumn => columnTS_CACHED_CREATOR_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_IS_PROCESSEDColumn => columnTS_IS_PROCESSED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_IS_CONTROLLED_BY_OWNERColumn => columnTS_IS_CONTROLLED_BY_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_TOTAL_ACT_VALUEColumn => columnTS_TOTAL_ACT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_TOTAL_ACT_OVT_VALUEColumn => columnTS_TOTAL_ACT_OVT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn => columnTS_TOTAL_ACT_NON_BILLABLE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn => columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_GRAND_TOTAL_ACT_VALUEColumn => columnTS_GRAND_TOTAL_ACT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_PRELOAD_TYPEColumn => columnTS_PRELOAD_TYPE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersRow this[int index] => (HeadersRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event HeadersRowChangeEventHandler HeadersRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event HeadersRowChangeEventHandler HeadersRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event HeadersRowChangeEventHandler HeadersRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event HeadersRowChangeEventHandler HeadersRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersDataTable()
		{
			base.TableName = "Headers";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal HeadersDataTable(DataTable table)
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
		protected HeadersDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddHeadersRow(HeadersRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersRow AddHeadersRow(Guid TS_UID, string TS_NAME, Guid WPRD_UID, string TS_COMMENTS, Guid TS_CREATOR_RES_UID, byte TS_ENTRY_MODE_ENUM, byte TS_STATUS_ENUM, byte TS_WEEK_STARTS_ON, Guid RES_UID, Guid RES_TIMESHEET_MGR_UID, string TS_CACHED_RES_NAME, string TS_CACHED_CREATOR_RES_NAME, bool TS_IS_PROCESSED, bool TS_IS_CONTROLLED_BY_OWNER, decimal TS_TOTAL_ACT_VALUE, decimal TS_TOTAL_ACT_OVT_VALUE, decimal TS_TOTAL_ACT_NON_BILLABLE_VALUE, decimal TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE, decimal TS_GRAND_TOTAL_ACT_VALUE, byte TS_PRELOAD_TYPE)
		{
			HeadersRow headersRow = (HeadersRow)NewRow();
			object[] itemArray = new object[20]
			{
				TS_UID, TS_NAME, WPRD_UID, TS_COMMENTS, TS_CREATOR_RES_UID, TS_ENTRY_MODE_ENUM, TS_STATUS_ENUM, TS_WEEK_STARTS_ON, RES_UID, RES_TIMESHEET_MGR_UID,
				TS_CACHED_RES_NAME, TS_CACHED_CREATOR_RES_NAME, TS_IS_PROCESSED, TS_IS_CONTROLLED_BY_OWNER, TS_TOTAL_ACT_VALUE, TS_TOTAL_ACT_OVT_VALUE, TS_TOTAL_ACT_NON_BILLABLE_VALUE, TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE, TS_GRAND_TOTAL_ACT_VALUE, TS_PRELOAD_TYPE
			};
			headersRow.ItemArray = itemArray;
			base.Rows.Add(headersRow);
			return headersRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersRow FindByTS_UID(Guid TS_UID)
		{
			return (HeadersRow)base.Rows.Find(new object[1] { TS_UID });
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
			HeadersDataTable headersDataTable = (HeadersDataTable)base.Clone();
			headersDataTable.InitVars();
			return headersDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new HeadersDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_UID = base.Columns["TS_UID"];
			columnTS_NAME = base.Columns["TS_NAME"];
			columnWPRD_UID = base.Columns["WPRD_UID"];
			columnTS_COMMENTS = base.Columns["TS_COMMENTS"];
			columnTS_CREATOR_RES_UID = base.Columns["TS_CREATOR_RES_UID"];
			columnTS_ENTRY_MODE_ENUM = base.Columns["TS_ENTRY_MODE_ENUM"];
			columnTS_STATUS_ENUM = base.Columns["TS_STATUS_ENUM"];
			columnTS_WEEK_STARTS_ON = base.Columns["TS_WEEK_STARTS_ON"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_TIMESHEET_MGR_UID = base.Columns["RES_TIMESHEET_MGR_UID"];
			columnTS_CACHED_RES_NAME = base.Columns["TS_CACHED_RES_NAME"];
			columnTS_CACHED_CREATOR_RES_NAME = base.Columns["TS_CACHED_CREATOR_RES_NAME"];
			columnTS_IS_PROCESSED = base.Columns["TS_IS_PROCESSED"];
			columnTS_IS_CONTROLLED_BY_OWNER = base.Columns["TS_IS_CONTROLLED_BY_OWNER"];
			columnTS_TOTAL_ACT_VALUE = base.Columns["TS_TOTAL_ACT_VALUE"];
			columnTS_TOTAL_ACT_OVT_VALUE = base.Columns["TS_TOTAL_ACT_OVT_VALUE"];
			columnTS_TOTAL_ACT_NON_BILLABLE_VALUE = base.Columns["TS_TOTAL_ACT_NON_BILLABLE_VALUE"];
			columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE = base.Columns["TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE"];
			columnTS_GRAND_TOTAL_ACT_VALUE = base.Columns["TS_GRAND_TOTAL_ACT_VALUE"];
			columnTS_PRELOAD_TYPE = base.Columns["TS_PRELOAD_TYPE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_UID = new DataColumn("TS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_UID);
			columnTS_NAME = new DataColumn("TS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_NAME);
			columnWPRD_UID = new DataColumn("WPRD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWPRD_UID);
			columnTS_COMMENTS = new DataColumn("TS_COMMENTS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_COMMENTS);
			columnTS_CREATOR_RES_UID = new DataColumn("TS_CREATOR_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_CREATOR_RES_UID);
			columnTS_ENTRY_MODE_ENUM = new DataColumn("TS_ENTRY_MODE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_ENTRY_MODE_ENUM);
			columnTS_STATUS_ENUM = new DataColumn("TS_STATUS_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_STATUS_ENUM);
			columnTS_WEEK_STARTS_ON = new DataColumn("TS_WEEK_STARTS_ON", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_WEEK_STARTS_ON);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_TIMESHEET_MGR_UID = new DataColumn("RES_TIMESHEET_MGR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_TIMESHEET_MGR_UID);
			columnTS_CACHED_RES_NAME = new DataColumn("TS_CACHED_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_CACHED_RES_NAME);
			columnTS_CACHED_CREATOR_RES_NAME = new DataColumn("TS_CACHED_CREATOR_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_CACHED_CREATOR_RES_NAME);
			columnTS_IS_PROCESSED = new DataColumn("TS_IS_PROCESSED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_IS_PROCESSED);
			columnTS_IS_CONTROLLED_BY_OWNER = new DataColumn("TS_IS_CONTROLLED_BY_OWNER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_IS_CONTROLLED_BY_OWNER);
			columnTS_TOTAL_ACT_VALUE = new DataColumn("TS_TOTAL_ACT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_TOTAL_ACT_VALUE);
			columnTS_TOTAL_ACT_OVT_VALUE = new DataColumn("TS_TOTAL_ACT_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_TOTAL_ACT_OVT_VALUE);
			columnTS_TOTAL_ACT_NON_BILLABLE_VALUE = new DataColumn("TS_TOTAL_ACT_NON_BILLABLE_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_TOTAL_ACT_NON_BILLABLE_VALUE);
			columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE = new DataColumn("TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE);
			columnTS_GRAND_TOTAL_ACT_VALUE = new DataColumn("TS_GRAND_TOTAL_ACT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_GRAND_TOTAL_ACT_VALUE);
			columnTS_PRELOAD_TYPE = new DataColumn("TS_PRELOAD_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_PRELOAD_TYPE);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnTS_UID }, isPrimaryKey: true));
			columnTS_UID.AllowDBNull = false;
			columnTS_UID.Unique = true;
			columnWPRD_UID.AllowDBNull = false;
			columnTS_COMMENTS.DefaultValue = "";
			columnTS_ENTRY_MODE_ENUM.AllowDBNull = false;
			columnTS_STATUS_ENUM.ReadOnly = true;
			columnRES_UID.AllowDBNull = false;
			columnRES_TIMESHEET_MGR_UID.ReadOnly = true;
			columnTS_CACHED_RES_NAME.ReadOnly = true;
			columnTS_CACHED_CREATOR_RES_NAME.ReadOnly = true;
			columnTS_TOTAL_ACT_VALUE.ReadOnly = true;
			columnTS_TOTAL_ACT_OVT_VALUE.ReadOnly = true;
			columnTS_TOTAL_ACT_NON_BILLABLE_VALUE.ReadOnly = true;
			columnTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE.ReadOnly = true;
			columnTS_GRAND_TOTAL_ACT_VALUE.ReadOnly = true;
			columnTS_PRELOAD_TYPE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersRow NewHeadersRow()
		{
			return (HeadersRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new HeadersRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(HeadersRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.HeadersRowChanged != null)
			{
				this.HeadersRowChanged(this, new HeadersRowChangeEvent((HeadersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.HeadersRowChanging != null)
			{
				this.HeadersRowChanging(this, new HeadersRowChangeEvent((HeadersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.HeadersRowDeleted != null)
			{
				this.HeadersRowDeleted(this, new HeadersRowChangeEvent((HeadersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.HeadersRowDeleting != null)
			{
				this.HeadersRowDeleting(this, new HeadersRowChangeEvent((HeadersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveHeadersRow(HeadersRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "HeadersDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetDataSet.GetSchemaSerializable();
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
	public class LinesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_LINE_UID;

		private DataColumn columnTS_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTS_LINE_CLASS_UID;

		private DataColumn columnTS_LINE_COMMENT;

		private DataColumn columnTS_LINE_VALIDATION_TYPE;

		private DataColumn columnTS_LINE_CACHED_ASSIGN_NAME;

		private DataColumn columnTS_LINE_CACHED_PROJ_NAME;

		private DataColumn columnTS_LINE_CACHED_PROJ_REVISION_COUNTER;

		private DataColumn columnTS_LINE_CACHED_PROJ_REVISION_RANK;

		private DataColumn columnTS_LINE_IS_CACHED;

		private DataColumn columnTS_LINE_ACT_SUM_VALUE;

		private DataColumn columnTS_LINE_STATUS;

		private DataColumn columnMOD_DATE;

		private DataColumn columnTS_LINE_ASSN_LAST_WORK;

		private DataColumn columnTS_LINE_TASK_HIERARCHY;

		private DataColumn columnASSN_TRANS_UID;

		private DataColumn columnTS_LINE_ADDED_IN_TS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_UIDColumn => columnTS_LINE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_UIDColumn => columnTS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_UIDColumn => columnTS_LINE_CLASS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_COMMENTColumn => columnTS_LINE_COMMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_VALIDATION_TYPEColumn => columnTS_LINE_VALIDATION_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_ASSIGN_NAMEColumn => columnTS_LINE_CACHED_ASSIGN_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_PROJ_NAMEColumn => columnTS_LINE_CACHED_PROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn => columnTS_LINE_CACHED_PROJ_REVISION_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_PROJ_REVISION_RANKColumn => columnTS_LINE_CACHED_PROJ_REVISION_RANK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_IS_CACHEDColumn => columnTS_LINE_IS_CACHED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_ACT_SUM_VALUEColumn => columnTS_LINE_ACT_SUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_STATUSColumn => columnTS_LINE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_ASSN_LAST_WORKColumn => columnTS_LINE_ASSN_LAST_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_TASK_HIERARCHYColumn => columnTS_LINE_TASK_HIERARCHY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_UIDColumn => columnASSN_TRANS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_ADDED_IN_TSColumn => columnTS_LINE_ADDED_IN_TS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRow this[int index] => (LinesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LinesRowChangeEventHandler LinesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LinesRowChangeEventHandler LinesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LinesRowChangeEventHandler LinesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LinesRowChangeEventHandler LinesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesDataTable()
		{
			base.TableName = "Lines";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LinesDataTable(DataTable table)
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
		protected LinesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLinesRow(LinesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRow AddLinesRow(Guid TS_LINE_UID, HeadersRow parentHeadersRowByHeaders_Lines, Guid ASSN_UID, Guid TASK_UID, Guid PROJ_UID, Guid TS_LINE_CLASS_UID, string TS_LINE_COMMENT, byte TS_LINE_VALIDATION_TYPE, string TS_LINE_CACHED_ASSIGN_NAME, string TS_LINE_CACHED_PROJ_NAME, string TS_LINE_CACHED_PROJ_REVISION_COUNTER, string TS_LINE_CACHED_PROJ_REVISION_RANK, string TS_LINE_IS_CACHED, decimal TS_LINE_ACT_SUM_VALUE, byte TS_LINE_STATUS, DateTime MOD_DATE, decimal TS_LINE_ASSN_LAST_WORK, string TS_LINE_TASK_HIERARCHY, Guid ASSN_TRANS_UID, bool TS_LINE_ADDED_IN_TS)
		{
			LinesRow linesRow = (LinesRow)NewRow();
			object[] array = new object[20]
			{
				TS_LINE_UID, null, ASSN_UID, TASK_UID, PROJ_UID, TS_LINE_CLASS_UID, TS_LINE_COMMENT, TS_LINE_VALIDATION_TYPE, TS_LINE_CACHED_ASSIGN_NAME, TS_LINE_CACHED_PROJ_NAME,
				TS_LINE_CACHED_PROJ_REVISION_COUNTER, TS_LINE_CACHED_PROJ_REVISION_RANK, TS_LINE_IS_CACHED, TS_LINE_ACT_SUM_VALUE, TS_LINE_STATUS, MOD_DATE, TS_LINE_ASSN_LAST_WORK, TS_LINE_TASK_HIERARCHY, ASSN_TRANS_UID, TS_LINE_ADDED_IN_TS
			};
			if (parentHeadersRowByHeaders_Lines != null)
			{
				array[1] = parentHeadersRowByHeaders_Lines[0];
			}
			linesRow.ItemArray = array;
			base.Rows.Add(linesRow);
			return linesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRow FindByTS_LINE_UID(Guid TS_LINE_UID)
		{
			return (LinesRow)base.Rows.Find(new object[1] { TS_LINE_UID });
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
			LinesDataTable linesDataTable = (LinesDataTable)base.Clone();
			linesDataTable.InitVars();
			return linesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LinesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_LINE_UID = base.Columns["TS_LINE_UID"];
			columnTS_UID = base.Columns["TS_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTS_LINE_CLASS_UID = base.Columns["TS_LINE_CLASS_UID"];
			columnTS_LINE_COMMENT = base.Columns["TS_LINE_COMMENT"];
			columnTS_LINE_VALIDATION_TYPE = base.Columns["TS_LINE_VALIDATION_TYPE"];
			columnTS_LINE_CACHED_ASSIGN_NAME = base.Columns["TS_LINE_CACHED_ASSIGN_NAME"];
			columnTS_LINE_CACHED_PROJ_NAME = base.Columns["TS_LINE_CACHED_PROJ_NAME"];
			columnTS_LINE_CACHED_PROJ_REVISION_COUNTER = base.Columns["TS_LINE_CACHED_PROJ_REVISION_COUNTER"];
			columnTS_LINE_CACHED_PROJ_REVISION_RANK = base.Columns["TS_LINE_CACHED_PROJ_REVISION_RANK"];
			columnTS_LINE_IS_CACHED = base.Columns["TS_LINE_IS_CACHED"];
			columnTS_LINE_ACT_SUM_VALUE = base.Columns["TS_LINE_ACT_SUM_VALUE"];
			columnTS_LINE_STATUS = base.Columns["TS_LINE_STATUS"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnTS_LINE_ASSN_LAST_WORK = base.Columns["TS_LINE_ASSN_LAST_WORK"];
			columnTS_LINE_TASK_HIERARCHY = base.Columns["TS_LINE_TASK_HIERARCHY"];
			columnASSN_TRANS_UID = base.Columns["ASSN_TRANS_UID"];
			columnTS_LINE_ADDED_IN_TS = base.Columns["TS_LINE_ADDED_IN_TS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_LINE_UID = new DataColumn("TS_LINE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_UID);
			columnTS_UID = new DataColumn("TS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTS_LINE_CLASS_UID = new DataColumn("TS_LINE_CLASS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_UID);
			columnTS_LINE_COMMENT = new DataColumn("TS_LINE_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_COMMENT);
			columnTS_LINE_VALIDATION_TYPE = new DataColumn("TS_LINE_VALIDATION_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_VALIDATION_TYPE);
			columnTS_LINE_CACHED_ASSIGN_NAME = new DataColumn("TS_LINE_CACHED_ASSIGN_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_ASSIGN_NAME);
			columnTS_LINE_CACHED_PROJ_NAME = new DataColumn("TS_LINE_CACHED_PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_PROJ_NAME);
			columnTS_LINE_CACHED_PROJ_REVISION_COUNTER = new DataColumn("TS_LINE_CACHED_PROJ_REVISION_COUNTER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_PROJ_REVISION_COUNTER);
			columnTS_LINE_CACHED_PROJ_REVISION_RANK = new DataColumn("TS_LINE_CACHED_PROJ_REVISION_RANK", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_PROJ_REVISION_RANK);
			columnTS_LINE_IS_CACHED = new DataColumn("TS_LINE_IS_CACHED", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_IS_CACHED);
			columnTS_LINE_ACT_SUM_VALUE = new DataColumn("TS_LINE_ACT_SUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_ACT_SUM_VALUE);
			columnTS_LINE_STATUS = new DataColumn("TS_LINE_STATUS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_STATUS);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnTS_LINE_ASSN_LAST_WORK = new DataColumn("TS_LINE_ASSN_LAST_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_ASSN_LAST_WORK);
			columnTS_LINE_TASK_HIERARCHY = new DataColumn("TS_LINE_TASK_HIERARCHY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_TASK_HIERARCHY);
			columnASSN_TRANS_UID = new DataColumn("ASSN_TRANS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_UID);
			columnTS_LINE_ADDED_IN_TS = new DataColumn("TS_LINE_ADDED_IN_TS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_ADDED_IN_TS);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnTS_LINE_UID }, isPrimaryKey: true));
			columnTS_LINE_UID.AllowDBNull = false;
			columnTS_LINE_UID.Unique = true;
			columnTS_UID.AllowDBNull = false;
			columnTS_LINE_CLASS_UID.AllowDBNull = false;
			columnTS_LINE_COMMENT.DefaultValue = "";
			columnTS_LINE_VALIDATION_TYPE.AllowDBNull = false;
			columnTS_LINE_CACHED_ASSIGN_NAME.AllowDBNull = false;
			columnTS_LINE_CACHED_ASSIGN_NAME.DefaultValue = "";
			columnTS_LINE_CACHED_PROJ_NAME.AllowDBNull = false;
			columnTS_LINE_CACHED_PROJ_NAME.DefaultValue = "";
			columnTS_LINE_ACT_SUM_VALUE.ReadOnly = true;
			columnTS_LINE_ASSN_LAST_WORK.ReadOnly = true;
			columnTS_LINE_TASK_HIERARCHY.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRow NewLinesRow()
		{
			return (LinesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LinesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LinesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LinesRowChanged != null)
			{
				this.LinesRowChanged(this, new LinesRowChangeEvent((LinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LinesRowChanging != null)
			{
				this.LinesRowChanging(this, new LinesRowChangeEvent((LinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LinesRowDeleted != null)
			{
				this.LinesRowDeleted(this, new LinesRowChangeEvent((LinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LinesRowDeleting != null)
			{
				this.LinesRowDeleting(this, new LinesRowChangeEvent((LinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLinesRow(LinesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LinesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetDataSet.GetSchemaSerializable();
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
	public class ActualsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_LINE_UID;

		private DataColumn columnTS_ACT_START_DATE;

		private DataColumn columnTS_ACT_FINISH_DATE;

		private DataColumn columnTS_ACT_COMMENT;

		private DataColumn columnTS_ACT_PLAN_VALUE;

		private DataColumn columnTS_ACT_VALUE;

		private DataColumn columnTS_ACT_OVT_VALUE;

		private DataColumn columnTS_ACT_NON_BILLABLE_VALUE;

		private DataColumn columnTS_ACT_NON_BILLABLE_OVT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_UIDColumn => columnTS_LINE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_START_DATEColumn => columnTS_ACT_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_FINISH_DATEColumn => columnTS_ACT_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_COMMENTColumn => columnTS_ACT_COMMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_PLAN_VALUEColumn => columnTS_ACT_PLAN_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_VALUEColumn => columnTS_ACT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_OVT_VALUEColumn => columnTS_ACT_OVT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_NON_BILLABLE_VALUEColumn => columnTS_ACT_NON_BILLABLE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_NON_BILLABLE_OVT_VALUEColumn => columnTS_ACT_NON_BILLABLE_OVT_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow this[int index] => (ActualsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActualsRowChangeEventHandler ActualsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActualsRowChangeEventHandler ActualsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActualsRowChangeEventHandler ActualsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActualsRowChangeEventHandler ActualsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsDataTable()
		{
			base.TableName = "Actuals";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ActualsDataTable(DataTable table)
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
		protected ActualsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddActualsRow(ActualsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow AddActualsRow(LinesRow parentLinesRowByLines_Actuals, DateTime TS_ACT_START_DATE, DateTime TS_ACT_FINISH_DATE, string TS_ACT_COMMENT, decimal TS_ACT_PLAN_VALUE, decimal TS_ACT_VALUE, decimal TS_ACT_OVT_VALUE, decimal TS_ACT_NON_BILLABLE_VALUE, decimal TS_ACT_NON_BILLABLE_OVT_VALUE)
		{
			ActualsRow actualsRow = (ActualsRow)NewRow();
			object[] array = new object[9] { null, TS_ACT_START_DATE, TS_ACT_FINISH_DATE, TS_ACT_COMMENT, TS_ACT_PLAN_VALUE, TS_ACT_VALUE, TS_ACT_OVT_VALUE, TS_ACT_NON_BILLABLE_VALUE, TS_ACT_NON_BILLABLE_OVT_VALUE };
			if (parentLinesRowByLines_Actuals != null)
			{
				array[0] = parentLinesRowByLines_Actuals[0];
			}
			actualsRow.ItemArray = array;
			base.Rows.Add(actualsRow);
			return actualsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow FindByTS_LINE_UIDTS_ACT_START_DATE(Guid TS_LINE_UID, DateTime TS_ACT_START_DATE)
		{
			return (ActualsRow)base.Rows.Find(new object[2] { TS_LINE_UID, TS_ACT_START_DATE });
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
			ActualsDataTable actualsDataTable = (ActualsDataTable)base.Clone();
			actualsDataTable.InitVars();
			return actualsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ActualsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_LINE_UID = base.Columns["TS_LINE_UID"];
			columnTS_ACT_START_DATE = base.Columns["TS_ACT_START_DATE"];
			columnTS_ACT_FINISH_DATE = base.Columns["TS_ACT_FINISH_DATE"];
			columnTS_ACT_COMMENT = base.Columns["TS_ACT_COMMENT"];
			columnTS_ACT_PLAN_VALUE = base.Columns["TS_ACT_PLAN_VALUE"];
			columnTS_ACT_VALUE = base.Columns["TS_ACT_VALUE"];
			columnTS_ACT_OVT_VALUE = base.Columns["TS_ACT_OVT_VALUE"];
			columnTS_ACT_NON_BILLABLE_VALUE = base.Columns["TS_ACT_NON_BILLABLE_VALUE"];
			columnTS_ACT_NON_BILLABLE_OVT_VALUE = base.Columns["TS_ACT_NON_BILLABLE_OVT_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_LINE_UID = new DataColumn("TS_LINE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_UID);
			columnTS_ACT_START_DATE = new DataColumn("TS_ACT_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_START_DATE);
			columnTS_ACT_FINISH_DATE = new DataColumn("TS_ACT_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_FINISH_DATE);
			columnTS_ACT_COMMENT = new DataColumn("TS_ACT_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_COMMENT);
			columnTS_ACT_PLAN_VALUE = new DataColumn("TS_ACT_PLAN_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_PLAN_VALUE);
			columnTS_ACT_VALUE = new DataColumn("TS_ACT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_VALUE);
			columnTS_ACT_OVT_VALUE = new DataColumn("TS_ACT_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_OVT_VALUE);
			columnTS_ACT_NON_BILLABLE_VALUE = new DataColumn("TS_ACT_NON_BILLABLE_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_NON_BILLABLE_VALUE);
			columnTS_ACT_NON_BILLABLE_OVT_VALUE = new DataColumn("TS_ACT_NON_BILLABLE_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_NON_BILLABLE_OVT_VALUE);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnTS_LINE_UID, columnTS_ACT_START_DATE }, isPrimaryKey: true));
			columnTS_LINE_UID.AllowDBNull = false;
			columnTS_ACT_START_DATE.AllowDBNull = false;
			columnTS_ACT_FINISH_DATE.AllowDBNull = false;
			columnTS_ACT_PLAN_VALUE.DefaultValue = 0m;
			columnTS_ACT_VALUE.DefaultValue = 0m;
			columnTS_ACT_OVT_VALUE.DefaultValue = 0m;
			columnTS_ACT_NON_BILLABLE_VALUE.DefaultValue = 0m;
			columnTS_ACT_NON_BILLABLE_OVT_VALUE.DefaultValue = 0m;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow NewActualsRow()
		{
			return (ActualsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ActualsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ActualsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ActualsRowChanged != null)
			{
				this.ActualsRowChanged(this, new ActualsRowChangeEvent((ActualsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ActualsRowChanging != null)
			{
				this.ActualsRowChanging(this, new ActualsRowChangeEvent((ActualsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ActualsRowDeleted != null)
			{
				this.ActualsRowDeleted(this, new ActualsRowChangeEvent((ActualsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ActualsRowDeleting != null)
			{
				this.ActualsRowDeleting(this, new ActualsRowChangeEvent((ActualsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveActualsRow(ActualsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ActualsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetDataSet.GetSchemaSerializable();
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
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnTS_UID;

		private DataColumn columnTS_LINE_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_UIDColumn => columnTS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_UIDColumn => columnTS_LINE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DATE_VALUEColumn => columnDATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_VALUEColumn => columnDUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NUM_VALUEColumn => columnNUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_FMTColumn => columnDUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn INDICATOR_VALUEColumn => columnINDICATOR_VALUE;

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
		public CustomFieldsRow AddCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid TS_UID, Guid TS_LINE_UID, Guid MD_PROP_UID, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			CustomFieldsRow customFieldsRow = (CustomFieldsRow)NewRow();
			object[] itemArray = new object[14]
			{
				CUSTOM_FIELD_UID, TS_UID, TS_LINE_UID, MD_PROP_UID, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE, DATE_VALUE, CODE_VALUE,
				DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			customFieldsRow.ItemArray = itemArray;
			base.Rows.Add(customFieldsRow);
			return customFieldsRow;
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
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnTS_UID = base.Columns["TS_UID"];
			columnTS_LINE_UID = base.Columns["TS_LINE_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnTS_UID = new DataColumn("TS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_UID);
			columnTS_LINE_UID = new DataColumn("TS_LINE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnDATE_VALUE = new DataColumn("DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDATE_VALUE);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnTS_UID.AllowDBNull = false;
			columnTS_LINE_UID.AllowDBNull = false;
			columnTEXT_VALUE.MaxLength = 255;
			columnINDICATOR_VALUE.ReadOnly = true;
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
			TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetDataSet.GetSchemaSerializable();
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
	public class ActionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_ACTION_UID;

		private DataColumn columnTS_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnTS_ACTION_ENUM;

		private DataColumn columnTS_ACTION_DATE;

		private DataColumn columnTS_ACTION_COMMENT;

		private DataColumn columnTS_ACTION_CACHED_RES_NAME;

		private DataColumn columnTS_ACTION_IS_HISTORY;

		private DataColumn columnTS_ACTION_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACTION_UIDColumn => columnTS_ACTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_UIDColumn => columnTS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACTION_ENUMColumn => columnTS_ACTION_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACTION_DATEColumn => columnTS_ACTION_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACTION_COMMENTColumn => columnTS_ACTION_COMMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACTION_CACHED_RES_NAMEColumn => columnTS_ACTION_CACHED_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACTION_IS_HISTORYColumn => columnTS_ACTION_IS_HISTORY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACTION_LEVELColumn => columnTS_ACTION_LEVEL;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActionsRow this[int index] => (ActionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActionsRowChangeEventHandler ActionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActionsRowChangeEventHandler ActionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActionsRowChangeEventHandler ActionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActionsRowChangeEventHandler ActionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActionsDataTable()
		{
			base.TableName = "Actions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ActionsDataTable(DataTable table)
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
		protected ActionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddActionsRow(ActionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActionsRow AddActionsRow(Guid TS_ACTION_UID, HeadersRow parentHeadersRowByHeaders_Actions, Guid RES_UID, byte TS_ACTION_ENUM, DateTime TS_ACTION_DATE, string TS_ACTION_COMMENT, string TS_ACTION_CACHED_RES_NAME, bool TS_ACTION_IS_HISTORY, int TS_ACTION_LEVEL)
		{
			ActionsRow actionsRow = (ActionsRow)NewRow();
			object[] array = new object[9] { TS_ACTION_UID, null, RES_UID, TS_ACTION_ENUM, TS_ACTION_DATE, TS_ACTION_COMMENT, TS_ACTION_CACHED_RES_NAME, TS_ACTION_IS_HISTORY, TS_ACTION_LEVEL };
			if (parentHeadersRowByHeaders_Actions != null)
			{
				array[1] = parentHeadersRowByHeaders_Actions[0];
			}
			actionsRow.ItemArray = array;
			base.Rows.Add(actionsRow);
			return actionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActionsRow FindByTS_ACTION_UID(Guid TS_ACTION_UID)
		{
			return (ActionsRow)base.Rows.Find(new object[1] { TS_ACTION_UID });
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
			ActionsDataTable actionsDataTable = (ActionsDataTable)base.Clone();
			actionsDataTable.InitVars();
			return actionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ActionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_ACTION_UID = base.Columns["TS_ACTION_UID"];
			columnTS_UID = base.Columns["TS_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnTS_ACTION_ENUM = base.Columns["TS_ACTION_ENUM"];
			columnTS_ACTION_DATE = base.Columns["TS_ACTION_DATE"];
			columnTS_ACTION_COMMENT = base.Columns["TS_ACTION_COMMENT"];
			columnTS_ACTION_CACHED_RES_NAME = base.Columns["TS_ACTION_CACHED_RES_NAME"];
			columnTS_ACTION_IS_HISTORY = base.Columns["TS_ACTION_IS_HISTORY"];
			columnTS_ACTION_LEVEL = base.Columns["TS_ACTION_LEVEL"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_ACTION_UID = new DataColumn("TS_ACTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_ACTION_UID);
			columnTS_UID = new DataColumn("TS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnTS_ACTION_ENUM = new DataColumn("TS_ACTION_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_ACTION_ENUM);
			columnTS_ACTION_DATE = new DataColumn("TS_ACTION_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACTION_DATE);
			columnTS_ACTION_COMMENT = new DataColumn("TS_ACTION_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_ACTION_COMMENT);
			columnTS_ACTION_CACHED_RES_NAME = new DataColumn("TS_ACTION_CACHED_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_ACTION_CACHED_RES_NAME);
			columnTS_ACTION_IS_HISTORY = new DataColumn("TS_ACTION_IS_HISTORY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_ACTION_IS_HISTORY);
			columnTS_ACTION_LEVEL = new DataColumn("TS_ACTION_LEVEL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTS_ACTION_LEVEL);
			base.Constraints.Add(new UniqueConstraint("Actions_Constraint1", new DataColumn[1] { columnTS_ACTION_UID }, isPrimaryKey: true));
			columnTS_ACTION_UID.AllowDBNull = false;
			columnTS_ACTION_UID.Unique = true;
			columnTS_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnTS_ACTION_ENUM.AllowDBNull = false;
			columnTS_ACTION_DATE.AllowDBNull = false;
			columnTS_ACTION_CACHED_RES_NAME.ReadOnly = true;
			columnTS_ACTION_IS_HISTORY.AllowDBNull = false;
			columnTS_ACTION_LEVEL.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActionsRow NewActionsRow()
		{
			return (ActionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ActionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ActionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ActionsRowChanged != null)
			{
				this.ActionsRowChanged(this, new ActionsRowChangeEvent((ActionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ActionsRowChanging != null)
			{
				this.ActionsRowChanging(this, new ActionsRowChangeEvent((ActionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ActionsRowDeleted != null)
			{
				this.ActionsRowDeleted(this, new ActionsRowChangeEvent((ActionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ActionsRowDeleting != null)
			{
				this.ActionsRowDeleting(this, new ActionsRowChangeEvent((ActionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveActionsRow(ActionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ActionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetDataSet.GetSchemaSerializable();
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
	public class AuditsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_ACT_AUD_UID;

		private DataColumn columnTS_ACT_AUD_OPERATION_ENUM;

		private DataColumn columnTS_LINE_UID;

		private DataColumn columnTS_ACT_START_DATE;

		private DataColumn columnTS_ACT_FINISH_DATE;

		private DataColumn columnTS_ACT_AUD_SEQUENCE;

		private DataColumn columnRES_UID;

		private DataColumn columnTS_ACT_AUD_DELTA_VALUE;

		private DataColumn columnTS_ACT_AUD_OVT_DELTA_VALUE;

		private DataColumn columnTS_ACT_AUD_NONBILL_DELTA_VALUE;

		private DataColumn columnTS_ACT_AUD_NONBILL_OVT_DELTA_VALUE;

		private DataColumn columnTS_ACT_AUD_CACHED_RES_NAME;

		private DataColumn columnTS_ACT_AUD_IS_PROCESSED;

		private DataColumn columnTS_ACT_AUD_RES_ROLE;

		private DataColumn columnTS_ACT_AUD_PLAN_DELTA_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_UIDColumn => columnTS_ACT_AUD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_OPERATION_ENUMColumn => columnTS_ACT_AUD_OPERATION_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_UIDColumn => columnTS_LINE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_START_DATEColumn => columnTS_ACT_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_FINISH_DATEColumn => columnTS_ACT_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_SEQUENCEColumn => columnTS_ACT_AUD_SEQUENCE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_DELTA_VALUEColumn => columnTS_ACT_AUD_DELTA_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_OVT_DELTA_VALUEColumn => columnTS_ACT_AUD_OVT_DELTA_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_NONBILL_DELTA_VALUEColumn => columnTS_ACT_AUD_NONBILL_DELTA_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn => columnTS_ACT_AUD_NONBILL_OVT_DELTA_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_CACHED_RES_NAMEColumn => columnTS_ACT_AUD_CACHED_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_IS_PROCESSEDColumn => columnTS_ACT_AUD_IS_PROCESSED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_RES_ROLEColumn => columnTS_ACT_AUD_RES_ROLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_PLAN_DELTA_VALUEColumn => columnTS_ACT_AUD_PLAN_DELTA_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditsRow this[int index] => (AuditsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AuditsRowChangeEventHandler AuditsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AuditsRowChangeEventHandler AuditsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AuditsRowChangeEventHandler AuditsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AuditsRowChangeEventHandler AuditsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditsDataTable()
		{
			base.TableName = "Audits";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AuditsDataTable(DataTable table)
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
		protected AuditsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAuditsRow(AuditsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditsRow AddAuditsRow(Guid TS_ACT_AUD_UID, byte TS_ACT_AUD_OPERATION_ENUM, LinesRow parentLinesRowByLines_Audits, DateTime TS_ACT_START_DATE, DateTime TS_ACT_FINISH_DATE, long TS_ACT_AUD_SEQUENCE, Guid RES_UID, decimal TS_ACT_AUD_DELTA_VALUE, decimal TS_ACT_AUD_OVT_DELTA_VALUE, decimal TS_ACT_AUD_NONBILL_DELTA_VALUE, decimal TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE, string TS_ACT_AUD_CACHED_RES_NAME, bool TS_ACT_AUD_IS_PROCESSED, byte TS_ACT_AUD_RES_ROLE, decimal TS_ACT_AUD_PLAN_DELTA_VALUE)
		{
			AuditsRow auditsRow = (AuditsRow)NewRow();
			object[] array = new object[15]
			{
				TS_ACT_AUD_UID, TS_ACT_AUD_OPERATION_ENUM, null, TS_ACT_START_DATE, TS_ACT_FINISH_DATE, TS_ACT_AUD_SEQUENCE, RES_UID, TS_ACT_AUD_DELTA_VALUE, TS_ACT_AUD_OVT_DELTA_VALUE, TS_ACT_AUD_NONBILL_DELTA_VALUE,
				TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE, TS_ACT_AUD_CACHED_RES_NAME, TS_ACT_AUD_IS_PROCESSED, TS_ACT_AUD_RES_ROLE, TS_ACT_AUD_PLAN_DELTA_VALUE
			};
			if (parentLinesRowByLines_Audits != null)
			{
				array[2] = parentLinesRowByLines_Audits[0];
			}
			auditsRow.ItemArray = array;
			base.Rows.Add(auditsRow);
			return auditsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditsRow FindByTS_ACT_AUD_UIDTS_ACT_AUD_OPERATION_ENUMTS_LINE_UIDTS_ACT_START_DATE(Guid TS_ACT_AUD_UID, byte TS_ACT_AUD_OPERATION_ENUM, Guid TS_LINE_UID, DateTime TS_ACT_START_DATE)
		{
			return (AuditsRow)base.Rows.Find(new object[4] { TS_ACT_AUD_UID, TS_ACT_AUD_OPERATION_ENUM, TS_LINE_UID, TS_ACT_START_DATE });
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
			AuditsDataTable auditsDataTable = (AuditsDataTable)base.Clone();
			auditsDataTable.InitVars();
			return auditsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AuditsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_ACT_AUD_UID = base.Columns["TS_ACT_AUD_UID"];
			columnTS_ACT_AUD_OPERATION_ENUM = base.Columns["TS_ACT_AUD_OPERATION_ENUM"];
			columnTS_LINE_UID = base.Columns["TS_LINE_UID"];
			columnTS_ACT_START_DATE = base.Columns["TS_ACT_START_DATE"];
			columnTS_ACT_FINISH_DATE = base.Columns["TS_ACT_FINISH_DATE"];
			columnTS_ACT_AUD_SEQUENCE = base.Columns["TS_ACT_AUD_SEQUENCE"];
			columnRES_UID = base.Columns["RES_UID"];
			columnTS_ACT_AUD_DELTA_VALUE = base.Columns["TS_ACT_AUD_DELTA_VALUE"];
			columnTS_ACT_AUD_OVT_DELTA_VALUE = base.Columns["TS_ACT_AUD_OVT_DELTA_VALUE"];
			columnTS_ACT_AUD_NONBILL_DELTA_VALUE = base.Columns["TS_ACT_AUD_NONBILL_DELTA_VALUE"];
			columnTS_ACT_AUD_NONBILL_OVT_DELTA_VALUE = base.Columns["TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE"];
			columnTS_ACT_AUD_CACHED_RES_NAME = base.Columns["TS_ACT_AUD_CACHED_RES_NAME"];
			columnTS_ACT_AUD_IS_PROCESSED = base.Columns["TS_ACT_AUD_IS_PROCESSED"];
			columnTS_ACT_AUD_RES_ROLE = base.Columns["TS_ACT_AUD_RES_ROLE"];
			columnTS_ACT_AUD_PLAN_DELTA_VALUE = base.Columns["TS_ACT_AUD_PLAN_DELTA_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_ACT_AUD_UID = new DataColumn("TS_ACT_AUD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_UID);
			columnTS_ACT_AUD_OPERATION_ENUM = new DataColumn("TS_ACT_AUD_OPERATION_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_OPERATION_ENUM);
			columnTS_LINE_UID = new DataColumn("TS_LINE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_UID);
			columnTS_ACT_START_DATE = new DataColumn("TS_ACT_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_START_DATE);
			columnTS_ACT_FINISH_DATE = new DataColumn("TS_ACT_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_FINISH_DATE);
			columnTS_ACT_AUD_SEQUENCE = new DataColumn("TS_ACT_AUD_SEQUENCE", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_SEQUENCE);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnTS_ACT_AUD_DELTA_VALUE = new DataColumn("TS_ACT_AUD_DELTA_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_DELTA_VALUE);
			columnTS_ACT_AUD_OVT_DELTA_VALUE = new DataColumn("TS_ACT_AUD_OVT_DELTA_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_OVT_DELTA_VALUE);
			columnTS_ACT_AUD_NONBILL_DELTA_VALUE = new DataColumn("TS_ACT_AUD_NONBILL_DELTA_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_NONBILL_DELTA_VALUE);
			columnTS_ACT_AUD_NONBILL_OVT_DELTA_VALUE = new DataColumn("TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_NONBILL_OVT_DELTA_VALUE);
			columnTS_ACT_AUD_CACHED_RES_NAME = new DataColumn("TS_ACT_AUD_CACHED_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_CACHED_RES_NAME);
			columnTS_ACT_AUD_IS_PROCESSED = new DataColumn("TS_ACT_AUD_IS_PROCESSED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_IS_PROCESSED);
			columnTS_ACT_AUD_RES_ROLE = new DataColumn("TS_ACT_AUD_RES_ROLE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_RES_ROLE);
			columnTS_ACT_AUD_PLAN_DELTA_VALUE = new DataColumn("TS_ACT_AUD_PLAN_DELTA_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_PLAN_DELTA_VALUE);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[4] { columnTS_ACT_AUD_UID, columnTS_ACT_AUD_OPERATION_ENUM, columnTS_LINE_UID, columnTS_ACT_START_DATE }, isPrimaryKey: true));
			columnTS_ACT_AUD_UID.AllowDBNull = false;
			columnTS_ACT_AUD_OPERATION_ENUM.AllowDBNull = false;
			columnTS_LINE_UID.AllowDBNull = false;
			columnTS_ACT_START_DATE.AllowDBNull = false;
			columnTS_ACT_FINISH_DATE.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnTS_ACT_AUD_CACHED_RES_NAME.ReadOnly = true;
			columnTS_ACT_AUD_RES_ROLE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditsRow NewAuditsRow()
		{
			return (AuditsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AuditsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AuditsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AuditsRowChanged != null)
			{
				this.AuditsRowChanged(this, new AuditsRowChangeEvent((AuditsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AuditsRowChanging != null)
			{
				this.AuditsRowChanging(this, new AuditsRowChangeEvent((AuditsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AuditsRowDeleted != null)
			{
				this.AuditsRowDeleted(this, new AuditsRowChangeEvent((AuditsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AuditsRowDeleting != null)
			{
				this.AuditsRowDeleting(this, new AuditsRowChangeEvent((AuditsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAuditsRow(AuditsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AuditsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetDataSet.GetSchemaSerializable();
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
	public class StatusingChangeLogDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnENTITY_TYPE;

		private DataColumn columnENTITY_UID;

		private DataColumn columnPID;

		private DataColumn columnVALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTITY_TYPEColumn => columnENTITY_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTITY_UIDColumn => columnENTITY_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PIDColumn => columnPID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn VALUEColumn => columnVALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingChangeLogRow this[int index] => (StatusingChangeLogRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusingChangeLogRowChangeEventHandler StatusingChangeLogRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusingChangeLogRowChangeEventHandler StatusingChangeLogRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusingChangeLogRowChangeEventHandler StatusingChangeLogRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusingChangeLogRowChangeEventHandler StatusingChangeLogRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingChangeLogDataTable()
		{
			base.TableName = "StatusingChangeLog";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusingChangeLogDataTable(DataTable table)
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
		protected StatusingChangeLogDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddStatusingChangeLogRow(StatusingChangeLogRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingChangeLogRow AddStatusingChangeLogRow(Guid PROJ_UID, int ENTITY_TYPE, Guid ENTITY_UID, int PID, string VALUE)
		{
			StatusingChangeLogRow statusingChangeLogRow = (StatusingChangeLogRow)NewRow();
			object[] itemArray = new object[5] { PROJ_UID, ENTITY_TYPE, ENTITY_UID, PID, VALUE };
			statusingChangeLogRow.ItemArray = itemArray;
			base.Rows.Add(statusingChangeLogRow);
			return statusingChangeLogRow;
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
			StatusingChangeLogDataTable statusingChangeLogDataTable = (StatusingChangeLogDataTable)base.Clone();
			statusingChangeLogDataTable.InitVars();
			return statusingChangeLogDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new StatusingChangeLogDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnENTITY_TYPE = base.Columns["ENTITY_TYPE"];
			columnENTITY_UID = base.Columns["ENTITY_UID"];
			columnPID = base.Columns["PID"];
			columnVALUE = base.Columns["VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnENTITY_TYPE = new DataColumn("ENTITY_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnENTITY_TYPE);
			columnENTITY_UID = new DataColumn("ENTITY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENTITY_UID);
			columnPID = new DataColumn("PID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPID);
			columnVALUE = new DataColumn("VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnVALUE);
			columnPROJ_UID.AllowDBNull = false;
			columnENTITY_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingChangeLogRow NewStatusingChangeLogRow()
		{
			return (StatusingChangeLogRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new StatusingChangeLogRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(StatusingChangeLogRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.StatusingChangeLogRowChanged != null)
			{
				this.StatusingChangeLogRowChanged(this, new StatusingChangeLogRowChangeEvent((StatusingChangeLogRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.StatusingChangeLogRowChanging != null)
			{
				this.StatusingChangeLogRowChanging(this, new StatusingChangeLogRowChangeEvent((StatusingChangeLogRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.StatusingChangeLogRowDeleted != null)
			{
				this.StatusingChangeLogRowDeleted(this, new StatusingChangeLogRowChangeEvent((StatusingChangeLogRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.StatusingChangeLogRowDeleting != null)
			{
				this.StatusingChangeLogRowDeleting(this, new StatusingChangeLogRowChangeEvent((StatusingChangeLogRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveStatusingChangeLogRow(StatusingChangeLogRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "StatusingChangeLogDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetDataSet.GetSchemaSerializable();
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

	public class HeadersRow : DataRow
	{
		private HeadersDataTable tableHeaders;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				return (Guid)base[tableHeaders.TS_UIDColumn];
			}
			set
			{
				base[tableHeaders.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_NAME
		{
			get
			{
				try
				{
					return (string)base[tableHeaders.TS_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_NAME' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WPRD_UID
		{
			get
			{
				return (Guid)base[tableHeaders.WPRD_UIDColumn];
			}
			set
			{
				base[tableHeaders.WPRD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_COMMENTS
		{
			get
			{
				try
				{
					return (string)base[tableHeaders.TS_COMMENTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_COMMENTS' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_COMMENTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_CREATOR_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableHeaders.TS_CREATOR_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_CREATOR_RES_UID' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_CREATOR_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_ENTRY_MODE_ENUM
		{
			get
			{
				return (byte)base[tableHeaders.TS_ENTRY_MODE_ENUMColumn];
			}
			set
			{
				base[tableHeaders.TS_ENTRY_MODE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_STATUS_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableHeaders.TS_STATUS_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_STATUS_ENUM' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_STATUS_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_WEEK_STARTS_ON
		{
			get
			{
				try
				{
					return (byte)base[tableHeaders.TS_WEEK_STARTS_ONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_WEEK_STARTS_ON' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_WEEK_STARTS_ONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableHeaders.RES_UIDColumn];
			}
			set
			{
				base[tableHeaders.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_TIMESHEET_MGR_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableHeaders.RES_TIMESHEET_MGR_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TIMESHEET_MGR_UID' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.RES_TIMESHEET_MGR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_CACHED_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableHeaders.TS_CACHED_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_CACHED_RES_NAME' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_CACHED_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_CACHED_CREATOR_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableHeaders.TS_CACHED_CREATOR_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_CACHED_CREATOR_RES_NAME' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_CACHED_CREATOR_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_IS_PROCESSED
		{
			get
			{
				try
				{
					return (bool)base[tableHeaders.TS_IS_PROCESSEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_IS_PROCESSED' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_IS_PROCESSEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_IS_CONTROLLED_BY_OWNER
		{
			get
			{
				try
				{
					return (bool)base[tableHeaders.TS_IS_CONTROLLED_BY_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_IS_CONTROLLED_BY_OWNER' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_IS_CONTROLLED_BY_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_TOTAL_ACT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableHeaders.TS_TOTAL_ACT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_TOTAL_ACT_VALUE' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_TOTAL_ACT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_TOTAL_ACT_OVT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableHeaders.TS_TOTAL_ACT_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_TOTAL_ACT_OVT_VALUE' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_TOTAL_ACT_OVT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_TOTAL_ACT_NON_BILLABLE_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableHeaders.TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_TOTAL_ACT_NON_BILLABLE_VALUE' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableHeaders.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_GRAND_TOTAL_ACT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableHeaders.TS_GRAND_TOTAL_ACT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_GRAND_TOTAL_ACT_VALUE' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_GRAND_TOTAL_ACT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_PRELOAD_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableHeaders.TS_PRELOAD_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_PRELOAD_TYPE' in table 'Headers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableHeaders.TS_PRELOAD_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal HeadersRow(DataRowBuilder rb)
			: base(rb)
		{
			tableHeaders = (HeadersDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_NAMENull()
		{
			return IsNull(tableHeaders.TS_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_NAMENull()
		{
			base[tableHeaders.TS_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_COMMENTSNull()
		{
			return IsNull(tableHeaders.TS_COMMENTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_COMMENTSNull()
		{
			base[tableHeaders.TS_COMMENTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_CREATOR_RES_UIDNull()
		{
			return IsNull(tableHeaders.TS_CREATOR_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_CREATOR_RES_UIDNull()
		{
			base[tableHeaders.TS_CREATOR_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_STATUS_ENUMNull()
		{
			return IsNull(tableHeaders.TS_STATUS_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_STATUS_ENUMNull()
		{
			base[tableHeaders.TS_STATUS_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_WEEK_STARTS_ONNull()
		{
			return IsNull(tableHeaders.TS_WEEK_STARTS_ONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_WEEK_STARTS_ONNull()
		{
			base[tableHeaders.TS_WEEK_STARTS_ONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TIMESHEET_MGR_UIDNull()
		{
			return IsNull(tableHeaders.RES_TIMESHEET_MGR_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TIMESHEET_MGR_UIDNull()
		{
			base[tableHeaders.RES_TIMESHEET_MGR_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_CACHED_RES_NAMENull()
		{
			return IsNull(tableHeaders.TS_CACHED_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_CACHED_RES_NAMENull()
		{
			base[tableHeaders.TS_CACHED_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_CACHED_CREATOR_RES_NAMENull()
		{
			return IsNull(tableHeaders.TS_CACHED_CREATOR_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_CACHED_CREATOR_RES_NAMENull()
		{
			base[tableHeaders.TS_CACHED_CREATOR_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_IS_PROCESSEDNull()
		{
			return IsNull(tableHeaders.TS_IS_PROCESSEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_IS_PROCESSEDNull()
		{
			base[tableHeaders.TS_IS_PROCESSEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_IS_CONTROLLED_BY_OWNERNull()
		{
			return IsNull(tableHeaders.TS_IS_CONTROLLED_BY_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_IS_CONTROLLED_BY_OWNERNull()
		{
			base[tableHeaders.TS_IS_CONTROLLED_BY_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_TOTAL_ACT_VALUENull()
		{
			return IsNull(tableHeaders.TS_TOTAL_ACT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_TOTAL_ACT_VALUENull()
		{
			base[tableHeaders.TS_TOTAL_ACT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_TOTAL_ACT_OVT_VALUENull()
		{
			return IsNull(tableHeaders.TS_TOTAL_ACT_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_TOTAL_ACT_OVT_VALUENull()
		{
			base[tableHeaders.TS_TOTAL_ACT_OVT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_TOTAL_ACT_NON_BILLABLE_VALUENull()
		{
			return IsNull(tableHeaders.TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_TOTAL_ACT_NON_BILLABLE_VALUENull()
		{
			base[tableHeaders.TS_TOTAL_ACT_NON_BILLABLE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			return IsNull(tableHeaders.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			base[tableHeaders.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_GRAND_TOTAL_ACT_VALUENull()
		{
			return IsNull(tableHeaders.TS_GRAND_TOTAL_ACT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_GRAND_TOTAL_ACT_VALUENull()
		{
			base[tableHeaders.TS_GRAND_TOTAL_ACT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_PRELOAD_TYPENull()
		{
			return IsNull(tableHeaders.TS_PRELOAD_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_PRELOAD_TYPENull()
		{
			base[tableHeaders.TS_PRELOAD_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRow[] GetLinesRows()
		{
			if (base.Table.ChildRelations["Headers_Lines"] == null)
			{
				return new LinesRow[0];
			}
			return (LinesRow[])GetChildRows(base.Table.ChildRelations["Headers_Lines"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActionsRow[] GetActionsRows()
		{
			if (base.Table.ChildRelations["Headers_Actions"] == null)
			{
				return new ActionsRow[0];
			}
			return (ActionsRow[])GetChildRows(base.Table.ChildRelations["Headers_Actions"]);
		}
	}

	public class LinesRow : DataRow
	{
		private LinesDataTable tableLines;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableLines.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableLines.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				return (Guid)base[tableLines.TS_UIDColumn];
			}
			set
			{
				base[tableLines.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLines.ASSN_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UID' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLines.TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_UID' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLines.PROJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_UID' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_CLASS_UID
		{
			get
			{
				return (Guid)base[tableLines.TS_LINE_CLASS_UIDColumn];
			}
			set
			{
				base[tableLines.TS_LINE_CLASS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_COMMENT
		{
			get
			{
				try
				{
					return (string)base[tableLines.TS_LINE_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_COMMENT' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_LINE_VALIDATION_TYPE
		{
			get
			{
				return (byte)base[tableLines.TS_LINE_VALIDATION_TYPEColumn];
			}
			set
			{
				base[tableLines.TS_LINE_VALIDATION_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_ASSIGN_NAME
		{
			get
			{
				return (string)base[tableLines.TS_LINE_CACHED_ASSIGN_NAMEColumn];
			}
			set
			{
				base[tableLines.TS_LINE_CACHED_ASSIGN_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_PROJ_NAME
		{
			get
			{
				return (string)base[tableLines.TS_LINE_CACHED_PROJ_NAMEColumn];
			}
			set
			{
				base[tableLines.TS_LINE_CACHED_PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_PROJ_REVISION_COUNTER
		{
			get
			{
				try
				{
					return (string)base[tableLines.TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CACHED_PROJ_REVISION_COUNTER' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_PROJ_REVISION_RANK
		{
			get
			{
				try
				{
					return (string)base[tableLines.TS_LINE_CACHED_PROJ_REVISION_RANKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CACHED_PROJ_REVISION_RANK' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_CACHED_PROJ_REVISION_RANKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_IS_CACHED
		{
			get
			{
				try
				{
					return (string)base[tableLines.TS_LINE_IS_CACHEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_IS_CACHED' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_IS_CACHEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_LINE_ACT_SUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableLines.TS_LINE_ACT_SUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_ACT_SUM_VALUE' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_ACT_SUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_LINE_STATUS
		{
			get
			{
				try
				{
					return (byte)base[tableLines.TS_LINE_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_STATUS' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_STATUSColumn] = value;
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
					return (DateTime)base[tableLines.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_LINE_ASSN_LAST_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableLines.TS_LINE_ASSN_LAST_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_ASSN_LAST_WORK' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_ASSN_LAST_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_TASK_HIERARCHY
		{
			get
			{
				try
				{
					return (string)base[tableLines.TS_LINE_TASK_HIERARCHYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_TASK_HIERARCHY' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_TASK_HIERARCHYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_TRANS_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableLines.ASSN_TRANS_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_UID' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.ASSN_TRANS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_LINE_ADDED_IN_TS
		{
			get
			{
				try
				{
					return (bool)base[tableLines.TS_LINE_ADDED_IN_TSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_ADDED_IN_TS' in table 'Lines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLines.TS_LINE_ADDED_IN_TSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersRow HeadersRow
		{
			get
			{
				return (HeadersRow)GetParentRow(base.Table.ParentRelations["Headers_Lines"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["Headers_Lines"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LinesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLines = (LinesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UIDNull()
		{
			return IsNull(tableLines.ASSN_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UIDNull()
		{
			base[tableLines.ASSN_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_UIDNull()
		{
			return IsNull(tableLines.TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_UIDNull()
		{
			base[tableLines.TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_UIDNull()
		{
			return IsNull(tableLines.PROJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_UIDNull()
		{
			base[tableLines.PROJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_COMMENTNull()
		{
			return IsNull(tableLines.TS_LINE_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_COMMENTNull()
		{
			base[tableLines.TS_LINE_COMMENTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CACHED_PROJ_REVISION_COUNTERNull()
		{
			return IsNull(tableLines.TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CACHED_PROJ_REVISION_COUNTERNull()
		{
			base[tableLines.TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CACHED_PROJ_REVISION_RANKNull()
		{
			return IsNull(tableLines.TS_LINE_CACHED_PROJ_REVISION_RANKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CACHED_PROJ_REVISION_RANKNull()
		{
			base[tableLines.TS_LINE_CACHED_PROJ_REVISION_RANKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_IS_CACHEDNull()
		{
			return IsNull(tableLines.TS_LINE_IS_CACHEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_IS_CACHEDNull()
		{
			base[tableLines.TS_LINE_IS_CACHEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_ACT_SUM_VALUENull()
		{
			return IsNull(tableLines.TS_LINE_ACT_SUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_ACT_SUM_VALUENull()
		{
			base[tableLines.TS_LINE_ACT_SUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_STATUSNull()
		{
			return IsNull(tableLines.TS_LINE_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_STATUSNull()
		{
			base[tableLines.TS_LINE_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableLines.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableLines.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_ASSN_LAST_WORKNull()
		{
			return IsNull(tableLines.TS_LINE_ASSN_LAST_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_ASSN_LAST_WORKNull()
		{
			base[tableLines.TS_LINE_ASSN_LAST_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_TASK_HIERARCHYNull()
		{
			return IsNull(tableLines.TS_LINE_TASK_HIERARCHYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_TASK_HIERARCHYNull()
		{
			base[tableLines.TS_LINE_TASK_HIERARCHYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_UIDNull()
		{
			return IsNull(tableLines.ASSN_TRANS_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_UIDNull()
		{
			base[tableLines.ASSN_TRANS_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_ADDED_IN_TSNull()
		{
			return IsNull(tableLines.TS_LINE_ADDED_IN_TSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_ADDED_IN_TSNull()
		{
			base[tableLines.TS_LINE_ADDED_IN_TSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow[] GetActualsRows()
		{
			if (base.Table.ChildRelations["Lines_Actuals"] == null)
			{
				return new ActualsRow[0];
			}
			return (ActualsRow[])GetChildRows(base.Table.ChildRelations["Lines_Actuals"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditsRow[] GetAuditsRows()
		{
			if (base.Table.ChildRelations["Lines_Audits"] == null)
			{
				return new AuditsRow[0];
			}
			return (AuditsRow[])GetChildRows(base.Table.ChildRelations["Lines_Audits"]);
		}
	}

	public class ActualsRow : DataRow
	{
		private ActualsDataTable tableActuals;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableActuals.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableActuals.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_START_DATE
		{
			get
			{
				return (DateTime)base[tableActuals.TS_ACT_START_DATEColumn];
			}
			set
			{
				base[tableActuals.TS_ACT_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_FINISH_DATE
		{
			get
			{
				return (DateTime)base[tableActuals.TS_ACT_FINISH_DATEColumn];
			}
			set
			{
				base[tableActuals.TS_ACT_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_ACT_COMMENT
		{
			get
			{
				try
				{
					return (string)base[tableActuals.TS_ACT_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_COMMENT' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_PLAN_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_PLAN_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_PLAN_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_PLAN_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_OVT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_OVT_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_OVT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_NON_BILLABLE_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_NON_BILLABLE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_NON_BILLABLE_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_NON_BILLABLE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_NON_BILLABLE_OVT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_NON_BILLABLE_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_NON_BILLABLE_OVT_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_NON_BILLABLE_OVT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRow LinesRow
		{
			get
			{
				return (LinesRow)GetParentRow(base.Table.ParentRelations["Lines_Actuals"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["Lines_Actuals"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ActualsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableActuals = (ActualsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_COMMENTNull()
		{
			return IsNull(tableActuals.TS_ACT_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_COMMENTNull()
		{
			base[tableActuals.TS_ACT_COMMENTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_PLAN_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_PLAN_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_PLAN_VALUENull()
		{
			base[tableActuals.TS_ACT_PLAN_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_VALUENull()
		{
			base[tableActuals.TS_ACT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_OVT_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_OVT_VALUENull()
		{
			base[tableActuals.TS_ACT_OVT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_NON_BILLABLE_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_NON_BILLABLE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_NON_BILLABLE_VALUENull()
		{
			base[tableActuals.TS_ACT_NON_BILLABLE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_NON_BILLABLE_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			base[tableActuals.TS_ACT_NON_BILLABLE_OVT_VALUEColumn] = Convert.DBNull;
		}
	}

	public class CustomFieldsRow : DataRow
	{
		private CustomFieldsDataTable tableCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.TS_UIDColumn];
			}
			set
			{
				base[tableCustomFields.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableCustomFields.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte FIELD_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.FIELD_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FLAG_VALUE
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.FLAG_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TEXT_VALUE
		{
			get
			{
				try
				{
					return (string)base[tableCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.TEXT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DATE_VALUE
		{
			get
			{
				try
				{
					return (DateTime)base[tableCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.DATE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DUR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int INDICATOR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.INDICATOR_VALUEColumn] = value;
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
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class ActionsRow : DataRow
	{
		private ActionsDataTable tableActions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_ACTION_UID
		{
			get
			{
				return (Guid)base[tableActions.TS_ACTION_UIDColumn];
			}
			set
			{
				base[tableActions.TS_ACTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				return (Guid)base[tableActions.TS_UIDColumn];
			}
			set
			{
				base[tableActions.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableActions.RES_UIDColumn];
			}
			set
			{
				base[tableActions.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_ACTION_ENUM
		{
			get
			{
				return (byte)base[tableActions.TS_ACTION_ENUMColumn];
			}
			set
			{
				base[tableActions.TS_ACTION_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACTION_DATE
		{
			get
			{
				return (DateTime)base[tableActions.TS_ACTION_DATEColumn];
			}
			set
			{
				base[tableActions.TS_ACTION_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_ACTION_COMMENT
		{
			get
			{
				try
				{
					return (string)base[tableActions.TS_ACTION_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACTION_COMMENT' in table 'Actions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActions.TS_ACTION_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_ACTION_CACHED_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableActions.TS_ACTION_CACHED_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACTION_CACHED_RES_NAME' in table 'Actions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActions.TS_ACTION_CACHED_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_ACTION_IS_HISTORY
		{
			get
			{
				return (bool)base[tableActions.TS_ACTION_IS_HISTORYColumn];
			}
			set
			{
				base[tableActions.TS_ACTION_IS_HISTORYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TS_ACTION_LEVEL
		{
			get
			{
				return (int)base[tableActions.TS_ACTION_LEVELColumn];
			}
			set
			{
				base[tableActions.TS_ACTION_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersRow HeadersRow
		{
			get
			{
				return (HeadersRow)GetParentRow(base.Table.ParentRelations["Headers_Actions"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["Headers_Actions"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ActionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableActions = (ActionsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACTION_COMMENTNull()
		{
			return IsNull(tableActions.TS_ACTION_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACTION_COMMENTNull()
		{
			base[tableActions.TS_ACTION_COMMENTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACTION_CACHED_RES_NAMENull()
		{
			return IsNull(tableActions.TS_ACTION_CACHED_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACTION_CACHED_RES_NAMENull()
		{
			base[tableActions.TS_ACTION_CACHED_RES_NAMEColumn] = Convert.DBNull;
		}
	}

	public class AuditsRow : DataRow
	{
		private AuditsDataTable tableAudits;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_ACT_AUD_UID
		{
			get
			{
				return (Guid)base[tableAudits.TS_ACT_AUD_UIDColumn];
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_ACT_AUD_OPERATION_ENUM
		{
			get
			{
				return (byte)base[tableAudits.TS_ACT_AUD_OPERATION_ENUMColumn];
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_OPERATION_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableAudits.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableAudits.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_START_DATE
		{
			get
			{
				return (DateTime)base[tableAudits.TS_ACT_START_DATEColumn];
			}
			set
			{
				base[tableAudits.TS_ACT_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_FINISH_DATE
		{
			get
			{
				return (DateTime)base[tableAudits.TS_ACT_FINISH_DATEColumn];
			}
			set
			{
				base[tableAudits.TS_ACT_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long TS_ACT_AUD_SEQUENCE
		{
			get
			{
				try
				{
					return (long)base[tableAudits.TS_ACT_AUD_SEQUENCEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_SEQUENCE' in table 'Audits' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_SEQUENCEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableAudits.RES_UIDColumn];
			}
			set
			{
				base[tableAudits.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_AUD_DELTA_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableAudits.TS_ACT_AUD_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_DELTA_VALUE' in table 'Audits' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_DELTA_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_AUD_OVT_DELTA_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableAudits.TS_ACT_AUD_OVT_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_OVT_DELTA_VALUE' in table 'Audits' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_OVT_DELTA_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_AUD_NONBILL_DELTA_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableAudits.TS_ACT_AUD_NONBILL_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_NONBILL_DELTA_VALUE' in table 'Audits' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_NONBILL_DELTA_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableAudits.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE' in table 'Audits' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_ACT_AUD_CACHED_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAudits.TS_ACT_AUD_CACHED_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_CACHED_RES_NAME' in table 'Audits' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_CACHED_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_ACT_AUD_IS_PROCESSED
		{
			get
			{
				try
				{
					return (bool)base[tableAudits.TS_ACT_AUD_IS_PROCESSEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_IS_PROCESSED' in table 'Audits' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_IS_PROCESSEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_ACT_AUD_RES_ROLE
		{
			get
			{
				return (byte)base[tableAudits.TS_ACT_AUD_RES_ROLEColumn];
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_RES_ROLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_AUD_PLAN_DELTA_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableAudits.TS_ACT_AUD_PLAN_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_PLAN_DELTA_VALUE' in table 'Audits' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAudits.TS_ACT_AUD_PLAN_DELTA_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRow LinesRow
		{
			get
			{
				return (LinesRow)GetParentRow(base.Table.ParentRelations["Lines_Audits"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["Lines_Audits"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AuditsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAudits = (AuditsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_SEQUENCENull()
		{
			return IsNull(tableAudits.TS_ACT_AUD_SEQUENCEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_SEQUENCENull()
		{
			base[tableAudits.TS_ACT_AUD_SEQUENCEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_DELTA_VALUENull()
		{
			return IsNull(tableAudits.TS_ACT_AUD_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_DELTA_VALUENull()
		{
			base[tableAudits.TS_ACT_AUD_DELTA_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_OVT_DELTA_VALUENull()
		{
			return IsNull(tableAudits.TS_ACT_AUD_OVT_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_OVT_DELTA_VALUENull()
		{
			base[tableAudits.TS_ACT_AUD_OVT_DELTA_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_NONBILL_DELTA_VALUENull()
		{
			return IsNull(tableAudits.TS_ACT_AUD_NONBILL_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_NONBILL_DELTA_VALUENull()
		{
			base[tableAudits.TS_ACT_AUD_NONBILL_DELTA_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_NONBILL_OVT_DELTA_VALUENull()
		{
			return IsNull(tableAudits.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_NONBILL_OVT_DELTA_VALUENull()
		{
			base[tableAudits.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_CACHED_RES_NAMENull()
		{
			return IsNull(tableAudits.TS_ACT_AUD_CACHED_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_CACHED_RES_NAMENull()
		{
			base[tableAudits.TS_ACT_AUD_CACHED_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_IS_PROCESSEDNull()
		{
			return IsNull(tableAudits.TS_ACT_AUD_IS_PROCESSEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_IS_PROCESSEDNull()
		{
			base[tableAudits.TS_ACT_AUD_IS_PROCESSEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_PLAN_DELTA_VALUENull()
		{
			return IsNull(tableAudits.TS_ACT_AUD_PLAN_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_PLAN_DELTA_VALUENull()
		{
			base[tableAudits.TS_ACT_AUD_PLAN_DELTA_VALUEColumn] = Convert.DBNull;
		}
	}

	public class StatusingChangeLogRow : DataRow
	{
		private StatusingChangeLogDataTable tableStatusingChangeLog;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableStatusingChangeLog.PROJ_UIDColumn];
			}
			set
			{
				base[tableStatusingChangeLog.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ENTITY_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableStatusingChangeLog.ENTITY_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENTITY_TYPE' in table 'StatusingChangeLog' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingChangeLog.ENTITY_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENTITY_UID
		{
			get
			{
				return (Guid)base[tableStatusingChangeLog.ENTITY_UIDColumn];
			}
			set
			{
				base[tableStatusingChangeLog.ENTITY_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PID
		{
			get
			{
				try
				{
					return (int)base[tableStatusingChangeLog.PIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PID' in table 'StatusingChangeLog' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingChangeLog.PIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string VALUE
		{
			get
			{
				try
				{
					return (string)base[tableStatusingChangeLog.VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'VALUE' in table 'StatusingChangeLog' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingChangeLog.VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusingChangeLogRow(DataRowBuilder rb)
			: base(rb)
		{
			tableStatusingChangeLog = (StatusingChangeLogDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENTITY_TYPENull()
		{
			return IsNull(tableStatusingChangeLog.ENTITY_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENTITY_TYPENull()
		{
			base[tableStatusingChangeLog.ENTITY_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPIDNull()
		{
			return IsNull(tableStatusingChangeLog.PIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPIDNull()
		{
			base[tableStatusingChangeLog.PIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsVALUENull()
		{
			return IsNull(tableStatusingChangeLog.VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetVALUENull()
		{
			base[tableStatusingChangeLog.VALUEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class HeadersRowChangeEvent : EventArgs
	{
		private HeadersRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public HeadersRowChangeEvent(HeadersRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LinesRowChangeEvent : EventArgs
	{
		private LinesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LinesRowChangeEvent(LinesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ActualsRowChangeEvent : EventArgs
	{
		private ActualsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRowChangeEvent(ActualsRow row, DataRowAction action)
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ActionsRowChangeEvent : EventArgs
	{
		private ActionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActionsRowChangeEvent(ActionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AuditsRowChangeEvent : EventArgs
	{
		private AuditsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditsRowChangeEvent(AuditsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class StatusingChangeLogRowChangeEvent : EventArgs
	{
		private StatusingChangeLogRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingChangeLogRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingChangeLogRowChangeEvent(StatusingChangeLogRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private HeadersDataTable tableHeaders;

	private LinesDataTable tableLines;

	private ActualsDataTable tableActuals;

	private CustomFieldsDataTable tableCustomFields;

	private ActionsDataTable tableActions;

	private AuditsDataTable tableAudits;

	private StatusingChangeLogDataTable tableStatusingChangeLog;

	private DataRelation relationLines_Actuals;

	private DataRelation relationHeaders_Lines;

	private DataRelation relationHeaders_Actions;

	private DataRelation relationLines_Audits;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public HeadersDataTable Headers => tableHeaders;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LinesDataTable Lines => tableLines;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ActualsDataTable Actuals => tableActuals;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CustomFieldsDataTable CustomFields => tableCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ActionsDataTable Actions => tableActions;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AuditsDataTable Audits => tableAudits;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusingChangeLogDataTable StatusingChangeLog => tableStatusingChangeLog;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(StatusingChangeLog, "VALUE", "PID", "ENTITY_TYPE", "PROJ_UID", "ENTITY_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Audits, "TS_ACT_AUD_CACHED_RES_NAME", "RES_UID", "TS_ACT_AUD_SEQUENCE", "TS_ACT_AUD_UID", "TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE", "TS_ACT_AUD_DELTA_VALUE", "TS_ACT_AUD_RES_ROLE", "TS_ACT_AUD_PLAN_DELTA_VALUE", "TS_ACT_AUD_NONBILL_DELTA_VALUE", "TS_ACT_FINISH_DATE", "TS_ACT_AUD_OPERATION_ENUM", "TS_ACT_START_DATE", "TS_ACT_AUD_OVT_DELTA_VALUE", "TS_LINE_UID", "TS_ACT_AUD_IS_PROCESSED");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Actuals, "TS_ACT_OVT_VALUE", "TS_ACT_VALUE", "TS_ACT_NON_BILLABLE_OVT_VALUE", "TS_ACT_PLAN_VALUE", "TS_ACT_COMMENT", "TS_ACT_FINISH_DATE", "TS_ACT_START_DATE", "TS_LINE_UID", "TS_ACT_NON_BILLABLE_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Actions, "TS_ACTION_ENUM", "RES_UID", "TS_ACTION_UID", "TS_ACTION_CACHED_RES_NAME", "TS_ACTION_LEVEL", "TS_ACTION_COMMENT", "TS_ACTION_IS_HISTORY", "TS_ACTION_DATE", "TS_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Lines, "TS_LINE_CACHED_PROJ_NAME", "TS_LINE_CACHED_PROJ_REVISION_RANK", "TS_LINE_CACHED_ASSIGN_NAME", "TS_LINE_COMMENT", "TS_LINE_ACT_SUM_VALUE", "ASSN_UID", "TASK_UID", "TS_LINE_CLASS_UID", "ASSN_TRANS_UID", "TS_LINE_ASSN_LAST_WORK", "TS_LINE_TASK_HIERARCHY", "TS_LINE_IS_CACHED", "TS_LINE_ADDED_IN_TS", "TS_LINE_UID", "MOD_DATE", "TS_LINE_VALIDATION_TYPE", "PROJ_UID", "TS_LINE_CACHED_PROJ_REVISION_COUNTER", "TS_LINE_STATUS", "TS_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Headers, "TS_PRELOAD_TYPE", "RES_UID", "TS_GRAND_TOTAL_ACT_VALUE", "RES_TIMESHEET_MGR_UID", "TS_ENTRY_MODE_ENUM", "TS_TOTAL_ACT_OVT_VALUE", "TS_WEEK_STARTS_ON", "TS_COMMENTS", "WPRD_UID", "TS_IS_PROCESSED", "TS_TOTAL_ACT_VALUE", "TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE", "TS_CREATOR_RES_UID", "TS_STATUS_ENUM", "TS_IS_CONTROLLED_BY_OWNER", "TS_CACHED_RES_NAME", "TS_TOTAL_ACT_NON_BILLABLE_VALUE", "TS_CACHED_CREATOR_RES_NAME", "TS_NAME", "TS_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "INDICATOR_VALUE", "TEXT_VALUE", "DUR_FMT", "DATE_VALUE", "TS_LINE_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "DUR_VALUE", "CODE_VALUE", "FLAG_VALUE", "TS_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetDataSet()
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
	protected TimesheetDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Headers"] != null)
			{
				base.Tables.Add(new HeadersDataTable(dataSet.Tables["Headers"]));
			}
			if (dataSet.Tables["Lines"] != null)
			{
				base.Tables.Add(new LinesDataTable(dataSet.Tables["Lines"]));
			}
			if (dataSet.Tables["Actuals"] != null)
			{
				base.Tables.Add(new ActualsDataTable(dataSet.Tables["Actuals"]));
			}
			if (dataSet.Tables["CustomFields"] != null)
			{
				base.Tables.Add(new CustomFieldsDataTable(dataSet.Tables["CustomFields"]));
			}
			if (dataSet.Tables["Actions"] != null)
			{
				base.Tables.Add(new ActionsDataTable(dataSet.Tables["Actions"]));
			}
			if (dataSet.Tables["Audits"] != null)
			{
				base.Tables.Add(new AuditsDataTable(dataSet.Tables["Audits"]));
			}
			if (dataSet.Tables["StatusingChangeLog"] != null)
			{
				base.Tables.Add(new StatusingChangeLogDataTable(dataSet.Tables["StatusingChangeLog"]));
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
		TimesheetDataSet timesheetDataSet = (TimesheetDataSet)base.Clone();
		timesheetDataSet.InitVars();
		timesheetDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return timesheetDataSet;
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
			if (dataSet.Tables["Headers"] != null)
			{
				base.Tables.Add(new HeadersDataTable(dataSet.Tables["Headers"]));
			}
			if (dataSet.Tables["Lines"] != null)
			{
				base.Tables.Add(new LinesDataTable(dataSet.Tables["Lines"]));
			}
			if (dataSet.Tables["Actuals"] != null)
			{
				base.Tables.Add(new ActualsDataTable(dataSet.Tables["Actuals"]));
			}
			if (dataSet.Tables["CustomFields"] != null)
			{
				base.Tables.Add(new CustomFieldsDataTable(dataSet.Tables["CustomFields"]));
			}
			if (dataSet.Tables["Actions"] != null)
			{
				base.Tables.Add(new ActionsDataTable(dataSet.Tables["Actions"]));
			}
			if (dataSet.Tables["Audits"] != null)
			{
				base.Tables.Add(new AuditsDataTable(dataSet.Tables["Audits"]));
			}
			if (dataSet.Tables["StatusingChangeLog"] != null)
			{
				base.Tables.Add(new StatusingChangeLogDataTable(dataSet.Tables["StatusingChangeLog"]));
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
		tableHeaders = (HeadersDataTable)base.Tables["Headers"];
		if (initTable && tableHeaders != null)
		{
			tableHeaders.InitVars();
		}
		tableLines = (LinesDataTable)base.Tables["Lines"];
		if (initTable && tableLines != null)
		{
			tableLines.InitVars();
		}
		tableActuals = (ActualsDataTable)base.Tables["Actuals"];
		if (initTable && tableActuals != null)
		{
			tableActuals.InitVars();
		}
		tableCustomFields = (CustomFieldsDataTable)base.Tables["CustomFields"];
		if (initTable && tableCustomFields != null)
		{
			tableCustomFields.InitVars();
		}
		tableActions = (ActionsDataTable)base.Tables["Actions"];
		if (initTable && tableActions != null)
		{
			tableActions.InitVars();
		}
		tableAudits = (AuditsDataTable)base.Tables["Audits"];
		if (initTable && tableAudits != null)
		{
			tableAudits.InitVars();
		}
		tableStatusingChangeLog = (StatusingChangeLogDataTable)base.Tables["StatusingChangeLog"];
		if (initTable && tableStatusingChangeLog != null)
		{
			tableStatusingChangeLog.InitVars();
		}
		relationLines_Actuals = Relations["Lines_Actuals"];
		relationHeaders_Lines = Relations["Headers_Lines"];
		relationHeaders_Actions = Relations["Headers_Actions"];
		relationLines_Audits = Relations["Lines_Audits"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "TimesheetDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/TimesheetDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableHeaders = new HeadersDataTable();
		base.Tables.Add(tableHeaders);
		tableLines = new LinesDataTable();
		base.Tables.Add(tableLines);
		tableActuals = new ActualsDataTable();
		base.Tables.Add(tableActuals);
		tableCustomFields = new CustomFieldsDataTable();
		base.Tables.Add(tableCustomFields);
		tableActions = new ActionsDataTable();
		base.Tables.Add(tableActions);
		tableAudits = new AuditsDataTable();
		base.Tables.Add(tableAudits);
		tableStatusingChangeLog = new StatusingChangeLogDataTable();
		base.Tables.Add(tableStatusingChangeLog);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("Lines_Actuals", new DataColumn[1] { tableLines.TS_LINE_UIDColumn }, new DataColumn[1] { tableActuals.TS_LINE_UIDColumn });
		tableActuals.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationLines_Actuals = new DataRelation("Lines_Actuals", new DataColumn[1] { tableLines.TS_LINE_UIDColumn }, new DataColumn[1] { tableActuals.TS_LINE_UIDColumn }, createConstraints: false);
		Relations.Add(relationLines_Actuals);
		relationHeaders_Lines = new DataRelation("Headers_Lines", new DataColumn[1] { tableHeaders.TS_UIDColumn }, new DataColumn[1] { tableLines.TS_UIDColumn }, createConstraints: false);
		Relations.Add(relationHeaders_Lines);
		relationHeaders_Actions = new DataRelation("Headers_Actions", new DataColumn[1] { tableHeaders.TS_UIDColumn }, new DataColumn[1] { tableActions.TS_UIDColumn }, createConstraints: false);
		Relations.Add(relationHeaders_Actions);
		relationLines_Audits = new DataRelation("Lines_Audits", new DataColumn[1] { tableLines.TS_LINE_UIDColumn }, new DataColumn[1] { tableAudits.TS_LINE_UIDColumn }, createConstraints: false);
		Relations.Add(relationLines_Audits);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeHeaders()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLines()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeActuals()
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
	private bool ShouldSerializeActions()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAudits()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeStatusingChangeLog()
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
		TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = timesheetDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = timesheetDataSet.GetSchemaSerializable();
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
