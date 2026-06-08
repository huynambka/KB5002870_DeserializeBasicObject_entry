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
[XmlRoot("SecurityTemplatesDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class SecurityTemplatesDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SecurityTemplatesRowChangeEventHandler(object sender, SecurityTemplatesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CategoryPermissionsRowChangeEventHandler(object sender, CategoryPermissionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GlobalPermissionsRowChangeEventHandler(object sender, GlobalPermissionsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SecurityTemplatesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_TMPL_UID;

		private DataColumn columnWSEC_TMPL_NAME;

		private DataColumn columnWSEC_TMPL_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_TMPL_UIDColumn => columnWSEC_TMPL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_TMPL_NAMEColumn => columnWSEC_TMPL_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_TMPL_DESCColumn => columnWSEC_TMPL_DESC;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityTemplatesRow this[int index] => (SecurityTemplatesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityTemplatesRowChangeEventHandler SecurityTemplatesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityTemplatesRowChangeEventHandler SecurityTemplatesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityTemplatesRowChangeEventHandler SecurityTemplatesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityTemplatesRowChangeEventHandler SecurityTemplatesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityTemplatesDataTable()
		{
			base.TableName = "SecurityTemplates";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityTemplatesDataTable(DataTable table)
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
		protected SecurityTemplatesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSecurityTemplatesRow(SecurityTemplatesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityTemplatesRow AddSecurityTemplatesRow(Guid WSEC_TMPL_UID, string WSEC_TMPL_NAME, string WSEC_TMPL_DESC)
		{
			SecurityTemplatesRow securityTemplatesRow = (SecurityTemplatesRow)NewRow();
			object[] itemArray = new object[3] { WSEC_TMPL_UID, WSEC_TMPL_NAME, WSEC_TMPL_DESC };
			securityTemplatesRow.ItemArray = itemArray;
			base.Rows.Add(securityTemplatesRow);
			return securityTemplatesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityTemplatesRow FindByWSEC_TMPL_UID(Guid WSEC_TMPL_UID)
		{
			return (SecurityTemplatesRow)base.Rows.Find(new object[1] { WSEC_TMPL_UID });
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
			SecurityTemplatesDataTable securityTemplatesDataTable = (SecurityTemplatesDataTable)base.Clone();
			securityTemplatesDataTable.InitVars();
			return securityTemplatesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SecurityTemplatesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_TMPL_UID = base.Columns["WSEC_TMPL_UID"];
			columnWSEC_TMPL_NAME = base.Columns["WSEC_TMPL_NAME"];
			columnWSEC_TMPL_DESC = base.Columns["WSEC_TMPL_DESC"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_TMPL_UID = new DataColumn("WSEC_TMPL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_TMPL_UID);
			columnWSEC_TMPL_NAME = new DataColumn("WSEC_TMPL_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSEC_TMPL_NAME);
			columnWSEC_TMPL_DESC = new DataColumn("WSEC_TMPL_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSEC_TMPL_DESC);
			base.Constraints.Add(new UniqueConstraint("SecurityTemplatesPrimaryKey", new DataColumn[1] { columnWSEC_TMPL_UID }, isPrimaryKey: true));
			columnWSEC_TMPL_UID.AllowDBNull = false;
			columnWSEC_TMPL_UID.Unique = true;
			columnWSEC_TMPL_NAME.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityTemplatesRow NewSecurityTemplatesRow()
		{
			return (SecurityTemplatesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SecurityTemplatesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SecurityTemplatesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SecurityTemplatesRowChanged != null)
			{
				this.SecurityTemplatesRowChanged(this, new SecurityTemplatesRowChangeEvent((SecurityTemplatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SecurityTemplatesRowChanging != null)
			{
				this.SecurityTemplatesRowChanging(this, new SecurityTemplatesRowChangeEvent((SecurityTemplatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SecurityTemplatesRowDeleted != null)
			{
				this.SecurityTemplatesRowDeleted(this, new SecurityTemplatesRowChangeEvent((SecurityTemplatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SecurityTemplatesRowDeleting != null)
			{
				this.SecurityTemplatesRowDeleting(this, new SecurityTemplatesRowChangeEvent((SecurityTemplatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSecurityTemplatesRow(SecurityTemplatesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityTemplatesDataSet securityTemplatesDataSet = new SecurityTemplatesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityTemplatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SecurityTemplatesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityTemplatesDataSet.GetSchemaSerializable();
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
	public class CategoryPermissionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_TMPL_UID;

		private DataColumn columnWSEC_FEA_ACT_UID;

		private DataColumn columnWSEC_ALLOW;

		private DataColumn columnWSEC_DENY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_TMPL_UIDColumn => columnWSEC_TMPL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_FEA_ACT_UIDColumn => columnWSEC_FEA_ACT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_ALLOWColumn => columnWSEC_ALLOW;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_DENYColumn => columnWSEC_DENY;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsRow this[int index] => (CategoryPermissionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CategoryPermissionsRowChangeEventHandler CategoryPermissionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CategoryPermissionsRowChangeEventHandler CategoryPermissionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CategoryPermissionsRowChangeEventHandler CategoryPermissionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CategoryPermissionsRowChangeEventHandler CategoryPermissionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsDataTable()
		{
			base.TableName = "CategoryPermissions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CategoryPermissionsDataTable(DataTable table)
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
		protected CategoryPermissionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCategoryPermissionsRow(CategoryPermissionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsRow AddCategoryPermissionsRow(Guid WSEC_TMPL_UID, Guid WSEC_FEA_ACT_UID, bool WSEC_ALLOW, bool WSEC_DENY)
		{
			CategoryPermissionsRow categoryPermissionsRow = (CategoryPermissionsRow)NewRow();
			object[] itemArray = new object[4] { WSEC_TMPL_UID, WSEC_FEA_ACT_UID, WSEC_ALLOW, WSEC_DENY };
			categoryPermissionsRow.ItemArray = itemArray;
			base.Rows.Add(categoryPermissionsRow);
			return categoryPermissionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsRow FindByWSEC_FEA_ACT_UIDWSEC_TMPL_UID(Guid WSEC_FEA_ACT_UID, Guid WSEC_TMPL_UID)
		{
			return (CategoryPermissionsRow)base.Rows.Find(new object[2] { WSEC_FEA_ACT_UID, WSEC_TMPL_UID });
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
			CategoryPermissionsDataTable categoryPermissionsDataTable = (CategoryPermissionsDataTable)base.Clone();
			categoryPermissionsDataTable.InitVars();
			return categoryPermissionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CategoryPermissionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_TMPL_UID = base.Columns["WSEC_TMPL_UID"];
			columnWSEC_FEA_ACT_UID = base.Columns["WSEC_FEA_ACT_UID"];
			columnWSEC_ALLOW = base.Columns["WSEC_ALLOW"];
			columnWSEC_DENY = base.Columns["WSEC_DENY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_TMPL_UID = new DataColumn("WSEC_TMPL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_TMPL_UID);
			columnWSEC_FEA_ACT_UID = new DataColumn("WSEC_FEA_ACT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_FEA_ACT_UID);
			columnWSEC_ALLOW = new DataColumn("WSEC_ALLOW", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_ALLOW);
			columnWSEC_DENY = new DataColumn("WSEC_DENY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_DENY);
			base.Constraints.Add(new UniqueConstraint("CategoryPermissionsPrimaryKey", new DataColumn[2] { columnWSEC_FEA_ACT_UID, columnWSEC_TMPL_UID }, isPrimaryKey: true));
			columnWSEC_TMPL_UID.AllowDBNull = false;
			columnWSEC_FEA_ACT_UID.AllowDBNull = false;
			columnWSEC_ALLOW.AllowDBNull = false;
			columnWSEC_ALLOW.DefaultValue = false;
			columnWSEC_DENY.AllowDBNull = false;
			columnWSEC_DENY.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsRow NewCategoryPermissionsRow()
		{
			return (CategoryPermissionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CategoryPermissionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CategoryPermissionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CategoryPermissionsRowChanged != null)
			{
				this.CategoryPermissionsRowChanged(this, new CategoryPermissionsRowChangeEvent((CategoryPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CategoryPermissionsRowChanging != null)
			{
				this.CategoryPermissionsRowChanging(this, new CategoryPermissionsRowChangeEvent((CategoryPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CategoryPermissionsRowDeleted != null)
			{
				this.CategoryPermissionsRowDeleted(this, new CategoryPermissionsRowChangeEvent((CategoryPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CategoryPermissionsRowDeleting != null)
			{
				this.CategoryPermissionsRowDeleting(this, new CategoryPermissionsRowChangeEvent((CategoryPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCategoryPermissionsRow(CategoryPermissionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityTemplatesDataSet securityTemplatesDataSet = new SecurityTemplatesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityTemplatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CategoryPermissionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityTemplatesDataSet.GetSchemaSerializable();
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
	public class GlobalPermissionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_TMPL_UID;

		private DataColumn columnWSEC_FEA_ACT_UID;

		private DataColumn columnWSEC_ALLOW;

		private DataColumn columnWSEC_DENY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_TMPL_UIDColumn => columnWSEC_TMPL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_FEA_ACT_UIDColumn => columnWSEC_FEA_ACT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_ALLOWColumn => columnWSEC_ALLOW;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_DENYColumn => columnWSEC_DENY;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsRow this[int index] => (GlobalPermissionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GlobalPermissionsRowChangeEventHandler GlobalPermissionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GlobalPermissionsRowChangeEventHandler GlobalPermissionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GlobalPermissionsRowChangeEventHandler GlobalPermissionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GlobalPermissionsRowChangeEventHandler GlobalPermissionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsDataTable()
		{
			base.TableName = "GlobalPermissions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GlobalPermissionsDataTable(DataTable table)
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
		protected GlobalPermissionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGlobalPermissionsRow(GlobalPermissionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsRow AddGlobalPermissionsRow(Guid WSEC_TMPL_UID, Guid WSEC_FEA_ACT_UID, bool WSEC_ALLOW, bool WSEC_DENY)
		{
			GlobalPermissionsRow globalPermissionsRow = (GlobalPermissionsRow)NewRow();
			object[] itemArray = new object[4] { WSEC_TMPL_UID, WSEC_FEA_ACT_UID, WSEC_ALLOW, WSEC_DENY };
			globalPermissionsRow.ItemArray = itemArray;
			base.Rows.Add(globalPermissionsRow);
			return globalPermissionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsRow FindByWSEC_FEA_ACT_UIDWSEC_TMPL_UID(Guid WSEC_FEA_ACT_UID, Guid WSEC_TMPL_UID)
		{
			return (GlobalPermissionsRow)base.Rows.Find(new object[2] { WSEC_FEA_ACT_UID, WSEC_TMPL_UID });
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
			GlobalPermissionsDataTable globalPermissionsDataTable = (GlobalPermissionsDataTable)base.Clone();
			globalPermissionsDataTable.InitVars();
			return globalPermissionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GlobalPermissionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_TMPL_UID = base.Columns["WSEC_TMPL_UID"];
			columnWSEC_FEA_ACT_UID = base.Columns["WSEC_FEA_ACT_UID"];
			columnWSEC_ALLOW = base.Columns["WSEC_ALLOW"];
			columnWSEC_DENY = base.Columns["WSEC_DENY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_TMPL_UID = new DataColumn("WSEC_TMPL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_TMPL_UID);
			columnWSEC_FEA_ACT_UID = new DataColumn("WSEC_FEA_ACT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_FEA_ACT_UID);
			columnWSEC_ALLOW = new DataColumn("WSEC_ALLOW", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_ALLOW);
			columnWSEC_DENY = new DataColumn("WSEC_DENY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_DENY);
			base.Constraints.Add(new UniqueConstraint("GlobalPermissionsPrimaryKey", new DataColumn[2] { columnWSEC_FEA_ACT_UID, columnWSEC_TMPL_UID }, isPrimaryKey: true));
			columnWSEC_TMPL_UID.AllowDBNull = false;
			columnWSEC_FEA_ACT_UID.AllowDBNull = false;
			columnWSEC_ALLOW.AllowDBNull = false;
			columnWSEC_ALLOW.DefaultValue = false;
			columnWSEC_DENY.AllowDBNull = false;
			columnWSEC_DENY.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsRow NewGlobalPermissionsRow()
		{
			return (GlobalPermissionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GlobalPermissionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GlobalPermissionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GlobalPermissionsRowChanged != null)
			{
				this.GlobalPermissionsRowChanged(this, new GlobalPermissionsRowChangeEvent((GlobalPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GlobalPermissionsRowChanging != null)
			{
				this.GlobalPermissionsRowChanging(this, new GlobalPermissionsRowChangeEvent((GlobalPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GlobalPermissionsRowDeleted != null)
			{
				this.GlobalPermissionsRowDeleted(this, new GlobalPermissionsRowChangeEvent((GlobalPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GlobalPermissionsRowDeleting != null)
			{
				this.GlobalPermissionsRowDeleting(this, new GlobalPermissionsRowChangeEvent((GlobalPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGlobalPermissionsRow(GlobalPermissionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityTemplatesDataSet securityTemplatesDataSet = new SecurityTemplatesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityTemplatesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GlobalPermissionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityTemplatesDataSet.GetSchemaSerializable();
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

	public class SecurityTemplatesRow : DataRow
	{
		private SecurityTemplatesDataTable tableSecurityTemplates;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_TMPL_UID
		{
			get
			{
				return (Guid)base[tableSecurityTemplates.WSEC_TMPL_UIDColumn];
			}
			set
			{
				base[tableSecurityTemplates.WSEC_TMPL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSEC_TMPL_NAME
		{
			get
			{
				return (string)base[tableSecurityTemplates.WSEC_TMPL_NAMEColumn];
			}
			set
			{
				base[tableSecurityTemplates.WSEC_TMPL_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSEC_TMPL_DESC
		{
			get
			{
				try
				{
					return (string)base[tableSecurityTemplates.WSEC_TMPL_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSEC_TMPL_DESC' in table 'SecurityTemplates' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSecurityTemplates.WSEC_TMPL_DESCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityTemplatesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSecurityTemplates = (SecurityTemplatesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSEC_TMPL_DESCNull()
		{
			return IsNull(tableSecurityTemplates.WSEC_TMPL_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSEC_TMPL_DESCNull()
		{
			base[tableSecurityTemplates.WSEC_TMPL_DESCColumn] = Convert.DBNull;
		}
	}

	public class CategoryPermissionsRow : DataRow
	{
		private CategoryPermissionsDataTable tableCategoryPermissions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_TMPL_UID
		{
			get
			{
				return (Guid)base[tableCategoryPermissions.WSEC_TMPL_UIDColumn];
			}
			set
			{
				base[tableCategoryPermissions.WSEC_TMPL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_FEA_ACT_UID
		{
			get
			{
				return (Guid)base[tableCategoryPermissions.WSEC_FEA_ACT_UIDColumn];
			}
			set
			{
				base[tableCategoryPermissions.WSEC_FEA_ACT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WSEC_ALLOW
		{
			get
			{
				return (bool)base[tableCategoryPermissions.WSEC_ALLOWColumn];
			}
			set
			{
				base[tableCategoryPermissions.WSEC_ALLOWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WSEC_DENY
		{
			get
			{
				return (bool)base[tableCategoryPermissions.WSEC_DENYColumn];
			}
			set
			{
				base[tableCategoryPermissions.WSEC_DENYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CategoryPermissionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCategoryPermissions = (CategoryPermissionsDataTable)base.Table;
		}
	}

	public class GlobalPermissionsRow : DataRow
	{
		private GlobalPermissionsDataTable tableGlobalPermissions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_TMPL_UID
		{
			get
			{
				return (Guid)base[tableGlobalPermissions.WSEC_TMPL_UIDColumn];
			}
			set
			{
				base[tableGlobalPermissions.WSEC_TMPL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_FEA_ACT_UID
		{
			get
			{
				return (Guid)base[tableGlobalPermissions.WSEC_FEA_ACT_UIDColumn];
			}
			set
			{
				base[tableGlobalPermissions.WSEC_FEA_ACT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WSEC_ALLOW
		{
			get
			{
				return (bool)base[tableGlobalPermissions.WSEC_ALLOWColumn];
			}
			set
			{
				base[tableGlobalPermissions.WSEC_ALLOWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WSEC_DENY
		{
			get
			{
				return (bool)base[tableGlobalPermissions.WSEC_DENYColumn];
			}
			set
			{
				base[tableGlobalPermissions.WSEC_DENYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GlobalPermissionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGlobalPermissions = (GlobalPermissionsDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SecurityTemplatesRowChangeEvent : EventArgs
	{
		private SecurityTemplatesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityTemplatesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityTemplatesRowChangeEvent(SecurityTemplatesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CategoryPermissionsRowChangeEvent : EventArgs
	{
		private CategoryPermissionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsRowChangeEvent(CategoryPermissionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class GlobalPermissionsRowChangeEvent : EventArgs
	{
		private GlobalPermissionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsRowChangeEvent(GlobalPermissionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private SecurityTemplatesDataTable tableSecurityTemplates;

	private CategoryPermissionsDataTable tableCategoryPermissions;

	private GlobalPermissionsDataTable tableGlobalPermissions;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityTemplatesDataTable SecurityTemplates => tableSecurityTemplates;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CategoryPermissionsDataTable CategoryPermissions => tableCategoryPermissions;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GlobalPermissionsDataTable GlobalPermissions => tableGlobalPermissions;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SecurityTemplates, "WSEC_TMPL_NAME", "WSEC_TMPL_UID", "WSEC_TMPL_DESC");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GlobalPermissions, "WSEC_DENY", "WSEC_TMPL_UID", "WSEC_ALLOW", "WSEC_FEA_ACT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CategoryPermissions, "WSEC_DENY", "WSEC_TMPL_UID", "WSEC_ALLOW", "WSEC_FEA_ACT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityTemplatesDataSet()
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
	protected SecurityTemplatesDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["SecurityTemplates"] != null)
			{
				base.Tables.Add(new SecurityTemplatesDataTable(dataSet.Tables["SecurityTemplates"]));
			}
			if (dataSet.Tables["CategoryPermissions"] != null)
			{
				base.Tables.Add(new CategoryPermissionsDataTable(dataSet.Tables["CategoryPermissions"]));
			}
			if (dataSet.Tables["GlobalPermissions"] != null)
			{
				base.Tables.Add(new GlobalPermissionsDataTable(dataSet.Tables["GlobalPermissions"]));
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
		SecurityTemplatesDataSet securityTemplatesDataSet = (SecurityTemplatesDataSet)base.Clone();
		securityTemplatesDataSet.InitVars();
		securityTemplatesDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return securityTemplatesDataSet;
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
			if (dataSet.Tables["SecurityTemplates"] != null)
			{
				base.Tables.Add(new SecurityTemplatesDataTable(dataSet.Tables["SecurityTemplates"]));
			}
			if (dataSet.Tables["CategoryPermissions"] != null)
			{
				base.Tables.Add(new CategoryPermissionsDataTable(dataSet.Tables["CategoryPermissions"]));
			}
			if (dataSet.Tables["GlobalPermissions"] != null)
			{
				base.Tables.Add(new GlobalPermissionsDataTable(dataSet.Tables["GlobalPermissions"]));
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
		tableSecurityTemplates = (SecurityTemplatesDataTable)base.Tables["SecurityTemplates"];
		if (initTable && tableSecurityTemplates != null)
		{
			tableSecurityTemplates.InitVars();
		}
		tableCategoryPermissions = (CategoryPermissionsDataTable)base.Tables["CategoryPermissions"];
		if (initTable && tableCategoryPermissions != null)
		{
			tableCategoryPermissions.InitVars();
		}
		tableGlobalPermissions = (GlobalPermissionsDataTable)base.Tables["GlobalPermissions"];
		if (initTable && tableGlobalPermissions != null)
		{
			tableGlobalPermissions.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "SecurityTemplatesDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/SecurityTemplatesDataSet/";
		base.EnforceConstraints = false;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSecurityTemplates = new SecurityTemplatesDataTable();
		base.Tables.Add(tableSecurityTemplates);
		tableCategoryPermissions = new CategoryPermissionsDataTable();
		base.Tables.Add(tableCategoryPermissions);
		tableGlobalPermissions = new GlobalPermissionsDataTable();
		base.Tables.Add(tableGlobalPermissions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSecurityTemplates()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCategoryPermissions()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeGlobalPermissions()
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
		SecurityTemplatesDataSet securityTemplatesDataSet = new SecurityTemplatesDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = securityTemplatesDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = securityTemplatesDataSet.GetSchemaSerializable();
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
