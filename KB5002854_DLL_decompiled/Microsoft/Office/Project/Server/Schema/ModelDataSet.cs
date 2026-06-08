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
[XmlRoot("ModelDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ModelDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PortfolioModelerRowChangeEventHandler(object sender, PortfolioModelerRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ModelProjectsRowChangeEventHandler(object sender, ModelProjectsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ModelResourcesRowChangeEventHandler(object sender, ModelResourcesRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class PortfolioModelerDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPM_UID;

		private DataColumn columnPM_NAME;

		private DataColumn columnPM_PARENT_UID;

		private DataColumn columnPM_VERSION;

		private DataColumn columnPM_DESC;

		private DataColumn columnPM_LAST_REFRESH_DATE;

		private DataColumn columnPM_CHECKOUTBY;

		private DataColumn columnCHECKED_OUT_BY_NAME;

		private DataColumn columnPM_CREATED_BY_RES_UID;

		private DataColumn columnCREATED_BY_NAME;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnPM_LAST_UPDATED_BY_RES_UID;

		private DataColumn columnLAST_UPDATED_BY_NAME;

		private DataColumn columnPM_LAST_UPDATED_DATE;

		private DataColumn columnPM_RES_POOL_OPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_UIDColumn => columnPM_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_NAMEColumn => columnPM_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PARENT_UIDColumn => columnPM_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_VERSIONColumn => columnPM_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_DESCColumn => columnPM_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_LAST_REFRESH_DATEColumn => columnPM_LAST_REFRESH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_CHECKOUTBYColumn => columnPM_CHECKOUTBY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CHECKED_OUT_BY_NAMEColumn => columnCHECKED_OUT_BY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_CREATED_BY_RES_UIDColumn => columnPM_CREATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_BY_NAMEColumn => columnCREATED_BY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_LAST_UPDATED_BY_RES_UIDColumn => columnPM_LAST_UPDATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_UPDATED_BY_NAMEColumn => columnLAST_UPDATED_BY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_LAST_UPDATED_DATEColumn => columnPM_LAST_UPDATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_RES_POOL_OPTIONColumn => columnPM_RES_POOL_OPTION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelerRow this[int index] => (PortfolioModelerRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelerRowChangeEventHandler PortfolioModelerRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelerRowChangeEventHandler PortfolioModelerRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelerRowChangeEventHandler PortfolioModelerRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PortfolioModelerRowChangeEventHandler PortfolioModelerRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelerDataTable()
		{
			base.TableName = "PortfolioModeler";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelerDataTable(DataTable table)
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
		protected PortfolioModelerDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPortfolioModelerRow(PortfolioModelerRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelerRow AddPortfolioModelerRow(Guid PM_UID, string PM_NAME, Guid PM_PARENT_UID, string PM_VERSION, string PM_DESC, DateTime PM_LAST_REFRESH_DATE, Guid PM_CHECKOUTBY, string CHECKED_OUT_BY_NAME, Guid PM_CREATED_BY_RES_UID, string CREATED_BY_NAME, DateTime CREATED_DATE, Guid PM_LAST_UPDATED_BY_RES_UID, string LAST_UPDATED_BY_NAME, DateTime PM_LAST_UPDATED_DATE, int PM_RES_POOL_OPTION)
		{
			PortfolioModelerRow portfolioModelerRow = (PortfolioModelerRow)NewRow();
			object[] itemArray = new object[15]
			{
				PM_UID, PM_NAME, PM_PARENT_UID, PM_VERSION, PM_DESC, PM_LAST_REFRESH_DATE, PM_CHECKOUTBY, CHECKED_OUT_BY_NAME, PM_CREATED_BY_RES_UID, CREATED_BY_NAME,
				CREATED_DATE, PM_LAST_UPDATED_BY_RES_UID, LAST_UPDATED_BY_NAME, PM_LAST_UPDATED_DATE, PM_RES_POOL_OPTION
			};
			portfolioModelerRow.ItemArray = itemArray;
			base.Rows.Add(portfolioModelerRow);
			return portfolioModelerRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelerRow FindByPM_UID(Guid PM_UID)
		{
			return (PortfolioModelerRow)base.Rows.Find(new object[1] { PM_UID });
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
			PortfolioModelerDataTable portfolioModelerDataTable = (PortfolioModelerDataTable)base.Clone();
			portfolioModelerDataTable.InitVars();
			return portfolioModelerDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PortfolioModelerDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPM_UID = base.Columns["PM_UID"];
			columnPM_NAME = base.Columns["PM_NAME"];
			columnPM_PARENT_UID = base.Columns["PM_PARENT_UID"];
			columnPM_VERSION = base.Columns["PM_VERSION"];
			columnPM_DESC = base.Columns["PM_DESC"];
			columnPM_LAST_REFRESH_DATE = base.Columns["PM_LAST_REFRESH_DATE"];
			columnPM_CHECKOUTBY = base.Columns["PM_CHECKOUTBY"];
			columnCHECKED_OUT_BY_NAME = base.Columns["CHECKED_OUT_BY_NAME"];
			columnPM_CREATED_BY_RES_UID = base.Columns["PM_CREATED_BY_RES_UID"];
			columnCREATED_BY_NAME = base.Columns["CREATED_BY_NAME"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnPM_LAST_UPDATED_BY_RES_UID = base.Columns["PM_LAST_UPDATED_BY_RES_UID"];
			columnLAST_UPDATED_BY_NAME = base.Columns["LAST_UPDATED_BY_NAME"];
			columnPM_LAST_UPDATED_DATE = base.Columns["PM_LAST_UPDATED_DATE"];
			columnPM_RES_POOL_OPTION = base.Columns["PM_RES_POOL_OPTION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPM_UID = new DataColumn("PM_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_UID);
			columnPM_NAME = new DataColumn("PM_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPM_NAME);
			columnPM_PARENT_UID = new DataColumn("PM_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_PARENT_UID);
			columnPM_VERSION = new DataColumn("PM_VERSION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPM_VERSION);
			columnPM_DESC = new DataColumn("PM_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPM_DESC);
			columnPM_LAST_REFRESH_DATE = new DataColumn("PM_LAST_REFRESH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPM_LAST_REFRESH_DATE);
			columnPM_CHECKOUTBY = new DataColumn("PM_CHECKOUTBY", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_CHECKOUTBY);
			columnCHECKED_OUT_BY_NAME = new DataColumn("CHECKED_OUT_BY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCHECKED_OUT_BY_NAME);
			columnPM_CREATED_BY_RES_UID = new DataColumn("PM_CREATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_CREATED_BY_RES_UID);
			columnCREATED_BY_NAME = new DataColumn("CREATED_BY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCREATED_BY_NAME);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnPM_LAST_UPDATED_BY_RES_UID = new DataColumn("PM_LAST_UPDATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_LAST_UPDATED_BY_RES_UID);
			columnLAST_UPDATED_BY_NAME = new DataColumn("LAST_UPDATED_BY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLAST_UPDATED_BY_NAME);
			columnPM_LAST_UPDATED_DATE = new DataColumn("PM_LAST_UPDATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPM_LAST_UPDATED_DATE);
			columnPM_RES_POOL_OPTION = new DataColumn("PM_RES_POOL_OPTION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPM_RES_POOL_OPTION);
			base.Constraints.Add(new UniqueConstraint("PortfolioModelerKey", new DataColumn[1] { columnPM_UID }, isPrimaryKey: true));
			columnPM_UID.AllowDBNull = false;
			columnPM_UID.Unique = true;
			columnPM_NAME.AllowDBNull = false;
			columnPM_LAST_REFRESH_DATE.ReadOnly = true;
			columnPM_CHECKOUTBY.ReadOnly = true;
			columnCHECKED_OUT_BY_NAME.ReadOnly = true;
			columnPM_CREATED_BY_RES_UID.ReadOnly = true;
			columnCREATED_BY_NAME.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelerRow NewPortfolioModelerRow()
		{
			return (PortfolioModelerRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PortfolioModelerRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PortfolioModelerRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PortfolioModelerRowChanged != null)
			{
				this.PortfolioModelerRowChanged(this, new PortfolioModelerRowChangeEvent((PortfolioModelerRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PortfolioModelerRowChanging != null)
			{
				this.PortfolioModelerRowChanging(this, new PortfolioModelerRowChangeEvent((PortfolioModelerRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PortfolioModelerRowDeleted != null)
			{
				this.PortfolioModelerRowDeleted(this, new PortfolioModelerRowChangeEvent((PortfolioModelerRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PortfolioModelerRowDeleting != null)
			{
				this.PortfolioModelerRowDeleting(this, new PortfolioModelerRowChangeEvent((PortfolioModelerRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePortfolioModelerRow(PortfolioModelerRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ModelDataSet modelDataSet = new ModelDataSet();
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
			xmlSchemaAttribute.FixedValue = modelDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PortfolioModelerDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = modelDataSet.GetSchemaSerializable();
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
	public class ModelProjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPM_PROJ_UID;

		private DataColumn columnPM_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPM_PROJ_IS_USER_SELECTED;

		private DataColumn columnPM_PROJ_IS_RELATED;

		private DataColumn columnPM_PROJ_IS_ACTIVE;

		private DataColumn columnPM_PROJ_SNET_DATE;

		private DataColumn columnPM_PROJ_FNLT_DATE;

		private DataColumn columnPM_PROJ_PRIORITY;

		private DataColumn columnPM_PROJ_RES_OPT;

		private DataColumn columnPM_PROJ_SCHEDULING_OPT;

		private DataColumn columnPM_PROJ_ACTUAL_COST;

		private DataColumn columnPM_PROJ_ACTUAL_EXPENSE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_UIDColumn => columnPM_PROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_UIDColumn => columnPM_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_IS_USER_SELECTEDColumn => columnPM_PROJ_IS_USER_SELECTED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_IS_RELATEDColumn => columnPM_PROJ_IS_RELATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_IS_ACTIVEColumn => columnPM_PROJ_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_SNET_DATEColumn => columnPM_PROJ_SNET_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_FNLT_DATEColumn => columnPM_PROJ_FNLT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_PRIORITYColumn => columnPM_PROJ_PRIORITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_RES_OPTColumn => columnPM_PROJ_RES_OPT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_SCHEDULING_OPTColumn => columnPM_PROJ_SCHEDULING_OPT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_ACTUAL_COSTColumn => columnPM_PROJ_ACTUAL_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_ACTUAL_EXPENSEColumn => columnPM_PROJ_ACTUAL_EXPENSE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow this[int index] => (ModelProjectsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelProjectsRowChangeEventHandler ModelProjectsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelProjectsRowChangeEventHandler ModelProjectsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelProjectsRowChangeEventHandler ModelProjectsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelProjectsRowChangeEventHandler ModelProjectsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsDataTable()
		{
			base.TableName = "ModelProjects";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ModelProjectsDataTable(DataTable table)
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
		protected ModelProjectsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddModelProjectsRow(ModelProjectsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow AddModelProjectsRow(Guid PM_PROJ_UID, Guid PM_UID, Guid PROJ_UID, string PROJ_NAME, bool PM_PROJ_IS_USER_SELECTED, bool PM_PROJ_IS_RELATED, bool PM_PROJ_IS_ACTIVE, DateTime PM_PROJ_SNET_DATE, DateTime PM_PROJ_FNLT_DATE, int PM_PROJ_PRIORITY, int PM_PROJ_RES_OPT, int PM_PROJ_SCHEDULING_OPT, double PM_PROJ_ACTUAL_COST, double PM_PROJ_ACTUAL_EXPENSE)
		{
			ModelProjectsRow modelProjectsRow = (ModelProjectsRow)NewRow();
			object[] itemArray = new object[14]
			{
				PM_PROJ_UID, PM_UID, PROJ_UID, PROJ_NAME, PM_PROJ_IS_USER_SELECTED, PM_PROJ_IS_RELATED, PM_PROJ_IS_ACTIVE, PM_PROJ_SNET_DATE, PM_PROJ_FNLT_DATE, PM_PROJ_PRIORITY,
				PM_PROJ_RES_OPT, PM_PROJ_SCHEDULING_OPT, PM_PROJ_ACTUAL_COST, PM_PROJ_ACTUAL_EXPENSE
			};
			modelProjectsRow.ItemArray = itemArray;
			base.Rows.Add(modelProjectsRow);
			return modelProjectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow FindByPM_PROJ_UID(Guid PM_PROJ_UID)
		{
			return (ModelProjectsRow)base.Rows.Find(new object[1] { PM_PROJ_UID });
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
			ModelProjectsDataTable modelProjectsDataTable = (ModelProjectsDataTable)base.Clone();
			modelProjectsDataTable.InitVars();
			return modelProjectsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ModelProjectsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPM_PROJ_UID = base.Columns["PM_PROJ_UID"];
			columnPM_UID = base.Columns["PM_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPM_PROJ_IS_USER_SELECTED = base.Columns["PM_PROJ_IS_USER_SELECTED"];
			columnPM_PROJ_IS_RELATED = base.Columns["PM_PROJ_IS_RELATED"];
			columnPM_PROJ_IS_ACTIVE = base.Columns["PM_PROJ_IS_ACTIVE"];
			columnPM_PROJ_SNET_DATE = base.Columns["PM_PROJ_SNET_DATE"];
			columnPM_PROJ_FNLT_DATE = base.Columns["PM_PROJ_FNLT_DATE"];
			columnPM_PROJ_PRIORITY = base.Columns["PM_PROJ_PRIORITY"];
			columnPM_PROJ_RES_OPT = base.Columns["PM_PROJ_RES_OPT"];
			columnPM_PROJ_SCHEDULING_OPT = base.Columns["PM_PROJ_SCHEDULING_OPT"];
			columnPM_PROJ_ACTUAL_COST = base.Columns["PM_PROJ_ACTUAL_COST"];
			columnPM_PROJ_ACTUAL_EXPENSE = base.Columns["PM_PROJ_ACTUAL_EXPENSE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPM_PROJ_UID = new DataColumn("PM_PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_UID);
			columnPM_UID = new DataColumn("PM_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPM_PROJ_IS_USER_SELECTED = new DataColumn("PM_PROJ_IS_USER_SELECTED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_IS_USER_SELECTED);
			columnPM_PROJ_IS_RELATED = new DataColumn("PM_PROJ_IS_RELATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_IS_RELATED);
			columnPM_PROJ_IS_ACTIVE = new DataColumn("PM_PROJ_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_IS_ACTIVE);
			columnPM_PROJ_SNET_DATE = new DataColumn("PM_PROJ_SNET_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_SNET_DATE);
			columnPM_PROJ_FNLT_DATE = new DataColumn("PM_PROJ_FNLT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_FNLT_DATE);
			columnPM_PROJ_PRIORITY = new DataColumn("PM_PROJ_PRIORITY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_PRIORITY);
			columnPM_PROJ_RES_OPT = new DataColumn("PM_PROJ_RES_OPT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_RES_OPT);
			columnPM_PROJ_SCHEDULING_OPT = new DataColumn("PM_PROJ_SCHEDULING_OPT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_SCHEDULING_OPT);
			columnPM_PROJ_ACTUAL_COST = new DataColumn("PM_PROJ_ACTUAL_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_ACTUAL_COST);
			columnPM_PROJ_ACTUAL_EXPENSE = new DataColumn("PM_PROJ_ACTUAL_EXPENSE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_ACTUAL_EXPENSE);
			base.Constraints.Add(new UniqueConstraint("ModelProjectsKey", new DataColumn[1] { columnPM_PROJ_UID }, isPrimaryKey: true));
			columnPM_PROJ_UID.AllowDBNull = false;
			columnPM_PROJ_UID.Unique = true;
			columnPM_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_NAME.ReadOnly = true;
			columnPM_PROJ_IS_USER_SELECTED.AllowDBNull = false;
			columnPM_PROJ_IS_RELATED.AllowDBNull = false;
			columnPM_PROJ_IS_ACTIVE.AllowDBNull = false;
			columnPM_PROJ_ACTUAL_COST.ReadOnly = true;
			columnPM_PROJ_ACTUAL_EXPENSE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow NewModelProjectsRow()
		{
			return (ModelProjectsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ModelProjectsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ModelProjectsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ModelProjectsRowChanged != null)
			{
				this.ModelProjectsRowChanged(this, new ModelProjectsRowChangeEvent((ModelProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ModelProjectsRowChanging != null)
			{
				this.ModelProjectsRowChanging(this, new ModelProjectsRowChangeEvent((ModelProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ModelProjectsRowDeleted != null)
			{
				this.ModelProjectsRowDeleted(this, new ModelProjectsRowChangeEvent((ModelProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ModelProjectsRowDeleting != null)
			{
				this.ModelProjectsRowDeleting(this, new ModelProjectsRowChangeEvent((ModelProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveModelProjectsRow(ModelProjectsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ModelDataSet modelDataSet = new ModelDataSet();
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
			xmlSchemaAttribute.FixedValue = modelDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ModelProjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = modelDataSet.GetSchemaSerializable();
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
	public class ModelResourcesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPM_RES_UID;

		private DataColumn columnPM_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_NAME;

		private DataColumn columnPM_RES_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_RES_UIDColumn => columnPM_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_UIDColumn => columnPM_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_RES_IS_ACTIVEColumn => columnPM_RES_IS_ACTIVE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelResourcesRow this[int index] => (ModelResourcesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelResourcesRowChangeEventHandler ModelResourcesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelResourcesRowChangeEventHandler ModelResourcesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelResourcesRowChangeEventHandler ModelResourcesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelResourcesRowChangeEventHandler ModelResourcesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelResourcesDataTable()
		{
			base.TableName = "ModelResources";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ModelResourcesDataTable(DataTable table)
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
		protected ModelResourcesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddModelResourcesRow(ModelResourcesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelResourcesRow AddModelResourcesRow(Guid PM_RES_UID, Guid PM_UID, Guid RES_UID, string RES_NAME, bool PM_RES_IS_ACTIVE)
		{
			ModelResourcesRow modelResourcesRow = (ModelResourcesRow)NewRow();
			object[] itemArray = new object[5] { PM_RES_UID, PM_UID, RES_UID, RES_NAME, PM_RES_IS_ACTIVE };
			modelResourcesRow.ItemArray = itemArray;
			base.Rows.Add(modelResourcesRow);
			return modelResourcesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelResourcesRow FindByPM_RES_UID(Guid PM_RES_UID)
		{
			return (ModelResourcesRow)base.Rows.Find(new object[1] { PM_RES_UID });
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
			ModelResourcesDataTable modelResourcesDataTable = (ModelResourcesDataTable)base.Clone();
			modelResourcesDataTable.InitVars();
			return modelResourcesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ModelResourcesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPM_RES_UID = base.Columns["PM_RES_UID"];
			columnPM_UID = base.Columns["PM_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnPM_RES_IS_ACTIVE = base.Columns["PM_RES_IS_ACTIVE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPM_RES_UID = new DataColumn("PM_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_RES_UID);
			columnPM_UID = new DataColumn("PM_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnPM_RES_IS_ACTIVE = new DataColumn("PM_RES_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPM_RES_IS_ACTIVE);
			base.Constraints.Add(new UniqueConstraint("ModelResourcesDataSetKey", new DataColumn[1] { columnPM_RES_UID }, isPrimaryKey: true));
			columnPM_RES_UID.AllowDBNull = false;
			columnPM_RES_UID.Unique = true;
			columnPM_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnRES_NAME.ReadOnly = true;
			columnPM_RES_IS_ACTIVE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelResourcesRow NewModelResourcesRow()
		{
			return (ModelResourcesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ModelResourcesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ModelResourcesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ModelResourcesRowChanged != null)
			{
				this.ModelResourcesRowChanged(this, new ModelResourcesRowChangeEvent((ModelResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ModelResourcesRowChanging != null)
			{
				this.ModelResourcesRowChanging(this, new ModelResourcesRowChangeEvent((ModelResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ModelResourcesRowDeleted != null)
			{
				this.ModelResourcesRowDeleted(this, new ModelResourcesRowChangeEvent((ModelResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ModelResourcesRowDeleting != null)
			{
				this.ModelResourcesRowDeleting(this, new ModelResourcesRowChangeEvent((ModelResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveModelResourcesRow(ModelResourcesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ModelDataSet modelDataSet = new ModelDataSet();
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
			xmlSchemaAttribute.FixedValue = modelDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ModelResourcesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = modelDataSet.GetSchemaSerializable();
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

	public class PortfolioModelerRow : DataRow
	{
		private PortfolioModelerDataTable tablePortfolioModeler;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_UID
		{
			get
			{
				return (Guid)base[tablePortfolioModeler.PM_UIDColumn];
			}
			set
			{
				base[tablePortfolioModeler.PM_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PM_NAME
		{
			get
			{
				return (string)base[tablePortfolioModeler.PM_NAMEColumn];
			}
			set
			{
				base[tablePortfolioModeler.PM_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_PARENT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tablePortfolioModeler.PM_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PARENT_UID' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_PARENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PM_VERSION
		{
			get
			{
				try
				{
					return (string)base[tablePortfolioModeler.PM_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_VERSION' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_VERSIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PM_DESC
		{
			get
			{
				try
				{
					return (string)base[tablePortfolioModeler.PM_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_DESC' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_DESCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PM_LAST_REFRESH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePortfolioModeler.PM_LAST_REFRESH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_LAST_REFRESH_DATE' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_LAST_REFRESH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_CHECKOUTBY
		{
			get
			{
				try
				{
					return (Guid)base[tablePortfolioModeler.PM_CHECKOUTBYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_CHECKOUTBY' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_CHECKOUTBYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CHECKED_OUT_BY_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePortfolioModeler.CHECKED_OUT_BY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CHECKED_OUT_BY_NAME' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.CHECKED_OUT_BY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_CREATED_BY_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tablePortfolioModeler.PM_CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_CREATED_BY_RES_UID' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_CREATED_BY_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CREATED_BY_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePortfolioModeler.CREATED_BY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_NAME' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.CREATED_BY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePortfolioModeler.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_LAST_UPDATED_BY_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tablePortfolioModeler.PM_LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_LAST_UPDATED_BY_RES_UID' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_LAST_UPDATED_BY_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LAST_UPDATED_BY_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePortfolioModeler.LAST_UPDATED_BY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_NAME' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.LAST_UPDATED_BY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PM_LAST_UPDATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePortfolioModeler.PM_LAST_UPDATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_LAST_UPDATED_DATE' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_LAST_UPDATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PM_RES_POOL_OPTION
		{
			get
			{
				try
				{
					return (int)base[tablePortfolioModeler.PM_RES_POOL_OPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_RES_POOL_OPTION' in table 'PortfolioModeler' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePortfolioModeler.PM_RES_POOL_OPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PortfolioModelerRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePortfolioModeler = (PortfolioModelerDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PARENT_UIDNull()
		{
			return IsNull(tablePortfolioModeler.PM_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PARENT_UIDNull()
		{
			base[tablePortfolioModeler.PM_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_VERSIONNull()
		{
			return IsNull(tablePortfolioModeler.PM_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_VERSIONNull()
		{
			base[tablePortfolioModeler.PM_VERSIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_DESCNull()
		{
			return IsNull(tablePortfolioModeler.PM_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_DESCNull()
		{
			base[tablePortfolioModeler.PM_DESCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_LAST_REFRESH_DATENull()
		{
			return IsNull(tablePortfolioModeler.PM_LAST_REFRESH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_LAST_REFRESH_DATENull()
		{
			base[tablePortfolioModeler.PM_LAST_REFRESH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_CHECKOUTBYNull()
		{
			return IsNull(tablePortfolioModeler.PM_CHECKOUTBYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_CHECKOUTBYNull()
		{
			base[tablePortfolioModeler.PM_CHECKOUTBYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCHECKED_OUT_BY_NAMENull()
		{
			return IsNull(tablePortfolioModeler.CHECKED_OUT_BY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCHECKED_OUT_BY_NAMENull()
		{
			base[tablePortfolioModeler.CHECKED_OUT_BY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_CREATED_BY_RES_UIDNull()
		{
			return IsNull(tablePortfolioModeler.PM_CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_CREATED_BY_RES_UIDNull()
		{
			base[tablePortfolioModeler.PM_CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_NAMENull()
		{
			return IsNull(tablePortfolioModeler.CREATED_BY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_NAMENull()
		{
			base[tablePortfolioModeler.CREATED_BY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tablePortfolioModeler.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tablePortfolioModeler.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_LAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tablePortfolioModeler.PM_LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_LAST_UPDATED_BY_RES_UIDNull()
		{
			base[tablePortfolioModeler.PM_LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_NAMENull()
		{
			return IsNull(tablePortfolioModeler.LAST_UPDATED_BY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_NAMENull()
		{
			base[tablePortfolioModeler.LAST_UPDATED_BY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_LAST_UPDATED_DATENull()
		{
			return IsNull(tablePortfolioModeler.PM_LAST_UPDATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_LAST_UPDATED_DATENull()
		{
			base[tablePortfolioModeler.PM_LAST_UPDATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_RES_POOL_OPTIONNull()
		{
			return IsNull(tablePortfolioModeler.PM_RES_POOL_OPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_RES_POOL_OPTIONNull()
		{
			base[tablePortfolioModeler.PM_RES_POOL_OPTIONColumn] = Convert.DBNull;
		}
	}

	public class ModelProjectsRow : DataRow
	{
		private ModelProjectsDataTable tableModelProjects;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_PROJ_UID
		{
			get
			{
				return (Guid)base[tableModelProjects.PM_PROJ_UIDColumn];
			}
			set
			{
				base[tableModelProjects.PM_PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_UID
		{
			get
			{
				return (Guid)base[tableModelProjects.PM_UIDColumn];
			}
			set
			{
				base[tableModelProjects.PM_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableModelProjects.PROJ_UIDColumn];
			}
			set
			{
				base[tableModelProjects.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableModelProjects.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PM_PROJ_IS_USER_SELECTED
		{
			get
			{
				return (bool)base[tableModelProjects.PM_PROJ_IS_USER_SELECTEDColumn];
			}
			set
			{
				base[tableModelProjects.PM_PROJ_IS_USER_SELECTEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PM_PROJ_IS_RELATED
		{
			get
			{
				return (bool)base[tableModelProjects.PM_PROJ_IS_RELATEDColumn];
			}
			set
			{
				base[tableModelProjects.PM_PROJ_IS_RELATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PM_PROJ_IS_ACTIVE
		{
			get
			{
				return (bool)base[tableModelProjects.PM_PROJ_IS_ACTIVEColumn];
			}
			set
			{
				base[tableModelProjects.PM_PROJ_IS_ACTIVEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PM_PROJ_SNET_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableModelProjects.PM_PROJ_SNET_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_SNET_DATE' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_SNET_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PM_PROJ_FNLT_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableModelProjects.PM_PROJ_FNLT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_FNLT_DATE' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_FNLT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PM_PROJ_PRIORITY
		{
			get
			{
				try
				{
					return (int)base[tableModelProjects.PM_PROJ_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_PRIORITY' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PM_PROJ_RES_OPT
		{
			get
			{
				try
				{
					return (int)base[tableModelProjects.PM_PROJ_RES_OPTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_RES_OPT' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_RES_OPTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PM_PROJ_SCHEDULING_OPT
		{
			get
			{
				try
				{
					return (int)base[tableModelProjects.PM_PROJ_SCHEDULING_OPTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_SCHEDULING_OPT' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_SCHEDULING_OPTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PM_PROJ_ACTUAL_COST
		{
			get
			{
				try
				{
					return (double)base[tableModelProjects.PM_PROJ_ACTUAL_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_ACTUAL_COST' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_ACTUAL_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PM_PROJ_ACTUAL_EXPENSE
		{
			get
			{
				try
				{
					return (double)base[tableModelProjects.PM_PROJ_ACTUAL_EXPENSEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_ACTUAL_EXPENSE' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_ACTUAL_EXPENSEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ModelProjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableModelProjects = (ModelProjectsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableModelProjects.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableModelProjects.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_SNET_DATENull()
		{
			return IsNull(tableModelProjects.PM_PROJ_SNET_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_SNET_DATENull()
		{
			base[tableModelProjects.PM_PROJ_SNET_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_FNLT_DATENull()
		{
			return IsNull(tableModelProjects.PM_PROJ_FNLT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_FNLT_DATENull()
		{
			base[tableModelProjects.PM_PROJ_FNLT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_PRIORITYNull()
		{
			return IsNull(tableModelProjects.PM_PROJ_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_PRIORITYNull()
		{
			base[tableModelProjects.PM_PROJ_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_RES_OPTNull()
		{
			return IsNull(tableModelProjects.PM_PROJ_RES_OPTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_RES_OPTNull()
		{
			base[tableModelProjects.PM_PROJ_RES_OPTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_SCHEDULING_OPTNull()
		{
			return IsNull(tableModelProjects.PM_PROJ_SCHEDULING_OPTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_SCHEDULING_OPTNull()
		{
			base[tableModelProjects.PM_PROJ_SCHEDULING_OPTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_ACTUAL_COSTNull()
		{
			return IsNull(tableModelProjects.PM_PROJ_ACTUAL_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_ACTUAL_COSTNull()
		{
			base[tableModelProjects.PM_PROJ_ACTUAL_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_ACTUAL_EXPENSENull()
		{
			return IsNull(tableModelProjects.PM_PROJ_ACTUAL_EXPENSEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_ACTUAL_EXPENSENull()
		{
			base[tableModelProjects.PM_PROJ_ACTUAL_EXPENSEColumn] = Convert.DBNull;
		}
	}

	public class ModelResourcesRow : DataRow
	{
		private ModelResourcesDataTable tableModelResources;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_RES_UID
		{
			get
			{
				return (Guid)base[tableModelResources.PM_RES_UIDColumn];
			}
			set
			{
				base[tableModelResources.PM_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_UID
		{
			get
			{
				return (Guid)base[tableModelResources.PM_UIDColumn];
			}
			set
			{
				base[tableModelResources.PM_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableModelResources.RES_UIDColumn];
			}
			set
			{
				base[tableModelResources.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableModelResources.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'ModelResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelResources.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PM_RES_IS_ACTIVE
		{
			get
			{
				return (bool)base[tableModelResources.PM_RES_IS_ACTIVEColumn];
			}
			set
			{
				base[tableModelResources.PM_RES_IS_ACTIVEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ModelResourcesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableModelResources = (ModelResourcesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableModelResources.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableModelResources.RES_NAMEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PortfolioModelerRowChangeEvent : EventArgs
	{
		private PortfolioModelerRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelerRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PortfolioModelerRowChangeEvent(PortfolioModelerRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ModelProjectsRowChangeEvent : EventArgs
	{
		private ModelProjectsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRowChangeEvent(ModelProjectsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ModelResourcesRowChangeEvent : EventArgs
	{
		private ModelResourcesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelResourcesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelResourcesRowChangeEvent(ModelResourcesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private PortfolioModelerDataTable tablePortfolioModeler;

	private ModelProjectsDataTable tableModelProjects;

	private ModelResourcesDataTable tableModelResources;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioModelerDataTable PortfolioModeler => tablePortfolioModeler;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ModelProjectsDataTable ModelProjects => tableModelProjects;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ModelResourcesDataTable ModelResources => tableModelResources;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ModelProjects, "PM_PROJ_SNET_DATE", "PM_PROJ_IS_ACTIVE", "PM_PROJ_IS_USER_SELECTED", "PROJ_NAME", "PM_PROJ_FNLT_DATE", "PM_PROJ_ACTUAL_COST", "PM_PROJ_PRIORITY", "PM_PROJ_SCHEDULING_OPT", "PM_PROJ_UID", "PROJ_UID", "PM_PROJ_RES_OPT", "PM_UID", "PM_PROJ_IS_RELATED", "PM_PROJ_ACTUAL_EXPENSE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(PortfolioModeler, "PM_CREATED_BY_RES_UID", "PM_VERSION", "PM_LAST_REFRESH_DATE", "CREATED_DATE", "PM_NAME", "CREATED_BY_NAME", "PM_RES_POOL_OPTION", "PM_LAST_UPDATED_BY_RES_UID", "CHECKED_OUT_BY_NAME", "PM_CHECKOUTBY", "PM_DESC", "LAST_UPDATED_BY_NAME", "PM_UID", "PM_PARENT_UID", "PM_LAST_UPDATED_DATE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ModelResources, "RES_UID", "RES_NAME", "PM_UID", "PM_RES_UID", "PM_RES_IS_ACTIVE");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ModelDataSet()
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
	protected ModelDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["PortfolioModeler"] != null)
			{
				base.Tables.Add(new PortfolioModelerDataTable(dataSet.Tables["PortfolioModeler"]));
			}
			if (dataSet.Tables["ModelProjects"] != null)
			{
				base.Tables.Add(new ModelProjectsDataTable(dataSet.Tables["ModelProjects"]));
			}
			if (dataSet.Tables["ModelResources"] != null)
			{
				base.Tables.Add(new ModelResourcesDataTable(dataSet.Tables["ModelResources"]));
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
		ModelDataSet modelDataSet = (ModelDataSet)base.Clone();
		modelDataSet.InitVars();
		modelDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return modelDataSet;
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
			if (dataSet.Tables["PortfolioModeler"] != null)
			{
				base.Tables.Add(new PortfolioModelerDataTable(dataSet.Tables["PortfolioModeler"]));
			}
			if (dataSet.Tables["ModelProjects"] != null)
			{
				base.Tables.Add(new ModelProjectsDataTable(dataSet.Tables["ModelProjects"]));
			}
			if (dataSet.Tables["ModelResources"] != null)
			{
				base.Tables.Add(new ModelResourcesDataTable(dataSet.Tables["ModelResources"]));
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
		tablePortfolioModeler = (PortfolioModelerDataTable)base.Tables["PortfolioModeler"];
		if (initTable && tablePortfolioModeler != null)
		{
			tablePortfolioModeler.InitVars();
		}
		tableModelProjects = (ModelProjectsDataTable)base.Tables["ModelProjects"];
		if (initTable && tableModelProjects != null)
		{
			tableModelProjects.InitVars();
		}
		tableModelResources = (ModelResourcesDataTable)base.Tables["ModelResources"];
		if (initTable && tableModelResources != null)
		{
			tableModelResources.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ModelDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ModelDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablePortfolioModeler = new PortfolioModelerDataTable();
		base.Tables.Add(tablePortfolioModeler);
		tableModelProjects = new ModelProjectsDataTable();
		base.Tables.Add(tableModelProjects);
		tableModelResources = new ModelResourcesDataTable();
		base.Tables.Add(tableModelResources);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePortfolioModeler()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeModelProjects()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeModelResources()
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
		ModelDataSet modelDataSet = new ModelDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = modelDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = modelDataSet.GetSchemaSerializable();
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
