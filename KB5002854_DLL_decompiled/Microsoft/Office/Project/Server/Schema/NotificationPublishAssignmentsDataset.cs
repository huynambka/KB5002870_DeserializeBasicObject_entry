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
[XmlRoot("NotificationPublishAssignmentsDataset")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class NotificationPublishAssignmentsDataset : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void NotificationPublishAssignmentsRowChangeEventHandler(object sender, NotificationPublishAssignmentsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class NotificationPublishAssignmentsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTaskUID;

		private DataColumn columnTaskName;

		private DataColumn columnAssignmentUID;

		private DataColumn columnAssignmentWork;

		private DataColumn columnAssignmentRemainingWork;

		private DataColumn columnAssignmentStartDate;

		private DataColumn columnAssignmentFinishDate;

		private DataColumn columnResourceUID;

		private DataColumn columnResourceName;

		private DataColumn columnOwnerUID;

		private DataColumn columnOwnerName;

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
		public DataColumn AssignmentWorkColumn => columnAssignmentWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentRemainingWorkColumn => columnAssignmentRemainingWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentStartDateColumn => columnAssignmentStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentFinishDateColumn => columnAssignmentFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceUIDColumn => columnResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceNameColumn => columnResourceName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OwnerUIDColumn => columnOwnerUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OwnerNameColumn => columnOwnerName;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NotificationPublishAssignmentsRow this[int index] => (NotificationPublishAssignmentsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event NotificationPublishAssignmentsRowChangeEventHandler NotificationPublishAssignmentsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event NotificationPublishAssignmentsRowChangeEventHandler NotificationPublishAssignmentsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event NotificationPublishAssignmentsRowChangeEventHandler NotificationPublishAssignmentsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event NotificationPublishAssignmentsRowChangeEventHandler NotificationPublishAssignmentsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NotificationPublishAssignmentsDataTable()
		{
			base.TableName = "NotificationPublishAssignments";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal NotificationPublishAssignmentsDataTable(DataTable table)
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
		protected NotificationPublishAssignmentsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddNotificationPublishAssignmentsRow(NotificationPublishAssignmentsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NotificationPublishAssignmentsRow AddNotificationPublishAssignmentsRow(Guid TaskUID, string TaskName, Guid AssignmentUID, decimal AssignmentWork, decimal AssignmentRemainingWork, DateTime AssignmentStartDate, DateTime AssignmentFinishDate, Guid ResourceUID, string ResourceName, Guid OwnerUID, string OwnerName)
		{
			NotificationPublishAssignmentsRow notificationPublishAssignmentsRow = (NotificationPublishAssignmentsRow)NewRow();
			object[] itemArray = new object[11]
			{
				TaskUID, TaskName, AssignmentUID, AssignmentWork, AssignmentRemainingWork, AssignmentStartDate, AssignmentFinishDate, ResourceUID, ResourceName, OwnerUID,
				OwnerName
			};
			notificationPublishAssignmentsRow.ItemArray = itemArray;
			base.Rows.Add(notificationPublishAssignmentsRow);
			return notificationPublishAssignmentsRow;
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
			NotificationPublishAssignmentsDataTable notificationPublishAssignmentsDataTable = (NotificationPublishAssignmentsDataTable)base.Clone();
			notificationPublishAssignmentsDataTable.InitVars();
			return notificationPublishAssignmentsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new NotificationPublishAssignmentsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTaskUID = base.Columns["TaskUID"];
			columnTaskName = base.Columns["TaskName"];
			columnAssignmentUID = base.Columns["AssignmentUID"];
			columnAssignmentWork = base.Columns["AssignmentWork"];
			columnAssignmentRemainingWork = base.Columns["AssignmentRemainingWork"];
			columnAssignmentStartDate = base.Columns["AssignmentStartDate"];
			columnAssignmentFinishDate = base.Columns["AssignmentFinishDate"];
			columnResourceUID = base.Columns["ResourceUID"];
			columnResourceName = base.Columns["ResourceName"];
			columnOwnerUID = base.Columns["OwnerUID"];
			columnOwnerName = base.Columns["OwnerName"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnTaskName = new DataColumn("TaskName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskName);
			columnAssignmentUID = new DataColumn("AssignmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAssignmentUID);
			columnAssignmentWork = new DataColumn("AssignmentWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentWork);
			columnAssignmentRemainingWork = new DataColumn("AssignmentRemainingWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentRemainingWork);
			columnAssignmentStartDate = new DataColumn("AssignmentStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentStartDate);
			columnAssignmentFinishDate = new DataColumn("AssignmentFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentFinishDate);
			columnResourceUID = new DataColumn("ResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceUID);
			columnResourceName = new DataColumn("ResourceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceName);
			columnOwnerUID = new DataColumn("OwnerUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnOwnerUID);
			columnOwnerName = new DataColumn("OwnerName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnOwnerName);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NotificationPublishAssignmentsRow NewNotificationPublishAssignmentsRow()
		{
			return (NotificationPublishAssignmentsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new NotificationPublishAssignmentsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(NotificationPublishAssignmentsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.NotificationPublishAssignmentsRowChanged != null)
			{
				this.NotificationPublishAssignmentsRowChanged(this, new NotificationPublishAssignmentsRowChangeEvent((NotificationPublishAssignmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.NotificationPublishAssignmentsRowChanging != null)
			{
				this.NotificationPublishAssignmentsRowChanging(this, new NotificationPublishAssignmentsRowChangeEvent((NotificationPublishAssignmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.NotificationPublishAssignmentsRowDeleted != null)
			{
				this.NotificationPublishAssignmentsRowDeleted(this, new NotificationPublishAssignmentsRowChangeEvent((NotificationPublishAssignmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.NotificationPublishAssignmentsRowDeleting != null)
			{
				this.NotificationPublishAssignmentsRowDeleting(this, new NotificationPublishAssignmentsRowChangeEvent((NotificationPublishAssignmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveNotificationPublishAssignmentsRow(NotificationPublishAssignmentsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			NotificationPublishAssignmentsDataset notificationPublishAssignmentsDataset = new NotificationPublishAssignmentsDataset();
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
			xmlSchemaAttribute.FixedValue = notificationPublishAssignmentsDataset.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "NotificationPublishAssignmentsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = notificationPublishAssignmentsDataset.GetSchemaSerializable();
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

	public class NotificationPublishAssignmentsRow : DataRow
	{
		private NotificationPublishAssignmentsDataTable tableNotificationPublishAssignments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TaskUID
		{
			get
			{
				try
				{
					return (Guid)base[tableNotificationPublishAssignments.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.TaskUIDColumn] = value;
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
					return (string)base[tableNotificationPublishAssignments.TaskNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskName' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.TaskNameColumn] = value;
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
					return (Guid)base[tableNotificationPublishAssignments.AssignmentUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentUID' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.AssignmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentWork
		{
			get
			{
				try
				{
					return (decimal)base[tableNotificationPublishAssignments.AssignmentWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentWork' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.AssignmentWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentRemainingWork
		{
			get
			{
				try
				{
					return (decimal)base[tableNotificationPublishAssignments.AssignmentRemainingWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentRemainingWork' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.AssignmentRemainingWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableNotificationPublishAssignments.AssignmentStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentStartDate' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.AssignmentStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableNotificationPublishAssignments.AssignmentFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentFinishDate' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.AssignmentFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableNotificationPublishAssignments.ResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceUID' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.ResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceName
		{
			get
			{
				try
				{
					return (string)base[tableNotificationPublishAssignments.ResourceNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceName' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.ResourceNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid OwnerUID
		{
			get
			{
				try
				{
					return (Guid)base[tableNotificationPublishAssignments.OwnerUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OwnerUID' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.OwnerUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string OwnerName
		{
			get
			{
				try
				{
					return (string)base[tableNotificationPublishAssignments.OwnerNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OwnerName' in table 'NotificationPublishAssignments' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNotificationPublishAssignments.OwnerNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal NotificationPublishAssignmentsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableNotificationPublishAssignments = (NotificationPublishAssignmentsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableNotificationPublishAssignments.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableNotificationPublishAssignments.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskNameNull()
		{
			return IsNull(tableNotificationPublishAssignments.TaskNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskNameNull()
		{
			base[tableNotificationPublishAssignments.TaskNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentUIDNull()
		{
			return IsNull(tableNotificationPublishAssignments.AssignmentUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentUIDNull()
		{
			base[tableNotificationPublishAssignments.AssignmentUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentWorkNull()
		{
			return IsNull(tableNotificationPublishAssignments.AssignmentWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentWorkNull()
		{
			base[tableNotificationPublishAssignments.AssignmentWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentRemainingWorkNull()
		{
			return IsNull(tableNotificationPublishAssignments.AssignmentRemainingWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentRemainingWorkNull()
		{
			base[tableNotificationPublishAssignments.AssignmentRemainingWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentStartDateNull()
		{
			return IsNull(tableNotificationPublishAssignments.AssignmentStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentStartDateNull()
		{
			base[tableNotificationPublishAssignments.AssignmentStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentFinishDateNull()
		{
			return IsNull(tableNotificationPublishAssignments.AssignmentFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentFinishDateNull()
		{
			base[tableNotificationPublishAssignments.AssignmentFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceUIDNull()
		{
			return IsNull(tableNotificationPublishAssignments.ResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceUIDNull()
		{
			base[tableNotificationPublishAssignments.ResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceNameNull()
		{
			return IsNull(tableNotificationPublishAssignments.ResourceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceNameNull()
		{
			base[tableNotificationPublishAssignments.ResourceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOwnerUIDNull()
		{
			return IsNull(tableNotificationPublishAssignments.OwnerUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOwnerUIDNull()
		{
			base[tableNotificationPublishAssignments.OwnerUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOwnerNameNull()
		{
			return IsNull(tableNotificationPublishAssignments.OwnerNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOwnerNameNull()
		{
			base[tableNotificationPublishAssignments.OwnerNameColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class NotificationPublishAssignmentsRowChangeEvent : EventArgs
	{
		private NotificationPublishAssignmentsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NotificationPublishAssignmentsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NotificationPublishAssignmentsRowChangeEvent(NotificationPublishAssignmentsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private NotificationPublishAssignmentsDataTable tableNotificationPublishAssignments;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public NotificationPublishAssignmentsDataTable NotificationPublishAssignments => tableNotificationPublishAssignments;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(NotificationPublishAssignments, "AssignmentFinishDate", "AssignmentStartDate", "OwnerUID", "ResourceName", "TaskUID", "AssignmentWork", "AssignmentRemainingWork", "TaskName", "AssignmentUID", "ResourceUID", "OwnerName");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public NotificationPublishAssignmentsDataset()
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
	protected NotificationPublishAssignmentsDataset(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["NotificationPublishAssignments"] != null)
			{
				base.Tables.Add(new NotificationPublishAssignmentsDataTable(dataSet.Tables["NotificationPublishAssignments"]));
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
		NotificationPublishAssignmentsDataset notificationPublishAssignmentsDataset = (NotificationPublishAssignmentsDataset)base.Clone();
		notificationPublishAssignmentsDataset.InitVars();
		notificationPublishAssignmentsDataset.SchemaSerializationMode = SchemaSerializationMode;
		return notificationPublishAssignmentsDataset;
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
			if (dataSet.Tables["NotificationPublishAssignments"] != null)
			{
				base.Tables.Add(new NotificationPublishAssignmentsDataTable(dataSet.Tables["NotificationPublishAssignments"]));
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
		tableNotificationPublishAssignments = (NotificationPublishAssignmentsDataTable)base.Tables["NotificationPublishAssignments"];
		if (initTable && tableNotificationPublishAssignments != null)
		{
			tableNotificationPublishAssignments.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "NotificationPublishAssignmentsDataset";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/NotificationPublishAssignmentsDataset/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableNotificationPublishAssignments = new NotificationPublishAssignmentsDataTable();
		base.Tables.Add(tableNotificationPublishAssignments);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeNotificationPublishAssignments()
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
		NotificationPublishAssignmentsDataset notificationPublishAssignmentsDataset = new NotificationPublishAssignmentsDataset();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = notificationPublishAssignmentsDataset.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = notificationPublishAssignmentsDataset.GetSchemaSerializable();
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
