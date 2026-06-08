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
[XmlRoot("ProjectTimesheetLinesDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ProjectTimesheetLinesDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectTimesheetLinesRowChangeEventHandler(object sender, ProjectTimesheetLinesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ActualsRowChangeEventHandler(object sender, ActualsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CustomFieldsRowChangeEventHandler(object sender, CustomFieldsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectTimesheetLinesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_LINE_UID;

		private DataColumn columnTS_UID;

		private DataColumn columnTS_NAME;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnRES_NAME;

		private DataColumn columnMGR_UID;

		private DataColumn columnMGR_NAME;

		private DataColumn columnTASK_NAME;

		private DataColumn columnTS_CREATOR_RES_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnWPRD_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTS_LINE_CLASS_UID;

		private DataColumn columnTS_LINE_COMMENT;

		private DataColumn columnTS_LINE_VALIDATION_TYPE;

		private DataColumn columnTS_LINE_CACHED_ASSIGN_NAME;

		private DataColumn columnTS_LINE_CACHED_PROJ_NAME;

		private DataColumn columnTS_LINE_CACHED_PROJ_REVISION_COUNTER;

		private DataColumn columnTS_LINE_CACHED_PROJ_REVISION_RANK;

		private DataColumn columnTS_LINE_IS_CACHED;

		private DataColumn columnTS_LINE_ACT_SUM_VALUE;

		private DataColumn columnTS_LINE_APPROVER_UID;

		private DataColumn columnTS_LINE_CACHED_APPROVER_RES_NAME;

		private DataColumn columnTS_LINE_STATUS;

		private DataColumn columnTS_LINE_ASSN_LAST_WORK;

		private DataColumn columnTS_LINE_TASK_HIERARCHY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_UIDColumn => columnTS_LINE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_UIDColumn => columnTS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_NAMEColumn => columnTS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MGR_UIDColumn => columnMGR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MGR_NAMEColumn => columnMGR_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_CREATOR_RES_UIDColumn => columnTS_CREATOR_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPRD_UIDColumn => columnWPRD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_UIDColumn => columnTS_LINE_CLASS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_COMMENTColumn => columnTS_LINE_COMMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_VALIDATION_TYPEColumn => columnTS_LINE_VALIDATION_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_ASSIGN_NAMEColumn => columnTS_LINE_CACHED_ASSIGN_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_PROJ_NAMEColumn => columnTS_LINE_CACHED_PROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn => columnTS_LINE_CACHED_PROJ_REVISION_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_PROJ_REVISION_RANKColumn => columnTS_LINE_CACHED_PROJ_REVISION_RANK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_IS_CACHEDColumn => columnTS_LINE_IS_CACHED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_ACT_SUM_VALUEColumn => columnTS_LINE_ACT_SUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_APPROVER_UIDColumn => columnTS_LINE_APPROVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CACHED_APPROVER_RES_NAMEColumn => columnTS_LINE_CACHED_APPROVER_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_STATUSColumn => columnTS_LINE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_ASSN_LAST_WORKColumn => columnTS_LINE_ASSN_LAST_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_TASK_HIERARCHYColumn => columnTS_LINE_TASK_HIERARCHY;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesRow this[int index] => (ProjectTimesheetLinesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectTimesheetLinesRowChangeEventHandler ProjectTimesheetLinesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectTimesheetLinesRowChangeEventHandler ProjectTimesheetLinesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectTimesheetLinesRowChangeEventHandler ProjectTimesheetLinesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectTimesheetLinesRowChangeEventHandler ProjectTimesheetLinesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesDataTable()
		{
			base.TableName = "ProjectTimesheetLines";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectTimesheetLinesDataTable(DataTable table)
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
		protected ProjectTimesheetLinesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectTimesheetLinesRow(ProjectTimesheetLinesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesRow AddProjectTimesheetLinesRow(Guid TS_LINE_UID, Guid TS_UID, string TS_NAME, string PROJ_NAME, string RES_NAME, Guid MGR_UID, string MGR_NAME, string TASK_NAME, Guid TS_CREATOR_RES_UID, Guid RES_UID, Guid WPRD_UID, Guid ASSN_UID, Guid TASK_UID, Guid PROJ_UID, Guid TS_LINE_CLASS_UID, string TS_LINE_COMMENT, byte TS_LINE_VALIDATION_TYPE, string TS_LINE_CACHED_ASSIGN_NAME, string TS_LINE_CACHED_PROJ_NAME, string TS_LINE_CACHED_PROJ_REVISION_COUNTER, string TS_LINE_CACHED_PROJ_REVISION_RANK, string TS_LINE_IS_CACHED, decimal TS_LINE_ACT_SUM_VALUE, Guid TS_LINE_APPROVER_UID, string TS_LINE_CACHED_APPROVER_RES_NAME, byte TS_LINE_STATUS, decimal TS_LINE_ASSN_LAST_WORK, string TS_LINE_TASK_HIERARCHY)
		{
			ProjectTimesheetLinesRow projectTimesheetLinesRow = (ProjectTimesheetLinesRow)NewRow();
			object[] itemArray = new object[28]
			{
				TS_LINE_UID, TS_UID, TS_NAME, PROJ_NAME, RES_NAME, MGR_UID, MGR_NAME, TASK_NAME, TS_CREATOR_RES_UID, RES_UID,
				WPRD_UID, ASSN_UID, TASK_UID, PROJ_UID, TS_LINE_CLASS_UID, TS_LINE_COMMENT, TS_LINE_VALIDATION_TYPE, TS_LINE_CACHED_ASSIGN_NAME, TS_LINE_CACHED_PROJ_NAME, TS_LINE_CACHED_PROJ_REVISION_COUNTER,
				TS_LINE_CACHED_PROJ_REVISION_RANK, TS_LINE_IS_CACHED, TS_LINE_ACT_SUM_VALUE, TS_LINE_APPROVER_UID, TS_LINE_CACHED_APPROVER_RES_NAME, TS_LINE_STATUS, TS_LINE_ASSN_LAST_WORK, TS_LINE_TASK_HIERARCHY
			};
			projectTimesheetLinesRow.ItemArray = itemArray;
			base.Rows.Add(projectTimesheetLinesRow);
			return projectTimesheetLinesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesRow FindByTS_LINE_UID(Guid TS_LINE_UID)
		{
			return (ProjectTimesheetLinesRow)base.Rows.Find(new object[1] { TS_LINE_UID });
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
			ProjectTimesheetLinesDataTable projectTimesheetLinesDataTable = (ProjectTimesheetLinesDataTable)base.Clone();
			projectTimesheetLinesDataTable.InitVars();
			return projectTimesheetLinesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectTimesheetLinesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_LINE_UID = base.Columns["TS_LINE_UID"];
			columnTS_UID = base.Columns["TS_UID"];
			columnTS_NAME = base.Columns["TS_NAME"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnMGR_UID = base.Columns["MGR_UID"];
			columnMGR_NAME = base.Columns["MGR_NAME"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnTS_CREATOR_RES_UID = base.Columns["TS_CREATOR_RES_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnWPRD_UID = base.Columns["WPRD_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTS_LINE_CLASS_UID = base.Columns["TS_LINE_CLASS_UID"];
			columnTS_LINE_COMMENT = base.Columns["TS_LINE_COMMENT"];
			columnTS_LINE_VALIDATION_TYPE = base.Columns["TS_LINE_VALIDATION_TYPE"];
			columnTS_LINE_CACHED_ASSIGN_NAME = base.Columns["TS_LINE_CACHED_ASSIGN_NAME"];
			columnTS_LINE_CACHED_PROJ_NAME = base.Columns["TS_LINE_CACHED_PROJ_NAME"];
			columnTS_LINE_CACHED_PROJ_REVISION_COUNTER = base.Columns["TS_LINE_CACHED_PROJ_REVISION_COUNTER"];
			columnTS_LINE_CACHED_PROJ_REVISION_RANK = base.Columns["TS_LINE_CACHED_PROJ_REVISION_RANK"];
			columnTS_LINE_IS_CACHED = base.Columns["TS_LINE_IS_CACHED"];
			columnTS_LINE_ACT_SUM_VALUE = base.Columns["TS_LINE_ACT_SUM_VALUE"];
			columnTS_LINE_APPROVER_UID = base.Columns["TS_LINE_APPROVER_UID"];
			columnTS_LINE_CACHED_APPROVER_RES_NAME = base.Columns["TS_LINE_CACHED_APPROVER_RES_NAME"];
			columnTS_LINE_STATUS = base.Columns["TS_LINE_STATUS"];
			columnTS_LINE_ASSN_LAST_WORK = base.Columns["TS_LINE_ASSN_LAST_WORK"];
			columnTS_LINE_TASK_HIERARCHY = base.Columns["TS_LINE_TASK_HIERARCHY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_LINE_UID = new DataColumn("TS_LINE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_UID);
			columnTS_UID = new DataColumn("TS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_UID);
			columnTS_NAME = new DataColumn("TS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_NAME);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnMGR_UID = new DataColumn("MGR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMGR_UID);
			columnMGR_NAME = new DataColumn("MGR_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMGR_NAME);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnTS_CREATOR_RES_UID = new DataColumn("TS_CREATOR_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_CREATOR_RES_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnWPRD_UID = new DataColumn("WPRD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWPRD_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTS_LINE_CLASS_UID = new DataColumn("TS_LINE_CLASS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_UID);
			columnTS_LINE_COMMENT = new DataColumn("TS_LINE_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_COMMENT);
			columnTS_LINE_VALIDATION_TYPE = new DataColumn("TS_LINE_VALIDATION_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_VALIDATION_TYPE);
			columnTS_LINE_CACHED_ASSIGN_NAME = new DataColumn("TS_LINE_CACHED_ASSIGN_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_ASSIGN_NAME);
			columnTS_LINE_CACHED_PROJ_NAME = new DataColumn("TS_LINE_CACHED_PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_PROJ_NAME);
			columnTS_LINE_CACHED_PROJ_REVISION_COUNTER = new DataColumn("TS_LINE_CACHED_PROJ_REVISION_COUNTER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_PROJ_REVISION_COUNTER);
			columnTS_LINE_CACHED_PROJ_REVISION_RANK = new DataColumn("TS_LINE_CACHED_PROJ_REVISION_RANK", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_PROJ_REVISION_RANK);
			columnTS_LINE_IS_CACHED = new DataColumn("TS_LINE_IS_CACHED", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_IS_CACHED);
			columnTS_LINE_ACT_SUM_VALUE = new DataColumn("TS_LINE_ACT_SUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_ACT_SUM_VALUE);
			columnTS_LINE_APPROVER_UID = new DataColumn("TS_LINE_APPROVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_APPROVER_UID);
			columnTS_LINE_CACHED_APPROVER_RES_NAME = new DataColumn("TS_LINE_CACHED_APPROVER_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CACHED_APPROVER_RES_NAME);
			columnTS_LINE_STATUS = new DataColumn("TS_LINE_STATUS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_STATUS);
			columnTS_LINE_ASSN_LAST_WORK = new DataColumn("TS_LINE_ASSN_LAST_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_ASSN_LAST_WORK);
			columnTS_LINE_TASK_HIERARCHY = new DataColumn("TS_LINE_TASK_HIERARCHY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_TASK_HIERARCHY);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnTS_LINE_UID }, isPrimaryKey: true));
			columnTS_LINE_UID.AllowDBNull = false;
			columnTS_LINE_UID.Unique = true;
			columnTS_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnWPRD_UID.AllowDBNull = false;
			columnTS_LINE_CLASS_UID.AllowDBNull = false;
			columnTS_LINE_COMMENT.DefaultValue = "";
			columnTS_LINE_VALIDATION_TYPE.AllowDBNull = false;
			columnTS_LINE_CACHED_ASSIGN_NAME.AllowDBNull = false;
			columnTS_LINE_CACHED_ASSIGN_NAME.DefaultValue = "";
			columnTS_LINE_CACHED_PROJ_NAME.AllowDBNull = false;
			columnTS_LINE_CACHED_PROJ_NAME.DefaultValue = "";
			columnTS_LINE_ACT_SUM_VALUE.ReadOnly = true;
			columnTS_LINE_CACHED_APPROVER_RES_NAME.DefaultValue = "";
			columnTS_LINE_ASSN_LAST_WORK.ReadOnly = true;
			columnTS_LINE_TASK_HIERARCHY.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesRow NewProjectTimesheetLinesRow()
		{
			return (ProjectTimesheetLinesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectTimesheetLinesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectTimesheetLinesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectTimesheetLinesRowChanged != null)
			{
				this.ProjectTimesheetLinesRowChanged(this, new ProjectTimesheetLinesRowChangeEvent((ProjectTimesheetLinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectTimesheetLinesRowChanging != null)
			{
				this.ProjectTimesheetLinesRowChanging(this, new ProjectTimesheetLinesRowChangeEvent((ProjectTimesheetLinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectTimesheetLinesRowDeleted != null)
			{
				this.ProjectTimesheetLinesRowDeleted(this, new ProjectTimesheetLinesRowChangeEvent((ProjectTimesheetLinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectTimesheetLinesRowDeleting != null)
			{
				this.ProjectTimesheetLinesRowDeleting(this, new ProjectTimesheetLinesRowChangeEvent((ProjectTimesheetLinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectTimesheetLinesRow(ProjectTimesheetLinesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectTimesheetLinesDataSet projectTimesheetLinesDataSet = new ProjectTimesheetLinesDataSet();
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
			xmlSchemaAttribute.FixedValue = projectTimesheetLinesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectTimesheetLinesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectTimesheetLinesDataSet.GetSchemaSerializable();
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
	public class ActualsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_LINE_UID;

		private DataColumn columnTS_ACT_START_DATE;

		private DataColumn columnTS_ACT_FINISH_DATE;

		private DataColumn columnTS_ACT_COMMENT;

		private DataColumn columnTS_ACT_PLAN_VALUE;

		private DataColumn columnTS_ACT_VALUE;

		private DataColumn columnTS_ACT_OVT_VALUE;

		private DataColumn columnTS_ACT_NON_BILLABLE_VALUE;

		private DataColumn columnTS_ACT_NON_BILLABLE_OVT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_UIDColumn => columnTS_LINE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_START_DATEColumn => columnTS_ACT_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_FINISH_DATEColumn => columnTS_ACT_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_COMMENTColumn => columnTS_ACT_COMMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_PLAN_VALUEColumn => columnTS_ACT_PLAN_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_VALUEColumn => columnTS_ACT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_OVT_VALUEColumn => columnTS_ACT_OVT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_NON_BILLABLE_VALUEColumn => columnTS_ACT_NON_BILLABLE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_NON_BILLABLE_OVT_VALUEColumn => columnTS_ACT_NON_BILLABLE_OVT_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow this[int index] => (ActualsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActualsRowChangeEventHandler ActualsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActualsRowChangeEventHandler ActualsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActualsRowChangeEventHandler ActualsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ActualsRowChangeEventHandler ActualsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsDataTable()
		{
			base.TableName = "Actuals";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ActualsDataTable(DataTable table)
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
		protected ActualsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddActualsRow(ActualsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow AddActualsRow(ProjectTimesheetLinesRow parentProjectTimesheetLinesRowByLines_Actuals, DateTime TS_ACT_START_DATE, DateTime TS_ACT_FINISH_DATE, string TS_ACT_COMMENT, decimal TS_ACT_PLAN_VALUE, decimal TS_ACT_VALUE, decimal TS_ACT_OVT_VALUE, decimal TS_ACT_NON_BILLABLE_VALUE, decimal TS_ACT_NON_BILLABLE_OVT_VALUE)
		{
			ActualsRow actualsRow = (ActualsRow)NewRow();
			object[] array = new object[9] { null, TS_ACT_START_DATE, TS_ACT_FINISH_DATE, TS_ACT_COMMENT, TS_ACT_PLAN_VALUE, TS_ACT_VALUE, TS_ACT_OVT_VALUE, TS_ACT_NON_BILLABLE_VALUE, TS_ACT_NON_BILLABLE_OVT_VALUE };
			if (parentProjectTimesheetLinesRowByLines_Actuals != null)
			{
				array[0] = parentProjectTimesheetLinesRowByLines_Actuals[0];
			}
			actualsRow.ItemArray = array;
			base.Rows.Add(actualsRow);
			return actualsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow FindByTS_LINE_UIDTS_ACT_START_DATE(Guid TS_LINE_UID, DateTime TS_ACT_START_DATE)
		{
			return (ActualsRow)base.Rows.Find(new object[2] { TS_LINE_UID, TS_ACT_START_DATE });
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
			ActualsDataTable actualsDataTable = (ActualsDataTable)base.Clone();
			actualsDataTable.InitVars();
			return actualsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ActualsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_LINE_UID = base.Columns["TS_LINE_UID"];
			columnTS_ACT_START_DATE = base.Columns["TS_ACT_START_DATE"];
			columnTS_ACT_FINISH_DATE = base.Columns["TS_ACT_FINISH_DATE"];
			columnTS_ACT_COMMENT = base.Columns["TS_ACT_COMMENT"];
			columnTS_ACT_PLAN_VALUE = base.Columns["TS_ACT_PLAN_VALUE"];
			columnTS_ACT_VALUE = base.Columns["TS_ACT_VALUE"];
			columnTS_ACT_OVT_VALUE = base.Columns["TS_ACT_OVT_VALUE"];
			columnTS_ACT_NON_BILLABLE_VALUE = base.Columns["TS_ACT_NON_BILLABLE_VALUE"];
			columnTS_ACT_NON_BILLABLE_OVT_VALUE = base.Columns["TS_ACT_NON_BILLABLE_OVT_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_LINE_UID = new DataColumn("TS_LINE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_UID);
			columnTS_ACT_START_DATE = new DataColumn("TS_ACT_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_START_DATE);
			columnTS_ACT_FINISH_DATE = new DataColumn("TS_ACT_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_FINISH_DATE);
			columnTS_ACT_COMMENT = new DataColumn("TS_ACT_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_COMMENT);
			columnTS_ACT_PLAN_VALUE = new DataColumn("TS_ACT_PLAN_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_PLAN_VALUE);
			columnTS_ACT_VALUE = new DataColumn("TS_ACT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_VALUE);
			columnTS_ACT_OVT_VALUE = new DataColumn("TS_ACT_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_OVT_VALUE);
			columnTS_ACT_NON_BILLABLE_VALUE = new DataColumn("TS_ACT_NON_BILLABLE_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_NON_BILLABLE_VALUE);
			columnTS_ACT_NON_BILLABLE_OVT_VALUE = new DataColumn("TS_ACT_NON_BILLABLE_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_NON_BILLABLE_OVT_VALUE);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnTS_LINE_UID, columnTS_ACT_START_DATE }, isPrimaryKey: true));
			columnTS_LINE_UID.AllowDBNull = false;
			columnTS_ACT_START_DATE.AllowDBNull = false;
			columnTS_ACT_FINISH_DATE.AllowDBNull = false;
			columnTS_ACT_PLAN_VALUE.DefaultValue = 0m;
			columnTS_ACT_VALUE.DefaultValue = 0m;
			columnTS_ACT_OVT_VALUE.DefaultValue = 0m;
			columnTS_ACT_NON_BILLABLE_VALUE.DefaultValue = 0m;
			columnTS_ACT_NON_BILLABLE_OVT_VALUE.DefaultValue = 0m;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow NewActualsRow()
		{
			return (ActualsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ActualsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ActualsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ActualsRowChanged != null)
			{
				this.ActualsRowChanged(this, new ActualsRowChangeEvent((ActualsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ActualsRowChanging != null)
			{
				this.ActualsRowChanging(this, new ActualsRowChangeEvent((ActualsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ActualsRowDeleted != null)
			{
				this.ActualsRowDeleted(this, new ActualsRowChangeEvent((ActualsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ActualsRowDeleting != null)
			{
				this.ActualsRowDeleting(this, new ActualsRowChangeEvent((ActualsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveActualsRow(ActualsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectTimesheetLinesDataSet projectTimesheetLinesDataSet = new ProjectTimesheetLinesDataSet();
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
			xmlSchemaAttribute.FixedValue = projectTimesheetLinesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ActualsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectTimesheetLinesDataSet.GetSchemaSerializable();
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
	public class CustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnTS_UID;

		private DataColumn columnTS_LINE_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnCODE_TEXT_VALUE;

		private DataColumn columnCODE_NUM_VALUE;

		private DataColumn columnCODE_DATE_VALUE;

		private DataColumn columnCODE_DUR_VALUE;

		private DataColumn columnCODE_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_UIDColumn => columnTS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_UIDColumn => columnTS_LINE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DATE_VALUEColumn => columnDATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_VALUEColumn => columnDUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NUM_VALUEColumn => columnNUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_FMTColumn => columnDUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn INDICATOR_VALUEColumn => columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_TEXT_VALUEColumn => columnCODE_TEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_NUM_VALUEColumn => columnCODE_NUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_DATE_VALUEColumn => columnCODE_DATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_DUR_VALUEColumn => columnCODE_DUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_DUR_FMTColumn => columnCODE_DUR_FMT;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow this[int index] => (CustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsDataTable()
		{
			base.TableName = "CustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldsDataTable(DataTable table)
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
		protected CustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCustomFieldsRow(CustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow AddCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid TS_UID, ProjectTimesheetLinesRow parentProjectTimesheetLinesRowByLines_CustomFields, Guid MD_PROP_UID, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE, Guid CODE_VALUE, string CODE_TEXT_VALUE, decimal CODE_NUM_VALUE, DateTime CODE_DATE_VALUE, int CODE_DUR_VALUE, byte CODE_DUR_FMT)
		{
			CustomFieldsRow customFieldsRow = (CustomFieldsRow)NewRow();
			object[] array = new object[19]
			{
				CUSTOM_FIELD_UID, TS_UID, null, MD_PROP_UID, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE, DATE_VALUE, DUR_VALUE,
				NUM_VALUE, DUR_FMT, INDICATOR_VALUE, CODE_VALUE, CODE_TEXT_VALUE, CODE_NUM_VALUE, CODE_DATE_VALUE, CODE_DUR_VALUE, CODE_DUR_FMT
			};
			if (parentProjectTimesheetLinesRowByLines_CustomFields != null)
			{
				array[2] = parentProjectTimesheetLinesRowByLines_CustomFields[0];
			}
			customFieldsRow.ItemArray = array;
			base.Rows.Add(customFieldsRow);
			return customFieldsRow;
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
			CustomFieldsDataTable customFieldsDataTable = (CustomFieldsDataTable)base.Clone();
			customFieldsDataTable.InitVars();
			return customFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnTS_UID = base.Columns["TS_UID"];
			columnTS_LINE_UID = base.Columns["TS_LINE_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnCODE_TEXT_VALUE = base.Columns["CODE_TEXT_VALUE"];
			columnCODE_NUM_VALUE = base.Columns["CODE_NUM_VALUE"];
			columnCODE_DATE_VALUE = base.Columns["CODE_DATE_VALUE"];
			columnCODE_DUR_VALUE = base.Columns["CODE_DUR_VALUE"];
			columnCODE_DUR_FMT = base.Columns["CODE_DUR_FMT"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnTS_UID = new DataColumn("TS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_UID);
			columnTS_LINE_UID = new DataColumn("TS_LINE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnDATE_VALUE = new DataColumn("DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDATE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnCODE_TEXT_VALUE = new DataColumn("CODE_TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCODE_TEXT_VALUE);
			columnCODE_NUM_VALUE = new DataColumn("CODE_NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCODE_NUM_VALUE);
			columnCODE_DATE_VALUE = new DataColumn("CODE_DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCODE_DATE_VALUE);
			columnCODE_DUR_VALUE = new DataColumn("CODE_DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCODE_DUR_VALUE);
			columnCODE_DUR_FMT = new DataColumn("CODE_DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnCODE_DUR_FMT);
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnTS_UID.AllowDBNull = false;
			columnTS_LINE_UID.AllowDBNull = false;
			columnTEXT_VALUE.MaxLength = 255;
			columnINDICATOR_VALUE.ReadOnly = true;
			columnCODE_TEXT_VALUE.MaxLength = 255;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow NewCustomFieldsRow()
		{
			return (CustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CustomFieldsRowChanged != null)
			{
				this.CustomFieldsRowChanged(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CustomFieldsRowChanging != null)
			{
				this.CustomFieldsRowChanging(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CustomFieldsRowDeleted != null)
			{
				this.CustomFieldsRowDeleted(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CustomFieldsRowDeleting != null)
			{
				this.CustomFieldsRowDeleting(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCustomFieldsRow(CustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ProjectTimesheetLinesDataSet projectTimesheetLinesDataSet = new ProjectTimesheetLinesDataSet();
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
			xmlSchemaAttribute.FixedValue = projectTimesheetLinesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = projectTimesheetLinesDataSet.GetSchemaSerializable();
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

	public class ProjectTimesheetLinesRow : DataRow
	{
		private ProjectTimesheetLinesDataTable tableProjectTimesheetLines;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableProjectTimesheetLines.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				return (Guid)base[tableProjectTimesheetLines.TS_UIDColumn];
			}
			set
			{
				base[tableProjectTimesheetLines.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.TS_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_NAME' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_NAMEColumn] = value;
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
					return (string)base[tableProjectTimesheetLines.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.PROJ_NAMEColumn] = value;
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
					return (string)base[tableProjectTimesheetLines.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MGR_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectTimesheetLines.MGR_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MGR_UID' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.MGR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MGR_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.MGR_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MGR_NAME' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.MGR_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TASK_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_CREATOR_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectTimesheetLines.TS_CREATOR_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_CREATOR_RES_UID' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_CREATOR_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableProjectTimesheetLines.RES_UIDColumn];
			}
			set
			{
				base[tableProjectTimesheetLines.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WPRD_UID
		{
			get
			{
				return (Guid)base[tableProjectTimesheetLines.WPRD_UIDColumn];
			}
			set
			{
				base[tableProjectTimesheetLines.WPRD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectTimesheetLines.ASSN_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UID' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectTimesheetLines.TASK_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_UID' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectTimesheetLines.PROJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_UID' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_CLASS_UID
		{
			get
			{
				return (Guid)base[tableProjectTimesheetLines.TS_LINE_CLASS_UIDColumn];
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_CLASS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_COMMENT
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.TS_LINE_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_COMMENT' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_LINE_VALIDATION_TYPE
		{
			get
			{
				return (byte)base[tableProjectTimesheetLines.TS_LINE_VALIDATION_TYPEColumn];
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_VALIDATION_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_ASSIGN_NAME
		{
			get
			{
				return (string)base[tableProjectTimesheetLines.TS_LINE_CACHED_ASSIGN_NAMEColumn];
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_CACHED_ASSIGN_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_PROJ_NAME
		{
			get
			{
				return (string)base[tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_NAMEColumn];
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_PROJ_REVISION_COUNTER
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CACHED_PROJ_REVISION_COUNTER' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_PROJ_REVISION_RANK
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_REVISION_RANKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CACHED_PROJ_REVISION_RANK' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_REVISION_RANKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_IS_CACHED
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.TS_LINE_IS_CACHEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_IS_CACHED' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_IS_CACHEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_LINE_ACT_SUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectTimesheetLines.TS_LINE_ACT_SUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_ACT_SUM_VALUE' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_ACT_SUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_APPROVER_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectTimesheetLines.TS_LINE_APPROVER_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_APPROVER_UID' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_APPROVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CACHED_APPROVER_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.TS_LINE_CACHED_APPROVER_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CACHED_APPROVER_RES_NAME' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_CACHED_APPROVER_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_LINE_STATUS
		{
			get
			{
				try
				{
					return (byte)base[tableProjectTimesheetLines.TS_LINE_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_STATUS' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_LINE_ASSN_LAST_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tableProjectTimesheetLines.TS_LINE_ASSN_LAST_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_ASSN_LAST_WORK' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_ASSN_LAST_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_TASK_HIERARCHY
		{
			get
			{
				try
				{
					return (string)base[tableProjectTimesheetLines.TS_LINE_TASK_HIERARCHYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_TASK_HIERARCHY' in table 'ProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectTimesheetLines.TS_LINE_TASK_HIERARCHYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectTimesheetLinesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectTimesheetLines = (ProjectTimesheetLinesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_NAMENull()
		{
			return IsNull(tableProjectTimesheetLines.TS_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_NAMENull()
		{
			base[tableProjectTimesheetLines.TS_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableProjectTimesheetLines.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableProjectTimesheetLines.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableProjectTimesheetLines.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableProjectTimesheetLines.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMGR_UIDNull()
		{
			return IsNull(tableProjectTimesheetLines.MGR_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMGR_UIDNull()
		{
			base[tableProjectTimesheetLines.MGR_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMGR_NAMENull()
		{
			return IsNull(tableProjectTimesheetLines.MGR_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMGR_NAMENull()
		{
			base[tableProjectTimesheetLines.MGR_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableProjectTimesheetLines.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableProjectTimesheetLines.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_CREATOR_RES_UIDNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_CREATOR_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_CREATOR_RES_UIDNull()
		{
			base[tableProjectTimesheetLines.TS_CREATOR_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UIDNull()
		{
			return IsNull(tableProjectTimesheetLines.ASSN_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UIDNull()
		{
			base[tableProjectTimesheetLines.ASSN_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_UIDNull()
		{
			return IsNull(tableProjectTimesheetLines.TASK_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_UIDNull()
		{
			base[tableProjectTimesheetLines.TASK_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_UIDNull()
		{
			return IsNull(tableProjectTimesheetLines.PROJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_UIDNull()
		{
			base[tableProjectTimesheetLines.PROJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_COMMENTNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_COMMENTNull()
		{
			base[tableProjectTimesheetLines.TS_LINE_COMMENTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CACHED_PROJ_REVISION_COUNTERNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CACHED_PROJ_REVISION_COUNTERNull()
		{
			base[tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_REVISION_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CACHED_PROJ_REVISION_RANKNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_REVISION_RANKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CACHED_PROJ_REVISION_RANKNull()
		{
			base[tableProjectTimesheetLines.TS_LINE_CACHED_PROJ_REVISION_RANKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_IS_CACHEDNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_IS_CACHEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_IS_CACHEDNull()
		{
			base[tableProjectTimesheetLines.TS_LINE_IS_CACHEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_ACT_SUM_VALUENull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_ACT_SUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_ACT_SUM_VALUENull()
		{
			base[tableProjectTimesheetLines.TS_LINE_ACT_SUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_APPROVER_UIDNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_APPROVER_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_APPROVER_UIDNull()
		{
			base[tableProjectTimesheetLines.TS_LINE_APPROVER_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CACHED_APPROVER_RES_NAMENull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_CACHED_APPROVER_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CACHED_APPROVER_RES_NAMENull()
		{
			base[tableProjectTimesheetLines.TS_LINE_CACHED_APPROVER_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_STATUSNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_STATUSNull()
		{
			base[tableProjectTimesheetLines.TS_LINE_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_ASSN_LAST_WORKNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_ASSN_LAST_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_ASSN_LAST_WORKNull()
		{
			base[tableProjectTimesheetLines.TS_LINE_ASSN_LAST_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_TASK_HIERARCHYNull()
		{
			return IsNull(tableProjectTimesheetLines.TS_LINE_TASK_HIERARCHYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_TASK_HIERARCHYNull()
		{
			base[tableProjectTimesheetLines.TS_LINE_TASK_HIERARCHYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow[] GetActualsRows()
		{
			if (base.Table.ChildRelations["Lines_Actuals"] == null)
			{
				return new ActualsRow[0];
			}
			return (ActualsRow[])GetChildRows(base.Table.ChildRelations["Lines_Actuals"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow[] GetCustomFieldsRows()
		{
			if (base.Table.ChildRelations["Lines_CustomFields"] == null)
			{
				return new CustomFieldsRow[0];
			}
			return (CustomFieldsRow[])GetChildRows(base.Table.ChildRelations["Lines_CustomFields"]);
		}
	}

	public class ActualsRow : DataRow
	{
		private ActualsDataTable tableActuals;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableActuals.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableActuals.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_START_DATE
		{
			get
			{
				return (DateTime)base[tableActuals.TS_ACT_START_DATEColumn];
			}
			set
			{
				base[tableActuals.TS_ACT_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_FINISH_DATE
		{
			get
			{
				return (DateTime)base[tableActuals.TS_ACT_FINISH_DATEColumn];
			}
			set
			{
				base[tableActuals.TS_ACT_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_ACT_COMMENT
		{
			get
			{
				try
				{
					return (string)base[tableActuals.TS_ACT_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_COMMENT' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_PLAN_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_PLAN_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_PLAN_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_PLAN_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_OVT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_OVT_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_OVT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_NON_BILLABLE_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_NON_BILLABLE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_NON_BILLABLE_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_NON_BILLABLE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TS_ACT_NON_BILLABLE_OVT_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableActuals.TS_ACT_NON_BILLABLE_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_NON_BILLABLE_OVT_VALUE' in table 'Actuals' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableActuals.TS_ACT_NON_BILLABLE_OVT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesRow ProjectTimesheetLinesRow
		{
			get
			{
				return (ProjectTimesheetLinesRow)GetParentRow(base.Table.ParentRelations["Lines_Actuals"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["Lines_Actuals"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ActualsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableActuals = (ActualsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_COMMENTNull()
		{
			return IsNull(tableActuals.TS_ACT_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_COMMENTNull()
		{
			base[tableActuals.TS_ACT_COMMENTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_PLAN_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_PLAN_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_PLAN_VALUENull()
		{
			base[tableActuals.TS_ACT_PLAN_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_VALUENull()
		{
			base[tableActuals.TS_ACT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_OVT_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_OVT_VALUENull()
		{
			base[tableActuals.TS_ACT_OVT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_NON_BILLABLE_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_NON_BILLABLE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_NON_BILLABLE_VALUENull()
		{
			base[tableActuals.TS_ACT_NON_BILLABLE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			return IsNull(tableActuals.TS_ACT_NON_BILLABLE_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			base[tableActuals.TS_ACT_NON_BILLABLE_OVT_VALUEColumn] = Convert.DBNull;
		}
	}

	public class CustomFieldsRow : DataRow
	{
		private CustomFieldsDataTable tableCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.TS_UIDColumn];
			}
			set
			{
				base[tableCustomFields.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableCustomFields.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte FIELD_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.FIELD_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FLAG_VALUE
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.FLAG_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TEXT_VALUE
		{
			get
			{
				try
				{
					return (string)base[tableCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.TEXT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DATE_VALUE
		{
			get
			{
				try
				{
					return (DateTime)base[tableCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.DATE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DUR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int INDICATOR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CODE_TEXT_VALUE
		{
			get
			{
				try
				{
					return (string)base[tableCustomFields.CODE_TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_TEXT_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CODE_TEXT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal CODE_NUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tableCustomFields.CODE_NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_NUM_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CODE_NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CODE_DATE_VALUE
		{
			get
			{
				try
				{
					return (DateTime)base[tableCustomFields.CODE_DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_DATE_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CODE_DATE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CODE_DUR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.CODE_DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_DUR_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CODE_DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte CODE_DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableCustomFields.CODE_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_DUR_FMT' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CODE_DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesRow ProjectTimesheetLinesRow
		{
			get
			{
				return (ProjectTimesheetLinesRow)GetParentRow(base.Table.ParentRelations["Lines_CustomFields"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["Lines_CustomFields"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCustomFields = (CustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_TEXT_VALUENull()
		{
			return IsNull(tableCustomFields.CODE_TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_TEXT_VALUENull()
		{
			base[tableCustomFields.CODE_TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_NUM_VALUENull()
		{
			return IsNull(tableCustomFields.CODE_NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_NUM_VALUENull()
		{
			base[tableCustomFields.CODE_NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_DATE_VALUENull()
		{
			return IsNull(tableCustomFields.CODE_DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_DATE_VALUENull()
		{
			base[tableCustomFields.CODE_DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_DUR_VALUENull()
		{
			return IsNull(tableCustomFields.CODE_DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_DUR_VALUENull()
		{
			base[tableCustomFields.CODE_DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_DUR_FMTNull()
		{
			return IsNull(tableCustomFields.CODE_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_DUR_FMTNull()
		{
			base[tableCustomFields.CODE_DUR_FMTColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectTimesheetLinesRowChangeEvent : EventArgs
	{
		private ProjectTimesheetLinesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectTimesheetLinesRowChangeEvent(ProjectTimesheetLinesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ActualsRowChangeEvent : EventArgs
	{
		private ActualsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ActualsRowChangeEvent(ActualsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CustomFieldsRowChangeEvent : EventArgs
	{
		private CustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRowChangeEvent(CustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ProjectTimesheetLinesDataTable tableProjectTimesheetLines;

	private ActualsDataTable tableActuals;

	private CustomFieldsDataTable tableCustomFields;

	private DataRelation relationLines_Actuals;

	private DataRelation relationLines_CustomFields;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectTimesheetLinesDataTable ProjectTimesheetLines => tableProjectTimesheetLines;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ActualsDataTable Actuals => tableActuals;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CustomFieldsDataTable CustomFields => tableCustomFields;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Actuals, "TS_ACT_OVT_VALUE", "TS_ACT_VALUE", "TS_ACT_NON_BILLABLE_OVT_VALUE", "TS_ACT_PLAN_VALUE", "TS_ACT_COMMENT", "TS_ACT_FINISH_DATE", "TS_ACT_START_DATE", "TS_LINE_UID", "TS_ACT_NON_BILLABLE_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "DUR_FMT", "FIELD_TYPE_ENUM", "FLAG_VALUE", "CODE_DUR_VALUE", "CODE_DATE_VALUE", "TEXT_VALUE", "INDICATOR_VALUE", "CODE_DUR_FMT", "DATE_VALUE", "MD_PROP_ID", "MD_PROP_UID", "TS_LINE_UID", "DUR_VALUE", "CODE_VALUE", "CODE_NUM_VALUE", "CODE_TEXT_VALUE", "TS_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectTimesheetLines, "RES_UID", "TS_LINE_CACHED_PROJ_NAME", "PROJ_NAME", "TS_LINE_CACHED_PROJ_REVISION_RANK", "MGR_NAME", "TS_LINE_CACHED_ASSIGN_NAME", "TS_LINE_COMMENT", "TS_LINE_ACT_SUM_VALUE", "ASSN_UID", "TS_LINE_APPROVER_UID", "TASK_UID", "TS_LINE_CLASS_UID", "TS_LINE_ASSN_LAST_WORK", "WPRD_UID", "TS_LINE_TASK_HIERARCHY", "MGR_UID", "TS_LINE_IS_CACHED", "TASK_NAME", "TS_CREATOR_RES_UID", "TS_LINE_CACHED_APPROVER_RES_NAME", "TS_LINE_UID", "RES_NAME", "TS_LINE_VALIDATION_TYPE", "PROJ_UID", "TS_LINE_STATUS", "TS_LINE_CACHED_PROJ_REVISION_COUNTER", "TS_NAME", "TS_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectTimesheetLinesDataSet()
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
	protected ProjectTimesheetLinesDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ProjectTimesheetLines"] != null)
			{
				base.Tables.Add(new ProjectTimesheetLinesDataTable(dataSet.Tables["ProjectTimesheetLines"]));
			}
			if (dataSet.Tables["Actuals"] != null)
			{
				base.Tables.Add(new ActualsDataTable(dataSet.Tables["Actuals"]));
			}
			if (dataSet.Tables["CustomFields"] != null)
			{
				base.Tables.Add(new CustomFieldsDataTable(dataSet.Tables["CustomFields"]));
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
		ProjectTimesheetLinesDataSet projectTimesheetLinesDataSet = (ProjectTimesheetLinesDataSet)base.Clone();
		projectTimesheetLinesDataSet.InitVars();
		projectTimesheetLinesDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return projectTimesheetLinesDataSet;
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
			if (dataSet.Tables["ProjectTimesheetLines"] != null)
			{
				base.Tables.Add(new ProjectTimesheetLinesDataTable(dataSet.Tables["ProjectTimesheetLines"]));
			}
			if (dataSet.Tables["Actuals"] != null)
			{
				base.Tables.Add(new ActualsDataTable(dataSet.Tables["Actuals"]));
			}
			if (dataSet.Tables["CustomFields"] != null)
			{
				base.Tables.Add(new CustomFieldsDataTable(dataSet.Tables["CustomFields"]));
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
		tableProjectTimesheetLines = (ProjectTimesheetLinesDataTable)base.Tables["ProjectTimesheetLines"];
		if (initTable && tableProjectTimesheetLines != null)
		{
			tableProjectTimesheetLines.InitVars();
		}
		tableActuals = (ActualsDataTable)base.Tables["Actuals"];
		if (initTable && tableActuals != null)
		{
			tableActuals.InitVars();
		}
		tableCustomFields = (CustomFieldsDataTable)base.Tables["CustomFields"];
		if (initTable && tableCustomFields != null)
		{
			tableCustomFields.InitVars();
		}
		relationLines_Actuals = Relations["Lines_Actuals"];
		relationLines_CustomFields = Relations["Lines_CustomFields"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ProjectTimesheetLinesDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ProjectTimesheetLinesDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableProjectTimesheetLines = new ProjectTimesheetLinesDataTable();
		base.Tables.Add(tableProjectTimesheetLines);
		tableActuals = new ActualsDataTable();
		base.Tables.Add(tableActuals);
		tableCustomFields = new CustomFieldsDataTable();
		base.Tables.Add(tableCustomFields);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("Lines_Actuals", new DataColumn[1] { tableProjectTimesheetLines.TS_LINE_UIDColumn }, new DataColumn[1] { tableActuals.TS_LINE_UIDColumn });
		tableActuals.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationLines_Actuals = new DataRelation("Lines_Actuals", new DataColumn[1] { tableProjectTimesheetLines.TS_LINE_UIDColumn }, new DataColumn[1] { tableActuals.TS_LINE_UIDColumn }, createConstraints: false);
		Relations.Add(relationLines_Actuals);
		relationLines_CustomFields = new DataRelation("Lines_CustomFields", new DataColumn[1] { tableProjectTimesheetLines.TS_LINE_UIDColumn }, new DataColumn[1] { tableCustomFields.TS_LINE_UIDColumn }, createConstraints: false);
		Relations.Add(relationLines_CustomFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectTimesheetLines()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeActuals()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCustomFields()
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
		ProjectTimesheetLinesDataSet projectTimesheetLinesDataSet = new ProjectTimesheetLinesDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = projectTimesheetLinesDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = projectTimesheetLinesDataSet.GetSchemaSerializable();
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
