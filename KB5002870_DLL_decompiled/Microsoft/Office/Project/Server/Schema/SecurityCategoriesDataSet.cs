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
[XmlRoot("SecurityCategoriesDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class SecurityCategoriesDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SecurityCategoriesRowChangeEventHandler(object sender, SecurityCategoriesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void UserRelationsRowChangeEventHandler(object sender, UserRelationsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GroupRelationsRowChangeEventHandler(object sender, GroupRelationsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void UserPermissionsRowChangeEventHandler(object sender, UserPermissionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GroupPermissionsRowChangeEventHandler(object sender, GroupPermissionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SecurityCategoryObjectsRowChangeEventHandler(object sender, SecurityCategoryObjectsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SecurityCategoryRulesRowChangeEventHandler(object sender, SecurityCategoryRulesRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SecurityCategoriesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWSEC_CAT_NAME;

		private DataColumn columnWSEC_CAT_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_NAMEColumn => columnWSEC_CAT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_DESCColumn => columnWSEC_CAT_DESC;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoriesRow this[int index] => (SecurityCategoriesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoriesRowChangeEventHandler SecurityCategoriesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoriesRowChangeEventHandler SecurityCategoriesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoriesRowChangeEventHandler SecurityCategoriesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoriesRowChangeEventHandler SecurityCategoriesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoriesDataTable()
		{
			base.TableName = "SecurityCategories";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityCategoriesDataTable(DataTable table)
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
		protected SecurityCategoriesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSecurityCategoriesRow(SecurityCategoriesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoriesRow AddSecurityCategoriesRow(Guid WSEC_CAT_UID, string WSEC_CAT_NAME, string WSEC_CAT_DESC)
		{
			SecurityCategoriesRow securityCategoriesRow = (SecurityCategoriesRow)NewRow();
			object[] itemArray = new object[3] { WSEC_CAT_UID, WSEC_CAT_NAME, WSEC_CAT_DESC };
			securityCategoriesRow.ItemArray = itemArray;
			base.Rows.Add(securityCategoriesRow);
			return securityCategoriesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoriesRow FindByWSEC_CAT_UID(Guid WSEC_CAT_UID)
		{
			return (SecurityCategoriesRow)base.Rows.Find(new object[1] { WSEC_CAT_UID });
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
			SecurityCategoriesDataTable securityCategoriesDataTable = (SecurityCategoriesDataTable)base.Clone();
			securityCategoriesDataTable.InitVars();
			return securityCategoriesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SecurityCategoriesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWSEC_CAT_NAME = base.Columns["WSEC_CAT_NAME"];
			columnWSEC_CAT_DESC = base.Columns["WSEC_CAT_DESC"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWSEC_CAT_NAME = new DataColumn("WSEC_CAT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_NAME);
			columnWSEC_CAT_DESC = new DataColumn("WSEC_CAT_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_DESC);
			base.Constraints.Add(new UniqueConstraint("SecurityCategoriesPrimaryKey", new DataColumn[1] { columnWSEC_CAT_UID }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnWSEC_CAT_UID.Unique = true;
			columnWSEC_CAT_NAME.AllowDBNull = false;
			columnWSEC_CAT_NAME.DefaultValue = "";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoriesRow NewSecurityCategoriesRow()
		{
			return (SecurityCategoriesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SecurityCategoriesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SecurityCategoriesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SecurityCategoriesRowChanged != null)
			{
				this.SecurityCategoriesRowChanged(this, new SecurityCategoriesRowChangeEvent((SecurityCategoriesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SecurityCategoriesRowChanging != null)
			{
				this.SecurityCategoriesRowChanging(this, new SecurityCategoriesRowChangeEvent((SecurityCategoriesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SecurityCategoriesRowDeleted != null)
			{
				this.SecurityCategoriesRowDeleted(this, new SecurityCategoriesRowChangeEvent((SecurityCategoriesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SecurityCategoriesRowDeleting != null)
			{
				this.SecurityCategoriesRowDeleting(this, new SecurityCategoriesRowChangeEvent((SecurityCategoriesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSecurityCategoriesRow(SecurityCategoriesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityCategoriesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SecurityCategoriesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityCategoriesDataSet.GetSchemaSerializable();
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
	public class UserRelationsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserRelationsRow this[int index] => (UserRelationsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UserRelationsRowChangeEventHandler UserRelationsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UserRelationsRowChangeEventHandler UserRelationsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UserRelationsRowChangeEventHandler UserRelationsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UserRelationsRowChangeEventHandler UserRelationsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserRelationsDataTable()
		{
			base.TableName = "UserRelations";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal UserRelationsDataTable(DataTable table)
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
		protected UserRelationsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddUserRelationsRow(UserRelationsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserRelationsRow AddUserRelationsRow(Guid WSEC_CAT_UID, Guid RES_UID)
		{
			UserRelationsRow userRelationsRow = (UserRelationsRow)NewRow();
			object[] itemArray = new object[2] { WSEC_CAT_UID, RES_UID };
			userRelationsRow.ItemArray = itemArray;
			base.Rows.Add(userRelationsRow);
			return userRelationsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserRelationsRow FindByWSEC_CAT_UIDRES_UID(Guid WSEC_CAT_UID, Guid RES_UID)
		{
			return (UserRelationsRow)base.Rows.Find(new object[2] { WSEC_CAT_UID, RES_UID });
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
			UserRelationsDataTable userRelationsDataTable = (UserRelationsDataTable)base.Clone();
			userRelationsDataTable.InitVars();
			return userRelationsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new UserRelationsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnRES_UID = base.Columns["RES_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			base.Constraints.Add(new UniqueConstraint("UserRelationsPrimaryKey", new DataColumn[2] { columnWSEC_CAT_UID, columnRES_UID }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserRelationsRow NewUserRelationsRow()
		{
			return (UserRelationsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new UserRelationsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(UserRelationsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.UserRelationsRowChanged != null)
			{
				this.UserRelationsRowChanged(this, new UserRelationsRowChangeEvent((UserRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.UserRelationsRowChanging != null)
			{
				this.UserRelationsRowChanging(this, new UserRelationsRowChangeEvent((UserRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.UserRelationsRowDeleted != null)
			{
				this.UserRelationsRowDeleted(this, new UserRelationsRowChangeEvent((UserRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.UserRelationsRowDeleting != null)
			{
				this.UserRelationsRowDeleting(this, new UserRelationsRowChangeEvent((UserRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveUserRelationsRow(UserRelationsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityCategoriesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "UserRelationsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityCategoriesDataSet.GetSchemaSerializable();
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
	public class GroupRelationsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWSEC_GRP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_UIDColumn => columnWSEC_GRP_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupRelationsRow this[int index] => (GroupRelationsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupRelationsRowChangeEventHandler GroupRelationsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupRelationsRowChangeEventHandler GroupRelationsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupRelationsRowChangeEventHandler GroupRelationsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupRelationsRowChangeEventHandler GroupRelationsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupRelationsDataTable()
		{
			base.TableName = "GroupRelations";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupRelationsDataTable(DataTable table)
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
		protected GroupRelationsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGroupRelationsRow(GroupRelationsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupRelationsRow AddGroupRelationsRow(Guid WSEC_CAT_UID, Guid WSEC_GRP_UID)
		{
			GroupRelationsRow groupRelationsRow = (GroupRelationsRow)NewRow();
			object[] itemArray = new object[2] { WSEC_CAT_UID, WSEC_GRP_UID };
			groupRelationsRow.ItemArray = itemArray;
			base.Rows.Add(groupRelationsRow);
			return groupRelationsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupRelationsRow FindByWSEC_CAT_UIDWSEC_GRP_UID(Guid WSEC_CAT_UID, Guid WSEC_GRP_UID)
		{
			return (GroupRelationsRow)base.Rows.Find(new object[2] { WSEC_CAT_UID, WSEC_GRP_UID });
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
			GroupRelationsDataTable groupRelationsDataTable = (GroupRelationsDataTable)base.Clone();
			groupRelationsDataTable.InitVars();
			return groupRelationsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GroupRelationsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWSEC_GRP_UID = base.Columns["WSEC_GRP_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWSEC_GRP_UID = new DataColumn("WSEC_GRP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_UID);
			base.Constraints.Add(new UniqueConstraint("GroupRelationsPrimaryKey", new DataColumn[2] { columnWSEC_CAT_UID, columnWSEC_GRP_UID }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnWSEC_GRP_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupRelationsRow NewGroupRelationsRow()
		{
			return (GroupRelationsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GroupRelationsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GroupRelationsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GroupRelationsRowChanged != null)
			{
				this.GroupRelationsRowChanged(this, new GroupRelationsRowChangeEvent((GroupRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GroupRelationsRowChanging != null)
			{
				this.GroupRelationsRowChanging(this, new GroupRelationsRowChangeEvent((GroupRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GroupRelationsRowDeleted != null)
			{
				this.GroupRelationsRowDeleted(this, new GroupRelationsRowChangeEvent((GroupRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GroupRelationsRowDeleting != null)
			{
				this.GroupRelationsRowDeleting(this, new GroupRelationsRowChangeEvent((GroupRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGroupRelationsRow(GroupRelationsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityCategoriesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GroupRelationsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityCategoriesDataSet.GetSchemaSerializable();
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
	public class UserPermissionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnWSEC_FEA_ACT_UID;

		private DataColumn columnWSEC_ALLOW;

		private DataColumn columnWSEC_DENY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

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
		public UserPermissionsRow this[int index] => (UserPermissionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UserPermissionsRowChangeEventHandler UserPermissionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UserPermissionsRowChangeEventHandler UserPermissionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UserPermissionsRowChangeEventHandler UserPermissionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UserPermissionsRowChangeEventHandler UserPermissionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserPermissionsDataTable()
		{
			base.TableName = "UserPermissions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal UserPermissionsDataTable(DataTable table)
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
		protected UserPermissionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddUserPermissionsRow(UserPermissionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserPermissionsRow AddUserPermissionsRow(Guid WSEC_CAT_UID, Guid RES_UID, Guid WSEC_FEA_ACT_UID, bool WSEC_ALLOW, bool WSEC_DENY)
		{
			UserPermissionsRow userPermissionsRow = (UserPermissionsRow)NewRow();
			object[] itemArray = new object[5] { WSEC_CAT_UID, RES_UID, WSEC_FEA_ACT_UID, WSEC_ALLOW, WSEC_DENY };
			userPermissionsRow.ItemArray = itemArray;
			base.Rows.Add(userPermissionsRow);
			return userPermissionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserPermissionsRow FindByWSEC_CAT_UIDRES_UIDWSEC_FEA_ACT_UID(Guid WSEC_CAT_UID, Guid RES_UID, Guid WSEC_FEA_ACT_UID)
		{
			return (UserPermissionsRow)base.Rows.Find(new object[3] { WSEC_CAT_UID, RES_UID, WSEC_FEA_ACT_UID });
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
			UserPermissionsDataTable userPermissionsDataTable = (UserPermissionsDataTable)base.Clone();
			userPermissionsDataTable.InitVars();
			return userPermissionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new UserPermissionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnWSEC_FEA_ACT_UID = base.Columns["WSEC_FEA_ACT_UID"];
			columnWSEC_ALLOW = base.Columns["WSEC_ALLOW"];
			columnWSEC_DENY = base.Columns["WSEC_DENY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnWSEC_FEA_ACT_UID = new DataColumn("WSEC_FEA_ACT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_FEA_ACT_UID);
			columnWSEC_ALLOW = new DataColumn("WSEC_ALLOW", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_ALLOW);
			columnWSEC_DENY = new DataColumn("WSEC_DENY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_DENY);
			base.Constraints.Add(new UniqueConstraint("UserPermissionsPrimaryKey", new DataColumn[3] { columnWSEC_CAT_UID, columnRES_UID, columnWSEC_FEA_ACT_UID }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnWSEC_FEA_ACT_UID.AllowDBNull = false;
			columnWSEC_ALLOW.AllowDBNull = false;
			columnWSEC_ALLOW.DefaultValue = false;
			columnWSEC_DENY.AllowDBNull = false;
			columnWSEC_DENY.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserPermissionsRow NewUserPermissionsRow()
		{
			return (UserPermissionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new UserPermissionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(UserPermissionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.UserPermissionsRowChanged != null)
			{
				this.UserPermissionsRowChanged(this, new UserPermissionsRowChangeEvent((UserPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.UserPermissionsRowChanging != null)
			{
				this.UserPermissionsRowChanging(this, new UserPermissionsRowChangeEvent((UserPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.UserPermissionsRowDeleted != null)
			{
				this.UserPermissionsRowDeleted(this, new UserPermissionsRowChangeEvent((UserPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.UserPermissionsRowDeleting != null)
			{
				this.UserPermissionsRowDeleting(this, new UserPermissionsRowChangeEvent((UserPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveUserPermissionsRow(UserPermissionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityCategoriesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "UserPermissionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityCategoriesDataSet.GetSchemaSerializable();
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
	public class GroupPermissionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWSEC_GRP_UID;

		private DataColumn columnWSEC_FEA_ACT_UID;

		private DataColumn columnWSEC_ALLOW;

		private DataColumn columnWSEC_DENY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_UIDColumn => columnWSEC_GRP_UID;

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
		public GroupPermissionsRow this[int index] => (GroupPermissionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupPermissionsRowChangeEventHandler GroupPermissionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupPermissionsRowChangeEventHandler GroupPermissionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupPermissionsRowChangeEventHandler GroupPermissionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupPermissionsRowChangeEventHandler GroupPermissionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupPermissionsDataTable()
		{
			base.TableName = "GroupPermissions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupPermissionsDataTable(DataTable table)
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
		protected GroupPermissionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGroupPermissionsRow(GroupPermissionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupPermissionsRow AddGroupPermissionsRow(Guid WSEC_CAT_UID, Guid WSEC_GRP_UID, Guid WSEC_FEA_ACT_UID, bool WSEC_ALLOW, bool WSEC_DENY)
		{
			GroupPermissionsRow groupPermissionsRow = (GroupPermissionsRow)NewRow();
			object[] itemArray = new object[5] { WSEC_CAT_UID, WSEC_GRP_UID, WSEC_FEA_ACT_UID, WSEC_ALLOW, WSEC_DENY };
			groupPermissionsRow.ItemArray = itemArray;
			base.Rows.Add(groupPermissionsRow);
			return groupPermissionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupPermissionsRow FindByWSEC_CAT_UIDWSEC_GRP_UIDWSEC_FEA_ACT_UID(Guid WSEC_CAT_UID, Guid WSEC_GRP_UID, Guid WSEC_FEA_ACT_UID)
		{
			return (GroupPermissionsRow)base.Rows.Find(new object[3] { WSEC_CAT_UID, WSEC_GRP_UID, WSEC_FEA_ACT_UID });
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
			GroupPermissionsDataTable groupPermissionsDataTable = (GroupPermissionsDataTable)base.Clone();
			groupPermissionsDataTable.InitVars();
			return groupPermissionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GroupPermissionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWSEC_GRP_UID = base.Columns["WSEC_GRP_UID"];
			columnWSEC_FEA_ACT_UID = base.Columns["WSEC_FEA_ACT_UID"];
			columnWSEC_ALLOW = base.Columns["WSEC_ALLOW"];
			columnWSEC_DENY = base.Columns["WSEC_DENY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWSEC_GRP_UID = new DataColumn("WSEC_GRP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_UID);
			columnWSEC_FEA_ACT_UID = new DataColumn("WSEC_FEA_ACT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_FEA_ACT_UID);
			columnWSEC_ALLOW = new DataColumn("WSEC_ALLOW", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_ALLOW);
			columnWSEC_DENY = new DataColumn("WSEC_DENY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_DENY);
			base.Constraints.Add(new UniqueConstraint("GroupPermissionsPrimaryKey", new DataColumn[3] { columnWSEC_CAT_UID, columnWSEC_GRP_UID, columnWSEC_FEA_ACT_UID }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnWSEC_GRP_UID.AllowDBNull = false;
			columnWSEC_FEA_ACT_UID.AllowDBNull = false;
			columnWSEC_ALLOW.AllowDBNull = false;
			columnWSEC_ALLOW.DefaultValue = false;
			columnWSEC_DENY.AllowDBNull = false;
			columnWSEC_DENY.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupPermissionsRow NewGroupPermissionsRow()
		{
			return (GroupPermissionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GroupPermissionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GroupPermissionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GroupPermissionsRowChanged != null)
			{
				this.GroupPermissionsRowChanged(this, new GroupPermissionsRowChangeEvent((GroupPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GroupPermissionsRowChanging != null)
			{
				this.GroupPermissionsRowChanging(this, new GroupPermissionsRowChangeEvent((GroupPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GroupPermissionsRowDeleted != null)
			{
				this.GroupPermissionsRowDeleted(this, new GroupPermissionsRowChangeEvent((GroupPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GroupPermissionsRowDeleting != null)
			{
				this.GroupPermissionsRowDeleting(this, new GroupPermissionsRowChangeEvent((GroupPermissionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGroupPermissionsRow(GroupPermissionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityCategoriesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GroupPermissionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityCategoriesDataSet.GetSchemaSerializable();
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
	public class SecurityCategoryObjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWSEC_OBJ_TYPE_UID;

		private DataColumn columnWSEC_OBJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_OBJ_TYPE_UIDColumn => columnWSEC_OBJ_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_OBJ_UIDColumn => columnWSEC_OBJ_UID;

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
		public SecurityCategoryObjectsRow AddSecurityCategoryObjectsRow(Guid WSEC_CAT_UID, Guid WSEC_OBJ_TYPE_UID, Guid WSEC_OBJ_UID)
		{
			SecurityCategoryObjectsRow securityCategoryObjectsRow = (SecurityCategoryObjectsRow)NewRow();
			object[] itemArray = new object[3] { WSEC_CAT_UID, WSEC_OBJ_TYPE_UID, WSEC_OBJ_UID };
			securityCategoryObjectsRow.ItemArray = itemArray;
			base.Rows.Add(securityCategoryObjectsRow);
			return securityCategoryObjectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryObjectsRow FindByWSEC_CAT_UIDWSEC_OBJ_UIDWSEC_OBJ_TYPE_UID(Guid WSEC_CAT_UID, Guid WSEC_OBJ_UID, Guid WSEC_OBJ_TYPE_UID)
		{
			return (SecurityCategoryObjectsRow)base.Rows.Find(new object[3] { WSEC_CAT_UID, WSEC_OBJ_UID, WSEC_OBJ_TYPE_UID });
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
			base.Constraints.Add(new UniqueConstraint("SecurityCategoryObjectsPrimaryKey", new DataColumn[3] { columnWSEC_CAT_UID, columnWSEC_OBJ_UID, columnWSEC_OBJ_TYPE_UID }, isPrimaryKey: true));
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
			SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityCategoriesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SecurityCategoryObjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityCategoriesDataSet.GetSchemaSerializable();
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
	public class SecurityCategoryRulesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWSEC_OBJ_TYPE_UID;

		private DataColumn columnWSEC_OBJ_RULE_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_OBJ_TYPE_UIDColumn => columnWSEC_OBJ_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_OBJ_RULE_TYPEColumn => columnWSEC_OBJ_RULE_TYPE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryRulesRow this[int index] => (SecurityCategoryRulesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoryRulesRowChangeEventHandler SecurityCategoryRulesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoryRulesRowChangeEventHandler SecurityCategoryRulesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoryRulesRowChangeEventHandler SecurityCategoryRulesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityCategoryRulesRowChangeEventHandler SecurityCategoryRulesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryRulesDataTable()
		{
			base.TableName = "SecurityCategoryRules";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityCategoryRulesDataTable(DataTable table)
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
		protected SecurityCategoryRulesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSecurityCategoryRulesRow(SecurityCategoryRulesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryRulesRow AddSecurityCategoryRulesRow(Guid WSEC_CAT_UID, Guid WSEC_OBJ_TYPE_UID, int WSEC_OBJ_RULE_TYPE)
		{
			SecurityCategoryRulesRow securityCategoryRulesRow = (SecurityCategoryRulesRow)NewRow();
			object[] itemArray = new object[3] { WSEC_CAT_UID, WSEC_OBJ_TYPE_UID, WSEC_OBJ_RULE_TYPE };
			securityCategoryRulesRow.ItemArray = itemArray;
			base.Rows.Add(securityCategoryRulesRow);
			return securityCategoryRulesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryRulesRow FindByWSEC_CAT_UIDWSEC_OBJ_TYPE_UIDWSEC_OBJ_RULE_TYPE(Guid WSEC_CAT_UID, Guid WSEC_OBJ_TYPE_UID, int WSEC_OBJ_RULE_TYPE)
		{
			return (SecurityCategoryRulesRow)base.Rows.Find(new object[3] { WSEC_CAT_UID, WSEC_OBJ_TYPE_UID, WSEC_OBJ_RULE_TYPE });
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
			SecurityCategoryRulesDataTable securityCategoryRulesDataTable = (SecurityCategoryRulesDataTable)base.Clone();
			securityCategoryRulesDataTable.InitVars();
			return securityCategoryRulesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SecurityCategoryRulesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWSEC_OBJ_TYPE_UID = base.Columns["WSEC_OBJ_TYPE_UID"];
			columnWSEC_OBJ_RULE_TYPE = base.Columns["WSEC_OBJ_RULE_TYPE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWSEC_OBJ_TYPE_UID = new DataColumn("WSEC_OBJ_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_OBJ_TYPE_UID);
			columnWSEC_OBJ_RULE_TYPE = new DataColumn("WSEC_OBJ_RULE_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWSEC_OBJ_RULE_TYPE);
			base.Constraints.Add(new UniqueConstraint("SecurityCategoryRulesPrimaryKey", new DataColumn[3] { columnWSEC_CAT_UID, columnWSEC_OBJ_TYPE_UID, columnWSEC_OBJ_RULE_TYPE }, isPrimaryKey: true));
			columnWSEC_CAT_UID.AllowDBNull = false;
			columnWSEC_OBJ_TYPE_UID.AllowDBNull = false;
			columnWSEC_OBJ_RULE_TYPE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryRulesRow NewSecurityCategoryRulesRow()
		{
			return (SecurityCategoryRulesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SecurityCategoryRulesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SecurityCategoryRulesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SecurityCategoryRulesRowChanged != null)
			{
				this.SecurityCategoryRulesRowChanged(this, new SecurityCategoryRulesRowChangeEvent((SecurityCategoryRulesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SecurityCategoryRulesRowChanging != null)
			{
				this.SecurityCategoryRulesRowChanging(this, new SecurityCategoryRulesRowChangeEvent((SecurityCategoryRulesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SecurityCategoryRulesRowDeleted != null)
			{
				this.SecurityCategoryRulesRowDeleted(this, new SecurityCategoryRulesRowChangeEvent((SecurityCategoryRulesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SecurityCategoryRulesRowDeleting != null)
			{
				this.SecurityCategoryRulesRowDeleting(this, new SecurityCategoryRulesRowChangeEvent((SecurityCategoryRulesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSecurityCategoryRulesRow(SecurityCategoryRulesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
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
			xmlSchemaAttribute.FixedValue = securityCategoriesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SecurityCategoryRulesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityCategoriesDataSet.GetSchemaSerializable();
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

	public class SecurityCategoriesRow : DataRow
	{
		private SecurityCategoriesDataTable tableSecurityCategories;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableSecurityCategories.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableSecurityCategories.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSEC_CAT_NAME
		{
			get
			{
				return (string)base[tableSecurityCategories.WSEC_CAT_NAMEColumn];
			}
			set
			{
				base[tableSecurityCategories.WSEC_CAT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSEC_CAT_DESC
		{
			get
			{
				try
				{
					return (string)base[tableSecurityCategories.WSEC_CAT_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSEC_CAT_DESC' in table 'SecurityCategories' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSecurityCategories.WSEC_CAT_DESCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityCategoriesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSecurityCategories = (SecurityCategoriesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSEC_CAT_DESCNull()
		{
			return IsNull(tableSecurityCategories.WSEC_CAT_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSEC_CAT_DESCNull()
		{
			base[tableSecurityCategories.WSEC_CAT_DESCColumn] = Convert.DBNull;
		}
	}

	public class UserRelationsRow : DataRow
	{
		private UserRelationsDataTable tableUserRelations;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableUserRelations.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableUserRelations.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableUserRelations.RES_UIDColumn];
			}
			set
			{
				base[tableUserRelations.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal UserRelationsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableUserRelations = (UserRelationsDataTable)base.Table;
		}
	}

	public class GroupRelationsRow : DataRow
	{
		private GroupRelationsDataTable tableGroupRelations;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableGroupRelations.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableGroupRelations.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_GRP_UID
		{
			get
			{
				return (Guid)base[tableGroupRelations.WSEC_GRP_UIDColumn];
			}
			set
			{
				base[tableGroupRelations.WSEC_GRP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupRelationsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGroupRelations = (GroupRelationsDataTable)base.Table;
		}
	}

	public class UserPermissionsRow : DataRow
	{
		private UserPermissionsDataTable tableUserPermissions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableUserPermissions.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableUserPermissions.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableUserPermissions.RES_UIDColumn];
			}
			set
			{
				base[tableUserPermissions.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_FEA_ACT_UID
		{
			get
			{
				return (Guid)base[tableUserPermissions.WSEC_FEA_ACT_UIDColumn];
			}
			set
			{
				base[tableUserPermissions.WSEC_FEA_ACT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WSEC_ALLOW
		{
			get
			{
				return (bool)base[tableUserPermissions.WSEC_ALLOWColumn];
			}
			set
			{
				base[tableUserPermissions.WSEC_ALLOWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WSEC_DENY
		{
			get
			{
				return (bool)base[tableUserPermissions.WSEC_DENYColumn];
			}
			set
			{
				base[tableUserPermissions.WSEC_DENYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal UserPermissionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableUserPermissions = (UserPermissionsDataTable)base.Table;
		}
	}

	public class GroupPermissionsRow : DataRow
	{
		private GroupPermissionsDataTable tableGroupPermissions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableGroupPermissions.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableGroupPermissions.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_GRP_UID
		{
			get
			{
				return (Guid)base[tableGroupPermissions.WSEC_GRP_UIDColumn];
			}
			set
			{
				base[tableGroupPermissions.WSEC_GRP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_FEA_ACT_UID
		{
			get
			{
				return (Guid)base[tableGroupPermissions.WSEC_FEA_ACT_UIDColumn];
			}
			set
			{
				base[tableGroupPermissions.WSEC_FEA_ACT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WSEC_ALLOW
		{
			get
			{
				return (bool)base[tableGroupPermissions.WSEC_ALLOWColumn];
			}
			set
			{
				base[tableGroupPermissions.WSEC_ALLOWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WSEC_DENY
		{
			get
			{
				return (bool)base[tableGroupPermissions.WSEC_DENYColumn];
			}
			set
			{
				base[tableGroupPermissions.WSEC_DENYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupPermissionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGroupPermissions = (GroupPermissionsDataTable)base.Table;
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
		internal SecurityCategoryObjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSecurityCategoryObjects = (SecurityCategoryObjectsDataTable)base.Table;
		}
	}

	public class SecurityCategoryRulesRow : DataRow
	{
		private SecurityCategoryRulesDataTable tableSecurityCategoryRules;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableSecurityCategoryRules.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableSecurityCategoryRules.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_OBJ_TYPE_UID
		{
			get
			{
				return (Guid)base[tableSecurityCategoryRules.WSEC_OBJ_TYPE_UIDColumn];
			}
			set
			{
				base[tableSecurityCategoryRules.WSEC_OBJ_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WSEC_OBJ_RULE_TYPE
		{
			get
			{
				return (int)base[tableSecurityCategoryRules.WSEC_OBJ_RULE_TYPEColumn];
			}
			set
			{
				base[tableSecurityCategoryRules.WSEC_OBJ_RULE_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityCategoryRulesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSecurityCategoryRules = (SecurityCategoryRulesDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SecurityCategoriesRowChangeEvent : EventArgs
	{
		private SecurityCategoriesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoriesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoriesRowChangeEvent(SecurityCategoriesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class UserRelationsRowChangeEvent : EventArgs
	{
		private UserRelationsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserRelationsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserRelationsRowChangeEvent(UserRelationsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class GroupRelationsRowChangeEvent : EventArgs
	{
		private GroupRelationsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupRelationsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupRelationsRowChangeEvent(GroupRelationsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class UserPermissionsRowChangeEvent : EventArgs
	{
		private UserPermissionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserPermissionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UserPermissionsRowChangeEvent(UserPermissionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class GroupPermissionsRowChangeEvent : EventArgs
	{
		private GroupPermissionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupPermissionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupPermissionsRowChangeEvent(GroupPermissionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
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
	public class SecurityCategoryRulesRowChangeEvent : EventArgs
	{
		private SecurityCategoryRulesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryRulesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityCategoryRulesRowChangeEvent(SecurityCategoryRulesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private SecurityCategoriesDataTable tableSecurityCategories;

	private UserRelationsDataTable tableUserRelations;

	private GroupRelationsDataTable tableGroupRelations;

	private UserPermissionsDataTable tableUserPermissions;

	private GroupPermissionsDataTable tableGroupPermissions;

	private SecurityCategoryObjectsDataTable tableSecurityCategoryObjects;

	private SecurityCategoryRulesDataTable tableSecurityCategoryRules;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityCategoriesDataTable SecurityCategories => tableSecurityCategories;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public UserRelationsDataTable UserRelations => tableUserRelations;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GroupRelationsDataTable GroupRelations => tableGroupRelations;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public UserPermissionsDataTable UserPermissions => tableUserPermissions;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GroupPermissionsDataTable GroupPermissions => tableGroupPermissions;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityCategoryObjectsDataTable SecurityCategoryObjects => tableSecurityCategoryObjects;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityCategoryRulesDataTable SecurityCategoryRules => tableSecurityCategoryRules;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GroupRelations, "WSEC_CAT_UID", "WSEC_GRP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SecurityCategoryRules, "WSEC_OBJ_RULE_TYPE", "WSEC_CAT_UID", "WSEC_OBJ_TYPE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GroupPermissions, "WSEC_DENY", "WSEC_CAT_UID", "WSEC_ALLOW", "WSEC_FEA_ACT_UID", "WSEC_GRP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SecurityCategoryObjects, "WSEC_OBJ_UID", "WSEC_CAT_UID", "WSEC_OBJ_TYPE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SecurityCategories, "WSEC_CAT_DESC", "WSEC_CAT_NAME", "WSEC_CAT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(UserRelations, "RES_UID", "WSEC_CAT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(UserPermissions, "WSEC_DENY", "RES_UID", "WSEC_CAT_UID", "WSEC_ALLOW", "WSEC_FEA_ACT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityCategoriesDataSet()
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
	protected SecurityCategoriesDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["SecurityCategories"] != null)
			{
				base.Tables.Add(new SecurityCategoriesDataTable(dataSet.Tables["SecurityCategories"]));
			}
			if (dataSet.Tables["UserRelations"] != null)
			{
				base.Tables.Add(new UserRelationsDataTable(dataSet.Tables["UserRelations"]));
			}
			if (dataSet.Tables["GroupRelations"] != null)
			{
				base.Tables.Add(new GroupRelationsDataTable(dataSet.Tables["GroupRelations"]));
			}
			if (dataSet.Tables["UserPermissions"] != null)
			{
				base.Tables.Add(new UserPermissionsDataTable(dataSet.Tables["UserPermissions"]));
			}
			if (dataSet.Tables["GroupPermissions"] != null)
			{
				base.Tables.Add(new GroupPermissionsDataTable(dataSet.Tables["GroupPermissions"]));
			}
			if (dataSet.Tables["SecurityCategoryObjects"] != null)
			{
				base.Tables.Add(new SecurityCategoryObjectsDataTable(dataSet.Tables["SecurityCategoryObjects"]));
			}
			if (dataSet.Tables["SecurityCategoryRules"] != null)
			{
				base.Tables.Add(new SecurityCategoryRulesDataTable(dataSet.Tables["SecurityCategoryRules"]));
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
		SecurityCategoriesDataSet securityCategoriesDataSet = (SecurityCategoriesDataSet)base.Clone();
		securityCategoriesDataSet.InitVars();
		securityCategoriesDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return securityCategoriesDataSet;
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
			if (dataSet.Tables["SecurityCategories"] != null)
			{
				base.Tables.Add(new SecurityCategoriesDataTable(dataSet.Tables["SecurityCategories"]));
			}
			if (dataSet.Tables["UserRelations"] != null)
			{
				base.Tables.Add(new UserRelationsDataTable(dataSet.Tables["UserRelations"]));
			}
			if (dataSet.Tables["GroupRelations"] != null)
			{
				base.Tables.Add(new GroupRelationsDataTable(dataSet.Tables["GroupRelations"]));
			}
			if (dataSet.Tables["UserPermissions"] != null)
			{
				base.Tables.Add(new UserPermissionsDataTable(dataSet.Tables["UserPermissions"]));
			}
			if (dataSet.Tables["GroupPermissions"] != null)
			{
				base.Tables.Add(new GroupPermissionsDataTable(dataSet.Tables["GroupPermissions"]));
			}
			if (dataSet.Tables["SecurityCategoryObjects"] != null)
			{
				base.Tables.Add(new SecurityCategoryObjectsDataTable(dataSet.Tables["SecurityCategoryObjects"]));
			}
			if (dataSet.Tables["SecurityCategoryRules"] != null)
			{
				base.Tables.Add(new SecurityCategoryRulesDataTable(dataSet.Tables["SecurityCategoryRules"]));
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
		tableSecurityCategories = (SecurityCategoriesDataTable)base.Tables["SecurityCategories"];
		if (initTable && tableSecurityCategories != null)
		{
			tableSecurityCategories.InitVars();
		}
		tableUserRelations = (UserRelationsDataTable)base.Tables["UserRelations"];
		if (initTable && tableUserRelations != null)
		{
			tableUserRelations.InitVars();
		}
		tableGroupRelations = (GroupRelationsDataTable)base.Tables["GroupRelations"];
		if (initTable && tableGroupRelations != null)
		{
			tableGroupRelations.InitVars();
		}
		tableUserPermissions = (UserPermissionsDataTable)base.Tables["UserPermissions"];
		if (initTable && tableUserPermissions != null)
		{
			tableUserPermissions.InitVars();
		}
		tableGroupPermissions = (GroupPermissionsDataTable)base.Tables["GroupPermissions"];
		if (initTable && tableGroupPermissions != null)
		{
			tableGroupPermissions.InitVars();
		}
		tableSecurityCategoryObjects = (SecurityCategoryObjectsDataTable)base.Tables["SecurityCategoryObjects"];
		if (initTable && tableSecurityCategoryObjects != null)
		{
			tableSecurityCategoryObjects.InitVars();
		}
		tableSecurityCategoryRules = (SecurityCategoryRulesDataTable)base.Tables["SecurityCategoryRules"];
		if (initTable && tableSecurityCategoryRules != null)
		{
			tableSecurityCategoryRules.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "SecurityCategoriesDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/SecurityCategoriesDataSet/";
		base.EnforceConstraints = false;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSecurityCategories = new SecurityCategoriesDataTable();
		base.Tables.Add(tableSecurityCategories);
		tableUserRelations = new UserRelationsDataTable();
		base.Tables.Add(tableUserRelations);
		tableGroupRelations = new GroupRelationsDataTable();
		base.Tables.Add(tableGroupRelations);
		tableUserPermissions = new UserPermissionsDataTable();
		base.Tables.Add(tableUserPermissions);
		tableGroupPermissions = new GroupPermissionsDataTable();
		base.Tables.Add(tableGroupPermissions);
		tableSecurityCategoryObjects = new SecurityCategoryObjectsDataTable();
		base.Tables.Add(tableSecurityCategoryObjects);
		tableSecurityCategoryRules = new SecurityCategoryRulesDataTable();
		base.Tables.Add(tableSecurityCategoryRules);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSecurityCategories()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeUserRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeGroupRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeUserPermissions()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeGroupPermissions()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSecurityCategoryObjects()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSecurityCategoryRules()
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
		SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = securityCategoriesDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = securityCategoriesDataSet.GetSchemaSerializable();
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
