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
[XmlRoot("WssSettingsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class WssSettingsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WssAdminRowChangeEventHandler(object sender, WssAdminRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WssAdminDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWADMIN_UIDFAKE;

		private DataColumn columnWADMIN_CURRENT_STS_SERVER_UID;

		private DataColumn columnWADMIN_DEFAULT_SITE_COLLECTION;

		private DataColumn columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION;

		private DataColumn columnWADMIN_STS_TEMPLATE_ID;

		private DataColumn columnWADMIN_STS_TEMPLATE_LCID;

		private DataColumn columnWADMIN_AUTO_CREATE_SUBWEBS;

		private DataColumn columnWADMIN_AUTO_ADD_USER_TO_SUBWEB;

		private DataColumn columnWADMIN_WSS_PWA_ADMIN_ROLE_ID;

		private DataColumn columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID;

		private DataColumn columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID;

		private DataColumn columnWADMIN_WSS_PWA_READER_ROLE_ID;

		private DataColumn columnWADMIN_USER_SYNC_SETTING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UIDFAKEColumn => columnWADMIN_UIDFAKE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CURRENT_STS_SERVER_UIDColumn => columnWADMIN_CURRENT_STS_SERVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DEFAULT_SITE_COLLECTIONColumn => columnWADMIN_DEFAULT_SITE_COLLECTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_RESTRICT_WORKSPACE_CREATIONColumn => columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STS_TEMPLATE_IDColumn => columnWADMIN_STS_TEMPLATE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STS_TEMPLATE_LCIDColumn => columnWADMIN_STS_TEMPLATE_LCID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AUTO_CREATE_SUBWEBSColumn => columnWADMIN_AUTO_CREATE_SUBWEBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AUTO_ADD_USER_TO_SUBWEBColumn => columnWADMIN_AUTO_ADD_USER_TO_SUBWEB;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn => columnWADMIN_WSS_PWA_ADMIN_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn => columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn => columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_PWA_READER_ROLE_IDColumn => columnWADMIN_WSS_PWA_READER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_USER_SYNC_SETTINGColumn => columnWADMIN_USER_SYNC_SETTING;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssAdminRow this[int index] => (WssAdminRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WssAdminRowChangeEventHandler WssAdminRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WssAdminRowChangeEventHandler WssAdminRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WssAdminRowChangeEventHandler WssAdminRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WssAdminRowChangeEventHandler WssAdminRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssAdminDataTable()
		{
			base.TableName = "WssAdmin";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WssAdminDataTable(DataTable table)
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
		protected WssAdminDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWssAdminRow(WssAdminRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssAdminRow AddWssAdminRow(Guid WADMIN_UIDFAKE, Guid WADMIN_CURRENT_STS_SERVER_UID, string WADMIN_DEFAULT_SITE_COLLECTION, int WADMIN_WSS_RESTRICT_WORKSPACE_CREATION, string WADMIN_STS_TEMPLATE_ID, int WADMIN_STS_TEMPLATE_LCID, byte WADMIN_AUTO_CREATE_SUBWEBS, byte WADMIN_AUTO_ADD_USER_TO_SUBWEB, int WADMIN_WSS_PWA_ADMIN_ROLE_ID, int WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID, int WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID, int WADMIN_WSS_PWA_READER_ROLE_ID, int WADMIN_USER_SYNC_SETTING)
		{
			WssAdminRow wssAdminRow = (WssAdminRow)NewRow();
			object[] itemArray = new object[13]
			{
				WADMIN_UIDFAKE, WADMIN_CURRENT_STS_SERVER_UID, WADMIN_DEFAULT_SITE_COLLECTION, WADMIN_WSS_RESTRICT_WORKSPACE_CREATION, WADMIN_STS_TEMPLATE_ID, WADMIN_STS_TEMPLATE_LCID, WADMIN_AUTO_CREATE_SUBWEBS, WADMIN_AUTO_ADD_USER_TO_SUBWEB, WADMIN_WSS_PWA_ADMIN_ROLE_ID, WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID,
				WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID, WADMIN_WSS_PWA_READER_ROLE_ID, WADMIN_USER_SYNC_SETTING
			};
			wssAdminRow.ItemArray = itemArray;
			base.Rows.Add(wssAdminRow);
			return wssAdminRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssAdminRow FindByWADMIN_UIDFAKE(Guid WADMIN_UIDFAKE)
		{
			return (WssAdminRow)base.Rows.Find(new object[1] { WADMIN_UIDFAKE });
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
			WssAdminDataTable wssAdminDataTable = (WssAdminDataTable)base.Clone();
			wssAdminDataTable.InitVars();
			return wssAdminDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WssAdminDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWADMIN_UIDFAKE = base.Columns["WADMIN_UIDFAKE"];
			columnWADMIN_CURRENT_STS_SERVER_UID = base.Columns["WADMIN_CURRENT_STS_SERVER_UID"];
			columnWADMIN_DEFAULT_SITE_COLLECTION = base.Columns["WADMIN_DEFAULT_SITE_COLLECTION"];
			columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION = base.Columns["WADMIN_WSS_RESTRICT_WORKSPACE_CREATION"];
			columnWADMIN_STS_TEMPLATE_ID = base.Columns["WADMIN_STS_TEMPLATE_ID"];
			columnWADMIN_STS_TEMPLATE_LCID = base.Columns["WADMIN_STS_TEMPLATE_LCID"];
			columnWADMIN_AUTO_CREATE_SUBWEBS = base.Columns["WADMIN_AUTO_CREATE_SUBWEBS"];
			columnWADMIN_AUTO_ADD_USER_TO_SUBWEB = base.Columns["WADMIN_AUTO_ADD_USER_TO_SUBWEB"];
			columnWADMIN_WSS_PWA_ADMIN_ROLE_ID = base.Columns["WADMIN_WSS_PWA_ADMIN_ROLE_ID"];
			columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID = base.Columns["WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID"];
			columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID = base.Columns["WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID"];
			columnWADMIN_WSS_PWA_READER_ROLE_ID = base.Columns["WADMIN_WSS_PWA_READER_ROLE_ID"];
			columnWADMIN_USER_SYNC_SETTING = base.Columns["WADMIN_USER_SYNC_SETTING"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWADMIN_UIDFAKE = new DataColumn("WADMIN_UIDFAKE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UIDFAKE);
			columnWADMIN_CURRENT_STS_SERVER_UID = new DataColumn("WADMIN_CURRENT_STS_SERVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CURRENT_STS_SERVER_UID);
			columnWADMIN_DEFAULT_SITE_COLLECTION = new DataColumn("WADMIN_DEFAULT_SITE_COLLECTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DEFAULT_SITE_COLLECTION);
			columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION = new DataColumn("WADMIN_WSS_RESTRICT_WORKSPACE_CREATION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION);
			columnWADMIN_STS_TEMPLATE_ID = new DataColumn("WADMIN_STS_TEMPLATE_ID", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STS_TEMPLATE_ID);
			columnWADMIN_STS_TEMPLATE_LCID = new DataColumn("WADMIN_STS_TEMPLATE_LCID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STS_TEMPLATE_LCID);
			columnWADMIN_AUTO_CREATE_SUBWEBS = new DataColumn("WADMIN_AUTO_CREATE_SUBWEBS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AUTO_CREATE_SUBWEBS);
			columnWADMIN_AUTO_ADD_USER_TO_SUBWEB = new DataColumn("WADMIN_AUTO_ADD_USER_TO_SUBWEB", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AUTO_ADD_USER_TO_SUBWEB);
			columnWADMIN_WSS_PWA_ADMIN_ROLE_ID = new DataColumn("WADMIN_WSS_PWA_ADMIN_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_PWA_ADMIN_ROLE_ID);
			columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID = new DataColumn("WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID);
			columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID = new DataColumn("WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID);
			columnWADMIN_WSS_PWA_READER_ROLE_ID = new DataColumn("WADMIN_WSS_PWA_READER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_PWA_READER_ROLE_ID);
			columnWADMIN_USER_SYNC_SETTING = new DataColumn("WADMIN_USER_SYNC_SETTING", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_USER_SYNC_SETTING);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnWADMIN_UIDFAKE }, isPrimaryKey: true));
			columnWADMIN_UIDFAKE.AllowDBNull = false;
			columnWADMIN_UIDFAKE.Unique = true;
			columnWADMIN_CURRENT_STS_SERVER_UID.AllowDBNull = false;
			columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION.AllowDBNull = false;
			columnWADMIN_STS_TEMPLATE_ID.AllowDBNull = false;
			columnWADMIN_STS_TEMPLATE_LCID.AllowDBNull = false;
			columnWADMIN_AUTO_CREATE_SUBWEBS.AllowDBNull = false;
			columnWADMIN_AUTO_ADD_USER_TO_SUBWEB.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssAdminRow NewWssAdminRow()
		{
			return (WssAdminRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WssAdminRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WssAdminRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WssAdminRowChanged != null)
			{
				this.WssAdminRowChanged(this, new WssAdminRowChangeEvent((WssAdminRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WssAdminRowChanging != null)
			{
				this.WssAdminRowChanging(this, new WssAdminRowChangeEvent((WssAdminRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WssAdminRowDeleted != null)
			{
				this.WssAdminRowDeleted(this, new WssAdminRowChangeEvent((WssAdminRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WssAdminRowDeleting != null)
			{
				this.WssAdminRowDeleting(this, new WssAdminRowChangeEvent((WssAdminRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWssAdminRow(WssAdminRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WssSettingsDataSet wssSettingsDataSet = new WssSettingsDataSet();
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
			xmlSchemaAttribute.FixedValue = wssSettingsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WssAdminDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = wssSettingsDataSet.GetSchemaSerializable();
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

	public class WssAdminRow : DataRow
	{
		private WssAdminDataTable tableWssAdmin;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_UIDFAKE
		{
			get
			{
				return (Guid)base[tableWssAdmin.WADMIN_UIDFAKEColumn];
			}
			set
			{
				base[tableWssAdmin.WADMIN_UIDFAKEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_CURRENT_STS_SERVER_UID
		{
			get
			{
				return (Guid)base[tableWssAdmin.WADMIN_CURRENT_STS_SERVER_UIDColumn];
			}
			set
			{
				base[tableWssAdmin.WADMIN_CURRENT_STS_SERVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_DEFAULT_SITE_COLLECTION
		{
			get
			{
				try
				{
					return (string)base[tableWssAdmin.WADMIN_DEFAULT_SITE_COLLECTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_DEFAULT_SITE_COLLECTION' in table 'WssAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssAdmin.WADMIN_DEFAULT_SITE_COLLECTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_RESTRICT_WORKSPACE_CREATION
		{
			get
			{
				return (int)base[tableWssAdmin.WADMIN_WSS_RESTRICT_WORKSPACE_CREATIONColumn];
			}
			set
			{
				base[tableWssAdmin.WADMIN_WSS_RESTRICT_WORKSPACE_CREATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_STS_TEMPLATE_ID
		{
			get
			{
				return (string)base[tableWssAdmin.WADMIN_STS_TEMPLATE_IDColumn];
			}
			set
			{
				base[tableWssAdmin.WADMIN_STS_TEMPLATE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STS_TEMPLATE_LCID
		{
			get
			{
				return (int)base[tableWssAdmin.WADMIN_STS_TEMPLATE_LCIDColumn];
			}
			set
			{
				base[tableWssAdmin.WADMIN_STS_TEMPLATE_LCIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_AUTO_CREATE_SUBWEBS
		{
			get
			{
				return (byte)base[tableWssAdmin.WADMIN_AUTO_CREATE_SUBWEBSColumn];
			}
			set
			{
				base[tableWssAdmin.WADMIN_AUTO_CREATE_SUBWEBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_AUTO_ADD_USER_TO_SUBWEB
		{
			get
			{
				return (byte)base[tableWssAdmin.WADMIN_AUTO_ADD_USER_TO_SUBWEBColumn];
			}
			set
			{
				base[tableWssAdmin.WADMIN_AUTO_ADD_USER_TO_SUBWEBColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_PWA_ADMIN_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableWssAdmin.WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_PWA_ADMIN_ROLE_ID' in table 'WssAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssAdmin.WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableWssAdmin.WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID' in table 'WssAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssAdmin.WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableWssAdmin.WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID' in table 'WssAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssAdmin.WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_PWA_READER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableWssAdmin.WADMIN_WSS_PWA_READER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_PWA_READER_ROLE_ID' in table 'WssAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssAdmin.WADMIN_WSS_PWA_READER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_USER_SYNC_SETTING
		{
			get
			{
				try
				{
					return (int)base[tableWssAdmin.WADMIN_USER_SYNC_SETTINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_USER_SYNC_SETTING' in table 'WssAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssAdmin.WADMIN_USER_SYNC_SETTINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WssAdminRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWssAdmin = (WssAdminDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_DEFAULT_SITE_COLLECTIONNull()
		{
			return IsNull(tableWssAdmin.WADMIN_DEFAULT_SITE_COLLECTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_DEFAULT_SITE_COLLECTIONNull()
		{
			base[tableWssAdmin.WADMIN_DEFAULT_SITE_COLLECTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_PWA_ADMIN_ROLE_IDNull()
		{
			return IsNull(tableWssAdmin.WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_PWA_ADMIN_ROLE_IDNull()
		{
			base[tableWssAdmin.WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDNull()
		{
			return IsNull(tableWssAdmin.WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDNull()
		{
			base[tableWssAdmin.WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDNull()
		{
			return IsNull(tableWssAdmin.WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDNull()
		{
			base[tableWssAdmin.WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_PWA_READER_ROLE_IDNull()
		{
			return IsNull(tableWssAdmin.WADMIN_WSS_PWA_READER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_PWA_READER_ROLE_IDNull()
		{
			base[tableWssAdmin.WADMIN_WSS_PWA_READER_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_USER_SYNC_SETTINGNull()
		{
			return IsNull(tableWssAdmin.WADMIN_USER_SYNC_SETTINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_USER_SYNC_SETTINGNull()
		{
			base[tableWssAdmin.WADMIN_USER_SYNC_SETTINGColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WssAdminRowChangeEvent : EventArgs
	{
		private WssAdminRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssAdminRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssAdminRowChangeEvent(WssAdminRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WssAdminDataTable tableWssAdmin;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WssAdminDataTable WssAdmin => tableWssAdmin;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WssAdmin, "WADMIN_STS_TEMPLATE_LCID", "WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID", "WADMIN_AUTO_CREATE_SUBWEBS", "WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID", "WADMIN_STS_TEMPLATE_ID", "WADMIN_USER_SYNC_SETTING", "WADMIN_AUTO_ADD_USER_TO_SUBWEB", "WADMIN_WSS_PWA_READER_ROLE_ID", "WADMIN_CURRENT_STS_SERVER_UID", "WADMIN_WSS_PWA_ADMIN_ROLE_ID", "WADMIN_WSS_RESTRICT_WORKSPACE_CREATION", "WADMIN_UIDFAKE", "WADMIN_DEFAULT_SITE_COLLECTION");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WssSettingsDataSet()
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
	protected WssSettingsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["WssAdmin"] != null)
			{
				base.Tables.Add(new WssAdminDataTable(dataSet.Tables["WssAdmin"]));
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
		WssSettingsDataSet wssSettingsDataSet = (WssSettingsDataSet)base.Clone();
		wssSettingsDataSet.InitVars();
		wssSettingsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return wssSettingsDataSet;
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
			if (dataSet.Tables["WssAdmin"] != null)
			{
				base.Tables.Add(new WssAdminDataTable(dataSet.Tables["WssAdmin"]));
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
		tableWssAdmin = (WssAdminDataTable)base.Tables["WssAdmin"];
		if (initTable && tableWssAdmin != null)
		{
			tableWssAdmin.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "WssSettingsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WssSettingsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWssAdmin = new WssAdminDataTable();
		base.Tables.Add(tableWssAdmin);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWssAdmin()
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
		WssSettingsDataSet wssSettingsDataSet = new WssSettingsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = wssSettingsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = wssSettingsDataSet.GetSchemaSerializable();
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
