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
[XmlRoot("ReportingEnterpriseProjectTypeDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingEnterpriseProjectTypeDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EnterpriseProjectTypeRowChangeEventHandler(object sender, EnterpriseProjectTypeRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class EnterpriseProjectTypeDataTable : DataTable, IEnumerable
	{
		private DataColumn columnEnterpriseProjectTypeUID;

		private DataColumn columnEnterpriseProjectTypeName;

		private DataColumn columnIsDefault;

		private DataColumn columnEnterpriseProjectTypeDescription;

		private DataColumn columnEnterpriseProjectTypeImageUrl;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EnterpriseProjectTypeUIDColumn => columnEnterpriseProjectTypeUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EnterpriseProjectTypeNameColumn => columnEnterpriseProjectTypeName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsDefaultColumn => columnIsDefault;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EnterpriseProjectTypeDescriptionColumn => columnEnterpriseProjectTypeDescription;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EnterpriseProjectTypeImageUrlColumn => columnEnterpriseProjectTypeImageUrl;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow this[int index] => (EnterpriseProjectTypeRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeRowChangeEventHandler EnterpriseProjectTypeRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeRowChangeEventHandler EnterpriseProjectTypeRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeRowChangeEventHandler EnterpriseProjectTypeRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeRowChangeEventHandler EnterpriseProjectTypeRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDataTable()
		{
			base.TableName = "EnterpriseProjectType";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseProjectTypeDataTable(DataTable table)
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
		protected EnterpriseProjectTypeDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEnterpriseProjectTypeRow(EnterpriseProjectTypeRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow AddEnterpriseProjectTypeRow(Guid EnterpriseProjectTypeUID, string EnterpriseProjectTypeName, bool IsDefault, string EnterpriseProjectTypeDescription, string EnterpriseProjectTypeImageUrl)
		{
			EnterpriseProjectTypeRow enterpriseProjectTypeRow = (EnterpriseProjectTypeRow)NewRow();
			object[] itemArray = new object[5] { EnterpriseProjectTypeUID, EnterpriseProjectTypeName, IsDefault, EnterpriseProjectTypeDescription, EnterpriseProjectTypeImageUrl };
			enterpriseProjectTypeRow.ItemArray = itemArray;
			base.Rows.Add(enterpriseProjectTypeRow);
			return enterpriseProjectTypeRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow FindByEnterpriseProjectTypeUID(Guid EnterpriseProjectTypeUID)
		{
			return (EnterpriseProjectTypeRow)base.Rows.Find(new object[1] { EnterpriseProjectTypeUID });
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
			EnterpriseProjectTypeDataTable enterpriseProjectTypeDataTable = (EnterpriseProjectTypeDataTable)base.Clone();
			enterpriseProjectTypeDataTable.InitVars();
			return enterpriseProjectTypeDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EnterpriseProjectTypeDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnEnterpriseProjectTypeUID = base.Columns["EnterpriseProjectTypeUID"];
			columnEnterpriseProjectTypeName = base.Columns["EnterpriseProjectTypeName"];
			columnIsDefault = base.Columns["IsDefault"];
			columnEnterpriseProjectTypeDescription = base.Columns["EnterpriseProjectTypeDescription"];
			columnEnterpriseProjectTypeImageUrl = base.Columns["EnterpriseProjectTypeImageUrl"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnEnterpriseProjectTypeUID = new DataColumn("EnterpriseProjectTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEnterpriseProjectTypeUID);
			columnEnterpriseProjectTypeName = new DataColumn("EnterpriseProjectTypeName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEnterpriseProjectTypeName);
			columnIsDefault = new DataColumn("IsDefault", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsDefault);
			columnEnterpriseProjectTypeDescription = new DataColumn("EnterpriseProjectTypeDescription", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEnterpriseProjectTypeDescription);
			columnEnterpriseProjectTypeImageUrl = new DataColumn("EnterpriseProjectTypeImageUrl", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEnterpriseProjectTypeImageUrl);
			base.Constraints.Add(new UniqueConstraint("EnterpriseProjectTypePK", new DataColumn[1] { columnEnterpriseProjectTypeUID }, isPrimaryKey: true));
			columnEnterpriseProjectTypeUID.AllowDBNull = false;
			columnEnterpriseProjectTypeUID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow NewEnterpriseProjectTypeRow()
		{
			return (EnterpriseProjectTypeRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EnterpriseProjectTypeRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EnterpriseProjectTypeRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EnterpriseProjectTypeRowChanged != null)
			{
				this.EnterpriseProjectTypeRowChanged(this, new EnterpriseProjectTypeRowChangeEvent((EnterpriseProjectTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EnterpriseProjectTypeRowChanging != null)
			{
				this.EnterpriseProjectTypeRowChanging(this, new EnterpriseProjectTypeRowChangeEvent((EnterpriseProjectTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EnterpriseProjectTypeRowDeleted != null)
			{
				this.EnterpriseProjectTypeRowDeleted(this, new EnterpriseProjectTypeRowChangeEvent((EnterpriseProjectTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EnterpriseProjectTypeRowDeleting != null)
			{
				this.EnterpriseProjectTypeRowDeleting(this, new EnterpriseProjectTypeRowChangeEvent((EnterpriseProjectTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEnterpriseProjectTypeRow(EnterpriseProjectTypeRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingEnterpriseProjectTypeDataSet reportingEnterpriseProjectTypeDataSet = new ReportingEnterpriseProjectTypeDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingEnterpriseProjectTypeDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EnterpriseProjectTypeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingEnterpriseProjectTypeDataSet.GetSchemaSerializable();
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

	public class EnterpriseProjectTypeRow : DataRow
	{
		private EnterpriseProjectTypeDataTable tableEnterpriseProjectType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EnterpriseProjectTypeUID
		{
			get
			{
				return (Guid)base[tableEnterpriseProjectType.EnterpriseProjectTypeUIDColumn];
			}
			set
			{
				base[tableEnterpriseProjectType.EnterpriseProjectTypeUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string EnterpriseProjectTypeName
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.EnterpriseProjectTypeNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EnterpriseProjectTypeName' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.EnterpriseProjectTypeNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDefault
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseProjectType.IsDefaultColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsDefault' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.IsDefaultColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string EnterpriseProjectTypeDescription
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.EnterpriseProjectTypeDescriptionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EnterpriseProjectTypeDescription' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.EnterpriseProjectTypeDescriptionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string EnterpriseProjectTypeImageUrl
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.EnterpriseProjectTypeImageUrlColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EnterpriseProjectTypeImageUrl' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.EnterpriseProjectTypeImageUrlColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseProjectTypeRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEnterpriseProjectType = (EnterpriseProjectTypeDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEnterpriseProjectTypeNameNull()
		{
			return IsNull(tableEnterpriseProjectType.EnterpriseProjectTypeNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEnterpriseProjectTypeNameNull()
		{
			base[tableEnterpriseProjectType.EnterpriseProjectTypeNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsDefaultNull()
		{
			return IsNull(tableEnterpriseProjectType.IsDefaultColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsDefaultNull()
		{
			base[tableEnterpriseProjectType.IsDefaultColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEnterpriseProjectTypeDescriptionNull()
		{
			return IsNull(tableEnterpriseProjectType.EnterpriseProjectTypeDescriptionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEnterpriseProjectTypeDescriptionNull()
		{
			base[tableEnterpriseProjectType.EnterpriseProjectTypeDescriptionColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEnterpriseProjectTypeImageUrlNull()
		{
			return IsNull(tableEnterpriseProjectType.EnterpriseProjectTypeImageUrlColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEnterpriseProjectTypeImageUrlNull()
		{
			base[tableEnterpriseProjectType.EnterpriseProjectTypeImageUrlColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EnterpriseProjectTypeRowChangeEvent : EventArgs
	{
		private EnterpriseProjectTypeRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRowChangeEvent(EnterpriseProjectTypeRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private EnterpriseProjectTypeDataTable tableEnterpriseProjectType;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EnterpriseProjectTypeDataTable EnterpriseProjectType => tableEnterpriseProjectType;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EnterpriseProjectType, "EnterpriseProjectTypeDescription", "IsDefault", "EnterpriseProjectTypeImageUrl", "EnterpriseProjectTypeName", "EnterpriseProjectTypeUID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingEnterpriseProjectTypeDataSet()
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
	protected ReportingEnterpriseProjectTypeDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["EnterpriseProjectType"] != null)
			{
				base.Tables.Add(new EnterpriseProjectTypeDataTable(dataSet.Tables["EnterpriseProjectType"]));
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
		ReportingEnterpriseProjectTypeDataSet reportingEnterpriseProjectTypeDataSet = (ReportingEnterpriseProjectTypeDataSet)base.Clone();
		reportingEnterpriseProjectTypeDataSet.InitVars();
		reportingEnterpriseProjectTypeDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingEnterpriseProjectTypeDataSet;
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
			if (dataSet.Tables["EnterpriseProjectType"] != null)
			{
				base.Tables.Add(new EnterpriseProjectTypeDataTable(dataSet.Tables["EnterpriseProjectType"]));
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
		tableEnterpriseProjectType = (EnterpriseProjectTypeDataTable)base.Tables["EnterpriseProjectType"];
		if (initTable && tableEnterpriseProjectType != null)
		{
			tableEnterpriseProjectType.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingEnterpriseProjectTypeDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingEnterpriseProjectTypeDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableEnterpriseProjectType = new EnterpriseProjectTypeDataTable();
		base.Tables.Add(tableEnterpriseProjectType);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEnterpriseProjectType()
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
		ReportingEnterpriseProjectTypeDataSet reportingEnterpriseProjectTypeDataSet = new ReportingEnterpriseProjectTypeDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingEnterpriseProjectTypeDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingEnterpriseProjectTypeDataSet.GetSchemaSerializable();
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
