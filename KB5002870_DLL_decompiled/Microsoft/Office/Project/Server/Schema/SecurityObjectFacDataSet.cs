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
[XmlRoot("SecurityObjectFacDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class SecurityObjectFacDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GroupedFieldAccessRowChangeEventHandler(object sender, GroupedFieldAccessRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LocalCustomFieldAccessRowChangeEventHandler(object sender, LocalCustomFieldAccessRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EnterpriseCustomFieldAccessRowChangeEventHandler(object sender, EnterpriseCustomFieldAccessRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class GroupedFieldAccessDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWFIELD_GROUP;

		private DataColumn columnWFAC_FIELD_ACCESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_GROUPColumn => columnWFIELD_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFAC_FIELD_ACCESSColumn => columnWFAC_FIELD_ACCESS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessRow this[int index] => (GroupedFieldAccessRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupedFieldAccessRowChangeEventHandler GroupedFieldAccessRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupedFieldAccessRowChangeEventHandler GroupedFieldAccessRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupedFieldAccessRowChangeEventHandler GroupedFieldAccessRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupedFieldAccessRowChangeEventHandler GroupedFieldAccessRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessDataTable()
		{
			base.TableName = "GroupedFieldAccess";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupedFieldAccessDataTable(DataTable table)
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
		protected GroupedFieldAccessDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGroupedFieldAccessRow(GroupedFieldAccessRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessRow AddGroupedFieldAccessRow(Guid WSEC_CAT_UID, int WFIELD_GROUP, int WFAC_FIELD_ACCESS)
		{
			GroupedFieldAccessRow groupedFieldAccessRow = (GroupedFieldAccessRow)NewRow();
			object[] itemArray = new object[3] { WSEC_CAT_UID, WFIELD_GROUP, WFAC_FIELD_ACCESS };
			groupedFieldAccessRow.ItemArray = itemArray;
			base.Rows.Add(groupedFieldAccessRow);
			return groupedFieldAccessRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessRow FindByWSEC_CAT_UIDWFIELD_GROUP(Guid WSEC_CAT_UID, int WFIELD_GROUP)
		{
			return (GroupedFieldAccessRow)base.Rows.Find(new object[2] { WSEC_CAT_UID, WFIELD_GROUP });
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
			GroupedFieldAccessDataTable groupedFieldAccessDataTable = (GroupedFieldAccessDataTable)base.Clone();
			groupedFieldAccessDataTable.InitVars();
			return groupedFieldAccessDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GroupedFieldAccessDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWFIELD_GROUP = base.Columns["WFIELD_GROUP"];
			columnWFAC_FIELD_ACCESS = base.Columns["WFAC_FIELD_ACCESS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWFIELD_GROUP = new DataColumn("WFIELD_GROUP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_GROUP);
			columnWFAC_FIELD_ACCESS = new DataColumn("WFAC_FIELD_ACCESS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFAC_FIELD_ACCESS);
			base.Constraints.Add(new UniqueConstraint("GroupedFieldAccessPrimaryKey", new DataColumn[2] { columnWSEC_CAT_UID, columnWFIELD_GROUP }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnWFIELD_GROUP.AllowDBNull = false;
			columnWFIELD_GROUP.DefaultValue = 0;
			columnWFAC_FIELD_ACCESS.AllowDBNull = false;
			columnWFAC_FIELD_ACCESS.DefaultValue = 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessRow NewGroupedFieldAccessRow()
		{
			return (GroupedFieldAccessRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GroupedFieldAccessRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GroupedFieldAccessRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GroupedFieldAccessRowChanged != null)
			{
				this.GroupedFieldAccessRowChanged(this, new GroupedFieldAccessRowChangeEvent((GroupedFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GroupedFieldAccessRowChanging != null)
			{
				this.GroupedFieldAccessRowChanging(this, new GroupedFieldAccessRowChangeEvent((GroupedFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GroupedFieldAccessRowDeleted != null)
			{
				this.GroupedFieldAccessRowDeleted(this, new GroupedFieldAccessRowChangeEvent((GroupedFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GroupedFieldAccessRowDeleting != null)
			{
				this.GroupedFieldAccessRowDeleting(this, new GroupedFieldAccessRowChangeEvent((GroupedFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGroupedFieldAccessRow(GroupedFieldAccessRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityObjectFacDataSet securityObjectFacDataSet = new SecurityObjectFacDataSet();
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
			xmlSchemaAttribute.FixedValue = securityObjectFacDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GroupedFieldAccessDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityObjectFacDataSet.GetSchemaSerializable();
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
	public class LocalCustomFieldAccessDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWFIELD_UID;

		private DataColumn columnWFAC_FIELD_ACCESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFIELD_UIDColumn => columnWFIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFAC_FIELD_ACCESSColumn => columnWFAC_FIELD_ACCESS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldAccessRow this[int index] => (LocalCustomFieldAccessRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalCustomFieldAccessRowChangeEventHandler LocalCustomFieldAccessRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalCustomFieldAccessRowChangeEventHandler LocalCustomFieldAccessRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalCustomFieldAccessRowChangeEventHandler LocalCustomFieldAccessRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LocalCustomFieldAccessRowChangeEventHandler LocalCustomFieldAccessRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldAccessDataTable()
		{
			base.TableName = "LocalCustomFieldAccess";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LocalCustomFieldAccessDataTable(DataTable table)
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
		protected LocalCustomFieldAccessDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLocalCustomFieldAccessRow(LocalCustomFieldAccessRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldAccessRow AddLocalCustomFieldAccessRow(Guid WSEC_CAT_UID, Guid WFIELD_UID, int WFAC_FIELD_ACCESS)
		{
			LocalCustomFieldAccessRow localCustomFieldAccessRow = (LocalCustomFieldAccessRow)NewRow();
			object[] itemArray = new object[3] { WSEC_CAT_UID, WFIELD_UID, WFAC_FIELD_ACCESS };
			localCustomFieldAccessRow.ItemArray = itemArray;
			base.Rows.Add(localCustomFieldAccessRow);
			return localCustomFieldAccessRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldAccessRow FindByWSEC_CAT_UIDWFIELD_UID(Guid WSEC_CAT_UID, Guid WFIELD_UID)
		{
			return (LocalCustomFieldAccessRow)base.Rows.Find(new object[2] { WSEC_CAT_UID, WFIELD_UID });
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
			LocalCustomFieldAccessDataTable localCustomFieldAccessDataTable = (LocalCustomFieldAccessDataTable)base.Clone();
			localCustomFieldAccessDataTable.InitVars();
			return localCustomFieldAccessDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LocalCustomFieldAccessDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWFIELD_UID = base.Columns["WFIELD_UID"];
			columnWFAC_FIELD_ACCESS = base.Columns["WFAC_FIELD_ACCESS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWFIELD_UID = new DataColumn("WFIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWFIELD_UID);
			columnWFAC_FIELD_ACCESS = new DataColumn("WFAC_FIELD_ACCESS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFAC_FIELD_ACCESS);
			base.Constraints.Add(new UniqueConstraint("LocalCustomFieldAccessPrimaryKey", new DataColumn[2] { columnWSEC_CAT_UID, columnWFIELD_UID }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnWFIELD_UID.AllowDBNull = false;
			columnWFAC_FIELD_ACCESS.AllowDBNull = false;
			columnWFAC_FIELD_ACCESS.DefaultValue = 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldAccessRow NewLocalCustomFieldAccessRow()
		{
			return (LocalCustomFieldAccessRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LocalCustomFieldAccessRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LocalCustomFieldAccessRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LocalCustomFieldAccessRowChanged != null)
			{
				this.LocalCustomFieldAccessRowChanged(this, new LocalCustomFieldAccessRowChangeEvent((LocalCustomFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LocalCustomFieldAccessRowChanging != null)
			{
				this.LocalCustomFieldAccessRowChanging(this, new LocalCustomFieldAccessRowChangeEvent((LocalCustomFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LocalCustomFieldAccessRowDeleted != null)
			{
				this.LocalCustomFieldAccessRowDeleted(this, new LocalCustomFieldAccessRowChangeEvent((LocalCustomFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LocalCustomFieldAccessRowDeleting != null)
			{
				this.LocalCustomFieldAccessRowDeleting(this, new LocalCustomFieldAccessRowChangeEvent((LocalCustomFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLocalCustomFieldAccessRow(LocalCustomFieldAccessRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityObjectFacDataSet securityObjectFacDataSet = new SecurityObjectFacDataSet();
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
			xmlSchemaAttribute.FixedValue = securityObjectFacDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LocalCustomFieldAccessDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityObjectFacDataSet.GetSchemaSerializable();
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
	public class EnterpriseCustomFieldAccessDataTable : DataTable, IEnumerable
	{
		private DataColumn columnOBJECT_UID;

		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnWFAC_FIELD_ACCESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OBJECT_UIDColumn => columnOBJECT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WFAC_FIELD_ACCESSColumn => columnWFAC_FIELD_ACCESS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessRow this[int index] => (EnterpriseCustomFieldAccessRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldAccessRowChangeEventHandler EnterpriseCustomFieldAccessRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldAccessRowChangeEventHandler EnterpriseCustomFieldAccessRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldAccessRowChangeEventHandler EnterpriseCustomFieldAccessRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseCustomFieldAccessRowChangeEventHandler EnterpriseCustomFieldAccessRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessDataTable()
		{
			base.TableName = "EnterpriseCustomFieldAccess";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseCustomFieldAccessDataTable(DataTable table)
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
		protected EnterpriseCustomFieldAccessDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEnterpriseCustomFieldAccessRow(EnterpriseCustomFieldAccessRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessRow AddEnterpriseCustomFieldAccessRow(Guid OBJECT_UID, Guid WSEC_CAT_UID, Guid MD_PROP_UID, int WFAC_FIELD_ACCESS)
		{
			EnterpriseCustomFieldAccessRow enterpriseCustomFieldAccessRow = (EnterpriseCustomFieldAccessRow)NewRow();
			object[] itemArray = new object[4] { OBJECT_UID, WSEC_CAT_UID, MD_PROP_UID, WFAC_FIELD_ACCESS };
			enterpriseCustomFieldAccessRow.ItemArray = itemArray;
			base.Rows.Add(enterpriseCustomFieldAccessRow);
			return enterpriseCustomFieldAccessRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessRow FindByMD_PROP_UIDOBJECT_UID(Guid MD_PROP_UID, Guid OBJECT_UID)
		{
			return (EnterpriseCustomFieldAccessRow)base.Rows.Find(new object[2] { MD_PROP_UID, OBJECT_UID });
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
			EnterpriseCustomFieldAccessDataTable enterpriseCustomFieldAccessDataTable = (EnterpriseCustomFieldAccessDataTable)base.Clone();
			enterpriseCustomFieldAccessDataTable.InitVars();
			return enterpriseCustomFieldAccessDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EnterpriseCustomFieldAccessDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnOBJECT_UID = base.Columns["OBJECT_UID"];
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnWFAC_FIELD_ACCESS = base.Columns["WFAC_FIELD_ACCESS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnOBJECT_UID = new DataColumn("OBJECT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnOBJECT_UID);
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnWFAC_FIELD_ACCESS = new DataColumn("WFAC_FIELD_ACCESS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWFAC_FIELD_ACCESS);
			base.Constraints.Add(new UniqueConstraint("EnterpriseCustomFieldAccessPrimaryKey", new DataColumn[2] { columnMD_PROP_UID, columnOBJECT_UID }, isPrimaryKey: true));
			columnOBJECT_UID.AllowDBNull = false;
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnWFAC_FIELD_ACCESS.AllowDBNull = false;
			columnWFAC_FIELD_ACCESS.DefaultValue = 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessRow NewEnterpriseCustomFieldAccessRow()
		{
			return (EnterpriseCustomFieldAccessRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EnterpriseCustomFieldAccessRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EnterpriseCustomFieldAccessRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EnterpriseCustomFieldAccessRowChanged != null)
			{
				this.EnterpriseCustomFieldAccessRowChanged(this, new EnterpriseCustomFieldAccessRowChangeEvent((EnterpriseCustomFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EnterpriseCustomFieldAccessRowChanging != null)
			{
				this.EnterpriseCustomFieldAccessRowChanging(this, new EnterpriseCustomFieldAccessRowChangeEvent((EnterpriseCustomFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EnterpriseCustomFieldAccessRowDeleted != null)
			{
				this.EnterpriseCustomFieldAccessRowDeleted(this, new EnterpriseCustomFieldAccessRowChangeEvent((EnterpriseCustomFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EnterpriseCustomFieldAccessRowDeleting != null)
			{
				this.EnterpriseCustomFieldAccessRowDeleting(this, new EnterpriseCustomFieldAccessRowChangeEvent((EnterpriseCustomFieldAccessRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEnterpriseCustomFieldAccessRow(EnterpriseCustomFieldAccessRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityObjectFacDataSet securityObjectFacDataSet = new SecurityObjectFacDataSet();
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
			xmlSchemaAttribute.FixedValue = securityObjectFacDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EnterpriseCustomFieldAccessDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityObjectFacDataSet.GetSchemaSerializable();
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

	public class GroupedFieldAccessRow : DataRow
	{
		private GroupedFieldAccessDataTable tableGroupedFieldAccess;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableGroupedFieldAccess.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableGroupedFieldAccess.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFIELD_GROUP
		{
			get
			{
				return (int)base[tableGroupedFieldAccess.WFIELD_GROUPColumn];
			}
			set
			{
				base[tableGroupedFieldAccess.WFIELD_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFAC_FIELD_ACCESS
		{
			get
			{
				return (int)base[tableGroupedFieldAccess.WFAC_FIELD_ACCESSColumn];
			}
			set
			{
				base[tableGroupedFieldAccess.WFAC_FIELD_ACCESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupedFieldAccessRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGroupedFieldAccess = (GroupedFieldAccessDataTable)base.Table;
		}
	}

	public class LocalCustomFieldAccessRow : DataRow
	{
		private LocalCustomFieldAccessDataTable tableLocalCustomFieldAccess;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableLocalCustomFieldAccess.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableLocalCustomFieldAccess.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WFIELD_UID
		{
			get
			{
				return (Guid)base[tableLocalCustomFieldAccess.WFIELD_UIDColumn];
			}
			set
			{
				base[tableLocalCustomFieldAccess.WFIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFAC_FIELD_ACCESS
		{
			get
			{
				return (int)base[tableLocalCustomFieldAccess.WFAC_FIELD_ACCESSColumn];
			}
			set
			{
				base[tableLocalCustomFieldAccess.WFAC_FIELD_ACCESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LocalCustomFieldAccessRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLocalCustomFieldAccess = (LocalCustomFieldAccessDataTable)base.Table;
		}
	}

	public class EnterpriseCustomFieldAccessRow : DataRow
	{
		private EnterpriseCustomFieldAccessDataTable tableEnterpriseCustomFieldAccess;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid OBJECT_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseCustomFieldAccess.OBJECT_UIDColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldAccess.OBJECT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseCustomFieldAccess.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldAccess.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseCustomFieldAccess.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldAccess.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WFAC_FIELD_ACCESS
		{
			get
			{
				return (int)base[tableEnterpriseCustomFieldAccess.WFAC_FIELD_ACCESSColumn];
			}
			set
			{
				base[tableEnterpriseCustomFieldAccess.WFAC_FIELD_ACCESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseCustomFieldAccessRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEnterpriseCustomFieldAccess = (EnterpriseCustomFieldAccessDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class GroupedFieldAccessRowChangeEvent : EventArgs
	{
		private GroupedFieldAccessRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupedFieldAccessRowChangeEvent(GroupedFieldAccessRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LocalCustomFieldAccessRowChangeEvent : EventArgs
	{
		private LocalCustomFieldAccessRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldAccessRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LocalCustomFieldAccessRowChangeEvent(LocalCustomFieldAccessRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EnterpriseCustomFieldAccessRowChangeEvent : EventArgs
	{
		private EnterpriseCustomFieldAccessRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseCustomFieldAccessRowChangeEvent(EnterpriseCustomFieldAccessRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private GroupedFieldAccessDataTable tableGroupedFieldAccess;

	private LocalCustomFieldAccessDataTable tableLocalCustomFieldAccess;

	private EnterpriseCustomFieldAccessDataTable tableEnterpriseCustomFieldAccess;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GroupedFieldAccessDataTable GroupedFieldAccess => tableGroupedFieldAccess;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LocalCustomFieldAccessDataTable LocalCustomFieldAccess => tableLocalCustomFieldAccess;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EnterpriseCustomFieldAccessDataTable EnterpriseCustomFieldAccess => tableEnterpriseCustomFieldAccess;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LocalCustomFieldAccess, "WFAC_FIELD_ACCESS", "WSEC_CAT_UID", "WFIELD_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EnterpriseCustomFieldAccess, "MD_PROP_UID", "WFAC_FIELD_ACCESS", "WSEC_CAT_UID", "OBJECT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GroupedFieldAccess, "WFAC_FIELD_ACCESS", "WSEC_CAT_UID", "WFIELD_GROUP");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityObjectFacDataSet()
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
	protected SecurityObjectFacDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["GroupedFieldAccess"] != null)
			{
				base.Tables.Add(new GroupedFieldAccessDataTable(dataSet.Tables["GroupedFieldAccess"]));
			}
			if (dataSet.Tables["LocalCustomFieldAccess"] != null)
			{
				base.Tables.Add(new LocalCustomFieldAccessDataTable(dataSet.Tables["LocalCustomFieldAccess"]));
			}
			if (dataSet.Tables["EnterpriseCustomFieldAccess"] != null)
			{
				base.Tables.Add(new EnterpriseCustomFieldAccessDataTable(dataSet.Tables["EnterpriseCustomFieldAccess"]));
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
		SecurityObjectFacDataSet securityObjectFacDataSet = (SecurityObjectFacDataSet)base.Clone();
		securityObjectFacDataSet.InitVars();
		securityObjectFacDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return securityObjectFacDataSet;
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
			if (dataSet.Tables["GroupedFieldAccess"] != null)
			{
				base.Tables.Add(new GroupedFieldAccessDataTable(dataSet.Tables["GroupedFieldAccess"]));
			}
			if (dataSet.Tables["LocalCustomFieldAccess"] != null)
			{
				base.Tables.Add(new LocalCustomFieldAccessDataTable(dataSet.Tables["LocalCustomFieldAccess"]));
			}
			if (dataSet.Tables["EnterpriseCustomFieldAccess"] != null)
			{
				base.Tables.Add(new EnterpriseCustomFieldAccessDataTable(dataSet.Tables["EnterpriseCustomFieldAccess"]));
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
		tableGroupedFieldAccess = (GroupedFieldAccessDataTable)base.Tables["GroupedFieldAccess"];
		if (initTable && tableGroupedFieldAccess != null)
		{
			tableGroupedFieldAccess.InitVars();
		}
		tableLocalCustomFieldAccess = (LocalCustomFieldAccessDataTable)base.Tables["LocalCustomFieldAccess"];
		if (initTable && tableLocalCustomFieldAccess != null)
		{
			tableLocalCustomFieldAccess.InitVars();
		}
		tableEnterpriseCustomFieldAccess = (EnterpriseCustomFieldAccessDataTable)base.Tables["EnterpriseCustomFieldAccess"];
		if (initTable && tableEnterpriseCustomFieldAccess != null)
		{
			tableEnterpriseCustomFieldAccess.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "SecurityObjectFacDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/SecurityCategoriesFacDataSet/";
		base.EnforceConstraints = false;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableGroupedFieldAccess = new GroupedFieldAccessDataTable();
		base.Tables.Add(tableGroupedFieldAccess);
		tableLocalCustomFieldAccess = new LocalCustomFieldAccessDataTable();
		base.Tables.Add(tableLocalCustomFieldAccess);
		tableEnterpriseCustomFieldAccess = new EnterpriseCustomFieldAccessDataTable();
		base.Tables.Add(tableEnterpriseCustomFieldAccess);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeGroupedFieldAccess()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLocalCustomFieldAccess()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEnterpriseCustomFieldAccess()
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
		SecurityObjectFacDataSet securityObjectFacDataSet = new SecurityObjectFacDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = securityObjectFacDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = securityObjectFacDataSet.GetSchemaSerializable();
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
