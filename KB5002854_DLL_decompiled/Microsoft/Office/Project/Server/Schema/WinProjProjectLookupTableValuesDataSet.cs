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
[XmlRoot("WinProjProjectLookupTableValuesDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class WinProjProjectLookupTableValuesDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WinProjProjectLookupTableValuesRowChangeEventHandler(object sender, WinProjProjectLookupTableValuesRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WinProjProjectLookupTableValuesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnLT_STRUCT_UID;

		private DataColumn columnLT_VALUE_DUR;

		private DataColumn columnLT_VALUE_NUM;

		private DataColumn columnLT_VALUE_DUR_FMT;

		private DataColumn columnLT_VALUE_DATE;

		private DataColumn columnLT_VALUE_TEXT;

		private DataColumn columnLT_VALUE_PHONETIC;

		private DataColumn columnLT_VALUE_FULL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_STRUCT_UIDColumn => columnLT_STRUCT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DURColumn => columnLT_VALUE_DUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_NUMColumn => columnLT_VALUE_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DUR_FMTColumn => columnLT_VALUE_DUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_DATEColumn => columnLT_VALUE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_TEXTColumn => columnLT_VALUE_TEXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_PHONETICColumn => columnLT_VALUE_PHONETIC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LT_VALUE_FULLColumn => columnLT_VALUE_FULL;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinProjProjectLookupTableValuesRow this[int index] => (WinProjProjectLookupTableValuesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WinProjProjectLookupTableValuesRowChangeEventHandler WinProjProjectLookupTableValuesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WinProjProjectLookupTableValuesRowChangeEventHandler WinProjProjectLookupTableValuesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WinProjProjectLookupTableValuesRowChangeEventHandler WinProjProjectLookupTableValuesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WinProjProjectLookupTableValuesRowChangeEventHandler WinProjProjectLookupTableValuesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinProjProjectLookupTableValuesDataTable()
		{
			base.TableName = "WinProjProjectLookupTableValues";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WinProjProjectLookupTableValuesDataTable(DataTable table)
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
		protected WinProjProjectLookupTableValuesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWinProjProjectLookupTableValuesRow(WinProjProjectLookupTableValuesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinProjProjectLookupTableValuesRow AddWinProjProjectLookupTableValuesRow(Guid PROJ_UID, Guid LT_STRUCT_UID, int LT_VALUE_DUR, decimal LT_VALUE_NUM, byte LT_VALUE_DUR_FMT, DateTime LT_VALUE_DATE, string LT_VALUE_TEXT, string LT_VALUE_PHONETIC, string LT_VALUE_FULL)
		{
			WinProjProjectLookupTableValuesRow winProjProjectLookupTableValuesRow = (WinProjProjectLookupTableValuesRow)NewRow();
			object[] itemArray = new object[9] { PROJ_UID, LT_STRUCT_UID, LT_VALUE_DUR, LT_VALUE_NUM, LT_VALUE_DUR_FMT, LT_VALUE_DATE, LT_VALUE_TEXT, LT_VALUE_PHONETIC, LT_VALUE_FULL };
			winProjProjectLookupTableValuesRow.ItemArray = itemArray;
			base.Rows.Add(winProjProjectLookupTableValuesRow);
			return winProjProjectLookupTableValuesRow;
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
			WinProjProjectLookupTableValuesDataTable winProjProjectLookupTableValuesDataTable = (WinProjProjectLookupTableValuesDataTable)base.Clone();
			winProjProjectLookupTableValuesDataTable.InitVars();
			return winProjProjectLookupTableValuesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WinProjProjectLookupTableValuesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnLT_STRUCT_UID = base.Columns["LT_STRUCT_UID"];
			columnLT_VALUE_DUR = base.Columns["LT_VALUE_DUR"];
			columnLT_VALUE_NUM = base.Columns["LT_VALUE_NUM"];
			columnLT_VALUE_DUR_FMT = base.Columns["LT_VALUE_DUR_FMT"];
			columnLT_VALUE_DATE = base.Columns["LT_VALUE_DATE"];
			columnLT_VALUE_TEXT = base.Columns["LT_VALUE_TEXT"];
			columnLT_VALUE_PHONETIC = base.Columns["LT_VALUE_PHONETIC"];
			columnLT_VALUE_FULL = base.Columns["LT_VALUE_FULL"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnLT_STRUCT_UID = new DataColumn("LT_STRUCT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLT_STRUCT_UID);
			columnLT_VALUE_DUR = new DataColumn("LT_VALUE_DUR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DUR);
			columnLT_VALUE_NUM = new DataColumn("LT_VALUE_NUM", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_NUM);
			columnLT_VALUE_DUR_FMT = new DataColumn("LT_VALUE_DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DUR_FMT);
			columnLT_VALUE_DATE = new DataColumn("LT_VALUE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_DATE);
			columnLT_VALUE_TEXT = new DataColumn("LT_VALUE_TEXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_TEXT);
			columnLT_VALUE_PHONETIC = new DataColumn("LT_VALUE_PHONETIC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_PHONETIC);
			columnLT_VALUE_FULL = new DataColumn("LT_VALUE_FULL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLT_VALUE_FULL);
			columnPROJ_UID.AllowDBNull = false;
			columnLT_STRUCT_UID.AllowDBNull = false;
			columnLT_VALUE_FULL.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinProjProjectLookupTableValuesRow NewWinProjProjectLookupTableValuesRow()
		{
			return (WinProjProjectLookupTableValuesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WinProjProjectLookupTableValuesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WinProjProjectLookupTableValuesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WinProjProjectLookupTableValuesRowChanged != null)
			{
				this.WinProjProjectLookupTableValuesRowChanged(this, new WinProjProjectLookupTableValuesRowChangeEvent((WinProjProjectLookupTableValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WinProjProjectLookupTableValuesRowChanging != null)
			{
				this.WinProjProjectLookupTableValuesRowChanging(this, new WinProjProjectLookupTableValuesRowChangeEvent((WinProjProjectLookupTableValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WinProjProjectLookupTableValuesRowDeleted != null)
			{
				this.WinProjProjectLookupTableValuesRowDeleted(this, new WinProjProjectLookupTableValuesRowChangeEvent((WinProjProjectLookupTableValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WinProjProjectLookupTableValuesRowDeleting != null)
			{
				this.WinProjProjectLookupTableValuesRowDeleting(this, new WinProjProjectLookupTableValuesRowChangeEvent((WinProjProjectLookupTableValuesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWinProjProjectLookupTableValuesRow(WinProjProjectLookupTableValuesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WinProjProjectLookupTableValuesDataSet winProjProjectLookupTableValuesDataSet = new WinProjProjectLookupTableValuesDataSet();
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
			xmlSchemaAttribute.FixedValue = winProjProjectLookupTableValuesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WinProjProjectLookupTableValuesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = winProjProjectLookupTableValuesDataSet.GetSchemaSerializable();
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

	public class WinProjProjectLookupTableValuesRow : DataRow
	{
		private WinProjProjectLookupTableValuesDataTable tableWinProjProjectLookupTableValues;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableWinProjProjectLookupTableValues.PROJ_UIDColumn];
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LT_STRUCT_UID
		{
			get
			{
				return (Guid)base[tableWinProjProjectLookupTableValues.LT_STRUCT_UIDColumn];
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.LT_STRUCT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int LT_VALUE_DUR
		{
			get
			{
				try
				{
					return (int)base[tableWinProjProjectLookupTableValues.LT_VALUE_DURColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DUR' in table 'WinProjProjectLookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.LT_VALUE_DURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal LT_VALUE_NUM
		{
			get
			{
				try
				{
					return (decimal)base[tableWinProjProjectLookupTableValues.LT_VALUE_NUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_NUM' in table 'WinProjProjectLookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.LT_VALUE_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte LT_VALUE_DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tableWinProjProjectLookupTableValues.LT_VALUE_DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DUR_FMT' in table 'WinProjProjectLookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.LT_VALUE_DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime LT_VALUE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableWinProjProjectLookupTableValues.LT_VALUE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_DATE' in table 'WinProjProjectLookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.LT_VALUE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_TEXT
		{
			get
			{
				try
				{
					return (string)base[tableWinProjProjectLookupTableValues.LT_VALUE_TEXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_TEXT' in table 'WinProjProjectLookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.LT_VALUE_TEXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_PHONETIC
		{
			get
			{
				try
				{
					return (string)base[tableWinProjProjectLookupTableValues.LT_VALUE_PHONETICColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_PHONETIC' in table 'WinProjProjectLookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.LT_VALUE_PHONETICColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LT_VALUE_FULL
		{
			get
			{
				try
				{
					return (string)base[tableWinProjProjectLookupTableValues.LT_VALUE_FULLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LT_VALUE_FULL' in table 'WinProjProjectLookupTableValues' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinProjProjectLookupTableValues.LT_VALUE_FULLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WinProjProjectLookupTableValuesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWinProjProjectLookupTableValues = (WinProjProjectLookupTableValuesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DURNull()
		{
			return IsNull(tableWinProjProjectLookupTableValues.LT_VALUE_DURColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DURNull()
		{
			base[tableWinProjProjectLookupTableValues.LT_VALUE_DURColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_NUMNull()
		{
			return IsNull(tableWinProjProjectLookupTableValues.LT_VALUE_NUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_NUMNull()
		{
			base[tableWinProjProjectLookupTableValues.LT_VALUE_NUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DUR_FMTNull()
		{
			return IsNull(tableWinProjProjectLookupTableValues.LT_VALUE_DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DUR_FMTNull()
		{
			base[tableWinProjProjectLookupTableValues.LT_VALUE_DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_DATENull()
		{
			return IsNull(tableWinProjProjectLookupTableValues.LT_VALUE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_DATENull()
		{
			base[tableWinProjProjectLookupTableValues.LT_VALUE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_TEXTNull()
		{
			return IsNull(tableWinProjProjectLookupTableValues.LT_VALUE_TEXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_TEXTNull()
		{
			base[tableWinProjProjectLookupTableValues.LT_VALUE_TEXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_PHONETICNull()
		{
			return IsNull(tableWinProjProjectLookupTableValues.LT_VALUE_PHONETICColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_PHONETICNull()
		{
			base[tableWinProjProjectLookupTableValues.LT_VALUE_PHONETICColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLT_VALUE_FULLNull()
		{
			return IsNull(tableWinProjProjectLookupTableValues.LT_VALUE_FULLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLT_VALUE_FULLNull()
		{
			base[tableWinProjProjectLookupTableValues.LT_VALUE_FULLColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WinProjProjectLookupTableValuesRowChangeEvent : EventArgs
	{
		private WinProjProjectLookupTableValuesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinProjProjectLookupTableValuesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinProjProjectLookupTableValuesRowChangeEvent(WinProjProjectLookupTableValuesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WinProjProjectLookupTableValuesDataTable tableWinProjProjectLookupTableValues;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WinProjProjectLookupTableValuesDataTable WinProjProjectLookupTableValues => tableWinProjProjectLookupTableValues;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WinProjProjectLookupTableValues, "LT_VALUE_DATE", "LT_VALUE_FULL", "LT_VALUE_NUM", "LT_VALUE_DUR", "LT_VALUE_TEXT", "PROJ_UID", "LT_VALUE_PHONETIC", "LT_STRUCT_UID", "LT_VALUE_DUR_FMT");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WinProjProjectLookupTableValuesDataSet()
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
	protected WinProjProjectLookupTableValuesDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["WinProjProjectLookupTableValues"] != null)
			{
				base.Tables.Add(new WinProjProjectLookupTableValuesDataTable(dataSet.Tables["WinProjProjectLookupTableValues"]));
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
		WinProjProjectLookupTableValuesDataSet winProjProjectLookupTableValuesDataSet = (WinProjProjectLookupTableValuesDataSet)base.Clone();
		winProjProjectLookupTableValuesDataSet.InitVars();
		winProjProjectLookupTableValuesDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return winProjProjectLookupTableValuesDataSet;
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
			if (dataSet.Tables["WinProjProjectLookupTableValues"] != null)
			{
				base.Tables.Add(new WinProjProjectLookupTableValuesDataTable(dataSet.Tables["WinProjProjectLookupTableValues"]));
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
		tableWinProjProjectLookupTableValues = (WinProjProjectLookupTableValuesDataTable)base.Tables["WinProjProjectLookupTableValues"];
		if (initTable && tableWinProjProjectLookupTableValues != null)
		{
			tableWinProjProjectLookupTableValues.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "WinProjProjectLookupTableValuesDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WinProjProjectLookupTableValuesDataSet/";
		base.EnforceConstraints = false;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWinProjProjectLookupTableValues = new WinProjProjectLookupTableValuesDataTable();
		base.Tables.Add(tableWinProjProjectLookupTableValues);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWinProjProjectLookupTableValues()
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
		WinProjProjectLookupTableValuesDataSet winProjProjectLookupTableValuesDataSet = new WinProjProjectLookupTableValuesDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = winProjProjectLookupTableValuesDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = winProjProjectLookupTableValuesDataSet.GetSchemaSerializable();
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
