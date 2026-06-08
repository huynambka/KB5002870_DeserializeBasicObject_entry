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
[XmlRoot("StatusTransactionDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class StatusTransactionDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void StatusTransactionsRowChangeEventHandler(object sender, StatusTransactionsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class StatusTransactionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnASSN_TRANS_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnTASK_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnSUBMITTER_RES_UID;

		private DataColumn columnMANAGER_RES_UID;

		private DataColumn columnDELEGATEE_RES_UID;

		private DataColumn columnASSN_TRANS_DELEGATE_DATE;

		private DataColumn columnASSN_TRANS_STATE_ENUM;

		private DataColumn columnASSN_TRANS_TYPE_ENUM;

		private DataColumn columnASSN_TRANS_ACTION_ENUM;

		private DataColumn columnASSN_TRANS_COMMENT;

		private DataColumn columnASSN_CHANGE_DATA;

		private DataColumn columnTASK_CHANGE_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_UIDColumn => columnASSN_TRANS_UID;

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
		public DataColumn SUBMITTER_RES_UIDColumn => columnSUBMITTER_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MANAGER_RES_UIDColumn => columnMANAGER_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DELEGATEE_RES_UIDColumn => columnDELEGATEE_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_DELEGATE_DATEColumn => columnASSN_TRANS_DELEGATE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_STATE_ENUMColumn => columnASSN_TRANS_STATE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_TYPE_ENUMColumn => columnASSN_TRANS_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_ACTION_ENUMColumn => columnASSN_TRANS_ACTION_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_TRANS_COMMENTColumn => columnASSN_TRANS_COMMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_CHANGE_DATAColumn => columnASSN_CHANGE_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_CHANGE_DATAColumn => columnTASK_CHANGE_DATA;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusTransactionsRow this[int index] => (StatusTransactionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusTransactionsRowChangeEventHandler StatusTransactionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusTransactionsRowChangeEventHandler StatusTransactionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusTransactionsRowChangeEventHandler StatusTransactionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusTransactionsRowChangeEventHandler StatusTransactionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusTransactionsDataTable()
		{
			base.TableName = "StatusTransactions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusTransactionsDataTable(DataTable table)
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
		protected StatusTransactionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddStatusTransactionsRow(StatusTransactionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusTransactionsRow AddStatusTransactionsRow(Guid ASSN_TRANS_UID, Guid PROJ_UID, Guid TASK_UID, Guid ASSN_UID, Guid SUBMITTER_RES_UID, Guid MANAGER_RES_UID, Guid DELEGATEE_RES_UID, DateTime ASSN_TRANS_DELEGATE_DATE, short ASSN_TRANS_STATE_ENUM, short ASSN_TRANS_TYPE_ENUM, short ASSN_TRANS_ACTION_ENUM, string ASSN_TRANS_COMMENT, byte[] ASSN_CHANGE_DATA, byte[] TASK_CHANGE_DATA)
		{
			StatusTransactionsRow statusTransactionsRow = (StatusTransactionsRow)NewRow();
			object[] itemArray = new object[14]
			{
				ASSN_TRANS_UID, PROJ_UID, TASK_UID, ASSN_UID, SUBMITTER_RES_UID, MANAGER_RES_UID, DELEGATEE_RES_UID, ASSN_TRANS_DELEGATE_DATE, ASSN_TRANS_STATE_ENUM, ASSN_TRANS_TYPE_ENUM,
				ASSN_TRANS_ACTION_ENUM, ASSN_TRANS_COMMENT, ASSN_CHANGE_DATA, TASK_CHANGE_DATA
			};
			statusTransactionsRow.ItemArray = itemArray;
			base.Rows.Add(statusTransactionsRow);
			return statusTransactionsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusTransactionsRow FindByASSN_TRANS_UID(Guid ASSN_TRANS_UID)
		{
			return (StatusTransactionsRow)base.Rows.Find(new object[1] { ASSN_TRANS_UID });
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
			StatusTransactionsDataTable statusTransactionsDataTable = (StatusTransactionsDataTable)base.Clone();
			statusTransactionsDataTable.InitVars();
			return statusTransactionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new StatusTransactionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnASSN_TRANS_UID = base.Columns["ASSN_TRANS_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnTASK_UID = base.Columns["TASK_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnSUBMITTER_RES_UID = base.Columns["SUBMITTER_RES_UID"];
			columnMANAGER_RES_UID = base.Columns["MANAGER_RES_UID"];
			columnDELEGATEE_RES_UID = base.Columns["DELEGATEE_RES_UID"];
			columnASSN_TRANS_DELEGATE_DATE = base.Columns["ASSN_TRANS_DELEGATE_DATE"];
			columnASSN_TRANS_STATE_ENUM = base.Columns["ASSN_TRANS_STATE_ENUM"];
			columnASSN_TRANS_TYPE_ENUM = base.Columns["ASSN_TRANS_TYPE_ENUM"];
			columnASSN_TRANS_ACTION_ENUM = base.Columns["ASSN_TRANS_ACTION_ENUM"];
			columnASSN_TRANS_COMMENT = base.Columns["ASSN_TRANS_COMMENT"];
			columnASSN_CHANGE_DATA = base.Columns["ASSN_CHANGE_DATA"];
			columnTASK_CHANGE_DATA = base.Columns["TASK_CHANGE_DATA"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnASSN_TRANS_UID = new DataColumn("ASSN_TRANS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnTASK_UID = new DataColumn("TASK_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTASK_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnSUBMITTER_RES_UID = new DataColumn("SUBMITTER_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSUBMITTER_RES_UID);
			columnMANAGER_RES_UID = new DataColumn("MANAGER_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMANAGER_RES_UID);
			columnDELEGATEE_RES_UID = new DataColumn("DELEGATEE_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDELEGATEE_RES_UID);
			columnASSN_TRANS_DELEGATE_DATE = new DataColumn("ASSN_TRANS_DELEGATE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_DELEGATE_DATE);
			columnASSN_TRANS_STATE_ENUM = new DataColumn("ASSN_TRANS_STATE_ENUM", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_STATE_ENUM);
			columnASSN_TRANS_TYPE_ENUM = new DataColumn("ASSN_TRANS_TYPE_ENUM", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_TYPE_ENUM);
			columnASSN_TRANS_ACTION_ENUM = new DataColumn("ASSN_TRANS_ACTION_ENUM", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_ACTION_ENUM);
			columnASSN_TRANS_COMMENT = new DataColumn("ASSN_TRANS_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnASSN_TRANS_COMMENT);
			columnASSN_CHANGE_DATA = new DataColumn("ASSN_CHANGE_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnASSN_CHANGE_DATA);
			columnTASK_CHANGE_DATA = new DataColumn("TASK_CHANGE_DATA", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnTASK_CHANGE_DATA);
			base.Constraints.Add(new UniqueConstraint("StatusTransactionDataSetKey1", new DataColumn[1] { columnASSN_TRANS_UID }, isPrimaryKey: true));
			columnASSN_TRANS_UID.AllowDBNull = false;
			columnASSN_TRANS_UID.ReadOnly = true;
			columnASSN_TRANS_UID.Unique = true;
			columnPROJ_UID.ReadOnly = true;
			columnTASK_UID.AllowDBNull = false;
			columnTASK_UID.ReadOnly = true;
			columnASSN_UID.AllowDBNull = false;
			columnASSN_UID.ReadOnly = true;
			columnSUBMITTER_RES_UID.ReadOnly = true;
			columnMANAGER_RES_UID.ReadOnly = true;
			columnDELEGATEE_RES_UID.ReadOnly = true;
			columnASSN_TRANS_DELEGATE_DATE.ReadOnly = true;
			columnASSN_TRANS_STATE_ENUM.AllowDBNull = false;
			columnASSN_TRANS_TYPE_ENUM.AllowDBNull = false;
			columnASSN_TRANS_ACTION_ENUM.AllowDBNull = false;
			columnASSN_TRANS_COMMENT.MaxLength = 1000;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusTransactionsRow NewStatusTransactionsRow()
		{
			return (StatusTransactionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new StatusTransactionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(StatusTransactionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.StatusTransactionsRowChanged != null)
			{
				this.StatusTransactionsRowChanged(this, new StatusTransactionsRowChangeEvent((StatusTransactionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.StatusTransactionsRowChanging != null)
			{
				this.StatusTransactionsRowChanging(this, new StatusTransactionsRowChangeEvent((StatusTransactionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.StatusTransactionsRowDeleted != null)
			{
				this.StatusTransactionsRowDeleted(this, new StatusTransactionsRowChangeEvent((StatusTransactionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.StatusTransactionsRowDeleting != null)
			{
				this.StatusTransactionsRowDeleting(this, new StatusTransactionsRowChangeEvent((StatusTransactionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveStatusTransactionsRow(StatusTransactionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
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
			xmlSchemaAttribute.FixedValue = statusTransactionDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "StatusTransactionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusTransactionDataSet.GetSchemaSerializable();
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

	public class StatusTransactionsRow : DataRow
	{
		private StatusTransactionsDataTable tableStatusTransactions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_TRANS_UID
		{
			get
			{
				return (Guid)base[tableStatusTransactions.ASSN_TRANS_UIDColumn];
			}
			set
			{
				base[tableStatusTransactions.ASSN_TRANS_UIDColumn] = value;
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
					return (Guid)base[tableStatusTransactions.PROJ_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_UID' in table 'StatusTransactions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusTransactions.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TASK_UID
		{
			get
			{
				return (Guid)base[tableStatusTransactions.TASK_UIDColumn];
			}
			set
			{
				base[tableStatusTransactions.TASK_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tableStatusTransactions.ASSN_UIDColumn];
			}
			set
			{
				base[tableStatusTransactions.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid SUBMITTER_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableStatusTransactions.SUBMITTER_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'SUBMITTER_RES_UID' in table 'StatusTransactions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusTransactions.SUBMITTER_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MANAGER_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableStatusTransactions.MANAGER_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MANAGER_RES_UID' in table 'StatusTransactions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusTransactions.MANAGER_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DELEGATEE_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableStatusTransactions.DELEGATEE_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DELEGATEE_RES_UID' in table 'StatusTransactions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusTransactions.DELEGATEE_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_TRANS_DELEGATE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableStatusTransactions.ASSN_TRANS_DELEGATE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_DELEGATE_DATE' in table 'StatusTransactions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusTransactions.ASSN_TRANS_DELEGATE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_TRANS_STATE_ENUM
		{
			get
			{
				return (short)base[tableStatusTransactions.ASSN_TRANS_STATE_ENUMColumn];
			}
			set
			{
				base[tableStatusTransactions.ASSN_TRANS_STATE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_TRANS_TYPE_ENUM
		{
			get
			{
				return (short)base[tableStatusTransactions.ASSN_TRANS_TYPE_ENUMColumn];
			}
			set
			{
				base[tableStatusTransactions.ASSN_TRANS_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_TRANS_ACTION_ENUM
		{
			get
			{
				return (short)base[tableStatusTransactions.ASSN_TRANS_ACTION_ENUMColumn];
			}
			set
			{
				base[tableStatusTransactions.ASSN_TRANS_ACTION_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ASSN_TRANS_COMMENT
		{
			get
			{
				try
				{
					return (string)base[tableStatusTransactions.ASSN_TRANS_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_TRANS_COMMENT' in table 'StatusTransactions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusTransactions.ASSN_TRANS_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] ASSN_CHANGE_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableStatusTransactions.ASSN_CHANGE_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_CHANGE_DATA' in table 'StatusTransactions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusTransactions.ASSN_CHANGE_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] TASK_CHANGE_DATA
		{
			get
			{
				try
				{
					return (byte[])base[tableStatusTransactions.TASK_CHANGE_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_CHANGE_DATA' in table 'StatusTransactions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusTransactions.TASK_CHANGE_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusTransactionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableStatusTransactions = (StatusTransactionsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_UIDNull()
		{
			return IsNull(tableStatusTransactions.PROJ_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_UIDNull()
		{
			base[tableStatusTransactions.PROJ_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSUBMITTER_RES_UIDNull()
		{
			return IsNull(tableStatusTransactions.SUBMITTER_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSUBMITTER_RES_UIDNull()
		{
			base[tableStatusTransactions.SUBMITTER_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMANAGER_RES_UIDNull()
		{
			return IsNull(tableStatusTransactions.MANAGER_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMANAGER_RES_UIDNull()
		{
			base[tableStatusTransactions.MANAGER_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDELEGATEE_RES_UIDNull()
		{
			return IsNull(tableStatusTransactions.DELEGATEE_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDELEGATEE_RES_UIDNull()
		{
			base[tableStatusTransactions.DELEGATEE_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_DELEGATE_DATENull()
		{
			return IsNull(tableStatusTransactions.ASSN_TRANS_DELEGATE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_DELEGATE_DATENull()
		{
			base[tableStatusTransactions.ASSN_TRANS_DELEGATE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_TRANS_COMMENTNull()
		{
			return IsNull(tableStatusTransactions.ASSN_TRANS_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_TRANS_COMMENTNull()
		{
			base[tableStatusTransactions.ASSN_TRANS_COMMENTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_CHANGE_DATANull()
		{
			return IsNull(tableStatusTransactions.ASSN_CHANGE_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_CHANGE_DATANull()
		{
			base[tableStatusTransactions.ASSN_CHANGE_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_CHANGE_DATANull()
		{
			return IsNull(tableStatusTransactions.TASK_CHANGE_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_CHANGE_DATANull()
		{
			base[tableStatusTransactions.TASK_CHANGE_DATAColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class StatusTransactionsRowChangeEvent : EventArgs
	{
		private StatusTransactionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusTransactionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusTransactionsRowChangeEvent(StatusTransactionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private StatusTransactionsDataTable tableStatusTransactions;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusTransactionsDataTable StatusTransactions => tableStatusTransactions;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(StatusTransactions, "ASSN_TRANS_UID", "TASK_CHANGE_DATA", "SUBMITTER_RES_UID", "ASSN_TRANS_STATE_ENUM", "MANAGER_RES_UID", "ASSN_TRANS_ACTION_ENUM", "ASSN_TRANS_DELEGATE_DATE", "ASSN_UID", "ASSN_CHANGE_DATA", "ASSN_TRANS_COMMENT", "ASSN_TRANS_TYPE_ENUM", "PROJ_UID", "TASK_UID", "DELEGATEE_RES_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusTransactionDataSet()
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
	protected StatusTransactionDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["StatusTransactions"] != null)
			{
				base.Tables.Add(new StatusTransactionsDataTable(dataSet.Tables["StatusTransactions"]));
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
		StatusTransactionDataSet statusTransactionDataSet = (StatusTransactionDataSet)base.Clone();
		statusTransactionDataSet.InitVars();
		statusTransactionDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return statusTransactionDataSet;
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
			if (dataSet.Tables["StatusTransactions"] != null)
			{
				base.Tables.Add(new StatusTransactionsDataTable(dataSet.Tables["StatusTransactions"]));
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
		tableStatusTransactions = (StatusTransactionsDataTable)base.Tables["StatusTransactions"];
		if (initTable && tableStatusTransactions != null)
		{
			tableStatusTransactions.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "StatusTransactionDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/StatusTransactionDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableStatusTransactions = new StatusTransactionsDataTable();
		base.Tables.Add(tableStatusTransactions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeStatusTransactions()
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
		StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = statusTransactionDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = statusTransactionDataSet.GetSchemaSerializable();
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
