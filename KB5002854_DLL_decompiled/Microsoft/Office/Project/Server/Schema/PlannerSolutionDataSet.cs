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
[XmlRoot("PlannerSolutionDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class PlannerSolutionDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionsRowChangeEventHandler(object sender, SolutionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionResHiredRowChangeEventHandler(object sender, SolutionResHiredRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionProjectsRowChangeEventHandler(object sender, SolutionProjectsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionProjectRequirementsByRoleRowChangeEventHandler(object sender, SolutionProjectRequirementsByRoleRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void SolutionEfficientFrontierRowChangeEventHandler(object sender, SolutionEfficientFrontierRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SolutionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSOLUTION_UID;

		private DataColumn columnOPTIMIZER_SOLUTION_UID;

		private DataColumn columnANALYSIS_UID;

		private DataColumn columnSOLUTION_NAME;

		private DataColumn columnSOLUTION_DESCRIPTION;

		private DataColumn columnCONSTRAINT_TYPE;

		private DataColumn columnCONSTRAINT_VALUE;

		private DataColumn columnFRONTIER_UID;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnCREATED_BY_RES_UID;

		private DataColumn columnLAST_UPDATED_BY_RES_UID;

		private DataColumn columnCREATED_BY_RES_NAME;

		private DataColumn columnLAST_UPDATED_BY_RES_NAME;

		private DataColumn columnHIRING_TYPE;

		private DataColumn columnOPT_ENF_SCHEDULING_CONS;

		private DataColumn columnOPT_ENF_PROJ_DEP;

		private DataColumn columnRATE_TABLE;

		private DataColumn columnALLOCATION_THRESHOLD;

		private DataColumn columnANALYSIS_NAME;

		private DataColumn columnOPTIMIZER_SOLUTION_NAME;

		private DataColumn columnTOTAL_PRIORITY_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_UIDColumn => columnSOLUTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OPTIMIZER_SOLUTION_UIDColumn => columnOPTIMIZER_SOLUTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_NAMEColumn => columnSOLUTION_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_DESCRIPTIONColumn => columnSOLUTION_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CONSTRAINT_TYPEColumn => columnCONSTRAINT_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CONSTRAINT_VALUEColumn => columnCONSTRAINT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FRONTIER_UIDColumn => columnFRONTIER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_BY_RES_UIDColumn => columnCREATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_UPDATED_BY_RES_UIDColumn => columnLAST_UPDATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_BY_RES_NAMEColumn => columnCREATED_BY_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_UPDATED_BY_RES_NAMEColumn => columnLAST_UPDATED_BY_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn HIRING_TYPEColumn => columnHIRING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OPT_ENF_SCHEDULING_CONSColumn => columnOPT_ENF_SCHEDULING_CONS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OPT_ENF_PROJ_DEPColumn => columnOPT_ENF_PROJ_DEP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RATE_TABLEColumn => columnRATE_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ALLOCATION_THRESHOLDColumn => columnALLOCATION_THRESHOLD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_NAMEColumn => columnANALYSIS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OPTIMIZER_SOLUTION_NAMEColumn => columnOPTIMIZER_SOLUTION_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOTAL_PRIORITY_VALUEColumn => columnTOTAL_PRIORITY_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsRow this[int index] => (SolutionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionsRowChangeEventHandler SolutionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionsRowChangeEventHandler SolutionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionsRowChangeEventHandler SolutionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionsRowChangeEventHandler SolutionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsDataTable()
		{
			base.TableName = "Solutions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionsDataTable(DataTable table)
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
		protected SolutionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionsRow(SolutionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsRow AddSolutionsRow(Guid SOLUTION_UID, Guid OPTIMIZER_SOLUTION_UID, Guid ANALYSIS_UID, string SOLUTION_NAME, string SOLUTION_DESCRIPTION, byte CONSTRAINT_TYPE, decimal CONSTRAINT_VALUE, Guid FRONTIER_UID, DateTime MOD_DATE, DateTime CREATED_DATE, Guid CREATED_BY_RES_UID, Guid LAST_UPDATED_BY_RES_UID, string CREATED_BY_RES_NAME, string LAST_UPDATED_BY_RES_NAME, byte HIRING_TYPE, bool OPT_ENF_SCHEDULING_CONS, bool OPT_ENF_PROJ_DEP, byte RATE_TABLE, double ALLOCATION_THRESHOLD, string ANALYSIS_NAME, string OPTIMIZER_SOLUTION_NAME, decimal TOTAL_PRIORITY_VALUE)
		{
			SolutionsRow solutionsRow = (SolutionsRow)NewRow();
			object[] itemArray = new object[22]
			{
				SOLUTION_UID, OPTIMIZER_SOLUTION_UID, ANALYSIS_UID, SOLUTION_NAME, SOLUTION_DESCRIPTION, CONSTRAINT_TYPE, CONSTRAINT_VALUE, FRONTIER_UID, MOD_DATE, CREATED_DATE,
				CREATED_BY_RES_UID, LAST_UPDATED_BY_RES_UID, CREATED_BY_RES_NAME, LAST_UPDATED_BY_RES_NAME, HIRING_TYPE, OPT_ENF_SCHEDULING_CONS, OPT_ENF_PROJ_DEP, RATE_TABLE, ALLOCATION_THRESHOLD, ANALYSIS_NAME,
				OPTIMIZER_SOLUTION_NAME, TOTAL_PRIORITY_VALUE
			};
			solutionsRow.ItemArray = itemArray;
			base.Rows.Add(solutionsRow);
			return solutionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsRow FindBySOLUTION_UID(Guid SOLUTION_UID)
		{
			return (SolutionsRow)base.Rows.Find(new object[1] { SOLUTION_UID });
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
			SolutionsDataTable solutionsDataTable = (SolutionsDataTable)base.Clone();
			solutionsDataTable.InitVars();
			return solutionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnOPTIMIZER_SOLUTION_UID = base.Columns["OPTIMIZER_SOLUTION_UID"];
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnSOLUTION_NAME = base.Columns["SOLUTION_NAME"];
			columnSOLUTION_DESCRIPTION = base.Columns["SOLUTION_DESCRIPTION"];
			columnCONSTRAINT_TYPE = base.Columns["CONSTRAINT_TYPE"];
			columnCONSTRAINT_VALUE = base.Columns["CONSTRAINT_VALUE"];
			columnFRONTIER_UID = base.Columns["FRONTIER_UID"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnCREATED_BY_RES_UID = base.Columns["CREATED_BY_RES_UID"];
			columnLAST_UPDATED_BY_RES_UID = base.Columns["LAST_UPDATED_BY_RES_UID"];
			columnCREATED_BY_RES_NAME = base.Columns["CREATED_BY_RES_NAME"];
			columnLAST_UPDATED_BY_RES_NAME = base.Columns["LAST_UPDATED_BY_RES_NAME"];
			columnHIRING_TYPE = base.Columns["HIRING_TYPE"];
			columnOPT_ENF_SCHEDULING_CONS = base.Columns["OPT_ENF_SCHEDULING_CONS"];
			columnOPT_ENF_PROJ_DEP = base.Columns["OPT_ENF_PROJ_DEP"];
			columnRATE_TABLE = base.Columns["RATE_TABLE"];
			columnALLOCATION_THRESHOLD = base.Columns["ALLOCATION_THRESHOLD"];
			columnANALYSIS_NAME = base.Columns["ANALYSIS_NAME"];
			columnOPTIMIZER_SOLUTION_NAME = base.Columns["OPTIMIZER_SOLUTION_NAME"];
			columnTOTAL_PRIORITY_VALUE = base.Columns["TOTAL_PRIORITY_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnOPTIMIZER_SOLUTION_UID = new DataColumn("OPTIMIZER_SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnOPTIMIZER_SOLUTION_UID);
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnSOLUTION_NAME = new DataColumn("SOLUTION_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_NAME);
			columnSOLUTION_DESCRIPTION = new DataColumn("SOLUTION_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_DESCRIPTION);
			columnCONSTRAINT_TYPE = new DataColumn("CONSTRAINT_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnCONSTRAINT_TYPE);
			columnCONSTRAINT_VALUE = new DataColumn("CONSTRAINT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCONSTRAINT_VALUE);
			columnFRONTIER_UID = new DataColumn("FRONTIER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFRONTIER_UID);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnCREATED_BY_RES_UID = new DataColumn("CREATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCREATED_BY_RES_UID);
			columnLAST_UPDATED_BY_RES_UID = new DataColumn("LAST_UPDATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLAST_UPDATED_BY_RES_UID);
			columnCREATED_BY_RES_NAME = new DataColumn("CREATED_BY_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCREATED_BY_RES_NAME);
			columnLAST_UPDATED_BY_RES_NAME = new DataColumn("LAST_UPDATED_BY_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLAST_UPDATED_BY_RES_NAME);
			columnHIRING_TYPE = new DataColumn("HIRING_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnHIRING_TYPE);
			columnOPT_ENF_SCHEDULING_CONS = new DataColumn("OPT_ENF_SCHEDULING_CONS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnOPT_ENF_SCHEDULING_CONS);
			columnOPT_ENF_PROJ_DEP = new DataColumn("OPT_ENF_PROJ_DEP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnOPT_ENF_PROJ_DEP);
			columnRATE_TABLE = new DataColumn("RATE_TABLE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnRATE_TABLE);
			columnALLOCATION_THRESHOLD = new DataColumn("ALLOCATION_THRESHOLD", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnALLOCATION_THRESHOLD);
			columnANALYSIS_NAME = new DataColumn("ANALYSIS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_NAME);
			columnOPTIMIZER_SOLUTION_NAME = new DataColumn("OPTIMIZER_SOLUTION_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnOPTIMIZER_SOLUTION_NAME);
			columnTOTAL_PRIORITY_VALUE = new DataColumn("TOTAL_PRIORITY_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTOTAL_PRIORITY_VALUE);
			base.Constraints.Add(new UniqueConstraint("PK_Solutions", new DataColumn[1] { columnSOLUTION_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnSOLUTION_UID.Unique = true;
			columnOPTIMIZER_SOLUTION_UID.AllowDBNull = false;
			columnANALYSIS_UID.AllowDBNull = false;
			columnSOLUTION_NAME.AllowDBNull = false;
			columnCONSTRAINT_TYPE.AllowDBNull = false;
			columnCONSTRAINT_VALUE.AllowDBNull = false;
			columnCREATED_BY_RES_NAME.ReadOnly = true;
			columnLAST_UPDATED_BY_RES_NAME.ReadOnly = true;
			columnHIRING_TYPE.AllowDBNull = false;
			columnOPT_ENF_SCHEDULING_CONS.AllowDBNull = false;
			columnOPT_ENF_PROJ_DEP.AllowDBNull = false;
			columnRATE_TABLE.AllowDBNull = false;
			columnALLOCATION_THRESHOLD.AllowDBNull = false;
			columnALLOCATION_THRESHOLD.DefaultValue = 1.0;
			columnANALYSIS_NAME.ReadOnly = true;
			columnOPTIMIZER_SOLUTION_NAME.ReadOnly = true;
			columnTOTAL_PRIORITY_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsRow NewSolutionsRow()
		{
			return (SolutionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionsRowChanged != null)
			{
				this.SolutionsRowChanged(this, new SolutionsRowChangeEvent((SolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionsRowChanging != null)
			{
				this.SolutionsRowChanging(this, new SolutionsRowChangeEvent((SolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionsRowDeleted != null)
			{
				this.SolutionsRowDeleted(this, new SolutionsRowChangeEvent((SolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionsRowDeleting != null)
			{
				this.SolutionsRowDeleting(this, new SolutionsRowChangeEvent((SolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionsRow(SolutionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PlannerSolutionDataSet plannerSolutionDataSet = new PlannerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = plannerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = plannerSolutionDataSet.GetSchemaSerializable();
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
	public class SolutionResHiredDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSOLUTION_UID;

		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnSTART_DATE;

		private DataColumn columnDURATION;

		private DataColumn columnRESOURCE_COST;

		private DataColumn columnRESOURCE_WORK;

		private DataColumn columnRES_HIRE_UID;

		private DataColumn columnROLE_NAME;

		private DataColumn columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_UIDColumn => columnSOLUTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn START_DATEColumn => columnSTART_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DURATIONColumn => columnDURATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESOURCE_COSTColumn => columnRESOURCE_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESOURCE_WORKColumn => columnRESOURCE_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HIRE_UIDColumn => columnRES_HIRE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ROLE_NAMEColumn => columnROLE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionResHiredRow this[int index] => (SolutionResHiredRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionResHiredRowChangeEventHandler SolutionResHiredRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionResHiredRowChangeEventHandler SolutionResHiredRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionResHiredRowChangeEventHandler SolutionResHiredRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionResHiredRowChangeEventHandler SolutionResHiredRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionResHiredDataTable()
		{
			base.TableName = "SolutionResHired";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionResHiredDataTable(DataTable table)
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
		protected SolutionResHiredDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionResHiredRow(SolutionResHiredRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionResHiredRow AddSolutionResHiredRow(SolutionsRow parentSolutionsRowByFK_Solutions_SolutionResHired, Guid LT_STRUCT_UID, Guid CUSTOM_FIELD_UID, Guid PROJ_UID, DateTime START_DATE, int DURATION, decimal RESOURCE_COST, decimal RESOURCE_WORK, Guid RES_HIRE_UID, string ROLE_NAME, string PROJ_NAME)
		{
			SolutionResHiredRow solutionResHiredRow = (SolutionResHiredRow)NewRow();
			object[] array = new object[11]
			{
				null, LT_STRUCT_UID, CUSTOM_FIELD_UID, PROJ_UID, START_DATE, DURATION, RESOURCE_COST, RESOURCE_WORK, RES_HIRE_UID, ROLE_NAME,
				PROJ_NAME
			};
			if (parentSolutionsRowByFK_Solutions_SolutionResHired != null)
			{
				array[0] = parentSolutionsRowByFK_Solutions_SolutionResHired[0];
			}
			solutionResHiredRow.ItemArray = array;
			base.Rows.Add(solutionResHiredRow);
			return solutionResHiredRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionResHiredRow FindByRES_HIRE_UID(Guid RES_HIRE_UID)
		{
			return (SolutionResHiredRow)base.Rows.Find(new object[1] { RES_HIRE_UID });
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
			SolutionResHiredDataTable solutionResHiredDataTable = (SolutionResHiredDataTable)base.Clone();
			solutionResHiredDataTable.InitVars();
			return solutionResHiredDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionResHiredDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnSTART_DATE = base.Columns["START_DATE"];
			columnDURATION = base.Columns["DURATION"];
			columnRESOURCE_COST = base.Columns["RESOURCE_COST"];
			columnRESOURCE_WORK = base.Columns["RESOURCE_WORK"];
			columnRES_HIRE_UID = base.Columns["RES_HIRE_UID"];
			columnROLE_NAME = base.Columns["ROLE_NAME"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnSTART_DATE = new DataColumn("START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSTART_DATE);
			columnDURATION = new DataColumn("DURATION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDURATION);
			columnRESOURCE_COST = new DataColumn("RESOURCE_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnRESOURCE_COST);
			columnRESOURCE_WORK = new DataColumn("RESOURCE_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnRESOURCE_WORK);
			columnRES_HIRE_UID = new DataColumn("RES_HIRE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_HIRE_UID);
			columnROLE_NAME = new DataColumn("ROLE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnROLE_NAME);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			base.Constraints.Add(new UniqueConstraint("PK_SolutionResHired", new DataColumn[1] { columnRES_HIRE_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnSOLUTION_UID.ReadOnly = true;
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.ReadOnly = true;
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.ReadOnly = true;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.ReadOnly = true;
			columnSTART_DATE.AllowDBNull = false;
			columnSTART_DATE.ReadOnly = true;
			columnDURATION.AllowDBNull = false;
			columnDURATION.ReadOnly = true;
			columnRESOURCE_COST.AllowDBNull = false;
			columnRESOURCE_COST.ReadOnly = true;
			columnRESOURCE_WORK.AllowDBNull = false;
			columnRESOURCE_WORK.ReadOnly = true;
			columnRES_HIRE_UID.AllowDBNull = false;
			columnRES_HIRE_UID.ReadOnly = true;
			columnRES_HIRE_UID.Unique = true;
			columnROLE_NAME.ReadOnly = true;
			columnPROJ_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionResHiredRow NewSolutionResHiredRow()
		{
			return (SolutionResHiredRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionResHiredRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionResHiredRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionResHiredRowChanged != null)
			{
				this.SolutionResHiredRowChanged(this, new SolutionResHiredRowChangeEvent((SolutionResHiredRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionResHiredRowChanging != null)
			{
				this.SolutionResHiredRowChanging(this, new SolutionResHiredRowChangeEvent((SolutionResHiredRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionResHiredRowDeleted != null)
			{
				this.SolutionResHiredRowDeleted(this, new SolutionResHiredRowChangeEvent((SolutionResHiredRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionResHiredRowDeleting != null)
			{
				this.SolutionResHiredRowDeleting(this, new SolutionResHiredRowChangeEvent((SolutionResHiredRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionResHiredRow(SolutionResHiredRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PlannerSolutionDataSet plannerSolutionDataSet = new PlannerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = plannerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionResHiredDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = plannerSolutionDataSet.GetSchemaSerializable();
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

		private DataColumn columnNEW_START_DATE;

		private DataColumn columnFORCE_STATUS;

		private DataColumn columnSTATUS;

		private DataColumn columnRESOURCE_COST;

		private DataColumn columnRESOURCE_WORK;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPRIORITY;

		private DataColumn columnABSOLUTE_PRIORITY;

		private DataColumn columnDURATION;

		private DataColumn columnSNET;

		private DataColumn columnFNLT;

		private DataColumn columnLOCKED;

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
		public DataColumn NEW_START_DATEColumn => columnNEW_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FORCE_STATUSColumn => columnFORCE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STATUSColumn => columnSTATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESOURCE_COSTColumn => columnRESOURCE_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESOURCE_WORKColumn => columnRESOURCE_WORK;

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
		public DataColumn DURATIONColumn => columnDURATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SNETColumn => columnSNET;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FNLTColumn => columnFNLT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LOCKEDColumn => columnLOCKED;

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
		public SolutionProjectsRow AddSolutionProjectsRow(SolutionsRow parentSolutionsRowByFK_Solutions_SolutionProjects, Guid PROJ_UID, DateTime NEW_START_DATE, byte FORCE_STATUS, byte STATUS, decimal RESOURCE_COST, decimal RESOURCE_WORK, string PROJ_NAME, double PRIORITY, double ABSOLUTE_PRIORITY, int DURATION, DateTime SNET, DateTime FNLT, byte LOCKED, Guid FORCE_ALIAS_LT_STRUCT_UID, string FORCE_ALIAS_LT_VALUE_FULL)
		{
			SolutionProjectsRow solutionProjectsRow = (SolutionProjectsRow)NewRow();
			object[] array = new object[16]
			{
				null, PROJ_UID, NEW_START_DATE, FORCE_STATUS, STATUS, RESOURCE_COST, RESOURCE_WORK, PROJ_NAME, PRIORITY, ABSOLUTE_PRIORITY,
				DURATION, SNET, FNLT, LOCKED, FORCE_ALIAS_LT_STRUCT_UID, FORCE_ALIAS_LT_VALUE_FULL
			};
			if (parentSolutionsRowByFK_Solutions_SolutionProjects != null)
			{
				array[0] = parentSolutionsRowByFK_Solutions_SolutionProjects[0];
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
			columnNEW_START_DATE = base.Columns["NEW_START_DATE"];
			columnFORCE_STATUS = base.Columns["FORCE_STATUS"];
			columnSTATUS = base.Columns["STATUS"];
			columnRESOURCE_COST = base.Columns["RESOURCE_COST"];
			columnRESOURCE_WORK = base.Columns["RESOURCE_WORK"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPRIORITY = base.Columns["PRIORITY"];
			columnABSOLUTE_PRIORITY = base.Columns["ABSOLUTE_PRIORITY"];
			columnDURATION = base.Columns["DURATION"];
			columnSNET = base.Columns["SNET"];
			columnFNLT = base.Columns["FNLT"];
			columnLOCKED = base.Columns["LOCKED"];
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
			columnNEW_START_DATE = new DataColumn("NEW_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnNEW_START_DATE);
			columnFORCE_STATUS = new DataColumn("FORCE_STATUS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFORCE_STATUS);
			columnSTATUS = new DataColumn("STATUS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnSTATUS);
			columnRESOURCE_COST = new DataColumn("RESOURCE_COST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnRESOURCE_COST);
			columnRESOURCE_WORK = new DataColumn("RESOURCE_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnRESOURCE_WORK);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPRIORITY = new DataColumn("PRIORITY", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPRIORITY);
			columnABSOLUTE_PRIORITY = new DataColumn("ABSOLUTE_PRIORITY", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnABSOLUTE_PRIORITY);
			columnDURATION = new DataColumn("DURATION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDURATION);
			columnSNET = new DataColumn("SNET", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSNET);
			columnFNLT = new DataColumn("FNLT", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnFNLT);
			columnLOCKED = new DataColumn("LOCKED", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnLOCKED);
			columnFORCE_ALIAS_LT_STRUCT_UID = new DataColumn("FORCE_ALIAS_LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFORCE_ALIAS_LT_STRUCT_UID);
			columnFORCE_ALIAS_LT_VALUE_FULL = new DataColumn("FORCE_ALIAS_LT_VALUE_FULL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFORCE_ALIAS_LT_VALUE_FULL);
			base.Constraints.Add(new UniqueConstraint("PK_SolutionProjects", new DataColumn[2] { columnSOLUTION_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnNEW_START_DATE.AllowDBNull = false;
			columnFORCE_STATUS.AllowDBNull = false;
			columnPROJ_NAME.ReadOnly = true;
			columnPRIORITY.ReadOnly = true;
			columnABSOLUTE_PRIORITY.ReadOnly = true;
			columnDURATION.ReadOnly = true;
			columnSNET.ReadOnly = true;
			columnFNLT.ReadOnly = true;
			columnLOCKED.AllowDBNull = false;
			columnLOCKED.ReadOnly = true;
			columnLOCKED.DefaultValue = (byte)0;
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
			PlannerSolutionDataSet plannerSolutionDataSet = new PlannerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = plannerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionProjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = plannerSolutionDataSet.GetSchemaSerializable();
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
	public class SolutionProjectRequirementsByRoleDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSOLUTION_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnSTART_DATE;

		private DataColumn columnADDITIONAL_WORK;

		private DataColumn columnREQUIREMENT_UID;

		private DataColumn columnROLE_NAME;

		private DataColumn columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SOLUTION_UIDColumn => columnSOLUTION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn START_DATEColumn => columnSTART_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ADDITIONAL_WORKColumn => columnADDITIONAL_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REQUIREMENT_UIDColumn => columnREQUIREMENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ROLE_NAMEColumn => columnROLE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectRequirementsByRoleRow this[int index] => (SolutionProjectRequirementsByRoleRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionProjectRequirementsByRoleRowChangeEventHandler SolutionProjectRequirementsByRoleRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionProjectRequirementsByRoleRowChangeEventHandler SolutionProjectRequirementsByRoleRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionProjectRequirementsByRoleRowChangeEventHandler SolutionProjectRequirementsByRoleRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event SolutionProjectRequirementsByRoleRowChangeEventHandler SolutionProjectRequirementsByRoleRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectRequirementsByRoleDataTable()
		{
			base.TableName = "SolutionProjectRequirementsByRole";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionProjectRequirementsByRoleDataTable(DataTable table)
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
		protected SolutionProjectRequirementsByRoleDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddSolutionProjectRequirementsByRoleRow(SolutionProjectRequirementsByRoleRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectRequirementsByRoleRow AddSolutionProjectRequirementsByRoleRow(SolutionsRow parentSolutionsRowByFK_Solutions_SolutionProjectRequirementsByRole, Guid PROJ_UID, Guid CUSTOM_FIELD_UID, Guid LT_STRUCT_UID, DateTime START_DATE, decimal ADDITIONAL_WORK, Guid REQUIREMENT_UID, string ROLE_NAME, string PROJ_NAME)
		{
			SolutionProjectRequirementsByRoleRow solutionProjectRequirementsByRoleRow = (SolutionProjectRequirementsByRoleRow)NewRow();
			object[] array = new object[9] { null, PROJ_UID, CUSTOM_FIELD_UID, LT_STRUCT_UID, START_DATE, ADDITIONAL_WORK, REQUIREMENT_UID, ROLE_NAME, PROJ_NAME };
			if (parentSolutionsRowByFK_Solutions_SolutionProjectRequirementsByRole != null)
			{
				array[0] = parentSolutionsRowByFK_Solutions_SolutionProjectRequirementsByRole[0];
			}
			solutionProjectRequirementsByRoleRow.ItemArray = array;
			base.Rows.Add(solutionProjectRequirementsByRoleRow);
			return solutionProjectRequirementsByRoleRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectRequirementsByRoleRow FindByREQUIREMENT_UID(Guid REQUIREMENT_UID)
		{
			return (SolutionProjectRequirementsByRoleRow)base.Rows.Find(new object[1] { REQUIREMENT_UID });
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
			SolutionProjectRequirementsByRoleDataTable solutionProjectRequirementsByRoleDataTable = (SolutionProjectRequirementsByRoleDataTable)base.Clone();
			solutionProjectRequirementsByRoleDataTable.InitVars();
			return solutionProjectRequirementsByRoleDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new SolutionProjectRequirementsByRoleDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnSTART_DATE = base.Columns["START_DATE"];
			columnADDITIONAL_WORK = base.Columns["ADDITIONAL_WORK"];
			columnREQUIREMENT_UID = base.Columns["REQUIREMENT_UID"];
			columnROLE_NAME = base.Columns["ROLE_NAME"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnSTART_DATE = new DataColumn("START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSTART_DATE);
			columnADDITIONAL_WORK = new DataColumn("ADDITIONAL_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnADDITIONAL_WORK);
			columnREQUIREMENT_UID = new DataColumn("REQUIREMENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnREQUIREMENT_UID);
			columnROLE_NAME = new DataColumn("ROLE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnROLE_NAME);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			base.Constraints.Add(new UniqueConstraint("PK_SolutionProjectRequirementsByRole", new DataColumn[1] { columnREQUIREMENT_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnSOLUTION_UID.ReadOnly = true;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.ReadOnly = true;
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.ReadOnly = true;
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.ReadOnly = true;
			columnSTART_DATE.AllowDBNull = false;
			columnSTART_DATE.ReadOnly = true;
			columnADDITIONAL_WORK.AllowDBNull = false;
			columnREQUIREMENT_UID.AllowDBNull = false;
			columnREQUIREMENT_UID.ReadOnly = true;
			columnREQUIREMENT_UID.Unique = true;
			columnROLE_NAME.ReadOnly = true;
			columnPROJ_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectRequirementsByRoleRow NewSolutionProjectRequirementsByRoleRow()
		{
			return (SolutionProjectRequirementsByRoleRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SolutionProjectRequirementsByRoleRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SolutionProjectRequirementsByRoleRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.SolutionProjectRequirementsByRoleRowChanged != null)
			{
				this.SolutionProjectRequirementsByRoleRowChanged(this, new SolutionProjectRequirementsByRoleRowChangeEvent((SolutionProjectRequirementsByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.SolutionProjectRequirementsByRoleRowChanging != null)
			{
				this.SolutionProjectRequirementsByRoleRowChanging(this, new SolutionProjectRequirementsByRoleRowChangeEvent((SolutionProjectRequirementsByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.SolutionProjectRequirementsByRoleRowDeleted != null)
			{
				this.SolutionProjectRequirementsByRoleRowDeleted(this, new SolutionProjectRequirementsByRoleRowChangeEvent((SolutionProjectRequirementsByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.SolutionProjectRequirementsByRoleRowDeleting != null)
			{
				this.SolutionProjectRequirementsByRoleRowDeleting(this, new SolutionProjectRequirementsByRoleRowChangeEvent((SolutionProjectRequirementsByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSolutionProjectRequirementsByRoleRow(SolutionProjectRequirementsByRoleRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PlannerSolutionDataSet plannerSolutionDataSet = new PlannerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = plannerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionProjectRequirementsByRoleDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = plannerSolutionDataSet.GetSchemaSerializable();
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
		public SolutionEfficientFrontierRow AddSolutionEfficientFrontierRow(SolutionsRow parentSolutionsRowByFK_Solutions_SolutionEfficientFrontier, Guid ANALYSIS_UID, Guid POINT_UID, decimal X_VALUE, decimal Y_VALUE)
		{
			SolutionEfficientFrontierRow solutionEfficientFrontierRow = (SolutionEfficientFrontierRow)NewRow();
			object[] array = new object[5] { null, ANALYSIS_UID, POINT_UID, X_VALUE, Y_VALUE };
			if (parentSolutionsRowByFK_Solutions_SolutionEfficientFrontier != null)
			{
				array[0] = parentSolutionsRowByFK_Solutions_SolutionEfficientFrontier[7];
			}
			solutionEfficientFrontierRow.ItemArray = array;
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
			PlannerSolutionDataSet plannerSolutionDataSet = new PlannerSolutionDataSet();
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
			xmlSchemaAttribute.FixedValue = plannerSolutionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SolutionEfficientFrontierDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = plannerSolutionDataSet.GetSchemaSerializable();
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

	public class SolutionsRow : DataRow
	{
		private SolutionsDataTable tableSolutions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolutions.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolutions.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid OPTIMIZER_SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolutions.OPTIMIZER_SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolutions.OPTIMIZER_SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableSolutions.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableSolutions.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SOLUTION_NAME
		{
			get
			{
				return (string)base[tableSolutions.SOLUTION_NAMEColumn];
			}
			set
			{
				base[tableSolutions.SOLUTION_NAMEColumn] = value;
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
					return (string)base[tableSolutions.SOLUTION_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SOLUTION_DESCRIPTION' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.SOLUTION_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte CONSTRAINT_TYPE
		{
			get
			{
				return (byte)base[tableSolutions.CONSTRAINT_TYPEColumn];
			}
			set
			{
				base[tableSolutions.CONSTRAINT_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal CONSTRAINT_VALUE
		{
			get
			{
				return (decimal)base[tableSolutions.CONSTRAINT_VALUEColumn];
			}
			set
			{
				base[tableSolutions.CONSTRAINT_VALUEColumn] = value;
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
					return (Guid)base[tableSolutions.FRONTIER_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FRONTIER_UID' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.FRONTIER_UIDColumn] = value;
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
					return (DateTime)base[tableSolutions.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.MOD_DATEColumn] = value;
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
					return (DateTime)base[tableSolutions.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.CREATED_DATEColumn] = value;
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
					return (Guid)base[tableSolutions.CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_UID' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.CREATED_BY_RES_UIDColumn] = value;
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
					return (Guid)base[tableSolutions.LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_UID' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.LAST_UPDATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tableSolutions.CREATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_NAME' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.CREATED_BY_RES_NAMEColumn] = value;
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
					return (string)base[tableSolutions.LAST_UPDATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_NAME' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.LAST_UPDATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte HIRING_TYPE
		{
			get
			{
				return (byte)base[tableSolutions.HIRING_TYPEColumn];
			}
			set
			{
				base[tableSolutions.HIRING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool OPT_ENF_SCHEDULING_CONS
		{
			get
			{
				return (bool)base[tableSolutions.OPT_ENF_SCHEDULING_CONSColumn];
			}
			set
			{
				base[tableSolutions.OPT_ENF_SCHEDULING_CONSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool OPT_ENF_PROJ_DEP
		{
			get
			{
				return (bool)base[tableSolutions.OPT_ENF_PROJ_DEPColumn];
			}
			set
			{
				base[tableSolutions.OPT_ENF_PROJ_DEPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte RATE_TABLE
		{
			get
			{
				return (byte)base[tableSolutions.RATE_TABLEColumn];
			}
			set
			{
				base[tableSolutions.RATE_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ALLOCATION_THRESHOLD
		{
			get
			{
				return (double)base[tableSolutions.ALLOCATION_THRESHOLDColumn];
			}
			set
			{
				base[tableSolutions.ALLOCATION_THRESHOLDColumn] = value;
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
					return (string)base[tableSolutions.ANALYSIS_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ANALYSIS_NAME' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.ANALYSIS_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string OPTIMIZER_SOLUTION_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSolutions.OPTIMIZER_SOLUTION_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OPTIMIZER_SOLUTION_NAME' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.OPTIMIZER_SOLUTION_NAMEColumn] = value;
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
					return (decimal)base[tableSolutions.TOTAL_PRIORITY_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TOTAL_PRIORITY_VALUE' in table 'Solutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutions.TOTAL_PRIORITY_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolutions = (SolutionsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSOLUTION_DESCRIPTIONNull()
		{
			return IsNull(tableSolutions.SOLUTION_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSOLUTION_DESCRIPTIONNull()
		{
			base[tableSolutions.SOLUTION_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFRONTIER_UIDNull()
		{
			return IsNull(tableSolutions.FRONTIER_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFRONTIER_UIDNull()
		{
			base[tableSolutions.FRONTIER_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableSolutions.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableSolutions.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableSolutions.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableSolutions.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_UIDNull()
		{
			return IsNull(tableSolutions.CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_UIDNull()
		{
			base[tableSolutions.CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tableSolutions.LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_UIDNull()
		{
			base[tableSolutions.LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_NAMENull()
		{
			return IsNull(tableSolutions.CREATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_NAMENull()
		{
			base[tableSolutions.CREATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_NAMENull()
		{
			return IsNull(tableSolutions.LAST_UPDATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_NAMENull()
		{
			base[tableSolutions.LAST_UPDATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsANALYSIS_NAMENull()
		{
			return IsNull(tableSolutions.ANALYSIS_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetANALYSIS_NAMENull()
		{
			base[tableSolutions.ANALYSIS_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOPTIMIZER_SOLUTION_NAMENull()
		{
			return IsNull(tableSolutions.OPTIMIZER_SOLUTION_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOPTIMIZER_SOLUTION_NAMENull()
		{
			base[tableSolutions.OPTIMIZER_SOLUTION_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOTAL_PRIORITY_VALUENull()
		{
			return IsNull(tableSolutions.TOTAL_PRIORITY_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOTAL_PRIORITY_VALUENull()
		{
			base[tableSolutions.TOTAL_PRIORITY_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectRequirementsByRoleRow[] GetSolutionProjectRequirementsByRoleRows()
		{
			if (base.Table.ChildRelations["FK_Solutions_SolutionProjectRequirementsByRole"] == null)
			{
				return new SolutionProjectRequirementsByRoleRow[0];
			}
			return (SolutionProjectRequirementsByRoleRow[])GetChildRows(base.Table.ChildRelations["FK_Solutions_SolutionProjectRequirementsByRole"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectsRow[] GetSolutionProjectsRows()
		{
			if (base.Table.ChildRelations["FK_Solutions_SolutionProjects"] == null)
			{
				return new SolutionProjectsRow[0];
			}
			return (SolutionProjectsRow[])GetChildRows(base.Table.ChildRelations["FK_Solutions_SolutionProjects"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionResHiredRow[] GetSolutionResHiredRows()
		{
			if (base.Table.ChildRelations["FK_Solutions_SolutionResHired"] == null)
			{
				return new SolutionResHiredRow[0];
			}
			return (SolutionResHiredRow[])GetChildRows(base.Table.ChildRelations["FK_Solutions_SolutionResHired"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionEfficientFrontierRow[] GetSolutionEfficientFrontierRows()
		{
			if (base.Table.ChildRelations["FK_Solutions_SolutionEfficientFrontier"] == null)
			{
				return new SolutionEfficientFrontierRow[0];
			}
			return (SolutionEfficientFrontierRow[])GetChildRows(base.Table.ChildRelations["FK_Solutions_SolutionEfficientFrontier"]);
		}
	}

	public class SolutionResHiredRow : DataRow
	{
		private SolutionResHiredDataTable tableSolutionResHired;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolutionResHired.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolutionResHired.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableSolutionResHired.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableSolutionResHired.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableSolutionResHired.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableSolutionResHired.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableSolutionResHired.PROJ_UIDColumn];
			}
			set
			{
				base[tableSolutionResHired.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime START_DATE
		{
			get
			{
				return (DateTime)base[tableSolutionResHired.START_DATEColumn];
			}
			set
			{
				base[tableSolutionResHired.START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DURATION
		{
			get
			{
				return (int)base[tableSolutionResHired.DURATIONColumn];
			}
			set
			{
				base[tableSolutionResHired.DURATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal RESOURCE_COST
		{
			get
			{
				return (decimal)base[tableSolutionResHired.RESOURCE_COSTColumn];
			}
			set
			{
				base[tableSolutionResHired.RESOURCE_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal RESOURCE_WORK
		{
			get
			{
				return (decimal)base[tableSolutionResHired.RESOURCE_WORKColumn];
			}
			set
			{
				base[tableSolutionResHired.RESOURCE_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_HIRE_UID
		{
			get
			{
				return (Guid)base[tableSolutionResHired.RES_HIRE_UIDColumn];
			}
			set
			{
				base[tableSolutionResHired.RES_HIRE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ROLE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSolutionResHired.ROLE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ROLE_NAME' in table 'SolutionResHired' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionResHired.ROLE_NAMEColumn] = value;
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
					return (string)base[tableSolutionResHired.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'SolutionResHired' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionResHired.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsRow SolutionsRow
		{
			get
			{
				return (SolutionsRow)GetParentRow(base.Table.ParentRelations["FK_Solutions_SolutionResHired"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Solutions_SolutionResHired"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionResHiredRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolutionResHired = (SolutionResHiredDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsROLE_NAMENull()
		{
			return IsNull(tableSolutionResHired.ROLE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetROLE_NAMENull()
		{
			base[tableSolutionResHired.ROLE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableSolutionResHired.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableSolutionResHired.PROJ_NAMEColumn] = Convert.DBNull;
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
		public DateTime NEW_START_DATE
		{
			get
			{
				return (DateTime)base[tableSolutionProjects.NEW_START_DATEColumn];
			}
			set
			{
				base[tableSolutionProjects.NEW_START_DATEColumn] = value;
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
		public decimal RESOURCE_COST
		{
			get
			{
				try
				{
					return (decimal)base[tableSolutionProjects.RESOURCE_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESOURCE_COST' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.RESOURCE_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal RESOURCE_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableSolutionProjects.RESOURCE_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESOURCE_WORK' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.RESOURCE_WORKColumn] = value;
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
		public int DURATION
		{
			get
			{
				try
				{
					return (int)base[tableSolutionProjects.DURATIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DURATION' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.DURATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SNET
		{
			get
			{
				try
				{
					return (DateTime)base[tableSolutionProjects.SNETColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SNET' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.SNETColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime FNLT
		{
			get
			{
				try
				{
					return (DateTime)base[tableSolutionProjects.FNLTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FNLT' in table 'SolutionProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjects.FNLTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte LOCKED
		{
			get
			{
				return (byte)base[tableSolutionProjects.LOCKEDColumn];
			}
			set
			{
				base[tableSolutionProjects.LOCKEDColumn] = value;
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
		public SolutionsRow SolutionsRow
		{
			get
			{
				return (SolutionsRow)GetParentRow(base.Table.ParentRelations["FK_Solutions_SolutionProjects"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Solutions_SolutionProjects"]);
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
		public bool IsRESOURCE_COSTNull()
		{
			return IsNull(tableSolutionProjects.RESOURCE_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESOURCE_COSTNull()
		{
			base[tableSolutionProjects.RESOURCE_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESOURCE_WORKNull()
		{
			return IsNull(tableSolutionProjects.RESOURCE_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESOURCE_WORKNull()
		{
			base[tableSolutionProjects.RESOURCE_WORKColumn] = Convert.DBNull;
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
		public bool IsDURATIONNull()
		{
			return IsNull(tableSolutionProjects.DURATIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDURATIONNull()
		{
			base[tableSolutionProjects.DURATIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSNETNull()
		{
			return IsNull(tableSolutionProjects.SNETColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSNETNull()
		{
			base[tableSolutionProjects.SNETColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFNLTNull()
		{
			return IsNull(tableSolutionProjects.FNLTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFNLTNull()
		{
			base[tableSolutionProjects.FNLTColumn] = Convert.DBNull;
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
	}

	public class SolutionProjectRequirementsByRoleRow : DataRow
	{
		private SolutionProjectRequirementsByRoleDataTable tableSolutionProjectRequirementsByRole;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableSolutionProjectRequirementsByRole.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableSolutionProjectRequirementsByRole.PROJ_UIDColumn];
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableSolutionProjectRequirementsByRole.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableSolutionProjectRequirementsByRole.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime START_DATE
		{
			get
			{
				return (DateTime)base[tableSolutionProjectRequirementsByRole.START_DATEColumn];
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ADDITIONAL_WORK
		{
			get
			{
				return (decimal)base[tableSolutionProjectRequirementsByRole.ADDITIONAL_WORKColumn];
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.ADDITIONAL_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid REQUIREMENT_UID
		{
			get
			{
				return (Guid)base[tableSolutionProjectRequirementsByRole.REQUIREMENT_UIDColumn];
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.REQUIREMENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ROLE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableSolutionProjectRequirementsByRole.ROLE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ROLE_NAME' in table 'SolutionProjectRequirementsByRole' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.ROLE_NAMEColumn] = value;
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
					return (string)base[tableSolutionProjectRequirementsByRole.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'SolutionProjectRequirementsByRole' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableSolutionProjectRequirementsByRole.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsRow SolutionsRow
		{
			get
			{
				return (SolutionsRow)GetParentRow(base.Table.ParentRelations["FK_Solutions_SolutionProjectRequirementsByRole"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Solutions_SolutionProjectRequirementsByRole"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal SolutionProjectRequirementsByRoleRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSolutionProjectRequirementsByRole = (SolutionProjectRequirementsByRoleDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsROLE_NAMENull()
		{
			return IsNull(tableSolutionProjectRequirementsByRole.ROLE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetROLE_NAMENull()
		{
			base[tableSolutionProjectRequirementsByRole.ROLE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableSolutionProjectRequirementsByRole.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableSolutionProjectRequirementsByRole.PROJ_NAMEColumn] = Convert.DBNull;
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
		public SolutionsRow SolutionsRow
		{
			get
			{
				return (SolutionsRow)GetParentRow(base.Table.ParentRelations["FK_Solutions_SolutionEfficientFrontier"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Solutions_SolutionEfficientFrontier"]);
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
	public class SolutionsRowChangeEvent : EventArgs
	{
		private SolutionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionsRowChangeEvent(SolutionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class SolutionResHiredRowChangeEvent : EventArgs
	{
		private SolutionResHiredRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionResHiredRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionResHiredRowChangeEvent(SolutionResHiredRow row, DataRowAction action)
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
	public class SolutionProjectRequirementsByRoleRowChangeEvent : EventArgs
	{
		private SolutionProjectRequirementsByRoleRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectRequirementsByRoleRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public SolutionProjectRequirementsByRoleRowChangeEvent(SolutionProjectRequirementsByRoleRow row, DataRowAction action)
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

	private SolutionsDataTable tableSolutions;

	private SolutionResHiredDataTable tableSolutionResHired;

	private SolutionProjectsDataTable tableSolutionProjects;

	private SolutionProjectRequirementsByRoleDataTable tableSolutionProjectRequirementsByRole;

	private SolutionEfficientFrontierDataTable tableSolutionEfficientFrontier;

	private DataRelation relationFK_Solutions_SolutionResHired;

	private DataRelation relationFK_Solutions_SolutionProjects;

	private DataRelation relationFK_Solutions_SolutionProjectRequirementsByRole;

	private DataRelation relationFK_Solutions_SolutionEfficientFrontier;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionsDataTable Solutions => tableSolutions;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionResHiredDataTable SolutionResHired => tableSolutionResHired;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionProjectsDataTable SolutionProjects => tableSolutionProjects;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public SolutionProjectRequirementsByRoleDataTable SolutionProjectRequirementsByRole => tableSolutionProjectRequirementsByRole;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionResHired, "CUSTOM_FIELD_UID", "PROJ_NAME", "DURATION", "RES_HIRE_UID", "SOLUTION_UID", "ROLE_NAME", "RESOURCE_WORK", "START_DATE", "PROJ_UID", "LT_STRUCT_UID", "RESOURCE_COST");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Solutions, "ANALYSIS_NAME", "CREATED_DATE", "CREATED_BY_RES_UID", "SOLUTION_UID", "OPTIMIZER_SOLUTION_NAME", "CONSTRAINT_TYPE", "ALLOCATION_THRESHOLD", "OPT_ENF_PROJ_DEP", "LAST_UPDATED_BY_RES_NAME", "ANALYSIS_UID", "HIRING_TYPE", "LAST_UPDATED_BY_RES_UID", "TOTAL_PRIORITY_VALUE", "RATE_TABLE", "SOLUTION_DESCRIPTION", "FRONTIER_UID", "OPTIMIZER_SOLUTION_UID", "SOLUTION_NAME", "MOD_DATE", "OPT_ENF_SCHEDULING_CONS", "CONSTRAINT_VALUE", "CREATED_BY_RES_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionProjectRequirementsByRole, "CUSTOM_FIELD_UID", "PROJ_NAME", "REQUIREMENT_UID", "SOLUTION_UID", "ROLE_NAME", "START_DATE", "ADDITIONAL_WORK", "PROJ_UID", "LT_STRUCT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionProjects, "PROJ_NAME", "FNLT", "STATUS", "SOLUTION_UID", "FORCE_ALIAS_LT_STRUCT_UID", "RESOURCE_WORK", "NEW_START_DATE", "DURATION", "FORCE_ALIAS_LT_VALUE_FULL", "FORCE_STATUS", "ABSOLUTE_PRIORITY", "PRIORITY", "PROJ_UID", "SNET", "RESOURCE_COST", "LOCKED");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(SolutionEfficientFrontier, "POINT_UID", "ANALYSIS_UID", "Y_VALUE", "X_VALUE", "FRONTIER_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PlannerSolutionDataSet()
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
	protected PlannerSolutionDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Solutions"] != null)
			{
				base.Tables.Add(new SolutionsDataTable(dataSet.Tables["Solutions"]));
			}
			if (dataSet.Tables["SolutionResHired"] != null)
			{
				base.Tables.Add(new SolutionResHiredDataTable(dataSet.Tables["SolutionResHired"]));
			}
			if (dataSet.Tables["SolutionProjects"] != null)
			{
				base.Tables.Add(new SolutionProjectsDataTable(dataSet.Tables["SolutionProjects"]));
			}
			if (dataSet.Tables["SolutionProjectRequirementsByRole"] != null)
			{
				base.Tables.Add(new SolutionProjectRequirementsByRoleDataTable(dataSet.Tables["SolutionProjectRequirementsByRole"]));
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
		PlannerSolutionDataSet plannerSolutionDataSet = (PlannerSolutionDataSet)base.Clone();
		plannerSolutionDataSet.InitVars();
		plannerSolutionDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return plannerSolutionDataSet;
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
			if (dataSet.Tables["Solutions"] != null)
			{
				base.Tables.Add(new SolutionsDataTable(dataSet.Tables["Solutions"]));
			}
			if (dataSet.Tables["SolutionResHired"] != null)
			{
				base.Tables.Add(new SolutionResHiredDataTable(dataSet.Tables["SolutionResHired"]));
			}
			if (dataSet.Tables["SolutionProjects"] != null)
			{
				base.Tables.Add(new SolutionProjectsDataTable(dataSet.Tables["SolutionProjects"]));
			}
			if (dataSet.Tables["SolutionProjectRequirementsByRole"] != null)
			{
				base.Tables.Add(new SolutionProjectRequirementsByRoleDataTable(dataSet.Tables["SolutionProjectRequirementsByRole"]));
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
		tableSolutions = (SolutionsDataTable)base.Tables["Solutions"];
		if (initTable && tableSolutions != null)
		{
			tableSolutions.InitVars();
		}
		tableSolutionResHired = (SolutionResHiredDataTable)base.Tables["SolutionResHired"];
		if (initTable && tableSolutionResHired != null)
		{
			tableSolutionResHired.InitVars();
		}
		tableSolutionProjects = (SolutionProjectsDataTable)base.Tables["SolutionProjects"];
		if (initTable && tableSolutionProjects != null)
		{
			tableSolutionProjects.InitVars();
		}
		tableSolutionProjectRequirementsByRole = (SolutionProjectRequirementsByRoleDataTable)base.Tables["SolutionProjectRequirementsByRole"];
		if (initTable && tableSolutionProjectRequirementsByRole != null)
		{
			tableSolutionProjectRequirementsByRole.InitVars();
		}
		tableSolutionEfficientFrontier = (SolutionEfficientFrontierDataTable)base.Tables["SolutionEfficientFrontier"];
		if (initTable && tableSolutionEfficientFrontier != null)
		{
			tableSolutionEfficientFrontier.InitVars();
		}
		relationFK_Solutions_SolutionResHired = Relations["FK_Solutions_SolutionResHired"];
		relationFK_Solutions_SolutionProjects = Relations["FK_Solutions_SolutionProjects"];
		relationFK_Solutions_SolutionProjectRequirementsByRole = Relations["FK_Solutions_SolutionProjectRequirementsByRole"];
		relationFK_Solutions_SolutionEfficientFrontier = Relations["FK_Solutions_SolutionEfficientFrontier"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "PlannerSolutionDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PlannerSolutionDataSet";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSolutions = new SolutionsDataTable();
		base.Tables.Add(tableSolutions);
		tableSolutionResHired = new SolutionResHiredDataTable();
		base.Tables.Add(tableSolutionResHired);
		tableSolutionProjects = new SolutionProjectsDataTable();
		base.Tables.Add(tableSolutionProjects);
		tableSolutionProjectRequirementsByRole = new SolutionProjectRequirementsByRoleDataTable();
		base.Tables.Add(tableSolutionProjectRequirementsByRole);
		tableSolutionEfficientFrontier = new SolutionEfficientFrontierDataTable();
		base.Tables.Add(tableSolutionEfficientFrontier);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_Solutions_SolutionResHired", new DataColumn[1] { tableSolutions.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionResHired.SOLUTION_UIDColumn });
		tableSolutionResHired.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Solutions_SolutionProjects", new DataColumn[1] { tableSolutions.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionProjects.SOLUTION_UIDColumn });
		tableSolutionProjects.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Solutions_SolutionProjectRequirementsByRole", new DataColumn[1] { tableSolutions.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionProjectRequirementsByRole.SOLUTION_UIDColumn });
		tableSolutionProjectRequirementsByRole.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		relationFK_Solutions_SolutionResHired = new DataRelation("FK_Solutions_SolutionResHired", new DataColumn[1] { tableSolutions.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionResHired.SOLUTION_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Solutions_SolutionResHired);
		relationFK_Solutions_SolutionProjects = new DataRelation("FK_Solutions_SolutionProjects", new DataColumn[1] { tableSolutions.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionProjects.SOLUTION_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Solutions_SolutionProjects);
		relationFK_Solutions_SolutionProjectRequirementsByRole = new DataRelation("FK_Solutions_SolutionProjectRequirementsByRole", new DataColumn[1] { tableSolutions.SOLUTION_UIDColumn }, new DataColumn[1] { tableSolutionProjectRequirementsByRole.SOLUTION_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Solutions_SolutionProjectRequirementsByRole);
		relationFK_Solutions_SolutionEfficientFrontier = new DataRelation("FK_Solutions_SolutionEfficientFrontier", new DataColumn[1] { tableSolutions.FRONTIER_UIDColumn }, new DataColumn[1] { tableSolutionEfficientFrontier.FRONTIER_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Solutions_SolutionEfficientFrontier);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSolutions()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeSolutionResHired()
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
	private bool ShouldSerializeSolutionProjectRequirementsByRole()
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
		PlannerSolutionDataSet plannerSolutionDataSet = new PlannerSolutionDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = plannerSolutionDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = plannerSolutionDataSet.GetSchemaSerializable();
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
