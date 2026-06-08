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
[XmlRoot("ProjectWSSInfoDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ProjectWSSInfoDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjWssInfoRowChangeEventHandler(object sender, ProjWssInfoRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjWssInfoDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSS_SERVER_UID;

		private DataColumn columnPROJECT_UID;

		private DataColumn columnPROJECT_WORKSPACE_URL;

		private DataColumn columnPROJECT_ISSUES_URL;

		private DataColumn columnPROJECT_RISKS_URL;

		private DataColumn columnPROJECT_DOCUMENTS_URL;

		private DataColumn columnPROJECT_WORKSPACE_NAME;

		private DataColumn columnPROJECT_WORKSPACE_VSERVER_URL;

		private DataColumn columnPROJECT_NAME;

		private DataColumn columnPROJECT_COMMITMENTS_URL;

		private DataColumn columnWSS_PWA_ADMIN_ROLE_ID;

		private DataColumn columnWSS_PWA_PROJECT_MANAGER_ROLE_ID;

		private DataColumn columnWSS_PWA_TEAM_MEMBER_ROLE_ID;

		private DataColumn columnWSS_PWA_READER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_SERVER_UIDColumn => columnWSS_SERVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_UIDColumn => columnPROJECT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_WORKSPACE_URLColumn => columnPROJECT_WORKSPACE_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_ISSUES_URLColumn => columnPROJECT_ISSUES_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_RISKS_URLColumn => columnPROJECT_RISKS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_DOCUMENTS_URLColumn => columnPROJECT_DOCUMENTS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_WORKSPACE_NAMEColumn => columnPROJECT_WORKSPACE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_WORKSPACE_VSERVER_URLColumn => columnPROJECT_WORKSPACE_VSERVER_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_NAMEColumn => columnPROJECT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_COMMITMENTS_URLColumn => columnPROJECT_COMMITMENTS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_PWA_ADMIN_ROLE_IDColumn => columnWSS_PWA_ADMIN_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn => columnWSS_PWA_PROJECT_MANAGER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_PWA_TEAM_MEMBER_ROLE_IDColumn => columnWSS_PWA_TEAM_MEMBER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_PWA_READER_ROLE_IDColumn => columnWSS_PWA_READER_ROLE_ID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjWssInfoRow this[int index] => (ProjWssInfoRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjWssInfoRowChangeEventHandler ProjWssInfoRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjWssInfoRowChangeEventHandler ProjWssInfoRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjWssInfoRowChangeEventHandler ProjWssInfoRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjWssInfoRowChangeEventHandler ProjWssInfoRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjWssInfoDataTable()
		{
			base.TableName = "ProjWssInfo";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjWssInfoDataTable(DataTable table)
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
		protected ProjWssInfoDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjWssInfoRow(ProjWssInfoRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjWssInfoRow AddProjWssInfoRow(Guid WSS_SERVER_UID, Guid PROJECT_UID, string PROJECT_WORKSPACE_URL, string PROJECT_ISSUES_URL, string PROJECT_RISKS_URL, string PROJECT_DOCUMENTS_URL, string PROJECT_WORKSPACE_NAME, string PROJECT_WORKSPACE_VSERVER_URL, string PROJECT_NAME, string PROJECT_COMMITMENTS_URL, int WSS_PWA_ADMIN_ROLE_ID, int WSS_PWA_PROJECT_MANAGER_ROLE_ID, int WSS_PWA_TEAM_MEMBER_ROLE_ID, int WSS_PWA_READER_ROLE_ID)
		{
			ProjWssInfoRow projWssInfoRow = (ProjWssInfoRow)NewRow();
			object[] itemArray = new object[14]
			{
				WSS_SERVER_UID, PROJECT_UID, PROJECT_WORKSPACE_URL, PROJECT_ISSUES_URL, PROJECT_RISKS_URL, PROJECT_DOCUMENTS_URL, PROJECT_WORKSPACE_NAME, PROJECT_WORKSPACE_VSERVER_URL, PROJECT_NAME, PROJECT_COMMITMENTS_URL,
				WSS_PWA_ADMIN_ROLE_ID, WSS_PWA_PROJECT_MANAGER_ROLE_ID, WSS_PWA_TEAM_MEMBER_ROLE_ID, WSS_PWA_READER_ROLE_ID
			};
			projWssInfoRow.ItemArray = itemArray;
			base.Rows.Add(projWssInfoRow);
			return projWssInfoRow;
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
			ProjWssInfoDataTable projWssInfoDataTable = (ProjWssInfoDataTable)base.Clone();
			projWssInfoDataTable.InitVars();
			return projWssInfoDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjWssInfoDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSS_SERVER_UID = base.Columns["WSS_SERVER_UID"];
			columnPROJECT_UID = base.Columns["PROJECT_UID"];
			columnPROJECT_WORKSPACE_URL = base.Columns["PROJECT_WORKSPACE_URL"];
			columnPROJECT_ISSUES_URL = base.Columns["PROJECT_ISSUES_URL"];
			columnPROJECT_RISKS_URL = base.Columns["PROJECT_RISKS_URL"];
			columnPROJECT_DOCUMENTS_URL = base.Columns["PROJECT_DOCUMENTS_URL"];
			columnPROJECT_WORKSPACE_NAME = base.Columns["PROJECT_WORKSPACE_NAME"];
			columnPROJECT_WORKSPACE_VSERVER_URL = base.Columns["PROJECT_WORKSPACE_VSERVER_URL"];
			columnPROJECT_NAME = base.Columns["PROJECT_NAME"];
			columnPROJECT_COMMITMENTS_URL = base.Columns["PROJECT_COMMITMENTS_URL"];
			columnWSS_PWA_ADMIN_ROLE_ID = base.Columns["WSS_PWA_ADMIN_ROLE_ID"];
			columnWSS_PWA_PROJECT_MANAGER_ROLE_ID = base.Columns["WSS_PWA_PROJECT_MANAGER_ROLE_ID"];
			columnWSS_PWA_TEAM_MEMBER_ROLE_ID = base.Columns["WSS_PWA_TEAM_MEMBER_ROLE_ID"];
			columnWSS_PWA_READER_ROLE_ID = base.Columns["WSS_PWA_READER_ROLE_ID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSS_SERVER_UID = new DataColumn("WSS_SERVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSS_SERVER_UID);
			columnPROJECT_UID = new DataColumn("PROJECT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_UID);
			columnPROJECT_WORKSPACE_URL = new DataColumn("PROJECT_WORKSPACE_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_WORKSPACE_URL);
			columnPROJECT_ISSUES_URL = new DataColumn("PROJECT_ISSUES_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_ISSUES_URL);
			columnPROJECT_RISKS_URL = new DataColumn("PROJECT_RISKS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_RISKS_URL);
			columnPROJECT_DOCUMENTS_URL = new DataColumn("PROJECT_DOCUMENTS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_DOCUMENTS_URL);
			columnPROJECT_WORKSPACE_NAME = new DataColumn("PROJECT_WORKSPACE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_WORKSPACE_NAME);
			columnPROJECT_WORKSPACE_VSERVER_URL = new DataColumn("PROJECT_WORKSPACE_VSERVER_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_WORKSPACE_VSERVER_URL);
			columnPROJECT_NAME = new DataColumn("PROJECT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_NAME);
			columnPROJECT_COMMITMENTS_URL = new DataColumn("PROJECT_COMMITMENTS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_COMMITMENTS_URL);
			columnWSS_PWA_ADMIN_ROLE_ID = new DataColumn("WSS_PWA_ADMIN_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWSS_PWA_ADMIN_ROLE_ID);
			columnWSS_PWA_PROJECT_MANAGER_ROLE_ID = new DataColumn("WSS_PWA_PROJECT_MANAGER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWSS_PWA_PROJECT_MANAGER_ROLE_ID);
			columnWSS_PWA_TEAM_MEMBER_ROLE_ID = new DataColumn("WSS_PWA_TEAM_MEMBER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWSS_PWA_TEAM_MEMBER_ROLE_ID);
			columnWSS_PWA_READER_ROLE_ID = new DataColumn("WSS_PWA_READER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWSS_PWA_READER_ROLE_ID);
			columnWSS_SERVER_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjWssInfoRow NewProjWssInfoRow()
		{
			return (ProjWssInfoRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjWssInfoRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjWssInfoRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjWssInfoRowChanged != null)
			{
				this.ProjWssInfoRowChanged(this, new ProjWssInfoRowChangeEvent((ProjWssInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjWssInfoRowChanging != null)
			{
				this.ProjWssInfoRowChanging(this, new ProjWssInfoRowChangeEvent((ProjWssInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjWssInfoRowDeleted != null)
			{
				this.ProjWssInfoRowDeleted(this, new ProjWssInfoRowChangeEvent((ProjWssInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjWssInfoRowDeleting != null)
			{
				this.ProjWssInfoRowDeleting(this, new ProjWssInfoRowChangeEvent((ProjWssInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjWssInfoRow(ProjWssInfoRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectWSSInfoDataSet projectWSSInfoDataSet = new ProjectWSSInfoDataSet();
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
			xmlSchemaAttribute.FixedValue = projectWSSInfoDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjWssInfoDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectWSSInfoDataSet.GetSchemaSerializable();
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

	public class ProjWssInfoRow : DataRow
	{
		private ProjWssInfoDataTable tableProjWssInfo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSS_SERVER_UID
		{
			get
			{
				return (Guid)base[tableProjWssInfo.WSS_SERVER_UIDColumn];
			}
			set
			{
				base[tableProjWssInfo.WSS_SERVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJECT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjWssInfo.PROJECT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_UID' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_WORKSPACE_URL
		{
			get
			{
				try
				{
					return (string)base[tableProjWssInfo.PROJECT_WORKSPACE_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_WORKSPACE_URL' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_WORKSPACE_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_ISSUES_URL
		{
			get
			{
				try
				{
					return (string)base[tableProjWssInfo.PROJECT_ISSUES_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_ISSUES_URL' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_ISSUES_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_RISKS_URL
		{
			get
			{
				try
				{
					return (string)base[tableProjWssInfo.PROJECT_RISKS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_RISKS_URL' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_RISKS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_DOCUMENTS_URL
		{
			get
			{
				try
				{
					return (string)base[tableProjWssInfo.PROJECT_DOCUMENTS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_DOCUMENTS_URL' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_DOCUMENTS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_WORKSPACE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjWssInfo.PROJECT_WORKSPACE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_WORKSPACE_NAME' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_WORKSPACE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_WORKSPACE_VSERVER_URL
		{
			get
			{
				try
				{
					return (string)base[tableProjWssInfo.PROJECT_WORKSPACE_VSERVER_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_WORKSPACE_VSERVER_URL' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_WORKSPACE_VSERVER_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjWssInfo.PROJECT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_NAME' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_COMMITMENTS_URL
		{
			get
			{
				try
				{
					return (string)base[tableProjWssInfo.PROJECT_COMMITMENTS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_COMMITMENTS_URL' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.PROJECT_COMMITMENTS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WSS_PWA_ADMIN_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjWssInfo.WSS_PWA_ADMIN_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_PWA_ADMIN_ROLE_ID' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.WSS_PWA_ADMIN_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WSS_PWA_PROJECT_MANAGER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjWssInfo.WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_PWA_PROJECT_MANAGER_ROLE_ID' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WSS_PWA_TEAM_MEMBER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjWssInfo.WSS_PWA_TEAM_MEMBER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_PWA_TEAM_MEMBER_ROLE_ID' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.WSS_PWA_TEAM_MEMBER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WSS_PWA_READER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjWssInfo.WSS_PWA_READER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_PWA_READER_ROLE_ID' in table 'ProjWssInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjWssInfo.WSS_PWA_READER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjWssInfoRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjWssInfo = (ProjWssInfoDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_UIDNull()
		{
			return IsNull(tableProjWssInfo.PROJECT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_UIDNull()
		{
			base[tableProjWssInfo.PROJECT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_WORKSPACE_URLNull()
		{
			return IsNull(tableProjWssInfo.PROJECT_WORKSPACE_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_WORKSPACE_URLNull()
		{
			base[tableProjWssInfo.PROJECT_WORKSPACE_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_ISSUES_URLNull()
		{
			return IsNull(tableProjWssInfo.PROJECT_ISSUES_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_ISSUES_URLNull()
		{
			base[tableProjWssInfo.PROJECT_ISSUES_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_RISKS_URLNull()
		{
			return IsNull(tableProjWssInfo.PROJECT_RISKS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_RISKS_URLNull()
		{
			base[tableProjWssInfo.PROJECT_RISKS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_DOCUMENTS_URLNull()
		{
			return IsNull(tableProjWssInfo.PROJECT_DOCUMENTS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_DOCUMENTS_URLNull()
		{
			base[tableProjWssInfo.PROJECT_DOCUMENTS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_WORKSPACE_NAMENull()
		{
			return IsNull(tableProjWssInfo.PROJECT_WORKSPACE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_WORKSPACE_NAMENull()
		{
			base[tableProjWssInfo.PROJECT_WORKSPACE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_WORKSPACE_VSERVER_URLNull()
		{
			return IsNull(tableProjWssInfo.PROJECT_WORKSPACE_VSERVER_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_WORKSPACE_VSERVER_URLNull()
		{
			base[tableProjWssInfo.PROJECT_WORKSPACE_VSERVER_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_NAMENull()
		{
			return IsNull(tableProjWssInfo.PROJECT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_NAMENull()
		{
			base[tableProjWssInfo.PROJECT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_COMMITMENTS_URLNull()
		{
			return IsNull(tableProjWssInfo.PROJECT_COMMITMENTS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_COMMITMENTS_URLNull()
		{
			base[tableProjWssInfo.PROJECT_COMMITMENTS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_PWA_ADMIN_ROLE_IDNull()
		{
			return IsNull(tableProjWssInfo.WSS_PWA_ADMIN_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_PWA_ADMIN_ROLE_IDNull()
		{
			base[tableProjWssInfo.WSS_PWA_ADMIN_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_PWA_PROJECT_MANAGER_ROLE_IDNull()
		{
			return IsNull(tableProjWssInfo.WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_PWA_PROJECT_MANAGER_ROLE_IDNull()
		{
			base[tableProjWssInfo.WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_PWA_TEAM_MEMBER_ROLE_IDNull()
		{
			return IsNull(tableProjWssInfo.WSS_PWA_TEAM_MEMBER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_PWA_TEAM_MEMBER_ROLE_IDNull()
		{
			base[tableProjWssInfo.WSS_PWA_TEAM_MEMBER_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_PWA_READER_ROLE_IDNull()
		{
			return IsNull(tableProjWssInfo.WSS_PWA_READER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_PWA_READER_ROLE_IDNull()
		{
			base[tableProjWssInfo.WSS_PWA_READER_ROLE_IDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjWssInfoRowChangeEvent : EventArgs
	{
		private ProjWssInfoRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjWssInfoRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjWssInfoRowChangeEvent(ProjWssInfoRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ProjWssInfoDataTable tableProjWssInfo;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjWssInfoDataTable ProjWssInfo => tableProjWssInfo;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjWssInfo, "WSS_SERVER_UID", "WSS_PWA_READER_ROLE_ID", "WSS_PWA_TEAM_MEMBER_ROLE_ID", "PROJECT_ISSUES_URL", "PROJECT_UID", "PROJECT_NAME", "PROJECT_RISKS_URL", "WSS_PWA_PROJECT_MANAGER_ROLE_ID", "PROJECT_WORKSPACE_URL", "PROJECT_WORKSPACE_NAME", "PROJECT_DOCUMENTS_URL", "WSS_PWA_ADMIN_ROLE_ID", "PROJECT_COMMITMENTS_URL", "PROJECT_WORKSPACE_VSERVER_URL");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectWSSInfoDataSet()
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
	protected ProjectWSSInfoDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ProjWssInfo"] != null)
			{
				base.Tables.Add(new ProjWssInfoDataTable(dataSet.Tables["ProjWssInfo"]));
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
		ProjectWSSInfoDataSet projectWSSInfoDataSet = (ProjectWSSInfoDataSet)base.Clone();
		projectWSSInfoDataSet.InitVars();
		projectWSSInfoDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return projectWSSInfoDataSet;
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
			if (dataSet.Tables["ProjWssInfo"] != null)
			{
				base.Tables.Add(new ProjWssInfoDataTable(dataSet.Tables["ProjWssInfo"]));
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
		tableProjWssInfo = (ProjWssInfoDataTable)base.Tables["ProjWssInfo"];
		if (initTable && tableProjWssInfo != null)
		{
			tableProjWssInfo.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ProjectWSSInfoDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ProjectWSSInfoDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableProjWssInfo = new ProjWssInfoDataTable();
		base.Tables.Add(tableProjWssInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjWssInfo()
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
		ProjectWSSInfoDataSet projectWSSInfoDataSet = new ProjectWSSInfoDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = projectWSSInfoDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = projectWSSInfoDataSet.GetSchemaSerializable();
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
