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
[XmlRoot("DriverPrioritizationDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class DriverPrioritizationDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PrioritizationRowChangeEventHandler(object sender, PrioritizationRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PrioritizationEntriesRowChangeEventHandler(object sender, PrioritizationEntriesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DriverRelationsRowChangeEventHandler(object sender, DriverRelationsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class PrioritizationDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPRIORITIZATION_UID;

		private DataColumn columnPRIORITIZATION_NAME;

		private DataColumn columnPRIORITIZATION_DESCRIPTION;

		private DataColumn columnPRIORITIZATION_IS_MANUAL;

		private DataColumn columnPRIORITIZATION_IS_COMPLETE;

		private DataColumn columnDEPARTMENT_UID;

		private DataColumn columnDEPARTMENT_NAME;

		private DataColumn columnRELATIVE_IMPORTANCE_CF_UID;

		private DataColumn columnRELATIVE_IMPORTANCE_CF_NAME;

		private DataColumn columnCONSISTENCY_RATIO;

		private DataColumn columnPRIORITIZATION_IS_USED_IN_ANALYSIS;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnLAST_UPDATED_BY_RES_UID;

		private DataColumn columnLAST_UPDATED_BY_RES_NAME;

		private DataColumn columnCREATED_BY_RES_UID;

		private DataColumn columnCREATED_BY_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_UIDColumn => columnPRIORITIZATION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_NAMEColumn => columnPRIORITIZATION_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_DESCRIPTIONColumn => columnPRIORITIZATION_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_IS_MANUALColumn => columnPRIORITIZATION_IS_MANUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_IS_COMPLETEColumn => columnPRIORITIZATION_IS_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPARTMENT_UIDColumn => columnDEPARTMENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPARTMENT_NAMEColumn => columnDEPARTMENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RELATIVE_IMPORTANCE_CF_UIDColumn => columnRELATIVE_IMPORTANCE_CF_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RELATIVE_IMPORTANCE_CF_NAMEColumn => columnRELATIVE_IMPORTANCE_CF_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CONSISTENCY_RATIOColumn => columnCONSISTENCY_RATIO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_IS_USED_IN_ANALYSISColumn => columnPRIORITIZATION_IS_USED_IN_ANALYSIS;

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
		public PrioritizationRow this[int index] => (PrioritizationRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PrioritizationRowChangeEventHandler PrioritizationRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PrioritizationRowChangeEventHandler PrioritizationRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PrioritizationRowChangeEventHandler PrioritizationRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PrioritizationRowChangeEventHandler PrioritizationRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationDataTable()
		{
			base.TableName = "Prioritization";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PrioritizationDataTable(DataTable table)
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
		protected PrioritizationDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPrioritizationRow(PrioritizationRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationRow AddPrioritizationRow(Guid PRIORITIZATION_UID, string PRIORITIZATION_NAME, string PRIORITIZATION_DESCRIPTION, bool PRIORITIZATION_IS_MANUAL, bool PRIORITIZATION_IS_COMPLETE, Guid DEPARTMENT_UID, string DEPARTMENT_NAME, Guid RELATIVE_IMPORTANCE_CF_UID, string RELATIVE_IMPORTANCE_CF_NAME, double CONSISTENCY_RATIO, bool PRIORITIZATION_IS_USED_IN_ANALYSIS, DateTime CREATED_DATE, DateTime MOD_DATE, Guid LAST_UPDATED_BY_RES_UID, string LAST_UPDATED_BY_RES_NAME, Guid CREATED_BY_RES_UID, string CREATED_BY_RES_NAME)
		{
			PrioritizationRow prioritizationRow = (PrioritizationRow)NewRow();
			object[] itemArray = new object[17]
			{
				PRIORITIZATION_UID, PRIORITIZATION_NAME, PRIORITIZATION_DESCRIPTION, PRIORITIZATION_IS_MANUAL, PRIORITIZATION_IS_COMPLETE, DEPARTMENT_UID, DEPARTMENT_NAME, RELATIVE_IMPORTANCE_CF_UID, RELATIVE_IMPORTANCE_CF_NAME, CONSISTENCY_RATIO,
				PRIORITIZATION_IS_USED_IN_ANALYSIS, CREATED_DATE, MOD_DATE, LAST_UPDATED_BY_RES_UID, LAST_UPDATED_BY_RES_NAME, CREATED_BY_RES_UID, CREATED_BY_RES_NAME
			};
			prioritizationRow.ItemArray = itemArray;
			base.Rows.Add(prioritizationRow);
			return prioritizationRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationRow FindByPRIORITIZATION_UID(Guid PRIORITIZATION_UID)
		{
			return (PrioritizationRow)base.Rows.Find(new object[1] { PRIORITIZATION_UID });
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
			PrioritizationDataTable prioritizationDataTable = (PrioritizationDataTable)base.Clone();
			prioritizationDataTable.InitVars();
			return prioritizationDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PrioritizationDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPRIORITIZATION_UID = base.Columns["PRIORITIZATION_UID"];
			columnPRIORITIZATION_NAME = base.Columns["PRIORITIZATION_NAME"];
			columnPRIORITIZATION_DESCRIPTION = base.Columns["PRIORITIZATION_DESCRIPTION"];
			columnPRIORITIZATION_IS_MANUAL = base.Columns["PRIORITIZATION_IS_MANUAL"];
			columnPRIORITIZATION_IS_COMPLETE = base.Columns["PRIORITIZATION_IS_COMPLETE"];
			columnDEPARTMENT_UID = base.Columns["DEPARTMENT_UID"];
			columnDEPARTMENT_NAME = base.Columns["DEPARTMENT_NAME"];
			columnRELATIVE_IMPORTANCE_CF_UID = base.Columns["RELATIVE_IMPORTANCE_CF_UID"];
			columnRELATIVE_IMPORTANCE_CF_NAME = base.Columns["RELATIVE_IMPORTANCE_CF_NAME"];
			columnCONSISTENCY_RATIO = base.Columns["CONSISTENCY_RATIO"];
			columnPRIORITIZATION_IS_USED_IN_ANALYSIS = base.Columns["PRIORITIZATION_IS_USED_IN_ANALYSIS"];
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
			columnPRIORITIZATION_UID = new DataColumn("PRIORITIZATION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_UID);
			columnPRIORITIZATION_NAME = new DataColumn("PRIORITIZATION_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_NAME);
			columnPRIORITIZATION_DESCRIPTION = new DataColumn("PRIORITIZATION_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_DESCRIPTION);
			columnPRIORITIZATION_IS_MANUAL = new DataColumn("PRIORITIZATION_IS_MANUAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_IS_MANUAL);
			columnPRIORITIZATION_IS_COMPLETE = new DataColumn("PRIORITIZATION_IS_COMPLETE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_IS_COMPLETE);
			columnDEPARTMENT_UID = new DataColumn("DEPARTMENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDEPARTMENT_UID);
			columnDEPARTMENT_NAME = new DataColumn("DEPARTMENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDEPARTMENT_NAME);
			columnRELATIVE_IMPORTANCE_CF_UID = new DataColumn("RELATIVE_IMPORTANCE_CF_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRELATIVE_IMPORTANCE_CF_UID);
			columnRELATIVE_IMPORTANCE_CF_NAME = new DataColumn("RELATIVE_IMPORTANCE_CF_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRELATIVE_IMPORTANCE_CF_NAME);
			columnCONSISTENCY_RATIO = new DataColumn("CONSISTENCY_RATIO", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnCONSISTENCY_RATIO);
			columnPRIORITIZATION_IS_USED_IN_ANALYSIS = new DataColumn("PRIORITIZATION_IS_USED_IN_ANALYSIS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_IS_USED_IN_ANALYSIS);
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
			base.Constraints.Add(new UniqueConstraint("Prioritization_Key", new DataColumn[1] { columnPRIORITIZATION_UID }, isPrimaryKey: true));
			columnPRIORITIZATION_UID.AllowDBNull = false;
			columnPRIORITIZATION_UID.Unique = true;
			columnPRIORITIZATION_NAME.AllowDBNull = false;
			columnPRIORITIZATION_IS_MANUAL.AllowDBNull = false;
			columnPRIORITIZATION_IS_MANUAL.DefaultValue = false;
			columnPRIORITIZATION_IS_COMPLETE.ReadOnly = true;
			columnDEPARTMENT_NAME.ReadOnly = true;
			columnRELATIVE_IMPORTANCE_CF_UID.AllowDBNull = false;
			columnRELATIVE_IMPORTANCE_CF_NAME.ReadOnly = true;
			columnCONSISTENCY_RATIO.AllowDBNull = false;
			columnCONSISTENCY_RATIO.DefaultValue = 1.0;
			columnPRIORITIZATION_IS_USED_IN_ANALYSIS.ReadOnly = true;
			columnLAST_UPDATED_BY_RES_NAME.ReadOnly = true;
			columnCREATED_BY_RES_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationRow NewPrioritizationRow()
		{
			return (PrioritizationRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PrioritizationRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PrioritizationRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PrioritizationRowChanged != null)
			{
				this.PrioritizationRowChanged(this, new PrioritizationRowChangeEvent((PrioritizationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PrioritizationRowChanging != null)
			{
				this.PrioritizationRowChanging(this, new PrioritizationRowChangeEvent((PrioritizationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PrioritizationRowDeleted != null)
			{
				this.PrioritizationRowDeleted(this, new PrioritizationRowChangeEvent((PrioritizationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PrioritizationRowDeleting != null)
			{
				this.PrioritizationRowDeleting(this, new PrioritizationRowChangeEvent((PrioritizationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePrioritizationRow(PrioritizationRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DriverPrioritizationDataSet driverPrioritizationDataSet = new DriverPrioritizationDataSet();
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
			xmlSchemaAttribute.FixedValue = driverPrioritizationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PrioritizationDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = driverPrioritizationDataSet.GetSchemaSerializable();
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
	public class PrioritizationEntriesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPRIORITIZATION_UID;

		private DataColumn columnDRIVER_UID;

		private DataColumn columnDRIVER_NAME;

		private DataColumn columnDRIVER_PRIORITY;

		private DataColumn columnDRIVER_DESCRIPTION;

		private DataColumn columnDRIVER_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_UIDColumn => columnPRIORITIZATION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_UIDColumn => columnDRIVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_NAMEColumn => columnDRIVER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_PRIORITYColumn => columnDRIVER_PRIORITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_DESCRIPTIONColumn => columnDRIVER_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_IS_ACTIVEColumn => columnDRIVER_IS_ACTIVE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRow this[int index] => (PrioritizationEntriesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PrioritizationEntriesRowChangeEventHandler PrioritizationEntriesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PrioritizationEntriesRowChangeEventHandler PrioritizationEntriesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PrioritizationEntriesRowChangeEventHandler PrioritizationEntriesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PrioritizationEntriesRowChangeEventHandler PrioritizationEntriesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesDataTable()
		{
			base.TableName = "PrioritizationEntries";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PrioritizationEntriesDataTable(DataTable table)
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
		protected PrioritizationEntriesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPrioritizationEntriesRow(PrioritizationEntriesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRow AddPrioritizationEntriesRow(PrioritizationRow parentPrioritizationRowByFK_Prioritization_PrioritizationEntries, Guid DRIVER_UID, string DRIVER_NAME, double DRIVER_PRIORITY, string DRIVER_DESCRIPTION, bool DRIVER_IS_ACTIVE)
		{
			PrioritizationEntriesRow prioritizationEntriesRow = (PrioritizationEntriesRow)NewRow();
			object[] array = new object[6] { null, DRIVER_UID, DRIVER_NAME, DRIVER_PRIORITY, DRIVER_DESCRIPTION, DRIVER_IS_ACTIVE };
			if (parentPrioritizationRowByFK_Prioritization_PrioritizationEntries != null)
			{
				array[0] = parentPrioritizationRowByFK_Prioritization_PrioritizationEntries[0];
			}
			prioritizationEntriesRow.ItemArray = array;
			base.Rows.Add(prioritizationEntriesRow);
			return prioritizationEntriesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRow FindByPRIORITIZATION_UIDDRIVER_UID(Guid PRIORITIZATION_UID, Guid DRIVER_UID)
		{
			return (PrioritizationEntriesRow)base.Rows.Find(new object[2] { PRIORITIZATION_UID, DRIVER_UID });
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
			PrioritizationEntriesDataTable prioritizationEntriesDataTable = (PrioritizationEntriesDataTable)base.Clone();
			prioritizationEntriesDataTable.InitVars();
			return prioritizationEntriesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PrioritizationEntriesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPRIORITIZATION_UID = base.Columns["PRIORITIZATION_UID"];
			columnDRIVER_UID = base.Columns["DRIVER_UID"];
			columnDRIVER_NAME = base.Columns["DRIVER_NAME"];
			columnDRIVER_PRIORITY = base.Columns["DRIVER_PRIORITY"];
			columnDRIVER_DESCRIPTION = base.Columns["DRIVER_DESCRIPTION"];
			columnDRIVER_IS_ACTIVE = base.Columns["DRIVER_IS_ACTIVE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPRIORITIZATION_UID = new DataColumn("PRIORITIZATION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_UID);
			columnDRIVER_UID = new DataColumn("DRIVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_UID);
			columnDRIVER_NAME = new DataColumn("DRIVER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_NAME);
			columnDRIVER_PRIORITY = new DataColumn("DRIVER_PRIORITY", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_PRIORITY);
			columnDRIVER_DESCRIPTION = new DataColumn("DRIVER_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_DESCRIPTION);
			columnDRIVER_IS_ACTIVE = new DataColumn("DRIVER_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_IS_ACTIVE);
			base.Constraints.Add(new UniqueConstraint("PrioritizationEntries_Key", new DataColumn[2] { columnPRIORITIZATION_UID, columnDRIVER_UID }, isPrimaryKey: true));
			columnPRIORITIZATION_UID.AllowDBNull = false;
			columnDRIVER_UID.AllowDBNull = false;
			columnDRIVER_NAME.ReadOnly = true;
			columnDRIVER_DESCRIPTION.ReadOnly = true;
			columnDRIVER_IS_ACTIVE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRow NewPrioritizationEntriesRow()
		{
			return (PrioritizationEntriesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PrioritizationEntriesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PrioritizationEntriesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PrioritizationEntriesRowChanged != null)
			{
				this.PrioritizationEntriesRowChanged(this, new PrioritizationEntriesRowChangeEvent((PrioritizationEntriesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PrioritizationEntriesRowChanging != null)
			{
				this.PrioritizationEntriesRowChanging(this, new PrioritizationEntriesRowChangeEvent((PrioritizationEntriesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PrioritizationEntriesRowDeleted != null)
			{
				this.PrioritizationEntriesRowDeleted(this, new PrioritizationEntriesRowChangeEvent((PrioritizationEntriesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PrioritizationEntriesRowDeleting != null)
			{
				this.PrioritizationEntriesRowDeleting(this, new PrioritizationEntriesRowChangeEvent((PrioritizationEntriesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePrioritizationEntriesRow(PrioritizationEntriesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DriverPrioritizationDataSet driverPrioritizationDataSet = new DriverPrioritizationDataSet();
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
			xmlSchemaAttribute.FixedValue = driverPrioritizationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PrioritizationEntriesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = driverPrioritizationDataSet.GetSchemaSerializable();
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
	public class DriverRelationsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPRIORITIZATION_UID;

		private DataColumn columnDRIVER1_UID;

		private DataColumn columnDRIVER2_UID;

		private DataColumn columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_UIDColumn => columnPRIORITIZATION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER1_UIDColumn => columnDRIVER1_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER2_UIDColumn => columnDRIVER2_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsRow this[int index] => (DriverRelationsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverRelationsRowChangeEventHandler DriverRelationsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverRelationsRowChangeEventHandler DriverRelationsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverRelationsRowChangeEventHandler DriverRelationsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DriverRelationsRowChangeEventHandler DriverRelationsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsDataTable()
		{
			base.TableName = "DriverRelations";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DriverRelationsDataTable(DataTable table)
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
		protected DriverRelationsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDriverRelationsRow(DriverRelationsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsRow AddDriverRelationsRow(Guid PRIORITIZATION_UID, Guid DRIVER1_UID, Guid DRIVER2_UID, Guid LT_STRUCT_UID)
		{
			DriverRelationsRow driverRelationsRow = (DriverRelationsRow)NewRow();
			object[] itemArray = new object[4] { PRIORITIZATION_UID, DRIVER1_UID, DRIVER2_UID, LT_STRUCT_UID };
			driverRelationsRow.ItemArray = itemArray;
			base.Rows.Add(driverRelationsRow);
			return driverRelationsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsRow FindByPRIORITIZATION_UIDDRIVER1_UIDDRIVER2_UID(Guid PRIORITIZATION_UID, Guid DRIVER1_UID, Guid DRIVER2_UID)
		{
			return (DriverRelationsRow)base.Rows.Find(new object[3] { PRIORITIZATION_UID, DRIVER1_UID, DRIVER2_UID });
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
			DriverRelationsDataTable driverRelationsDataTable = (DriverRelationsDataTable)base.Clone();
			driverRelationsDataTable.InitVars();
			return driverRelationsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DriverRelationsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPRIORITIZATION_UID = base.Columns["PRIORITIZATION_UID"];
			columnDRIVER1_UID = base.Columns["DRIVER1_UID"];
			columnDRIVER2_UID = base.Columns["DRIVER2_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPRIORITIZATION_UID = new DataColumn("PRIORITIZATION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_UID);
			columnDRIVER1_UID = new DataColumn("DRIVER1_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDRIVER1_UID);
			columnDRIVER2_UID = new DataColumn("DRIVER2_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDRIVER2_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			base.Constraints.Add(new UniqueConstraint("DriverRelations_Key", new DataColumn[3] { columnPRIORITIZATION_UID, columnDRIVER1_UID, columnDRIVER2_UID }, isPrimaryKey: true));
			columnPRIORITIZATION_UID.AllowDBNull = false;
			columnDRIVER1_UID.AllowDBNull = false;
			columnDRIVER2_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsRow NewDriverRelationsRow()
		{
			return (DriverRelationsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DriverRelationsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DriverRelationsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DriverRelationsRowChanged != null)
			{
				this.DriverRelationsRowChanged(this, new DriverRelationsRowChangeEvent((DriverRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DriverRelationsRowChanging != null)
			{
				this.DriverRelationsRowChanging(this, new DriverRelationsRowChangeEvent((DriverRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DriverRelationsRowDeleted != null)
			{
				this.DriverRelationsRowDeleted(this, new DriverRelationsRowChangeEvent((DriverRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DriverRelationsRowDeleting != null)
			{
				this.DriverRelationsRowDeleting(this, new DriverRelationsRowChangeEvent((DriverRelationsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDriverRelationsRow(DriverRelationsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DriverPrioritizationDataSet driverPrioritizationDataSet = new DriverPrioritizationDataSet();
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
			xmlSchemaAttribute.FixedValue = driverPrioritizationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DriverRelationsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = driverPrioritizationDataSet.GetSchemaSerializable();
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

	public class PrioritizationRow : DataRow
	{
		private PrioritizationDataTable tablePrioritization;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIORITIZATION_UID
		{
			get
			{
				return (Guid)base[tablePrioritization.PRIORITIZATION_UIDColumn];
			}
			set
			{
				base[tablePrioritization.PRIORITIZATION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PRIORITIZATION_NAME
		{
			get
			{
				return (string)base[tablePrioritization.PRIORITIZATION_NAMEColumn];
			}
			set
			{
				base[tablePrioritization.PRIORITIZATION_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PRIORITIZATION_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tablePrioritization.PRIORITIZATION_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PRIORITIZATION_DESCRIPTION' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.PRIORITIZATION_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PRIORITIZATION_IS_MANUAL
		{
			get
			{
				return (bool)base[tablePrioritization.PRIORITIZATION_IS_MANUALColumn];
			}
			set
			{
				base[tablePrioritization.PRIORITIZATION_IS_MANUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PRIORITIZATION_IS_COMPLETE
		{
			get
			{
				try
				{
					return (bool)base[tablePrioritization.PRIORITIZATION_IS_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PRIORITIZATION_IS_COMPLETE' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.PRIORITIZATION_IS_COMPLETEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DEPARTMENT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tablePrioritization.DEPARTMENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DEPARTMENT_UID' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.DEPARTMENT_UIDColumn] = value;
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
					return (string)base[tablePrioritization.DEPARTMENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DEPARTMENT_NAME' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.DEPARTMENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RELATIVE_IMPORTANCE_CF_UID
		{
			get
			{
				return (Guid)base[tablePrioritization.RELATIVE_IMPORTANCE_CF_UIDColumn];
			}
			set
			{
				base[tablePrioritization.RELATIVE_IMPORTANCE_CF_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RELATIVE_IMPORTANCE_CF_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePrioritization.RELATIVE_IMPORTANCE_CF_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RELATIVE_IMPORTANCE_CF_NAME' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.RELATIVE_IMPORTANCE_CF_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double CONSISTENCY_RATIO
		{
			get
			{
				return (double)base[tablePrioritization.CONSISTENCY_RATIOColumn];
			}
			set
			{
				base[tablePrioritization.CONSISTENCY_RATIOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PRIORITIZATION_IS_USED_IN_ANALYSIS
		{
			get
			{
				try
				{
					return (bool)base[tablePrioritization.PRIORITIZATION_IS_USED_IN_ANALYSISColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PRIORITIZATION_IS_USED_IN_ANALYSIS' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.PRIORITIZATION_IS_USED_IN_ANALYSISColumn] = value;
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
					return (DateTime)base[tablePrioritization.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tablePrioritization.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.MOD_DATEColumn] = value;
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
					return (Guid)base[tablePrioritization.LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_UID' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.LAST_UPDATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tablePrioritization.LAST_UPDATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_NAME' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.LAST_UPDATED_BY_RES_NAMEColumn] = value;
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
					return (Guid)base[tablePrioritization.CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_UID' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.CREATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tablePrioritization.CREATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_NAME' in table 'Prioritization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritization.CREATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PrioritizationRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePrioritization = (PrioritizationDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPRIORITIZATION_DESCRIPTIONNull()
		{
			return IsNull(tablePrioritization.PRIORITIZATION_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPRIORITIZATION_DESCRIPTIONNull()
		{
			base[tablePrioritization.PRIORITIZATION_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPRIORITIZATION_IS_COMPLETENull()
		{
			return IsNull(tablePrioritization.PRIORITIZATION_IS_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPRIORITIZATION_IS_COMPLETENull()
		{
			base[tablePrioritization.PRIORITIZATION_IS_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDEPARTMENT_UIDNull()
		{
			return IsNull(tablePrioritization.DEPARTMENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDEPARTMENT_UIDNull()
		{
			base[tablePrioritization.DEPARTMENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDEPARTMENT_NAMENull()
		{
			return IsNull(tablePrioritization.DEPARTMENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDEPARTMENT_NAMENull()
		{
			base[tablePrioritization.DEPARTMENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRELATIVE_IMPORTANCE_CF_NAMENull()
		{
			return IsNull(tablePrioritization.RELATIVE_IMPORTANCE_CF_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRELATIVE_IMPORTANCE_CF_NAMENull()
		{
			base[tablePrioritization.RELATIVE_IMPORTANCE_CF_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPRIORITIZATION_IS_USED_IN_ANALYSISNull()
		{
			return IsNull(tablePrioritization.PRIORITIZATION_IS_USED_IN_ANALYSISColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPRIORITIZATION_IS_USED_IN_ANALYSISNull()
		{
			base[tablePrioritization.PRIORITIZATION_IS_USED_IN_ANALYSISColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tablePrioritization.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tablePrioritization.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tablePrioritization.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tablePrioritization.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tablePrioritization.LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_UIDNull()
		{
			base[tablePrioritization.LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_NAMENull()
		{
			return IsNull(tablePrioritization.LAST_UPDATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_NAMENull()
		{
			base[tablePrioritization.LAST_UPDATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_UIDNull()
		{
			return IsNull(tablePrioritization.CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_UIDNull()
		{
			base[tablePrioritization.CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_NAMENull()
		{
			return IsNull(tablePrioritization.CREATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_NAMENull()
		{
			base[tablePrioritization.CREATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRow[] GetPrioritizationEntriesRows()
		{
			if (base.Table.ChildRelations["FK_Prioritization_PrioritizationEntries"] == null)
			{
				return new PrioritizationEntriesRow[0];
			}
			return (PrioritizationEntriesRow[])GetChildRows(base.Table.ChildRelations["FK_Prioritization_PrioritizationEntries"]);
		}
	}

	public class PrioritizationEntriesRow : DataRow
	{
		private PrioritizationEntriesDataTable tablePrioritizationEntries;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIORITIZATION_UID
		{
			get
			{
				return (Guid)base[tablePrioritizationEntries.PRIORITIZATION_UIDColumn];
			}
			set
			{
				base[tablePrioritizationEntries.PRIORITIZATION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DRIVER_UID
		{
			get
			{
				return (Guid)base[tablePrioritizationEntries.DRIVER_UIDColumn];
			}
			set
			{
				base[tablePrioritizationEntries.DRIVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DRIVER_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePrioritizationEntries.DRIVER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_NAME' in table 'PrioritizationEntries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritizationEntries.DRIVER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double DRIVER_PRIORITY
		{
			get
			{
				try
				{
					return (double)base[tablePrioritizationEntries.DRIVER_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_PRIORITY' in table 'PrioritizationEntries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritizationEntries.DRIVER_PRIORITYColumn] = value;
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
					return (string)base[tablePrioritizationEntries.DRIVER_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_DESCRIPTION' in table 'PrioritizationEntries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritizationEntries.DRIVER_DESCRIPTIONColumn] = value;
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
					return (bool)base[tablePrioritizationEntries.DRIVER_IS_ACTIVEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_IS_ACTIVE' in table 'PrioritizationEntries' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePrioritizationEntries.DRIVER_IS_ACTIVEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationRow PrioritizationRow
		{
			get
			{
				return (PrioritizationRow)GetParentRow(base.Table.ParentRelations["FK_Prioritization_PrioritizationEntries"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Prioritization_PrioritizationEntries"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PrioritizationEntriesRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePrioritizationEntries = (PrioritizationEntriesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_NAMENull()
		{
			return IsNull(tablePrioritizationEntries.DRIVER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_NAMENull()
		{
			base[tablePrioritizationEntries.DRIVER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_PRIORITYNull()
		{
			return IsNull(tablePrioritizationEntries.DRIVER_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_PRIORITYNull()
		{
			base[tablePrioritizationEntries.DRIVER_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_DESCRIPTIONNull()
		{
			return IsNull(tablePrioritizationEntries.DRIVER_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_DESCRIPTIONNull()
		{
			base[tablePrioritizationEntries.DRIVER_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_IS_ACTIVENull()
		{
			return IsNull(tablePrioritizationEntries.DRIVER_IS_ACTIVEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_IS_ACTIVENull()
		{
			base[tablePrioritizationEntries.DRIVER_IS_ACTIVEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsRow[] GetDriverRelationsRowsByFK_PrioritizationEntries_DriverRelations1()
		{
			if (base.Table.ChildRelations["FK_PrioritizationEntries_DriverRelations1"] == null)
			{
				return new DriverRelationsRow[0];
			}
			return (DriverRelationsRow[])GetChildRows(base.Table.ChildRelations["FK_PrioritizationEntries_DriverRelations1"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsRow[] GetDriverRelationsRowsByFK_PrioritizationEntries_DriverRelations2()
		{
			if (base.Table.ChildRelations["FK_PrioritizationEntries_DriverRelations2"] == null)
			{
				return new DriverRelationsRow[0];
			}
			return (DriverRelationsRow[])GetChildRows(base.Table.ChildRelations["FK_PrioritizationEntries_DriverRelations2"]);
		}
	}

	public class DriverRelationsRow : DataRow
	{
		private DriverRelationsDataTable tableDriverRelations;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIORITIZATION_UID
		{
			get
			{
				return (Guid)base[tableDriverRelations.PRIORITIZATION_UIDColumn];
			}
			set
			{
				base[tableDriverRelations.PRIORITIZATION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DRIVER1_UID
		{
			get
			{
				return (Guid)base[tableDriverRelations.DRIVER1_UIDColumn];
			}
			set
			{
				base[tableDriverRelations.DRIVER1_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DRIVER2_UID
		{
			get
			{
				return (Guid)base[tableDriverRelations.DRIVER2_UIDColumn];
			}
			set
			{
				base[tableDriverRelations.DRIVER2_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableDriverRelations.LT_STRUCT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_STRUCT_UID' in table 'DriverRelations' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDriverRelations.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRow PrioritizationEntriesRowParentByFK_PrioritizationEntries_DriverRelations1
		{
			get
			{
				return (PrioritizationEntriesRow)GetParentRow(base.Table.ParentRelations["FK_PrioritizationEntries_DriverRelations1"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_PrioritizationEntries_DriverRelations1"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRow PrioritizationEntriesRowParentByFK_PrioritizationEntries_DriverRelations2
		{
			get
			{
				return (PrioritizationEntriesRow)GetParentRow(base.Table.ParentRelations["FK_PrioritizationEntries_DriverRelations2"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_PrioritizationEntries_DriverRelations2"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DriverRelationsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDriverRelations = (DriverRelationsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_STRUCT_UIDNull()
		{
			return IsNull(tableDriverRelations.LT_STRUCT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_STRUCT_UIDNull()
		{
			base[tableDriverRelations.LT_STRUCT_UIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PrioritizationRowChangeEvent : EventArgs
	{
		private PrioritizationRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationRowChangeEvent(PrioritizationRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PrioritizationEntriesRowChangeEvent : EventArgs
	{
		private PrioritizationEntriesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PrioritizationEntriesRowChangeEvent(PrioritizationEntriesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DriverRelationsRowChangeEvent : EventArgs
	{
		private DriverRelationsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DriverRelationsRowChangeEvent(DriverRelationsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private PrioritizationDataTable tablePrioritization;

	private PrioritizationEntriesDataTable tablePrioritizationEntries;

	private DriverRelationsDataTable tableDriverRelations;

	private DataRelation relationFK_Prioritization_PrioritizationEntries;

	private DataRelation relationFK_PrioritizationEntries_DriverRelations1;

	private DataRelation relationFK_PrioritizationEntries_DriverRelations2;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PrioritizationDataTable Prioritization => tablePrioritization;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PrioritizationEntriesDataTable PrioritizationEntries => tablePrioritizationEntries;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DriverRelationsDataTable DriverRelations => tableDriverRelations;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Prioritization, "CREATED_DATE", "CREATED_BY_RES_UID", "PRIORITIZATION_IS_COMPLETE", "PRIORITIZATION_IS_MANUAL", "PRIORITIZATION_DESCRIPTION", "DEPARTMENT_NAME", "RELATIVE_IMPORTANCE_CF_NAME", "LAST_UPDATED_BY_RES_NAME", "PRIORITIZATION_UID", "PRIORITIZATION_IS_USED_IN_ANALYSIS", "CONSISTENCY_RATIO", "LAST_UPDATED_BY_RES_UID", "MOD_DATE", "PRIORITIZATION_NAME", "RELATIVE_IMPORTANCE_CF_UID", "DEPARTMENT_UID", "CREATED_BY_RES_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(PrioritizationEntries, "DRIVER_UID", "DRIVER_DESCRIPTION", "DRIVER_PRIORITY", "DRIVER_NAME", "DRIVER_IS_ACTIVE", "PRIORITIZATION_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(DriverRelations, "DRIVER2_UID", "DRIVER1_UID", "PRIORITIZATION_UID", "LT_STRUCT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DriverPrioritizationDataSet()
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
	protected DriverPrioritizationDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Prioritization"] != null)
			{
				base.Tables.Add(new PrioritizationDataTable(dataSet.Tables["Prioritization"]));
			}
			if (dataSet.Tables["PrioritizationEntries"] != null)
			{
				base.Tables.Add(new PrioritizationEntriesDataTable(dataSet.Tables["PrioritizationEntries"]));
			}
			if (dataSet.Tables["DriverRelations"] != null)
			{
				base.Tables.Add(new DriverRelationsDataTable(dataSet.Tables["DriverRelations"]));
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
		DriverPrioritizationDataSet driverPrioritizationDataSet = (DriverPrioritizationDataSet)base.Clone();
		driverPrioritizationDataSet.InitVars();
		driverPrioritizationDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return driverPrioritizationDataSet;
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
			if (dataSet.Tables["Prioritization"] != null)
			{
				base.Tables.Add(new PrioritizationDataTable(dataSet.Tables["Prioritization"]));
			}
			if (dataSet.Tables["PrioritizationEntries"] != null)
			{
				base.Tables.Add(new PrioritizationEntriesDataTable(dataSet.Tables["PrioritizationEntries"]));
			}
			if (dataSet.Tables["DriverRelations"] != null)
			{
				base.Tables.Add(new DriverRelationsDataTable(dataSet.Tables["DriverRelations"]));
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
		tablePrioritization = (PrioritizationDataTable)base.Tables["Prioritization"];
		if (initTable && tablePrioritization != null)
		{
			tablePrioritization.InitVars();
		}
		tablePrioritizationEntries = (PrioritizationEntriesDataTable)base.Tables["PrioritizationEntries"];
		if (initTable && tablePrioritizationEntries != null)
		{
			tablePrioritizationEntries.InitVars();
		}
		tableDriverRelations = (DriverRelationsDataTable)base.Tables["DriverRelations"];
		if (initTable && tableDriverRelations != null)
		{
			tableDriverRelations.InitVars();
		}
		relationFK_Prioritization_PrioritizationEntries = Relations["FK_Prioritization_PrioritizationEntries"];
		relationFK_PrioritizationEntries_DriverRelations1 = Relations["FK_PrioritizationEntries_DriverRelations1"];
		relationFK_PrioritizationEntries_DriverRelations2 = Relations["FK_PrioritizationEntries_DriverRelations2"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "DriverPrioritizationDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/DriverPrioritizationDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablePrioritization = new PrioritizationDataTable();
		base.Tables.Add(tablePrioritization);
		tablePrioritizationEntries = new PrioritizationEntriesDataTable();
		base.Tables.Add(tablePrioritizationEntries);
		tableDriverRelations = new DriverRelationsDataTable();
		base.Tables.Add(tableDriverRelations);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_Prioritization_PrioritizationEntries", new DataColumn[1] { tablePrioritization.PRIORITIZATION_UIDColumn }, new DataColumn[1] { tablePrioritizationEntries.PRIORITIZATION_UIDColumn });
		tablePrioritizationEntries.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_PrioritizationEntries_DriverRelations1", new DataColumn[2] { tablePrioritizationEntries.PRIORITIZATION_UIDColumn, tablePrioritizationEntries.DRIVER_UIDColumn }, new DataColumn[2] { tableDriverRelations.PRIORITIZATION_UIDColumn, tableDriverRelations.DRIVER1_UIDColumn });
		tableDriverRelations.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_PrioritizationEntries_DriverRelations2", new DataColumn[2] { tablePrioritizationEntries.PRIORITIZATION_UIDColumn, tablePrioritizationEntries.DRIVER_UIDColumn }, new DataColumn[2] { tableDriverRelations.PRIORITIZATION_UIDColumn, tableDriverRelations.DRIVER2_UIDColumn });
		tableDriverRelations.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		relationFK_Prioritization_PrioritizationEntries = new DataRelation("FK_Prioritization_PrioritizationEntries", new DataColumn[1] { tablePrioritization.PRIORITIZATION_UIDColumn }, new DataColumn[1] { tablePrioritizationEntries.PRIORITIZATION_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Prioritization_PrioritizationEntries);
		relationFK_PrioritizationEntries_DriverRelations1 = new DataRelation("FK_PrioritizationEntries_DriverRelations1", new DataColumn[2] { tablePrioritizationEntries.PRIORITIZATION_UIDColumn, tablePrioritizationEntries.DRIVER_UIDColumn }, new DataColumn[2] { tableDriverRelations.PRIORITIZATION_UIDColumn, tableDriverRelations.DRIVER1_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_PrioritizationEntries_DriverRelations1);
		relationFK_PrioritizationEntries_DriverRelations2 = new DataRelation("FK_PrioritizationEntries_DriverRelations2", new DataColumn[2] { tablePrioritizationEntries.PRIORITIZATION_UIDColumn, tablePrioritizationEntries.DRIVER_UIDColumn }, new DataColumn[2] { tableDriverRelations.PRIORITIZATION_UIDColumn, tableDriverRelations.DRIVER2_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_PrioritizationEntries_DriverRelations2);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePrioritization()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePrioritizationEntries()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDriverRelations()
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
		DriverPrioritizationDataSet driverPrioritizationDataSet = new DriverPrioritizationDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = driverPrioritizationDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = driverPrioritizationDataSet.GetSchemaSerializable();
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
