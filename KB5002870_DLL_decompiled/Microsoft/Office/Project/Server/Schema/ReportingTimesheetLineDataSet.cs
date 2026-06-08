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
[XmlRoot("ReportingTimesheetLineDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingTimesheetLineDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TimesheetLineDataRowChangeEventHandler(object sender, TimesheetLineDataRowChangeEvent e);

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

		private DataColumn columnClassName;

		private DataColumn columnValidationType;

		private DataColumn columnComment;

		private DataColumn columnApproverResourceUID;

		private DataColumn columnApproverResourceName;

		private DataColumn columnTimesheetLineStatus;

		private DataColumn columnTimesheetLineType;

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
		public DataColumn ClassNameColumn => columnClassName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ValidationTypeColumn => columnValidationType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentColumn => columnComment;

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
		public DataColumn TimesheetLineTypeColumn => columnTimesheetLineType;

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
		public TimesheetLineDataRow AddTimesheetLineDataRow(Guid TimesheetLineUID, Guid TimesheetUID, Guid ProjectUID, string ProjectName, Guid TaskUID, string TaskName, Guid AssignmentUID, Guid ClassUID, string ClassName, byte ValidationType, string Comment, Guid ApproverResourceUID, string ApproverResourceName, int TimesheetLineStatus, int TimesheetLineType, decimal LastSavedWork, string TaskHierarchy)
		{
			TimesheetLineDataRow timesheetLineDataRow = (TimesheetLineDataRow)NewRow();
			object[] itemArray = new object[17]
			{
				TimesheetLineUID, TimesheetUID, ProjectUID, ProjectName, TaskUID, TaskName, AssignmentUID, ClassUID, ClassName, ValidationType,
				Comment, ApproverResourceUID, ApproverResourceName, TimesheetLineStatus, TimesheetLineType, LastSavedWork, TaskHierarchy
			};
			timesheetLineDataRow.ItemArray = itemArray;
			base.Rows.Add(timesheetLineDataRow);
			return timesheetLineDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TimesheetLineDataRow FindByTimesheetLineUID(Guid TimesheetLineUID)
		{
			return (TimesheetLineDataRow)base.Rows.Find(new object[1] { TimesheetLineUID });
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
			columnClassName = base.Columns["ClassName"];
			columnValidationType = base.Columns["ValidationType"];
			columnComment = base.Columns["Comment"];
			columnApproverResourceUID = base.Columns["ApproverResourceUID"];
			columnApproverResourceName = base.Columns["ApproverResourceName"];
			columnTimesheetLineStatus = base.Columns["TimesheetLineStatus"];
			columnTimesheetLineType = base.Columns["TimesheetLineType"];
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
			columnClassName = new DataColumn("ClassName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnClassName);
			columnValidationType = new DataColumn("ValidationType", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnValidationType);
			columnComment = new DataColumn("Comment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComment);
			columnApproverResourceUID = new DataColumn("ApproverResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnApproverResourceUID);
			columnApproverResourceName = new DataColumn("ApproverResourceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnApproverResourceName);
			columnTimesheetLineStatus = new DataColumn("TimesheetLineStatus", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineStatus);
			columnTimesheetLineType = new DataColumn("TimesheetLineType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTimesheetLineType);
			columnLastSavedWork = new DataColumn("LastSavedWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLastSavedWork);
			columnTaskHierarchy = new DataColumn("TaskHierarchy", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskHierarchy);
			base.Constraints.Add(new UniqueConstraint("ReportingTimesheetLineDataSetKey1", new DataColumn[1] { columnTimesheetLineUID }, isPrimaryKey: true));
			columnTimesheetLineUID.AllowDBNull = false;
			columnTimesheetLineUID.Unique = true;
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
			ReportingTimesheetLineDataSet reportingTimesheetLineDataSet = new ReportingTimesheetLineDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingTimesheetLineDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TimesheetLineDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTimesheetLineDataSet.GetSchemaSerializable();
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
				return (Guid)base[tableTimesheetLineData.TimesheetLineUIDColumn];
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
		public string ClassName
		{
			get
			{
				try
				{
					return (string)base[tableTimesheetLineData.ClassNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ClassName' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.ClassNameColumn] = value;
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
		public int TimesheetLineStatus
		{
			get
			{
				try
				{
					return (int)base[tableTimesheetLineData.TimesheetLineStatusColumn];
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
		public int TimesheetLineType
		{
			get
			{
				try
				{
					return (int)base[tableTimesheetLineData.TimesheetLineTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TimesheetLineType' in table 'TimesheetLineData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTimesheetLineData.TimesheetLineTypeColumn] = value;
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
		public bool IsClassNameNull()
		{
			return IsNull(tableTimesheetLineData.ClassNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetClassNameNull()
		{
			base[tableTimesheetLineData.ClassNameColumn] = Convert.DBNull;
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
		public bool IsTimesheetLineTypeNull()
		{
			return IsNull(tableTimesheetLineData.TimesheetLineTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTimesheetLineTypeNull()
		{
			base[tableTimesheetLineData.TimesheetLineTypeColumn] = Convert.DBNull;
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

	private TimesheetLineDataDataTable tableTimesheetLineData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetLineDataDataTable TimesheetLineData => tableTimesheetLineData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TimesheetLineData, "TimesheetUID", "TaskUID", "ProjectUID", "TaskHierarchy", "ApproverResourceUID", "TimesheetLineStatus", "TimesheetLineType", "ValidationType", "ClassUID", "ApproverResourceName", "ProjectName", "Comment", "LastSavedWork", "ClassName", "AssignmentUID", "TaskName", "TimesheetLineUID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingTimesheetLineDataSet()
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
	protected ReportingTimesheetLineDataSet(SerializationInfo info, StreamingContext context)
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
		ReportingTimesheetLineDataSet reportingTimesheetLineDataSet = (ReportingTimesheetLineDataSet)base.Clone();
		reportingTimesheetLineDataSet.InitVars();
		reportingTimesheetLineDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingTimesheetLineDataSet;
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
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingTimesheetLineDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingTimesheetLineDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTimesheetLineData = new TimesheetLineDataDataTable();
		base.Tables.Add(tableTimesheetLineData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTimesheetLineData()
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
		ReportingTimesheetLineDataSet reportingTimesheetLineDataSet = new ReportingTimesheetLineDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingTimesheetLineDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingTimesheetLineDataSet.GetSchemaSerializable();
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
