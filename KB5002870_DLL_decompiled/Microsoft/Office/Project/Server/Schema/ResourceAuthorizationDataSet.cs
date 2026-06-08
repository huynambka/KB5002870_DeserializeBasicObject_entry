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
[XmlRoot("ResourceAuthorizationDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ResourceAuthorizationDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourcesRowChangeEventHandler(object sender, ResourcesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SecurityPrincipleCategoryRelationsRowChangeEventHandler(object sender, SecurityPrincipleCategoryRelationsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CategoryPermissionsRowChangeEventHandler(object sender, CategoryPermissionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GlobalPermissionsRowChangeEventHandler(object sender, GlobalPermissionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GroupMembershipsRowChangeEventHandler(object sender, GroupMembershipsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ResourcesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRES_UID;

		private DataColumn columnWRES_ACCOUNT;

		private DataColumn columnRES_IS_WINDOWS_USER;

		private DataColumn columnRES_PREVENT_ADSYNC;

		private DataColumn columnWRES_AD_GUID;

		private DataColumn columnRES_EXCHANGE_SYNC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_ACCOUNTColumn => columnWRES_ACCOUNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IS_WINDOWS_USERColumn => columnRES_IS_WINDOWS_USER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_PREVENT_ADSYNCColumn => columnRES_PREVENT_ADSYNC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_AD_GUIDColumn => columnWRES_AD_GUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_EXCHANGE_SYNCColumn => columnRES_EXCHANGE_SYNC;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow this[int index] => (ResourcesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesDataTable()
		{
			base.TableName = "Resources";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourcesDataTable(DataTable table)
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
		protected ResourcesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourcesRow(ResourcesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow AddResourcesRow(Guid RES_UID, string WRES_ACCOUNT, bool RES_IS_WINDOWS_USER, bool RES_PREVENT_ADSYNC, Guid WRES_AD_GUID, bool RES_EXCHANGE_SYNC)
		{
			ResourcesRow resourcesRow = (ResourcesRow)NewRow();
			object[] itemArray = new object[6] { RES_UID, WRES_ACCOUNT, RES_IS_WINDOWS_USER, RES_PREVENT_ADSYNC, WRES_AD_GUID, RES_EXCHANGE_SYNC };
			resourcesRow.ItemArray = itemArray;
			base.Rows.Add(resourcesRow);
			return resourcesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow FindByRES_UID(Guid RES_UID)
		{
			return (ResourcesRow)base.Rows.Find(new object[1] { RES_UID });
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
			ResourcesDataTable resourcesDataTable = (ResourcesDataTable)base.Clone();
			resourcesDataTable.InitVars();
			return resourcesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourcesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRES_UID = base.Columns["RES_UID"];
			columnWRES_ACCOUNT = base.Columns["WRES_ACCOUNT"];
			columnRES_IS_WINDOWS_USER = base.Columns["RES_IS_WINDOWS_USER"];
			columnRES_PREVENT_ADSYNC = base.Columns["RES_PREVENT_ADSYNC"];
			columnWRES_AD_GUID = base.Columns["WRES_AD_GUID"];
			columnRES_EXCHANGE_SYNC = base.Columns["RES_EXCHANGE_SYNC"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnWRES_ACCOUNT = new DataColumn("WRES_ACCOUNT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_ACCOUNT);
			columnRES_IS_WINDOWS_USER = new DataColumn("RES_IS_WINDOWS_USER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_IS_WINDOWS_USER);
			columnRES_PREVENT_ADSYNC = new DataColumn("RES_PREVENT_ADSYNC", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_PREVENT_ADSYNC);
			columnWRES_AD_GUID = new DataColumn("WRES_AD_GUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWRES_AD_GUID);
			columnRES_EXCHANGE_SYNC = new DataColumn("RES_EXCHANGE_SYNC", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_EXCHANGE_SYNC);
			base.Constraints.Add(new UniqueConstraint("ResourcesPrimaryKey", new DataColumn[1] { columnRES_UID }, isPrimaryKey: true));
			columnRES_UID.AllowDBNull = false;
			columnRES_UID.Unique = true;
			columnRES_PREVENT_ADSYNC.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow NewResourcesRow()
		{
			return (ResourcesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourcesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourcesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourcesRowChanged != null)
			{
				this.ResourcesRowChanged(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourcesRowChanging != null)
			{
				this.ResourcesRowChanging(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourcesRowDeleted != null)
			{
				this.ResourcesRowDeleted(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourcesRowDeleting != null)
			{
				this.ResourcesRowDeleting(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourcesRow(ResourcesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ResourceAuthorizationDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceAuthorizationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourcesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceAuthorizationDataSet.GetSchemaSerializable();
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
		private DataColumn columnRES_UID;

		private DataColumn columnWSEC_CAT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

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
		public SecurityPrincipleCategoryRelationsRow AddSecurityPrincipleCategoryRelationsRow(Guid RES_UID, Guid WSEC_CAT_UID)
		{
			SecurityPrincipleCategoryRelationsRow securityPrincipleCategoryRelationsRow = (SecurityPrincipleCategoryRelationsRow)NewRow();
			object[] itemArray = new object[2] { RES_UID, WSEC_CAT_UID };
			securityPrincipleCategoryRelationsRow.ItemArray = itemArray;
			base.Rows.Add(securityPrincipleCategoryRelationsRow);
			return securityPrincipleCategoryRelationsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SecurityPrincipleCategoryRelationsRow FindByWSEC_CAT_UIDRES_UID(Guid WSEC_CAT_UID, Guid RES_UID)
		{
			return (SecurityPrincipleCategoryRelationsRow)base.Rows.Find(new object[2] { WSEC_CAT_UID, RES_UID });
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
			columnRES_UID = base.Columns["RES_UID"];
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			base.Constraints.Add(new UniqueConstraint("SecurityPrincipleCategoryRelationsPrimaryKey", new DataColumn[2] { columnWSEC_CAT_UID, columnRES_UID }, isPrimaryKey: true));
			columnRES_UID.AllowDBNull = false;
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
			ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ResourceAuthorizationDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceAuthorizationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SecurityPrincipleCategoryRelationsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceAuthorizationDataSet.GetSchemaSerializable();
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
		private DataColumn columnRES_UID;

		private DataColumn columnWSEC_CAT_UID;

		private DataColumn columnWSEC_FEA_ACT_UID;

		private DataColumn columnWSEC_ALLOW;

		private DataColumn columnWSEC_DENY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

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
		public CategoryPermissionsRow AddCategoryPermissionsRow(Guid RES_UID, Guid WSEC_CAT_UID, Guid WSEC_FEA_ACT_UID, bool WSEC_ALLOW, bool WSEC_DENY)
		{
			CategoryPermissionsRow categoryPermissionsRow = (CategoryPermissionsRow)NewRow();
			object[] itemArray = new object[5] { RES_UID, WSEC_CAT_UID, WSEC_FEA_ACT_UID, WSEC_ALLOW, WSEC_DENY };
			categoryPermissionsRow.ItemArray = itemArray;
			base.Rows.Add(categoryPermissionsRow);
			return categoryPermissionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CategoryPermissionsRow FindByWSEC_CAT_UIDWSEC_FEA_ACT_UIDRES_UID(Guid WSEC_CAT_UID, Guid WSEC_FEA_ACT_UID, Guid RES_UID)
		{
			return (CategoryPermissionsRow)base.Rows.Find(new object[3] { WSEC_CAT_UID, WSEC_FEA_ACT_UID, RES_UID });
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
			columnRES_UID = base.Columns["RES_UID"];
			columnWSEC_CAT_UID = base.Columns["WSEC_CAT_UID"];
			columnWSEC_FEA_ACT_UID = base.Columns["WSEC_FEA_ACT_UID"];
			columnWSEC_ALLOW = base.Columns["WSEC_ALLOW"];
			columnWSEC_DENY = base.Columns["WSEC_DENY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnWSEC_CAT_UID = new DataColumn("WSEC_CAT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_CAT_UID);
			columnWSEC_FEA_ACT_UID = new DataColumn("WSEC_FEA_ACT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_FEA_ACT_UID);
			columnWSEC_ALLOW = new DataColumn("WSEC_ALLOW", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_ALLOW);
			columnWSEC_DENY = new DataColumn("WSEC_DENY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_DENY);
			base.Constraints.Add(new UniqueConstraint("CategoryPermissionsPrimaryKey", new DataColumn[3] { columnWSEC_CAT_UID, columnWSEC_FEA_ACT_UID, columnRES_UID }, isPrimaryKey: true));
			columnRES_UID.AllowDBNull = false;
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
			ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ResourceAuthorizationDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceAuthorizationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CategoryPermissionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceAuthorizationDataSet.GetSchemaSerializable();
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
		private DataColumn columnRES_UID;

		private DataColumn columnWSEC_FEA_ACT_UID;

		private DataColumn columnWSEC_ALLOW;

		private DataColumn columnWSEC_DENY;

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
		public GlobalPermissionsRow AddGlobalPermissionsRow(Guid RES_UID, Guid WSEC_FEA_ACT_UID, bool WSEC_ALLOW, bool WSEC_DENY)
		{
			GlobalPermissionsRow globalPermissionsRow = (GlobalPermissionsRow)NewRow();
			object[] itemArray = new object[4] { RES_UID, WSEC_FEA_ACT_UID, WSEC_ALLOW, WSEC_DENY };
			globalPermissionsRow.ItemArray = itemArray;
			base.Rows.Add(globalPermissionsRow);
			return globalPermissionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GlobalPermissionsRow FindByWSEC_FEA_ACT_UIDRES_UID(Guid WSEC_FEA_ACT_UID, Guid RES_UID)
		{
			return (GlobalPermissionsRow)base.Rows.Find(new object[2] { WSEC_FEA_ACT_UID, RES_UID });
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
			columnRES_UID = base.Columns["RES_UID"];
			columnWSEC_FEA_ACT_UID = base.Columns["WSEC_FEA_ACT_UID"];
			columnWSEC_ALLOW = base.Columns["WSEC_ALLOW"];
			columnWSEC_DENY = base.Columns["WSEC_DENY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnWSEC_FEA_ACT_UID = new DataColumn("WSEC_FEA_ACT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_FEA_ACT_UID);
			columnWSEC_ALLOW = new DataColumn("WSEC_ALLOW", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_ALLOW);
			columnWSEC_DENY = new DataColumn("WSEC_DENY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWSEC_DENY);
			base.Constraints.Add(new UniqueConstraint("GlobalPermissionsPrimaryKey", new DataColumn[2] { columnWSEC_FEA_ACT_UID, columnRES_UID }, isPrimaryKey: true));
			columnRES_UID.AllowDBNull = false;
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
			ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ResourceAuthorizationDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceAuthorizationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GlobalPermissionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceAuthorizationDataSet.GetSchemaSerializable();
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
	public class GroupMembershipsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRES_UID;

		private DataColumn columnWSEC_GRP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSEC_GRP_UIDColumn => columnWSEC_GRP_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembershipsRow this[int index] => (GroupMembershipsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupMembershipsRowChangeEventHandler GroupMembershipsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupMembershipsRowChangeEventHandler GroupMembershipsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupMembershipsRowChangeEventHandler GroupMembershipsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupMembershipsRowChangeEventHandler GroupMembershipsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembershipsDataTable()
		{
			base.TableName = "GroupMemberships";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupMembershipsDataTable(DataTable table)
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
		protected GroupMembershipsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGroupMembershipsRow(GroupMembershipsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembershipsRow AddGroupMembershipsRow(Guid RES_UID, Guid WSEC_GRP_UID)
		{
			GroupMembershipsRow groupMembershipsRow = (GroupMembershipsRow)NewRow();
			object[] itemArray = new object[2] { RES_UID, WSEC_GRP_UID };
			groupMembershipsRow.ItemArray = itemArray;
			base.Rows.Add(groupMembershipsRow);
			return groupMembershipsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembershipsRow FindByRES_UIDWSEC_GRP_UID(Guid RES_UID, Guid WSEC_GRP_UID)
		{
			return (GroupMembershipsRow)base.Rows.Find(new object[2] { RES_UID, WSEC_GRP_UID });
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
			GroupMembershipsDataTable groupMembershipsDataTable = (GroupMembershipsDataTable)base.Clone();
			groupMembershipsDataTable.InitVars();
			return groupMembershipsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GroupMembershipsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRES_UID = base.Columns["RES_UID"];
			columnWSEC_GRP_UID = base.Columns["WSEC_GRP_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnWSEC_GRP_UID = new DataColumn("WSEC_GRP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSEC_GRP_UID);
			base.Constraints.Add(new UniqueConstraint("GroupMembershipsPrimaryKey", new DataColumn[2] { columnRES_UID, columnWSEC_GRP_UID }, isPrimaryKey: true));
			columnRES_UID.AllowDBNull = false;
			columnWSEC_GRP_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembershipsRow NewGroupMembershipsRow()
		{
			return (GroupMembershipsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GroupMembershipsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GroupMembershipsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GroupMembershipsRowChanged != null)
			{
				this.GroupMembershipsRowChanged(this, new GroupMembershipsRowChangeEvent((GroupMembershipsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GroupMembershipsRowChanging != null)
			{
				this.GroupMembershipsRowChanging(this, new GroupMembershipsRowChangeEvent((GroupMembershipsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GroupMembershipsRowDeleted != null)
			{
				this.GroupMembershipsRowDeleted(this, new GroupMembershipsRowChangeEvent((GroupMembershipsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GroupMembershipsRowDeleting != null)
			{
				this.GroupMembershipsRowDeleting(this, new GroupMembershipsRowChangeEvent((GroupMembershipsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGroupMembershipsRow(GroupMembershipsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ResourceAuthorizationDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceAuthorizationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GroupMembershipsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceAuthorizationDataSet.GetSchemaSerializable();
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

	public class ResourcesRow : DataRow
	{
		private ResourcesDataTable tableResources;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableResources.RES_UIDColumn];
			}
			set
			{
				base[tableResources.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WRES_ACCOUNT
		{
			get
			{
				try
				{
					return (string)base[tableResources.WRES_ACCOUNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_ACCOUNT' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.WRES_ACCOUNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_IS_WINDOWS_USER
		{
			get
			{
				try
				{
					return (bool)base[tableResources.RES_IS_WINDOWS_USERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_IS_WINDOWS_USER' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_IS_WINDOWS_USERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_PREVENT_ADSYNC
		{
			get
			{
				try
				{
					return (bool)base[tableResources.RES_PREVENT_ADSYNCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_PREVENT_ADSYNC' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_PREVENT_ADSYNCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WRES_AD_GUID
		{
			get
			{
				try
				{
					return (Guid)base[tableResources.WRES_AD_GUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_AD_GUID' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.WRES_AD_GUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_EXCHANGE_SYNC
		{
			get
			{
				try
				{
					return (bool)base[tableResources.RES_EXCHANGE_SYNCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_EXCHANGE_SYNC' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_EXCHANGE_SYNCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourcesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResources = (ResourcesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_ACCOUNTNull()
		{
			return IsNull(tableResources.WRES_ACCOUNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_ACCOUNTNull()
		{
			base[tableResources.WRES_ACCOUNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IS_WINDOWS_USERNull()
		{
			return IsNull(tableResources.RES_IS_WINDOWS_USERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IS_WINDOWS_USERNull()
		{
			base[tableResources.RES_IS_WINDOWS_USERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_PREVENT_ADSYNCNull()
		{
			return IsNull(tableResources.RES_PREVENT_ADSYNCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_PREVENT_ADSYNCNull()
		{
			base[tableResources.RES_PREVENT_ADSYNCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_AD_GUIDNull()
		{
			return IsNull(tableResources.WRES_AD_GUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_AD_GUIDNull()
		{
			base[tableResources.WRES_AD_GUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_EXCHANGE_SYNCNull()
		{
			return IsNull(tableResources.RES_EXCHANGE_SYNCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_EXCHANGE_SYNCNull()
		{
			base[tableResources.RES_EXCHANGE_SYNCColumn] = Convert.DBNull;
		}
	}

	public class SecurityPrincipleCategoryRelationsRow : DataRow
	{
		private SecurityPrincipleCategoryRelationsDataTable tableSecurityPrincipleCategoryRelations;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableSecurityPrincipleCategoryRelations.RES_UIDColumn];
			}
			set
			{
				base[tableSecurityPrincipleCategoryRelations.RES_UIDColumn] = value;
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
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableCategoryPermissions.RES_UIDColumn];
			}
			set
			{
				base[tableCategoryPermissions.RES_UIDColumn] = value;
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
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableGlobalPermissions.RES_UIDColumn];
			}
			set
			{
				base[tableGlobalPermissions.RES_UIDColumn] = value;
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

	public class GroupMembershipsRow : DataRow
	{
		private GroupMembershipsDataTable tableGroupMemberships;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableGroupMemberships.RES_UIDColumn];
			}
			set
			{
				base[tableGroupMemberships.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSEC_GRP_UID
		{
			get
			{
				return (Guid)base[tableGroupMemberships.WSEC_GRP_UIDColumn];
			}
			set
			{
				base[tableGroupMemberships.WSEC_GRP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupMembershipsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGroupMemberships = (GroupMembershipsDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourcesRowChangeEvent : EventArgs
	{
		private ResourcesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRowChangeEvent(ResourcesRow row, DataRowAction action)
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
	public class GroupMembershipsRowChangeEvent : EventArgs
	{
		private GroupMembershipsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembershipsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupMembershipsRowChangeEvent(GroupMembershipsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ResourcesDataTable tableResources;

	private SecurityPrincipleCategoryRelationsDataTable tableSecurityPrincipleCategoryRelations;

	private CategoryPermissionsDataTable tableCategoryPermissions;

	private GlobalPermissionsDataTable tableGlobalPermissions;

	private GroupMembershipsDataTable tableGroupMemberships;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourcesDataTable Resources => tableResources;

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
	public GroupMembershipsDataTable GroupMemberships => tableGroupMemberships;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GroupMemberships, "RES_UID", "WSEC_GRP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SecurityPrincipleCategoryRelations, "RES_UID", "WSEC_CAT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Resources, "RES_EXCHANGE_SYNC", "RES_PREVENT_ADSYNC", "RES_UID", "RES_IS_WINDOWS_USER", "WRES_ACCOUNT", "WRES_AD_GUID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GlobalPermissions, "WSEC_DENY", "RES_UID", "WSEC_ALLOW", "WSEC_FEA_ACT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CategoryPermissions, "WSEC_DENY", "RES_UID", "WSEC_CAT_UID", "WSEC_ALLOW", "WSEC_FEA_ACT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceAuthorizationDataSet()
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
	protected ResourceAuthorizationDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Resources"] != null)
			{
				base.Tables.Add(new ResourcesDataTable(dataSet.Tables["Resources"]));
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
			if (dataSet.Tables["GroupMemberships"] != null)
			{
				base.Tables.Add(new GroupMembershipsDataTable(dataSet.Tables["GroupMemberships"]));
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
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = (ResourceAuthorizationDataSet)base.Clone();
		resourceAuthorizationDataSet.InitVars();
		resourceAuthorizationDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return resourceAuthorizationDataSet;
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
			if (dataSet.Tables["Resources"] != null)
			{
				base.Tables.Add(new ResourcesDataTable(dataSet.Tables["Resources"]));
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
			if (dataSet.Tables["GroupMemberships"] != null)
			{
				base.Tables.Add(new GroupMembershipsDataTable(dataSet.Tables["GroupMemberships"]));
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
		tableResources = (ResourcesDataTable)base.Tables["Resources"];
		if (initTable && tableResources != null)
		{
			tableResources.InitVars();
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
		tableGroupMemberships = (GroupMembershipsDataTable)base.Tables["GroupMemberships"];
		if (initTable && tableGroupMemberships != null)
		{
			tableGroupMemberships.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ResourceAuthorizationDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ResourceAuthorizationDataSet/";
		base.EnforceConstraints = false;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableResources = new ResourcesDataTable();
		base.Tables.Add(tableResources);
		tableSecurityPrincipleCategoryRelations = new SecurityPrincipleCategoryRelationsDataTable();
		base.Tables.Add(tableSecurityPrincipleCategoryRelations);
		tableCategoryPermissions = new CategoryPermissionsDataTable();
		base.Tables.Add(tableCategoryPermissions);
		tableGlobalPermissions = new GlobalPermissionsDataTable();
		base.Tables.Add(tableGlobalPermissions);
		tableGroupMemberships = new GroupMembershipsDataTable();
		base.Tables.Add(tableGroupMemberships);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResources()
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
	private bool ShouldSerializeGroupMemberships()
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
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ResourceAuthorizationDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = resourceAuthorizationDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = resourceAuthorizationDataSet.GetSchemaSerializable();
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
