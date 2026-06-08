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
[XmlRoot("ModelProjectsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ModelProjectsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ModelProjectsRowChangeEventHandler(object sender, ModelProjectsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ModelProjectsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPM_PROJ_UID;

		private DataColumn columnPM_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnPROJ_NAME;

		private DataColumn columnPM_PROJ_IS_USER_SELECTED;

		private DataColumn columnPM_PROJ_IS_RELATED;

		private DataColumn columnPM_PROJ_IS_ACTIVE;

		private DataColumn columnPM_PROJ_SNET_DATE;

		private DataColumn columnPM_PROJ_FNLT_DATE;

		private DataColumn columnPM_PROJ_PRIORITY;

		private DataColumn columnPM_PROJ_RES_OPT;

		private DataColumn columnPM_PROJ_SCHEDULING_OPT;

		private DataColumn columnPM_PROJ_ACTUAL_COST;

		private DataColumn columnPM_PROJ_ACTUAL_EXPENSE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_UIDColumn => columnPM_PROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_UIDColumn => columnPM_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_NAMEColumn => columnPROJ_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_IS_USER_SELECTEDColumn => columnPM_PROJ_IS_USER_SELECTED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_IS_RELATEDColumn => columnPM_PROJ_IS_RELATED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_IS_ACTIVEColumn => columnPM_PROJ_IS_ACTIVE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_SNET_DATEColumn => columnPM_PROJ_SNET_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_FNLT_DATEColumn => columnPM_PROJ_FNLT_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_PRIORITYColumn => columnPM_PROJ_PRIORITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_RES_OPTColumn => columnPM_PROJ_RES_OPT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_SCHEDULING_OPTColumn => columnPM_PROJ_SCHEDULING_OPT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_ACTUAL_COSTColumn => columnPM_PROJ_ACTUAL_COST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PM_PROJ_ACTUAL_EXPENSEColumn => columnPM_PROJ_ACTUAL_EXPENSE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow this[int index] => (ModelProjectsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelProjectsRowChangeEventHandler ModelProjectsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelProjectsRowChangeEventHandler ModelProjectsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelProjectsRowChangeEventHandler ModelProjectsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ModelProjectsRowChangeEventHandler ModelProjectsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsDataTable()
		{
			base.TableName = "ModelProjects";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ModelProjectsDataTable(DataTable table)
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
		protected ModelProjectsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddModelProjectsRow(ModelProjectsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow AddModelProjectsRow(Guid PM_PROJ_UID, Guid PM_UID, Guid PROJ_UID, string PROJ_NAME, bool PM_PROJ_IS_USER_SELECTED, bool PM_PROJ_IS_RELATED, bool PM_PROJ_IS_ACTIVE, DateTime PM_PROJ_SNET_DATE, DateTime PM_PROJ_FNLT_DATE, int PM_PROJ_PRIORITY, int PM_PROJ_RES_OPT, int PM_PROJ_SCHEDULING_OPT, double PM_PROJ_ACTUAL_COST, double PM_PROJ_ACTUAL_EXPENSE)
		{
			ModelProjectsRow modelProjectsRow = (ModelProjectsRow)NewRow();
			object[] itemArray = new object[14]
			{
				PM_PROJ_UID, PM_UID, PROJ_UID, PROJ_NAME, PM_PROJ_IS_USER_SELECTED, PM_PROJ_IS_RELATED, PM_PROJ_IS_ACTIVE, PM_PROJ_SNET_DATE, PM_PROJ_FNLT_DATE, PM_PROJ_PRIORITY,
				PM_PROJ_RES_OPT, PM_PROJ_SCHEDULING_OPT, PM_PROJ_ACTUAL_COST, PM_PROJ_ACTUAL_EXPENSE
			};
			modelProjectsRow.ItemArray = itemArray;
			base.Rows.Add(modelProjectsRow);
			return modelProjectsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow FindByPM_PROJ_UID(Guid PM_PROJ_UID)
		{
			return (ModelProjectsRow)base.Rows.Find(new object[1] { PM_PROJ_UID });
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
			ModelProjectsDataTable modelProjectsDataTable = (ModelProjectsDataTable)base.Clone();
			modelProjectsDataTable.InitVars();
			return modelProjectsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ModelProjectsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPM_PROJ_UID = base.Columns["PM_PROJ_UID"];
			columnPM_UID = base.Columns["PM_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnPROJ_NAME = base.Columns["PROJ_NAME"];
			columnPM_PROJ_IS_USER_SELECTED = base.Columns["PM_PROJ_IS_USER_SELECTED"];
			columnPM_PROJ_IS_RELATED = base.Columns["PM_PROJ_IS_RELATED"];
			columnPM_PROJ_IS_ACTIVE = base.Columns["PM_PROJ_IS_ACTIVE"];
			columnPM_PROJ_SNET_DATE = base.Columns["PM_PROJ_SNET_DATE"];
			columnPM_PROJ_FNLT_DATE = base.Columns["PM_PROJ_FNLT_DATE"];
			columnPM_PROJ_PRIORITY = base.Columns["PM_PROJ_PRIORITY"];
			columnPM_PROJ_RES_OPT = base.Columns["PM_PROJ_RES_OPT"];
			columnPM_PROJ_SCHEDULING_OPT = base.Columns["PM_PROJ_SCHEDULING_OPT"];
			columnPM_PROJ_ACTUAL_COST = base.Columns["PM_PROJ_ACTUAL_COST"];
			columnPM_PROJ_ACTUAL_EXPENSE = base.Columns["PM_PROJ_ACTUAL_EXPENSE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPM_PROJ_UID = new DataColumn("PM_PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_UID);
			columnPM_UID = new DataColumn("PM_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPM_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnPROJ_NAME = new DataColumn("PROJ_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROJ_NAME);
			columnPM_PROJ_IS_USER_SELECTED = new DataColumn("PM_PROJ_IS_USER_SELECTED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_IS_USER_SELECTED);
			columnPM_PROJ_IS_RELATED = new DataColumn("PM_PROJ_IS_RELATED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_IS_RELATED);
			columnPM_PROJ_IS_ACTIVE = new DataColumn("PM_PROJ_IS_ACTIVE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_IS_ACTIVE);
			columnPM_PROJ_SNET_DATE = new DataColumn("PM_PROJ_SNET_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_SNET_DATE);
			columnPM_PROJ_FNLT_DATE = new DataColumn("PM_PROJ_FNLT_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_FNLT_DATE);
			columnPM_PROJ_PRIORITY = new DataColumn("PM_PROJ_PRIORITY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_PRIORITY);
			columnPM_PROJ_RES_OPT = new DataColumn("PM_PROJ_RES_OPT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_RES_OPT);
			columnPM_PROJ_SCHEDULING_OPT = new DataColumn("PM_PROJ_SCHEDULING_OPT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_SCHEDULING_OPT);
			columnPM_PROJ_ACTUAL_COST = new DataColumn("PM_PROJ_ACTUAL_COST", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_ACTUAL_COST);
			columnPM_PROJ_ACTUAL_EXPENSE = new DataColumn("PM_PROJ_ACTUAL_EXPENSE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnPM_PROJ_ACTUAL_EXPENSE);
			base.Constraints.Add(new UniqueConstraint("ModelProjectsDataSetKey", new DataColumn[1] { columnPM_PROJ_UID }, isPrimaryKey: true));
			columnPM_PROJ_UID.AllowDBNull = false;
			columnPM_PROJ_UID.Unique = true;
			columnPM_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_NAME.ReadOnly = true;
			columnPM_PROJ_IS_USER_SELECTED.AllowDBNull = false;
			columnPM_PROJ_IS_RELATED.AllowDBNull = false;
			columnPM_PROJ_IS_ACTIVE.AllowDBNull = false;
			columnPM_PROJ_ACTUAL_COST.ReadOnly = true;
			columnPM_PROJ_ACTUAL_EXPENSE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow NewModelProjectsRow()
		{
			return (ModelProjectsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ModelProjectsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ModelProjectsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ModelProjectsRowChanged != null)
			{
				this.ModelProjectsRowChanged(this, new ModelProjectsRowChangeEvent((ModelProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ModelProjectsRowChanging != null)
			{
				this.ModelProjectsRowChanging(this, new ModelProjectsRowChangeEvent((ModelProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ModelProjectsRowDeleted != null)
			{
				this.ModelProjectsRowDeleted(this, new ModelProjectsRowChangeEvent((ModelProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ModelProjectsRowDeleting != null)
			{
				this.ModelProjectsRowDeleting(this, new ModelProjectsRowChangeEvent((ModelProjectsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveModelProjectsRow(ModelProjectsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ModelProjectsDataSet modelProjectsDataSet = new ModelProjectsDataSet();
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
			xmlSchemaAttribute.FixedValue = modelProjectsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ModelProjectsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = modelProjectsDataSet.GetSchemaSerializable();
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

	public class ModelProjectsRow : DataRow
	{
		private ModelProjectsDataTable tableModelProjects;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_PROJ_UID
		{
			get
			{
				return (Guid)base[tableModelProjects.PM_PROJ_UIDColumn];
			}
			set
			{
				base[tableModelProjects.PM_PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PM_UID
		{
			get
			{
				return (Guid)base[tableModelProjects.PM_UIDColumn];
			}
			set
			{
				base[tableModelProjects.PM_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableModelProjects.PROJ_UIDColumn];
			}
			set
			{
				base[tableModelProjects.PROJ_UIDColumn] = value;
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
					return (string)base[tableModelProjects.PROJ_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROJ_NAME' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PROJ_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PM_PROJ_IS_USER_SELECTED
		{
			get
			{
				return (bool)base[tableModelProjects.PM_PROJ_IS_USER_SELECTEDColumn];
			}
			set
			{
				base[tableModelProjects.PM_PROJ_IS_USER_SELECTEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PM_PROJ_IS_RELATED
		{
			get
			{
				return (bool)base[tableModelProjects.PM_PROJ_IS_RELATEDColumn];
			}
			set
			{
				base[tableModelProjects.PM_PROJ_IS_RELATEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool PM_PROJ_IS_ACTIVE
		{
			get
			{
				return (bool)base[tableModelProjects.PM_PROJ_IS_ACTIVEColumn];
			}
			set
			{
				base[tableModelProjects.PM_PROJ_IS_ACTIVEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PM_PROJ_SNET_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableModelProjects.PM_PROJ_SNET_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_SNET_DATE' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_SNET_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PM_PROJ_FNLT_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableModelProjects.PM_PROJ_FNLT_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_FNLT_DATE' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_FNLT_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PM_PROJ_PRIORITY
		{
			get
			{
				try
				{
					return (int)base[tableModelProjects.PM_PROJ_PRIORITYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_PRIORITY' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_PRIORITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PM_PROJ_RES_OPT
		{
			get
			{
				try
				{
					return (int)base[tableModelProjects.PM_PROJ_RES_OPTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_RES_OPT' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_RES_OPTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PM_PROJ_SCHEDULING_OPT
		{
			get
			{
				try
				{
					return (int)base[tableModelProjects.PM_PROJ_SCHEDULING_OPTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_SCHEDULING_OPT' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_SCHEDULING_OPTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PM_PROJ_ACTUAL_COST
		{
			get
			{
				try
				{
					return (double)base[tableModelProjects.PM_PROJ_ACTUAL_COSTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_ACTUAL_COST' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_ACTUAL_COSTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PM_PROJ_ACTUAL_EXPENSE
		{
			get
			{
				try
				{
					return (double)base[tableModelProjects.PM_PROJ_ACTUAL_EXPENSEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PM_PROJ_ACTUAL_EXPENSE' in table 'ModelProjects' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableModelProjects.PM_PROJ_ACTUAL_EXPENSEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ModelProjectsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableModelProjects = (ModelProjectsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROJ_NAMENull()
		{
			return IsNull(tableModelProjects.PROJ_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROJ_NAMENull()
		{
			base[tableModelProjects.PROJ_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_SNET_DATENull()
		{
			return IsNull(tableModelProjects.PM_PROJ_SNET_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_SNET_DATENull()
		{
			base[tableModelProjects.PM_PROJ_SNET_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_FNLT_DATENull()
		{
			return IsNull(tableModelProjects.PM_PROJ_FNLT_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_FNLT_DATENull()
		{
			base[tableModelProjects.PM_PROJ_FNLT_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_PRIORITYNull()
		{
			return IsNull(tableModelProjects.PM_PROJ_PRIORITYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_PRIORITYNull()
		{
			base[tableModelProjects.PM_PROJ_PRIORITYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_RES_OPTNull()
		{
			return IsNull(tableModelProjects.PM_PROJ_RES_OPTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_RES_OPTNull()
		{
			base[tableModelProjects.PM_PROJ_RES_OPTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_SCHEDULING_OPTNull()
		{
			return IsNull(tableModelProjects.PM_PROJ_SCHEDULING_OPTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_SCHEDULING_OPTNull()
		{
			base[tableModelProjects.PM_PROJ_SCHEDULING_OPTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_ACTUAL_COSTNull()
		{
			return IsNull(tableModelProjects.PM_PROJ_ACTUAL_COSTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_ACTUAL_COSTNull()
		{
			base[tableModelProjects.PM_PROJ_ACTUAL_COSTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPM_PROJ_ACTUAL_EXPENSENull()
		{
			return IsNull(tableModelProjects.PM_PROJ_ACTUAL_EXPENSEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPM_PROJ_ACTUAL_EXPENSENull()
		{
			base[tableModelProjects.PM_PROJ_ACTUAL_EXPENSEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ModelProjectsRowChangeEvent : EventArgs
	{
		private ModelProjectsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ModelProjectsRowChangeEvent(ModelProjectsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ModelProjectsDataTable tableModelProjects;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ModelProjectsDataTable ModelProjects => tableModelProjects;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ModelProjects, "PM_PROJ_SNET_DATE", "PM_PROJ_IS_ACTIVE", "PM_PROJ_IS_USER_SELECTED", "PROJ_NAME", "PM_PROJ_FNLT_DATE", "PM_PROJ_ACTUAL_COST", "PM_PROJ_PRIORITY", "PM_PROJ_SCHEDULING_OPT", "PM_PROJ_UID", "PROJ_UID", "PM_PROJ_RES_OPT", "PM_UID", "PM_PROJ_IS_RELATED", "PM_PROJ_ACTUAL_EXPENSE");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ModelProjectsDataSet()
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
	protected ModelProjectsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ModelProjects"] != null)
			{
				base.Tables.Add(new ModelProjectsDataTable(dataSet.Tables["ModelProjects"]));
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
		ModelProjectsDataSet modelProjectsDataSet = (ModelProjectsDataSet)base.Clone();
		modelProjectsDataSet.InitVars();
		modelProjectsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return modelProjectsDataSet;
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
			if (dataSet.Tables["ModelProjects"] != null)
			{
				base.Tables.Add(new ModelProjectsDataTable(dataSet.Tables["ModelProjects"]));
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
		tableModelProjects = (ModelProjectsDataTable)base.Tables["ModelProjects"];
		if (initTable && tableModelProjects != null)
		{
			tableModelProjects.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ModelProjectsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ModelProjectDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableModelProjects = new ModelProjectsDataTable();
		base.Tables.Add(tableModelProjects);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeModelProjects()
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
		ModelProjectsDataSet modelProjectsDataSet = new ModelProjectsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = modelProjectsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = modelProjectsDataSet.GetSchemaSerializable();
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
