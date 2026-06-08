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
[XmlRoot("WorkflowDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class WorkflowDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WorkflowPhaseRowChangeEventHandler(object sender, WorkflowPhaseRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WorkflowStageRowChangeEventHandler(object sender, WorkflowStageRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WorkflowStageCustomFieldsRowChangeEventHandler(object sender, WorkflowStageCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WorkflowStageStrategicImpactRowChangeEventHandler(object sender, WorkflowStageStrategicImpactRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WorkflowStagePDPsRowChangeEventHandler(object sender, WorkflowStagePDPsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WorkflowInstanceRowChangeEventHandler(object sender, WorkflowInstanceRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WorkflowAssociationRowChangeEventHandler(object sender, WorkflowAssociationRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WorkflowStatusRowChangeEventHandler(object sender, WorkflowStatusRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EnterpriseProjectTypeRowChangeEventHandler(object sender, EnterpriseProjectTypeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EnterpriseProjectTypeDepartmentsRowChangeEventHandler(object sender, EnterpriseProjectTypeDepartmentsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EnterpriseProjectTypePDPsRowChangeEventHandler(object sender, EnterpriseProjectTypePDPsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void UpdateProjectWorkflowsRowChangeEventHandler(object sender, UpdateProjectWorkflowsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WorkflowPhaseDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPHASE_UID;

		private DataColumn columnPHASE_NAME;

		private DataColumn columnPHASE_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PHASE_UIDColumn => columnPHASE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PHASE_NAMEColumn => columnPHASE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PHASE_DESCRIPTIONColumn => columnPHASE_DESCRIPTION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowPhaseRow this[int index] => (WorkflowPhaseRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowPhaseRowChangeEventHandler WorkflowPhaseRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowPhaseRowChangeEventHandler WorkflowPhaseRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowPhaseRowChangeEventHandler WorkflowPhaseRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowPhaseRowChangeEventHandler WorkflowPhaseRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowPhaseDataTable()
		{
			base.TableName = "WorkflowPhase";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowPhaseDataTable(DataTable table)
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
		protected WorkflowPhaseDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWorkflowPhaseRow(WorkflowPhaseRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowPhaseRow AddWorkflowPhaseRow(Guid PHASE_UID, string PHASE_NAME, string PHASE_DESCRIPTION)
		{
			WorkflowPhaseRow workflowPhaseRow = (WorkflowPhaseRow)NewRow();
			object[] itemArray = new object[3] { PHASE_UID, PHASE_NAME, PHASE_DESCRIPTION };
			workflowPhaseRow.ItemArray = itemArray;
			base.Rows.Add(workflowPhaseRow);
			return workflowPhaseRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowPhaseRow FindByPHASE_UID(Guid PHASE_UID)
		{
			return (WorkflowPhaseRow)base.Rows.Find(new object[1] { PHASE_UID });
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
			WorkflowPhaseDataTable workflowPhaseDataTable = (WorkflowPhaseDataTable)base.Clone();
			workflowPhaseDataTable.InitVars();
			return workflowPhaseDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WorkflowPhaseDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPHASE_UID = base.Columns["PHASE_UID"];
			columnPHASE_NAME = base.Columns["PHASE_NAME"];
			columnPHASE_DESCRIPTION = base.Columns["PHASE_DESCRIPTION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPHASE_UID = new DataColumn("PHASE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPHASE_UID);
			columnPHASE_NAME = new DataColumn("PHASE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPHASE_NAME);
			columnPHASE_DESCRIPTION = new DataColumn("PHASE_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPHASE_DESCRIPTION);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnPHASE_UID }, isPrimaryKey: true));
			columnPHASE_UID.AllowDBNull = false;
			columnPHASE_UID.Unique = true;
			columnPHASE_NAME.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowPhaseRow NewWorkflowPhaseRow()
		{
			return (WorkflowPhaseRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WorkflowPhaseRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WorkflowPhaseRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WorkflowPhaseRowChanged != null)
			{
				this.WorkflowPhaseRowChanged(this, new WorkflowPhaseRowChangeEvent((WorkflowPhaseRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WorkflowPhaseRowChanging != null)
			{
				this.WorkflowPhaseRowChanging(this, new WorkflowPhaseRowChangeEvent((WorkflowPhaseRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WorkflowPhaseRowDeleted != null)
			{
				this.WorkflowPhaseRowDeleted(this, new WorkflowPhaseRowChangeEvent((WorkflowPhaseRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WorkflowPhaseRowDeleting != null)
			{
				this.WorkflowPhaseRowDeleting(this, new WorkflowPhaseRowChangeEvent((WorkflowPhaseRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWorkflowPhaseRow(WorkflowPhaseRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WorkflowPhaseDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class WorkflowStageDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSTAGE_UID;

		private DataColumn columnSTAGE_NAME;

		private DataColumn columnPHASE_UID;

		private DataColumn columnPHASE_NAME;

		private DataColumn columnSTAGE_DESCRIPTION;

		private DataColumn columnCHECKIN_REQUIRED;

		private DataColumn columnSTAGE_SUBMIT_DESCRIPTION;

		private DataColumn columnSTATUS_PDP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_UIDColumn => columnSTAGE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_NAMEColumn => columnSTAGE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PHASE_UIDColumn => columnPHASE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PHASE_NAMEColumn => columnPHASE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_DESCRIPTIONColumn => columnSTAGE_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CHECKIN_REQUIREDColumn => columnCHECKIN_REQUIRED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_SUBMIT_DESCRIPTIONColumn => columnSTAGE_SUBMIT_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STATUS_PDP_UIDColumn => columnSTATUS_PDP_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow this[int index] => (WorkflowStageRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageRowChangeEventHandler WorkflowStageRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageRowChangeEventHandler WorkflowStageRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageRowChangeEventHandler WorkflowStageRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageRowChangeEventHandler WorkflowStageRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageDataTable()
		{
			base.TableName = "WorkflowStage";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStageDataTable(DataTable table)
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
		protected WorkflowStageDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWorkflowStageRow(WorkflowStageRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow AddWorkflowStageRow(Guid STAGE_UID, string STAGE_NAME, WorkflowPhaseRow parentWorkflowPhaseRowByFK_WorkflowPhase_WorkflowStage, string PHASE_NAME, string STAGE_DESCRIPTION, bool CHECKIN_REQUIRED, string STAGE_SUBMIT_DESCRIPTION, Guid STATUS_PDP_UID)
		{
			WorkflowStageRow workflowStageRow = (WorkflowStageRow)NewRow();
			object[] array = new object[8] { STAGE_UID, STAGE_NAME, null, PHASE_NAME, STAGE_DESCRIPTION, CHECKIN_REQUIRED, STAGE_SUBMIT_DESCRIPTION, STATUS_PDP_UID };
			if (parentWorkflowPhaseRowByFK_WorkflowPhase_WorkflowStage != null)
			{
				array[2] = parentWorkflowPhaseRowByFK_WorkflowPhase_WorkflowStage[0];
			}
			workflowStageRow.ItemArray = array;
			base.Rows.Add(workflowStageRow);
			return workflowStageRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow FindBySTAGE_UID(Guid STAGE_UID)
		{
			return (WorkflowStageRow)base.Rows.Find(new object[1] { STAGE_UID });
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
			WorkflowStageDataTable workflowStageDataTable = (WorkflowStageDataTable)base.Clone();
			workflowStageDataTable.InitVars();
			return workflowStageDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WorkflowStageDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSTAGE_UID = base.Columns["STAGE_UID"];
			columnSTAGE_NAME = base.Columns["STAGE_NAME"];
			columnPHASE_UID = base.Columns["PHASE_UID"];
			columnPHASE_NAME = base.Columns["PHASE_NAME"];
			columnSTAGE_DESCRIPTION = base.Columns["STAGE_DESCRIPTION"];
			columnCHECKIN_REQUIRED = base.Columns["CHECKIN_REQUIRED"];
			columnSTAGE_SUBMIT_DESCRIPTION = base.Columns["STAGE_SUBMIT_DESCRIPTION"];
			columnSTATUS_PDP_UID = base.Columns["STATUS_PDP_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSTAGE_UID = new DataColumn("STAGE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_UID);
			columnSTAGE_NAME = new DataColumn("STAGE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_NAME);
			columnPHASE_UID = new DataColumn("PHASE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPHASE_UID);
			columnPHASE_NAME = new DataColumn("PHASE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPHASE_NAME);
			columnSTAGE_DESCRIPTION = new DataColumn("STAGE_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_DESCRIPTION);
			columnCHECKIN_REQUIRED = new DataColumn("CHECKIN_REQUIRED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnCHECKIN_REQUIRED);
			columnSTAGE_SUBMIT_DESCRIPTION = new DataColumn("STAGE_SUBMIT_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_SUBMIT_DESCRIPTION);
			columnSTATUS_PDP_UID = new DataColumn("STATUS_PDP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTATUS_PDP_UID);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnSTAGE_UID }, isPrimaryKey: true));
			columnSTAGE_UID.AllowDBNull = false;
			columnSTAGE_UID.Unique = true;
			columnSTAGE_NAME.AllowDBNull = false;
			columnPHASE_UID.AllowDBNull = false;
			columnPHASE_NAME.ReadOnly = true;
			columnCHECKIN_REQUIRED.AllowDBNull = false;
			columnCHECKIN_REQUIRED.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow NewWorkflowStageRow()
		{
			return (WorkflowStageRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WorkflowStageRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WorkflowStageRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WorkflowStageRowChanged != null)
			{
				this.WorkflowStageRowChanged(this, new WorkflowStageRowChangeEvent((WorkflowStageRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WorkflowStageRowChanging != null)
			{
				this.WorkflowStageRowChanging(this, new WorkflowStageRowChangeEvent((WorkflowStageRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WorkflowStageRowDeleted != null)
			{
				this.WorkflowStageRowDeleted(this, new WorkflowStageRowChangeEvent((WorkflowStageRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WorkflowStageRowDeleting != null)
			{
				this.WorkflowStageRowDeleting(this, new WorkflowStageRowChangeEvent((WorkflowStageRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWorkflowStageRow(WorkflowStageRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WorkflowStageDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class WorkflowStageCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSTAGE_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnREQUIRED;

		private DataColumn columnREAD_ONLY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_UIDColumn => columnSTAGE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REQUIREDColumn => columnREQUIRED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn READ_ONLYColumn => columnREAD_ONLY;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageCustomFieldsRow this[int index] => (WorkflowStageCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageCustomFieldsRowChangeEventHandler WorkflowStageCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageCustomFieldsRowChangeEventHandler WorkflowStageCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageCustomFieldsRowChangeEventHandler WorkflowStageCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageCustomFieldsRowChangeEventHandler WorkflowStageCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageCustomFieldsDataTable()
		{
			base.TableName = "WorkflowStageCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStageCustomFieldsDataTable(DataTable table)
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
		protected WorkflowStageCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWorkflowStageCustomFieldsRow(WorkflowStageCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageCustomFieldsRow AddWorkflowStageCustomFieldsRow(WorkflowStageRow parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageCustomFields, Guid MD_PROP_UID, string MD_PROP_NAME, bool REQUIRED, bool READ_ONLY)
		{
			WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow = (WorkflowStageCustomFieldsRow)NewRow();
			object[] array = new object[5] { null, MD_PROP_UID, MD_PROP_NAME, REQUIRED, READ_ONLY };
			if (parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageCustomFields != null)
			{
				array[0] = parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageCustomFields[0];
			}
			workflowStageCustomFieldsRow.ItemArray = array;
			base.Rows.Add(workflowStageCustomFieldsRow);
			return workflowStageCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageCustomFieldsRow FindBySTAGE_UIDMD_PROP_UID(Guid STAGE_UID, Guid MD_PROP_UID)
		{
			return (WorkflowStageCustomFieldsRow)base.Rows.Find(new object[2] { STAGE_UID, MD_PROP_UID });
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
			WorkflowStageCustomFieldsDataTable workflowStageCustomFieldsDataTable = (WorkflowStageCustomFieldsDataTable)base.Clone();
			workflowStageCustomFieldsDataTable.InitVars();
			return workflowStageCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WorkflowStageCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSTAGE_UID = base.Columns["STAGE_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnREQUIRED = base.Columns["REQUIRED"];
			columnREAD_ONLY = base.Columns["READ_ONLY"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSTAGE_UID = new DataColumn("STAGE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnREQUIRED = new DataColumn("REQUIRED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnREQUIRED);
			columnREAD_ONLY = new DataColumn("READ_ONLY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnREAD_ONLY);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnSTAGE_UID, columnMD_PROP_UID }, isPrimaryKey: true));
			columnSTAGE_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnMD_PROP_NAME.AllowDBNull = false;
			columnMD_PROP_NAME.ReadOnly = true;
			columnMD_PROP_NAME.DefaultValue = "";
			columnREQUIRED.AllowDBNull = false;
			columnREQUIRED.DefaultValue = false;
			columnREAD_ONLY.AllowDBNull = false;
			columnREAD_ONLY.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageCustomFieldsRow NewWorkflowStageCustomFieldsRow()
		{
			return (WorkflowStageCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WorkflowStageCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WorkflowStageCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WorkflowStageCustomFieldsRowChanged != null)
			{
				this.WorkflowStageCustomFieldsRowChanged(this, new WorkflowStageCustomFieldsRowChangeEvent((WorkflowStageCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WorkflowStageCustomFieldsRowChanging != null)
			{
				this.WorkflowStageCustomFieldsRowChanging(this, new WorkflowStageCustomFieldsRowChangeEvent((WorkflowStageCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WorkflowStageCustomFieldsRowDeleted != null)
			{
				this.WorkflowStageCustomFieldsRowDeleted(this, new WorkflowStageCustomFieldsRowChangeEvent((WorkflowStageCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WorkflowStageCustomFieldsRowDeleting != null)
			{
				this.WorkflowStageCustomFieldsRowDeleting(this, new WorkflowStageCustomFieldsRowChangeEvent((WorkflowStageCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWorkflowStageCustomFieldsRow(WorkflowStageCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WorkflowStageCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class WorkflowStageStrategicImpactDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSTAGE_UID;

		private DataColumn columnBEHAVIOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_UIDColumn => columnSTAGE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BEHAVIORColumn => columnBEHAVIOR;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageStrategicImpactRow this[int index] => (WorkflowStageStrategicImpactRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageStrategicImpactRowChangeEventHandler WorkflowStageStrategicImpactRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageStrategicImpactRowChangeEventHandler WorkflowStageStrategicImpactRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageStrategicImpactRowChangeEventHandler WorkflowStageStrategicImpactRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStageStrategicImpactRowChangeEventHandler WorkflowStageStrategicImpactRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageStrategicImpactDataTable()
		{
			base.TableName = "WorkflowStageStrategicImpact";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStageStrategicImpactDataTable(DataTable table)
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
		protected WorkflowStageStrategicImpactDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWorkflowStageStrategicImpactRow(WorkflowStageStrategicImpactRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageStrategicImpactRow AddWorkflowStageStrategicImpactRow(WorkflowStageRow parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageStrategicImpact, byte BEHAVIOR)
		{
			WorkflowStageStrategicImpactRow workflowStageStrategicImpactRow = (WorkflowStageStrategicImpactRow)NewRow();
			object[] array = new object[2] { null, BEHAVIOR };
			if (parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageStrategicImpact != null)
			{
				array[0] = parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageStrategicImpact[0];
			}
			workflowStageStrategicImpactRow.ItemArray = array;
			base.Rows.Add(workflowStageStrategicImpactRow);
			return workflowStageStrategicImpactRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageStrategicImpactRow FindBySTAGE_UID(Guid STAGE_UID)
		{
			return (WorkflowStageStrategicImpactRow)base.Rows.Find(new object[1] { STAGE_UID });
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
			WorkflowStageStrategicImpactDataTable workflowStageStrategicImpactDataTable = (WorkflowStageStrategicImpactDataTable)base.Clone();
			workflowStageStrategicImpactDataTable.InitVars();
			return workflowStageStrategicImpactDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WorkflowStageStrategicImpactDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSTAGE_UID = base.Columns["STAGE_UID"];
			columnBEHAVIOR = base.Columns["BEHAVIOR"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSTAGE_UID = new DataColumn("STAGE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_UID);
			columnBEHAVIOR = new DataColumn("BEHAVIOR", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnBEHAVIOR);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnSTAGE_UID }, isPrimaryKey: true));
			columnSTAGE_UID.AllowDBNull = false;
			columnSTAGE_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageStrategicImpactRow NewWorkflowStageStrategicImpactRow()
		{
			return (WorkflowStageStrategicImpactRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WorkflowStageStrategicImpactRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WorkflowStageStrategicImpactRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WorkflowStageStrategicImpactRowChanged != null)
			{
				this.WorkflowStageStrategicImpactRowChanged(this, new WorkflowStageStrategicImpactRowChangeEvent((WorkflowStageStrategicImpactRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WorkflowStageStrategicImpactRowChanging != null)
			{
				this.WorkflowStageStrategicImpactRowChanging(this, new WorkflowStageStrategicImpactRowChangeEvent((WorkflowStageStrategicImpactRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WorkflowStageStrategicImpactRowDeleted != null)
			{
				this.WorkflowStageStrategicImpactRowDeleted(this, new WorkflowStageStrategicImpactRowChangeEvent((WorkflowStageStrategicImpactRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WorkflowStageStrategicImpactRowDeleting != null)
			{
				this.WorkflowStageStrategicImpactRowDeleting(this, new WorkflowStageStrategicImpactRowChangeEvent((WorkflowStageStrategicImpactRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWorkflowStageStrategicImpactRow(WorkflowStageStrategicImpactRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WorkflowStageStrategicImpactDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class WorkflowStagePDPsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSTAGE_UID;

		private DataColumn columnPDP_UID;

		private DataColumn columnPDP_ID;

		private DataColumn columnPDP_NAME;

		private DataColumn columnPDP_POSITION;

		private DataColumn columnPDP_STAGE_DESCRIPTION;

		private DataColumn columnPDP_REQUIRES_ATTENTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_UIDColumn => columnSTAGE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_UIDColumn => columnPDP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_IDColumn => columnPDP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_NAMEColumn => columnPDP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_POSITIONColumn => columnPDP_POSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_STAGE_DESCRIPTIONColumn => columnPDP_STAGE_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_REQUIRES_ATTENTIONColumn => columnPDP_REQUIRES_ATTENTION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStagePDPsRow this[int index] => (WorkflowStagePDPsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStagePDPsRowChangeEventHandler WorkflowStagePDPsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStagePDPsRowChangeEventHandler WorkflowStagePDPsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStagePDPsRowChangeEventHandler WorkflowStagePDPsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStagePDPsRowChangeEventHandler WorkflowStagePDPsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStagePDPsDataTable()
		{
			base.TableName = "WorkflowStagePDPs";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStagePDPsDataTable(DataTable table)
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
		protected WorkflowStagePDPsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWorkflowStagePDPsRow(WorkflowStagePDPsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStagePDPsRow AddWorkflowStagePDPsRow(WorkflowStageRow parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageEDPs, Guid PDP_UID, int PDP_ID, string PDP_NAME, int PDP_POSITION, string PDP_STAGE_DESCRIPTION, bool PDP_REQUIRES_ATTENTION)
		{
			WorkflowStagePDPsRow workflowStagePDPsRow = (WorkflowStagePDPsRow)NewRow();
			object[] array = new object[7] { null, PDP_UID, PDP_ID, PDP_NAME, PDP_POSITION, PDP_STAGE_DESCRIPTION, PDP_REQUIRES_ATTENTION };
			if (parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageEDPs != null)
			{
				array[0] = parentWorkflowStageRowByFK_WorkflowStage_WorkflowStageEDPs[0];
			}
			workflowStagePDPsRow.ItemArray = array;
			base.Rows.Add(workflowStagePDPsRow);
			return workflowStagePDPsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStagePDPsRow FindBySTAGE_UIDPDP_UID(Guid STAGE_UID, Guid PDP_UID)
		{
			return (WorkflowStagePDPsRow)base.Rows.Find(new object[2] { STAGE_UID, PDP_UID });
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
			WorkflowStagePDPsDataTable workflowStagePDPsDataTable = (WorkflowStagePDPsDataTable)base.Clone();
			workflowStagePDPsDataTable.InitVars();
			return workflowStagePDPsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WorkflowStagePDPsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSTAGE_UID = base.Columns["STAGE_UID"];
			columnPDP_UID = base.Columns["PDP_UID"];
			columnPDP_ID = base.Columns["PDP_ID"];
			columnPDP_NAME = base.Columns["PDP_NAME"];
			columnPDP_POSITION = base.Columns["PDP_POSITION"];
			columnPDP_STAGE_DESCRIPTION = base.Columns["PDP_STAGE_DESCRIPTION"];
			columnPDP_REQUIRES_ATTENTION = base.Columns["PDP_REQUIRES_ATTENTION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSTAGE_UID = new DataColumn("STAGE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_UID);
			columnPDP_UID = new DataColumn("PDP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPDP_UID);
			columnPDP_ID = new DataColumn("PDP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPDP_ID);
			columnPDP_NAME = new DataColumn("PDP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPDP_NAME);
			columnPDP_POSITION = new DataColumn("PDP_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPDP_POSITION);
			columnPDP_STAGE_DESCRIPTION = new DataColumn("PDP_STAGE_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPDP_STAGE_DESCRIPTION);
			columnPDP_REQUIRES_ATTENTION = new DataColumn("PDP_REQUIRES_ATTENTION", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPDP_REQUIRES_ATTENTION);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnSTAGE_UID, columnPDP_UID }, isPrimaryKey: true));
			columnSTAGE_UID.AllowDBNull = false;
			columnPDP_UID.AllowDBNull = false;
			columnPDP_UID.Caption = "MD_PROP_UID";
			columnPDP_ID.DefaultValue = 0;
			columnPDP_NAME.AllowDBNull = false;
			columnPDP_REQUIRES_ATTENTION.AllowDBNull = false;
			columnPDP_REQUIRES_ATTENTION.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStagePDPsRow NewWorkflowStagePDPsRow()
		{
			return (WorkflowStagePDPsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WorkflowStagePDPsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WorkflowStagePDPsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WorkflowStagePDPsRowChanged != null)
			{
				this.WorkflowStagePDPsRowChanged(this, new WorkflowStagePDPsRowChangeEvent((WorkflowStagePDPsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WorkflowStagePDPsRowChanging != null)
			{
				this.WorkflowStagePDPsRowChanging(this, new WorkflowStagePDPsRowChangeEvent((WorkflowStagePDPsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WorkflowStagePDPsRowDeleted != null)
			{
				this.WorkflowStagePDPsRowDeleted(this, new WorkflowStagePDPsRowChangeEvent((WorkflowStagePDPsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WorkflowStagePDPsRowDeleting != null)
			{
				this.WorkflowStagePDPsRowDeleting(this, new WorkflowStagePDPsRowChangeEvent((WorkflowStagePDPsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWorkflowStagePDPsRow(WorkflowStagePDPsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WorkflowStagePDPsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class WorkflowInstanceDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWORKFLOW_INSTANCE_UID;

		private DataColumn columnWORKFLOW_ENGINE_VERSION;

		private DataColumn columnPROJ_UID;

		private DataColumn columnENTERPRISE_PROJECT_TYPE_UID;

		private DataColumn columnENTERPRISE_PROJECT_TYPE_NAME;

		private DataColumn columnWORKFLOW_OWNER;

		private DataColumn columnWORKFLOW_ERROR;

		private DataColumn columnWORKFLOW_ERROR_RESPONSE_CODE;

		private DataColumn columnWORKFLOW_CREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_INSTANCE_UIDColumn => columnWORKFLOW_INSTANCE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ENGINE_VERSIONColumn => columnWORKFLOW_ENGINE_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_UIDColumn => columnENTERPRISE_PROJECT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_NAMEColumn => columnENTERPRISE_PROJECT_TYPE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_OWNERColumn => columnWORKFLOW_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ERRORColumn => columnWORKFLOW_ERROR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ERROR_RESPONSE_CODE => columnWORKFLOW_ERROR_RESPONSE_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_CREATED_DATEColumn => columnWORKFLOW_CREATED_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowInstanceRow this[int index] => (WorkflowInstanceRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowInstanceRowChangeEventHandler WorkflowInstanceRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowInstanceRowChangeEventHandler WorkflowInstanceRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowInstanceRowChangeEventHandler WorkflowInstanceRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowInstanceRowChangeEventHandler WorkflowInstanceRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowInstanceDataTable()
		{
			base.TableName = "WorkflowInstance";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowInstanceDataTable(DataTable table)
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
		protected WorkflowInstanceDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWorkflowInstanceRow(WorkflowInstanceRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowInstanceRow AddWorkflowInstanceRow(Guid WORKFLOW_INSTANCE_UID, int WORKFLOW_ENGINE_VERSION, Guid PROJ_UID, Guid ENTERPRISE_PROJECT_TYPE_UID, string ENTERPRISE_PROJECT_TYPE_NAME, Guid WORKFLOW_OWNER, string WORKFLOW_ERROR, int WORKFLOW_ERROR_RESPONSE_CODE, DateTime WORKFLOW_CREATED_DATE)
		{
			WorkflowInstanceRow workflowInstanceRow = (WorkflowInstanceRow)NewRow();
			object[] itemArray = new object[9] { WORKFLOW_INSTANCE_UID, WORKFLOW_ENGINE_VERSION, PROJ_UID, ENTERPRISE_PROJECT_TYPE_UID, ENTERPRISE_PROJECT_TYPE_NAME, WORKFLOW_OWNER, WORKFLOW_ERROR, WORKFLOW_ERROR_RESPONSE_CODE, WORKFLOW_CREATED_DATE };
			workflowInstanceRow.ItemArray = itemArray;
			base.Rows.Add(workflowInstanceRow);
			return workflowInstanceRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowInstanceRow FindByPROJ_UID(Guid PROJ_UID)
		{
			return (WorkflowInstanceRow)base.Rows.Find(new object[1] { PROJ_UID });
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
			WorkflowInstanceDataTable workflowInstanceDataTable = (WorkflowInstanceDataTable)base.Clone();
			workflowInstanceDataTable.InitVars();
			return workflowInstanceDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WorkflowInstanceDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWORKFLOW_INSTANCE_UID = base.Columns["WORKFLOW_INSTANCE_UID"];
			columnWORKFLOW_ENGINE_VERSION = base.Columns["WORKFLOW_ENGINE_VERSION"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnENTERPRISE_PROJECT_TYPE_UID = base.Columns["ENTERPRISE_PROJECT_TYPE_UID"];
			columnENTERPRISE_PROJECT_TYPE_NAME = base.Columns["ENTERPRISE_PROJECT_TYPE_NAME"];
			columnWORKFLOW_OWNER = base.Columns["WORKFLOW_OWNER"];
			columnWORKFLOW_ERROR = base.Columns["WORKFLOW_ERROR"];
			columnWORKFLOW_ERROR_RESPONSE_CODE = base.Columns["WORKFLOW_ERROR_RESPONSE_CODE"];
			columnWORKFLOW_CREATED_DATE = base.Columns["WORKFLOW_CREATED_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWORKFLOW_INSTANCE_UID = new DataColumn("WORKFLOW_INSTANCE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_INSTANCE_UID);
			columnWORKFLOW_ENGINE_VERSION = new DataColumn("WORKFLOW_ENGINE_VERSION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ENGINE_VERSION);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnENTERPRISE_PROJECT_TYPE_UID = new DataColumn("ENTERPRISE_PROJECT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_UID);
			columnENTERPRISE_PROJECT_TYPE_NAME = new DataColumn("ENTERPRISE_PROJECT_TYPE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_NAME);
			columnWORKFLOW_OWNER = new DataColumn("WORKFLOW_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_OWNER);
			columnWORKFLOW_ERROR = new DataColumn("WORKFLOW_ERROR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ERROR);
			columnWORKFLOW_ERROR_RESPONSE_CODE = new DataColumn("WORKFLOW_ERROR_RESPONSE_CODE", typeof(int), null, MappingType.Element);
			columnWORKFLOW_ERROR_RESPONSE_CODE.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "WORKFLOW_ERROR_RESPONSE_CODE");
			columnWORKFLOW_ERROR_RESPONSE_CODE.ExtendedProperties.Add("Generator_UserColumnName", "WORKFLOW_ERROR_RESPONSE_CODE");
			base.Columns.Add(columnWORKFLOW_ERROR_RESPONSE_CODE);
			columnWORKFLOW_CREATED_DATE = new DataColumn("WORKFLOW_CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_CREATED_DATE);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnPROJ_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.Unique = true;
			columnENTERPRISE_PROJECT_TYPE_UID.AllowDBNull = false;
			columnENTERPRISE_PROJECT_TYPE_NAME.AllowDBNull = false;
			columnENTERPRISE_PROJECT_TYPE_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowInstanceRow NewWorkflowInstanceRow()
		{
			return (WorkflowInstanceRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WorkflowInstanceRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WorkflowInstanceRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WorkflowInstanceRowChanged != null)
			{
				this.WorkflowInstanceRowChanged(this, new WorkflowInstanceRowChangeEvent((WorkflowInstanceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WorkflowInstanceRowChanging != null)
			{
				this.WorkflowInstanceRowChanging(this, new WorkflowInstanceRowChangeEvent((WorkflowInstanceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WorkflowInstanceRowDeleted != null)
			{
				this.WorkflowInstanceRowDeleted(this, new WorkflowInstanceRowChangeEvent((WorkflowInstanceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WorkflowInstanceRowDeleting != null)
			{
				this.WorkflowInstanceRowDeleting(this, new WorkflowInstanceRowChangeEvent((WorkflowInstanceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWorkflowInstanceRow(WorkflowInstanceRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WorkflowInstanceDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class WorkflowAssociationDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWORKFLOW_ASSOCIATION_UID;

		private DataColumn columnWORKFLOW_ASSOCIATION_NAME;

		private DataColumn columnWORKFLOW_ASSOCIATION_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ASSOCIATION_UIDColumn => columnWORKFLOW_ASSOCIATION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ASSOCIATION_NAMEColumn => columnWORKFLOW_ASSOCIATION_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ASSOCIATION_DESCRIPTIONColumn => columnWORKFLOW_ASSOCIATION_DESCRIPTION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowAssociationRow this[int index] => (WorkflowAssociationRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowAssociationRowChangeEventHandler WorkflowAssociationRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowAssociationRowChangeEventHandler WorkflowAssociationRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowAssociationRowChangeEventHandler WorkflowAssociationRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowAssociationRowChangeEventHandler WorkflowAssociationRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowAssociationDataTable()
		{
			base.TableName = "WorkflowAssociation";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowAssociationDataTable(DataTable table)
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
		protected WorkflowAssociationDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWorkflowAssociationRow(WorkflowAssociationRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowAssociationRow AddWorkflowAssociationRow(Guid WORKFLOW_ASSOCIATION_UID, string WORKFLOW_ASSOCIATION_NAME, string WORKFLOW_ASSOCIATION_DESCRIPTION)
		{
			WorkflowAssociationRow workflowAssociationRow = (WorkflowAssociationRow)NewRow();
			object[] itemArray = new object[3] { WORKFLOW_ASSOCIATION_UID, WORKFLOW_ASSOCIATION_NAME, WORKFLOW_ASSOCIATION_DESCRIPTION };
			workflowAssociationRow.ItemArray = itemArray;
			base.Rows.Add(workflowAssociationRow);
			return workflowAssociationRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowAssociationRow FindByWORKFLOW_ASSOCIATION_UID(Guid WORKFLOW_ASSOCIATION_UID)
		{
			return (WorkflowAssociationRow)base.Rows.Find(new object[1] { WORKFLOW_ASSOCIATION_UID });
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
			WorkflowAssociationDataTable workflowAssociationDataTable = (WorkflowAssociationDataTable)base.Clone();
			workflowAssociationDataTable.InitVars();
			return workflowAssociationDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WorkflowAssociationDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWORKFLOW_ASSOCIATION_UID = base.Columns["WORKFLOW_ASSOCIATION_UID"];
			columnWORKFLOW_ASSOCIATION_NAME = base.Columns["WORKFLOW_ASSOCIATION_NAME"];
			columnWORKFLOW_ASSOCIATION_DESCRIPTION = base.Columns["WORKFLOW_ASSOCIATION_DESCRIPTION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWORKFLOW_ASSOCIATION_UID = new DataColumn("WORKFLOW_ASSOCIATION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ASSOCIATION_UID);
			columnWORKFLOW_ASSOCIATION_NAME = new DataColumn("WORKFLOW_ASSOCIATION_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ASSOCIATION_NAME);
			columnWORKFLOW_ASSOCIATION_DESCRIPTION = new DataColumn("WORKFLOW_ASSOCIATION_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ASSOCIATION_DESCRIPTION);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnWORKFLOW_ASSOCIATION_UID }, isPrimaryKey: true));
			columnWORKFLOW_ASSOCIATION_UID.AllowDBNull = false;
			columnWORKFLOW_ASSOCIATION_UID.Unique = true;
			columnWORKFLOW_ASSOCIATION_NAME.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowAssociationRow NewWorkflowAssociationRow()
		{
			return (WorkflowAssociationRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WorkflowAssociationRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WorkflowAssociationRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WorkflowAssociationRowChanged != null)
			{
				this.WorkflowAssociationRowChanged(this, new WorkflowAssociationRowChangeEvent((WorkflowAssociationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WorkflowAssociationRowChanging != null)
			{
				this.WorkflowAssociationRowChanging(this, new WorkflowAssociationRowChangeEvent((WorkflowAssociationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WorkflowAssociationRowDeleted != null)
			{
				this.WorkflowAssociationRowDeleted(this, new WorkflowAssociationRowChangeEvent((WorkflowAssociationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WorkflowAssociationRowDeleting != null)
			{
				this.WorkflowAssociationRowDeleting(this, new WorkflowAssociationRowChangeEvent((WorkflowAssociationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWorkflowAssociationRow(WorkflowAssociationRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WorkflowAssociationDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class WorkflowStatusDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWORKFLOW_INSTANCE_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnSTAGE_UID;

		private DataColumn columnSTAGE_NAME;

		private DataColumn columnPHASE_UID;

		private DataColumn columnPHASE_NAME;

		private DataColumn columnSTAGE_STATUS;

		private DataColumn columnSTAGE_INFO;

		private DataColumn columnSTAGE_ORDER;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnSTAGE_ENTRY_DATE;

		private DataColumn columnSTAGE_COMPLETION_DATE;

		private DataColumn columnWORKFLOW_MOD_DATE;

		private DataColumn columnSUBMITTED_DATE;

		private DataColumn columnNEXT_STAGE1;

		private DataColumn columnNEXT_STAGE2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_INSTANCE_UIDColumn => columnWORKFLOW_INSTANCE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_UIDColumn => columnSTAGE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_NAMEColumn => columnSTAGE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PHASE_UIDColumn => columnPHASE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PHASE_NAMEColumn => columnPHASE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_STATUSColumn => columnSTAGE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_INFOColumn => columnSTAGE_INFO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_ORDERColumn => columnSTAGE_ORDER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_ENTRY_DATEColumn => columnSTAGE_ENTRY_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_COMPLETION_DATEColumn => columnSTAGE_COMPLETION_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_MOD_DATE => columnWORKFLOW_MOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SUBMITTED_DATE => columnSUBMITTED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NEXT_STAGE1Column => columnNEXT_STAGE1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NEXT_STAGE2Column => columnNEXT_STAGE2;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStatusRow this[int index] => (WorkflowStatusRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStatusRowChangeEventHandler WorkflowStatusRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStatusRowChangeEventHandler WorkflowStatusRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStatusRowChangeEventHandler WorkflowStatusRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WorkflowStatusRowChangeEventHandler WorkflowStatusRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStatusDataTable()
		{
			base.TableName = "WorkflowStatus";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStatusDataTable(DataTable table)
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
		protected WorkflowStatusDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWorkflowStatusRow(WorkflowStatusRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStatusRow AddWorkflowStatusRow(Guid WORKFLOW_INSTANCE_UID, Guid PROJ_UID, Guid STAGE_UID, string STAGE_NAME, Guid PHASE_UID, string PHASE_NAME, int STAGE_STATUS, string STAGE_INFO, int STAGE_ORDER, DateTime CREATED_DATE, DateTime MOD_DATE, DateTime STAGE_ENTRY_DATE, DateTime STAGE_COMPLETION_DATE, DateTime WORKFLOW_MOD_DATE, DateTime SUBMITTED_DATE, Guid NEXT_STAGE1, Guid NEXT_STAGE2)
		{
			WorkflowStatusRow workflowStatusRow = (WorkflowStatusRow)NewRow();
			object[] itemArray = new object[17]
			{
				WORKFLOW_INSTANCE_UID, PROJ_UID, STAGE_UID, STAGE_NAME, PHASE_UID, PHASE_NAME, STAGE_STATUS, STAGE_INFO, STAGE_ORDER, CREATED_DATE,
				MOD_DATE, STAGE_ENTRY_DATE, STAGE_COMPLETION_DATE, WORKFLOW_MOD_DATE, SUBMITTED_DATE, NEXT_STAGE1, NEXT_STAGE2
			};
			workflowStatusRow.ItemArray = itemArray;
			base.Rows.Add(workflowStatusRow);
			return workflowStatusRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStatusRow FindByWORKFLOW_INSTANCE_UIDPROJ_UIDSTAGE_UID(Guid WORKFLOW_INSTANCE_UID, Guid PROJ_UID, Guid STAGE_UID)
		{
			return (WorkflowStatusRow)base.Rows.Find(new object[3] { WORKFLOW_INSTANCE_UID, PROJ_UID, STAGE_UID });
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
			WorkflowStatusDataTable workflowStatusDataTable = (WorkflowStatusDataTable)base.Clone();
			workflowStatusDataTable.InitVars();
			return workflowStatusDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WorkflowStatusDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWORKFLOW_INSTANCE_UID = base.Columns["WORKFLOW_INSTANCE_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnSTAGE_UID = base.Columns["STAGE_UID"];
			columnSTAGE_NAME = base.Columns["STAGE_NAME"];
			columnPHASE_UID = base.Columns["PHASE_UID"];
			columnPHASE_NAME = base.Columns["PHASE_NAME"];
			columnSTAGE_STATUS = base.Columns["STAGE_STATUS"];
			columnSTAGE_INFO = base.Columns["STAGE_INFO"];
			columnSTAGE_ORDER = base.Columns["STAGE_ORDER"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnSTAGE_ENTRY_DATE = base.Columns["STAGE_ENTRY_DATE"];
			columnSTAGE_COMPLETION_DATE = base.Columns["STAGE_COMPLETION_DATE"];
			columnWORKFLOW_MOD_DATE = base.Columns["WORKFLOW_MOD_DATE"];
			columnSUBMITTED_DATE = base.Columns["SUBMITTED_DATE"];
			columnNEXT_STAGE1 = base.Columns["NEXT_STAGE1"];
			columnNEXT_STAGE2 = base.Columns["NEXT_STAGE2"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWORKFLOW_INSTANCE_UID = new DataColumn("WORKFLOW_INSTANCE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_INSTANCE_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnSTAGE_UID = new DataColumn("STAGE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_UID);
			columnSTAGE_NAME = new DataColumn("STAGE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_NAME);
			columnPHASE_UID = new DataColumn("PHASE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPHASE_UID);
			columnPHASE_NAME = new DataColumn("PHASE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPHASE_NAME);
			columnSTAGE_STATUS = new DataColumn("STAGE_STATUS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_STATUS);
			columnSTAGE_INFO = new DataColumn("STAGE_INFO", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_INFO);
			columnSTAGE_ORDER = new DataColumn("STAGE_ORDER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_ORDER);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnSTAGE_ENTRY_DATE = new DataColumn("STAGE_ENTRY_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_ENTRY_DATE);
			columnSTAGE_COMPLETION_DATE = new DataColumn("STAGE_COMPLETION_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_COMPLETION_DATE);
			columnWORKFLOW_MOD_DATE = new DataColumn("WORKFLOW_MOD_DATE", typeof(DateTime), null, MappingType.Element);
			columnWORKFLOW_MOD_DATE.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "WORKFLOW_MOD_DATE");
			columnWORKFLOW_MOD_DATE.ExtendedProperties.Add("Generator_UserColumnName", "WORKFLOW_MOD_DATE");
			base.Columns.Add(columnWORKFLOW_MOD_DATE);
			columnSUBMITTED_DATE = new DataColumn("SUBMITTED_DATE", typeof(DateTime), null, MappingType.Element);
			columnSUBMITTED_DATE.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "SUBMITTED_DATE");
			columnSUBMITTED_DATE.ExtendedProperties.Add("Generator_UserColumnName", "SUBMITTED_DATE");
			base.Columns.Add(columnSUBMITTED_DATE);
			columnNEXT_STAGE1 = new DataColumn("NEXT_STAGE1", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnNEXT_STAGE1);
			columnNEXT_STAGE2 = new DataColumn("NEXT_STAGE2", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnNEXT_STAGE2);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[3] { columnWORKFLOW_INSTANCE_UID, columnPROJ_UID, columnSTAGE_UID }, isPrimaryKey: true));
			columnWORKFLOW_INSTANCE_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnSTAGE_UID.AllowDBNull = false;
			columnSTAGE_NAME.ReadOnly = true;
			columnPHASE_UID.ReadOnly = true;
			columnPHASE_NAME.ReadOnly = true;
			columnSTAGE_STATUS.AllowDBNull = false;
			columnSTAGE_ORDER.Caption = "STATUS_ORDER";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStatusRow NewWorkflowStatusRow()
		{
			return (WorkflowStatusRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WorkflowStatusRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WorkflowStatusRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WorkflowStatusRowChanged != null)
			{
				this.WorkflowStatusRowChanged(this, new WorkflowStatusRowChangeEvent((WorkflowStatusRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WorkflowStatusRowChanging != null)
			{
				this.WorkflowStatusRowChanging(this, new WorkflowStatusRowChangeEvent((WorkflowStatusRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WorkflowStatusRowDeleted != null)
			{
				this.WorkflowStatusRowDeleted(this, new WorkflowStatusRowChangeEvent((WorkflowStatusRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WorkflowStatusRowDeleting != null)
			{
				this.WorkflowStatusRowDeleting(this, new WorkflowStatusRowChangeEvent((WorkflowStatusRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWorkflowStatusRow(WorkflowStatusRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WorkflowStatusDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class EnterpriseProjectTypeDataTable : DataTable, IEnumerable
	{
		private DataColumn columnENTERPRISE_PROJECT_TYPE_UID;

		private DataColumn columnENTERPRISE_PROJECT_TYPE_NAME;

		private DataColumn columnENTERPRISE_PROJECT_TYPE_DESCRIPTION;

		private DataColumn columnWORKFLOW_ASSOCIATION_UID;

		private DataColumn columnWORKFLOW_ASSOCIATION_NAME;

		private DataColumn columnIS_DEFAULT_PROJECT_TYPE;

		private DataColumn columnENTERPRISE_PROJECT_PLAN_TEMPLATE_UID;

		private DataColumn columnENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME;

		private DataColumn columnENTERPRISE_PROJECT_TYPE_ORDER;

		private DataColumn columnENTERPRISE_PROJECT_TYPE_IMAGE_URL;

		private DataColumn columnIS_MANAGED_PROJECT;

		private DataColumn columnPROJ_IDENTIFIER_PREFIX;

		private DataColumn columnPROJ_IDENTIFIER_SEED;

		private DataColumn columnPROJ_IDENTIFIER_POSTFIX;

		private DataColumn columnPROJ_IDENTIFIER_MINDIGIT;

		private DataColumn columnAUTO_CREATE_SUBWEBS;

		private DataColumn columnWSTS_SERVER_UID;

		private DataColumn columnWSS_SERVER_URL;

		private DataColumn columnWSS_DEFAULT_LANGUAGE;

		private DataColumn columnSYNC_USERS_TO_PROJECT_SITE;

		private DataColumn columnSYNC_TASKS_TO_TASKLIST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_UIDColumn => columnENTERPRISE_PROJECT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_NAMEColumn => columnENTERPRISE_PROJECT_TYPE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_DESCRIPTIONColumn => columnENTERPRISE_PROJECT_TYPE_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ASSOCIATION_UIDColumn => columnWORKFLOW_ASSOCIATION_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WORKFLOW_ASSOCIATION_NAMEColumn => columnWORKFLOW_ASSOCIATION_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IS_DEFAULT_PROJECT_TYPEColumn => columnIS_DEFAULT_PROJECT_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDColumn => columnENTERPRISE_PROJECT_PLAN_TEMPLATE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAMEColumn => columnENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_ORDERColumn => columnENTERPRISE_PROJECT_TYPE_ORDER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_IMAGE_URLColumn => columnENTERPRISE_PROJECT_TYPE_IMAGE_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IS_MANAGED_PROJECTColumn => columnIS_MANAGED_PROJECT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_IDENTIFIER_PREFIXColumn => columnPROJ_IDENTIFIER_PREFIX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_IDENTIFIER_SEEDColumn => columnPROJ_IDENTIFIER_SEED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_IDENTIFIER_POSTFIXColumn => columnPROJ_IDENTIFIER_POSTFIX;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_IDENTIFIER_MINDIGITColumn => columnPROJ_IDENTIFIER_MINDIGIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AUTO_CREATE_SUBWEBSColumn => columnAUTO_CREATE_SUBWEBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSTS_SERVER_UIDColumn => columnWSTS_SERVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_SERVER_URLColumn => columnWSS_SERVER_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WSS_DEFAULT_LANGUAGEColumn => columnWSS_DEFAULT_LANGUAGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SYNC_USERS_TO_PROJECT_SITEColumn => columnSYNC_USERS_TO_PROJECT_SITE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SYNC_TASKS_TO_TASKLISTColumn => columnSYNC_TASKS_TO_TASKLIST;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow this[int index] => (EnterpriseProjectTypeRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeRowChangeEventHandler EnterpriseProjectTypeRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeRowChangeEventHandler EnterpriseProjectTypeRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeRowChangeEventHandler EnterpriseProjectTypeRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeRowChangeEventHandler EnterpriseProjectTypeRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDataTable()
		{
			base.TableName = "EnterpriseProjectType";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseProjectTypeDataTable(DataTable table)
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
		protected EnterpriseProjectTypeDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEnterpriseProjectTypeRow(EnterpriseProjectTypeRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow AddEnterpriseProjectTypeRow(Guid ENTERPRISE_PROJECT_TYPE_UID, string ENTERPRISE_PROJECT_TYPE_NAME, string ENTERPRISE_PROJECT_TYPE_DESCRIPTION, Guid WORKFLOW_ASSOCIATION_UID, string WORKFLOW_ASSOCIATION_NAME, bool IS_DEFAULT_PROJECT_TYPE, Guid ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID, string ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME, int ENTERPRISE_PROJECT_TYPE_ORDER, string ENTERPRISE_PROJECT_TYPE_IMAGE_URL, bool IS_MANAGED_PROJECT, string PROJ_IDENTIFIER_PREFIX, int PROJ_IDENTIFIER_SEED, string PROJ_IDENTIFIER_POSTFIX, int PROJ_IDENTIFIER_MINDIGIT, byte AUTO_CREATE_SUBWEBS, Guid WSTS_SERVER_UID, string WSS_SERVER_URL, int WSS_DEFAULT_LANGUAGE, bool SYNC_USERS_TO_PROJECT_SITE, bool SYNC_TASKS_TO_TASKLIST)
		{
			EnterpriseProjectTypeRow enterpriseProjectTypeRow = (EnterpriseProjectTypeRow)NewRow();
			object[] itemArray = new object[21]
			{
				ENTERPRISE_PROJECT_TYPE_UID, ENTERPRISE_PROJECT_TYPE_NAME, ENTERPRISE_PROJECT_TYPE_DESCRIPTION, WORKFLOW_ASSOCIATION_UID, WORKFLOW_ASSOCIATION_NAME, IS_DEFAULT_PROJECT_TYPE, ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID, ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME, ENTERPRISE_PROJECT_TYPE_ORDER, ENTERPRISE_PROJECT_TYPE_IMAGE_URL,
				IS_MANAGED_PROJECT, PROJ_IDENTIFIER_PREFIX, PROJ_IDENTIFIER_SEED, PROJ_IDENTIFIER_POSTFIX, PROJ_IDENTIFIER_MINDIGIT, AUTO_CREATE_SUBWEBS, WSTS_SERVER_UID, WSS_SERVER_URL, WSS_DEFAULT_LANGUAGE, SYNC_USERS_TO_PROJECT_SITE,
				SYNC_TASKS_TO_TASKLIST
			};
			enterpriseProjectTypeRow.ItemArray = itemArray;
			base.Rows.Add(enterpriseProjectTypeRow);
			return enterpriseProjectTypeRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow FindByENTERPRISE_PROJECT_TYPE_UID(Guid ENTERPRISE_PROJECT_TYPE_UID)
		{
			return (EnterpriseProjectTypeRow)base.Rows.Find(new object[1] { ENTERPRISE_PROJECT_TYPE_UID });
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
			EnterpriseProjectTypeDataTable enterpriseProjectTypeDataTable = (EnterpriseProjectTypeDataTable)base.Clone();
			enterpriseProjectTypeDataTable.InitVars();
			return enterpriseProjectTypeDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EnterpriseProjectTypeDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnENTERPRISE_PROJECT_TYPE_UID = base.Columns["ENTERPRISE_PROJECT_TYPE_UID"];
			columnENTERPRISE_PROJECT_TYPE_NAME = base.Columns["ENTERPRISE_PROJECT_TYPE_NAME"];
			columnENTERPRISE_PROJECT_TYPE_DESCRIPTION = base.Columns["ENTERPRISE_PROJECT_TYPE_DESCRIPTION"];
			columnWORKFLOW_ASSOCIATION_UID = base.Columns["WORKFLOW_ASSOCIATION_UID"];
			columnWORKFLOW_ASSOCIATION_NAME = base.Columns["WORKFLOW_ASSOCIATION_NAME"];
			columnIS_DEFAULT_PROJECT_TYPE = base.Columns["IS_DEFAULT_PROJECT_TYPE"];
			columnENTERPRISE_PROJECT_PLAN_TEMPLATE_UID = base.Columns["ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID"];
			columnENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME = base.Columns["ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME"];
			columnENTERPRISE_PROJECT_TYPE_ORDER = base.Columns["ENTERPRISE_PROJECT_TYPE_ORDER"];
			columnENTERPRISE_PROJECT_TYPE_IMAGE_URL = base.Columns["ENTERPRISE_PROJECT_TYPE_IMAGE_URL"];
			columnIS_MANAGED_PROJECT = base.Columns["IS_MANAGED_PROJECT"];
			columnPROJ_IDENTIFIER_PREFIX = base.Columns["PROJ_IDENTIFIER_PREFIX"];
			columnPROJ_IDENTIFIER_SEED = base.Columns["PROJ_IDENTIFIER_SEED"];
			columnPROJ_IDENTIFIER_POSTFIX = base.Columns["PROJ_IDENTIFIER_POSTFIX"];
			columnPROJ_IDENTIFIER_MINDIGIT = base.Columns["PROJ_IDENTIFIER_MINDIGIT"];
			columnAUTO_CREATE_SUBWEBS = base.Columns["AUTO_CREATE_SUBWEBS"];
			columnWSTS_SERVER_UID = base.Columns["WSTS_SERVER_UID"];
			columnWSS_SERVER_URL = base.Columns["WSS_SERVER_URL"];
			columnWSS_DEFAULT_LANGUAGE = base.Columns["WSS_DEFAULT_LANGUAGE"];
			columnSYNC_USERS_TO_PROJECT_SITE = base.Columns["SYNC_USERS_TO_PROJECT_SITE"];
			columnSYNC_TASKS_TO_TASKLIST = base.Columns["SYNC_TASKS_TO_TASKLIST"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnENTERPRISE_PROJECT_TYPE_UID = new DataColumn("ENTERPRISE_PROJECT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_UID);
			columnENTERPRISE_PROJECT_TYPE_NAME = new DataColumn("ENTERPRISE_PROJECT_TYPE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_NAME);
			columnENTERPRISE_PROJECT_TYPE_DESCRIPTION = new DataColumn("ENTERPRISE_PROJECT_TYPE_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_DESCRIPTION);
			columnWORKFLOW_ASSOCIATION_UID = new DataColumn("WORKFLOW_ASSOCIATION_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ASSOCIATION_UID);
			columnWORKFLOW_ASSOCIATION_NAME = new DataColumn("WORKFLOW_ASSOCIATION_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWORKFLOW_ASSOCIATION_NAME);
			columnIS_DEFAULT_PROJECT_TYPE = new DataColumn("IS_DEFAULT_PROJECT_TYPE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIS_DEFAULT_PROJECT_TYPE);
			columnENTERPRISE_PROJECT_PLAN_TEMPLATE_UID = new DataColumn("ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_PLAN_TEMPLATE_UID);
			columnENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME = new DataColumn("ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME);
			columnENTERPRISE_PROJECT_TYPE_ORDER = new DataColumn("ENTERPRISE_PROJECT_TYPE_ORDER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_ORDER);
			columnENTERPRISE_PROJECT_TYPE_IMAGE_URL = new DataColumn("ENTERPRISE_PROJECT_TYPE_IMAGE_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_IMAGE_URL);
			columnIS_MANAGED_PROJECT = new DataColumn("IS_MANAGED_PROJECT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIS_MANAGED_PROJECT);
			columnPROJ_IDENTIFIER_PREFIX = new DataColumn("PROJ_IDENTIFIER_PREFIX", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_IDENTIFIER_PREFIX);
			columnPROJ_IDENTIFIER_SEED = new DataColumn("PROJ_IDENTIFIER_SEED", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_IDENTIFIER_SEED);
			columnPROJ_IDENTIFIER_POSTFIX = new DataColumn("PROJ_IDENTIFIER_POSTFIX", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_IDENTIFIER_POSTFIX);
			columnPROJ_IDENTIFIER_MINDIGIT = new DataColumn("PROJ_IDENTIFIER_MINDIGIT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_IDENTIFIER_MINDIGIT);
			columnAUTO_CREATE_SUBWEBS = new DataColumn("AUTO_CREATE_SUBWEBS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnAUTO_CREATE_SUBWEBS);
			columnWSTS_SERVER_UID = new DataColumn("WSTS_SERVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWSTS_SERVER_UID);
			columnWSS_SERVER_URL = new DataColumn("WSS_SERVER_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWSS_SERVER_URL);
			columnWSS_DEFAULT_LANGUAGE = new DataColumn("WSS_DEFAULT_LANGUAGE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWSS_DEFAULT_LANGUAGE);
			columnSYNC_USERS_TO_PROJECT_SITE = new DataColumn("SYNC_USERS_TO_PROJECT_SITE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSYNC_USERS_TO_PROJECT_SITE);
			columnSYNC_TASKS_TO_TASKLIST = new DataColumn("SYNC_TASKS_TO_TASKLIST", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSYNC_TASKS_TO_TASKLIST);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnENTERPRISE_PROJECT_TYPE_UID }, isPrimaryKey: true));
			columnENTERPRISE_PROJECT_TYPE_UID.AllowDBNull = false;
			columnENTERPRISE_PROJECT_TYPE_UID.Unique = true;
			columnENTERPRISE_PROJECT_TYPE_NAME.AllowDBNull = false;
			columnIS_DEFAULT_PROJECT_TYPE.AllowDBNull = false;
			columnIS_DEFAULT_PROJECT_TYPE.DefaultValue = false;
			columnENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME.AllowDBNull = false;
			columnENTERPRISE_PROJECT_TYPE_ORDER.AllowDBNull = false;
			columnENTERPRISE_PROJECT_TYPE_ORDER.DefaultValue = 0;
			columnIS_MANAGED_PROJECT.DefaultValue = true;
			columnPROJ_IDENTIFIER_SEED.DefaultValue = 0;
			columnPROJ_IDENTIFIER_MINDIGIT.DefaultValue = 1;
			columnSYNC_USERS_TO_PROJECT_SITE.DefaultValue = false;
			columnSYNC_TASKS_TO_TASKLIST.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow NewEnterpriseProjectTypeRow()
		{
			return (EnterpriseProjectTypeRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EnterpriseProjectTypeRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EnterpriseProjectTypeRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EnterpriseProjectTypeRowChanged != null)
			{
				this.EnterpriseProjectTypeRowChanged(this, new EnterpriseProjectTypeRowChangeEvent((EnterpriseProjectTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EnterpriseProjectTypeRowChanging != null)
			{
				this.EnterpriseProjectTypeRowChanging(this, new EnterpriseProjectTypeRowChangeEvent((EnterpriseProjectTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EnterpriseProjectTypeRowDeleted != null)
			{
				this.EnterpriseProjectTypeRowDeleted(this, new EnterpriseProjectTypeRowChangeEvent((EnterpriseProjectTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EnterpriseProjectTypeRowDeleting != null)
			{
				this.EnterpriseProjectTypeRowDeleting(this, new EnterpriseProjectTypeRowChangeEvent((EnterpriseProjectTypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEnterpriseProjectTypeRow(EnterpriseProjectTypeRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EnterpriseProjectTypeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class EnterpriseProjectTypeDepartmentsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnENTERPRISE_PROJECT_TYPE_UID;

		private DataColumn columnDEPARTMENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_UIDColumn => columnENTERPRISE_PROJECT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPARTMENT_UIDColumn => columnDEPARTMENT_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDepartmentsRow this[int index] => (EnterpriseProjectTypeDepartmentsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeDepartmentsRowChangeEventHandler EnterpriseProjectTypeDepartmentsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeDepartmentsRowChangeEventHandler EnterpriseProjectTypeDepartmentsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeDepartmentsRowChangeEventHandler EnterpriseProjectTypeDepartmentsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypeDepartmentsRowChangeEventHandler EnterpriseProjectTypeDepartmentsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDepartmentsDataTable()
		{
			base.TableName = "EnterpriseProjectTypeDepartments";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseProjectTypeDepartmentsDataTable(DataTable table)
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
		protected EnterpriseProjectTypeDepartmentsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEnterpriseProjectTypeDepartmentsRow(EnterpriseProjectTypeDepartmentsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDepartmentsRow AddEnterpriseProjectTypeDepartmentsRow(EnterpriseProjectTypeRow parentEnterpriseProjectTypeRowByEnterpriseProjectType_EnterpriseProjectTypeDepartments, Guid DEPARTMENT_UID)
		{
			EnterpriseProjectTypeDepartmentsRow enterpriseProjectTypeDepartmentsRow = (EnterpriseProjectTypeDepartmentsRow)NewRow();
			object[] array = new object[2] { null, DEPARTMENT_UID };
			if (parentEnterpriseProjectTypeRowByEnterpriseProjectType_EnterpriseProjectTypeDepartments != null)
			{
				array[0] = parentEnterpriseProjectTypeRowByEnterpriseProjectType_EnterpriseProjectTypeDepartments[0];
			}
			enterpriseProjectTypeDepartmentsRow.ItemArray = array;
			base.Rows.Add(enterpriseProjectTypeDepartmentsRow);
			return enterpriseProjectTypeDepartmentsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDepartmentsRow FindByENTERPRISE_PROJECT_TYPE_UIDDEPARTMENT_UID(Guid ENTERPRISE_PROJECT_TYPE_UID, Guid DEPARTMENT_UID)
		{
			return (EnterpriseProjectTypeDepartmentsRow)base.Rows.Find(new object[2] { ENTERPRISE_PROJECT_TYPE_UID, DEPARTMENT_UID });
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
			EnterpriseProjectTypeDepartmentsDataTable enterpriseProjectTypeDepartmentsDataTable = (EnterpriseProjectTypeDepartmentsDataTable)base.Clone();
			enterpriseProjectTypeDepartmentsDataTable.InitVars();
			return enterpriseProjectTypeDepartmentsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EnterpriseProjectTypeDepartmentsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnENTERPRISE_PROJECT_TYPE_UID = base.Columns["ENTERPRISE_PROJECT_TYPE_UID"];
			columnDEPARTMENT_UID = base.Columns["DEPARTMENT_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnENTERPRISE_PROJECT_TYPE_UID = new DataColumn("ENTERPRISE_PROJECT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_UID);
			columnDEPARTMENT_UID = new DataColumn("DEPARTMENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDEPARTMENT_UID);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnENTERPRISE_PROJECT_TYPE_UID, columnDEPARTMENT_UID }, isPrimaryKey: true));
			columnENTERPRISE_PROJECT_TYPE_UID.AllowDBNull = false;
			columnDEPARTMENT_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDepartmentsRow NewEnterpriseProjectTypeDepartmentsRow()
		{
			return (EnterpriseProjectTypeDepartmentsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EnterpriseProjectTypeDepartmentsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EnterpriseProjectTypeDepartmentsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EnterpriseProjectTypeDepartmentsRowChanged != null)
			{
				this.EnterpriseProjectTypeDepartmentsRowChanged(this, new EnterpriseProjectTypeDepartmentsRowChangeEvent((EnterpriseProjectTypeDepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EnterpriseProjectTypeDepartmentsRowChanging != null)
			{
				this.EnterpriseProjectTypeDepartmentsRowChanging(this, new EnterpriseProjectTypeDepartmentsRowChangeEvent((EnterpriseProjectTypeDepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EnterpriseProjectTypeDepartmentsRowDeleted != null)
			{
				this.EnterpriseProjectTypeDepartmentsRowDeleted(this, new EnterpriseProjectTypeDepartmentsRowChangeEvent((EnterpriseProjectTypeDepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EnterpriseProjectTypeDepartmentsRowDeleting != null)
			{
				this.EnterpriseProjectTypeDepartmentsRowDeleting(this, new EnterpriseProjectTypeDepartmentsRowChangeEvent((EnterpriseProjectTypeDepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEnterpriseProjectTypeDepartmentsRow(EnterpriseProjectTypeDepartmentsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EnterpriseProjectTypeDepartmentsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class EnterpriseProjectTypePDPsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnENTERPRISE_PROJECT_TYPE_UID;

		private DataColumn columnPDP_UID;

		private DataColumn columnPDP_ID;

		private DataColumn columnPDP_NAME;

		private DataColumn columnIS_CREATE_PDP;

		private DataColumn columnPDP_POSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_UIDColumn => columnENTERPRISE_PROJECT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_UIDColumn => columnPDP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_IDColumn => columnPDP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_NAMEColumn => columnPDP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IS_CREATE_PDPColumn => columnIS_CREATE_PDP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_POSITIONColumn => columnPDP_POSITION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypePDPsRow this[int index] => (EnterpriseProjectTypePDPsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypePDPsRowChangeEventHandler EnterpriseProjectTypePDPsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypePDPsRowChangeEventHandler EnterpriseProjectTypePDPsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypePDPsRowChangeEventHandler EnterpriseProjectTypePDPsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EnterpriseProjectTypePDPsRowChangeEventHandler EnterpriseProjectTypePDPsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypePDPsDataTable()
		{
			base.TableName = "EnterpriseProjectTypePDPs";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseProjectTypePDPsDataTable(DataTable table)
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
		protected EnterpriseProjectTypePDPsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEnterpriseProjectTypePDPsRow(EnterpriseProjectTypePDPsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypePDPsRow AddEnterpriseProjectTypePDPsRow(EnterpriseProjectTypeRow parentEnterpriseProjectTypeRowByFK_EnterpriseProjectType_EnterpriseProjectTypePDPs, Guid PDP_UID, int PDP_ID, string PDP_NAME, bool IS_CREATE_PDP, int PDP_POSITION)
		{
			EnterpriseProjectTypePDPsRow enterpriseProjectTypePDPsRow = (EnterpriseProjectTypePDPsRow)NewRow();
			object[] array = new object[6] { null, PDP_UID, PDP_ID, PDP_NAME, IS_CREATE_PDP, PDP_POSITION };
			if (parentEnterpriseProjectTypeRowByFK_EnterpriseProjectType_EnterpriseProjectTypePDPs != null)
			{
				array[0] = parentEnterpriseProjectTypeRowByFK_EnterpriseProjectType_EnterpriseProjectTypePDPs[0];
			}
			enterpriseProjectTypePDPsRow.ItemArray = array;
			base.Rows.Add(enterpriseProjectTypePDPsRow);
			return enterpriseProjectTypePDPsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypePDPsRow FindByENTERPRISE_PROJECT_TYPE_UIDPDP_UIDIS_CREATE_PDP(Guid ENTERPRISE_PROJECT_TYPE_UID, Guid PDP_UID, bool IS_CREATE_PDP)
		{
			return (EnterpriseProjectTypePDPsRow)base.Rows.Find(new object[3] { ENTERPRISE_PROJECT_TYPE_UID, PDP_UID, IS_CREATE_PDP });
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
			EnterpriseProjectTypePDPsDataTable enterpriseProjectTypePDPsDataTable = (EnterpriseProjectTypePDPsDataTable)base.Clone();
			enterpriseProjectTypePDPsDataTable.InitVars();
			return enterpriseProjectTypePDPsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EnterpriseProjectTypePDPsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnENTERPRISE_PROJECT_TYPE_UID = base.Columns["ENTERPRISE_PROJECT_TYPE_UID"];
			columnPDP_UID = base.Columns["PDP_UID"];
			columnPDP_ID = base.Columns["PDP_ID"];
			columnPDP_NAME = base.Columns["PDP_NAME"];
			columnIS_CREATE_PDP = base.Columns["IS_CREATE_PDP"];
			columnPDP_POSITION = base.Columns["PDP_POSITION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnENTERPRISE_PROJECT_TYPE_UID = new DataColumn("ENTERPRISE_PROJECT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_UID);
			columnPDP_UID = new DataColumn("PDP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPDP_UID);
			columnPDP_ID = new DataColumn("PDP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPDP_ID);
			columnPDP_NAME = new DataColumn("PDP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPDP_NAME);
			columnIS_CREATE_PDP = new DataColumn("IS_CREATE_PDP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIS_CREATE_PDP);
			columnPDP_POSITION = new DataColumn("PDP_POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPDP_POSITION);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[3] { columnENTERPRISE_PROJECT_TYPE_UID, columnPDP_UID, columnIS_CREATE_PDP }, isPrimaryKey: true));
			columnENTERPRISE_PROJECT_TYPE_UID.AllowDBNull = false;
			columnPDP_UID.AllowDBNull = false;
			columnPDP_ID.AllowDBNull = false;
			columnPDP_ID.DefaultValue = 0;
			columnIS_CREATE_PDP.AllowDBNull = false;
			columnIS_CREATE_PDP.DefaultValue = true;
			columnPDP_POSITION.AllowDBNull = false;
			columnPDP_POSITION.DefaultValue = 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypePDPsRow NewEnterpriseProjectTypePDPsRow()
		{
			return (EnterpriseProjectTypePDPsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EnterpriseProjectTypePDPsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EnterpriseProjectTypePDPsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.EnterpriseProjectTypePDPsRowChanged != null)
			{
				this.EnterpriseProjectTypePDPsRowChanged(this, new EnterpriseProjectTypePDPsRowChangeEvent((EnterpriseProjectTypePDPsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.EnterpriseProjectTypePDPsRowChanging != null)
			{
				this.EnterpriseProjectTypePDPsRowChanging(this, new EnterpriseProjectTypePDPsRowChangeEvent((EnterpriseProjectTypePDPsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.EnterpriseProjectTypePDPsRowDeleted != null)
			{
				this.EnterpriseProjectTypePDPsRowDeleted(this, new EnterpriseProjectTypePDPsRowChangeEvent((EnterpriseProjectTypePDPsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.EnterpriseProjectTypePDPsRowDeleting != null)
			{
				this.EnterpriseProjectTypePDPsRowDeleting(this, new EnterpriseProjectTypePDPsRowChangeEvent((EnterpriseProjectTypePDPsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEnterpriseProjectTypePDPsRow(EnterpriseProjectTypePDPsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EnterpriseProjectTypePDPsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
	public class UpdateProjectWorkflowsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnJOB_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnENTERPRISE_PROJECT_TYPE_UID;

		private DataColumn columnSKIP_TO_CURRENT_STAGE;

		private DataColumn columnSTAGE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn JOB_UIDColumn => columnJOB_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENTERPRISE_PROJECT_TYPE_UIDColumn => columnENTERPRISE_PROJECT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SKIP_TO_CURRENT_STAGEColumn => columnSKIP_TO_CURRENT_STAGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_UIDColumn => columnSTAGE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UpdateProjectWorkflowsRow this[int index] => (UpdateProjectWorkflowsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UpdateProjectWorkflowsRowChangeEventHandler UpdateProjectWorkflowsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UpdateProjectWorkflowsRowChangeEventHandler UpdateProjectWorkflowsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UpdateProjectWorkflowsRowChangeEventHandler UpdateProjectWorkflowsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UpdateProjectWorkflowsRowChangeEventHandler UpdateProjectWorkflowsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UpdateProjectWorkflowsDataTable()
		{
			base.TableName = "UpdateProjectWorkflows";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal UpdateProjectWorkflowsDataTable(DataTable table)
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
		protected UpdateProjectWorkflowsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddUpdateProjectWorkflowsRow(UpdateProjectWorkflowsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UpdateProjectWorkflowsRow AddUpdateProjectWorkflowsRow(Guid JOB_UID, Guid PROJ_UID, Guid ENTERPRISE_PROJECT_TYPE_UID, bool SKIP_TO_CURRENT_STAGE, Guid STAGE_UID)
		{
			UpdateProjectWorkflowsRow updateProjectWorkflowsRow = (UpdateProjectWorkflowsRow)NewRow();
			object[] itemArray = new object[5] { JOB_UID, PROJ_UID, ENTERPRISE_PROJECT_TYPE_UID, SKIP_TO_CURRENT_STAGE, STAGE_UID };
			updateProjectWorkflowsRow.ItemArray = itemArray;
			base.Rows.Add(updateProjectWorkflowsRow);
			return updateProjectWorkflowsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UpdateProjectWorkflowsRow FindByPROJ_UID(Guid PROJ_UID)
		{
			return (UpdateProjectWorkflowsRow)base.Rows.Find(new object[1] { PROJ_UID });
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
			UpdateProjectWorkflowsDataTable updateProjectWorkflowsDataTable = (UpdateProjectWorkflowsDataTable)base.Clone();
			updateProjectWorkflowsDataTable.InitVars();
			return updateProjectWorkflowsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new UpdateProjectWorkflowsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnJOB_UID = base.Columns["JOB_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnENTERPRISE_PROJECT_TYPE_UID = base.Columns["ENTERPRISE_PROJECT_TYPE_UID"];
			columnSKIP_TO_CURRENT_STAGE = base.Columns["SKIP_TO_CURRENT_STAGE"];
			columnSTAGE_UID = base.Columns["STAGE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnJOB_UID = new DataColumn("JOB_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnJOB_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnENTERPRISE_PROJECT_TYPE_UID = new DataColumn("ENTERPRISE_PROJECT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENTERPRISE_PROJECT_TYPE_UID);
			columnSKIP_TO_CURRENT_STAGE = new DataColumn("SKIP_TO_CURRENT_STAGE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnSKIP_TO_CURRENT_STAGE);
			columnSTAGE_UID = new DataColumn("STAGE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_UID);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnPROJ_UID }, isPrimaryKey: true));
			columnJOB_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.Unique = true;
			columnENTERPRISE_PROJECT_TYPE_UID.AllowDBNull = false;
			columnSKIP_TO_CURRENT_STAGE.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UpdateProjectWorkflowsRow NewUpdateProjectWorkflowsRow()
		{
			return (UpdateProjectWorkflowsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new UpdateProjectWorkflowsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(UpdateProjectWorkflowsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.UpdateProjectWorkflowsRowChanged != null)
			{
				this.UpdateProjectWorkflowsRowChanged(this, new UpdateProjectWorkflowsRowChangeEvent((UpdateProjectWorkflowsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.UpdateProjectWorkflowsRowChanging != null)
			{
				this.UpdateProjectWorkflowsRowChanging(this, new UpdateProjectWorkflowsRowChangeEvent((UpdateProjectWorkflowsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.UpdateProjectWorkflowsRowDeleted != null)
			{
				this.UpdateProjectWorkflowsRowDeleted(this, new UpdateProjectWorkflowsRowChangeEvent((UpdateProjectWorkflowsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.UpdateProjectWorkflowsRowDeleting != null)
			{
				this.UpdateProjectWorkflowsRowDeleting(this, new UpdateProjectWorkflowsRowChangeEvent((UpdateProjectWorkflowsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveUpdateProjectWorkflowsRow(UpdateProjectWorkflowsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WorkflowDataSet workflowDataSet = new WorkflowDataSet();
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
			xmlSchemaAttribute.FixedValue = workflowDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "UpdateProjectWorkflowsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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

	public class WorkflowPhaseRow : DataRow
	{
		private WorkflowPhaseDataTable tableWorkflowPhase;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PHASE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowPhase.PHASE_UIDColumn];
			}
			set
			{
				base[tableWorkflowPhase.PHASE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PHASE_NAME
		{
			get
			{
				return (string)base[tableWorkflowPhase.PHASE_NAMEColumn];
			}
			set
			{
				base[tableWorkflowPhase.PHASE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PHASE_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowPhase.PHASE_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PHASE_DESCRIPTION' in table 'WorkflowPhase' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowPhase.PHASE_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowPhaseRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWorkflowPhase = (WorkflowPhaseDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPHASE_DESCRIPTIONNull()
		{
			return IsNull(tableWorkflowPhase.PHASE_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPHASE_DESCRIPTIONNull()
		{
			base[tableWorkflowPhase.PHASE_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow[] GetWorkflowStageRows()
		{
			if (base.Table.ChildRelations["FK_WorkflowPhase_WorkflowStage"] == null)
			{
				return new WorkflowStageRow[0];
			}
			return (WorkflowStageRow[])GetChildRows(base.Table.ChildRelations["FK_WorkflowPhase_WorkflowStage"]);
		}
	}

	public class WorkflowStageRow : DataRow
	{
		private WorkflowStageDataTable tableWorkflowStage;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STAGE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStage.STAGE_UIDColumn];
			}
			set
			{
				base[tableWorkflowStage.STAGE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_NAME
		{
			get
			{
				return (string)base[tableWorkflowStage.STAGE_NAMEColumn];
			}
			set
			{
				base[tableWorkflowStage.STAGE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PHASE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStage.PHASE_UIDColumn];
			}
			set
			{
				base[tableWorkflowStage.PHASE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PHASE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowStage.PHASE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PHASE_NAME' in table 'WorkflowStage' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStage.PHASE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowStage.STAGE_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_DESCRIPTION' in table 'WorkflowStage' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStage.STAGE_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool CHECKIN_REQUIRED
		{
			get
			{
				return (bool)base[tableWorkflowStage.CHECKIN_REQUIREDColumn];
			}
			set
			{
				base[tableWorkflowStage.CHECKIN_REQUIREDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_SUBMIT_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowStage.STAGE_SUBMIT_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_SUBMIT_DESCRIPTION' in table 'WorkflowStage' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStage.STAGE_SUBMIT_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STATUS_PDP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWorkflowStage.STATUS_PDP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STATUS_PDP_UID' in table 'WorkflowStage' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStage.STATUS_PDP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowPhaseRow WorkflowPhaseRow
		{
			get
			{
				return (WorkflowPhaseRow)GetParentRow(base.Table.ParentRelations["FK_WorkflowPhase_WorkflowStage"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_WorkflowPhase_WorkflowStage"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStageRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWorkflowStage = (WorkflowStageDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPHASE_NAMENull()
		{
			return IsNull(tableWorkflowStage.PHASE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPHASE_NAMENull()
		{
			base[tableWorkflowStage.PHASE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_DESCRIPTIONNull()
		{
			return IsNull(tableWorkflowStage.STAGE_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_DESCRIPTIONNull()
		{
			base[tableWorkflowStage.STAGE_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_SUBMIT_DESCRIPTIONNull()
		{
			return IsNull(tableWorkflowStage.STAGE_SUBMIT_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_SUBMIT_DESCRIPTIONNull()
		{
			base[tableWorkflowStage.STAGE_SUBMIT_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTATUS_PDP_UIDNull()
		{
			return IsNull(tableWorkflowStage.STATUS_PDP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTATUS_PDP_UIDNull()
		{
			base[tableWorkflowStage.STATUS_PDP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStagePDPsRow[] GetWorkflowStagePDPsRows()
		{
			if (base.Table.ChildRelations["FK_WorkflowStage_WorkflowStageEDPs"] == null)
			{
				return new WorkflowStagePDPsRow[0];
			}
			return (WorkflowStagePDPsRow[])GetChildRows(base.Table.ChildRelations["FK_WorkflowStage_WorkflowStageEDPs"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageStrategicImpactRow[] GetWorkflowStageStrategicImpactRows()
		{
			if (base.Table.ChildRelations["FK_WorkflowStage_WorkflowStageStrategicImpact"] == null)
			{
				return new WorkflowStageStrategicImpactRow[0];
			}
			return (WorkflowStageStrategicImpactRow[])GetChildRows(base.Table.ChildRelations["FK_WorkflowStage_WorkflowStageStrategicImpact"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageCustomFieldsRow[] GetWorkflowStageCustomFieldsRows()
		{
			if (base.Table.ChildRelations["FK_WorkflowStage_WorkflowStageCustomFields"] == null)
			{
				return new WorkflowStageCustomFieldsRow[0];
			}
			return (WorkflowStageCustomFieldsRow[])GetChildRows(base.Table.ChildRelations["FK_WorkflowStage_WorkflowStageCustomFields"]);
		}
	}

	public class WorkflowStageCustomFieldsRow : DataRow
	{
		private WorkflowStageCustomFieldsDataTable tableWorkflowStageCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STAGE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStageCustomFields.STAGE_UIDColumn];
			}
			set
			{
				base[tableWorkflowStageCustomFields.STAGE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStageCustomFields.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableWorkflowStageCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				return (string)base[tableWorkflowStageCustomFields.MD_PROP_NAMEColumn];
			}
			set
			{
				base[tableWorkflowStageCustomFields.MD_PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool REQUIRED
		{
			get
			{
				return (bool)base[tableWorkflowStageCustomFields.REQUIREDColumn];
			}
			set
			{
				base[tableWorkflowStageCustomFields.REQUIREDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool READ_ONLY
		{
			get
			{
				return (bool)base[tableWorkflowStageCustomFields.READ_ONLYColumn];
			}
			set
			{
				base[tableWorkflowStageCustomFields.READ_ONLYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow WorkflowStageRow
		{
			get
			{
				return (WorkflowStageRow)GetParentRow(base.Table.ParentRelations["FK_WorkflowStage_WorkflowStageCustomFields"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_WorkflowStage_WorkflowStageCustomFields"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStageCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWorkflowStageCustomFields = (WorkflowStageCustomFieldsDataTable)base.Table;
		}
	}

	public class WorkflowStageStrategicImpactRow : DataRow
	{
		private WorkflowStageStrategicImpactDataTable tableWorkflowStageStrategicImpact;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STAGE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStageStrategicImpact.STAGE_UIDColumn];
			}
			set
			{
				base[tableWorkflowStageStrategicImpact.STAGE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte BEHAVIOR
		{
			get
			{
				try
				{
					return (byte)base[tableWorkflowStageStrategicImpact.BEHAVIORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'BEHAVIOR' in table 'WorkflowStageStrategicImpact' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStageStrategicImpact.BEHAVIORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow WorkflowStageRow
		{
			get
			{
				return (WorkflowStageRow)GetParentRow(base.Table.ParentRelations["FK_WorkflowStage_WorkflowStageStrategicImpact"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_WorkflowStage_WorkflowStageStrategicImpact"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStageStrategicImpactRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWorkflowStageStrategicImpact = (WorkflowStageStrategicImpactDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBEHAVIORNull()
		{
			return IsNull(tableWorkflowStageStrategicImpact.BEHAVIORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBEHAVIORNull()
		{
			base[tableWorkflowStageStrategicImpact.BEHAVIORColumn] = Convert.DBNull;
		}
	}

	public class WorkflowStagePDPsRow : DataRow
	{
		private WorkflowStagePDPsDataTable tableWorkflowStagePDPs;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STAGE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStagePDPs.STAGE_UIDColumn];
			}
			set
			{
				base[tableWorkflowStagePDPs.STAGE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PDP_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStagePDPs.PDP_UIDColumn];
			}
			set
			{
				base[tableWorkflowStagePDPs.PDP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PDP_ID
		{
			get
			{
				try
				{
					return (int)base[tableWorkflowStagePDPs.PDP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PDP_ID' in table 'WorkflowStagePDPs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStagePDPs.PDP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PDP_NAME
		{
			get
			{
				return (string)base[tableWorkflowStagePDPs.PDP_NAMEColumn];
			}
			set
			{
				base[tableWorkflowStagePDPs.PDP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PDP_POSITION
		{
			get
			{
				try
				{
					return (int)base[tableWorkflowStagePDPs.PDP_POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PDP_POSITION' in table 'WorkflowStagePDPs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStagePDPs.PDP_POSITIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PDP_STAGE_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowStagePDPs.PDP_STAGE_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PDP_STAGE_DESCRIPTION' in table 'WorkflowStagePDPs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStagePDPs.PDP_STAGE_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PDP_REQUIRES_ATTENTION
		{
			get
			{
				return (bool)base[tableWorkflowStagePDPs.PDP_REQUIRES_ATTENTIONColumn];
			}
			set
			{
				base[tableWorkflowStagePDPs.PDP_REQUIRES_ATTENTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow WorkflowStageRow
		{
			get
			{
				return (WorkflowStageRow)GetParentRow(base.Table.ParentRelations["FK_WorkflowStage_WorkflowStageEDPs"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_WorkflowStage_WorkflowStageEDPs"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStagePDPsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWorkflowStagePDPs = (WorkflowStagePDPsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPDP_IDNull()
		{
			return IsNull(tableWorkflowStagePDPs.PDP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPDP_IDNull()
		{
			base[tableWorkflowStagePDPs.PDP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPDP_POSITIONNull()
		{
			return IsNull(tableWorkflowStagePDPs.PDP_POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPDP_POSITIONNull()
		{
			base[tableWorkflowStagePDPs.PDP_POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPDP_STAGE_DESCRIPTIONNull()
		{
			return IsNull(tableWorkflowStagePDPs.PDP_STAGE_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPDP_STAGE_DESCRIPTIONNull()
		{
			base[tableWorkflowStagePDPs.PDP_STAGE_DESCRIPTIONColumn] = Convert.DBNull;
		}
	}

	public class WorkflowInstanceRow : DataRow
	{
		private WorkflowInstanceDataTable tableWorkflowInstance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WORKFLOW_INSTANCE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWorkflowInstance.WORKFLOW_INSTANCE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_INSTANCE_UID' in table 'WorkflowInstance' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowInstance.WORKFLOW_INSTANCE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WORKFLOW_ENGINE_VERSION
		{
			get
			{
				try
				{
					return (int)base[tableWorkflowInstance.WORKFLOW_ENGINE_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_ENGINE_VERSION' in table 'WorkflowInstance' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowInstance.WORKFLOW_ENGINE_VERSIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableWorkflowInstance.PROJ_UIDColumn];
			}
			set
			{
				base[tableWorkflowInstance.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENTERPRISE_PROJECT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowInstance.ENTERPRISE_PROJECT_TYPE_UIDColumn];
			}
			set
			{
				base[tableWorkflowInstance.ENTERPRISE_PROJECT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENTERPRISE_PROJECT_TYPE_NAME
		{
			get
			{
				return (string)base[tableWorkflowInstance.ENTERPRISE_PROJECT_TYPE_NAMEColumn];
			}
			set
			{
				base[tableWorkflowInstance.ENTERPRISE_PROJECT_TYPE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WORKFLOW_OWNER
		{
			get
			{
				try
				{
					return (Guid)base[tableWorkflowInstance.WORKFLOW_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_OWNER' in table 'WorkflowInstance' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowInstance.WORKFLOW_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WORKFLOW_ERROR
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowInstance.WORKFLOW_ERRORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_ERROR' in table 'WorkflowInstance' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowInstance.WORKFLOW_ERRORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WORKFLOW_ERROR_RESPONSE_CODE
		{
			get
			{
				try
				{
					return (int)base[tableWorkflowInstance.WORKFLOW_ERROR_RESPONSE_CODE];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_ERROR_RESPONSE_CODE' in table 'WorkflowInstance' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowInstance.WORKFLOW_ERROR_RESPONSE_CODE] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WORKFLOW_CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableWorkflowInstance.WORKFLOW_CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_CREATED_DATE' in table 'WorkflowInstance' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowInstance.WORKFLOW_CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowInstanceRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWorkflowInstance = (WorkflowInstanceDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_INSTANCE_UIDNull()
		{
			return IsNull(tableWorkflowInstance.WORKFLOW_INSTANCE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_INSTANCE_UIDNull()
		{
			base[tableWorkflowInstance.WORKFLOW_INSTANCE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_ENGINE_VERSIONNull()
		{
			return IsNull(tableWorkflowInstance.WORKFLOW_ENGINE_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_ENGINE_VERSIONNull()
		{
			base[tableWorkflowInstance.WORKFLOW_ENGINE_VERSIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_OWNERNull()
		{
			return IsNull(tableWorkflowInstance.WORKFLOW_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_OWNERNull()
		{
			base[tableWorkflowInstance.WORKFLOW_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_ERRORNull()
		{
			return IsNull(tableWorkflowInstance.WORKFLOW_ERRORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_ERRORNull()
		{
			base[tableWorkflowInstance.WORKFLOW_ERRORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_ERROR_RESPONSE_CODENull()
		{
			return IsNull(tableWorkflowInstance.WORKFLOW_ERROR_RESPONSE_CODE);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_ERROR_RESPONSE_CODENull()
		{
			base[tableWorkflowInstance.WORKFLOW_ERROR_RESPONSE_CODE] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_CREATED_DATENull()
		{
			return IsNull(tableWorkflowInstance.WORKFLOW_CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_CREATED_DATENull()
		{
			base[tableWorkflowInstance.WORKFLOW_CREATED_DATEColumn] = Convert.DBNull;
		}
	}

	public class WorkflowAssociationRow : DataRow
	{
		private WorkflowAssociationDataTable tableWorkflowAssociation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WORKFLOW_ASSOCIATION_UID
		{
			get
			{
				return (Guid)base[tableWorkflowAssociation.WORKFLOW_ASSOCIATION_UIDColumn];
			}
			set
			{
				base[tableWorkflowAssociation.WORKFLOW_ASSOCIATION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WORKFLOW_ASSOCIATION_NAME
		{
			get
			{
				return (string)base[tableWorkflowAssociation.WORKFLOW_ASSOCIATION_NAMEColumn];
			}
			set
			{
				base[tableWorkflowAssociation.WORKFLOW_ASSOCIATION_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WORKFLOW_ASSOCIATION_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowAssociation.WORKFLOW_ASSOCIATION_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_ASSOCIATION_DESCRIPTION' in table 'WorkflowAssociation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowAssociation.WORKFLOW_ASSOCIATION_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowAssociationRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWorkflowAssociation = (WorkflowAssociationDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_ASSOCIATION_DESCRIPTIONNull()
		{
			return IsNull(tableWorkflowAssociation.WORKFLOW_ASSOCIATION_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_ASSOCIATION_DESCRIPTIONNull()
		{
			base[tableWorkflowAssociation.WORKFLOW_ASSOCIATION_DESCRIPTIONColumn] = Convert.DBNull;
		}
	}

	public class WorkflowStatusRow : DataRow
	{
		private WorkflowStatusDataTable tableWorkflowStatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WORKFLOW_INSTANCE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStatus.WORKFLOW_INSTANCE_UIDColumn];
			}
			set
			{
				base[tableWorkflowStatus.WORKFLOW_INSTANCE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStatus.PROJ_UIDColumn];
			}
			set
			{
				base[tableWorkflowStatus.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STAGE_UID
		{
			get
			{
				return (Guid)base[tableWorkflowStatus.STAGE_UIDColumn];
			}
			set
			{
				base[tableWorkflowStatus.STAGE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowStatus.STAGE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_NAME' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.STAGE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PHASE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWorkflowStatus.PHASE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PHASE_UID' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.PHASE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PHASE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowStatus.PHASE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PHASE_NAME' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.PHASE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int STAGE_STATUS
		{
			get
			{
				return (int)base[tableWorkflowStatus.STAGE_STATUSColumn];
			}
			set
			{
				base[tableWorkflowStatus.STAGE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_INFO
		{
			get
			{
				try
				{
					return (string)base[tableWorkflowStatus.STAGE_INFOColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_INFO' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.STAGE_INFOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int STAGE_ORDER
		{
			get
			{
				try
				{
					return (int)base[tableWorkflowStatus.STAGE_ORDERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_ORDER' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.STAGE_ORDERColumn] = value;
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
					return (DateTime)base[tableWorkflowStatus.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableWorkflowStatus.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime STAGE_ENTRY_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableWorkflowStatus.STAGE_ENTRY_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_ENTRY_DATE' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.STAGE_ENTRY_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime STAGE_COMPLETION_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableWorkflowStatus.STAGE_COMPLETION_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_COMPLETION_DATE' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.STAGE_COMPLETION_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WORKFLOW_MOD_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableWorkflowStatus.WORKFLOW_MOD_DATE];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_MOD_DATE' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.WORKFLOW_MOD_DATE] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime SUBMITTED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableWorkflowStatus.SUBMITTED_DATE];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SUBMITTED_DATE' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.SUBMITTED_DATE] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid NEXT_STAGE1
		{
			get
			{
				try
				{
					return (Guid)base[tableWorkflowStatus.NEXT_STAGE1Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NEXT_STAGE1' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.NEXT_STAGE1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid NEXT_STAGE2
		{
			get
			{
				try
				{
					return (Guid)base[tableWorkflowStatus.NEXT_STAGE2Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NEXT_STAGE2' in table 'WorkflowStatus' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWorkflowStatus.NEXT_STAGE2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WorkflowStatusRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWorkflowStatus = (WorkflowStatusDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_NAMENull()
		{
			return IsNull(tableWorkflowStatus.STAGE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_NAMENull()
		{
			base[tableWorkflowStatus.STAGE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPHASE_UIDNull()
		{
			return IsNull(tableWorkflowStatus.PHASE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPHASE_UIDNull()
		{
			base[tableWorkflowStatus.PHASE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPHASE_NAMENull()
		{
			return IsNull(tableWorkflowStatus.PHASE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPHASE_NAMENull()
		{
			base[tableWorkflowStatus.PHASE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_INFONull()
		{
			return IsNull(tableWorkflowStatus.STAGE_INFOColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_INFONull()
		{
			base[tableWorkflowStatus.STAGE_INFOColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_ORDERNull()
		{
			return IsNull(tableWorkflowStatus.STAGE_ORDERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_ORDERNull()
		{
			base[tableWorkflowStatus.STAGE_ORDERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableWorkflowStatus.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableWorkflowStatus.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableWorkflowStatus.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableWorkflowStatus.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_ENTRY_DATENull()
		{
			return IsNull(tableWorkflowStatus.STAGE_ENTRY_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_ENTRY_DATENull()
		{
			base[tableWorkflowStatus.STAGE_ENTRY_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_COMPLETION_DATENull()
		{
			return IsNull(tableWorkflowStatus.STAGE_COMPLETION_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_COMPLETION_DATENull()
		{
			base[tableWorkflowStatus.STAGE_COMPLETION_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_MOD_DATENull()
		{
			return IsNull(tableWorkflowStatus.WORKFLOW_MOD_DATE);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_MOD_DATENull()
		{
			base[tableWorkflowStatus.WORKFLOW_MOD_DATE] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSUBMITTED_DATENull()
		{
			return IsNull(tableWorkflowStatus.SUBMITTED_DATE);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSUBMITTED_DATENull()
		{
			base[tableWorkflowStatus.SUBMITTED_DATE] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNEXT_STAGE1Null()
		{
			return IsNull(tableWorkflowStatus.NEXT_STAGE1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNEXT_STAGE1Null()
		{
			base[tableWorkflowStatus.NEXT_STAGE1Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNEXT_STAGE2Null()
		{
			return IsNull(tableWorkflowStatus.NEXT_STAGE2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNEXT_STAGE2Null()
		{
			base[tableWorkflowStatus.NEXT_STAGE2Column] = Convert.DBNull;
		}
	}

	public class EnterpriseProjectTypeRow : DataRow
	{
		private EnterpriseProjectTypeDataTable tableEnterpriseProjectType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENTERPRISE_PROJECT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_UIDColumn];
			}
			set
			{
				base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENTERPRISE_PROJECT_TYPE_NAME
		{
			get
			{
				return (string)base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_NAMEColumn];
			}
			set
			{
				base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENTERPRISE_PROJECT_TYPE_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENTERPRISE_PROJECT_TYPE_DESCRIPTION' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WORKFLOW_ASSOCIATION_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableEnterpriseProjectType.WORKFLOW_ASSOCIATION_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_ASSOCIATION_UID' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.WORKFLOW_ASSOCIATION_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WORKFLOW_ASSOCIATION_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.WORKFLOW_ASSOCIATION_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WORKFLOW_ASSOCIATION_NAME' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.WORKFLOW_ASSOCIATION_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IS_DEFAULT_PROJECT_TYPE
		{
			get
			{
				return (bool)base[tableEnterpriseProjectType.IS_DEFAULT_PROJECT_TYPEColumn];
			}
			set
			{
				base[tableEnterpriseProjectType.IS_DEFAULT_PROJECT_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME
		{
			get
			{
				return (string)base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAMEColumn];
			}
			set
			{
				base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ENTERPRISE_PROJECT_TYPE_ORDER
		{
			get
			{
				return (int)base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_ORDERColumn];
			}
			set
			{
				base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_ORDERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENTERPRISE_PROJECT_TYPE_IMAGE_URL
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_IMAGE_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENTERPRISE_PROJECT_TYPE_IMAGE_URL' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_IMAGE_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IS_MANAGED_PROJECT
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseProjectType.IS_MANAGED_PROJECTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IS_MANAGED_PROJECT' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.IS_MANAGED_PROJECTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_IDENTIFIER_PREFIX
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.PROJ_IDENTIFIER_PREFIXColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_IDENTIFIER_PREFIX' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.PROJ_IDENTIFIER_PREFIXColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_IDENTIFIER_SEED
		{
			get
			{
				try
				{
					return (int)base[tableEnterpriseProjectType.PROJ_IDENTIFIER_SEEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_IDENTIFIER_SEED' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.PROJ_IDENTIFIER_SEEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_IDENTIFIER_POSTFIX
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.PROJ_IDENTIFIER_POSTFIXColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_IDENTIFIER_POSTFIX' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.PROJ_IDENTIFIER_POSTFIXColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_IDENTIFIER_MINDIGIT
		{
			get
			{
				try
				{
					return (int)base[tableEnterpriseProjectType.PROJ_IDENTIFIER_MINDIGITColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_IDENTIFIER_MINDIGIT' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.PROJ_IDENTIFIER_MINDIGITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte AUTO_CREATE_SUBWEBS
		{
			get
			{
				try
				{
					return (byte)base[tableEnterpriseProjectType.AUTO_CREATE_SUBWEBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AUTO_CREATE_SUBWEBS' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.AUTO_CREATE_SUBWEBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WSTS_SERVER_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableEnterpriseProjectType.WSTS_SERVER_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSTS_SERVER_UID' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.WSTS_SERVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WSS_SERVER_URL
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectType.WSS_SERVER_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_SERVER_URL' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.WSS_SERVER_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WSS_DEFAULT_LANGUAGE
		{
			get
			{
				try
				{
					return (int)base[tableEnterpriseProjectType.WSS_DEFAULT_LANGUAGEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WSS_DEFAULT_LANGUAGE' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.WSS_DEFAULT_LANGUAGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SYNC_USERS_TO_PROJECT_SITE
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseProjectType.SYNC_USERS_TO_PROJECT_SITEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SYNC_USERS_TO_PROJECT_SITE' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.SYNC_USERS_TO_PROJECT_SITEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SYNC_TASKS_TO_TASKLIST
		{
			get
			{
				try
				{
					return (bool)base[tableEnterpriseProjectType.SYNC_TASKS_TO_TASKLISTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SYNC_TASKS_TO_TASKLIST' in table 'EnterpriseProjectType' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectType.SYNC_TASKS_TO_TASKLISTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseProjectTypeRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEnterpriseProjectType = (EnterpriseProjectTypeDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENTERPRISE_PROJECT_TYPE_DESCRIPTIONNull()
		{
			return IsNull(tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENTERPRISE_PROJECT_TYPE_DESCRIPTIONNull()
		{
			base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_ASSOCIATION_UIDNull()
		{
			return IsNull(tableEnterpriseProjectType.WORKFLOW_ASSOCIATION_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_ASSOCIATION_UIDNull()
		{
			base[tableEnterpriseProjectType.WORKFLOW_ASSOCIATION_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWORKFLOW_ASSOCIATION_NAMENull()
		{
			return IsNull(tableEnterpriseProjectType.WORKFLOW_ASSOCIATION_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWORKFLOW_ASSOCIATION_NAMENull()
		{
			base[tableEnterpriseProjectType.WORKFLOW_ASSOCIATION_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull()
		{
			return IsNull(tableEnterpriseProjectType.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull()
		{
			base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENTERPRISE_PROJECT_TYPE_IMAGE_URLNull()
		{
			return IsNull(tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_IMAGE_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENTERPRISE_PROJECT_TYPE_IMAGE_URLNull()
		{
			base[tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_IMAGE_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIS_MANAGED_PROJECTNull()
		{
			return IsNull(tableEnterpriseProjectType.IS_MANAGED_PROJECTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIS_MANAGED_PROJECTNull()
		{
			base[tableEnterpriseProjectType.IS_MANAGED_PROJECTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_IDENTIFIER_PREFIXNull()
		{
			return IsNull(tableEnterpriseProjectType.PROJ_IDENTIFIER_PREFIXColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_IDENTIFIER_PREFIXNull()
		{
			base[tableEnterpriseProjectType.PROJ_IDENTIFIER_PREFIXColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_IDENTIFIER_SEEDNull()
		{
			return IsNull(tableEnterpriseProjectType.PROJ_IDENTIFIER_SEEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_IDENTIFIER_SEEDNull()
		{
			base[tableEnterpriseProjectType.PROJ_IDENTIFIER_SEEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_IDENTIFIER_POSTFIXNull()
		{
			return IsNull(tableEnterpriseProjectType.PROJ_IDENTIFIER_POSTFIXColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_IDENTIFIER_POSTFIXNull()
		{
			base[tableEnterpriseProjectType.PROJ_IDENTIFIER_POSTFIXColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_IDENTIFIER_MINDIGITNull()
		{
			return IsNull(tableEnterpriseProjectType.PROJ_IDENTIFIER_MINDIGITColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_IDENTIFIER_MINDIGITNull()
		{
			base[tableEnterpriseProjectType.PROJ_IDENTIFIER_MINDIGITColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAUTO_CREATE_SUBWEBSNull()
		{
			return IsNull(tableEnterpriseProjectType.AUTO_CREATE_SUBWEBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAUTO_CREATE_SUBWEBSNull()
		{
			base[tableEnterpriseProjectType.AUTO_CREATE_SUBWEBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSTS_SERVER_UIDNull()
		{
			return IsNull(tableEnterpriseProjectType.WSTS_SERVER_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSTS_SERVER_UIDNull()
		{
			base[tableEnterpriseProjectType.WSTS_SERVER_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_SERVER_URLNull()
		{
			return IsNull(tableEnterpriseProjectType.WSS_SERVER_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_SERVER_URLNull()
		{
			base[tableEnterpriseProjectType.WSS_SERVER_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWSS_DEFAULT_LANGUAGENull()
		{
			return IsNull(tableEnterpriseProjectType.WSS_DEFAULT_LANGUAGEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWSS_DEFAULT_LANGUAGENull()
		{
			base[tableEnterpriseProjectType.WSS_DEFAULT_LANGUAGEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSYNC_USERS_TO_PROJECT_SITENull()
		{
			return IsNull(tableEnterpriseProjectType.SYNC_USERS_TO_PROJECT_SITEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSYNC_USERS_TO_PROJECT_SITENull()
		{
			base[tableEnterpriseProjectType.SYNC_USERS_TO_PROJECT_SITEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSYNC_TASKS_TO_TASKLISTNull()
		{
			return IsNull(tableEnterpriseProjectType.SYNC_TASKS_TO_TASKLISTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSYNC_TASKS_TO_TASKLISTNull()
		{
			base[tableEnterpriseProjectType.SYNC_TASKS_TO_TASKLISTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypePDPsRow[] GetEnterpriseProjectTypePDPsRows()
		{
			if (base.Table.ChildRelations["FK_EnterpriseProjectType_EnterpriseProjectTypePDPs"] == null)
			{
				return new EnterpriseProjectTypePDPsRow[0];
			}
			return (EnterpriseProjectTypePDPsRow[])GetChildRows(base.Table.ChildRelations["FK_EnterpriseProjectType_EnterpriseProjectTypePDPs"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDepartmentsRow[] GetEnterpriseProjectTypeDepartmentsRows()
		{
			if (base.Table.ChildRelations["EnterpriseProjectType_EnterpriseProjectTypeDepartments"] == null)
			{
				return new EnterpriseProjectTypeDepartmentsRow[0];
			}
			return (EnterpriseProjectTypeDepartmentsRow[])GetChildRows(base.Table.ChildRelations["EnterpriseProjectType_EnterpriseProjectTypeDepartments"]);
		}
	}

	public class EnterpriseProjectTypeDepartmentsRow : DataRow
	{
		private EnterpriseProjectTypeDepartmentsDataTable tableEnterpriseProjectTypeDepartments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENTERPRISE_PROJECT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseProjectTypeDepartments.ENTERPRISE_PROJECT_TYPE_UIDColumn];
			}
			set
			{
				base[tableEnterpriseProjectTypeDepartments.ENTERPRISE_PROJECT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DEPARTMENT_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseProjectTypeDepartments.DEPARTMENT_UIDColumn];
			}
			set
			{
				base[tableEnterpriseProjectTypeDepartments.DEPARTMENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow EnterpriseProjectTypeRow
		{
			get
			{
				return (EnterpriseProjectTypeRow)GetParentRow(base.Table.ParentRelations["EnterpriseProjectType_EnterpriseProjectTypeDepartments"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["EnterpriseProjectType_EnterpriseProjectTypeDepartments"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseProjectTypeDepartmentsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEnterpriseProjectTypeDepartments = (EnterpriseProjectTypeDepartmentsDataTable)base.Table;
		}
	}

	public class EnterpriseProjectTypePDPsRow : DataRow
	{
		private EnterpriseProjectTypePDPsDataTable tableEnterpriseProjectTypePDPs;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENTERPRISE_PROJECT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseProjectTypePDPs.ENTERPRISE_PROJECT_TYPE_UIDColumn];
			}
			set
			{
				base[tableEnterpriseProjectTypePDPs.ENTERPRISE_PROJECT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PDP_UID
		{
			get
			{
				return (Guid)base[tableEnterpriseProjectTypePDPs.PDP_UIDColumn];
			}
			set
			{
				base[tableEnterpriseProjectTypePDPs.PDP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PDP_ID
		{
			get
			{
				return (int)base[tableEnterpriseProjectTypePDPs.PDP_IDColumn];
			}
			set
			{
				base[tableEnterpriseProjectTypePDPs.PDP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PDP_NAME
		{
			get
			{
				try
				{
					return (string)base[tableEnterpriseProjectTypePDPs.PDP_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PDP_NAME' in table 'EnterpriseProjectTypePDPs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEnterpriseProjectTypePDPs.PDP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IS_CREATE_PDP
		{
			get
			{
				return (bool)base[tableEnterpriseProjectTypePDPs.IS_CREATE_PDPColumn];
			}
			set
			{
				base[tableEnterpriseProjectTypePDPs.IS_CREATE_PDPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PDP_POSITION
		{
			get
			{
				return (int)base[tableEnterpriseProjectTypePDPs.PDP_POSITIONColumn];
			}
			set
			{
				base[tableEnterpriseProjectTypePDPs.PDP_POSITIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow EnterpriseProjectTypeRow
		{
			get
			{
				return (EnterpriseProjectTypeRow)GetParentRow(base.Table.ParentRelations["FK_EnterpriseProjectType_EnterpriseProjectTypePDPs"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_EnterpriseProjectType_EnterpriseProjectTypePDPs"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EnterpriseProjectTypePDPsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEnterpriseProjectTypePDPs = (EnterpriseProjectTypePDPsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPDP_NAMENull()
		{
			return IsNull(tableEnterpriseProjectTypePDPs.PDP_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPDP_NAMENull()
		{
			base[tableEnterpriseProjectTypePDPs.PDP_NAMEColumn] = Convert.DBNull;
		}
	}

	public class UpdateProjectWorkflowsRow : DataRow
	{
		private UpdateProjectWorkflowsDataTable tableUpdateProjectWorkflows;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid JOB_UID
		{
			get
			{
				return (Guid)base[tableUpdateProjectWorkflows.JOB_UIDColumn];
			}
			set
			{
				base[tableUpdateProjectWorkflows.JOB_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableUpdateProjectWorkflows.PROJ_UIDColumn];
			}
			set
			{
				base[tableUpdateProjectWorkflows.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENTERPRISE_PROJECT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableUpdateProjectWorkflows.ENTERPRISE_PROJECT_TYPE_UIDColumn];
			}
			set
			{
				base[tableUpdateProjectWorkflows.ENTERPRISE_PROJECT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool SKIP_TO_CURRENT_STAGE
		{
			get
			{
				return (bool)base[tableUpdateProjectWorkflows.SKIP_TO_CURRENT_STAGEColumn];
			}
			set
			{
				base[tableUpdateProjectWorkflows.SKIP_TO_CURRENT_STAGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STAGE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableUpdateProjectWorkflows.STAGE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_UID' in table 'UpdateProjectWorkflows' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableUpdateProjectWorkflows.STAGE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal UpdateProjectWorkflowsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableUpdateProjectWorkflows = (UpdateProjectWorkflowsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_UIDNull()
		{
			return IsNull(tableUpdateProjectWorkflows.STAGE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_UIDNull()
		{
			base[tableUpdateProjectWorkflows.STAGE_UIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WorkflowPhaseRowChangeEvent : EventArgs
	{
		private WorkflowPhaseRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowPhaseRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowPhaseRowChangeEvent(WorkflowPhaseRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WorkflowStageRowChangeEvent : EventArgs
	{
		private WorkflowStageRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageRowChangeEvent(WorkflowStageRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WorkflowStageCustomFieldsRowChangeEvent : EventArgs
	{
		private WorkflowStageCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageCustomFieldsRowChangeEvent(WorkflowStageCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WorkflowStageStrategicImpactRowChangeEvent : EventArgs
	{
		private WorkflowStageStrategicImpactRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageStrategicImpactRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStageStrategicImpactRowChangeEvent(WorkflowStageStrategicImpactRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WorkflowStagePDPsRowChangeEvent : EventArgs
	{
		private WorkflowStagePDPsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStagePDPsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStagePDPsRowChangeEvent(WorkflowStagePDPsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WorkflowInstanceRowChangeEvent : EventArgs
	{
		private WorkflowInstanceRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowInstanceRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowInstanceRowChangeEvent(WorkflowInstanceRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WorkflowAssociationRowChangeEvent : EventArgs
	{
		private WorkflowAssociationRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowAssociationRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowAssociationRowChangeEvent(WorkflowAssociationRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WorkflowStatusRowChangeEvent : EventArgs
	{
		private WorkflowStatusRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStatusRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WorkflowStatusRowChangeEvent(WorkflowStatusRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EnterpriseProjectTypeRowChangeEvent : EventArgs
	{
		private EnterpriseProjectTypeRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeRowChangeEvent(EnterpriseProjectTypeRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EnterpriseProjectTypeDepartmentsRowChangeEvent : EventArgs
	{
		private EnterpriseProjectTypeDepartmentsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDepartmentsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypeDepartmentsRowChangeEvent(EnterpriseProjectTypeDepartmentsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EnterpriseProjectTypePDPsRowChangeEvent : EventArgs
	{
		private EnterpriseProjectTypePDPsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypePDPsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EnterpriseProjectTypePDPsRowChangeEvent(EnterpriseProjectTypePDPsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class UpdateProjectWorkflowsRowChangeEvent : EventArgs
	{
		private UpdateProjectWorkflowsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UpdateProjectWorkflowsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UpdateProjectWorkflowsRowChangeEvent(UpdateProjectWorkflowsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WorkflowPhaseDataTable tableWorkflowPhase;

	private WorkflowStageDataTable tableWorkflowStage;

	private WorkflowStageCustomFieldsDataTable tableWorkflowStageCustomFields;

	private WorkflowStageStrategicImpactDataTable tableWorkflowStageStrategicImpact;

	private WorkflowStagePDPsDataTable tableWorkflowStagePDPs;

	private WorkflowInstanceDataTable tableWorkflowInstance;

	private WorkflowAssociationDataTable tableWorkflowAssociation;

	private WorkflowStatusDataTable tableWorkflowStatus;

	private EnterpriseProjectTypeDataTable tableEnterpriseProjectType;

	private EnterpriseProjectTypeDepartmentsDataTable tableEnterpriseProjectTypeDepartments;

	private EnterpriseProjectTypePDPsDataTable tableEnterpriseProjectTypePDPs;

	private UpdateProjectWorkflowsDataTable tableUpdateProjectWorkflows;

	private DataRelation relationFK_WorkflowPhase_WorkflowStage;

	private DataRelation relationFK_WorkflowStage_WorkflowStageCustomFields;

	private DataRelation relationFK_WorkflowStage_WorkflowStageStrategicImpact;

	private DataRelation relationFK_WorkflowStage_WorkflowStageEDPs;

	private DataRelation relationEnterpriseProjectType_EnterpriseProjectTypeDepartments;

	private DataRelation relationFK_EnterpriseProjectType_EnterpriseProjectTypePDPs;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowPhaseDataTable WorkflowPhase => tableWorkflowPhase;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowStageDataTable WorkflowStage => tableWorkflowStage;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowStageCustomFieldsDataTable WorkflowStageCustomFields => tableWorkflowStageCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowStageStrategicImpactDataTable WorkflowStageStrategicImpact => tableWorkflowStageStrategicImpact;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowStagePDPsDataTable WorkflowStagePDPs => tableWorkflowStagePDPs;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowInstanceDataTable WorkflowInstance => tableWorkflowInstance;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowAssociationDataTable WorkflowAssociation => tableWorkflowAssociation;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowStatusDataTable WorkflowStatus => tableWorkflowStatus;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EnterpriseProjectTypeDataTable EnterpriseProjectType => tableEnterpriseProjectType;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EnterpriseProjectTypeDepartmentsDataTable EnterpriseProjectTypeDepartments => tableEnterpriseProjectTypeDepartments;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public EnterpriseProjectTypePDPsDataTable EnterpriseProjectTypePDPs => tableEnterpriseProjectTypePDPs;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public UpdateProjectWorkflowsDataTable UpdateProjectWorkflows => tableUpdateProjectWorkflows;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WorkflowAssociation, "WORKFLOW_ASSOCIATION_NAME", "WORKFLOW_ASSOCIATION_DESCRIPTION", "WORKFLOW_ASSOCIATION_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(UpdateProjectWorkflows, "ENTERPRISE_PROJECT_TYPE_UID", "JOB_UID", "PROJ_UID", "STAGE_UID", "SKIP_TO_CURRENT_STAGE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EnterpriseProjectTypePDPs, "ENTERPRISE_PROJECT_TYPE_UID", "PDP_ID", "PDP_NAME", "IS_CREATE_PDP", "PDP_POSITION", "PDP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WorkflowInstance, "ENTERPRISE_PROJECT_TYPE_NAME", "ENTERPRISE_PROJECT_TYPE_UID", "WORKFLOW_ERROR", "WORKFLOW_ERROR_RESPONSE_CODE", "WORKFLOW_ENGINE_VERSION", "WORKFLOW_INSTANCE_UID", "WORKFLOW_OWNER", "PROJ_UID", "WORKFLOW_CREATED_DATE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WorkflowPhase, "PHASE_DESCRIPTION", "PHASE_NAME", "PHASE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WorkflowStagePDPs, "PDP_REQUIRES_ATTENTION", "PDP_ID", "PDP_STAGE_DESCRIPTION", "PDP_NAME", "STAGE_UID", "PDP_POSITION", "PDP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EnterpriseProjectTypeDepartments, "ENTERPRISE_PROJECT_TYPE_UID", "DEPARTMENT_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WorkflowStageStrategicImpact, "BEHAVIOR", "STAGE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(EnterpriseProjectType, "ENTERPRISE_PROJECT_TYPE_NAME", "WSTS_SERVER_UID", "PROJ_IDENTIFIER_SEED", "IS_MANAGED_PROJECT", "WSS_SERVER_URL", "WORKFLOW_ASSOCIATION_NAME", "WSS_DEFAULT_LANGUAGE", "ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID", "ENTERPRISE_PROJECT_TYPE_IMAGE_URL", "IS_DEFAULT_PROJECT_TYPE", "ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME", "ENTERPRISE_PROJECT_TYPE_UID", "PROJ_IDENTIFIER_MINDIGIT", "PROJ_IDENTIFIER_POSTFIX", "SYNC_TASKS_TO_TASKLIST", "PROJ_IDENTIFIER_PREFIX", "SYNC_USERS_TO_PROJECT_SITE", "ENTERPRISE_PROJECT_TYPE_ORDER", "WORKFLOW_ASSOCIATION_UID", "AUTO_CREATE_SUBWEBS", "ENTERPRISE_PROJECT_TYPE_DESCRIPTION");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WorkflowStageCustomFields, "REQUIRED", "MD_PROP_NAME", "MD_PROP_UID", "READ_ONLY", "STAGE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WorkflowStatus, "STAGE_STATUS", "CREATED_DATE", "PHASE_UID", "STAGE_ENTRY_DATE", "WORKFLOW_INSTANCE_UID", "PHASE_NAME", "STAGE_ORDER", "SUBMITTED_DATE", "STAGE_UID", "NEXT_STAGE2", "STAGE_INFO", "STAGE_NAME", "MOD_DATE", "PROJ_UID", "STAGE_COMPLETION_DATE", "WORKFLOW_MOD_DATE", "NEXT_STAGE1");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WorkflowStage, "PHASE_NAME", "STAGE_SUBMIT_DESCRIPTION", "STAGE_UID", "PHASE_UID", "CHECKIN_REQUIRED", "STAGE_NAME", "STATUS_PDP_UID", "STAGE_DESCRIPTION");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WorkflowDataSet()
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
	protected WorkflowDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["WorkflowPhase"] != null)
			{
				base.Tables.Add(new WorkflowPhaseDataTable(dataSet.Tables["WorkflowPhase"]));
			}
			if (dataSet.Tables["WorkflowStage"] != null)
			{
				base.Tables.Add(new WorkflowStageDataTable(dataSet.Tables["WorkflowStage"]));
			}
			if (dataSet.Tables["WorkflowStageCustomFields"] != null)
			{
				base.Tables.Add(new WorkflowStageCustomFieldsDataTable(dataSet.Tables["WorkflowStageCustomFields"]));
			}
			if (dataSet.Tables["WorkflowStageStrategicImpact"] != null)
			{
				base.Tables.Add(new WorkflowStageStrategicImpactDataTable(dataSet.Tables["WorkflowStageStrategicImpact"]));
			}
			if (dataSet.Tables["WorkflowStagePDPs"] != null)
			{
				base.Tables.Add(new WorkflowStagePDPsDataTable(dataSet.Tables["WorkflowStagePDPs"]));
			}
			if (dataSet.Tables["WorkflowInstance"] != null)
			{
				base.Tables.Add(new WorkflowInstanceDataTable(dataSet.Tables["WorkflowInstance"]));
			}
			if (dataSet.Tables["WorkflowAssociation"] != null)
			{
				base.Tables.Add(new WorkflowAssociationDataTable(dataSet.Tables["WorkflowAssociation"]));
			}
			if (dataSet.Tables["WorkflowStatus"] != null)
			{
				base.Tables.Add(new WorkflowStatusDataTable(dataSet.Tables["WorkflowStatus"]));
			}
			if (dataSet.Tables["EnterpriseProjectType"] != null)
			{
				base.Tables.Add(new EnterpriseProjectTypeDataTable(dataSet.Tables["EnterpriseProjectType"]));
			}
			if (dataSet.Tables["EnterpriseProjectTypeDepartments"] != null)
			{
				base.Tables.Add(new EnterpriseProjectTypeDepartmentsDataTable(dataSet.Tables["EnterpriseProjectTypeDepartments"]));
			}
			if (dataSet.Tables["EnterpriseProjectTypePDPs"] != null)
			{
				base.Tables.Add(new EnterpriseProjectTypePDPsDataTable(dataSet.Tables["EnterpriseProjectTypePDPs"]));
			}
			if (dataSet.Tables["UpdateProjectWorkflows"] != null)
			{
				base.Tables.Add(new UpdateProjectWorkflowsDataTable(dataSet.Tables["UpdateProjectWorkflows"]));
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
		WorkflowDataSet workflowDataSet = (WorkflowDataSet)base.Clone();
		workflowDataSet.InitVars();
		workflowDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return workflowDataSet;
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
			if (dataSet.Tables["WorkflowPhase"] != null)
			{
				base.Tables.Add(new WorkflowPhaseDataTable(dataSet.Tables["WorkflowPhase"]));
			}
			if (dataSet.Tables["WorkflowStage"] != null)
			{
				base.Tables.Add(new WorkflowStageDataTable(dataSet.Tables["WorkflowStage"]));
			}
			if (dataSet.Tables["WorkflowStageCustomFields"] != null)
			{
				base.Tables.Add(new WorkflowStageCustomFieldsDataTable(dataSet.Tables["WorkflowStageCustomFields"]));
			}
			if (dataSet.Tables["WorkflowStageStrategicImpact"] != null)
			{
				base.Tables.Add(new WorkflowStageStrategicImpactDataTable(dataSet.Tables["WorkflowStageStrategicImpact"]));
			}
			if (dataSet.Tables["WorkflowStagePDPs"] != null)
			{
				base.Tables.Add(new WorkflowStagePDPsDataTable(dataSet.Tables["WorkflowStagePDPs"]));
			}
			if (dataSet.Tables["WorkflowInstance"] != null)
			{
				base.Tables.Add(new WorkflowInstanceDataTable(dataSet.Tables["WorkflowInstance"]));
			}
			if (dataSet.Tables["WorkflowAssociation"] != null)
			{
				base.Tables.Add(new WorkflowAssociationDataTable(dataSet.Tables["WorkflowAssociation"]));
			}
			if (dataSet.Tables["WorkflowStatus"] != null)
			{
				base.Tables.Add(new WorkflowStatusDataTable(dataSet.Tables["WorkflowStatus"]));
			}
			if (dataSet.Tables["EnterpriseProjectType"] != null)
			{
				base.Tables.Add(new EnterpriseProjectTypeDataTable(dataSet.Tables["EnterpriseProjectType"]));
			}
			if (dataSet.Tables["EnterpriseProjectTypeDepartments"] != null)
			{
				base.Tables.Add(new EnterpriseProjectTypeDepartmentsDataTable(dataSet.Tables["EnterpriseProjectTypeDepartments"]));
			}
			if (dataSet.Tables["EnterpriseProjectTypePDPs"] != null)
			{
				base.Tables.Add(new EnterpriseProjectTypePDPsDataTable(dataSet.Tables["EnterpriseProjectTypePDPs"]));
			}
			if (dataSet.Tables["UpdateProjectWorkflows"] != null)
			{
				base.Tables.Add(new UpdateProjectWorkflowsDataTable(dataSet.Tables["UpdateProjectWorkflows"]));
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
		tableWorkflowPhase = (WorkflowPhaseDataTable)base.Tables["WorkflowPhase"];
		if (initTable && tableWorkflowPhase != null)
		{
			tableWorkflowPhase.InitVars();
		}
		tableWorkflowStage = (WorkflowStageDataTable)base.Tables["WorkflowStage"];
		if (initTable && tableWorkflowStage != null)
		{
			tableWorkflowStage.InitVars();
		}
		tableWorkflowStageCustomFields = (WorkflowStageCustomFieldsDataTable)base.Tables["WorkflowStageCustomFields"];
		if (initTable && tableWorkflowStageCustomFields != null)
		{
			tableWorkflowStageCustomFields.InitVars();
		}
		tableWorkflowStageStrategicImpact = (WorkflowStageStrategicImpactDataTable)base.Tables["WorkflowStageStrategicImpact"];
		if (initTable && tableWorkflowStageStrategicImpact != null)
		{
			tableWorkflowStageStrategicImpact.InitVars();
		}
		tableWorkflowStagePDPs = (WorkflowStagePDPsDataTable)base.Tables["WorkflowStagePDPs"];
		if (initTable && tableWorkflowStagePDPs != null)
		{
			tableWorkflowStagePDPs.InitVars();
		}
		tableWorkflowInstance = (WorkflowInstanceDataTable)base.Tables["WorkflowInstance"];
		if (initTable && tableWorkflowInstance != null)
		{
			tableWorkflowInstance.InitVars();
		}
		tableWorkflowAssociation = (WorkflowAssociationDataTable)base.Tables["WorkflowAssociation"];
		if (initTable && tableWorkflowAssociation != null)
		{
			tableWorkflowAssociation.InitVars();
		}
		tableWorkflowStatus = (WorkflowStatusDataTable)base.Tables["WorkflowStatus"];
		if (initTable && tableWorkflowStatus != null)
		{
			tableWorkflowStatus.InitVars();
		}
		tableEnterpriseProjectType = (EnterpriseProjectTypeDataTable)base.Tables["EnterpriseProjectType"];
		if (initTable && tableEnterpriseProjectType != null)
		{
			tableEnterpriseProjectType.InitVars();
		}
		tableEnterpriseProjectTypeDepartments = (EnterpriseProjectTypeDepartmentsDataTable)base.Tables["EnterpriseProjectTypeDepartments"];
		if (initTable && tableEnterpriseProjectTypeDepartments != null)
		{
			tableEnterpriseProjectTypeDepartments.InitVars();
		}
		tableEnterpriseProjectTypePDPs = (EnterpriseProjectTypePDPsDataTable)base.Tables["EnterpriseProjectTypePDPs"];
		if (initTable && tableEnterpriseProjectTypePDPs != null)
		{
			tableEnterpriseProjectTypePDPs.InitVars();
		}
		tableUpdateProjectWorkflows = (UpdateProjectWorkflowsDataTable)base.Tables["UpdateProjectWorkflows"];
		if (initTable && tableUpdateProjectWorkflows != null)
		{
			tableUpdateProjectWorkflows.InitVars();
		}
		relationFK_WorkflowPhase_WorkflowStage = Relations["FK_WorkflowPhase_WorkflowStage"];
		relationFK_WorkflowStage_WorkflowStageCustomFields = Relations["FK_WorkflowStage_WorkflowStageCustomFields"];
		relationFK_WorkflowStage_WorkflowStageStrategicImpact = Relations["FK_WorkflowStage_WorkflowStageStrategicImpact"];
		relationFK_WorkflowStage_WorkflowStageEDPs = Relations["FK_WorkflowStage_WorkflowStageEDPs"];
		relationEnterpriseProjectType_EnterpriseProjectTypeDepartments = Relations["EnterpriseProjectType_EnterpriseProjectTypeDepartments"];
		relationFK_EnterpriseProjectType_EnterpriseProjectTypePDPs = Relations["FK_EnterpriseProjectType_EnterpriseProjectTypePDPs"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "WorkflowDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WorkflowDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWorkflowPhase = new WorkflowPhaseDataTable();
		base.Tables.Add(tableWorkflowPhase);
		tableWorkflowStage = new WorkflowStageDataTable();
		base.Tables.Add(tableWorkflowStage);
		tableWorkflowStageCustomFields = new WorkflowStageCustomFieldsDataTable();
		base.Tables.Add(tableWorkflowStageCustomFields);
		tableWorkflowStageStrategicImpact = new WorkflowStageStrategicImpactDataTable();
		base.Tables.Add(tableWorkflowStageStrategicImpact);
		tableWorkflowStagePDPs = new WorkflowStagePDPsDataTable();
		base.Tables.Add(tableWorkflowStagePDPs);
		tableWorkflowInstance = new WorkflowInstanceDataTable();
		base.Tables.Add(tableWorkflowInstance);
		tableWorkflowAssociation = new WorkflowAssociationDataTable();
		base.Tables.Add(tableWorkflowAssociation);
		tableWorkflowStatus = new WorkflowStatusDataTable();
		base.Tables.Add(tableWorkflowStatus);
		tableEnterpriseProjectType = new EnterpriseProjectTypeDataTable();
		base.Tables.Add(tableEnterpriseProjectType);
		tableEnterpriseProjectTypeDepartments = new EnterpriseProjectTypeDepartmentsDataTable();
		base.Tables.Add(tableEnterpriseProjectTypeDepartments);
		tableEnterpriseProjectTypePDPs = new EnterpriseProjectTypePDPsDataTable();
		base.Tables.Add(tableEnterpriseProjectTypePDPs);
		tableUpdateProjectWorkflows = new UpdateProjectWorkflowsDataTable();
		base.Tables.Add(tableUpdateProjectWorkflows);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_WorkflowPhase_WorkflowStage", new DataColumn[1] { tableWorkflowPhase.PHASE_UIDColumn }, new DataColumn[1] { tableWorkflowStage.PHASE_UIDColumn });
		tableWorkflowStage.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_WorkflowStage_WorkflowStageCustomFields", new DataColumn[1] { tableWorkflowStage.STAGE_UIDColumn }, new DataColumn[1] { tableWorkflowStageCustomFields.STAGE_UIDColumn });
		tableWorkflowStageCustomFields.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_WorkflowStage_WorkflowStageStrategicImpact", new DataColumn[1] { tableWorkflowStage.STAGE_UIDColumn }, new DataColumn[1] { tableWorkflowStageStrategicImpact.STAGE_UIDColumn });
		tableWorkflowStageStrategicImpact.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_WorkflowStage_WorkflowStageEDPs", new DataColumn[1] { tableWorkflowStage.STAGE_UIDColumn }, new DataColumn[1] { tableWorkflowStagePDPs.STAGE_UIDColumn });
		tableWorkflowStagePDPs.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("EnterpriseProjectType_EnterpriseProjectTypeDepartments", new DataColumn[1] { tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_UIDColumn }, new DataColumn[1] { tableEnterpriseProjectTypeDepartments.ENTERPRISE_PROJECT_TYPE_UIDColumn });
		tableEnterpriseProjectTypeDepartments.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		foreignKeyConstraint = new ForeignKeyConstraint("FK_EnterpriseProjectType_EnterpriseProjectTypePDPs", new DataColumn[1] { tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_UIDColumn }, new DataColumn[1] { tableEnterpriseProjectTypePDPs.ENTERPRISE_PROJECT_TYPE_UIDColumn });
		tableEnterpriseProjectTypePDPs.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		relationFK_WorkflowPhase_WorkflowStage = new DataRelation("FK_WorkflowPhase_WorkflowStage", new DataColumn[1] { tableWorkflowPhase.PHASE_UIDColumn }, new DataColumn[1] { tableWorkflowStage.PHASE_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_WorkflowPhase_WorkflowStage);
		relationFK_WorkflowStage_WorkflowStageCustomFields = new DataRelation("FK_WorkflowStage_WorkflowStageCustomFields", new DataColumn[1] { tableWorkflowStage.STAGE_UIDColumn }, new DataColumn[1] { tableWorkflowStageCustomFields.STAGE_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_WorkflowStage_WorkflowStageCustomFields);
		relationFK_WorkflowStage_WorkflowStageStrategicImpact = new DataRelation("FK_WorkflowStage_WorkflowStageStrategicImpact", new DataColumn[1] { tableWorkflowStage.STAGE_UIDColumn }, new DataColumn[1] { tableWorkflowStageStrategicImpact.STAGE_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_WorkflowStage_WorkflowStageStrategicImpact);
		relationFK_WorkflowStage_WorkflowStageEDPs = new DataRelation("FK_WorkflowStage_WorkflowStageEDPs", new DataColumn[1] { tableWorkflowStage.STAGE_UIDColumn }, new DataColumn[1] { tableWorkflowStagePDPs.STAGE_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_WorkflowStage_WorkflowStageEDPs);
		relationEnterpriseProjectType_EnterpriseProjectTypeDepartments = new DataRelation("EnterpriseProjectType_EnterpriseProjectTypeDepartments", new DataColumn[1] { tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_UIDColumn }, new DataColumn[1] { tableEnterpriseProjectTypeDepartments.ENTERPRISE_PROJECT_TYPE_UIDColumn }, createConstraints: false);
		Relations.Add(relationEnterpriseProjectType_EnterpriseProjectTypeDepartments);
		relationFK_EnterpriseProjectType_EnterpriseProjectTypePDPs = new DataRelation("FK_EnterpriseProjectType_EnterpriseProjectTypePDPs", new DataColumn[1] { tableEnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_UIDColumn }, new DataColumn[1] { tableEnterpriseProjectTypePDPs.ENTERPRISE_PROJECT_TYPE_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_EnterpriseProjectType_EnterpriseProjectTypePDPs);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWorkflowPhase()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWorkflowStage()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWorkflowStageCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWorkflowStageStrategicImpact()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWorkflowStagePDPs()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWorkflowInstance()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWorkflowAssociation()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWorkflowStatus()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEnterpriseProjectType()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEnterpriseProjectTypeDepartments()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEnterpriseProjectTypePDPs()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeUpdateProjectWorkflows()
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
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = workflowDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = workflowDataSet.GetSchemaSerializable();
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
