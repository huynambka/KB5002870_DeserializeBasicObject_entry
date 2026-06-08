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
[XmlRoot("GroupSettingsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class GroupSettingsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void GroupSettingsRowChangeEventHandler(object sender, GroupSettingsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class GroupSettingsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWGROUP_SCHEME_UID;

		private DataColumn columnWGROUP_STYLE_ID;

		private DataColumn columnWGROUP_ROW_COLOR;

		private DataColumn columnWGROUP_ROW_PATTERN;

		private DataColumn columnWGROUP_TEXT_COLOR;

		private DataColumn columnWGROUP_FONT_STYLE;

		private DataColumn columnWGROUP_SCHEME_ORDER;

		private DataColumn columnWGROUP_SCHEME_NAME;

		private DataColumn columnWGROUP_STYLE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_SCHEME_UIDColumn => columnWGROUP_SCHEME_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_STYLE_IDColumn => columnWGROUP_STYLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_ROW_COLORColumn => columnWGROUP_ROW_COLOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_ROW_PATTERNColumn => columnWGROUP_ROW_PATTERN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_TEXT_COLORColumn => columnWGROUP_TEXT_COLOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_FONT_STYLEColumn => columnWGROUP_FONT_STYLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_SCHEME_ORDERColumn => columnWGROUP_SCHEME_ORDER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_SCHEME_NAMEColumn => columnWGROUP_SCHEME_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WGROUP_STYLE_NAMEColumn => columnWGROUP_STYLE_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupSettingsRow this[int index] => (GroupSettingsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupSettingsRowChangeEventHandler GroupSettingsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupSettingsRowChangeEventHandler GroupSettingsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupSettingsRowChangeEventHandler GroupSettingsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event GroupSettingsRowChangeEventHandler GroupSettingsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupSettingsDataTable()
		{
			base.TableName = "GroupSettings";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupSettingsDataTable(DataTable table)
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
		protected GroupSettingsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddGroupSettingsRow(GroupSettingsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupSettingsRow AddGroupSettingsRow(Guid WGROUP_SCHEME_UID, int WGROUP_STYLE_ID, int WGROUP_ROW_COLOR, int WGROUP_ROW_PATTERN, int WGROUP_TEXT_COLOR, int WGROUP_FONT_STYLE, int WGROUP_SCHEME_ORDER, string WGROUP_SCHEME_NAME, string WGROUP_STYLE_NAME)
		{
			GroupSettingsRow groupSettingsRow = (GroupSettingsRow)NewRow();
			object[] itemArray = new object[9] { WGROUP_SCHEME_UID, WGROUP_STYLE_ID, WGROUP_ROW_COLOR, WGROUP_ROW_PATTERN, WGROUP_TEXT_COLOR, WGROUP_FONT_STYLE, WGROUP_SCHEME_ORDER, WGROUP_SCHEME_NAME, WGROUP_STYLE_NAME };
			groupSettingsRow.ItemArray = itemArray;
			base.Rows.Add(groupSettingsRow);
			return groupSettingsRow;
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
			GroupSettingsDataTable groupSettingsDataTable = (GroupSettingsDataTable)base.Clone();
			groupSettingsDataTable.InitVars();
			return groupSettingsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new GroupSettingsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWGROUP_SCHEME_UID = base.Columns["WGROUP_SCHEME_UID"];
			columnWGROUP_STYLE_ID = base.Columns["WGROUP_STYLE_ID"];
			columnWGROUP_ROW_COLOR = base.Columns["WGROUP_ROW_COLOR"];
			columnWGROUP_ROW_PATTERN = base.Columns["WGROUP_ROW_PATTERN"];
			columnWGROUP_TEXT_COLOR = base.Columns["WGROUP_TEXT_COLOR"];
			columnWGROUP_FONT_STYLE = base.Columns["WGROUP_FONT_STYLE"];
			columnWGROUP_SCHEME_ORDER = base.Columns["WGROUP_SCHEME_ORDER"];
			columnWGROUP_SCHEME_NAME = base.Columns["WGROUP_SCHEME_NAME"];
			columnWGROUP_STYLE_NAME = base.Columns["WGROUP_STYLE_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWGROUP_SCHEME_UID = new DataColumn("WGROUP_SCHEME_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_SCHEME_UID);
			columnWGROUP_STYLE_ID = new DataColumn("WGROUP_STYLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_STYLE_ID);
			columnWGROUP_ROW_COLOR = new DataColumn("WGROUP_ROW_COLOR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_ROW_COLOR);
			columnWGROUP_ROW_PATTERN = new DataColumn("WGROUP_ROW_PATTERN", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_ROW_PATTERN);
			columnWGROUP_TEXT_COLOR = new DataColumn("WGROUP_TEXT_COLOR", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_TEXT_COLOR);
			columnWGROUP_FONT_STYLE = new DataColumn("WGROUP_FONT_STYLE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_FONT_STYLE);
			columnWGROUP_SCHEME_ORDER = new DataColumn("WGROUP_SCHEME_ORDER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_SCHEME_ORDER);
			columnWGROUP_SCHEME_NAME = new DataColumn("WGROUP_SCHEME_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_SCHEME_NAME);
			columnWGROUP_STYLE_NAME = new DataColumn("WGROUP_STYLE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWGROUP_STYLE_NAME);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupSettingsRow NewGroupSettingsRow()
		{
			return (GroupSettingsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new GroupSettingsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(GroupSettingsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.GroupSettingsRowChanged != null)
			{
				this.GroupSettingsRowChanged(this, new GroupSettingsRowChangeEvent((GroupSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.GroupSettingsRowChanging != null)
			{
				this.GroupSettingsRowChanging(this, new GroupSettingsRowChangeEvent((GroupSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.GroupSettingsRowDeleted != null)
			{
				this.GroupSettingsRowDeleted(this, new GroupSettingsRowChangeEvent((GroupSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.GroupSettingsRowDeleting != null)
			{
				this.GroupSettingsRowDeleting(this, new GroupSettingsRowChangeEvent((GroupSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveGroupSettingsRow(GroupSettingsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			GroupSettingsDataSet groupSettingsDataSet = new GroupSettingsDataSet();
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
			xmlSchemaAttribute.FixedValue = groupSettingsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "GroupSettingsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = groupSettingsDataSet.GetSchemaSerializable();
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

	public class GroupSettingsRow : DataRow
	{
		private GroupSettingsDataTable tableGroupSettings;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WGROUP_SCHEME_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableGroupSettings.WGROUP_SCHEME_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_SCHEME_UID' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_SCHEME_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGROUP_STYLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableGroupSettings.WGROUP_STYLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_STYLE_ID' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_STYLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGROUP_ROW_COLOR
		{
			get
			{
				try
				{
					return (int)base[tableGroupSettings.WGROUP_ROW_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_ROW_COLOR' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_ROW_COLORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGROUP_ROW_PATTERN
		{
			get
			{
				try
				{
					return (int)base[tableGroupSettings.WGROUP_ROW_PATTERNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_ROW_PATTERN' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_ROW_PATTERNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGROUP_TEXT_COLOR
		{
			get
			{
				try
				{
					return (int)base[tableGroupSettings.WGROUP_TEXT_COLORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_TEXT_COLOR' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_TEXT_COLORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGROUP_FONT_STYLE
		{
			get
			{
				try
				{
					return (int)base[tableGroupSettings.WGROUP_FONT_STYLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_FONT_STYLE' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_FONT_STYLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WGROUP_SCHEME_ORDER
		{
			get
			{
				try
				{
					return (int)base[tableGroupSettings.WGROUP_SCHEME_ORDERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_SCHEME_ORDER' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_SCHEME_ORDERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WGROUP_SCHEME_NAME
		{
			get
			{
				try
				{
					return (string)base[tableGroupSettings.WGROUP_SCHEME_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_SCHEME_NAME' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_SCHEME_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WGROUP_STYLE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableGroupSettings.WGROUP_STYLE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WGROUP_STYLE_NAME' in table 'GroupSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableGroupSettings.WGROUP_STYLE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal GroupSettingsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableGroupSettings = (GroupSettingsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_SCHEME_UIDNull()
		{
			return IsNull(tableGroupSettings.WGROUP_SCHEME_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_SCHEME_UIDNull()
		{
			base[tableGroupSettings.WGROUP_SCHEME_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_STYLE_IDNull()
		{
			return IsNull(tableGroupSettings.WGROUP_STYLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_STYLE_IDNull()
		{
			base[tableGroupSettings.WGROUP_STYLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_ROW_COLORNull()
		{
			return IsNull(tableGroupSettings.WGROUP_ROW_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_ROW_COLORNull()
		{
			base[tableGroupSettings.WGROUP_ROW_COLORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_ROW_PATTERNNull()
		{
			return IsNull(tableGroupSettings.WGROUP_ROW_PATTERNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_ROW_PATTERNNull()
		{
			base[tableGroupSettings.WGROUP_ROW_PATTERNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_TEXT_COLORNull()
		{
			return IsNull(tableGroupSettings.WGROUP_TEXT_COLORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_TEXT_COLORNull()
		{
			base[tableGroupSettings.WGROUP_TEXT_COLORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_FONT_STYLENull()
		{
			return IsNull(tableGroupSettings.WGROUP_FONT_STYLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_FONT_STYLENull()
		{
			base[tableGroupSettings.WGROUP_FONT_STYLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_SCHEME_ORDERNull()
		{
			return IsNull(tableGroupSettings.WGROUP_SCHEME_ORDERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_SCHEME_ORDERNull()
		{
			base[tableGroupSettings.WGROUP_SCHEME_ORDERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_SCHEME_NAMENull()
		{
			return IsNull(tableGroupSettings.WGROUP_SCHEME_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_SCHEME_NAMENull()
		{
			base[tableGroupSettings.WGROUP_SCHEME_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWGROUP_STYLE_NAMENull()
		{
			return IsNull(tableGroupSettings.WGROUP_STYLE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWGROUP_STYLE_NAMENull()
		{
			base[tableGroupSettings.WGROUP_STYLE_NAMEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class GroupSettingsRowChangeEvent : EventArgs
	{
		private GroupSettingsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupSettingsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public GroupSettingsRowChangeEvent(GroupSettingsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private GroupSettingsDataTable tableGroupSettings;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GroupSettingsDataTable GroupSettings => tableGroupSettings;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(GroupSettings, "WGROUP_ROW_PATTERN", "WGROUP_SCHEME_UID", "WGROUP_TEXT_COLOR", "WGROUP_ROW_COLOR", "WGROUP_STYLE_ID", "WGROUP_SCHEME_ORDER", "WGROUP_FONT_STYLE", "WGROUP_STYLE_NAME", "WGROUP_SCHEME_NAME");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public GroupSettingsDataSet()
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
	protected GroupSettingsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["GroupSettings"] != null)
			{
				base.Tables.Add(new GroupSettingsDataTable(dataSet.Tables["GroupSettings"]));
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
		GroupSettingsDataSet groupSettingsDataSet = (GroupSettingsDataSet)base.Clone();
		groupSettingsDataSet.InitVars();
		groupSettingsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return groupSettingsDataSet;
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
			if (dataSet.Tables["GroupSettings"] != null)
			{
				base.Tables.Add(new GroupSettingsDataTable(dataSet.Tables["GroupSettings"]));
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
		tableGroupSettings = (GroupSettingsDataTable)base.Tables["GroupSettings"];
		if (initTable && tableGroupSettings != null)
		{
			tableGroupSettings.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "GroupSettingsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/GroupSettingsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableGroupSettings = new GroupSettingsDataTable();
		base.Tables.Add(tableGroupSettings);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeGroupSettings()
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
		GroupSettingsDataSet groupSettingsDataSet = new GroupSettingsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = groupSettingsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = groupSettingsDataSet.GetSchemaSerializable();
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
