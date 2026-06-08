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
[XmlRoot("SecurityGroupsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class SecurityGroupsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SecurityGroupsRowChangeEventHandler(object sender, SecurityGroupsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SecurityPrincipleCategoryRelationsRowChangeEventHandler(object sender, SecurityPrincipleCategoryRelationsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CategoryPermissionsRowChangeEventHandler(object sender, CategoryPermissionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GlobalPermissionsRowChangeEventHandler(object sender, GlobalPermissionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GroupMembersRowChangeEventHandler(object sender, GroupMembersRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SecurityGroupsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_GRP_UID;

		private DataColumn columnWSEC_GRP_NAME;

		private DataColumn columnWSEC_GRP_DESC;

		private DataColumn columnWSEC_GRP_AD_GROUP;

		private DataColumn columnWSEC_GRP_AD_GUID;

		private DataColumn columnWSEC_GRP_AD_LOG;

		private DataColumn columnWSEC_GRP_AD_LASTSYNC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_UIDColumn => columnWSEC_GRP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_NAMEColumn => columnWSEC_GRP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_DESCColumn => columnWSEC_GRP_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_AD_GROUPColumn => columnWSEC_GRP_AD_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_AD_GUIDColumn => columnWSEC_GRP_AD_GUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_AD_LOGColumn => columnWSEC_GRP_AD_LOG;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_AD_LASTSYNCColumn => columnWSEC_GRP_AD_LASTSYNC;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityGroupsRow this[int index] => (SecurityGroupsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityGroupsRowChangeEventHandler SecurityGroupsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityGroupsRowChangeEventHandler SecurityGroupsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityGroupsRowChangeEventHandler SecurityGroupsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityGroupsRowChangeEventHandler SecurityGroupsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityGroupsDataTable()
		{
			base.TableName = "SecurityGroups";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityGroupsDataTable(DataTable table)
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
		protected SecurityGroupsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSecurityGroupsRow(SecurityGroupsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityGroupsRow AddSecurityGroupsRow(Guid WSEC_GRP_UID, string WSEC_GRP_NAME, string WSEC_GRP_DESC, string WSEC_GRP_AD_GROUP, Guid WSEC_GRP_AD_GUID, short WSEC_GRP_AD_LOG, DateTime WSEC_GRP_AD_LASTSYNC)
		{
			SecurityGroupsRow securityGroupsRow = (SecurityGroupsRow)NewRow();
			object[] itemArray = new object[7] { WSEC_GRP_UID, WSEC_GRP_NAME, WSEC_GRP_DESC, WSEC_GRP_AD_GROUP, WSEC_GRP_AD_GUID, WSEC_GRP_AD_LOG, WSEC_GRP_AD_LASTSYNC };
			securityGroupsRow.ItemArray = itemArray;
			base.Rows.Add(securityGroupsRow);
			return securityGroupsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityGroupsRow FindByWSEC_GRP_UID(Guid WSEC_GRP_UID)
		{
			return (SecurityGroupsRow)base.Rows.Find(new object[1] { WSEC_GRP_UID });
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
			SecurityGroupsDataTable securityGroupsDataTable = (SecurityGroupsDataTable)base.Clone();
			securityGroupsDataTable.InitVars();
			return securityGroupsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SecurityGroupsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_GRP_UID = base.Columns["WSEC_GRP_UID"];
			columnWSEC_GRP_NAME = base.Columns["WSEC_GRP_NAME"];
			columnWSEC_GRP_DESC = base.Columns["WSEC_GRP_DESC"];
			columnWSEC_GRP_AD_GROUP = base.Columns["WSEC_GRP_AD_GROUP"];
			columnWSEC_GRP_AD_GUID = base.Columns["WSEC_GRP_AD_GUID"];
			columnWSEC_GRP_AD_LOG = base.Columns["WSEC_GRP_AD_LOG"];
			columnWSEC_GRP_AD_LASTSYNC = base.Columns["WSEC_GRP_AD_LASTSYNC"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_GRP_UID = new DataColumn("WSEC_GRP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_UID);
			columnWSEC_GRP_NAME = new DataColumn("WSEC_GRP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_NAME);
			columnWSEC_GRP_DESC = new DataColumn("WSEC_GRP_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_DESC);
			columnWSEC_GRP_AD_GROUP = new DataColumn("WSEC_GRP_AD_GROUP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_AD_GROUP);
			columnWSEC_GRP_AD_GUID = new DataColumn("WSEC_GRP_AD_GUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_AD_GUID);
			columnWSEC_GRP_AD_LOG = new DataColumn("WSEC_GRP_AD_LOG", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_AD_LOG);
			columnWSEC_GRP_AD_LASTSYNC = new DataColumn("WSEC_GRP_AD_LASTSYNC", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_AD_LASTSYNC);
			base.Constraints.Add(new UniqueConstraint("SecurityGroupsDataSetKey1", new DataColumn[1] { columnWSEC_GRP_UID }, isPrimaryKey: true));
			columnWSEC_GRP_UID.AllowDBNull = false;
			columnWSEC_GRP_UID.Unique = true;
			columnWSEC_GRP_NAME.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityGroupsRow NewSecurityGroupsRow()
		{
			return (SecurityGroupsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SecurityGroupsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SecurityGroupsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SecurityGroupsRowChanged != null)
			{
				this.SecurityGroupsRowChanged(this, new SecurityGroupsRowChangeEvent((SecurityGroupsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SecurityGroupsRowChanging != null)
			{
				this.SecurityGroupsRowChanging(this, new SecurityGroupsRowChangeEvent((SecurityGroupsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SecurityGroupsRowDeleted != null)
			{
				this.SecurityGroupsRowDeleted(this, new SecurityGroupsRowChangeEvent((SecurityGroupsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SecurityGroupsRowDeleting != null)
			{
				this.SecurityGroupsRowDeleting(this, new SecurityGroupsRowChangeEvent((SecurityGroupsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSecurityGroupsRow(SecurityGroupsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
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
			xmlSchemaAttribute.FixedValue = securityGroupsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SecurityGroupsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityGroupsDataSet.GetSchemaSerializable();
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
	public class SecurityPrincipleCategoryRelationsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_GRP_UID;

		private DataColumn columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_UIDColumn => columnWSEC_GRP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityPrincipleCategoryRelationsRow this[int index] => (SecurityPrincipleCategoryRelationsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityPrincipleCategoryRelationsRowChangeEventHandler SecurityPrincipleCategoryRelationsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityPrincipleCategoryRelationsRowChangeEventHandler SecurityPrincipleCategoryRelationsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityPrincipleCategoryRelationsRowChangeEventHandler SecurityPrincipleCategoryRelationsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SecurityPrincipleCategoryRelationsRowChangeEventHandler SecurityPrincipleCategoryRelationsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityPrincipleCategoryRelationsDataTable()
		{
			base.TableName = "SecurityPrincipleCategoryRelations";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityPrincipleCategoryRelationsDataTable(DataTable table)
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
		protected SecurityPrincipleCategoryRelationsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSecurityPrincipleCategoryRelationsRow(SecurityPrincipleCategoryRelationsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityPrincipleCategoryRelationsRow AddSecurityPrincipleCategoryRelationsRow(Guid WSEC_GRP_UID, Guid WSEC_CAT_UID)
		{
			SecurityPrincipleCategoryRelationsRow securityPrincipleCategoryRelationsRow = (SecurityPrincipleCategoryRelationsRow)NewRow();
			object[] itemArray = new object[2] { WSEC_GRP_UID, WSEC_CAT_UID };
			securityPrincipleCategoryRelationsRow.ItemArray = itemArray;
			base.Rows.Add(securityPrincipleCategoryRelationsRow);
			return securityPrincipleCategoryRelationsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityPrincipleCategoryRelationsRow FindByWSEC_CAT_UIDWSEC_GRP_UID(Guid WSEC_CAT_UID, Guid WSEC_GRP_UID)
		{
			return (SecurityPrincipleCategoryRelationsRow)base.Rows.Find(new object[2] { WSEC_CAT_UID, WSEC_GRP_UID });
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
			SecurityPrincipleCategoryRelationsDataTable securityPrincipleCategoryRelationsDataTable = (SecurityPrincipleCategoryRelationsDataTable)base.Clone();
			securityPrincipleCategoryRelationsDataTable.InitVars();
			return securityPrincipleCategoryRelationsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SecurityPrincipleCategoryRelationsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_GRP_UID = base.Columns["WSEC_GRP_UID"];
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_GRP_UID = new DataColumn("WSEC_GRP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_UID);
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			base.Constraints.Add(new UniqueConstraint("SecurityGroupsDataSetKey2", new DataColumn[2] { columnWSEC_CAT_UID, columnWSEC_GRP_UID }, isPrimaryKey: true));
			columnWSEC_GRP_UID.AllowDBNull = false;
			columnWSEC_CAT_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityPrincipleCategoryRelationsRow NewSecurityPrincipleCategoryRelationsRow()
		{
			return (SecurityPrincipleCategoryRelationsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SecurityPrincipleCategoryRelationsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SecurityPrincipleCategoryRelationsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SecurityPrincipleCategoryRelationsRowChanged != null)
			{
				this.SecurityPrincipleCategoryRelationsRowChanged(this, new SecurityPrincipleCategoryRelationsRowChangeEvent((SecurityPrincipleCategoryRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SecurityPrincipleCategoryRelationsRowChanging != null)
			{
				this.SecurityPrincipleCategoryRelationsRowChanging(this, new SecurityPrincipleCategoryRelationsRowChangeEvent((SecurityPrincipleCategoryRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SecurityPrincipleCategoryRelationsRowDeleted != null)
			{
				this.SecurityPrincipleCategoryRelationsRowDeleted(this, new SecurityPrincipleCategoryRelationsRowChangeEvent((SecurityPrincipleCategoryRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SecurityPrincipleCategoryRelationsRowDeleting != null)
			{
				this.SecurityPrincipleCategoryRelationsRowDeleting(this, new SecurityPrincipleCategoryRelationsRowChangeEvent((SecurityPrincipleCategoryRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSecurityPrincipleCategoryRelationsRow(SecurityPrincipleCategoryRelationsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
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
			xmlSchemaAttribute.FixedValue = securityGroupsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SecurityPrincipleCategoryRelationsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityGroupsDataSet.GetSchemaSerializable();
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
		private DataColumn columnWSEC_GRP_UID;

		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWSEC_FEA_ACT_UID;

		private DataColumn columnWSEC_ALLOW;

		private DataColumn columnWSEC_DENY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_UIDColumn => columnWSEC_GRP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_CAT_UIDColumn => columnWSEC_CAT_UID;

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
		public CategoryPermissionsRow AddCategoryPermissionsRow(Guid WSEC_GRP_UID, Guid WSEC_CAT_UID, Guid WSEC_FEA_ACT_UID, bool WSEC_ALLOW, bool WSEC_DENY)
		{
			CategoryPermissionsRow categoryPermissionsRow = (CategoryPermissionsRow)NewRow();
			object[] itemArray = new object[5] { WSEC_GRP_UID, WSEC_CAT_UID, WSEC_FEA_ACT_UID, WSEC_ALLOW, WSEC_DENY };
			categoryPermissionsRow.ItemArray = itemArray;
			base.Rows.Add(categoryPermissionsRow);
			return categoryPermissionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsRow FindByWSEC_CAT_UIDWSEC_FEA_ACT_UIDWSEC_GRP_UID(Guid WSEC_CAT_UID, Guid WSEC_FEA_ACT_UID, Guid WSEC_GRP_UID)
		{
			return (CategoryPermissionsRow)base.Rows.Find(new object[3] { WSEC_CAT_UID, WSEC_FEA_ACT_UID, WSEC_GRP_UID });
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
			columnWSEC_GRP_UID = base.Columns["WSEC_GRP_UID"];
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWSEC_FEA_ACT_UID = base.Columns["WSEC_FEA_ACT_UID"];
			columnWSEC_ALLOW = base.Columns["WSEC_ALLOW"];
			columnWSEC_DENY = base.Columns["WSEC_DENY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_GRP_UID = new DataColumn("WSEC_GRP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_UID);
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWSEC_FEA_ACT_UID = new DataColumn("WSEC_FEA_ACT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_FEA_ACT_UID);
			columnWSEC_ALLOW = new DataColumn("WSEC_ALLOW", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_ALLOW);
			columnWSEC_DENY = new DataColumn("WSEC_DENY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_DENY);
			base.Constraints.Add(new UniqueConstraint("CategoryPermissionsPrimaryKey", new DataColumn[3] { columnWSEC_CAT_UID, columnWSEC_FEA_ACT_UID, columnWSEC_GRP_UID }, isPrimaryKey: true));
			columnWSEC_GRP_UID.AllowDBNull = false;
			columnWSEC_CAT_UID.AllowDBNull = false;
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
			SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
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
			xmlSchemaAttribute.FixedValue = securityGroupsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CategoryPermissionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityGroupsDataSet.GetSchemaSerializable();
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
		private DataColumn columnWSEC_GRP_UID;

		private DataColumn columnWSEC_FEA_ACT_UID;

		private DataColumn columnWSEC_ALLOW;

		private DataColumn columnWSEC_DENY;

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
		public GlobalPermissionsRow AddGlobalPermissionsRow(Guid WSEC_GRP_UID, Guid WSEC_FEA_ACT_UID, bool WSEC_ALLOW, bool WSEC_DENY)
		{
			GlobalPermissionsRow globalPermissionsRow = (GlobalPermissionsRow)NewRow();
			object[] itemArray = new object[4] { WSEC_GRP_UID, WSEC_FEA_ACT_UID, WSEC_ALLOW, WSEC_DENY };
			globalPermissionsRow.ItemArray = itemArray;
			base.Rows.Add(globalPermissionsRow);
			return globalPermissionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsRow FindByWSEC_FEA_ACT_UIDWSEC_GRP_UID(Guid WSEC_FEA_ACT_UID, Guid WSEC_GRP_UID)
		{
			return (GlobalPermissionsRow)base.Rows.Find(new object[2] { WSEC_FEA_ACT_UID, WSEC_GRP_UID });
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
			columnWSEC_GRP_UID = base.Columns["WSEC_GRP_UID"];
			columnWSEC_FEA_ACT_UID = base.Columns["WSEC_FEA_ACT_UID"];
			columnWSEC_ALLOW = base.Columns["WSEC_ALLOW"];
			columnWSEC_DENY = base.Columns["WSEC_DENY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_GRP_UID = new DataColumn("WSEC_GRP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_UID);
			columnWSEC_FEA_ACT_UID = new DataColumn("WSEC_FEA_ACT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_FEA_ACT_UID);
			columnWSEC_ALLOW = new DataColumn("WSEC_ALLOW", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_ALLOW);
			columnWSEC_DENY = new DataColumn("WSEC_DENY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_DENY);
			base.Constraints.Add(new UniqueConstraint("GlobalPermissionsPrimaryKey", new DataColumn[2] { columnWSEC_FEA_ACT_UID, columnWSEC_GRP_UID }, isPrimaryKey: true));
			columnWSEC_GRP_UID.AllowDBNull = false;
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
			SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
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
			xmlSchemaAttribute.FixedValue = securityGroupsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GlobalPermissionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityGroupsDataSet.GetSchemaSerializable();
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
	public class GroupMembersDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSEC_GRP_UID;

		private DataColumn columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_UIDColumn => columnWSEC_GRP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembersRow this[int index] => (GroupMembersRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupMembersRowChangeEventHandler GroupMembersRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupMembersRowChangeEventHandler GroupMembersRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupMembersRowChangeEventHandler GroupMembersRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupMembersRowChangeEventHandler GroupMembersRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembersDataTable()
		{
			base.TableName = "GroupMembers";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupMembersDataTable(DataTable table)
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
		protected GroupMembersDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGroupMembersRow(GroupMembersRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembersRow AddGroupMembersRow(Guid WSEC_GRP_UID, Guid RES_UID)
		{
			GroupMembersRow groupMembersRow = (GroupMembersRow)NewRow();
			object[] itemArray = new object[2] { WSEC_GRP_UID, RES_UID };
			groupMembersRow.ItemArray = itemArray;
			base.Rows.Add(groupMembersRow);
			return groupMembersRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembersRow FindByRES_UIDWSEC_GRP_UID(Guid RES_UID, Guid WSEC_GRP_UID)
		{
			return (GroupMembersRow)base.Rows.Find(new object[2] { RES_UID, WSEC_GRP_UID });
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
			GroupMembersDataTable groupMembersDataTable = (GroupMembersDataTable)base.Clone();
			groupMembersDataTable.InitVars();
			return groupMembersDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GroupMembersDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSEC_GRP_UID = base.Columns["WSEC_GRP_UID"];
			columnRES_UID = base.Columns["RES_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSEC_GRP_UID = new DataColumn("WSEC_GRP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			base.Constraints.Add(new UniqueConstraint("GroupMembersPrimaryKey", new DataColumn[2] { columnRES_UID, columnWSEC_GRP_UID }, isPrimaryKey: true));
			columnWSEC_GRP_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembersRow NewGroupMembersRow()
		{
			return (GroupMembersRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GroupMembersRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GroupMembersRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GroupMembersRowChanged != null)
			{
				this.GroupMembersRowChanged(this, new GroupMembersRowChangeEvent((GroupMembersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GroupMembersRowChanging != null)
			{
				this.GroupMembersRowChanging(this, new GroupMembersRowChangeEvent((GroupMembersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GroupMembersRowDeleted != null)
			{
				this.GroupMembersRowDeleted(this, new GroupMembersRowChangeEvent((GroupMembersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GroupMembersRowDeleting != null)
			{
				this.GroupMembersRowDeleting(this, new GroupMembersRowChangeEvent((GroupMembersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGroupMembersRow(GroupMembersRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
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
			xmlSchemaAttribute.FixedValue = securityGroupsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GroupMembersDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = securityGroupsDataSet.GetSchemaSerializable();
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

	public class SecurityGroupsRow : DataRow
	{
		private SecurityGroupsDataTable tableSecurityGroups;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_GRP_UID
		{
			get
			{
				return (Guid)base[tableSecurityGroups.WSEC_GRP_UIDColumn];
			}
			set
			{
				base[tableSecurityGroups.WSEC_GRP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSEC_GRP_NAME
		{
			get
			{
				return (string)base[tableSecurityGroups.WSEC_GRP_NAMEColumn];
			}
			set
			{
				base[tableSecurityGroups.WSEC_GRP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSEC_GRP_DESC
		{
			get
			{
				try
				{
					return (string)base[tableSecurityGroups.WSEC_GRP_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSEC_GRP_DESC' in table 'SecurityGroups' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSecurityGroups.WSEC_GRP_DESCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSEC_GRP_AD_GROUP
		{
			get
			{
				try
				{
					return (string)base[tableSecurityGroups.WSEC_GRP_AD_GROUPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSEC_GRP_AD_GROUP' in table 'SecurityGroups' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSecurityGroups.WSEC_GRP_AD_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_GRP_AD_GUID
		{
			get
			{
				try
				{
					return (Guid)base[tableSecurityGroups.WSEC_GRP_AD_GUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSEC_GRP_AD_GUID' in table 'SecurityGroups' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSecurityGroups.WSEC_GRP_AD_GUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short WSEC_GRP_AD_LOG
		{
			get
			{
				try
				{
					return (short)base[tableSecurityGroups.WSEC_GRP_AD_LOGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSEC_GRP_AD_LOG' in table 'SecurityGroups' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSecurityGroups.WSEC_GRP_AD_LOGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WSEC_GRP_AD_LASTSYNC
		{
			get
			{
				try
				{
					return (DateTime)base[tableSecurityGroups.WSEC_GRP_AD_LASTSYNCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSEC_GRP_AD_LASTSYNC' in table 'SecurityGroups' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSecurityGroups.WSEC_GRP_AD_LASTSYNCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityGroupsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSecurityGroups = (SecurityGroupsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSEC_GRP_DESCNull()
		{
			return IsNull(tableSecurityGroups.WSEC_GRP_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSEC_GRP_DESCNull()
		{
			base[tableSecurityGroups.WSEC_GRP_DESCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSEC_GRP_AD_GROUPNull()
		{
			return IsNull(tableSecurityGroups.WSEC_GRP_AD_GROUPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSEC_GRP_AD_GROUPNull()
		{
			base[tableSecurityGroups.WSEC_GRP_AD_GROUPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSEC_GRP_AD_GUIDNull()
		{
			return IsNull(tableSecurityGroups.WSEC_GRP_AD_GUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSEC_GRP_AD_GUIDNull()
		{
			base[tableSecurityGroups.WSEC_GRP_AD_GUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSEC_GRP_AD_LOGNull()
		{
			return IsNull(tableSecurityGroups.WSEC_GRP_AD_LOGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSEC_GRP_AD_LOGNull()
		{
			base[tableSecurityGroups.WSEC_GRP_AD_LOGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSEC_GRP_AD_LASTSYNCNull()
		{
			return IsNull(tableSecurityGroups.WSEC_GRP_AD_LASTSYNCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSEC_GRP_AD_LASTSYNCNull()
		{
			base[tableSecurityGroups.WSEC_GRP_AD_LASTSYNCColumn] = Convert.DBNull;
		}
	}

	public class SecurityPrincipleCategoryRelationsRow : DataRow
	{
		private SecurityPrincipleCategoryRelationsDataTable tableSecurityPrincipleCategoryRelations;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_GRP_UID
		{
			get
			{
				return (Guid)base[tableSecurityPrincipleCategoryRelations.WSEC_GRP_UIDColumn];
			}
			set
			{
				base[tableSecurityPrincipleCategoryRelations.WSEC_GRP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableSecurityPrincipleCategoryRelations.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableSecurityPrincipleCategoryRelations.WSEC_CAT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SecurityPrincipleCategoryRelationsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSecurityPrincipleCategoryRelations = (SecurityPrincipleCategoryRelationsDataTable)base.Table;
		}
	}

	public class CategoryPermissionsRow : DataRow
	{
		private CategoryPermissionsDataTable tableCategoryPermissions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_GRP_UID
		{
			get
			{
				return (Guid)base[tableCategoryPermissions.WSEC_GRP_UIDColumn];
			}
			set
			{
				base[tableCategoryPermissions.WSEC_GRP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_CAT_UID
		{
			get
			{
				return (Guid)base[tableCategoryPermissions.WSEC_CAT_UIDColumn];
			}
			set
			{
				base[tableCategoryPermissions.WSEC_CAT_UIDColumn] = value;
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
		public Guid WSEC_GRP_UID
		{
			get
			{
				return (Guid)base[tableGlobalPermissions.WSEC_GRP_UIDColumn];
			}
			set
			{
				base[tableGlobalPermissions.WSEC_GRP_UIDColumn] = value;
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

	public class GroupMembersRow : DataRow
	{
		private GroupMembersDataTable tableGroupMembers;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_GRP_UID
		{
			get
			{
				return (Guid)base[tableGroupMembers.WSEC_GRP_UIDColumn];
			}
			set
			{
				base[tableGroupMembers.WSEC_GRP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableGroupMembers.RES_UIDColumn];
			}
			set
			{
				base[tableGroupMembers.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupMembersRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGroupMembers = (GroupMembersDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SecurityGroupsRowChangeEvent : EventArgs
	{
		private SecurityGroupsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityGroupsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityGroupsRowChangeEvent(SecurityGroupsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SecurityPrincipleCategoryRelationsRowChangeEvent : EventArgs
	{
		private SecurityPrincipleCategoryRelationsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityPrincipleCategoryRelationsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityPrincipleCategoryRelationsRowChangeEvent(SecurityPrincipleCategoryRelationsRow row, DataRowAction action)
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class GroupMembersRowChangeEvent : EventArgs
	{
		private GroupMembersRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembersRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembersRowChangeEvent(GroupMembersRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private SecurityGroupsDataTable tableSecurityGroups;

	private SecurityPrincipleCategoryRelationsDataTable tableSecurityPrincipleCategoryRelations;

	private CategoryPermissionsDataTable tableCategoryPermissions;

	private GlobalPermissionsDataTable tableGlobalPermissions;

	private GroupMembersDataTable tableGroupMembers;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityGroupsDataTable SecurityGroups => tableSecurityGroups;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityPrincipleCategoryRelationsDataTable SecurityPrincipleCategoryRelations => tableSecurityPrincipleCategoryRelations;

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

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GroupMembersDataTable GroupMembers => tableGroupMembers;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GroupMembers, "RES_UID", "WSEC_GRP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SecurityPrincipleCategoryRelations, "WSEC_CAT_UID", "WSEC_GRP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GlobalPermissions, "WSEC_DENY", "WSEC_ALLOW", "WSEC_FEA_ACT_UID", "WSEC_GRP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CategoryPermissions, "WSEC_DENY", "WSEC_CAT_UID", "WSEC_ALLOW", "WSEC_FEA_ACT_UID", "WSEC_GRP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SecurityGroups, "WSEC_GRP_AD_GUID", "WSEC_GRP_DESC", "WSEC_GRP_NAME", "WSEC_GRP_AD_GROUP", "WSEC_GRP_AD_LOG", "WSEC_GRP_AD_LASTSYNC", "WSEC_GRP_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SecurityGroupsDataSet()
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
	protected SecurityGroupsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["SecurityGroups"] != null)
			{
				base.Tables.Add(new SecurityGroupsDataTable(dataSet.Tables["SecurityGroups"]));
			}
			if (dataSet.Tables["SecurityPrincipleCategoryRelations"] != null)
			{
				base.Tables.Add(new SecurityPrincipleCategoryRelationsDataTable(dataSet.Tables["SecurityPrincipleCategoryRelations"]));
			}
			if (dataSet.Tables["CategoryPermissions"] != null)
			{
				base.Tables.Add(new CategoryPermissionsDataTable(dataSet.Tables["CategoryPermissions"]));
			}
			if (dataSet.Tables["GlobalPermissions"] != null)
			{
				base.Tables.Add(new GlobalPermissionsDataTable(dataSet.Tables["GlobalPermissions"]));
			}
			if (dataSet.Tables["GroupMembers"] != null)
			{
				base.Tables.Add(new GroupMembersDataTable(dataSet.Tables["GroupMembers"]));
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
		SecurityGroupsDataSet securityGroupsDataSet = (SecurityGroupsDataSet)base.Clone();
		securityGroupsDataSet.InitVars();
		securityGroupsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return securityGroupsDataSet;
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
			if (dataSet.Tables["SecurityGroups"] != null)
			{
				base.Tables.Add(new SecurityGroupsDataTable(dataSet.Tables["SecurityGroups"]));
			}
			if (dataSet.Tables["SecurityPrincipleCategoryRelations"] != null)
			{
				base.Tables.Add(new SecurityPrincipleCategoryRelationsDataTable(dataSet.Tables["SecurityPrincipleCategoryRelations"]));
			}
			if (dataSet.Tables["CategoryPermissions"] != null)
			{
				base.Tables.Add(new CategoryPermissionsDataTable(dataSet.Tables["CategoryPermissions"]));
			}
			if (dataSet.Tables["GlobalPermissions"] != null)
			{
				base.Tables.Add(new GlobalPermissionsDataTable(dataSet.Tables["GlobalPermissions"]));
			}
			if (dataSet.Tables["GroupMembers"] != null)
			{
				base.Tables.Add(new GroupMembersDataTable(dataSet.Tables["GroupMembers"]));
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
		tableSecurityGroups = (SecurityGroupsDataTable)base.Tables["SecurityGroups"];
		if (initTable && tableSecurityGroups != null)
		{
			tableSecurityGroups.InitVars();
		}
		tableSecurityPrincipleCategoryRelations = (SecurityPrincipleCategoryRelationsDataTable)base.Tables["SecurityPrincipleCategoryRelations"];
		if (initTable && tableSecurityPrincipleCategoryRelations != null)
		{
			tableSecurityPrincipleCategoryRelations.InitVars();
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
		tableGroupMembers = (GroupMembersDataTable)base.Tables["GroupMembers"];
		if (initTable && tableGroupMembers != null)
		{
			tableGroupMembers.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "SecurityGroupsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/SecurityGroupsDataSet/";
		base.EnforceConstraints = false;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSecurityGroups = new SecurityGroupsDataTable();
		base.Tables.Add(tableSecurityGroups);
		tableSecurityPrincipleCategoryRelations = new SecurityPrincipleCategoryRelationsDataTable();
		base.Tables.Add(tableSecurityPrincipleCategoryRelations);
		tableCategoryPermissions = new CategoryPermissionsDataTable();
		base.Tables.Add(tableCategoryPermissions);
		tableGlobalPermissions = new GlobalPermissionsDataTable();
		base.Tables.Add(tableGlobalPermissions);
		tableGroupMembers = new GroupMembersDataTable();
		base.Tables.Add(tableGroupMembers);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSecurityGroups()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSecurityPrincipleCategoryRelations()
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
	private bool ShouldSerializeGroupMembers()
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
		SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = securityGroupsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = securityGroupsDataSet.GetSchemaSerializable();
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
