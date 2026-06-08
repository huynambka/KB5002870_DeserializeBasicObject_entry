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
[XmlRoot("CubeFieldSettingDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class CubeFieldSettingDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectDimensionRowChangeEventHandler(object sender, ProjectDimensionRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourceDimensionRowChangeEventHandler(object sender, ResourceDimensionRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskDimensionRowChangeEventHandler(object sender, TaskDimensionRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentDimensionRowChangeEventHandler(object sender, AssignmentDimensionRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectMeasureRowChangeEventHandler(object sender, ProjectMeasureRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourceMeasureRowChangeEventHandler(object sender, ResourceMeasureRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskMeasureRowChangeEventHandler(object sender, TaskMeasureRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentMeasureRowChangeEventHandler(object sender, AssignmentMeasureRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectDimensionDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROP_UID;

		private DataColumn columnPROP_ID;

		private DataColumn columnENT_TYPE_UID;

		private DataColumn columnENT_NAME;

		private DataColumn columnPROP_NAME;

		private DataColumn columnInCube;

		private DataColumn columnPROP_TYPE;

		private DataColumn columnIsIntrinsic;

		private DataColumn columnIsLookUp;

		private DataColumn columnPRIMARY_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_UIDColumn => columnPROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_IDColumn => columnPROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_TYPE_UIDColumn => columnENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_NAMEColumn => columnENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_NAMEColumn => columnPROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InCubeColumn => columnInCube;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_TYPEColumn => columnPROP_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsIntrinsicColumn => columnIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsLookUpColumn => columnIsLookUp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDimensionRow this[int index] => (ProjectDimensionRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectDimensionRowChangeEventHandler ProjectDimensionRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectDimensionRowChangeEventHandler ProjectDimensionRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectDimensionRowChangeEventHandler ProjectDimensionRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectDimensionRowChangeEventHandler ProjectDimensionRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDimensionDataTable()
		{
			base.TableName = "ProjectDimension";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectDimensionDataTable(DataTable table)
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
		protected ProjectDimensionDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectDimensionRow(ProjectDimensionRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDimensionRow AddProjectDimensionRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, Guid PRIMARY_ENT_TYPE_UID)
		{
			ProjectDimensionRow projectDimensionRow = (ProjectDimensionRow)NewRow();
			object[] itemArray = new object[10] { PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, PRIMARY_ENT_TYPE_UID };
			projectDimensionRow.ItemArray = itemArray;
			base.Rows.Add(projectDimensionRow);
			return projectDimensionRow;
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
			ProjectDimensionDataTable projectDimensionDataTable = (ProjectDimensionDataTable)base.Clone();
			projectDimensionDataTable.InitVars();
			return projectDimensionDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectDimensionDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROP_UID = base.Columns["PROP_UID"];
			columnPROP_ID = base.Columns["PROP_ID"];
			columnENT_TYPE_UID = base.Columns["ENT_TYPE_UID"];
			columnENT_NAME = base.Columns["ENT_NAME"];
			columnPROP_NAME = base.Columns["PROP_NAME"];
			columnInCube = base.Columns["InCube"];
			columnPROP_TYPE = base.Columns["PROP_TYPE"];
			columnIsIntrinsic = base.Columns["IsIntrinsic"];
			columnIsLookUp = base.Columns["IsLookUp"];
			columnPRIMARY_ENT_TYPE_UID = base.Columns["PRIMARY_ENT_TYPE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROP_UID = new DataColumn("PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROP_UID);
			columnPROP_ID = new DataColumn("PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROP_ID);
			columnENT_TYPE_UID = new DataColumn("ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENT_TYPE_UID);
			columnENT_NAME = new DataColumn("ENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENT_NAME);
			columnPROP_NAME = new DataColumn("PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROP_NAME);
			columnInCube = new DataColumn("InCube", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnInCube);
			columnPROP_TYPE = new DataColumn("PROP_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnPROP_TYPE);
			columnIsIntrinsic = new DataColumn("IsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsIntrinsic);
			columnIsLookUp = new DataColumn("IsLookUp", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsLookUp);
			columnPRIMARY_ENT_TYPE_UID = new DataColumn("PRIMARY_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIMARY_ENT_TYPE_UID);
			columnPROP_UID.AllowDBNull = false;
			columnENT_TYPE_UID.AllowDBNull = false;
			columnENT_NAME.ReadOnly = true;
			columnPROP_NAME.AllowDBNull = false;
			columnIsIntrinsic.ReadOnly = true;
			columnIsLookUp.ReadOnly = true;
			columnPRIMARY_ENT_TYPE_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDimensionRow NewProjectDimensionRow()
		{
			return (ProjectDimensionRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectDimensionRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectDimensionRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectDimensionRowChanged != null)
			{
				this.ProjectDimensionRowChanged(this, new ProjectDimensionRowChangeEvent((ProjectDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectDimensionRowChanging != null)
			{
				this.ProjectDimensionRowChanging(this, new ProjectDimensionRowChangeEvent((ProjectDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectDimensionRowDeleted != null)
			{
				this.ProjectDimensionRowDeleted(this, new ProjectDimensionRowChangeEvent((ProjectDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectDimensionRowDeleting != null)
			{
				this.ProjectDimensionRowDeleting(this, new ProjectDimensionRowChangeEvent((ProjectDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectDimensionRow(ProjectDimensionRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeFieldSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectDimensionDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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
	public class ResourceDimensionDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROP_UID;

		private DataColumn columnPROP_ID;

		private DataColumn columnENT_TYPE_UID;

		private DataColumn columnENT_NAME;

		private DataColumn columnPROP_NAME;

		private DataColumn columnInCube;

		private DataColumn columnPROP_TYPE;

		private DataColumn columnIsIntrinsic;

		private DataColumn columnIsLookUp;

		private DataColumn columnPRIMARY_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_UIDColumn => columnPROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_IDColumn => columnPROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_TYPE_UIDColumn => columnENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_NAMEColumn => columnENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_NAMEColumn => columnPROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InCubeColumn => columnInCube;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_TYPEColumn => columnPROP_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsIntrinsicColumn => columnIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsLookUpColumn => columnIsLookUp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDimensionRow this[int index] => (ResourceDimensionRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceDimensionRowChangeEventHandler ResourceDimensionRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceDimensionRowChangeEventHandler ResourceDimensionRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceDimensionRowChangeEventHandler ResourceDimensionRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceDimensionRowChangeEventHandler ResourceDimensionRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDimensionDataTable()
		{
			base.TableName = "ResourceDimension";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceDimensionDataTable(DataTable table)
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
		protected ResourceDimensionDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourceDimensionRow(ResourceDimensionRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDimensionRow AddResourceDimensionRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, Guid PRIMARY_ENT_TYPE_UID)
		{
			ResourceDimensionRow resourceDimensionRow = (ResourceDimensionRow)NewRow();
			object[] itemArray = new object[10] { PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, PRIMARY_ENT_TYPE_UID };
			resourceDimensionRow.ItemArray = itemArray;
			base.Rows.Add(resourceDimensionRow);
			return resourceDimensionRow;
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
			ResourceDimensionDataTable resourceDimensionDataTable = (ResourceDimensionDataTable)base.Clone();
			resourceDimensionDataTable.InitVars();
			return resourceDimensionDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourceDimensionDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROP_UID = base.Columns["PROP_UID"];
			columnPROP_ID = base.Columns["PROP_ID"];
			columnENT_TYPE_UID = base.Columns["ENT_TYPE_UID"];
			columnENT_NAME = base.Columns["ENT_NAME"];
			columnPROP_NAME = base.Columns["PROP_NAME"];
			columnInCube = base.Columns["InCube"];
			columnPROP_TYPE = base.Columns["PROP_TYPE"];
			columnIsIntrinsic = base.Columns["IsIntrinsic"];
			columnIsLookUp = base.Columns["IsLookUp"];
			columnPRIMARY_ENT_TYPE_UID = base.Columns["PRIMARY_ENT_TYPE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROP_UID = new DataColumn("PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROP_UID);
			columnPROP_ID = new DataColumn("PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROP_ID);
			columnENT_TYPE_UID = new DataColumn("ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENT_TYPE_UID);
			columnENT_NAME = new DataColumn("ENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENT_NAME);
			columnPROP_NAME = new DataColumn("PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROP_NAME);
			columnInCube = new DataColumn("InCube", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnInCube);
			columnPROP_TYPE = new DataColumn("PROP_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnPROP_TYPE);
			columnIsIntrinsic = new DataColumn("IsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsIntrinsic);
			columnIsLookUp = new DataColumn("IsLookUp", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsLookUp);
			columnPRIMARY_ENT_TYPE_UID = new DataColumn("PRIMARY_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIMARY_ENT_TYPE_UID);
			columnPROP_UID.AllowDBNull = false;
			columnENT_TYPE_UID.AllowDBNull = false;
			columnENT_NAME.ReadOnly = true;
			columnPROP_NAME.AllowDBNull = false;
			columnIsIntrinsic.ReadOnly = true;
			columnIsLookUp.ReadOnly = true;
			columnPRIMARY_ENT_TYPE_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDimensionRow NewResourceDimensionRow()
		{
			return (ResourceDimensionRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourceDimensionRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourceDimensionRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourceDimensionRowChanged != null)
			{
				this.ResourceDimensionRowChanged(this, new ResourceDimensionRowChangeEvent((ResourceDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourceDimensionRowChanging != null)
			{
				this.ResourceDimensionRowChanging(this, new ResourceDimensionRowChangeEvent((ResourceDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourceDimensionRowDeleted != null)
			{
				this.ResourceDimensionRowDeleted(this, new ResourceDimensionRowChangeEvent((ResourceDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourceDimensionRowDeleting != null)
			{
				this.ResourceDimensionRowDeleting(this, new ResourceDimensionRowChangeEvent((ResourceDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourceDimensionRow(ResourceDimensionRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeFieldSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourceDimensionDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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
	public class TaskDimensionDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROP_UID;

		private DataColumn columnPROP_ID;

		private DataColumn columnENT_TYPE_UID;

		private DataColumn columnENT_NAME;

		private DataColumn columnPROP_NAME;

		private DataColumn columnInCube;

		private DataColumn columnPROP_TYPE;

		private DataColumn columnIsIntrinsic;

		private DataColumn columnIsLookUp;

		private DataColumn columnPRIMARY_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_UIDColumn => columnPROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_IDColumn => columnPROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_TYPE_UIDColumn => columnENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_NAMEColumn => columnENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_NAMEColumn => columnPROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InCubeColumn => columnInCube;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_TYPEColumn => columnPROP_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsIntrinsicColumn => columnIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsLookUpColumn => columnIsLookUp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDimensionRow this[int index] => (TaskDimensionRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskDimensionRowChangeEventHandler TaskDimensionRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskDimensionRowChangeEventHandler TaskDimensionRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskDimensionRowChangeEventHandler TaskDimensionRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskDimensionRowChangeEventHandler TaskDimensionRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDimensionDataTable()
		{
			base.TableName = "TaskDimension";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskDimensionDataTable(DataTable table)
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
		protected TaskDimensionDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTaskDimensionRow(TaskDimensionRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDimensionRow AddTaskDimensionRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, Guid PRIMARY_ENT_TYPE_UID)
		{
			TaskDimensionRow taskDimensionRow = (TaskDimensionRow)NewRow();
			object[] itemArray = new object[10] { PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, PRIMARY_ENT_TYPE_UID };
			taskDimensionRow.ItemArray = itemArray;
			base.Rows.Add(taskDimensionRow);
			return taskDimensionRow;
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
			TaskDimensionDataTable taskDimensionDataTable = (TaskDimensionDataTable)base.Clone();
			taskDimensionDataTable.InitVars();
			return taskDimensionDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TaskDimensionDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROP_UID = base.Columns["PROP_UID"];
			columnPROP_ID = base.Columns["PROP_ID"];
			columnENT_TYPE_UID = base.Columns["ENT_TYPE_UID"];
			columnENT_NAME = base.Columns["ENT_NAME"];
			columnPROP_NAME = base.Columns["PROP_NAME"];
			columnInCube = base.Columns["InCube"];
			columnPROP_TYPE = base.Columns["PROP_TYPE"];
			columnIsIntrinsic = base.Columns["IsIntrinsic"];
			columnIsLookUp = base.Columns["IsLookUp"];
			columnPRIMARY_ENT_TYPE_UID = base.Columns["PRIMARY_ENT_TYPE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROP_UID = new DataColumn("PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROP_UID);
			columnPROP_ID = new DataColumn("PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROP_ID);
			columnENT_TYPE_UID = new DataColumn("ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENT_TYPE_UID);
			columnENT_NAME = new DataColumn("ENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENT_NAME);
			columnPROP_NAME = new DataColumn("PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROP_NAME);
			columnInCube = new DataColumn("InCube", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnInCube);
			columnPROP_TYPE = new DataColumn("PROP_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnPROP_TYPE);
			columnIsIntrinsic = new DataColumn("IsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsIntrinsic);
			columnIsLookUp = new DataColumn("IsLookUp", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsLookUp);
			columnPRIMARY_ENT_TYPE_UID = new DataColumn("PRIMARY_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIMARY_ENT_TYPE_UID);
			columnPROP_UID.AllowDBNull = false;
			columnENT_TYPE_UID.AllowDBNull = false;
			columnENT_NAME.ReadOnly = true;
			columnPROP_NAME.AllowDBNull = false;
			columnIsIntrinsic.ReadOnly = true;
			columnIsLookUp.ReadOnly = true;
			columnPRIMARY_ENT_TYPE_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDimensionRow NewTaskDimensionRow()
		{
			return (TaskDimensionRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TaskDimensionRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TaskDimensionRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TaskDimensionRowChanged != null)
			{
				this.TaskDimensionRowChanged(this, new TaskDimensionRowChangeEvent((TaskDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TaskDimensionRowChanging != null)
			{
				this.TaskDimensionRowChanging(this, new TaskDimensionRowChangeEvent((TaskDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TaskDimensionRowDeleted != null)
			{
				this.TaskDimensionRowDeleted(this, new TaskDimensionRowChangeEvent((TaskDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TaskDimensionRowDeleting != null)
			{
				this.TaskDimensionRowDeleting(this, new TaskDimensionRowChangeEvent((TaskDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTaskDimensionRow(TaskDimensionRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeFieldSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskDimensionDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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
	public class AssignmentDimensionDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROP_UID;

		private DataColumn columnPROP_ID;

		private DataColumn columnENT_TYPE_UID;

		private DataColumn columnENT_NAME;

		private DataColumn columnPROP_NAME;

		private DataColumn columnInCube;

		private DataColumn columnPROP_TYPE;

		private DataColumn columnIsIntrinsic;

		private DataColumn columnIsLookUp;

		private DataColumn columnPRIMARY_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_UIDColumn => columnPROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_IDColumn => columnPROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_TYPE_UIDColumn => columnENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_NAMEColumn => columnENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_NAMEColumn => columnPROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InCubeColumn => columnInCube;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_TYPEColumn => columnPROP_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsIntrinsicColumn => columnIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsLookUpColumn => columnIsLookUp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDimensionRow this[int index] => (AssignmentDimensionRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentDimensionRowChangeEventHandler AssignmentDimensionRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentDimensionRowChangeEventHandler AssignmentDimensionRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentDimensionRowChangeEventHandler AssignmentDimensionRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentDimensionRowChangeEventHandler AssignmentDimensionRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDimensionDataTable()
		{
			base.TableName = "AssignmentDimension";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentDimensionDataTable(DataTable table)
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
		protected AssignmentDimensionDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentDimensionRow(AssignmentDimensionRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDimensionRow AddAssignmentDimensionRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, Guid PRIMARY_ENT_TYPE_UID)
		{
			AssignmentDimensionRow assignmentDimensionRow = (AssignmentDimensionRow)NewRow();
			object[] itemArray = new object[10] { PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, PRIMARY_ENT_TYPE_UID };
			assignmentDimensionRow.ItemArray = itemArray;
			base.Rows.Add(assignmentDimensionRow);
			return assignmentDimensionRow;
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
			AssignmentDimensionDataTable assignmentDimensionDataTable = (AssignmentDimensionDataTable)base.Clone();
			assignmentDimensionDataTable.InitVars();
			return assignmentDimensionDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentDimensionDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROP_UID = base.Columns["PROP_UID"];
			columnPROP_ID = base.Columns["PROP_ID"];
			columnENT_TYPE_UID = base.Columns["ENT_TYPE_UID"];
			columnENT_NAME = base.Columns["ENT_NAME"];
			columnPROP_NAME = base.Columns["PROP_NAME"];
			columnInCube = base.Columns["InCube"];
			columnPROP_TYPE = base.Columns["PROP_TYPE"];
			columnIsIntrinsic = base.Columns["IsIntrinsic"];
			columnIsLookUp = base.Columns["IsLookUp"];
			columnPRIMARY_ENT_TYPE_UID = base.Columns["PRIMARY_ENT_TYPE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROP_UID = new DataColumn("PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROP_UID);
			columnPROP_ID = new DataColumn("PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROP_ID);
			columnENT_TYPE_UID = new DataColumn("ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENT_TYPE_UID);
			columnENT_NAME = new DataColumn("ENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENT_NAME);
			columnPROP_NAME = new DataColumn("PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROP_NAME);
			columnInCube = new DataColumn("InCube", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnInCube);
			columnPROP_TYPE = new DataColumn("PROP_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnPROP_TYPE);
			columnIsIntrinsic = new DataColumn("IsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsIntrinsic);
			columnIsLookUp = new DataColumn("IsLookUp", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsLookUp);
			columnPRIMARY_ENT_TYPE_UID = new DataColumn("PRIMARY_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIMARY_ENT_TYPE_UID);
			columnENT_TYPE_UID.AllowDBNull = false;
			columnENT_NAME.ReadOnly = true;
			columnPROP_NAME.AllowDBNull = false;
			columnIsIntrinsic.ReadOnly = true;
			columnIsLookUp.ReadOnly = true;
			columnPRIMARY_ENT_TYPE_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDimensionRow NewAssignmentDimensionRow()
		{
			return (AssignmentDimensionRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentDimensionRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentDimensionRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentDimensionRowChanged != null)
			{
				this.AssignmentDimensionRowChanged(this, new AssignmentDimensionRowChangeEvent((AssignmentDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentDimensionRowChanging != null)
			{
				this.AssignmentDimensionRowChanging(this, new AssignmentDimensionRowChangeEvent((AssignmentDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentDimensionRowDeleted != null)
			{
				this.AssignmentDimensionRowDeleted(this, new AssignmentDimensionRowChangeEvent((AssignmentDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentDimensionRowDeleting != null)
			{
				this.AssignmentDimensionRowDeleting(this, new AssignmentDimensionRowChangeEvent((AssignmentDimensionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentDimensionRow(AssignmentDimensionRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeFieldSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentDimensionDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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
	public class ProjectMeasureDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROP_UID;

		private DataColumn columnPROP_ID;

		private DataColumn columnENT_TYPE_UID;

		private DataColumn columnENT_NAME;

		private DataColumn columnPROP_NAME;

		private DataColumn columnInCube;

		private DataColumn columnPROP_TYPE;

		private DataColumn columnIsIntrinsic;

		private DataColumn columnIsLookUp;

		private DataColumn columnPRIMARY_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_UIDColumn => columnPROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_IDColumn => columnPROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_TYPE_UIDColumn => columnENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_NAMEColumn => columnENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_NAMEColumn => columnPROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InCubeColumn => columnInCube;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_TYPEColumn => columnPROP_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsIntrinsicColumn => columnIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsLookUpColumn => columnIsLookUp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectMeasureRow this[int index] => (ProjectMeasureRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectMeasureRowChangeEventHandler ProjectMeasureRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectMeasureRowChangeEventHandler ProjectMeasureRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectMeasureRowChangeEventHandler ProjectMeasureRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectMeasureRowChangeEventHandler ProjectMeasureRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectMeasureDataTable()
		{
			base.TableName = "ProjectMeasure";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectMeasureDataTable(DataTable table)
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
		protected ProjectMeasureDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectMeasureRow(ProjectMeasureRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectMeasureRow AddProjectMeasureRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, Guid PRIMARY_ENT_TYPE_UID)
		{
			ProjectMeasureRow projectMeasureRow = (ProjectMeasureRow)NewRow();
			object[] itemArray = new object[10] { PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, PRIMARY_ENT_TYPE_UID };
			projectMeasureRow.ItemArray = itemArray;
			base.Rows.Add(projectMeasureRow);
			return projectMeasureRow;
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
			ProjectMeasureDataTable projectMeasureDataTable = (ProjectMeasureDataTable)base.Clone();
			projectMeasureDataTable.InitVars();
			return projectMeasureDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectMeasureDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROP_UID = base.Columns["PROP_UID"];
			columnPROP_ID = base.Columns["PROP_ID"];
			columnENT_TYPE_UID = base.Columns["ENT_TYPE_UID"];
			columnENT_NAME = base.Columns["ENT_NAME"];
			columnPROP_NAME = base.Columns["PROP_NAME"];
			columnInCube = base.Columns["InCube"];
			columnPROP_TYPE = base.Columns["PROP_TYPE"];
			columnIsIntrinsic = base.Columns["IsIntrinsic"];
			columnIsLookUp = base.Columns["IsLookUp"];
			columnPRIMARY_ENT_TYPE_UID = base.Columns["PRIMARY_ENT_TYPE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROP_UID = new DataColumn("PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROP_UID);
			columnPROP_ID = new DataColumn("PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROP_ID);
			columnENT_TYPE_UID = new DataColumn("ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENT_TYPE_UID);
			columnENT_NAME = new DataColumn("ENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENT_NAME);
			columnPROP_NAME = new DataColumn("PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROP_NAME);
			columnInCube = new DataColumn("InCube", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnInCube);
			columnPROP_TYPE = new DataColumn("PROP_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnPROP_TYPE);
			columnIsIntrinsic = new DataColumn("IsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsIntrinsic);
			columnIsLookUp = new DataColumn("IsLookUp", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsLookUp);
			columnPRIMARY_ENT_TYPE_UID = new DataColumn("PRIMARY_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIMARY_ENT_TYPE_UID);
			columnPROP_UID.AllowDBNull = false;
			columnENT_TYPE_UID.AllowDBNull = false;
			columnENT_NAME.ReadOnly = true;
			columnPROP_NAME.AllowDBNull = false;
			columnInCube.AllowDBNull = false;
			columnIsIntrinsic.ReadOnly = true;
			columnIsLookUp.ReadOnly = true;
			columnPRIMARY_ENT_TYPE_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectMeasureRow NewProjectMeasureRow()
		{
			return (ProjectMeasureRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectMeasureRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectMeasureRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectMeasureRowChanged != null)
			{
				this.ProjectMeasureRowChanged(this, new ProjectMeasureRowChangeEvent((ProjectMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectMeasureRowChanging != null)
			{
				this.ProjectMeasureRowChanging(this, new ProjectMeasureRowChangeEvent((ProjectMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectMeasureRowDeleted != null)
			{
				this.ProjectMeasureRowDeleted(this, new ProjectMeasureRowChangeEvent((ProjectMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectMeasureRowDeleting != null)
			{
				this.ProjectMeasureRowDeleting(this, new ProjectMeasureRowChangeEvent((ProjectMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectMeasureRow(ProjectMeasureRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeFieldSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectMeasureDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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
	public class ResourceMeasureDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROP_UID;

		private DataColumn columnPROP_ID;

		private DataColumn columnENT_TYPE_UID;

		private DataColumn columnENT_NAME;

		private DataColumn columnPROP_NAME;

		private DataColumn columnInCube;

		private DataColumn columnPROP_TYPE;

		private DataColumn columnIsIntrinsic;

		private DataColumn columnIsLookUp;

		private DataColumn columnPRIMARY_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_UIDColumn => columnPROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_IDColumn => columnPROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_TYPE_UIDColumn => columnENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_NAMEColumn => columnENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_NAMEColumn => columnPROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InCubeColumn => columnInCube;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_TYPEColumn => columnPROP_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsIntrinsicColumn => columnIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsLookUpColumn => columnIsLookUp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceMeasureRow this[int index] => (ResourceMeasureRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceMeasureRowChangeEventHandler ResourceMeasureRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceMeasureRowChangeEventHandler ResourceMeasureRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceMeasureRowChangeEventHandler ResourceMeasureRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceMeasureRowChangeEventHandler ResourceMeasureRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceMeasureDataTable()
		{
			base.TableName = "ResourceMeasure";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceMeasureDataTable(DataTable table)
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
		protected ResourceMeasureDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourceMeasureRow(ResourceMeasureRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceMeasureRow AddResourceMeasureRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, Guid PRIMARY_ENT_TYPE_UID)
		{
			ResourceMeasureRow resourceMeasureRow = (ResourceMeasureRow)NewRow();
			object[] itemArray = new object[10] { PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, PRIMARY_ENT_TYPE_UID };
			resourceMeasureRow.ItemArray = itemArray;
			base.Rows.Add(resourceMeasureRow);
			return resourceMeasureRow;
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
			ResourceMeasureDataTable resourceMeasureDataTable = (ResourceMeasureDataTable)base.Clone();
			resourceMeasureDataTable.InitVars();
			return resourceMeasureDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourceMeasureDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROP_UID = base.Columns["PROP_UID"];
			columnPROP_ID = base.Columns["PROP_ID"];
			columnENT_TYPE_UID = base.Columns["ENT_TYPE_UID"];
			columnENT_NAME = base.Columns["ENT_NAME"];
			columnPROP_NAME = base.Columns["PROP_NAME"];
			columnInCube = base.Columns["InCube"];
			columnPROP_TYPE = base.Columns["PROP_TYPE"];
			columnIsIntrinsic = base.Columns["IsIntrinsic"];
			columnIsLookUp = base.Columns["IsLookUp"];
			columnPRIMARY_ENT_TYPE_UID = base.Columns["PRIMARY_ENT_TYPE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROP_UID = new DataColumn("PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROP_UID);
			columnPROP_ID = new DataColumn("PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROP_ID);
			columnENT_TYPE_UID = new DataColumn("ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENT_TYPE_UID);
			columnENT_NAME = new DataColumn("ENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENT_NAME);
			columnPROP_NAME = new DataColumn("PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROP_NAME);
			columnInCube = new DataColumn("InCube", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnInCube);
			columnPROP_TYPE = new DataColumn("PROP_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnPROP_TYPE);
			columnIsIntrinsic = new DataColumn("IsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsIntrinsic);
			columnIsLookUp = new DataColumn("IsLookUp", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsLookUp);
			columnPRIMARY_ENT_TYPE_UID = new DataColumn("PRIMARY_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIMARY_ENT_TYPE_UID);
			columnPROP_UID.AllowDBNull = false;
			columnENT_TYPE_UID.AllowDBNull = false;
			columnENT_NAME.ReadOnly = true;
			columnPROP_NAME.AllowDBNull = false;
			columnIsIntrinsic.ReadOnly = true;
			columnIsLookUp.ReadOnly = true;
			columnPRIMARY_ENT_TYPE_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceMeasureRow NewResourceMeasureRow()
		{
			return (ResourceMeasureRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourceMeasureRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourceMeasureRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourceMeasureRowChanged != null)
			{
				this.ResourceMeasureRowChanged(this, new ResourceMeasureRowChangeEvent((ResourceMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourceMeasureRowChanging != null)
			{
				this.ResourceMeasureRowChanging(this, new ResourceMeasureRowChangeEvent((ResourceMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourceMeasureRowDeleted != null)
			{
				this.ResourceMeasureRowDeleted(this, new ResourceMeasureRowChangeEvent((ResourceMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourceMeasureRowDeleting != null)
			{
				this.ResourceMeasureRowDeleting(this, new ResourceMeasureRowChangeEvent((ResourceMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourceMeasureRow(ResourceMeasureRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeFieldSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourceMeasureDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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
	public class TaskMeasureDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROP_UID;

		private DataColumn columnPROP_ID;

		private DataColumn columnENT_TYPE_UID;

		private DataColumn columnENT_NAME;

		private DataColumn columnPROP_NAME;

		private DataColumn columnInCube;

		private DataColumn columnPROP_TYPE;

		private DataColumn columnIsIntrinsic;

		private DataColumn columnIsLookUp;

		private DataColumn columnPRIMARY_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_UIDColumn => columnPROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_IDColumn => columnPROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_TYPE_UIDColumn => columnENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_NAMEColumn => columnENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_NAMEColumn => columnPROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InCubeColumn => columnInCube;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_TYPEColumn => columnPROP_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsIntrinsicColumn => columnIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsLookUpColumn => columnIsLookUp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskMeasureRow this[int index] => (TaskMeasureRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskMeasureRowChangeEventHandler TaskMeasureRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskMeasureRowChangeEventHandler TaskMeasureRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskMeasureRowChangeEventHandler TaskMeasureRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskMeasureRowChangeEventHandler TaskMeasureRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskMeasureDataTable()
		{
			base.TableName = "TaskMeasure";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskMeasureDataTable(DataTable table)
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
		protected TaskMeasureDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTaskMeasureRow(TaskMeasureRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskMeasureRow AddTaskMeasureRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, Guid PRIMARY_ENT_TYPE_UID)
		{
			TaskMeasureRow taskMeasureRow = (TaskMeasureRow)NewRow();
			object[] itemArray = new object[10] { PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, PRIMARY_ENT_TYPE_UID };
			taskMeasureRow.ItemArray = itemArray;
			base.Rows.Add(taskMeasureRow);
			return taskMeasureRow;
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
			TaskMeasureDataTable taskMeasureDataTable = (TaskMeasureDataTable)base.Clone();
			taskMeasureDataTable.InitVars();
			return taskMeasureDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TaskMeasureDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROP_UID = base.Columns["PROP_UID"];
			columnPROP_ID = base.Columns["PROP_ID"];
			columnENT_TYPE_UID = base.Columns["ENT_TYPE_UID"];
			columnENT_NAME = base.Columns["ENT_NAME"];
			columnPROP_NAME = base.Columns["PROP_NAME"];
			columnInCube = base.Columns["InCube"];
			columnPROP_TYPE = base.Columns["PROP_TYPE"];
			columnIsIntrinsic = base.Columns["IsIntrinsic"];
			columnIsLookUp = base.Columns["IsLookUp"];
			columnPRIMARY_ENT_TYPE_UID = base.Columns["PRIMARY_ENT_TYPE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROP_UID = new DataColumn("PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROP_UID);
			columnPROP_ID = new DataColumn("PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROP_ID);
			columnENT_TYPE_UID = new DataColumn("ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENT_TYPE_UID);
			columnENT_NAME = new DataColumn("ENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENT_NAME);
			columnPROP_NAME = new DataColumn("PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROP_NAME);
			columnInCube = new DataColumn("InCube", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnInCube);
			columnPROP_TYPE = new DataColumn("PROP_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnPROP_TYPE);
			columnIsIntrinsic = new DataColumn("IsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsIntrinsic);
			columnIsLookUp = new DataColumn("IsLookUp", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsLookUp);
			columnPRIMARY_ENT_TYPE_UID = new DataColumn("PRIMARY_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIMARY_ENT_TYPE_UID);
			columnPROP_UID.AllowDBNull = false;
			columnENT_TYPE_UID.AllowDBNull = false;
			columnENT_NAME.ReadOnly = true;
			columnPROP_NAME.AllowDBNull = false;
			columnIsIntrinsic.ReadOnly = true;
			columnIsLookUp.ReadOnly = true;
			columnPRIMARY_ENT_TYPE_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskMeasureRow NewTaskMeasureRow()
		{
			return (TaskMeasureRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TaskMeasureRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TaskMeasureRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TaskMeasureRowChanged != null)
			{
				this.TaskMeasureRowChanged(this, new TaskMeasureRowChangeEvent((TaskMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TaskMeasureRowChanging != null)
			{
				this.TaskMeasureRowChanging(this, new TaskMeasureRowChangeEvent((TaskMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TaskMeasureRowDeleted != null)
			{
				this.TaskMeasureRowDeleted(this, new TaskMeasureRowChangeEvent((TaskMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TaskMeasureRowDeleting != null)
			{
				this.TaskMeasureRowDeleting(this, new TaskMeasureRowChangeEvent((TaskMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTaskMeasureRow(TaskMeasureRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeFieldSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskMeasureDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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
	public class AssignmentMeasureDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROP_UID;

		private DataColumn columnPROP_ID;

		private DataColumn columnENT_TYPE_UID;

		private DataColumn columnENT_NAME;

		private DataColumn columnPROP_NAME;

		private DataColumn columnInCube;

		private DataColumn columnPROP_TYPE;

		private DataColumn columnIsIntrinsic;

		private DataColumn columnIsLookUp;

		private DataColumn columnPRIMARY_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_UIDColumn => columnPROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_IDColumn => columnPROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_TYPE_UIDColumn => columnENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ENT_NAMEColumn => columnENT_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_NAMEColumn => columnPROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InCubeColumn => columnInCube;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROP_TYPEColumn => columnPROP_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsIntrinsicColumn => columnIsIntrinsic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsLookUpColumn => columnIsLookUp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentMeasureRow this[int index] => (AssignmentMeasureRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentMeasureRowChangeEventHandler AssignmentMeasureRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentMeasureRowChangeEventHandler AssignmentMeasureRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentMeasureRowChangeEventHandler AssignmentMeasureRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentMeasureRowChangeEventHandler AssignmentMeasureRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentMeasureDataTable()
		{
			base.TableName = "AssignmentMeasure";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentMeasureDataTable(DataTable table)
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
		protected AssignmentMeasureDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentMeasureRow(AssignmentMeasureRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentMeasureRow AddAssignmentMeasureRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, Guid PRIMARY_ENT_TYPE_UID)
		{
			AssignmentMeasureRow assignmentMeasureRow = (AssignmentMeasureRow)NewRow();
			object[] itemArray = new object[10] { PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, PRIMARY_ENT_TYPE_UID };
			assignmentMeasureRow.ItemArray = itemArray;
			base.Rows.Add(assignmentMeasureRow);
			return assignmentMeasureRow;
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
			AssignmentMeasureDataTable assignmentMeasureDataTable = (AssignmentMeasureDataTable)base.Clone();
			assignmentMeasureDataTable.InitVars();
			return assignmentMeasureDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentMeasureDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROP_UID = base.Columns["PROP_UID"];
			columnPROP_ID = base.Columns["PROP_ID"];
			columnENT_TYPE_UID = base.Columns["ENT_TYPE_UID"];
			columnENT_NAME = base.Columns["ENT_NAME"];
			columnPROP_NAME = base.Columns["PROP_NAME"];
			columnInCube = base.Columns["InCube"];
			columnPROP_TYPE = base.Columns["PROP_TYPE"];
			columnIsIntrinsic = base.Columns["IsIntrinsic"];
			columnIsLookUp = base.Columns["IsLookUp"];
			columnPRIMARY_ENT_TYPE_UID = base.Columns["PRIMARY_ENT_TYPE_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROP_UID = new DataColumn("PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROP_UID);
			columnPROP_ID = new DataColumn("PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPROP_ID);
			columnENT_TYPE_UID = new DataColumn("ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnENT_TYPE_UID);
			columnENT_NAME = new DataColumn("ENT_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENT_NAME);
			columnPROP_NAME = new DataColumn("PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPROP_NAME);
			columnInCube = new DataColumn("InCube", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnInCube);
			columnPROP_TYPE = new DataColumn("PROP_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnPROP_TYPE);
			columnIsIntrinsic = new DataColumn("IsIntrinsic", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsIntrinsic);
			columnIsLookUp = new DataColumn("IsLookUp", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsLookUp);
			columnPRIMARY_ENT_TYPE_UID = new DataColumn("PRIMARY_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPRIMARY_ENT_TYPE_UID);
			columnENT_TYPE_UID.AllowDBNull = false;
			columnENT_NAME.ReadOnly = true;
			columnPROP_NAME.AllowDBNull = false;
			columnIsIntrinsic.ReadOnly = true;
			columnIsLookUp.ReadOnly = true;
			columnPRIMARY_ENT_TYPE_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentMeasureRow NewAssignmentMeasureRow()
		{
			return (AssignmentMeasureRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentMeasureRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentMeasureRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentMeasureRowChanged != null)
			{
				this.AssignmentMeasureRowChanged(this, new AssignmentMeasureRowChangeEvent((AssignmentMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentMeasureRowChanging != null)
			{
				this.AssignmentMeasureRowChanging(this, new AssignmentMeasureRowChangeEvent((AssignmentMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentMeasureRowDeleted != null)
			{
				this.AssignmentMeasureRowDeleted(this, new AssignmentMeasureRowChangeEvent((AssignmentMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentMeasureRowDeleting != null)
			{
				this.AssignmentMeasureRowDeleting(this, new AssignmentMeasureRowChangeEvent((AssignmentMeasureRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentMeasureRow(AssignmentMeasureRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeFieldSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentMeasureDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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

	public class ProjectDimensionRow : DataRow
	{
		private ProjectDimensionDataTable tableProjectDimension;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				return (Guid)base[tableProjectDimension.PROP_UIDColumn];
			}
			set
			{
				base[tableProjectDimension.PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjectDimension.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'ProjectDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectDimension.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableProjectDimension.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableProjectDimension.ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectDimension.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'ProjectDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectDimension.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableProjectDimension.PROP_NAMEColumn];
			}
			set
			{
				base[tableProjectDimension.PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool InCube
		{
			get
			{
				try
				{
					return (bool)base[tableProjectDimension.InCubeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'InCube' in table 'ProjectDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectDimension.InCubeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte PROP_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableProjectDimension.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'ProjectDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectDimension.PROP_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntrinsic
		{
			get
			{
				try
				{
					return (bool)base[tableProjectDimension.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'ProjectDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectDimension.IsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookUp
		{
			get
			{
				try
				{
					return (bool)base[tableProjectDimension.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'ProjectDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectDimension.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableProjectDimension.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableProjectDimension.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectDimensionRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectDimension = (ProjectDimensionDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableProjectDimension.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableProjectDimension.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableProjectDimension.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableProjectDimension.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInCubeNull()
		{
			return IsNull(tableProjectDimension.InCubeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInCubeNull()
		{
			base[tableProjectDimension.InCubeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableProjectDimension.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableProjectDimension.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableProjectDimension.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableProjectDimension.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableProjectDimension.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableProjectDimension.IsLookUpColumn] = Convert.DBNull;
		}
	}

	public class ResourceDimensionRow : DataRow
	{
		private ResourceDimensionDataTable tableResourceDimension;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				return (Guid)base[tableResourceDimension.PROP_UIDColumn];
			}
			set
			{
				base[tableResourceDimension.PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableResourceDimension.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'ResourceDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceDimension.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableResourceDimension.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableResourceDimension.ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableResourceDimension.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'ResourceDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceDimension.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableResourceDimension.PROP_NAMEColumn];
			}
			set
			{
				base[tableResourceDimension.PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool InCube
		{
			get
			{
				try
				{
					return (bool)base[tableResourceDimension.InCubeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'InCube' in table 'ResourceDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceDimension.InCubeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte PROP_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableResourceDimension.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'ResourceDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceDimension.PROP_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntrinsic
		{
			get
			{
				try
				{
					return (bool)base[tableResourceDimension.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'ResourceDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceDimension.IsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookUp
		{
			get
			{
				try
				{
					return (bool)base[tableResourceDimension.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'ResourceDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceDimension.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableResourceDimension.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableResourceDimension.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceDimensionRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResourceDimension = (ResourceDimensionDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableResourceDimension.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableResourceDimension.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableResourceDimension.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableResourceDimension.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInCubeNull()
		{
			return IsNull(tableResourceDimension.InCubeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInCubeNull()
		{
			base[tableResourceDimension.InCubeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableResourceDimension.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableResourceDimension.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableResourceDimension.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableResourceDimension.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableResourceDimension.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableResourceDimension.IsLookUpColumn] = Convert.DBNull;
		}
	}

	public class TaskDimensionRow : DataRow
	{
		private TaskDimensionDataTable tableTaskDimension;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				return (Guid)base[tableTaskDimension.PROP_UIDColumn];
			}
			set
			{
				base[tableTaskDimension.PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableTaskDimension.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'TaskDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskDimension.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableTaskDimension.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableTaskDimension.ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableTaskDimension.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'TaskDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskDimension.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableTaskDimension.PROP_NAMEColumn];
			}
			set
			{
				base[tableTaskDimension.PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool InCube
		{
			get
			{
				try
				{
					return (bool)base[tableTaskDimension.InCubeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'InCube' in table 'TaskDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskDimension.InCubeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte PROP_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableTaskDimension.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'TaskDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskDimension.PROP_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntrinsic
		{
			get
			{
				try
				{
					return (bool)base[tableTaskDimension.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'TaskDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskDimension.IsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookUp
		{
			get
			{
				try
				{
					return (bool)base[tableTaskDimension.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'TaskDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskDimension.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableTaskDimension.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableTaskDimension.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskDimensionRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTaskDimension = (TaskDimensionDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableTaskDimension.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableTaskDimension.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableTaskDimension.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableTaskDimension.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInCubeNull()
		{
			return IsNull(tableTaskDimension.InCubeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInCubeNull()
		{
			base[tableTaskDimension.InCubeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableTaskDimension.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableTaskDimension.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableTaskDimension.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableTaskDimension.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableTaskDimension.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableTaskDimension.IsLookUpColumn] = Convert.DBNull;
		}
	}

	public class AssignmentDimensionRow : DataRow
	{
		private AssignmentDimensionDataTable tableAssignmentDimension;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentDimension.PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_UID' in table 'AssignmentDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentDimension.PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentDimension.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'AssignmentDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentDimension.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableAssignmentDimension.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableAssignmentDimension.ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignmentDimension.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'AssignmentDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentDimension.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableAssignmentDimension.PROP_NAMEColumn];
			}
			set
			{
				base[tableAssignmentDimension.PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool InCube
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentDimension.InCubeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'InCube' in table 'AssignmentDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentDimension.InCubeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte PROP_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableAssignmentDimension.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'AssignmentDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentDimension.PROP_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntrinsic
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentDimension.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'AssignmentDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentDimension.IsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookUp
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentDimension.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'AssignmentDimension' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentDimension.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableAssignmentDimension.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableAssignmentDimension.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentDimensionRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentDimension = (AssignmentDimensionDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_UIDNull()
		{
			return IsNull(tableAssignmentDimension.PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_UIDNull()
		{
			base[tableAssignmentDimension.PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableAssignmentDimension.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableAssignmentDimension.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableAssignmentDimension.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableAssignmentDimension.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInCubeNull()
		{
			return IsNull(tableAssignmentDimension.InCubeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInCubeNull()
		{
			base[tableAssignmentDimension.InCubeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableAssignmentDimension.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableAssignmentDimension.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableAssignmentDimension.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableAssignmentDimension.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableAssignmentDimension.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableAssignmentDimension.IsLookUpColumn] = Convert.DBNull;
		}
	}

	public class ProjectMeasureRow : DataRow
	{
		private ProjectMeasureDataTable tableProjectMeasure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				return (Guid)base[tableProjectMeasure.PROP_UIDColumn];
			}
			set
			{
				base[tableProjectMeasure.PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableProjectMeasure.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'ProjectMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectMeasure.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableProjectMeasure.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableProjectMeasure.ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableProjectMeasure.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'ProjectMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectMeasure.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableProjectMeasure.PROP_NAMEColumn];
			}
			set
			{
				base[tableProjectMeasure.PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool InCube
		{
			get
			{
				return (bool)base[tableProjectMeasure.InCubeColumn];
			}
			set
			{
				base[tableProjectMeasure.InCubeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte PROP_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableProjectMeasure.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'ProjectMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectMeasure.PROP_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntrinsic
		{
			get
			{
				try
				{
					return (bool)base[tableProjectMeasure.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'ProjectMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectMeasure.IsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookUp
		{
			get
			{
				try
				{
					return (bool)base[tableProjectMeasure.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'ProjectMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectMeasure.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableProjectMeasure.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableProjectMeasure.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectMeasureRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectMeasure = (ProjectMeasureDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableProjectMeasure.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableProjectMeasure.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableProjectMeasure.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableProjectMeasure.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableProjectMeasure.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableProjectMeasure.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableProjectMeasure.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableProjectMeasure.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableProjectMeasure.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableProjectMeasure.IsLookUpColumn] = Convert.DBNull;
		}
	}

	public class ResourceMeasureRow : DataRow
	{
		private ResourceMeasureDataTable tableResourceMeasure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				return (Guid)base[tableResourceMeasure.PROP_UIDColumn];
			}
			set
			{
				base[tableResourceMeasure.PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableResourceMeasure.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'ResourceMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceMeasure.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableResourceMeasure.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableResourceMeasure.ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableResourceMeasure.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'ResourceMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceMeasure.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableResourceMeasure.PROP_NAMEColumn];
			}
			set
			{
				base[tableResourceMeasure.PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool InCube
		{
			get
			{
				try
				{
					return (bool)base[tableResourceMeasure.InCubeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'InCube' in table 'ResourceMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceMeasure.InCubeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte PROP_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableResourceMeasure.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'ResourceMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceMeasure.PROP_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntrinsic
		{
			get
			{
				try
				{
					return (bool)base[tableResourceMeasure.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'ResourceMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceMeasure.IsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookUp
		{
			get
			{
				try
				{
					return (bool)base[tableResourceMeasure.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'ResourceMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceMeasure.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableResourceMeasure.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableResourceMeasure.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceMeasureRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResourceMeasure = (ResourceMeasureDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableResourceMeasure.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableResourceMeasure.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableResourceMeasure.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableResourceMeasure.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInCubeNull()
		{
			return IsNull(tableResourceMeasure.InCubeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInCubeNull()
		{
			base[tableResourceMeasure.InCubeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableResourceMeasure.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableResourceMeasure.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableResourceMeasure.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableResourceMeasure.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableResourceMeasure.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableResourceMeasure.IsLookUpColumn] = Convert.DBNull;
		}
	}

	public class TaskMeasureRow : DataRow
	{
		private TaskMeasureDataTable tableTaskMeasure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				return (Guid)base[tableTaskMeasure.PROP_UIDColumn];
			}
			set
			{
				base[tableTaskMeasure.PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableTaskMeasure.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'TaskMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskMeasure.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableTaskMeasure.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableTaskMeasure.ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableTaskMeasure.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'TaskMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskMeasure.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableTaskMeasure.PROP_NAMEColumn];
			}
			set
			{
				base[tableTaskMeasure.PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool InCube
		{
			get
			{
				try
				{
					return (bool)base[tableTaskMeasure.InCubeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'InCube' in table 'TaskMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskMeasure.InCubeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte PROP_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableTaskMeasure.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'TaskMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskMeasure.PROP_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntrinsic
		{
			get
			{
				try
				{
					return (bool)base[tableTaskMeasure.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'TaskMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskMeasure.IsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookUp
		{
			get
			{
				try
				{
					return (bool)base[tableTaskMeasure.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'TaskMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskMeasure.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableTaskMeasure.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableTaskMeasure.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskMeasureRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTaskMeasure = (TaskMeasureDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableTaskMeasure.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableTaskMeasure.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableTaskMeasure.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableTaskMeasure.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInCubeNull()
		{
			return IsNull(tableTaskMeasure.InCubeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInCubeNull()
		{
			base[tableTaskMeasure.InCubeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableTaskMeasure.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableTaskMeasure.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableTaskMeasure.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableTaskMeasure.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableTaskMeasure.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableTaskMeasure.IsLookUpColumn] = Convert.DBNull;
		}
	}

	public class AssignmentMeasureRow : DataRow
	{
		private AssignmentMeasureDataTable tableAssignmentMeasure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentMeasure.PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_UID' in table 'AssignmentMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentMeasure.PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentMeasure.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'AssignmentMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentMeasure.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableAssignmentMeasure.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableAssignmentMeasure.ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENT_NAME
		{
			get
			{
				try
				{
					return (string)base[tableAssignmentMeasure.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'AssignmentMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentMeasure.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableAssignmentMeasure.PROP_NAMEColumn];
			}
			set
			{
				base[tableAssignmentMeasure.PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool InCube
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentMeasure.InCubeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'InCube' in table 'AssignmentMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentMeasure.InCubeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte PROP_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableAssignmentMeasure.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'AssignmentMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentMeasure.PROP_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntrinsic
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentMeasure.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'AssignmentMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentMeasure.IsIntrinsicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsLookUp
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentMeasure.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'AssignmentMeasure' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentMeasure.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableAssignmentMeasure.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableAssignmentMeasure.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentMeasureRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentMeasure = (AssignmentMeasureDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_UIDNull()
		{
			return IsNull(tableAssignmentMeasure.PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_UIDNull()
		{
			base[tableAssignmentMeasure.PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableAssignmentMeasure.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableAssignmentMeasure.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableAssignmentMeasure.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableAssignmentMeasure.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInCubeNull()
		{
			return IsNull(tableAssignmentMeasure.InCubeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInCubeNull()
		{
			base[tableAssignmentMeasure.InCubeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableAssignmentMeasure.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableAssignmentMeasure.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableAssignmentMeasure.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableAssignmentMeasure.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableAssignmentMeasure.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableAssignmentMeasure.IsLookUpColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectDimensionRowChangeEvent : EventArgs
	{
		private ProjectDimensionRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDimensionRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDimensionRowChangeEvent(ProjectDimensionRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourceDimensionRowChangeEvent : EventArgs
	{
		private ResourceDimensionRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDimensionRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDimensionRowChangeEvent(ResourceDimensionRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TaskDimensionRowChangeEvent : EventArgs
	{
		private TaskDimensionRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDimensionRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDimensionRowChangeEvent(TaskDimensionRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentDimensionRowChangeEvent : EventArgs
	{
		private AssignmentDimensionRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDimensionRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDimensionRowChangeEvent(AssignmentDimensionRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectMeasureRowChangeEvent : EventArgs
	{
		private ProjectMeasureRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectMeasureRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectMeasureRowChangeEvent(ProjectMeasureRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourceMeasureRowChangeEvent : EventArgs
	{
		private ResourceMeasureRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceMeasureRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceMeasureRowChangeEvent(ResourceMeasureRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TaskMeasureRowChangeEvent : EventArgs
	{
		private TaskMeasureRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskMeasureRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskMeasureRowChangeEvent(TaskMeasureRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentMeasureRowChangeEvent : EventArgs
	{
		private AssignmentMeasureRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentMeasureRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentMeasureRowChangeEvent(AssignmentMeasureRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ProjectDimensionDataTable tableProjectDimension;

	private ResourceDimensionDataTable tableResourceDimension;

	private TaskDimensionDataTable tableTaskDimension;

	private AssignmentDimensionDataTable tableAssignmentDimension;

	private ProjectMeasureDataTable tableProjectMeasure;

	private ResourceMeasureDataTable tableResourceMeasure;

	private TaskMeasureDataTable tableTaskMeasure;

	private AssignmentMeasureDataTable tableAssignmentMeasure;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectDimensionDataTable ProjectDimension => tableProjectDimension;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceDimensionDataTable ResourceDimension => tableResourceDimension;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskDimensionDataTable TaskDimension => tableTaskDimension;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentDimensionDataTable AssignmentDimension => tableAssignmentDimension;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectMeasureDataTable ProjectMeasure => tableProjectMeasure;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceMeasureDataTable ResourceMeasure => tableResourceMeasure;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskMeasureDataTable TaskMeasure => tableTaskMeasure;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentMeasureDataTable AssignmentMeasure => tableAssignmentMeasure;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ResourceDimension, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "PROP_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TaskMeasure, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "PROP_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectDimension, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "PROP_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ResourceMeasure, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "PROP_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentDimension, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "PROP_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TaskDimension, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "PROP_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentMeasure, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "PROP_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectMeasure, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "PROP_NAME");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CubeFieldSettingDataSet()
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
	protected CubeFieldSettingDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ProjectDimension"] != null)
			{
				base.Tables.Add(new ProjectDimensionDataTable(dataSet.Tables["ProjectDimension"]));
			}
			if (dataSet.Tables["ResourceDimension"] != null)
			{
				base.Tables.Add(new ResourceDimensionDataTable(dataSet.Tables["ResourceDimension"]));
			}
			if (dataSet.Tables["TaskDimension"] != null)
			{
				base.Tables.Add(new TaskDimensionDataTable(dataSet.Tables["TaskDimension"]));
			}
			if (dataSet.Tables["AssignmentDimension"] != null)
			{
				base.Tables.Add(new AssignmentDimensionDataTable(dataSet.Tables["AssignmentDimension"]));
			}
			if (dataSet.Tables["ProjectMeasure"] != null)
			{
				base.Tables.Add(new ProjectMeasureDataTable(dataSet.Tables["ProjectMeasure"]));
			}
			if (dataSet.Tables["ResourceMeasure"] != null)
			{
				base.Tables.Add(new ResourceMeasureDataTable(dataSet.Tables["ResourceMeasure"]));
			}
			if (dataSet.Tables["TaskMeasure"] != null)
			{
				base.Tables.Add(new TaskMeasureDataTable(dataSet.Tables["TaskMeasure"]));
			}
			if (dataSet.Tables["AssignmentMeasure"] != null)
			{
				base.Tables.Add(new AssignmentMeasureDataTable(dataSet.Tables["AssignmentMeasure"]));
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
		CubeFieldSettingDataSet cubeFieldSettingDataSet = (CubeFieldSettingDataSet)base.Clone();
		cubeFieldSettingDataSet.InitVars();
		cubeFieldSettingDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return cubeFieldSettingDataSet;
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
			if (dataSet.Tables["ProjectDimension"] != null)
			{
				base.Tables.Add(new ProjectDimensionDataTable(dataSet.Tables["ProjectDimension"]));
			}
			if (dataSet.Tables["ResourceDimension"] != null)
			{
				base.Tables.Add(new ResourceDimensionDataTable(dataSet.Tables["ResourceDimension"]));
			}
			if (dataSet.Tables["TaskDimension"] != null)
			{
				base.Tables.Add(new TaskDimensionDataTable(dataSet.Tables["TaskDimension"]));
			}
			if (dataSet.Tables["AssignmentDimension"] != null)
			{
				base.Tables.Add(new AssignmentDimensionDataTable(dataSet.Tables["AssignmentDimension"]));
			}
			if (dataSet.Tables["ProjectMeasure"] != null)
			{
				base.Tables.Add(new ProjectMeasureDataTable(dataSet.Tables["ProjectMeasure"]));
			}
			if (dataSet.Tables["ResourceMeasure"] != null)
			{
				base.Tables.Add(new ResourceMeasureDataTable(dataSet.Tables["ResourceMeasure"]));
			}
			if (dataSet.Tables["TaskMeasure"] != null)
			{
				base.Tables.Add(new TaskMeasureDataTable(dataSet.Tables["TaskMeasure"]));
			}
			if (dataSet.Tables["AssignmentMeasure"] != null)
			{
				base.Tables.Add(new AssignmentMeasureDataTable(dataSet.Tables["AssignmentMeasure"]));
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
		tableProjectDimension = (ProjectDimensionDataTable)base.Tables["ProjectDimension"];
		if (initTable && tableProjectDimension != null)
		{
			tableProjectDimension.InitVars();
		}
		tableResourceDimension = (ResourceDimensionDataTable)base.Tables["ResourceDimension"];
		if (initTable && tableResourceDimension != null)
		{
			tableResourceDimension.InitVars();
		}
		tableTaskDimension = (TaskDimensionDataTable)base.Tables["TaskDimension"];
		if (initTable && tableTaskDimension != null)
		{
			tableTaskDimension.InitVars();
		}
		tableAssignmentDimension = (AssignmentDimensionDataTable)base.Tables["AssignmentDimension"];
		if (initTable && tableAssignmentDimension != null)
		{
			tableAssignmentDimension.InitVars();
		}
		tableProjectMeasure = (ProjectMeasureDataTable)base.Tables["ProjectMeasure"];
		if (initTable && tableProjectMeasure != null)
		{
			tableProjectMeasure.InitVars();
		}
		tableResourceMeasure = (ResourceMeasureDataTable)base.Tables["ResourceMeasure"];
		if (initTable && tableResourceMeasure != null)
		{
			tableResourceMeasure.InitVars();
		}
		tableTaskMeasure = (TaskMeasureDataTable)base.Tables["TaskMeasure"];
		if (initTable && tableTaskMeasure != null)
		{
			tableTaskMeasure.InitVars();
		}
		tableAssignmentMeasure = (AssignmentMeasureDataTable)base.Tables["AssignmentMeasure"];
		if (initTable && tableAssignmentMeasure != null)
		{
			tableAssignmentMeasure.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "CubeFieldSettingDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CubeFieldSettingDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableProjectDimension = new ProjectDimensionDataTable();
		base.Tables.Add(tableProjectDimension);
		tableResourceDimension = new ResourceDimensionDataTable();
		base.Tables.Add(tableResourceDimension);
		tableTaskDimension = new TaskDimensionDataTable();
		base.Tables.Add(tableTaskDimension);
		tableAssignmentDimension = new AssignmentDimensionDataTable();
		base.Tables.Add(tableAssignmentDimension);
		tableProjectMeasure = new ProjectMeasureDataTable();
		base.Tables.Add(tableProjectMeasure);
		tableResourceMeasure = new ResourceMeasureDataTable();
		base.Tables.Add(tableResourceMeasure);
		tableTaskMeasure = new TaskMeasureDataTable();
		base.Tables.Add(tableTaskMeasure);
		tableAssignmentMeasure = new AssignmentMeasureDataTable();
		base.Tables.Add(tableAssignmentMeasure);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectDimension()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResourceDimension()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTaskDimension()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentDimension()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectMeasure()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResourceMeasure()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTaskMeasure()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentMeasure()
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
		CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = cubeFieldSettingDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = cubeFieldSettingDataSet.GetSchemaSerializable();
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
