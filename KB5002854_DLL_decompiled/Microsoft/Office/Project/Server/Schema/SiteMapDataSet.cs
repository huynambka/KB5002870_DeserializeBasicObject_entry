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
[XmlRoot("SiteMapDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class SiteMapDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SiteMapRowChangeEventHandler(object sender, SiteMapRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SiteMapConfigRowChangeEventHandler(object sender, SiteMapConfigRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SiteMapDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSM_UID;

		private DataColumn columnSM_PARENT_UID;

		private DataColumn columnSM_TITLE;

		private DataColumn columnSM_URL;

		private DataColumn columnSM_TYPE;

		private DataColumn columnSM_ORDER;

		private DataColumn columnSM_DEFAULT;

		private DataColumn columnSM_CUSTOM_URL;

		private DataColumn columnSM_CUSTOM_TITLE;

		private DataColumn columnSM_HELP_ID;

		private DataColumn columnSM_HIDDEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_UIDColumn => columnSM_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_PARENT_UIDColumn => columnSM_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_TITLEColumn => columnSM_TITLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_URLColumn => columnSM_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_TYPEColumn => columnSM_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_ORDERColumn => columnSM_ORDER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_DEFAULTColumn => columnSM_DEFAULT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_CUSTOM_URLColumn => columnSM_CUSTOM_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_CUSTOM_TITLEColumn => columnSM_CUSTOM_TITLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_HELP_IDColumn => columnSM_HELP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SM_HIDDENColumn => columnSM_HIDDEN;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapRow this[int index] => (SiteMapRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SiteMapRowChangeEventHandler SiteMapRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SiteMapRowChangeEventHandler SiteMapRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SiteMapRowChangeEventHandler SiteMapRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SiteMapRowChangeEventHandler SiteMapRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapDataTable()
		{
			base.TableName = "SiteMap";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SiteMapDataTable(DataTable table)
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
		protected SiteMapDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSiteMapRow(SiteMapRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapRow AddSiteMapRow(Guid SM_UID, Guid SM_PARENT_UID, string SM_TITLE, string SM_URL, byte SM_TYPE, int SM_ORDER, bool SM_DEFAULT, string SM_CUSTOM_URL, string SM_CUSTOM_TITLE, string SM_HELP_ID, bool SM_HIDDEN)
		{
			SiteMapRow siteMapRow = (SiteMapRow)NewRow();
			object[] itemArray = new object[11]
			{
				SM_UID, SM_PARENT_UID, SM_TITLE, SM_URL, SM_TYPE, SM_ORDER, SM_DEFAULT, SM_CUSTOM_URL, SM_CUSTOM_TITLE, SM_HELP_ID,
				SM_HIDDEN
			};
			siteMapRow.ItemArray = itemArray;
			base.Rows.Add(siteMapRow);
			return siteMapRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapRow FindBySM_UIDSM_TYPE(Guid SM_UID, byte SM_TYPE)
		{
			return (SiteMapRow)base.Rows.Find(new object[2] { SM_UID, SM_TYPE });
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
			SiteMapDataTable siteMapDataTable = (SiteMapDataTable)base.Clone();
			siteMapDataTable.InitVars();
			return siteMapDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SiteMapDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSM_UID = base.Columns["SM_UID"];
			columnSM_PARENT_UID = base.Columns["SM_PARENT_UID"];
			columnSM_TITLE = base.Columns["SM_TITLE"];
			columnSM_URL = base.Columns["SM_URL"];
			columnSM_TYPE = base.Columns["SM_TYPE"];
			columnSM_ORDER = base.Columns["SM_ORDER"];
			columnSM_DEFAULT = base.Columns["SM_DEFAULT"];
			columnSM_CUSTOM_URL = base.Columns["SM_CUSTOM_URL"];
			columnSM_CUSTOM_TITLE = base.Columns["SM_CUSTOM_TITLE"];
			columnSM_HELP_ID = base.Columns["SM_HELP_ID"];
			columnSM_HIDDEN = base.Columns["SM_HIDDEN"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSM_UID = new DataColumn("SM_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSM_UID);
			columnSM_PARENT_UID = new DataColumn("SM_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSM_PARENT_UID);
			columnSM_TITLE = new DataColumn("SM_TITLE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSM_TITLE);
			columnSM_URL = new DataColumn("SM_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSM_URL);
			columnSM_TYPE = new DataColumn("SM_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnSM_TYPE);
			columnSM_ORDER = new DataColumn("SM_ORDER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSM_ORDER);
			columnSM_DEFAULT = new DataColumn("SM_DEFAULT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSM_DEFAULT);
			columnSM_CUSTOM_URL = new DataColumn("SM_CUSTOM_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSM_CUSTOM_URL);
			columnSM_CUSTOM_TITLE = new DataColumn("SM_CUSTOM_TITLE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSM_CUSTOM_TITLE);
			columnSM_HELP_ID = new DataColumn("SM_HELP_ID", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSM_HELP_ID);
			columnSM_HIDDEN = new DataColumn("SM_HIDDEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSM_HIDDEN);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnSM_UID, columnSM_TYPE }, isPrimaryKey: true));
			columnSM_UID.AllowDBNull = false;
			columnSM_PARENT_UID.AllowDBNull = false;
			columnSM_TYPE.AllowDBNull = false;
			columnSM_ORDER.AllowDBNull = false;
			columnSM_DEFAULT.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapRow NewSiteMapRow()
		{
			return (SiteMapRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SiteMapRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SiteMapRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SiteMapRowChanged != null)
			{
				this.SiteMapRowChanged(this, new SiteMapRowChangeEvent((SiteMapRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SiteMapRowChanging != null)
			{
				this.SiteMapRowChanging(this, new SiteMapRowChangeEvent((SiteMapRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SiteMapRowDeleted != null)
			{
				this.SiteMapRowDeleted(this, new SiteMapRowChangeEvent((SiteMapRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SiteMapRowDeleting != null)
			{
				this.SiteMapRowDeleting(this, new SiteMapRowChangeEvent((SiteMapRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSiteMapRow(SiteMapRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SiteMapDataSet siteMapDataSet = new SiteMapDataSet();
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
			xmlSchemaAttribute.FixedValue = siteMapDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SiteMapDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = siteMapDataSet.GetSchemaSerializable();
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
	public class SiteMapConfigDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWADMIN_SITEMAP_CACHE_VERSION;

		private DataColumn columnWADMIN_ALWAYS_EXPAND_NAV_LINKS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SITEMAP_CACHE_VERSIONColumn => columnWADMIN_SITEMAP_CACHE_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn => columnWADMIN_ALWAYS_EXPAND_NAV_LINKS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapConfigRow this[int index] => (SiteMapConfigRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SiteMapConfigRowChangeEventHandler SiteMapConfigRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SiteMapConfigRowChangeEventHandler SiteMapConfigRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SiteMapConfigRowChangeEventHandler SiteMapConfigRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SiteMapConfigRowChangeEventHandler SiteMapConfigRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapConfigDataTable()
		{
			base.TableName = "SiteMapConfig";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SiteMapConfigDataTable(DataTable table)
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
		protected SiteMapConfigDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSiteMapConfigRow(SiteMapConfigRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapConfigRow AddSiteMapConfigRow(Guid WADMIN_SITEMAP_CACHE_VERSION, bool WADMIN_ALWAYS_EXPAND_NAV_LINKS)
		{
			SiteMapConfigRow siteMapConfigRow = (SiteMapConfigRow)NewRow();
			object[] itemArray = new object[2] { WADMIN_SITEMAP_CACHE_VERSION, WADMIN_ALWAYS_EXPAND_NAV_LINKS };
			siteMapConfigRow.ItemArray = itemArray;
			base.Rows.Add(siteMapConfigRow);
			return siteMapConfigRow;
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
			SiteMapConfigDataTable siteMapConfigDataTable = (SiteMapConfigDataTable)base.Clone();
			siteMapConfigDataTable.InitVars();
			return siteMapConfigDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SiteMapConfigDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWADMIN_SITEMAP_CACHE_VERSION = base.Columns["WADMIN_SITEMAP_CACHE_VERSION"];
			columnWADMIN_ALWAYS_EXPAND_NAV_LINKS = base.Columns["WADMIN_ALWAYS_EXPAND_NAV_LINKS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWADMIN_SITEMAP_CACHE_VERSION = new DataColumn("WADMIN_SITEMAP_CACHE_VERSION", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SITEMAP_CACHE_VERSION);
			columnWADMIN_ALWAYS_EXPAND_NAV_LINKS = new DataColumn("WADMIN_ALWAYS_EXPAND_NAV_LINKS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ALWAYS_EXPAND_NAV_LINKS);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapConfigRow NewSiteMapConfigRow()
		{
			return (SiteMapConfigRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SiteMapConfigRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SiteMapConfigRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SiteMapConfigRowChanged != null)
			{
				this.SiteMapConfigRowChanged(this, new SiteMapConfigRowChangeEvent((SiteMapConfigRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SiteMapConfigRowChanging != null)
			{
				this.SiteMapConfigRowChanging(this, new SiteMapConfigRowChangeEvent((SiteMapConfigRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SiteMapConfigRowDeleted != null)
			{
				this.SiteMapConfigRowDeleted(this, new SiteMapConfigRowChangeEvent((SiteMapConfigRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SiteMapConfigRowDeleting != null)
			{
				this.SiteMapConfigRowDeleting(this, new SiteMapConfigRowChangeEvent((SiteMapConfigRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSiteMapConfigRow(SiteMapConfigRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			SiteMapDataSet siteMapDataSet = new SiteMapDataSet();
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
			xmlSchemaAttribute.FixedValue = siteMapDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SiteMapConfigDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = siteMapDataSet.GetSchemaSerializable();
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

	public class SiteMapRow : DataRow
	{
		private SiteMapDataTable tableSiteMap;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SM_UID
		{
			get
			{
				return (Guid)base[tableSiteMap.SM_UIDColumn];
			}
			set
			{
				base[tableSiteMap.SM_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SM_PARENT_UID
		{
			get
			{
				return (Guid)base[tableSiteMap.SM_PARENT_UIDColumn];
			}
			set
			{
				base[tableSiteMap.SM_PARENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SM_TITLE
		{
			get
			{
				try
				{
					return (string)base[tableSiteMap.SM_TITLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SM_TITLE' in table 'SiteMap' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSiteMap.SM_TITLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SM_URL
		{
			get
			{
				try
				{
					return (string)base[tableSiteMap.SM_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SM_URL' in table 'SiteMap' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSiteMap.SM_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte SM_TYPE
		{
			get
			{
				return (byte)base[tableSiteMap.SM_TYPEColumn];
			}
			set
			{
				base[tableSiteMap.SM_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int SM_ORDER
		{
			get
			{
				return (int)base[tableSiteMap.SM_ORDERColumn];
			}
			set
			{
				base[tableSiteMap.SM_ORDERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SM_DEFAULT
		{
			get
			{
				return (bool)base[tableSiteMap.SM_DEFAULTColumn];
			}
			set
			{
				base[tableSiteMap.SM_DEFAULTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SM_CUSTOM_URL
		{
			get
			{
				try
				{
					return (string)base[tableSiteMap.SM_CUSTOM_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SM_CUSTOM_URL' in table 'SiteMap' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSiteMap.SM_CUSTOM_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SM_CUSTOM_TITLE
		{
			get
			{
				try
				{
					return (string)base[tableSiteMap.SM_CUSTOM_TITLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SM_CUSTOM_TITLE' in table 'SiteMap' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSiteMap.SM_CUSTOM_TITLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SM_HELP_ID
		{
			get
			{
				try
				{
					return (string)base[tableSiteMap.SM_HELP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SM_HELP_ID' in table 'SiteMap' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSiteMap.SM_HELP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SM_HIDDEN
		{
			get
			{
				try
				{
					return (bool)base[tableSiteMap.SM_HIDDENColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SM_HIDDEN' in table 'SiteMap' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSiteMap.SM_HIDDENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SiteMapRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSiteMap = (SiteMapDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSM_TITLENull()
		{
			return IsNull(tableSiteMap.SM_TITLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSM_TITLENull()
		{
			base[tableSiteMap.SM_TITLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSM_URLNull()
		{
			return IsNull(tableSiteMap.SM_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSM_URLNull()
		{
			base[tableSiteMap.SM_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSM_CUSTOM_URLNull()
		{
			return IsNull(tableSiteMap.SM_CUSTOM_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSM_CUSTOM_URLNull()
		{
			base[tableSiteMap.SM_CUSTOM_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSM_CUSTOM_TITLENull()
		{
			return IsNull(tableSiteMap.SM_CUSTOM_TITLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSM_CUSTOM_TITLENull()
		{
			base[tableSiteMap.SM_CUSTOM_TITLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSM_HELP_IDNull()
		{
			return IsNull(tableSiteMap.SM_HELP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSM_HELP_IDNull()
		{
			base[tableSiteMap.SM_HELP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSM_HIDDENNull()
		{
			return IsNull(tableSiteMap.SM_HIDDENColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSM_HIDDENNull()
		{
			base[tableSiteMap.SM_HIDDENColumn] = Convert.DBNull;
		}
	}

	public class SiteMapConfigRow : DataRow
	{
		private SiteMapConfigDataTable tableSiteMapConfig;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_SITEMAP_CACHE_VERSION
		{
			get
			{
				try
				{
					return (Guid)base[tableSiteMapConfig.WADMIN_SITEMAP_CACHE_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SITEMAP_CACHE_VERSION' in table 'SiteMapConfig' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSiteMapConfig.WADMIN_SITEMAP_CACHE_VERSIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_ALWAYS_EXPAND_NAV_LINKS
		{
			get
			{
				try
				{
					return (bool)base[tableSiteMapConfig.WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_ALWAYS_EXPAND_NAV_LINKS' in table 'SiteMapConfig' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSiteMapConfig.WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SiteMapConfigRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSiteMapConfig = (SiteMapConfigDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SITEMAP_CACHE_VERSIONNull()
		{
			return IsNull(tableSiteMapConfig.WADMIN_SITEMAP_CACHE_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SITEMAP_CACHE_VERSIONNull()
		{
			base[tableSiteMapConfig.WADMIN_SITEMAP_CACHE_VERSIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_ALWAYS_EXPAND_NAV_LINKSNull()
		{
			return IsNull(tableSiteMapConfig.WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_ALWAYS_EXPAND_NAV_LINKSNull()
		{
			base[tableSiteMapConfig.WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SiteMapRowChangeEvent : EventArgs
	{
		private SiteMapRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapRowChangeEvent(SiteMapRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SiteMapConfigRowChangeEvent : EventArgs
	{
		private SiteMapConfigRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapConfigRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SiteMapConfigRowChangeEvent(SiteMapConfigRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private SiteMapDataTable tableSiteMap;

	private SiteMapConfigDataTable tableSiteMapConfig;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SiteMapDataTable SiteMap => tableSiteMap;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SiteMapConfigDataTable SiteMapConfig => tableSiteMapConfig;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SiteMapConfig, "WADMIN_SITEMAP_CACHE_VERSION", "WADMIN_ALWAYS_EXPAND_NAV_LINKS");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SiteMap, "SM_TITLE", "SM_URL", "SM_CUSTOM_TITLE", "SM_CUSTOM_URL", "SM_UID", "SM_HELP_ID", "SM_DEFAULT", "SM_TYPE", "SM_ORDER", "SM_HIDDEN", "SM_PARENT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SiteMapDataSet()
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
	protected SiteMapDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["SiteMap"] != null)
			{
				base.Tables.Add(new SiteMapDataTable(dataSet.Tables["SiteMap"]));
			}
			if (dataSet.Tables["SiteMapConfig"] != null)
			{
				base.Tables.Add(new SiteMapConfigDataTable(dataSet.Tables["SiteMapConfig"]));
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
		SiteMapDataSet siteMapDataSet = (SiteMapDataSet)base.Clone();
		siteMapDataSet.InitVars();
		siteMapDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return siteMapDataSet;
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
			if (dataSet.Tables["SiteMap"] != null)
			{
				base.Tables.Add(new SiteMapDataTable(dataSet.Tables["SiteMap"]));
			}
			if (dataSet.Tables["SiteMapConfig"] != null)
			{
				base.Tables.Add(new SiteMapConfigDataTable(dataSet.Tables["SiteMapConfig"]));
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
		tableSiteMap = (SiteMapDataTable)base.Tables["SiteMap"];
		if (initTable && tableSiteMap != null)
		{
			tableSiteMap.InitVars();
		}
		tableSiteMapConfig = (SiteMapConfigDataTable)base.Tables["SiteMapConfig"];
		if (initTable && tableSiteMapConfig != null)
		{
			tableSiteMapConfig.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "SiteMapDataSet";
		base.Prefix = "";
		base.Namespace = "http://microsoft.office.project.server/SiteMapDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSiteMap = new SiteMapDataTable();
		base.Tables.Add(tableSiteMap);
		tableSiteMapConfig = new SiteMapConfigDataTable();
		base.Tables.Add(tableSiteMapConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSiteMap()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSiteMapConfig()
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
		SiteMapDataSet siteMapDataSet = new SiteMapDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = siteMapDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = siteMapDataSet.GetSchemaSerializable();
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
