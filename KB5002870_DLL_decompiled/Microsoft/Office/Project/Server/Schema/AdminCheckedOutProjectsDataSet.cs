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
[XmlRoot("AdminCheckedOutProjectsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class AdminCheckedOutProjectsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CheckedOutProjectsRowChangeEventHandler(object sender, CheckedOutProjectsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class CheckedOutProjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPROJ_TYPE;

		private DataColumn columnPROJ_VERSION;

		private DataColumn columnRES_NAME;

		private DataColumn columnWRES_EMAIL;

		private DataColumn columnPROJ_CHECKOUTDATE;

		private DataColumn columnQUEUE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_TYPEColumn => columnPROJ_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_VERSIONColumn => columnPROJ_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAILColumn => columnWRES_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_CHECKOUTDATEColumn => columnPROJ_CHECKOUTDATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QUEUE_STATUSColumn => columnQUEUE_STATUS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CheckedOutProjectsRow this[int index] => (CheckedOutProjectsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CheckedOutProjectsRowChangeEventHandler CheckedOutProjectsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CheckedOutProjectsRowChangeEventHandler CheckedOutProjectsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CheckedOutProjectsRowChangeEventHandler CheckedOutProjectsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CheckedOutProjectsRowChangeEventHandler CheckedOutProjectsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CheckedOutProjectsDataTable()
		{
			base.TableName = "CheckedOutProjects";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CheckedOutProjectsDataTable(DataTable table)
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
		protected CheckedOutProjectsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCheckedOutProjectsRow(CheckedOutProjectsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CheckedOutProjectsRow AddCheckedOutProjectsRow(Guid PROJ_UID, string PROJ_NAME, int PROJ_TYPE, string PROJ_VERSION, string RES_NAME, string WRES_EMAIL, DateTime PROJ_CHECKOUTDATE, int QUEUE_STATUS)
		{
			CheckedOutProjectsRow checkedOutProjectsRow = (CheckedOutProjectsRow)NewRow();
			object[] itemArray = new object[8] { PROJ_UID, PROJ_NAME, PROJ_TYPE, PROJ_VERSION, RES_NAME, WRES_EMAIL, PROJ_CHECKOUTDATE, QUEUE_STATUS };
			checkedOutProjectsRow.ItemArray = itemArray;
			base.Rows.Add(checkedOutProjectsRow);
			return checkedOutProjectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CheckedOutProjectsRow FindByPROJ_UID(Guid PROJ_UID)
		{
			return (CheckedOutProjectsRow)base.Rows.Find(new object[1] { PROJ_UID });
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
			CheckedOutProjectsDataTable checkedOutProjectsDataTable = (CheckedOutProjectsDataTable)base.Clone();
			checkedOutProjectsDataTable.InitVars();
			return checkedOutProjectsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CheckedOutProjectsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPROJ_TYPE = base.Columns["PROJ_TYPE"];
			columnPROJ_VERSION = base.Columns["PROJ_VERSION"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnWRES_EMAIL = base.Columns["WRES_EMAIL"];
			columnPROJ_CHECKOUTDATE = base.Columns["PROJ_CHECKOUTDATE"];
			columnQUEUE_STATUS = base.Columns["QUEUE_STATUS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPROJ_TYPE = new DataColumn("PROJ_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROJ_TYPE);
			columnPROJ_VERSION = new DataColumn("PROJ_VERSION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_VERSION);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnWRES_EMAIL = new DataColumn("WRES_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL);
			columnPROJ_CHECKOUTDATE = new DataColumn("PROJ_CHECKOUTDATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPROJ_CHECKOUTDATE);
			columnQUEUE_STATUS = new DataColumn("QUEUE_STATUS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnQUEUE_STATUS);
			base.Constraints.Add(new UniqueConstraint("AdminCheckedOutProjectsDataSetKey1", new DataColumn[1] { columnPROJ_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.Unique = true;
			columnPROJ_TYPE.AllowDBNull = false;
			columnRES_NAME.AllowDBNull = false;
			columnQUEUE_STATUS.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CheckedOutProjectsRow NewCheckedOutProjectsRow()
		{
			return (CheckedOutProjectsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CheckedOutProjectsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CheckedOutProjectsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CheckedOutProjectsRowChanged != null)
			{
				this.CheckedOutProjectsRowChanged(this, new CheckedOutProjectsRowChangeEvent((CheckedOutProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CheckedOutProjectsRowChanging != null)
			{
				this.CheckedOutProjectsRowChanging(this, new CheckedOutProjectsRowChangeEvent((CheckedOutProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CheckedOutProjectsRowDeleted != null)
			{
				this.CheckedOutProjectsRowDeleted(this, new CheckedOutProjectsRowChangeEvent((CheckedOutProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CheckedOutProjectsRowDeleting != null)
			{
				this.CheckedOutProjectsRowDeleting(this, new CheckedOutProjectsRowChangeEvent((CheckedOutProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCheckedOutProjectsRow(CheckedOutProjectsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			AdminCheckedOutProjectsDataSet adminCheckedOutProjectsDataSet = new AdminCheckedOutProjectsDataSet();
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
			xmlSchemaAttribute.FixedValue = adminCheckedOutProjectsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CheckedOutProjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = adminCheckedOutProjectsDataSet.GetSchemaSerializable();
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

	public class CheckedOutProjectsRow : DataRow
	{
		private CheckedOutProjectsDataTable tableCheckedOutProjects;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableCheckedOutProjects.PROJ_UIDColumn];
			}
			set
			{
				base[tableCheckedOutProjects.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_NAME
		{
			get
			{
				try
				{
					return (string)base[tableCheckedOutProjects.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'CheckedOutProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCheckedOutProjects.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROJ_TYPE
		{
			get
			{
				return (int)base[tableCheckedOutProjects.PROJ_TYPEColumn];
			}
			set
			{
				base[tableCheckedOutProjects.PROJ_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJ_VERSION
		{
			get
			{
				try
				{
					return (string)base[tableCheckedOutProjects.PROJ_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_VERSION' in table 'CheckedOutProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCheckedOutProjects.PROJ_VERSIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				return (string)base[tableCheckedOutProjects.RES_NAMEColumn];
			}
			set
			{
				base[tableCheckedOutProjects.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WRES_EMAIL
		{
			get
			{
				try
				{
					return (string)base[tableCheckedOutProjects.WRES_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL' in table 'CheckedOutProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCheckedOutProjects.WRES_EMAILColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PROJ_CHECKOUTDATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableCheckedOutProjects.PROJ_CHECKOUTDATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_CHECKOUTDATE' in table 'CheckedOutProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCheckedOutProjects.PROJ_CHECKOUTDATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int QUEUE_STATUS
		{
			get
			{
				return (int)base[tableCheckedOutProjects.QUEUE_STATUSColumn];
			}
			set
			{
				base[tableCheckedOutProjects.QUEUE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CheckedOutProjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCheckedOutProjects = (CheckedOutProjectsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableCheckedOutProjects.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableCheckedOutProjects.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_VERSIONNull()
		{
			return IsNull(tableCheckedOutProjects.PROJ_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_VERSIONNull()
		{
			base[tableCheckedOutProjects.PROJ_VERSIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAILNull()
		{
			return IsNull(tableCheckedOutProjects.WRES_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAILNull()
		{
			base[tableCheckedOutProjects.WRES_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_CHECKOUTDATENull()
		{
			return IsNull(tableCheckedOutProjects.PROJ_CHECKOUTDATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_CHECKOUTDATENull()
		{
			base[tableCheckedOutProjects.PROJ_CHECKOUTDATEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CheckedOutProjectsRowChangeEvent : EventArgs
	{
		private CheckedOutProjectsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CheckedOutProjectsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CheckedOutProjectsRowChangeEvent(CheckedOutProjectsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private CheckedOutProjectsDataTable tableCheckedOutProjects;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CheckedOutProjectsDataTable CheckedOutProjects => tableCheckedOutProjects;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CheckedOutProjects, "WRES_EMAIL", "PROJ_NAME", "PROJ_CHECKOUTDATE", "QUEUE_STATUS", "PROJ_TYPE", "RES_NAME", "PROJ_UID", "PROJ_VERSION");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AdminCheckedOutProjectsDataSet()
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
	protected AdminCheckedOutProjectsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["CheckedOutProjects"] != null)
			{
				base.Tables.Add(new CheckedOutProjectsDataTable(dataSet.Tables["CheckedOutProjects"]));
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
		AdminCheckedOutProjectsDataSet adminCheckedOutProjectsDataSet = (AdminCheckedOutProjectsDataSet)base.Clone();
		adminCheckedOutProjectsDataSet.InitVars();
		adminCheckedOutProjectsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return adminCheckedOutProjectsDataSet;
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
			if (dataSet.Tables["CheckedOutProjects"] != null)
			{
				base.Tables.Add(new CheckedOutProjectsDataTable(dataSet.Tables["CheckedOutProjects"]));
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
		tableCheckedOutProjects = (CheckedOutProjectsDataTable)base.Tables["CheckedOutProjects"];
		if (initTable && tableCheckedOutProjects != null)
		{
			tableCheckedOutProjects.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "AdminCheckedOutProjectsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/AdminCheckedOutProjectsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableCheckedOutProjects = new CheckedOutProjectsDataTable();
		base.Tables.Add(tableCheckedOutProjects);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCheckedOutProjects()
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
		AdminCheckedOutProjectsDataSet adminCheckedOutProjectsDataSet = new AdminCheckedOutProjectsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = adminCheckedOutProjectsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = adminCheckedOutProjectsDataSet.GetSchemaSerializable();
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
