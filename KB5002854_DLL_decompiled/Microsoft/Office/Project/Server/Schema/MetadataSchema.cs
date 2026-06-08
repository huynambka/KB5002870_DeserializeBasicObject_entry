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
[XmlRoot("MetadataSchema")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class MetadataSchema : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EntityTypeRowChangeEventHandler(object sender, EntityTypeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EntityTypeKeyRowChangeEventHandler(object sender, EntityTypeKeyRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LogicalTableRowChangeEventHandler(object sender, LogicalTableRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PhysicalTableRowChangeEventHandler(object sender, PhysicalTableRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PhysicalTableKeyRowChangeEventHandler(object sender, PhysicalTableKeyRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PivotTableRowChangeEventHandler(object sender, PivotTableRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CustomFieldRowChangeEventHandler(object sender, CustomFieldRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PropertyRowChangeEventHandler(object sender, PropertyRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class EntityTypeDataTable : DataTable, IEnumerable
	{
		private DataColumn columnEntityTypeUID;

		private DataColumn columnEntityTypeName;

		private DataColumn columnEntityTypeIsSecured;

		private DataColumn columnEntityTypeIsIntrinsic;

		private DataColumn columnEntityTypeDescription;

		private DataColumn columnEntityTypeColumnAbbreviation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeUIDColumn => columnEntityTypeUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeNameColumn => columnEntityTypeName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeIsSecuredColumn => columnEntityTypeIsSecured;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeIsIntrinsicColumn => columnEntityTypeIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeDescriptionColumn => columnEntityTypeDescription;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeColumnAbbreviationColumn => columnEntityTypeColumnAbbreviation;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRow this[int index] => (EntityTypeRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EntityTypeRowChangeEventHandler EntityTypeRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EntityTypeRowChangeEventHandler EntityTypeRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EntityTypeRowChangeEventHandler EntityTypeRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EntityTypeRowChangeEventHandler EntityTypeRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeDataTable()
		{
			base.TableName = "EntityType";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EntityTypeDataTable(DataTable table)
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
		protected EntityTypeDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEntityTypeRow(EntityTypeRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRow AddEntityTypeRow(Guid EntityTypeUID, string EntityTypeName, bool EntityTypeIsSecured, bool EntityTypeIsIntrinsic, string EntityTypeDescription, string EntityTypeColumnAbbreviation)
		{
			EntityTypeRow entityTypeRow = (EntityTypeRow)NewRow();
			object[] itemArray = new object[6] { EntityTypeUID, EntityTypeName, EntityTypeIsSecured, EntityTypeIsIntrinsic, EntityTypeDescription, EntityTypeColumnAbbreviation };
			entityTypeRow.ItemArray = itemArray;
			base.Rows.Add(entityTypeRow);
			return entityTypeRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRow FindByEntityTypeUID(Guid EntityTypeUID)
		{
			return (EntityTypeRow)base.Rows.Find(new object[1] { EntityTypeUID });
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
			EntityTypeDataTable entityTypeDataTable = (EntityTypeDataTable)base.Clone();
			entityTypeDataTable.InitVars();
			return entityTypeDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EntityTypeDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnEntityTypeUID = base.Columns["EntityTypeUID"];
			columnEntityTypeName = base.Columns["EntityTypeName"];
			columnEntityTypeIsSecured = base.Columns["EntityTypeIsSecured"];
			columnEntityTypeIsIntrinsic = base.Columns["EntityTypeIsIntrinsic"];
			columnEntityTypeDescription = base.Columns["EntityTypeDescription"];
			columnEntityTypeColumnAbbreviation = base.Columns["EntityTypeColumnAbbreviation"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnEntityTypeUID = new DataColumn("EntityTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeUID);
			columnEntityTypeName = new DataColumn("EntityTypeName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeName);
			columnEntityTypeIsSecured = new DataColumn("EntityTypeIsSecured", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeIsSecured);
			columnEntityTypeIsIntrinsic = new DataColumn("EntityTypeIsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeIsIntrinsic);
			columnEntityTypeDescription = new DataColumn("EntityTypeDescription", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeDescription);
			columnEntityTypeColumnAbbreviation = new DataColumn("EntityTypeColumnAbbreviation", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeColumnAbbreviation);
			base.Constraints.Add(new UniqueConstraint("MetadataSchemaKey1", new DataColumn[1] { columnEntityTypeUID }, isPrimaryKey: true));
			columnEntityTypeUID.AllowDBNull = false;
			columnEntityTypeUID.Unique = true;
			columnEntityTypeName.AllowDBNull = false;
			columnEntityTypeIsSecured.AllowDBNull = false;
			columnEntityTypeIsIntrinsic.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRow NewEntityTypeRow()
		{
			return (EntityTypeRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EntityTypeRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EntityTypeRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EntityTypeRowChanged != null)
			{
				this.EntityTypeRowChanged(this, new EntityTypeRowChangeEvent((EntityTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EntityTypeRowChanging != null)
			{
				this.EntityTypeRowChanging(this, new EntityTypeRowChangeEvent((EntityTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EntityTypeRowDeleted != null)
			{
				this.EntityTypeRowDeleted(this, new EntityTypeRowChangeEvent((EntityTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EntityTypeRowDeleting != null)
			{
				this.EntityTypeRowDeleting(this, new EntityTypeRowChangeEvent((EntityTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEntityTypeRow(EntityTypeRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MetadataSchema metadataSchema = new MetadataSchema();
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
			xmlSchemaAttribute.FixedValue = metadataSchema.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EntityTypeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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
	public class EntityTypeKeyDataTable : DataTable, IEnumerable
	{
		private DataColumn columnEntityTypeKeyUID;

		private DataColumn columnEntityTypeKeyIsSecurityKey;

		private DataColumn columnEntityTypeUID;

		private DataColumn columnEntityTypeKeyColumnName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeKeyUIDColumn => columnEntityTypeKeyUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeKeyIsSecurityKeyColumn => columnEntityTypeKeyIsSecurityKey;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeUIDColumn => columnEntityTypeUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeKeyColumnNameColumn => columnEntityTypeKeyColumnName;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeKeyRow this[int index] => (EntityTypeKeyRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EntityTypeKeyRowChangeEventHandler EntityTypeKeyRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EntityTypeKeyRowChangeEventHandler EntityTypeKeyRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EntityTypeKeyRowChangeEventHandler EntityTypeKeyRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EntityTypeKeyRowChangeEventHandler EntityTypeKeyRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeKeyDataTable()
		{
			base.TableName = "EntityTypeKey";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EntityTypeKeyDataTable(DataTable table)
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
		protected EntityTypeKeyDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEntityTypeKeyRow(EntityTypeKeyRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeKeyRow AddEntityTypeKeyRow(Guid EntityTypeKeyUID, bool EntityTypeKeyIsSecurityKey, EntityTypeRow parentEntityTypeRowByEntityTypeEntityTypeKey, string EntityTypeKeyColumnName)
		{
			EntityTypeKeyRow entityTypeKeyRow = (EntityTypeKeyRow)NewRow();
			object[] array = new object[4] { EntityTypeKeyUID, EntityTypeKeyIsSecurityKey, null, EntityTypeKeyColumnName };
			if (parentEntityTypeRowByEntityTypeEntityTypeKey != null)
			{
				array[2] = parentEntityTypeRowByEntityTypeEntityTypeKey[0];
			}
			entityTypeKeyRow.ItemArray = array;
			base.Rows.Add(entityTypeKeyRow);
			return entityTypeKeyRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeKeyRow FindByEntityTypeKeyUID(Guid EntityTypeKeyUID)
		{
			return (EntityTypeKeyRow)base.Rows.Find(new object[1] { EntityTypeKeyUID });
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
			EntityTypeKeyDataTable entityTypeKeyDataTable = (EntityTypeKeyDataTable)base.Clone();
			entityTypeKeyDataTable.InitVars();
			return entityTypeKeyDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EntityTypeKeyDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnEntityTypeKeyUID = base.Columns["EntityTypeKeyUID"];
			columnEntityTypeKeyIsSecurityKey = base.Columns["EntityTypeKeyIsSecurityKey"];
			columnEntityTypeUID = base.Columns["EntityTypeUID"];
			columnEntityTypeKeyColumnName = base.Columns["EntityTypeKeyColumnName"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnEntityTypeKeyUID = new DataColumn("EntityTypeKeyUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeKeyUID);
			columnEntityTypeKeyIsSecurityKey = new DataColumn("EntityTypeKeyIsSecurityKey", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeKeyIsSecurityKey);
			columnEntityTypeUID = new DataColumn("EntityTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeUID);
			columnEntityTypeKeyColumnName = new DataColumn("EntityTypeKeyColumnName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeKeyColumnName);
			base.Constraints.Add(new UniqueConstraint("MetadataSchemaKey2", new DataColumn[1] { columnEntityTypeKeyUID }, isPrimaryKey: true));
			columnEntityTypeKeyUID.AllowDBNull = false;
			columnEntityTypeKeyUID.Unique = true;
			columnEntityTypeKeyIsSecurityKey.AllowDBNull = false;
			columnEntityTypeUID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeKeyRow NewEntityTypeKeyRow()
		{
			return (EntityTypeKeyRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EntityTypeKeyRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EntityTypeKeyRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EntityTypeKeyRowChanged != null)
			{
				this.EntityTypeKeyRowChanged(this, new EntityTypeKeyRowChangeEvent((EntityTypeKeyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EntityTypeKeyRowChanging != null)
			{
				this.EntityTypeKeyRowChanging(this, new EntityTypeKeyRowChangeEvent((EntityTypeKeyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EntityTypeKeyRowDeleted != null)
			{
				this.EntityTypeKeyRowDeleted(this, new EntityTypeKeyRowChangeEvent((EntityTypeKeyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EntityTypeKeyRowDeleting != null)
			{
				this.EntityTypeKeyRowDeleting(this, new EntityTypeKeyRowChangeEvent((EntityTypeKeyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEntityTypeKeyRow(EntityTypeKeyRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MetadataSchema metadataSchema = new MetadataSchema();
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
			xmlSchemaAttribute.FixedValue = metadataSchema.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EntityTypeKeyDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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
	public class LogicalTableDataTable : DataTable, IEnumerable
	{
		private DataColumn columnLogicalTableUID;

		private DataColumn columnLogicalTableName;

		private DataColumn columnEntityTypeUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LogicalTableUIDColumn => columnLogicalTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LogicalTableNameColumn => columnLogicalTableName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeUIDColumn => columnEntityTypeUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LogicalTableRow this[int index] => (LogicalTableRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LogicalTableRowChangeEventHandler LogicalTableRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LogicalTableRowChangeEventHandler LogicalTableRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LogicalTableRowChangeEventHandler LogicalTableRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LogicalTableRowChangeEventHandler LogicalTableRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LogicalTableDataTable()
		{
			base.TableName = "LogicalTable";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LogicalTableDataTable(DataTable table)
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
		protected LogicalTableDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLogicalTableRow(LogicalTableRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LogicalTableRow AddLogicalTableRow(Guid LogicalTableUID, string LogicalTableName, EntityTypeRow parentEntityTypeRowByEntityTypeLogicalTable)
		{
			LogicalTableRow logicalTableRow = (LogicalTableRow)NewRow();
			object[] array = new object[3] { LogicalTableUID, LogicalTableName, null };
			if (parentEntityTypeRowByEntityTypeLogicalTable != null)
			{
				array[2] = parentEntityTypeRowByEntityTypeLogicalTable[0];
			}
			logicalTableRow.ItemArray = array;
			base.Rows.Add(logicalTableRow);
			return logicalTableRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LogicalTableRow FindByLogicalTableUID(Guid LogicalTableUID)
		{
			return (LogicalTableRow)base.Rows.Find(new object[1] { LogicalTableUID });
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
			LogicalTableDataTable logicalTableDataTable = (LogicalTableDataTable)base.Clone();
			logicalTableDataTable.InitVars();
			return logicalTableDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LogicalTableDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLogicalTableUID = base.Columns["LogicalTableUID"];
			columnLogicalTableName = base.Columns["LogicalTableName"];
			columnEntityTypeUID = base.Columns["EntityTypeUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnLogicalTableUID = new DataColumn("LogicalTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLogicalTableUID);
			columnLogicalTableName = new DataColumn("LogicalTableName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLogicalTableName);
			columnEntityTypeUID = new DataColumn("EntityTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeUID);
			base.Constraints.Add(new UniqueConstraint("MetadataSchemaKey3", new DataColumn[1] { columnLogicalTableUID }, isPrimaryKey: true));
			columnLogicalTableUID.AllowDBNull = false;
			columnLogicalTableUID.Unique = true;
			columnLogicalTableName.AllowDBNull = false;
			columnEntityTypeUID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LogicalTableRow NewLogicalTableRow()
		{
			return (LogicalTableRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LogicalTableRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LogicalTableRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LogicalTableRowChanged != null)
			{
				this.LogicalTableRowChanged(this, new LogicalTableRowChangeEvent((LogicalTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LogicalTableRowChanging != null)
			{
				this.LogicalTableRowChanging(this, new LogicalTableRowChangeEvent((LogicalTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LogicalTableRowDeleted != null)
			{
				this.LogicalTableRowDeleted(this, new LogicalTableRowChangeEvent((LogicalTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LogicalTableRowDeleting != null)
			{
				this.LogicalTableRowDeleting(this, new LogicalTableRowChangeEvent((LogicalTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLogicalTableRow(LogicalTableRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MetadataSchema metadataSchema = new MetadataSchema();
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
			xmlSchemaAttribute.FixedValue = metadataSchema.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LogicalTableDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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
	public class PhysicalTableDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPhysicalTableUID;

		private DataColumn columnPhysicalTableName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PhysicalTableUIDColumn => columnPhysicalTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PhysicalTableNameColumn => columnPhysicalTableName;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableRow this[int index] => (PhysicalTableRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PhysicalTableRowChangeEventHandler PhysicalTableRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PhysicalTableRowChangeEventHandler PhysicalTableRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PhysicalTableRowChangeEventHandler PhysicalTableRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PhysicalTableRowChangeEventHandler PhysicalTableRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableDataTable()
		{
			base.TableName = "PhysicalTable";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PhysicalTableDataTable(DataTable table)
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
		protected PhysicalTableDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPhysicalTableRow(PhysicalTableRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableRow AddPhysicalTableRow(Guid PhysicalTableUID, string PhysicalTableName)
		{
			PhysicalTableRow physicalTableRow = (PhysicalTableRow)NewRow();
			object[] itemArray = new object[2] { PhysicalTableUID, PhysicalTableName };
			physicalTableRow.ItemArray = itemArray;
			base.Rows.Add(physicalTableRow);
			return physicalTableRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableRow FindByPhysicalTableUID(Guid PhysicalTableUID)
		{
			return (PhysicalTableRow)base.Rows.Find(new object[1] { PhysicalTableUID });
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
			PhysicalTableDataTable physicalTableDataTable = (PhysicalTableDataTable)base.Clone();
			physicalTableDataTable.InitVars();
			return physicalTableDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PhysicalTableDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPhysicalTableUID = base.Columns["PhysicalTableUID"];
			columnPhysicalTableName = base.Columns["PhysicalTableName"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPhysicalTableUID = new DataColumn("PhysicalTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPhysicalTableUID);
			columnPhysicalTableName = new DataColumn("PhysicalTableName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPhysicalTableName);
			base.Constraints.Add(new UniqueConstraint("MetadataSchemaKey4", new DataColumn[1] { columnPhysicalTableUID }, isPrimaryKey: true));
			columnPhysicalTableUID.AllowDBNull = false;
			columnPhysicalTableUID.Unique = true;
			columnPhysicalTableName.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableRow NewPhysicalTableRow()
		{
			return (PhysicalTableRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PhysicalTableRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PhysicalTableRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PhysicalTableRowChanged != null)
			{
				this.PhysicalTableRowChanged(this, new PhysicalTableRowChangeEvent((PhysicalTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PhysicalTableRowChanging != null)
			{
				this.PhysicalTableRowChanging(this, new PhysicalTableRowChangeEvent((PhysicalTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PhysicalTableRowDeleted != null)
			{
				this.PhysicalTableRowDeleted(this, new PhysicalTableRowChangeEvent((PhysicalTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PhysicalTableRowDeleting != null)
			{
				this.PhysicalTableRowDeleting(this, new PhysicalTableRowChangeEvent((PhysicalTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePhysicalTableRow(PhysicalTableRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MetadataSchema metadataSchema = new MetadataSchema();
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
			xmlSchemaAttribute.FixedValue = metadataSchema.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PhysicalTableDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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
	public class PhysicalTableKeyDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPhysicalTableKeyUID;

		private DataColumn columnPhysicalTableKeyColumnName;

		private DataColumn columnPhysicalTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PhysicalTableKeyUIDColumn => columnPhysicalTableKeyUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PhysicalTableKeyColumnNameColumn => columnPhysicalTableKeyColumnName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PhysicalTableUIDColumn => columnPhysicalTableUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableKeyRow this[int index] => (PhysicalTableKeyRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PhysicalTableKeyRowChangeEventHandler PhysicalTableKeyRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PhysicalTableKeyRowChangeEventHandler PhysicalTableKeyRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PhysicalTableKeyRowChangeEventHandler PhysicalTableKeyRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PhysicalTableKeyRowChangeEventHandler PhysicalTableKeyRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableKeyDataTable()
		{
			base.TableName = "PhysicalTableKey";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PhysicalTableKeyDataTable(DataTable table)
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
		protected PhysicalTableKeyDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPhysicalTableKeyRow(PhysicalTableKeyRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableKeyRow AddPhysicalTableKeyRow(Guid PhysicalTableKeyUID, string PhysicalTableKeyColumnName, PhysicalTableRow parentPhysicalTableRowByPhysicalTablePhysicalTableKey)
		{
			PhysicalTableKeyRow physicalTableKeyRow = (PhysicalTableKeyRow)NewRow();
			object[] array = new object[3] { PhysicalTableKeyUID, PhysicalTableKeyColumnName, null };
			if (parentPhysicalTableRowByPhysicalTablePhysicalTableKey != null)
			{
				array[2] = parentPhysicalTableRowByPhysicalTablePhysicalTableKey[0];
			}
			physicalTableKeyRow.ItemArray = array;
			base.Rows.Add(physicalTableKeyRow);
			return physicalTableKeyRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableKeyRow FindByPhysicalTableKeyUID(Guid PhysicalTableKeyUID)
		{
			return (PhysicalTableKeyRow)base.Rows.Find(new object[1] { PhysicalTableKeyUID });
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
			PhysicalTableKeyDataTable physicalTableKeyDataTable = (PhysicalTableKeyDataTable)base.Clone();
			physicalTableKeyDataTable.InitVars();
			return physicalTableKeyDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PhysicalTableKeyDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPhysicalTableKeyUID = base.Columns["PhysicalTableKeyUID"];
			columnPhysicalTableKeyColumnName = base.Columns["PhysicalTableKeyColumnName"];
			columnPhysicalTableUID = base.Columns["PhysicalTableUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPhysicalTableKeyUID = new DataColumn("PhysicalTableKeyUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPhysicalTableKeyUID);
			columnPhysicalTableKeyColumnName = new DataColumn("PhysicalTableKeyColumnName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPhysicalTableKeyColumnName);
			columnPhysicalTableUID = new DataColumn("PhysicalTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPhysicalTableUID);
			base.Constraints.Add(new UniqueConstraint("MetadataSchemaKey5", new DataColumn[1] { columnPhysicalTableKeyUID }, isPrimaryKey: true));
			columnPhysicalTableKeyUID.AllowDBNull = false;
			columnPhysicalTableKeyUID.Unique = true;
			columnPhysicalTableKeyColumnName.AllowDBNull = false;
			columnPhysicalTableUID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableKeyRow NewPhysicalTableKeyRow()
		{
			return (PhysicalTableKeyRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PhysicalTableKeyRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PhysicalTableKeyRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PhysicalTableKeyRowChanged != null)
			{
				this.PhysicalTableKeyRowChanged(this, new PhysicalTableKeyRowChangeEvent((PhysicalTableKeyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PhysicalTableKeyRowChanging != null)
			{
				this.PhysicalTableKeyRowChanging(this, new PhysicalTableKeyRowChangeEvent((PhysicalTableKeyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PhysicalTableKeyRowDeleted != null)
			{
				this.PhysicalTableKeyRowDeleted(this, new PhysicalTableKeyRowChangeEvent((PhysicalTableKeyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PhysicalTableKeyRowDeleting != null)
			{
				this.PhysicalTableKeyRowDeleting(this, new PhysicalTableKeyRowChangeEvent((PhysicalTableKeyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePhysicalTableKeyRow(PhysicalTableKeyRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MetadataSchema metadataSchema = new MetadataSchema();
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
			xmlSchemaAttribute.FixedValue = metadataSchema.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PhysicalTableKeyDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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
	public class PivotTableDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPivotTableUID;

		private DataColumn columnPivotTableName;

		private DataColumn columnPivotValueColumn;

		private DataColumn columnPivotNameColumn;

		private DataColumn columnPivotKeyColumn;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PivotTableUIDColumn => columnPivotTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PivotTableNameColumn => columnPivotTableName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PivotValueColumnColumn => columnPivotValueColumn;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PivotNameColumnColumn => columnPivotNameColumn;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PivotKeyColumnColumn => columnPivotKeyColumn;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PivotTableRow this[int index] => (PivotTableRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PivotTableRowChangeEventHandler PivotTableRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PivotTableRowChangeEventHandler PivotTableRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PivotTableRowChangeEventHandler PivotTableRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PivotTableRowChangeEventHandler PivotTableRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PivotTableDataTable()
		{
			base.TableName = "PivotTable";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PivotTableDataTable(DataTable table)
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
		protected PivotTableDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPivotTableRow(PivotTableRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PivotTableRow AddPivotTableRow(Guid PivotTableUID, string PivotTableName, string PivotValueColumn, string PivotNameColumn, string PivotKeyColumn)
		{
			PivotTableRow pivotTableRow = (PivotTableRow)NewRow();
			object[] itemArray = new object[5] { PivotTableUID, PivotTableName, PivotValueColumn, PivotNameColumn, PivotKeyColumn };
			pivotTableRow.ItemArray = itemArray;
			base.Rows.Add(pivotTableRow);
			return pivotTableRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PivotTableRow FindByPivotTableUID(Guid PivotTableUID)
		{
			return (PivotTableRow)base.Rows.Find(new object[1] { PivotTableUID });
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
			PivotTableDataTable pivotTableDataTable = (PivotTableDataTable)base.Clone();
			pivotTableDataTable.InitVars();
			return pivotTableDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PivotTableDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPivotTableUID = base.Columns["PivotTableUID"];
			columnPivotTableName = base.Columns["PivotTableName"];
			columnPivotValueColumn = base.Columns["PivotValueColumn"];
			columnPivotNameColumn = base.Columns["PivotNameColumn"];
			columnPivotKeyColumn = base.Columns["PivotKeyColumn"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPivotTableUID = new DataColumn("PivotTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPivotTableUID);
			columnPivotTableName = new DataColumn("PivotTableName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPivotTableName);
			columnPivotValueColumn = new DataColumn("PivotValueColumn", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPivotValueColumn);
			columnPivotNameColumn = new DataColumn("PivotNameColumn", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPivotNameColumn);
			columnPivotKeyColumn = new DataColumn("PivotKeyColumn", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPivotKeyColumn);
			base.Constraints.Add(new UniqueConstraint("MetadataSchemaKey6", new DataColumn[1] { columnPivotTableUID }, isPrimaryKey: true));
			columnPivotTableUID.AllowDBNull = false;
			columnPivotTableUID.Unique = true;
			columnPivotTableName.AllowDBNull = false;
			columnPivotValueColumn.AllowDBNull = false;
			columnPivotNameColumn.AllowDBNull = false;
			columnPivotKeyColumn.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PivotTableRow NewPivotTableRow()
		{
			return (PivotTableRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PivotTableRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PivotTableRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PivotTableRowChanged != null)
			{
				this.PivotTableRowChanged(this, new PivotTableRowChangeEvent((PivotTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PivotTableRowChanging != null)
			{
				this.PivotTableRowChanging(this, new PivotTableRowChangeEvent((PivotTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PivotTableRowDeleted != null)
			{
				this.PivotTableRowDeleted(this, new PivotTableRowChangeEvent((PivotTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PivotTableRowDeleting != null)
			{
				this.PivotTableRowDeleting(this, new PivotTableRowChangeEvent((PivotTableRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePivotTableRow(PivotTableRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MetadataSchema metadataSchema = new MetadataSchema();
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
			xmlSchemaAttribute.FixedValue = metadataSchema.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PivotTableDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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
	public class CustomFieldDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCustomFieldUID;

		private DataColumn columnCustomFieldName;

		private DataColumn columnCustFieldCategory;

		private DataColumn columnCustFieldDataType;

		private DataColumn columnCustFieldIsRequired;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustomFieldUIDColumn => columnCustomFieldUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustomFieldNameColumn => columnCustomFieldName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustFieldCategoryColumn => columnCustFieldCategory;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustFieldDataTypeColumn => columnCustFieldDataType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustFieldIsRequiredColumn => columnCustFieldIsRequired;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldRow this[int index] => (CustomFieldRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldRowChangeEventHandler CustomFieldRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldRowChangeEventHandler CustomFieldRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldRowChangeEventHandler CustomFieldRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldRowChangeEventHandler CustomFieldRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldDataTable()
		{
			base.TableName = "CustomField";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldDataTable(DataTable table)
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
		protected CustomFieldDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCustomFieldRow(CustomFieldRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldRow AddCustomFieldRow(Guid CustomFieldUID, string CustomFieldName, byte CustFieldCategory, string CustFieldDataType, bool CustFieldIsRequired)
		{
			CustomFieldRow customFieldRow = (CustomFieldRow)NewRow();
			object[] itemArray = new object[5] { CustomFieldUID, CustomFieldName, CustFieldCategory, CustFieldDataType, CustFieldIsRequired };
			customFieldRow.ItemArray = itemArray;
			base.Rows.Add(customFieldRow);
			return customFieldRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldRow FindByCustomFieldUID(Guid CustomFieldUID)
		{
			return (CustomFieldRow)base.Rows.Find(new object[1] { CustomFieldUID });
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
			CustomFieldDataTable customFieldDataTable = (CustomFieldDataTable)base.Clone();
			customFieldDataTable.InitVars();
			return customFieldDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CustomFieldDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCustomFieldUID = base.Columns["CustomFieldUID"];
			columnCustomFieldName = base.Columns["CustomFieldName"];
			columnCustFieldCategory = base.Columns["CustFieldCategory"];
			columnCustFieldDataType = base.Columns["CustFieldDataType"];
			columnCustFieldIsRequired = base.Columns["CustFieldIsRequired"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCustomFieldUID = new DataColumn("CustomFieldUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCustomFieldUID);
			columnCustomFieldName = new DataColumn("CustomFieldName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCustomFieldName);
			columnCustFieldCategory = new DataColumn("CustFieldCategory", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnCustFieldCategory);
			columnCustFieldDataType = new DataColumn("CustFieldDataType", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCustFieldDataType);
			columnCustFieldIsRequired = new DataColumn("CustFieldIsRequired", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnCustFieldIsRequired);
			base.Constraints.Add(new UniqueConstraint("MetadataSchemaKey8", new DataColumn[1] { columnCustomFieldUID }, isPrimaryKey: true));
			columnCustomFieldUID.AllowDBNull = false;
			columnCustomFieldUID.Unique = true;
			columnCustomFieldName.AllowDBNull = false;
			columnCustFieldCategory.AllowDBNull = false;
			columnCustFieldDataType.AllowDBNull = false;
			columnCustFieldIsRequired.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldRow NewCustomFieldRow()
		{
			return (CustomFieldRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CustomFieldRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CustomFieldRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CustomFieldRowChanged != null)
			{
				this.CustomFieldRowChanged(this, new CustomFieldRowChangeEvent((CustomFieldRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CustomFieldRowChanging != null)
			{
				this.CustomFieldRowChanging(this, new CustomFieldRowChangeEvent((CustomFieldRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CustomFieldRowDeleted != null)
			{
				this.CustomFieldRowDeleted(this, new CustomFieldRowChangeEvent((CustomFieldRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CustomFieldRowDeleting != null)
			{
				this.CustomFieldRowDeleting(this, new CustomFieldRowChangeEvent((CustomFieldRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCustomFieldRow(CustomFieldRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MetadataSchema metadataSchema = new MetadataSchema();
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
			xmlSchemaAttribute.FixedValue = metadataSchema.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CustomFieldDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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
	public class PropertyDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPropertyUID;

		private DataColumn columnEntityTypeUID;

		private DataColumn columnPropertyName;

		private DataColumn columnPropertyIsCalc;

		private DataColumn columnLookupTableUID;

		private DataColumn columnPropertyIsDimension;

		private DataColumn columnPropertyIsMeasure;

		private DataColumn columnPropertyIsRequired;

		private DataColumn columnAggregationTypeUID;

		private DataColumn columnPivotTableUID;

		private DataColumn columnPhysicalTableUID;

		private DataColumn columnDataType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PropertyUIDColumn => columnPropertyUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EntityTypeUIDColumn => columnEntityTypeUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PropertyNameColumn => columnPropertyName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PropertyIsCalcColumn => columnPropertyIsCalc;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LookupTableUIDColumn => columnLookupTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PropertyIsDimensionColumn => columnPropertyIsDimension;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PropertyIsMeasureColumn => columnPropertyIsMeasure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PropertyIsRequiredColumn => columnPropertyIsRequired;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AggregationTypeUIDColumn => columnAggregationTypeUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PivotTableUIDColumn => columnPivotTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PhysicalTableUIDColumn => columnPhysicalTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DataTypeColumn => columnDataType;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRow this[int index] => (PropertyRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PropertyRowChangeEventHandler PropertyRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PropertyRowChangeEventHandler PropertyRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PropertyRowChangeEventHandler PropertyRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PropertyRowChangeEventHandler PropertyRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyDataTable()
		{
			base.TableName = "Property";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PropertyDataTable(DataTable table)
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
		protected PropertyDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPropertyRow(PropertyRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRow AddPropertyRow(Guid PropertyUID, EntityTypeRow parentEntityTypeRowByEntityTypeProperty, string PropertyName, bool PropertyIsCalc, Guid LookupTableUID, bool PropertyIsDimension, bool PropertyIsMeasure, bool PropertyIsRequired, Guid AggregationTypeUID, PivotTableRow parentPivotTableRowByPivotTableProperty, PhysicalTableRow parentPhysicalTableRowByPhysicalTableProperty, string DataType)
		{
			PropertyRow propertyRow = (PropertyRow)NewRow();
			object[] array = new object[12]
			{
				PropertyUID, null, PropertyName, PropertyIsCalc, LookupTableUID, PropertyIsDimension, PropertyIsMeasure, PropertyIsRequired, AggregationTypeUID, null,
				null, DataType
			};
			if (parentEntityTypeRowByEntityTypeProperty != null)
			{
				array[1] = parentEntityTypeRowByEntityTypeProperty[0];
			}
			if (parentPivotTableRowByPivotTableProperty != null)
			{
				array[9] = parentPivotTableRowByPivotTableProperty[0];
			}
			if (parentPhysicalTableRowByPhysicalTableProperty != null)
			{
				array[10] = parentPhysicalTableRowByPhysicalTableProperty[0];
			}
			propertyRow.ItemArray = array;
			base.Rows.Add(propertyRow);
			return propertyRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRow FindByPropertyUID(Guid PropertyUID)
		{
			return (PropertyRow)base.Rows.Find(new object[1] { PropertyUID });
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
			PropertyDataTable propertyDataTable = (PropertyDataTable)base.Clone();
			propertyDataTable.InitVars();
			return propertyDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PropertyDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPropertyUID = base.Columns["PropertyUID"];
			columnEntityTypeUID = base.Columns["EntityTypeUID"];
			columnPropertyName = base.Columns["PropertyName"];
			columnPropertyIsCalc = base.Columns["PropertyIsCalc"];
			columnLookupTableUID = base.Columns["LookupTableUID"];
			columnPropertyIsDimension = base.Columns["PropertyIsDimension"];
			columnPropertyIsMeasure = base.Columns["PropertyIsMeasure"];
			columnPropertyIsRequired = base.Columns["PropertyIsRequired"];
			columnAggregationTypeUID = base.Columns["AggregationTypeUID"];
			columnPivotTableUID = base.Columns["PivotTableUID"];
			columnPhysicalTableUID = base.Columns["PhysicalTableUID"];
			columnDataType = base.Columns["DataType"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPropertyUID = new DataColumn("PropertyUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPropertyUID);
			columnEntityTypeUID = new DataColumn("EntityTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEntityTypeUID);
			columnPropertyName = new DataColumn("PropertyName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPropertyName);
			columnPropertyIsCalc = new DataColumn("PropertyIsCalc", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPropertyIsCalc);
			columnLookupTableUID = new DataColumn("LookupTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLookupTableUID);
			columnPropertyIsDimension = new DataColumn("PropertyIsDimension", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPropertyIsDimension);
			columnPropertyIsMeasure = new DataColumn("PropertyIsMeasure", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPropertyIsMeasure);
			columnPropertyIsRequired = new DataColumn("PropertyIsRequired", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPropertyIsRequired);
			columnAggregationTypeUID = new DataColumn("AggregationTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAggregationTypeUID);
			columnPivotTableUID = new DataColumn("PivotTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPivotTableUID);
			columnPhysicalTableUID = new DataColumn("PhysicalTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPhysicalTableUID);
			columnDataType = new DataColumn("DataType", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDataType);
			base.Constraints.Add(new UniqueConstraint("MetadataSchemaKey7", new DataColumn[1] { columnPropertyUID }, isPrimaryKey: true));
			columnPropertyUID.AllowDBNull = false;
			columnPropertyUID.Unique = true;
			columnEntityTypeUID.AllowDBNull = false;
			columnPropertyName.AllowDBNull = false;
			columnPropertyIsCalc.AllowDBNull = false;
			columnPropertyIsDimension.AllowDBNull = false;
			columnPropertyIsMeasure.AllowDBNull = false;
			columnPropertyIsRequired.AllowDBNull = false;
			columnPhysicalTableUID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRow NewPropertyRow()
		{
			return (PropertyRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PropertyRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PropertyRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PropertyRowChanged != null)
			{
				this.PropertyRowChanged(this, new PropertyRowChangeEvent((PropertyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PropertyRowChanging != null)
			{
				this.PropertyRowChanging(this, new PropertyRowChangeEvent((PropertyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PropertyRowDeleted != null)
			{
				this.PropertyRowDeleted(this, new PropertyRowChangeEvent((PropertyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PropertyRowDeleting != null)
			{
				this.PropertyRowDeleting(this, new PropertyRowChangeEvent((PropertyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePropertyRow(PropertyRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MetadataSchema metadataSchema = new MetadataSchema();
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
			xmlSchemaAttribute.FixedValue = metadataSchema.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PropertyDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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

	public class EntityTypeRow : DataRow
	{
		private EntityTypeDataTable tableEntityType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EntityTypeUID
		{
			get
			{
				return (Guid)base[tableEntityType.EntityTypeUIDColumn];
			}
			set
			{
				base[tableEntityType.EntityTypeUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string EntityTypeName
		{
			get
			{
				return (string)base[tableEntityType.EntityTypeNameColumn];
			}
			set
			{
				base[tableEntityType.EntityTypeNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool EntityTypeIsSecured
		{
			get
			{
				return (bool)base[tableEntityType.EntityTypeIsSecuredColumn];
			}
			set
			{
				base[tableEntityType.EntityTypeIsSecuredColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool EntityTypeIsIntrinsic
		{
			get
			{
				return (bool)base[tableEntityType.EntityTypeIsIntrinsicColumn];
			}
			set
			{
				base[tableEntityType.EntityTypeIsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string EntityTypeDescription
		{
			get
			{
				try
				{
					return (string)base[tableEntityType.EntityTypeDescriptionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EntityTypeDescription' in table 'EntityType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEntityType.EntityTypeDescriptionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string EntityTypeColumnAbbreviation
		{
			get
			{
				try
				{
					return (string)base[tableEntityType.EntityTypeColumnAbbreviationColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EntityTypeColumnAbbreviation' in table 'EntityType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEntityType.EntityTypeColumnAbbreviationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EntityTypeRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEntityType = (EntityTypeDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEntityTypeDescriptionNull()
		{
			return IsNull(tableEntityType.EntityTypeDescriptionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEntityTypeDescriptionNull()
		{
			base[tableEntityType.EntityTypeDescriptionColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEntityTypeColumnAbbreviationNull()
		{
			return IsNull(tableEntityType.EntityTypeColumnAbbreviationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEntityTypeColumnAbbreviationNull()
		{
			base[tableEntityType.EntityTypeColumnAbbreviationColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeKeyRow[] GetEntityTypeKeyRows()
		{
			if (base.Table.ChildRelations["EntityTypeEntityTypeKey"] == null)
			{
				return new EntityTypeKeyRow[0];
			}
			return (EntityTypeKeyRow[])GetChildRows(base.Table.ChildRelations["EntityTypeEntityTypeKey"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LogicalTableRow[] GetLogicalTableRows()
		{
			if (base.Table.ChildRelations["EntityTypeLogicalTable"] == null)
			{
				return new LogicalTableRow[0];
			}
			return (LogicalTableRow[])GetChildRows(base.Table.ChildRelations["EntityTypeLogicalTable"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRow[] GetPropertyRows()
		{
			if (base.Table.ChildRelations["EntityTypeProperty"] == null)
			{
				return new PropertyRow[0];
			}
			return (PropertyRow[])GetChildRows(base.Table.ChildRelations["EntityTypeProperty"]);
		}
	}

	public class EntityTypeKeyRow : DataRow
	{
		private EntityTypeKeyDataTable tableEntityTypeKey;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EntityTypeKeyUID
		{
			get
			{
				return (Guid)base[tableEntityTypeKey.EntityTypeKeyUIDColumn];
			}
			set
			{
				base[tableEntityTypeKey.EntityTypeKeyUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool EntityTypeKeyIsSecurityKey
		{
			get
			{
				return (bool)base[tableEntityTypeKey.EntityTypeKeyIsSecurityKeyColumn];
			}
			set
			{
				base[tableEntityTypeKey.EntityTypeKeyIsSecurityKeyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EntityTypeUID
		{
			get
			{
				return (Guid)base[tableEntityTypeKey.EntityTypeUIDColumn];
			}
			set
			{
				base[tableEntityTypeKey.EntityTypeUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string EntityTypeKeyColumnName
		{
			get
			{
				try
				{
					return (string)base[tableEntityTypeKey.EntityTypeKeyColumnNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EntityTypeKeyColumnName' in table 'EntityTypeKey' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEntityTypeKey.EntityTypeKeyColumnNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRow EntityTypeRow
		{
			get
			{
				return (EntityTypeRow)GetParentRow(base.Table.ParentRelations["EntityTypeEntityTypeKey"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["EntityTypeEntityTypeKey"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EntityTypeKeyRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEntityTypeKey = (EntityTypeKeyDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEntityTypeKeyColumnNameNull()
		{
			return IsNull(tableEntityTypeKey.EntityTypeKeyColumnNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEntityTypeKeyColumnNameNull()
		{
			base[tableEntityTypeKey.EntityTypeKeyColumnNameColumn] = Convert.DBNull;
		}
	}

	public class LogicalTableRow : DataRow
	{
		private LogicalTableDataTable tableLogicalTable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LogicalTableUID
		{
			get
			{
				return (Guid)base[tableLogicalTable.LogicalTableUIDColumn];
			}
			set
			{
				base[tableLogicalTable.LogicalTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LogicalTableName
		{
			get
			{
				return (string)base[tableLogicalTable.LogicalTableNameColumn];
			}
			set
			{
				base[tableLogicalTable.LogicalTableNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EntityTypeUID
		{
			get
			{
				return (Guid)base[tableLogicalTable.EntityTypeUIDColumn];
			}
			set
			{
				base[tableLogicalTable.EntityTypeUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRow EntityTypeRow
		{
			get
			{
				return (EntityTypeRow)GetParentRow(base.Table.ParentRelations["EntityTypeLogicalTable"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["EntityTypeLogicalTable"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LogicalTableRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLogicalTable = (LogicalTableDataTable)base.Table;
		}
	}

	public class PhysicalTableRow : DataRow
	{
		private PhysicalTableDataTable tablePhysicalTable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PhysicalTableUID
		{
			get
			{
				return (Guid)base[tablePhysicalTable.PhysicalTableUIDColumn];
			}
			set
			{
				base[tablePhysicalTable.PhysicalTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PhysicalTableName
		{
			get
			{
				return (string)base[tablePhysicalTable.PhysicalTableNameColumn];
			}
			set
			{
				base[tablePhysicalTable.PhysicalTableNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PhysicalTableRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePhysicalTable = (PhysicalTableDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRow[] GetPropertyRows()
		{
			if (base.Table.ChildRelations["PhysicalTableProperty"] == null)
			{
				return new PropertyRow[0];
			}
			return (PropertyRow[])GetChildRows(base.Table.ChildRelations["PhysicalTableProperty"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableKeyRow[] GetPhysicalTableKeyRows()
		{
			if (base.Table.ChildRelations["PhysicalTablePhysicalTableKey"] == null)
			{
				return new PhysicalTableKeyRow[0];
			}
			return (PhysicalTableKeyRow[])GetChildRows(base.Table.ChildRelations["PhysicalTablePhysicalTableKey"]);
		}
	}

	public class PhysicalTableKeyRow : DataRow
	{
		private PhysicalTableKeyDataTable tablePhysicalTableKey;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PhysicalTableKeyUID
		{
			get
			{
				return (Guid)base[tablePhysicalTableKey.PhysicalTableKeyUIDColumn];
			}
			set
			{
				base[tablePhysicalTableKey.PhysicalTableKeyUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PhysicalTableKeyColumnName
		{
			get
			{
				return (string)base[tablePhysicalTableKey.PhysicalTableKeyColumnNameColumn];
			}
			set
			{
				base[tablePhysicalTableKey.PhysicalTableKeyColumnNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PhysicalTableUID
		{
			get
			{
				return (Guid)base[tablePhysicalTableKey.PhysicalTableUIDColumn];
			}
			set
			{
				base[tablePhysicalTableKey.PhysicalTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableRow PhysicalTableRow
		{
			get
			{
				return (PhysicalTableRow)GetParentRow(base.Table.ParentRelations["PhysicalTablePhysicalTableKey"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["PhysicalTablePhysicalTableKey"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PhysicalTableKeyRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePhysicalTableKey = (PhysicalTableKeyDataTable)base.Table;
		}
	}

	public class PivotTableRow : DataRow
	{
		private PivotTableDataTable tablePivotTable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PivotTableUID
		{
			get
			{
				return (Guid)base[tablePivotTable.PivotTableUIDColumn];
			}
			set
			{
				base[tablePivotTable.PivotTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PivotTableName
		{
			get
			{
				return (string)base[tablePivotTable.PivotTableNameColumn];
			}
			set
			{
				base[tablePivotTable.PivotTableNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PivotValueColumn
		{
			get
			{
				return (string)base[tablePivotTable.PivotValueColumnColumn];
			}
			set
			{
				base[tablePivotTable.PivotValueColumnColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PivotNameColumn
		{
			get
			{
				return (string)base[tablePivotTable.PivotNameColumnColumn];
			}
			set
			{
				base[tablePivotTable.PivotNameColumnColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PivotKeyColumn
		{
			get
			{
				return (string)base[tablePivotTable.PivotKeyColumnColumn];
			}
			set
			{
				base[tablePivotTable.PivotKeyColumnColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PivotTableRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePivotTable = (PivotTableDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRow[] GetPropertyRows()
		{
			if (base.Table.ChildRelations["PivotTableProperty"] == null)
			{
				return new PropertyRow[0];
			}
			return (PropertyRow[])GetChildRows(base.Table.ChildRelations["PivotTableProperty"]);
		}
	}

	public class CustomFieldRow : DataRow
	{
		private CustomFieldDataTable tableCustomField;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CustomFieldUID
		{
			get
			{
				return (Guid)base[tableCustomField.CustomFieldUIDColumn];
			}
			set
			{
				base[tableCustomField.CustomFieldUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CustomFieldName
		{
			get
			{
				return (string)base[tableCustomField.CustomFieldNameColumn];
			}
			set
			{
				base[tableCustomField.CustomFieldNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte CustFieldCategory
		{
			get
			{
				return (byte)base[tableCustomField.CustFieldCategoryColumn];
			}
			set
			{
				base[tableCustomField.CustFieldCategoryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CustFieldDataType
		{
			get
			{
				return (string)base[tableCustomField.CustFieldDataTypeColumn];
			}
			set
			{
				base[tableCustomField.CustFieldDataTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool CustFieldIsRequired
		{
			get
			{
				return (bool)base[tableCustomField.CustFieldIsRequiredColumn];
			}
			set
			{
				base[tableCustomField.CustFieldIsRequiredColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCustomField = (CustomFieldDataTable)base.Table;
		}
	}

	public class PropertyRow : DataRow
	{
		private PropertyDataTable tableProperty;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PropertyUID
		{
			get
			{
				return (Guid)base[tableProperty.PropertyUIDColumn];
			}
			set
			{
				base[tableProperty.PropertyUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EntityTypeUID
		{
			get
			{
				return (Guid)base[tableProperty.EntityTypeUIDColumn];
			}
			set
			{
				base[tableProperty.EntityTypeUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PropertyName
		{
			get
			{
				return (string)base[tableProperty.PropertyNameColumn];
			}
			set
			{
				base[tableProperty.PropertyNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PropertyIsCalc
		{
			get
			{
				return (bool)base[tableProperty.PropertyIsCalcColumn];
			}
			set
			{
				base[tableProperty.PropertyIsCalcColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LookupTableUID
		{
			get
			{
				try
				{
					return (Guid)base[tableProperty.LookupTableUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LookupTableUID' in table 'Property' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProperty.LookupTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PropertyIsDimension
		{
			get
			{
				return (bool)base[tableProperty.PropertyIsDimensionColumn];
			}
			set
			{
				base[tableProperty.PropertyIsDimensionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PropertyIsMeasure
		{
			get
			{
				return (bool)base[tableProperty.PropertyIsMeasureColumn];
			}
			set
			{
				base[tableProperty.PropertyIsMeasureColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PropertyIsRequired
		{
			get
			{
				return (bool)base[tableProperty.PropertyIsRequiredColumn];
			}
			set
			{
				base[tableProperty.PropertyIsRequiredColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AggregationTypeUID
		{
			get
			{
				try
				{
					return (Guid)base[tableProperty.AggregationTypeUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AggregationTypeUID' in table 'Property' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProperty.AggregationTypeUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PivotTableUID
		{
			get
			{
				try
				{
					return (Guid)base[tableProperty.PivotTableUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PivotTableUID' in table 'Property' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProperty.PivotTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PhysicalTableUID
		{
			get
			{
				return (Guid)base[tableProperty.PhysicalTableUIDColumn];
			}
			set
			{
				base[tableProperty.PhysicalTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DataType
		{
			get
			{
				try
				{
					return (string)base[tableProperty.DataTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DataType' in table 'Property' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProperty.DataTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRow EntityTypeRow
		{
			get
			{
				return (EntityTypeRow)GetParentRow(base.Table.ParentRelations["EntityTypeProperty"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["EntityTypeProperty"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableRow PhysicalTableRow
		{
			get
			{
				return (PhysicalTableRow)GetParentRow(base.Table.ParentRelations["PhysicalTableProperty"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["PhysicalTableProperty"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PivotTableRow PivotTableRow
		{
			get
			{
				return (PivotTableRow)GetParentRow(base.Table.ParentRelations["PivotTableProperty"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["PivotTableProperty"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PropertyRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProperty = (PropertyDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookupTableUIDNull()
		{
			return IsNull(tableProperty.LookupTableUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLookupTableUIDNull()
		{
			base[tableProperty.LookupTableUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAggregationTypeUIDNull()
		{
			return IsNull(tableProperty.AggregationTypeUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAggregationTypeUIDNull()
		{
			base[tableProperty.AggregationTypeUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPivotTableUIDNull()
		{
			return IsNull(tableProperty.PivotTableUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPivotTableUIDNull()
		{
			base[tableProperty.PivotTableUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDataTypeNull()
		{
			return IsNull(tableProperty.DataTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDataTypeNull()
		{
			base[tableProperty.DataTypeColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EntityTypeRowChangeEvent : EventArgs
	{
		private EntityTypeRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeRowChangeEvent(EntityTypeRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EntityTypeKeyRowChangeEvent : EventArgs
	{
		private EntityTypeKeyRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeKeyRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EntityTypeKeyRowChangeEvent(EntityTypeKeyRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LogicalTableRowChangeEvent : EventArgs
	{
		private LogicalTableRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LogicalTableRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LogicalTableRowChangeEvent(LogicalTableRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PhysicalTableRowChangeEvent : EventArgs
	{
		private PhysicalTableRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableRowChangeEvent(PhysicalTableRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PhysicalTableKeyRowChangeEvent : EventArgs
	{
		private PhysicalTableKeyRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableKeyRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PhysicalTableKeyRowChangeEvent(PhysicalTableKeyRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PivotTableRowChangeEvent : EventArgs
	{
		private PivotTableRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PivotTableRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PivotTableRowChangeEvent(PivotTableRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CustomFieldRowChangeEvent : EventArgs
	{
		private CustomFieldRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldRowChangeEvent(CustomFieldRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PropertyRowChangeEvent : EventArgs
	{
		private PropertyRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PropertyRowChangeEvent(PropertyRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private EntityTypeDataTable tableEntityType;

	private EntityTypeKeyDataTable tableEntityTypeKey;

	private LogicalTableDataTable tableLogicalTable;

	private PhysicalTableDataTable tablePhysicalTable;

	private PhysicalTableKeyDataTable tablePhysicalTableKey;

	private PivotTableDataTable tablePivotTable;

	private CustomFieldDataTable tableCustomField;

	private PropertyDataTable tableProperty;

	private DataRelation relationEntityTypeEntityTypeKey;

	private DataRelation relationEntityTypeLogicalTable;

	private DataRelation relationPhysicalTablePhysicalTableKey;

	private DataRelation relationEntityTypeProperty;

	private DataRelation relationPhysicalTableProperty;

	private DataRelation relationPivotTableProperty;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EntityTypeDataTable EntityType => tableEntityType;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EntityTypeKeyDataTable EntityTypeKey => tableEntityTypeKey;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LogicalTableDataTable LogicalTable => tableLogicalTable;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PhysicalTableDataTable PhysicalTable => tablePhysicalTable;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PhysicalTableKeyDataTable PhysicalTableKey => tablePhysicalTableKey;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PivotTableDataTable PivotTable => tablePivotTable;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CustomFieldDataTable CustomField => tableCustomField;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PropertyDataTable Property => tableProperty;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(PivotTable, "PivotValueColumn", "PivotNameColumn", "PivotTableName", "PivotTableUID", "PivotKeyColumn");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EntityTypeKey, "EntityTypeKeyIsSecurityKey", "EntityTypeUID", "EntityTypeKeyColumnName", "EntityTypeKeyUID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Property, "PropertyIsRequired", "EntityTypeUID", "PhysicalTableUID", "PropertyName", "AggregationTypeUID", "LookupTableUID", "PivotTableUID", "PropertyUID", "PropertyIsCalc", "PropertyIsDimension", "PropertyIsMeasure", "DataType");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CustomField, "CustFieldIsRequired", "CustFieldDataType", "CustomFieldUID", "CustomFieldName", "CustFieldCategory");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LogicalTable, "EntityTypeUID", "LogicalTableName", "LogicalTableUID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(PhysicalTable, "PhysicalTableName", "PhysicalTableUID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EntityType, "EntityTypeName", "EntityTypeIsIntrinsic", "EntityTypeUID", "EntityTypeDescription", "EntityTypeColumnAbbreviation", "EntityTypeIsSecured");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(PhysicalTableKey, "PhysicalTableKeyColumnName", "PhysicalTableUID", "PhysicalTableKeyUID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public MetadataSchema()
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
	protected MetadataSchema(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["EntityType"] != null)
			{
				base.Tables.Add(new EntityTypeDataTable(dataSet.Tables["EntityType"]));
			}
			if (dataSet.Tables["EntityTypeKey"] != null)
			{
				base.Tables.Add(new EntityTypeKeyDataTable(dataSet.Tables["EntityTypeKey"]));
			}
			if (dataSet.Tables["LogicalTable"] != null)
			{
				base.Tables.Add(new LogicalTableDataTable(dataSet.Tables["LogicalTable"]));
			}
			if (dataSet.Tables["PhysicalTable"] != null)
			{
				base.Tables.Add(new PhysicalTableDataTable(dataSet.Tables["PhysicalTable"]));
			}
			if (dataSet.Tables["PhysicalTableKey"] != null)
			{
				base.Tables.Add(new PhysicalTableKeyDataTable(dataSet.Tables["PhysicalTableKey"]));
			}
			if (dataSet.Tables["PivotTable"] != null)
			{
				base.Tables.Add(new PivotTableDataTable(dataSet.Tables["PivotTable"]));
			}
			if (dataSet.Tables["CustomField"] != null)
			{
				base.Tables.Add(new CustomFieldDataTable(dataSet.Tables["CustomField"]));
			}
			if (dataSet.Tables["Property"] != null)
			{
				base.Tables.Add(new PropertyDataTable(dataSet.Tables["Property"]));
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
		MetadataSchema metadataSchema = (MetadataSchema)base.Clone();
		metadataSchema.InitVars();
		metadataSchema.SchemaSerializationMode = SchemaSerializationMode;
		return metadataSchema;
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
			if (dataSet.Tables["EntityType"] != null)
			{
				base.Tables.Add(new EntityTypeDataTable(dataSet.Tables["EntityType"]));
			}
			if (dataSet.Tables["EntityTypeKey"] != null)
			{
				base.Tables.Add(new EntityTypeKeyDataTable(dataSet.Tables["EntityTypeKey"]));
			}
			if (dataSet.Tables["LogicalTable"] != null)
			{
				base.Tables.Add(new LogicalTableDataTable(dataSet.Tables["LogicalTable"]));
			}
			if (dataSet.Tables["PhysicalTable"] != null)
			{
				base.Tables.Add(new PhysicalTableDataTable(dataSet.Tables["PhysicalTable"]));
			}
			if (dataSet.Tables["PhysicalTableKey"] != null)
			{
				base.Tables.Add(new PhysicalTableKeyDataTable(dataSet.Tables["PhysicalTableKey"]));
			}
			if (dataSet.Tables["PivotTable"] != null)
			{
				base.Tables.Add(new PivotTableDataTable(dataSet.Tables["PivotTable"]));
			}
			if (dataSet.Tables["CustomField"] != null)
			{
				base.Tables.Add(new CustomFieldDataTable(dataSet.Tables["CustomField"]));
			}
			if (dataSet.Tables["Property"] != null)
			{
				base.Tables.Add(new PropertyDataTable(dataSet.Tables["Property"]));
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
		tableEntityType = (EntityTypeDataTable)base.Tables["EntityType"];
		if (initTable && tableEntityType != null)
		{
			tableEntityType.InitVars();
		}
		tableEntityTypeKey = (EntityTypeKeyDataTable)base.Tables["EntityTypeKey"];
		if (initTable && tableEntityTypeKey != null)
		{
			tableEntityTypeKey.InitVars();
		}
		tableLogicalTable = (LogicalTableDataTable)base.Tables["LogicalTable"];
		if (initTable && tableLogicalTable != null)
		{
			tableLogicalTable.InitVars();
		}
		tablePhysicalTable = (PhysicalTableDataTable)base.Tables["PhysicalTable"];
		if (initTable && tablePhysicalTable != null)
		{
			tablePhysicalTable.InitVars();
		}
		tablePhysicalTableKey = (PhysicalTableKeyDataTable)base.Tables["PhysicalTableKey"];
		if (initTable && tablePhysicalTableKey != null)
		{
			tablePhysicalTableKey.InitVars();
		}
		tablePivotTable = (PivotTableDataTable)base.Tables["PivotTable"];
		if (initTable && tablePivotTable != null)
		{
			tablePivotTable.InitVars();
		}
		tableCustomField = (CustomFieldDataTable)base.Tables["CustomField"];
		if (initTable && tableCustomField != null)
		{
			tableCustomField.InitVars();
		}
		tableProperty = (PropertyDataTable)base.Tables["Property"];
		if (initTable && tableProperty != null)
		{
			tableProperty.InitVars();
		}
		relationEntityTypeEntityTypeKey = Relations["EntityTypeEntityTypeKey"];
		relationEntityTypeLogicalTable = Relations["EntityTypeLogicalTable"];
		relationPhysicalTablePhysicalTableKey = Relations["PhysicalTablePhysicalTableKey"];
		relationEntityTypeProperty = Relations["EntityTypeProperty"];
		relationPhysicalTableProperty = Relations["PhysicalTableProperty"];
		relationPivotTableProperty = Relations["PivotTableProperty"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "MetadataSchema";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/MetadataSchema/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableEntityType = new EntityTypeDataTable();
		base.Tables.Add(tableEntityType);
		tableEntityTypeKey = new EntityTypeKeyDataTable();
		base.Tables.Add(tableEntityTypeKey);
		tableLogicalTable = new LogicalTableDataTable();
		base.Tables.Add(tableLogicalTable);
		tablePhysicalTable = new PhysicalTableDataTable();
		base.Tables.Add(tablePhysicalTable);
		tablePhysicalTableKey = new PhysicalTableKeyDataTable();
		base.Tables.Add(tablePhysicalTableKey);
		tablePivotTable = new PivotTableDataTable();
		base.Tables.Add(tablePivotTable);
		tableCustomField = new CustomFieldDataTable();
		base.Tables.Add(tableCustomField);
		tableProperty = new PropertyDataTable();
		base.Tables.Add(tableProperty);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("EntityTypeEntityTypeKey", new DataColumn[1] { tableEntityType.EntityTypeUIDColumn }, new DataColumn[1] { tableEntityTypeKey.EntityTypeUIDColumn });
		tableEntityTypeKey.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("EntityTypeLogicalTable", new DataColumn[1] { tableEntityType.EntityTypeUIDColumn }, new DataColumn[1] { tableLogicalTable.EntityTypeUIDColumn });
		tableLogicalTable.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("PhysicalTablePhysicalTableKey", new DataColumn[1] { tablePhysicalTable.PhysicalTableUIDColumn }, new DataColumn[1] { tablePhysicalTableKey.PhysicalTableUIDColumn });
		tablePhysicalTableKey.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("EntityTypeProperty", new DataColumn[1] { tableEntityType.EntityTypeUIDColumn }, new DataColumn[1] { tableProperty.EntityTypeUIDColumn });
		tableProperty.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("PhysicalTableProperty", new DataColumn[1] { tablePhysicalTable.PhysicalTableUIDColumn }, new DataColumn[1] { tableProperty.PhysicalTableUIDColumn });
		tableProperty.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("PivotTableProperty", new DataColumn[1] { tablePivotTable.PivotTableUIDColumn }, new DataColumn[1] { tableProperty.PivotTableUIDColumn });
		tableProperty.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationEntityTypeEntityTypeKey = new DataRelation("EntityTypeEntityTypeKey", new DataColumn[1] { tableEntityType.EntityTypeUIDColumn }, new DataColumn[1] { tableEntityTypeKey.EntityTypeUIDColumn }, createConstraints: false);
		Relations.Add(relationEntityTypeEntityTypeKey);
		relationEntityTypeLogicalTable = new DataRelation("EntityTypeLogicalTable", new DataColumn[1] { tableEntityType.EntityTypeUIDColumn }, new DataColumn[1] { tableLogicalTable.EntityTypeUIDColumn }, createConstraints: false);
		Relations.Add(relationEntityTypeLogicalTable);
		relationPhysicalTablePhysicalTableKey = new DataRelation("PhysicalTablePhysicalTableKey", new DataColumn[1] { tablePhysicalTable.PhysicalTableUIDColumn }, new DataColumn[1] { tablePhysicalTableKey.PhysicalTableUIDColumn }, createConstraints: false);
		Relations.Add(relationPhysicalTablePhysicalTableKey);
		relationEntityTypeProperty = new DataRelation("EntityTypeProperty", new DataColumn[1] { tableEntityType.EntityTypeUIDColumn }, new DataColumn[1] { tableProperty.EntityTypeUIDColumn }, createConstraints: false);
		Relations.Add(relationEntityTypeProperty);
		relationPhysicalTableProperty = new DataRelation("PhysicalTableProperty", new DataColumn[1] { tablePhysicalTable.PhysicalTableUIDColumn }, new DataColumn[1] { tableProperty.PhysicalTableUIDColumn }, createConstraints: false);
		Relations.Add(relationPhysicalTableProperty);
		relationPivotTableProperty = new DataRelation("PivotTableProperty", new DataColumn[1] { tablePivotTable.PivotTableUIDColumn }, new DataColumn[1] { tableProperty.PivotTableUIDColumn }, createConstraints: false);
		Relations.Add(relationPivotTableProperty);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEntityType()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEntityTypeKey()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLogicalTable()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePhysicalTable()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePhysicalTableKey()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePivotTable()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCustomField()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProperty()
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
		MetadataSchema metadataSchema = new MetadataSchema();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = metadataSchema.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = metadataSchema.GetSchemaSerializable();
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
