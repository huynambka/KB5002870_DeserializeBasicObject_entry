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
[XmlRoot("OptimizerDependencyDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class OptimizerDependencyDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void OptimizerDependenciesRowChangeEventHandler(object sender, OptimizerDependenciesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void OptimizerDependencyDetailsRowChangeEventHandler(object sender, OptimizerDependencyDetailsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class OptimizerDependenciesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnDEPENDENCY_UID;

		private DataColumn columnDEPENDENCY_NAME;

		private DataColumn columnDEPENDENCY_TYPE;

		private DataColumn columnDEPENDENCY_DESCRIPTION;

		private DataColumn columnLAST_UPDATED_BY_RES_UID;

		private DataColumn columnCREATED_BY_RES_UID;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnLAST_UPDATED_BY_RES_NAME;

		private DataColumn columnCREATED_BY_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPENDENCY_UIDColumn => columnDEPENDENCY_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPENDENCY_NAMEColumn => columnDEPENDENCY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPENDENCY_TYPEColumn => columnDEPENDENCY_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPENDENCY_DESCRIPTIONColumn => columnDEPENDENCY_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_UPDATED_BY_RES_UIDColumn => columnLAST_UPDATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_BY_RES_UIDColumn => columnCREATED_BY_RES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn LAST_UPDATED_BY_RES_NAMEColumn => columnLAST_UPDATED_BY_RES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_BY_RES_NAMEColumn => columnCREATED_BY_RES_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependenciesRow this[int index] => (OptimizerDependenciesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event OptimizerDependenciesRowChangeEventHandler OptimizerDependenciesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event OptimizerDependenciesRowChangeEventHandler OptimizerDependenciesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event OptimizerDependenciesRowChangeEventHandler OptimizerDependenciesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event OptimizerDependenciesRowChangeEventHandler OptimizerDependenciesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependenciesDataTable()
		{
			base.TableName = "OptimizerDependencies";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal OptimizerDependenciesDataTable(DataTable table)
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
		protected OptimizerDependenciesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddOptimizerDependenciesRow(OptimizerDependenciesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependenciesRow AddOptimizerDependenciesRow(Guid DEPENDENCY_UID, string DEPENDENCY_NAME, int DEPENDENCY_TYPE, string DEPENDENCY_DESCRIPTION, Guid LAST_UPDATED_BY_RES_UID, Guid CREATED_BY_RES_UID, DateTime CREATED_DATE, DateTime MOD_DATE, string LAST_UPDATED_BY_RES_NAME, string CREATED_BY_RES_NAME)
		{
			OptimizerDependenciesRow optimizerDependenciesRow = (OptimizerDependenciesRow)NewRow();
			object[] itemArray = new object[10] { DEPENDENCY_UID, DEPENDENCY_NAME, DEPENDENCY_TYPE, DEPENDENCY_DESCRIPTION, LAST_UPDATED_BY_RES_UID, CREATED_BY_RES_UID, CREATED_DATE, MOD_DATE, LAST_UPDATED_BY_RES_NAME, CREATED_BY_RES_NAME };
			optimizerDependenciesRow.ItemArray = itemArray;
			base.Rows.Add(optimizerDependenciesRow);
			return optimizerDependenciesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependenciesRow FindByDEPENDENCY_UID(Guid DEPENDENCY_UID)
		{
			return (OptimizerDependenciesRow)base.Rows.Find(new object[1] { DEPENDENCY_UID });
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
			OptimizerDependenciesDataTable optimizerDependenciesDataTable = (OptimizerDependenciesDataTable)base.Clone();
			optimizerDependenciesDataTable.InitVars();
			return optimizerDependenciesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new OptimizerDependenciesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnDEPENDENCY_UID = base.Columns["DEPENDENCY_UID"];
			columnDEPENDENCY_NAME = base.Columns["DEPENDENCY_NAME"];
			columnDEPENDENCY_TYPE = base.Columns["DEPENDENCY_TYPE"];
			columnDEPENDENCY_DESCRIPTION = base.Columns["DEPENDENCY_DESCRIPTION"];
			columnLAST_UPDATED_BY_RES_UID = base.Columns["LAST_UPDATED_BY_RES_UID"];
			columnCREATED_BY_RES_UID = base.Columns["CREATED_BY_RES_UID"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnLAST_UPDATED_BY_RES_NAME = base.Columns["LAST_UPDATED_BY_RES_NAME"];
			columnCREATED_BY_RES_NAME = base.Columns["CREATED_BY_RES_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnDEPENDENCY_UID = new DataColumn("DEPENDENCY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDEPENDENCY_UID);
			columnDEPENDENCY_NAME = new DataColumn("DEPENDENCY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDEPENDENCY_NAME);
			columnDEPENDENCY_TYPE = new DataColumn("DEPENDENCY_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDEPENDENCY_TYPE);
			columnDEPENDENCY_DESCRIPTION = new DataColumn("DEPENDENCY_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDEPENDENCY_DESCRIPTION);
			columnLAST_UPDATED_BY_RES_UID = new DataColumn("LAST_UPDATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnLAST_UPDATED_BY_RES_UID);
			columnCREATED_BY_RES_UID = new DataColumn("CREATED_BY_RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCREATED_BY_RES_UID);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnLAST_UPDATED_BY_RES_NAME = new DataColumn("LAST_UPDATED_BY_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLAST_UPDATED_BY_RES_NAME);
			columnCREATED_BY_RES_NAME = new DataColumn("CREATED_BY_RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCREATED_BY_RES_NAME);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnDEPENDENCY_UID }, isPrimaryKey: true));
			columnDEPENDENCY_UID.AllowDBNull = false;
			columnDEPENDENCY_UID.Unique = true;
			columnDEPENDENCY_NAME.AllowDBNull = false;
			columnDEPENDENCY_TYPE.AllowDBNull = false;
			columnLAST_UPDATED_BY_RES_NAME.ReadOnly = true;
			columnCREATED_BY_RES_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependenciesRow NewOptimizerDependenciesRow()
		{
			return (OptimizerDependenciesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new OptimizerDependenciesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(OptimizerDependenciesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.OptimizerDependenciesRowChanged != null)
			{
				this.OptimizerDependenciesRowChanged(this, new OptimizerDependenciesRowChangeEvent((OptimizerDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.OptimizerDependenciesRowChanging != null)
			{
				this.OptimizerDependenciesRowChanging(this, new OptimizerDependenciesRowChangeEvent((OptimizerDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.OptimizerDependenciesRowDeleted != null)
			{
				this.OptimizerDependenciesRowDeleted(this, new OptimizerDependenciesRowChangeEvent((OptimizerDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.OptimizerDependenciesRowDeleting != null)
			{
				this.OptimizerDependenciesRowDeleting(this, new OptimizerDependenciesRowChangeEvent((OptimizerDependenciesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveOptimizerDependenciesRow(OptimizerDependenciesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			OptimizerDependencyDataSet optimizerDependencyDataSet = new OptimizerDependencyDataSet();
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
			xmlSchemaAttribute.FixedValue = optimizerDependencyDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "OptimizerDependenciesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = optimizerDependencyDataSet.GetSchemaSerializable();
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
	public class OptimizerDependencyDetailsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnDEPENDENCY_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnPOSITION;

		private DataColumn columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPENDENCY_UIDColumn => columnDEPENDENCY_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn POSITIONColumn => columnPOSITION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependencyDetailsRow this[int index] => (OptimizerDependencyDetailsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event OptimizerDependencyDetailsRowChangeEventHandler OptimizerDependencyDetailsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event OptimizerDependencyDetailsRowChangeEventHandler OptimizerDependencyDetailsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event OptimizerDependencyDetailsRowChangeEventHandler OptimizerDependencyDetailsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event OptimizerDependencyDetailsRowChangeEventHandler OptimizerDependencyDetailsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependencyDetailsDataTable()
		{
			base.TableName = "OptimizerDependencyDetails";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal OptimizerDependencyDetailsDataTable(DataTable table)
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
		protected OptimizerDependencyDetailsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddOptimizerDependencyDetailsRow(OptimizerDependencyDetailsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependencyDetailsRow AddOptimizerDependencyDetailsRow(OptimizerDependenciesRow parentOptimizerDependenciesRowByFK_OptimizerDependencies_OptimizerDependencyDetails, Guid PROJ_UID, int POSITION, string PROJ_NAME)
		{
			OptimizerDependencyDetailsRow optimizerDependencyDetailsRow = (OptimizerDependencyDetailsRow)NewRow();
			object[] array = new object[4] { null, PROJ_UID, POSITION, PROJ_NAME };
			if (parentOptimizerDependenciesRowByFK_OptimizerDependencies_OptimizerDependencyDetails != null)
			{
				array[0] = parentOptimizerDependenciesRowByFK_OptimizerDependencies_OptimizerDependencyDetails[0];
			}
			optimizerDependencyDetailsRow.ItemArray = array;
			base.Rows.Add(optimizerDependencyDetailsRow);
			return optimizerDependencyDetailsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependencyDetailsRow FindByDEPENDENCY_UIDPROJ_UID(Guid DEPENDENCY_UID, Guid PROJ_UID)
		{
			return (OptimizerDependencyDetailsRow)base.Rows.Find(new object[2] { DEPENDENCY_UID, PROJ_UID });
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
			OptimizerDependencyDetailsDataTable optimizerDependencyDetailsDataTable = (OptimizerDependencyDetailsDataTable)base.Clone();
			optimizerDependencyDetailsDataTable.InitVars();
			return optimizerDependencyDetailsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new OptimizerDependencyDetailsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnDEPENDENCY_UID = base.Columns["DEPENDENCY_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPOSITION = base.Columns["POSITION"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnDEPENDENCY_UID = new DataColumn("DEPENDENCY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDEPENDENCY_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPOSITION = new DataColumn("POSITION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPOSITION);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnDEPENDENCY_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnDEPENDENCY_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_NAME.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependencyDetailsRow NewOptimizerDependencyDetailsRow()
		{
			return (OptimizerDependencyDetailsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new OptimizerDependencyDetailsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(OptimizerDependencyDetailsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.OptimizerDependencyDetailsRowChanged != null)
			{
				this.OptimizerDependencyDetailsRowChanged(this, new OptimizerDependencyDetailsRowChangeEvent((OptimizerDependencyDetailsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.OptimizerDependencyDetailsRowChanging != null)
			{
				this.OptimizerDependencyDetailsRowChanging(this, new OptimizerDependencyDetailsRowChangeEvent((OptimizerDependencyDetailsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.OptimizerDependencyDetailsRowDeleted != null)
			{
				this.OptimizerDependencyDetailsRowDeleted(this, new OptimizerDependencyDetailsRowChangeEvent((OptimizerDependencyDetailsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.OptimizerDependencyDetailsRowDeleting != null)
			{
				this.OptimizerDependencyDetailsRowDeleting(this, new OptimizerDependencyDetailsRowChangeEvent((OptimizerDependencyDetailsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveOptimizerDependencyDetailsRow(OptimizerDependencyDetailsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			OptimizerDependencyDataSet optimizerDependencyDataSet = new OptimizerDependencyDataSet();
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
			xmlSchemaAttribute.FixedValue = optimizerDependencyDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "OptimizerDependencyDetailsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = optimizerDependencyDataSet.GetSchemaSerializable();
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

	public class OptimizerDependenciesRow : DataRow
	{
		private OptimizerDependenciesDataTable tableOptimizerDependencies;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DEPENDENCY_UID
		{
			get
			{
				return (Guid)base[tableOptimizerDependencies.DEPENDENCY_UIDColumn];
			}
			set
			{
				base[tableOptimizerDependencies.DEPENDENCY_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DEPENDENCY_NAME
		{
			get
			{
				return (string)base[tableOptimizerDependencies.DEPENDENCY_NAMEColumn];
			}
			set
			{
				base[tableOptimizerDependencies.DEPENDENCY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DEPENDENCY_TYPE
		{
			get
			{
				return (int)base[tableOptimizerDependencies.DEPENDENCY_TYPEColumn];
			}
			set
			{
				base[tableOptimizerDependencies.DEPENDENCY_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DEPENDENCY_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableOptimizerDependencies.DEPENDENCY_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DEPENDENCY_DESCRIPTION' in table 'OptimizerDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencies.DEPENDENCY_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid LAST_UPDATED_BY_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableOptimizerDependencies.LAST_UPDATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_UID' in table 'OptimizerDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencies.LAST_UPDATED_BY_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CREATED_BY_RES_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableOptimizerDependencies.CREATED_BY_RES_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_UID' in table 'OptimizerDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencies.CREATED_BY_RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableOptimizerDependencies.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'OptimizerDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencies.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableOptimizerDependencies.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'OptimizerDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencies.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string LAST_UPDATED_BY_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableOptimizerDependencies.LAST_UPDATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'LAST_UPDATED_BY_RES_NAME' in table 'OptimizerDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencies.LAST_UPDATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CREATED_BY_RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tableOptimizerDependencies.CREATED_BY_RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_BY_RES_NAME' in table 'OptimizerDependencies' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencies.CREATED_BY_RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal OptimizerDependenciesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableOptimizerDependencies = (OptimizerDependenciesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDEPENDENCY_DESCRIPTIONNull()
		{
			return IsNull(tableOptimizerDependencies.DEPENDENCY_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDEPENDENCY_DESCRIPTIONNull()
		{
			base[tableOptimizerDependencies.DEPENDENCY_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_UIDNull()
		{
			return IsNull(tableOptimizerDependencies.LAST_UPDATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_UIDNull()
		{
			base[tableOptimizerDependencies.LAST_UPDATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_UIDNull()
		{
			return IsNull(tableOptimizerDependencies.CREATED_BY_RES_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_UIDNull()
		{
			base[tableOptimizerDependencies.CREATED_BY_RES_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableOptimizerDependencies.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableOptimizerDependencies.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableOptimizerDependencies.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableOptimizerDependencies.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLAST_UPDATED_BY_RES_NAMENull()
		{
			return IsNull(tableOptimizerDependencies.LAST_UPDATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLAST_UPDATED_BY_RES_NAMENull()
		{
			base[tableOptimizerDependencies.LAST_UPDATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_BY_RES_NAMENull()
		{
			return IsNull(tableOptimizerDependencies.CREATED_BY_RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_BY_RES_NAMENull()
		{
			base[tableOptimizerDependencies.CREATED_BY_RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependencyDetailsRow[] GetOptimizerDependencyDetailsRows()
		{
			if (base.Table.ChildRelations["FK_OptimizerDependencies_OptimizerDependencyDetails"] == null)
			{
				return new OptimizerDependencyDetailsRow[0];
			}
			return (OptimizerDependencyDetailsRow[])GetChildRows(base.Table.ChildRelations["FK_OptimizerDependencies_OptimizerDependencyDetails"]);
		}
	}

	public class OptimizerDependencyDetailsRow : DataRow
	{
		private OptimizerDependencyDetailsDataTable tableOptimizerDependencyDetails;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DEPENDENCY_UID
		{
			get
			{
				return (Guid)base[tableOptimizerDependencyDetails.DEPENDENCY_UIDColumn];
			}
			set
			{
				base[tableOptimizerDependencyDetails.DEPENDENCY_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableOptimizerDependencyDetails.PROJ_UIDColumn];
			}
			set
			{
				base[tableOptimizerDependencyDetails.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int POSITION
		{
			get
			{
				try
				{
					return (int)base[tableOptimizerDependencyDetails.POSITIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'POSITION' in table 'OptimizerDependencyDetails' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencyDetails.POSITIONColumn] = value;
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
					return (string)base[tableOptimizerDependencyDetails.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'OptimizerDependencyDetails' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableOptimizerDependencyDetails.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependenciesRow OptimizerDependenciesRow
		{
			get
			{
				return (OptimizerDependenciesRow)GetParentRow(base.Table.ParentRelations["FK_OptimizerDependencies_OptimizerDependencyDetails"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["FK_OptimizerDependencies_OptimizerDependencyDetails"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal OptimizerDependencyDetailsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableOptimizerDependencyDetails = (OptimizerDependencyDetailsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPOSITIONNull()
		{
			return IsNull(tableOptimizerDependencyDetails.POSITIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPOSITIONNull()
		{
			base[tableOptimizerDependencyDetails.POSITIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableOptimizerDependencyDetails.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableOptimizerDependencyDetails.PROJ_NAMEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class OptimizerDependenciesRowChangeEvent : EventArgs
	{
		private OptimizerDependenciesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependenciesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependenciesRowChangeEvent(OptimizerDependenciesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class OptimizerDependencyDetailsRowChangeEvent : EventArgs
	{
		private OptimizerDependencyDetailsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependencyDetailsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public OptimizerDependencyDetailsRowChangeEvent(OptimizerDependencyDetailsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private OptimizerDependenciesDataTable tableOptimizerDependencies;

	private OptimizerDependencyDetailsDataTable tableOptimizerDependencyDetails;

	private DataRelation relationFK_OptimizerDependencies_OptimizerDependencyDetails;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public OptimizerDependenciesDataTable OptimizerDependencies => tableOptimizerDependencies;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public OptimizerDependencyDetailsDataTable OptimizerDependencyDetails => tableOptimizerDependencyDetails;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(OptimizerDependencyDetails, "POSITION", "DEPENDENCY_UID", "PROJ_NAME", "PROJ_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(OptimizerDependencies, "LAST_UPDATED_BY_RES_NAME", "CREATED_DATE", "CREATED_BY_RES_UID", "LAST_UPDATED_BY_RES_UID", "DEPENDENCY_TYPE", "DEPENDENCY_NAME", "DEPENDENCY_UID", "DEPENDENCY_DESCRIPTION", "MOD_DATE", "CREATED_BY_RES_NAME");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public OptimizerDependencyDataSet()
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
	protected OptimizerDependencyDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["OptimizerDependencies"] != null)
			{
				base.Tables.Add(new OptimizerDependenciesDataTable(dataSet.Tables["OptimizerDependencies"]));
			}
			if (dataSet.Tables["OptimizerDependencyDetails"] != null)
			{
				base.Tables.Add(new OptimizerDependencyDetailsDataTable(dataSet.Tables["OptimizerDependencyDetails"]));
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
		OptimizerDependencyDataSet optimizerDependencyDataSet = (OptimizerDependencyDataSet)base.Clone();
		optimizerDependencyDataSet.InitVars();
		optimizerDependencyDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return optimizerDependencyDataSet;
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
			if (dataSet.Tables["OptimizerDependencies"] != null)
			{
				base.Tables.Add(new OptimizerDependenciesDataTable(dataSet.Tables["OptimizerDependencies"]));
			}
			if (dataSet.Tables["OptimizerDependencyDetails"] != null)
			{
				base.Tables.Add(new OptimizerDependencyDetailsDataTable(dataSet.Tables["OptimizerDependencyDetails"]));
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
		tableOptimizerDependencies = (OptimizerDependenciesDataTable)base.Tables["OptimizerDependencies"];
		if (initTable && tableOptimizerDependencies != null)
		{
			tableOptimizerDependencies.InitVars();
		}
		tableOptimizerDependencyDetails = (OptimizerDependencyDetailsDataTable)base.Tables["OptimizerDependencyDetails"];
		if (initTable && tableOptimizerDependencyDetails != null)
		{
			tableOptimizerDependencyDetails.InitVars();
		}
		relationFK_OptimizerDependencies_OptimizerDependencyDetails = Relations["FK_OptimizerDependencies_OptimizerDependencyDetails"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "OptimizerDependencyDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/OptimizerDependencyDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableOptimizerDependencies = new OptimizerDependenciesDataTable();
		base.Tables.Add(tableOptimizerDependencies);
		tableOptimizerDependencyDetails = new OptimizerDependencyDetailsDataTable();
		base.Tables.Add(tableOptimizerDependencyDetails);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("FK_OptimizerDependencies_OptimizerDependencyDetails", new DataColumn[1] { tableOptimizerDependencies.DEPENDENCY_UIDColumn }, new DataColumn[1] { tableOptimizerDependencyDetails.DEPENDENCY_UIDColumn });
		tableOptimizerDependencyDetails.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.None;
		foreignKeyConstraint.UpdateRule = Rule.None;
		relationFK_OptimizerDependencies_OptimizerDependencyDetails = new DataRelation("FK_OptimizerDependencies_OptimizerDependencyDetails", new DataColumn[1] { tableOptimizerDependencies.DEPENDENCY_UIDColumn }, new DataColumn[1] { tableOptimizerDependencyDetails.DEPENDENCY_UIDColumn }, createConstraints: false);
		Relations.Add(relationFK_OptimizerDependencies_OptimizerDependencyDetails);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeOptimizerDependencies()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeOptimizerDependencyDetails()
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
		OptimizerDependencyDataSet optimizerDependencyDataSet = new OptimizerDependencyDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = optimizerDependencyDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = optimizerDependencyDataSet.GetSchemaSerializable();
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
