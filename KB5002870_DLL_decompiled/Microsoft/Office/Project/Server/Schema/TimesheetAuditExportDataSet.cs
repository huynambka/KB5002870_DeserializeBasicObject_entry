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
[XmlRoot("TimesheetAuditExportDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class TimesheetAuditExportDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AuditExportsRowChangeEventHandler(object sender, AuditExportsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AuditExportsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_LINE_UID;

		private DataColumn columnTS_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTS_LINE_CLASS_UID;

		private DataColumn columnTS_LINE_VALIDATION_TYPE;

		private DataColumn columnTS_LINE_CACHED_ASSIGN_NAME;

		private DataColumn columnTS_LINE_CACHED_PROJ_NAME;

		private DataColumn columnTS_ACT_AUD_UID;

		private DataColumn columnTS_ACT_AUD_OPERATION_ENUM;

		private DataColumn columnTS_ACT_START_DATE;

		private DataColumn columnTS_ACT_FINISH_DATE;

		private DataColumn columnTS_ACT_AUD_SEQUENCE;

		private DataColumn columnRES_UID;

		private DataColumn columnTS_ACT_AUD_DELTA_VALUE;

		private DataColumn columnTS_ACT_AUD_OVT_DELTA_VALUE;

		private DataColumn columnTS_ACT_AUD_NONBILL_DELTA_VALUE;

		private DataColumn columnTS_ACT_AUD_NONBILL_OVT_DELTA_VALUE;

		private DataColumn columnTS_ACT_AUD_CACHED_RES_NAME;

		private DataColumn columnTS_ACT_AUD_RES_ROLE;

		private DataColumn columnTS_ACT_AUD_PLAN_DELTA_VALUE;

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
		public DataColumn TS_LINE_VALIDATION_TYPEColumn => columnTS_LINE_VALIDATION_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_ASSIGN_NAMEColumn => columnTS_LINE_CACHED_ASSIGN_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_PROJ_NAMEColumn => columnTS_LINE_CACHED_PROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_UIDColumn => columnTS_ACT_AUD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_AUD_OPERATION_ENUMColumn => columnTS_ACT_AUD_OPERATION_ENUM;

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
		public AuditExportsRow this[int index] => (AuditExportsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AuditExportsRowChangeEventHandler AuditExportsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AuditExportsRowChangeEventHandler AuditExportsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AuditExportsRowChangeEventHandler AuditExportsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AuditExportsRowChangeEventHandler AuditExportsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditExportsDataTable()
		{
			base.TableName = "AuditExports";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AuditExportsDataTable(DataTable table)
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
		protected AuditExportsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAuditExportsRow(AuditExportsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditExportsRow AddAuditExportsRow(Guid TS_LINE_UID, Guid TS_UID, Guid ASSN_UID, Guid TASK_UID, Guid PROJ_UID, Guid TS_LINE_CLASS_UID, byte TS_LINE_VALIDATION_TYPE, string TS_LINE_CACHED_ASSIGN_NAME, string TS_LINE_CACHED_PROJ_NAME, Guid TS_ACT_AUD_UID, byte TS_ACT_AUD_OPERATION_ENUM, DateTime TS_ACT_START_DATE, DateTime TS_ACT_FINISH_DATE, long TS_ACT_AUD_SEQUENCE, Guid RES_UID, decimal TS_ACT_AUD_DELTA_VALUE, decimal TS_ACT_AUD_OVT_DELTA_VALUE, decimal TS_ACT_AUD_NONBILL_DELTA_VALUE, decimal TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE, string TS_ACT_AUD_CACHED_RES_NAME, byte TS_ACT_AUD_RES_ROLE, decimal TS_ACT_AUD_PLAN_DELTA_VALUE)
		{
			AuditExportsRow auditExportsRow = (AuditExportsRow)NewRow();
			object[] itemArray = new object[22]
			{
				TS_LINE_UID, TS_UID, ASSN_UID, TASK_UID, PROJ_UID, TS_LINE_CLASS_UID, TS_LINE_VALIDATION_TYPE, TS_LINE_CACHED_ASSIGN_NAME, TS_LINE_CACHED_PROJ_NAME, TS_ACT_AUD_UID,
				TS_ACT_AUD_OPERATION_ENUM, TS_ACT_START_DATE, TS_ACT_FINISH_DATE, TS_ACT_AUD_SEQUENCE, RES_UID, TS_ACT_AUD_DELTA_VALUE, TS_ACT_AUD_OVT_DELTA_VALUE, TS_ACT_AUD_NONBILL_DELTA_VALUE, TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE, TS_ACT_AUD_CACHED_RES_NAME,
				TS_ACT_AUD_RES_ROLE, TS_ACT_AUD_PLAN_DELTA_VALUE
			};
			auditExportsRow.ItemArray = itemArray;
			base.Rows.Add(auditExportsRow);
			return auditExportsRow;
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
			AuditExportsDataTable auditExportsDataTable = (AuditExportsDataTable)base.Clone();
			auditExportsDataTable.InitVars();
			return auditExportsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AuditExportsDataTable();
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
			columnTS_LINE_VALIDATION_TYPE = base.Columns["TS_LINE_VALIDATION_TYPE"];
			columnTS_LINE_CACHED_ASSIGN_NAME = base.Columns["TS_LINE_CACHED_ASSIGN_NAME"];
			columnTS_LINE_CACHED_PROJ_NAME = base.Columns["TS_LINE_CACHED_PROJ_NAME"];
			columnTS_ACT_AUD_UID = base.Columns["TS_ACT_AUD_UID"];
			columnTS_ACT_AUD_OPERATION_ENUM = base.Columns["TS_ACT_AUD_OPERATION_ENUM"];
			columnTS_ACT_START_DATE = base.Columns["TS_ACT_START_DATE"];
			columnTS_ACT_FINISH_DATE = base.Columns["TS_ACT_FINISH_DATE"];
			columnTS_ACT_AUD_SEQUENCE = base.Columns["TS_ACT_AUD_SEQUENCE"];
			columnRES_UID = base.Columns["RES_UID"];
			columnTS_ACT_AUD_DELTA_VALUE = base.Columns["TS_ACT_AUD_DELTA_VALUE"];
			columnTS_ACT_AUD_OVT_DELTA_VALUE = base.Columns["TS_ACT_AUD_OVT_DELTA_VALUE"];
			columnTS_ACT_AUD_NONBILL_DELTA_VALUE = base.Columns["TS_ACT_AUD_NONBILL_DELTA_VALUE"];
			columnTS_ACT_AUD_NONBILL_OVT_DELTA_VALUE = base.Columns["TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE"];
			columnTS_ACT_AUD_CACHED_RES_NAME = base.Columns["TS_ACT_AUD_CACHED_RES_NAME"];
			columnTS_ACT_AUD_RES_ROLE = base.Columns["TS_ACT_AUD_RES_ROLE"];
			columnTS_ACT_AUD_PLAN_DELTA_VALUE = base.Columns["TS_ACT_AUD_PLAN_DELTA_VALUE"];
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
			columnTS_LINE_VALIDATION_TYPE = new DataColumn("TS_LINE_VALIDATION_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_VALIDATION_TYPE);
			columnTS_LINE_CACHED_ASSIGN_NAME = new DataColumn("TS_LINE_CACHED_ASSIGN_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_ASSIGN_NAME);
			columnTS_LINE_CACHED_PROJ_NAME = new DataColumn("TS_LINE_CACHED_PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_PROJ_NAME);
			columnTS_ACT_AUD_UID = new DataColumn("TS_ACT_AUD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_UID);
			columnTS_ACT_AUD_OPERATION_ENUM = new DataColumn("TS_ACT_AUD_OPERATION_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_OPERATION_ENUM);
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
			columnTS_ACT_AUD_RES_ROLE = new DataColumn("TS_ACT_AUD_RES_ROLE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_RES_ROLE);
			columnTS_ACT_AUD_PLAN_DELTA_VALUE = new DataColumn("TS_ACT_AUD_PLAN_DELTA_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_AUD_PLAN_DELTA_VALUE);
			columnTS_LINE_UID.AllowDBNull = false;
			columnTS_UID.AllowDBNull = false;
			columnTS_LINE_CLASS_UID.AllowDBNull = false;
			columnTS_LINE_VALIDATION_TYPE.AllowDBNull = false;
			columnTS_ACT_AUD_UID.AllowDBNull = false;
			columnTS_ACT_AUD_OPERATION_ENUM.AllowDBNull = false;
			columnTS_ACT_START_DATE.AllowDBNull = false;
			columnTS_ACT_FINISH_DATE.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnTS_ACT_AUD_CACHED_RES_NAME.ReadOnly = true;
			columnTS_ACT_AUD_RES_ROLE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditExportsRow NewAuditExportsRow()
		{
			return (AuditExportsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AuditExportsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AuditExportsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AuditExportsRowChanged != null)
			{
				this.AuditExportsRowChanged(this, new AuditExportsRowChangeEvent((AuditExportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AuditExportsRowChanging != null)
			{
				this.AuditExportsRowChanging(this, new AuditExportsRowChangeEvent((AuditExportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AuditExportsRowDeleted != null)
			{
				this.AuditExportsRowDeleted(this, new AuditExportsRowChangeEvent((AuditExportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AuditExportsRowDeleting != null)
			{
				this.AuditExportsRowDeleting(this, new AuditExportsRowChangeEvent((AuditExportsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAuditExportsRow(AuditExportsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetAuditExportDataSet timesheetAuditExportDataSet = new TimesheetAuditExportDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetAuditExportDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AuditExportsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetAuditExportDataSet.GetSchemaSerializable();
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

	public class AuditExportsRow : DataRow
	{
		private AuditExportsDataTable tableAuditExports;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableAuditExports.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableAuditExports.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				return (Guid)base[tableAuditExports.TS_UIDColumn];
			}
			set
			{
				base[tableAuditExports.TS_UIDColumn] = value;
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
					return (Guid)base[tableAuditExports.ASSN_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UID' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.ASSN_UIDColumn] = value;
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
					return (Guid)base[tableAuditExports.TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_UID' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TASK_UIDColumn] = value;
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
					return (Guid)base[tableAuditExports.PROJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_UID' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_CLASS_UID
		{
			get
			{
				return (Guid)base[tableAuditExports.TS_LINE_CLASS_UIDColumn];
			}
			set
			{
				base[tableAuditExports.TS_LINE_CLASS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_LINE_VALIDATION_TYPE
		{
			get
			{
				return (byte)base[tableAuditExports.TS_LINE_VALIDATION_TYPEColumn];
			}
			set
			{
				base[tableAuditExports.TS_LINE_VALIDATION_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_ASSIGN_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAuditExports.TS_LINE_CACHED_ASSIGN_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CACHED_ASSIGN_NAME' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_LINE_CACHED_ASSIGN_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAuditExports.TS_LINE_CACHED_PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CACHED_PROJ_NAME' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_LINE_CACHED_PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_ACT_AUD_UID
		{
			get
			{
				return (Guid)base[tableAuditExports.TS_ACT_AUD_UIDColumn];
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_ACT_AUD_OPERATION_ENUM
		{
			get
			{
				return (byte)base[tableAuditExports.TS_ACT_AUD_OPERATION_ENUMColumn];
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_OPERATION_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_START_DATE
		{
			get
			{
				return (DateTime)base[tableAuditExports.TS_ACT_START_DATEColumn];
			}
			set
			{
				base[tableAuditExports.TS_ACT_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_FINISH_DATE
		{
			get
			{
				return (DateTime)base[tableAuditExports.TS_ACT_FINISH_DATEColumn];
			}
			set
			{
				base[tableAuditExports.TS_ACT_FINISH_DATEColumn] = value;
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
					return (long)base[tableAuditExports.TS_ACT_AUD_SEQUENCEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_SEQUENCE' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_SEQUENCEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableAuditExports.RES_UIDColumn];
			}
			set
			{
				base[tableAuditExports.RES_UIDColumn] = value;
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
					return (decimal)base[tableAuditExports.TS_ACT_AUD_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_DELTA_VALUE' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_DELTA_VALUEColumn] = value;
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
					return (decimal)base[tableAuditExports.TS_ACT_AUD_OVT_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_OVT_DELTA_VALUE' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_OVT_DELTA_VALUEColumn] = value;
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
					return (decimal)base[tableAuditExports.TS_ACT_AUD_NONBILL_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_NONBILL_DELTA_VALUE' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_NONBILL_DELTA_VALUEColumn] = value;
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
					return (decimal)base[tableAuditExports.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn] = value;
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
					return (string)base[tableAuditExports.TS_ACT_AUD_CACHED_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_CACHED_RES_NAME' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_CACHED_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_ACT_AUD_RES_ROLE
		{
			get
			{
				return (byte)base[tableAuditExports.TS_ACT_AUD_RES_ROLEColumn];
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_RES_ROLEColumn] = value;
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
					return (decimal)base[tableAuditExports.TS_ACT_AUD_PLAN_DELTA_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_AUD_PLAN_DELTA_VALUE' in table 'AuditExports' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAuditExports.TS_ACT_AUD_PLAN_DELTA_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AuditExportsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAuditExports = (AuditExportsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UIDNull()
		{
			return IsNull(tableAuditExports.ASSN_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UIDNull()
		{
			base[tableAuditExports.ASSN_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_UIDNull()
		{
			return IsNull(tableAuditExports.TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_UIDNull()
		{
			base[tableAuditExports.TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_UIDNull()
		{
			return IsNull(tableAuditExports.PROJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_UIDNull()
		{
			base[tableAuditExports.PROJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CACHED_ASSIGN_NAMENull()
		{
			return IsNull(tableAuditExports.TS_LINE_CACHED_ASSIGN_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CACHED_ASSIGN_NAMENull()
		{
			base[tableAuditExports.TS_LINE_CACHED_ASSIGN_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CACHED_PROJ_NAMENull()
		{
			return IsNull(tableAuditExports.TS_LINE_CACHED_PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CACHED_PROJ_NAMENull()
		{
			base[tableAuditExports.TS_LINE_CACHED_PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_SEQUENCENull()
		{
			return IsNull(tableAuditExports.TS_ACT_AUD_SEQUENCEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_SEQUENCENull()
		{
			base[tableAuditExports.TS_ACT_AUD_SEQUENCEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_DELTA_VALUENull()
		{
			return IsNull(tableAuditExports.TS_ACT_AUD_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_DELTA_VALUENull()
		{
			base[tableAuditExports.TS_ACT_AUD_DELTA_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_OVT_DELTA_VALUENull()
		{
			return IsNull(tableAuditExports.TS_ACT_AUD_OVT_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_OVT_DELTA_VALUENull()
		{
			base[tableAuditExports.TS_ACT_AUD_OVT_DELTA_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_NONBILL_DELTA_VALUENull()
		{
			return IsNull(tableAuditExports.TS_ACT_AUD_NONBILL_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_NONBILL_DELTA_VALUENull()
		{
			base[tableAuditExports.TS_ACT_AUD_NONBILL_DELTA_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_NONBILL_OVT_DELTA_VALUENull()
		{
			return IsNull(tableAuditExports.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_NONBILL_OVT_DELTA_VALUENull()
		{
			base[tableAuditExports.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_CACHED_RES_NAMENull()
		{
			return IsNull(tableAuditExports.TS_ACT_AUD_CACHED_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_CACHED_RES_NAMENull()
		{
			base[tableAuditExports.TS_ACT_AUD_CACHED_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_AUD_PLAN_DELTA_VALUENull()
		{
			return IsNull(tableAuditExports.TS_ACT_AUD_PLAN_DELTA_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_AUD_PLAN_DELTA_VALUENull()
		{
			base[tableAuditExports.TS_ACT_AUD_PLAN_DELTA_VALUEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AuditExportsRowChangeEvent : EventArgs
	{
		private AuditExportsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditExportsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AuditExportsRowChangeEvent(AuditExportsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private AuditExportsDataTable tableAuditExports;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AuditExportsDataTable AuditExports => tableAuditExports;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AuditExports, "RES_UID", "TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE", "TS_ACT_AUD_DELTA_VALUE", "TS_LINE_CACHED_PROJ_NAME", "TS_ACT_AUD_PLAN_DELTA_VALUE", "TS_ACT_AUD_NONBILL_DELTA_VALUE", "TS_LINE_CACHED_ASSIGN_NAME", "TS_ACT_START_DATE", "ASSN_UID", "TASK_UID", "TS_LINE_CLASS_UID", "TS_ACT_AUD_CACHED_RES_NAME", "TS_ACT_AUD_UID", "TS_ACT_AUD_SEQUENCE", "TS_ACT_AUD_RES_ROLE", "TS_ACT_AUD_OPERATION_ENUM", "TS_ACT_FINISH_DATE", "TS_ACT_AUD_OVT_DELTA_VALUE", "TS_LINE_UID", "TS_LINE_VALIDATION_TYPE", "PROJ_UID", "TS_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetAuditExportDataSet()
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
	protected TimesheetAuditExportDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["AuditExports"] != null)
			{
				base.Tables.Add(new AuditExportsDataTable(dataSet.Tables["AuditExports"]));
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
		TimesheetAuditExportDataSet timesheetAuditExportDataSet = (TimesheetAuditExportDataSet)base.Clone();
		timesheetAuditExportDataSet.InitVars();
		timesheetAuditExportDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return timesheetAuditExportDataSet;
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
			if (dataSet.Tables["AuditExports"] != null)
			{
				base.Tables.Add(new AuditExportsDataTable(dataSet.Tables["AuditExports"]));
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
		tableAuditExports = (AuditExportsDataTable)base.Tables["AuditExports"];
		if (initTable && tableAuditExports != null)
		{
			tableAuditExports.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "TimesheetAuditExportDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/TimesheetAuditExportDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableAuditExports = new AuditExportsDataTable();
		base.Tables.Add(tableAuditExports);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAuditExports()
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
		TimesheetAuditExportDataSet timesheetAuditExportDataSet = new TimesheetAuditExportDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = timesheetAuditExportDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = timesheetAuditExportDataSet.GetSchemaSerializable();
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
