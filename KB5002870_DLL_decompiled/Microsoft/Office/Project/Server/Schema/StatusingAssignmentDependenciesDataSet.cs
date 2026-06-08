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
[XmlRoot("StatusingAssignmentDependenciesDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class StatusingAssignmentDependenciesDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PreDependenciesRowChangeEventHandler(object sender, PreDependenciesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PostDependenciesRowChangeEventHandler(object sender, PostDependenciesRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class PreDependenciesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnASSN_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_NAME;

		private DataColumn columnWRES_EMAIL;

		private DataColumn columnTASK_NAME;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnWASSN_UPDATE_TRACKING_MODE;

		private DataColumn columnASSN_PCT_WORK_COMPLETE;

		private DataColumn columnASSN_WORK;

		private DataColumn columnASSN_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAILColumn => columnWRES_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_DATEColumn => columnASSN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_DATEColumn => columnASSN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_TRACKING_MODEColumn => columnWASSN_UPDATE_TRACKING_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PCT_WORK_COMPLETEColumn => columnASSN_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORKColumn => columnASSN_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_WORKColumn => columnASSN_ACT_WORK;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PreDependenciesRow this[int index] => (PreDependenciesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PreDependenciesRowChangeEventHandler PreDependenciesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PreDependenciesRowChangeEventHandler PreDependenciesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PreDependenciesRowChangeEventHandler PreDependenciesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PreDependenciesRowChangeEventHandler PreDependenciesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PreDependenciesDataTable()
		{
			base.TableName = "PreDependencies";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PreDependenciesDataTable(DataTable table)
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
		protected PreDependenciesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPreDependenciesRow(PreDependenciesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PreDependenciesRow AddPreDependenciesRow(Guid ASSN_UID, Guid RES_UID, string RES_NAME, string WRES_EMAIL, string TASK_NAME, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, int WASSN_UPDATE_TRACKING_MODE, short ASSN_PCT_WORK_COMPLETE, decimal ASSN_WORK, decimal ASSN_ACT_WORK)
		{
			PreDependenciesRow preDependenciesRow = (PreDependenciesRow)NewRow();
			object[] itemArray = new object[11]
			{
				ASSN_UID, RES_UID, RES_NAME, WRES_EMAIL, TASK_NAME, ASSN_START_DATE, ASSN_FINISH_DATE, WASSN_UPDATE_TRACKING_MODE, ASSN_PCT_WORK_COMPLETE, ASSN_WORK,
				ASSN_ACT_WORK
			};
			preDependenciesRow.ItemArray = itemArray;
			base.Rows.Add(preDependenciesRow);
			return preDependenciesRow;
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
			PreDependenciesDataTable preDependenciesDataTable = (PreDependenciesDataTable)base.Clone();
			preDependenciesDataTable.InitVars();
			return preDependenciesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PreDependenciesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnWRES_EMAIL = base.Columns["WRES_EMAIL"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnWASSN_UPDATE_TRACKING_MODE = base.Columns["WASSN_UPDATE_TRACKING_MODE"];
			columnASSN_PCT_WORK_COMPLETE = base.Columns["ASSN_PCT_WORK_COMPLETE"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnASSN_ACT_WORK = base.Columns["ASSN_ACT_WORK"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnWRES_EMAIL = new DataColumn("WRES_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnWASSN_UPDATE_TRACKING_MODE = new DataColumn("WASSN_UPDATE_TRACKING_MODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_TRACKING_MODE);
			columnASSN_PCT_WORK_COMPLETE = new DataColumn("ASSN_PCT_WORK_COMPLETE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_PCT_WORK_COMPLETE);
			columnASSN_WORK = new DataColumn("ASSN_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK);
			columnASSN_ACT_WORK = new DataColumn("ASSN_ACT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_WORK);
			base.Constraints.Add(new UniqueConstraint("PreDependencies_Constraint1", new DataColumn[2] { columnASSN_UID, columnRES_UID }, isPrimaryKey: false));
			columnASSN_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnRES_NAME.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PreDependenciesRow NewPreDependenciesRow()
		{
			return (PreDependenciesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PreDependenciesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PreDependenciesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PreDependenciesRowChanged != null)
			{
				this.PreDependenciesRowChanged(this, new PreDependenciesRowChangeEvent((PreDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PreDependenciesRowChanging != null)
			{
				this.PreDependenciesRowChanging(this, new PreDependenciesRowChangeEvent((PreDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PreDependenciesRowDeleted != null)
			{
				this.PreDependenciesRowDeleted(this, new PreDependenciesRowChangeEvent((PreDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PreDependenciesRowDeleting != null)
			{
				this.PreDependenciesRowDeleting(this, new PreDependenciesRowChangeEvent((PreDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePreDependenciesRow(PreDependenciesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingAssignmentDependenciesDataSet statusingAssignmentDependenciesDataSet = new StatusingAssignmentDependenciesDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingAssignmentDependenciesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PreDependenciesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingAssignmentDependenciesDataSet.GetSchemaSerializable();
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
	public class PostDependenciesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnASSN_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnRES_NAME;

		private DataColumn columnWRES_EMAIL;

		private DataColumn columnTASK_NAME;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnWASSN_UPDATE_TRACKING_MODE;

		private DataColumn columnASSN_PCT_WORK_COMPLETE;

		private DataColumn columnASSN_WORK;

		private DataColumn columnASSN_ACT_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAILColumn => columnWRES_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TASK_NAMEColumn => columnTASK_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_DATEColumn => columnASSN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_DATEColumn => columnASSN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WASSN_UPDATE_TRACKING_MODEColumn => columnWASSN_UPDATE_TRACKING_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_PCT_WORK_COMPLETEColumn => columnASSN_PCT_WORK_COMPLETE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORKColumn => columnASSN_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_ACT_WORKColumn => columnASSN_ACT_WORK;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PostDependenciesRow this[int index] => (PostDependenciesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PostDependenciesRowChangeEventHandler PostDependenciesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PostDependenciesRowChangeEventHandler PostDependenciesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PostDependenciesRowChangeEventHandler PostDependenciesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PostDependenciesRowChangeEventHandler PostDependenciesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PostDependenciesDataTable()
		{
			base.TableName = "PostDependencies";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PostDependenciesDataTable(DataTable table)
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
		protected PostDependenciesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPostDependenciesRow(PostDependenciesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PostDependenciesRow AddPostDependenciesRow(Guid ASSN_UID, Guid RES_UID, string RES_NAME, string WRES_EMAIL, string TASK_NAME, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, int WASSN_UPDATE_TRACKING_MODE, short ASSN_PCT_WORK_COMPLETE, decimal ASSN_WORK, decimal ASSN_ACT_WORK)
		{
			PostDependenciesRow postDependenciesRow = (PostDependenciesRow)NewRow();
			object[] itemArray = new object[11]
			{
				ASSN_UID, RES_UID, RES_NAME, WRES_EMAIL, TASK_NAME, ASSN_START_DATE, ASSN_FINISH_DATE, WASSN_UPDATE_TRACKING_MODE, ASSN_PCT_WORK_COMPLETE, ASSN_WORK,
				ASSN_ACT_WORK
			};
			postDependenciesRow.ItemArray = itemArray;
			base.Rows.Add(postDependenciesRow);
			return postDependenciesRow;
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
			PostDependenciesDataTable postDependenciesDataTable = (PostDependenciesDataTable)base.Clone();
			postDependenciesDataTable.InitVars();
			return postDependenciesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PostDependenciesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnWRES_EMAIL = base.Columns["WRES_EMAIL"];
			columnTASK_NAME = base.Columns["TASK_NAME"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnWASSN_UPDATE_TRACKING_MODE = base.Columns["WASSN_UPDATE_TRACKING_MODE"];
			columnASSN_PCT_WORK_COMPLETE = base.Columns["ASSN_PCT_WORK_COMPLETE"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnASSN_ACT_WORK = base.Columns["ASSN_ACT_WORK"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnWRES_EMAIL = new DataColumn("WRES_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL);
			columnTASK_NAME = new DataColumn("TASK_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTASK_NAME);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnWASSN_UPDATE_TRACKING_MODE = new DataColumn("WASSN_UPDATE_TRACKING_MODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWASSN_UPDATE_TRACKING_MODE);
			columnASSN_PCT_WORK_COMPLETE = new DataColumn("ASSN_PCT_WORK_COMPLETE", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnASSN_PCT_WORK_COMPLETE);
			columnASSN_WORK = new DataColumn("ASSN_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK);
			columnASSN_ACT_WORK = new DataColumn("ASSN_ACT_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_ACT_WORK);
			base.Constraints.Add(new UniqueConstraint("PostDependencies_Constraint1", new DataColumn[2] { columnASSN_UID, columnRES_UID }, isPrimaryKey: false));
			columnASSN_UID.AllowDBNull = false;
			columnRES_UID.AllowDBNull = false;
			columnRES_NAME.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PostDependenciesRow NewPostDependenciesRow()
		{
			return (PostDependenciesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PostDependenciesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PostDependenciesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PostDependenciesRowChanged != null)
			{
				this.PostDependenciesRowChanged(this, new PostDependenciesRowChangeEvent((PostDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PostDependenciesRowChanging != null)
			{
				this.PostDependenciesRowChanging(this, new PostDependenciesRowChangeEvent((PostDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PostDependenciesRowDeleted != null)
			{
				this.PostDependenciesRowDeleted(this, new PostDependenciesRowChangeEvent((PostDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PostDependenciesRowDeleting != null)
			{
				this.PostDependenciesRowDeleting(this, new PostDependenciesRowChangeEvent((PostDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePostDependenciesRow(PostDependenciesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingAssignmentDependenciesDataSet statusingAssignmentDependenciesDataSet = new StatusingAssignmentDependenciesDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingAssignmentDependenciesDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PostDependenciesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingAssignmentDependenciesDataSet.GetSchemaSerializable();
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

	public class PreDependenciesRow : DataRow
	{
		private PreDependenciesDataTable tablePreDependencies;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tablePreDependencies.ASSN_UIDColumn];
			}
			set
			{
				base[tablePreDependencies.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tablePreDependencies.RES_UIDColumn];
			}
			set
			{
				base[tablePreDependencies.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				return (string)base[tablePreDependencies.RES_NAMEColumn];
			}
			set
			{
				base[tablePreDependencies.RES_NAMEColumn] = value;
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
					return (string)base[tablePreDependencies.WRES_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL' in table 'PreDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePreDependencies.WRES_EMAILColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePreDependencies.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'PreDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePreDependencies.TASK_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePreDependencies.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'PreDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePreDependencies.ASSN_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePreDependencies.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'PreDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePreDependencies.ASSN_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_UPDATE_TRACKING_MODE
		{
			get
			{
				try
				{
					return (int)base[tablePreDependencies.WASSN_UPDATE_TRACKING_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_TRACKING_MODE' in table 'PreDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePreDependencies.WASSN_UPDATE_TRACKING_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_PCT_WORK_COMPLETE
		{
			get
			{
				try
				{
					return (short)base[tablePreDependencies.ASSN_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PCT_WORK_COMPLETE' in table 'PreDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePreDependencies.ASSN_PCT_WORK_COMPLETEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tablePreDependencies.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'PreDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePreDependencies.ASSN_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_ACT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tablePreDependencies.ASSN_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_WORK' in table 'PreDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePreDependencies.ASSN_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PreDependenciesRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePreDependencies = (PreDependenciesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAILNull()
		{
			return IsNull(tablePreDependencies.WRES_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAILNull()
		{
			base[tablePreDependencies.WRES_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tablePreDependencies.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tablePreDependencies.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tablePreDependencies.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tablePreDependencies.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tablePreDependencies.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tablePreDependencies.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_TRACKING_MODENull()
		{
			return IsNull(tablePreDependencies.WASSN_UPDATE_TRACKING_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_TRACKING_MODENull()
		{
			base[tablePreDependencies.WASSN_UPDATE_TRACKING_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PCT_WORK_COMPLETENull()
		{
			return IsNull(tablePreDependencies.ASSN_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PCT_WORK_COMPLETENull()
		{
			base[tablePreDependencies.ASSN_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tablePreDependencies.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tablePreDependencies.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_WORKNull()
		{
			return IsNull(tablePreDependencies.ASSN_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_WORKNull()
		{
			base[tablePreDependencies.ASSN_ACT_WORKColumn] = Convert.DBNull;
		}
	}

	public class PostDependenciesRow : DataRow
	{
		private PostDependenciesDataTable tablePostDependencies;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tablePostDependencies.ASSN_UIDColumn];
			}
			set
			{
				base[tablePostDependencies.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tablePostDependencies.RES_UIDColumn];
			}
			set
			{
				base[tablePostDependencies.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				return (string)base[tablePostDependencies.RES_NAMEColumn];
			}
			set
			{
				base[tablePostDependencies.RES_NAMEColumn] = value;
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
					return (string)base[tablePostDependencies.WRES_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL' in table 'PostDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePostDependencies.WRES_EMAILColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TASK_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePostDependencies.TASK_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TASK_NAME' in table 'PostDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePostDependencies.TASK_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePostDependencies.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'PostDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePostDependencies.ASSN_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ASSN_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePostDependencies.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'PostDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePostDependencies.ASSN_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WASSN_UPDATE_TRACKING_MODE
		{
			get
			{
				try
				{
					return (int)base[tablePostDependencies.WASSN_UPDATE_TRACKING_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WASSN_UPDATE_TRACKING_MODE' in table 'PostDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePostDependencies.WASSN_UPDATE_TRACKING_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ASSN_PCT_WORK_COMPLETE
		{
			get
			{
				try
				{
					return (short)base[tablePostDependencies.ASSN_PCT_WORK_COMPLETEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_PCT_WORK_COMPLETE' in table 'PostDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePostDependencies.ASSN_PCT_WORK_COMPLETEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tablePostDependencies.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'PostDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePostDependencies.ASSN_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ASSN_ACT_WORK
		{
			get
			{
				try
				{
					return (decimal)base[tablePostDependencies.ASSN_ACT_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_ACT_WORK' in table 'PostDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePostDependencies.ASSN_ACT_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PostDependenciesRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePostDependencies = (PostDependenciesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAILNull()
		{
			return IsNull(tablePostDependencies.WRES_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAILNull()
		{
			base[tablePostDependencies.WRES_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTASK_NAMENull()
		{
			return IsNull(tablePostDependencies.TASK_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTASK_NAMENull()
		{
			base[tablePostDependencies.TASK_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tablePostDependencies.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tablePostDependencies.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tablePostDependencies.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tablePostDependencies.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWASSN_UPDATE_TRACKING_MODENull()
		{
			return IsNull(tablePostDependencies.WASSN_UPDATE_TRACKING_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWASSN_UPDATE_TRACKING_MODENull()
		{
			base[tablePostDependencies.WASSN_UPDATE_TRACKING_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_PCT_WORK_COMPLETENull()
		{
			return IsNull(tablePostDependencies.ASSN_PCT_WORK_COMPLETEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_PCT_WORK_COMPLETENull()
		{
			base[tablePostDependencies.ASSN_PCT_WORK_COMPLETEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tablePostDependencies.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tablePostDependencies.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_ACT_WORKNull()
		{
			return IsNull(tablePostDependencies.ASSN_ACT_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_ACT_WORKNull()
		{
			base[tablePostDependencies.ASSN_ACT_WORKColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PreDependenciesRowChangeEvent : EventArgs
	{
		private PreDependenciesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PreDependenciesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PreDependenciesRowChangeEvent(PreDependenciesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PostDependenciesRowChangeEvent : EventArgs
	{
		private PostDependenciesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PostDependenciesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PostDependenciesRowChangeEvent(PostDependenciesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private PreDependenciesDataTable tablePreDependencies;

	private PostDependenciesDataTable tablePostDependencies;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PreDependenciesDataTable PreDependencies => tablePreDependencies;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PostDependenciesDataTable PostDependencies => tablePostDependencies;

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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusingAssignmentDependenciesDataSet()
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
	protected StatusingAssignmentDependenciesDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["PreDependencies"] != null)
			{
				base.Tables.Add(new PreDependenciesDataTable(dataSet.Tables["PreDependencies"]));
			}
			if (dataSet.Tables["PostDependencies"] != null)
			{
				base.Tables.Add(new PostDependenciesDataTable(dataSet.Tables["PostDependencies"]));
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
		StatusingAssignmentDependenciesDataSet statusingAssignmentDependenciesDataSet = (StatusingAssignmentDependenciesDataSet)base.Clone();
		statusingAssignmentDependenciesDataSet.InitVars();
		statusingAssignmentDependenciesDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return statusingAssignmentDependenciesDataSet;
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
			if (dataSet.Tables["PreDependencies"] != null)
			{
				base.Tables.Add(new PreDependenciesDataTable(dataSet.Tables["PreDependencies"]));
			}
			if (dataSet.Tables["PostDependencies"] != null)
			{
				base.Tables.Add(new PostDependenciesDataTable(dataSet.Tables["PostDependencies"]));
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
		tablePreDependencies = (PreDependenciesDataTable)base.Tables["PreDependencies"];
		if (initTable && tablePreDependencies != null)
		{
			tablePreDependencies.InitVars();
		}
		tablePostDependencies = (PostDependenciesDataTable)base.Tables["PostDependencies"];
		if (initTable && tablePostDependencies != null)
		{
			tablePostDependencies.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "StatusingAssignmentDependenciesDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/StatusingAssignmentDependenciesDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablePreDependencies = new PreDependenciesDataTable();
		base.Tables.Add(tablePreDependencies);
		tablePostDependencies = new PostDependenciesDataTable();
		base.Tables.Add(tablePostDependencies);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePreDependencies()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePostDependencies()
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
		StatusingAssignmentDependenciesDataSet statusingAssignmentDependenciesDataSet = new StatusingAssignmentDependenciesDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = statusingAssignmentDependenciesDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = statusingAssignmentDependenciesDataSet.GetSchemaSerializable();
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
