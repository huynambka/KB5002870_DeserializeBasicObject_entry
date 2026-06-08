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
[XmlRoot("TimesheetLineClassDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class TimesheetLineClassDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void LineClassesRowChangeEventHandler(object sender, LineClassesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DepartmentsRowChangeEventHandler(object sender, DepartmentsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class LineClassesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_LINE_CLASS_UID;

		private DataColumn columnTS_LINE_CLASS_NAME;

		private DataColumn columnTS_LINE_CLASS_IS_EDITABLE;

		private DataColumn columnTS_LINE_CLASS_DESC;

		private DataColumn columnTS_LINE_CLASS_IS_DISABLED;

		private DataColumn columnTS_LINE_CLASS_ALWAYS_DISPLAY;

		private DataColumn columnTS_LINE_CLASS_TYPE;

		private DataColumn columnTS_LINE_CLASS_NEED_APPROVAL;

		private DataColumn columnTS_LINE_CLASS_ORGANIZATION;

		private DataColumn columnMOD_DATE;

		private DataColumn columnTS_LINE_CLASS_MULTILINE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_UIDColumn => columnTS_LINE_CLASS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_NAMEColumn => columnTS_LINE_CLASS_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_IS_EDITABLEColumn => columnTS_LINE_CLASS_IS_EDITABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_DESCColumn => columnTS_LINE_CLASS_DESC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_IS_DISABLEDColumn => columnTS_LINE_CLASS_IS_DISABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_ALWAYS_DISPLAYColumn => columnTS_LINE_CLASS_ALWAYS_DISPLAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_TYPEColumn => columnTS_LINE_CLASS_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_NEED_APPROVALColumn => columnTS_LINE_CLASS_NEED_APPROVAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_ORGANIZATIONColumn => columnTS_LINE_CLASS_ORGANIZATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_MULTILINEColumn => columnTS_LINE_CLASS_MULTILINE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LineClassesRow this[int index] => (LineClassesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LineClassesRowChangeEventHandler LineClassesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LineClassesRowChangeEventHandler LineClassesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LineClassesRowChangeEventHandler LineClassesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event LineClassesRowChangeEventHandler LineClassesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LineClassesDataTable()
		{
			base.TableName = "LineClasses";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LineClassesDataTable(DataTable table)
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
		protected LineClassesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddLineClassesRow(LineClassesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LineClassesRow AddLineClassesRow(Guid TS_LINE_CLASS_UID, string TS_LINE_CLASS_NAME, bool TS_LINE_CLASS_IS_EDITABLE, string TS_LINE_CLASS_DESC, bool TS_LINE_CLASS_IS_DISABLED, bool TS_LINE_CLASS_ALWAYS_DISPLAY, byte TS_LINE_CLASS_TYPE, bool TS_LINE_CLASS_NEED_APPROVAL, string TS_LINE_CLASS_ORGANIZATION, DateTime MOD_DATE, bool TS_LINE_CLASS_MULTILINE)
		{
			LineClassesRow lineClassesRow = (LineClassesRow)NewRow();
			object[] itemArray = new object[11]
			{
				TS_LINE_CLASS_UID, TS_LINE_CLASS_NAME, TS_LINE_CLASS_IS_EDITABLE, TS_LINE_CLASS_DESC, TS_LINE_CLASS_IS_DISABLED, TS_LINE_CLASS_ALWAYS_DISPLAY, TS_LINE_CLASS_TYPE, TS_LINE_CLASS_NEED_APPROVAL, TS_LINE_CLASS_ORGANIZATION, MOD_DATE,
				TS_LINE_CLASS_MULTILINE
			};
			lineClassesRow.ItemArray = itemArray;
			base.Rows.Add(lineClassesRow);
			return lineClassesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LineClassesRow FindByTS_LINE_CLASS_UID(Guid TS_LINE_CLASS_UID)
		{
			return (LineClassesRow)base.Rows.Find(new object[1] { TS_LINE_CLASS_UID });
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
			LineClassesDataTable lineClassesDataTable = (LineClassesDataTable)base.Clone();
			lineClassesDataTable.InitVars();
			return lineClassesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LineClassesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_LINE_CLASS_UID = base.Columns["TS_LINE_CLASS_UID"];
			columnTS_LINE_CLASS_NAME = base.Columns["TS_LINE_CLASS_NAME"];
			columnTS_LINE_CLASS_IS_EDITABLE = base.Columns["TS_LINE_CLASS_IS_EDITABLE"];
			columnTS_LINE_CLASS_DESC = base.Columns["TS_LINE_CLASS_DESC"];
			columnTS_LINE_CLASS_IS_DISABLED = base.Columns["TS_LINE_CLASS_IS_DISABLED"];
			columnTS_LINE_CLASS_ALWAYS_DISPLAY = base.Columns["TS_LINE_CLASS_ALWAYS_DISPLAY"];
			columnTS_LINE_CLASS_TYPE = base.Columns["TS_LINE_CLASS_TYPE"];
			columnTS_LINE_CLASS_NEED_APPROVAL = base.Columns["TS_LINE_CLASS_NEED_APPROVAL"];
			columnTS_LINE_CLASS_ORGANIZATION = base.Columns["TS_LINE_CLASS_ORGANIZATION"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnTS_LINE_CLASS_MULTILINE = base.Columns["TS_LINE_CLASS_MULTILINE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_LINE_CLASS_UID = new DataColumn("TS_LINE_CLASS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_UID);
			columnTS_LINE_CLASS_NAME = new DataColumn("TS_LINE_CLASS_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_NAME);
			columnTS_LINE_CLASS_IS_EDITABLE = new DataColumn("TS_LINE_CLASS_IS_EDITABLE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_IS_EDITABLE);
			columnTS_LINE_CLASS_DESC = new DataColumn("TS_LINE_CLASS_DESC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_DESC);
			columnTS_LINE_CLASS_IS_DISABLED = new DataColumn("TS_LINE_CLASS_IS_DISABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_IS_DISABLED);
			columnTS_LINE_CLASS_ALWAYS_DISPLAY = new DataColumn("TS_LINE_CLASS_ALWAYS_DISPLAY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_ALWAYS_DISPLAY);
			columnTS_LINE_CLASS_TYPE = new DataColumn("TS_LINE_CLASS_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_TYPE);
			columnTS_LINE_CLASS_NEED_APPROVAL = new DataColumn("TS_LINE_CLASS_NEED_APPROVAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_NEED_APPROVAL);
			columnTS_LINE_CLASS_ORGANIZATION = new DataColumn("TS_LINE_CLASS_ORGANIZATION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_ORGANIZATION);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnTS_LINE_CLASS_MULTILINE = new DataColumn("TS_LINE_CLASS_MULTILINE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_MULTILINE);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnTS_LINE_CLASS_UID }, isPrimaryKey: true));
			columnTS_LINE_CLASS_UID.AllowDBNull = false;
			columnTS_LINE_CLASS_UID.Unique = true;
			columnTS_LINE_CLASS_ORGANIZATION.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LineClassesRow NewLineClassesRow()
		{
			return (LineClassesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LineClassesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LineClassesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.LineClassesRowChanged != null)
			{
				this.LineClassesRowChanged(this, new LineClassesRowChangeEvent((LineClassesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.LineClassesRowChanging != null)
			{
				this.LineClassesRowChanging(this, new LineClassesRowChangeEvent((LineClassesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.LineClassesRowDeleted != null)
			{
				this.LineClassesRowDeleted(this, new LineClassesRowChangeEvent((LineClassesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.LineClassesRowDeleting != null)
			{
				this.LineClassesRowDeleting(this, new LineClassesRowChangeEvent((LineClassesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveLineClassesRow(LineClassesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetLineClassDataSet timesheetLineClassDataSet = new TimesheetLineClassDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetLineClassDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LineClassesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetLineClassDataSet.GetSchemaSerializable();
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

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class DepartmentsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTS_LINE_CLASS_UID;

		private DataColumn columnTS_LINE_CLASS_DEPARTMENT_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_UIDColumn => columnTS_LINE_CLASS_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TS_LINE_CLASS_DEPARTMENT_UIDColumn => columnTS_LINE_CLASS_DEPARTMENT_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRow this[int index] => (DepartmentsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DepartmentsRowChangeEventHandler DepartmentsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DepartmentsRowChangeEventHandler DepartmentsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DepartmentsRowChangeEventHandler DepartmentsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DepartmentsRowChangeEventHandler DepartmentsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsDataTable()
		{
			base.TableName = "Departments";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DepartmentsDataTable(DataTable table)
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
		protected DepartmentsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDepartmentsRow(DepartmentsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRow AddDepartmentsRow(Guid TS_LINE_CLASS_UID, Guid TS_LINE_CLASS_DEPARTMENT_UID)
		{
			DepartmentsRow departmentsRow = (DepartmentsRow)NewRow();
			object[] itemArray = new object[2] { TS_LINE_CLASS_UID, TS_LINE_CLASS_DEPARTMENT_UID };
			departmentsRow.ItemArray = itemArray;
			base.Rows.Add(departmentsRow);
			return departmentsRow;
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
			DepartmentsDataTable departmentsDataTable = (DepartmentsDataTable)base.Clone();
			departmentsDataTable.InitVars();
			return departmentsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DepartmentsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTS_LINE_CLASS_UID = base.Columns["TS_LINE_CLASS_UID"];
			columnTS_LINE_CLASS_DEPARTMENT_UID = base.Columns["TS_LINE_CLASS_DEPARTMENT_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTS_LINE_CLASS_UID = new DataColumn("TS_LINE_CLASS_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_UID);
			columnTS_LINE_CLASS_DEPARTMENT_UID = new DataColumn("TS_LINE_CLASS_DEPARTMENT_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTS_LINE_CLASS_DEPARTMENT_UID);
			columnTS_LINE_CLASS_UID.AllowDBNull = false;
			columnTS_LINE_CLASS_DEPARTMENT_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRow NewDepartmentsRow()
		{
			return (DepartmentsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DepartmentsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DepartmentsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DepartmentsRowChanged != null)
			{
				this.DepartmentsRowChanged(this, new DepartmentsRowChangeEvent((DepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DepartmentsRowChanging != null)
			{
				this.DepartmentsRowChanging(this, new DepartmentsRowChangeEvent((DepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DepartmentsRowDeleted != null)
			{
				this.DepartmentsRowDeleted(this, new DepartmentsRowChangeEvent((DepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DepartmentsRowDeleting != null)
			{
				this.DepartmentsRowDeleting(this, new DepartmentsRowChangeEvent((DepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDepartmentsRow(DepartmentsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			TimesheetLineClassDataSet timesheetLineClassDataSet = new TimesheetLineClassDataSet();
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
			xmlSchemaAttribute.FixedValue = timesheetLineClassDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DepartmentsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = timesheetLineClassDataSet.GetSchemaSerializable();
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

	public class LineClassesRow : DataRow
	{
		private LineClassesDataTable tableLineClasses;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_CLASS_UID
		{
			get
			{
				return (Guid)base[tableLineClasses.TS_LINE_CLASS_UIDColumn];
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CLASS_NAME
		{
			get
			{
				try
				{
					return (string)base[tableLineClasses.TS_LINE_CLASS_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CLASS_NAME' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_LINE_CLASS_IS_EDITABLE
		{
			get
			{
				try
				{
					return (bool)base[tableLineClasses.TS_LINE_CLASS_IS_EDITABLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CLASS_IS_EDITABLE' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_IS_EDITABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CLASS_DESC
		{
			get
			{
				try
				{
					return (string)base[tableLineClasses.TS_LINE_CLASS_DESCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CLASS_DESC' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_DESCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_LINE_CLASS_IS_DISABLED
		{
			get
			{
				try
				{
					return (bool)base[tableLineClasses.TS_LINE_CLASS_IS_DISABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CLASS_IS_DISABLED' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_IS_DISABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_LINE_CLASS_ALWAYS_DISPLAY
		{
			get
			{
				try
				{
					return (bool)base[tableLineClasses.TS_LINE_CLASS_ALWAYS_DISPLAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CLASS_ALWAYS_DISPLAY' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_ALWAYS_DISPLAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte TS_LINE_CLASS_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableLineClasses.TS_LINE_CLASS_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CLASS_TYPE' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_LINE_CLASS_NEED_APPROVAL
		{
			get
			{
				try
				{
					return (bool)base[tableLineClasses.TS_LINE_CLASS_NEED_APPROVALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CLASS_NEED_APPROVAL' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_NEED_APPROVALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TS_LINE_CLASS_ORGANIZATION
		{
			get
			{
				return (string)base[tableLineClasses.TS_LINE_CLASS_ORGANIZATIONColumn];
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_ORGANIZATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableLineClasses.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TS_LINE_CLASS_MULTILINE
		{
			get
			{
				try
				{
					return (bool)base[tableLineClasses.TS_LINE_CLASS_MULTILINEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TS_LINE_CLASS_MULTILINE' in table 'LineClasses' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLineClasses.TS_LINE_CLASS_MULTILINEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal LineClassesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLineClasses = (LineClassesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CLASS_NAMENull()
		{
			return IsNull(tableLineClasses.TS_LINE_CLASS_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CLASS_NAMENull()
		{
			base[tableLineClasses.TS_LINE_CLASS_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CLASS_IS_EDITABLENull()
		{
			return IsNull(tableLineClasses.TS_LINE_CLASS_IS_EDITABLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CLASS_IS_EDITABLENull()
		{
			base[tableLineClasses.TS_LINE_CLASS_IS_EDITABLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CLASS_DESCNull()
		{
			return IsNull(tableLineClasses.TS_LINE_CLASS_DESCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CLASS_DESCNull()
		{
			base[tableLineClasses.TS_LINE_CLASS_DESCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CLASS_IS_DISABLEDNull()
		{
			return IsNull(tableLineClasses.TS_LINE_CLASS_IS_DISABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CLASS_IS_DISABLEDNull()
		{
			base[tableLineClasses.TS_LINE_CLASS_IS_DISABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CLASS_ALWAYS_DISPLAYNull()
		{
			return IsNull(tableLineClasses.TS_LINE_CLASS_ALWAYS_DISPLAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CLASS_ALWAYS_DISPLAYNull()
		{
			base[tableLineClasses.TS_LINE_CLASS_ALWAYS_DISPLAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CLASS_TYPENull()
		{
			return IsNull(tableLineClasses.TS_LINE_CLASS_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CLASS_TYPENull()
		{
			base[tableLineClasses.TS_LINE_CLASS_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CLASS_NEED_APPROVALNull()
		{
			return IsNull(tableLineClasses.TS_LINE_CLASS_NEED_APPROVALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CLASS_NEED_APPROVALNull()
		{
			base[tableLineClasses.TS_LINE_CLASS_NEED_APPROVALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableLineClasses.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableLineClasses.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTS_LINE_CLASS_MULTILINENull()
		{
			return IsNull(tableLineClasses.TS_LINE_CLASS_MULTILINEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTS_LINE_CLASS_MULTILINENull()
		{
			base[tableLineClasses.TS_LINE_CLASS_MULTILINEColumn] = Convert.DBNull;
		}
	}

	public class DepartmentsRow : DataRow
	{
		private DepartmentsDataTable tableDepartments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_CLASS_UID
		{
			get
			{
				return (Guid)base[tableDepartments.TS_LINE_CLASS_UIDColumn];
			}
			set
			{
				base[tableDepartments.TS_LINE_CLASS_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TS_LINE_CLASS_DEPARTMENT_UID
		{
			get
			{
				return (Guid)base[tableDepartments.TS_LINE_CLASS_DEPARTMENT_UIDColumn];
			}
			set
			{
				base[tableDepartments.TS_LINE_CLASS_DEPARTMENT_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DepartmentsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDepartments = (DepartmentsDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class LineClassesRowChangeEvent : EventArgs
	{
		private LineClassesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LineClassesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public LineClassesRowChangeEvent(LineClassesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DepartmentsRowChangeEvent : EventArgs
	{
		private DepartmentsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRowChangeEvent(DepartmentsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private LineClassesDataTable tableLineClasses;

	private DepartmentsDataTable tableDepartments;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LineClassesDataTable LineClasses => tableLineClasses;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DepartmentsDataTable Departments => tableDepartments;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Departments, "TS_LINE_CLASS_DEPARTMENT_UID", "TS_LINE_CLASS_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(LineClasses, "TS_LINE_CLASS_ORGANIZATION", "TS_LINE_CLASS_MULTILINE", "TS_LINE_CLASS_NAME", "TS_LINE_CLASS_IS_EDITABLE", "TS_LINE_CLASS_DESC", "TS_LINE_CLASS_IS_DISABLED", "TS_LINE_CLASS_TYPE", "MOD_DATE", "TS_LINE_CLASS_UID", "TS_LINE_CLASS_ALWAYS_DISPLAY", "TS_LINE_CLASS_NEED_APPROVAL");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TimesheetLineClassDataSet()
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
	protected TimesheetLineClassDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["LineClasses"] != null)
			{
				base.Tables.Add(new LineClassesDataTable(dataSet.Tables["LineClasses"]));
			}
			if (dataSet.Tables["Departments"] != null)
			{
				base.Tables.Add(new DepartmentsDataTable(dataSet.Tables["Departments"]));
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
		TimesheetLineClassDataSet timesheetLineClassDataSet = (TimesheetLineClassDataSet)base.Clone();
		timesheetLineClassDataSet.InitVars();
		timesheetLineClassDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return timesheetLineClassDataSet;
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
			if (dataSet.Tables["LineClasses"] != null)
			{
				base.Tables.Add(new LineClassesDataTable(dataSet.Tables["LineClasses"]));
			}
			if (dataSet.Tables["Departments"] != null)
			{
				base.Tables.Add(new DepartmentsDataTable(dataSet.Tables["Departments"]));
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
		tableLineClasses = (LineClassesDataTable)base.Tables["LineClasses"];
		if (initTable && tableLineClasses != null)
		{
			tableLineClasses.InitVars();
		}
		tableDepartments = (DepartmentsDataTable)base.Tables["Departments"];
		if (initTable && tableDepartments != null)
		{
			tableDepartments.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "TimesheetLineClassDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/TimesheetLineClassDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableLineClasses = new LineClassesDataTable();
		base.Tables.Add(tableLineClasses);
		tableDepartments = new DepartmentsDataTable();
		base.Tables.Add(tableDepartments);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeLineClasses()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDepartments()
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
		TimesheetLineClassDataSet timesheetLineClassDataSet = new TimesheetLineClassDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = timesheetLineClassDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = timesheetLineClassDataSet.GetSchemaSerializable();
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
