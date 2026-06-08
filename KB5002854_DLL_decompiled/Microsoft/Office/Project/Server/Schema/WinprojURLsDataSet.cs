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
[XmlRoot("WinprojURLsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class WinprojURLsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WinprojURLsRowChangeEventHandler(object sender, WinprojURLsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WinprojURLsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJECT_CENTER_URL;

		private DataColumn columnRESOURCE_CENTER_URL;

		private DataColumn columnPORTFOLIO_ANALYZER_URL;

		private DataColumn columnGLOBAL_ISSUES_URL;

		private DataColumn columnGLOBAL_RISKS_URL;

		private DataColumn columnGLOBAL_DOCUMENTS_URL;

		private DataColumn columnSTATUS_REPORTS_URL;

		private DataColumn columnAPPROVALS_URL;

		private DataColumn columnTIMESHEETS_URL;

		private DataColumn columnPROJECT_PERMISSIONS_URL;

		private DataColumn columnPROJECT_DETAILS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_CENTER_URLColumn => columnPROJECT_CENTER_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESOURCE_CENTER_URLColumn => columnRESOURCE_CENTER_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PORTFOLIO_ANALYZER_URLColumn => columnPORTFOLIO_ANALYZER_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GLOBAL_ISSUES_URLColumn => columnGLOBAL_ISSUES_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GLOBAL_RISKS_URLColumn => columnGLOBAL_RISKS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GLOBAL_DOCUMENTS_URLColumn => columnGLOBAL_DOCUMENTS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STATUS_REPORTS_URLColumn => columnSTATUS_REPORTS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn APPROVALS_URLColumn => columnAPPROVALS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TIMESHEETS_URLColumn => columnTIMESHEETS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_PERMISSIONS_URLColumn => columnPROJECT_PERMISSIONS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJECT_DETAILS_URLColumn => columnPROJECT_DETAILS_URL;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinprojURLsRow this[int index] => (WinprojURLsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WinprojURLsRowChangeEventHandler WinprojURLsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WinprojURLsRowChangeEventHandler WinprojURLsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WinprojURLsRowChangeEventHandler WinprojURLsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WinprojURLsRowChangeEventHandler WinprojURLsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinprojURLsDataTable()
		{
			base.TableName = "WinprojURLs";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WinprojURLsDataTable(DataTable table)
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
		protected WinprojURLsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWinprojURLsRow(WinprojURLsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinprojURLsRow AddWinprojURLsRow(string PROJECT_CENTER_URL, string RESOURCE_CENTER_URL, string PORTFOLIO_ANALYZER_URL, string GLOBAL_ISSUES_URL, string GLOBAL_RISKS_URL, string GLOBAL_DOCUMENTS_URL, string STATUS_REPORTS_URL, string APPROVALS_URL, string TIMESHEETS_URL, string PROJECT_PERMISSIONS_URL, string PROJECT_DETAILS_URL)
		{
			WinprojURLsRow winprojURLsRow = (WinprojURLsRow)NewRow();
			object[] itemArray = new object[11]
			{
				PROJECT_CENTER_URL, RESOURCE_CENTER_URL, PORTFOLIO_ANALYZER_URL, GLOBAL_ISSUES_URL, GLOBAL_RISKS_URL, GLOBAL_DOCUMENTS_URL, STATUS_REPORTS_URL, APPROVALS_URL, TIMESHEETS_URL, PROJECT_PERMISSIONS_URL,
				PROJECT_DETAILS_URL
			};
			winprojURLsRow.ItemArray = itemArray;
			base.Rows.Add(winprojURLsRow);
			return winprojURLsRow;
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
			WinprojURLsDataTable winprojURLsDataTable = (WinprojURLsDataTable)base.Clone();
			winprojURLsDataTable.InitVars();
			return winprojURLsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WinprojURLsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJECT_CENTER_URL = base.Columns["PROJECT_CENTER_URL"];
			columnRESOURCE_CENTER_URL = base.Columns["RESOURCE_CENTER_URL"];
			columnPORTFOLIO_ANALYZER_URL = base.Columns["PORTFOLIO_ANALYZER_URL"];
			columnGLOBAL_ISSUES_URL = base.Columns["GLOBAL_ISSUES_URL"];
			columnGLOBAL_RISKS_URL = base.Columns["GLOBAL_RISKS_URL"];
			columnGLOBAL_DOCUMENTS_URL = base.Columns["GLOBAL_DOCUMENTS_URL"];
			columnSTATUS_REPORTS_URL = base.Columns["STATUS_REPORTS_URL"];
			columnAPPROVALS_URL = base.Columns["APPROVALS_URL"];
			columnTIMESHEETS_URL = base.Columns["TIMESHEETS_URL"];
			columnPROJECT_PERMISSIONS_URL = base.Columns["PROJECT_PERMISSIONS_URL"];
			columnPROJECT_DETAILS_URL = base.Columns["PROJECT_DETAILS_URL"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJECT_CENTER_URL = new DataColumn("PROJECT_CENTER_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_CENTER_URL);
			columnRESOURCE_CENTER_URL = new DataColumn("RESOURCE_CENTER_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRESOURCE_CENTER_URL);
			columnPORTFOLIO_ANALYZER_URL = new DataColumn("PORTFOLIO_ANALYZER_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPORTFOLIO_ANALYZER_URL);
			columnGLOBAL_ISSUES_URL = new DataColumn("GLOBAL_ISSUES_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnGLOBAL_ISSUES_URL);
			columnGLOBAL_RISKS_URL = new DataColumn("GLOBAL_RISKS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnGLOBAL_RISKS_URL);
			columnGLOBAL_DOCUMENTS_URL = new DataColumn("GLOBAL_DOCUMENTS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnGLOBAL_DOCUMENTS_URL);
			columnSTATUS_REPORTS_URL = new DataColumn("STATUS_REPORTS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTATUS_REPORTS_URL);
			columnAPPROVALS_URL = new DataColumn("APPROVALS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAPPROVALS_URL);
			columnTIMESHEETS_URL = new DataColumn("TIMESHEETS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTIMESHEETS_URL);
			columnPROJECT_PERMISSIONS_URL = new DataColumn("PROJECT_PERMISSIONS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_PERMISSIONS_URL);
			columnPROJECT_DETAILS_URL = new DataColumn("PROJECT_DETAILS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJECT_DETAILS_URL);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinprojURLsRow NewWinprojURLsRow()
		{
			return (WinprojURLsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WinprojURLsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WinprojURLsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WinprojURLsRowChanged != null)
			{
				this.WinprojURLsRowChanged(this, new WinprojURLsRowChangeEvent((WinprojURLsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WinprojURLsRowChanging != null)
			{
				this.WinprojURLsRowChanging(this, new WinprojURLsRowChangeEvent((WinprojURLsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WinprojURLsRowDeleted != null)
			{
				this.WinprojURLsRowDeleted(this, new WinprojURLsRowChangeEvent((WinprojURLsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WinprojURLsRowDeleting != null)
			{
				this.WinprojURLsRowDeleting(this, new WinprojURLsRowChangeEvent((WinprojURLsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWinprojURLsRow(WinprojURLsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WinprojURLsDataSet winprojURLsDataSet = new WinprojURLsDataSet();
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
			xmlSchemaAttribute.FixedValue = winprojURLsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WinprojURLsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = winprojURLsDataSet.GetSchemaSerializable();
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

	public class WinprojURLsRow : DataRow
	{
		private WinprojURLsDataTable tableWinprojURLs;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_CENTER_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.PROJECT_CENTER_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_CENTER_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.PROJECT_CENTER_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RESOURCE_CENTER_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.RESOURCE_CENTER_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESOURCE_CENTER_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.RESOURCE_CENTER_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PORTFOLIO_ANALYZER_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.PORTFOLIO_ANALYZER_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PORTFOLIO_ANALYZER_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.PORTFOLIO_ANALYZER_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string GLOBAL_ISSUES_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.GLOBAL_ISSUES_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'GLOBAL_ISSUES_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.GLOBAL_ISSUES_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string GLOBAL_RISKS_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.GLOBAL_RISKS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'GLOBAL_RISKS_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.GLOBAL_RISKS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string GLOBAL_DOCUMENTS_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.GLOBAL_DOCUMENTS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'GLOBAL_DOCUMENTS_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.GLOBAL_DOCUMENTS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STATUS_REPORTS_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.STATUS_REPORTS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STATUS_REPORTS_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.STATUS_REPORTS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string APPROVALS_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.APPROVALS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'APPROVALS_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.APPROVALS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TIMESHEETS_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.TIMESHEETS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TIMESHEETS_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.TIMESHEETS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_PERMISSIONS_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.PROJECT_PERMISSIONS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_PERMISSIONS_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.PROJECT_PERMISSIONS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROJECT_DETAILS_URL
		{
			get
			{
				try
				{
					return (string)base[tableWinprojURLs.PROJECT_DETAILS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJECT_DETAILS_URL' in table 'WinprojURLs' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWinprojURLs.PROJECT_DETAILS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WinprojURLsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWinprojURLs = (WinprojURLsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_CENTER_URLNull()
		{
			return IsNull(tableWinprojURLs.PROJECT_CENTER_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_CENTER_URLNull()
		{
			base[tableWinprojURLs.PROJECT_CENTER_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESOURCE_CENTER_URLNull()
		{
			return IsNull(tableWinprojURLs.RESOURCE_CENTER_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESOURCE_CENTER_URLNull()
		{
			base[tableWinprojURLs.RESOURCE_CENTER_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPORTFOLIO_ANALYZER_URLNull()
		{
			return IsNull(tableWinprojURLs.PORTFOLIO_ANALYZER_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPORTFOLIO_ANALYZER_URLNull()
		{
			base[tableWinprojURLs.PORTFOLIO_ANALYZER_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsGLOBAL_ISSUES_URLNull()
		{
			return IsNull(tableWinprojURLs.GLOBAL_ISSUES_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetGLOBAL_ISSUES_URLNull()
		{
			base[tableWinprojURLs.GLOBAL_ISSUES_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsGLOBAL_RISKS_URLNull()
		{
			return IsNull(tableWinprojURLs.GLOBAL_RISKS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetGLOBAL_RISKS_URLNull()
		{
			base[tableWinprojURLs.GLOBAL_RISKS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsGLOBAL_DOCUMENTS_URLNull()
		{
			return IsNull(tableWinprojURLs.GLOBAL_DOCUMENTS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetGLOBAL_DOCUMENTS_URLNull()
		{
			base[tableWinprojURLs.GLOBAL_DOCUMENTS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTATUS_REPORTS_URLNull()
		{
			return IsNull(tableWinprojURLs.STATUS_REPORTS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTATUS_REPORTS_URLNull()
		{
			base[tableWinprojURLs.STATUS_REPORTS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAPPROVALS_URLNull()
		{
			return IsNull(tableWinprojURLs.APPROVALS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAPPROVALS_URLNull()
		{
			base[tableWinprojURLs.APPROVALS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTIMESHEETS_URLNull()
		{
			return IsNull(tableWinprojURLs.TIMESHEETS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTIMESHEETS_URLNull()
		{
			base[tableWinprojURLs.TIMESHEETS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_PERMISSIONS_URLNull()
		{
			return IsNull(tableWinprojURLs.PROJECT_PERMISSIONS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_PERMISSIONS_URLNull()
		{
			base[tableWinprojURLs.PROJECT_PERMISSIONS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJECT_DETAILS_URLNull()
		{
			return IsNull(tableWinprojURLs.PROJECT_DETAILS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJECT_DETAILS_URLNull()
		{
			base[tableWinprojURLs.PROJECT_DETAILS_URLColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WinprojURLsRowChangeEvent : EventArgs
	{
		private WinprojURLsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinprojURLsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WinprojURLsRowChangeEvent(WinprojURLsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WinprojURLsDataTable tableWinprojURLs;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WinprojURLsDataTable WinprojURLs => tableWinprojURLs;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WinprojURLs, "GLOBAL_DOCUMENTS_URL", "PROJECT_PERMISSIONS_URL", "APPROVALS_URL", "RESOURCE_CENTER_URL", "PROJECT_CENTER_URL", "GLOBAL_RISKS_URL", "PORTFOLIO_ANALYZER_URL", "STATUS_REPORTS_URL", "GLOBAL_ISSUES_URL", "TIMESHEETS_URL", "PROJECT_DETAILS_URL");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WinprojURLsDataSet()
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
	protected WinprojURLsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["WinprojURLs"] != null)
			{
				base.Tables.Add(new WinprojURLsDataTable(dataSet.Tables["WinprojURLs"]));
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
		WinprojURLsDataSet winprojURLsDataSet = (WinprojURLsDataSet)base.Clone();
		winprojURLsDataSet.InitVars();
		winprojURLsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return winprojURLsDataSet;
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
			if (dataSet.Tables["WinprojURLs"] != null)
			{
				base.Tables.Add(new WinprojURLsDataTable(dataSet.Tables["WinprojURLs"]));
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
		tableWinprojURLs = (WinprojURLsDataTable)base.Tables["WinprojURLs"];
		if (initTable && tableWinprojURLs != null)
		{
			tableWinprojURLs.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "WinprojURLsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WinprojURLsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWinprojURLs = new WinprojURLsDataTable();
		base.Tables.Add(tableWinprojURLs);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWinprojURLs()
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
		WinprojURLsDataSet winprojURLsDataSet = new WinprojURLsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = winprojURLsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = winprojURLsDataSet.GetSchemaSerializable();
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
