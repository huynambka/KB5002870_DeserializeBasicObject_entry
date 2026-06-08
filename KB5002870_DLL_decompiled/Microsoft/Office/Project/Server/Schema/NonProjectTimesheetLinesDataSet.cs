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
[XmlRoot("NonProjectTimesheetLinesDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class NonProjectTimesheetLinesDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void NonProjectTimesheetLinesRowChangeEventHandler(object sender, NonProjectTimesheetLinesRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class NonProjectTimesheetLinesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_LINE_UID;

		private DataColumn columnTS_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_NAME;

		private DataColumn columnTS_LINE_CLASS_TYPE;

		private DataColumn columnTS_LINE_CLASS_NAME;

		private DataColumn columnTS_LINE_COMMENT;

		private DataColumn columnTS_ACT_START_DATE;

		private DataColumn columnTS_ACT_FINISH_DATE;

		private DataColumn columnTS_ACT_VALUE;

		private DataColumn columnTS_ACT_OVT_VALUE;

		private DataColumn columnTS_ACT_NON_BILLABLE_VALUE;

		private DataColumn columnTS_ACT_NON_BILLABLE_OVT_VALUE;

		private DataColumn columnTS_ACT_PLAN_VALUE;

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
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_TYPEColumn => columnTS_LINE_CLASS_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_NAMEColumn => columnTS_LINE_CLASS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_COMMENTColumn => columnTS_LINE_COMMENT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_START_DATEColumn => columnTS_ACT_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_FINISH_DATEColumn => columnTS_ACT_FINISH_DATE;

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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_ACT_PLAN_VALUEColumn => columnTS_ACT_PLAN_VALUE;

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
		public NonProjectTimesheetLinesRow this[int index] => (NonProjectTimesheetLinesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event NonProjectTimesheetLinesRowChangeEventHandler NonProjectTimesheetLinesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event NonProjectTimesheetLinesRowChangeEventHandler NonProjectTimesheetLinesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event NonProjectTimesheetLinesRowChangeEventHandler NonProjectTimesheetLinesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event NonProjectTimesheetLinesRowChangeEventHandler NonProjectTimesheetLinesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NonProjectTimesheetLinesDataTable()
		{
			base.TableName = "NonProjectTimesheetLines";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal NonProjectTimesheetLinesDataTable(DataTable table)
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
		protected NonProjectTimesheetLinesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddNonProjectTimesheetLinesRow(NonProjectTimesheetLinesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NonProjectTimesheetLinesRow AddNonProjectTimesheetLinesRow(Guid TS_LINE_UID, Guid TS_UID, Guid RES_UID, string RES_NAME, byte TS_LINE_CLASS_TYPE, string TS_LINE_CLASS_NAME, string TS_LINE_COMMENT, DateTime TS_ACT_START_DATE, DateTime TS_ACT_FINISH_DATE, decimal TS_ACT_VALUE, decimal TS_ACT_OVT_VALUE, decimal TS_ACT_NON_BILLABLE_VALUE, decimal TS_ACT_NON_BILLABLE_OVT_VALUE, decimal TS_ACT_PLAN_VALUE, byte TS_LINE_STATUS, decimal TS_LINE_ASSN_LAST_WORK, string TS_LINE_TASK_HIERARCHY)
		{
			NonProjectTimesheetLinesRow nonProjectTimesheetLinesRow = (NonProjectTimesheetLinesRow)NewRow();
			object[] itemArray = new object[17]
			{
				TS_LINE_UID, TS_UID, RES_UID, RES_NAME, TS_LINE_CLASS_TYPE, TS_LINE_CLASS_NAME, TS_LINE_COMMENT, TS_ACT_START_DATE, TS_ACT_FINISH_DATE, TS_ACT_VALUE,
				TS_ACT_OVT_VALUE, TS_ACT_NON_BILLABLE_VALUE, TS_ACT_NON_BILLABLE_OVT_VALUE, TS_ACT_PLAN_VALUE, TS_LINE_STATUS, TS_LINE_ASSN_LAST_WORK, TS_LINE_TASK_HIERARCHY
			};
			nonProjectTimesheetLinesRow.ItemArray = itemArray;
			base.Rows.Add(nonProjectTimesheetLinesRow);
			return nonProjectTimesheetLinesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NonProjectTimesheetLinesRow FindByTS_LINE_UID(Guid TS_LINE_UID)
		{
			return (NonProjectTimesheetLinesRow)base.Rows.Find(new object[1] { TS_LINE_UID });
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
			NonProjectTimesheetLinesDataTable nonProjectTimesheetLinesDataTable = (NonProjectTimesheetLinesDataTable)base.Clone();
			nonProjectTimesheetLinesDataTable.InitVars();
			return nonProjectTimesheetLinesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new NonProjectTimesheetLinesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_LINE_UID = base.Columns["TS_LINE_UID"];
			columnTS_UID = base.Columns["TS_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnTS_LINE_CLASS_TYPE = base.Columns["TS_LINE_CLASS_TYPE"];
			columnTS_LINE_CLASS_NAME = base.Columns["TS_LINE_CLASS_NAME"];
			columnTS_LINE_COMMENT = base.Columns["TS_LINE_COMMENT"];
			columnTS_ACT_START_DATE = base.Columns["TS_ACT_START_DATE"];
			columnTS_ACT_FINISH_DATE = base.Columns["TS_ACT_FINISH_DATE"];
			columnTS_ACT_VALUE = base.Columns["TS_ACT_VALUE"];
			columnTS_ACT_OVT_VALUE = base.Columns["TS_ACT_OVT_VALUE"];
			columnTS_ACT_NON_BILLABLE_VALUE = base.Columns["TS_ACT_NON_BILLABLE_VALUE"];
			columnTS_ACT_NON_BILLABLE_OVT_VALUE = base.Columns["TS_ACT_NON_BILLABLE_OVT_VALUE"];
			columnTS_ACT_PLAN_VALUE = base.Columns["TS_ACT_PLAN_VALUE"];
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
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnTS_LINE_CLASS_TYPE = new DataColumn("TS_LINE_CLASS_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_TYPE);
			columnTS_LINE_CLASS_NAME = new DataColumn("TS_LINE_CLASS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_NAME);
			columnTS_LINE_COMMENT = new DataColumn("TS_LINE_COMMENT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_COMMENT);
			columnTS_ACT_START_DATE = new DataColumn("TS_ACT_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_START_DATE);
			columnTS_ACT_FINISH_DATE = new DataColumn("TS_ACT_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_FINISH_DATE);
			columnTS_ACT_VALUE = new DataColumn("TS_ACT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_VALUE);
			columnTS_ACT_OVT_VALUE = new DataColumn("TS_ACT_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_OVT_VALUE);
			columnTS_ACT_NON_BILLABLE_VALUE = new DataColumn("TS_ACT_NON_BILLABLE_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_NON_BILLABLE_VALUE);
			columnTS_ACT_NON_BILLABLE_OVT_VALUE = new DataColumn("TS_ACT_NON_BILLABLE_OVT_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_NON_BILLABLE_OVT_VALUE);
			columnTS_ACT_PLAN_VALUE = new DataColumn("TS_ACT_PLAN_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTS_ACT_PLAN_VALUE);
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
			columnRES_NAME.AllowDBNull = false;
			columnTS_LINE_CLASS_TYPE.AllowDBNull = false;
			columnTS_LINE_CLASS_NAME.AllowDBNull = false;
			columnTS_LINE_ASSN_LAST_WORK.ReadOnly = true;
			columnTS_LINE_TASK_HIERARCHY.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NonProjectTimesheetLinesRow NewNonProjectTimesheetLinesRow()
		{
			return (NonProjectTimesheetLinesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new NonProjectTimesheetLinesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(NonProjectTimesheetLinesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.NonProjectTimesheetLinesRowChanged != null)
			{
				this.NonProjectTimesheetLinesRowChanged(this, new NonProjectTimesheetLinesRowChangeEvent((NonProjectTimesheetLinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.NonProjectTimesheetLinesRowChanging != null)
			{
				this.NonProjectTimesheetLinesRowChanging(this, new NonProjectTimesheetLinesRowChangeEvent((NonProjectTimesheetLinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.NonProjectTimesheetLinesRowDeleted != null)
			{
				this.NonProjectTimesheetLinesRowDeleted(this, new NonProjectTimesheetLinesRowChangeEvent((NonProjectTimesheetLinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.NonProjectTimesheetLinesRowDeleting != null)
			{
				this.NonProjectTimesheetLinesRowDeleting(this, new NonProjectTimesheetLinesRowChangeEvent((NonProjectTimesheetLinesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveNonProjectTimesheetLinesRow(NonProjectTimesheetLinesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			NonProjectTimesheetLinesDataSet nonProjectTimesheetLinesDataSet = new NonProjectTimesheetLinesDataSet();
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
			xmlSchemaAttribute.FixedValue = nonProjectTimesheetLinesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "NonProjectTimesheetLinesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = nonProjectTimesheetLinesDataSet.GetSchemaSerializable();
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

	public class NonProjectTimesheetLinesRow : DataRow
	{
		private NonProjectTimesheetLinesDataTable tableNonProjectTimesheetLines;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_UID
		{
			get
			{
				return (Guid)base[tableNonProjectTimesheetLines.TS_LINE_UIDColumn];
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_LINE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_UID
		{
			get
			{
				return (Guid)base[tableNonProjectTimesheetLines.TS_UIDColumn];
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableNonProjectTimesheetLines.RES_UIDColumn];
			}
			set
			{
				base[tableNonProjectTimesheetLines.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				return (string)base[tableNonProjectTimesheetLines.RES_NAMEColumn];
			}
			set
			{
				base[tableNonProjectTimesheetLines.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_LINE_CLASS_TYPE
		{
			get
			{
				return (byte)base[tableNonProjectTimesheetLines.TS_LINE_CLASS_TYPEColumn];
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_LINE_CLASS_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CLASS_NAME
		{
			get
			{
				return (string)base[tableNonProjectTimesheetLines.TS_LINE_CLASS_NAMEColumn];
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_LINE_CLASS_NAMEColumn] = value;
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
					return (string)base[tableNonProjectTimesheetLines.TS_LINE_COMMENTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_COMMENT' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_LINE_COMMENTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableNonProjectTimesheetLines.TS_ACT_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_START_DATE' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_ACT_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TS_ACT_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableNonProjectTimesheetLines.TS_ACT_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_FINISH_DATE' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_ACT_FINISH_DATEColumn] = value;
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
					return (decimal)base[tableNonProjectTimesheetLines.TS_ACT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_VALUE' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_ACT_VALUEColumn] = value;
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
					return (decimal)base[tableNonProjectTimesheetLines.TS_ACT_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_OVT_VALUE' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_ACT_OVT_VALUEColumn] = value;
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
					return (decimal)base[tableNonProjectTimesheetLines.TS_ACT_NON_BILLABLE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_NON_BILLABLE_VALUE' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_ACT_NON_BILLABLE_VALUEColumn] = value;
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
					return (decimal)base[tableNonProjectTimesheetLines.TS_ACT_NON_BILLABLE_OVT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_NON_BILLABLE_OVT_VALUE' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_ACT_NON_BILLABLE_OVT_VALUEColumn] = value;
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
					return (decimal)base[tableNonProjectTimesheetLines.TS_ACT_PLAN_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_ACT_PLAN_VALUE' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_ACT_PLAN_VALUEColumn] = value;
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
					return (byte)base[tableNonProjectTimesheetLines.TS_LINE_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_STATUS' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_LINE_STATUSColumn] = value;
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
					return (decimal)base[tableNonProjectTimesheetLines.TS_LINE_ASSN_LAST_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_ASSN_LAST_WORK' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_LINE_ASSN_LAST_WORKColumn] = value;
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
					return (string)base[tableNonProjectTimesheetLines.TS_LINE_TASK_HIERARCHYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_TASK_HIERARCHY' in table 'NonProjectTimesheetLines' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableNonProjectTimesheetLines.TS_LINE_TASK_HIERARCHYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal NonProjectTimesheetLinesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableNonProjectTimesheetLines = (NonProjectTimesheetLinesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_COMMENTNull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_LINE_COMMENTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_COMMENTNull()
		{
			base[tableNonProjectTimesheetLines.TS_LINE_COMMENTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_START_DATENull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_ACT_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_START_DATENull()
		{
			base[tableNonProjectTimesheetLines.TS_ACT_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_FINISH_DATENull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_ACT_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_FINISH_DATENull()
		{
			base[tableNonProjectTimesheetLines.TS_ACT_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_VALUENull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_ACT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_VALUENull()
		{
			base[tableNonProjectTimesheetLines.TS_ACT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_OVT_VALUENull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_ACT_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_OVT_VALUENull()
		{
			base[tableNonProjectTimesheetLines.TS_ACT_OVT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_NON_BILLABLE_VALUENull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_ACT_NON_BILLABLE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_NON_BILLABLE_VALUENull()
		{
			base[tableNonProjectTimesheetLines.TS_ACT_NON_BILLABLE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_ACT_NON_BILLABLE_OVT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_NON_BILLABLE_OVT_VALUENull()
		{
			base[tableNonProjectTimesheetLines.TS_ACT_NON_BILLABLE_OVT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_ACT_PLAN_VALUENull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_ACT_PLAN_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_ACT_PLAN_VALUENull()
		{
			base[tableNonProjectTimesheetLines.TS_ACT_PLAN_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_STATUSNull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_LINE_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_STATUSNull()
		{
			base[tableNonProjectTimesheetLines.TS_LINE_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_ASSN_LAST_WORKNull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_LINE_ASSN_LAST_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_ASSN_LAST_WORKNull()
		{
			base[tableNonProjectTimesheetLines.TS_LINE_ASSN_LAST_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_TASK_HIERARCHYNull()
		{
			return IsNull(tableNonProjectTimesheetLines.TS_LINE_TASK_HIERARCHYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_TASK_HIERARCHYNull()
		{
			base[tableNonProjectTimesheetLines.TS_LINE_TASK_HIERARCHYColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class NonProjectTimesheetLinesRowChangeEvent : EventArgs
	{
		private NonProjectTimesheetLinesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NonProjectTimesheetLinesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NonProjectTimesheetLinesRowChangeEvent(NonProjectTimesheetLinesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private NonProjectTimesheetLinesDataTable tableNonProjectTimesheetLines;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public NonProjectTimesheetLinesDataTable NonProjectTimesheetLines => tableNonProjectTimesheetLines;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(NonProjectTimesheetLines, "TS_ACT_VALUE", "RES_UID", "TS_ACT_NON_BILLABLE_OVT_VALUE", "TS_LINE_COMMENT", "TS_ACT_START_DATE", "TS_LINE_CLASS_NAME", "TS_LINE_CLASS_TYPE", "TS_ACT_NON_BILLABLE_VALUE", "TS_ACT_OVT_VALUE", "TS_LINE_ASSN_LAST_WORK", "TS_LINE_TASK_HIERARCHY", "TS_ACT_PLAN_VALUE", "TS_ACT_FINISH_DATE", "TS_LINE_UID", "RES_NAME", "TS_LINE_STATUS", "TS_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public NonProjectTimesheetLinesDataSet()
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
	protected NonProjectTimesheetLinesDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["NonProjectTimesheetLines"] != null)
			{
				base.Tables.Add(new NonProjectTimesheetLinesDataTable(dataSet.Tables["NonProjectTimesheetLines"]));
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
		NonProjectTimesheetLinesDataSet nonProjectTimesheetLinesDataSet = (NonProjectTimesheetLinesDataSet)base.Clone();
		nonProjectTimesheetLinesDataSet.InitVars();
		nonProjectTimesheetLinesDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return nonProjectTimesheetLinesDataSet;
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
			if (dataSet.Tables["NonProjectTimesheetLines"] != null)
			{
				base.Tables.Add(new NonProjectTimesheetLinesDataTable(dataSet.Tables["NonProjectTimesheetLines"]));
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
		tableNonProjectTimesheetLines = (NonProjectTimesheetLinesDataTable)base.Tables["NonProjectTimesheetLines"];
		if (initTable && tableNonProjectTimesheetLines != null)
		{
			tableNonProjectTimesheetLines.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "NonProjectTimesheetLinesDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/NonProjectTimesheetLinesDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableNonProjectTimesheetLines = new NonProjectTimesheetLinesDataTable();
		base.Tables.Add(tableNonProjectTimesheetLines);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeNonProjectTimesheetLines()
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
		NonProjectTimesheetLinesDataSet nonProjectTimesheetLinesDataSet = new NonProjectTimesheetLinesDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = nonProjectTimesheetLinesDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = nonProjectTimesheetLinesDataSet.GetSchemaSerializable();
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
