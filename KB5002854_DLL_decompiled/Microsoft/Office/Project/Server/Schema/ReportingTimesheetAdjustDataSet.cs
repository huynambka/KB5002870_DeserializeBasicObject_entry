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
[XmlRoot("ReportingTimesheetAdjustDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingTimesheetAdjustDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetLineDataRowChangeEventHandler(object sender, TimesheetLineDataRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetAdjustActualsDataRowChangeEventHandler(object sender, TimesheetAdjustActualsDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TimesheetLineDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTimesheetLineUID;

		private DataColumn columnTimesheetUID;

		private DataColumn columnProjectUID;

		private DataColumn columnProjectName;

		private DataColumn columnTaskUID;

		private DataColumn columnTaskName;

		private DataColumn columnAssignmentUID;

		private DataColumn columnClassUID;

		private DataColumn columnCreatedDate;

		private DataColumn columnValidationType;

		private DataColumn columnComment;

		private DataColumn columnModifiedDate;

		private DataColumn columnApproverResourceUID;

		private DataColumn columnApproverResourceName;

		private DataColumn columnTimesheetLineStatus;

		private DataColumn columnLastSavedWork;

		private DataColumn columnTaskHierarchy;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineUIDColumn => columnTimesheetLineUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetUIDColumn => columnTimesheetUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectNameColumn => columnProjectName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskNameColumn => columnTaskName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentUIDColumn => columnAssignmentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ClassUIDColumn => columnClassUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CreatedDateColumn => columnCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ValidationTypeColumn => columnValidationType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentColumn => columnComment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModifiedDateColumn => columnModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ApproverResourceUIDColumn => columnApproverResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ApproverResourceNameColumn => columnApproverResourceName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineStatusColumn => columnTimesheetLineStatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LastSavedWorkColumn => columnLastSavedWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskHierarchyColumn => columnTaskHierarchy;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetLineDataRow this[int index] => (TimesheetLineDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetLineDataRowChangeEventHandler TimesheetLineDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetLineDataRowChangeEventHandler TimesheetLineDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetLineDataRowChangeEventHandler TimesheetLineDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetLineDataRowChangeEventHandler TimesheetLineDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetLineDataDataTable()
		{
			base.TableName = "TimesheetLineData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetLineDataDataTable(DataTable table)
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
		protected TimesheetLineDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimesheetLineDataRow(TimesheetLineDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetLineDataRow AddTimesheetLineDataRow(Guid TimesheetLineUID, Guid TimesheetUID, Guid ProjectUID, string ProjectName, Guid TaskUID, string TaskName, Guid AssignmentUID, Guid ClassUID, DateTime CreatedDate, byte ValidationType, string Comment, DateTime ModifiedDate, Guid ApproverResourceUID, string ApproverResourceName, byte TimesheetLineStatus, decimal LastSavedWork, string TaskHierarchy)
		{
			TimesheetLineDataRow timesheetLineDataRow = (TimesheetLineDataRow)NewRow();
			object[] itemArray = new object[17]
			{
				TimesheetLineUID, TimesheetUID, ProjectUID, ProjectName, TaskUID, TaskName, AssignmentUID, ClassUID, CreatedDate, ValidationType,
				Comment, ModifiedDate, ApproverResourceUID, ApproverResourceName, TimesheetLineStatus, LastSavedWork, TaskHierarchy
			};
			timesheetLineDataRow.ItemArray = itemArray;
			base.Rows.Add(timesheetLineDataRow);
			return timesheetLineDataRow;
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
			TimesheetLineDataDataTable timesheetLineDataDataTable = (TimesheetLineDataDataTable)base.Clone();
			timesheetLineDataDataTable.InitVars();
			return timesheetLineDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimesheetLineDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTimesheetLineUID = base.Columns["TimesheetLineUID"];
			columnTimesheetUID = base.Columns["TimesheetUID"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnProjectName = base.Columns["ProjectName"];
			columnTaskUID = base.Columns["TaskUID"];
			columnTaskName = base.Columns["TaskName"];
			columnAssignmentUID = base.Columns["AssignmentUID"];
			columnClassUID = base.Columns["ClassUID"];
			columnCreatedDate = base.Columns["CreatedDate"];
			columnValidationType = base.Columns["ValidationType"];
			columnComment = base.Columns["Comment"];
			columnModifiedDate = base.Columns["ModifiedDate"];
			columnApproverResourceUID = base.Columns["ApproverResourceUID"];
			columnApproverResourceName = base.Columns["ApproverResourceName"];
			columnTimesheetLineStatus = base.Columns["TimesheetLineStatus"];
			columnLastSavedWork = base.Columns["LastSavedWork"];
			columnTaskHierarchy = base.Columns["TaskHierarchy"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTimesheetLineUID = new DataColumn("TimesheetLineUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineUID);
			columnTimesheetUID = new DataColumn("TimesheetUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTimesheetUID);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnProjectName = new DataColumn("ProjectName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectName);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnTaskName = new DataColumn("TaskName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskName);
			columnAssignmentUID = new DataColumn("AssignmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAssignmentUID);
			columnClassUID = new DataColumn("ClassUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnClassUID);
			columnCreatedDate = new DataColumn("CreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCreatedDate);
			columnValidationType = new DataColumn("ValidationType", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnValidationType);
			columnComment = new DataColumn("Comment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComment);
			columnModifiedDate = new DataColumn("ModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnModifiedDate);
			columnApproverResourceUID = new DataColumn("ApproverResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnApproverResourceUID);
			columnApproverResourceName = new DataColumn("ApproverResourceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnApproverResourceName);
			columnTimesheetLineStatus = new DataColumn("TimesheetLineStatus", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineStatus);
			columnLastSavedWork = new DataColumn("LastSavedWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLastSavedWork);
			columnTaskHierarchy = new DataColumn("TaskHierarchy", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskHierarchy);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetLineDataRow NewTimesheetLineDataRow()
		{
			return (TimesheetLineDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimesheetLineDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimesheetLineDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimesheetLineDataRowChanged != null)
			{
				this.TimesheetLineDataRowChanged(this, new TimesheetLineDataRowChangeEvent((TimesheetLineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimesheetLineDataRowChanging != null)
			{
				this.TimesheetLineDataRowChanging(this, new TimesheetLineDataRowChangeEvent((TimesheetLineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimesheetLineDataRowDeleted != null)
			{
				this.TimesheetLineDataRowDeleted(this, new TimesheetLineDataRowChangeEvent((TimesheetLineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimesheetLineDataRowDeleting != null)
			{
				this.TimesheetLineDataRowDeleting(this, new TimesheetLineDataRowChangeEvent((TimesheetLineDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimesheetLineDataRow(TimesheetLineDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTimesheetAdjustDataSet reportingTimesheetAdjustDataSet = new ReportingTimesheetAdjustDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTimesheetAdjustDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetLineDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTimesheetAdjustDataSet.GetSchemaSerializable();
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
	public class TimesheetAdjustActualsDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnAdjustmentUID;

		private DataColumn columnTimesheetLineUID;

		private DataColumn columnTimeByDay;

		private DataColumn columnSubmitterResourceUID;

		private DataColumn columnSubmitterResourceName;

		private DataColumn columnCreatedDate;

		private DataColumn columnTimesheetLineModifiedDate;

		private DataColumn columnActualWorkBillableAdd;

		private DataColumn columnActualWorkNonBillableAdd;

		private DataColumn columnActualOvertimeWorkBillableAdd;

		private DataColumn columnActualOvertimeWorkNonBillableAdd;

		private DataColumn columnActualPlannedWorkAdd;

		private DataColumn columnActualWorkBillableDel;

		private DataColumn columnActualWorkNonBillableDel;

		private DataColumn columnActualOvertimeWorkBillableDel;

		private DataColumn columnActualOvertimeWorkNonBillableDel;

		private DataColumn columnActualPlannedWorkDel;

		private DataColumn columnTimeByDay_DayOfWeek;

		private DataColumn columnTimeByDay_DayOfMonth;

		private DataColumn columnComment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AdjustmentUIDColumn => columnAdjustmentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineUIDColumn => columnTimesheetLineUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimeByDayColumn => columnTimeByDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SubmitterResourceUIDColumn => columnSubmitterResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SubmitterResourceNameColumn => columnSubmitterResourceName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CreatedDateColumn => columnCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineModifiedDateColumn => columnTimesheetLineModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkBillableAddColumn => columnActualWorkBillableAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkNonBillableAddColumn => columnActualWorkNonBillableAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkBillableAddColumn => columnActualOvertimeWorkBillableAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkNonBillableAddColumn => columnActualOvertimeWorkNonBillableAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualPlannedWorkAddColumn => columnActualPlannedWorkAdd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkBillableDelColumn => columnActualWorkBillableDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkNonBillableDelColumn => columnActualWorkNonBillableDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkBillableDelColumn => columnActualOvertimeWorkBillableDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkNonBillableDelColumn => columnActualOvertimeWorkNonBillableDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualPlannedWorkDelColumn => columnActualPlannedWorkDel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimeByDay_DayOfWeekColumn => columnTimeByDay_DayOfWeek;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimeByDay_DayOfMonthColumn => columnTimeByDay_DayOfMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentColumn => columnComment;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustActualsDataRow this[int index] => (TimesheetAdjustActualsDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetAdjustActualsDataRowChangeEventHandler TimesheetAdjustActualsDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetAdjustActualsDataRowChangeEventHandler TimesheetAdjustActualsDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetAdjustActualsDataRowChangeEventHandler TimesheetAdjustActualsDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetAdjustActualsDataRowChangeEventHandler TimesheetAdjustActualsDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustActualsDataDataTable()
		{
			base.TableName = "TimesheetAdjustActualsData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetAdjustActualsDataDataTable(DataTable table)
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
		protected TimesheetAdjustActualsDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimesheetAdjustActualsDataRow(TimesheetAdjustActualsDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustActualsDataRow AddTimesheetAdjustActualsDataRow(Guid AdjustmentUID, Guid TimesheetLineUID, DateTime TimeByDay, Guid SubmitterResourceUID, string SubmitterResourceName, DateTime CreatedDate, DateTime TimesheetLineModifiedDate, decimal ActualWorkBillableAdd, decimal ActualWorkNonBillableAdd, decimal ActualOvertimeWorkBillableAdd, decimal ActualOvertimeWorkNonBillableAdd, decimal ActualPlannedWorkAdd, decimal ActualWorkBillableDel, decimal ActualWorkNonBillableDel, decimal ActualOvertimeWorkBillableDel, decimal ActualOvertimeWorkNonBillableDel, decimal ActualPlannedWorkDel, int TimeByDay_DayOfWeek, int TimeByDay_DayOfMonth, string Comment)
		{
			TimesheetAdjustActualsDataRow timesheetAdjustActualsDataRow = (TimesheetAdjustActualsDataRow)NewRow();
			object[] itemArray = new object[20]
			{
				AdjustmentUID, TimesheetLineUID, TimeByDay, SubmitterResourceUID, SubmitterResourceName, CreatedDate, TimesheetLineModifiedDate, ActualWorkBillableAdd, ActualWorkNonBillableAdd, ActualOvertimeWorkBillableAdd,
				ActualOvertimeWorkNonBillableAdd, ActualPlannedWorkAdd, ActualWorkBillableDel, ActualWorkNonBillableDel, ActualOvertimeWorkBillableDel, ActualOvertimeWorkNonBillableDel, ActualPlannedWorkDel, TimeByDay_DayOfWeek, TimeByDay_DayOfMonth, Comment
			};
			timesheetAdjustActualsDataRow.ItemArray = itemArray;
			base.Rows.Add(timesheetAdjustActualsDataRow);
			return timesheetAdjustActualsDataRow;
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
			TimesheetAdjustActualsDataDataTable timesheetAdjustActualsDataDataTable = (TimesheetAdjustActualsDataDataTable)base.Clone();
			timesheetAdjustActualsDataDataTable.InitVars();
			return timesheetAdjustActualsDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimesheetAdjustActualsDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnAdjustmentUID = base.Columns["AdjustmentUID"];
			columnTimesheetLineUID = base.Columns["TimesheetLineUID"];
			columnTimeByDay = base.Columns["TimeByDay"];
			columnSubmitterResourceUID = base.Columns["SubmitterResourceUID"];
			columnSubmitterResourceName = base.Columns["SubmitterResourceName"];
			columnCreatedDate = base.Columns["CreatedDate"];
			columnTimesheetLineModifiedDate = base.Columns["TimesheetLineModifiedDate"];
			columnActualWorkBillableAdd = base.Columns["ActualWorkBillableAdd"];
			columnActualWorkNonBillableAdd = base.Columns["ActualWorkNonBillableAdd"];
			columnActualOvertimeWorkBillableAdd = base.Columns["ActualOvertimeWorkBillableAdd"];
			columnActualOvertimeWorkNonBillableAdd = base.Columns["ActualOvertimeWorkNonBillableAdd"];
			columnActualPlannedWorkAdd = base.Columns["ActualPlannedWorkAdd"];
			columnActualWorkBillableDel = base.Columns["ActualWorkBillableDel"];
			columnActualWorkNonBillableDel = base.Columns["ActualWorkNonBillableDel"];
			columnActualOvertimeWorkBillableDel = base.Columns["ActualOvertimeWorkBillableDel"];
			columnActualOvertimeWorkNonBillableDel = base.Columns["ActualOvertimeWorkNonBillableDel"];
			columnActualPlannedWorkDel = base.Columns["ActualPlannedWorkDel"];
			columnTimeByDay_DayOfWeek = base.Columns["TimeByDay_DayOfWeek"];
			columnTimeByDay_DayOfMonth = base.Columns["TimeByDay_DayOfMonth"];
			columnComment = base.Columns["Comment"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnAdjustmentUID = new DataColumn("AdjustmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAdjustmentUID);
			columnTimesheetLineUID = new DataColumn("TimesheetLineUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineUID);
			columnTimeByDay = new DataColumn("TimeByDay", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimeByDay);
			columnSubmitterResourceUID = new DataColumn("SubmitterResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSubmitterResourceUID);
			columnSubmitterResourceName = new DataColumn("SubmitterResourceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSubmitterResourceName);
			columnCreatedDate = new DataColumn("CreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCreatedDate);
			columnTimesheetLineModifiedDate = new DataColumn("TimesheetLineModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineModifiedDate);
			columnActualWorkBillableAdd = new DataColumn("ActualWorkBillableAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkBillableAdd);
			columnActualWorkNonBillableAdd = new DataColumn("ActualWorkNonBillableAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkNonBillableAdd);
			columnActualOvertimeWorkBillableAdd = new DataColumn("ActualOvertimeWorkBillableAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkBillableAdd);
			columnActualOvertimeWorkNonBillableAdd = new DataColumn("ActualOvertimeWorkNonBillableAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkNonBillableAdd);
			columnActualPlannedWorkAdd = new DataColumn("ActualPlannedWorkAdd", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualPlannedWorkAdd);
			columnActualWorkBillableDel = new DataColumn("ActualWorkBillableDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkBillableDel);
			columnActualWorkNonBillableDel = new DataColumn("ActualWorkNonBillableDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkNonBillableDel);
			columnActualOvertimeWorkBillableDel = new DataColumn("ActualOvertimeWorkBillableDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkBillableDel);
			columnActualOvertimeWorkNonBillableDel = new DataColumn("ActualOvertimeWorkNonBillableDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkNonBillableDel);
			columnActualPlannedWorkDel = new DataColumn("ActualPlannedWorkDel", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualPlannedWorkDel);
			columnTimeByDay_DayOfWeek = new DataColumn("TimeByDay_DayOfWeek", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTimeByDay_DayOfWeek);
			columnTimeByDay_DayOfMonth = new DataColumn("TimeByDay_DayOfMonth", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTimeByDay_DayOfMonth);
			columnComment = new DataColumn("Comment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComment);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustActualsDataRow NewTimesheetAdjustActualsDataRow()
		{
			return (TimesheetAdjustActualsDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimesheetAdjustActualsDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimesheetAdjustActualsDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimesheetAdjustActualsDataRowChanged != null)
			{
				this.TimesheetAdjustActualsDataRowChanged(this, new TimesheetAdjustActualsDataRowChangeEvent((TimesheetAdjustActualsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimesheetAdjustActualsDataRowChanging != null)
			{
				this.TimesheetAdjustActualsDataRowChanging(this, new TimesheetAdjustActualsDataRowChangeEvent((TimesheetAdjustActualsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimesheetAdjustActualsDataRowDeleted != null)
			{
				this.TimesheetAdjustActualsDataRowDeleted(this, new TimesheetAdjustActualsDataRowChangeEvent((TimesheetAdjustActualsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimesheetAdjustActualsDataRowDeleting != null)
			{
				this.TimesheetAdjustActualsDataRowDeleting(this, new TimesheetAdjustActualsDataRowChangeEvent((TimesheetAdjustActualsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimesheetAdjustActualsDataRow(TimesheetAdjustActualsDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTimesheetAdjustDataSet reportingTimesheetAdjustDataSet = new ReportingTimesheetAdjustDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTimesheetAdjustDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetAdjustActualsDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTimesheetAdjustDataSet.GetSchemaSerializable();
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

	public class TimesheetLineDataRow : DataRow
	{
		private TimesheetLineDataDataTable tableTimesheetLineData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TimesheetLineUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetLineData.TimesheetLineUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineUID' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.TimesheetLineUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TimesheetUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetLineData.TimesheetUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetUID' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.TimesheetUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetLineData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetLineData.ProjectNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectName' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.ProjectNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TaskUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetLineData.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.TaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetLineData.TaskNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskName' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.TaskNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AssignmentUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetLineData.AssignmentUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentUID' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.AssignmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ClassUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetLineData.ClassUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ClassUID' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.ClassUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheetLineData.CreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CreatedDate' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.CreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ValidationType
		{
			get
			{
				try
				{
					return (byte)base[tableTimesheetLineData.ValidationTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ValidationType' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.ValidationTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Comment
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetLineData.CommentColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Comment' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.CommentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheetLineData.ModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ModifiedDate' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.ModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ApproverResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetLineData.ApproverResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ApproverResourceUID' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.ApproverResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ApproverResourceName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetLineData.ApproverResourceNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ApproverResourceName' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.ApproverResourceNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TimesheetLineStatus
		{
			get
			{
				try
				{
					return (byte)base[tableTimesheetLineData.TimesheetLineStatusColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineStatus' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.TimesheetLineStatusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal LastSavedWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetLineData.LastSavedWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LastSavedWork' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.LastSavedWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskHierarchy
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetLineData.TaskHierarchyColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskHierarchy' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.TaskHierarchyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetLineDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimesheetLineData = (TimesheetLineDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineUIDNull()
		{
			return IsNull(tableTimesheetLineData.TimesheetLineUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineUIDNull()
		{
			base[tableTimesheetLineData.TimesheetLineUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetUIDNull()
		{
			return IsNull(tableTimesheetLineData.TimesheetUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetUIDNull()
		{
			base[tableTimesheetLineData.TimesheetUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableTimesheetLineData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableTimesheetLineData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectNameNull()
		{
			return IsNull(tableTimesheetLineData.ProjectNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectNameNull()
		{
			base[tableTimesheetLineData.ProjectNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableTimesheetLineData.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableTimesheetLineData.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskNameNull()
		{
			return IsNull(tableTimesheetLineData.TaskNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskNameNull()
		{
			base[tableTimesheetLineData.TaskNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentUIDNull()
		{
			return IsNull(tableTimesheetLineData.AssignmentUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentUIDNull()
		{
			base[tableTimesheetLineData.AssignmentUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsClassUIDNull()
		{
			return IsNull(tableTimesheetLineData.ClassUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetClassUIDNull()
		{
			base[tableTimesheetLineData.ClassUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCreatedDateNull()
		{
			return IsNull(tableTimesheetLineData.CreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCreatedDateNull()
		{
			base[tableTimesheetLineData.CreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsValidationTypeNull()
		{
			return IsNull(tableTimesheetLineData.ValidationTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetValidationTypeNull()
		{
			base[tableTimesheetLineData.ValidationTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCommentNull()
		{
			return IsNull(tableTimesheetLineData.CommentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCommentNull()
		{
			base[tableTimesheetLineData.CommentColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsModifiedDateNull()
		{
			return IsNull(tableTimesheetLineData.ModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetModifiedDateNull()
		{
			base[tableTimesheetLineData.ModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsApproverResourceUIDNull()
		{
			return IsNull(tableTimesheetLineData.ApproverResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetApproverResourceUIDNull()
		{
			base[tableTimesheetLineData.ApproverResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsApproverResourceNameNull()
		{
			return IsNull(tableTimesheetLineData.ApproverResourceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetApproverResourceNameNull()
		{
			base[tableTimesheetLineData.ApproverResourceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineStatusNull()
		{
			return IsNull(tableTimesheetLineData.TimesheetLineStatusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineStatusNull()
		{
			base[tableTimesheetLineData.TimesheetLineStatusColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLastSavedWorkNull()
		{
			return IsNull(tableTimesheetLineData.LastSavedWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLastSavedWorkNull()
		{
			base[tableTimesheetLineData.LastSavedWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskHierarchyNull()
		{
			return IsNull(tableTimesheetLineData.TaskHierarchyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskHierarchyNull()
		{
			base[tableTimesheetLineData.TaskHierarchyColumn] = Convert.DBNull;
		}
	}

	public class TimesheetAdjustActualsDataRow : DataRow
	{
		private TimesheetAdjustActualsDataDataTable tableTimesheetAdjustActualsData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AdjustmentUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetAdjustActualsData.AdjustmentUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AdjustmentUID' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.AdjustmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TimesheetLineUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetAdjustActualsData.TimesheetLineUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineUID' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.TimesheetLineUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TimeByDay
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheetAdjustActualsData.TimeByDayColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimeByDay' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.TimeByDayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SubmitterResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetAdjustActualsData.SubmitterResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SubmitterResourceUID' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.SubmitterResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SubmitterResourceName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetAdjustActualsData.SubmitterResourceNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SubmitterResourceName' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.SubmitterResourceNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheetAdjustActualsData.CreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CreatedDate' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.CreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TimesheetLineModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTimesheetAdjustActualsData.TimesheetLineModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineModifiedDate' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.TimesheetLineModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkBillableAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualWorkBillableAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkBillableAdd' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualWorkBillableAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkNonBillableAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualWorkNonBillableAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkNonBillableAdd' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualWorkNonBillableAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkBillableAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualOvertimeWorkBillableAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkBillableAdd' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualOvertimeWorkBillableAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkNonBillableAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualOvertimeWorkNonBillableAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkNonBillableAdd' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualOvertimeWorkNonBillableAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualPlannedWorkAdd
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualPlannedWorkAddColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualPlannedWorkAdd' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualPlannedWorkAddColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkBillableDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualWorkBillableDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkBillableDel' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualWorkBillableDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkNonBillableDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualWorkNonBillableDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkNonBillableDel' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualWorkNonBillableDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkBillableDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualOvertimeWorkBillableDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkBillableDel' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualOvertimeWorkBillableDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkNonBillableDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualOvertimeWorkNonBillableDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkNonBillableDel' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualOvertimeWorkNonBillableDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualPlannedWorkDel
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetAdjustActualsData.ActualPlannedWorkDelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualPlannedWorkDel' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.ActualPlannedWorkDelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TimeByDay_DayOfWeek
		{
			get
			{
				try
				{
					return (int)base[tableTimesheetAdjustActualsData.TimeByDay_DayOfWeekColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimeByDay_DayOfWeek' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.TimeByDay_DayOfWeekColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TimeByDay_DayOfMonth
		{
			get
			{
				try
				{
					return (int)base[tableTimesheetAdjustActualsData.TimeByDay_DayOfMonthColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimeByDay_DayOfMonth' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.TimeByDay_DayOfMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Comment
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetAdjustActualsData.CommentColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Comment' in table 'TimesheetAdjustActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetAdjustActualsData.CommentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetAdjustActualsDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimesheetAdjustActualsData = (TimesheetAdjustActualsDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAdjustmentUIDNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.AdjustmentUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAdjustmentUIDNull()
		{
			base[tableTimesheetAdjustActualsData.AdjustmentUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineUIDNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.TimesheetLineUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineUIDNull()
		{
			base[tableTimesheetAdjustActualsData.TimesheetLineUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimeByDayNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.TimeByDayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimeByDayNull()
		{
			base[tableTimesheetAdjustActualsData.TimeByDayColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSubmitterResourceUIDNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.SubmitterResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSubmitterResourceUIDNull()
		{
			base[tableTimesheetAdjustActualsData.SubmitterResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSubmitterResourceNameNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.SubmitterResourceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSubmitterResourceNameNull()
		{
			base[tableTimesheetAdjustActualsData.SubmitterResourceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCreatedDateNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.CreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCreatedDateNull()
		{
			base[tableTimesheetAdjustActualsData.CreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineModifiedDateNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.TimesheetLineModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineModifiedDateNull()
		{
			base[tableTimesheetAdjustActualsData.TimesheetLineModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkBillableAddNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualWorkBillableAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkBillableAddNull()
		{
			base[tableTimesheetAdjustActualsData.ActualWorkBillableAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkNonBillableAddNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualWorkNonBillableAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkNonBillableAddNull()
		{
			base[tableTimesheetAdjustActualsData.ActualWorkNonBillableAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkBillableAddNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualOvertimeWorkBillableAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkBillableAddNull()
		{
			base[tableTimesheetAdjustActualsData.ActualOvertimeWorkBillableAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkNonBillableAddNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualOvertimeWorkNonBillableAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkNonBillableAddNull()
		{
			base[tableTimesheetAdjustActualsData.ActualOvertimeWorkNonBillableAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualPlannedWorkAddNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualPlannedWorkAddColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualPlannedWorkAddNull()
		{
			base[tableTimesheetAdjustActualsData.ActualPlannedWorkAddColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkBillableDelNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualWorkBillableDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkBillableDelNull()
		{
			base[tableTimesheetAdjustActualsData.ActualWorkBillableDelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkNonBillableDelNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualWorkNonBillableDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkNonBillableDelNull()
		{
			base[tableTimesheetAdjustActualsData.ActualWorkNonBillableDelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkBillableDelNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualOvertimeWorkBillableDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkBillableDelNull()
		{
			base[tableTimesheetAdjustActualsData.ActualOvertimeWorkBillableDelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkNonBillableDelNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualOvertimeWorkNonBillableDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkNonBillableDelNull()
		{
			base[tableTimesheetAdjustActualsData.ActualOvertimeWorkNonBillableDelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualPlannedWorkDelNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.ActualPlannedWorkDelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualPlannedWorkDelNull()
		{
			base[tableTimesheetAdjustActualsData.ActualPlannedWorkDelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimeByDay_DayOfWeekNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.TimeByDay_DayOfWeekColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimeByDay_DayOfWeekNull()
		{
			base[tableTimesheetAdjustActualsData.TimeByDay_DayOfWeekColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimeByDay_DayOfMonthNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.TimeByDay_DayOfMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimeByDay_DayOfMonthNull()
		{
			base[tableTimesheetAdjustActualsData.TimeByDay_DayOfMonthColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCommentNull()
		{
			return IsNull(tableTimesheetAdjustActualsData.CommentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCommentNull()
		{
			base[tableTimesheetAdjustActualsData.CommentColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TimesheetLineDataRowChangeEvent : EventArgs
	{
		private TimesheetLineDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetLineDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetLineDataRowChangeEvent(TimesheetLineDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TimesheetAdjustActualsDataRowChangeEvent : EventArgs
	{
		private TimesheetAdjustActualsDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustActualsDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetAdjustActualsDataRowChangeEvent(TimesheetAdjustActualsDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TimesheetLineDataDataTable tableTimesheetLineData;

	private TimesheetAdjustActualsDataDataTable tableTimesheetAdjustActualsData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetLineDataDataTable TimesheetLineData => tableTimesheetLineData;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetAdjustActualsDataDataTable TimesheetAdjustActualsData => tableTimesheetAdjustActualsData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimesheetLineData, "ModifiedDate", "TimesheetUID", "TaskUID", "ProjectUID", "TaskHierarchy", "ApproverResourceUID", "TimesheetLineStatus", "ValidationType", "ClassUID", "ApproverResourceName", "ProjectName", "Comment", "LastSavedWork", "CreatedDate", "AssignmentUID", "TaskName", "TimesheetLineUID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimesheetAdjustActualsData, "TimeByDay_DayOfMonth", "ActualWorkBillableDel", "ActualOvertimeWorkNonBillableAdd", "SubmitterResourceName", "ActualWorkBillableAdd", "SubmitterResourceUID", "ActualOvertimeWorkNonBillableDel", "ActualWorkNonBillableAdd", "Comment", "TimeByDay_DayOfWeek", "TimesheetLineModifiedDate", "ActualPlannedWorkAdd", "ActualOvertimeWorkBillableDel", "CreatedDate", "AdjustmentUID", "TimeByDay", "ActualPlannedWorkDel", "TimesheetLineUID", "ActualOvertimeWorkBillableAdd", "ActualWorkNonBillableDel");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingTimesheetAdjustDataSet()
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
	protected ReportingTimesheetAdjustDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["TimesheetLineData"] != null)
			{
				base.Tables.Add(new TimesheetLineDataDataTable(dataSet.Tables["TimesheetLineData"]));
			}
			if (dataSet.Tables["TimesheetAdjustActualsData"] != null)
			{
				base.Tables.Add(new TimesheetAdjustActualsDataDataTable(dataSet.Tables["TimesheetAdjustActualsData"]));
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
		ReportingTimesheetAdjustDataSet reportingTimesheetAdjustDataSet = (ReportingTimesheetAdjustDataSet)base.Clone();
		reportingTimesheetAdjustDataSet.InitVars();
		reportingTimesheetAdjustDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingTimesheetAdjustDataSet;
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
			if (dataSet.Tables["TimesheetLineData"] != null)
			{
				base.Tables.Add(new TimesheetLineDataDataTable(dataSet.Tables["TimesheetLineData"]));
			}
			if (dataSet.Tables["TimesheetAdjustActualsData"] != null)
			{
				base.Tables.Add(new TimesheetAdjustActualsDataDataTable(dataSet.Tables["TimesheetAdjustActualsData"]));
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
		tableTimesheetLineData = (TimesheetLineDataDataTable)base.Tables["TimesheetLineData"];
		if (initTable && tableTimesheetLineData != null)
		{
			tableTimesheetLineData.InitVars();
		}
		tableTimesheetAdjustActualsData = (TimesheetAdjustActualsDataDataTable)base.Tables["TimesheetAdjustActualsData"];
		if (initTable && tableTimesheetAdjustActualsData != null)
		{
			tableTimesheetAdjustActualsData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingTimesheetAdjustDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingTimesheetAdjustDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTimesheetLineData = new TimesheetLineDataDataTable();
		base.Tables.Add(tableTimesheetLineData);
		tableTimesheetAdjustActualsData = new TimesheetAdjustActualsDataDataTable();
		base.Tables.Add(tableTimesheetAdjustActualsData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheetLineData()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheetAdjustActualsData()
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
		ReportingTimesheetAdjustDataSet reportingTimesheetAdjustDataSet = new ReportingTimesheetAdjustDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingTimesheetAdjustDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingTimesheetAdjustDataSet.GetSchemaSerializable();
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
