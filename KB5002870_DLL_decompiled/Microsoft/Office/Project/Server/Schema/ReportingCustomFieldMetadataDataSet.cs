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
[XmlRoot("ReportingCustomFieldMetadataDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingCustomFieldMetadataDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CustomFieldMetadataRowChangeEventHandler(object sender, CustomFieldMetadataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class CustomFieldMetadataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCustomFieldTypeUID;

		private DataColumn columnSecondaryCustomFieldTypeUID;

		private DataColumn columnParentEntityTypeGuid;

		private DataColumn columnCustomFieldName;

		private DataColumn columnCustomFieldType;

		private DataColumn columnLookupTableUID;

		private DataColumn columnIsMultiValueEnabled;

		private DataColumn columnHasWeights;

		private DataColumn columnAssignmentRollDown;

		private DataColumn columnCreatedDate;

		private DataColumn columnModificationDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustomFieldTypeUIDColumn => columnCustomFieldTypeUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SecondaryCustomFieldTypeUIDColumn => columnSecondaryCustomFieldTypeUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ParentEntityTypeGuidColumn => columnParentEntityTypeGuid;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustomFieldNameColumn => columnCustomFieldName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustomFieldTypeColumn => columnCustomFieldType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LookupTableUIDColumn => columnLookupTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsMultiValueEnabledColumn => columnIsMultiValueEnabled;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn HasWeightsColumn => columnHasWeights;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentRollDownColumn => columnAssignmentRollDown;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CreatedDateColumn => columnCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModificationDateColumn => columnModificationDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldMetadataRow this[int index] => (CustomFieldMetadataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldMetadataRowChangeEventHandler CustomFieldMetadataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldMetadataRowChangeEventHandler CustomFieldMetadataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldMetadataRowChangeEventHandler CustomFieldMetadataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldMetadataRowChangeEventHandler CustomFieldMetadataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldMetadataDataTable()
		{
			base.TableName = "CustomFieldMetadata";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldMetadataDataTable(DataTable table)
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
		protected CustomFieldMetadataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCustomFieldMetadataRow(CustomFieldMetadataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldMetadataRow AddCustomFieldMetadataRow(Guid CustomFieldTypeUID, Guid SecondaryCustomFieldTypeUID, Guid ParentEntityTypeGuid, string CustomFieldName, byte CustomFieldType, Guid LookupTableUID, bool IsMultiValueEnabled, bool HasWeights, bool AssignmentRollDown, DateTime CreatedDate, DateTime ModificationDate)
		{
			CustomFieldMetadataRow customFieldMetadataRow = (CustomFieldMetadataRow)NewRow();
			object[] itemArray = new object[11]
			{
				CustomFieldTypeUID, SecondaryCustomFieldTypeUID, ParentEntityTypeGuid, CustomFieldName, CustomFieldType, LookupTableUID, IsMultiValueEnabled, HasWeights, AssignmentRollDown, CreatedDate,
				ModificationDate
			};
			customFieldMetadataRow.ItemArray = itemArray;
			base.Rows.Add(customFieldMetadataRow);
			return customFieldMetadataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldMetadataRow FindByCustomFieldTypeUID(Guid CustomFieldTypeUID)
		{
			return (CustomFieldMetadataRow)base.Rows.Find(new object[1] { CustomFieldTypeUID });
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
			CustomFieldMetadataDataTable customFieldMetadataDataTable = (CustomFieldMetadataDataTable)base.Clone();
			customFieldMetadataDataTable.InitVars();
			return customFieldMetadataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CustomFieldMetadataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCustomFieldTypeUID = base.Columns["CustomFieldTypeUID"];
			columnSecondaryCustomFieldTypeUID = base.Columns["SecondaryCustomFieldTypeUID"];
			columnParentEntityTypeGuid = base.Columns["ParentEntityTypeGuid"];
			columnCustomFieldName = base.Columns["CustomFieldName"];
			columnCustomFieldType = base.Columns["CustomFieldType"];
			columnLookupTableUID = base.Columns["LookupTableUID"];
			columnIsMultiValueEnabled = base.Columns["IsMultiValueEnabled"];
			columnHasWeights = base.Columns["HasWeights"];
			columnAssignmentRollDown = base.Columns["AssignmentRollDown"];
			columnCreatedDate = base.Columns["CreatedDate"];
			columnModificationDate = base.Columns["ModificationDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCustomFieldTypeUID = new DataColumn("CustomFieldTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCustomFieldTypeUID);
			columnSecondaryCustomFieldTypeUID = new DataColumn("SecondaryCustomFieldTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSecondaryCustomFieldTypeUID);
			columnParentEntityTypeGuid = new DataColumn("ParentEntityTypeGuid", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnParentEntityTypeGuid);
			columnCustomFieldName = new DataColumn("CustomFieldName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCustomFieldName);
			columnCustomFieldType = new DataColumn("CustomFieldType", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnCustomFieldType);
			columnLookupTableUID = new DataColumn("LookupTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLookupTableUID);
			columnIsMultiValueEnabled = new DataColumn("IsMultiValueEnabled", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsMultiValueEnabled);
			columnHasWeights = new DataColumn("HasWeights", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnHasWeights);
			columnAssignmentRollDown = new DataColumn("AssignmentRollDown", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnAssignmentRollDown);
			columnCreatedDate = new DataColumn("CreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCreatedDate);
			columnModificationDate = new DataColumn("ModificationDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnModificationDate);
			base.Constraints.Add(new UniqueConstraint("ReportingCustomFieldMetadataDataSetKey1", new DataColumn[1] { columnCustomFieldTypeUID }, isPrimaryKey: true));
			columnCustomFieldTypeUID.AllowDBNull = false;
			columnCustomFieldTypeUID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldMetadataRow NewCustomFieldMetadataRow()
		{
			return (CustomFieldMetadataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CustomFieldMetadataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CustomFieldMetadataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CustomFieldMetadataRowChanged != null)
			{
				this.CustomFieldMetadataRowChanged(this, new CustomFieldMetadataRowChangeEvent((CustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CustomFieldMetadataRowChanging != null)
			{
				this.CustomFieldMetadataRowChanging(this, new CustomFieldMetadataRowChangeEvent((CustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CustomFieldMetadataRowDeleted != null)
			{
				this.CustomFieldMetadataRowDeleted(this, new CustomFieldMetadataRowChangeEvent((CustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CustomFieldMetadataRowDeleting != null)
			{
				this.CustomFieldMetadataRowDeleting(this, new CustomFieldMetadataRowChangeEvent((CustomFieldMetadataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCustomFieldMetadataRow(CustomFieldMetadataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingCustomFieldMetadataDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CustomFieldMetadataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingCustomFieldMetadataDataSet.GetSchemaSerializable();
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

	public class CustomFieldMetadataRow : DataRow
	{
		private CustomFieldMetadataDataTable tableCustomFieldMetadata;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CustomFieldTypeUID
		{
			get
			{
				return (Guid)base[tableCustomFieldMetadata.CustomFieldTypeUIDColumn];
			}
			set
			{
				base[tableCustomFieldMetadata.CustomFieldTypeUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SecondaryCustomFieldTypeUID
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFieldMetadata.SecondaryCustomFieldTypeUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SecondaryCustomFieldTypeUID' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.SecondaryCustomFieldTypeUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ParentEntityTypeGuid
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFieldMetadata.ParentEntityTypeGuidColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ParentEntityTypeGuid' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.ParentEntityTypeGuidColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CustomFieldName
		{
			get
			{
				try
				{
					return (string)base[tableCustomFieldMetadata.CustomFieldNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CustomFieldName' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.CustomFieldNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte CustomFieldType
		{
			get
			{
				try
				{
					return (byte)base[tableCustomFieldMetadata.CustomFieldTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CustomFieldType' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.CustomFieldTypeColumn] = value;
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
					return (Guid)base[tableCustomFieldMetadata.LookupTableUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LookupTableUID' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.LookupTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMultiValueEnabled
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFieldMetadata.IsMultiValueEnabledColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsMultiValueEnabled' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.IsMultiValueEnabledColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool HasWeights
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFieldMetadata.HasWeightsColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'HasWeights' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.HasWeightsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool AssignmentRollDown
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFieldMetadata.AssignmentRollDownColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentRollDown' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.AssignmentRollDownColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableCustomFieldMetadata.CreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CreatedDate' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.CreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ModificationDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableCustomFieldMetadata.ModificationDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ModificationDate' in table 'CustomFieldMetadata' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFieldMetadata.ModificationDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldMetadataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCustomFieldMetadata = (CustomFieldMetadataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSecondaryCustomFieldTypeUIDNull()
		{
			return IsNull(tableCustomFieldMetadata.SecondaryCustomFieldTypeUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSecondaryCustomFieldTypeUIDNull()
		{
			base[tableCustomFieldMetadata.SecondaryCustomFieldTypeUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsParentEntityTypeGuidNull()
		{
			return IsNull(tableCustomFieldMetadata.ParentEntityTypeGuidColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetParentEntityTypeGuidNull()
		{
			base[tableCustomFieldMetadata.ParentEntityTypeGuidColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCustomFieldNameNull()
		{
			return IsNull(tableCustomFieldMetadata.CustomFieldNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCustomFieldNameNull()
		{
			base[tableCustomFieldMetadata.CustomFieldNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCustomFieldTypeNull()
		{
			return IsNull(tableCustomFieldMetadata.CustomFieldTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCustomFieldTypeNull()
		{
			base[tableCustomFieldMetadata.CustomFieldTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookupTableUIDNull()
		{
			return IsNull(tableCustomFieldMetadata.LookupTableUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLookupTableUIDNull()
		{
			base[tableCustomFieldMetadata.LookupTableUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsMultiValueEnabledNull()
		{
			return IsNull(tableCustomFieldMetadata.IsMultiValueEnabledColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsMultiValueEnabledNull()
		{
			base[tableCustomFieldMetadata.IsMultiValueEnabledColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsHasWeightsNull()
		{
			return IsNull(tableCustomFieldMetadata.HasWeightsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetHasWeightsNull()
		{
			base[tableCustomFieldMetadata.HasWeightsColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentRollDownNull()
		{
			return IsNull(tableCustomFieldMetadata.AssignmentRollDownColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentRollDownNull()
		{
			base[tableCustomFieldMetadata.AssignmentRollDownColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCreatedDateNull()
		{
			return IsNull(tableCustomFieldMetadata.CreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCreatedDateNull()
		{
			base[tableCustomFieldMetadata.CreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsModificationDateNull()
		{
			return IsNull(tableCustomFieldMetadata.ModificationDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetModificationDateNull()
		{
			base[tableCustomFieldMetadata.ModificationDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CustomFieldMetadataRowChangeEvent : EventArgs
	{
		private CustomFieldMetadataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldMetadataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldMetadataRowChangeEvent(CustomFieldMetadataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private CustomFieldMetadataDataTable tableCustomFieldMetadata;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CustomFieldMetadataDataTable CustomFieldMetadata => tableCustomFieldMetadata;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CustomFieldMetadata, "SecondaryCustomFieldTypeUID", "ModificationDate", "AssignmentRollDown", "CustomFieldType", "CreatedDate", "LookupTableUID", "ParentEntityTypeGuid", "CustomFieldTypeUID", "CustomFieldName", "HasWeights", "IsMultiValueEnabled");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingCustomFieldMetadataDataSet()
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
	protected ReportingCustomFieldMetadataDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["CustomFieldMetadata"] != null)
			{
				base.Tables.Add(new CustomFieldMetadataDataTable(dataSet.Tables["CustomFieldMetadata"]));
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
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = (ReportingCustomFieldMetadataDataSet)base.Clone();
		reportingCustomFieldMetadataDataSet.InitVars();
		reportingCustomFieldMetadataDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingCustomFieldMetadataDataSet;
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
			if (dataSet.Tables["CustomFieldMetadata"] != null)
			{
				base.Tables.Add(new CustomFieldMetadataDataTable(dataSet.Tables["CustomFieldMetadata"]));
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
		tableCustomFieldMetadata = (CustomFieldMetadataDataTable)base.Tables["CustomFieldMetadata"];
		if (initTable && tableCustomFieldMetadata != null)
		{
			tableCustomFieldMetadata.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingCustomFieldMetadataDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingCustomFieldMetadataDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableCustomFieldMetadata = new CustomFieldMetadataDataTable();
		base.Tables.Add(tableCustomFieldMetadata);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCustomFieldMetadata()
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
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingCustomFieldMetadataDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingCustomFieldMetadataDataSet.GetSchemaSerializable();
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
