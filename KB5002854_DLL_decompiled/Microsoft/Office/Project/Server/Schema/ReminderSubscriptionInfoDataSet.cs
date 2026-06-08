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
[XmlRoot("ReminderSubscriptionInfoDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReminderSubscriptionInfoDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ReminderSubscriptionInfoRowChangeEventHandler(object sender, ReminderSubscriptionInfoRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ReminderSubscriptionInfoDataTable : DataTable, IEnumerable
	{
		private DataColumn columnReminderUID;

		private DataColumn columnReminderName;

		private DataColumn columnReminderIsRepetitive;

		private DataColumn columnReminderCategory;

		private DataColumn columnIsSubscribed;

		private DataColumn columnRecipientType;

		private DataColumn columnFrequencyPeriod;

		private DataColumn columnFrequencyValue;

		private DataColumn columnNextRun;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ReminderUIDColumn => columnReminderUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ReminderNameColumn => columnReminderName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ReminderIsRepetitiveColumn => columnReminderIsRepetitive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ReminderCategoryColumn => columnReminderCategory;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsSubscribedColumn => columnIsSubscribed;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecipientTypeColumn => columnRecipientType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FrequencyPeriodColumn => columnFrequencyPeriod;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FrequencyValueColumn => columnFrequencyValue;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NextRunColumn => columnNextRun;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReminderSubscriptionInfoRow this[int index] => (ReminderSubscriptionInfoRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ReminderSubscriptionInfoRowChangeEventHandler ReminderSubscriptionInfoRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ReminderSubscriptionInfoRowChangeEventHandler ReminderSubscriptionInfoRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ReminderSubscriptionInfoRowChangeEventHandler ReminderSubscriptionInfoRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ReminderSubscriptionInfoRowChangeEventHandler ReminderSubscriptionInfoRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReminderSubscriptionInfoDataTable()
		{
			base.TableName = "ReminderSubscriptionInfo";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ReminderSubscriptionInfoDataTable(DataTable table)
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
		protected ReminderSubscriptionInfoDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddReminderSubscriptionInfoRow(ReminderSubscriptionInfoRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReminderSubscriptionInfoRow AddReminderSubscriptionInfoRow(Guid ReminderUID, string ReminderName, bool ReminderIsRepetitive, int ReminderCategory, bool IsSubscribed, int RecipientType, int FrequencyPeriod, int FrequencyValue, DateTime NextRun)
		{
			ReminderSubscriptionInfoRow reminderSubscriptionInfoRow = (ReminderSubscriptionInfoRow)NewRow();
			object[] itemArray = new object[9] { ReminderUID, ReminderName, ReminderIsRepetitive, ReminderCategory, IsSubscribed, RecipientType, FrequencyPeriod, FrequencyValue, NextRun };
			reminderSubscriptionInfoRow.ItemArray = itemArray;
			base.Rows.Add(reminderSubscriptionInfoRow);
			return reminderSubscriptionInfoRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReminderSubscriptionInfoRow FindByReminderUID(Guid ReminderUID)
		{
			return (ReminderSubscriptionInfoRow)base.Rows.Find(new object[1] { ReminderUID });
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
			ReminderSubscriptionInfoDataTable reminderSubscriptionInfoDataTable = (ReminderSubscriptionInfoDataTable)base.Clone();
			reminderSubscriptionInfoDataTable.InitVars();
			return reminderSubscriptionInfoDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ReminderSubscriptionInfoDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnReminderUID = base.Columns["ReminderUID"];
			columnReminderName = base.Columns["ReminderName"];
			columnReminderIsRepetitive = base.Columns["ReminderIsRepetitive"];
			columnReminderCategory = base.Columns["ReminderCategory"];
			columnIsSubscribed = base.Columns["IsSubscribed"];
			columnRecipientType = base.Columns["RecipientType"];
			columnFrequencyPeriod = base.Columns["FrequencyPeriod"];
			columnFrequencyValue = base.Columns["FrequencyValue"];
			columnNextRun = base.Columns["NextRun"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnReminderUID = new DataColumn("ReminderUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnReminderUID);
			columnReminderName = new DataColumn("ReminderName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnReminderName);
			columnReminderIsRepetitive = new DataColumn("ReminderIsRepetitive", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnReminderIsRepetitive);
			columnReminderCategory = new DataColumn("ReminderCategory", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnReminderCategory);
			columnIsSubscribed = new DataColumn("IsSubscribed", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsSubscribed);
			columnRecipientType = new DataColumn("RecipientType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecipientType);
			columnFrequencyPeriod = new DataColumn("FrequencyPeriod", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnFrequencyPeriod);
			columnFrequencyValue = new DataColumn("FrequencyValue", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnFrequencyValue);
			columnNextRun = new DataColumn("NextRun", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnNextRun);
			base.Constraints.Add(new UniqueConstraint("ReminderSubscriptionInfoDataSetKey1", new DataColumn[1] { columnReminderUID }, isPrimaryKey: true));
			columnReminderUID.AllowDBNull = false;
			columnReminderUID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReminderSubscriptionInfoRow NewReminderSubscriptionInfoRow()
		{
			return (ReminderSubscriptionInfoRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ReminderSubscriptionInfoRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ReminderSubscriptionInfoRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ReminderSubscriptionInfoRowChanged != null)
			{
				this.ReminderSubscriptionInfoRowChanged(this, new ReminderSubscriptionInfoRowChangeEvent((ReminderSubscriptionInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ReminderSubscriptionInfoRowChanging != null)
			{
				this.ReminderSubscriptionInfoRowChanging(this, new ReminderSubscriptionInfoRowChangeEvent((ReminderSubscriptionInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ReminderSubscriptionInfoRowDeleted != null)
			{
				this.ReminderSubscriptionInfoRowDeleted(this, new ReminderSubscriptionInfoRowChangeEvent((ReminderSubscriptionInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ReminderSubscriptionInfoRowDeleting != null)
			{
				this.ReminderSubscriptionInfoRowDeleting(this, new ReminderSubscriptionInfoRowChangeEvent((ReminderSubscriptionInfoRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveReminderSubscriptionInfoRow(ReminderSubscriptionInfoRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReminderSubscriptionInfoDataSet reminderSubscriptionInfoDataSet = new ReminderSubscriptionInfoDataSet();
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
			xmlSchemaAttribute.FixedValue = reminderSubscriptionInfoDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ReminderSubscriptionInfoDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reminderSubscriptionInfoDataSet.GetSchemaSerializable();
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

	public class ReminderSubscriptionInfoRow : DataRow
	{
		private ReminderSubscriptionInfoDataTable tableReminderSubscriptionInfo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ReminderUID
		{
			get
			{
				return (Guid)base[tableReminderSubscriptionInfo.ReminderUIDColumn];
			}
			set
			{
				base[tableReminderSubscriptionInfo.ReminderUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ReminderName
		{
			get
			{
				try
				{
					return (string)base[tableReminderSubscriptionInfo.ReminderNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ReminderName' in table 'ReminderSubscriptionInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReminderSubscriptionInfo.ReminderNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ReminderIsRepetitive
		{
			get
			{
				try
				{
					return (bool)base[tableReminderSubscriptionInfo.ReminderIsRepetitiveColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ReminderIsRepetitive' in table 'ReminderSubscriptionInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReminderSubscriptionInfo.ReminderIsRepetitiveColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ReminderCategory
		{
			get
			{
				try
				{
					return (int)base[tableReminderSubscriptionInfo.ReminderCategoryColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ReminderCategory' in table 'ReminderSubscriptionInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReminderSubscriptionInfo.ReminderCategoryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSubscribed
		{
			get
			{
				try
				{
					return (bool)base[tableReminderSubscriptionInfo.IsSubscribedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsSubscribed' in table 'ReminderSubscriptionInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReminderSubscriptionInfo.IsSubscribedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecipientType
		{
			get
			{
				try
				{
					return (int)base[tableReminderSubscriptionInfo.RecipientTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecipientType' in table 'ReminderSubscriptionInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReminderSubscriptionInfo.RecipientTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int FrequencyPeriod
		{
			get
			{
				try
				{
					return (int)base[tableReminderSubscriptionInfo.FrequencyPeriodColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FrequencyPeriod' in table 'ReminderSubscriptionInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReminderSubscriptionInfo.FrequencyPeriodColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int FrequencyValue
		{
			get
			{
				try
				{
					return (int)base[tableReminderSubscriptionInfo.FrequencyValueColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FrequencyValue' in table 'ReminderSubscriptionInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReminderSubscriptionInfo.FrequencyValueColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime NextRun
		{
			get
			{
				try
				{
					return (DateTime)base[tableReminderSubscriptionInfo.NextRunColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NextRun' in table 'ReminderSubscriptionInfo' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableReminderSubscriptionInfo.NextRunColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ReminderSubscriptionInfoRow(DataRowBuilder rb)
			: base(rb)
		{
			tableReminderSubscriptionInfo = (ReminderSubscriptionInfoDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsReminderNameNull()
		{
			return IsNull(tableReminderSubscriptionInfo.ReminderNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetReminderNameNull()
		{
			base[tableReminderSubscriptionInfo.ReminderNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsReminderIsRepetitiveNull()
		{
			return IsNull(tableReminderSubscriptionInfo.ReminderIsRepetitiveColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetReminderIsRepetitiveNull()
		{
			base[tableReminderSubscriptionInfo.ReminderIsRepetitiveColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsReminderCategoryNull()
		{
			return IsNull(tableReminderSubscriptionInfo.ReminderCategoryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetReminderCategoryNull()
		{
			base[tableReminderSubscriptionInfo.ReminderCategoryColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsSubscribedNull()
		{
			return IsNull(tableReminderSubscriptionInfo.IsSubscribedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsSubscribedNull()
		{
			base[tableReminderSubscriptionInfo.IsSubscribedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecipientTypeNull()
		{
			return IsNull(tableReminderSubscriptionInfo.RecipientTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecipientTypeNull()
		{
			base[tableReminderSubscriptionInfo.RecipientTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFrequencyPeriodNull()
		{
			return IsNull(tableReminderSubscriptionInfo.FrequencyPeriodColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFrequencyPeriodNull()
		{
			base[tableReminderSubscriptionInfo.FrequencyPeriodColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFrequencyValueNull()
		{
			return IsNull(tableReminderSubscriptionInfo.FrequencyValueColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFrequencyValueNull()
		{
			base[tableReminderSubscriptionInfo.FrequencyValueColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNextRunNull()
		{
			return IsNull(tableReminderSubscriptionInfo.NextRunColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNextRunNull()
		{
			base[tableReminderSubscriptionInfo.NextRunColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ReminderSubscriptionInfoRowChangeEvent : EventArgs
	{
		private ReminderSubscriptionInfoRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReminderSubscriptionInfoRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ReminderSubscriptionInfoRowChangeEvent(ReminderSubscriptionInfoRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ReminderSubscriptionInfoDataTable tableReminderSubscriptionInfo;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReminderSubscriptionInfoDataTable ReminderSubscriptionInfo => tableReminderSubscriptionInfo;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ReminderSubscriptionInfo, "ReminderUID", "FrequencyValue", "ReminderCategory", "NextRun", "ReminderIsRepetitive", "FrequencyPeriod", "RecipientType", "IsSubscribed", "ReminderName");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReminderSubscriptionInfoDataSet()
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
	protected ReminderSubscriptionInfoDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ReminderSubscriptionInfo"] != null)
			{
				base.Tables.Add(new ReminderSubscriptionInfoDataTable(dataSet.Tables["ReminderSubscriptionInfo"]));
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
		ReminderSubscriptionInfoDataSet reminderSubscriptionInfoDataSet = (ReminderSubscriptionInfoDataSet)base.Clone();
		reminderSubscriptionInfoDataSet.InitVars();
		reminderSubscriptionInfoDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reminderSubscriptionInfoDataSet;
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
			if (dataSet.Tables["ReminderSubscriptionInfo"] != null)
			{
				base.Tables.Add(new ReminderSubscriptionInfoDataTable(dataSet.Tables["ReminderSubscriptionInfo"]));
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
		tableReminderSubscriptionInfo = (ReminderSubscriptionInfoDataTable)base.Tables["ReminderSubscriptionInfo"];
		if (initTable && tableReminderSubscriptionInfo != null)
		{
			tableReminderSubscriptionInfo.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReminderSubscriptionInfoDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReminderSubscriptionInfoDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableReminderSubscriptionInfo = new ReminderSubscriptionInfoDataTable();
		base.Tables.Add(tableReminderSubscriptionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeReminderSubscriptionInfo()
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
		ReminderSubscriptionInfoDataSet reminderSubscriptionInfoDataSet = new ReminderSubscriptionInfoDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reminderSubscriptionInfoDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reminderSubscriptionInfoDataSet.GetSchemaSerializable();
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
