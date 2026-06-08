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
[XmlRoot("ReportingWSSListItemAssociationDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingWSSListItemAssociationDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WSSListItemAssociationDataRowChangeEventHandler(object sender, WSSListItemAssociationDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WSSListItemAssociationDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnObject1ProjectUID;

		private DataColumn columnObject1Type;

		private DataColumn columnObject1ProjectItemUID;

		private DataColumn columnObject1SPItemID;

		private DataColumn columnObject2ProjectUID;

		private DataColumn columnObject2Type;

		private DataColumn columnObject2ProjectItemUID;

		private DataColumn columnObject2SPItemID;

		private DataColumn columnRelationshipTypeID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Object1ProjectUIDColumn => columnObject1ProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Object1TypeColumn => columnObject1Type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Object1ProjectItemUIDColumn => columnObject1ProjectItemUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Object1SPItemIDColumn => columnObject1SPItemID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Object2ProjectUIDColumn => columnObject2ProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Object2TypeColumn => columnObject2Type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Object2ProjectItemUIDColumn => columnObject2ProjectItemUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Object2SPItemIDColumn => columnObject2SPItemID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RelationshipTypeIDColumn => columnRelationshipTypeID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSListItemAssociationDataRow this[int index] => (WSSListItemAssociationDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WSSListItemAssociationDataRowChangeEventHandler WSSListItemAssociationDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WSSListItemAssociationDataRowChangeEventHandler WSSListItemAssociationDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WSSListItemAssociationDataRowChangeEventHandler WSSListItemAssociationDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WSSListItemAssociationDataRowChangeEventHandler WSSListItemAssociationDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSListItemAssociationDataDataTable()
		{
			base.TableName = "WSSListItemAssociationData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WSSListItemAssociationDataDataTable(DataTable table)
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
		protected WSSListItemAssociationDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWSSListItemAssociationDataRow(WSSListItemAssociationDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSListItemAssociationDataRow AddWSSListItemAssociationDataRow(Guid Object1ProjectUID, byte Object1Type, Guid Object1ProjectItemUID, int Object1SPItemID, Guid Object2ProjectUID, byte Object2Type, Guid Object2ProjectItemUID, int Object2SPItemID, byte RelationshipTypeID)
		{
			WSSListItemAssociationDataRow wSSListItemAssociationDataRow = (WSSListItemAssociationDataRow)NewRow();
			object[] itemArray = new object[9] { Object1ProjectUID, Object1Type, Object1ProjectItemUID, Object1SPItemID, Object2ProjectUID, Object2Type, Object2ProjectItemUID, Object2SPItemID, RelationshipTypeID };
			wSSListItemAssociationDataRow.ItemArray = itemArray;
			base.Rows.Add(wSSListItemAssociationDataRow);
			return wSSListItemAssociationDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSListItemAssociationDataRow FindByObject1ProjectUIDObject1TypeObject1ProjectItemUIDObject1SPItemIDObject2ProjectUIDObject2TypeObject2ProjectItemUIDObject2SPItemIDRelationshipTypeID(Guid Object1ProjectUID, byte Object1Type, Guid Object1ProjectItemUID, int Object1SPItemID, Guid Object2ProjectUID, byte Object2Type, Guid Object2ProjectItemUID, int Object2SPItemID, byte RelationshipTypeID)
		{
			return (WSSListItemAssociationDataRow)base.Rows.Find(new object[9] { Object1ProjectUID, Object1Type, Object1ProjectItemUID, Object1SPItemID, Object2ProjectUID, Object2Type, Object2ProjectItemUID, Object2SPItemID, RelationshipTypeID });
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
			WSSListItemAssociationDataDataTable wSSListItemAssociationDataDataTable = (WSSListItemAssociationDataDataTable)base.Clone();
			wSSListItemAssociationDataDataTable.InitVars();
			return wSSListItemAssociationDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WSSListItemAssociationDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnObject1ProjectUID = base.Columns["Object1ProjectUID"];
			columnObject1Type = base.Columns["Object1Type"];
			columnObject1ProjectItemUID = base.Columns["Object1ProjectItemUID"];
			columnObject1SPItemID = base.Columns["Object1SPItemID"];
			columnObject2ProjectUID = base.Columns["Object2ProjectUID"];
			columnObject2Type = base.Columns["Object2Type"];
			columnObject2ProjectItemUID = base.Columns["Object2ProjectItemUID"];
			columnObject2SPItemID = base.Columns["Object2SPItemID"];
			columnRelationshipTypeID = base.Columns["RelationshipTypeID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnObject1ProjectUID = new DataColumn("Object1ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnObject1ProjectUID);
			columnObject1Type = new DataColumn("Object1Type", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnObject1Type);
			columnObject1ProjectItemUID = new DataColumn("Object1ProjectItemUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnObject1ProjectItemUID);
			columnObject1SPItemID = new DataColumn("Object1SPItemID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnObject1SPItemID);
			columnObject2ProjectUID = new DataColumn("Object2ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnObject2ProjectUID);
			columnObject2Type = new DataColumn("Object2Type", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnObject2Type);
			columnObject2ProjectItemUID = new DataColumn("Object2ProjectItemUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnObject2ProjectItemUID);
			columnObject2SPItemID = new DataColumn("Object2SPItemID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnObject2SPItemID);
			columnRelationshipTypeID = new DataColumn("RelationshipTypeID", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnRelationshipTypeID);
			base.Constraints.Add(new UniqueConstraint("ReportingWSSListItemAssociationDataSetKey1", new DataColumn[9] { columnObject1ProjectUID, columnObject1Type, columnObject1ProjectItemUID, columnObject1SPItemID, columnObject2ProjectUID, columnObject2Type, columnObject2ProjectItemUID, columnObject2SPItemID, columnRelationshipTypeID }, isPrimaryKey: true));
			columnObject1ProjectUID.AllowDBNull = false;
			columnObject1Type.AllowDBNull = false;
			columnObject1ProjectItemUID.AllowDBNull = false;
			columnObject1SPItemID.AllowDBNull = false;
			columnObject2ProjectUID.AllowDBNull = false;
			columnObject2Type.AllowDBNull = false;
			columnObject2ProjectItemUID.AllowDBNull = false;
			columnObject2SPItemID.AllowDBNull = false;
			columnRelationshipTypeID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSListItemAssociationDataRow NewWSSListItemAssociationDataRow()
		{
			return (WSSListItemAssociationDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WSSListItemAssociationDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WSSListItemAssociationDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WSSListItemAssociationDataRowChanged != null)
			{
				this.WSSListItemAssociationDataRowChanged(this, new WSSListItemAssociationDataRowChangeEvent((WSSListItemAssociationDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WSSListItemAssociationDataRowChanging != null)
			{
				this.WSSListItemAssociationDataRowChanging(this, new WSSListItemAssociationDataRowChangeEvent((WSSListItemAssociationDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WSSListItemAssociationDataRowDeleted != null)
			{
				this.WSSListItemAssociationDataRowDeleted(this, new WSSListItemAssociationDataRowChangeEvent((WSSListItemAssociationDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WSSListItemAssociationDataRowDeleting != null)
			{
				this.WSSListItemAssociationDataRowDeleting(this, new WSSListItemAssociationDataRowChangeEvent((WSSListItemAssociationDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWSSListItemAssociationDataRow(WSSListItemAssociationDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingWSSListItemAssociationDataSet reportingWSSListItemAssociationDataSet = new ReportingWSSListItemAssociationDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingWSSListItemAssociationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WSSListItemAssociationDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingWSSListItemAssociationDataSet.GetSchemaSerializable();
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

	public class WSSListItemAssociationDataRow : DataRow
	{
		private WSSListItemAssociationDataDataTable tableWSSListItemAssociationData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid Object1ProjectUID
		{
			get
			{
				return (Guid)base[tableWSSListItemAssociationData.Object1ProjectUIDColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.Object1ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte Object1Type
		{
			get
			{
				return (byte)base[tableWSSListItemAssociationData.Object1TypeColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.Object1TypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid Object1ProjectItemUID
		{
			get
			{
				return (Guid)base[tableWSSListItemAssociationData.Object1ProjectItemUIDColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.Object1ProjectItemUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Object1SPItemID
		{
			get
			{
				return (int)base[tableWSSListItemAssociationData.Object1SPItemIDColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.Object1SPItemIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid Object2ProjectUID
		{
			get
			{
				return (Guid)base[tableWSSListItemAssociationData.Object2ProjectUIDColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.Object2ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte Object2Type
		{
			get
			{
				return (byte)base[tableWSSListItemAssociationData.Object2TypeColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.Object2TypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid Object2ProjectItemUID
		{
			get
			{
				return (Guid)base[tableWSSListItemAssociationData.Object2ProjectItemUIDColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.Object2ProjectItemUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Object2SPItemID
		{
			get
			{
				return (int)base[tableWSSListItemAssociationData.Object2SPItemIDColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.Object2SPItemIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte RelationshipTypeID
		{
			get
			{
				return (byte)base[tableWSSListItemAssociationData.RelationshipTypeIDColumn];
			}
			set
			{
				base[tableWSSListItemAssociationData.RelationshipTypeIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WSSListItemAssociationDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWSSListItemAssociationData = (WSSListItemAssociationDataDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WSSListItemAssociationDataRowChangeEvent : EventArgs
	{
		private WSSListItemAssociationDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSListItemAssociationDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSListItemAssociationDataRowChangeEvent(WSSListItemAssociationDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WSSListItemAssociationDataDataTable tableWSSListItemAssociationData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WSSListItemAssociationDataDataTable WSSListItemAssociationData => tableWSSListItemAssociationData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WSSListItemAssociationData, "RelationshipTypeID", "Object2Type", "Object1ProjectItemUID", "Object1Type", "Object1SPItemID", "Object2ProjectItemUID", "Object1ProjectUID", "Object2ProjectUID", "Object2SPItemID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingWSSListItemAssociationDataSet()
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
	protected ReportingWSSListItemAssociationDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["WSSListItemAssociationData"] != null)
			{
				base.Tables.Add(new WSSListItemAssociationDataDataTable(dataSet.Tables["WSSListItemAssociationData"]));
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
		ReportingWSSListItemAssociationDataSet reportingWSSListItemAssociationDataSet = (ReportingWSSListItemAssociationDataSet)base.Clone();
		reportingWSSListItemAssociationDataSet.InitVars();
		reportingWSSListItemAssociationDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingWSSListItemAssociationDataSet;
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
			if (dataSet.Tables["WSSListItemAssociationData"] != null)
			{
				base.Tables.Add(new WSSListItemAssociationDataDataTable(dataSet.Tables["WSSListItemAssociationData"]));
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
		tableWSSListItemAssociationData = (WSSListItemAssociationDataDataTable)base.Tables["WSSListItemAssociationData"];
		if (initTable && tableWSSListItemAssociationData != null)
		{
			tableWSSListItemAssociationData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingWSSListItemAssociationDataSet";
		base.Prefix = "";
		base.Namespace = "http://tempuri.org/ReportingWSSListItemAssociationDataSet.xsd";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWSSListItemAssociationData = new WSSListItemAssociationDataDataTable();
		base.Tables.Add(tableWSSListItemAssociationData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWSSListItemAssociationData()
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
		ReportingWSSListItemAssociationDataSet reportingWSSListItemAssociationDataSet = new ReportingWSSListItemAssociationDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingWSSListItemAssociationDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingWSSListItemAssociationDataSet.GetSchemaSerializable();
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
