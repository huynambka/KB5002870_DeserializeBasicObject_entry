using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Globalization;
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
[XmlRoot("PortfolioModelerDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class PortfolioModelerDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PortfolioModelRowChangeEventHandler(object sender, PortfolioModelRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PortfolioModelUserRowChangeEventHandler(object sender, PortfolioModelUserRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PortfolioModelProjectRowChangeEventHandler(object sender, PortfolioModelProjectRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PortfolioModelModelProjectRowChangeEventHandler(object sender, PortfolioModelModelProjectRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PortfolioModelResourceRowChangeEventHandler(object sender, PortfolioModelResourceRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PortfolioModelModelResourceRowChangeEventHandler(object sender, PortfolioModelModelResourceRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class PortfolioModelDataTable : DataTable, IEnumerable
	{
		private DataColumn columnModelUID;

		private DataColumn columnModName;

		private DataColumn columnModParentUID;

		private DataColumn columnModVersion;

		private DataColumn columnModLastRefreshDate;

		private DataColumn columnModCheckedOutByUID;

		private DataColumn columnModCreatedByUID;

		private DataColumn columnModCreatedDate;

		private DataColumn columnModLastUpdatedByUID;

		private DataColumn columnModLastUpdatedDate;

		private DataColumn columnModResourcePoolOption;

		private DataColumn columnModSchedulingEngineBLOB;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelUIDColumn => columnModelUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModNameColumn => columnModName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModParentUIDColumn => columnModParentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModVersionColumn => columnModVersion;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModLastRefreshDateColumn => columnModLastRefreshDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModCheckedOutByUIDColumn => columnModCheckedOutByUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModCreatedByUIDColumn => columnModCreatedByUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModCreatedDateColumn => columnModCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModLastUpdatedByUIDColumn => columnModLastUpdatedByUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModLastUpdatedDateColumn => columnModLastUpdatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModResourcePoolOptionColumn => columnModResourcePoolOption;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModSchedulingEngineBLOBColumn => columnModSchedulingEngineBLOB;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelRow this[int index] => (PortfolioModelRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelRowChangeEventHandler PortfolioModelRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelRowChangeEventHandler PortfolioModelRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelRowChangeEventHandler PortfolioModelRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelRowChangeEventHandler PortfolioModelRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelDataTable()
		{
			base.TableName = "PortfolioModel";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelDataTable(DataTable table)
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
		protected PortfolioModelDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPortfolioModelRow(PortfolioModelRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelRow AddPortfolioModelRow(Guid ModelUID, string ModName, Guid ModParentUID, string ModVersion, DateTime ModLastRefreshDate, Guid ModCheckedOutByUID, Guid ModCreatedByUID, DateTime ModCreatedDate, Guid ModLastUpdatedByUID, DateTime ModLastUpdatedDate, string ModResourcePoolOption, byte[] ModSchedulingEngineBLOB)
		{
			PortfolioModelRow portfolioModelRow = (PortfolioModelRow)NewRow();
			object[] itemArray = new object[12]
			{
				ModelUID, ModName, ModParentUID, ModVersion, ModLastRefreshDate, ModCheckedOutByUID, ModCreatedByUID, ModCreatedDate, ModLastUpdatedByUID, ModLastUpdatedDate,
				ModResourcePoolOption, ModSchedulingEngineBLOB
			};
			portfolioModelRow.ItemArray = itemArray;
			base.Rows.Add(portfolioModelRow);
			return portfolioModelRow;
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
			PortfolioModelDataTable portfolioModelDataTable = (PortfolioModelDataTable)base.Clone();
			portfolioModelDataTable.InitVars();
			return portfolioModelDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PortfolioModelDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnModelUID = base.Columns["ModelUID"];
			columnModName = base.Columns["ModName"];
			columnModParentUID = base.Columns["ModParentUID"];
			columnModVersion = base.Columns["ModVersion"];
			columnModLastRefreshDate = base.Columns["ModLastRefreshDate"];
			columnModCheckedOutByUID = base.Columns["ModCheckedOutByUID"];
			columnModCreatedByUID = base.Columns["ModCreatedByUID"];
			columnModCreatedDate = base.Columns["ModCreatedDate"];
			columnModLastUpdatedByUID = base.Columns["ModLastUpdatedByUID"];
			columnModLastUpdatedDate = base.Columns["ModLastUpdatedDate"];
			columnModResourcePoolOption = base.Columns["ModResourcePoolOption"];
			columnModSchedulingEngineBLOB = base.Columns["ModSchedulingEngineBLOB"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnModelUID = new DataColumn("ModelUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModelUID);
			columnModName = new DataColumn("ModName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnModName);
			columnModParentUID = new DataColumn("ModParentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModParentUID);
			columnModVersion = new DataColumn("ModVersion", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnModVersion);
			columnModLastRefreshDate = new DataColumn("ModLastRefreshDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnModLastRefreshDate);
			columnModCheckedOutByUID = new DataColumn("ModCheckedOutByUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModCheckedOutByUID);
			columnModCreatedByUID = new DataColumn("ModCreatedByUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModCreatedByUID);
			columnModCreatedDate = new DataColumn("ModCreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnModCreatedDate);
			columnModLastUpdatedByUID = new DataColumn("ModLastUpdatedByUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModLastUpdatedByUID);
			columnModLastUpdatedDate = new DataColumn("ModLastUpdatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnModLastUpdatedDate);
			columnModResourcePoolOption = new DataColumn("ModResourcePoolOption", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnModResourcePoolOption);
			columnModSchedulingEngineBLOB = new DataColumn("ModSchedulingEngineBLOB", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnModSchedulingEngineBLOB);
			columnModelUID.AllowDBNull = false;
			columnModName.AllowDBNull = false;
			columnModParentUID.AllowDBNull = false;
			columnModVersion.AllowDBNull = false;
			columnModLastRefreshDate.AllowDBNull = false;
			columnModCheckedOutByUID.AllowDBNull = false;
			columnModCreatedByUID.AllowDBNull = false;
			columnModCreatedDate.AllowDBNull = false;
			columnModLastUpdatedByUID.AllowDBNull = false;
			columnModLastUpdatedDate.AllowDBNull = false;
			columnModResourcePoolOption.AllowDBNull = false;
			columnModSchedulingEngineBLOB.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelRow NewPortfolioModelRow()
		{
			return (PortfolioModelRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PortfolioModelRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PortfolioModelRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PortfolioModelRowChanged != null)
			{
				this.PortfolioModelRowChanged(this, new PortfolioModelRowChangeEvent((PortfolioModelRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PortfolioModelRowChanging != null)
			{
				this.PortfolioModelRowChanging(this, new PortfolioModelRowChangeEvent((PortfolioModelRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PortfolioModelRowDeleted != null)
			{
				this.PortfolioModelRowDeleted(this, new PortfolioModelRowChangeEvent((PortfolioModelRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PortfolioModelRowDeleting != null)
			{
				this.PortfolioModelRowDeleting(this, new PortfolioModelRowChangeEvent((PortfolioModelRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePortfolioModelRow(PortfolioModelRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PortfolioModelerDataSet portfolioModelerDataSet = new PortfolioModelerDataSet();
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
			xmlSchemaAttribute.FixedValue = portfolioModelerDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PortfolioModelDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = portfolioModelerDataSet.GetSchemaSerializable();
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
	public class PortfolioModelUserDataTable : DataTable, IEnumerable
	{
		private DataColumn columnModelUserUID;

		private DataColumn columnModUserName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelUserUIDColumn => columnModelUserUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModUserNameColumn => columnModUserName;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelUserRow this[int index] => (PortfolioModelUserRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelUserRowChangeEventHandler PortfolioModelUserRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelUserRowChangeEventHandler PortfolioModelUserRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelUserRowChangeEventHandler PortfolioModelUserRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelUserRowChangeEventHandler PortfolioModelUserRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelUserDataTable()
		{
			base.TableName = "PortfolioModelUser";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelUserDataTable(DataTable table)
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
		protected PortfolioModelUserDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPortfolioModelUserRow(PortfolioModelUserRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelUserRow AddPortfolioModelUserRow(Guid ModelUserUID, string ModUserName)
		{
			PortfolioModelUserRow portfolioModelUserRow = (PortfolioModelUserRow)NewRow();
			object[] itemArray = new object[2] { ModelUserUID, ModUserName };
			portfolioModelUserRow.ItemArray = itemArray;
			base.Rows.Add(portfolioModelUserRow);
			return portfolioModelUserRow;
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
			PortfolioModelUserDataTable portfolioModelUserDataTable = (PortfolioModelUserDataTable)base.Clone();
			portfolioModelUserDataTable.InitVars();
			return portfolioModelUserDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PortfolioModelUserDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnModelUserUID = base.Columns["ModelUserUID"];
			columnModUserName = base.Columns["ModUserName"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnModelUserUID = new DataColumn("ModelUserUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModelUserUID);
			columnModUserName = new DataColumn("ModUserName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnModUserName);
			columnModelUserUID.AllowDBNull = false;
			columnModUserName.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelUserRow NewPortfolioModelUserRow()
		{
			return (PortfolioModelUserRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PortfolioModelUserRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PortfolioModelUserRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PortfolioModelUserRowChanged != null)
			{
				this.PortfolioModelUserRowChanged(this, new PortfolioModelUserRowChangeEvent((PortfolioModelUserRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PortfolioModelUserRowChanging != null)
			{
				this.PortfolioModelUserRowChanging(this, new PortfolioModelUserRowChangeEvent((PortfolioModelUserRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PortfolioModelUserRowDeleted != null)
			{
				this.PortfolioModelUserRowDeleted(this, new PortfolioModelUserRowChangeEvent((PortfolioModelUserRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PortfolioModelUserRowDeleting != null)
			{
				this.PortfolioModelUserRowDeleting(this, new PortfolioModelUserRowChangeEvent((PortfolioModelUserRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePortfolioModelUserRow(PortfolioModelUserRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PortfolioModelerDataSet portfolioModelerDataSet = new PortfolioModelerDataSet();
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
			xmlSchemaAttribute.FixedValue = portfolioModelerDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PortfolioModelUserDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = portfolioModelerDataSet.GetSchemaSerializable();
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
	public class PortfolioModelProjectDataTable : DataTable, IEnumerable
	{
		private DataColumn columnModelProjectUID;

		private DataColumn columnProjectUID;

		private DataColumn columnModProjIsUserSelected;

		private DataColumn columnModProjIsRelated;

		private DataColumn columnModProjIsActive;

		private DataColumn columnModProjSNETDate;

		private DataColumn columnModProjFNLTDate;

		private DataColumn columnModProjPriority;

		private DataColumn columnModProjResourceOptions;

		private DataColumn columnModProjSchedulingOptions;

		private DataColumn columnModProjActualCost;

		private DataColumn columnModProjActualExpense;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelProjectUIDColumn => columnModelProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjIsUserSelectedColumn => columnModProjIsUserSelected;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjIsRelatedColumn => columnModProjIsRelated;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjIsActiveColumn => columnModProjIsActive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjSNETDateColumn => columnModProjSNETDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjFNLTDateColumn => columnModProjFNLTDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjPriorityColumn => columnModProjPriority;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjResourceOptionsColumn => columnModProjResourceOptions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjSchedulingOptionsColumn => columnModProjSchedulingOptions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjActualCostColumn => columnModProjActualCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModProjActualExpenseColumn => columnModProjActualExpense;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelProjectRow this[int index] => (PortfolioModelProjectRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelProjectRowChangeEventHandler PortfolioModelProjectRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelProjectRowChangeEventHandler PortfolioModelProjectRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelProjectRowChangeEventHandler PortfolioModelProjectRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelProjectRowChangeEventHandler PortfolioModelProjectRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelProjectDataTable()
		{
			base.TableName = "PortfolioModelProject";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelProjectDataTable(DataTable table)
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
		protected PortfolioModelProjectDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPortfolioModelProjectRow(PortfolioModelProjectRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelProjectRow AddPortfolioModelProjectRow(Guid ModelProjectUID, Guid ProjectUID, byte ModProjIsUserSelected, byte ModProjIsRelated, byte ModProjIsActive, DateTime ModProjSNETDate, DateTime ModProjFNLTDate, long ModProjPriority, string ModProjResourceOptions, string ModProjSchedulingOptions, double ModProjActualCost, double ModProjActualExpense)
		{
			PortfolioModelProjectRow portfolioModelProjectRow = (PortfolioModelProjectRow)NewRow();
			object[] itemArray = new object[12]
			{
				ModelProjectUID, ProjectUID, ModProjIsUserSelected, ModProjIsRelated, ModProjIsActive, ModProjSNETDate, ModProjFNLTDate, ModProjPriority, ModProjResourceOptions, ModProjSchedulingOptions,
				ModProjActualCost, ModProjActualExpense
			};
			portfolioModelProjectRow.ItemArray = itemArray;
			base.Rows.Add(portfolioModelProjectRow);
			return portfolioModelProjectRow;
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
			PortfolioModelProjectDataTable portfolioModelProjectDataTable = (PortfolioModelProjectDataTable)base.Clone();
			portfolioModelProjectDataTable.InitVars();
			return portfolioModelProjectDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PortfolioModelProjectDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnModelProjectUID = base.Columns["ModelProjectUID"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnModProjIsUserSelected = base.Columns["ModProjIsUserSelected"];
			columnModProjIsRelated = base.Columns["ModProjIsRelated"];
			columnModProjIsActive = base.Columns["ModProjIsActive"];
			columnModProjSNETDate = base.Columns["ModProjSNETDate"];
			columnModProjFNLTDate = base.Columns["ModProjFNLTDate"];
			columnModProjPriority = base.Columns["ModProjPriority"];
			columnModProjResourceOptions = base.Columns["ModProjResourceOptions"];
			columnModProjSchedulingOptions = base.Columns["ModProjSchedulingOptions"];
			columnModProjActualCost = base.Columns["ModProjActualCost"];
			columnModProjActualExpense = base.Columns["ModProjActualExpense"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnModelProjectUID = new DataColumn("ModelProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModelProjectUID);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnModProjIsUserSelected = new DataColumn("ModProjIsUserSelected", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnModProjIsUserSelected);
			columnModProjIsRelated = new DataColumn("ModProjIsRelated", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnModProjIsRelated);
			columnModProjIsActive = new DataColumn("ModProjIsActive", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnModProjIsActive);
			columnModProjSNETDate = new DataColumn("ModProjSNETDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnModProjSNETDate);
			columnModProjFNLTDate = new DataColumn("ModProjFNLTDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnModProjFNLTDate);
			columnModProjPriority = new DataColumn("ModProjPriority", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnModProjPriority);
			columnModProjResourceOptions = new DataColumn("ModProjResourceOptions", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnModProjResourceOptions);
			columnModProjSchedulingOptions = new DataColumn("ModProjSchedulingOptions", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnModProjSchedulingOptions);
			columnModProjActualCost = new DataColumn("ModProjActualCost", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnModProjActualCost);
			columnModProjActualExpense = new DataColumn("ModProjActualExpense", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnModProjActualExpense);
			columnModelProjectUID.AllowDBNull = false;
			columnProjectUID.AllowDBNull = false;
			columnModProjIsUserSelected.AllowDBNull = false;
			columnModProjIsRelated.AllowDBNull = false;
			columnModProjIsActive.AllowDBNull = false;
			columnModProjSNETDate.AllowDBNull = false;
			columnModProjFNLTDate.AllowDBNull = false;
			columnModProjPriority.AllowDBNull = false;
			columnModProjResourceOptions.AllowDBNull = false;
			columnModProjSchedulingOptions.AllowDBNull = false;
			columnModProjActualCost.AllowDBNull = false;
			columnModProjActualExpense.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelProjectRow NewPortfolioModelProjectRow()
		{
			return (PortfolioModelProjectRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PortfolioModelProjectRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PortfolioModelProjectRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PortfolioModelProjectRowChanged != null)
			{
				this.PortfolioModelProjectRowChanged(this, new PortfolioModelProjectRowChangeEvent((PortfolioModelProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PortfolioModelProjectRowChanging != null)
			{
				this.PortfolioModelProjectRowChanging(this, new PortfolioModelProjectRowChangeEvent((PortfolioModelProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PortfolioModelProjectRowDeleted != null)
			{
				this.PortfolioModelProjectRowDeleted(this, new PortfolioModelProjectRowChangeEvent((PortfolioModelProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PortfolioModelProjectRowDeleting != null)
			{
				this.PortfolioModelProjectRowDeleting(this, new PortfolioModelProjectRowChangeEvent((PortfolioModelProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePortfolioModelProjectRow(PortfolioModelProjectRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PortfolioModelerDataSet portfolioModelerDataSet = new PortfolioModelerDataSet();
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
			xmlSchemaAttribute.FixedValue = portfolioModelerDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PortfolioModelProjectDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = portfolioModelerDataSet.GetSchemaSerializable();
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
	public class PortfolioModelModelProjectDataTable : DataTable, IEnumerable
	{
		private DataColumn columnModelUID;

		private DataColumn columnModelProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelUIDColumn => columnModelUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelProjectUIDColumn => columnModelProjectUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelProjectRow this[int index] => (PortfolioModelModelProjectRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelModelProjectRowChangeEventHandler PortfolioModelModelProjectRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelModelProjectRowChangeEventHandler PortfolioModelModelProjectRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelModelProjectRowChangeEventHandler PortfolioModelModelProjectRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelModelProjectRowChangeEventHandler PortfolioModelModelProjectRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelProjectDataTable()
		{
			base.TableName = "PortfolioModelModelProject";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelModelProjectDataTable(DataTable table)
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
		protected PortfolioModelModelProjectDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPortfolioModelModelProjectRow(PortfolioModelModelProjectRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelProjectRow AddPortfolioModelModelProjectRow(string ModelUID, string ModelProjectUID)
		{
			PortfolioModelModelProjectRow portfolioModelModelProjectRow = (PortfolioModelModelProjectRow)NewRow();
			object[] itemArray = new object[2] { ModelUID, ModelProjectUID };
			portfolioModelModelProjectRow.ItemArray = itemArray;
			base.Rows.Add(portfolioModelModelProjectRow);
			return portfolioModelModelProjectRow;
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
			PortfolioModelModelProjectDataTable portfolioModelModelProjectDataTable = (PortfolioModelModelProjectDataTable)base.Clone();
			portfolioModelModelProjectDataTable.InitVars();
			return portfolioModelModelProjectDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PortfolioModelModelProjectDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnModelUID = base.Columns["ModelUID"];
			columnModelProjectUID = base.Columns["ModelProjectUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnModelUID = new DataColumn("ModelUID", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnModelUID);
			columnModelProjectUID = new DataColumn("ModelProjectUID", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnModelProjectUID);
			columnModelUID.AllowDBNull = false;
			columnModelProjectUID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelProjectRow NewPortfolioModelModelProjectRow()
		{
			return (PortfolioModelModelProjectRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PortfolioModelModelProjectRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PortfolioModelModelProjectRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PortfolioModelModelProjectRowChanged != null)
			{
				this.PortfolioModelModelProjectRowChanged(this, new PortfolioModelModelProjectRowChangeEvent((PortfolioModelModelProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PortfolioModelModelProjectRowChanging != null)
			{
				this.PortfolioModelModelProjectRowChanging(this, new PortfolioModelModelProjectRowChangeEvent((PortfolioModelModelProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PortfolioModelModelProjectRowDeleted != null)
			{
				this.PortfolioModelModelProjectRowDeleted(this, new PortfolioModelModelProjectRowChangeEvent((PortfolioModelModelProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PortfolioModelModelProjectRowDeleting != null)
			{
				this.PortfolioModelModelProjectRowDeleting(this, new PortfolioModelModelProjectRowChangeEvent((PortfolioModelModelProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePortfolioModelModelProjectRow(PortfolioModelModelProjectRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PortfolioModelerDataSet portfolioModelerDataSet = new PortfolioModelerDataSet();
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
			xmlSchemaAttribute.FixedValue = portfolioModelerDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PortfolioModelModelProjectDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = portfolioModelerDataSet.GetSchemaSerializable();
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
	public class PortfolioModelResourceDataTable : DataTable, IEnumerable
	{
		private DataColumn columnModelResourceUID;

		private DataColumn columnResourceUID;

		private DataColumn columnProjectUID;

		private DataColumn columnModResIsUserSelected;

		private DataColumn columnModResIsActive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelResourceUIDColumn => columnModelResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceUIDColumn => columnResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModResIsUserSelectedColumn => columnModResIsUserSelected;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModResIsActiveColumn => columnModResIsActive;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelResourceRow this[int index] => (PortfolioModelResourceRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelResourceRowChangeEventHandler PortfolioModelResourceRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelResourceRowChangeEventHandler PortfolioModelResourceRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelResourceRowChangeEventHandler PortfolioModelResourceRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelResourceRowChangeEventHandler PortfolioModelResourceRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelResourceDataTable()
		{
			base.TableName = "PortfolioModelResource";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelResourceDataTable(DataTable table)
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
		protected PortfolioModelResourceDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPortfolioModelResourceRow(PortfolioModelResourceRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelResourceRow AddPortfolioModelResourceRow(Guid ModelResourceUID, Guid ResourceUID, Guid ProjectUID, byte ModResIsUserSelected, byte ModResIsActive)
		{
			PortfolioModelResourceRow portfolioModelResourceRow = (PortfolioModelResourceRow)NewRow();
			object[] itemArray = new object[5] { ModelResourceUID, ResourceUID, ProjectUID, ModResIsUserSelected, ModResIsActive };
			portfolioModelResourceRow.ItemArray = itemArray;
			base.Rows.Add(portfolioModelResourceRow);
			return portfolioModelResourceRow;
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
			PortfolioModelResourceDataTable portfolioModelResourceDataTable = (PortfolioModelResourceDataTable)base.Clone();
			portfolioModelResourceDataTable.InitVars();
			return portfolioModelResourceDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PortfolioModelResourceDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnModelResourceUID = base.Columns["ModelResourceUID"];
			columnResourceUID = base.Columns["ResourceUID"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnModResIsUserSelected = base.Columns["ModResIsUserSelected"];
			columnModResIsActive = base.Columns["ModResIsActive"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnModelResourceUID = new DataColumn("ModelResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModelResourceUID);
			columnResourceUID = new DataColumn("ResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceUID);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnModResIsUserSelected = new DataColumn("ModResIsUserSelected", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnModResIsUserSelected);
			columnModResIsActive = new DataColumn("ModResIsActive", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnModResIsActive);
			columnModelResourceUID.AllowDBNull = false;
			columnResourceUID.AllowDBNull = false;
			columnProjectUID.AllowDBNull = false;
			columnModResIsUserSelected.AllowDBNull = false;
			columnModResIsActive.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelResourceRow NewPortfolioModelResourceRow()
		{
			return (PortfolioModelResourceRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PortfolioModelResourceRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PortfolioModelResourceRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PortfolioModelResourceRowChanged != null)
			{
				this.PortfolioModelResourceRowChanged(this, new PortfolioModelResourceRowChangeEvent((PortfolioModelResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PortfolioModelResourceRowChanging != null)
			{
				this.PortfolioModelResourceRowChanging(this, new PortfolioModelResourceRowChangeEvent((PortfolioModelResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PortfolioModelResourceRowDeleted != null)
			{
				this.PortfolioModelResourceRowDeleted(this, new PortfolioModelResourceRowChangeEvent((PortfolioModelResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PortfolioModelResourceRowDeleting != null)
			{
				this.PortfolioModelResourceRowDeleting(this, new PortfolioModelResourceRowChangeEvent((PortfolioModelResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePortfolioModelResourceRow(PortfolioModelResourceRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PortfolioModelerDataSet portfolioModelerDataSet = new PortfolioModelerDataSet();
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
			xmlSchemaAttribute.FixedValue = portfolioModelerDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PortfolioModelResourceDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = portfolioModelerDataSet.GetSchemaSerializable();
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
	public class PortfolioModelModelResourceDataTable : DataTable, IEnumerable
	{
		private DataColumn columnModelUID;

		private DataColumn columnModelResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelUIDColumn => columnModelUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModelResourceUIDColumn => columnModelResourceUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelResourceRow this[int index] => (PortfolioModelModelResourceRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelModelResourceRowChangeEventHandler PortfolioModelModelResourceRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelModelResourceRowChangeEventHandler PortfolioModelModelResourceRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelModelResourceRowChangeEventHandler PortfolioModelModelResourceRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelModelResourceRowChangeEventHandler PortfolioModelModelResourceRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelResourceDataTable()
		{
			base.TableName = "PortfolioModelModelResource";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelModelResourceDataTable(DataTable table)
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
		protected PortfolioModelModelResourceDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPortfolioModelModelResourceRow(PortfolioModelModelResourceRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelResourceRow AddPortfolioModelModelResourceRow(Guid ModelUID, Guid ModelResourceUID)
		{
			PortfolioModelModelResourceRow portfolioModelModelResourceRow = (PortfolioModelModelResourceRow)NewRow();
			object[] itemArray = new object[2] { ModelUID, ModelResourceUID };
			portfolioModelModelResourceRow.ItemArray = itemArray;
			base.Rows.Add(portfolioModelModelResourceRow);
			return portfolioModelModelResourceRow;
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
			PortfolioModelModelResourceDataTable portfolioModelModelResourceDataTable = (PortfolioModelModelResourceDataTable)base.Clone();
			portfolioModelModelResourceDataTable.InitVars();
			return portfolioModelModelResourceDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PortfolioModelModelResourceDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnModelUID = base.Columns["ModelUID"];
			columnModelResourceUID = base.Columns["ModelResourceUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnModelUID = new DataColumn("ModelUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModelUID);
			columnModelResourceUID = new DataColumn("ModelResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnModelResourceUID);
			columnModelUID.AllowDBNull = false;
			columnModelResourceUID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelResourceRow NewPortfolioModelModelResourceRow()
		{
			return (PortfolioModelModelResourceRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PortfolioModelModelResourceRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PortfolioModelModelResourceRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PortfolioModelModelResourceRowChanged != null)
			{
				this.PortfolioModelModelResourceRowChanged(this, new PortfolioModelModelResourceRowChangeEvent((PortfolioModelModelResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PortfolioModelModelResourceRowChanging != null)
			{
				this.PortfolioModelModelResourceRowChanging(this, new PortfolioModelModelResourceRowChangeEvent((PortfolioModelModelResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PortfolioModelModelResourceRowDeleted != null)
			{
				this.PortfolioModelModelResourceRowDeleted(this, new PortfolioModelModelResourceRowChangeEvent((PortfolioModelModelResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PortfolioModelModelResourceRowDeleting != null)
			{
				this.PortfolioModelModelResourceRowDeleting(this, new PortfolioModelModelResourceRowChangeEvent((PortfolioModelModelResourceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePortfolioModelModelResourceRow(PortfolioModelModelResourceRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PortfolioModelerDataSet portfolioModelerDataSet = new PortfolioModelerDataSet();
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
			xmlSchemaAttribute.FixedValue = portfolioModelerDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PortfolioModelModelResourceDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = portfolioModelerDataSet.GetSchemaSerializable();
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

	public class PortfolioModelRow : DataRow
	{
		private PortfolioModelDataTable tablePortfolioModel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModelUID
		{
			get
			{
				return (Guid)base[tablePortfolioModel.ModelUIDColumn];
			}
			set
			{
				base[tablePortfolioModel.ModelUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ModName
		{
			get
			{
				return (string)base[tablePortfolioModel.ModNameColumn];
			}
			set
			{
				base[tablePortfolioModel.ModNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModParentUID
		{
			get
			{
				return (Guid)base[tablePortfolioModel.ModParentUIDColumn];
			}
			set
			{
				base[tablePortfolioModel.ModParentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ModVersion
		{
			get
			{
				return (string)base[tablePortfolioModel.ModVersionColumn];
			}
			set
			{
				base[tablePortfolioModel.ModVersionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ModLastRefreshDate
		{
			get
			{
				return (DateTime)base[tablePortfolioModel.ModLastRefreshDateColumn];
			}
			set
			{
				base[tablePortfolioModel.ModLastRefreshDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModCheckedOutByUID
		{
			get
			{
				return (Guid)base[tablePortfolioModel.ModCheckedOutByUIDColumn];
			}
			set
			{
				base[tablePortfolioModel.ModCheckedOutByUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModCreatedByUID
		{
			get
			{
				return (Guid)base[tablePortfolioModel.ModCreatedByUIDColumn];
			}
			set
			{
				base[tablePortfolioModel.ModCreatedByUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ModCreatedDate
		{
			get
			{
				return (DateTime)base[tablePortfolioModel.ModCreatedDateColumn];
			}
			set
			{
				base[tablePortfolioModel.ModCreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModLastUpdatedByUID
		{
			get
			{
				return (Guid)base[tablePortfolioModel.ModLastUpdatedByUIDColumn];
			}
			set
			{
				base[tablePortfolioModel.ModLastUpdatedByUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ModLastUpdatedDate
		{
			get
			{
				return (DateTime)base[tablePortfolioModel.ModLastUpdatedDateColumn];
			}
			set
			{
				base[tablePortfolioModel.ModLastUpdatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ModResourcePoolOption
		{
			get
			{
				return (string)base[tablePortfolioModel.ModResourcePoolOptionColumn];
			}
			set
			{
				base[tablePortfolioModel.ModResourcePoolOptionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] ModSchedulingEngineBLOB
		{
			get
			{
				return (byte[])base[tablePortfolioModel.ModSchedulingEngineBLOBColumn];
			}
			set
			{
				base[tablePortfolioModel.ModSchedulingEngineBLOBColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePortfolioModel = (PortfolioModelDataTable)base.Table;
		}
	}

	public class PortfolioModelUserRow : DataRow
	{
		private PortfolioModelUserDataTable tablePortfolioModelUser;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModelUserUID
		{
			get
			{
				return (Guid)base[tablePortfolioModelUser.ModelUserUIDColumn];
			}
			set
			{
				base[tablePortfolioModelUser.ModelUserUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ModUserName
		{
			get
			{
				return (string)base[tablePortfolioModelUser.ModUserNameColumn];
			}
			set
			{
				base[tablePortfolioModelUser.ModUserNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelUserRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePortfolioModelUser = (PortfolioModelUserDataTable)base.Table;
		}
	}

	public class PortfolioModelProjectRow : DataRow
	{
		private PortfolioModelProjectDataTable tablePortfolioModelProject;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModelProjectUID
		{
			get
			{
				return (Guid)base[tablePortfolioModelProject.ModelProjectUIDColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModelProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				return (Guid)base[tablePortfolioModelProject.ProjectUIDColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ModProjIsUserSelected
		{
			get
			{
				return (byte)base[tablePortfolioModelProject.ModProjIsUserSelectedColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjIsUserSelectedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ModProjIsRelated
		{
			get
			{
				return (byte)base[tablePortfolioModelProject.ModProjIsRelatedColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjIsRelatedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ModProjIsActive
		{
			get
			{
				return (byte)base[tablePortfolioModelProject.ModProjIsActiveColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjIsActiveColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ModProjSNETDate
		{
			get
			{
				return (DateTime)base[tablePortfolioModelProject.ModProjSNETDateColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjSNETDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ModProjFNLTDate
		{
			get
			{
				return (DateTime)base[tablePortfolioModelProject.ModProjFNLTDateColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjFNLTDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long ModProjPriority
		{
			get
			{
				return (long)base[tablePortfolioModelProject.ModProjPriorityColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjPriorityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ModProjResourceOptions
		{
			get
			{
				return (string)base[tablePortfolioModelProject.ModProjResourceOptionsColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjResourceOptionsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ModProjSchedulingOptions
		{
			get
			{
				return (string)base[tablePortfolioModelProject.ModProjSchedulingOptionsColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjSchedulingOptionsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ModProjActualCost
		{
			get
			{
				return (double)base[tablePortfolioModelProject.ModProjActualCostColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjActualCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ModProjActualExpense
		{
			get
			{
				return (double)base[tablePortfolioModelProject.ModProjActualExpenseColumn];
			}
			set
			{
				base[tablePortfolioModelProject.ModProjActualExpenseColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelProjectRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePortfolioModelProject = (PortfolioModelProjectDataTable)base.Table;
		}
	}

	public class PortfolioModelModelProjectRow : DataRow
	{
		private PortfolioModelModelProjectDataTable tablePortfolioModelModelProject;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ModelUID
		{
			get
			{
				return (string)base[tablePortfolioModelModelProject.ModelUIDColumn];
			}
			set
			{
				base[tablePortfolioModelModelProject.ModelUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ModelProjectUID
		{
			get
			{
				return (string)base[tablePortfolioModelModelProject.ModelProjectUIDColumn];
			}
			set
			{
				base[tablePortfolioModelModelProject.ModelProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelModelProjectRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePortfolioModelModelProject = (PortfolioModelModelProjectDataTable)base.Table;
		}
	}

	public class PortfolioModelResourceRow : DataRow
	{
		private PortfolioModelResourceDataTable tablePortfolioModelResource;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModelResourceUID
		{
			get
			{
				return (Guid)base[tablePortfolioModelResource.ModelResourceUIDColumn];
			}
			set
			{
				base[tablePortfolioModelResource.ModelResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceUID
		{
			get
			{
				return (Guid)base[tablePortfolioModelResource.ResourceUIDColumn];
			}
			set
			{
				base[tablePortfolioModelResource.ResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				return (Guid)base[tablePortfolioModelResource.ProjectUIDColumn];
			}
			set
			{
				base[tablePortfolioModelResource.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ModResIsUserSelected
		{
			get
			{
				return (byte)base[tablePortfolioModelResource.ModResIsUserSelectedColumn];
			}
			set
			{
				base[tablePortfolioModelResource.ModResIsUserSelectedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ModResIsActive
		{
			get
			{
				return (byte)base[tablePortfolioModelResource.ModResIsActiveColumn];
			}
			set
			{
				base[tablePortfolioModelResource.ModResIsActiveColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelResourceRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePortfolioModelResource = (PortfolioModelResourceDataTable)base.Table;
		}
	}

	public class PortfolioModelModelResourceRow : DataRow
	{
		private PortfolioModelModelResourceDataTable tablePortfolioModelModelResource;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModelUID
		{
			get
			{
				return (Guid)base[tablePortfolioModelModelResource.ModelUIDColumn];
			}
			set
			{
				base[tablePortfolioModelModelResource.ModelUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ModelResourceUID
		{
			get
			{
				return (Guid)base[tablePortfolioModelModelResource.ModelResourceUIDColumn];
			}
			set
			{
				base[tablePortfolioModelModelResource.ModelResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelModelResourceRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePortfolioModelModelResource = (PortfolioModelModelResourceDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PortfolioModelRowChangeEvent : EventArgs
	{
		private PortfolioModelRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelRowChangeEvent(PortfolioModelRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PortfolioModelUserRowChangeEvent : EventArgs
	{
		private PortfolioModelUserRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelUserRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelUserRowChangeEvent(PortfolioModelUserRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PortfolioModelProjectRowChangeEvent : EventArgs
	{
		private PortfolioModelProjectRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelProjectRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelProjectRowChangeEvent(PortfolioModelProjectRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PortfolioModelModelProjectRowChangeEvent : EventArgs
	{
		private PortfolioModelModelProjectRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelProjectRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelProjectRowChangeEvent(PortfolioModelModelProjectRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PortfolioModelResourceRowChangeEvent : EventArgs
	{
		private PortfolioModelResourceRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelResourceRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelResourceRowChangeEvent(PortfolioModelResourceRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PortfolioModelModelResourceRowChangeEvent : EventArgs
	{
		private PortfolioModelModelResourceRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelResourceRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelModelResourceRowChangeEvent(PortfolioModelModelResourceRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private PortfolioModelDataTable tablePortfolioModel;

	private PortfolioModelUserDataTable tablePortfolioModelUser;

	private PortfolioModelProjectDataTable tablePortfolioModelProject;

	private PortfolioModelModelProjectDataTable tablePortfolioModelModelProject;

	private PortfolioModelResourceDataTable tablePortfolioModelResource;

	private PortfolioModelModelResourceDataTable tablePortfolioModelModelResource;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioModelDataTable PortfolioModel => tablePortfolioModel;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioModelUserDataTable PortfolioModelUser => tablePortfolioModelUser;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioModelProjectDataTable PortfolioModelProject => tablePortfolioModelProject;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioModelModelProjectDataTable PortfolioModelModelProject => tablePortfolioModelModelProject;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioModelResourceDataTable PortfolioModelResource => tablePortfolioModelResource;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioModelModelResourceDataTable PortfolioModelModelResource => tablePortfolioModelModelResource;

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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioModelerDataSet()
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
	protected PortfolioModelerDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["PortfolioModel"] != null)
			{
				base.Tables.Add(new PortfolioModelDataTable(dataSet.Tables["PortfolioModel"]));
			}
			if (dataSet.Tables["PortfolioModelUser"] != null)
			{
				base.Tables.Add(new PortfolioModelUserDataTable(dataSet.Tables["PortfolioModelUser"]));
			}
			if (dataSet.Tables["PortfolioModelProject"] != null)
			{
				base.Tables.Add(new PortfolioModelProjectDataTable(dataSet.Tables["PortfolioModelProject"]));
			}
			if (dataSet.Tables["PortfolioModelModelProject"] != null)
			{
				base.Tables.Add(new PortfolioModelModelProjectDataTable(dataSet.Tables["PortfolioModelModelProject"]));
			}
			if (dataSet.Tables["PortfolioModelResource"] != null)
			{
				base.Tables.Add(new PortfolioModelResourceDataTable(dataSet.Tables["PortfolioModelResource"]));
			}
			if (dataSet.Tables["PortfolioModelModelResource"] != null)
			{
				base.Tables.Add(new PortfolioModelModelResourceDataTable(dataSet.Tables["PortfolioModelModelResource"]));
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
		PortfolioModelerDataSet portfolioModelerDataSet = (PortfolioModelerDataSet)base.Clone();
		portfolioModelerDataSet.InitVars();
		portfolioModelerDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return portfolioModelerDataSet;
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
			if (dataSet.Tables["PortfolioModel"] != null)
			{
				base.Tables.Add(new PortfolioModelDataTable(dataSet.Tables["PortfolioModel"]));
			}
			if (dataSet.Tables["PortfolioModelUser"] != null)
			{
				base.Tables.Add(new PortfolioModelUserDataTable(dataSet.Tables["PortfolioModelUser"]));
			}
			if (dataSet.Tables["PortfolioModelProject"] != null)
			{
				base.Tables.Add(new PortfolioModelProjectDataTable(dataSet.Tables["PortfolioModelProject"]));
			}
			if (dataSet.Tables["PortfolioModelModelProject"] != null)
			{
				base.Tables.Add(new PortfolioModelModelProjectDataTable(dataSet.Tables["PortfolioModelModelProject"]));
			}
			if (dataSet.Tables["PortfolioModelResource"] != null)
			{
				base.Tables.Add(new PortfolioModelResourceDataTable(dataSet.Tables["PortfolioModelResource"]));
			}
			if (dataSet.Tables["PortfolioModelModelResource"] != null)
			{
				base.Tables.Add(new PortfolioModelModelResourceDataTable(dataSet.Tables["PortfolioModelModelResource"]));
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
		tablePortfolioModel = (PortfolioModelDataTable)base.Tables["PortfolioModel"];
		if (initTable && tablePortfolioModel != null)
		{
			tablePortfolioModel.InitVars();
		}
		tablePortfolioModelUser = (PortfolioModelUserDataTable)base.Tables["PortfolioModelUser"];
		if (initTable && tablePortfolioModelUser != null)
		{
			tablePortfolioModelUser.InitVars();
		}
		tablePortfolioModelProject = (PortfolioModelProjectDataTable)base.Tables["PortfolioModelProject"];
		if (initTable && tablePortfolioModelProject != null)
		{
			tablePortfolioModelProject.InitVars();
		}
		tablePortfolioModelModelProject = (PortfolioModelModelProjectDataTable)base.Tables["PortfolioModelModelProject"];
		if (initTable && tablePortfolioModelModelProject != null)
		{
			tablePortfolioModelModelProject.InitVars();
		}
		tablePortfolioModelResource = (PortfolioModelResourceDataTable)base.Tables["PortfolioModelResource"];
		if (initTable && tablePortfolioModelResource != null)
		{
			tablePortfolioModelResource.InitVars();
		}
		tablePortfolioModelModelResource = (PortfolioModelModelResourceDataTable)base.Tables["PortfolioModelModelResource"];
		if (initTable && tablePortfolioModelModelResource != null)
		{
			tablePortfolioModelModelResource.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "PortfolioModelerDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/XMLSchema/";
		base.Locale = new CultureInfo("");
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablePortfolioModel = new PortfolioModelDataTable();
		base.Tables.Add(tablePortfolioModel);
		tablePortfolioModelUser = new PortfolioModelUserDataTable();
		base.Tables.Add(tablePortfolioModelUser);
		tablePortfolioModelProject = new PortfolioModelProjectDataTable();
		base.Tables.Add(tablePortfolioModelProject);
		tablePortfolioModelModelProject = new PortfolioModelModelProjectDataTable();
		base.Tables.Add(tablePortfolioModelModelProject);
		tablePortfolioModelResource = new PortfolioModelResourceDataTable();
		base.Tables.Add(tablePortfolioModelResource);
		tablePortfolioModelModelResource = new PortfolioModelModelResourceDataTable();
		base.Tables.Add(tablePortfolioModelModelResource);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePortfolioModel()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePortfolioModelUser()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePortfolioModelProject()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePortfolioModelModelProject()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePortfolioModelResource()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePortfolioModelModelResource()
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
		PortfolioModelerDataSet portfolioModelerDataSet = new PortfolioModelerDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = portfolioModelerDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = portfolioModelerDataSet.GetSchemaSerializable();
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
