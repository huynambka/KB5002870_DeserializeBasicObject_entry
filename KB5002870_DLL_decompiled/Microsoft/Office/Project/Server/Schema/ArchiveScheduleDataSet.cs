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
[XmlRoot("ArchiveScheduleDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ArchiveScheduleDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ArchiveScheduleRowChangeEventHandler(object sender, ArchiveScheduleRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ArchiveScheduleDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWADMIN_PROJECTS;

		private DataColumn columnWADMIN_ENTERPRISE_RESOURCE_POOL;

		private DataColumn columnWADMIN_ENTERPRISE_CUSTOM_FIELDS;

		private DataColumn columnWADMIN_ENTERPRISE_GLOBAL;

		private DataColumn columnWADMIN_SYSTEM_SETTINGS;

		private DataColumn columnWADMIN_CATEGORY_GROUP;

		private DataColumn columnWADMIN_VIEW_DEFINITIONS;

		private DataColumn columnWADMIN_ARCHIVE_RETENTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PROJECTSColumn => columnWADMIN_PROJECTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ENTERPRISE_RESOURCE_POOLColumn => columnWADMIN_ENTERPRISE_RESOURCE_POOL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ENTERPRISE_CUSTOM_FIELDSColumn => columnWADMIN_ENTERPRISE_CUSTOM_FIELDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ENTERPRISE_GLOBALColumn => columnWADMIN_ENTERPRISE_GLOBAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SYSTEM_SETTINGSColumn => columnWADMIN_SYSTEM_SETTINGS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CATEGORY_GROUPColumn => columnWADMIN_CATEGORY_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_VIEW_DEFINITIONSColumn => columnWADMIN_VIEW_DEFINITIONS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ARCHIVE_RETENTIONColumn => columnWADMIN_ARCHIVE_RETENTION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ArchiveScheduleRow this[int index] => (ArchiveScheduleRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ArchiveScheduleRowChangeEventHandler ArchiveScheduleRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ArchiveScheduleRowChangeEventHandler ArchiveScheduleRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ArchiveScheduleRowChangeEventHandler ArchiveScheduleRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ArchiveScheduleRowChangeEventHandler ArchiveScheduleRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ArchiveScheduleDataTable()
		{
			base.TableName = "ArchiveSchedule";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ArchiveScheduleDataTable(DataTable table)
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
		protected ArchiveScheduleDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddArchiveScheduleRow(ArchiveScheduleRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ArchiveScheduleRow AddArchiveScheduleRow(long WADMIN_PROJECTS, long WADMIN_ENTERPRISE_RESOURCE_POOL, long WADMIN_ENTERPRISE_CUSTOM_FIELDS, long WADMIN_ENTERPRISE_GLOBAL, long WADMIN_SYSTEM_SETTINGS, long WADMIN_CATEGORY_GROUP, long WADMIN_VIEW_DEFINITIONS, long WADMIN_ARCHIVE_RETENTION)
		{
			ArchiveScheduleRow archiveScheduleRow = (ArchiveScheduleRow)NewRow();
			object[] itemArray = new object[8] { WADMIN_PROJECTS, WADMIN_ENTERPRISE_RESOURCE_POOL, WADMIN_ENTERPRISE_CUSTOM_FIELDS, WADMIN_ENTERPRISE_GLOBAL, WADMIN_SYSTEM_SETTINGS, WADMIN_CATEGORY_GROUP, WADMIN_VIEW_DEFINITIONS, WADMIN_ARCHIVE_RETENTION };
			archiveScheduleRow.ItemArray = itemArray;
			base.Rows.Add(archiveScheduleRow);
			return archiveScheduleRow;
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
			ArchiveScheduleDataTable archiveScheduleDataTable = (ArchiveScheduleDataTable)base.Clone();
			archiveScheduleDataTable.InitVars();
			return archiveScheduleDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ArchiveScheduleDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWADMIN_PROJECTS = base.Columns["WADMIN_PROJECTS"];
			columnWADMIN_ENTERPRISE_RESOURCE_POOL = base.Columns["WADMIN_ENTERPRISE_RESOURCE_POOL"];
			columnWADMIN_ENTERPRISE_CUSTOM_FIELDS = base.Columns["WADMIN_ENTERPRISE_CUSTOM_FIELDS"];
			columnWADMIN_ENTERPRISE_GLOBAL = base.Columns["WADMIN_ENTERPRISE_GLOBAL"];
			columnWADMIN_SYSTEM_SETTINGS = base.Columns["WADMIN_SYSTEM_SETTINGS"];
			columnWADMIN_CATEGORY_GROUP = base.Columns["WADMIN_CATEGORY_GROUP"];
			columnWADMIN_VIEW_DEFINITIONS = base.Columns["WADMIN_VIEW_DEFINITIONS"];
			columnWADMIN_ARCHIVE_RETENTION = base.Columns["WADMIN_ARCHIVE_RETENTION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWADMIN_PROJECTS = new DataColumn("WADMIN_PROJECTS", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PROJECTS);
			columnWADMIN_ENTERPRISE_RESOURCE_POOL = new DataColumn("WADMIN_ENTERPRISE_RESOURCE_POOL", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ENTERPRISE_RESOURCE_POOL);
			columnWADMIN_ENTERPRISE_CUSTOM_FIELDS = new DataColumn("WADMIN_ENTERPRISE_CUSTOM_FIELDS", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ENTERPRISE_CUSTOM_FIELDS);
			columnWADMIN_ENTERPRISE_GLOBAL = new DataColumn("WADMIN_ENTERPRISE_GLOBAL", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ENTERPRISE_GLOBAL);
			columnWADMIN_SYSTEM_SETTINGS = new DataColumn("WADMIN_SYSTEM_SETTINGS", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SYSTEM_SETTINGS);
			columnWADMIN_CATEGORY_GROUP = new DataColumn("WADMIN_CATEGORY_GROUP", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CATEGORY_GROUP);
			columnWADMIN_VIEW_DEFINITIONS = new DataColumn("WADMIN_VIEW_DEFINITIONS", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_VIEW_DEFINITIONS);
			columnWADMIN_ARCHIVE_RETENTION = new DataColumn("WADMIN_ARCHIVE_RETENTION", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ARCHIVE_RETENTION);
			columnWADMIN_PROJECTS.AllowDBNull = false;
			columnWADMIN_PROJECTS.DefaultValue = 0L;
			columnWADMIN_ENTERPRISE_RESOURCE_POOL.AllowDBNull = false;
			columnWADMIN_ENTERPRISE_RESOURCE_POOL.DefaultValue = 0L;
			columnWADMIN_ENTERPRISE_CUSTOM_FIELDS.AllowDBNull = false;
			columnWADMIN_ENTERPRISE_CUSTOM_FIELDS.DefaultValue = 0L;
			columnWADMIN_ENTERPRISE_GLOBAL.AllowDBNull = false;
			columnWADMIN_ENTERPRISE_GLOBAL.DefaultValue = 0L;
			columnWADMIN_SYSTEM_SETTINGS.AllowDBNull = false;
			columnWADMIN_SYSTEM_SETTINGS.DefaultValue = 0L;
			columnWADMIN_CATEGORY_GROUP.AllowDBNull = false;
			columnWADMIN_CATEGORY_GROUP.DefaultValue = 0L;
			columnWADMIN_VIEW_DEFINITIONS.AllowDBNull = false;
			columnWADMIN_VIEW_DEFINITIONS.DefaultValue = 0L;
			columnWADMIN_ARCHIVE_RETENTION.AllowDBNull = false;
			columnWADMIN_ARCHIVE_RETENTION.DefaultValue = 0L;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ArchiveScheduleRow NewArchiveScheduleRow()
		{
			return (ArchiveScheduleRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ArchiveScheduleRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ArchiveScheduleRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ArchiveScheduleRowChanged != null)
			{
				this.ArchiveScheduleRowChanged(this, new ArchiveScheduleRowChangeEvent((ArchiveScheduleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ArchiveScheduleRowChanging != null)
			{
				this.ArchiveScheduleRowChanging(this, new ArchiveScheduleRowChangeEvent((ArchiveScheduleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ArchiveScheduleRowDeleted != null)
			{
				this.ArchiveScheduleRowDeleted(this, new ArchiveScheduleRowChangeEvent((ArchiveScheduleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ArchiveScheduleRowDeleting != null)
			{
				this.ArchiveScheduleRowDeleting(this, new ArchiveScheduleRowChangeEvent((ArchiveScheduleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveArchiveScheduleRow(ArchiveScheduleRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ArchiveScheduleDataSet archiveScheduleDataSet = new ArchiveScheduleDataSet();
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
			xmlSchemaAttribute.FixedValue = archiveScheduleDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ArchiveScheduleDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = archiveScheduleDataSet.GetSchemaSerializable();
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

	public class ArchiveScheduleRow : DataRow
	{
		private ArchiveScheduleDataTable tableArchiveSchedule;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_PROJECTS
		{
			get
			{
				return (long)base[tableArchiveSchedule.WADMIN_PROJECTSColumn];
			}
			set
			{
				base[tableArchiveSchedule.WADMIN_PROJECTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_ENTERPRISE_RESOURCE_POOL
		{
			get
			{
				return (long)base[tableArchiveSchedule.WADMIN_ENTERPRISE_RESOURCE_POOLColumn];
			}
			set
			{
				base[tableArchiveSchedule.WADMIN_ENTERPRISE_RESOURCE_POOLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_ENTERPRISE_CUSTOM_FIELDS
		{
			get
			{
				return (long)base[tableArchiveSchedule.WADMIN_ENTERPRISE_CUSTOM_FIELDSColumn];
			}
			set
			{
				base[tableArchiveSchedule.WADMIN_ENTERPRISE_CUSTOM_FIELDSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_ENTERPRISE_GLOBAL
		{
			get
			{
				return (long)base[tableArchiveSchedule.WADMIN_ENTERPRISE_GLOBALColumn];
			}
			set
			{
				base[tableArchiveSchedule.WADMIN_ENTERPRISE_GLOBALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_SYSTEM_SETTINGS
		{
			get
			{
				return (long)base[tableArchiveSchedule.WADMIN_SYSTEM_SETTINGSColumn];
			}
			set
			{
				base[tableArchiveSchedule.WADMIN_SYSTEM_SETTINGSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_CATEGORY_GROUP
		{
			get
			{
				return (long)base[tableArchiveSchedule.WADMIN_CATEGORY_GROUPColumn];
			}
			set
			{
				base[tableArchiveSchedule.WADMIN_CATEGORY_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_VIEW_DEFINITIONS
		{
			get
			{
				return (long)base[tableArchiveSchedule.WADMIN_VIEW_DEFINITIONSColumn];
			}
			set
			{
				base[tableArchiveSchedule.WADMIN_VIEW_DEFINITIONSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_ARCHIVE_RETENTION
		{
			get
			{
				return (long)base[tableArchiveSchedule.WADMIN_ARCHIVE_RETENTIONColumn];
			}
			set
			{
				base[tableArchiveSchedule.WADMIN_ARCHIVE_RETENTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ArchiveScheduleRow(DataRowBuilder rb)
			: base(rb)
		{
			tableArchiveSchedule = (ArchiveScheduleDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ArchiveScheduleRowChangeEvent : EventArgs
	{
		private ArchiveScheduleRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ArchiveScheduleRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ArchiveScheduleRowChangeEvent(ArchiveScheduleRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ArchiveScheduleDataTable tableArchiveSchedule;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ArchiveScheduleDataTable ArchiveSchedule => tableArchiveSchedule;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ArchiveSchedule, "WADMIN_VIEW_DEFINITIONS", "WADMIN_SYSTEM_SETTINGS", "WADMIN_ENTERPRISE_GLOBAL", "WADMIN_ARCHIVE_RETENTION", "WADMIN_ENTERPRISE_CUSTOM_FIELDS", "WADMIN_ENTERPRISE_RESOURCE_POOL", "WADMIN_PROJECTS", "WADMIN_CATEGORY_GROUP");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ArchiveScheduleDataSet()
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
	protected ArchiveScheduleDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ArchiveSchedule"] != null)
			{
				base.Tables.Add(new ArchiveScheduleDataTable(dataSet.Tables["ArchiveSchedule"]));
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
		ArchiveScheduleDataSet archiveScheduleDataSet = (ArchiveScheduleDataSet)base.Clone();
		archiveScheduleDataSet.InitVars();
		archiveScheduleDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return archiveScheduleDataSet;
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
			if (dataSet.Tables["ArchiveSchedule"] != null)
			{
				base.Tables.Add(new ArchiveScheduleDataTable(dataSet.Tables["ArchiveSchedule"]));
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
		tableArchiveSchedule = (ArchiveScheduleDataTable)base.Tables["ArchiveSchedule"];
		if (initTable && tableArchiveSchedule != null)
		{
			tableArchiveSchedule.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ArchiveScheduleDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ArchiveScheduleDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableArchiveSchedule = new ArchiveScheduleDataTable();
		base.Tables.Add(tableArchiveSchedule);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeArchiveSchedule()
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
		ArchiveScheduleDataSet archiveScheduleDataSet = new ArchiveScheduleDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = archiveScheduleDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = archiveScheduleDataSet.GetSchemaSerializable();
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
