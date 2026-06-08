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
[XmlRoot("ReportingTimesheetSaveDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingTimesheetSaveDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetDataRowChangeEventHandler(object sender, TimesheetDataRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetLineDataRowChangeEventHandler(object sender, TimesheetLineDataRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetActualsDataRowChangeEventHandler(object sender, TimesheetActualsDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TimesheetDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTimesheetUID;

		private DataColumn columnTimesheetName;

		private DataColumn columnCreatedDate;

		private DataColumn columnModifiedDate;

		private DataColumn columnOwnerResourceUID;

		private DataColumn columnOwnerResourceName;

		private DataColumn columnLastStatusChangeResourceUID;

		private DataColumn columnLastStatusChangeResourceName;

		private DataColumn columnPeriodUID;

		private DataColumn columnComment;

		private DataColumn columnTimesheetStatusID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetUIDColumn => columnTimesheetUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetNameColumn => columnTimesheetName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CreatedDateColumn => columnCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModifiedDateColumn => columnModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OwnerResourceUIDColumn => columnOwnerResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OwnerResourceNameColumn => columnOwnerResourceName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LastStatusChangeResourceUIDColumn => columnLastStatusChangeResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LastStatusChangeResourceNameColumn => columnLastStatusChangeResourceName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PeriodUIDColumn => columnPeriodUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentColumn => columnComment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetStatusIDColumn => columnTimesheetStatusID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetDataRow this[int index] => (TimesheetDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetDataRowChangeEventHandler TimesheetDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetDataRowChangeEventHandler TimesheetDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetDataRowChangeEventHandler TimesheetDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetDataRowChangeEventHandler TimesheetDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetDataDataTable()
		{
			base.TableName = "TimesheetData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetDataDataTable(DataTable table)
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
		protected TimesheetDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimesheetDataRow(TimesheetDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetDataRow AddTimesheetDataRow(Guid TimesheetUID, string TimesheetName, DateTime CreatedDate, DateTime ModifiedDate, Guid OwnerResourceUID, string OwnerResourceName, Guid LastStatusChangeResourceUID, string LastStatusChangeResourceName, Guid PeriodUID, string Comment, byte TimesheetStatusID)
		{
			TimesheetDataRow timesheetDataRow = (TimesheetDataRow)NewRow();
			object[] itemArray = new object[11]
			{
				TimesheetUID, TimesheetName, CreatedDate, ModifiedDate, OwnerResourceUID, OwnerResourceName, LastStatusChangeResourceUID, LastStatusChangeResourceName, PeriodUID, Comment,
				TimesheetStatusID
			};
			timesheetDataRow.ItemArray = itemArray;
			base.Rows.Add(timesheetDataRow);
			return timesheetDataRow;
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
			TimesheetDataDataTable timesheetDataDataTable = (TimesheetDataDataTable)base.Clone();
			timesheetDataDataTable.InitVars();
			return timesheetDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimesheetDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTimesheetUID = base.Columns["TimesheetUID"];
			columnTimesheetName = base.Columns["TimesheetName"];
			columnCreatedDate = base.Columns["CreatedDate"];
			columnModifiedDate = base.Columns["ModifiedDate"];
			columnOwnerResourceUID = base.Columns["OwnerResourceUID"];
			columnOwnerResourceName = base.Columns["OwnerResourceName"];
			columnLastStatusChangeResourceUID = base.Columns["LastStatusChangeResourceUID"];
			columnLastStatusChangeResourceName = base.Columns["LastStatusChangeResourceName"];
			columnPeriodUID = base.Columns["PeriodUID"];
			columnComment = base.Columns["Comment"];
			columnTimesheetStatusID = base.Columns["TimesheetStatusID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTimesheetUID = new DataColumn("TimesheetUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTimesheetUID);
			columnTimesheetName = new DataColumn("TimesheetName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTimesheetName);
			columnCreatedDate = new DataColumn("CreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCreatedDate);
			columnModifiedDate = new DataColumn("ModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnModifiedDate);
			columnOwnerResourceUID = new DataColumn("OwnerResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnOwnerResourceUID);
			columnOwnerResourceName = new DataColumn("OwnerResourceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnOwnerResourceName);
			columnLastStatusChangeResourceUID = new DataColumn("LastStatusChangeResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLastStatusChangeResourceUID);
			columnLastStatusChangeResourceName = new DataColumn("LastStatusChangeResourceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLastStatusChangeResourceName);
			columnPeriodUID = new DataColumn("PeriodUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPeriodUID);
			columnComment = new DataColumn("Comment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComment);
			columnTimesheetStatusID = new DataColumn("TimesheetStatusID", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTimesheetStatusID);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetDataRow NewTimesheetDataRow()
		{
			return (TimesheetDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimesheetDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimesheetDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimesheetDataRowChanged != null)
			{
				this.TimesheetDataRowChanged(this, new TimesheetDataRowChangeEvent((TimesheetDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimesheetDataRowChanging != null)
			{
				this.TimesheetDataRowChanging(this, new TimesheetDataRowChangeEvent((TimesheetDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimesheetDataRowDeleted != null)
			{
				this.TimesheetDataRowDeleted(this, new TimesheetDataRowChangeEvent((TimesheetDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimesheetDataRowDeleting != null)
			{
				this.TimesheetDataRowDeleting(this, new TimesheetDataRowChangeEvent((TimesheetDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimesheetDataRow(TimesheetDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTimesheetSaveDataSet reportingTimesheetSaveDataSet = new ReportingTimesheetSaveDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTimesheetSaveDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTimesheetSaveDataSet.GetSchemaSerializable();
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

		private DataColumn columnValidationType;

		private DataColumn columnComment;

		private DataColumn columnCreatedDate;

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
		public DataColumn ValidationTypeColumn => columnValidationType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentColumn => columnComment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CreatedDateColumn => columnCreatedDate;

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
		public TimesheetLineDataRow AddTimesheetLineDataRow(Guid TimesheetLineUID, Guid TimesheetUID, Guid ProjectUID, string ProjectName, Guid TaskUID, string TaskName, Guid AssignmentUID, Guid ClassUID, byte ValidationType, string Comment, DateTime CreatedDate, DateTime ModifiedDate, Guid ApproverResourceUID, string ApproverResourceName, byte TimesheetLineStatus, decimal LastSavedWork, string TaskHierarchy)
		{
			TimesheetLineDataRow timesheetLineDataRow = (TimesheetLineDataRow)NewRow();
			object[] itemArray = new object[17]
			{
				TimesheetLineUID, TimesheetUID, ProjectUID, ProjectName, TaskUID, TaskName, AssignmentUID, ClassUID, ValidationType, Comment,
				CreatedDate, ModifiedDate, ApproverResourceUID, ApproverResourceName, TimesheetLineStatus, LastSavedWork, TaskHierarchy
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
			columnValidationType = base.Columns["ValidationType"];
			columnComment = base.Columns["Comment"];
			columnCreatedDate = base.Columns["CreatedDate"];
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
			columnValidationType = new DataColumn("ValidationType", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnValidationType);
			columnComment = new DataColumn("Comment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComment);
			columnCreatedDate = new DataColumn("CreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCreatedDate);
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
			ReportingTimesheetSaveDataSet reportingTimesheetSaveDataSet = new ReportingTimesheetSaveDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTimesheetSaveDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetLineDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTimesheetSaveDataSet.GetSchemaSerializable();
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
	public class TimesheetActualsDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTimesheetLineUID;

		private DataColumn columnTimeByDay;

		private DataColumn columnSubmitterResourceUID;

		private DataColumn columnSubmitterResourceName;

		private DataColumn columnCreatedDate;

		private DataColumn columnAdjustmentUID;

		private DataColumn columnActualWorkBillable;

		private DataColumn columnActualWorkNonBillable;

		private DataColumn columnActualOvertimeWorkBillable;

		private DataColumn columnActualOvertimeWorkNonBillable;

		private DataColumn columnPlannedWork;

		private DataColumn columnComment;

		private DataColumn columnTimesheetLineModifiedDate;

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
		public DataColumn AdjustmentUIDColumn => columnAdjustmentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkBillableColumn => columnActualWorkBillable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualWorkNonBillableColumn => columnActualWorkNonBillable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkBillableColumn => columnActualOvertimeWorkBillable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ActualOvertimeWorkNonBillableColumn => columnActualOvertimeWorkNonBillable;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannedWorkColumn => columnPlannedWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentColumn => columnComment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TimesheetLineModifiedDateColumn => columnTimesheetLineModifiedDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualsDataRow this[int index] => (TimesheetActualsDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetActualsDataRowChangeEventHandler TimesheetActualsDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetActualsDataRowChangeEventHandler TimesheetActualsDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetActualsDataRowChangeEventHandler TimesheetActualsDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TimesheetActualsDataRowChangeEventHandler TimesheetActualsDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualsDataDataTable()
		{
			base.TableName = "TimesheetActualsData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetActualsDataDataTable(DataTable table)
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
		protected TimesheetActualsDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTimesheetActualsDataRow(TimesheetActualsDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualsDataRow AddTimesheetActualsDataRow(Guid TimesheetLineUID, DateTime TimeByDay, Guid SubmitterResourceUID, string SubmitterResourceName, DateTime CreatedDate, Guid AdjustmentUID, decimal ActualWorkBillable, decimal ActualWorkNonBillable, decimal ActualOvertimeWorkBillable, decimal ActualOvertimeWorkNonBillable, decimal PlannedWork, string Comment, DateTime TimesheetLineModifiedDate)
		{
			TimesheetActualsDataRow timesheetActualsDataRow = (TimesheetActualsDataRow)NewRow();
			object[] itemArray = new object[13]
			{
				TimesheetLineUID, TimeByDay, SubmitterResourceUID, SubmitterResourceName, CreatedDate, AdjustmentUID, ActualWorkBillable, ActualWorkNonBillable, ActualOvertimeWorkBillable, ActualOvertimeWorkNonBillable,
				PlannedWork, Comment, TimesheetLineModifiedDate
			};
			timesheetActualsDataRow.ItemArray = itemArray;
			base.Rows.Add(timesheetActualsDataRow);
			return timesheetActualsDataRow;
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
			TimesheetActualsDataDataTable timesheetActualsDataDataTable = (TimesheetActualsDataDataTable)base.Clone();
			timesheetActualsDataDataTable.InitVars();
			return timesheetActualsDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TimesheetActualsDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTimesheetLineUID = base.Columns["TimesheetLineUID"];
			columnTimeByDay = base.Columns["TimeByDay"];
			columnSubmitterResourceUID = base.Columns["SubmitterResourceUID"];
			columnSubmitterResourceName = base.Columns["SubmitterResourceName"];
			columnCreatedDate = base.Columns["CreatedDate"];
			columnAdjustmentUID = base.Columns["AdjustmentUID"];
			columnActualWorkBillable = base.Columns["ActualWorkBillable"];
			columnActualWorkNonBillable = base.Columns["ActualWorkNonBillable"];
			columnActualOvertimeWorkBillable = base.Columns["ActualOvertimeWorkBillable"];
			columnActualOvertimeWorkNonBillable = base.Columns["ActualOvertimeWorkNonBillable"];
			columnPlannedWork = base.Columns["PlannedWork"];
			columnComment = base.Columns["Comment"];
			columnTimesheetLineModifiedDate = base.Columns["TimesheetLineModifiedDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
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
			columnAdjustmentUID = new DataColumn("AdjustmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAdjustmentUID);
			columnActualWorkBillable = new DataColumn("ActualWorkBillable", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkBillable);
			columnActualWorkNonBillable = new DataColumn("ActualWorkNonBillable", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualWorkNonBillable);
			columnActualOvertimeWorkBillable = new DataColumn("ActualOvertimeWorkBillable", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkBillable);
			columnActualOvertimeWorkNonBillable = new DataColumn("ActualOvertimeWorkNonBillable", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnActualOvertimeWorkNonBillable);
			columnPlannedWork = new DataColumn("PlannedWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPlannedWork);
			columnComment = new DataColumn("Comment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComment);
			columnTimesheetLineModifiedDate = new DataColumn("TimesheetLineModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineModifiedDate);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualsDataRow NewTimesheetActualsDataRow()
		{
			return (TimesheetActualsDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TimesheetActualsDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TimesheetActualsDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TimesheetActualsDataRowChanged != null)
			{
				this.TimesheetActualsDataRowChanged(this, new TimesheetActualsDataRowChangeEvent((TimesheetActualsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TimesheetActualsDataRowChanging != null)
			{
				this.TimesheetActualsDataRowChanging(this, new TimesheetActualsDataRowChangeEvent((TimesheetActualsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TimesheetActualsDataRowDeleted != null)
			{
				this.TimesheetActualsDataRowDeleted(this, new TimesheetActualsDataRowChangeEvent((TimesheetActualsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TimesheetActualsDataRowDeleting != null)
			{
				this.TimesheetActualsDataRowDeleting(this, new TimesheetActualsDataRowChangeEvent((TimesheetActualsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTimesheetActualsDataRow(TimesheetActualsDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTimesheetSaveDataSet reportingTimesheetSaveDataSet = new ReportingTimesheetSaveDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTimesheetSaveDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetActualsDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTimesheetSaveDataSet.GetSchemaSerializable();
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

	public class TimesheetDataRow : DataRow
	{
		private TimesheetDataDataTable tableTimesheetData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TimesheetUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetData.TimesheetUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetUID' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.TimesheetUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TimesheetName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetData.TimesheetNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetName' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.TimesheetNameColumn] = value;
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
					return (DateTime)base[tableTimesheetData.CreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CreatedDate' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.CreatedDateColumn] = value;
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
					return (DateTime)base[tableTimesheetData.ModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ModifiedDate' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.ModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid OwnerResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetData.OwnerResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OwnerResourceUID' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.OwnerResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string OwnerResourceName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetData.OwnerResourceNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OwnerResourceName' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.OwnerResourceNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LastStatusChangeResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetData.LastStatusChangeResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LastStatusChangeResourceUID' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.LastStatusChangeResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LastStatusChangeResourceName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetData.LastStatusChangeResourceNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LastStatusChangeResourceName' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.LastStatusChangeResourceNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PeriodUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetData.PeriodUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PeriodUID' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.PeriodUIDColumn] = value;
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
					return (string)base[tableTimesheetData.CommentColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Comment' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.CommentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TimesheetStatusID
		{
			get
			{
				try
				{
					return (byte)base[tableTimesheetData.TimesheetStatusIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetStatusID' in table 'TimesheetData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetData.TimesheetStatusIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimesheetData = (TimesheetDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetUIDNull()
		{
			return IsNull(tableTimesheetData.TimesheetUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetUIDNull()
		{
			base[tableTimesheetData.TimesheetUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetNameNull()
		{
			return IsNull(tableTimesheetData.TimesheetNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetNameNull()
		{
			base[tableTimesheetData.TimesheetNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCreatedDateNull()
		{
			return IsNull(tableTimesheetData.CreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCreatedDateNull()
		{
			base[tableTimesheetData.CreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsModifiedDateNull()
		{
			return IsNull(tableTimesheetData.ModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetModifiedDateNull()
		{
			base[tableTimesheetData.ModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOwnerResourceUIDNull()
		{
			return IsNull(tableTimesheetData.OwnerResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOwnerResourceUIDNull()
		{
			base[tableTimesheetData.OwnerResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOwnerResourceNameNull()
		{
			return IsNull(tableTimesheetData.OwnerResourceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOwnerResourceNameNull()
		{
			base[tableTimesheetData.OwnerResourceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLastStatusChangeResourceUIDNull()
		{
			return IsNull(tableTimesheetData.LastStatusChangeResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLastStatusChangeResourceUIDNull()
		{
			base[tableTimesheetData.LastStatusChangeResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLastStatusChangeResourceNameNull()
		{
			return IsNull(tableTimesheetData.LastStatusChangeResourceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLastStatusChangeResourceNameNull()
		{
			base[tableTimesheetData.LastStatusChangeResourceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPeriodUIDNull()
		{
			return IsNull(tableTimesheetData.PeriodUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPeriodUIDNull()
		{
			base[tableTimesheetData.PeriodUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCommentNull()
		{
			return IsNull(tableTimesheetData.CommentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCommentNull()
		{
			base[tableTimesheetData.CommentColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetStatusIDNull()
		{
			return IsNull(tableTimesheetData.TimesheetStatusIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetStatusIDNull()
		{
			base[tableTimesheetData.TimesheetStatusIDColumn] = Convert.DBNull;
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

	public class TimesheetActualsDataRow : DataRow
	{
		private TimesheetActualsDataDataTable tableTimesheetActualsData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TimesheetLineUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetActualsData.TimesheetLineUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineUID' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.TimesheetLineUIDColumn] = value;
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
					return (DateTime)base[tableTimesheetActualsData.TimeByDayColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimeByDay' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.TimeByDayColumn] = value;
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
					return (Guid)base[tableTimesheetActualsData.SubmitterResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SubmitterResourceUID' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.SubmitterResourceUIDColumn] = value;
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
					return (string)base[tableTimesheetActualsData.SubmitterResourceNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SubmitterResourceName' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.SubmitterResourceNameColumn] = value;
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
					return (DateTime)base[tableTimesheetActualsData.CreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CreatedDate' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.CreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AdjustmentUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTimesheetActualsData.AdjustmentUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AdjustmentUID' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.AdjustmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkBillable
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualsData.ActualWorkBillableColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkBillable' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.ActualWorkBillableColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualWorkNonBillable
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualsData.ActualWorkNonBillableColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualWorkNonBillable' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.ActualWorkNonBillableColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkBillable
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualsData.ActualOvertimeWorkBillableColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkBillable' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.ActualOvertimeWorkBillableColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ActualOvertimeWorkNonBillable
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualsData.ActualOvertimeWorkNonBillableColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ActualOvertimeWorkNonBillable' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.ActualOvertimeWorkNonBillableColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal PlannedWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTimesheetActualsData.PlannedWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannedWork' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.PlannedWorkColumn] = value;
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
					return (string)base[tableTimesheetActualsData.CommentColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Comment' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.CommentColumn] = value;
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
					return (DateTime)base[tableTimesheetActualsData.TimesheetLineModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineModifiedDate' in table 'TimesheetActualsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetActualsData.TimesheetLineModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TimesheetActualsDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTimesheetActualsData = (TimesheetActualsDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineUIDNull()
		{
			return IsNull(tableTimesheetActualsData.TimesheetLineUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineUIDNull()
		{
			base[tableTimesheetActualsData.TimesheetLineUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimeByDayNull()
		{
			return IsNull(tableTimesheetActualsData.TimeByDayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimeByDayNull()
		{
			base[tableTimesheetActualsData.TimeByDayColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSubmitterResourceUIDNull()
		{
			return IsNull(tableTimesheetActualsData.SubmitterResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSubmitterResourceUIDNull()
		{
			base[tableTimesheetActualsData.SubmitterResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSubmitterResourceNameNull()
		{
			return IsNull(tableTimesheetActualsData.SubmitterResourceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSubmitterResourceNameNull()
		{
			base[tableTimesheetActualsData.SubmitterResourceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCreatedDateNull()
		{
			return IsNull(tableTimesheetActualsData.CreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCreatedDateNull()
		{
			base[tableTimesheetActualsData.CreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAdjustmentUIDNull()
		{
			return IsNull(tableTimesheetActualsData.AdjustmentUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAdjustmentUIDNull()
		{
			base[tableTimesheetActualsData.AdjustmentUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkBillableNull()
		{
			return IsNull(tableTimesheetActualsData.ActualWorkBillableColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkBillableNull()
		{
			base[tableTimesheetActualsData.ActualWorkBillableColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualWorkNonBillableNull()
		{
			return IsNull(tableTimesheetActualsData.ActualWorkNonBillableColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualWorkNonBillableNull()
		{
			base[tableTimesheetActualsData.ActualWorkNonBillableColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkBillableNull()
		{
			return IsNull(tableTimesheetActualsData.ActualOvertimeWorkBillableColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkBillableNull()
		{
			base[tableTimesheetActualsData.ActualOvertimeWorkBillableColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsActualOvertimeWorkNonBillableNull()
		{
			return IsNull(tableTimesheetActualsData.ActualOvertimeWorkNonBillableColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetActualOvertimeWorkNonBillableNull()
		{
			base[tableTimesheetActualsData.ActualOvertimeWorkNonBillableColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannedWorkNull()
		{
			return IsNull(tableTimesheetActualsData.PlannedWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannedWorkNull()
		{
			base[tableTimesheetActualsData.PlannedWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCommentNull()
		{
			return IsNull(tableTimesheetActualsData.CommentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCommentNull()
		{
			base[tableTimesheetActualsData.CommentColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTimesheetLineModifiedDateNull()
		{
			return IsNull(tableTimesheetActualsData.TimesheetLineModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineModifiedDateNull()
		{
			base[tableTimesheetActualsData.TimesheetLineModifiedDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TimesheetDataRowChangeEvent : EventArgs
	{
		private TimesheetDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetDataRowChangeEvent(TimesheetDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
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
	public class TimesheetActualsDataRowChangeEvent : EventArgs
	{
		private TimesheetActualsDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualsDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetActualsDataRowChangeEvent(TimesheetActualsDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TimesheetDataDataTable tableTimesheetData;

	private TimesheetLineDataDataTable tableTimesheetLineData;

	private TimesheetActualsDataDataTable tableTimesheetActualsData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetDataDataTable TimesheetData => tableTimesheetData;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetLineDataDataTable TimesheetLineData => tableTimesheetLineData;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetActualsDataDataTable TimesheetActualsData => tableTimesheetActualsData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimesheetActualsData, "ActualOvertimeWorkNonBillable", "ActualWorkBillable", "ActualWorkNonBillable", "Comment", "TimesheetLineModifiedDate", "PlannedWork", "CreatedDate", "SubmitterResourceName", "AdjustmentUID", "TimeByDay", "ActualOvertimeWorkBillable", "SubmitterResourceUID", "TimesheetLineUID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimesheetData, "TimesheetName", "OwnerResourceUID", "TimesheetStatusID", "Comment", "TimesheetUID", "ModifiedDate", "LastStatusChangeResourceUID", "CreatedDate", "OwnerResourceName", "PeriodUID", "LastStatusChangeResourceName");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimesheetLineData, "ModifiedDate", "TimesheetUID", "TaskUID", "ProjectUID", "TaskHierarchy", "ApproverResourceUID", "TimesheetLineStatus", "ValidationType", "ClassUID", "ApproverResourceName", "ProjectName", "Comment", "LastSavedWork", "CreatedDate", "AssignmentUID", "TaskName", "TimesheetLineUID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingTimesheetSaveDataSet()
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
	protected ReportingTimesheetSaveDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["TimesheetData"] != null)
			{
				base.Tables.Add(new TimesheetDataDataTable(dataSet.Tables["TimesheetData"]));
			}
			if (dataSet.Tables["TimesheetLineData"] != null)
			{
				base.Tables.Add(new TimesheetLineDataDataTable(dataSet.Tables["TimesheetLineData"]));
			}
			if (dataSet.Tables["TimesheetActualsData"] != null)
			{
				base.Tables.Add(new TimesheetActualsDataDataTable(dataSet.Tables["TimesheetActualsData"]));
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
		ReportingTimesheetSaveDataSet reportingTimesheetSaveDataSet = (ReportingTimesheetSaveDataSet)base.Clone();
		reportingTimesheetSaveDataSet.InitVars();
		reportingTimesheetSaveDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingTimesheetSaveDataSet;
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
			if (dataSet.Tables["TimesheetData"] != null)
			{
				base.Tables.Add(new TimesheetDataDataTable(dataSet.Tables["TimesheetData"]));
			}
			if (dataSet.Tables["TimesheetLineData"] != null)
			{
				base.Tables.Add(new TimesheetLineDataDataTable(dataSet.Tables["TimesheetLineData"]));
			}
			if (dataSet.Tables["TimesheetActualsData"] != null)
			{
				base.Tables.Add(new TimesheetActualsDataDataTable(dataSet.Tables["TimesheetActualsData"]));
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
		tableTimesheetData = (TimesheetDataDataTable)base.Tables["TimesheetData"];
		if (initTable && tableTimesheetData != null)
		{
			tableTimesheetData.InitVars();
		}
		tableTimesheetLineData = (TimesheetLineDataDataTable)base.Tables["TimesheetLineData"];
		if (initTable && tableTimesheetLineData != null)
		{
			tableTimesheetLineData.InitVars();
		}
		tableTimesheetActualsData = (TimesheetActualsDataDataTable)base.Tables["TimesheetActualsData"];
		if (initTable && tableTimesheetActualsData != null)
		{
			tableTimesheetActualsData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingTimesheetSaveDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingTimesheetSaveDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTimesheetData = new TimesheetDataDataTable();
		base.Tables.Add(tableTimesheetData);
		tableTimesheetLineData = new TimesheetLineDataDataTable();
		base.Tables.Add(tableTimesheetLineData);
		tableTimesheetActualsData = new TimesheetActualsDataDataTable();
		base.Tables.Add(tableTimesheetActualsData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheetData()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheetLineData()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheetActualsData()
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
		ReportingTimesheetSaveDataSet reportingTimesheetSaveDataSet = new ReportingTimesheetSaveDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingTimesheetSaveDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingTimesheetSaveDataSet.GetSchemaSerializable();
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
