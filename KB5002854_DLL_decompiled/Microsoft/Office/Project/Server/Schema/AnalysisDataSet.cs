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
[XmlRoot("AnalysisDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class AnalysisDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisRowChangeEventHandler(object sender, AnalysisRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisProjectsRowChangeEventHandler(object sender, AnalysisProjectsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisPriorityDataRowChangeEventHandler(object sender, AnalysisPriorityDataRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisProjectImpactRowChangeEventHandler(object sender, AnalysisProjectImpactRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisOptimizerSolutionsRowChangeEventHandler(object sender, AnalysisOptimizerSolutionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisPlannerSolutionsRowChangeEventHandler(object sender, AnalysisPlannerSolutionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisRemainingCapacityByRoleRowChangeEventHandler(object sender, AnalysisRemainingCapacityByRoleRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisRoleRatesRowChangeEventHandler(object sender, AnalysisRoleRatesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AnalysisProjectRequirementsByRoleRowChangeEventHandler(object sender, AnalysisProjectRequirementsByRoleRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AnalysisDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnANALYSIS_NAME;

		private DataColumn columnANALYSIS_DESCRIPTION;

		private DataColumn columnANALYSIS_TYPE;

		private DataColumn columnDEPARTMENT_UID;

		private DataColumn columnDEPARTMENT_NAME;

		private DataColumn columnPRIORITIZATION_TYPE;

		private DataColumn columnPRIORITIZATION_UID;

		private DataColumn columnPROJECT_IMPACT_CF_UID;

		private DataColumn columnPROJECT_IMPACT_CF_NAME;

		private DataColumn columnHARD_CONSTRAINT_CF_UID;

		private DataColumn columnHARD_CONSTRAINT_CF_NAME;

		private DataColumn columnHORIZON_START_DATE;

		private DataColumn columnHORIZON_END_DATE;

		private DataColumn columnROLE_CUSTOM_FIELD_UID;

		private DataColumn columnTIME_SCALE;

		private DataColumn columnFILTER_RESOURCES_BY_DEP;

		private DataColumn columnFILTER_RESOURCES_BY_RBS;

		private DataColumn columnFILTER_RESOURCES_RBS_VAL;

		private DataColumn columnFILTER_RESOURCES_RBS_NAME;

		private DataColumn columnUSE_ALT_PROJ_DATES_FOR_RES_PLAN;

		private DataColumn columnALT_PROJ_START_DATE_CF_UID;

		private DataColumn columnALT_PROJ_END_DATE_CF_UID;

		private DataColumn columnBOOKING_TYPE;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnLAST_UPDATED_BY_RES_UID;

		private DataColumn columnLAST_UPDATED_BY_RES_NAME;

		private DataColumn columnCREATED_BY_RES_UID;

		private DataColumn columnCREATED_BY_RES_NAME;

		private DataColumn columnFORCE_IN_ALIAS_LT_UID;

		private DataColumn columnFORCE_OUT_ALIAS_LT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_NAMEColumn => columnANALYSIS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_DESCRIPTIONColumn => columnANALYSIS_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_TYPEColumn => columnANALYSIS_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPARTMENT_UIDColumn => columnDEPARTMENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPARTMENT_NAMEColumn => columnDEPARTMENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_TYPEColumn => columnPRIORITIZATION_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIORITIZATION_UIDColumn => columnPRIORITIZATION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_IMPACT_CF_UIDColumn => columnPROJECT_IMPACT_CF_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_IMPACT_CF_NAMEColumn => columnPROJECT_IMPACT_CF_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn HARD_CONSTRAINT_CF_UIDColumn => columnHARD_CONSTRAINT_CF_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn HARD_CONSTRAINT_CF_NAMEColumn => columnHARD_CONSTRAINT_CF_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn HORIZON_START_DATEColumn => columnHORIZON_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn HORIZON_END_DATEColumn => columnHORIZON_END_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ROLE_CUSTOM_FIELD_UIDColumn => columnROLE_CUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TIME_SCALEColumn => columnTIME_SCALE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FILTER_RESOURCES_BY_DEPColumn => columnFILTER_RESOURCES_BY_DEP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FILTER_RESOURCES_BY_RBSColumn => columnFILTER_RESOURCES_BY_RBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FILTER_RESOURCES_RBS_VALColumn => columnFILTER_RESOURCES_RBS_VAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FILTER_RESOURCES_RBS_NAMEColumn => columnFILTER_RESOURCES_RBS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn USE_ALT_PROJ_DATES_FOR_RES_PLANColumn => columnUSE_ALT_PROJ_DATES_FOR_RES_PLAN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ALT_PROJ_START_DATE_CF_UIDColumn => columnALT_PROJ_START_DATE_CF_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ALT_PROJ_END_DATE_CF_UIDColumn => columnALT_PROJ_END_DATE_CF_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BOOKING_TYPEColumn => columnBOOKING_TYPE;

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
		public DataColumn FORCE_IN_ALIAS_LT_UIDColumn => columnFORCE_IN_ALIAS_LT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FORCE_OUT_ALIAS_LT_UIDColumn => columnFORCE_OUT_ALIAS_LT_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow this[int index] => (AnalysisRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRowChangeEventHandler AnalysisRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRowChangeEventHandler AnalysisRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRowChangeEventHandler AnalysisRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRowChangeEventHandler AnalysisRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisDataTable()
		{
			base.TableName = "Analysis";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisDataTable(DataTable table)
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
		protected AnalysisDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisRow(AnalysisRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow AddAnalysisRow(Guid ANALYSIS_UID, string ANALYSIS_NAME, string ANALYSIS_DESCRIPTION, int ANALYSIS_TYPE, Guid DEPARTMENT_UID, string DEPARTMENT_NAME, int PRIORITIZATION_TYPE, Guid PRIORITIZATION_UID, Guid PROJECT_IMPACT_CF_UID, string PROJECT_IMPACT_CF_NAME, Guid HARD_CONSTRAINT_CF_UID, string HARD_CONSTRAINT_CF_NAME, DateTime HORIZON_START_DATE, DateTime HORIZON_END_DATE, Guid ROLE_CUSTOM_FIELD_UID, byte TIME_SCALE, bool FILTER_RESOURCES_BY_DEP, bool FILTER_RESOURCES_BY_RBS, Guid FILTER_RESOURCES_RBS_VAL, string FILTER_RESOURCES_RBS_NAME, bool USE_ALT_PROJ_DATES_FOR_RES_PLAN, Guid ALT_PROJ_START_DATE_CF_UID, Guid ALT_PROJ_END_DATE_CF_UID, int BOOKING_TYPE, DateTime CREATED_DATE, DateTime MOD_DATE, Guid LAST_UPDATED_BY_RES_UID, string LAST_UPDATED_BY_RES_NAME, Guid CREATED_BY_RES_UID, string CREATED_BY_RES_NAME, Guid FORCE_IN_ALIAS_LT_UID, Guid FORCE_OUT_ALIAS_LT_UID)
		{
			AnalysisRow analysisRow = (AnalysisRow)NewRow();
			object[] itemArray = new object[32]
			{
				ANALYSIS_UID, ANALYSIS_NAME, ANALYSIS_DESCRIPTION, ANALYSIS_TYPE, DEPARTMENT_UID, DEPARTMENT_NAME, PRIORITIZATION_TYPE, PRIORITIZATION_UID, PROJECT_IMPACT_CF_UID, PROJECT_IMPACT_CF_NAME,
				HARD_CONSTRAINT_CF_UID, HARD_CONSTRAINT_CF_NAME, HORIZON_START_DATE, HORIZON_END_DATE, ROLE_CUSTOM_FIELD_UID, TIME_SCALE, FILTER_RESOURCES_BY_DEP, FILTER_RESOURCES_BY_RBS, FILTER_RESOURCES_RBS_VAL, FILTER_RESOURCES_RBS_NAME,
				USE_ALT_PROJ_DATES_FOR_RES_PLAN, ALT_PROJ_START_DATE_CF_UID, ALT_PROJ_END_DATE_CF_UID, BOOKING_TYPE, CREATED_DATE, MOD_DATE, LAST_UPDATED_BY_RES_UID, LAST_UPDATED_BY_RES_NAME, CREATED_BY_RES_UID, CREATED_BY_RES_NAME,
				FORCE_IN_ALIAS_LT_UID, FORCE_OUT_ALIAS_LT_UID
			};
			analysisRow.ItemArray = itemArray;
			base.Rows.Add(analysisRow);
			return analysisRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow FindByANALYSIS_UID(Guid ANALYSIS_UID)
		{
			return (AnalysisRow)base.Rows.Find(new object[1] { ANALYSIS_UID });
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
			AnalysisDataTable analysisDataTable = (AnalysisDataTable)base.Clone();
			analysisDataTable.InitVars();
			return analysisDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnANALYSIS_NAME = base.Columns["ANALYSIS_NAME"];
			columnANALYSIS_DESCRIPTION = base.Columns["ANALYSIS_DESCRIPTION"];
			columnANALYSIS_TYPE = base.Columns["ANALYSIS_TYPE"];
			columnDEPARTMENT_UID = base.Columns["DEPARTMENT_UID"];
			columnDEPARTMENT_NAME = base.Columns["DEPARTMENT_NAME"];
			columnPRIORITIZATION_TYPE = base.Columns["PRIORITIZATION_TYPE"];
			columnPRIORITIZATION_UID = base.Columns["PRIORITIZATION_UID"];
			columnPROJECT_IMPACT_CF_UID = base.Columns["PROJECT_IMPACT_CF_UID"];
			columnPROJECT_IMPACT_CF_NAME = base.Columns["PROJECT_IMPACT_CF_NAME"];
			columnHARD_CONSTRAINT_CF_UID = base.Columns["HARD_CONSTRAINT_CF_UID"];
			columnHARD_CONSTRAINT_CF_NAME = base.Columns["HARD_CONSTRAINT_CF_NAME"];
			columnHORIZON_START_DATE = base.Columns["HORIZON_START_DATE"];
			columnHORIZON_END_DATE = base.Columns["HORIZON_END_DATE"];
			columnROLE_CUSTOM_FIELD_UID = base.Columns["ROLE_CUSTOM_FIELD_UID"];
			columnTIME_SCALE = base.Columns["TIME_SCALE"];
			columnFILTER_RESOURCES_BY_DEP = base.Columns["FILTER_RESOURCES_BY_DEP"];
			columnFILTER_RESOURCES_BY_RBS = base.Columns["FILTER_RESOURCES_BY_RBS"];
			columnFILTER_RESOURCES_RBS_VAL = base.Columns["FILTER_RESOURCES_RBS_VAL"];
			columnFILTER_RESOURCES_RBS_NAME = base.Columns["FILTER_RESOURCES_RBS_NAME"];
			columnUSE_ALT_PROJ_DATES_FOR_RES_PLAN = base.Columns["USE_ALT_PROJ_DATES_FOR_RES_PLAN"];
			columnALT_PROJ_START_DATE_CF_UID = base.Columns["ALT_PROJ_START_DATE_CF_UID"];
			columnALT_PROJ_END_DATE_CF_UID = base.Columns["ALT_PROJ_END_DATE_CF_UID"];
			columnBOOKING_TYPE = base.Columns["BOOKING_TYPE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnLAST_UPDATED_BY_RES_UID = base.Columns["LAST_UPDATED_BY_RES_UID"];
			columnLAST_UPDATED_BY_RES_NAME = base.Columns["LAST_UPDATED_BY_RES_NAME"];
			columnCREATED_BY_RES_UID = base.Columns["CREATED_BY_RES_UID"];
			columnCREATED_BY_RES_NAME = base.Columns["CREATED_BY_RES_NAME"];
			columnFORCE_IN_ALIAS_LT_UID = base.Columns["FORCE_IN_ALIAS_LT_UID"];
			columnFORCE_OUT_ALIAS_LT_UID = base.Columns["FORCE_OUT_ALIAS_LT_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnANALYSIS_NAME = new DataColumn("ANALYSIS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_NAME);
			columnANALYSIS_DESCRIPTION = new DataColumn("ANALYSIS_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_DESCRIPTION);
			columnANALYSIS_TYPE = new DataColumn("ANALYSIS_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_TYPE);
			columnDEPARTMENT_UID = new DataColumn("DEPARTMENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDEPARTMENT_UID);
			columnDEPARTMENT_NAME = new DataColumn("DEPARTMENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDEPARTMENT_NAME);
			columnPRIORITIZATION_TYPE = new DataColumn("PRIORITIZATION_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_TYPE);
			columnPRIORITIZATION_UID = new DataColumn("PRIORITIZATION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIORITIZATION_UID);
			columnPROJECT_IMPACT_CF_UID = new DataColumn("PROJECT_IMPACT_CF_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_IMPACT_CF_UID);
			columnPROJECT_IMPACT_CF_NAME = new DataColumn("PROJECT_IMPACT_CF_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_IMPACT_CF_NAME);
			columnHARD_CONSTRAINT_CF_UID = new DataColumn("HARD_CONSTRAINT_CF_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnHARD_CONSTRAINT_CF_UID);
			columnHARD_CONSTRAINT_CF_NAME = new DataColumn("HARD_CONSTRAINT_CF_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnHARD_CONSTRAINT_CF_NAME);
			columnHORIZON_START_DATE = new DataColumn("HORIZON_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnHORIZON_START_DATE);
			columnHORIZON_END_DATE = new DataColumn("HORIZON_END_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnHORIZON_END_DATE);
			columnROLE_CUSTOM_FIELD_UID = new DataColumn("ROLE_CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnROLE_CUSTOM_FIELD_UID);
			columnTIME_SCALE = new DataColumn("TIME_SCALE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTIME_SCALE);
			columnFILTER_RESOURCES_BY_DEP = new DataColumn("FILTER_RESOURCES_BY_DEP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFILTER_RESOURCES_BY_DEP);
			columnFILTER_RESOURCES_BY_RBS = new DataColumn("FILTER_RESOURCES_BY_RBS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFILTER_RESOURCES_BY_RBS);
			columnFILTER_RESOURCES_RBS_VAL = new DataColumn("FILTER_RESOURCES_RBS_VAL", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFILTER_RESOURCES_RBS_VAL);
			columnFILTER_RESOURCES_RBS_NAME = new DataColumn("FILTER_RESOURCES_RBS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFILTER_RESOURCES_RBS_NAME);
			columnUSE_ALT_PROJ_DATES_FOR_RES_PLAN = new DataColumn("USE_ALT_PROJ_DATES_FOR_RES_PLAN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnUSE_ALT_PROJ_DATES_FOR_RES_PLAN);
			columnALT_PROJ_START_DATE_CF_UID = new DataColumn("ALT_PROJ_START_DATE_CF_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnALT_PROJ_START_DATE_CF_UID);
			columnALT_PROJ_END_DATE_CF_UID = new DataColumn("ALT_PROJ_END_DATE_CF_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnALT_PROJ_END_DATE_CF_UID);
			columnBOOKING_TYPE = new DataColumn("BOOKING_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnBOOKING_TYPE);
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
			columnFORCE_IN_ALIAS_LT_UID = new DataColumn("FORCE_IN_ALIAS_LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFORCE_IN_ALIAS_LT_UID);
			columnFORCE_OUT_ALIAS_LT_UID = new DataColumn("FORCE_OUT_ALIAS_LT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFORCE_OUT_ALIAS_LT_UID);
			base.Constraints.Add(new UniqueConstraint("Analysis_Constraint1", new DataColumn[1] { columnANALYSIS_UID }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnANALYSIS_UID.Unique = true;
			columnANALYSIS_NAME.AllowDBNull = false;
			columnANALYSIS_TYPE.AllowDBNull = false;
			columnDEPARTMENT_NAME.ReadOnly = true;
			columnPRIORITIZATION_TYPE.AllowDBNull = false;
			columnPROJECT_IMPACT_CF_NAME.ReadOnly = true;
			columnHARD_CONSTRAINT_CF_UID.AllowDBNull = false;
			columnHARD_CONSTRAINT_CF_NAME.ReadOnly = true;
			columnTIME_SCALE.AllowDBNull = false;
			columnTIME_SCALE.DefaultValue = (byte)0;
			columnFILTER_RESOURCES_BY_DEP.DefaultValue = false;
			columnFILTER_RESOURCES_BY_RBS.DefaultValue = false;
			columnFILTER_RESOURCES_RBS_NAME.ReadOnly = true;
			columnUSE_ALT_PROJ_DATES_FOR_RES_PLAN.DefaultValue = false;
			columnBOOKING_TYPE.AllowDBNull = false;
			columnBOOKING_TYPE.DefaultValue = 0;
			columnLAST_UPDATED_BY_RES_NAME.ReadOnly = true;
			columnCREATED_BY_RES_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow NewAnalysisRow()
		{
			return (AnalysisRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisRowChanged != null)
			{
				this.AnalysisRowChanged(this, new AnalysisRowChangeEvent((AnalysisRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisRowChanging != null)
			{
				this.AnalysisRowChanging(this, new AnalysisRowChangeEvent((AnalysisRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisRowDeleted != null)
			{
				this.AnalysisRowDeleted(this, new AnalysisRowChangeEvent((AnalysisRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisRowDeleting != null)
			{
				this.AnalysisRowDeleting(this, new AnalysisRowChangeEvent((AnalysisRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisRow(AnalysisRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
	public class AnalysisProjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPRIORITY;

		private DataColumn columnABSOLUTE_PRIORITY;

		private DataColumn columnORIGINAL_START_DATE;

		private DataColumn columnORIGINAL_END_DATE;

		private DataColumn columnSTART_DATE;

		private DataColumn columnDURATION;

		private DataColumn columnSNET;

		private DataColumn columnFNLT;

		private DataColumn columnLOCKED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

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
		public DataColumn ORIGINAL_START_DATEColumn => columnORIGINAL_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ORIGINAL_END_DATEColumn => columnORIGINAL_END_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn START_DATEColumn => columnSTART_DATE;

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

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsRow this[int index] => (AnalysisProjectsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectsRowChangeEventHandler AnalysisProjectsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectsRowChangeEventHandler AnalysisProjectsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectsRowChangeEventHandler AnalysisProjectsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectsRowChangeEventHandler AnalysisProjectsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsDataTable()
		{
			base.TableName = "AnalysisProjects";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisProjectsDataTable(DataTable table)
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
		protected AnalysisProjectsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisProjectsRow(AnalysisProjectsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsRow AddAnalysisProjectsRow(AnalysisRow parentAnalysisRowByFK_Analysis_AnalysisProjects, Guid PROJ_UID, string PROJ_NAME, double PRIORITY, double ABSOLUTE_PRIORITY, DateTime ORIGINAL_START_DATE, DateTime ORIGINAL_END_DATE, DateTime START_DATE, int DURATION, DateTime SNET, DateTime FNLT, byte LOCKED)
		{
			AnalysisProjectsRow analysisProjectsRow = (AnalysisProjectsRow)NewRow();
			object[] array = new object[12]
			{
				null, PROJ_UID, PROJ_NAME, PRIORITY, ABSOLUTE_PRIORITY, ORIGINAL_START_DATE, ORIGINAL_END_DATE, START_DATE, DURATION, SNET,
				FNLT, LOCKED
			};
			if (parentAnalysisRowByFK_Analysis_AnalysisProjects != null)
			{
				array[0] = parentAnalysisRowByFK_Analysis_AnalysisProjects[0];
			}
			analysisProjectsRow.ItemArray = array;
			base.Rows.Add(analysisProjectsRow);
			return analysisProjectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsRow FindByANALYSIS_UIDPROJ_UID(Guid ANALYSIS_UID, Guid PROJ_UID)
		{
			return (AnalysisProjectsRow)base.Rows.Find(new object[2] { ANALYSIS_UID, PROJ_UID });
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
			AnalysisProjectsDataTable analysisProjectsDataTable = (AnalysisProjectsDataTable)base.Clone();
			analysisProjectsDataTable.InitVars();
			return analysisProjectsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisProjectsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPRIORITY = base.Columns["PRIORITY"];
			columnABSOLUTE_PRIORITY = base.Columns["ABSOLUTE_PRIORITY"];
			columnORIGINAL_START_DATE = base.Columns["ORIGINAL_START_DATE"];
			columnORIGINAL_END_DATE = base.Columns["ORIGINAL_END_DATE"];
			columnSTART_DATE = base.Columns["START_DATE"];
			columnDURATION = base.Columns["DURATION"];
			columnSNET = base.Columns["SNET"];
			columnFNLT = base.Columns["FNLT"];
			columnLOCKED = base.Columns["LOCKED"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPRIORITY = new DataColumn("PRIORITY", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPRIORITY);
			columnABSOLUTE_PRIORITY = new DataColumn("ABSOLUTE_PRIORITY", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnABSOLUTE_PRIORITY);
			columnORIGINAL_START_DATE = new DataColumn("ORIGINAL_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnORIGINAL_START_DATE);
			columnORIGINAL_END_DATE = new DataColumn("ORIGINAL_END_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnORIGINAL_END_DATE);
			columnSTART_DATE = new DataColumn("START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSTART_DATE);
			columnDURATION = new DataColumn("DURATION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDURATION);
			columnSNET = new DataColumn("SNET", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSNET);
			columnFNLT = new DataColumn("FNLT", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnFNLT);
			columnLOCKED = new DataColumn("LOCKED", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnLOCKED);
			base.Constraints.Add(new UniqueConstraint("AnalysisProjects_Constraint1", new DataColumn[2] { columnANALYSIS_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_NAME.ReadOnly = true;
			columnDURATION.AllowDBNull = false;
			columnDURATION.DefaultValue = 0;
			columnLOCKED.AllowDBNull = false;
			columnLOCKED.DefaultValue = (byte)0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsRow NewAnalysisProjectsRow()
		{
			return (AnalysisProjectsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisProjectsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisProjectsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisProjectsRowChanged != null)
			{
				this.AnalysisProjectsRowChanged(this, new AnalysisProjectsRowChangeEvent((AnalysisProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisProjectsRowChanging != null)
			{
				this.AnalysisProjectsRowChanging(this, new AnalysisProjectsRowChangeEvent((AnalysisProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisProjectsRowDeleted != null)
			{
				this.AnalysisProjectsRowDeleted(this, new AnalysisProjectsRowChangeEvent((AnalysisProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisProjectsRowDeleting != null)
			{
				this.AnalysisProjectsRowDeleting(this, new AnalysisProjectsRowChangeEvent((AnalysisProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisProjectsRow(AnalysisProjectsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisProjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
	public class AnalysisPriorityDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnWEIGHT;

		private DataColumn columnMIN_VALUE;

		private DataColumn columnMAX_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WEIGHTColumn => columnWEIGHT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MIN_VALUEColumn => columnMIN_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MAX_VALUEColumn => columnMAX_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPriorityDataRow this[int index] => (AnalysisPriorityDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisPriorityDataRowChangeEventHandler AnalysisPriorityDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisPriorityDataRowChangeEventHandler AnalysisPriorityDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisPriorityDataRowChangeEventHandler AnalysisPriorityDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisPriorityDataRowChangeEventHandler AnalysisPriorityDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPriorityDataDataTable()
		{
			base.TableName = "AnalysisPriorityData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisPriorityDataDataTable(DataTable table)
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
		protected AnalysisPriorityDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisPriorityDataRow(AnalysisPriorityDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPriorityDataRow AddAnalysisPriorityDataRow(AnalysisRow parentAnalysisRowByFK_Analysis_AnalysisPriorityData, Guid MD_PROP_UID, string MD_PROP_NAME, double WEIGHT, decimal MIN_VALUE, decimal MAX_VALUE)
		{
			AnalysisPriorityDataRow analysisPriorityDataRow = (AnalysisPriorityDataRow)NewRow();
			object[] array = new object[6] { null, MD_PROP_UID, MD_PROP_NAME, WEIGHT, MIN_VALUE, MAX_VALUE };
			if (parentAnalysisRowByFK_Analysis_AnalysisPriorityData != null)
			{
				array[0] = parentAnalysisRowByFK_Analysis_AnalysisPriorityData[0];
			}
			analysisPriorityDataRow.ItemArray = array;
			base.Rows.Add(analysisPriorityDataRow);
			return analysisPriorityDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPriorityDataRow FindByANALYSIS_UIDMD_PROP_UID(Guid ANALYSIS_UID, Guid MD_PROP_UID)
		{
			return (AnalysisPriorityDataRow)base.Rows.Find(new object[2] { ANALYSIS_UID, MD_PROP_UID });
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
			AnalysisPriorityDataDataTable analysisPriorityDataDataTable = (AnalysisPriorityDataDataTable)base.Clone();
			analysisPriorityDataDataTable.InitVars();
			return analysisPriorityDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisPriorityDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnWEIGHT = base.Columns["WEIGHT"];
			columnMIN_VALUE = base.Columns["MIN_VALUE"];
			columnMAX_VALUE = base.Columns["MAX_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnWEIGHT = new DataColumn("WEIGHT", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnWEIGHT);
			columnMIN_VALUE = new DataColumn("MIN_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMIN_VALUE);
			columnMAX_VALUE = new DataColumn("MAX_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMAX_VALUE);
			base.Constraints.Add(new UniqueConstraint("AnalysisPriorityData_Constraint1", new DataColumn[2] { columnANALYSIS_UID, columnMD_PROP_UID }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnMD_PROP_NAME.ReadOnly = true;
			columnWEIGHT.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPriorityDataRow NewAnalysisPriorityDataRow()
		{
			return (AnalysisPriorityDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisPriorityDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisPriorityDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisPriorityDataRowChanged != null)
			{
				this.AnalysisPriorityDataRowChanged(this, new AnalysisPriorityDataRowChangeEvent((AnalysisPriorityDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisPriorityDataRowChanging != null)
			{
				this.AnalysisPriorityDataRowChanging(this, new AnalysisPriorityDataRowChangeEvent((AnalysisPriorityDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisPriorityDataRowDeleted != null)
			{
				this.AnalysisPriorityDataRowDeleted(this, new AnalysisPriorityDataRowChangeEvent((AnalysisPriorityDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisPriorityDataRowDeleting != null)
			{
				this.AnalysisPriorityDataRowDeleting(this, new AnalysisPriorityDataRowChangeEvent((AnalysisPriorityDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisPriorityDataRow(AnalysisPriorityDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisPriorityDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
	public class AnalysisProjectImpactDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnDRIVER_UID;

		private DataColumn columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DRIVER_UIDColumn => columnDRIVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectImpactRow this[int index] => (AnalysisProjectImpactRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectImpactRowChangeEventHandler AnalysisProjectImpactRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectImpactRowChangeEventHandler AnalysisProjectImpactRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectImpactRowChangeEventHandler AnalysisProjectImpactRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectImpactRowChangeEventHandler AnalysisProjectImpactRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectImpactDataTable()
		{
			base.TableName = "AnalysisProjectImpact";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisProjectImpactDataTable(DataTable table)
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
		protected AnalysisProjectImpactDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisProjectImpactRow(AnalysisProjectImpactRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectImpactRow AddAnalysisProjectImpactRow(Guid ANALYSIS_UID, Guid PROJ_UID, Guid DRIVER_UID, Guid LT_STRUCT_UID)
		{
			AnalysisProjectImpactRow analysisProjectImpactRow = (AnalysisProjectImpactRow)NewRow();
			object[] itemArray = new object[4] { ANALYSIS_UID, PROJ_UID, DRIVER_UID, LT_STRUCT_UID };
			analysisProjectImpactRow.ItemArray = itemArray;
			base.Rows.Add(analysisProjectImpactRow);
			return analysisProjectImpactRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectImpactRow FindByANALYSIS_UIDPROJ_UIDDRIVER_UID(Guid ANALYSIS_UID, Guid PROJ_UID, Guid DRIVER_UID)
		{
			return (AnalysisProjectImpactRow)base.Rows.Find(new object[3] { ANALYSIS_UID, PROJ_UID, DRIVER_UID });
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
			AnalysisProjectImpactDataTable analysisProjectImpactDataTable = (AnalysisProjectImpactDataTable)base.Clone();
			analysisProjectImpactDataTable.InitVars();
			return analysisProjectImpactDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisProjectImpactDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnDRIVER_UID = base.Columns["DRIVER_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnDRIVER_UID = new DataColumn("DRIVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDRIVER_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			base.Constraints.Add(new UniqueConstraint("AnalysisProjectImpact_Constraint1", new DataColumn[3] { columnANALYSIS_UID, columnPROJ_UID, columnDRIVER_UID }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnDRIVER_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectImpactRow NewAnalysisProjectImpactRow()
		{
			return (AnalysisProjectImpactRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisProjectImpactRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisProjectImpactRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisProjectImpactRowChanged != null)
			{
				this.AnalysisProjectImpactRowChanged(this, new AnalysisProjectImpactRowChangeEvent((AnalysisProjectImpactRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisProjectImpactRowChanging != null)
			{
				this.AnalysisProjectImpactRowChanging(this, new AnalysisProjectImpactRowChangeEvent((AnalysisProjectImpactRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisProjectImpactRowDeleted != null)
			{
				this.AnalysisProjectImpactRowDeleted(this, new AnalysisProjectImpactRowChangeEvent((AnalysisProjectImpactRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisProjectImpactRowDeleting != null)
			{
				this.AnalysisProjectImpactRowDeleting(this, new AnalysisProjectImpactRowChangeEvent((AnalysisProjectImpactRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisProjectImpactRow(AnalysisProjectImpactRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisProjectImpactDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
	public class AnalysisOptimizerSolutionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnSOLUTION_UID;

		private DataColumn columnSOLUTION_NAME;

		private DataColumn columnSOLUTION_DESCRIPTION;

		private DataColumn columnFRONTIER_UID;

		private DataColumn columnOPT_USE_DEPENDENCIES;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnLAST_UPDATED_BY_RES_UID;

		private DataColumn columnLAST_UPDATED_BY_RES_NAME;

		private DataColumn columnCREATED_BY_RES_UID;

		private DataColumn columnCREATED_BY_RES_NAME;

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

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisOptimizerSolutionsRow this[int index] => (AnalysisOptimizerSolutionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisOptimizerSolutionsRowChangeEventHandler AnalysisOptimizerSolutionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisOptimizerSolutionsRowChangeEventHandler AnalysisOptimizerSolutionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisOptimizerSolutionsRowChangeEventHandler AnalysisOptimizerSolutionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisOptimizerSolutionsRowChangeEventHandler AnalysisOptimizerSolutionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisOptimizerSolutionsDataTable()
		{
			base.TableName = "AnalysisOptimizerSolutions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisOptimizerSolutionsDataTable(DataTable table)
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
		protected AnalysisOptimizerSolutionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisOptimizerSolutionsRow(AnalysisOptimizerSolutionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisOptimizerSolutionsRow AddAnalysisOptimizerSolutionsRow(AnalysisRow parentAnalysisRowByFK_Analysis_AnalysisOptimizerSolutions, Guid SOLUTION_UID, string SOLUTION_NAME, string SOLUTION_DESCRIPTION, Guid FRONTIER_UID, bool OPT_USE_DEPENDENCIES, DateTime CREATED_DATE, DateTime MOD_DATE, Guid LAST_UPDATED_BY_RES_UID, string LAST_UPDATED_BY_RES_NAME, Guid CREATED_BY_RES_UID, string CREATED_BY_RES_NAME)
		{
			AnalysisOptimizerSolutionsRow analysisOptimizerSolutionsRow = (AnalysisOptimizerSolutionsRow)NewRow();
			object[] array = new object[12]
			{
				null, SOLUTION_UID, SOLUTION_NAME, SOLUTION_DESCRIPTION, FRONTIER_UID, OPT_USE_DEPENDENCIES, CREATED_DATE, MOD_DATE, LAST_UPDATED_BY_RES_UID, LAST_UPDATED_BY_RES_NAME,
				CREATED_BY_RES_UID, CREATED_BY_RES_NAME
			};
			if (parentAnalysisRowByFK_Analysis_AnalysisOptimizerSolutions != null)
			{
				array[0] = parentAnalysisRowByFK_Analysis_AnalysisOptimizerSolutions[0];
			}
			analysisOptimizerSolutionsRow.ItemArray = array;
			base.Rows.Add(analysisOptimizerSolutionsRow);
			return analysisOptimizerSolutionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisOptimizerSolutionsRow FindBySOLUTION_UID(Guid SOLUTION_UID)
		{
			return (AnalysisOptimizerSolutionsRow)base.Rows.Find(new object[1] { SOLUTION_UID });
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
			AnalysisOptimizerSolutionsDataTable analysisOptimizerSolutionsDataTable = (AnalysisOptimizerSolutionsDataTable)base.Clone();
			analysisOptimizerSolutionsDataTable.InitVars();
			return analysisOptimizerSolutionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisOptimizerSolutionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnSOLUTION_UID = base.Columns["SOLUTION_UID"];
			columnSOLUTION_NAME = base.Columns["SOLUTION_NAME"];
			columnSOLUTION_DESCRIPTION = base.Columns["SOLUTION_DESCRIPTION"];
			columnFRONTIER_UID = base.Columns["FRONTIER_UID"];
			columnOPT_USE_DEPENDENCIES = base.Columns["OPT_USE_DEPENDENCIES"];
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
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnSOLUTION_UID = new DataColumn("SOLUTION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_UID);
			columnSOLUTION_NAME = new DataColumn("SOLUTION_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_NAME);
			columnSOLUTION_DESCRIPTION = new DataColumn("SOLUTION_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSOLUTION_DESCRIPTION);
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
			base.Constraints.Add(new UniqueConstraint("AnalysisOptimizerSolutions_Constraint1", new DataColumn[1] { columnSOLUTION_UID }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnANALYSIS_UID.ReadOnly = true;
			columnSOLUTION_UID.AllowDBNull = false;
			columnSOLUTION_UID.ReadOnly = true;
			columnSOLUTION_UID.Unique = true;
			columnSOLUTION_NAME.AllowDBNull = false;
			columnSOLUTION_NAME.ReadOnly = true;
			columnSOLUTION_DESCRIPTION.ReadOnly = true;
			columnFRONTIER_UID.AllowDBNull = false;
			columnFRONTIER_UID.ReadOnly = true;
			columnOPT_USE_DEPENDENCIES.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnLAST_UPDATED_BY_RES_UID.ReadOnly = true;
			columnLAST_UPDATED_BY_RES_NAME.ReadOnly = true;
			columnCREATED_BY_RES_UID.ReadOnly = true;
			columnCREATED_BY_RES_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisOptimizerSolutionsRow NewAnalysisOptimizerSolutionsRow()
		{
			return (AnalysisOptimizerSolutionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisOptimizerSolutionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisOptimizerSolutionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisOptimizerSolutionsRowChanged != null)
			{
				this.AnalysisOptimizerSolutionsRowChanged(this, new AnalysisOptimizerSolutionsRowChangeEvent((AnalysisOptimizerSolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisOptimizerSolutionsRowChanging != null)
			{
				this.AnalysisOptimizerSolutionsRowChanging(this, new AnalysisOptimizerSolutionsRowChangeEvent((AnalysisOptimizerSolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisOptimizerSolutionsRowDeleted != null)
			{
				this.AnalysisOptimizerSolutionsRowDeleted(this, new AnalysisOptimizerSolutionsRowChangeEvent((AnalysisOptimizerSolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisOptimizerSolutionsRowDeleting != null)
			{
				this.AnalysisOptimizerSolutionsRowDeleting(this, new AnalysisOptimizerSolutionsRowChangeEvent((AnalysisOptimizerSolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisOptimizerSolutionsRow(AnalysisOptimizerSolutionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisOptimizerSolutionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
	public class AnalysisPlannerSolutionsDataTable : DataTable, IEnumerable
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

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPlannerSolutionsRow this[int index] => (AnalysisPlannerSolutionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisPlannerSolutionsRowChangeEventHandler AnalysisPlannerSolutionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisPlannerSolutionsRowChangeEventHandler AnalysisPlannerSolutionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisPlannerSolutionsRowChangeEventHandler AnalysisPlannerSolutionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisPlannerSolutionsRowChangeEventHandler AnalysisPlannerSolutionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPlannerSolutionsDataTable()
		{
			base.TableName = "AnalysisPlannerSolutions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisPlannerSolutionsDataTable(DataTable table)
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
		protected AnalysisPlannerSolutionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisPlannerSolutionsRow(AnalysisPlannerSolutionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPlannerSolutionsRow AddAnalysisPlannerSolutionsRow(Guid SOLUTION_UID, Guid OPTIMIZER_SOLUTION_UID, AnalysisRow parentAnalysisRowByFK_Analysis_AnalysisPlannerSolutions, string SOLUTION_NAME, string SOLUTION_DESCRIPTION, byte CONSTRAINT_TYPE, decimal CONSTRAINT_VALUE, Guid FRONTIER_UID, DateTime MOD_DATE, DateTime CREATED_DATE, Guid CREATED_BY_RES_UID, Guid LAST_UPDATED_BY_RES_UID, string CREATED_BY_RES_NAME, string LAST_UPDATED_BY_RES_NAME, byte HIRING_TYPE, bool OPT_ENF_SCHEDULING_CONS, bool OPT_ENF_PROJ_DEP, byte RATE_TABLE, double ALLOCATION_THRESHOLD)
		{
			AnalysisPlannerSolutionsRow analysisPlannerSolutionsRow = (AnalysisPlannerSolutionsRow)NewRow();
			object[] array = new object[19]
			{
				SOLUTION_UID, OPTIMIZER_SOLUTION_UID, null, SOLUTION_NAME, SOLUTION_DESCRIPTION, CONSTRAINT_TYPE, CONSTRAINT_VALUE, FRONTIER_UID, MOD_DATE, CREATED_DATE,
				CREATED_BY_RES_UID, LAST_UPDATED_BY_RES_UID, CREATED_BY_RES_NAME, LAST_UPDATED_BY_RES_NAME, HIRING_TYPE, OPT_ENF_SCHEDULING_CONS, OPT_ENF_PROJ_DEP, RATE_TABLE, ALLOCATION_THRESHOLD
			};
			if (parentAnalysisRowByFK_Analysis_AnalysisPlannerSolutions != null)
			{
				array[2] = parentAnalysisRowByFK_Analysis_AnalysisPlannerSolutions[0];
			}
			analysisPlannerSolutionsRow.ItemArray = array;
			base.Rows.Add(analysisPlannerSolutionsRow);
			return analysisPlannerSolutionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPlannerSolutionsRow FindBySOLUTION_UID(Guid SOLUTION_UID)
		{
			return (AnalysisPlannerSolutionsRow)base.Rows.Find(new object[1] { SOLUTION_UID });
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
			AnalysisPlannerSolutionsDataTable analysisPlannerSolutionsDataTable = (AnalysisPlannerSolutionsDataTable)base.Clone();
			analysisPlannerSolutionsDataTable.InitVars();
			return analysisPlannerSolutionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisPlannerSolutionsDataTable();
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
			base.Constraints.Add(new UniqueConstraint("AnalysisPlannerSolutions_Constraint1", new DataColumn[1] { columnSOLUTION_UID }, isPrimaryKey: true));
			columnSOLUTION_UID.AllowDBNull = false;
			columnSOLUTION_UID.ReadOnly = true;
			columnSOLUTION_UID.Unique = true;
			columnOPTIMIZER_SOLUTION_UID.AllowDBNull = false;
			columnOPTIMIZER_SOLUTION_UID.ReadOnly = true;
			columnANALYSIS_UID.AllowDBNull = false;
			columnANALYSIS_UID.ReadOnly = true;
			columnSOLUTION_NAME.AllowDBNull = false;
			columnSOLUTION_NAME.ReadOnly = true;
			columnSOLUTION_DESCRIPTION.ReadOnly = true;
			columnCONSTRAINT_TYPE.AllowDBNull = false;
			columnCONSTRAINT_TYPE.ReadOnly = true;
			columnCONSTRAINT_VALUE.AllowDBNull = false;
			columnCONSTRAINT_VALUE.ReadOnly = true;
			columnFRONTIER_UID.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnCREATED_BY_RES_UID.ReadOnly = true;
			columnLAST_UPDATED_BY_RES_UID.ReadOnly = true;
			columnCREATED_BY_RES_NAME.ReadOnly = true;
			columnLAST_UPDATED_BY_RES_NAME.ReadOnly = true;
			columnHIRING_TYPE.AllowDBNull = false;
			columnHIRING_TYPE.ReadOnly = true;
			columnOPT_ENF_SCHEDULING_CONS.AllowDBNull = false;
			columnOPT_ENF_SCHEDULING_CONS.ReadOnly = true;
			columnOPT_ENF_PROJ_DEP.AllowDBNull = false;
			columnOPT_ENF_PROJ_DEP.ReadOnly = true;
			columnRATE_TABLE.AllowDBNull = false;
			columnRATE_TABLE.ReadOnly = true;
			columnALLOCATION_THRESHOLD.AllowDBNull = false;
			columnALLOCATION_THRESHOLD.ReadOnly = true;
			columnALLOCATION_THRESHOLD.DefaultValue = 1.0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPlannerSolutionsRow NewAnalysisPlannerSolutionsRow()
		{
			return (AnalysisPlannerSolutionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisPlannerSolutionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisPlannerSolutionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisPlannerSolutionsRowChanged != null)
			{
				this.AnalysisPlannerSolutionsRowChanged(this, new AnalysisPlannerSolutionsRowChangeEvent((AnalysisPlannerSolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisPlannerSolutionsRowChanging != null)
			{
				this.AnalysisPlannerSolutionsRowChanging(this, new AnalysisPlannerSolutionsRowChangeEvent((AnalysisPlannerSolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisPlannerSolutionsRowDeleted != null)
			{
				this.AnalysisPlannerSolutionsRowDeleted(this, new AnalysisPlannerSolutionsRowChangeEvent((AnalysisPlannerSolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisPlannerSolutionsRowDeleting != null)
			{
				this.AnalysisPlannerSolutionsRowDeleting(this, new AnalysisPlannerSolutionsRowChangeEvent((AnalysisPlannerSolutionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisPlannerSolutionsRow(AnalysisPlannerSolutionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisPlannerSolutionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
	public class AnalysisRemainingCapacityByRoleDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnSTART_DATE;

		private DataColumn columnEND_DATE;

		private DataColumn columnREM_CAPACITY;

		private DataColumn columnREM_CAPACITY_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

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
		public DataColumn END_DATEColumn => columnEND_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REM_CAPACITYColumn => columnREM_CAPACITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REM_CAPACITY_UIDColumn => columnREM_CAPACITY_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRemainingCapacityByRoleRow this[int index] => (AnalysisRemainingCapacityByRoleRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRemainingCapacityByRoleRowChangeEventHandler AnalysisRemainingCapacityByRoleRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRemainingCapacityByRoleRowChangeEventHandler AnalysisRemainingCapacityByRoleRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRemainingCapacityByRoleRowChangeEventHandler AnalysisRemainingCapacityByRoleRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRemainingCapacityByRoleRowChangeEventHandler AnalysisRemainingCapacityByRoleRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRemainingCapacityByRoleDataTable()
		{
			base.TableName = "AnalysisRemainingCapacityByRole";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisRemainingCapacityByRoleDataTable(DataTable table)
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
		protected AnalysisRemainingCapacityByRoleDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisRemainingCapacityByRoleRow(AnalysisRemainingCapacityByRoleRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRemainingCapacityByRoleRow AddAnalysisRemainingCapacityByRoleRow(Guid ANALYSIS_UID, Guid CUSTOM_FIELD_UID, Guid LT_STRUCT_UID, DateTime START_DATE, DateTime END_DATE, decimal REM_CAPACITY, Guid REM_CAPACITY_UID)
		{
			AnalysisRemainingCapacityByRoleRow analysisRemainingCapacityByRoleRow = (AnalysisRemainingCapacityByRoleRow)NewRow();
			object[] itemArray = new object[7] { ANALYSIS_UID, CUSTOM_FIELD_UID, LT_STRUCT_UID, START_DATE, END_DATE, REM_CAPACITY, REM_CAPACITY_UID };
			analysisRemainingCapacityByRoleRow.ItemArray = itemArray;
			base.Rows.Add(analysisRemainingCapacityByRoleRow);
			return analysisRemainingCapacityByRoleRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRemainingCapacityByRoleRow FindByREM_CAPACITY_UID(Guid REM_CAPACITY_UID)
		{
			return (AnalysisRemainingCapacityByRoleRow)base.Rows.Find(new object[1] { REM_CAPACITY_UID });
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
			AnalysisRemainingCapacityByRoleDataTable analysisRemainingCapacityByRoleDataTable = (AnalysisRemainingCapacityByRoleDataTable)base.Clone();
			analysisRemainingCapacityByRoleDataTable.InitVars();
			return analysisRemainingCapacityByRoleDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisRemainingCapacityByRoleDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnSTART_DATE = base.Columns["START_DATE"];
			columnEND_DATE = base.Columns["END_DATE"];
			columnREM_CAPACITY = base.Columns["REM_CAPACITY"];
			columnREM_CAPACITY_UID = base.Columns["REM_CAPACITY_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnSTART_DATE = new DataColumn("START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSTART_DATE);
			columnEND_DATE = new DataColumn("END_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnEND_DATE);
			columnREM_CAPACITY = new DataColumn("REM_CAPACITY", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnREM_CAPACITY);
			columnREM_CAPACITY_UID = new DataColumn("REM_CAPACITY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnREM_CAPACITY_UID);
			base.Constraints.Add(new UniqueConstraint("AnalysisRemainingCapacityByRole_Constraint1", new DataColumn[1] { columnREM_CAPACITY_UID }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnANALYSIS_UID.ReadOnly = true;
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.ReadOnly = true;
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.ReadOnly = true;
			columnSTART_DATE.AllowDBNull = false;
			columnSTART_DATE.ReadOnly = true;
			columnEND_DATE.AllowDBNull = false;
			columnEND_DATE.ReadOnly = true;
			columnREM_CAPACITY.AllowDBNull = false;
			columnREM_CAPACITY.ReadOnly = true;
			columnREM_CAPACITY.DefaultValue = 0m;
			columnREM_CAPACITY_UID.AllowDBNull = false;
			columnREM_CAPACITY_UID.ReadOnly = true;
			columnREM_CAPACITY_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRemainingCapacityByRoleRow NewAnalysisRemainingCapacityByRoleRow()
		{
			return (AnalysisRemainingCapacityByRoleRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisRemainingCapacityByRoleRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisRemainingCapacityByRoleRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisRemainingCapacityByRoleRowChanged != null)
			{
				this.AnalysisRemainingCapacityByRoleRowChanged(this, new AnalysisRemainingCapacityByRoleRowChangeEvent((AnalysisRemainingCapacityByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisRemainingCapacityByRoleRowChanging != null)
			{
				this.AnalysisRemainingCapacityByRoleRowChanging(this, new AnalysisRemainingCapacityByRoleRowChangeEvent((AnalysisRemainingCapacityByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisRemainingCapacityByRoleRowDeleted != null)
			{
				this.AnalysisRemainingCapacityByRoleRowDeleted(this, new AnalysisRemainingCapacityByRoleRowChangeEvent((AnalysisRemainingCapacityByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisRemainingCapacityByRoleRowDeleting != null)
			{
				this.AnalysisRemainingCapacityByRoleRowDeleting(this, new AnalysisRemainingCapacityByRoleRowChangeEvent((AnalysisRemainingCapacityByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisRemainingCapacityByRoleRow(AnalysisRemainingCapacityByRoleRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisRemainingCapacityByRoleDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
	public class AnalysisRoleRatesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnSTANDARD_RATE;

		private DataColumn columnRATE_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STANDARD_RATEColumn => columnSTANDARD_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RATE_TABLEColumn => columnRATE_TABLE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRoleRatesRow this[int index] => (AnalysisRoleRatesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRoleRatesRowChangeEventHandler AnalysisRoleRatesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRoleRatesRowChangeEventHandler AnalysisRoleRatesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRoleRatesRowChangeEventHandler AnalysisRoleRatesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisRoleRatesRowChangeEventHandler AnalysisRoleRatesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRoleRatesDataTable()
		{
			base.TableName = "AnalysisRoleRates";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisRoleRatesDataTable(DataTable table)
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
		protected AnalysisRoleRatesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisRoleRatesRow(AnalysisRoleRatesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRoleRatesRow AddAnalysisRoleRatesRow(Guid ANALYSIS_UID, Guid CUSTOM_FIELD_UID, Guid LT_STRUCT_UID, double STANDARD_RATE, byte RATE_TABLE)
		{
			AnalysisRoleRatesRow analysisRoleRatesRow = (AnalysisRoleRatesRow)NewRow();
			object[] itemArray = new object[5] { ANALYSIS_UID, CUSTOM_FIELD_UID, LT_STRUCT_UID, STANDARD_RATE, RATE_TABLE };
			analysisRoleRatesRow.ItemArray = itemArray;
			base.Rows.Add(analysisRoleRatesRow);
			return analysisRoleRatesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRoleRatesRow FindByANALYSIS_UIDCUSTOM_FIELD_UIDLT_STRUCT_UIDRATE_TABLE(Guid ANALYSIS_UID, Guid CUSTOM_FIELD_UID, Guid LT_STRUCT_UID, byte RATE_TABLE)
		{
			return (AnalysisRoleRatesRow)base.Rows.Find(new object[4] { ANALYSIS_UID, CUSTOM_FIELD_UID, LT_STRUCT_UID, RATE_TABLE });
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
			AnalysisRoleRatesDataTable analysisRoleRatesDataTable = (AnalysisRoleRatesDataTable)base.Clone();
			analysisRoleRatesDataTable.InitVars();
			return analysisRoleRatesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisRoleRatesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnSTANDARD_RATE = base.Columns["STANDARD_RATE"];
			columnRATE_TABLE = base.Columns["RATE_TABLE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnSTANDARD_RATE = new DataColumn("STANDARD_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnSTANDARD_RATE);
			columnRATE_TABLE = new DataColumn("RATE_TABLE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnRATE_TABLE);
			base.Constraints.Add(new UniqueConstraint("AnalysisRoleRates_Constraint1", new DataColumn[4] { columnANALYSIS_UID, columnCUSTOM_FIELD_UID, columnLT_STRUCT_UID, columnRATE_TABLE }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnANALYSIS_UID.ReadOnly = true;
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.ReadOnly = true;
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.ReadOnly = true;
			columnSTANDARD_RATE.AllowDBNull = false;
			columnSTANDARD_RATE.DefaultValue = 0.0;
			columnRATE_TABLE.AllowDBNull = false;
			columnRATE_TABLE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRoleRatesRow NewAnalysisRoleRatesRow()
		{
			return (AnalysisRoleRatesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisRoleRatesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisRoleRatesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisRoleRatesRowChanged != null)
			{
				this.AnalysisRoleRatesRowChanged(this, new AnalysisRoleRatesRowChangeEvent((AnalysisRoleRatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisRoleRatesRowChanging != null)
			{
				this.AnalysisRoleRatesRowChanging(this, new AnalysisRoleRatesRowChangeEvent((AnalysisRoleRatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisRoleRatesRowDeleted != null)
			{
				this.AnalysisRoleRatesRowDeleted(this, new AnalysisRoleRatesRowChangeEvent((AnalysisRoleRatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisRoleRatesRowDeleting != null)
			{
				this.AnalysisRoleRatesRowDeleting(this, new AnalysisRoleRatesRowChangeEvent((AnalysisRoleRatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisRoleRatesRow(AnalysisRoleRatesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisRoleRatesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
	public class AnalysisProjectRequirementsByRoleDataTable : DataTable, IEnumerable
	{
		private DataColumn columnANALYSIS_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnSTART_DATE;

		private DataColumn columnPROJECT_REQUIREMENT;

		private DataColumn columnREQUIREMENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ANALYSIS_UIDColumn => columnANALYSIS_UID;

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
		public DataColumn PROJECT_REQUIREMENTColumn => columnPROJECT_REQUIREMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REQUIREMENT_UIDColumn => columnREQUIREMENT_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectRequirementsByRoleRow this[int index] => (AnalysisProjectRequirementsByRoleRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectRequirementsByRoleRowChangeEventHandler AnalysisProjectRequirementsByRoleRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectRequirementsByRoleRowChangeEventHandler AnalysisProjectRequirementsByRoleRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectRequirementsByRoleRowChangeEventHandler AnalysisProjectRequirementsByRoleRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AnalysisProjectRequirementsByRoleRowChangeEventHandler AnalysisProjectRequirementsByRoleRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectRequirementsByRoleDataTable()
		{
			base.TableName = "AnalysisProjectRequirementsByRole";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisProjectRequirementsByRoleDataTable(DataTable table)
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
		protected AnalysisProjectRequirementsByRoleDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAnalysisProjectRequirementsByRoleRow(AnalysisProjectRequirementsByRoleRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectRequirementsByRoleRow AddAnalysisProjectRequirementsByRoleRow(Guid ANALYSIS_UID, Guid PROJ_UID, Guid CUSTOM_FIELD_UID, Guid LT_STRUCT_UID, DateTime START_DATE, decimal PROJECT_REQUIREMENT, Guid REQUIREMENT_UID)
		{
			AnalysisProjectRequirementsByRoleRow analysisProjectRequirementsByRoleRow = (AnalysisProjectRequirementsByRoleRow)NewRow();
			object[] itemArray = new object[7] { ANALYSIS_UID, PROJ_UID, CUSTOM_FIELD_UID, LT_STRUCT_UID, START_DATE, PROJECT_REQUIREMENT, REQUIREMENT_UID };
			analysisProjectRequirementsByRoleRow.ItemArray = itemArray;
			base.Rows.Add(analysisProjectRequirementsByRoleRow);
			return analysisProjectRequirementsByRoleRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectRequirementsByRoleRow FindByREQUIREMENT_UID(Guid REQUIREMENT_UID)
		{
			return (AnalysisProjectRequirementsByRoleRow)base.Rows.Find(new object[1] { REQUIREMENT_UID });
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
			AnalysisProjectRequirementsByRoleDataTable analysisProjectRequirementsByRoleDataTable = (AnalysisProjectRequirementsByRoleDataTable)base.Clone();
			analysisProjectRequirementsByRoleDataTable.InitVars();
			return analysisProjectRequirementsByRoleDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AnalysisProjectRequirementsByRoleDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnANALYSIS_UID = base.Columns["ANALYSIS_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnSTART_DATE = base.Columns["START_DATE"];
			columnPROJECT_REQUIREMENT = base.Columns["PROJECT_REQUIREMENT"];
			columnREQUIREMENT_UID = base.Columns["REQUIREMENT_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnANALYSIS_UID = new DataColumn("ANALYSIS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnANALYSIS_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnSTART_DATE = new DataColumn("START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSTART_DATE);
			columnPROJECT_REQUIREMENT = new DataColumn("PROJECT_REQUIREMENT", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_REQUIREMENT);
			columnREQUIREMENT_UID = new DataColumn("REQUIREMENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnREQUIREMENT_UID);
			base.Constraints.Add(new UniqueConstraint("AnalysisProjectRequirementsByRole_Constraint1", new DataColumn[1] { columnREQUIREMENT_UID }, isPrimaryKey: true));
			columnANALYSIS_UID.AllowDBNull = false;
			columnANALYSIS_UID.ReadOnly = true;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.ReadOnly = true;
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.ReadOnly = true;
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.ReadOnly = true;
			columnSTART_DATE.AllowDBNull = false;
			columnSTART_DATE.ReadOnly = true;
			columnPROJECT_REQUIREMENT.AllowDBNull = false;
			columnPROJECT_REQUIREMENT.ReadOnly = true;
			columnPROJECT_REQUIREMENT.DefaultValue = 0m;
			columnREQUIREMENT_UID.AllowDBNull = false;
			columnREQUIREMENT_UID.ReadOnly = true;
			columnREQUIREMENT_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectRequirementsByRoleRow NewAnalysisProjectRequirementsByRoleRow()
		{
			return (AnalysisProjectRequirementsByRoleRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AnalysisProjectRequirementsByRoleRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AnalysisProjectRequirementsByRoleRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AnalysisProjectRequirementsByRoleRowChanged != null)
			{
				this.AnalysisProjectRequirementsByRoleRowChanged(this, new AnalysisProjectRequirementsByRoleRowChangeEvent((AnalysisProjectRequirementsByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AnalysisProjectRequirementsByRoleRowChanging != null)
			{
				this.AnalysisProjectRequirementsByRoleRowChanging(this, new AnalysisProjectRequirementsByRoleRowChangeEvent((AnalysisProjectRequirementsByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AnalysisProjectRequirementsByRoleRowDeleted != null)
			{
				this.AnalysisProjectRequirementsByRoleRowDeleted(this, new AnalysisProjectRequirementsByRoleRowChangeEvent((AnalysisProjectRequirementsByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AnalysisProjectRequirementsByRoleRowDeleting != null)
			{
				this.AnalysisProjectRequirementsByRoleRowDeleting(this, new AnalysisProjectRequirementsByRoleRowChangeEvent((AnalysisProjectRequirementsByRoleRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAnalysisProjectRequirementsByRoleRow(AnalysisProjectRequirementsByRoleRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AnalysisDataSet analysisDataSet = new AnalysisDataSet();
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
			xmlSchemaAttribute.FixedValue = analysisDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AnalysisProjectRequirementsByRoleDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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

	public class AnalysisRow : DataRow
	{
		private AnalysisDataTable tableAnalysis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysis.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysis.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ANALYSIS_NAME
		{
			get
			{
				return (string)base[tableAnalysis.ANALYSIS_NAMEColumn];
			}
			set
			{
				base[tableAnalysis.ANALYSIS_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ANALYSIS_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableAnalysis.ANALYSIS_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ANALYSIS_DESCRIPTION' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.ANALYSIS_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ANALYSIS_TYPE
		{
			get
			{
				return (int)base[tableAnalysis.ANALYSIS_TYPEColumn];
			}
			set
			{
				base[tableAnalysis.ANALYSIS_TYPEColumn] = value;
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
					return (Guid)base[tableAnalysis.DEPARTMENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DEPARTMENT_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.DEPARTMENT_UIDColumn] = value;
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
					return (string)base[tableAnalysis.DEPARTMENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DEPARTMENT_NAME' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.DEPARTMENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PRIORITIZATION_TYPE
		{
			get
			{
				return (int)base[tableAnalysis.PRIORITIZATION_TYPEColumn];
			}
			set
			{
				base[tableAnalysis.PRIORITIZATION_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIORITIZATION_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAnalysis.PRIORITIZATION_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PRIORITIZATION_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.PRIORITIZATION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJECT_IMPACT_CF_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAnalysis.PROJECT_IMPACT_CF_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_IMPACT_CF_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.PROJECT_IMPACT_CF_UIDColumn] = value;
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
					return (string)base[tableAnalysis.PROJECT_IMPACT_CF_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_IMPACT_CF_NAME' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.PROJECT_IMPACT_CF_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid HARD_CONSTRAINT_CF_UID
		{
			get
			{
				return (Guid)base[tableAnalysis.HARD_CONSTRAINT_CF_UIDColumn];
			}
			set
			{
				base[tableAnalysis.HARD_CONSTRAINT_CF_UIDColumn] = value;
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
					return (string)base[tableAnalysis.HARD_CONSTRAINT_CF_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'HARD_CONSTRAINT_CF_NAME' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.HARD_CONSTRAINT_CF_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime HORIZON_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAnalysis.HORIZON_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'HORIZON_START_DATE' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.HORIZON_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime HORIZON_END_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAnalysis.HORIZON_END_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'HORIZON_END_DATE' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.HORIZON_END_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ROLE_CUSTOM_FIELD_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAnalysis.ROLE_CUSTOM_FIELD_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ROLE_CUSTOM_FIELD_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.ROLE_CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TIME_SCALE
		{
			get
			{
				return (byte)base[tableAnalysis.TIME_SCALEColumn];
			}
			set
			{
				base[tableAnalysis.TIME_SCALEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FILTER_RESOURCES_BY_DEP
		{
			get
			{
				try
				{
					return (bool)base[tableAnalysis.FILTER_RESOURCES_BY_DEPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FILTER_RESOURCES_BY_DEP' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.FILTER_RESOURCES_BY_DEPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FILTER_RESOURCES_BY_RBS
		{
			get
			{
				try
				{
					return (bool)base[tableAnalysis.FILTER_RESOURCES_BY_RBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FILTER_RESOURCES_BY_RBS' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.FILTER_RESOURCES_BY_RBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FILTER_RESOURCES_RBS_VAL
		{
			get
			{
				try
				{
					return (Guid)base[tableAnalysis.FILTER_RESOURCES_RBS_VALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FILTER_RESOURCES_RBS_VAL' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.FILTER_RESOURCES_RBS_VALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string FILTER_RESOURCES_RBS_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAnalysis.FILTER_RESOURCES_RBS_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FILTER_RESOURCES_RBS_NAME' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.FILTER_RESOURCES_RBS_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool USE_ALT_PROJ_DATES_FOR_RES_PLAN
		{
			get
			{
				try
				{
					return (bool)base[tableAnalysis.USE_ALT_PROJ_DATES_FOR_RES_PLANColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'USE_ALT_PROJ_DATES_FOR_RES_PLAN' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.USE_ALT_PROJ_DATES_FOR_RES_PLANColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ALT_PROJ_START_DATE_CF_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAnalysis.ALT_PROJ_START_DATE_CF_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ALT_PROJ_START_DATE_CF_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.ALT_PROJ_START_DATE_CF_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ALT_PROJ_END_DATE_CF_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAnalysis.ALT_PROJ_END_DATE_CF_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ALT_PROJ_END_DATE_CF_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.ALT_PROJ_END_DATE_CF_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int BOOKING_TYPE
		{
			get
			{
				return (int)base[tableAnalysis.BOOKING_TYPEColumn];
			}
			set
			{
				base[tableAnalysis.BOOKING_TYPEColumn] = value;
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
					return (DateTime)base[tableAnalysis.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableAnalysis.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.MOD_DATEColumn] = value;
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
					return (Guid)base[tableAnalysis.LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.LAST_UPDATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tableAnalysis.LAST_UPDATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_NAME' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.LAST_UPDATED_BY_RES_NAMEColumn] = value;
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
					return (Guid)base[tableAnalysis.CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.CREATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tableAnalysis.CREATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_NAME' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.CREATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FORCE_IN_ALIAS_LT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAnalysis.FORCE_IN_ALIAS_LT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FORCE_IN_ALIAS_LT_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.FORCE_IN_ALIAS_LT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FORCE_OUT_ALIAS_LT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAnalysis.FORCE_OUT_ALIAS_LT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FORCE_OUT_ALIAS_LT_UID' in table 'Analysis' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysis.FORCE_OUT_ALIAS_LT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysis = (AnalysisDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsANALYSIS_DESCRIPTIONNull()
		{
			return IsNull(tableAnalysis.ANALYSIS_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetANALYSIS_DESCRIPTIONNull()
		{
			base[tableAnalysis.ANALYSIS_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDEPARTMENT_UIDNull()
		{
			return IsNull(tableAnalysis.DEPARTMENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDEPARTMENT_UIDNull()
		{
			base[tableAnalysis.DEPARTMENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDEPARTMENT_NAMENull()
		{
			return IsNull(tableAnalysis.DEPARTMENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDEPARTMENT_NAMENull()
		{
			base[tableAnalysis.DEPARTMENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPRIORITIZATION_UIDNull()
		{
			return IsNull(tableAnalysis.PRIORITIZATION_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPRIORITIZATION_UIDNull()
		{
			base[tableAnalysis.PRIORITIZATION_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_IMPACT_CF_UIDNull()
		{
			return IsNull(tableAnalysis.PROJECT_IMPACT_CF_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_IMPACT_CF_UIDNull()
		{
			base[tableAnalysis.PROJECT_IMPACT_CF_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_IMPACT_CF_NAMENull()
		{
			return IsNull(tableAnalysis.PROJECT_IMPACT_CF_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_IMPACT_CF_NAMENull()
		{
			base[tableAnalysis.PROJECT_IMPACT_CF_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsHARD_CONSTRAINT_CF_NAMENull()
		{
			return IsNull(tableAnalysis.HARD_CONSTRAINT_CF_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetHARD_CONSTRAINT_CF_NAMENull()
		{
			base[tableAnalysis.HARD_CONSTRAINT_CF_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsHORIZON_START_DATENull()
		{
			return IsNull(tableAnalysis.HORIZON_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetHORIZON_START_DATENull()
		{
			base[tableAnalysis.HORIZON_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsHORIZON_END_DATENull()
		{
			return IsNull(tableAnalysis.HORIZON_END_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetHORIZON_END_DATENull()
		{
			base[tableAnalysis.HORIZON_END_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsROLE_CUSTOM_FIELD_UIDNull()
		{
			return IsNull(tableAnalysis.ROLE_CUSTOM_FIELD_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetROLE_CUSTOM_FIELD_UIDNull()
		{
			base[tableAnalysis.ROLE_CUSTOM_FIELD_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFILTER_RESOURCES_BY_DEPNull()
		{
			return IsNull(tableAnalysis.FILTER_RESOURCES_BY_DEPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFILTER_RESOURCES_BY_DEPNull()
		{
			base[tableAnalysis.FILTER_RESOURCES_BY_DEPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFILTER_RESOURCES_BY_RBSNull()
		{
			return IsNull(tableAnalysis.FILTER_RESOURCES_BY_RBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFILTER_RESOURCES_BY_RBSNull()
		{
			base[tableAnalysis.FILTER_RESOURCES_BY_RBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFILTER_RESOURCES_RBS_VALNull()
		{
			return IsNull(tableAnalysis.FILTER_RESOURCES_RBS_VALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFILTER_RESOURCES_RBS_VALNull()
		{
			base[tableAnalysis.FILTER_RESOURCES_RBS_VALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFILTER_RESOURCES_RBS_NAMENull()
		{
			return IsNull(tableAnalysis.FILTER_RESOURCES_RBS_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFILTER_RESOURCES_RBS_NAMENull()
		{
			base[tableAnalysis.FILTER_RESOURCES_RBS_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUSE_ALT_PROJ_DATES_FOR_RES_PLANNull()
		{
			return IsNull(tableAnalysis.USE_ALT_PROJ_DATES_FOR_RES_PLANColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUSE_ALT_PROJ_DATES_FOR_RES_PLANNull()
		{
			base[tableAnalysis.USE_ALT_PROJ_DATES_FOR_RES_PLANColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsALT_PROJ_START_DATE_CF_UIDNull()
		{
			return IsNull(tableAnalysis.ALT_PROJ_START_DATE_CF_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetALT_PROJ_START_DATE_CF_UIDNull()
		{
			base[tableAnalysis.ALT_PROJ_START_DATE_CF_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsALT_PROJ_END_DATE_CF_UIDNull()
		{
			return IsNull(tableAnalysis.ALT_PROJ_END_DATE_CF_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetALT_PROJ_END_DATE_CF_UIDNull()
		{
			base[tableAnalysis.ALT_PROJ_END_DATE_CF_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableAnalysis.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableAnalysis.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableAnalysis.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableAnalysis.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tableAnalysis.LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_UIDNull()
		{
			base[tableAnalysis.LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_NAMENull()
		{
			return IsNull(tableAnalysis.LAST_UPDATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_NAMENull()
		{
			base[tableAnalysis.LAST_UPDATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_UIDNull()
		{
			return IsNull(tableAnalysis.CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_UIDNull()
		{
			base[tableAnalysis.CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_NAMENull()
		{
			return IsNull(tableAnalysis.CREATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_NAMENull()
		{
			base[tableAnalysis.CREATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFORCE_IN_ALIAS_LT_UIDNull()
		{
			return IsNull(tableAnalysis.FORCE_IN_ALIAS_LT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFORCE_IN_ALIAS_LT_UIDNull()
		{
			base[tableAnalysis.FORCE_IN_ALIAS_LT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFORCE_OUT_ALIAS_LT_UIDNull()
		{
			return IsNull(tableAnalysis.FORCE_OUT_ALIAS_LT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFORCE_OUT_ALIAS_LT_UIDNull()
		{
			base[tableAnalysis.FORCE_OUT_ALIAS_LT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsRow[] GetAnalysisProjectsRows()
		{
			if (base.Table.ChildRelations["FK_Analysis_AnalysisProjects"] == null)
			{
				return new AnalysisProjectsRow[0];
			}
			return (AnalysisProjectsRow[])GetChildRows(base.Table.ChildRelations["FK_Analysis_AnalysisProjects"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPriorityDataRow[] GetAnalysisPriorityDataRows()
		{
			if (base.Table.ChildRelations["FK_Analysis_AnalysisPriorityData"] == null)
			{
				return new AnalysisPriorityDataRow[0];
			}
			return (AnalysisPriorityDataRow[])GetChildRows(base.Table.ChildRelations["FK_Analysis_AnalysisPriorityData"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisOptimizerSolutionsRow[] GetAnalysisOptimizerSolutionsRows()
		{
			if (base.Table.ChildRelations["FK_Analysis_AnalysisOptimizerSolutions"] == null)
			{
				return new AnalysisOptimizerSolutionsRow[0];
			}
			return (AnalysisOptimizerSolutionsRow[])GetChildRows(base.Table.ChildRelations["FK_Analysis_AnalysisOptimizerSolutions"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPlannerSolutionsRow[] GetAnalysisPlannerSolutionsRows()
		{
			if (base.Table.ChildRelations["FK_Analysis_AnalysisPlannerSolutions"] == null)
			{
				return new AnalysisPlannerSolutionsRow[0];
			}
			return (AnalysisPlannerSolutionsRow[])GetChildRows(base.Table.ChildRelations["FK_Analysis_AnalysisPlannerSolutions"]);
		}
	}

	public class AnalysisProjectsRow : DataRow
	{
		private AnalysisProjectsDataTable tableAnalysisProjects;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjects.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjects.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjects.PROJ_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjects.PROJ_UIDColumn] = value;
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
					return (string)base[tableAnalysisProjects.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'AnalysisProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjects.PROJ_NAMEColumn] = value;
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
					return (double)base[tableAnalysisProjects.PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PRIORITY' in table 'AnalysisProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjects.PRIORITYColumn] = value;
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
					return (double)base[tableAnalysisProjects.ABSOLUTE_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ABSOLUTE_PRIORITY' in table 'AnalysisProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjects.ABSOLUTE_PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ORIGINAL_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAnalysisProjects.ORIGINAL_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ORIGINAL_START_DATE' in table 'AnalysisProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjects.ORIGINAL_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ORIGINAL_END_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAnalysisProjects.ORIGINAL_END_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ORIGINAL_END_DATE' in table 'AnalysisProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjects.ORIGINAL_END_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAnalysisProjects.START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'START_DATE' in table 'AnalysisProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjects.START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DURATION
		{
			get
			{
				return (int)base[tableAnalysisProjects.DURATIONColumn];
			}
			set
			{
				base[tableAnalysisProjects.DURATIONColumn] = value;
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
					return (DateTime)base[tableAnalysisProjects.SNETColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SNET' in table 'AnalysisProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjects.SNETColumn] = value;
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
					return (DateTime)base[tableAnalysisProjects.FNLTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FNLT' in table 'AnalysisProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjects.FNLTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte LOCKED
		{
			get
			{
				return (byte)base[tableAnalysisProjects.LOCKEDColumn];
			}
			set
			{
				base[tableAnalysisProjects.LOCKEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow AnalysisRow
		{
			get
			{
				return (AnalysisRow)GetParentRow(base.Table.ParentRelations["FK_Analysis_AnalysisProjects"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Analysis_AnalysisProjects"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisProjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysisProjects = (AnalysisProjectsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableAnalysisProjects.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableAnalysisProjects.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPRIORITYNull()
		{
			return IsNull(tableAnalysisProjects.PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPRIORITYNull()
		{
			base[tableAnalysisProjects.PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsABSOLUTE_PRIORITYNull()
		{
			return IsNull(tableAnalysisProjects.ABSOLUTE_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetABSOLUTE_PRIORITYNull()
		{
			base[tableAnalysisProjects.ABSOLUTE_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsORIGINAL_START_DATENull()
		{
			return IsNull(tableAnalysisProjects.ORIGINAL_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetORIGINAL_START_DATENull()
		{
			base[tableAnalysisProjects.ORIGINAL_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsORIGINAL_END_DATENull()
		{
			return IsNull(tableAnalysisProjects.ORIGINAL_END_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetORIGINAL_END_DATENull()
		{
			base[tableAnalysisProjects.ORIGINAL_END_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTART_DATENull()
		{
			return IsNull(tableAnalysisProjects.START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTART_DATENull()
		{
			base[tableAnalysisProjects.START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSNETNull()
		{
			return IsNull(tableAnalysisProjects.SNETColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSNETNull()
		{
			base[tableAnalysisProjects.SNETColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFNLTNull()
		{
			return IsNull(tableAnalysisProjects.FNLTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFNLTNull()
		{
			base[tableAnalysisProjects.FNLTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectImpactRow[] GetAnalysisProjectImpactRows()
		{
			if (base.Table.ChildRelations["FK_AnalysisProjects_AnalysisProjectImpact"] == null)
			{
				return new AnalysisProjectImpactRow[0];
			}
			return (AnalysisProjectImpactRow[])GetChildRows(base.Table.ChildRelations["FK_AnalysisProjects_AnalysisProjectImpact"]);
		}
	}

	public class AnalysisPriorityDataRow : DataRow
	{
		private AnalysisPriorityDataDataTable tableAnalysisPriorityData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysisPriorityData.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysisPriorityData.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableAnalysisPriorityData.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableAnalysisPriorityData.MD_PROP_UIDColumn] = value;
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
					return (string)base[tableAnalysisPriorityData.MD_PROP_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_NAME' in table 'AnalysisPriorityData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPriorityData.MD_PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double WEIGHT
		{
			get
			{
				return (double)base[tableAnalysisPriorityData.WEIGHTColumn];
			}
			set
			{
				base[tableAnalysisPriorityData.WEIGHTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal MIN_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableAnalysisPriorityData.MIN_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MIN_VALUE' in table 'AnalysisPriorityData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPriorityData.MIN_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal MAX_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableAnalysisPriorityData.MAX_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MAX_VALUE' in table 'AnalysisPriorityData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPriorityData.MAX_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow AnalysisRow
		{
			get
			{
				return (AnalysisRow)GetParentRow(base.Table.ParentRelations["FK_Analysis_AnalysisPriorityData"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Analysis_AnalysisPriorityData"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisPriorityDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysisPriorityData = (AnalysisPriorityDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_NAMENull()
		{
			return IsNull(tableAnalysisPriorityData.MD_PROP_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_NAMENull()
		{
			base[tableAnalysisPriorityData.MD_PROP_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMIN_VALUENull()
		{
			return IsNull(tableAnalysisPriorityData.MIN_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMIN_VALUENull()
		{
			base[tableAnalysisPriorityData.MIN_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMAX_VALUENull()
		{
			return IsNull(tableAnalysisPriorityData.MAX_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMAX_VALUENull()
		{
			base[tableAnalysisPriorityData.MAX_VALUEColumn] = Convert.DBNull;
		}
	}

	public class AnalysisProjectImpactRow : DataRow
	{
		private AnalysisProjectImpactDataTable tableAnalysisProjectImpact;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjectImpact.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjectImpact.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjectImpact.PROJ_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjectImpact.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DRIVER_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjectImpact.DRIVER_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjectImpact.DRIVER_UIDColumn] = value;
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
					return (Guid)base[tableAnalysisProjectImpact.LT_STRUCT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_STRUCT_UID' in table 'AnalysisProjectImpact' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisProjectImpact.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsRow AnalysisProjectsRowParent
		{
			get
			{
				return (AnalysisProjectsRow)GetParentRow(base.Table.ParentRelations["FK_AnalysisProjects_AnalysisProjectImpact"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_AnalysisProjects_AnalysisProjectImpact"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisProjectImpactRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysisProjectImpact = (AnalysisProjectImpactDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_STRUCT_UIDNull()
		{
			return IsNull(tableAnalysisProjectImpact.LT_STRUCT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_STRUCT_UIDNull()
		{
			base[tableAnalysisProjectImpact.LT_STRUCT_UIDColumn] = Convert.DBNull;
		}
	}

	public class AnalysisOptimizerSolutionsRow : DataRow
	{
		private AnalysisOptimizerSolutionsDataTable tableAnalysisOptimizerSolutions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysisOptimizerSolutions.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableAnalysisOptimizerSolutions.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SOLUTION_NAME
		{
			get
			{
				return (string)base[tableAnalysisOptimizerSolutions.SOLUTION_NAMEColumn];
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.SOLUTION_NAMEColumn] = value;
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
					return (string)base[tableAnalysisOptimizerSolutions.SOLUTION_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SOLUTION_DESCRIPTION' in table 'AnalysisOptimizerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.SOLUTION_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FRONTIER_UID
		{
			get
			{
				return (Guid)base[tableAnalysisOptimizerSolutions.FRONTIER_UIDColumn];
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.FRONTIER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool OPT_USE_DEPENDENCIES
		{
			get
			{
				try
				{
					return (bool)base[tableAnalysisOptimizerSolutions.OPT_USE_DEPENDENCIESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OPT_USE_DEPENDENCIES' in table 'AnalysisOptimizerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.OPT_USE_DEPENDENCIESColumn] = value;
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
					return (DateTime)base[tableAnalysisOptimizerSolutions.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'AnalysisOptimizerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableAnalysisOptimizerSolutions.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'AnalysisOptimizerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.MOD_DATEColumn] = value;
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
					return (Guid)base[tableAnalysisOptimizerSolutions.LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_UID' in table 'AnalysisOptimizerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.LAST_UPDATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tableAnalysisOptimizerSolutions.LAST_UPDATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_NAME' in table 'AnalysisOptimizerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.LAST_UPDATED_BY_RES_NAMEColumn] = value;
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
					return (Guid)base[tableAnalysisOptimizerSolutions.CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_UID' in table 'AnalysisOptimizerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.CREATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tableAnalysisOptimizerSolutions.CREATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_NAME' in table 'AnalysisOptimizerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisOptimizerSolutions.CREATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow AnalysisRow
		{
			get
			{
				return (AnalysisRow)GetParentRow(base.Table.ParentRelations["FK_Analysis_AnalysisOptimizerSolutions"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Analysis_AnalysisOptimizerSolutions"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisOptimizerSolutionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysisOptimizerSolutions = (AnalysisOptimizerSolutionsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSOLUTION_DESCRIPTIONNull()
		{
			return IsNull(tableAnalysisOptimizerSolutions.SOLUTION_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSOLUTION_DESCRIPTIONNull()
		{
			base[tableAnalysisOptimizerSolutions.SOLUTION_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOPT_USE_DEPENDENCIESNull()
		{
			return IsNull(tableAnalysisOptimizerSolutions.OPT_USE_DEPENDENCIESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOPT_USE_DEPENDENCIESNull()
		{
			base[tableAnalysisOptimizerSolutions.OPT_USE_DEPENDENCIESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableAnalysisOptimizerSolutions.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableAnalysisOptimizerSolutions.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableAnalysisOptimizerSolutions.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableAnalysisOptimizerSolutions.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tableAnalysisOptimizerSolutions.LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_UIDNull()
		{
			base[tableAnalysisOptimizerSolutions.LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_NAMENull()
		{
			return IsNull(tableAnalysisOptimizerSolutions.LAST_UPDATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_NAMENull()
		{
			base[tableAnalysisOptimizerSolutions.LAST_UPDATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_UIDNull()
		{
			return IsNull(tableAnalysisOptimizerSolutions.CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_UIDNull()
		{
			base[tableAnalysisOptimizerSolutions.CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_NAMENull()
		{
			return IsNull(tableAnalysisOptimizerSolutions.CREATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_NAMENull()
		{
			base[tableAnalysisOptimizerSolutions.CREATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}
	}

	public class AnalysisPlannerSolutionsRow : DataRow
	{
		private AnalysisPlannerSolutionsDataTable tableAnalysisPlannerSolutions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableAnalysisPlannerSolutions.SOLUTION_UIDColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid OPTIMIZER_SOLUTION_UID
		{
			get
			{
				return (Guid)base[tableAnalysisPlannerSolutions.OPTIMIZER_SOLUTION_UIDColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.OPTIMIZER_SOLUTION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysisPlannerSolutions.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SOLUTION_NAME
		{
			get
			{
				return (string)base[tableAnalysisPlannerSolutions.SOLUTION_NAMEColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.SOLUTION_NAMEColumn] = value;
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
					return (string)base[tableAnalysisPlannerSolutions.SOLUTION_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SOLUTION_DESCRIPTION' in table 'AnalysisPlannerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPlannerSolutions.SOLUTION_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte CONSTRAINT_TYPE
		{
			get
			{
				return (byte)base[tableAnalysisPlannerSolutions.CONSTRAINT_TYPEColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.CONSTRAINT_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal CONSTRAINT_VALUE
		{
			get
			{
				return (decimal)base[tableAnalysisPlannerSolutions.CONSTRAINT_VALUEColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.CONSTRAINT_VALUEColumn] = value;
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
					return (Guid)base[tableAnalysisPlannerSolutions.FRONTIER_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FRONTIER_UID' in table 'AnalysisPlannerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPlannerSolutions.FRONTIER_UIDColumn] = value;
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
					return (DateTime)base[tableAnalysisPlannerSolutions.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'AnalysisPlannerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPlannerSolutions.MOD_DATEColumn] = value;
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
					return (DateTime)base[tableAnalysisPlannerSolutions.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'AnalysisPlannerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPlannerSolutions.CREATED_DATEColumn] = value;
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
					return (Guid)base[tableAnalysisPlannerSolutions.CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_UID' in table 'AnalysisPlannerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPlannerSolutions.CREATED_BY_RES_UIDColumn] = value;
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
					return (Guid)base[tableAnalysisPlannerSolutions.LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_UID' in table 'AnalysisPlannerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPlannerSolutions.LAST_UPDATED_BY_RES_UIDColumn] = value;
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
					return (string)base[tableAnalysisPlannerSolutions.CREATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_NAME' in table 'AnalysisPlannerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPlannerSolutions.CREATED_BY_RES_NAMEColumn] = value;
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
					return (string)base[tableAnalysisPlannerSolutions.LAST_UPDATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_NAME' in table 'AnalysisPlannerSolutions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAnalysisPlannerSolutions.LAST_UPDATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte HIRING_TYPE
		{
			get
			{
				return (byte)base[tableAnalysisPlannerSolutions.HIRING_TYPEColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.HIRING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool OPT_ENF_SCHEDULING_CONS
		{
			get
			{
				return (bool)base[tableAnalysisPlannerSolutions.OPT_ENF_SCHEDULING_CONSColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.OPT_ENF_SCHEDULING_CONSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool OPT_ENF_PROJ_DEP
		{
			get
			{
				return (bool)base[tableAnalysisPlannerSolutions.OPT_ENF_PROJ_DEPColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.OPT_ENF_PROJ_DEPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte RATE_TABLE
		{
			get
			{
				return (byte)base[tableAnalysisPlannerSolutions.RATE_TABLEColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.RATE_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ALLOCATION_THRESHOLD
		{
			get
			{
				return (double)base[tableAnalysisPlannerSolutions.ALLOCATION_THRESHOLDColumn];
			}
			set
			{
				base[tableAnalysisPlannerSolutions.ALLOCATION_THRESHOLDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow AnalysisRow
		{
			get
			{
				return (AnalysisRow)GetParentRow(base.Table.ParentRelations["FK_Analysis_AnalysisPlannerSolutions"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_Analysis_AnalysisPlannerSolutions"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisPlannerSolutionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysisPlannerSolutions = (AnalysisPlannerSolutionsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSOLUTION_DESCRIPTIONNull()
		{
			return IsNull(tableAnalysisPlannerSolutions.SOLUTION_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSOLUTION_DESCRIPTIONNull()
		{
			base[tableAnalysisPlannerSolutions.SOLUTION_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFRONTIER_UIDNull()
		{
			return IsNull(tableAnalysisPlannerSolutions.FRONTIER_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFRONTIER_UIDNull()
		{
			base[tableAnalysisPlannerSolutions.FRONTIER_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableAnalysisPlannerSolutions.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableAnalysisPlannerSolutions.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableAnalysisPlannerSolutions.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableAnalysisPlannerSolutions.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_UIDNull()
		{
			return IsNull(tableAnalysisPlannerSolutions.CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_UIDNull()
		{
			base[tableAnalysisPlannerSolutions.CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tableAnalysisPlannerSolutions.LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_UIDNull()
		{
			base[tableAnalysisPlannerSolutions.LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_NAMENull()
		{
			return IsNull(tableAnalysisPlannerSolutions.CREATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_NAMENull()
		{
			base[tableAnalysisPlannerSolutions.CREATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_NAMENull()
		{
			return IsNull(tableAnalysisPlannerSolutions.LAST_UPDATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_NAMENull()
		{
			base[tableAnalysisPlannerSolutions.LAST_UPDATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}
	}

	public class AnalysisRemainingCapacityByRoleRow : DataRow
	{
		private AnalysisRemainingCapacityByRoleDataTable tableAnalysisRemainingCapacityByRole;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysisRemainingCapacityByRole.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysisRemainingCapacityByRole.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableAnalysisRemainingCapacityByRole.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableAnalysisRemainingCapacityByRole.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableAnalysisRemainingCapacityByRole.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableAnalysisRemainingCapacityByRole.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime START_DATE
		{
			get
			{
				return (DateTime)base[tableAnalysisRemainingCapacityByRole.START_DATEColumn];
			}
			set
			{
				base[tableAnalysisRemainingCapacityByRole.START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime END_DATE
		{
			get
			{
				return (DateTime)base[tableAnalysisRemainingCapacityByRole.END_DATEColumn];
			}
			set
			{
				base[tableAnalysisRemainingCapacityByRole.END_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal REM_CAPACITY
		{
			get
			{
				return (decimal)base[tableAnalysisRemainingCapacityByRole.REM_CAPACITYColumn];
			}
			set
			{
				base[tableAnalysisRemainingCapacityByRole.REM_CAPACITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid REM_CAPACITY_UID
		{
			get
			{
				return (Guid)base[tableAnalysisRemainingCapacityByRole.REM_CAPACITY_UIDColumn];
			}
			set
			{
				base[tableAnalysisRemainingCapacityByRole.REM_CAPACITY_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisRemainingCapacityByRoleRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysisRemainingCapacityByRole = (AnalysisRemainingCapacityByRoleDataTable)base.Table;
		}
	}

	public class AnalysisRoleRatesRow : DataRow
	{
		private AnalysisRoleRatesDataTable tableAnalysisRoleRates;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysisRoleRates.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysisRoleRates.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableAnalysisRoleRates.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableAnalysisRoleRates.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableAnalysisRoleRates.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableAnalysisRoleRates.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double STANDARD_RATE
		{
			get
			{
				return (double)base[tableAnalysisRoleRates.STANDARD_RATEColumn];
			}
			set
			{
				base[tableAnalysisRoleRates.STANDARD_RATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte RATE_TABLE
		{
			get
			{
				return (byte)base[tableAnalysisRoleRates.RATE_TABLEColumn];
			}
			set
			{
				base[tableAnalysisRoleRates.RATE_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisRoleRatesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysisRoleRates = (AnalysisRoleRatesDataTable)base.Table;
		}
	}

	public class AnalysisProjectRequirementsByRoleRow : DataRow
	{
		private AnalysisProjectRequirementsByRoleDataTable tableAnalysisProjectRequirementsByRole;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ANALYSIS_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjectRequirementsByRole.ANALYSIS_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjectRequirementsByRole.ANALYSIS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjectRequirementsByRole.PROJ_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjectRequirementsByRole.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjectRequirementsByRole.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjectRequirementsByRole.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjectRequirementsByRole.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjectRequirementsByRole.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime START_DATE
		{
			get
			{
				return (DateTime)base[tableAnalysisProjectRequirementsByRole.START_DATEColumn];
			}
			set
			{
				base[tableAnalysisProjectRequirementsByRole.START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal PROJECT_REQUIREMENT
		{
			get
			{
				return (decimal)base[tableAnalysisProjectRequirementsByRole.PROJECT_REQUIREMENTColumn];
			}
			set
			{
				base[tableAnalysisProjectRequirementsByRole.PROJECT_REQUIREMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid REQUIREMENT_UID
		{
			get
			{
				return (Guid)base[tableAnalysisProjectRequirementsByRole.REQUIREMENT_UIDColumn];
			}
			set
			{
				base[tableAnalysisProjectRequirementsByRole.REQUIREMENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AnalysisProjectRequirementsByRoleRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAnalysisProjectRequirementsByRole = (AnalysisProjectRequirementsByRoleDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisRowChangeEvent : EventArgs
	{
		private AnalysisRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRowChangeEvent(AnalysisRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisProjectsRowChangeEvent : EventArgs
	{
		private AnalysisProjectsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectsRowChangeEvent(AnalysisProjectsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisPriorityDataRowChangeEvent : EventArgs
	{
		private AnalysisPriorityDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPriorityDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPriorityDataRowChangeEvent(AnalysisPriorityDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisProjectImpactRowChangeEvent : EventArgs
	{
		private AnalysisProjectImpactRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectImpactRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectImpactRowChangeEvent(AnalysisProjectImpactRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisOptimizerSolutionsRowChangeEvent : EventArgs
	{
		private AnalysisOptimizerSolutionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisOptimizerSolutionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisOptimizerSolutionsRowChangeEvent(AnalysisOptimizerSolutionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisPlannerSolutionsRowChangeEvent : EventArgs
	{
		private AnalysisPlannerSolutionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPlannerSolutionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisPlannerSolutionsRowChangeEvent(AnalysisPlannerSolutionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisRemainingCapacityByRoleRowChangeEvent : EventArgs
	{
		private AnalysisRemainingCapacityByRoleRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRemainingCapacityByRoleRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRemainingCapacityByRoleRowChangeEvent(AnalysisRemainingCapacityByRoleRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisRoleRatesRowChangeEvent : EventArgs
	{
		private AnalysisRoleRatesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRoleRatesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisRoleRatesRowChangeEvent(AnalysisRoleRatesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AnalysisProjectRequirementsByRoleRowChangeEvent : EventArgs
	{
		private AnalysisProjectRequirementsByRoleRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectRequirementsByRoleRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AnalysisProjectRequirementsByRoleRowChangeEvent(AnalysisProjectRequirementsByRoleRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private AnalysisDataTable tableAnalysis;

	private AnalysisProjectsDataTable tableAnalysisProjects;

	private AnalysisPriorityDataDataTable tableAnalysisPriorityData;

	private AnalysisProjectImpactDataTable tableAnalysisProjectImpact;

	private AnalysisOptimizerSolutionsDataTable tableAnalysisOptimizerSolutions;

	private AnalysisPlannerSolutionsDataTable tableAnalysisPlannerSolutions;

	private AnalysisRemainingCapacityByRoleDataTable tableAnalysisRemainingCapacityByRole;

	private AnalysisRoleRatesDataTable tableAnalysisRoleRates;

	private AnalysisProjectRequirementsByRoleDataTable tableAnalysisProjectRequirementsByRole;

	private DataRelation relationFK_Analysis_AnalysisProjects;

	private DataRelation relationFK_Analysis_AnalysisPriorityData;

	private DataRelation relationFK_AnalysisProjects_AnalysisProjectImpact;

	private DataRelation relationFK_Analysis_AnalysisOptimizerSolutions;

	private DataRelation relationFK_Analysis_AnalysisPlannerSolutions;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisDataTable Analysis => tableAnalysis;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisProjectsDataTable AnalysisProjects => tableAnalysisProjects;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisPriorityDataDataTable AnalysisPriorityData => tableAnalysisPriorityData;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisProjectImpactDataTable AnalysisProjectImpact => tableAnalysisProjectImpact;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisOptimizerSolutionsDataTable AnalysisOptimizerSolutions => tableAnalysisOptimizerSolutions;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisPlannerSolutionsDataTable AnalysisPlannerSolutions => tableAnalysisPlannerSolutions;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisRemainingCapacityByRoleDataTable AnalysisRemainingCapacityByRole => tableAnalysisRemainingCapacityByRole;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisRoleRatesDataTable AnalysisRoleRates => tableAnalysisRoleRates;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisProjectRequirementsByRoleDataTable AnalysisProjectRequirementsByRole => tableAnalysisProjectRequirementsByRole;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AnalysisPriorityData, "MIN_VALUE", "WEIGHT", "MD_PROP_NAME", "MD_PROP_UID", "MAX_VALUE", "ANALYSIS_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AnalysisRemainingCapacityByRole, "REM_CAPACITY_UID", "START_DATE", "CUSTOM_FIELD_UID", "ANALYSIS_UID", "LT_STRUCT_UID", "REM_CAPACITY", "END_DATE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Analysis, "ANALYSIS_NAME", "CREATED_DATE", "PROJECT_IMPACT_CF_UID", "ROLE_CUSTOM_FIELD_UID", "ANALYSIS_TYPE", "FILTER_RESOURCES_RBS_NAME", "TIME_SCALE", "FORCE_IN_ALIAS_LT_UID", "PRIORITIZATION_TYPE", "LAST_UPDATED_BY_RES_NAME", "ANALYSIS_DESCRIPTION", "FILTER_RESOURCES_BY_RBS", "PRIORITIZATION_UID", "FILTER_RESOURCES_BY_DEP", "HORIZON_START_DATE", "ALT_PROJ_START_DATE_CF_UID", "USE_ALT_PROJ_DATES_FOR_RES_PLAN", "MOD_DATE", "CREATED_BY_RES_NAME", "CREATED_BY_RES_UID", "FORCE_OUT_ALIAS_LT_UID", "DEPARTMENT_NAME", "HORIZON_END_DATE", "PROJECT_IMPACT_CF_NAME", "ALT_PROJ_END_DATE_CF_UID", "ANALYSIS_UID", "FILTER_RESOURCES_RBS_VAL", "LAST_UPDATED_BY_RES_UID", "HARD_CONSTRAINT_CF_NAME", "HARD_CONSTRAINT_CF_UID", "DEPARTMENT_UID", "BOOKING_TYPE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AnalysisProjectImpact, "DRIVER_UID", "PROJ_UID", "ANALYSIS_UID", "LT_STRUCT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AnalysisOptimizerSolutions, "LAST_UPDATED_BY_RES_NAME", "CREATED_DATE", "ANALYSIS_UID", "CREATED_BY_RES_UID", "SOLUTION_UID", "LAST_UPDATED_BY_RES_UID", "FRONTIER_UID", "SOLUTION_DESCRIPTION", "SOLUTION_NAME", "MOD_DATE", "OPT_USE_DEPENDENCIES", "CREATED_BY_RES_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AnalysisRoleRates, "CUSTOM_FIELD_UID", "ANALYSIS_UID", "LT_STRUCT_UID", "STANDARD_RATE", "RATE_TABLE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AnalysisPlannerSolutions, "CREATED_DATE", "CREATED_BY_RES_UID", "SOLUTION_UID", "CONSTRAINT_TYPE", "ALLOCATION_THRESHOLD", "OPT_ENF_PROJ_DEP", "LAST_UPDATED_BY_RES_NAME", "ANALYSIS_UID", "HIRING_TYPE", "LAST_UPDATED_BY_RES_UID", "RATE_TABLE", "SOLUTION_DESCRIPTION", "FRONTIER_UID", "OPTIMIZER_SOLUTION_UID", "SOLUTION_NAME", "MOD_DATE", "OPT_ENF_SCHEDULING_CONS", "CONSTRAINT_VALUE", "CREATED_BY_RES_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AnalysisProjects, "DURATION", "PROJ_NAME", "ANALYSIS_UID", "FNLT", "ABSOLUTE_PRIORITY", "START_DATE", "ORIGINAL_END_DATE", "PRIORITY", "ORIGINAL_START_DATE", "PROJ_UID", "SNET", "LOCKED");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AnalysisProjectRequirementsByRole, "START_DATE", "PROJECT_REQUIREMENT", "CUSTOM_FIELD_UID", "PROJ_UID", "ANALYSIS_UID", "REQUIREMENT_UID", "LT_STRUCT_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AnalysisDataSet()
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
	protected AnalysisDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Analysis"] != null)
			{
				base.Tables.Add(new AnalysisDataTable(dataSet.Tables["Analysis"]));
			}
			if (dataSet.Tables["AnalysisProjects"] != null)
			{
				base.Tables.Add(new AnalysisProjectsDataTable(dataSet.Tables["AnalysisProjects"]));
			}
			if (dataSet.Tables["AnalysisPriorityData"] != null)
			{
				base.Tables.Add(new AnalysisPriorityDataDataTable(dataSet.Tables["AnalysisPriorityData"]));
			}
			if (dataSet.Tables["AnalysisProjectImpact"] != null)
			{
				base.Tables.Add(new AnalysisProjectImpactDataTable(dataSet.Tables["AnalysisProjectImpact"]));
			}
			if (dataSet.Tables["AnalysisOptimizerSolutions"] != null)
			{
				base.Tables.Add(new AnalysisOptimizerSolutionsDataTable(dataSet.Tables["AnalysisOptimizerSolutions"]));
			}
			if (dataSet.Tables["AnalysisPlannerSolutions"] != null)
			{
				base.Tables.Add(new AnalysisPlannerSolutionsDataTable(dataSet.Tables["AnalysisPlannerSolutions"]));
			}
			if (dataSet.Tables["AnalysisRemainingCapacityByRole"] != null)
			{
				base.Tables.Add(new AnalysisRemainingCapacityByRoleDataTable(dataSet.Tables["AnalysisRemainingCapacityByRole"]));
			}
			if (dataSet.Tables["AnalysisRoleRates"] != null)
			{
				base.Tables.Add(new AnalysisRoleRatesDataTable(dataSet.Tables["AnalysisRoleRates"]));
			}
			if (dataSet.Tables["AnalysisProjectRequirementsByRole"] != null)
			{
				base.Tables.Add(new AnalysisProjectRequirementsByRoleDataTable(dataSet.Tables["AnalysisProjectRequirementsByRole"]));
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
		AnalysisDataSet analysisDataSet = (AnalysisDataSet)base.Clone();
		analysisDataSet.InitVars();
		analysisDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return analysisDataSet;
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
			if (dataSet.Tables["Analysis"] != null)
			{
				base.Tables.Add(new AnalysisDataTable(dataSet.Tables["Analysis"]));
			}
			if (dataSet.Tables["AnalysisProjects"] != null)
			{
				base.Tables.Add(new AnalysisProjectsDataTable(dataSet.Tables["AnalysisProjects"]));
			}
			if (dataSet.Tables["AnalysisPriorityData"] != null)
			{
				base.Tables.Add(new AnalysisPriorityDataDataTable(dataSet.Tables["AnalysisPriorityData"]));
			}
			if (dataSet.Tables["AnalysisProjectImpact"] != null)
			{
				base.Tables.Add(new AnalysisProjectImpactDataTable(dataSet.Tables["AnalysisProjectImpact"]));
			}
			if (dataSet.Tables["AnalysisOptimizerSolutions"] != null)
			{
				base.Tables.Add(new AnalysisOptimizerSolutionsDataTable(dataSet.Tables["AnalysisOptimizerSolutions"]));
			}
			if (dataSet.Tables["AnalysisPlannerSolutions"] != null)
			{
				base.Tables.Add(new AnalysisPlannerSolutionsDataTable(dataSet.Tables["AnalysisPlannerSolutions"]));
			}
			if (dataSet.Tables["AnalysisRemainingCapacityByRole"] != null)
			{
				base.Tables.Add(new AnalysisRemainingCapacityByRoleDataTable(dataSet.Tables["AnalysisRemainingCapacityByRole"]));
			}
			if (dataSet.Tables["AnalysisRoleRates"] != null)
			{
				base.Tables.Add(new AnalysisRoleRatesDataTable(dataSet.Tables["AnalysisRoleRates"]));
			}
			if (dataSet.Tables["AnalysisProjectRequirementsByRole"] != null)
			{
				base.Tables.Add(new AnalysisProjectRequirementsByRoleDataTable(dataSet.Tables["AnalysisProjectRequirementsByRole"]));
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
		tableAnalysis = (AnalysisDataTable)base.Tables["Analysis"];
		if (initTable && tableAnalysis != null)
		{
			tableAnalysis.InitVars();
		}
		tableAnalysisProjects = (AnalysisProjectsDataTable)base.Tables["AnalysisProjects"];
		if (initTable && tableAnalysisProjects != null)
		{
			tableAnalysisProjects.InitVars();
		}
		tableAnalysisPriorityData = (AnalysisPriorityDataDataTable)base.Tables["AnalysisPriorityData"];
		if (initTable && tableAnalysisPriorityData != null)
		{
			tableAnalysisPriorityData.InitVars();
		}
		tableAnalysisProjectImpact = (AnalysisProjectImpactDataTable)base.Tables["AnalysisProjectImpact"];
		if (initTable && tableAnalysisProjectImpact != null)
		{
			tableAnalysisProjectImpact.InitVars();
		}
		tableAnalysisOptimizerSolutions = (AnalysisOptimizerSolutionsDataTable)base.Tables["AnalysisOptimizerSolutions"];
		if (initTable && tableAnalysisOptimizerSolutions != null)
		{
			tableAnalysisOptimizerSolutions.InitVars();
		}
		tableAnalysisPlannerSolutions = (AnalysisPlannerSolutionsDataTable)base.Tables["AnalysisPlannerSolutions"];
		if (initTable && tableAnalysisPlannerSolutions != null)
		{
			tableAnalysisPlannerSolutions.InitVars();
		}
		tableAnalysisRemainingCapacityByRole = (AnalysisRemainingCapacityByRoleDataTable)base.Tables["AnalysisRemainingCapacityByRole"];
		if (initTable && tableAnalysisRemainingCapacityByRole != null)
		{
			tableAnalysisRemainingCapacityByRole.InitVars();
		}
		tableAnalysisRoleRates = (AnalysisRoleRatesDataTable)base.Tables["AnalysisRoleRates"];
		if (initTable && tableAnalysisRoleRates != null)
		{
			tableAnalysisRoleRates.InitVars();
		}
		tableAnalysisProjectRequirementsByRole = (AnalysisProjectRequirementsByRoleDataTable)base.Tables["AnalysisProjectRequirementsByRole"];
		if (initTable && tableAnalysisProjectRequirementsByRole != null)
		{
			tableAnalysisProjectRequirementsByRole.InitVars();
		}
		relationFK_Analysis_AnalysisProjects = Relations["FK_Analysis_AnalysisProjects"];
		relationFK_Analysis_AnalysisPriorityData = Relations["FK_Analysis_AnalysisPriorityData"];
		relationFK_AnalysisProjects_AnalysisProjectImpact = Relations["FK_AnalysisProjects_AnalysisProjectImpact"];
		relationFK_Analysis_AnalysisOptimizerSolutions = Relations["FK_Analysis_AnalysisOptimizerSolutions"];
		relationFK_Analysis_AnalysisPlannerSolutions = Relations["FK_Analysis_AnalysisPlannerSolutions"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "AnalysisDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/AnalysisDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableAnalysis = new AnalysisDataTable();
		base.Tables.Add(tableAnalysis);
		tableAnalysisProjects = new AnalysisProjectsDataTable();
		base.Tables.Add(tableAnalysisProjects);
		tableAnalysisPriorityData = new AnalysisPriorityDataDataTable();
		base.Tables.Add(tableAnalysisPriorityData);
		tableAnalysisProjectImpact = new AnalysisProjectImpactDataTable();
		base.Tables.Add(tableAnalysisProjectImpact);
		tableAnalysisOptimizerSolutions = new AnalysisOptimizerSolutionsDataTable();
		base.Tables.Add(tableAnalysisOptimizerSolutions);
		tableAnalysisPlannerSolutions = new AnalysisPlannerSolutionsDataTable();
		base.Tables.Add(tableAnalysisPlannerSolutions);
		tableAnalysisRemainingCapacityByRole = new AnalysisRemainingCapacityByRoleDataTable();
		base.Tables.Add(tableAnalysisRemainingCapacityByRole);
		tableAnalysisRoleRates = new AnalysisRoleRatesDataTable();
		base.Tables.Add(tableAnalysisRoleRates);
		tableAnalysisProjectRequirementsByRole = new AnalysisProjectRequirementsByRoleDataTable();
		base.Tables.Add(tableAnalysisProjectRequirementsByRole);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_Analysis_AnalysisProjects", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisProjects.ANALYSIS_UIDColumn });
		tableAnalysisProjects.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Analysis_AnalysisPriorityData", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisPriorityData.ANALYSIS_UIDColumn });
		tableAnalysisPriorityData.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_AnalysisProjects_AnalysisProjectImpact", new DataColumn[2] { tableAnalysisProjects.ANALYSIS_UIDColumn, tableAnalysisProjects.PROJ_UIDColumn }, new DataColumn[2] { tableAnalysisProjectImpact.ANALYSIS_UIDColumn, tableAnalysisProjectImpact.PROJ_UIDColumn });
		tableAnalysisProjectImpact.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Analysis_AnalysisOptimizerSolutions", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisOptimizerSolutions.ANALYSIS_UIDColumn });
		tableAnalysisOptimizerSolutions.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Analysis_AnalysisPlannerSolutions", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisPlannerSolutions.ANALYSIS_UIDColumn });
		tableAnalysisPlannerSolutions.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Analysis_AnalysisRemainingCapacityByRole", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisRemainingCapacityByRole.ANALYSIS_UIDColumn });
		tableAnalysisRemainingCapacityByRole.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_Analysis_AnalysisRoleRates", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisRoleRates.ANALYSIS_UIDColumn });
		tableAnalysisRoleRates.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_AnalysisProjects_AnalysisProjectRequirementsByRole", new DataColumn[2] { tableAnalysisProjects.ANALYSIS_UIDColumn, tableAnalysisProjects.PROJ_UIDColumn }, new DataColumn[2] { tableAnalysisProjectRequirementsByRole.ANALYSIS_UIDColumn, tableAnalysisProjectRequirementsByRole.PROJ_UIDColumn });
		tableAnalysisProjectRequirementsByRole.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		relationFK_Analysis_AnalysisProjects = new DataRelation("FK_Analysis_AnalysisProjects", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisProjects.ANALYSIS_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Analysis_AnalysisProjects);
		relationFK_Analysis_AnalysisPriorityData = new DataRelation("FK_Analysis_AnalysisPriorityData", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisPriorityData.ANALYSIS_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Analysis_AnalysisPriorityData);
		relationFK_AnalysisProjects_AnalysisProjectImpact = new DataRelation("FK_AnalysisProjects_AnalysisProjectImpact", new DataColumn[2] { tableAnalysisProjects.ANALYSIS_UIDColumn, tableAnalysisProjects.PROJ_UIDColumn }, new DataColumn[2] { tableAnalysisProjectImpact.ANALYSIS_UIDColumn, tableAnalysisProjectImpact.PROJ_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_AnalysisProjects_AnalysisProjectImpact);
		relationFK_Analysis_AnalysisOptimizerSolutions = new DataRelation("FK_Analysis_AnalysisOptimizerSolutions", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisOptimizerSolutions.ANALYSIS_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Analysis_AnalysisOptimizerSolutions);
		relationFK_Analysis_AnalysisPlannerSolutions = new DataRelation("FK_Analysis_AnalysisPlannerSolutions", new DataColumn[1] { tableAnalysis.ANALYSIS_UIDColumn }, new DataColumn[1] { tableAnalysisPlannerSolutions.ANALYSIS_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_Analysis_AnalysisPlannerSolutions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysis()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysisProjects()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysisPriorityData()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysisProjectImpact()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysisOptimizerSolutions()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysisPlannerSolutions()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysisRemainingCapacityByRole()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysisRoleRates()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAnalysisProjectRequirementsByRole()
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
		AnalysisDataSet analysisDataSet = new AnalysisDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = analysisDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = analysisDataSet.GetSchemaSerializable();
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
