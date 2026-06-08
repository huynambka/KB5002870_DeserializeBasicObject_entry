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
[XmlRoot("QueueStatusDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class QueueStatusDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void StatusRowChangeEventHandler(object sender, StatusRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class StatusDataTable : DataTable, IEnumerable
	{
		private DataColumn columnQueueID;

		private DataColumn columnMessageType;

		private DataColumn columnJobCompletionState;

		private DataColumn columnQueuePosition;

		private DataColumn columnLastAdminAction;

		private DataColumn columnErrorInfo;

		private DataColumn columnPercentComplete;

		private DataColumn columnQueueEntryTime;

		private DataColumn columnQueueProcessingTime;

		private DataColumn columnQueueCompletedTime;

		private DataColumn columnQueueWakeupTime;

		private DataColumn columnWaitTime;

		private DataColumn columnGroupPriority;

		private DataColumn columnGroupState;

		private DataColumn columnCorrelationPriority;

		private DataColumn columnCorrelationGUID;

		private DataColumn columnJobGUID;

		private DataColumn columnJobGroupGUID;

		private DataColumn columnJobInfoGUID;

		private DataColumn columnResourceGUID;

		private DataColumn columnMachineName;

		private DataColumn columnServiceName;

		private DataColumn columnQueueLocalStorage;

		private DataColumn columnServerId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QueueIDColumn => columnQueueID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MessageTypeColumn => columnMessageType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn JobCompletionStateColumn => columnJobCompletionState;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QueuePositionColumn => columnQueuePosition;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LastAdminActionColumn => columnLastAdminAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ErrorInfoColumn => columnErrorInfo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PercentCompleteColumn => columnPercentComplete;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QueueEntryTimeColumn => columnQueueEntryTime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QueueProcessingTimeColumn => columnQueueProcessingTime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QueueCompletedTimeColumn => columnQueueCompletedTime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QueueWakeupTimeColumn => columnQueueWakeupTime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WaitTimeColumn => columnWaitTime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GroupPriorityColumn => columnGroupPriority;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GroupStateColumn => columnGroupState;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CorrelationPriorityColumn => columnCorrelationPriority;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CorrelationGUIDColumn => columnCorrelationGUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn JobGUIDColumn => columnJobGUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn JobGroupGUIDColumn => columnJobGroupGUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn JobInfoGUIDColumn => columnJobInfoGUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceGUIDColumn => columnResourceGUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MachineNameColumn => columnMachineName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ServiceNameColumn => columnServiceName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QueueLocalStorageColumn => columnQueueLocalStorage;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ServerIdColumn => columnServerId;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusRow this[int index] => (StatusRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusRowChangeEventHandler StatusRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusRowChangeEventHandler StatusRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusRowChangeEventHandler StatusRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusRowChangeEventHandler StatusRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusDataTable()
		{
			base.TableName = "Status";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusDataTable(DataTable table)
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
		protected StatusDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddStatusRow(StatusRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusRow AddStatusRow(int QueueID, int MessageType, int JobCompletionState, int QueuePosition, int LastAdminAction, string ErrorInfo, int PercentComplete, DateTime QueueEntryTime, DateTime QueueProcessingTime, DateTime QueueCompletedTime, DateTime QueueWakeupTime, int WaitTime, int GroupPriority, int GroupState, int CorrelationPriority, Guid CorrelationGUID, Guid JobGUID, Guid JobGroupGUID, Guid JobInfoGUID, Guid ResourceGUID, string MachineName, string ServiceName, byte[] QueueLocalStorage, Guid ServerId)
		{
			StatusRow statusRow = (StatusRow)NewRow();
			object[] itemArray = new object[24]
			{
				QueueID, MessageType, JobCompletionState, QueuePosition, LastAdminAction, ErrorInfo, PercentComplete, QueueEntryTime, QueueProcessingTime, QueueCompletedTime,
				QueueWakeupTime, WaitTime, GroupPriority, GroupState, CorrelationPriority, CorrelationGUID, JobGUID, JobGroupGUID, JobInfoGUID, ResourceGUID,
				MachineName, ServiceName, QueueLocalStorage, ServerId
			};
			statusRow.ItemArray = itemArray;
			base.Rows.Add(statusRow);
			return statusRow;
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
			StatusDataTable statusDataTable = (StatusDataTable)base.Clone();
			statusDataTable.InitVars();
			return statusDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new StatusDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnQueueID = base.Columns["QueueID"];
			columnMessageType = base.Columns["MessageType"];
			columnJobCompletionState = base.Columns["JobCompletionState"];
			columnQueuePosition = base.Columns["QueuePosition"];
			columnLastAdminAction = base.Columns["LastAdminAction"];
			columnErrorInfo = base.Columns["ErrorInfo"];
			columnPercentComplete = base.Columns["PercentComplete"];
			columnQueueEntryTime = base.Columns["QueueEntryTime"];
			columnQueueProcessingTime = base.Columns["QueueProcessingTime"];
			columnQueueCompletedTime = base.Columns["QueueCompletedTime"];
			columnQueueWakeupTime = base.Columns["QueueWakeupTime"];
			columnWaitTime = base.Columns["WaitTime"];
			columnGroupPriority = base.Columns["GroupPriority"];
			columnGroupState = base.Columns["GroupState"];
			columnCorrelationPriority = base.Columns["CorrelationPriority"];
			columnCorrelationGUID = base.Columns["CorrelationGUID"];
			columnJobGUID = base.Columns["JobGUID"];
			columnJobGroupGUID = base.Columns["JobGroupGUID"];
			columnJobInfoGUID = base.Columns["JobInfoGUID"];
			columnResourceGUID = base.Columns["ResourceGUID"];
			columnMachineName = base.Columns["MachineName"];
			columnServiceName = base.Columns["ServiceName"];
			columnQueueLocalStorage = base.Columns["QueueLocalStorage"];
			columnServerId = base.Columns["ServerId"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnQueueID = new DataColumn("QueueID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnQueueID);
			columnMessageType = new DataColumn("MessageType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMessageType);
			columnJobCompletionState = new DataColumn("JobCompletionState", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnJobCompletionState);
			columnQueuePosition = new DataColumn("QueuePosition", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnQueuePosition);
			columnLastAdminAction = new DataColumn("LastAdminAction", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLastAdminAction);
			columnErrorInfo = new DataColumn("ErrorInfo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnErrorInfo);
			columnPercentComplete = new DataColumn("PercentComplete", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPercentComplete);
			columnQueueEntryTime = new DataColumn("QueueEntryTime", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnQueueEntryTime);
			columnQueueProcessingTime = new DataColumn("QueueProcessingTime", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnQueueProcessingTime);
			columnQueueCompletedTime = new DataColumn("QueueCompletedTime", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnQueueCompletedTime);
			columnQueueWakeupTime = new DataColumn("QueueWakeupTime", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnQueueWakeupTime);
			columnWaitTime = new DataColumn("WaitTime", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWaitTime);
			columnGroupPriority = new DataColumn("GroupPriority", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnGroupPriority);
			columnGroupState = new DataColumn("GroupState", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnGroupState);
			columnCorrelationPriority = new DataColumn("CorrelationPriority", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCorrelationPriority);
			columnCorrelationGUID = new DataColumn("CorrelationGUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCorrelationGUID);
			columnJobGUID = new DataColumn("JobGUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnJobGUID);
			columnJobGroupGUID = new DataColumn("JobGroupGUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnJobGroupGUID);
			columnJobInfoGUID = new DataColumn("JobInfoGUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnJobInfoGUID);
			columnResourceGUID = new DataColumn("ResourceGUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceGUID);
			columnMachineName = new DataColumn("MachineName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMachineName);
			columnServiceName = new DataColumn("ServiceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnServiceName);
			columnQueueLocalStorage = new DataColumn("QueueLocalStorage", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnQueueLocalStorage);
			columnServerId = new DataColumn("ServerId", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnServerId);
			columnQueueID.AllowDBNull = false;
			columnMessageType.AllowDBNull = false;
			columnJobCompletionState.AllowDBNull = false;
			columnQueuePosition.AllowDBNull = false;
			columnLastAdminAction.AllowDBNull = false;
			columnPercentComplete.AllowDBNull = false;
			columnQueueEntryTime.AllowDBNull = false;
			columnQueueProcessingTime.AllowDBNull = false;
			columnQueueCompletedTime.AllowDBNull = false;
			columnQueueWakeupTime.AllowDBNull = false;
			columnWaitTime.AllowDBNull = false;
			columnGroupPriority.AllowDBNull = false;
			columnCorrelationPriority.AllowDBNull = false;
			columnCorrelationGUID.AllowDBNull = false;
			columnJobGUID.AllowDBNull = false;
			columnJobGroupGUID.AllowDBNull = false;
			columnJobInfoGUID.AllowDBNull = false;
			columnResourceGUID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusRow NewStatusRow()
		{
			return (StatusRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new StatusRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(StatusRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.StatusRowChanged != null)
			{
				this.StatusRowChanged(this, new StatusRowChangeEvent((StatusRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.StatusRowChanging != null)
			{
				this.StatusRowChanging(this, new StatusRowChangeEvent((StatusRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.StatusRowDeleted != null)
			{
				this.StatusRowDeleted(this, new StatusRowChangeEvent((StatusRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.StatusRowDeleting != null)
			{
				this.StatusRowDeleting(this, new StatusRowChangeEvent((StatusRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveStatusRow(StatusRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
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
			xmlSchemaAttribute.FixedValue = queueStatusDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "StatusDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = queueStatusDataSet.GetSchemaSerializable();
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

	public class StatusRow : DataRow
	{
		private StatusDataTable tableStatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int QueueID
		{
			get
			{
				return (int)base[tableStatus.QueueIDColumn];
			}
			set
			{
				base[tableStatus.QueueIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MessageType
		{
			get
			{
				return (int)base[tableStatus.MessageTypeColumn];
			}
			set
			{
				base[tableStatus.MessageTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int JobCompletionState
		{
			get
			{
				return (int)base[tableStatus.JobCompletionStateColumn];
			}
			set
			{
				base[tableStatus.JobCompletionStateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int QueuePosition
		{
			get
			{
				return (int)base[tableStatus.QueuePositionColumn];
			}
			set
			{
				base[tableStatus.QueuePositionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LastAdminAction
		{
			get
			{
				return (int)base[tableStatus.LastAdminActionColumn];
			}
			set
			{
				base[tableStatus.LastAdminActionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ErrorInfo
		{
			get
			{
				if (IsErrorInfoNull())
				{
					return null;
				}
				return (string)base[tableStatus.ErrorInfoColumn];
			}
			set
			{
				base[tableStatus.ErrorInfoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PercentComplete
		{
			get
			{
				return (int)base[tableStatus.PercentCompleteColumn];
			}
			set
			{
				base[tableStatus.PercentCompleteColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime QueueEntryTime
		{
			get
			{
				return (DateTime)base[tableStatus.QueueEntryTimeColumn];
			}
			set
			{
				base[tableStatus.QueueEntryTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime QueueProcessingTime
		{
			get
			{
				return (DateTime)base[tableStatus.QueueProcessingTimeColumn];
			}
			set
			{
				base[tableStatus.QueueProcessingTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime QueueCompletedTime
		{
			get
			{
				return (DateTime)base[tableStatus.QueueCompletedTimeColumn];
			}
			set
			{
				base[tableStatus.QueueCompletedTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime QueueWakeupTime
		{
			get
			{
				return (DateTime)base[tableStatus.QueueWakeupTimeColumn];
			}
			set
			{
				base[tableStatus.QueueWakeupTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WaitTime
		{
			get
			{
				return (int)base[tableStatus.WaitTimeColumn];
			}
			set
			{
				base[tableStatus.WaitTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int GroupPriority
		{
			get
			{
				return (int)base[tableStatus.GroupPriorityColumn];
			}
			set
			{
				base[tableStatus.GroupPriorityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int GroupState
		{
			get
			{
				try
				{
					return (int)base[tableStatus.GroupStateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'GroupState' in table 'Status' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatus.GroupStateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CorrelationPriority
		{
			get
			{
				return (int)base[tableStatus.CorrelationPriorityColumn];
			}
			set
			{
				base[tableStatus.CorrelationPriorityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CorrelationGUID
		{
			get
			{
				return (Guid)base[tableStatus.CorrelationGUIDColumn];
			}
			set
			{
				base[tableStatus.CorrelationGUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid JobGUID
		{
			get
			{
				return (Guid)base[tableStatus.JobGUIDColumn];
			}
			set
			{
				base[tableStatus.JobGUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid JobGroupGUID
		{
			get
			{
				return (Guid)base[tableStatus.JobGroupGUIDColumn];
			}
			set
			{
				base[tableStatus.JobGroupGUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid JobInfoGUID
		{
			get
			{
				return (Guid)base[tableStatus.JobInfoGUIDColumn];
			}
			set
			{
				base[tableStatus.JobInfoGUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceGUID
		{
			get
			{
				return (Guid)base[tableStatus.ResourceGUIDColumn];
			}
			set
			{
				base[tableStatus.ResourceGUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MachineName
		{
			get
			{
				if (IsMachineNameNull())
				{
					return null;
				}
				return (string)base[tableStatus.MachineNameColumn];
			}
			set
			{
				base[tableStatus.MachineNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ServiceName
		{
			get
			{
				if (IsServiceNameNull())
				{
					return null;
				}
				return (string)base[tableStatus.ServiceNameColumn];
			}
			set
			{
				base[tableStatus.ServiceNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] QueueLocalStorage
		{
			get
			{
				if (IsQueueLocalStorageNull())
				{
					return null;
				}
				return (byte[])base[tableStatus.QueueLocalStorageColumn];
			}
			set
			{
				base[tableStatus.QueueLocalStorageColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ServerId
		{
			get
			{
				try
				{
					return (Guid)base[tableStatus.ServerIdColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ServerId' in table 'Status' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatus.ServerIdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusRow(DataRowBuilder rb)
			: base(rb)
		{
			tableStatus = (StatusDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsErrorInfoNull()
		{
			return IsNull(tableStatus.ErrorInfoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetErrorInfoNull()
		{
			base[tableStatus.ErrorInfoColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsGroupStateNull()
		{
			return IsNull(tableStatus.GroupStateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetGroupStateNull()
		{
			base[tableStatus.GroupStateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMachineNameNull()
		{
			return IsNull(tableStatus.MachineNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMachineNameNull()
		{
			base[tableStatus.MachineNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsServiceNameNull()
		{
			return IsNull(tableStatus.ServiceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetServiceNameNull()
		{
			base[tableStatus.ServiceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsQueueLocalStorageNull()
		{
			return IsNull(tableStatus.QueueLocalStorageColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetQueueLocalStorageNull()
		{
			base[tableStatus.QueueLocalStorageColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsServerIdNull()
		{
			return IsNull(tableStatus.ServerIdColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetServerIdNull()
		{
			base[tableStatus.ServerIdColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class StatusRowChangeEvent : EventArgs
	{
		private StatusRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusRowChangeEvent(StatusRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private StatusDataTable tableStatus;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusDataTable Status => tableStatus;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Status, "QueueLocalStorage", "CorrelationPriority", "JobGUID", "QueueID", "GroupPriority", "WaitTime", "QueueWakeupTime", "JobCompletionState", "QueueEntryTime", "LastAdminAction", "ServerId", "JobInfoGUID", "MessageType", "QueueProcessingTime", "QueueCompletedTime", "ServiceName", "ResourceGUID", "MachineName", "QueuePosition", "CorrelationGUID", "PercentComplete", "GroupState", "JobGroupGUID", "ErrorInfo");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public QueueStatusDataSet()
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
	protected QueueStatusDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Status"] != null)
			{
				base.Tables.Add(new StatusDataTable(dataSet.Tables["Status"]));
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
		QueueStatusDataSet queueStatusDataSet = (QueueStatusDataSet)base.Clone();
		queueStatusDataSet.InitVars();
		queueStatusDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return queueStatusDataSet;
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
			if (dataSet.Tables["Status"] != null)
			{
				base.Tables.Add(new StatusDataTable(dataSet.Tables["Status"]));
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
		tableStatus = (StatusDataTable)base.Tables["Status"];
		if (initTable && tableStatus != null)
		{
			tableStatus.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "QueueStatusDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/QueueStatusDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableStatus = new StatusDataTable();
		base.Tables.Add(tableStatus);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeStatus()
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
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = queueStatusDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = queueStatusDataSet.GetSchemaSerializable();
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
