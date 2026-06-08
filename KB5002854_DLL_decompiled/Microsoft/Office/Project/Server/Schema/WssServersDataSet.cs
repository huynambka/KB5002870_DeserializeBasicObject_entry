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
[XmlRoot("WssServersDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class WssServersDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WssServersRowChangeEventHandler(object sender, WssServersRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WssServersDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWSTS_SERVER_UID;

		private DataColumn columnWSTS_SERVER_NAME;

		private DataColumn columnWSTS_SERVER_WEB_PORT;

		private DataColumn columnWSTS_SERVER_ADMIN_PORT;

		private DataColumn columnWSTS_WEB_PORT_IS_SSL;

		private DataColumn columnWSTS_ADMIN_PORT_IS_SSL;

		private DataColumn columnWSTS_MANAGED_PATH;

		private DataColumn columnWSTS_EXTRANET_SERVER_NAME;

		private DataColumn columnWSTS_ADMIN_SERVER_NAME;

		private DataColumn columnWSTS_NETBIOS_SERVER_NAME;

		private DataColumn columnWSS_SERVER_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_SERVER_UIDColumn => columnWSTS_SERVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_SERVER_NAMEColumn => columnWSTS_SERVER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_SERVER_WEB_PORTColumn => columnWSTS_SERVER_WEB_PORT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_SERVER_ADMIN_PORTColumn => columnWSTS_SERVER_ADMIN_PORT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_WEB_PORT_IS_SSLColumn => columnWSTS_WEB_PORT_IS_SSL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_ADMIN_PORT_IS_SSLColumn => columnWSTS_ADMIN_PORT_IS_SSL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_MANAGED_PATHColumn => columnWSTS_MANAGED_PATH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_EXTRANET_SERVER_NAMEColumn => columnWSTS_EXTRANET_SERVER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_ADMIN_SERVER_NAMEColumn => columnWSTS_ADMIN_SERVER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_NETBIOS_SERVER_NAMEColumn => columnWSTS_NETBIOS_SERVER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_SERVER_URLColumn => columnWSS_SERVER_URL;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssServersRow this[int index] => (WssServersRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WssServersRowChangeEventHandler WssServersRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WssServersRowChangeEventHandler WssServersRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WssServersRowChangeEventHandler WssServersRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WssServersRowChangeEventHandler WssServersRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssServersDataTable()
		{
			base.TableName = "WssServers";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WssServersDataTable(DataTable table)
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
		protected WssServersDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWssServersRow(WssServersRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssServersRow AddWssServersRow(Guid WSTS_SERVER_UID, string WSTS_SERVER_NAME, int WSTS_SERVER_WEB_PORT, int WSTS_SERVER_ADMIN_PORT, byte WSTS_WEB_PORT_IS_SSL, byte WSTS_ADMIN_PORT_IS_SSL, string WSTS_MANAGED_PATH, string WSTS_EXTRANET_SERVER_NAME, string WSTS_ADMIN_SERVER_NAME, string WSTS_NETBIOS_SERVER_NAME, string WSS_SERVER_URL)
		{
			WssServersRow wssServersRow = (WssServersRow)NewRow();
			object[] itemArray = new object[11]
			{
				WSTS_SERVER_UID, WSTS_SERVER_NAME, WSTS_SERVER_WEB_PORT, WSTS_SERVER_ADMIN_PORT, WSTS_WEB_PORT_IS_SSL, WSTS_ADMIN_PORT_IS_SSL, WSTS_MANAGED_PATH, WSTS_EXTRANET_SERVER_NAME, WSTS_ADMIN_SERVER_NAME, WSTS_NETBIOS_SERVER_NAME,
				WSS_SERVER_URL
			};
			wssServersRow.ItemArray = itemArray;
			base.Rows.Add(wssServersRow);
			return wssServersRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssServersRow FindByWSTS_SERVER_UID(Guid WSTS_SERVER_UID)
		{
			return (WssServersRow)base.Rows.Find(new object[1] { WSTS_SERVER_UID });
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
			WssServersDataTable wssServersDataTable = (WssServersDataTable)base.Clone();
			wssServersDataTable.InitVars();
			return wssServersDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WssServersDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWSTS_SERVER_UID = base.Columns["WSTS_SERVER_UID"];
			columnWSTS_SERVER_NAME = base.Columns["WSTS_SERVER_NAME"];
			columnWSTS_SERVER_WEB_PORT = base.Columns["WSTS_SERVER_WEB_PORT"];
			columnWSTS_SERVER_ADMIN_PORT = base.Columns["WSTS_SERVER_ADMIN_PORT"];
			columnWSTS_WEB_PORT_IS_SSL = base.Columns["WSTS_WEB_PORT_IS_SSL"];
			columnWSTS_ADMIN_PORT_IS_SSL = base.Columns["WSTS_ADMIN_PORT_IS_SSL"];
			columnWSTS_MANAGED_PATH = base.Columns["WSTS_MANAGED_PATH"];
			columnWSTS_EXTRANET_SERVER_NAME = base.Columns["WSTS_EXTRANET_SERVER_NAME"];
			columnWSTS_ADMIN_SERVER_NAME = base.Columns["WSTS_ADMIN_SERVER_NAME"];
			columnWSTS_NETBIOS_SERVER_NAME = base.Columns["WSTS_NETBIOS_SERVER_NAME"];
			columnWSS_SERVER_URL = base.Columns["WSS_SERVER_URL"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWSTS_SERVER_UID = new DataColumn("WSTS_SERVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSTS_SERVER_UID);
			columnWSTS_SERVER_NAME = new DataColumn("WSTS_SERVER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSTS_SERVER_NAME);
			columnWSTS_SERVER_WEB_PORT = new DataColumn("WSTS_SERVER_WEB_PORT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWSTS_SERVER_WEB_PORT);
			columnWSTS_SERVER_ADMIN_PORT = new DataColumn("WSTS_SERVER_ADMIN_PORT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWSTS_SERVER_ADMIN_PORT);
			columnWSTS_WEB_PORT_IS_SSL = new DataColumn("WSTS_WEB_PORT_IS_SSL", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWSTS_WEB_PORT_IS_SSL);
			columnWSTS_ADMIN_PORT_IS_SSL = new DataColumn("WSTS_ADMIN_PORT_IS_SSL", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWSTS_ADMIN_PORT_IS_SSL);
			columnWSTS_MANAGED_PATH = new DataColumn("WSTS_MANAGED_PATH", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSTS_MANAGED_PATH);
			columnWSTS_EXTRANET_SERVER_NAME = new DataColumn("WSTS_EXTRANET_SERVER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSTS_EXTRANET_SERVER_NAME);
			columnWSTS_ADMIN_SERVER_NAME = new DataColumn("WSTS_ADMIN_SERVER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSTS_ADMIN_SERVER_NAME);
			columnWSTS_NETBIOS_SERVER_NAME = new DataColumn("WSTS_NETBIOS_SERVER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSTS_NETBIOS_SERVER_NAME);
			columnWSS_SERVER_URL = new DataColumn("WSS_SERVER_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSS_SERVER_URL);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnWSTS_SERVER_UID }, isPrimaryKey: true));
			columnWSTS_SERVER_UID.AllowDBNull = false;
			columnWSTS_SERVER_UID.Unique = true;
			columnWSTS_SERVER_WEB_PORT.AllowDBNull = false;
			columnWSTS_SERVER_ADMIN_PORT.AllowDBNull = false;
			columnWSTS_WEB_PORT_IS_SSL.AllowDBNull = false;
			columnWSTS_ADMIN_PORT_IS_SSL.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssServersRow NewWssServersRow()
		{
			return (WssServersRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WssServersRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WssServersRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WssServersRowChanged != null)
			{
				this.WssServersRowChanged(this, new WssServersRowChangeEvent((WssServersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WssServersRowChanging != null)
			{
				this.WssServersRowChanging(this, new WssServersRowChangeEvent((WssServersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WssServersRowDeleted != null)
			{
				this.WssServersRowDeleted(this, new WssServersRowChangeEvent((WssServersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WssServersRowDeleting != null)
			{
				this.WssServersRowDeleting(this, new WssServersRowChangeEvent((WssServersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWssServersRow(WssServersRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WssServersDataSet wssServersDataSet = new WssServersDataSet();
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
			xmlSchemaAttribute.FixedValue = wssServersDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WssServersDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = wssServersDataSet.GetSchemaSerializable();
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

	public class WssServersRow : DataRow
	{
		private WssServersDataTable tableWssServers;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSTS_SERVER_UID
		{
			get
			{
				return (Guid)base[tableWssServers.WSTS_SERVER_UIDColumn];
			}
			set
			{
				base[tableWssServers.WSTS_SERVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSTS_SERVER_NAME
		{
			get
			{
				try
				{
					return (string)base[tableWssServers.WSTS_SERVER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSTS_SERVER_NAME' in table 'WssServers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssServers.WSTS_SERVER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WSTS_SERVER_WEB_PORT
		{
			get
			{
				return (int)base[tableWssServers.WSTS_SERVER_WEB_PORTColumn];
			}
			set
			{
				base[tableWssServers.WSTS_SERVER_WEB_PORTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WSTS_SERVER_ADMIN_PORT
		{
			get
			{
				return (int)base[tableWssServers.WSTS_SERVER_ADMIN_PORTColumn];
			}
			set
			{
				base[tableWssServers.WSTS_SERVER_ADMIN_PORTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WSTS_WEB_PORT_IS_SSL
		{
			get
			{
				return (byte)base[tableWssServers.WSTS_WEB_PORT_IS_SSLColumn];
			}
			set
			{
				base[tableWssServers.WSTS_WEB_PORT_IS_SSLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WSTS_ADMIN_PORT_IS_SSL
		{
			get
			{
				return (byte)base[tableWssServers.WSTS_ADMIN_PORT_IS_SSLColumn];
			}
			set
			{
				base[tableWssServers.WSTS_ADMIN_PORT_IS_SSLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSTS_MANAGED_PATH
		{
			get
			{
				try
				{
					return (string)base[tableWssServers.WSTS_MANAGED_PATHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSTS_MANAGED_PATH' in table 'WssServers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssServers.WSTS_MANAGED_PATHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSTS_EXTRANET_SERVER_NAME
		{
			get
			{
				try
				{
					return (string)base[tableWssServers.WSTS_EXTRANET_SERVER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSTS_EXTRANET_SERVER_NAME' in table 'WssServers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssServers.WSTS_EXTRANET_SERVER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSTS_ADMIN_SERVER_NAME
		{
			get
			{
				try
				{
					return (string)base[tableWssServers.WSTS_ADMIN_SERVER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSTS_ADMIN_SERVER_NAME' in table 'WssServers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssServers.WSTS_ADMIN_SERVER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSTS_NETBIOS_SERVER_NAME
		{
			get
			{
				try
				{
					return (string)base[tableWssServers.WSTS_NETBIOS_SERVER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSTS_NETBIOS_SERVER_NAME' in table 'WssServers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssServers.WSTS_NETBIOS_SERVER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSS_SERVER_URL
		{
			get
			{
				try
				{
					return (string)base[tableWssServers.WSS_SERVER_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_SERVER_URL' in table 'WssServers' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWssServers.WSS_SERVER_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WssServersRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWssServers = (WssServersDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSTS_SERVER_NAMENull()
		{
			return IsNull(tableWssServers.WSTS_SERVER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSTS_SERVER_NAMENull()
		{
			base[tableWssServers.WSTS_SERVER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSTS_MANAGED_PATHNull()
		{
			return IsNull(tableWssServers.WSTS_MANAGED_PATHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSTS_MANAGED_PATHNull()
		{
			base[tableWssServers.WSTS_MANAGED_PATHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSTS_EXTRANET_SERVER_NAMENull()
		{
			return IsNull(tableWssServers.WSTS_EXTRANET_SERVER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSTS_EXTRANET_SERVER_NAMENull()
		{
			base[tableWssServers.WSTS_EXTRANET_SERVER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSTS_ADMIN_SERVER_NAMENull()
		{
			return IsNull(tableWssServers.WSTS_ADMIN_SERVER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSTS_ADMIN_SERVER_NAMENull()
		{
			base[tableWssServers.WSTS_ADMIN_SERVER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSTS_NETBIOS_SERVER_NAMENull()
		{
			return IsNull(tableWssServers.WSTS_NETBIOS_SERVER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSTS_NETBIOS_SERVER_NAMENull()
		{
			base[tableWssServers.WSTS_NETBIOS_SERVER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_SERVER_URLNull()
		{
			return IsNull(tableWssServers.WSS_SERVER_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_SERVER_URLNull()
		{
			base[tableWssServers.WSS_SERVER_URLColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WssServersRowChangeEvent : EventArgs
	{
		private WssServersRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssServersRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WssServersRowChangeEvent(WssServersRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WssServersDataTable tableWssServers;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WssServersDataTable WssServers => tableWssServers;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WssServers, "WSTS_SERVER_UID", "WSTS_MANAGED_PATH", "WSTS_SERVER_ADMIN_PORT", "WSTS_SERVER_WEB_PORT", "WSTS_SERVER_NAME", "WSS_SERVER_URL", "WSTS_ADMIN_PORT_IS_SSL", "WSTS_NETBIOS_SERVER_NAME", "WSTS_WEB_PORT_IS_SSL", "WSTS_EXTRANET_SERVER_NAME", "WSTS_ADMIN_SERVER_NAME");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WssServersDataSet()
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
	protected WssServersDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["WssServers"] != null)
			{
				base.Tables.Add(new WssServersDataTable(dataSet.Tables["WssServers"]));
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
		WssServersDataSet wssServersDataSet = (WssServersDataSet)base.Clone();
		wssServersDataSet.InitVars();
		wssServersDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return wssServersDataSet;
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
			if (dataSet.Tables["WssServers"] != null)
			{
				base.Tables.Add(new WssServersDataTable(dataSet.Tables["WssServers"]));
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
		tableWssServers = (WssServersDataTable)base.Tables["WssServers"];
		if (initTable && tableWssServers != null)
		{
			tableWssServers.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "WssServersDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WssServersDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWssServers = new WssServersDataTable();
		base.Tables.Add(tableWssServers);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWssServers()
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
		WssServersDataSet wssServersDataSet = new WssServersDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = wssServersDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = wssServersDataSet.GetSchemaSerializable();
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
