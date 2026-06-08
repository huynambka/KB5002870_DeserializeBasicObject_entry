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
[XmlRoot("GanttSettingsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class GanttSettingsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GanttSettingsRowChangeEventHandler(object sender, GanttSettingsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class GanttSettingsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWGANTT_SCHEME_UID;

		private DataColumn columnWGANTT_STYLE_ID;

		private DataColumn columnWGANTT_SHOW;

		private DataColumn columnWGANTT_BAR_TYPE;

		private DataColumn columnWGANTT_BAR_PATTERN;

		private DataColumn columnWGANTT_BAR_COLOR;

		private DataColumn columnWGANTT_START_SHAPE;

		private DataColumn columnWGANTT_START_COLOR;

		private DataColumn columnWGANTT_END_SHAPE;

		private DataColumn columnWGANTT_END_COLOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_SCHEME_UIDColumn => columnWGANTT_SCHEME_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_STYLE_IDColumn => columnWGANTT_STYLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_SHOWColumn => columnWGANTT_SHOW;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_BAR_TYPEColumn => columnWGANTT_BAR_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_BAR_PATTERNColumn => columnWGANTT_BAR_PATTERN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_BAR_COLORColumn => columnWGANTT_BAR_COLOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_START_SHAPEColumn => columnWGANTT_START_SHAPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_START_COLORColumn => columnWGANTT_START_COLOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_END_SHAPEColumn => columnWGANTT_END_SHAPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGANTT_END_COLORColumn => columnWGANTT_END_COLOR;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GanttSettingsRow this[int index] => (GanttSettingsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GanttSettingsRowChangeEventHandler GanttSettingsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GanttSettingsRowChangeEventHandler GanttSettingsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GanttSettingsRowChangeEventHandler GanttSettingsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GanttSettingsRowChangeEventHandler GanttSettingsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GanttSettingsDataTable()
		{
			base.TableName = "GanttSettings";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GanttSettingsDataTable(DataTable table)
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
		protected GanttSettingsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGanttSettingsRow(GanttSettingsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GanttSettingsRow AddGanttSettingsRow(Guid WGANTT_SCHEME_UID, int WGANTT_STYLE_ID, int WGANTT_SHOW, int WGANTT_BAR_TYPE, int WGANTT_BAR_PATTERN, int WGANTT_BAR_COLOR, int WGANTT_START_SHAPE, int WGANTT_START_COLOR, int WGANTT_END_SHAPE, int WGANTT_END_COLOR)
		{
			GanttSettingsRow ganttSettingsRow = (GanttSettingsRow)NewRow();
			object[] itemArray = new object[10] { WGANTT_SCHEME_UID, WGANTT_STYLE_ID, WGANTT_SHOW, WGANTT_BAR_TYPE, WGANTT_BAR_PATTERN, WGANTT_BAR_COLOR, WGANTT_START_SHAPE, WGANTT_START_COLOR, WGANTT_END_SHAPE, WGANTT_END_COLOR };
			ganttSettingsRow.ItemArray = itemArray;
			base.Rows.Add(ganttSettingsRow);
			return ganttSettingsRow;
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
			GanttSettingsDataTable ganttSettingsDataTable = (GanttSettingsDataTable)base.Clone();
			ganttSettingsDataTable.InitVars();
			return ganttSettingsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GanttSettingsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWGANTT_SCHEME_UID = base.Columns["WGANTT_SCHEME_UID"];
			columnWGANTT_STYLE_ID = base.Columns["WGANTT_STYLE_ID"];
			columnWGANTT_SHOW = base.Columns["WGANTT_SHOW"];
			columnWGANTT_BAR_TYPE = base.Columns["WGANTT_BAR_TYPE"];
			columnWGANTT_BAR_PATTERN = base.Columns["WGANTT_BAR_PATTERN"];
			columnWGANTT_BAR_COLOR = base.Columns["WGANTT_BAR_COLOR"];
			columnWGANTT_START_SHAPE = base.Columns["WGANTT_START_SHAPE"];
			columnWGANTT_START_COLOR = base.Columns["WGANTT_START_COLOR"];
			columnWGANTT_END_SHAPE = base.Columns["WGANTT_END_SHAPE"];
			columnWGANTT_END_COLOR = base.Columns["WGANTT_END_COLOR"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWGANTT_SCHEME_UID = new DataColumn("WGANTT_SCHEME_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_SCHEME_UID);
			columnWGANTT_STYLE_ID = new DataColumn("WGANTT_STYLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_STYLE_ID);
			columnWGANTT_SHOW = new DataColumn("WGANTT_SHOW", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_SHOW);
			columnWGANTT_BAR_TYPE = new DataColumn("WGANTT_BAR_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_BAR_TYPE);
			columnWGANTT_BAR_PATTERN = new DataColumn("WGANTT_BAR_PATTERN", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_BAR_PATTERN);
			columnWGANTT_BAR_COLOR = new DataColumn("WGANTT_BAR_COLOR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_BAR_COLOR);
			columnWGANTT_START_SHAPE = new DataColumn("WGANTT_START_SHAPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_START_SHAPE);
			columnWGANTT_START_COLOR = new DataColumn("WGANTT_START_COLOR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_START_COLOR);
			columnWGANTT_END_SHAPE = new DataColumn("WGANTT_END_SHAPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_END_SHAPE);
			columnWGANTT_END_COLOR = new DataColumn("WGANTT_END_COLOR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGANTT_END_COLOR);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GanttSettingsRow NewGanttSettingsRow()
		{
			return (GanttSettingsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GanttSettingsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GanttSettingsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GanttSettingsRowChanged != null)
			{
				this.GanttSettingsRowChanged(this, new GanttSettingsRowChangeEvent((GanttSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GanttSettingsRowChanging != null)
			{
				this.GanttSettingsRowChanging(this, new GanttSettingsRowChangeEvent((GanttSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GanttSettingsRowDeleted != null)
			{
				this.GanttSettingsRowDeleted(this, new GanttSettingsRowChangeEvent((GanttSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GanttSettingsRowDeleting != null)
			{
				this.GanttSettingsRowDeleting(this, new GanttSettingsRowChangeEvent((GanttSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGanttSettingsRow(GanttSettingsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			GanttSettingsDataSet ganttSettingsDataSet = new GanttSettingsDataSet();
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
			xmlSchemaAttribute.FixedValue = ganttSettingsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GanttSettingsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = ganttSettingsDataSet.GetSchemaSerializable();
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

	public class GanttSettingsRow : DataRow
	{
		private GanttSettingsDataTable tableGanttSettings;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WGANTT_SCHEME_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableGanttSettings.WGANTT_SCHEME_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_SCHEME_UID' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_SCHEME_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_STYLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_STYLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_STYLE_ID' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_STYLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_SHOW
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_SHOWColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_SHOW' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_SHOWColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_BAR_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_BAR_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_BAR_TYPE' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_BAR_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_BAR_PATTERN
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_BAR_PATTERNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_BAR_PATTERN' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_BAR_PATTERNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_BAR_COLOR
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_BAR_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_BAR_COLOR' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_BAR_COLORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_START_SHAPE
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_START_SHAPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_START_SHAPE' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_START_SHAPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_START_COLOR
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_START_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_START_COLOR' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_START_COLORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_END_SHAPE
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_END_SHAPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_END_SHAPE' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_END_SHAPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGANTT_END_COLOR
		{
			get
			{
				try
				{
					return (int)base[tableGanttSettings.WGANTT_END_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGANTT_END_COLOR' in table 'GanttSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGanttSettings.WGANTT_END_COLORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GanttSettingsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGanttSettings = (GanttSettingsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_SCHEME_UIDNull()
		{
			return IsNull(tableGanttSettings.WGANTT_SCHEME_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_SCHEME_UIDNull()
		{
			base[tableGanttSettings.WGANTT_SCHEME_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_STYLE_IDNull()
		{
			return IsNull(tableGanttSettings.WGANTT_STYLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_STYLE_IDNull()
		{
			base[tableGanttSettings.WGANTT_STYLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_SHOWNull()
		{
			return IsNull(tableGanttSettings.WGANTT_SHOWColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_SHOWNull()
		{
			base[tableGanttSettings.WGANTT_SHOWColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_BAR_TYPENull()
		{
			return IsNull(tableGanttSettings.WGANTT_BAR_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_BAR_TYPENull()
		{
			base[tableGanttSettings.WGANTT_BAR_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_BAR_PATTERNNull()
		{
			return IsNull(tableGanttSettings.WGANTT_BAR_PATTERNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_BAR_PATTERNNull()
		{
			base[tableGanttSettings.WGANTT_BAR_PATTERNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_BAR_COLORNull()
		{
			return IsNull(tableGanttSettings.WGANTT_BAR_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_BAR_COLORNull()
		{
			base[tableGanttSettings.WGANTT_BAR_COLORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_START_SHAPENull()
		{
			return IsNull(tableGanttSettings.WGANTT_START_SHAPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_START_SHAPENull()
		{
			base[tableGanttSettings.WGANTT_START_SHAPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_START_COLORNull()
		{
			return IsNull(tableGanttSettings.WGANTT_START_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_START_COLORNull()
		{
			base[tableGanttSettings.WGANTT_START_COLORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_END_SHAPENull()
		{
			return IsNull(tableGanttSettings.WGANTT_END_SHAPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_END_SHAPENull()
		{
			base[tableGanttSettings.WGANTT_END_SHAPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGANTT_END_COLORNull()
		{
			return IsNull(tableGanttSettings.WGANTT_END_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGANTT_END_COLORNull()
		{
			base[tableGanttSettings.WGANTT_END_COLORColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class GanttSettingsRowChangeEvent : EventArgs
	{
		private GanttSettingsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GanttSettingsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GanttSettingsRowChangeEvent(GanttSettingsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private GanttSettingsDataTable tableGanttSettings;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GanttSettingsDataTable GanttSettings => tableGanttSettings;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GanttSettings, "WGANTT_BAR_TYPE", "WGANTT_END_COLOR", "WGANTT_BAR_COLOR", "WGANTT_END_SHAPE", "WGANTT_START_SHAPE", "WGANTT_BAR_PATTERN", "WGANTT_SCHEME_UID", "WGANTT_SHOW", "WGANTT_STYLE_ID", "WGANTT_START_COLOR");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GanttSettingsDataSet()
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
	protected GanttSettingsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["GanttSettings"] != null)
			{
				base.Tables.Add(new GanttSettingsDataTable(dataSet.Tables["GanttSettings"]));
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
		GanttSettingsDataSet ganttSettingsDataSet = (GanttSettingsDataSet)base.Clone();
		ganttSettingsDataSet.InitVars();
		ganttSettingsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return ganttSettingsDataSet;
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
			if (dataSet.Tables["GanttSettings"] != null)
			{
				base.Tables.Add(new GanttSettingsDataTable(dataSet.Tables["GanttSettings"]));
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
		tableGanttSettings = (GanttSettingsDataTable)base.Tables["GanttSettings"];
		if (initTable && tableGanttSettings != null)
		{
			tableGanttSettings.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "GanttSettingsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/GanttSettingsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableGanttSettings = new GanttSettingsDataTable();
		base.Tables.Add(tableGanttSettings);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeGanttSettings()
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
		GanttSettingsDataSet ganttSettingsDataSet = new GanttSettingsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = ganttSettingsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = ganttSettingsDataSet.GetSchemaSerializable();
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
