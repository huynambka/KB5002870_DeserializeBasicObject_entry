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
[XmlRoot("OptimizerSolutionDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class OptimizerSolutionDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionRowChangeEventHandler(object sender, SolutionRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionConstraintsRowChangeEventHandler(object sender, SolutionConstraintsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionConstraintValuesRowChangeEventHandler(object sender, SolutionConstraintValuesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionProjectsRowChangeEventHandler(object sender, SolutionProjectsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionStrategicAlignmentRowChangeEventHandler(object sender, SolutionStrategicAlignmentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionEfficientFrontierRowChangeEventHandler(object sender, SolutionEfficientFrontierRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SolutionDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnSOLUTION_UID;

		private DataColumn columnSOLUTION_NAME;

		private DataColumn columnSOLUTION_DESCRIPTION;

		private DataColumn columnHARD_CONSTRAINT_CF_UID;

		private DataColumn columnHARD_CONSTRAINT_CF_NAME;

		private DataColumn columnFRONTIER_UID;

		private DataColumn columnOPT_USE_DEPENDENCIES;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnLAST_UPDATED_BY_RES_UID;

		private DataColumn columnLAST_UPDATED_BY_RES_NAME;

		private DataColumn columnCREATED_BY_RES_UID;

		private DataColumn columnCREATED_BY_RES_NAME;

		private DataColumn columnANALYSIS_NAME;

		private DataColumn columnTOTAL_HARD_CONSTRAINT_VALUE;

		private DataColumn columnTOTAL_PRIORITY_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_UIDColumn => columnSOLUTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_NAMEColumn => columnSOLUTION_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_DESCRIPTIONColumn => columnSOLUTION_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn HARD_CONSTRAINT_CF_UIDColumn => columnHARD_CONSTRAINT_CF_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn HARD_CONSTRAINT_CF_NAMEColumn => columnHARD_CONSTRAINT_CF_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FRONTIER_UIDColumn => columnFRONTIER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OPT_USE_DEPENDENCIESColumn => columnOPT_USE_DEPENDENCIES;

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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_NAMEColumn => columnANALYSIS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOTAL_HARD_CONSTRAINT_VALUEColumn => columnTOTAL_HARD_CONSTRAINT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOTAL_PRIORITY_VALUEColumn => columnTOTAL_PRIORITY_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRow this[int index] => (SolutionRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionRowChangeEventHandler SolutionRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionRowChangeEventHandler SolutionRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionRowChangeEventHandler SolutionRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionRowChangeEventHandler SolutionRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionDataTable()
		{
			base.TableName = "Solution";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionDataTable(DataTable table)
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
		protected SolutionDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionRow(SolutionRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRow AddSolutionRow(Guid ANALYSIS_UID, Guid SOLUTION_UID, string SOLUTION_NAME, string SOLUTION_DESCRIPTION, Guid HARD_CONSTRAINT_CF_UID, string HARD_CONSTRAINT_CF_NAME, Guid FRONTIER_UID, bool OPT_USE_DEPENDENCIES, DateTime CREATED_DATE, DateTime MOD_DATE, Guid LAST_UPDATED_BY_RES_UID, string LAST_UPDATED_BY_RES_NAME, Guid CREATED_BY_RES_UID, string CREATED_BY_RES_NAME, string ANALYSIS_NAME, decimal TOTAL_HARD_CONSTRAINT_VALUE, decimal TOTAL_PRIORITY_VALUE)
		{
			SolutionRow solutionRow = (SolutionRow)NewRow();
			object[] itemArray = new object[17]
			{
				ANALYSIS_UID, SOLUTION_UID, SOLUTION_NAME, SOLUTION_DESCRIPTION, HARD_CONSTRAINT_CF_UID, HARD_CONSTRAINT_CF_NAME, FRONTIER_UID, OPT_USE_DEPENDENCIES, CREATED_DATE, MOD_DATE,
				LAST_UPDATED_BY_RES_UID, LAST_UPDATED_BY_RES_NAME, CREATED_BY_RES_UID, CREATED_BY_RES_NAME, ANALYSIS_NAME, TOTAL_HARD_CONSTRAINT_VALUE, TOTAL_PRIORITY_VALUE
			};
			solutionRow.ItemArray = itemArray;
			base.Rows.Add(solutionRow);
			return solutionRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRow FindBySOLUTION_UID(Guid SOLUTION_UID)
		{
			return (SolutionRow)base.Rows.Find(new object[1] { SOLUTION_UID });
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
			SolutionDataTable solutionDataTable = (SolutionDataTable)base.Clone();
			solutionDataTable.InitVars();
			return solutionDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnSOLUTION_NAME = base.Columns["SOLUTION_NAME"];
			columnSOLUTION_DESCRIPTION = base.Columns["SOLUTION_DESCRIPTION"];
			columnHARD_CONSTRAINT_CF_UID = base.Columns["HARD_CONSTRAINT_CF_UID"];
			columnHARD_CONSTRAINT_CF_NAME = base.Columns["HARD_CONSTRAINT_CF_NAME"];
			columnFRONTIER_UID = base.Columns["FRONTIER_UID"];
			columnOPT_USE_DEPENDENCIES = base.Columns["OPT_USE_DEPENDENCIES"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnLAST_UPDATED_BY_RES_UID = base.Columns["LAST_UPDATED_BY_RES_UID"];
			columnLAST_UPDATED_BY_RES_NAME = base.Columns["LAST_UPDATED_BY_RES_NAME"];
			columnCREATED_BY_RES_UID = base.Columns["CREATED_BY_RES_UID"];
			columnCREATED_BY_RES_NAME = base.Columns["CREATED_BY_RES_NAME"];
			columnANALYSIS_NAME = base.Columns["ANALYSIS_NAME"];
			columnTOTAL_HARD_CONSTRAINT_VALUE = base.Columns["TOTAL_HARD_CONSTRAINT_VALUE"];
			columnTOTAL_PRIORITY_VALUE = base.Columns["TOTAL_PRIORITY_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnSOLUTION_NAME = new DataColumn("SOLUTION_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_NAME);
			columnSOLUTION_DESCRIPTION = new DataColumn("SOLUTION_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_DESCRIPTION);
			columnHARD_CONSTRAINT_CF_UID = new DataColumn("HARD_CONSTRAINT_CF_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnHARD_CONSTRAINT_CF_UID);
			columnHARD_CONSTRAINT_CF_NAME = new DataColumn("HARD_CONSTRAINT_CF_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnHARD_CONSTRAINT_CF_NAME);
			columnFRONTIER_UID = new DataColumn("FRONTIER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFRONTIER_UID);
			columnOPT_USE_DEPENDENCIES = new DataColumn("OPT_USE_DEPENDENCIES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnOPT_USE_DEPENDENCIES);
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
			columnANALYSIS_NAME = new DataColumn("ANALYSIS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_NAME);
			columnTOTAL_HARD_CONSTRAINT_VALUE = new DataColumn("TOTAL_HARD_CONSTRAINT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTOTAL_HARD_CONSTRAINT_VALUE);
			columnTOTAL_PRIORITY_VALUE = new DataColumn("TOTAL_PRIORITY_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTOTAL_PRIORITY_VALUE);
			base.Constraints.Add(new UniqueConstraint("PK_Solution", new DataColumn[1] { columnSOLUTION_UID }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnSOLUTION_UID.AllowDBNull = false;
			columnSOLUTION_UID.Unique = true;
			columnSOLUTION_NAME.AllowDBNull = false;
			columnHARD_CONSTRAINT_CF_UID.ReadOnly = true;
			columnHARD_CONSTRAINT_CF_NAME.ReadOnly = true;
			columnOPT_USE_DEPENDENCIES.AllowDBNull = false;
			columnOPT_USE_DEPENDENCIES.DefaultValue = true;
			columnLAST_UPDATED_BY_RES_NAME.ReadOnly = true;
			columnCREATED_BY_RES_NAME.ReadOnly = true;
			columnANALYSIS_NAME.ReadOnly = true;
			columnTOTAL_HARD_CONSTRAINT_VALUE.ReadOnly = true;
			columnTOTAL_PRIORITY_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRow NewSolutionRow()
		{
			return (SolutionRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionRowChanged != null)
			{
				this.SolutionRowChanged(this, new SolutionRowChangeEvent((SolutionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionRowChanging != null)
			{
				this.SolutionRowChanging(this, new SolutionRowChangeEvent((SolutionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionRowDeleted != null)
			{
				this.SolutionRowDeleted(this, new SolutionRowChangeEvent((SolutionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionRowDeleting != null)
			{
				this.SolutionRowDeleting(this, new SolutionRowChangeEvent((SolutionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionRow(SolutionRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			OptimizerSolutionDataSet optimizerSolutionDataSet = new OptimizerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = optimizerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = optimizerSolutionDataSet.GetSchemaSerializable();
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
	public class SolutionConstraintsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSOLUTION_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnMD_PROP_POS;

		private DataColumn columnMAX_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_UIDColumn => columnSOLUTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_POSColumn => columnMD_PROP_POS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MAX_VALUEColumn => columnMAX_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsRow this[int index] => (SolutionConstraintsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionConstraintsRowChangeEventHandler SolutionConstraintsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionConstraintsRowChangeEventHandler SolutionConstraintsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionConstraintsRowChangeEventHandler SolutionConstraintsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionConstraintsRowChangeEventHandler SolutionConstraintsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsDataTable()
		{
			base.TableName = "SolutionConstraints";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionConstraintsDataTable(DataTable table)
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
		protected SolutionConstraintsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionConstraintsRow(SolutionConstraintsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsRow AddSolutionConstraintsRow(SolutionRow parentSolutionRowByFK_Solution_SolutionConstraints, Guid MD_PROP_UID, string MD_PROP_NAME, int MD_PROP_POS, decimal MAX_VALUE)
		{
			SolutionConstraintsRow solutionConstraintsRow = (SolutionConstraintsRow)NewRow();
			object[] array = new object[5] { null, MD_PROP_UID, MD_PROP_NAME, MD_PROP_POS, MAX_VALUE };
			if (parentSolutionRowByFK_Solution_SolutionConstraints != null)
			{
				array[0] = parentSolutionRowByFK_Solution_SolutionConstraints[1];
			}
			solutionConstraintsRow.ItemArray = array;
			base.Rows.Add(solutionConstraintsRow);
			return solutionConstraintsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsRow FindBySOLUTION_UIDMD_PROP_UID(Guid SOLUTION_UID, Guid MD_PROP_UID)
		{
			return (SolutionConstraintsRow)base.Rows.Find(new object[2] { SOLUTION_UID, MD_PROP_UID });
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
			SolutionConstraintsDataTable solutionConstraintsDataTable = (SolutionConstraintsDataTable)base.Clone();
			solutionConstraintsDataTable.InitVars();
			return solutionConstraintsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionConstraintsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnMD_PROP_POS = base.Columns["MD_PROP_POS"];
			columnMAX_VALUE = base.Columns["MAX_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnMD_PROP_POS = new DataColumn("MD_PROP_POS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_POS);
			columnMAX_VALUE = new DataColumn("MAX_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMAX_VALUE);
			base.Constraints.Add(new UniqueConstraint("PK_SolutionConstraints", new DataColumn[2] { columnSOLUTION_UID, columnMD_PROP_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnMD_PROP_NAME.ReadOnly = true;
			columnMD_PROP_POS.AllowDBNull = false;
			columnMAX_VALUE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsRow NewSolutionConstraintsRow()
		{
			return (SolutionConstraintsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionConstraintsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionConstraintsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionConstraintsRowChanged != null)
			{
				this.SolutionConstraintsRowChanged(this, new SolutionConstraintsRowChangeEvent((SolutionConstraintsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionConstraintsRowChanging != null)
			{
				this.SolutionConstraintsRowChanging(this, new SolutionConstraintsRowChangeEvent((SolutionConstraintsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionConstraintsRowDeleted != null)
			{
				this.SolutionConstraintsRowDeleted(this, new SolutionConstraintsRowChangeEvent((SolutionConstraintsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionConstraintsRowDeleting != null)
			{
				this.SolutionConstraintsRowDeleting(this, new SolutionConstraintsRowChangeEvent((SolutionConstraintsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionConstraintsRow(SolutionConstraintsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			OptimizerSolutionDataSet optimizerSolutionDataSet = new OptimizerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = optimizerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionConstraintsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = optimizerSolutionDataSet.GetSchemaSerializable();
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
	public class SolutionConstraintValuesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSOLUTION_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnNUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_UIDColumn => columnSOLUTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NUM_VALUEColumn => columnNUM_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesRow this[int index] => (SolutionConstraintValuesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionConstraintValuesRowChangeEventHandler SolutionConstraintValuesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionConstraintValuesRowChangeEventHandler SolutionConstraintValuesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionConstraintValuesRowChangeEventHandler SolutionConstraintValuesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionConstraintValuesRowChangeEventHandler SolutionConstraintValuesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesDataTable()
		{
			base.TableName = "SolutionConstraintValues";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionConstraintValuesDataTable(DataTable table)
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
		protected SolutionConstraintValuesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionConstraintValuesRow(SolutionConstraintValuesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesRow AddSolutionConstraintValuesRow(Guid SOLUTION_UID, Guid MD_PROP_UID, Guid PROJ_UID, decimal NUM_VALUE)
		{
			SolutionConstraintValuesRow solutionConstraintValuesRow = (SolutionConstraintValuesRow)NewRow();
			object[] itemArray = new object[4] { SOLUTION_UID, MD_PROP_UID, PROJ_UID, NUM_VALUE };
			solutionConstraintValuesRow.ItemArray = itemArray;
			base.Rows.Add(solutionConstraintValuesRow);
			return solutionConstraintValuesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesRow FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(Guid SOLUTION_UID, Guid MD_PROP_UID, Guid PROJ_UID)
		{
			return (SolutionConstraintValuesRow)base.Rows.Find(new object[3] { SOLUTION_UID, MD_PROP_UID, PROJ_UID });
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
			SolutionConstraintValuesDataTable solutionConstraintValuesDataTable = (SolutionConstraintValuesDataTable)base.Clone();
			solutionConstraintValuesDataTable.InitVars();
			return solutionConstraintValuesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionConstraintValuesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			base.Constraints.Add(new UniqueConstraint("PK_SolutionConstraintValues", new DataColumn[3] { columnSOLUTION_UID, columnMD_PROP_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnNUM_VALUE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesRow NewSolutionConstraintValuesRow()
		{
			return (SolutionConstraintValuesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionConstraintValuesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionConstraintValuesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionConstraintValuesRowChanged != null)
			{
				this.SolutionConstraintValuesRowChanged(this, new SolutionConstraintValuesRowChangeEvent((SolutionConstraintValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionConstraintValuesRowChanging != null)
			{
				this.SolutionConstraintValuesRowChanging(this, new SolutionConstraintValuesRowChangeEvent((SolutionConstraintValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionConstraintValuesRowDeleted != null)
			{
				this.SolutionConstraintValuesRowDeleted(this, new SolutionConstraintValuesRowChangeEvent((SolutionConstraintValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionConstraintValuesRowDeleting != null)
			{
				this.SolutionConstraintValuesRowDeleting(this, new SolutionConstraintValuesRowChangeEvent((SolutionConstraintValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionConstraintValuesRow(SolutionConstraintValuesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			OptimizerSolutionDataSet optimizerSolutionDataSet = new OptimizerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = optimizerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionConstraintValuesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = optimizerSolutionDataSet.GetSchemaSerializable();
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
	public class SolutionProjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSOLUTION_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPRIORITY;

		private DataColumn columnABSOLUTE_PRIORITY;

		private DataColumn columnSTATUS;

		private DataColumn columnFORCE_STATUS;

		private DataColumn columnFORCE_ALIAS_LT_STRUCT_UID;

		private DataColumn columnFORCE_ALIAS_LT_VALUE_FULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_UIDColumn => columnSOLUTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITYColumn => columnPRIORITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ABSOLUTE_PRIORITYColumn => columnABSOLUTE_PRIORITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STATUSColumn => columnSTATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FORCE_STATUSColumn => columnFORCE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FORCE_ALIAS_LT_STRUCT_UIDColumn => columnFORCE_ALIAS_LT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FORCE_ALIAS_LT_VALUE_FULLColumn => columnFORCE_ALIAS_LT_VALUE_FULL;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRow this[int index] => (SolutionProjectsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionProjectsRowChangeEventHandler SolutionProjectsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionProjectsRowChangeEventHandler SolutionProjectsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionProjectsRowChangeEventHandler SolutionProjectsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionProjectsRowChangeEventHandler SolutionProjectsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsDataTable()
		{
			base.TableName = "SolutionProjects";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionProjectsDataTable(DataTable table)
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
		protected SolutionProjectsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionProjectsRow(SolutionProjectsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRow AddSolutionProjectsRow(SolutionRow parentSolutionRowByFK_Solution_SolutionProjects, Guid PROJ_UID, string PROJ_NAME, double PRIORITY, double ABSOLUTE_PRIORITY, byte STATUS, byte FORCE_STATUS, Guid FORCE_ALIAS_LT_STRUCT_UID, string FORCE_ALIAS_LT_VALUE_FULL)
		{
			SolutionProjectsRow solutionProjectsRow = (SolutionProjectsRow)NewRow();
			object[] array = new object[9] { null, PROJ_UID, PROJ_NAME, PRIORITY, ABSOLUTE_PRIORITY, STATUS, FORCE_STATUS, FORCE_ALIAS_LT_STRUCT_UID, FORCE_ALIAS_LT_VALUE_FULL };
			if (parentSolutionRowByFK_Solution_SolutionProjects != null)
			{
				array[0] = parentSolutionRowByFK_Solution_SolutionProjects[1];
			}
			solutionProjectsRow.ItemArray = array;
			base.Rows.Add(solutionProjectsRow);
			return solutionProjectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRow FindBySOLUTION_UIDPROJ_UID(Guid SOLUTION_UID, Guid PROJ_UID)
		{
			return (SolutionProjectsRow)base.Rows.Find(new object[2] { SOLUTION_UID, PROJ_UID });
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
			SolutionProjectsDataTable solutionProjectsDataTable = (SolutionProjectsDataTable)base.Clone();
			solutionProjectsDataTable.InitVars();
			return solutionProjectsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionProjectsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPRIORITY = base.Columns["PRIORITY"];
			columnABSOLUTE_PRIORITY = base.Columns["ABSOLUTE_PRIORITY"];
			columnSTATUS = base.Columns["STATUS"];
			columnFORCE_STATUS = base.Columns["FORCE_STATUS"];
			columnFORCE_ALIAS_LT_STRUCT_UID = base.Columns["FORCE_ALIAS_LT_STRUCT_UID"];
			columnFORCE_ALIAS_LT_VALUE_FULL = base.Columns["FORCE_ALIAS_LT_VALUE_FULL"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPRIORITY = new DataColumn("PRIORITY", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPRIORITY);
			columnABSOLUTE_PRIORITY = new DataColumn("ABSOLUTE_PRIORITY", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnABSOLUTE_PRIORITY);
			columnSTATUS = new DataColumn("STATUS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnSTATUS);
			columnFORCE_STATUS = new DataColumn("FORCE_STATUS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFORCE_STATUS);
			columnFORCE_ALIAS_LT_STRUCT_UID = new DataColumn("FORCE_ALIAS_LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFORCE_ALIAS_LT_STRUCT_UID);
			columnFORCE_ALIAS_LT_VALUE_FULL = new DataColumn("FORCE_ALIAS_LT_VALUE_FULL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFORCE_ALIAS_LT_VALUE_FULL);
			base.Constraints.Add(new UniqueConstraint("PK_SolutionProjects", new DataColumn[2] { columnSOLUTION_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_NAME.ReadOnly = true;
			columnPRIORITY.ReadOnly = true;
			columnABSOLUTE_PRIORITY.ReadOnly = true;
			columnFORCE_STATUS.AllowDBNull = false;
			columnFORCE_STATUS.DefaultValue = (byte)2;
			columnFORCE_ALIAS_LT_VALUE_FULL.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRow NewSolutionProjectsRow()
		{
			return (SolutionProjectsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionProjectsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionProjectsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionProjectsRowChanged != null)
			{
				this.SolutionProjectsRowChanged(this, new SolutionProjectsRowChangeEvent((SolutionProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionProjectsRowChanging != null)
			{
				this.SolutionProjectsRowChanging(this, new SolutionProjectsRowChangeEvent((SolutionProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionProjectsRowDeleted != null)
			{
				this.SolutionProjectsRowDeleted(this, new SolutionProjectsRowChangeEvent((SolutionProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionProjectsRowDeleting != null)
			{
				this.SolutionProjectsRowDeleting(this, new SolutionProjectsRowChangeEvent((SolutionProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionProjectsRow(SolutionProjectsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			OptimizerSolutionDataSet optimizerSolutionDataSet = new OptimizerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = optimizerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionProjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = optimizerSolutionDataSet.GetSchemaSerializable();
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
	public class SolutionStrategicAlignmentDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSOLUTION_UID;

		private DataColumn columnDRIVER_UID;

		private DataColumn columnDRIVER_NAME;

		private DataColumn columnDRIVER_PRIORITY;

		private DataColumn columnREVERSE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_UIDColumn => columnSOLUTION_UID;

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
		public DataColumn REVERSE_VALUEColumn => columnREVERSE_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionStrategicAlignmentRow this[int index] => (SolutionStrategicAlignmentRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionStrategicAlignmentRowChangeEventHandler SolutionStrategicAlignmentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionStrategicAlignmentRowChangeEventHandler SolutionStrategicAlignmentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionStrategicAlignmentRowChangeEventHandler SolutionStrategicAlignmentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionStrategicAlignmentRowChangeEventHandler SolutionStrategicAlignmentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionStrategicAlignmentDataTable()
		{
			base.TableName = "SolutionStrategicAlignment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionStrategicAlignmentDataTable(DataTable table)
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
		protected SolutionStrategicAlignmentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionStrategicAlignmentRow(SolutionStrategicAlignmentRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionStrategicAlignmentRow AddSolutionStrategicAlignmentRow(SolutionRow parentSolutionRowByFK_Solution_SolutionStrategicAlignment, Guid DRIVER_UID, string DRIVER_NAME, double DRIVER_PRIORITY, decimal REVERSE_VALUE)
		{
			SolutionStrategicAlignmentRow solutionStrategicAlignmentRow = (SolutionStrategicAlignmentRow)NewRow();
			object[] array = new object[5] { null, DRIVER_UID, DRIVER_NAME, DRIVER_PRIORITY, REVERSE_VALUE };
			if (parentSolutionRowByFK_Solution_SolutionStrategicAlignment != null)
			{
				array[0] = parentSolutionRowByFK_Solution_SolutionStrategicAlignment[1];
			}
			solutionStrategicAlignmentRow.ItemArray = array;
			base.Rows.Add(solutionStrategicAlignmentRow);
			return solutionStrategicAlignmentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionStrategicAlignmentRow FindBySOLUTION_UIDDRIVER_UID(Guid SOLUTION_UID, Guid DRIVER_UID)
		{
			return (SolutionStrategicAlignmentRow)base.Rows.Find(new object[2] { SOLUTION_UID, DRIVER_UID });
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
			SolutionStrategicAlignmentDataTable solutionStrategicAlignmentDataTable = (SolutionStrategicAlignmentDataTable)base.Clone();
			solutionStrategicAlignmentDataTable.InitVars();
			return solutionStrategicAlignmentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionStrategicAlignmentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnDRIVER_UID = base.Columns["DRIVER_UID"];
			columnDRIVER_NAME = base.Columns["DRIVER_NAME"];
			columnDRIVER_PRIORITY = base.Columns["DRIVER_PRIORITY"];
			columnREVERSE_VALUE = base.Columns["REVERSE_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnDRIVER_UID = new DataColumn("DRIVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_UID);
			columnDRIVER_NAME = new DataColumn("DRIVER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_NAME);
			columnDRIVER_PRIORITY = new DataColumn("DRIVER_PRIORITY", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_PRIORITY);
			columnREVERSE_VALUE = new DataColumn("REVERSE_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnREVERSE_VALUE);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnSOLUTION_UID, columnDRIVER_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnSOLUTION_UID.ReadOnly = true;
			columnDRIVER_UID.AllowDBNull = false;
			columnDRIVER_UID.ReadOnly = true;
			columnDRIVER_NAME.ReadOnly = true;
			columnDRIVER_PRIORITY.AllowDBNull = false;
			columnDRIVER_PRIORITY.ReadOnly = true;
			columnREVERSE_VALUE.AllowDBNull = false;
			columnREVERSE_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionStrategicAlignmentRow NewSolutionStrategicAlignmentRow()
		{
			return (SolutionStrategicAlignmentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionStrategicAlignmentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionStrategicAlignmentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionStrategicAlignmentRowChanged != null)
			{
				this.SolutionStrategicAlignmentRowChanged(this, new SolutionStrategicAlignmentRowChangeEvent((SolutionStrategicAlignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionStrategicAlignmentRowChanging != null)
			{
				this.SolutionStrategicAlignmentRowChanging(this, new SolutionStrategicAlignmentRowChangeEvent((SolutionStrategicAlignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionStrategicAlignmentRowDeleted != null)
			{
				this.SolutionStrategicAlignmentRowDeleted(this, new SolutionStrategicAlignmentRowChangeEvent((SolutionStrategicAlignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionStrategicAlignmentRowDeleting != null)
			{
				this.SolutionStrategicAlignmentRowDeleting(this, new SolutionStrategicAlignmentRowChangeEvent((SolutionStrategicAlignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionStrategicAlignmentRow(SolutionStrategicAlignmentRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			OptimizerSolutionDataSet optimizerSolutionDataSet = new OptimizerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = optimizerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionStrategicAlignmentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = optimizerSolutionDataSet.GetSchemaSerializable();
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
	public class SolutionEfficientFrontierDataTable : DataTable, IEnumerable
	{
		private DataColumn columnFRONTIER_UID;

		private DataColumn columnANALYSIS_UID;

		private DataColumn columnPOINT_UID;

		private DataColumn columnX_VALUE;

		private DataColumn columnY_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FRONTIER_UIDColumn => columnFRONTIER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn POINT_UIDColumn => columnPOINT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn X_VALUEColumn => columnX_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Y_VALUEColumn => columnY_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionEfficientFrontierRow this[int index] => (SolutionEfficientFrontierRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionEfficientFrontierRowChangeEventHandler SolutionEfficientFrontierRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionEfficientFrontierRowChangeEventHandler SolutionEfficientFrontierRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionEfficientFrontierRowChangeEventHandler SolutionEfficientFrontierRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionEfficientFrontierRowChangeEventHandler SolutionEfficientFrontierRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionEfficientFrontierDataTable()
		{
			base.TableName = "SolutionEfficientFrontier";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionEfficientFrontierDataTable(DataTable table)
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
		protected SolutionEfficientFrontierDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionEfficientFrontierRow(SolutionEfficientFrontierRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionEfficientFrontierRow AddSolutionEfficientFrontierRow(Guid FRONTIER_UID, Guid ANALYSIS_UID, Guid POINT_UID, decimal X_VALUE, decimal Y_VALUE)
		{
			SolutionEfficientFrontierRow solutionEfficientFrontierRow = (SolutionEfficientFrontierRow)NewRow();
			object[] itemArray = new object[5] { FRONTIER_UID, ANALYSIS_UID, POINT_UID, X_VALUE, Y_VALUE };
			solutionEfficientFrontierRow.ItemArray = itemArray;
			base.Rows.Add(solutionEfficientFrontierRow);
			return solutionEfficientFrontierRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionEfficientFrontierRow FindByPOINT_UID(Guid POINT_UID)
		{
			return (SolutionEfficientFrontierRow)base.Rows.Find(new object[1] { POINT_UID });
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
			SolutionEfficientFrontierDataTable solutionEfficientFrontierDataTable = (SolutionEfficientFrontierDataTable)base.Clone();
			solutionEfficientFrontierDataTable.InitVars();
			return solutionEfficientFrontierDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionEfficientFrontierDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnFRONTIER_UID = base.Columns["FRONTIER_UID"];
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnPOINT_UID = base.Columns["POINT_UID"];
			columnX_VALUE = base.Columns["X_VALUE"];
			columnY_VALUE = base.Columns["Y_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnFRONTIER_UID = new DataColumn("FRONTIER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFRONTIER_UID);
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnPOINT_UID = new DataColumn("POINT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPOINT_UID);
			columnX_VALUE = new DataColumn("X_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnX_VALUE);
			columnY_VALUE = new DataColumn("Y_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnY_VALUE);
			base.Constraints.Add(new UniqueConstraint("PK_SolutionEfficientFrontier", new DataColumn[1] { columnPOINT_UID }, isPrimaryKey: true));
			columnFRONTIER_UID.AllowDBNull = false;
			columnFRONTIER_UID.ReadOnly = true;
			columnANALYSIS_UID.AllowDBNull = false;
			columnANALYSIS_UID.ReadOnly = true;
			columnPOINT_UID.AllowDBNull = false;
			columnPOINT_UID.ReadOnly = true;
			columnPOINT_UID.Unique = true;
			columnX_VALUE.AllowDBNull = false;
			columnX_VALUE.ReadOnly = true;
			columnY_VALUE.AllowDBNull = false;
			columnY_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionEfficientFrontierRow NewSolutionEfficientFrontierRow()
		{
			return (SolutionEfficientFrontierRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionEfficientFrontierRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionEfficientFrontierRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionEfficientFrontierRowChanged != null)
			{
				this.SolutionEfficientFrontierRowChanged(this, new SolutionEfficientFrontierRowChangeEvent((SolutionEfficientFrontierRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionEfficientFrontierRowChanging != null)
			{
				this.SolutionEfficientFrontierRowChanging(this, new SolutionEfficientFrontierRowChangeEvent((SolutionEfficientFrontierRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionEfficientFrontierRowDeleted != null)
			{
				this.SolutionEfficientFrontierRowDeleted(this, new SolutionEfficientFrontierRowChangeEvent((SolutionEfficientFrontierRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionEfficientFrontierRowDeleting != null)
			{
				this.SolutionEfficientFrontierRowDeleting(this, new SolutionEfficientFrontierRowChangeEvent((SolutionEfficientFrontierRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionEfficientFrontierRow(SolutionEfficientFrontierRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			OptimizerSolutionDataSet optimizerSolutionDataSet = new OptimizerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = optimizerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionEfficientFrontierDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = optimizerSolutionDataSet.GetSchemaSerializable();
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

	public class SolutionRow : DataRow
	{
		private SolutionDataTable tableSolution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableSolution.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableSolution.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolution.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolution.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SOLUTION_NAME
		{
			get
			{
				return (string)base[tableSolution.SOLUTION_NAMEColumn];
			}
			set
			{
				base[tableSolution.SOLUTION_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SOLUTION_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableSolution.SOLUTION_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SOLUTION_DESCRIPTION' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.SOLUTION_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid HARD_CONSTRAINT_CF_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableSolution.HARD_CONSTRAINT_CF_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'HARD_CONSTRAINT_CF_UID' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.HARD_CONSTRAINT_CF_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string HARD_CONSTRAINT_CF_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSolution.HARD_CONSTRAINT_CF_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'HARD_CONSTRAINT_CF_NAME' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.HARD_CONSTRAINT_CF_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FRONTIER_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableSolution.FRONTIER_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FRONTIER_UID' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.FRONTIER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool OPT_USE_DEPENDENCIES
		{
			get
			{
				return (bool)base[tableSolution.OPT_USE_DEPENDENCIESColumn];
			}
			set
			{
				base[tableSolution.OPT_USE_DEPENDENCIESColumn] = value;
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
					return (DateTime)base[tableSolution.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableSolution.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.MOD_DATEColumn] = value;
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
					return (Guid)base[tableSolution.LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_UID' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.LAST_UPDATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tableSolution.LAST_UPDATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_NAME' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.LAST_UPDATED_BY_RES_NAMEColumn] = value;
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
					return (Guid)base[tableSolution.CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_UID' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.CREATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tableSolution.CREATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_NAME' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.CREATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ANALYSIS_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSolution.ANALYSIS_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ANALYSIS_NAME' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.ANALYSIS_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TOTAL_HARD_CONSTRAINT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableSolution.TOTAL_HARD_CONSTRAINT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TOTAL_HARD_CONSTRAINT_VALUE' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.TOTAL_HARD_CONSTRAINT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TOTAL_PRIORITY_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableSolution.TOTAL_PRIORITY_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TOTAL_PRIORITY_VALUE' in table 'Solution' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolution.TOTAL_PRIORITY_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolution = (SolutionDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSOLUTION_DESCRIPTIONNull()
		{
			return IsNull(tableSolution.SOLUTION_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSOLUTION_DESCRIPTIONNull()
		{
			base[tableSolution.SOLUTION_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsHARD_CONSTRAINT_CF_UIDNull()
		{
			return IsNull(tableSolution.HARD_CONSTRAINT_CF_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetHARD_CONSTRAINT_CF_UIDNull()
		{
			base[tableSolution.HARD_CONSTRAINT_CF_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsHARD_CONSTRAINT_CF_NAMENull()
		{
			return IsNull(tableSolution.HARD_CONSTRAINT_CF_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetHARD_CONSTRAINT_CF_NAMENull()
		{
			base[tableSolution.HARD_CONSTRAINT_CF_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFRONTIER_UIDNull()
		{
			return IsNull(tableSolution.FRONTIER_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFRONTIER_UIDNull()
		{
			base[tableSolution.FRONTIER_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableSolution.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableSolution.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableSolution.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableSolution.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tableSolution.LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_UIDNull()
		{
			base[tableSolution.LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_NAMENull()
		{
			return IsNull(tableSolution.LAST_UPDATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_NAMENull()
		{
			base[tableSolution.LAST_UPDATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_UIDNull()
		{
			return IsNull(tableSolution.CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_UIDNull()
		{
			base[tableSolution.CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_NAMENull()
		{
			return IsNull(tableSolution.CREATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_NAMENull()
		{
			base[tableSolution.CREATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsANALYSIS_NAMENull()
		{
			return IsNull(tableSolution.ANALYSIS_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetANALYSIS_NAMENull()
		{
			base[tableSolution.ANALYSIS_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOTAL_HARD_CONSTRAINT_VALUENull()
		{
			return IsNull(tableSolution.TOTAL_HARD_CONSTRAINT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOTAL_HARD_CONSTRAINT_VALUENull()
		{
			base[tableSolution.TOTAL_HARD_CONSTRAINT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOTAL_PRIORITY_VALUENull()
		{
			return IsNull(tableSolution.TOTAL_PRIORITY_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOTAL_PRIORITY_VALUENull()
		{
			base[tableSolution.TOTAL_PRIORITY_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsRow[] GetSolutionConstraintsRows()
		{
			if (base.Table.ChildRelations["FK_Solution_SolutionConstraints"] == null)
			{
				return new SolutionConstraintsRow[0];
			}
			return (SolutionConstraintsRow[])GetChildRows(base.Table.ChildRelations["FK_Solution_SolutionConstraints"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRow[] GetSolutionProjectsRows()
		{
			if (base.Table.ChildRelations["FK_Solution_SolutionProjects"] == null)
			{
				return new SolutionProjectsRow[0];
			}
			return (SolutionProjectsRow[])GetChildRows(base.Table.ChildRelations["FK_Solution_SolutionProjects"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionStrategicAlignmentRow[] GetSolutionStrategicAlignmentRows()
		{
			if (base.Table.ChildRelations["FK_Solution_SolutionStrategicAlignment"] == null)
			{
				return new SolutionStrategicAlignmentRow[0];
			}
			return (SolutionStrategicAlignmentRow[])GetChildRows(base.Table.ChildRelations["FK_Solution_SolutionStrategicAlignment"]);
		}
	}

	public class SolutionConstraintsRow : DataRow
	{
		private SolutionConstraintsDataTable tableSolutionConstraints;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolutionConstraints.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolutionConstraints.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableSolutionConstraints.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableSolutionConstraints.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSolutionConstraints.MD_PROP_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_NAME' in table 'SolutionConstraints' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionConstraints.MD_PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_POS
		{
			get
			{
				return (int)base[tableSolutionConstraints.MD_PROP_POSColumn];
			}
			set
			{
				base[tableSolutionConstraints.MD_PROP_POSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal MAX_VALUE
		{
			get
			{
				return (decimal)base[tableSolutionConstraints.MAX_VALUEColumn];
			}
			set
			{
				base[tableSolutionConstraints.MAX_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRow SolutionRow
		{
			get
			{
				return (SolutionRow)GetParentRow(base.Table.ParentRelations["FK_Solution_SolutionConstraints"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Solution_SolutionConstraints"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionConstraintsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolutionConstraints = (SolutionConstraintsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_NAMENull()
		{
			return IsNull(tableSolutionConstraints.MD_PROP_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_NAMENull()
		{
			base[tableSolutionConstraints.MD_PROP_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesRow[] GetSolutionConstraintValuesRows()
		{
			if (base.Table.ChildRelations["FK_SolutionConstraints_SolutionConstraintValues"] == null)
			{
				return new SolutionConstraintValuesRow[0];
			}
			return (SolutionConstraintValuesRow[])GetChildRows(base.Table.ChildRelations["FK_SolutionConstraints_SolutionConstraintValues"]);
		}
	}

	public class SolutionConstraintValuesRow : DataRow
	{
		private SolutionConstraintValuesDataTable tableSolutionConstraintValues;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolutionConstraintValues.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolutionConstraintValues.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableSolutionConstraintValues.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableSolutionConstraintValues.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableSolutionConstraintValues.PROJ_UIDColumn];
			}
			set
			{
				base[tableSolutionConstraintValues.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NUM_VALUE
		{
			get
			{
				return (decimal)base[tableSolutionConstraintValues.NUM_VALUEColumn];
			}
			set
			{
				base[tableSolutionConstraintValues.NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsRow SolutionConstraintsRowParent
		{
			get
			{
				return (SolutionConstraintsRow)GetParentRow(base.Table.ParentRelations["FK_SolutionConstraints_SolutionConstraintValues"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_SolutionConstraints_SolutionConstraintValues"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRow SolutionProjectsRowParent
		{
			get
			{
				return (SolutionProjectsRow)GetParentRow(base.Table.ParentRelations["FK_SolutionProjects_SolutionConstraintValues"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_SolutionProjects_SolutionConstraintValues"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionConstraintValuesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolutionConstraintValues = (SolutionConstraintValuesDataTable)base.Table;
		}
	}

	public class SolutionProjectsRow : DataRow
	{
		private SolutionProjectsDataTable tableSolutionProjects;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolutionProjects.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolutionProjects.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableSolutionProjects.PROJ_UIDColumn];
			}
			set
			{
				base[tableSolutionProjects.PROJ_UIDColumn] = value;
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
					return (string)base[tableSolutionProjects.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PRIORITY
		{
			get
			{
				try
				{
					return (double)base[tableSolutionProjects.PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PRIORITY' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ABSOLUTE_PRIORITY
		{
			get
			{
				try
				{
					return (double)base[tableSolutionProjects.ABSOLUTE_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ABSOLUTE_PRIORITY' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.ABSOLUTE_PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte STATUS
		{
			get
			{
				try
				{
					return (byte)base[tableSolutionProjects.STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STATUS' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte FORCE_STATUS
		{
			get
			{
				return (byte)base[tableSolutionProjects.FORCE_STATUSColumn];
			}
			set
			{
				base[tableSolutionProjects.FORCE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FORCE_ALIAS_LT_STRUCT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableSolutionProjects.FORCE_ALIAS_LT_STRUCT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FORCE_ALIAS_LT_STRUCT_UID' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.FORCE_ALIAS_LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string FORCE_ALIAS_LT_VALUE_FULL
		{
			get
			{
				try
				{
					return (string)base[tableSolutionProjects.FORCE_ALIAS_LT_VALUE_FULLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FORCE_ALIAS_LT_VALUE_FULL' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.FORCE_ALIAS_LT_VALUE_FULLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRow SolutionRow
		{
			get
			{
				return (SolutionRow)GetParentRow(base.Table.ParentRelations["FK_Solution_SolutionProjects"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Solution_SolutionProjects"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionProjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolutionProjects = (SolutionProjectsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableSolutionProjects.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableSolutionProjects.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPRIORITYNull()
		{
			return IsNull(tableSolutionProjects.PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPRIORITYNull()
		{
			base[tableSolutionProjects.PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsABSOLUTE_PRIORITYNull()
		{
			return IsNull(tableSolutionProjects.ABSOLUTE_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetABSOLUTE_PRIORITYNull()
		{
			base[tableSolutionProjects.ABSOLUTE_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTATUSNull()
		{
			return IsNull(tableSolutionProjects.STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTATUSNull()
		{
			base[tableSolutionProjects.STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFORCE_ALIAS_LT_STRUCT_UIDNull()
		{
			return IsNull(tableSolutionProjects.FORCE_ALIAS_LT_STRUCT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFORCE_ALIAS_LT_STRUCT_UIDNull()
		{
			base[tableSolutionProjects.FORCE_ALIAS_LT_STRUCT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFORCE_ALIAS_LT_VALUE_FULLNull()
		{
			return IsNull(tableSolutionProjects.FORCE_ALIAS_LT_VALUE_FULLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFORCE_ALIAS_LT_VALUE_FULLNull()
		{
			base[tableSolutionProjects.FORCE_ALIAS_LT_VALUE_FULLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesRow[] GetSolutionConstraintValuesRows()
		{
			if (base.Table.ChildRelations["FK_SolutionProjects_SolutionConstraintValues"] == null)
			{
				return new SolutionConstraintValuesRow[0];
			}
			return (SolutionConstraintValuesRow[])GetChildRows(base.Table.ChildRelations["FK_SolutionProjects_SolutionConstraintValues"]);
		}
	}

	public class SolutionStrategicAlignmentRow : DataRow
	{
		private SolutionStrategicAlignmentDataTable tableSolutionStrategicAlignment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolutionStrategicAlignment.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolutionStrategicAlignment.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DRIVER_UID
		{
			get
			{
				return (Guid)base[tableSolutionStrategicAlignment.DRIVER_UIDColumn];
			}
			set
			{
				base[tableSolutionStrategicAlignment.DRIVER_UIDColumn] = value;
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
					return (string)base[tableSolutionStrategicAlignment.DRIVER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DRIVER_NAME' in table 'SolutionStrategicAlignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionStrategicAlignment.DRIVER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double DRIVER_PRIORITY
		{
			get
			{
				return (double)base[tableSolutionStrategicAlignment.DRIVER_PRIORITYColumn];
			}
			set
			{
				base[tableSolutionStrategicAlignment.DRIVER_PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal REVERSE_VALUE
		{
			get
			{
				return (decimal)base[tableSolutionStrategicAlignment.REVERSE_VALUEColumn];
			}
			set
			{
				base[tableSolutionStrategicAlignment.REVERSE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRow SolutionRow
		{
			get
			{
				return (SolutionRow)GetParentRow(base.Table.ParentRelations["FK_Solution_SolutionStrategicAlignment"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Solution_SolutionStrategicAlignment"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionStrategicAlignmentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolutionStrategicAlignment = (SolutionStrategicAlignmentDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDRIVER_NAMENull()
		{
			return IsNull(tableSolutionStrategicAlignment.DRIVER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDRIVER_NAMENull()
		{
			base[tableSolutionStrategicAlignment.DRIVER_NAMEColumn] = Convert.DBNull;
		}
	}

	public class SolutionEfficientFrontierRow : DataRow
	{
		private SolutionEfficientFrontierDataTable tableSolutionEfficientFrontier;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FRONTIER_UID
		{
			get
			{
				return (Guid)base[tableSolutionEfficientFrontier.FRONTIER_UIDColumn];
			}
			set
			{
				base[tableSolutionEfficientFrontier.FRONTIER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableSolutionEfficientFrontier.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableSolutionEfficientFrontier.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid POINT_UID
		{
			get
			{
				return (Guid)base[tableSolutionEfficientFrontier.POINT_UIDColumn];
			}
			set
			{
				base[tableSolutionEfficientFrontier.POINT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal X_VALUE
		{
			get
			{
				return (decimal)base[tableSolutionEfficientFrontier.X_VALUEColumn];
			}
			set
			{
				base[tableSolutionEfficientFrontier.X_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Y_VALUE
		{
			get
			{
				return (decimal)base[tableSolutionEfficientFrontier.Y_VALUEColumn];
			}
			set
			{
				base[tableSolutionEfficientFrontier.Y_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionEfficientFrontierRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolutionEfficientFrontier = (SolutionEfficientFrontierDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SolutionRowChangeEvent : EventArgs
	{
		private SolutionRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionRowChangeEvent(SolutionRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SolutionConstraintsRowChangeEvent : EventArgs
	{
		private SolutionConstraintsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintsRowChangeEvent(SolutionConstraintsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SolutionConstraintValuesRowChangeEvent : EventArgs
	{
		private SolutionConstraintValuesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionConstraintValuesRowChangeEvent(SolutionConstraintValuesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SolutionProjectsRowChangeEvent : EventArgs
	{
		private SolutionProjectsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRowChangeEvent(SolutionProjectsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SolutionStrategicAlignmentRowChangeEvent : EventArgs
	{
		private SolutionStrategicAlignmentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionStrategicAlignmentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionStrategicAlignmentRowChangeEvent(SolutionStrategicAlignmentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SolutionEfficientFrontierRowChangeEvent : EventArgs
	{
		private SolutionEfficientFrontierRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionEfficientFrontierRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionEfficientFrontierRowChangeEvent(SolutionEfficientFrontierRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private SolutionDataTable tableSolution;

	private SolutionConstraintsDataTable tableSolutionConstraints;

	private SolutionConstraintValuesDataTable tableSolutionConstraintValues;

	private SolutionProjectsDataTable tableSolutionProjects;

	private SolutionStrategicAlignmentDataTable tableSolutionStrategicAlignment;

	private SolutionEfficientFrontierDataTable tableSolutionEfficientFrontier;

	private DataRelation relationFK_Solution_SolutionConstraints;

	private DataRelation relationFK_SolutionConstraints_SolutionConstraintValues;

	private DataRelation relationFK_SolutionProjects_SolutionConstraintValues;

	private DataRelation relationFK_Solution_SolutionProjects;

	private DataRelation relationFK_Solution_SolutionStrategicAlignment;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionDataTable Solution => tableSolution;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionConstraintsDataTable SolutionConstraints => tableSolutionConstraints;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionConstraintValuesDataTable SolutionConstraintValues => tableSolutionConstraintValues;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionProjectsDataTable SolutionProjects => tableSolutionProjects;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionStrategicAlignmentDataTable SolutionStrategicAlignment => tableSolutionStrategicAlignment;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionEfficientFrontierDataTable SolutionEfficientFrontier => tableSolutionEfficientFrontier;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionStrategicAlignment, "DRIVER_UID", "REVERSE_VALUE", "DRIVER_PRIORITY", "DRIVER_NAME", "SOLUTION_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionConstraintValues, "NUM_VALUE", "MD_PROP_UID", "PROJ_UID", "SOLUTION_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Solution, "ANALYSIS_NAME", "CREATED_DATE", "TOTAL_HARD_CONSTRAINT_VALUE", "CREATED_BY_RES_UID", "SOLUTION_UID", "LAST_UPDATED_BY_RES_NAME", "ANALYSIS_UID", "LAST_UPDATED_BY_RES_UID", "TOTAL_PRIORITY_VALUE", "SOLUTION_DESCRIPTION", "FRONTIER_UID", "HARD_CONSTRAINT_CF_NAME", "HARD_CONSTRAINT_CF_UID", "SOLUTION_NAME", "MOD_DATE", "OPT_USE_DEPENDENCIES", "CREATED_BY_RES_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionProjects, "PROJ_NAME", "FORCE_ALIAS_LT_VALUE_FULL", "STATUS", "SOLUTION_UID", "FORCE_ALIAS_LT_STRUCT_UID", "FORCE_STATUS", "ABSOLUTE_PRIORITY", "PRIORITY", "PROJ_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionEfficientFrontier, "POINT_UID", "ANALYSIS_UID", "Y_VALUE", "X_VALUE", "FRONTIER_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionConstraints, "MD_PROP_NAME", "MD_PROP_UID", "MAX_VALUE", "SOLUTION_UID", "MD_PROP_POS");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public OptimizerSolutionDataSet()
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
	protected OptimizerSolutionDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Solution"] != null)
			{
				base.Tables.Add(new SolutionDataTable(dataSet.Tables["Solution"]));
			}
			if (dataSet.Tables["SolutionConstraints"] != null)
			{
				base.Tables.Add(new SolutionConstraintsDataTable(dataSet.Tables["SolutionConstraints"]));
			}
			if (dataSet.Tables["SolutionConstraintValues"] != null)
			{
				base.Tables.Add(new SolutionConstraintValuesDataTable(dataSet.Tables["SolutionConstraintValues"]));
			}
			if (dataSet.Tables["SolutionProjects"] != null)
			{
				base.Tables.Add(new SolutionProjectsDataTable(dataSet.Tables["SolutionProjects"]));
			}
			if (dataSet.Tables["SolutionStrategicAlignment"] != null)
			{
				base.Tables.Add(new SolutionStrategicAlignmentDataTable(dataSet.Tables["SolutionStrategicAlignment"]));
			}
			if (dataSet.Tables["SolutionEfficientFrontier"] != null)
			{
				base.Tables.Add(new SolutionEfficientFrontierDataTable(dataSet.Tables["SolutionEfficientFrontier"]));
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
		OptimizerSolutionDataSet optimizerSolutionDataSet = (OptimizerSolutionDataSet)base.Clone();
		optimizerSolutionDataSet.InitVars();
		optimizerSolutionDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return optimizerSolutionDataSet;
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
			if (dataSet.Tables["Solution"] != null)
			{
				base.Tables.Add(new SolutionDataTable(dataSet.Tables["Solution"]));
			}
			if (dataSet.Tables["SolutionConstraints"] != null)
			{
				base.Tables.Add(new SolutionConstraintsDataTable(dataSet.Tables["SolutionConstraints"]));
			}
			if (dataSet.Tables["SolutionConstraintValues"] != null)
			{
				base.Tables.Add(new SolutionConstraintValuesDataTable(dataSet.Tables["SolutionConstraintValues"]));
			}
			if (dataSet.Tables["SolutionProjects"] != null)
			{
				base.Tables.Add(new SolutionProjectsDataTable(dataSet.Tables["SolutionProjects"]));
			}
			if (dataSet.Tables["SolutionStrategicAlignment"] != null)
			{
				base.Tables.Add(new SolutionStrategicAlignmentDataTable(dataSet.Tables["SolutionStrategicAlignment"]));
			}
			if (dataSet.Tables["SolutionEfficientFrontier"] != null)
			{
				base.Tables.Add(new SolutionEfficientFrontierDataTable(dataSet.Tables["SolutionEfficientFrontier"]));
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
		tableSolution = (SolutionDataTable)base.Tables["Solution"];
		if (initTable && tableSolution != null)
		{
			tableSolution.InitVars();
		}
		tableSolutionConstraints = (SolutionConstraintsDataTable)base.Tables["SolutionConstraints"];
		if (initTable && tableSolutionConstraints != null)
		{
			tableSolutionConstraints.InitVars();
		}
		tableSolutionConstraintValues = (SolutionConstraintValuesDataTable)base.Tables["SolutionConstraintValues"];
		if (initTable && tableSolutionConstraintValues != null)
		{
			tableSolutionConstraintValues.InitVars();
		}
		tableSolutionProjects = (SolutionProjectsDataTable)base.Tables["SolutionProjects"];
		if (initTable && tableSolutionProjects != null)
		{
			tableSolutionProjects.InitVars();
		}
		tableSolutionStrategicAlignment = (SolutionStrategicAlignmentDataTable)base.Tables["SolutionStrategicAlignment"];
		if (initTable && tableSolutionStrategicAlignment != null)
		{
			tableSolutionStrategicAlignment.InitVars();
		}
		tableSolutionEfficientFrontier = (SolutionEfficientFrontierDataTable)base.Tables["SolutionEfficientFrontier"];
		if (initTable && tableSolutionEfficientFrontier != null)
		{
			tableSolutionEfficientFrontier.InitVars();
		}
		relationFK_Solution_SolutionConstraints = Relations["FK_Solution_SolutionConstraints"];
		relationFK_SolutionConstraints_SolutionConstraintValues = Relations["FK_SolutionConstraints_SolutionConstraintValues"];
		relationFK_SolutionProjects_SolutionConstraintValues = Relations["FK_SolutionProjects_SolutionConstraintValues"];
		relationFK_Solution_SolutionProjects = Relations["FK_Solution_SolutionProjects"];
		relationFK_Solution_SolutionStrategicAlignment = Relations["FK_Solution_SolutionStrategicAlignment"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "OptimizerSolutionDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/OptimizerSolutionDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSolution = new SolutionDataTable();
		base.Tables.Add(tableSolution);
		tableSolutionConstraints = new SolutionConstraintsDataTable();
		base.Tables.Add(tableSolutionConstraints);
		tableSolutionConstraintValues = new SolutionConstraintValuesDataTable();
		base.Tables.Add(tableSolutionConstraintValues);
		tableSolutionProjects = new SolutionProjectsDataTable();
		base.Tables.Add(tableSolutionProjects);
		tableSolutionStrategicAlignment = new SolutionStrategicAlignmentDataTable();
		base.Tables.Add(tableSolutionStrategicAlignment);
		tableSolutionEfficientFrontier = new SolutionEfficientFrontierDataTable();
		base.Tables.Add(tableSolutionEfficientFrontier);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_Solution_SolutionConstraints", new DataColumn[1] { tableSolution.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionConstraints.SOLUTION_UIDColumn });
		tableSolutionConstraints.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_SolutionConstraints_SolutionConstraintValues", new DataColumn[2] { tableSolutionConstraints.SOLUTION_UIDColumn, tableSolutionConstraints.MD_PROP_UIDColumn }, new DataColumn[2] { tableSolutionConstraintValues.SOLUTION_UIDColumn, tableSolutionConstraintValues.MD_PROP_UIDColumn });
		tableSolutionConstraintValues.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_SolutionProjects_SolutionConstraintValues", new DataColumn[2] { tableSolutionProjects.SOLUTION_UIDColumn, tableSolutionProjects.PROJ_UIDColumn }, new DataColumn[2] { tableSolutionConstraintValues.SOLUTION_UIDColumn, tableSolutionConstraintValues.PROJ_UIDColumn });
		tableSolutionConstraintValues.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Solution_SolutionProjects", new DataColumn[1] { tableSolution.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionProjects.SOLUTION_UIDColumn });
		tableSolutionProjects.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Solution_SolutionStrategicAlignment", new DataColumn[1] { tableSolution.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionStrategicAlignment.SOLUTION_UIDColumn });
		tableSolutionStrategicAlignment.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		relationFK_Solution_SolutionConstraints = new DataRelation("FK_Solution_SolutionConstraints", new DataColumn[1] { tableSolution.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionConstraints.SOLUTION_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Solution_SolutionConstraints);
		relationFK_SolutionConstraints_SolutionConstraintValues = new DataRelation("FK_SolutionConstraints_SolutionConstraintValues", new DataColumn[2] { tableSolutionConstraints.SOLUTION_UIDColumn, tableSolutionConstraints.MD_PROP_UIDColumn }, new DataColumn[2] { tableSolutionConstraintValues.SOLUTION_UIDColumn, tableSolutionConstraintValues.MD_PROP_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_SolutionConstraints_SolutionConstraintValues);
		relationFK_SolutionProjects_SolutionConstraintValues = new DataRelation("FK_SolutionProjects_SolutionConstraintValues", new DataColumn[2] { tableSolutionProjects.SOLUTION_UIDColumn, tableSolutionProjects.PROJ_UIDColumn }, new DataColumn[2] { tableSolutionConstraintValues.SOLUTION_UIDColumn, tableSolutionConstraintValues.PROJ_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_SolutionProjects_SolutionConstraintValues);
		relationFK_Solution_SolutionProjects = new DataRelation("FK_Solution_SolutionProjects", new DataColumn[1] { tableSolution.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionProjects.SOLUTION_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Solution_SolutionProjects);
		relationFK_Solution_SolutionStrategicAlignment = new DataRelation("FK_Solution_SolutionStrategicAlignment", new DataColumn[1] { tableSolution.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionStrategicAlignment.SOLUTION_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Solution_SolutionStrategicAlignment);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSolution()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSolutionConstraints()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSolutionConstraintValues()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSolutionProjects()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSolutionStrategicAlignment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSolutionEfficientFrontier()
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
		OptimizerSolutionDataSet optimizerSolutionDataSet = new OptimizerSolutionDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = optimizerSolutionDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = optimizerSolutionDataSet.GetSchemaSerializable();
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
