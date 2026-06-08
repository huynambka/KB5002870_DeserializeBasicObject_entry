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
[XmlRoot("PortfolioDataset")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class PortfolioDataset : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void MSP_WEB_PORTFOLIO_PROJECTRowChangeEventHandler(object sender, MSP_WEB_PORTFOLIO_PROJECTRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void MSP_WEB_PORTFOLIORowChangeEventHandler(object sender, MSP_WEB_PORTFOLIORowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class MSP_WEB_PORTFOLIO_PROJECTDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPORTFOLIO_UID;

		private DataColumn columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_UIDColumn => columnPORTFOLIO_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIO_PROJECTRow this[int index] => (MSP_WEB_PORTFOLIO_PROJECTRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_WEB_PORTFOLIO_PROJECTRowChangeEventHandler MSP_WEB_PORTFOLIO_PROJECTRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_WEB_PORTFOLIO_PROJECTRowChangeEventHandler MSP_WEB_PORTFOLIO_PROJECTRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_WEB_PORTFOLIO_PROJECTRowChangeEventHandler MSP_WEB_PORTFOLIO_PROJECTRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_WEB_PORTFOLIO_PROJECTRowChangeEventHandler MSP_WEB_PORTFOLIO_PROJECTRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIO_PROJECTDataTable()
		{
			base.TableName = "MSP_WEB_PORTFOLIO_PROJECT";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_WEB_PORTFOLIO_PROJECTDataTable(DataTable table)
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
		protected MSP_WEB_PORTFOLIO_PROJECTDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddMSP_WEB_PORTFOLIO_PROJECTRow(MSP_WEB_PORTFOLIO_PROJECTRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIO_PROJECTRow AddMSP_WEB_PORTFOLIO_PROJECTRow(MSP_WEB_PORTFOLIORow parentMSP_WEB_PORTFOLIORowByMSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT, Guid PROJ_UID)
		{
			MSP_WEB_PORTFOLIO_PROJECTRow mSP_WEB_PORTFOLIO_PROJECTRow = (MSP_WEB_PORTFOLIO_PROJECTRow)NewRow();
			object[] array = new object[2] { null, PROJ_UID };
			if (parentMSP_WEB_PORTFOLIORowByMSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT != null)
			{
				array[0] = parentMSP_WEB_PORTFOLIORowByMSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT[0];
			}
			mSP_WEB_PORTFOLIO_PROJECTRow.ItemArray = array;
			base.Rows.Add(mSP_WEB_PORTFOLIO_PROJECTRow);
			return mSP_WEB_PORTFOLIO_PROJECTRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIO_PROJECTRow FindByPORTFOLIO_UIDPROJ_UID(Guid PORTFOLIO_UID, Guid PROJ_UID)
		{
			return (MSP_WEB_PORTFOLIO_PROJECTRow)base.Rows.Find(new object[2] { PORTFOLIO_UID, PROJ_UID });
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
			MSP_WEB_PORTFOLIO_PROJECTDataTable mSP_WEB_PORTFOLIO_PROJECTDataTable = (MSP_WEB_PORTFOLIO_PROJECTDataTable)base.Clone();
			mSP_WEB_PORTFOLIO_PROJECTDataTable.InitVars();
			return mSP_WEB_PORTFOLIO_PROJECTDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new MSP_WEB_PORTFOLIO_PROJECTDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPORTFOLIO_UID = base.Columns["PORTFOLIO_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPORTFOLIO_UID = new DataColumn("PORTFOLIO_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			base.Constraints.Add(new UniqueConstraint("DataSet1Key1", new DataColumn[2] { columnPORTFOLIO_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnPORTFOLIO_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIO_PROJECTRow NewMSP_WEB_PORTFOLIO_PROJECTRow()
		{
			return (MSP_WEB_PORTFOLIO_PROJECTRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new MSP_WEB_PORTFOLIO_PROJECTRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(MSP_WEB_PORTFOLIO_PROJECTRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.MSP_WEB_PORTFOLIO_PROJECTRowChanged != null)
			{
				this.MSP_WEB_PORTFOLIO_PROJECTRowChanged(this, new MSP_WEB_PORTFOLIO_PROJECTRowChangeEvent((MSP_WEB_PORTFOLIO_PROJECTRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.MSP_WEB_PORTFOLIO_PROJECTRowChanging != null)
			{
				this.MSP_WEB_PORTFOLIO_PROJECTRowChanging(this, new MSP_WEB_PORTFOLIO_PROJECTRowChangeEvent((MSP_WEB_PORTFOLIO_PROJECTRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.MSP_WEB_PORTFOLIO_PROJECTRowDeleted != null)
			{
				this.MSP_WEB_PORTFOLIO_PROJECTRowDeleted(this, new MSP_WEB_PORTFOLIO_PROJECTRowChangeEvent((MSP_WEB_PORTFOLIO_PROJECTRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.MSP_WEB_PORTFOLIO_PROJECTRowDeleting != null)
			{
				this.MSP_WEB_PORTFOLIO_PROJECTRowDeleting(this, new MSP_WEB_PORTFOLIO_PROJECTRowChangeEvent((MSP_WEB_PORTFOLIO_PROJECTRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveMSP_WEB_PORTFOLIO_PROJECTRow(MSP_WEB_PORTFOLIO_PROJECTRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PortfolioDataset portfolioDataset = new PortfolioDataset();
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
			xmlSchemaAttribute.FixedValue = portfolioDataset.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "MSP_WEB_PORTFOLIO_PROJECTDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = portfolioDataset.GetSchemaSerializable();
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
	public class MSP_WEB_PORTFOLIODataTable : DataTable, IEnumerable
	{
		private DataColumn columnPORTFOLIO_UID;

		private DataColumn columnPORTFOLIO_CREATOR_UID;

		private DataColumn columnPORTFOLIO_SPONSOR_UID;

		private DataColumn columnPORTFOLIO_NAME;

		private DataColumn columnPORTFOLIO_DESCRIPTION;

		private DataColumn columnPORTFOLIO_CREATE_DATE;

		private DataColumn columnPORTFOLIO_REPORT_UID;

		private DataColumn columnPORTFOLIO_FORMULA;

		private DataColumn columnPORTFOLIO_IS_BUDGET;

		private DataColumn columnPORTFOLIO_IS_PUBLIC;

		private DataColumn columnPORTFOLIO_IS_PROGRAM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_UIDColumn => columnPORTFOLIO_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_CREATOR_UIDColumn => columnPORTFOLIO_CREATOR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_SPONSOR_UIDColumn => columnPORTFOLIO_SPONSOR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_NAMEColumn => columnPORTFOLIO_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_DESCRIPTIONColumn => columnPORTFOLIO_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_CREATE_DATEColumn => columnPORTFOLIO_CREATE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_REPORT_UIDColumn => columnPORTFOLIO_REPORT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_FORMULAColumn => columnPORTFOLIO_FORMULA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_IS_BUDGETColumn => columnPORTFOLIO_IS_BUDGET;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_IS_PUBLICColumn => columnPORTFOLIO_IS_PUBLIC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_IS_PROGRAMColumn => columnPORTFOLIO_IS_PROGRAM;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIORow this[int index] => (MSP_WEB_PORTFOLIORow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_WEB_PORTFOLIORowChangeEventHandler MSP_WEB_PORTFOLIORowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_WEB_PORTFOLIORowChangeEventHandler MSP_WEB_PORTFOLIORowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_WEB_PORTFOLIORowChangeEventHandler MSP_WEB_PORTFOLIORowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event MSP_WEB_PORTFOLIORowChangeEventHandler MSP_WEB_PORTFOLIORowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIODataTable()
		{
			base.TableName = "MSP_WEB_PORTFOLIO";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_WEB_PORTFOLIODataTable(DataTable table)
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
		protected MSP_WEB_PORTFOLIODataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddMSP_WEB_PORTFOLIORow(MSP_WEB_PORTFOLIORow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIORow AddMSP_WEB_PORTFOLIORow(Guid PORTFOLIO_UID, Guid PORTFOLIO_CREATOR_UID, Guid PORTFOLIO_SPONSOR_UID, string PORTFOLIO_NAME, string PORTFOLIO_DESCRIPTION, DateTime PORTFOLIO_CREATE_DATE, string PORTFOLIO_REPORT_UID, string PORTFOLIO_FORMULA, bool PORTFOLIO_IS_BUDGET, bool PORTFOLIO_IS_PUBLIC, bool PORTFOLIO_IS_PROGRAM)
		{
			MSP_WEB_PORTFOLIORow mSP_WEB_PORTFOLIORow = (MSP_WEB_PORTFOLIORow)NewRow();
			object[] itemArray = new object[11]
			{
				PORTFOLIO_UID, PORTFOLIO_CREATOR_UID, PORTFOLIO_SPONSOR_UID, PORTFOLIO_NAME, PORTFOLIO_DESCRIPTION, PORTFOLIO_CREATE_DATE, PORTFOLIO_REPORT_UID, PORTFOLIO_FORMULA, PORTFOLIO_IS_BUDGET, PORTFOLIO_IS_PUBLIC,
				PORTFOLIO_IS_PROGRAM
			};
			mSP_WEB_PORTFOLIORow.ItemArray = itemArray;
			base.Rows.Add(mSP_WEB_PORTFOLIORow);
			return mSP_WEB_PORTFOLIORow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIORow FindByPORTFOLIO_UID(Guid PORTFOLIO_UID)
		{
			return (MSP_WEB_PORTFOLIORow)base.Rows.Find(new object[1] { PORTFOLIO_UID });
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
			MSP_WEB_PORTFOLIODataTable mSP_WEB_PORTFOLIODataTable = (MSP_WEB_PORTFOLIODataTable)base.Clone();
			mSP_WEB_PORTFOLIODataTable.InitVars();
			return mSP_WEB_PORTFOLIODataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new MSP_WEB_PORTFOLIODataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPORTFOLIO_UID = base.Columns["PORTFOLIO_UID"];
			columnPORTFOLIO_CREATOR_UID = base.Columns["PORTFOLIO_CREATOR_UID"];
			columnPORTFOLIO_SPONSOR_UID = base.Columns["PORTFOLIO_SPONSOR_UID"];
			columnPORTFOLIO_NAME = base.Columns["PORTFOLIO_NAME"];
			columnPORTFOLIO_DESCRIPTION = base.Columns["PORTFOLIO_DESCRIPTION"];
			columnPORTFOLIO_CREATE_DATE = base.Columns["PORTFOLIO_CREATE_DATE"];
			columnPORTFOLIO_REPORT_UID = base.Columns["PORTFOLIO_REPORT_UID"];
			columnPORTFOLIO_FORMULA = base.Columns["PORTFOLIO_FORMULA"];
			columnPORTFOLIO_IS_BUDGET = base.Columns["PORTFOLIO_IS_BUDGET"];
			columnPORTFOLIO_IS_PUBLIC = base.Columns["PORTFOLIO_IS_PUBLIC"];
			columnPORTFOLIO_IS_PROGRAM = base.Columns["PORTFOLIO_IS_PROGRAM"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPORTFOLIO_UID = new DataColumn("PORTFOLIO_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_UID);
			columnPORTFOLIO_CREATOR_UID = new DataColumn("PORTFOLIO_CREATOR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_CREATOR_UID);
			columnPORTFOLIO_SPONSOR_UID = new DataColumn("PORTFOLIO_SPONSOR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_SPONSOR_UID);
			columnPORTFOLIO_NAME = new DataColumn("PORTFOLIO_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_NAME);
			columnPORTFOLIO_DESCRIPTION = new DataColumn("PORTFOLIO_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_DESCRIPTION);
			columnPORTFOLIO_CREATE_DATE = new DataColumn("PORTFOLIO_CREATE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_CREATE_DATE);
			columnPORTFOLIO_REPORT_UID = new DataColumn("PORTFOLIO_REPORT_UID", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_REPORT_UID);
			columnPORTFOLIO_FORMULA = new DataColumn("PORTFOLIO_FORMULA", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_FORMULA);
			columnPORTFOLIO_IS_BUDGET = new DataColumn("PORTFOLIO_IS_BUDGET", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_IS_BUDGET);
			columnPORTFOLIO_IS_PUBLIC = new DataColumn("PORTFOLIO_IS_PUBLIC", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_IS_PUBLIC);
			columnPORTFOLIO_IS_PROGRAM = new DataColumn("PORTFOLIO_IS_PROGRAM", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_IS_PROGRAM);
			base.Constraints.Add(new UniqueConstraint("DataSet1Key2", new DataColumn[1] { columnPORTFOLIO_UID }, isPrimaryKey: true));
			columnPORTFOLIO_UID.AllowDBNull = false;
			columnPORTFOLIO_UID.Unique = true;
			columnPORTFOLIO_NAME.AllowDBNull = false;
			columnPORTFOLIO_CREATE_DATE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIORow NewMSP_WEB_PORTFOLIORow()
		{
			return (MSP_WEB_PORTFOLIORow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new MSP_WEB_PORTFOLIORow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(MSP_WEB_PORTFOLIORow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.MSP_WEB_PORTFOLIORowChanged != null)
			{
				this.MSP_WEB_PORTFOLIORowChanged(this, new MSP_WEB_PORTFOLIORowChangeEvent((MSP_WEB_PORTFOLIORow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.MSP_WEB_PORTFOLIORowChanging != null)
			{
				this.MSP_WEB_PORTFOLIORowChanging(this, new MSP_WEB_PORTFOLIORowChangeEvent((MSP_WEB_PORTFOLIORow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.MSP_WEB_PORTFOLIORowDeleted != null)
			{
				this.MSP_WEB_PORTFOLIORowDeleted(this, new MSP_WEB_PORTFOLIORowChangeEvent((MSP_WEB_PORTFOLIORow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.MSP_WEB_PORTFOLIORowDeleting != null)
			{
				this.MSP_WEB_PORTFOLIORowDeleting(this, new MSP_WEB_PORTFOLIORowChangeEvent((MSP_WEB_PORTFOLIORow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveMSP_WEB_PORTFOLIORow(MSP_WEB_PORTFOLIORow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PortfolioDataset portfolioDataset = new PortfolioDataset();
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
			xmlSchemaAttribute.FixedValue = portfolioDataset.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "MSP_WEB_PORTFOLIODataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = portfolioDataset.GetSchemaSerializable();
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

	public class MSP_WEB_PORTFOLIO_PROJECTRow : DataRow
	{
		private MSP_WEB_PORTFOLIO_PROJECTDataTable tableMSP_WEB_PORTFOLIO_PROJECT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PORTFOLIO_UID
		{
			get
			{
				return (Guid)base[tableMSP_WEB_PORTFOLIO_PROJECT.PORTFOLIO_UIDColumn];
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO_PROJECT.PORTFOLIO_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableMSP_WEB_PORTFOLIO_PROJECT.PROJ_UIDColumn];
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO_PROJECT.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIORow MSP_WEB_PORTFOLIORow
		{
			get
			{
				return (MSP_WEB_PORTFOLIORow)GetParentRow(base.Table.ParentRelations["MSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["MSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_WEB_PORTFOLIO_PROJECTRow(DataRowBuilder rb)
			: base(rb)
		{
			tableMSP_WEB_PORTFOLIO_PROJECT = (MSP_WEB_PORTFOLIO_PROJECTDataTable)base.Table;
		}
	}

	public class MSP_WEB_PORTFOLIORow : DataRow
	{
		private MSP_WEB_PORTFOLIODataTable tableMSP_WEB_PORTFOLIO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PORTFOLIO_UID
		{
			get
			{
				return (Guid)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_UIDColumn];
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PORTFOLIO_CREATOR_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_CREATOR_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_CREATOR_UID' in table 'MSP_WEB_PORTFOLIO' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_CREATOR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PORTFOLIO_SPONSOR_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_SPONSOR_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_SPONSOR_UID' in table 'MSP_WEB_PORTFOLIO' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_SPONSOR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PORTFOLIO_NAME
		{
			get
			{
				return (string)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_NAMEColumn];
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PORTFOLIO_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_DESCRIPTION' in table 'MSP_WEB_PORTFOLIO' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PORTFOLIO_CREATE_DATE
		{
			get
			{
				return (DateTime)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_CREATE_DATEColumn];
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_CREATE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PORTFOLIO_REPORT_UID
		{
			get
			{
				try
				{
					return (string)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_REPORT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_REPORT_UID' in table 'MSP_WEB_PORTFOLIO' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_REPORT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PORTFOLIO_FORMULA
		{
			get
			{
				try
				{
					return (string)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_FORMULAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_FORMULA' in table 'MSP_WEB_PORTFOLIO' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_FORMULAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PORTFOLIO_IS_BUDGET
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_BUDGETColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_IS_BUDGET' in table 'MSP_WEB_PORTFOLIO' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_BUDGETColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PORTFOLIO_IS_PUBLIC
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_PUBLICColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_IS_PUBLIC' in table 'MSP_WEB_PORTFOLIO' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_PUBLICColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PORTFOLIO_IS_PROGRAM
		{
			get
			{
				try
				{
					return (bool)base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_PROGRAMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_IS_PROGRAM' in table 'MSP_WEB_PORTFOLIO' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_PROGRAMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal MSP_WEB_PORTFOLIORow(DataRowBuilder rb)
			: base(rb)
		{
			tableMSP_WEB_PORTFOLIO = (MSP_WEB_PORTFOLIODataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_CREATOR_UIDNull()
		{
			return IsNull(tableMSP_WEB_PORTFOLIO.PORTFOLIO_CREATOR_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_CREATOR_UIDNull()
		{
			base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_CREATOR_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_SPONSOR_UIDNull()
		{
			return IsNull(tableMSP_WEB_PORTFOLIO.PORTFOLIO_SPONSOR_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_SPONSOR_UIDNull()
		{
			base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_SPONSOR_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_DESCRIPTIONNull()
		{
			return IsNull(tableMSP_WEB_PORTFOLIO.PORTFOLIO_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_DESCRIPTIONNull()
		{
			base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_REPORT_UIDNull()
		{
			return IsNull(tableMSP_WEB_PORTFOLIO.PORTFOLIO_REPORT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_REPORT_UIDNull()
		{
			base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_REPORT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_FORMULANull()
		{
			return IsNull(tableMSP_WEB_PORTFOLIO.PORTFOLIO_FORMULAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_FORMULANull()
		{
			base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_FORMULAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_IS_BUDGETNull()
		{
			return IsNull(tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_BUDGETColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_IS_BUDGETNull()
		{
			base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_BUDGETColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_IS_PUBLICNull()
		{
			return IsNull(tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_PUBLICColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_IS_PUBLICNull()
		{
			base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_PUBLICColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_IS_PROGRAMNull()
		{
			return IsNull(tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_PROGRAMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_IS_PROGRAMNull()
		{
			base[tableMSP_WEB_PORTFOLIO.PORTFOLIO_IS_PROGRAMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIO_PROJECTRow[] GetMSP_WEB_PORTFOLIO_PROJECTRows()
		{
			if (base.Table.ChildRelations["MSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT"] == null)
			{
				return new MSP_WEB_PORTFOLIO_PROJECTRow[0];
			}
			return (MSP_WEB_PORTFOLIO_PROJECTRow[])GetChildRows(base.Table.ChildRelations["MSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT"]);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class MSP_WEB_PORTFOLIO_PROJECTRowChangeEvent : EventArgs
	{
		private MSP_WEB_PORTFOLIO_PROJECTRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIO_PROJECTRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIO_PROJECTRowChangeEvent(MSP_WEB_PORTFOLIO_PROJECTRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class MSP_WEB_PORTFOLIORowChangeEvent : EventArgs
	{
		private MSP_WEB_PORTFOLIORow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIORow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public MSP_WEB_PORTFOLIORowChangeEvent(MSP_WEB_PORTFOLIORow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private MSP_WEB_PORTFOLIO_PROJECTDataTable tableMSP_WEB_PORTFOLIO_PROJECT;

	private MSP_WEB_PORTFOLIODataTable tableMSP_WEB_PORTFOLIO;

	private DataRelation relationMSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public MSP_WEB_PORTFOLIO_PROJECTDataTable MSP_WEB_PORTFOLIO_PROJECT => tableMSP_WEB_PORTFOLIO_PROJECT;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public MSP_WEB_PORTFOLIODataTable MSP_WEB_PORTFOLIO => tableMSP_WEB_PORTFOLIO;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(MSP_WEB_PORTFOLIO, "PORTFOLIO_FORMULA", "PORTFOLIO_DESCRIPTION", "PORTFOLIO_IS_BUDGET", "PORTFOLIO_REPORT_UID", "PORTFOLIO_SPONSOR_UID", "PORTFOLIO_NAME", "PORTFOLIO_UID", "PORTFOLIO_CREATOR_UID", "PORTFOLIO_IS_PUBLIC", "PORTFOLIO_CREATE_DATE", "PORTFOLIO_IS_PROGRAM");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(MSP_WEB_PORTFOLIO_PROJECT, "PROJ_UID", "PORTFOLIO_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PortfolioDataset()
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
	protected PortfolioDataset(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["MSP_WEB_PORTFOLIO_PROJECT"] != null)
			{
				base.Tables.Add(new MSP_WEB_PORTFOLIO_PROJECTDataTable(dataSet.Tables["MSP_WEB_PORTFOLIO_PROJECT"]));
			}
			if (dataSet.Tables["MSP_WEB_PORTFOLIO"] != null)
			{
				base.Tables.Add(new MSP_WEB_PORTFOLIODataTable(dataSet.Tables["MSP_WEB_PORTFOLIO"]));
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
		PortfolioDataset portfolioDataset = (PortfolioDataset)base.Clone();
		portfolioDataset.InitVars();
		portfolioDataset.SchemaSerializationMode = SchemaSerializationMode;
		return portfolioDataset;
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
			if (dataSet.Tables["MSP_WEB_PORTFOLIO_PROJECT"] != null)
			{
				base.Tables.Add(new MSP_WEB_PORTFOLIO_PROJECTDataTable(dataSet.Tables["MSP_WEB_PORTFOLIO_PROJECT"]));
			}
			if (dataSet.Tables["MSP_WEB_PORTFOLIO"] != null)
			{
				base.Tables.Add(new MSP_WEB_PORTFOLIODataTable(dataSet.Tables["MSP_WEB_PORTFOLIO"]));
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
		tableMSP_WEB_PORTFOLIO_PROJECT = (MSP_WEB_PORTFOLIO_PROJECTDataTable)base.Tables["MSP_WEB_PORTFOLIO_PROJECT"];
		if (initTable && tableMSP_WEB_PORTFOLIO_PROJECT != null)
		{
			tableMSP_WEB_PORTFOLIO_PROJECT.InitVars();
		}
		tableMSP_WEB_PORTFOLIO = (MSP_WEB_PORTFOLIODataTable)base.Tables["MSP_WEB_PORTFOLIO"];
		if (initTable && tableMSP_WEB_PORTFOLIO != null)
		{
			tableMSP_WEB_PORTFOLIO.InitVars();
		}
		relationMSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT = Relations["MSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "PortfolioDataset";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioDataset/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableMSP_WEB_PORTFOLIO_PROJECT = new MSP_WEB_PORTFOLIO_PROJECTDataTable();
		base.Tables.Add(tableMSP_WEB_PORTFOLIO_PROJECT);
		tableMSP_WEB_PORTFOLIO = new MSP_WEB_PORTFOLIODataTable();
		base.Tables.Add(tableMSP_WEB_PORTFOLIO);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("MSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT", new DataColumn[1] { tableMSP_WEB_PORTFOLIO.PORTFOLIO_UIDColumn }, new DataColumn[1] { tableMSP_WEB_PORTFOLIO_PROJECT.PORTFOLIO_UIDColumn });
		tableMSP_WEB_PORTFOLIO_PROJECT.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationMSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT = new DataRelation("MSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT", new DataColumn[1] { tableMSP_WEB_PORTFOLIO.PORTFOLIO_UIDColumn }, new DataColumn[1] { tableMSP_WEB_PORTFOLIO_PROJECT.PORTFOLIO_UIDColumn }, createConstraints: false);
		Relations.Add(relationMSP_WEB_PORTFOLIOMSP_WEB_PORTFOLIO_PROJECT);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeMSP_WEB_PORTFOLIO_PROJECT()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeMSP_WEB_PORTFOLIO()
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
		PortfolioDataset portfolioDataset = new PortfolioDataset();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = portfolioDataset.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = portfolioDataset.GetSchemaSerializable();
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
