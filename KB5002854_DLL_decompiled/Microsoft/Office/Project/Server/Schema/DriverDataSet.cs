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
[XmlRoot("DriverDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class DriverDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DriverRowChangeEventHandler(object sender, DriverRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DriverImpactStatementsRowChangeEventHandler(object sender, DriverImpactStatementsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DriverDepartmentsRowChangeEventHandler(object sender, DriverDepartmentsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class DriverDataTable : DataTable, IEnumerable
	{
		private DataColumn columnDRIVER_UID;

		private DataColumn columnDRIVER_NAME;

		private DataColumn columnDRIVER_DESCRIPTION;

		private DataColumn columnDRIVER_IS_ACTIVE;

		private DataColumn columnDRIVER_IS_USED_IN_PRIORITIZATION;

		private DataColumn columnDRIVER_IS_USED_IN_ANALYSIS;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnLAST_UPDATED_BY_RES_UID;

		private DataColumn columnLAST_UPDATED_BY_RES_NAME;

		private DataColumn columnCREATED_BY_RES_UID;

		private DataColumn columnCREATED_BY_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_UIDColumn => columnDRIVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_NAMEColumn => columnDRIVER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_DESCRIPTIONColumn => columnDRIVER_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_IS_ACTIVEColumn => columnDRIVER_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_IS_USED_IN_PRIORITIZATIONColumn => columnDRIVER_IS_USED_IN_PRIORITIZATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_IS_USED_IN_ANALYSISColumn => columnDRIVER_IS_USED_IN_ANALYSIS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_UPDATED_BY_RES_UIDColumn => columnLAST_UPDATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_UPDATED_BY_RES_NAMEColumn => columnLAST_UPDATED_BY_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_BY_RES_UIDColumn => columnCREATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_BY_RES_NAMEColumn => columnCREATED_BY_RES_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRow this[int index] => (DriverRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverRowChangeEventHandler DriverRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverRowChangeEventHandler DriverRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverRowChangeEventHandler DriverRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverRowChangeEventHandler DriverRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDataTable()
		{
			base.TableName = "Driver";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DriverDataTable(DataTable table)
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
		protected DriverDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDriverRow(DriverRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRow AddDriverRow(Guid DRIVER_UID, string DRIVER_NAME, string DRIVER_DESCRIPTION, bool DRIVER_IS_ACTIVE, bool DRIVER_IS_USED_IN_PRIORITIZATION, bool DRIVER_IS_USED_IN_ANALYSIS, DateTime CREATED_DATE, DateTime MOD_DATE, Guid LAST_UPDATED_BY_RES_UID, string LAST_UPDATED_BY_RES_NAME, Guid CREATED_BY_RES_UID, string CREATED_BY_RES_NAME)
		{
			DriverRow driverRow = (DriverRow)NewRow();
			object[] itemArray = new object[12]
			{
				DRIVER_UID, DRIVER_NAME, DRIVER_DESCRIPTION, DRIVER_IS_ACTIVE, DRIVER_IS_USED_IN_PRIORITIZATION, DRIVER_IS_USED_IN_ANALYSIS, CREATED_DATE, MOD_DATE, LAST_UPDATED_BY_RES_UID, LAST_UPDATED_BY_RES_NAME,
				CREATED_BY_RES_UID, CREATED_BY_RES_NAME
			};
			driverRow.ItemArray = itemArray;
			base.Rows.Add(driverRow);
			return driverRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRow FindByDRIVER_UID(Guid DRIVER_UID)
		{
			return (DriverRow)base.Rows.Find(new object[1] { DRIVER_UID });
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
			DriverDataTable driverDataTable = (DriverDataTable)base.Clone();
			driverDataTable.InitVars();
			return driverDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DriverDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnDRIVER_UID = base.Columns["DRIVER_UID"];
			columnDRIVER_NAME = base.Columns["DRIVER_NAME"];
			columnDRIVER_DESCRIPTION = base.Columns["DRIVER_DESCRIPTION"];
			columnDRIVER_IS_ACTIVE = base.Columns["DRIVER_IS_ACTIVE"];
			columnDRIVER_IS_USED_IN_PRIORITIZATION = base.Columns["DRIVER_IS_USED_IN_PRIORITIZATION"];
			columnDRIVER_IS_USED_IN_ANALYSIS = base.Columns["DRIVER_IS_USED_IN_ANALYSIS"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnLAST_UPDATED_BY_RES_UID = base.Columns["LAST_UPDATED_BY_RES_UID"];
			columnLAST_UPDATED_BY_RES_NAME = base.Columns["LAST_UPDATED_BY_RES_NAME"];
			columnCREATED_BY_RES_UID = base.Columns["CREATED_BY_RES_UID"];
			columnCREATED_BY_RES_NAME = base.Columns["CREATED_BY_RES_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnDRIVER_UID = new DataColumn("DRIVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_UID);
			columnDRIVER_NAME = new DataColumn("DRIVER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_NAME);
			columnDRIVER_DESCRIPTION = new DataColumn("DRIVER_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_DESCRIPTION);
			columnDRIVER_IS_ACTIVE = new DataColumn("DRIVER_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_IS_ACTIVE);
			columnDRIVER_IS_USED_IN_PRIORITIZATION = new DataColumn("DRIVER_IS_USED_IN_PRIORITIZATION", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_IS_USED_IN_PRIORITIZATION);
			columnDRIVER_IS_USED_IN_ANALYSIS = new DataColumn("DRIVER_IS_USED_IN_ANALYSIS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_IS_USED_IN_ANALYSIS);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnLAST_UPDATED_BY_RES_UID = new DataColumn("LAST_UPDATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLAST_UPDATED_BY_RES_UID);
			columnLAST_UPDATED_BY_RES_NAME = new DataColumn("LAST_UPDATED_BY_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLAST_UPDATED_BY_RES_NAME);
			columnCREATED_BY_RES_UID = new DataColumn("CREATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCREATED_BY_RES_UID);
			columnCREATED_BY_RES_NAME = new DataColumn("CREATED_BY_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCREATED_BY_RES_NAME);
			base.Constraints.Add(new UniqueConstraint("Driver_Key", new DataColumn[1] { columnDRIVER_UID }, isPrimaryKey: true));
			columnDRIVER_UID.AllowDBNull = false;
			columnDRIVER_UID.Unique = true;
			columnDRIVER_NAME.AllowDBNull = false;
			columnDRIVER_IS_USED_IN_PRIORITIZATION.ReadOnly = true;
			columnDRIVER_IS_USED_IN_ANALYSIS.ReadOnly = true;
			columnLAST_UPDATED_BY_RES_NAME.ReadOnly = true;
			columnCREATED_BY_RES_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRow NewDriverRow()
		{
			return (DriverRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DriverRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DriverRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DriverRowChanged != null)
			{
				this.DriverRowChanged(this, new DriverRowChangeEvent((DriverRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DriverRowChanging != null)
			{
				this.DriverRowChanging(this, new DriverRowChangeEvent((DriverRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DriverRowDeleted != null)
			{
				this.DriverRowDeleted(this, new DriverRowChangeEvent((DriverRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DriverRowDeleting != null)
			{
				this.DriverRowDeleting(this, new DriverRowChangeEvent((DriverRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDriverRow(DriverRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DriverDataSet driverDataSet = new DriverDataSet();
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
			xmlSchemaAttribute.FixedValue = driverDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DriverDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = driverDataSet.GetSchemaSerializable();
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
	public class DriverImpactStatementsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnDRIVER_UID;

		private DataColumn columnPROJECT_IMPACT_CF_UID;

		private DataColumn columnPROJECT_IMPACT_CF_NAME;

		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnDESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_UIDColumn => columnDRIVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_IMPACT_CF_UIDColumn => columnPROJECT_IMPACT_CF_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_IMPACT_CF_NAMEColumn => columnPROJECT_IMPACT_CF_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DESCRIPTIONColumn => columnDESCRIPTION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverImpactStatementsRow this[int index] => (DriverImpactStatementsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverImpactStatementsRowChangeEventHandler DriverImpactStatementsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverImpactStatementsRowChangeEventHandler DriverImpactStatementsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverImpactStatementsRowChangeEventHandler DriverImpactStatementsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverImpactStatementsRowChangeEventHandler DriverImpactStatementsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverImpactStatementsDataTable()
		{
			base.TableName = "DriverImpactStatements";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DriverImpactStatementsDataTable(DataTable table)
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
		protected DriverImpactStatementsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDriverImpactStatementsRow(DriverImpactStatementsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverImpactStatementsRow AddDriverImpactStatementsRow(DriverRow parentDriverRowByFK_Driver_DriverImpactStatements, Guid PROJECT_IMPACT_CF_UID, string PROJECT_IMPACT_CF_NAME, Guid LT_STRUCT_UID, string DESCRIPTION)
		{
			DriverImpactStatementsRow driverImpactStatementsRow = (DriverImpactStatementsRow)NewRow();
			object[] array = new object[5] { null, PROJECT_IMPACT_CF_UID, PROJECT_IMPACT_CF_NAME, LT_STRUCT_UID, DESCRIPTION };
			if (parentDriverRowByFK_Driver_DriverImpactStatements != null)
			{
				array[0] = parentDriverRowByFK_Driver_DriverImpactStatements[0];
			}
			driverImpactStatementsRow.ItemArray = array;
			base.Rows.Add(driverImpactStatementsRow);
			return driverImpactStatementsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverImpactStatementsRow FindByDRIVER_UIDPROJECT_IMPACT_CF_UIDLT_STRUCT_UID(Guid DRIVER_UID, Guid PROJECT_IMPACT_CF_UID, Guid LT_STRUCT_UID)
		{
			return (DriverImpactStatementsRow)base.Rows.Find(new object[3] { DRIVER_UID, PROJECT_IMPACT_CF_UID, LT_STRUCT_UID });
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
			DriverImpactStatementsDataTable driverImpactStatementsDataTable = (DriverImpactStatementsDataTable)base.Clone();
			driverImpactStatementsDataTable.InitVars();
			return driverImpactStatementsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DriverImpactStatementsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnDRIVER_UID = base.Columns["DRIVER_UID"];
			columnPROJECT_IMPACT_CF_UID = base.Columns["PROJECT_IMPACT_CF_UID"];
			columnPROJECT_IMPACT_CF_NAME = base.Columns["PROJECT_IMPACT_CF_NAME"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnDESCRIPTION = base.Columns["DESCRIPTION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnDRIVER_UID = new DataColumn("DRIVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_UID);
			columnPROJECT_IMPACT_CF_UID = new DataColumn("PROJECT_IMPACT_CF_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_IMPACT_CF_UID);
			columnPROJECT_IMPACT_CF_NAME = new DataColumn("PROJECT_IMPACT_CF_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_IMPACT_CF_NAME);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnDESCRIPTION = new DataColumn("DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDESCRIPTION);
			base.Constraints.Add(new UniqueConstraint("DriverImpactStatements_Key", new DataColumn[3] { columnDRIVER_UID, columnPROJECT_IMPACT_CF_UID, columnLT_STRUCT_UID }, isPrimaryKey: true));
			columnDRIVER_UID.AllowDBNull = false;
			columnPROJECT_IMPACT_CF_UID.AllowDBNull = false;
			columnPROJECT_IMPACT_CF_NAME.ReadOnly = true;
			columnLT_STRUCT_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverImpactStatementsRow NewDriverImpactStatementsRow()
		{
			return (DriverImpactStatementsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DriverImpactStatementsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DriverImpactStatementsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DriverImpactStatementsRowChanged != null)
			{
				this.DriverImpactStatementsRowChanged(this, new DriverImpactStatementsRowChangeEvent((DriverImpactStatementsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DriverImpactStatementsRowChanging != null)
			{
				this.DriverImpactStatementsRowChanging(this, new DriverImpactStatementsRowChangeEvent((DriverImpactStatementsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DriverImpactStatementsRowDeleted != null)
			{
				this.DriverImpactStatementsRowDeleted(this, new DriverImpactStatementsRowChangeEvent((DriverImpactStatementsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DriverImpactStatementsRowDeleting != null)
			{
				this.DriverImpactStatementsRowDeleting(this, new DriverImpactStatementsRowChangeEvent((DriverImpactStatementsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDriverImpactStatementsRow(DriverImpactStatementsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DriverDataSet driverDataSet = new DriverDataSet();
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
			xmlSchemaAttribute.FixedValue = driverDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DriverImpactStatementsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = driverDataSet.GetSchemaSerializable();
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
	public class DriverDepartmentsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnDRIVER_UID;

		private DataColumn columnDEPARTMENT_UID;

		private DataColumn columnDEPARTMENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_UIDColumn => columnDRIVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPARTMENT_UIDColumn => columnDEPARTMENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPARTMENT_NAMEColumn => columnDEPARTMENT_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDepartmentsRow this[int index] => (DriverDepartmentsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverDepartmentsRowChangeEventHandler DriverDepartmentsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverDepartmentsRowChangeEventHandler DriverDepartmentsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverDepartmentsRowChangeEventHandler DriverDepartmentsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverDepartmentsRowChangeEventHandler DriverDepartmentsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDepartmentsDataTable()
		{
			base.TableName = "DriverDepartments";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DriverDepartmentsDataTable(DataTable table)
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
		protected DriverDepartmentsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDriverDepartmentsRow(DriverDepartmentsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDepartmentsRow AddDriverDepartmentsRow(DriverRow parentDriverRowByFK_Driver_DriverDepartments, Guid DEPARTMENT_UID, string DEPARTMENT_NAME)
		{
			DriverDepartmentsRow driverDepartmentsRow = (DriverDepartmentsRow)NewRow();
			object[] array = new object[3] { null, DEPARTMENT_UID, DEPARTMENT_NAME };
			if (parentDriverRowByFK_Driver_DriverDepartments != null)
			{
				array[0] = parentDriverRowByFK_Driver_DriverDepartments[0];
			}
			driverDepartmentsRow.ItemArray = array;
			base.Rows.Add(driverDepartmentsRow);
			return driverDepartmentsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDepartmentsRow FindByDRIVER_UIDDEPARTMENT_UID(Guid DRIVER_UID, Guid DEPARTMENT_UID)
		{
			return (DriverDepartmentsRow)base.Rows.Find(new object[2] { DRIVER_UID, DEPARTMENT_UID });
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
			DriverDepartmentsDataTable driverDepartmentsDataTable = (DriverDepartmentsDataTable)base.Clone();
			driverDepartmentsDataTable.InitVars();
			return driverDepartmentsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DriverDepartmentsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnDRIVER_UID = base.Columns["DRIVER_UID"];
			columnDEPARTMENT_UID = base.Columns["DEPARTMENT_UID"];
			columnDEPARTMENT_NAME = base.Columns["DEPARTMENT_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnDRIVER_UID = new DataColumn("DRIVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_UID);
			columnDEPARTMENT_UID = new DataColumn("DEPARTMENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDEPARTMENT_UID);
			columnDEPARTMENT_NAME = new DataColumn("DEPARTMENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDEPARTMENT_NAME);
			base.Constraints.Add(new UniqueConstraint("DriverDepartments_Key", new DataColumn[2] { columnDRIVER_UID, columnDEPARTMENT_UID }, isPrimaryKey: true));
			columnDRIVER_UID.AllowDBNull = false;
			columnDEPARTMENT_UID.AllowDBNull = false;
			columnDEPARTMENT_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDepartmentsRow NewDriverDepartmentsRow()
		{
			return (DriverDepartmentsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DriverDepartmentsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DriverDepartmentsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DriverDepartmentsRowChanged != null)
			{
				this.DriverDepartmentsRowChanged(this, new DriverDepartmentsRowChangeEvent((DriverDepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DriverDepartmentsRowChanging != null)
			{
				this.DriverDepartmentsRowChanging(this, new DriverDepartmentsRowChangeEvent((DriverDepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DriverDepartmentsRowDeleted != null)
			{
				this.DriverDepartmentsRowDeleted(this, new DriverDepartmentsRowChangeEvent((DriverDepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DriverDepartmentsRowDeleting != null)
			{
				this.DriverDepartmentsRowDeleting(this, new DriverDepartmentsRowChangeEvent((DriverDepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDriverDepartmentsRow(DriverDepartmentsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DriverDataSet driverDataSet = new DriverDataSet();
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
			xmlSchemaAttribute.FixedValue = driverDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DriverDepartmentsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = driverDataSet.GetSchemaSerializable();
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

	public class DriverRow : DataRow
	{
		private DriverDataTable tableDriver;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DRIVER_UID
		{
			get
			{
				return (Guid)base[tableDriver.DRIVER_UIDColumn];
			}
			set
			{
				base[tableDriver.DRIVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DRIVER_NAME
		{
			get
			{
				return (string)base[tableDriver.DRIVER_NAMEColumn];
			}
			set
			{
				base[tableDriver.DRIVER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DRIVER_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableDriver.DRIVER_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_DESCRIPTION' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.DRIVER_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool DRIVER_IS_ACTIVE
		{
			get
			{
				try
				{
					return (bool)base[tableDriver.DRIVER_IS_ACTIVEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_IS_ACTIVE' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.DRIVER_IS_ACTIVEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool DRIVER_IS_USED_IN_PRIORITIZATION
		{
			get
			{
				try
				{
					return (bool)base[tableDriver.DRIVER_IS_USED_IN_PRIORITIZATIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_IS_USED_IN_PRIORITIZATION' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.DRIVER_IS_USED_IN_PRIORITIZATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool DRIVER_IS_USED_IN_ANALYSIS
		{
			get
			{
				try
				{
					return (bool)base[tableDriver.DRIVER_IS_USED_IN_ANALYSISColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_IS_USED_IN_ANALYSIS' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.DRIVER_IS_USED_IN_ANALYSISColumn] = value;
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
					return (DateTime)base[tableDriver.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableDriver.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LAST_UPDATED_BY_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableDriver.LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_UID' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.LAST_UPDATED_BY_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LAST_UPDATED_BY_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableDriver.LAST_UPDATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_NAME' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.LAST_UPDATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CREATED_BY_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableDriver.CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_UID' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.CREATED_BY_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CREATED_BY_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableDriver.CREATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_NAME' in table 'Driver' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriver.CREATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DriverRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDriver = (DriverDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_DESCRIPTIONNull()
		{
			return IsNull(tableDriver.DRIVER_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_DESCRIPTIONNull()
		{
			base[tableDriver.DRIVER_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_IS_ACTIVENull()
		{
			return IsNull(tableDriver.DRIVER_IS_ACTIVEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_IS_ACTIVENull()
		{
			base[tableDriver.DRIVER_IS_ACTIVEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_IS_USED_IN_PRIORITIZATIONNull()
		{
			return IsNull(tableDriver.DRIVER_IS_USED_IN_PRIORITIZATIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_IS_USED_IN_PRIORITIZATIONNull()
		{
			base[tableDriver.DRIVER_IS_USED_IN_PRIORITIZATIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_IS_USED_IN_ANALYSISNull()
		{
			return IsNull(tableDriver.DRIVER_IS_USED_IN_ANALYSISColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_IS_USED_IN_ANALYSISNull()
		{
			base[tableDriver.DRIVER_IS_USED_IN_ANALYSISColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableDriver.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableDriver.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableDriver.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableDriver.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tableDriver.LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_UIDNull()
		{
			base[tableDriver.LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_NAMENull()
		{
			return IsNull(tableDriver.LAST_UPDATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_NAMENull()
		{
			base[tableDriver.LAST_UPDATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_UIDNull()
		{
			return IsNull(tableDriver.CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_UIDNull()
		{
			base[tableDriver.CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_NAMENull()
		{
			return IsNull(tableDriver.CREATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_NAMENull()
		{
			base[tableDriver.CREATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverImpactStatementsRow[] GetDriverImpactStatementsRows()
		{
			if (base.Table.ChildRelations["FK_Driver_DriverImpactStatements"] == null)
			{
				return new DriverImpactStatementsRow[0];
			}
			return (DriverImpactStatementsRow[])GetChildRows(base.Table.ChildRelations["FK_Driver_DriverImpactStatements"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDepartmentsRow[] GetDriverDepartmentsRows()
		{
			if (base.Table.ChildRelations["FK_Driver_DriverDepartments"] == null)
			{
				return new DriverDepartmentsRow[0];
			}
			return (DriverDepartmentsRow[])GetChildRows(base.Table.ChildRelations["FK_Driver_DriverDepartments"]);
		}
	}

	public class DriverImpactStatementsRow : DataRow
	{
		private DriverImpactStatementsDataTable tableDriverImpactStatements;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DRIVER_UID
		{
			get
			{
				return (Guid)base[tableDriverImpactStatements.DRIVER_UIDColumn];
			}
			set
			{
				base[tableDriverImpactStatements.DRIVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJECT_IMPACT_CF_UID
		{
			get
			{
				return (Guid)base[tableDriverImpactStatements.PROJECT_IMPACT_CF_UIDColumn];
			}
			set
			{
				base[tableDriverImpactStatements.PROJECT_IMPACT_CF_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_IMPACT_CF_NAME
		{
			get
			{
				try
				{
					return (string)base[tableDriverImpactStatements.PROJECT_IMPACT_CF_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_IMPACT_CF_NAME' in table 'DriverImpactStatements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriverImpactStatements.PROJECT_IMPACT_CF_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableDriverImpactStatements.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableDriverImpactStatements.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableDriverImpactStatements.DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DESCRIPTION' in table 'DriverImpactStatements' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriverImpactStatements.DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRow DriverRow
		{
			get
			{
				return (DriverRow)GetParentRow(base.Table.ParentRelations["FK_Driver_DriverImpactStatements"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Driver_DriverImpactStatements"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DriverImpactStatementsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDriverImpactStatements = (DriverImpactStatementsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_IMPACT_CF_NAMENull()
		{
			return IsNull(tableDriverImpactStatements.PROJECT_IMPACT_CF_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_IMPACT_CF_NAMENull()
		{
			base[tableDriverImpactStatements.PROJECT_IMPACT_CF_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDESCRIPTIONNull()
		{
			return IsNull(tableDriverImpactStatements.DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDESCRIPTIONNull()
		{
			base[tableDriverImpactStatements.DESCRIPTIONColumn] = Convert.DBNull;
		}
	}

	public class DriverDepartmentsRow : DataRow
	{
		private DriverDepartmentsDataTable tableDriverDepartments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DRIVER_UID
		{
			get
			{
				return (Guid)base[tableDriverDepartments.DRIVER_UIDColumn];
			}
			set
			{
				base[tableDriverDepartments.DRIVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DEPARTMENT_UID
		{
			get
			{
				return (Guid)base[tableDriverDepartments.DEPARTMENT_UIDColumn];
			}
			set
			{
				base[tableDriverDepartments.DEPARTMENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DEPARTMENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableDriverDepartments.DEPARTMENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DEPARTMENT_NAME' in table 'DriverDepartments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriverDepartments.DEPARTMENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRow DriverRow
		{
			get
			{
				return (DriverRow)GetParentRow(base.Table.ParentRelations["FK_Driver_DriverDepartments"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Driver_DriverDepartments"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DriverDepartmentsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDriverDepartments = (DriverDepartmentsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDEPARTMENT_NAMENull()
		{
			return IsNull(tableDriverDepartments.DEPARTMENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDEPARTMENT_NAMENull()
		{
			base[tableDriverDepartments.DEPARTMENT_NAMEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DriverRowChangeEvent : EventArgs
	{
		private DriverRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRowChangeEvent(DriverRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DriverImpactStatementsRowChangeEvent : EventArgs
	{
		private DriverImpactStatementsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverImpactStatementsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverImpactStatementsRowChangeEvent(DriverImpactStatementsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DriverDepartmentsRowChangeEvent : EventArgs
	{
		private DriverDepartmentsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDepartmentsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverDepartmentsRowChangeEvent(DriverDepartmentsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private DriverDataTable tableDriver;

	private DriverImpactStatementsDataTable tableDriverImpactStatements;

	private DriverDepartmentsDataTable tableDriverDepartments;

	private DataRelation relationFK_Driver_DriverImpactStatements;

	private DataRelation relationFK_Driver_DriverDepartments;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DriverDataTable Driver => tableDriver;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DriverImpactStatementsDataTable DriverImpactStatements => tableDriverImpactStatements;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DriverDepartmentsDataTable DriverDepartments => tableDriverDepartments;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(DriverImpactStatements, "DRIVER_UID", "PROJECT_IMPACT_CF_NAME", "PROJECT_IMPACT_CF_UID", "DESCRIPTION", "LT_STRUCT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(DriverDepartments, "DRIVER_UID", "DEPARTMENT_NAME", "DEPARTMENT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Driver, "DRIVER_IS_USED_IN_PRIORITIZATION", "DRIVER_DESCRIPTION", "LAST_UPDATED_BY_RES_NAME", "CREATED_DATE", "DRIVER_IS_USED_IN_ANALYSIS", "DRIVER_NAME", "CREATED_BY_RES_UID", "LAST_UPDATED_BY_RES_UID", "DRIVER_UID", "MOD_DATE", "DRIVER_IS_ACTIVE", "CREATED_BY_RES_NAME");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DriverDataSet()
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
	protected DriverDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Driver"] != null)
			{
				base.Tables.Add(new DriverDataTable(dataSet.Tables["Driver"]));
			}
			if (dataSet.Tables["DriverImpactStatements"] != null)
			{
				base.Tables.Add(new DriverImpactStatementsDataTable(dataSet.Tables["DriverImpactStatements"]));
			}
			if (dataSet.Tables["DriverDepartments"] != null)
			{
				base.Tables.Add(new DriverDepartmentsDataTable(dataSet.Tables["DriverDepartments"]));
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
		DriverDataSet driverDataSet = (DriverDataSet)base.Clone();
		driverDataSet.InitVars();
		driverDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return driverDataSet;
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
			if (dataSet.Tables["Driver"] != null)
			{
				base.Tables.Add(new DriverDataTable(dataSet.Tables["Driver"]));
			}
			if (dataSet.Tables["DriverImpactStatements"] != null)
			{
				base.Tables.Add(new DriverImpactStatementsDataTable(dataSet.Tables["DriverImpactStatements"]));
			}
			if (dataSet.Tables["DriverDepartments"] != null)
			{
				base.Tables.Add(new DriverDepartmentsDataTable(dataSet.Tables["DriverDepartments"]));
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
		tableDriver = (DriverDataTable)base.Tables["Driver"];
		if (initTable && tableDriver != null)
		{
			tableDriver.InitVars();
		}
		tableDriverImpactStatements = (DriverImpactStatementsDataTable)base.Tables["DriverImpactStatements"];
		if (initTable && tableDriverImpactStatements != null)
		{
			tableDriverImpactStatements.InitVars();
		}
		tableDriverDepartments = (DriverDepartmentsDataTable)base.Tables["DriverDepartments"];
		if (initTable && tableDriverDepartments != null)
		{
			tableDriverDepartments.InitVars();
		}
		relationFK_Driver_DriverImpactStatements = Relations["FK_Driver_DriverImpactStatements"];
		relationFK_Driver_DriverDepartments = Relations["FK_Driver_DriverDepartments"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "DriverDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/DriverDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableDriver = new DriverDataTable();
		base.Tables.Add(tableDriver);
		tableDriverImpactStatements = new DriverImpactStatementsDataTable();
		base.Tables.Add(tableDriverImpactStatements);
		tableDriverDepartments = new DriverDepartmentsDataTable();
		base.Tables.Add(tableDriverDepartments);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_Driver_DriverImpactStatements", new DataColumn[1] { tableDriver.DRIVER_UIDColumn }, new DataColumn[1] { tableDriverImpactStatements.DRIVER_UIDColumn });
		tableDriverImpactStatements.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Driver_DriverDepartments", new DataColumn[1] { tableDriver.DRIVER_UIDColumn }, new DataColumn[1] { tableDriverDepartments.DRIVER_UIDColumn });
		tableDriverDepartments.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		relationFK_Driver_DriverImpactStatements = new DataRelation("FK_Driver_DriverImpactStatements", new DataColumn[1] { tableDriver.DRIVER_UIDColumn }, new DataColumn[1] { tableDriverImpactStatements.DRIVER_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Driver_DriverImpactStatements);
		relationFK_Driver_DriverDepartments = new DataRelation("FK_Driver_DriverDepartments", new DataColumn[1] { tableDriver.DRIVER_UIDColumn }, new DataColumn[1] { tableDriverDepartments.DRIVER_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Driver_DriverDepartments);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDriver()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDriverImpactStatements()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDriverDepartments()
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
		DriverDataSet driverDataSet = new DriverDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = driverDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = driverDataSet.GetSchemaSerializable();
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
