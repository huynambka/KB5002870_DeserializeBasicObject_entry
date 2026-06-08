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
[XmlRoot("MyWorkDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class MyWorkDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectRowChangeEventHandler(object sender, ProjectRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentRowChangeEventHandler(object sender, AssignmentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskCustomFieldsRowChangeEventHandler(object sender, TaskCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentCustomFieldsRowChangeEventHandler(object sender, AssignmentCustomFieldsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_OPT_CURRENCY_DIGITS;

		private DataColumn columnPROJ_OPT_CURRENCY_POSITION;

		private DataColumn columnPROJ_OPT_CURRENCY_SYMBOL;

		private DataColumn columnPROJ_OPT_CURRENCY_CODE;

		private DataColumn columnWPROJ_TRACKING_METHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_DIGITSColumn => columnPROJ_OPT_CURRENCY_DIGITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_POSITIONColumn => columnPROJ_OPT_CURRENCY_POSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_SYMBOLColumn => columnPROJ_OPT_CURRENCY_SYMBOL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_CODEColumn => columnPROJ_OPT_CURRENCY_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WPROJ_TRACKING_METHODColumn => columnWPROJ_TRACKING_METHOD;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow this[int index] => (ProjectRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectRowChangeEventHandler ProjectRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectRowChangeEventHandler ProjectRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectRowChangeEventHandler ProjectRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectRowChangeEventHandler ProjectRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataTable()
		{
			base.TableName = "Project";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectDataTable(DataTable table)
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
		protected ProjectDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectRow(ProjectRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow AddProjectRow(Guid PROJ_UID, string PROJ_NAME, int PROJ_OPT_CURRENCY_DIGITS, int PROJ_OPT_CURRENCY_POSITION, string PROJ_OPT_CURRENCY_SYMBOL, string PROJ_OPT_CURRENCY_CODE, int WPROJ_TRACKING_METHOD)
		{
			ProjectRow projectRow = (ProjectRow)NewRow();
			object[] itemArray = new object[7] { PROJ_UID, PROJ_NAME, PROJ_OPT_CURRENCY_DIGITS, PROJ_OPT_CURRENCY_POSITION, PROJ_OPT_CURRENCY_SYMBOL, PROJ_OPT_CURRENCY_CODE, WPROJ_TRACKING_METHOD };
			projectRow.ItemArray = itemArray;
			base.Rows.Add(projectRow);
			return projectRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow FindByPROJ_UID(Guid PROJ_UID)
		{
			return (ProjectRow)base.Rows.Find(new object[1] { PROJ_UID });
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
			ProjectDataTable projectDataTable = (ProjectDataTable)base.Clone();
			projectDataTable.InitVars();
			return projectDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_OPT_CURRENCY_DIGITS = base.Columns["PROJ_OPT_CURRENCY_DIGITS"];
			columnPROJ_OPT_CURRENCY_POSITION = base.Columns["PROJ_OPT_CURRENCY_POSITION"];
			columnPROJ_OPT_CURRENCY_SYMBOL = base.Columns["PROJ_OPT_CURRENCY_SYMBOL"];
			columnPROJ_OPT_CURRENCY_CODE = base.Columns["PROJ_OPT_CURRENCY_CODE"];
			columnWPROJ_TRACKING_METHOD = base.Columns["WPROJ_TRACKING_METHOD"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_OPT_CURRENCY_DIGITS = new DataColumn("PROJ_OPT_CURRENCY_DIGITS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_DIGITS);
			columnPROJ_OPT_CURRENCY_POSITION = new DataColumn("PROJ_OPT_CURRENCY_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_POSITION);
			columnPROJ_OPT_CURRENCY_SYMBOL = new DataColumn("PROJ_OPT_CURRENCY_SYMBOL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_SYMBOL);
			columnPROJ_OPT_CURRENCY_CODE = new DataColumn("PROJ_OPT_CURRENCY_CODE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_CODE);
			columnWPROJ_TRACKING_METHOD = new DataColumn("WPROJ_TRACKING_METHOD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWPROJ_TRACKING_METHOD);
			base.Constraints.Add(new UniqueConstraint("ProjectKey", new DataColumn[1] { columnPROJ_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow NewProjectRow()
		{
			return (ProjectRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectRowChanged != null)
			{
				this.ProjectRowChanged(this, new ProjectRowChangeEvent((ProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectRowChanging != null)
			{
				this.ProjectRowChanging(this, new ProjectRowChangeEvent((ProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectRowDeleted != null)
			{
				this.ProjectRowDeleted(this, new ProjectRowChangeEvent((ProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectRowDeleting != null)
			{
				this.ProjectRowDeleting(this, new ProjectRowChangeEvent((ProjectRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectRow(ProjectRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MyWorkDataSet myWorkDataSet = new MyWorkDataSet();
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
			xmlSchemaAttribute.FixedValue = myWorkDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = myWorkDataSet.GetSchemaSerializable();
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
	public class AssignmentDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnASSN_PARENT_UID;

		private DataColumn columnASSN_ACT_START;

		private DataColumn columnASSN_ACT_FINISH;

		private DataColumn columnASSN_WORK_CONTOUR;

		private DataColumn columnASSN_DELAY;

		private DataColumn columnASSN_LEVELING_DELAY;

		private DataColumn columnASSN_COST_RATE_TABLE;

		private DataColumn columnASSN_UNITS;

		private DataColumn columnASSN_WORK;

		private DataColumn columnASSN_ACT_WORK;

		private DataColumn columnASSN_REG_WORK;

		private DataColumn columnASSN_OVT_WORK;

		private DataColumn columnASSN_REM_WORK;

		private DataColumn columnASSN_ACT_OVT_WORK;

		private DataColumn columnASSN_REM_OVT_WORK;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnAB_WORK;

		private DataColumn columnAB_START;

		private DataColumn columnAB_FINISH;

		private DataColumn columnAB_COST_PER_USE;

		private DataColumn columnAB_COST;

		private DataColumn columnASSN_RESUME_DATE;

		private DataColumn columnASSN_STOP_DATE;

		private DataColumn columnASSN_ENTSUMPROJID;

		private DataColumn columnASSN_COST;

		private DataColumn columnASSN_ACT_COST;

		private DataColumn columnASSN_ACT_OVT_COST;

		private DataColumn columnASSN_REM_COST;

		private DataColumn columnASSN_REM_OVT_COST;

		private DataColumn columnASSN_OVT_COST;

		private DataColumn columnTASK_NAME;

		private DataColumn columnRES_NAME;

		private DataColumn columnASSN_PCT_WORK_COMPLETE;

		private DataColumn columnASSN_ACWP;

		private DataColumn columnASSN_BCWP;

		private DataColumn columnASSN_BCWS;

		private DataColumn columnASSN_BOOKING_TYPE;

		private DataColumn columnASSN_DEMAND_REQ;

		private DataColumn columnASSN_MATERIAL_RATE_FMT;

		private DataColumn columnASSN_DELAY_FMT;

		private DataColumn columnASSN_START_VAR;

		private DataColumn columnASSN_FINISH_VAR;

		private DataColumn columnASSN_HAS_LINKED_FIELDS;

		private DataColumn columnWASSN_LOCKDOWN_BY_MANAGER;

		private DataColumn columnWASSN_DELETED_IN_PROJ;

		private DataColumn columnWASSN_IS_NEW_ASSN;

		private DataColumn columnWASSN_REMOVED_BY_RES;

		private DataColumn columnWASSN_MGR_UPDATED;

		private DataColumn columnWASSN_ACTUALS_PENDING;

		private DataColumn columnWASSN_SEND_UPDATE_NEEDED;

		private DataColumn columnWASSN_UPDATE_TRACKING_MODE;

		private DataColumn columnASSN_IS_CONFIRMED;

		private DataColumn columnASSN_IS_PUBLISHED;

		private DataColumn columnASSN_IS_OVERALLOCATED;

		private DataColumn columnASSN_RES_TYPE;

		private DataColumn columnASSN_RESPONSE_PENDING;

		private DataColumn columnASSN_UPDATE_NEEDED;

		private DataColumn columnRES_UID_OWNER;

		private DataColumn columnWRES_UID_MANAGER;

		private DataColumn columnASSN_BUDGET_COST;

		private DataColumn columnASSN_BUDGET_WORK;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_OPT_CURRENCY_DIGITS;

		private DataColumn columnPROJ_OPT_CURRENCY_POSITION;

		private DataColumn columnPROJ_OPT_CURRENCY_SYMBOL;

		private DataColumn columnASSN_COST_VAR;

		private DataColumn columnASSN_CV;

		private DataColumn columnASSN_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnASSN_HYPERLINK_ADDRESS;

		private DataColumn columnAssignmentHyperlinkHref;

		private DataColumn columnWASSN_COMMENTS;

		private DataColumn columnASSN_NOTES;

		private DataColumn columnASSN_SV;

		private DataColumn columnASSN_VAC;

		private DataColumn columnASSN_WORK_VAR;

		private DataColumn columnRES_MATERIAL_LABEL;

		private DataColumn columnRES_BOOKING_TYPE;

		private DataColumn columnRES_TYPE;

		private DataColumn columnRES_GROUP;

		private DataColumn columnResourceIsGeneric;

		private DataColumn columnAssignmentProcessStatus;

		private DataColumn columnWOBJ_UID;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnTASK_PARENT_UID;

		private DataColumn columnTASK_ID;

		private DataColumn columnTASK_IS_MILESTONE;

		private DataColumn columnTASK_IS_SUMMARY;

		private DataColumn columnTASK_IS_MARKED;

		private DataColumn columnTASK_IGNORES_RES_CAL;

		private DataColumn columnTASK_IS_EFFORT_DRIVEN;

		private DataColumn columnTASK_IS_CRITICAL;

		private DataColumn columnTASK_IS_EXTERNAL;

		private DataColumn columnTASK_IS_FROM_FINISH_SUBPROJ;

		private DataColumn columnTASK_IS_OVERALLOCATED;

		private DataColumn columnTASK_IS_RECURRING;

		private DataColumn columnTASK_IS_RECURRING_SUMMARY;

		private DataColumn columnTASK_IS_SUBPROJ;

		private DataColumn columnTASK_IS_READONLY_SUBPROJ;

		private DataColumn columnTASK_LOCKDOWN_BY_MANAGER;

		private DataColumn columnTASK_LEVELING_DELAY;

		private DataColumn columnTASK_LEVELING_DELAY_FMT;

		private DataColumn columnTASK_LEVELING_CAN_SPLIT;

		private DataColumn columnTASK_LEVELING_ADJUSTS_ASSN;

		private DataColumn columnTASK_DUR_IS_EST;

		private DataColumn columnTASK_SCHED_DUR;

		private DataColumn columnTASK_SCHED_DUR_FMT;

		private DataColumn columnTASK_DUR_VAR;

		private DataColumn columnTASK_EAC;

		private DataColumn columnTASK_VAC;

		private DataColumn columnTASK_ACT_DUR;

		private DataColumn columnTASK_REM_DUR;

		private DataColumn columnTASK_CONSTRAINT_TYPE;

		private DataColumn columnTASK_CONSTRAINT_DATE;

		private DataColumn columnTASK_ACT_START;

		private DataColumn columnTASK_ACT_FINISH;

		private DataColumn columnTASK_PRIORITY;

		private DataColumn columnTASK_PCT_COMP;

		private DataColumn columnTASK_PCT_WORK_COMP;

		private DataColumn columnTASK_TYPE;

		private DataColumn columnTASK_FIXED_COST_ACCRUAL;

		private DataColumn columnTASK_DEADLINE;

		private DataColumn columnTASK_WORK;

		private DataColumn columnTASK_OVT_WORK;

		private DataColumn columnTASK_REG_WORK;

		private DataColumn columnTASK_ACT_WORK;

		private DataColumn columnTASK_ACT_OVT_WORK;

		private DataColumn columnTASK_REM_WORK;

		private DataColumn columnTASK_REM_OVT_WORK;

		private DataColumn columnTASK_COST;

		private DataColumn columnTASK_OVT_COST;

		private DataColumn columnTASK_FIXED_COST;

		private DataColumn columnTASK_ACT_COST;

		private DataColumn columnTASK_ACT_OVT_COST;

		private DataColumn columnTASK_REM_COST;

		private DataColumn columnTASK_REM_OVT_COST;

		private DataColumn columnTASK_PHY_PCT_COMP;

		private DataColumn columnTASK_EVMETHOD;

		private DataColumn columnTASK_OUTLINE_LEVEL;

		private DataColumn columnTASK_OUTLINE_NUM;

		private DataColumn columnTASK_CAL_UID;

		private DataColumn columnTASK_SCHED_START;

		private DataColumn columnTASK_START_VAR;

		private DataColumn columnTASK_SCHED_FINISH;

		private DataColumn columnTASK_FINISH_VAR;

		private DataColumn columnTASK_RESUME_DATE;

		private DataColumn columnTASK_STOP_DATE;

		private DataColumn columnTASK_PRELEVELED_START;

		private DataColumn columnTASK_PRELEVELED_FINISH;

		private DataColumn columnTASK_EARLY_START;

		private DataColumn columnTASK_EARLY_FINISH;

		private DataColumn columnTASK_LATE_START;

		private DataColumn columnTASK_LATE_FINISH;

		private DataColumn columnTB_BASE_START_0;

		private DataColumn columnTB_BASE_FINISH_0;

		private DataColumn columnTB_BASE_COST_0;

		private DataColumn columnTB_BASE_WORK_0;

		private DataColumn columnTB_BASE_DUR_0;

		private DataColumn columnTASK_BCWS;

		private DataColumn columnTASK_BCWP;

		private DataColumn columnTASK_ACWP;

		private DataColumn columnTASK_FREE_SLACK;

		private DataColumn columnTASK_TOTAL_SLACK;

		private DataColumn columnTASK_HAS_LINKED_FIELDS;

		private DataColumn columnTASK_WBS;

		private DataColumn columnAddPosition;

		private DataColumn columnAddAfterTaskUID;

		private DataColumn columnDurationType;

		private DataColumn columnWOBJ_DOC_REF_CNT;

		private DataColumn columnWOBJ_ISSUE_REF_CNT;

		private DataColumn columnWOBJ_RISK_REF_CNT;

		private DataColumn columnWOBJ_OTHER_REF_CNT;

		private DataColumn columnPROJ_TYPE;

		private DataColumn columnTASK_EXT_PROJ_UID;

		private DataColumn columnTASK_BUDGET_COST;

		private DataColumn columnTASK_IS_NULL;

		private DataColumn columnTASK_BUDGET_WORK;

		private DataColumn columnTASK_CONTACT;

		private DataColumn columnTASK_COST_VAR;

		private DataColumn columnTASK_CPI;

		private DataColumn columnTASK_CV;

		private DataColumn columnTaskCVP;

		private DataColumn columnTASK_START_SLACK;

		private DataColumn columnTASK_FINISH_SLACK;

		private DataColumn columnTASK_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnTASK_HYPERLINK_ADDRESS;

		private DataColumn columnTASK_HYPERLINK_SUB_ADDRESS;

		private DataColumn columnTASK_IS_ROLLED_UP;

		private DataColumn columnTASK_NOTES;

		private DataColumn columnTASK_SPI;

		private DataColumn columnTASK_SV;

		private DataColumn columnTaskSVP;

		private DataColumn columnTASK_TCPI;

		private DataColumn columnTASK_WORK_VAR;

		private DataColumn columnTASK_IS_MANUAL;

		private DataColumn columnTASK_IS_ACTIVE;

		private DataColumn columnTASK_IS_DISPSUMMARY;

		private DataColumn columnTASK_START_DATE;

		private DataColumn columnTASK_FINISH_DATE;

		private DataColumn columnTASK_START_TXT;

		private DataColumn columnTASK_FINISH_TXT;

		private DataColumn columnTASK_DUR;

		private DataColumn columnTASK_DUR_FMT;

		private DataColumn columnTASK_DUR_TXT;

		private DataColumn columnTASK_WINPROJ_UNIQUE_ID;

		private DataColumn columnTASK_HIERARCHY;

		private DataColumn columnRES_WORK_VAR;

		private DataColumn columnRES_VAC;

		private DataColumn columnRES_SV;

		private DataColumn columnRES_CV;

		private DataColumn columnRES_COST_VAR;

		private DataColumn columnRES_REM_COST;

		private DataColumn columnRES_IS_OVERALLOCATED;

		private DataColumn columnRES_ID;

		private DataColumn columnRES_HYPERLINK_ADDRESS;

		private DataColumn columnRES_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnRES_BCWS;

		private DataColumn columnRES_BCWP;

		private DataColumn columnRES_ACWP;

		private DataColumn columnRES_DEF_ASSN_OWNER_NAME;

		private DataColumn columnASSN_OWNER_NAME;

		private DataColumn columnASSN_STATUS_MANAGER_NAME;

		private DataColumn columnPROJ_OPT_MINUTES_PER_DAY;

		private DataColumn columnPROJ_OPT_MINUTES_PER_WEEK;

		private DataColumn columnPROJ_OPT_DAYS_PER_MONTH;

		private DataColumn columnPROJ_OPT_CURRENCY_CODE;

		private DataColumn columnPROJ_IDENTIFIER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PARENT_UIDColumn => columnASSN_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_STARTColumn => columnASSN_ACT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_FINISHColumn => columnASSN_ACT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORK_CONTOURColumn => columnASSN_WORK_CONTOUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DELAYColumn => columnASSN_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_LEVELING_DELAYColumn => columnASSN_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_RATE_TABLEColumn => columnASSN_COST_RATE_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UNITSColumn => columnASSN_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORKColumn => columnASSN_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_WORKColumn => columnASSN_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REG_WORKColumn => columnASSN_REG_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OVT_WORKColumn => columnASSN_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_WORKColumn => columnASSN_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_WORKColumn => columnASSN_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_OVT_WORKColumn => columnASSN_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_DATEColumn => columnASSN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_DATEColumn => columnASSN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_WORKColumn => columnAB_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_STARTColumn => columnAB_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_FINISHColumn => columnAB_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_COST_PER_USEColumn => columnAB_COST_PER_USE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AB_COSTColumn => columnAB_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RESUME_DATEColumn => columnASSN_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_STOP_DATEColumn => columnASSN_STOP_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ENTSUMPROJIDColumn => columnASSN_ENTSUMPROJID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COSTColumn => columnASSN_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_COSTColumn => columnASSN_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_OVT_COSTColumn => columnASSN_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_COSTColumn => columnASSN_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_REM_OVT_COSTColumn => columnASSN_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OVT_COSTColumn => columnASSN_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PCT_WORK_COMPLETEColumn => columnASSN_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACWPColumn => columnASSN_ACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BCWPColumn => columnASSN_BCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BCWSColumn => columnASSN_BCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BOOKING_TYPEColumn => columnASSN_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DEMAND_REQColumn => columnASSN_DEMAND_REQ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_MATERIAL_RATE_FMTColumn => columnASSN_MATERIAL_RATE_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_DELAY_FMTColumn => columnASSN_DELAY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_VARColumn => columnASSN_START_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_VARColumn => columnASSN_FINISH_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_HAS_LINKED_FIELDSColumn => columnASSN_HAS_LINKED_FIELDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_LOCKDOWN_BY_MANAGERColumn => columnWASSN_LOCKDOWN_BY_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_DELETED_IN_PROJColumn => columnWASSN_DELETED_IN_PROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_IS_NEW_ASSNColumn => columnWASSN_IS_NEW_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_REMOVED_BY_RESColumn => columnWASSN_REMOVED_BY_RES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_MGR_UPDATEDColumn => columnWASSN_MGR_UPDATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_ACTUALS_PENDINGColumn => columnWASSN_ACTUALS_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_SEND_UPDATE_NEEDEDColumn => columnWASSN_SEND_UPDATE_NEEDED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_TRACKING_MODEColumn => columnWASSN_UPDATE_TRACKING_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_CONFIRMEDColumn => columnASSN_IS_CONFIRMED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_PUBLISHEDColumn => columnASSN_IS_PUBLISHED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_IS_OVERALLOCATEDColumn => columnASSN_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RES_TYPEColumn => columnASSN_RES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_RESPONSE_PENDINGColumn => columnASSN_RESPONSE_PENDING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UPDATE_NEEDEDColumn => columnASSN_UPDATE_NEEDED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UID_OWNERColumn => columnRES_UID_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_UID_MANAGERColumn => columnWRES_UID_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BUDGET_COSTColumn => columnASSN_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BUDGET_WORKColumn => columnASSN_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_DIGITSColumn => columnPROJ_OPT_CURRENCY_DIGITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_POSITIONColumn => columnPROJ_OPT_CURRENCY_POSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_SYMBOLColumn => columnPROJ_OPT_CURRENCY_SYMBOL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_COST_VARColumn => columnASSN_COST_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_CVColumn => columnASSN_CV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_HYPERLINK_FRIENDLY_NAMEColumn => columnASSN_HYPERLINK_FRIENDLY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_HYPERLINK_ADDRESSColumn => columnASSN_HYPERLINK_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentHyperlinkHrefColumn => columnAssignmentHyperlinkHref;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_COMMENTSColumn => columnWASSN_COMMENTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_NOTESColumn => columnASSN_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_SVColumn => columnASSN_SV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_VACColumn => columnASSN_VAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORK_VARColumn => columnASSN_WORK_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_MATERIAL_LABELColumn => columnRES_MATERIAL_LABEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BOOKING_TYPEColumn => columnRES_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TYPEColumn => columnRES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_GROUPColumn => columnRES_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceIsGenericColumn => columnResourceIsGeneric;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentProcessStatusColumn => columnAssignmentProcessStatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_UIDColumn => columnWOBJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PARENT_UIDColumn => columnTASK_PARENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IDColumn => columnTASK_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MILESTONEColumn => columnTASK_IS_MILESTONE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUMMARYColumn => columnTASK_IS_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MARKEDColumn => columnTASK_IS_MARKED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IGNORES_RES_CALColumn => columnTASK_IGNORES_RES_CAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_EFFORT_DRIVENColumn => columnTASK_IS_EFFORT_DRIVEN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_CRITICALColumn => columnTASK_IS_CRITICAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_EXTERNALColumn => columnTASK_IS_EXTERNAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_FROM_FINISH_SUBPROJColumn => columnTASK_IS_FROM_FINISH_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_OVERALLOCATEDColumn => columnTASK_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_RECURRINGColumn => columnTASK_IS_RECURRING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_RECURRING_SUMMARYColumn => columnTASK_IS_RECURRING_SUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_SUBPROJColumn => columnTASK_IS_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_READONLY_SUBPROJColumn => columnTASK_IS_READONLY_SUBPROJ;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LOCKDOWN_BY_MANAGERColumn => columnTASK_LOCKDOWN_BY_MANAGER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_DELAYColumn => columnTASK_LEVELING_DELAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_DELAY_FMTColumn => columnTASK_LEVELING_DELAY_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_CAN_SPLITColumn => columnTASK_LEVELING_CAN_SPLIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LEVELING_ADJUSTS_ASSNColumn => columnTASK_LEVELING_ADJUSTS_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_IS_ESTColumn => columnTASK_DUR_IS_EST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_DURColumn => columnTASK_SCHED_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_DUR_FMTColumn => columnTASK_SCHED_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_VARColumn => columnTASK_DUR_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EACColumn => columnTASK_EAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_VACColumn => columnTASK_VAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_DURColumn => columnTASK_ACT_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_DURColumn => columnTASK_REM_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONSTRAINT_TYPEColumn => columnTASK_CONSTRAINT_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONSTRAINT_DATEColumn => columnTASK_CONSTRAINT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_STARTColumn => columnTASK_ACT_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_FINISHColumn => columnTASK_ACT_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PRIORITYColumn => columnTASK_PRIORITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PCT_COMPColumn => columnTASK_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PCT_WORK_COMPColumn => columnTASK_PCT_WORK_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TYPEColumn => columnTASK_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FIXED_COST_ACCRUALColumn => columnTASK_FIXED_COST_ACCRUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DEADLINEColumn => columnTASK_DEADLINE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WORKColumn => columnTASK_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_WORKColumn => columnTASK_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REG_WORKColumn => columnTASK_REG_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_WORKColumn => columnTASK_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_OVT_WORKColumn => columnTASK_ACT_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_WORKColumn => columnTASK_REM_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_WORKColumn => columnTASK_REM_OVT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COSTColumn => columnTASK_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OVT_COSTColumn => columnTASK_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FIXED_COSTColumn => columnTASK_FIXED_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_COSTColumn => columnTASK_ACT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACT_OVT_COSTColumn => columnTASK_ACT_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_COSTColumn => columnTASK_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_REM_OVT_COSTColumn => columnTASK_REM_OVT_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PHY_PCT_COMPColumn => columnTASK_PHY_PCT_COMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EVMETHODColumn => columnTASK_EVMETHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_LEVELColumn => columnTASK_OUTLINE_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_OUTLINE_NUMColumn => columnTASK_OUTLINE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CAL_UIDColumn => columnTASK_CAL_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_STARTColumn => columnTASK_SCHED_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_VARColumn => columnTASK_START_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SCHED_FINISHColumn => columnTASK_SCHED_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_VARColumn => columnTASK_FINISH_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_RESUME_DATEColumn => columnTASK_RESUME_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_STOP_DATEColumn => columnTASK_STOP_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PRELEVELED_STARTColumn => columnTASK_PRELEVELED_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_PRELEVELED_FINISHColumn => columnTASK_PRELEVELED_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EARLY_STARTColumn => columnTASK_EARLY_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EARLY_FINISHColumn => columnTASK_EARLY_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LATE_STARTColumn => columnTASK_LATE_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_LATE_FINISHColumn => columnTASK_LATE_FINISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_START_0Column => columnTB_BASE_START_0;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_FINISH_0Column => columnTB_BASE_FINISH_0;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_COST_0Column => columnTB_BASE_COST_0;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_WORK_0Column => columnTB_BASE_WORK_0;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TB_BASE_DUR_0Column => columnTB_BASE_DUR_0;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BCWSColumn => columnTASK_BCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BCWPColumn => columnTASK_BCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_ACWPColumn => columnTASK_ACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FREE_SLACKColumn => columnTASK_FREE_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TOTAL_SLACKColumn => columnTASK_TOTAL_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HAS_LINKED_FIELDSColumn => columnTASK_HAS_LINKED_FIELDS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WBSColumn => columnTASK_WBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AddPositionColumn => columnAddPosition;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AddAfterTaskUIDColumn => columnAddAfterTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DurationTypeColumn => columnDurationType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_DOC_REF_CNTColumn => columnWOBJ_DOC_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_ISSUE_REF_CNTColumn => columnWOBJ_ISSUE_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_RISK_REF_CNTColumn => columnWOBJ_RISK_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WOBJ_OTHER_REF_CNTColumn => columnWOBJ_OTHER_REF_CNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_TYPEColumn => columnPROJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_EXT_PROJ_UIDColumn => columnTASK_EXT_PROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_COSTColumn => columnTASK_BUDGET_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_NULLColumn => columnTASK_IS_NULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_BUDGET_WORKColumn => columnTASK_BUDGET_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CONTACTColumn => columnTASK_CONTACT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_COST_VARColumn => columnTASK_COST_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CPIColumn => columnTASK_CPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CVColumn => columnTASK_CV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskCVPColumn => columnTaskCVP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_SLACKColumn => columnTASK_START_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_SLACKColumn => columnTASK_FINISH_SLACK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_FRIENDLY_NAMEColumn => columnTASK_HYPERLINK_FRIENDLY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_ADDRESSColumn => columnTASK_HYPERLINK_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HYPERLINK_SUB_ADDRESSColumn => columnTASK_HYPERLINK_SUB_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ROLLED_UPColumn => columnTASK_IS_ROLLED_UP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NOTESColumn => columnTASK_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SPIColumn => columnTASK_SPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_SVColumn => columnTASK_SV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskSVPColumn => columnTaskSVP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_TCPIColumn => columnTASK_TCPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WORK_VARColumn => columnTASK_WORK_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_MANUALColumn => columnTASK_IS_MANUAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_ACTIVEColumn => columnTASK_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_IS_DISPSUMMARYColumn => columnTASK_IS_DISPSUMMARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_DATEColumn => columnTASK_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_DATEColumn => columnTASK_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_START_TXTColumn => columnTASK_START_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_FINISH_TXTColumn => columnTASK_FINISH_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DURColumn => columnTASK_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_FMTColumn => columnTASK_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_DUR_TXTColumn => columnTASK_DUR_TXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_WINPROJ_UNIQUE_IDColumn => columnTASK_WINPROJ_UNIQUE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_HIERARCHYColumn => columnTASK_HIERARCHY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_WORK_VARColumn => columnRES_WORK_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_VACColumn => columnRES_VAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_SVColumn => columnRES_SV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CVColumn => columnRES_CV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_VARColumn => columnRES_COST_VAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REM_COSTColumn => columnRES_REM_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IS_OVERALLOCATEDColumn => columnRES_IS_OVERALLOCATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IDColumn => columnRES_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HYPERLINK_ADDRESSColumn => columnRES_HYPERLINK_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HYPERLINK_FRIENDLY_NAMEColumn => columnRES_HYPERLINK_FRIENDLY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BCWSColumn => columnRES_BCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BCWPColumn => columnRES_BCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACWPColumn => columnRES_ACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_DEF_ASSN_OWNER_NAMEColumn => columnRES_DEF_ASSN_OWNER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_OWNER_NAMEColumn => columnASSN_OWNER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_STATUS_MANAGER_NAMEColumn => columnASSN_STATUS_MANAGER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MINUTES_PER_DAYColumn => columnPROJ_OPT_MINUTES_PER_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_MINUTES_PER_WEEKColumn => columnPROJ_OPT_MINUTES_PER_WEEK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_DAYS_PER_MONTHColumn => columnPROJ_OPT_DAYS_PER_MONTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_OPT_CURRENCY_CODEColumn => columnPROJ_OPT_CURRENCY_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_IDENTIFIERcolumn => columnPROJ_IDENTIFIER;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow this[int index] => (AssignmentRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentRowChangeEventHandler AssignmentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentRowChangeEventHandler AssignmentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentRowChangeEventHandler AssignmentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentRowChangeEventHandler AssignmentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDataTable()
		{
			base.TableName = "Assignment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentDataTable(DataTable table)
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
		protected AssignmentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentRow(AssignmentRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow AddAssignmentRow(Guid PROJ_UID, Guid TASK_UID, Guid ASSN_UID, Guid RES_UID, Guid ASSN_PARENT_UID, DateTime ASSN_ACT_START, DateTime ASSN_ACT_FINISH, int ASSN_WORK_CONTOUR, int ASSN_DELAY, int ASSN_LEVELING_DELAY, int ASSN_COST_RATE_TABLE, double ASSN_UNITS, double ASSN_WORK, double ASSN_ACT_WORK, double ASSN_REG_WORK, double ASSN_OVT_WORK, double ASSN_REM_WORK, double ASSN_ACT_OVT_WORK, double ASSN_REM_OVT_WORK, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, double AB_WORK, DateTime AB_START, DateTime AB_FINISH, double AB_COST_PER_USE, double AB_COST, DateTime ASSN_RESUME_DATE, DateTime ASSN_STOP_DATE, int ASSN_ENTSUMPROJID, double ASSN_COST, double ASSN_ACT_COST, double ASSN_ACT_OVT_COST, double ASSN_REM_COST, double ASSN_REM_OVT_COST, double ASSN_OVT_COST, string TASK_NAME, string RES_NAME, int ASSN_PCT_WORK_COMPLETE, double ASSN_ACWP, double ASSN_BCWP, double ASSN_BCWS, short ASSN_BOOKING_TYPE, byte ASSN_DEMAND_REQ, short ASSN_MATERIAL_RATE_FMT, short ASSN_DELAY_FMT, int ASSN_START_VAR, int ASSN_FINISH_VAR, bool ASSN_HAS_LINKED_FIELDS, bool WASSN_LOCKDOWN_BY_MANAGER, bool WASSN_DELETED_IN_PROJ, bool WASSN_IS_NEW_ASSN, bool WASSN_REMOVED_BY_RES, bool WASSN_MGR_UPDATED, byte WASSN_ACTUALS_PENDING, bool WASSN_SEND_UPDATE_NEEDED, int WASSN_UPDATE_TRACKING_MODE, bool ASSN_IS_CONFIRMED, bool ASSN_IS_PUBLISHED, bool ASSN_IS_OVERALLOCATED, bool ASSN_RES_TYPE, bool ASSN_RESPONSE_PENDING, bool ASSN_UPDATE_NEEDED, Guid RES_UID_OWNER, Guid WRES_UID_MANAGER, double ASSN_BUDGET_COST, double ASSN_BUDGET_WORK, string PROJ_NAME, int PROJ_OPT_CURRENCY_DIGITS, int PROJ_OPT_CURRENCY_POSITION, string PROJ_OPT_CURRENCY_SYMBOL, double ASSN_COST_VAR, double ASSN_CV, string ASSN_HYPERLINK_FRIENDLY_NAME, string ASSN_HYPERLINK_ADDRESS, string AssignmentHyperlinkHref, string WASSN_COMMENTS, string ASSN_NOTES, double ASSN_SV, double ASSN_VAC, double ASSN_WORK_VAR, string RES_MATERIAL_LABEL, int RES_BOOKING_TYPE, int RES_TYPE, string RES_GROUP, bool ResourceIsGeneric, string AssignmentProcessStatus, Guid WOBJ_UID, DateTime MOD_DATE, DateTime CREATED_DATE, Guid TASK_PARENT_UID, int TASK_ID, bool TASK_IS_MILESTONE, bool TASK_IS_SUMMARY, bool TASK_IS_MARKED, bool TASK_IGNORES_RES_CAL, bool TASK_IS_EFFORT_DRIVEN, bool TASK_IS_CRITICAL, bool TASK_IS_EXTERNAL, bool TASK_IS_FROM_FINISH_SUBPROJ, bool TASK_IS_OVERALLOCATED, bool TASK_IS_RECURRING, bool TASK_IS_RECURRING_SUMMARY, bool TASK_IS_SUBPROJ, bool TASK_IS_READONLY_SUBPROJ, bool TASK_LOCKDOWN_BY_MANAGER, int TASK_LEVELING_DELAY, short TASK_LEVELING_DELAY_FMT, bool TASK_LEVELING_CAN_SPLIT, bool TASK_LEVELING_ADJUSTS_ASSN, bool TASK_DUR_IS_EST, int TASK_SCHED_DUR, int TASK_SCHED_DUR_FMT, int TASK_DUR_VAR, double TASK_EAC, double TASK_VAC, int TASK_ACT_DUR, int TASK_REM_DUR, short TASK_CONSTRAINT_TYPE, DateTime TASK_CONSTRAINT_DATE, DateTime TASK_ACT_START, DateTime TASK_ACT_FINISH, int TASK_PRIORITY, int TASK_PCT_COMP, int TASK_PCT_WORK_COMP, int TASK_TYPE, short TASK_FIXED_COST_ACCRUAL, DateTime TASK_DEADLINE, double TASK_WORK, double TASK_OVT_WORK, double TASK_REG_WORK, double TASK_ACT_WORK, double TASK_ACT_OVT_WORK, double TASK_REM_WORK, double TASK_REM_OVT_WORK, double TASK_COST, double TASK_OVT_COST, double TASK_FIXED_COST, double TASK_ACT_COST, double TASK_ACT_OVT_COST, double TASK_REM_COST, double TASK_REM_OVT_COST, int TASK_PHY_PCT_COMP, int TASK_EVMETHOD, int TASK_OUTLINE_LEVEL, string TASK_OUTLINE_NUM, Guid TASK_CAL_UID, DateTime TASK_SCHED_START, int TASK_START_VAR, DateTime TASK_SCHED_FINISH, int TASK_FINISH_VAR, DateTime TASK_RESUME_DATE, DateTime TASK_STOP_DATE, DateTime TASK_PRELEVELED_START, DateTime TASK_PRELEVELED_FINISH, DateTime TASK_EARLY_START, DateTime TASK_EARLY_FINISH, DateTime TASK_LATE_START, DateTime TASK_LATE_FINISH, DateTime TB_BASE_START_0, DateTime TB_BASE_FINISH_0, double TB_BASE_COST_0, double TB_BASE_WORK_0, int TB_BASE_DUR_0, double TASK_BCWS, double TASK_BCWP, double TASK_ACWP, int TASK_FREE_SLACK, int TASK_TOTAL_SLACK, bool TASK_HAS_LINKED_FIELDS, string TASK_WBS, int AddPosition, Guid AddAfterTaskUID, int DurationType, int WOBJ_DOC_REF_CNT, int WOBJ_ISSUE_REF_CNT, int WOBJ_RISK_REF_CNT, int WOBJ_OTHER_REF_CNT, int PROJ_TYPE, Guid TASK_EXT_PROJ_UID, double TASK_BUDGET_COST, bool TASK_IS_NULL, double TASK_BUDGET_WORK, string TASK_CONTACT, double TASK_COST_VAR, double TASK_CPI, double TASK_CV, int TaskCVP, int TASK_START_SLACK, int TASK_FINISH_SLACK, string TASK_HYPERLINK_FRIENDLY_NAME, string TASK_HYPERLINK_ADDRESS, string TASK_HYPERLINK_SUB_ADDRESS, bool TASK_IS_ROLLED_UP, string TASK_NOTES, double TASK_SPI, double TASK_SV, int TaskSVP, double TASK_TCPI, double TASK_WORK_VAR, bool TASK_IS_MANUAL, bool TASK_IS_ACTIVE, bool TASK_IS_DISPSUMMARY, DateTime TASK_START_DATE, DateTime TASK_FINISH_DATE, string TASK_START_TXT, string TASK_FINISH_TXT, int TASK_DUR, short TASK_DUR_FMT, string TASK_DUR_TXT, int TASK_WINPROJ_UNIQUE_ID, string TASK_HIERARCHY, double RES_WORK_VAR, double RES_VAC, double RES_SV, double RES_CV, double RES_COST_VAR, double RES_REM_COST, bool RES_IS_OVERALLOCATED, int RES_ID, string RES_HYPERLINK_ADDRESS, string RES_HYPERLINK_FRIENDLY_NAME, double RES_BCWS, double RES_BCWP, double RES_ACWP, string RES_DEF_ASSN_OWNER_NAME, string ASSN_OWNER_NAME, string ASSN_STATUS_MANAGER_NAME, int PROJ_OPT_MINUTES_PER_DAY, int PROJ_OPT_MINUTES_PER_WEEK, int PROJ_OPT_DAYS_PER_MONTH, string PROJ_OPT_CURRENCY_CODE, string PROJ_IDENTIFIER)
		{
			AssignmentRow assignmentRow = (AssignmentRow)NewRow();
			object[] itemArray = new object[232]
			{
				PROJ_UID, TASK_UID, ASSN_UID, RES_UID, ASSN_PARENT_UID, ASSN_ACT_START, ASSN_ACT_FINISH, ASSN_WORK_CONTOUR, ASSN_DELAY, ASSN_LEVELING_DELAY,
				ASSN_COST_RATE_TABLE, ASSN_UNITS, ASSN_WORK, ASSN_ACT_WORK, ASSN_REG_WORK, ASSN_OVT_WORK, ASSN_REM_WORK, ASSN_ACT_OVT_WORK, ASSN_REM_OVT_WORK, ASSN_START_DATE,
				ASSN_FINISH_DATE, AB_WORK, AB_START, AB_FINISH, AB_COST_PER_USE, AB_COST, ASSN_RESUME_DATE, ASSN_STOP_DATE, ASSN_ENTSUMPROJID, ASSN_COST,
				ASSN_ACT_COST, ASSN_ACT_OVT_COST, ASSN_REM_COST, ASSN_REM_OVT_COST, ASSN_OVT_COST, TASK_NAME, RES_NAME, ASSN_PCT_WORK_COMPLETE, ASSN_ACWP, ASSN_BCWP,
				ASSN_BCWS, ASSN_BOOKING_TYPE, ASSN_DEMAND_REQ, ASSN_MATERIAL_RATE_FMT, ASSN_DELAY_FMT, ASSN_START_VAR, ASSN_FINISH_VAR, ASSN_HAS_LINKED_FIELDS, WASSN_LOCKDOWN_BY_MANAGER, WASSN_DELETED_IN_PROJ,
				WASSN_IS_NEW_ASSN, WASSN_REMOVED_BY_RES, WASSN_MGR_UPDATED, WASSN_ACTUALS_PENDING, WASSN_SEND_UPDATE_NEEDED, WASSN_UPDATE_TRACKING_MODE, ASSN_IS_CONFIRMED, ASSN_IS_PUBLISHED, ASSN_IS_OVERALLOCATED, ASSN_RES_TYPE,
				ASSN_RESPONSE_PENDING, ASSN_UPDATE_NEEDED, RES_UID_OWNER, WRES_UID_MANAGER, ASSN_BUDGET_COST, ASSN_BUDGET_WORK, PROJ_NAME, PROJ_OPT_CURRENCY_DIGITS, PROJ_OPT_CURRENCY_POSITION, PROJ_OPT_CURRENCY_SYMBOL,
				ASSN_COST_VAR, ASSN_CV, ASSN_HYPERLINK_FRIENDLY_NAME, ASSN_HYPERLINK_ADDRESS, AssignmentHyperlinkHref, WASSN_COMMENTS, ASSN_NOTES, ASSN_SV, ASSN_VAC, ASSN_WORK_VAR,
				RES_MATERIAL_LABEL, RES_BOOKING_TYPE, RES_TYPE, RES_GROUP, ResourceIsGeneric, AssignmentProcessStatus, WOBJ_UID, MOD_DATE, CREATED_DATE, TASK_PARENT_UID,
				TASK_ID, TASK_IS_MILESTONE, TASK_IS_SUMMARY, TASK_IS_MARKED, TASK_IGNORES_RES_CAL, TASK_IS_EFFORT_DRIVEN, TASK_IS_CRITICAL, TASK_IS_EXTERNAL, TASK_IS_FROM_FINISH_SUBPROJ, TASK_IS_OVERALLOCATED,
				TASK_IS_RECURRING, TASK_IS_RECURRING_SUMMARY, TASK_IS_SUBPROJ, TASK_IS_READONLY_SUBPROJ, TASK_LOCKDOWN_BY_MANAGER, TASK_LEVELING_DELAY, TASK_LEVELING_DELAY_FMT, TASK_LEVELING_CAN_SPLIT, TASK_LEVELING_ADJUSTS_ASSN, TASK_DUR_IS_EST,
				TASK_SCHED_DUR, TASK_SCHED_DUR_FMT, TASK_DUR_VAR, TASK_EAC, TASK_VAC, TASK_ACT_DUR, TASK_REM_DUR, TASK_CONSTRAINT_TYPE, TASK_CONSTRAINT_DATE, TASK_ACT_START,
				TASK_ACT_FINISH, TASK_PRIORITY, TASK_PCT_COMP, TASK_PCT_WORK_COMP, TASK_TYPE, TASK_FIXED_COST_ACCRUAL, TASK_DEADLINE, TASK_WORK, TASK_OVT_WORK, TASK_REG_WORK,
				TASK_ACT_WORK, TASK_ACT_OVT_WORK, TASK_REM_WORK, TASK_REM_OVT_WORK, TASK_COST, TASK_OVT_COST, TASK_FIXED_COST, TASK_ACT_COST, TASK_ACT_OVT_COST, TASK_REM_COST,
				TASK_REM_OVT_COST, TASK_PHY_PCT_COMP, TASK_EVMETHOD, TASK_OUTLINE_LEVEL, TASK_OUTLINE_NUM, TASK_CAL_UID, TASK_SCHED_START, TASK_START_VAR, TASK_SCHED_FINISH, TASK_FINISH_VAR,
				TASK_RESUME_DATE, TASK_STOP_DATE, TASK_PRELEVELED_START, TASK_PRELEVELED_FINISH, TASK_EARLY_START, TASK_EARLY_FINISH, TASK_LATE_START, TASK_LATE_FINISH, TB_BASE_START_0, TB_BASE_FINISH_0,
				TB_BASE_COST_0, TB_BASE_WORK_0, TB_BASE_DUR_0, TASK_BCWS, TASK_BCWP, TASK_ACWP, TASK_FREE_SLACK, TASK_TOTAL_SLACK, TASK_HAS_LINKED_FIELDS, TASK_WBS,
				AddPosition, AddAfterTaskUID, DurationType, WOBJ_DOC_REF_CNT, WOBJ_ISSUE_REF_CNT, WOBJ_RISK_REF_CNT, WOBJ_OTHER_REF_CNT, PROJ_TYPE, TASK_EXT_PROJ_UID, TASK_BUDGET_COST,
				TASK_IS_NULL, TASK_BUDGET_WORK, TASK_CONTACT, TASK_COST_VAR, TASK_CPI, TASK_CV, TaskCVP, TASK_START_SLACK, TASK_FINISH_SLACK, TASK_HYPERLINK_FRIENDLY_NAME,
				TASK_HYPERLINK_ADDRESS, TASK_HYPERLINK_SUB_ADDRESS, TASK_IS_ROLLED_UP, TASK_NOTES, TASK_SPI, TASK_SV, TaskSVP, TASK_TCPI, TASK_WORK_VAR, TASK_IS_MANUAL,
				TASK_IS_ACTIVE, TASK_IS_DISPSUMMARY, TASK_START_DATE, TASK_FINISH_DATE, TASK_START_TXT, TASK_FINISH_TXT, TASK_DUR, TASK_DUR_FMT, TASK_DUR_TXT, TASK_WINPROJ_UNIQUE_ID,
				TASK_HIERARCHY, RES_WORK_VAR, RES_VAC, RES_SV, RES_CV, RES_COST_VAR, RES_REM_COST, RES_IS_OVERALLOCATED, RES_ID, RES_HYPERLINK_ADDRESS,
				RES_HYPERLINK_FRIENDLY_NAME, RES_BCWS, RES_BCWP, RES_ACWP, RES_DEF_ASSN_OWNER_NAME, ASSN_OWNER_NAME, ASSN_STATUS_MANAGER_NAME, PROJ_OPT_MINUTES_PER_DAY, PROJ_OPT_MINUTES_PER_WEEK, PROJ_OPT_DAYS_PER_MONTH,
				PROJ_OPT_CURRENCY_CODE, PROJ_IDENTIFIER
			};
			assignmentRow.ItemArray = itemArray;
			base.Rows.Add(assignmentRow);
			return assignmentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow FindByASSN_UIDPROJ_UID(Guid ASSN_UID, Guid PROJ_UID)
		{
			return (AssignmentRow)base.Rows.Find(new object[2] { ASSN_UID, PROJ_UID });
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
			AssignmentDataTable assignmentDataTable = (AssignmentDataTable)base.Clone();
			assignmentDataTable.InitVars();
			return assignmentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnASSN_PARENT_UID = base.Columns["ASSN_PARENT_UID"];
			columnASSN_ACT_START = base.Columns["ASSN_ACT_START"];
			columnASSN_ACT_FINISH = base.Columns["ASSN_ACT_FINISH"];
			columnASSN_WORK_CONTOUR = base.Columns["ASSN_WORK_CONTOUR"];
			columnASSN_DELAY = base.Columns["ASSN_DELAY"];
			columnASSN_LEVELING_DELAY = base.Columns["ASSN_LEVELING_DELAY"];
			columnASSN_COST_RATE_TABLE = base.Columns["ASSN_COST_RATE_TABLE"];
			columnASSN_UNITS = base.Columns["ASSN_UNITS"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnASSN_ACT_WORK = base.Columns["ASSN_ACT_WORK"];
			columnASSN_REG_WORK = base.Columns["ASSN_REG_WORK"];
			columnASSN_OVT_WORK = base.Columns["ASSN_OVT_WORK"];
			columnASSN_REM_WORK = base.Columns["ASSN_REM_WORK"];
			columnASSN_ACT_OVT_WORK = base.Columns["ASSN_ACT_OVT_WORK"];
			columnASSN_REM_OVT_WORK = base.Columns["ASSN_REM_OVT_WORK"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnAB_WORK = base.Columns["AB_WORK"];
			columnAB_START = base.Columns["AB_START"];
			columnAB_FINISH = base.Columns["AB_FINISH"];
			columnAB_COST_PER_USE = base.Columns["AB_COST_PER_USE"];
			columnAB_COST = base.Columns["AB_COST"];
			columnASSN_RESUME_DATE = base.Columns["ASSN_RESUME_DATE"];
			columnASSN_STOP_DATE = base.Columns["ASSN_STOP_DATE"];
			columnASSN_ENTSUMPROJID = base.Columns["ASSN_ENTSUMPROJID"];
			columnASSN_COST = base.Columns["ASSN_COST"];
			columnASSN_ACT_COST = base.Columns["ASSN_ACT_COST"];
			columnASSN_ACT_OVT_COST = base.Columns["ASSN_ACT_OVT_COST"];
			columnASSN_REM_COST = base.Columns["ASSN_REM_COST"];
			columnASSN_REM_OVT_COST = base.Columns["ASSN_REM_OVT_COST"];
			columnASSN_OVT_COST = base.Columns["ASSN_OVT_COST"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnASSN_PCT_WORK_COMPLETE = base.Columns["ASSN_PCT_WORK_COMPLETE"];
			columnASSN_ACWP = base.Columns["ASSN_ACWP"];
			columnASSN_BCWP = base.Columns["ASSN_BCWP"];
			columnASSN_BCWS = base.Columns["ASSN_BCWS"];
			columnASSN_BOOKING_TYPE = base.Columns["ASSN_BOOKING_TYPE"];
			columnASSN_DEMAND_REQ = base.Columns["ASSN_DEMAND_REQ"];
			columnASSN_MATERIAL_RATE_FMT = base.Columns["ASSN_MATERIAL_RATE_FMT"];
			columnASSN_DELAY_FMT = base.Columns["ASSN_DELAY_FMT"];
			columnASSN_START_VAR = base.Columns["ASSN_START_VAR"];
			columnASSN_FINISH_VAR = base.Columns["ASSN_FINISH_VAR"];
			columnASSN_HAS_LINKED_FIELDS = base.Columns["ASSN_HAS_LINKED_FIELDS"];
			columnWASSN_LOCKDOWN_BY_MANAGER = base.Columns["WASSN_LOCKDOWN_BY_MANAGER"];
			columnWASSN_DELETED_IN_PROJ = base.Columns["WASSN_DELETED_IN_PROJ"];
			columnWASSN_IS_NEW_ASSN = base.Columns["WASSN_IS_NEW_ASSN"];
			columnWASSN_REMOVED_BY_RES = base.Columns["WASSN_REMOVED_BY_RES"];
			columnWASSN_MGR_UPDATED = base.Columns["WASSN_MGR_UPDATED"];
			columnWASSN_ACTUALS_PENDING = base.Columns["WASSN_ACTUALS_PENDING"];
			columnWASSN_SEND_UPDATE_NEEDED = base.Columns["WASSN_SEND_UPDATE_NEEDED"];
			columnWASSN_UPDATE_TRACKING_MODE = base.Columns["WASSN_UPDATE_TRACKING_MODE"];
			columnASSN_IS_CONFIRMED = base.Columns["ASSN_IS_CONFIRMED"];
			columnASSN_IS_PUBLISHED = base.Columns["ASSN_IS_PUBLISHED"];
			columnASSN_IS_OVERALLOCATED = base.Columns["ASSN_IS_OVERALLOCATED"];
			columnASSN_RES_TYPE = base.Columns["ASSN_RES_TYPE"];
			columnASSN_RESPONSE_PENDING = base.Columns["ASSN_RESPONSE_PENDING"];
			columnASSN_UPDATE_NEEDED = base.Columns["ASSN_UPDATE_NEEDED"];
			columnRES_UID_OWNER = base.Columns["RES_UID_OWNER"];
			columnWRES_UID_MANAGER = base.Columns["WRES_UID_MANAGER"];
			columnASSN_BUDGET_COST = base.Columns["ASSN_BUDGET_COST"];
			columnASSN_BUDGET_WORK = base.Columns["ASSN_BUDGET_WORK"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_OPT_CURRENCY_DIGITS = base.Columns["PROJ_OPT_CURRENCY_DIGITS"];
			columnPROJ_OPT_CURRENCY_POSITION = base.Columns["PROJ_OPT_CURRENCY_POSITION"];
			columnPROJ_OPT_CURRENCY_SYMBOL = base.Columns["PROJ_OPT_CURRENCY_SYMBOL"];
			columnASSN_COST_VAR = base.Columns["ASSN_COST_VAR"];
			columnASSN_CV = base.Columns["ASSN_CV"];
			columnASSN_HYPERLINK_FRIENDLY_NAME = base.Columns["ASSN_HYPERLINK_FRIENDLY_NAME"];
			columnASSN_HYPERLINK_ADDRESS = base.Columns["ASSN_HYPERLINK_ADDRESS"];
			columnAssignmentHyperlinkHref = base.Columns["AssignmentHyperlinkHref"];
			columnWASSN_COMMENTS = base.Columns["WASSN_COMMENTS"];
			columnASSN_NOTES = base.Columns["ASSN_NOTES"];
			columnASSN_SV = base.Columns["ASSN_SV"];
			columnASSN_VAC = base.Columns["ASSN_VAC"];
			columnASSN_WORK_VAR = base.Columns["ASSN_WORK_VAR"];
			columnRES_MATERIAL_LABEL = base.Columns["RES_MATERIAL_LABEL"];
			columnRES_BOOKING_TYPE = base.Columns["RES_BOOKING_TYPE"];
			columnRES_TYPE = base.Columns["RES_TYPE"];
			columnRES_GROUP = base.Columns["RES_GROUP"];
			columnResourceIsGeneric = base.Columns["ResourceIsGeneric"];
			columnAssignmentProcessStatus = base.Columns["AssignmentProcessStatus"];
			columnWOBJ_UID = base.Columns["WOBJ_UID"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnTASK_PARENT_UID = base.Columns["TASK_PARENT_UID"];
			columnTASK_ID = base.Columns["TASK_ID"];
			columnTASK_IS_MILESTONE = base.Columns["TASK_IS_MILESTONE"];
			columnTASK_IS_SUMMARY = base.Columns["TASK_IS_SUMMARY"];
			columnTASK_IS_MARKED = base.Columns["TASK_IS_MARKED"];
			columnTASK_IGNORES_RES_CAL = base.Columns["TASK_IGNORES_RES_CAL"];
			columnTASK_IS_EFFORT_DRIVEN = base.Columns["TASK_IS_EFFORT_DRIVEN"];
			columnTASK_IS_CRITICAL = base.Columns["TASK_IS_CRITICAL"];
			columnTASK_IS_EXTERNAL = base.Columns["TASK_IS_EXTERNAL"];
			columnTASK_IS_FROM_FINISH_SUBPROJ = base.Columns["TASK_IS_FROM_FINISH_SUBPROJ"];
			columnTASK_IS_OVERALLOCATED = base.Columns["TASK_IS_OVERALLOCATED"];
			columnTASK_IS_RECURRING = base.Columns["TASK_IS_RECURRING"];
			columnTASK_IS_RECURRING_SUMMARY = base.Columns["TASK_IS_RECURRING_SUMMARY"];
			columnTASK_IS_SUBPROJ = base.Columns["TASK_IS_SUBPROJ"];
			columnTASK_IS_READONLY_SUBPROJ = base.Columns["TASK_IS_READONLY_SUBPROJ"];
			columnTASK_LOCKDOWN_BY_MANAGER = base.Columns["TASK_LOCKDOWN_BY_MANAGER"];
			columnTASK_LEVELING_DELAY = base.Columns["TASK_LEVELING_DELAY"];
			columnTASK_LEVELING_DELAY_FMT = base.Columns["TASK_LEVELING_DELAY_FMT"];
			columnTASK_LEVELING_CAN_SPLIT = base.Columns["TASK_LEVELING_CAN_SPLIT"];
			columnTASK_LEVELING_ADJUSTS_ASSN = base.Columns["TASK_LEVELING_ADJUSTS_ASSN"];
			columnTASK_DUR_IS_EST = base.Columns["TASK_DUR_IS_EST"];
			columnTASK_SCHED_DUR = base.Columns["TASK_SCHED_DUR"];
			columnTASK_SCHED_DUR_FMT = base.Columns["TASK_SCHED_DUR_FMT"];
			columnTASK_DUR_VAR = base.Columns["TASK_DUR_VAR"];
			columnTASK_EAC = base.Columns["TASK_EAC"];
			columnTASK_VAC = base.Columns["TASK_VAC"];
			columnTASK_ACT_DUR = base.Columns["TASK_ACT_DUR"];
			columnTASK_REM_DUR = base.Columns["TASK_REM_DUR"];
			columnTASK_CONSTRAINT_TYPE = base.Columns["TASK_CONSTRAINT_TYPE"];
			columnTASK_CONSTRAINT_DATE = base.Columns["TASK_CONSTRAINT_DATE"];
			columnTASK_ACT_START = base.Columns["TASK_ACT_START"];
			columnTASK_ACT_FINISH = base.Columns["TASK_ACT_FINISH"];
			columnTASK_PRIORITY = base.Columns["TASK_PRIORITY"];
			columnTASK_PCT_COMP = base.Columns["TASK_PCT_COMP"];
			columnTASK_PCT_WORK_COMP = base.Columns["TASK_PCT_WORK_COMP"];
			columnTASK_TYPE = base.Columns["TASK_TYPE"];
			columnTASK_FIXED_COST_ACCRUAL = base.Columns["TASK_FIXED_COST_ACCRUAL"];
			columnTASK_DEADLINE = base.Columns["TASK_DEADLINE"];
			columnTASK_WORK = base.Columns["TASK_WORK"];
			columnTASK_OVT_WORK = base.Columns["TASK_OVT_WORK"];
			columnTASK_REG_WORK = base.Columns["TASK_REG_WORK"];
			columnTASK_ACT_WORK = base.Columns["TASK_ACT_WORK"];
			columnTASK_ACT_OVT_WORK = base.Columns["TASK_ACT_OVT_WORK"];
			columnTASK_REM_WORK = base.Columns["TASK_REM_WORK"];
			columnTASK_REM_OVT_WORK = base.Columns["TASK_REM_OVT_WORK"];
			columnTASK_COST = base.Columns["TASK_COST"];
			columnTASK_OVT_COST = base.Columns["TASK_OVT_COST"];
			columnTASK_FIXED_COST = base.Columns["TASK_FIXED_COST"];
			columnTASK_ACT_COST = base.Columns["TASK_ACT_COST"];
			columnTASK_ACT_OVT_COST = base.Columns["TASK_ACT_OVT_COST"];
			columnTASK_REM_COST = base.Columns["TASK_REM_COST"];
			columnTASK_REM_OVT_COST = base.Columns["TASK_REM_OVT_COST"];
			columnTASK_PHY_PCT_COMP = base.Columns["TASK_PHY_PCT_COMP"];
			columnTASK_EVMETHOD = base.Columns["TASK_EVMETHOD"];
			columnTASK_OUTLINE_LEVEL = base.Columns["TASK_OUTLINE_LEVEL"];
			columnTASK_OUTLINE_NUM = base.Columns["TASK_OUTLINE_NUM"];
			columnTASK_CAL_UID = base.Columns["TASK_CAL_UID"];
			columnTASK_SCHED_START = base.Columns["TASK_SCHED_START"];
			columnTASK_START_VAR = base.Columns["TASK_START_VAR"];
			columnTASK_SCHED_FINISH = base.Columns["TASK_SCHED_FINISH"];
			columnTASK_FINISH_VAR = base.Columns["TASK_FINISH_VAR"];
			columnTASK_RESUME_DATE = base.Columns["TASK_RESUME_DATE"];
			columnTASK_STOP_DATE = base.Columns["TASK_STOP_DATE"];
			columnTASK_PRELEVELED_START = base.Columns["TASK_PRELEVELED_START"];
			columnTASK_PRELEVELED_FINISH = base.Columns["TASK_PRELEVELED_FINISH"];
			columnTASK_EARLY_START = base.Columns["TASK_EARLY_START"];
			columnTASK_EARLY_FINISH = base.Columns["TASK_EARLY_FINISH"];
			columnTASK_LATE_START = base.Columns["TASK_LATE_START"];
			columnTASK_LATE_FINISH = base.Columns["TASK_LATE_FINISH"];
			columnTB_BASE_START_0 = base.Columns["TB_BASE_START_0"];
			columnTB_BASE_FINISH_0 = base.Columns["TB_BASE_FINISH_0"];
			columnTB_BASE_COST_0 = base.Columns["TB_BASE_COST_0"];
			columnTB_BASE_WORK_0 = base.Columns["TB_BASE_WORK_0"];
			columnTB_BASE_DUR_0 = base.Columns["TB_BASE_DUR_0"];
			columnTASK_BCWS = base.Columns["TASK_BCWS"];
			columnTASK_BCWP = base.Columns["TASK_BCWP"];
			columnTASK_ACWP = base.Columns["TASK_ACWP"];
			columnTASK_FREE_SLACK = base.Columns["TASK_FREE_SLACK"];
			columnTASK_TOTAL_SLACK = base.Columns["TASK_TOTAL_SLACK"];
			columnTASK_HAS_LINKED_FIELDS = base.Columns["TASK_HAS_LINKED_FIELDS"];
			columnTASK_WBS = base.Columns["TASK_WBS"];
			columnAddPosition = base.Columns["AddPosition"];
			columnAddAfterTaskUID = base.Columns["AddAfterTaskUID"];
			columnDurationType = base.Columns["DurationType"];
			columnWOBJ_DOC_REF_CNT = base.Columns["WOBJ_DOC_REF_CNT"];
			columnWOBJ_ISSUE_REF_CNT = base.Columns["WOBJ_ISSUE_REF_CNT"];
			columnWOBJ_RISK_REF_CNT = base.Columns["WOBJ_RISK_REF_CNT"];
			columnWOBJ_OTHER_REF_CNT = base.Columns["WOBJ_OTHER_REF_CNT"];
			columnPROJ_TYPE = base.Columns["PROJ_TYPE"];
			columnTASK_EXT_PROJ_UID = base.Columns["TASK_EXT_PROJ_UID"];
			columnTASK_BUDGET_COST = base.Columns["TASK_BUDGET_COST"];
			columnTASK_IS_NULL = base.Columns["TASK_IS_NULL"];
			columnTASK_BUDGET_WORK = base.Columns["TASK_BUDGET_WORK"];
			columnTASK_CONTACT = base.Columns["TASK_CONTACT"];
			columnTASK_COST_VAR = base.Columns["TASK_COST_VAR"];
			columnTASK_CPI = base.Columns["TASK_CPI"];
			columnTASK_CV = base.Columns["TASK_CV"];
			columnTaskCVP = base.Columns["TaskCVP"];
			columnTASK_START_SLACK = base.Columns["TASK_START_SLACK"];
			columnTASK_FINISH_SLACK = base.Columns["TASK_FINISH_SLACK"];
			columnTASK_HYPERLINK_FRIENDLY_NAME = base.Columns["TASK_HYPERLINK_FRIENDLY_NAME"];
			columnTASK_HYPERLINK_ADDRESS = base.Columns["TASK_HYPERLINK_ADDRESS"];
			columnTASK_HYPERLINK_SUB_ADDRESS = base.Columns["TASK_HYPERLINK_SUB_ADDRESS"];
			columnTASK_IS_ROLLED_UP = base.Columns["TASK_IS_ROLLED_UP"];
			columnTASK_NOTES = base.Columns["TASK_NOTES"];
			columnTASK_SPI = base.Columns["TASK_SPI"];
			columnTASK_SV = base.Columns["TASK_SV"];
			columnTaskSVP = base.Columns["TaskSVP"];
			columnTASK_TCPI = base.Columns["TASK_TCPI"];
			columnTASK_WORK_VAR = base.Columns["TASK_WORK_VAR"];
			columnTASK_IS_MANUAL = base.Columns["TASK_IS_MANUAL"];
			columnTASK_IS_ACTIVE = base.Columns["TASK_IS_ACTIVE"];
			columnTASK_IS_DISPSUMMARY = base.Columns["TASK_IS_DISPSUMMARY"];
			columnTASK_START_DATE = base.Columns["TASK_START_DATE"];
			columnTASK_FINISH_DATE = base.Columns["TASK_FINISH_DATE"];
			columnTASK_START_TXT = base.Columns["TASK_START_TXT"];
			columnTASK_FINISH_TXT = base.Columns["TASK_FINISH_TXT"];
			columnTASK_DUR = base.Columns["TASK_DUR"];
			columnTASK_DUR_FMT = base.Columns["TASK_DUR_FMT"];
			columnTASK_DUR_TXT = base.Columns["TASK_DUR_TXT"];
			columnTASK_WINPROJ_UNIQUE_ID = base.Columns["TASK_WINPROJ_UNIQUE_ID"];
			columnTASK_HIERARCHY = base.Columns["TASK_HIERARCHY"];
			columnRES_WORK_VAR = base.Columns["RES_WORK_VAR"];
			columnRES_VAC = base.Columns["RES_VAC"];
			columnRES_SV = base.Columns["RES_SV"];
			columnRES_CV = base.Columns["RES_CV"];
			columnRES_COST_VAR = base.Columns["RES_COST_VAR"];
			columnRES_REM_COST = base.Columns["RES_REM_COST"];
			columnRES_IS_OVERALLOCATED = base.Columns["RES_IS_OVERALLOCATED"];
			columnRES_ID = base.Columns["RES_ID"];
			columnRES_HYPERLINK_ADDRESS = base.Columns["RES_HYPERLINK_ADDRESS"];
			columnRES_HYPERLINK_FRIENDLY_NAME = base.Columns["RES_HYPERLINK_FRIENDLY_NAME"];
			columnRES_BCWS = base.Columns["RES_BCWS"];
			columnRES_BCWP = base.Columns["RES_BCWP"];
			columnRES_ACWP = base.Columns["RES_ACWP"];
			columnRES_DEF_ASSN_OWNER_NAME = base.Columns["RES_DEF_ASSN_OWNER_NAME"];
			columnASSN_OWNER_NAME = base.Columns["ASSN_OWNER_NAME"];
			columnASSN_STATUS_MANAGER_NAME = base.Columns["ASSN_STATUS_MANAGER_NAME"];
			columnPROJ_OPT_MINUTES_PER_DAY = base.Columns["PROJ_OPT_MINUTES_PER_DAY"];
			columnPROJ_OPT_MINUTES_PER_WEEK = base.Columns["PROJ_OPT_MINUTES_PER_WEEK"];
			columnPROJ_OPT_DAYS_PER_MONTH = base.Columns["PROJ_OPT_DAYS_PER_MONTH"];
			columnPROJ_OPT_CURRENCY_CODE = base.Columns["PROJ_OPT_CURRENCY_CODE"];
			columnPROJ_IDENTIFIER = base.Columns["PROJ_IDENTIFIER"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnASSN_PARENT_UID = new DataColumn("ASSN_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_PARENT_UID);
			columnASSN_ACT_START = new DataColumn("ASSN_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_START);
			columnASSN_ACT_FINISH = new DataColumn("ASSN_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_FINISH);
			columnASSN_WORK_CONTOUR = new DataColumn("ASSN_WORK_CONTOUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK_CONTOUR);
			columnASSN_DELAY = new DataColumn("ASSN_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_DELAY);
			columnASSN_LEVELING_DELAY = new DataColumn("ASSN_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_LEVELING_DELAY);
			columnASSN_COST_RATE_TABLE = new DataColumn("ASSN_COST_RATE_TABLE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_RATE_TABLE);
			columnASSN_UNITS = new DataColumn("ASSN_UNITS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_UNITS);
			columnASSN_WORK = new DataColumn("ASSN_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK);
			columnASSN_ACT_WORK = new DataColumn("ASSN_ACT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_WORK);
			columnASSN_REG_WORK = new DataColumn("ASSN_REG_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REG_WORK);
			columnASSN_OVT_WORK = new DataColumn("ASSN_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_OVT_WORK);
			columnASSN_REM_WORK = new DataColumn("ASSN_REM_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_WORK);
			columnASSN_ACT_OVT_WORK = new DataColumn("ASSN_ACT_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_WORK);
			columnASSN_REM_OVT_WORK = new DataColumn("ASSN_REM_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_WORK);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnAB_WORK = new DataColumn("AB_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnAB_WORK);
			columnAB_START = new DataColumn("AB_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAB_START);
			columnAB_FINISH = new DataColumn("AB_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAB_FINISH);
			columnAB_COST_PER_USE = new DataColumn("AB_COST_PER_USE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnAB_COST_PER_USE);
			columnAB_COST = new DataColumn("AB_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnAB_COST);
			columnASSN_RESUME_DATE = new DataColumn("ASSN_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESUME_DATE);
			columnASSN_STOP_DATE = new DataColumn("ASSN_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_STOP_DATE);
			columnASSN_ENTSUMPROJID = new DataColumn("ASSN_ENTSUMPROJID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_ENTSUMPROJID);
			columnASSN_COST = new DataColumn("ASSN_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST);
			columnASSN_ACT_COST = new DataColumn("ASSN_ACT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_COST);
			columnASSN_ACT_OVT_COST = new DataColumn("ASSN_ACT_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_OVT_COST);
			columnASSN_REM_COST = new DataColumn("ASSN_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_COST);
			columnASSN_REM_OVT_COST = new DataColumn("ASSN_REM_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_REM_OVT_COST);
			columnASSN_OVT_COST = new DataColumn("ASSN_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_OVT_COST);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnASSN_PCT_WORK_COMPLETE = new DataColumn("ASSN_PCT_WORK_COMPLETE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_PCT_WORK_COMPLETE);
			columnASSN_ACWP = new DataColumn("ASSN_ACWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACWP);
			columnASSN_BCWP = new DataColumn("ASSN_BCWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_BCWP);
			columnASSN_BCWS = new DataColumn("ASSN_BCWS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_BCWS);
			columnASSN_BOOKING_TYPE = new DataColumn("ASSN_BOOKING_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_BOOKING_TYPE);
			columnASSN_DEMAND_REQ = new DataColumn("ASSN_DEMAND_REQ", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_DEMAND_REQ);
			columnASSN_MATERIAL_RATE_FMT = new DataColumn("ASSN_MATERIAL_RATE_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_MATERIAL_RATE_FMT);
			columnASSN_DELAY_FMT = new DataColumn("ASSN_DELAY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_DELAY_FMT);
			columnASSN_START_VAR = new DataColumn("ASSN_START_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_VAR);
			columnASSN_FINISH_VAR = new DataColumn("ASSN_FINISH_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_VAR);
			columnASSN_HAS_LINKED_FIELDS = new DataColumn("ASSN_HAS_LINKED_FIELDS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_HAS_LINKED_FIELDS);
			columnWASSN_LOCKDOWN_BY_MANAGER = new DataColumn("WASSN_LOCKDOWN_BY_MANAGER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_LOCKDOWN_BY_MANAGER);
			columnWASSN_DELETED_IN_PROJ = new DataColumn("WASSN_DELETED_IN_PROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_DELETED_IN_PROJ);
			columnWASSN_IS_NEW_ASSN = new DataColumn("WASSN_IS_NEW_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_IS_NEW_ASSN);
			columnWASSN_REMOVED_BY_RES = new DataColumn("WASSN_REMOVED_BY_RES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_REMOVED_BY_RES);
			columnWASSN_MGR_UPDATED = new DataColumn("WASSN_MGR_UPDATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_MGR_UPDATED);
			columnWASSN_ACTUALS_PENDING = new DataColumn("WASSN_ACTUALS_PENDING", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWASSN_ACTUALS_PENDING);
			columnWASSN_SEND_UPDATE_NEEDED = new DataColumn("WASSN_SEND_UPDATE_NEEDED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWASSN_SEND_UPDATE_NEEDED);
			columnWASSN_UPDATE_TRACKING_MODE = new DataColumn("WASSN_UPDATE_TRACKING_MODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_TRACKING_MODE);
			columnASSN_IS_CONFIRMED = new DataColumn("ASSN_IS_CONFIRMED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_CONFIRMED);
			columnASSN_IS_PUBLISHED = new DataColumn("ASSN_IS_PUBLISHED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_PUBLISHED);
			columnASSN_IS_OVERALLOCATED = new DataColumn("ASSN_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_IS_OVERALLOCATED);
			columnASSN_RES_TYPE = new DataColumn("ASSN_RES_TYPE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_RES_TYPE);
			columnASSN_RESPONSE_PENDING = new DataColumn("ASSN_RESPONSE_PENDING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_RESPONSE_PENDING);
			columnASSN_UPDATE_NEEDED = new DataColumn("ASSN_UPDATE_NEEDED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnASSN_UPDATE_NEEDED);
			columnRES_UID_OWNER = new DataColumn("RES_UID_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID_OWNER);
			columnWRES_UID_MANAGER = new DataColumn("WRES_UID_MANAGER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWRES_UID_MANAGER);
			columnASSN_BUDGET_COST = new DataColumn("ASSN_BUDGET_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_BUDGET_COST);
			columnASSN_BUDGET_WORK = new DataColumn("ASSN_BUDGET_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_BUDGET_WORK);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_OPT_CURRENCY_DIGITS = new DataColumn("PROJ_OPT_CURRENCY_DIGITS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_DIGITS);
			columnPROJ_OPT_CURRENCY_POSITION = new DataColumn("PROJ_OPT_CURRENCY_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_POSITION);
			columnPROJ_OPT_CURRENCY_SYMBOL = new DataColumn("PROJ_OPT_CURRENCY_SYMBOL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_SYMBOL);
			columnASSN_COST_VAR = new DataColumn("ASSN_COST_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_COST_VAR);
			columnASSN_CV = new DataColumn("ASSN_CV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_CV);
			columnASSN_HYPERLINK_FRIENDLY_NAME = new DataColumn("ASSN_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_HYPERLINK_FRIENDLY_NAME);
			columnASSN_HYPERLINK_ADDRESS = new DataColumn("ASSN_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_HYPERLINK_ADDRESS);
			columnAssignmentHyperlinkHref = new DataColumn("AssignmentHyperlinkHref", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAssignmentHyperlinkHref);
			columnWASSN_COMMENTS = new DataColumn("WASSN_COMMENTS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWASSN_COMMENTS);
			columnASSN_NOTES = new DataColumn("ASSN_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_NOTES);
			columnASSN_SV = new DataColumn("ASSN_SV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_SV);
			columnASSN_VAC = new DataColumn("ASSN_VAC", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_VAC);
			columnASSN_WORK_VAR = new DataColumn("ASSN_WORK_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK_VAR);
			columnRES_MATERIAL_LABEL = new DataColumn("RES_MATERIAL_LABEL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_MATERIAL_LABEL);
			columnRES_BOOKING_TYPE = new DataColumn("RES_BOOKING_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_BOOKING_TYPE);
			columnRES_TYPE = new DataColumn("RES_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_TYPE);
			columnRES_GROUP = new DataColumn("RES_GROUP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_GROUP);
			columnResourceIsGeneric = new DataColumn("ResourceIsGeneric", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceIsGeneric);
			columnAssignmentProcessStatus = new DataColumn("AssignmentProcessStatus", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAssignmentProcessStatus);
			columnWOBJ_UID = new DataColumn("WOBJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_UID);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnTASK_PARENT_UID = new DataColumn("TASK_PARENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_PARENT_UID);
			columnTASK_ID = new DataColumn("TASK_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ID);
			columnTASK_IS_MILESTONE = new DataColumn("TASK_IS_MILESTONE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MILESTONE);
			columnTASK_IS_SUMMARY = new DataColumn("TASK_IS_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUMMARY);
			columnTASK_IS_MARKED = new DataColumn("TASK_IS_MARKED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MARKED);
			columnTASK_IGNORES_RES_CAL = new DataColumn("TASK_IGNORES_RES_CAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IGNORES_RES_CAL);
			columnTASK_IS_EFFORT_DRIVEN = new DataColumn("TASK_IS_EFFORT_DRIVEN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_EFFORT_DRIVEN);
			columnTASK_IS_CRITICAL = new DataColumn("TASK_IS_CRITICAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_CRITICAL);
			columnTASK_IS_EXTERNAL = new DataColumn("TASK_IS_EXTERNAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_EXTERNAL);
			columnTASK_IS_FROM_FINISH_SUBPROJ = new DataColumn("TASK_IS_FROM_FINISH_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_FROM_FINISH_SUBPROJ);
			columnTASK_IS_OVERALLOCATED = new DataColumn("TASK_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_OVERALLOCATED);
			columnTASK_IS_RECURRING = new DataColumn("TASK_IS_RECURRING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_RECURRING);
			columnTASK_IS_RECURRING_SUMMARY = new DataColumn("TASK_IS_RECURRING_SUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_RECURRING_SUMMARY);
			columnTASK_IS_SUBPROJ = new DataColumn("TASK_IS_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_SUBPROJ);
			columnTASK_IS_READONLY_SUBPROJ = new DataColumn("TASK_IS_READONLY_SUBPROJ", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_READONLY_SUBPROJ);
			columnTASK_LOCKDOWN_BY_MANAGER = new DataColumn("TASK_LOCKDOWN_BY_MANAGER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LOCKDOWN_BY_MANAGER);
			columnTASK_LEVELING_DELAY = new DataColumn("TASK_LEVELING_DELAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY);
			columnTASK_LEVELING_DELAY_FMT = new DataColumn("TASK_LEVELING_DELAY_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_DELAY_FMT);
			columnTASK_LEVELING_CAN_SPLIT = new DataColumn("TASK_LEVELING_CAN_SPLIT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_CAN_SPLIT);
			columnTASK_LEVELING_ADJUSTS_ASSN = new DataColumn("TASK_LEVELING_ADJUSTS_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_LEVELING_ADJUSTS_ASSN);
			columnTASK_DUR_IS_EST = new DataColumn("TASK_DUR_IS_EST", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_IS_EST);
			columnTASK_SCHED_DUR = new DataColumn("TASK_SCHED_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR);
			columnTASK_SCHED_DUR_FMT = new DataColumn("TASK_SCHED_DUR_FMT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_DUR_FMT);
			columnTASK_DUR_VAR = new DataColumn("TASK_DUR_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_VAR);
			columnTASK_EAC = new DataColumn("TASK_EAC", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_EAC);
			columnTASK_VAC = new DataColumn("TASK_VAC", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_VAC);
			columnTASK_ACT_DUR = new DataColumn("TASK_ACT_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_DUR);
			columnTASK_REM_DUR = new DataColumn("TASK_REM_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_DUR);
			columnTASK_CONSTRAINT_TYPE = new DataColumn("TASK_CONSTRAINT_TYPE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_TYPE);
			columnTASK_CONSTRAINT_DATE = new DataColumn("TASK_CONSTRAINT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONSTRAINT_DATE);
			columnTASK_ACT_START = new DataColumn("TASK_ACT_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_START);
			columnTASK_ACT_FINISH = new DataColumn("TASK_ACT_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_FINISH);
			columnTASK_PRIORITY = new DataColumn("TASK_PRIORITY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRIORITY);
			columnTASK_PCT_COMP = new DataColumn("TASK_PCT_COMP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PCT_COMP);
			columnTASK_PCT_WORK_COMP = new DataColumn("TASK_PCT_WORK_COMP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PCT_WORK_COMP);
			columnTASK_TYPE = new DataColumn("TASK_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_TYPE);
			columnTASK_FIXED_COST_ACCRUAL = new DataColumn("TASK_FIXED_COST_ACCRUAL", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST_ACCRUAL);
			columnTASK_DEADLINE = new DataColumn("TASK_DEADLINE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_DEADLINE);
			columnTASK_WORK = new DataColumn("TASK_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK);
			columnTASK_OVT_WORK = new DataColumn("TASK_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_WORK);
			columnTASK_REG_WORK = new DataColumn("TASK_REG_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REG_WORK);
			columnTASK_ACT_WORK = new DataColumn("TASK_ACT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_WORK);
			columnTASK_ACT_OVT_WORK = new DataColumn("TASK_ACT_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_WORK);
			columnTASK_REM_WORK = new DataColumn("TASK_REM_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_WORK);
			columnTASK_REM_OVT_WORK = new DataColumn("TASK_REM_OVT_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_WORK);
			columnTASK_COST = new DataColumn("TASK_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST);
			columnTASK_OVT_COST = new DataColumn("TASK_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_OVT_COST);
			columnTASK_FIXED_COST = new DataColumn("TASK_FIXED_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_FIXED_COST);
			columnTASK_ACT_COST = new DataColumn("TASK_ACT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_COST);
			columnTASK_ACT_OVT_COST = new DataColumn("TASK_ACT_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACT_OVT_COST);
			columnTASK_REM_COST = new DataColumn("TASK_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_COST);
			columnTASK_REM_OVT_COST = new DataColumn("TASK_REM_OVT_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_REM_OVT_COST);
			columnTASK_PHY_PCT_COMP = new DataColumn("TASK_PHY_PCT_COMP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_PHY_PCT_COMP);
			columnTASK_EVMETHOD = new DataColumn("TASK_EVMETHOD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_EVMETHOD);
			columnTASK_OUTLINE_LEVEL = new DataColumn("TASK_OUTLINE_LEVEL", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_LEVEL);
			columnTASK_OUTLINE_NUM = new DataColumn("TASK_OUTLINE_NUM", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_OUTLINE_NUM);
			columnTASK_CAL_UID = new DataColumn("TASK_CAL_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_CAL_UID);
			columnTASK_SCHED_START = new DataColumn("TASK_SCHED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_START);
			columnTASK_START_VAR = new DataColumn("TASK_START_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_VAR);
			columnTASK_SCHED_FINISH = new DataColumn("TASK_SCHED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_SCHED_FINISH);
			columnTASK_FINISH_VAR = new DataColumn("TASK_FINISH_VAR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_VAR);
			columnTASK_RESUME_DATE = new DataColumn("TASK_RESUME_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_RESUME_DATE);
			columnTASK_STOP_DATE = new DataColumn("TASK_STOP_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_STOP_DATE);
			columnTASK_PRELEVELED_START = new DataColumn("TASK_PRELEVELED_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRELEVELED_START);
			columnTASK_PRELEVELED_FINISH = new DataColumn("TASK_PRELEVELED_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_PRELEVELED_FINISH);
			columnTASK_EARLY_START = new DataColumn("TASK_EARLY_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_EARLY_START);
			columnTASK_EARLY_FINISH = new DataColumn("TASK_EARLY_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_EARLY_FINISH);
			columnTASK_LATE_START = new DataColumn("TASK_LATE_START", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_LATE_START);
			columnTASK_LATE_FINISH = new DataColumn("TASK_LATE_FINISH", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_LATE_FINISH);
			columnTB_BASE_START_0 = new DataColumn("TB_BASE_START_0", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_START_0);
			columnTB_BASE_FINISH_0 = new DataColumn("TB_BASE_FINISH_0", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_FINISH_0);
			columnTB_BASE_COST_0 = new DataColumn("TB_BASE_COST_0", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_COST_0);
			columnTB_BASE_WORK_0 = new DataColumn("TB_BASE_WORK_0", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_WORK_0);
			columnTB_BASE_DUR_0 = new DataColumn("TB_BASE_DUR_0", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTB_BASE_DUR_0);
			columnTASK_BCWS = new DataColumn("TASK_BCWS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BCWS);
			columnTASK_BCWP = new DataColumn("TASK_BCWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BCWP);
			columnTASK_ACWP = new DataColumn("TASK_ACWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_ACWP);
			columnTASK_FREE_SLACK = new DataColumn("TASK_FREE_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FREE_SLACK);
			columnTASK_TOTAL_SLACK = new DataColumn("TASK_TOTAL_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_TOTAL_SLACK);
			columnTASK_HAS_LINKED_FIELDS = new DataColumn("TASK_HAS_LINKED_FIELDS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_HAS_LINKED_FIELDS);
			columnTASK_WBS = new DataColumn("TASK_WBS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_WBS);
			columnAddPosition = new DataColumn("AddPosition", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAddPosition);
			columnAddAfterTaskUID = new DataColumn("AddAfterTaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAddAfterTaskUID);
			columnDurationType = new DataColumn("DurationType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDurationType);
			columnWOBJ_DOC_REF_CNT = new DataColumn("WOBJ_DOC_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_DOC_REF_CNT);
			columnWOBJ_ISSUE_REF_CNT = new DataColumn("WOBJ_ISSUE_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_ISSUE_REF_CNT);
			columnWOBJ_RISK_REF_CNT = new DataColumn("WOBJ_RISK_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_RISK_REF_CNT);
			columnWOBJ_OTHER_REF_CNT = new DataColumn("WOBJ_OTHER_REF_CNT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWOBJ_OTHER_REF_CNT);
			columnPROJ_TYPE = new DataColumn("PROJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TYPE);
			columnTASK_EXT_PROJ_UID = new DataColumn("TASK_EXT_PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_EXT_PROJ_UID);
			columnTASK_BUDGET_COST = new DataColumn("TASK_BUDGET_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_COST);
			columnTASK_IS_NULL = new DataColumn("TASK_IS_NULL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_NULL);
			columnTASK_BUDGET_WORK = new DataColumn("TASK_BUDGET_WORK", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_BUDGET_WORK);
			columnTASK_CONTACT = new DataColumn("TASK_CONTACT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_CONTACT);
			columnTASK_COST_VAR = new DataColumn("TASK_COST_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_COST_VAR);
			columnTASK_CPI = new DataColumn("TASK_CPI", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_CPI);
			columnTASK_CV = new DataColumn("TASK_CV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_CV);
			columnTaskCVP = new DataColumn("TaskCVP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTaskCVP);
			columnTASK_START_SLACK = new DataColumn("TASK_START_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_SLACK);
			columnTASK_FINISH_SLACK = new DataColumn("TASK_FINISH_SLACK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_SLACK);
			columnTASK_HYPERLINK_FRIENDLY_NAME = new DataColumn("TASK_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_FRIENDLY_NAME);
			columnTASK_HYPERLINK_ADDRESS = new DataColumn("TASK_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_ADDRESS);
			columnTASK_HYPERLINK_SUB_ADDRESS = new DataColumn("TASK_HYPERLINK_SUB_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HYPERLINK_SUB_ADDRESS);
			columnTASK_IS_ROLLED_UP = new DataColumn("TASK_IS_ROLLED_UP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ROLLED_UP);
			columnTASK_NOTES = new DataColumn("TASK_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NOTES);
			columnTASK_SPI = new DataColumn("TASK_SPI", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_SPI);
			columnTASK_SV = new DataColumn("TASK_SV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_SV);
			columnTaskSVP = new DataColumn("TaskSVP", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTaskSVP);
			columnTASK_TCPI = new DataColumn("TASK_TCPI", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_TCPI);
			columnTASK_WORK_VAR = new DataColumn("TASK_WORK_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnTASK_WORK_VAR);
			columnTASK_IS_MANUAL = new DataColumn("TASK_IS_MANUAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_MANUAL);
			columnTASK_IS_ACTIVE = new DataColumn("TASK_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_ACTIVE);
			columnTASK_IS_DISPSUMMARY = new DataColumn("TASK_IS_DISPSUMMARY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTASK_IS_DISPSUMMARY);
			columnTASK_START_DATE = new DataColumn("TASK_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_DATE);
			columnTASK_FINISH_DATE = new DataColumn("TASK_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_DATE);
			columnTASK_START_TXT = new DataColumn("TASK_START_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_START_TXT);
			columnTASK_FINISH_TXT = new DataColumn("TASK_FINISH_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_FINISH_TXT);
			columnTASK_DUR = new DataColumn("TASK_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR);
			columnTASK_DUR_FMT = new DataColumn("TASK_DUR_FMT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_FMT);
			columnTASK_DUR_TXT = new DataColumn("TASK_DUR_TXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_DUR_TXT);
			columnTASK_WINPROJ_UNIQUE_ID = new DataColumn("TASK_WINPROJ_UNIQUE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTASK_WINPROJ_UNIQUE_ID);
			columnTASK_HIERARCHY = new DataColumn("TASK_HIERARCHY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_HIERARCHY);
			columnRES_WORK_VAR = new DataColumn("RES_WORK_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_WORK_VAR);
			columnRES_VAC = new DataColumn("RES_VAC", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_VAC);
			columnRES_SV = new DataColumn("RES_SV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_SV);
			columnRES_CV = new DataColumn("RES_CV", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_CV);
			columnRES_COST_VAR = new DataColumn("RES_COST_VAR", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_VAR);
			columnRES_REM_COST = new DataColumn("RES_REM_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_REM_COST);
			columnRES_IS_OVERALLOCATED = new DataColumn("RES_IS_OVERALLOCATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_IS_OVERALLOCATED);
			columnRES_ID = new DataColumn("RES_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_ID);
			columnRES_HYPERLINK_ADDRESS = new DataColumn("RES_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_ADDRESS);
			columnRES_HYPERLINK_FRIENDLY_NAME = new DataColumn("RES_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_FRIENDLY_NAME);
			columnRES_BCWS = new DataColumn("RES_BCWS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_BCWS);
			columnRES_BCWP = new DataColumn("RES_BCWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_BCWP);
			columnRES_ACWP = new DataColumn("RES_ACWP", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_ACWP);
			columnRES_DEF_ASSN_OWNER_NAME = new DataColumn("RES_DEF_ASSN_OWNER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_DEF_ASSN_OWNER_NAME);
			columnASSN_OWNER_NAME = new DataColumn("ASSN_OWNER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_OWNER_NAME);
			columnASSN_STATUS_MANAGER_NAME = new DataColumn("ASSN_STATUS_MANAGER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_STATUS_MANAGER_NAME);
			columnPROJ_OPT_MINUTES_PER_DAY = new DataColumn("PROJ_OPT_MINUTES_PER_DAY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MINUTES_PER_DAY);
			columnPROJ_OPT_MINUTES_PER_WEEK = new DataColumn("PROJ_OPT_MINUTES_PER_WEEK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_MINUTES_PER_WEEK);
			columnPROJ_OPT_DAYS_PER_MONTH = new DataColumn("PROJ_OPT_DAYS_PER_MONTH", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_DAYS_PER_MONTH);
			columnPROJ_OPT_CURRENCY_CODE = new DataColumn("PROJ_OPT_CURRENCY_CODE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_OPT_CURRENCY_CODE);
			columnPROJ_IDENTIFIER = new DataColumn("PROJ_IDENTIFIER", typeof(string), null, MappingType.Element);
			columnPROJ_IDENTIFIER.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "PROJ_IDENTIFIERcolumn");
			columnPROJ_IDENTIFIER.ExtendedProperties.Add("Generator_UserColumnName", "PROJ_IDENTIFIER");
			base.Columns.Add(columnPROJ_IDENTIFIER);
			base.Constraints.Add(new UniqueConstraint("AssignmentKey", new DataColumn[2] { columnASSN_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnASSN_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnASSN_PARENT_UID.ReadOnly = true;
			columnASSN_WORK_CONTOUR.ReadOnly = true;
			columnASSN_DELAY.ReadOnly = true;
			columnASSN_LEVELING_DELAY.ReadOnly = true;
			columnASSN_START_DATE.ReadOnly = true;
			columnASSN_FINISH_DATE.ReadOnly = true;
			columnAB_WORK.ReadOnly = true;
			columnAB_START.ReadOnly = true;
			columnAB_FINISH.ReadOnly = true;
			columnAB_COST_PER_USE.ReadOnly = true;
			columnAB_COST.ReadOnly = true;
			columnASSN_RESUME_DATE.ReadOnly = true;
			columnASSN_STOP_DATE.ReadOnly = true;
			columnASSN_ENTSUMPROJID.ReadOnly = true;
			columnASSN_REM_COST.ReadOnly = true;
			columnASSN_REM_OVT_COST.ReadOnly = true;
			columnASSN_OVT_COST.ReadOnly = true;
			columnTASK_NAME.ReadOnly = true;
			columnRES_NAME.ReadOnly = true;
			columnASSN_ACWP.ReadOnly = true;
			columnASSN_BCWP.ReadOnly = true;
			columnASSN_BCWS.ReadOnly = true;
			columnASSN_DELAY_FMT.ReadOnly = true;
			columnASSN_START_VAR.ReadOnly = true;
			columnASSN_FINISH_VAR.ReadOnly = true;
			columnWASSN_LOCKDOWN_BY_MANAGER.AllowDBNull = false;
			columnWASSN_LOCKDOWN_BY_MANAGER.DefaultValue = false;
			columnWASSN_DELETED_IN_PROJ.DefaultValue = false;
			columnWASSN_REMOVED_BY_RES.ReadOnly = true;
			columnWASSN_MGR_UPDATED.ReadOnly = true;
			columnWASSN_ACTUALS_PENDING.ReadOnly = true;
			columnWASSN_SEND_UPDATE_NEEDED.ReadOnly = true;
			columnWASSN_UPDATE_TRACKING_MODE.ReadOnly = true;
			columnASSN_IS_CONFIRMED.ReadOnly = true;
			columnASSN_IS_PUBLISHED.ReadOnly = true;
			columnASSN_IS_OVERALLOCATED.ReadOnly = true;
			columnASSN_RESPONSE_PENDING.ReadOnly = true;
			columnASSN_UPDATE_NEEDED.ReadOnly = true;
			columnPROJ_NAME.ReadOnly = true;
			columnASSN_COST_VAR.ReadOnly = true;
			columnASSN_CV.ReadOnly = true;
			columnASSN_HYPERLINK_FRIENDLY_NAME.ReadOnly = true;
			columnASSN_HYPERLINK_ADDRESS.ReadOnly = true;
			columnAssignmentHyperlinkHref.ReadOnly = true;
			columnWASSN_COMMENTS.ReadOnly = true;
			columnASSN_NOTES.ReadOnly = true;
			columnASSN_SV.ReadOnly = true;
			columnASSN_VAC.ReadOnly = true;
			columnASSN_WORK_VAR.ReadOnly = true;
			columnResourceIsGeneric.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnCREATED_DATE.ReadOnly = true;
			columnTASK_PARENT_UID.ReadOnly = true;
			columnTASK_ID.ReadOnly = true;
			columnTASK_IS_SUMMARY.ReadOnly = true;
			columnTASK_IGNORES_RES_CAL.ReadOnly = true;
			columnTASK_IS_CRITICAL.ReadOnly = true;
			columnTASK_IS_EXTERNAL.ReadOnly = true;
			columnTASK_IS_FROM_FINISH_SUBPROJ.ReadOnly = true;
			columnTASK_IS_OVERALLOCATED.ReadOnly = true;
			columnTASK_IS_RECURRING.ReadOnly = true;
			columnTASK_IS_RECURRING_SUMMARY.ReadOnly = true;
			columnTASK_IS_SUBPROJ.ReadOnly = true;
			columnTASK_IS_READONLY_SUBPROJ.ReadOnly = true;
			columnTASK_LOCKDOWN_BY_MANAGER.AllowDBNull = false;
			columnTASK_LOCKDOWN_BY_MANAGER.DefaultValue = false;
			columnTASK_LEVELING_DELAY_FMT.ReadOnly = true;
			columnTASK_DUR_VAR.ReadOnly = true;
			columnTASK_EAC.ReadOnly = true;
			columnTASK_VAC.ReadOnly = true;
			columnTASK_ACT_DUR.ReadOnly = true;
			columnTASK_OVT_WORK.ReadOnly = true;
			columnTASK_REG_WORK.ReadOnly = true;
			columnTASK_ACT_OVT_WORK.ReadOnly = true;
			columnTASK_REM_OVT_WORK.ReadOnly = true;
			columnTASK_OVT_COST.ReadOnly = true;
			columnTASK_ACT_OVT_COST.ReadOnly = true;
			columnTASK_REM_COST.ReadOnly = true;
			columnTASK_REM_OVT_COST.ReadOnly = true;
			columnTASK_OUTLINE_NUM.ReadOnly = true;
			columnTASK_CAL_UID.ReadOnly = true;
			columnTASK_SCHED_START.ReadOnly = true;
			columnTASK_START_VAR.ReadOnly = true;
			columnTASK_SCHED_FINISH.ReadOnly = true;
			columnTASK_FINISH_VAR.ReadOnly = true;
			columnTASK_RESUME_DATE.ReadOnly = true;
			columnTASK_STOP_DATE.ReadOnly = true;
			columnTASK_PRELEVELED_START.ReadOnly = true;
			columnTASK_PRELEVELED_FINISH.ReadOnly = true;
			columnTASK_EARLY_START.ReadOnly = true;
			columnTASK_EARLY_FINISH.ReadOnly = true;
			columnTASK_LATE_START.ReadOnly = true;
			columnTASK_LATE_FINISH.ReadOnly = true;
			columnTB_BASE_START_0.ReadOnly = true;
			columnTB_BASE_FINISH_0.ReadOnly = true;
			columnTB_BASE_COST_0.ReadOnly = true;
			columnTB_BASE_WORK_0.ReadOnly = true;
			columnTB_BASE_DUR_0.ReadOnly = true;
			columnTASK_BCWS.ReadOnly = true;
			columnTASK_BCWP.ReadOnly = true;
			columnTASK_ACWP.ReadOnly = true;
			columnTASK_FREE_SLACK.ReadOnly = true;
			columnTASK_TOTAL_SLACK.ReadOnly = true;
			columnTASK_HAS_LINKED_FIELDS.ReadOnly = true;
			columnWOBJ_DOC_REF_CNT.ReadOnly = true;
			columnWOBJ_ISSUE_REF_CNT.ReadOnly = true;
			columnWOBJ_RISK_REF_CNT.ReadOnly = true;
			columnWOBJ_OTHER_REF_CNT.ReadOnly = true;
			columnPROJ_TYPE.ReadOnly = true;
			columnTASK_EXT_PROJ_UID.ReadOnly = true;
			columnTASK_BUDGET_COST.ReadOnly = true;
			columnTASK_IS_NULL.ReadOnly = true;
			columnTASK_BUDGET_WORK.ReadOnly = true;
			columnTASK_CONTACT.ReadOnly = true;
			columnTASK_COST_VAR.ReadOnly = true;
			columnTASK_CPI.ReadOnly = true;
			columnTASK_CV.ReadOnly = true;
			columnTaskCVP.ReadOnly = true;
			columnTASK_START_SLACK.ReadOnly = true;
			columnTASK_FINISH_SLACK.ReadOnly = true;
			columnTASK_HYPERLINK_FRIENDLY_NAME.ReadOnly = true;
			columnTASK_HYPERLINK_ADDRESS.ReadOnly = true;
			columnTASK_HYPERLINK_SUB_ADDRESS.ReadOnly = true;
			columnTASK_IS_ROLLED_UP.ReadOnly = true;
			columnTASK_NOTES.ReadOnly = true;
			columnTASK_SPI.ReadOnly = true;
			columnTASK_SV.ReadOnly = true;
			columnTaskSVP.ReadOnly = true;
			columnTASK_TCPI.ReadOnly = true;
			columnTASK_WORK_VAR.ReadOnly = true;
			columnTASK_WINPROJ_UNIQUE_ID.ReadOnly = true;
			columnRES_WORK_VAR.ReadOnly = true;
			columnRES_VAC.ReadOnly = true;
			columnRES_SV.ReadOnly = true;
			columnRES_CV.ReadOnly = true;
			columnRES_COST_VAR.ReadOnly = true;
			columnRES_REM_COST.ReadOnly = true;
			columnRES_IS_OVERALLOCATED.ReadOnly = true;
			columnRES_ID.ReadOnly = true;
			columnRES_HYPERLINK_ADDRESS.ReadOnly = true;
			columnRES_HYPERLINK_FRIENDLY_NAME.ReadOnly = true;
			columnRES_BCWS.ReadOnly = true;
			columnRES_BCWP.ReadOnly = true;
			columnRES_ACWP.ReadOnly = true;
			columnRES_DEF_ASSN_OWNER_NAME.ReadOnly = true;
			columnASSN_OWNER_NAME.ReadOnly = true;
			columnASSN_STATUS_MANAGER_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow NewAssignmentRow()
		{
			return (AssignmentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentRowChanged != null)
			{
				this.AssignmentRowChanged(this, new AssignmentRowChangeEvent((AssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentRowChanging != null)
			{
				this.AssignmentRowChanging(this, new AssignmentRowChangeEvent((AssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentRowDeleted != null)
			{
				this.AssignmentRowDeleted(this, new AssignmentRowChangeEvent((AssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentRowDeleting != null)
			{
				this.AssignmentRowDeleting(this, new AssignmentRowChangeEvent((AssignmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentRow(AssignmentRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MyWorkDataSet myWorkDataSet = new MyWorkDataSet();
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
			xmlSchemaAttribute.FixedValue = myWorkDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = myWorkDataSet.GetSchemaSerializable();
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
	public class TaskCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_UIDColumn => columnTASK_UID;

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
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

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

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow this[int index] => (TaskCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskCustomFieldsRowChangeEventHandler TaskCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskCustomFieldsRowChangeEventHandler TaskCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskCustomFieldsRowChangeEventHandler TaskCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskCustomFieldsRowChangeEventHandler TaskCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsDataTable()
		{
			base.TableName = "TaskCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskCustomFieldsDataTable(DataTable table)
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
		protected TaskCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTaskCustomFieldsRow(TaskCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow AddTaskCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid TASK_UID, Guid MD_PROP_UID, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			TaskCustomFieldsRow taskCustomFieldsRow = (TaskCustomFieldsRow)NewRow();
			object[] itemArray = new object[14]
			{
				CUSTOM_FIELD_UID, PROJ_UID, TASK_UID, MD_PROP_UID, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE, DATE_VALUE, CODE_VALUE,
				DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			taskCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(taskCustomFieldsRow);
			return taskCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow FindByCUSTOM_FIELD_UID(Guid CUSTOM_FIELD_UID)
		{
			return (TaskCustomFieldsRow)base.Rows.Find(new object[1] { CUSTOM_FIELD_UID });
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
			TaskCustomFieldsDataTable taskCustomFieldsDataTable = (TaskCustomFieldsDataTable)base.Clone();
			taskCustomFieldsDataTable.InitVars();
			return taskCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TaskCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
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
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			base.Constraints.Add(new UniqueConstraint("TaskCustomFieldsKey", new DataColumn[1] { columnCUSTOM_FIELD_UID }, isPrimaryKey: true));
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnTASK_UID.AllowDBNull = false;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow NewTaskCustomFieldsRow()
		{
			return (TaskCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TaskCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TaskCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TaskCustomFieldsRowChanged != null)
			{
				this.TaskCustomFieldsRowChanged(this, new TaskCustomFieldsRowChangeEvent((TaskCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TaskCustomFieldsRowChanging != null)
			{
				this.TaskCustomFieldsRowChanging(this, new TaskCustomFieldsRowChangeEvent((TaskCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TaskCustomFieldsRowDeleted != null)
			{
				this.TaskCustomFieldsRowDeleted(this, new TaskCustomFieldsRowChangeEvent((TaskCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TaskCustomFieldsRowDeleting != null)
			{
				this.TaskCustomFieldsRowDeleting(this, new TaskCustomFieldsRowChangeEvent((TaskCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTaskCustomFieldsRow(TaskCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MyWorkDataSet myWorkDataSet = new MyWorkDataSet();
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
			xmlSchemaAttribute.FixedValue = myWorkDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = myWorkDataSet.GetSchemaSerializable();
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
	public class AssignmentCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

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
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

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

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow this[int index] => (AssignmentCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentCustomFieldsRowChangeEventHandler AssignmentCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentCustomFieldsRowChangeEventHandler AssignmentCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentCustomFieldsRowChangeEventHandler AssignmentCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentCustomFieldsRowChangeEventHandler AssignmentCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsDataTable()
		{
			base.TableName = "AssignmentCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentCustomFieldsDataTable(DataTable table)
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
		protected AssignmentCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentCustomFieldsRow(AssignmentCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow AddAssignmentCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid ASSN_UID, Guid MD_PROP_UID, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			AssignmentCustomFieldsRow assignmentCustomFieldsRow = (AssignmentCustomFieldsRow)NewRow();
			object[] itemArray = new object[14]
			{
				CUSTOM_FIELD_UID, PROJ_UID, ASSN_UID, MD_PROP_UID, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE, DATE_VALUE, CODE_VALUE,
				DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			assignmentCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(assignmentCustomFieldsRow);
			return assignmentCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow FindByCUSTOM_FIELD_UID(Guid CUSTOM_FIELD_UID)
		{
			return (AssignmentCustomFieldsRow)base.Rows.Find(new object[1] { CUSTOM_FIELD_UID });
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
			AssignmentCustomFieldsDataTable assignmentCustomFieldsDataTable = (AssignmentCustomFieldsDataTable)base.Clone();
			assignmentCustomFieldsDataTable.InitVars();
			return assignmentCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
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
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			base.Constraints.Add(new UniqueConstraint("AssignmentCustomFieldsKey", new DataColumn[1] { columnCUSTOM_FIELD_UID }, isPrimaryKey: true));
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.Unique = true;
			columnPROJ_UID.AllowDBNull = false;
			columnASSN_UID.AllowDBNull = false;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow NewAssignmentCustomFieldsRow()
		{
			return (AssignmentCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentCustomFieldsRowChanged != null)
			{
				this.AssignmentCustomFieldsRowChanged(this, new AssignmentCustomFieldsRowChangeEvent((AssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentCustomFieldsRowChanging != null)
			{
				this.AssignmentCustomFieldsRowChanging(this, new AssignmentCustomFieldsRowChangeEvent((AssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentCustomFieldsRowDeleted != null)
			{
				this.AssignmentCustomFieldsRowDeleted(this, new AssignmentCustomFieldsRowChangeEvent((AssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentCustomFieldsRowDeleting != null)
			{
				this.AssignmentCustomFieldsRowDeleting(this, new AssignmentCustomFieldsRowChangeEvent((AssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentCustomFieldsRow(AssignmentCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			MyWorkDataSet myWorkDataSet = new MyWorkDataSet();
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
			xmlSchemaAttribute.FixedValue = myWorkDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = myWorkDataSet.GetSchemaSerializable();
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

	public class ProjectRow : DataRow
	{
		private ProjectDataTable tableProject;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableProject.PROJ_UIDColumn];
			}
			set
			{
				base[tableProject.PROJ_UIDColumn] = value;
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
					return (string)base[tableProject.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_DIGITS
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_CURRENCY_DIGITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_DIGITS' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CURRENCY_DIGITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_POSITION
		{
			get
			{
				try
				{
					return (int)base[tableProject.PROJ_OPT_CURRENCY_POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_POSITION' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CURRENCY_POSITIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_OPT_CURRENCY_SYMBOL
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_OPT_CURRENCY_SYMBOLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_SYMBOL' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CURRENCY_SYMBOLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_OPT_CURRENCY_CODE
		{
			get
			{
				try
				{
					return (string)base[tableProject.PROJ_OPT_CURRENCY_CODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_CODE' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.PROJ_OPT_CURRENCY_CODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WPROJ_TRACKING_METHOD
		{
			get
			{
				try
				{
					return (int)base[tableProject.WPROJ_TRACKING_METHODColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WPROJ_TRACKING_METHOD' in table 'Project' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProject.WPROJ_TRACKING_METHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProject = (ProjectDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableProject.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableProject.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_DIGITSNull()
		{
			return IsNull(tableProject.PROJ_OPT_CURRENCY_DIGITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_DIGITSNull()
		{
			base[tableProject.PROJ_OPT_CURRENCY_DIGITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_POSITIONNull()
		{
			return IsNull(tableProject.PROJ_OPT_CURRENCY_POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_POSITIONNull()
		{
			base[tableProject.PROJ_OPT_CURRENCY_POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			return IsNull(tableProject.PROJ_OPT_CURRENCY_SYMBOLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			base[tableProject.PROJ_OPT_CURRENCY_SYMBOLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_CODENull()
		{
			return IsNull(tableProject.PROJ_OPT_CURRENCY_CODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_CODENull()
		{
			base[tableProject.PROJ_OPT_CURRENCY_CODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWPROJ_TRACKING_METHODNull()
		{
			return IsNull(tableProject.WPROJ_TRACKING_METHODColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWPROJ_TRACKING_METHODNull()
		{
			base[tableProject.WPROJ_TRACKING_METHODColumn] = Convert.DBNull;
		}
	}

	public class AssignmentRow : DataRow
	{
		private AssignmentDataTable tableAssignment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAssignment.PROJ_UIDColumn];
			}
			set
			{
				base[tableAssignment.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableAssignment.TASK_UIDColumn];
			}
			set
			{
				base[tableAssignment.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableAssignment.ASSN_UIDColumn];
			}
			set
			{
				base[tableAssignment.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableAssignment.RES_UIDColumn];
			}
			set
			{
				base[tableAssignment.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_PARENT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.ASSN_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PARENT_UID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_PARENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_ACT_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_ACT_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_WORK_CONTOUR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_WORK_CONTOURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK_CONTOUR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_WORK_CONTOURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_DELAY
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DELAY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_DELAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_LEVELING_DELAY
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_LEVELING_DELAY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_LEVELING_DELAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_COST_RATE_TABLE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_COST_RATE_TABLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_RATE_TABLE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_COST_RATE_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_UNITS
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UNITS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REG_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REG_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REG_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REM_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REM_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACT_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REM_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REM_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double AB_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.AB_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AB_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.AB_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AB_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.AB_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double AB_COST_PER_USE
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.AB_COST_PER_USEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_COST_PER_USE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_COST_PER_USEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double AB_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.AB_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AB_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AB_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_RESUME_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESUME_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_RESUME_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_STOP_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.ASSN_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_STOP_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_STOP_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_ENTSUMPROJID
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_ENTSUMPROJIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ENTSUMPROJID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ENTSUMPROJIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACT_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACT_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REM_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REM_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_REM_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_REM_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_REM_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_OVT_COSTColumn] = value;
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
					return (string)base[tableAssignment.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_NAMEColumn] = value;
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
					return (string)base[tableAssignment.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_PCT_WORK_COMPLETE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PCT_WORK_COMPLETE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_PCT_WORK_COMPLETEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_ACWP
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACWP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_ACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_BCWP
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BCWP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_BCWS
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BCWS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_BOOKING_TYPE
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.ASSN_BOOKING_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BOOKING_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BOOKING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_DEMAND_REQ
		{
			get
			{
				try
				{
					return (byte)base[tableAssignment.ASSN_DEMAND_REQColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DEMAND_REQ' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_DEMAND_REQColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_MATERIAL_RATE_FMT
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.ASSN_MATERIAL_RATE_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_MATERIAL_RATE_FMT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_MATERIAL_RATE_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_DELAY_FMT
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.ASSN_DELAY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_DELAY_FMT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_DELAY_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_START_VAR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_START_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_START_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ASSN_FINISH_VAR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.ASSN_FINISH_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_FINISH_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_HAS_LINKED_FIELDS
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_HAS_LINKED_FIELDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HAS_LINKED_FIELDS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_HAS_LINKED_FIELDSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_LOCKDOWN_BY_MANAGER
		{
			get
			{
				return (bool)base[tableAssignment.WASSN_LOCKDOWN_BY_MANAGERColumn];
			}
			set
			{
				base[tableAssignment.WASSN_LOCKDOWN_BY_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_DELETED_IN_PROJ
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.WASSN_DELETED_IN_PROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_DELETED_IN_PROJ' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WASSN_DELETED_IN_PROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_IS_NEW_ASSN
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.WASSN_IS_NEW_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_IS_NEW_ASSN' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WASSN_IS_NEW_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_REMOVED_BY_RES
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.WASSN_REMOVED_BY_RESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_REMOVED_BY_RES' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WASSN_REMOVED_BY_RESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_MGR_UPDATED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.WASSN_MGR_UPDATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_MGR_UPDATED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WASSN_MGR_UPDATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WASSN_ACTUALS_PENDING
		{
			get
			{
				try
				{
					return (byte)base[tableAssignment.WASSN_ACTUALS_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_ACTUALS_PENDING' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WASSN_ACTUALS_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WASSN_SEND_UPDATE_NEEDED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.WASSN_SEND_UPDATE_NEEDEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_SEND_UPDATE_NEEDED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WASSN_SEND_UPDATE_NEEDEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_UPDATE_TRACKING_MODE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.WASSN_UPDATE_TRACKING_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_TRACKING_MODE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WASSN_UPDATE_TRACKING_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_IS_CONFIRMED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_IS_CONFIRMEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_CONFIRMED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_IS_CONFIRMEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_IS_PUBLISHED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_IS_PUBLISHEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_PUBLISHED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_IS_PUBLISHEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_IS_OVERALLOCATED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_IS_OVERALLOCATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_IS_OVERALLOCATED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_IS_OVERALLOCATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_RES_TYPE
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_RES_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RES_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_RESPONSE_PENDING
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_RESPONSE_PENDINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_RESPONSE_PENDING' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_RESPONSE_PENDINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ASSN_UPDATE_NEEDED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ASSN_UPDATE_NEEDEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UPDATE_NEEDED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_UPDATE_NEEDEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID_OWNER
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.RES_UID_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_UID_OWNER' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_UID_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WRES_UID_MANAGER
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.WRES_UID_MANAGERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_UID_MANAGER' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WRES_UID_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_BUDGET_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BUDGET_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_BUDGET_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_BUDGET_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_BUDGET_WORKColumn] = value;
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
					return (string)base[tableAssignment.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_DIGITS
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.PROJ_OPT_CURRENCY_DIGITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_DIGITS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_CURRENCY_DIGITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_CURRENCY_POSITION
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.PROJ_OPT_CURRENCY_POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_POSITION' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_CURRENCY_POSITIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_OPT_CURRENCY_SYMBOL
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.PROJ_OPT_CURRENCY_SYMBOLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_SYMBOL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_CURRENCY_SYMBOLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_COST_VAR
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_COST_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_COST_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_CV
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CV' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_CVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_HYPERLINK_FRIENDLY_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.ASSN_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HYPERLINK_FRIENDLY_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_HYPERLINK_FRIENDLY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_HYPERLINK_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.ASSN_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_HYPERLINK_ADDRESS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string AssignmentHyperlinkHref
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.AssignmentHyperlinkHrefColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentHyperlinkHref' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AssignmentHyperlinkHrefColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WASSN_COMMENTS
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.WASSN_COMMENTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_COMMENTS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WASSN_COMMENTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_NOTES
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.ASSN_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_NOTES' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_SV
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_SV' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_SVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_VAC
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_VAC' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_VACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double ASSN_WORK_VAR
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.ASSN_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_MATERIAL_LABEL
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.RES_MATERIAL_LABELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_MATERIAL_LABEL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_MATERIAL_LABELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_BOOKING_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.RES_BOOKING_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BOOKING_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_BOOKING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.RES_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_GROUP
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.RES_GROUPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_GROUP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceIsGeneric
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.ResourceIsGenericColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceIsGeneric' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ResourceIsGenericColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string AssignmentProcessStatus
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.AssignmentProcessStatusColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentProcessStatus' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AssignmentProcessStatusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WOBJ_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.WOBJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_UID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WOBJ_UIDColumn] = value;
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
					return (DateTime)base[tableAssignment.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.MOD_DATEColumn] = value;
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
					return (DateTime)base[tableAssignment.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_PARENT_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.TASK_PARENT_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PARENT_UID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_PARENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_ID
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MILESTONE
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_MILESTONEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MILESTONE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_MILESTONEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUMMARY
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_SUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_SUMMARY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MARKED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_MARKEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MARKED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_MARKEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IGNORES_RES_CAL
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IGNORES_RES_CALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IGNORES_RES_CAL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IGNORES_RES_CALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_EFFORT_DRIVEN
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_EFFORT_DRIVENColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_EFFORT_DRIVEN' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_EFFORT_DRIVENColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_CRITICAL
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_CRITICALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_CRITICAL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_CRITICALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_EXTERNAL
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_EXTERNALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_EXTERNAL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_EXTERNALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_FROM_FINISH_SUBPROJ
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_FROM_FINISH_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_FROM_FINISH_SUBPROJ' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_FROM_FINISH_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_OVERALLOCATED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_OVERALLOCATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_OVERALLOCATED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_OVERALLOCATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_RECURRING
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_RECURRINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_RECURRING' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_RECURRINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_RECURRING_SUMMARY
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_RECURRING_SUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_RECURRING_SUMMARY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_RECURRING_SUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_SUBPROJ
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_SUBPROJ' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_READONLY_SUBPROJ
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_READONLY_SUBPROJColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_READONLY_SUBPROJ' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_READONLY_SUBPROJColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LOCKDOWN_BY_MANAGER
		{
			get
			{
				return (bool)base[tableAssignment.TASK_LOCKDOWN_BY_MANAGERColumn];
			}
			set
			{
				base[tableAssignment.TASK_LOCKDOWN_BY_MANAGERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_LEVELING_DELAY
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_LEVELING_DELAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_LEVELING_DELAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_LEVELING_DELAY_FMT
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.TASK_LEVELING_DELAY_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_DELAY_FMT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_LEVELING_DELAY_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LEVELING_CAN_SPLIT
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_LEVELING_CAN_SPLITColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_CAN_SPLIT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_LEVELING_CAN_SPLITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_LEVELING_ADJUSTS_ASSN
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_LEVELING_ADJUSTS_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LEVELING_ADJUSTS_ASSN' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_LEVELING_ADJUSTS_ASSNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_DUR_IS_EST
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_DUR_IS_ESTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_IS_EST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_DUR_IS_ESTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_SCHED_DUR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_SCHED_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_SCHED_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_SCHED_DUR_FMT
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_SCHED_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_DUR_FMT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_SCHED_DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_DUR_VAR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_DUR_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_DUR_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_EAC
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_EACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EAC' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_EACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_VAC
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_VAC' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_VACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_ACT_DUR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_ACT_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_DUR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_ACT_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_REM_DUR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_REM_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_DUR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_REM_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_CONSTRAINT_TYPE
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.TASK_CONSTRAINT_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_CONSTRAINT_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_CONSTRAINT_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_CONSTRAINT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONSTRAINT_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_CONSTRAINT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_ACT_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_ACT_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_ACT_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_ACT_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_ACT_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_ACT_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_PRIORITY
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRIORITY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_PCT_COMP
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_COMP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_PCT_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_PCT_WORK_COMP
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_PCT_WORK_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PCT_WORK_COMP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_PCT_WORK_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_FIXED_COST_ACCRUAL
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.TASK_FIXED_COST_ACCRUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST_ACCRUAL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_FIXED_COST_ACCRUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_DEADLINE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_DEADLINEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DEADLINE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_DEADLINEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REG_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_REG_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REG_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_REG_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACT_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_ACT_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_ACT_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REM_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_REM_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_REM_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REM_OVT_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_REM_OVT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_REM_OVT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_FIXED_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_FIXED_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FIXED_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_FIXED_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_ACT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_ACT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACT_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_ACT_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACT_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_ACT_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REM_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_REM_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_REM_OVT_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_REM_OVT_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_REM_OVT_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_REM_OVT_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_PHY_PCT_COMP
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_PHY_PCT_COMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PHY_PCT_COMP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_PHY_PCT_COMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_EVMETHOD
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_EVMETHODColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EVMETHOD' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_EVMETHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_OUTLINE_LEVEL
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_OUTLINE_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_LEVEL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_OUTLINE_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_OUTLINE_NUM
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_OUTLINE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_OUTLINE_NUM' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_OUTLINE_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_CAL_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.TASK_CAL_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CAL_UID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_CAL_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_SCHED_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_SCHED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_SCHED_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_START_VAR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_START_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_START_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_SCHED_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_SCHED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SCHED_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_SCHED_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_FINISH_VAR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_FINISH_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_FINISH_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_RESUME_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_RESUME_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_RESUME_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_RESUME_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_STOP_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_STOP_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_STOP_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_STOP_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_PRELEVELED_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_PRELEVELED_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRELEVELED_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_PRELEVELED_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_PRELEVELED_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_PRELEVELED_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_PRELEVELED_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_PRELEVELED_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_EARLY_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_EARLY_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EARLY_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_EARLY_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_EARLY_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_EARLY_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EARLY_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_EARLY_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_LATE_START
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_LATE_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LATE_START' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_LATE_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_LATE_FINISH
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_LATE_FINISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_LATE_FINISH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_LATE_FINISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TB_BASE_START_0
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TB_BASE_START_0Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_START_0' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TB_BASE_START_0Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TB_BASE_FINISH_0
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TB_BASE_FINISH_0Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_FINISH_0' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TB_BASE_FINISH_0Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TB_BASE_COST_0
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TB_BASE_COST_0Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_COST_0' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TB_BASE_COST_0Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TB_BASE_WORK_0
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TB_BASE_WORK_0Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_WORK_0' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TB_BASE_WORK_0Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TB_BASE_DUR_0
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TB_BASE_DUR_0Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TB_BASE_DUR_0' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TB_BASE_DUR_0Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_BCWS
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BCWS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_BCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_BCWP
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BCWP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_BCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_ACWP
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_ACWP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_ACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_FREE_SLACK
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_FREE_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FREE_SLACK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_FREE_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_TOTAL_SLACK
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_TOTAL_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TOTAL_SLACK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_TOTAL_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_HAS_LINKED_FIELDS
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_HAS_LINKED_FIELDSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HAS_LINKED_FIELDS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_HAS_LINKED_FIELDSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_WBS
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_WBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WBS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_WBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AddPosition
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.AddPositionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AddPosition' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AddPositionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AddAfterTaskUID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.AddAfterTaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AddAfterTaskUID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.AddAfterTaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DurationType
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.DurationTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DurationType' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.DurationTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_DOC_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.WOBJ_DOC_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_DOC_REF_CNT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WOBJ_DOC_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_ISSUE_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.WOBJ_ISSUE_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_ISSUE_REF_CNT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WOBJ_ISSUE_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_RISK_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.WOBJ_RISK_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_RISK_REF_CNT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WOBJ_RISK_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WOBJ_OTHER_REF_CNT
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.WOBJ_OTHER_REF_CNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WOBJ_OTHER_REF_CNT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.WOBJ_OTHER_REF_CNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.PROJ_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_TYPE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_EXT_PROJ_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignment.TASK_EXT_PROJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_EXT_PROJ_UID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_EXT_PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_BUDGET_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_BUDGET_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_BUDGET_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_NULL
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_NULLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_NULL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_NULLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_BUDGET_WORK
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_BUDGET_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_BUDGET_WORK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_BUDGET_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_CONTACT
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_CONTACTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CONTACT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_CONTACTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_COST_VAR
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_COST_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_COST_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_CPI
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_CPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CPI' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_CPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_CV
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CV' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_CVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TaskCVP
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TaskCVPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCVP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TaskCVPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_START_SLACK
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_START_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_SLACK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_START_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_FINISH_SLACK
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_FINISH_SLACKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_SLACK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_FINISH_SLACKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HYPERLINK_FRIENDLY_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_FRIENDLY_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_HYPERLINK_FRIENDLY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HYPERLINK_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_ADDRESS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HYPERLINK_SUB_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_HYPERLINK_SUB_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HYPERLINK_SUB_ADDRESS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_HYPERLINK_SUB_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_ROLLED_UP
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_ROLLED_UPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_ROLLED_UP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_ROLLED_UPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_NOTES
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NOTES' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_SPI
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_SPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SPI' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_SPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_SV
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_SV' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_SVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TaskSVP
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TaskSVPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskSVP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TaskSVPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_TCPI
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_TCPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_TCPI' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_TCPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TASK_WORK_VAR
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.TASK_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WORK_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_MANUAL
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_MANUALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_MANUAL' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_MANUALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_ACTIVE
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_ACTIVEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_ACTIVE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_ACTIVEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TASK_IS_DISPSUMMARY
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.TASK_IS_DISPSUMMARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_IS_DISPSUMMARY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_IS_DISPSUMMARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TASK_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignment.TASK_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_DATE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_START_TXT
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_START_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_START_TXT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_START_TXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_FINISH_TXT
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_FINISH_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_FINISH_TXT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_FINISH_TXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_DUR
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TASK_DUR_FMT
		{
			get
			{
				try
				{
					return (short)base[tableAssignment.TASK_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_FMT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_DUR_TXT
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_DUR_TXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_DUR_TXT' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_DUR_TXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TASK_WINPROJ_UNIQUE_ID
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.TASK_WINPROJ_UNIQUE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_WINPROJ_UNIQUE_ID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_WINPROJ_UNIQUE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_HIERARCHY
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.TASK_HIERARCHYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_HIERARCHY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.TASK_HIERARCHYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_WORK_VAR
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_WORK_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_WORK_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_WORK_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_VAC
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_VACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_VAC' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_VACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_SV
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_SVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_SV' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_SVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_CV
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_CVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CV' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_CVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_COST_VAR
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_COST_VARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST_VAR' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_COST_VARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_REM_COST
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_REM_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_REM_COST' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_REM_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_IS_OVERALLOCATED
		{
			get
			{
				try
				{
					return (bool)base[tableAssignment.RES_IS_OVERALLOCATEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_IS_OVERALLOCATED' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_IS_OVERALLOCATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_ID
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.RES_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ID' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_HYPERLINK_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.RES_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_ADDRESS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_HYPERLINK_FRIENDLY_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.RES_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_FRIENDLY_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_HYPERLINK_FRIENDLY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_BCWS
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_BCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BCWS' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_BCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_BCWP
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_BCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BCWP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_BCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_ACWP
		{
			get
			{
				try
				{
					return (double)base[tableAssignment.RES_ACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ACWP' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_ACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_DEF_ASSN_OWNER_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.RES_DEF_ASSN_OWNER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_DEF_ASSN_OWNER_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.RES_DEF_ASSN_OWNER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_OWNER_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.ASSN_OWNER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_OWNER_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_OWNER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_STATUS_MANAGER_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.ASSN_STATUS_MANAGER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_STATUS_MANAGER_NAME' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.ASSN_STATUS_MANAGER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_MINUTES_PER_DAY
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.PROJ_OPT_MINUTES_PER_DAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MINUTES_PER_DAY' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_MINUTES_PER_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_MINUTES_PER_WEEK
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.PROJ_OPT_MINUTES_PER_WEEKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_MINUTES_PER_WEEK' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_MINUTES_PER_WEEKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_OPT_DAYS_PER_MONTH
		{
			get
			{
				try
				{
					return (int)base[tableAssignment.PROJ_OPT_DAYS_PER_MONTHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_DAYS_PER_MONTH' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_DAYS_PER_MONTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_OPT_CURRENCY_CODE
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.PROJ_OPT_CURRENCY_CODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_OPT_CURRENCY_CODE' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_OPT_CURRENCY_CODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_IDENTIFIER
		{
			get
			{
				try
				{
					return (string)base[tableAssignment.PROJ_IDENTIFIERcolumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_IDENTIFIER' in table 'Assignment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignment.PROJ_IDENTIFIERcolumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignment = (AssignmentDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PARENT_UIDNull()
		{
			return IsNull(tableAssignment.ASSN_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PARENT_UIDNull()
		{
			base[tableAssignment.ASSN_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_STARTNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_STARTNull()
		{
			base[tableAssignment.ASSN_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_FINISHNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_FINISHNull()
		{
			base[tableAssignment.ASSN_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORK_CONTOURNull()
		{
			return IsNull(tableAssignment.ASSN_WORK_CONTOURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORK_CONTOURNull()
		{
			base[tableAssignment.ASSN_WORK_CONTOURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DELAYNull()
		{
			return IsNull(tableAssignment.ASSN_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DELAYNull()
		{
			base[tableAssignment.ASSN_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_LEVELING_DELAYNull()
		{
			return IsNull(tableAssignment.ASSN_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_LEVELING_DELAYNull()
		{
			base[tableAssignment.ASSN_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_RATE_TABLENull()
		{
			return IsNull(tableAssignment.ASSN_COST_RATE_TABLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_RATE_TABLENull()
		{
			base[tableAssignment.ASSN_COST_RATE_TABLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UNITSNull()
		{
			return IsNull(tableAssignment.ASSN_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UNITSNull()
		{
			base[tableAssignment.ASSN_UNITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tableAssignment.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_WORKNull()
		{
			base[tableAssignment.ASSN_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REG_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REG_WORKNull()
		{
			base[tableAssignment.ASSN_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_WORKNull()
		{
			base[tableAssignment.ASSN_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_WORKNull()
		{
			base[tableAssignment.ASSN_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_WORKNull()
		{
			base[tableAssignment.ASSN_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_WORKNull()
		{
			base[tableAssignment.ASSN_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tableAssignment.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tableAssignment.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tableAssignment.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tableAssignment.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_WORKNull()
		{
			return IsNull(tableAssignment.AB_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_WORKNull()
		{
			base[tableAssignment.AB_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_STARTNull()
		{
			return IsNull(tableAssignment.AB_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_STARTNull()
		{
			base[tableAssignment.AB_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_FINISHNull()
		{
			return IsNull(tableAssignment.AB_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_FINISHNull()
		{
			base[tableAssignment.AB_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_COST_PER_USENull()
		{
			return IsNull(tableAssignment.AB_COST_PER_USEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_COST_PER_USENull()
		{
			base[tableAssignment.AB_COST_PER_USEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAB_COSTNull()
		{
			return IsNull(tableAssignment.AB_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAB_COSTNull()
		{
			base[tableAssignment.AB_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESUME_DATENull()
		{
			return IsNull(tableAssignment.ASSN_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESUME_DATENull()
		{
			base[tableAssignment.ASSN_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_STOP_DATENull()
		{
			return IsNull(tableAssignment.ASSN_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_STOP_DATENull()
		{
			base[tableAssignment.ASSN_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ENTSUMPROJIDNull()
		{
			return IsNull(tableAssignment.ASSN_ENTSUMPROJIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ENTSUMPROJIDNull()
		{
			base[tableAssignment.ASSN_ENTSUMPROJIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COSTNull()
		{
			base[tableAssignment.ASSN_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_COSTNull()
		{
			base[tableAssignment.ASSN_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_OVT_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_OVT_COSTNull()
		{
			base[tableAssignment.ASSN_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_COSTNull()
		{
			base[tableAssignment.ASSN_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_REM_OVT_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_REM_OVT_COSTNull()
		{
			base[tableAssignment.ASSN_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OVT_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OVT_COSTNull()
		{
			base[tableAssignment.ASSN_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tableAssignment.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tableAssignment.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tableAssignment.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tableAssignment.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PCT_WORK_COMPLETENull()
		{
			return IsNull(tableAssignment.ASSN_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PCT_WORK_COMPLETENull()
		{
			base[tableAssignment.ASSN_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACWPNull()
		{
			return IsNull(tableAssignment.ASSN_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACWPNull()
		{
			base[tableAssignment.ASSN_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BCWPNull()
		{
			return IsNull(tableAssignment.ASSN_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BCWPNull()
		{
			base[tableAssignment.ASSN_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BCWSNull()
		{
			return IsNull(tableAssignment.ASSN_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BCWSNull()
		{
			base[tableAssignment.ASSN_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BOOKING_TYPENull()
		{
			return IsNull(tableAssignment.ASSN_BOOKING_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BOOKING_TYPENull()
		{
			base[tableAssignment.ASSN_BOOKING_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DEMAND_REQNull()
		{
			return IsNull(tableAssignment.ASSN_DEMAND_REQColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DEMAND_REQNull()
		{
			base[tableAssignment.ASSN_DEMAND_REQColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_MATERIAL_RATE_FMTNull()
		{
			return IsNull(tableAssignment.ASSN_MATERIAL_RATE_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_MATERIAL_RATE_FMTNull()
		{
			base[tableAssignment.ASSN_MATERIAL_RATE_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_DELAY_FMTNull()
		{
			return IsNull(tableAssignment.ASSN_DELAY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_DELAY_FMTNull()
		{
			base[tableAssignment.ASSN_DELAY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_VARNull()
		{
			return IsNull(tableAssignment.ASSN_START_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_VARNull()
		{
			base[tableAssignment.ASSN_START_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_VARNull()
		{
			return IsNull(tableAssignment.ASSN_FINISH_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_VARNull()
		{
			base[tableAssignment.ASSN_FINISH_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HAS_LINKED_FIELDSNull()
		{
			return IsNull(tableAssignment.ASSN_HAS_LINKED_FIELDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HAS_LINKED_FIELDSNull()
		{
			base[tableAssignment.ASSN_HAS_LINKED_FIELDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_DELETED_IN_PROJNull()
		{
			return IsNull(tableAssignment.WASSN_DELETED_IN_PROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_DELETED_IN_PROJNull()
		{
			base[tableAssignment.WASSN_DELETED_IN_PROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_IS_NEW_ASSNNull()
		{
			return IsNull(tableAssignment.WASSN_IS_NEW_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_IS_NEW_ASSNNull()
		{
			base[tableAssignment.WASSN_IS_NEW_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_REMOVED_BY_RESNull()
		{
			return IsNull(tableAssignment.WASSN_REMOVED_BY_RESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_REMOVED_BY_RESNull()
		{
			base[tableAssignment.WASSN_REMOVED_BY_RESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_MGR_UPDATEDNull()
		{
			return IsNull(tableAssignment.WASSN_MGR_UPDATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_MGR_UPDATEDNull()
		{
			base[tableAssignment.WASSN_MGR_UPDATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_ACTUALS_PENDINGNull()
		{
			return IsNull(tableAssignment.WASSN_ACTUALS_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_ACTUALS_PENDINGNull()
		{
			base[tableAssignment.WASSN_ACTUALS_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_SEND_UPDATE_NEEDEDNull()
		{
			return IsNull(tableAssignment.WASSN_SEND_UPDATE_NEEDEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_SEND_UPDATE_NEEDEDNull()
		{
			base[tableAssignment.WASSN_SEND_UPDATE_NEEDEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_TRACKING_MODENull()
		{
			return IsNull(tableAssignment.WASSN_UPDATE_TRACKING_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_TRACKING_MODENull()
		{
			base[tableAssignment.WASSN_UPDATE_TRACKING_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_CONFIRMEDNull()
		{
			return IsNull(tableAssignment.ASSN_IS_CONFIRMEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_CONFIRMEDNull()
		{
			base[tableAssignment.ASSN_IS_CONFIRMEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_PUBLISHEDNull()
		{
			return IsNull(tableAssignment.ASSN_IS_PUBLISHEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_PUBLISHEDNull()
		{
			base[tableAssignment.ASSN_IS_PUBLISHEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_IS_OVERALLOCATEDNull()
		{
			return IsNull(tableAssignment.ASSN_IS_OVERALLOCATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_IS_OVERALLOCATEDNull()
		{
			base[tableAssignment.ASSN_IS_OVERALLOCATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RES_TYPENull()
		{
			return IsNull(tableAssignment.ASSN_RES_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RES_TYPENull()
		{
			base[tableAssignment.ASSN_RES_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_RESPONSE_PENDINGNull()
		{
			return IsNull(tableAssignment.ASSN_RESPONSE_PENDINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_RESPONSE_PENDINGNull()
		{
			base[tableAssignment.ASSN_RESPONSE_PENDINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UPDATE_NEEDEDNull()
		{
			return IsNull(tableAssignment.ASSN_UPDATE_NEEDEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UPDATE_NEEDEDNull()
		{
			base[tableAssignment.ASSN_UPDATE_NEEDEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_UID_OWNERNull()
		{
			return IsNull(tableAssignment.RES_UID_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_UID_OWNERNull()
		{
			base[tableAssignment.RES_UID_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_UID_MANAGERNull()
		{
			return IsNull(tableAssignment.WRES_UID_MANAGERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_UID_MANAGERNull()
		{
			base[tableAssignment.WRES_UID_MANAGERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BUDGET_COSTNull()
		{
			return IsNull(tableAssignment.ASSN_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BUDGET_COSTNull()
		{
			base[tableAssignment.ASSN_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_BUDGET_WORKNull()
		{
			return IsNull(tableAssignment.ASSN_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_BUDGET_WORKNull()
		{
			base[tableAssignment.ASSN_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableAssignment.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableAssignment.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_DIGITSNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_CURRENCY_DIGITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_DIGITSNull()
		{
			base[tableAssignment.PROJ_OPT_CURRENCY_DIGITSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_POSITIONNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_CURRENCY_POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_POSITIONNull()
		{
			base[tableAssignment.PROJ_OPT_CURRENCY_POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_CURRENCY_SYMBOLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_SYMBOLNull()
		{
			base[tableAssignment.PROJ_OPT_CURRENCY_SYMBOLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_COST_VARNull()
		{
			return IsNull(tableAssignment.ASSN_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_COST_VARNull()
		{
			base[tableAssignment.ASSN_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CVNull()
		{
			return IsNull(tableAssignment.ASSN_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CVNull()
		{
			base[tableAssignment.ASSN_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableAssignment.ASSN_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableAssignment.ASSN_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableAssignment.ASSN_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_HYPERLINK_ADDRESSNull()
		{
			base[tableAssignment.ASSN_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentHyperlinkHrefNull()
		{
			return IsNull(tableAssignment.AssignmentHyperlinkHrefColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentHyperlinkHrefNull()
		{
			base[tableAssignment.AssignmentHyperlinkHrefColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_COMMENTSNull()
		{
			return IsNull(tableAssignment.WASSN_COMMENTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_COMMENTSNull()
		{
			base[tableAssignment.WASSN_COMMENTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_NOTESNull()
		{
			return IsNull(tableAssignment.ASSN_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_NOTESNull()
		{
			base[tableAssignment.ASSN_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_SVNull()
		{
			return IsNull(tableAssignment.ASSN_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_SVNull()
		{
			base[tableAssignment.ASSN_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_VACNull()
		{
			return IsNull(tableAssignment.ASSN_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_VACNull()
		{
			base[tableAssignment.ASSN_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORK_VARNull()
		{
			return IsNull(tableAssignment.ASSN_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORK_VARNull()
		{
			base[tableAssignment.ASSN_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_MATERIAL_LABELNull()
		{
			return IsNull(tableAssignment.RES_MATERIAL_LABELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_MATERIAL_LABELNull()
		{
			base[tableAssignment.RES_MATERIAL_LABELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BOOKING_TYPENull()
		{
			return IsNull(tableAssignment.RES_BOOKING_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BOOKING_TYPENull()
		{
			base[tableAssignment.RES_BOOKING_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TYPENull()
		{
			return IsNull(tableAssignment.RES_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TYPENull()
		{
			base[tableAssignment.RES_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_GROUPNull()
		{
			return IsNull(tableAssignment.RES_GROUPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_GROUPNull()
		{
			base[tableAssignment.RES_GROUPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceIsGenericNull()
		{
			return IsNull(tableAssignment.ResourceIsGenericColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceIsGenericNull()
		{
			base[tableAssignment.ResourceIsGenericColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentProcessStatusNull()
		{
			return IsNull(tableAssignment.AssignmentProcessStatusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentProcessStatusNull()
		{
			base[tableAssignment.AssignmentProcessStatusColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_UIDNull()
		{
			return IsNull(tableAssignment.WOBJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_UIDNull()
		{
			base[tableAssignment.WOBJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableAssignment.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableAssignment.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableAssignment.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableAssignment.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PARENT_UIDNull()
		{
			return IsNull(tableAssignment.TASK_PARENT_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PARENT_UIDNull()
		{
			base[tableAssignment.TASK_PARENT_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IDNull()
		{
			return IsNull(tableAssignment.TASK_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IDNull()
		{
			base[tableAssignment.TASK_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MILESTONENull()
		{
			return IsNull(tableAssignment.TASK_IS_MILESTONEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MILESTONENull()
		{
			base[tableAssignment.TASK_IS_MILESTONEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_SUMMARYNull()
		{
			return IsNull(tableAssignment.TASK_IS_SUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_SUMMARYNull()
		{
			base[tableAssignment.TASK_IS_SUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MARKEDNull()
		{
			return IsNull(tableAssignment.TASK_IS_MARKEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MARKEDNull()
		{
			base[tableAssignment.TASK_IS_MARKEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IGNORES_RES_CALNull()
		{
			return IsNull(tableAssignment.TASK_IGNORES_RES_CALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IGNORES_RES_CALNull()
		{
			base[tableAssignment.TASK_IGNORES_RES_CALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_EFFORT_DRIVENNull()
		{
			return IsNull(tableAssignment.TASK_IS_EFFORT_DRIVENColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_EFFORT_DRIVENNull()
		{
			base[tableAssignment.TASK_IS_EFFORT_DRIVENColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_CRITICALNull()
		{
			return IsNull(tableAssignment.TASK_IS_CRITICALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_CRITICALNull()
		{
			base[tableAssignment.TASK_IS_CRITICALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_EXTERNALNull()
		{
			return IsNull(tableAssignment.TASK_IS_EXTERNALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_EXTERNALNull()
		{
			base[tableAssignment.TASK_IS_EXTERNALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_FROM_FINISH_SUBPROJNull()
		{
			return IsNull(tableAssignment.TASK_IS_FROM_FINISH_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_FROM_FINISH_SUBPROJNull()
		{
			base[tableAssignment.TASK_IS_FROM_FINISH_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_OVERALLOCATEDNull()
		{
			return IsNull(tableAssignment.TASK_IS_OVERALLOCATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_OVERALLOCATEDNull()
		{
			base[tableAssignment.TASK_IS_OVERALLOCATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_RECURRINGNull()
		{
			return IsNull(tableAssignment.TASK_IS_RECURRINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_RECURRINGNull()
		{
			base[tableAssignment.TASK_IS_RECURRINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_RECURRING_SUMMARYNull()
		{
			return IsNull(tableAssignment.TASK_IS_RECURRING_SUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_RECURRING_SUMMARYNull()
		{
			base[tableAssignment.TASK_IS_RECURRING_SUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_SUBPROJNull()
		{
			return IsNull(tableAssignment.TASK_IS_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_SUBPROJNull()
		{
			base[tableAssignment.TASK_IS_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_READONLY_SUBPROJNull()
		{
			return IsNull(tableAssignment.TASK_IS_READONLY_SUBPROJColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_READONLY_SUBPROJNull()
		{
			base[tableAssignment.TASK_IS_READONLY_SUBPROJColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAYNull()
		{
			return IsNull(tableAssignment.TASK_LEVELING_DELAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAYNull()
		{
			base[tableAssignment.TASK_LEVELING_DELAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_DELAY_FMTNull()
		{
			return IsNull(tableAssignment.TASK_LEVELING_DELAY_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_DELAY_FMTNull()
		{
			base[tableAssignment.TASK_LEVELING_DELAY_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_CAN_SPLITNull()
		{
			return IsNull(tableAssignment.TASK_LEVELING_CAN_SPLITColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_CAN_SPLITNull()
		{
			base[tableAssignment.TASK_LEVELING_CAN_SPLITColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LEVELING_ADJUSTS_ASSNNull()
		{
			return IsNull(tableAssignment.TASK_LEVELING_ADJUSTS_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LEVELING_ADJUSTS_ASSNNull()
		{
			base[tableAssignment.TASK_LEVELING_ADJUSTS_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_IS_ESTNull()
		{
			return IsNull(tableAssignment.TASK_DUR_IS_ESTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_IS_ESTNull()
		{
			base[tableAssignment.TASK_DUR_IS_ESTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DURNull()
		{
			return IsNull(tableAssignment.TASK_SCHED_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DURNull()
		{
			base[tableAssignment.TASK_SCHED_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_DUR_FMTNull()
		{
			return IsNull(tableAssignment.TASK_SCHED_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_DUR_FMTNull()
		{
			base[tableAssignment.TASK_SCHED_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_VARNull()
		{
			return IsNull(tableAssignment.TASK_DUR_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_VARNull()
		{
			base[tableAssignment.TASK_DUR_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EACNull()
		{
			return IsNull(tableAssignment.TASK_EACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EACNull()
		{
			base[tableAssignment.TASK_EACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_VACNull()
		{
			return IsNull(tableAssignment.TASK_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_VACNull()
		{
			base[tableAssignment.TASK_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_DURNull()
		{
			return IsNull(tableAssignment.TASK_ACT_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_DURNull()
		{
			base[tableAssignment.TASK_ACT_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_DURNull()
		{
			return IsNull(tableAssignment.TASK_REM_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_DURNull()
		{
			base[tableAssignment.TASK_REM_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_TYPENull()
		{
			return IsNull(tableAssignment.TASK_CONSTRAINT_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_TYPENull()
		{
			base[tableAssignment.TASK_CONSTRAINT_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONSTRAINT_DATENull()
		{
			return IsNull(tableAssignment.TASK_CONSTRAINT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONSTRAINT_DATENull()
		{
			base[tableAssignment.TASK_CONSTRAINT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_STARTNull()
		{
			return IsNull(tableAssignment.TASK_ACT_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_STARTNull()
		{
			base[tableAssignment.TASK_ACT_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_FINISHNull()
		{
			return IsNull(tableAssignment.TASK_ACT_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_FINISHNull()
		{
			base[tableAssignment.TASK_ACT_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRIORITYNull()
		{
			return IsNull(tableAssignment.TASK_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRIORITYNull()
		{
			base[tableAssignment.TASK_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_COMPNull()
		{
			return IsNull(tableAssignment.TASK_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_COMPNull()
		{
			base[tableAssignment.TASK_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PCT_WORK_COMPNull()
		{
			return IsNull(tableAssignment.TASK_PCT_WORK_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PCT_WORK_COMPNull()
		{
			base[tableAssignment.TASK_PCT_WORK_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TYPENull()
		{
			return IsNull(tableAssignment.TASK_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TYPENull()
		{
			base[tableAssignment.TASK_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COST_ACCRUALNull()
		{
			return IsNull(tableAssignment.TASK_FIXED_COST_ACCRUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COST_ACCRUALNull()
		{
			base[tableAssignment.TASK_FIXED_COST_ACCRUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DEADLINENull()
		{
			return IsNull(tableAssignment.TASK_DEADLINEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DEADLINENull()
		{
			base[tableAssignment.TASK_DEADLINEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORKNull()
		{
			return IsNull(tableAssignment.TASK_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORKNull()
		{
			base[tableAssignment.TASK_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_WORKNull()
		{
			return IsNull(tableAssignment.TASK_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_WORKNull()
		{
			base[tableAssignment.TASK_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REG_WORKNull()
		{
			return IsNull(tableAssignment.TASK_REG_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REG_WORKNull()
		{
			base[tableAssignment.TASK_REG_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_WORKNull()
		{
			return IsNull(tableAssignment.TASK_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_WORKNull()
		{
			base[tableAssignment.TASK_ACT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_WORKNull()
		{
			return IsNull(tableAssignment.TASK_ACT_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_WORKNull()
		{
			base[tableAssignment.TASK_ACT_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_WORKNull()
		{
			return IsNull(tableAssignment.TASK_REM_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_WORKNull()
		{
			base[tableAssignment.TASK_REM_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_WORKNull()
		{
			return IsNull(tableAssignment.TASK_REM_OVT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_WORKNull()
		{
			base[tableAssignment.TASK_REM_OVT_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COSTNull()
		{
			return IsNull(tableAssignment.TASK_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COSTNull()
		{
			base[tableAssignment.TASK_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OVT_COSTNull()
		{
			return IsNull(tableAssignment.TASK_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OVT_COSTNull()
		{
			base[tableAssignment.TASK_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FIXED_COSTNull()
		{
			return IsNull(tableAssignment.TASK_FIXED_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FIXED_COSTNull()
		{
			base[tableAssignment.TASK_FIXED_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_COSTNull()
		{
			return IsNull(tableAssignment.TASK_ACT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_COSTNull()
		{
			base[tableAssignment.TASK_ACT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACT_OVT_COSTNull()
		{
			return IsNull(tableAssignment.TASK_ACT_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACT_OVT_COSTNull()
		{
			base[tableAssignment.TASK_ACT_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_COSTNull()
		{
			return IsNull(tableAssignment.TASK_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_COSTNull()
		{
			base[tableAssignment.TASK_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_REM_OVT_COSTNull()
		{
			return IsNull(tableAssignment.TASK_REM_OVT_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_REM_OVT_COSTNull()
		{
			base[tableAssignment.TASK_REM_OVT_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PHY_PCT_COMPNull()
		{
			return IsNull(tableAssignment.TASK_PHY_PCT_COMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PHY_PCT_COMPNull()
		{
			base[tableAssignment.TASK_PHY_PCT_COMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EVMETHODNull()
		{
			return IsNull(tableAssignment.TASK_EVMETHODColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EVMETHODNull()
		{
			base[tableAssignment.TASK_EVMETHODColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_LEVELNull()
		{
			return IsNull(tableAssignment.TASK_OUTLINE_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_LEVELNull()
		{
			base[tableAssignment.TASK_OUTLINE_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_OUTLINE_NUMNull()
		{
			return IsNull(tableAssignment.TASK_OUTLINE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_OUTLINE_NUMNull()
		{
			base[tableAssignment.TASK_OUTLINE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CAL_UIDNull()
		{
			return IsNull(tableAssignment.TASK_CAL_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CAL_UIDNull()
		{
			base[tableAssignment.TASK_CAL_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_STARTNull()
		{
			return IsNull(tableAssignment.TASK_SCHED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_STARTNull()
		{
			base[tableAssignment.TASK_SCHED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_VARNull()
		{
			return IsNull(tableAssignment.TASK_START_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_VARNull()
		{
			base[tableAssignment.TASK_START_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SCHED_FINISHNull()
		{
			return IsNull(tableAssignment.TASK_SCHED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SCHED_FINISHNull()
		{
			base[tableAssignment.TASK_SCHED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_VARNull()
		{
			return IsNull(tableAssignment.TASK_FINISH_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_VARNull()
		{
			base[tableAssignment.TASK_FINISH_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_RESUME_DATENull()
		{
			return IsNull(tableAssignment.TASK_RESUME_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_RESUME_DATENull()
		{
			base[tableAssignment.TASK_RESUME_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_STOP_DATENull()
		{
			return IsNull(tableAssignment.TASK_STOP_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_STOP_DATENull()
		{
			base[tableAssignment.TASK_STOP_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRELEVELED_STARTNull()
		{
			return IsNull(tableAssignment.TASK_PRELEVELED_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRELEVELED_STARTNull()
		{
			base[tableAssignment.TASK_PRELEVELED_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_PRELEVELED_FINISHNull()
		{
			return IsNull(tableAssignment.TASK_PRELEVELED_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_PRELEVELED_FINISHNull()
		{
			base[tableAssignment.TASK_PRELEVELED_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EARLY_STARTNull()
		{
			return IsNull(tableAssignment.TASK_EARLY_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EARLY_STARTNull()
		{
			base[tableAssignment.TASK_EARLY_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EARLY_FINISHNull()
		{
			return IsNull(tableAssignment.TASK_EARLY_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EARLY_FINISHNull()
		{
			base[tableAssignment.TASK_EARLY_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LATE_STARTNull()
		{
			return IsNull(tableAssignment.TASK_LATE_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LATE_STARTNull()
		{
			base[tableAssignment.TASK_LATE_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_LATE_FINISHNull()
		{
			return IsNull(tableAssignment.TASK_LATE_FINISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_LATE_FINISHNull()
		{
			base[tableAssignment.TASK_LATE_FINISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_START_0Null()
		{
			return IsNull(tableAssignment.TB_BASE_START_0Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_START_0Null()
		{
			base[tableAssignment.TB_BASE_START_0Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_FINISH_0Null()
		{
			return IsNull(tableAssignment.TB_BASE_FINISH_0Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_FINISH_0Null()
		{
			base[tableAssignment.TB_BASE_FINISH_0Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_COST_0Null()
		{
			return IsNull(tableAssignment.TB_BASE_COST_0Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_COST_0Null()
		{
			base[tableAssignment.TB_BASE_COST_0Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_WORK_0Null()
		{
			return IsNull(tableAssignment.TB_BASE_WORK_0Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_WORK_0Null()
		{
			base[tableAssignment.TB_BASE_WORK_0Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTB_BASE_DUR_0Null()
		{
			return IsNull(tableAssignment.TB_BASE_DUR_0Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTB_BASE_DUR_0Null()
		{
			base[tableAssignment.TB_BASE_DUR_0Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BCWSNull()
		{
			return IsNull(tableAssignment.TASK_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BCWSNull()
		{
			base[tableAssignment.TASK_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BCWPNull()
		{
			return IsNull(tableAssignment.TASK_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BCWPNull()
		{
			base[tableAssignment.TASK_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_ACWPNull()
		{
			return IsNull(tableAssignment.TASK_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_ACWPNull()
		{
			base[tableAssignment.TASK_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FREE_SLACKNull()
		{
			return IsNull(tableAssignment.TASK_FREE_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FREE_SLACKNull()
		{
			base[tableAssignment.TASK_FREE_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TOTAL_SLACKNull()
		{
			return IsNull(tableAssignment.TASK_TOTAL_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TOTAL_SLACKNull()
		{
			base[tableAssignment.TASK_TOTAL_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HAS_LINKED_FIELDSNull()
		{
			return IsNull(tableAssignment.TASK_HAS_LINKED_FIELDSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HAS_LINKED_FIELDSNull()
		{
			base[tableAssignment.TASK_HAS_LINKED_FIELDSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WBSNull()
		{
			return IsNull(tableAssignment.TASK_WBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WBSNull()
		{
			base[tableAssignment.TASK_WBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAddPositionNull()
		{
			return IsNull(tableAssignment.AddPositionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAddPositionNull()
		{
			base[tableAssignment.AddPositionColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAddAfterTaskUIDNull()
		{
			return IsNull(tableAssignment.AddAfterTaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAddAfterTaskUIDNull()
		{
			base[tableAssignment.AddAfterTaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDurationTypeNull()
		{
			return IsNull(tableAssignment.DurationTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDurationTypeNull()
		{
			base[tableAssignment.DurationTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_DOC_REF_CNTNull()
		{
			return IsNull(tableAssignment.WOBJ_DOC_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_DOC_REF_CNTNull()
		{
			base[tableAssignment.WOBJ_DOC_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_ISSUE_REF_CNTNull()
		{
			return IsNull(tableAssignment.WOBJ_ISSUE_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_ISSUE_REF_CNTNull()
		{
			base[tableAssignment.WOBJ_ISSUE_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_RISK_REF_CNTNull()
		{
			return IsNull(tableAssignment.WOBJ_RISK_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_RISK_REF_CNTNull()
		{
			base[tableAssignment.WOBJ_RISK_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWOBJ_OTHER_REF_CNTNull()
		{
			return IsNull(tableAssignment.WOBJ_OTHER_REF_CNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWOBJ_OTHER_REF_CNTNull()
		{
			base[tableAssignment.WOBJ_OTHER_REF_CNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_TYPENull()
		{
			return IsNull(tableAssignment.PROJ_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_TYPENull()
		{
			base[tableAssignment.PROJ_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_EXT_PROJ_UIDNull()
		{
			return IsNull(tableAssignment.TASK_EXT_PROJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_EXT_PROJ_UIDNull()
		{
			base[tableAssignment.TASK_EXT_PROJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_COSTNull()
		{
			return IsNull(tableAssignment.TASK_BUDGET_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_COSTNull()
		{
			base[tableAssignment.TASK_BUDGET_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_NULLNull()
		{
			return IsNull(tableAssignment.TASK_IS_NULLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_NULLNull()
		{
			base[tableAssignment.TASK_IS_NULLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_BUDGET_WORKNull()
		{
			return IsNull(tableAssignment.TASK_BUDGET_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_BUDGET_WORKNull()
		{
			base[tableAssignment.TASK_BUDGET_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CONTACTNull()
		{
			return IsNull(tableAssignment.TASK_CONTACTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CONTACTNull()
		{
			base[tableAssignment.TASK_CONTACTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_COST_VARNull()
		{
			return IsNull(tableAssignment.TASK_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_COST_VARNull()
		{
			base[tableAssignment.TASK_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CPINull()
		{
			return IsNull(tableAssignment.TASK_CPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CPINull()
		{
			base[tableAssignment.TASK_CPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CVNull()
		{
			return IsNull(tableAssignment.TASK_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CVNull()
		{
			base[tableAssignment.TASK_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCVPNull()
		{
			return IsNull(tableAssignment.TaskCVPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCVPNull()
		{
			base[tableAssignment.TaskCVPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_SLACKNull()
		{
			return IsNull(tableAssignment.TASK_START_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_SLACKNull()
		{
			base[tableAssignment.TASK_START_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_SLACKNull()
		{
			return IsNull(tableAssignment.TASK_FINISH_SLACKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_SLACKNull()
		{
			base[tableAssignment.TASK_FINISH_SLACKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableAssignment.TASK_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableAssignment.TASK_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableAssignment.TASK_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_ADDRESSNull()
		{
			base[tableAssignment.TASK_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HYPERLINK_SUB_ADDRESSNull()
		{
			return IsNull(tableAssignment.TASK_HYPERLINK_SUB_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HYPERLINK_SUB_ADDRESSNull()
		{
			base[tableAssignment.TASK_HYPERLINK_SUB_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_ROLLED_UPNull()
		{
			return IsNull(tableAssignment.TASK_IS_ROLLED_UPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_ROLLED_UPNull()
		{
			base[tableAssignment.TASK_IS_ROLLED_UPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NOTESNull()
		{
			return IsNull(tableAssignment.TASK_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NOTESNull()
		{
			base[tableAssignment.TASK_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SPINull()
		{
			return IsNull(tableAssignment.TASK_SPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SPINull()
		{
			base[tableAssignment.TASK_SPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_SVNull()
		{
			return IsNull(tableAssignment.TASK_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_SVNull()
		{
			base[tableAssignment.TASK_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskSVPNull()
		{
			return IsNull(tableAssignment.TaskSVPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskSVPNull()
		{
			base[tableAssignment.TaskSVPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_TCPINull()
		{
			return IsNull(tableAssignment.TASK_TCPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_TCPINull()
		{
			base[tableAssignment.TASK_TCPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WORK_VARNull()
		{
			return IsNull(tableAssignment.TASK_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WORK_VARNull()
		{
			base[tableAssignment.TASK_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_MANUALNull()
		{
			return IsNull(tableAssignment.TASK_IS_MANUALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_MANUALNull()
		{
			base[tableAssignment.TASK_IS_MANUALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_ACTIVENull()
		{
			return IsNull(tableAssignment.TASK_IS_ACTIVEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_ACTIVENull()
		{
			base[tableAssignment.TASK_IS_ACTIVEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_IS_DISPSUMMARYNull()
		{
			return IsNull(tableAssignment.TASK_IS_DISPSUMMARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_IS_DISPSUMMARYNull()
		{
			base[tableAssignment.TASK_IS_DISPSUMMARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_DATENull()
		{
			return IsNull(tableAssignment.TASK_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_DATENull()
		{
			base[tableAssignment.TASK_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_DATENull()
		{
			return IsNull(tableAssignment.TASK_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_DATENull()
		{
			base[tableAssignment.TASK_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_START_TXTNull()
		{
			return IsNull(tableAssignment.TASK_START_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_START_TXTNull()
		{
			base[tableAssignment.TASK_START_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_FINISH_TXTNull()
		{
			return IsNull(tableAssignment.TASK_FINISH_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_FINISH_TXTNull()
		{
			base[tableAssignment.TASK_FINISH_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DURNull()
		{
			return IsNull(tableAssignment.TASK_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DURNull()
		{
			base[tableAssignment.TASK_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_FMTNull()
		{
			return IsNull(tableAssignment.TASK_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_FMTNull()
		{
			base[tableAssignment.TASK_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_DUR_TXTNull()
		{
			return IsNull(tableAssignment.TASK_DUR_TXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_DUR_TXTNull()
		{
			base[tableAssignment.TASK_DUR_TXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_WINPROJ_UNIQUE_IDNull()
		{
			return IsNull(tableAssignment.TASK_WINPROJ_UNIQUE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_WINPROJ_UNIQUE_IDNull()
		{
			base[tableAssignment.TASK_WINPROJ_UNIQUE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_HIERARCHYNull()
		{
			return IsNull(tableAssignment.TASK_HIERARCHYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_HIERARCHYNull()
		{
			base[tableAssignment.TASK_HIERARCHYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_WORK_VARNull()
		{
			return IsNull(tableAssignment.RES_WORK_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_WORK_VARNull()
		{
			base[tableAssignment.RES_WORK_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_VACNull()
		{
			return IsNull(tableAssignment.RES_VACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_VACNull()
		{
			base[tableAssignment.RES_VACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_SVNull()
		{
			return IsNull(tableAssignment.RES_SVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_SVNull()
		{
			base[tableAssignment.RES_SVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CVNull()
		{
			return IsNull(tableAssignment.RES_CVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CVNull()
		{
			base[tableAssignment.RES_CVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COST_VARNull()
		{
			return IsNull(tableAssignment.RES_COST_VARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COST_VARNull()
		{
			base[tableAssignment.RES_COST_VARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_REM_COSTNull()
		{
			return IsNull(tableAssignment.RES_REM_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_REM_COSTNull()
		{
			base[tableAssignment.RES_REM_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IS_OVERALLOCATEDNull()
		{
			return IsNull(tableAssignment.RES_IS_OVERALLOCATEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IS_OVERALLOCATEDNull()
		{
			base[tableAssignment.RES_IS_OVERALLOCATEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IDNull()
		{
			return IsNull(tableAssignment.RES_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IDNull()
		{
			base[tableAssignment.RES_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableAssignment.RES_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_ADDRESSNull()
		{
			base[tableAssignment.RES_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableAssignment.RES_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableAssignment.RES_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BCWSNull()
		{
			return IsNull(tableAssignment.RES_BCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BCWSNull()
		{
			base[tableAssignment.RES_BCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BCWPNull()
		{
			return IsNull(tableAssignment.RES_BCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BCWPNull()
		{
			base[tableAssignment.RES_BCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ACWPNull()
		{
			return IsNull(tableAssignment.RES_ACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ACWPNull()
		{
			base[tableAssignment.RES_ACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_DEF_ASSN_OWNER_NAMENull()
		{
			return IsNull(tableAssignment.RES_DEF_ASSN_OWNER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_DEF_ASSN_OWNER_NAMENull()
		{
			base[tableAssignment.RES_DEF_ASSN_OWNER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_OWNER_NAMENull()
		{
			return IsNull(tableAssignment.ASSN_OWNER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_OWNER_NAMENull()
		{
			base[tableAssignment.ASSN_OWNER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_STATUS_MANAGER_NAMENull()
		{
			return IsNull(tableAssignment.ASSN_STATUS_MANAGER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_STATUS_MANAGER_NAMENull()
		{
			base[tableAssignment.ASSN_STATUS_MANAGER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MINUTES_PER_DAYNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_MINUTES_PER_DAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MINUTES_PER_DAYNull()
		{
			base[tableAssignment.PROJ_OPT_MINUTES_PER_DAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_MINUTES_PER_WEEKNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_MINUTES_PER_WEEKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_MINUTES_PER_WEEKNull()
		{
			base[tableAssignment.PROJ_OPT_MINUTES_PER_WEEKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_DAYS_PER_MONTHNull()
		{
			return IsNull(tableAssignment.PROJ_OPT_DAYS_PER_MONTHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_DAYS_PER_MONTHNull()
		{
			base[tableAssignment.PROJ_OPT_DAYS_PER_MONTHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_OPT_CURRENCY_CODENull()
		{
			return IsNull(tableAssignment.PROJ_OPT_CURRENCY_CODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_OPT_CURRENCY_CODENull()
		{
			base[tableAssignment.PROJ_OPT_CURRENCY_CODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_IDENTIFIERNull()
		{
			return IsNull(tableAssignment.PROJ_IDENTIFIERcolumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_IDENTIFIERNull()
		{
			base[tableAssignment.PROJ_IDENTIFIERcolumn] = Convert.DBNull;
		}
	}

	public class TaskCustomFieldsRow : DataRow
	{
		private TaskCustomFieldsDataTable tableTaskCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableTaskCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableTaskCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableTaskCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableTaskCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableTaskCustomFields.TASK_UIDColumn];
			}
			set
			{
				base[tableTaskCustomFields.TASK_UIDColumn] = value;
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
					return (Guid)base[tableTaskCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.MD_PROP_UIDColumn] = value;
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
					return (int)base[tableTaskCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.MD_PROP_IDColumn] = value;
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
					return (byte)base[tableTaskCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.FIELD_TYPE_ENUMColumn] = value;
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
					return (bool)base[tableTaskCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.FLAG_VALUEColumn] = value;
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
					return (string)base[tableTaskCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.TEXT_VALUEColumn] = value;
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
					return (DateTime)base[tableTaskCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.DATE_VALUEColumn] = value;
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
					return (Guid)base[tableTaskCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.CODE_VALUEColumn] = value;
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
					return (int)base[tableTaskCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.DUR_VALUEColumn] = value;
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
					return (decimal)base[tableTaskCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.NUM_VALUEColumn] = value;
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
					return (byte)base[tableTaskCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.DUR_FMTColumn] = value;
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
					return (int)base[tableTaskCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'TaskCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTaskCustomFields = (TaskCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableTaskCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableTaskCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableTaskCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableTaskCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableTaskCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableTaskCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableTaskCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableTaskCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableTaskCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableTaskCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableTaskCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableTaskCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableTaskCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableTaskCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableTaskCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableTaskCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableTaskCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableTaskCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableTaskCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableTaskCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableTaskCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableTaskCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class AssignmentCustomFieldsRow : DataRow
	{
		private AssignmentCustomFieldsDataTable tableAssignmentCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableAssignmentCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableAssignmentCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableAssignmentCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableAssignmentCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableAssignmentCustomFields.ASSN_UIDColumn];
			}
			set
			{
				base[tableAssignmentCustomFields.ASSN_UIDColumn] = value;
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
					return (Guid)base[tableAssignmentCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.MD_PROP_UIDColumn] = value;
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
					return (int)base[tableAssignmentCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.MD_PROP_IDColumn] = value;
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
					return (byte)base[tableAssignmentCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.FIELD_TYPE_ENUMColumn] = value;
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
					return (bool)base[tableAssignmentCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.FLAG_VALUEColumn] = value;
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
					return (string)base[tableAssignmentCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.TEXT_VALUEColumn] = value;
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
					return (DateTime)base[tableAssignmentCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.DATE_VALUEColumn] = value;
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
					return (Guid)base[tableAssignmentCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.CODE_VALUEColumn] = value;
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
					return (int)base[tableAssignmentCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.DUR_VALUEColumn] = value;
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
					return (decimal)base[tableAssignmentCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.NUM_VALUEColumn] = value;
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
					return (byte)base[tableAssignmentCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.DUR_FMTColumn] = value;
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
					return (int)base[tableAssignmentCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'AssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentCustomFields = (AssignmentCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableAssignmentCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableAssignmentCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableAssignmentCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableAssignmentCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableAssignmentCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableAssignmentCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableAssignmentCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableAssignmentCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableAssignmentCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableAssignmentCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableAssignmentCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableAssignmentCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableAssignmentCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableAssignmentCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableAssignmentCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableAssignmentCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectRowChangeEvent : EventArgs
	{
		private ProjectRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectRowChangeEvent(ProjectRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentRowChangeEvent : EventArgs
	{
		private AssignmentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentRowChangeEvent(AssignmentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TaskCustomFieldsRowChangeEvent : EventArgs
	{
		private TaskCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskCustomFieldsRowChangeEvent(TaskCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentCustomFieldsRowChangeEvent : EventArgs
	{
		private AssignmentCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentCustomFieldsRowChangeEvent(AssignmentCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ProjectDataTable tableProject;

	private AssignmentDataTable tableAssignment;

	private TaskCustomFieldsDataTable tableTaskCustomFields;

	private AssignmentCustomFieldsDataTable tableAssignmentCustomFields;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectDataTable Project => tableProject;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentDataTable Assignment => tableAssignment;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskCustomFieldsDataTable TaskCustomFields => tableTaskCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentCustomFieldsDataTable AssignmentCustomFields => tableAssignmentCustomFields;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TaskCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "INDICATOR_VALUE", "TEXT_VALUE", "DUR_FMT", "DATE_VALUE", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "DUR_VALUE", "CODE_VALUE", "PROJ_UID", "TASK_UID", "FLAG_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Project, "PROJ_OPT_CURRENCY_POSITION", "PROJ_NAME", "PROJ_OPT_CURRENCY_DIGITS", "PROJ_UID", "PROJ_OPT_CURRENCY_CODE", "WPROJ_TRACKING_METHOD", "PROJ_OPT_CURRENCY_SYMBOL");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "INDICATOR_VALUE", "TEXT_VALUE", "DUR_FMT", "ASSN_UID", "DATE_VALUE", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "DUR_VALUE", "CODE_VALUE", "PROJ_UID", "FLAG_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Assignment, "TASK_COST", "TASK_OUTLINE_NUM", "TASK_LOCKDOWN_BY_MANAGER", "TASK_WORK_VAR", "TASK_OVT_COST", "ASSN_REM_WORK", "TASK_FREE_SLACK", "TASK_LEVELING_DELAY", "PROJ_OPT_MINUTES_PER_WEEK", "PROJ_OPT_MINUTES_PER_DAY", "TASK_CONSTRAINT_TYPE", "TASK_ACT_OVT_WORK", "ASSN_LEVELING_DELAY", "TASK_CAL_UID", "TASK_REM_COST", "RES_UID_OWNER", "TASK_FINISH_VAR", "TASK_ACWP", "ASSN_CV", "TASK_HYPERLINK_SUB_ADDRESS", "ASSN_DELAY", "ASSN_OWNER_NAME", "TASK_HYPERLINK_FRIENDLY_NAME", "ASSN_HYPERLINK_ADDRESS", "DurationType", "PROJ_OPT_CURRENCY_POSITION", "ASSN_BOOKING_TYPE", "ASSN_STOP_DATE", "TaskCVP", "PROJ_OPT_CURRENCY_SYMBOL", "TASK_START_SLACK", "RES_UID", "ASSN_COST_RATE_TABLE", "ASSN_IS_OVERALLOCATED", "ASSN_ACT_START", "ASSN_COST", "ASSN_UID", "TASK_SCHED_START", "TASK_IS_RECURRING", "ASSN_ACT_COST", "RES_REM_COST", "TASK_IS_FROM_FINISH_SUBPROJ", "ASSN_VAC", "ASSN_NOTES", "RES_VAC", "TASK_START_DATE", "ASSN_WORK_VAR", "ASSN_ACT_WORK", "TASK_IS_OVERALLOCATED", "WOBJ_DOC_REF_CNT", "ASSN_IS_CONFIRMED", "WASSN_SEND_UPDATE_NEEDED", "TB_BASE_START_0", "TASK_TYPE", "PROJ_UID", "TB_BASE_DUR_0", "ASSN_DEMAND_REQ", "TASK_ACT_DUR", "TASK_CPI", "TASK_ACT_COST", "WASSN_COMMENTS", "TASK_LATE_START", "ASSN_REM_COST", "WOBJ_RISK_REF_CNT", "TASK_IS_CRITICAL", "RES_CV", "RES_COST_VAR", "AddPosition", "ASSN_OVT_WORK", "TASK_SCHED_FINISH", "ASSN_BCWS", "RES_IS_OVERALLOCATED", "ASSN_RESUME_DATE", "TASK_IS_SUBPROJ", "ASSN_ACT_OVT_COST", "WASSN_UPDATE_TRACKING_MODE", "AB_START", "TASK_OVT_WORK", "PROJ_IDENTIFIER", "TASK_IS_MILESTONE", "RES_WORK_VAR", "MOD_DATE", "AB_COST_PER_USE", "TASK_BCWS", "TASK_SCHED_DUR_FMT", "ASSN_HAS_LINKED_FIELDS", "TASK_PARENT_UID", "ASSN_FINISH_DATE", "WASSN_IS_NEW_ASSN", "TASK_DUR_IS_EST", "TASK_NOTES", "TASK_FIXED_COST_ACCRUAL", "TASK_IS_ACTIVE", "ASSN_ACWP", "ASSN_BCWP", "ASSN_DELAY_FMT", "TASK_BUDGET_WORK", "TASK_REM_OVT_COST", "RES_HYPERLINK_ADDRESS", "TASK_IS_NULL", "WOBJ_ISSUE_REF_CNT", "TASK_REM_WORK", "ASSN_PARENT_UID", "TASK_PRIORITY", "TASK_CONSTRAINT_DATE", "ASSN_RES_TYPE", "TASK_EARLY_FINISH", "ASSN_PCT_WORK_COMPLETE", "TASK_ID", "WOBJ_UID", "TASK_IGNORES_RES_CAL", "ResourceIsGeneric", "TASK_SV", "TASK_STOP_DATE", "TASK_DUR_FMT", "TASK_LATE_FINISH", "TASK_START_TXT", "TASK_BCWP", "TASK_EAC", "TASK_ACT_WORK", "AB_COST", "TASK_PHY_PCT_COMP", "CREATED_DATE", "RES_SV", "ASSN_BUDGET_COST", "TASK_IS_SUMMARY", "TASK_REM_OVT_WORK", "TASK_PCT_WORK_COMP", "ASSN_IS_PUBLISHED", "ASSN_FINISH_VAR", "WOBJ_OTHER_REF_CNT", "TASK_IS_ROLLED_UP", "TB_BASE_COST_0", "TASK_PRELEVELED_FINISH", "TASK_WINPROJ_UNIQUE_ID", "TASK_FINISH_DATE", "TASK_PCT_COMP", "TASK_IS_DISPSUMMARY", "TASK_SCHED_DUR", "TASK_COST_VAR", "TASK_DUR_TXT", "TASK_IS_EFFORT_DRIVEN", "RES_HYPERLINK_FRIENDLY_NAME", "TASK_LEVELING_ADJUSTS_ASSN", "RES_NAME", "RES_TYPE", "TASK_PRELEVELED_START", "ASSN_BUDGET_WORK", "TASK_REM_DUR", "WASSN_REMOVED_BY_RES", "PROJ_NAME", "ASSN_HYPERLINK_FRIENDLY_NAME", "TASK_FIXED_COST", "RES_ACWP", "ASSN_START_VAR", "TASK_EXT_PROJ_UID", "RES_BCWS", "ASSN_REM_OVT_COST", "TASK_BUDGET_COST", "ASSN_REG_WORK", "ASSN_UPDATE_NEEDED", "TASK_ACT_FINISH", "TASK_RESUME_DATE", "ASSN_REM_OVT_WORK", "TASK_VAC", "RES_ID", "PROJ_OPT_DAYS_PER_MONTH", "TASK_IS_MANUAL", "TB_BASE_FINISH_0", "TASK_START_VAR", "TaskSVP", "TASK_EARLY_START", "TASK_OUTLINE_LEVEL", "ASSN_UNITS", "ASSN_COST_VAR", "RES_BOOKING_TYPE", "TASK_FINISH_SLACK", "TASK_HAS_LINKED_FIELDS", "TASK_FINISH_TXT", "WASSN_MGR_UPDATED", "ASSN_MATERIAL_RATE_FMT", "ASSN_ACT_FINISH", "PROJ_TYPE", "TASK_HIERARCHY", "RES_GROUP", "TASK_ACT_START", "ASSN_OVT_COST", "TASK_IS_MARKED", "TB_BASE_WORK_0", "RES_DEF_ASSN_OWNER_NAME", "AssignmentHyperlinkHref", "TASK_DUR_VAR", "TASK_ACT_OVT_COST", "WRES_UID_MANAGER", "ASSN_WORK", "TASK_NAME", "WASSN_LOCKDOWN_BY_MANAGER", "TASK_LEVELING_DELAY_FMT", "TASK_HYPERLINK_ADDRESS", "ASSN_WORK_CONTOUR", "RES_BCWP", "RES_MATERIAL_LABEL", "ASSN_ENTSUMPROJID", "ASSN_START_DATE", "AB_WORK", "TASK_EVMETHOD", "WASSN_DELETED_IN_PROJ", "ASSN_STATUS_MANAGER_NAME", "PROJ_OPT_CURRENCY_DIGITS", "TASK_LEVELING_CAN_SPLIT", "AddAfterTaskUID", "TASK_WBS", "WASSN_ACTUALS_PENDING", "TASK_IS_RECURRING_SUMMARY", "TASK_DEADLINE", "TASK_WORK", "TASK_DUR", "TASK_CONTACT", "TASK_SPI", "TASK_UID", "PROJ_OPT_CURRENCY_CODE", "ASSN_RESPONSE_PENDING", "ASSN_ACT_OVT_WORK", "AssignmentProcessStatus", "TASK_REG_WORK", "ASSN_SV", "TASK_IS_EXTERNAL", "TASK_TCPI", "AB_FINISH", "TASK_CV", "TASK_TOTAL_SLACK", "TASK_IS_READONLY_SUBPROJ");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public MyWorkDataSet()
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
	protected MyWorkDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Project"] != null)
			{
				base.Tables.Add(new ProjectDataTable(dataSet.Tables["Project"]));
			}
			if (dataSet.Tables["Assignment"] != null)
			{
				base.Tables.Add(new AssignmentDataTable(dataSet.Tables["Assignment"]));
			}
			if (dataSet.Tables["TaskCustomFields"] != null)
			{
				base.Tables.Add(new TaskCustomFieldsDataTable(dataSet.Tables["TaskCustomFields"]));
			}
			if (dataSet.Tables["AssignmentCustomFields"] != null)
			{
				base.Tables.Add(new AssignmentCustomFieldsDataTable(dataSet.Tables["AssignmentCustomFields"]));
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
		MyWorkDataSet myWorkDataSet = (MyWorkDataSet)base.Clone();
		myWorkDataSet.InitVars();
		myWorkDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return myWorkDataSet;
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
			if (dataSet.Tables["Project"] != null)
			{
				base.Tables.Add(new ProjectDataTable(dataSet.Tables["Project"]));
			}
			if (dataSet.Tables["Assignment"] != null)
			{
				base.Tables.Add(new AssignmentDataTable(dataSet.Tables["Assignment"]));
			}
			if (dataSet.Tables["TaskCustomFields"] != null)
			{
				base.Tables.Add(new TaskCustomFieldsDataTable(dataSet.Tables["TaskCustomFields"]));
			}
			if (dataSet.Tables["AssignmentCustomFields"] != null)
			{
				base.Tables.Add(new AssignmentCustomFieldsDataTable(dataSet.Tables["AssignmentCustomFields"]));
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
		tableProject = (ProjectDataTable)base.Tables["Project"];
		if (initTable && tableProject != null)
		{
			tableProject.InitVars();
		}
		tableAssignment = (AssignmentDataTable)base.Tables["Assignment"];
		if (initTable && tableAssignment != null)
		{
			tableAssignment.InitVars();
		}
		tableTaskCustomFields = (TaskCustomFieldsDataTable)base.Tables["TaskCustomFields"];
		if (initTable && tableTaskCustomFields != null)
		{
			tableTaskCustomFields.InitVars();
		}
		tableAssignmentCustomFields = (AssignmentCustomFieldsDataTable)base.Tables["AssignmentCustomFields"];
		if (initTable && tableAssignmentCustomFields != null)
		{
			tableAssignmentCustomFields.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "MyWorkDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/MyWorkDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableProject = new ProjectDataTable();
		base.Tables.Add(tableProject);
		tableAssignment = new AssignmentDataTable();
		base.Tables.Add(tableAssignment);
		tableTaskCustomFields = new TaskCustomFieldsDataTable();
		base.Tables.Add(tableTaskCustomFields);
		tableAssignmentCustomFields = new AssignmentCustomFieldsDataTable();
		base.Tables.Add(tableAssignmentCustomFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProject()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTaskCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentCustomFields()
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
		MyWorkDataSet myWorkDataSet = new MyWorkDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = myWorkDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = myWorkDataSet.GetSchemaSerializable();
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
