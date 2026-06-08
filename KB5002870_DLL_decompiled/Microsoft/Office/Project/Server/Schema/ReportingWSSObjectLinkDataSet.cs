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
[XmlRoot("ReportingWSSObjectLinkDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingWSSObjectLinkDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WSSObjectLinkDataRowChangeEventHandler(object sender, WSSObjectLinkDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WSSObjectLinkDataDataTable : DataTable, IEnumerable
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
		public WSSObjectLinkDataRow this[int index] => (WSSObjectLinkDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WSSObjectLinkDataRowChangeEventHandler WSSObjectLinkDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WSSObjectLinkDataRowChangeEventHandler WSSObjectLinkDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WSSObjectLinkDataRowChangeEventHandler WSSObjectLinkDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WSSObjectLinkDataRowChangeEventHandler WSSObjectLinkDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSObjectLinkDataDataTable()
		{
			base.TableName = "WSSObjectLinkData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WSSObjectLinkDataDataTable(DataTable table)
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
		protected WSSObjectLinkDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWSSObjectLinkDataRow(WSSObjectLinkDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSObjectLinkDataRow AddWSSObjectLinkDataRow(Guid Object1ProjectUID, int Object1Type, Guid Object1ProjectItemUID, int Object1SPItemID, Guid Object2ProjectUID, int Object2Type, Guid Object2ProjectItemUID, int Object2SPItemID, byte RelationshipTypeID)
		{
			WSSObjectLinkDataRow wSSObjectLinkDataRow = (WSSObjectLinkDataRow)NewRow();
			object[] itemArray = new object[9] { Object1ProjectUID, Object1Type, Object1ProjectItemUID, Object1SPItemID, Object2ProjectUID, Object2Type, Object2ProjectItemUID, Object2SPItemID, RelationshipTypeID };
			wSSObjectLinkDataRow.ItemArray = itemArray;
			base.Rows.Add(wSSObjectLinkDataRow);
			return wSSObjectLinkDataRow;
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
			WSSObjectLinkDataDataTable wSSObjectLinkDataDataTable = (WSSObjectLinkDataDataTable)base.Clone();
			wSSObjectLinkDataDataTable.InitVars();
			return wSSObjectLinkDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WSSObjectLinkDataDataTable();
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
			columnObject1Type = new DataColumn("Object1Type", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnObject1Type);
			columnObject1ProjectItemUID = new DataColumn("Object1ProjectItemUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnObject1ProjectItemUID);
			columnObject1SPItemID = new DataColumn("Object1SPItemID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnObject1SPItemID);
			columnObject2ProjectUID = new DataColumn("Object2ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnObject2ProjectUID);
			columnObject2Type = new DataColumn("Object2Type", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnObject2Type);
			columnObject2ProjectItemUID = new DataColumn("Object2ProjectItemUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnObject2ProjectItemUID);
			columnObject2SPItemID = new DataColumn("Object2SPItemID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnObject2SPItemID);
			columnRelationshipTypeID = new DataColumn("RelationshipTypeID", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnRelationshipTypeID);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSObjectLinkDataRow NewWSSObjectLinkDataRow()
		{
			return (WSSObjectLinkDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WSSObjectLinkDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WSSObjectLinkDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WSSObjectLinkDataRowChanged != null)
			{
				this.WSSObjectLinkDataRowChanged(this, new WSSObjectLinkDataRowChangeEvent((WSSObjectLinkDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WSSObjectLinkDataRowChanging != null)
			{
				this.WSSObjectLinkDataRowChanging(this, new WSSObjectLinkDataRowChangeEvent((WSSObjectLinkDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WSSObjectLinkDataRowDeleted != null)
			{
				this.WSSObjectLinkDataRowDeleted(this, new WSSObjectLinkDataRowChangeEvent((WSSObjectLinkDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WSSObjectLinkDataRowDeleting != null)
			{
				this.WSSObjectLinkDataRowDeleting(this, new WSSObjectLinkDataRowChangeEvent((WSSObjectLinkDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWSSObjectLinkDataRow(WSSObjectLinkDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingWSSObjectLinkDataSet reportingWSSObjectLinkDataSet = new ReportingWSSObjectLinkDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingWSSObjectLinkDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WSSObjectLinkDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingWSSObjectLinkDataSet.GetSchemaSerializable();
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

	public class WSSObjectLinkDataRow : DataRow
	{
		private WSSObjectLinkDataDataTable tableWSSObjectLinkData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid Object1ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableWSSObjectLinkData.Object1ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Object1ProjectUID' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.Object1ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Object1Type
		{
			get
			{
				try
				{
					return (int)base[tableWSSObjectLinkData.Object1TypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Object1Type' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.Object1TypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid Object1ProjectItemUID
		{
			get
			{
				try
				{
					return (Guid)base[tableWSSObjectLinkData.Object1ProjectItemUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Object1ProjectItemUID' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.Object1ProjectItemUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Object1SPItemID
		{
			get
			{
				try
				{
					return (int)base[tableWSSObjectLinkData.Object1SPItemIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Object1SPItemID' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.Object1SPItemIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid Object2ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableWSSObjectLinkData.Object2ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Object2ProjectUID' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.Object2ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Object2Type
		{
			get
			{
				try
				{
					return (int)base[tableWSSObjectLinkData.Object2TypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Object2Type' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.Object2TypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid Object2ProjectItemUID
		{
			get
			{
				try
				{
					return (Guid)base[tableWSSObjectLinkData.Object2ProjectItemUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Object2ProjectItemUID' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.Object2ProjectItemUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Object2SPItemID
		{
			get
			{
				try
				{
					return (int)base[tableWSSObjectLinkData.Object2SPItemIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Object2SPItemID' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.Object2SPItemIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte RelationshipTypeID
		{
			get
			{
				try
				{
					return (byte)base[tableWSSObjectLinkData.RelationshipTypeIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RelationshipTypeID' in table 'WSSObjectLinkData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWSSObjectLinkData.RelationshipTypeIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WSSObjectLinkDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWSSObjectLinkData = (WSSObjectLinkDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsObject1ProjectUIDNull()
		{
			return IsNull(tableWSSObjectLinkData.Object1ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetObject1ProjectUIDNull()
		{
			base[tableWSSObjectLinkData.Object1ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsObject1TypeNull()
		{
			return IsNull(tableWSSObjectLinkData.Object1TypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetObject1TypeNull()
		{
			base[tableWSSObjectLinkData.Object1TypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsObject1ProjectItemUIDNull()
		{
			return IsNull(tableWSSObjectLinkData.Object1ProjectItemUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetObject1ProjectItemUIDNull()
		{
			base[tableWSSObjectLinkData.Object1ProjectItemUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsObject1SPItemIDNull()
		{
			return IsNull(tableWSSObjectLinkData.Object1SPItemIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetObject1SPItemIDNull()
		{
			base[tableWSSObjectLinkData.Object1SPItemIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsObject2ProjectUIDNull()
		{
			return IsNull(tableWSSObjectLinkData.Object2ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetObject2ProjectUIDNull()
		{
			base[tableWSSObjectLinkData.Object2ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsObject2TypeNull()
		{
			return IsNull(tableWSSObjectLinkData.Object2TypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetObject2TypeNull()
		{
			base[tableWSSObjectLinkData.Object2TypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsObject2ProjectItemUIDNull()
		{
			return IsNull(tableWSSObjectLinkData.Object2ProjectItemUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetObject2ProjectItemUIDNull()
		{
			base[tableWSSObjectLinkData.Object2ProjectItemUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsObject2SPItemIDNull()
		{
			return IsNull(tableWSSObjectLinkData.Object2SPItemIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetObject2SPItemIDNull()
		{
			base[tableWSSObjectLinkData.Object2SPItemIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRelationshipTypeIDNull()
		{
			return IsNull(tableWSSObjectLinkData.RelationshipTypeIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRelationshipTypeIDNull()
		{
			base[tableWSSObjectLinkData.RelationshipTypeIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WSSObjectLinkDataRowChangeEvent : EventArgs
	{
		private WSSObjectLinkDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSObjectLinkDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WSSObjectLinkDataRowChangeEvent(WSSObjectLinkDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WSSObjectLinkDataDataTable tableWSSObjectLinkData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WSSObjectLinkDataDataTable WSSObjectLinkData => tableWSSObjectLinkData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WSSObjectLinkData, "RelationshipTypeID", "Object2Type", "Object1ProjectItemUID", "Object1Type", "Object1SPItemID", "Object2ProjectItemUID", "Object1ProjectUID", "Object2ProjectUID", "Object2SPItemID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingWSSObjectLinkDataSet()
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
	protected ReportingWSSObjectLinkDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["WSSObjectLinkData"] != null)
			{
				base.Tables.Add(new WSSObjectLinkDataDataTable(dataSet.Tables["WSSObjectLinkData"]));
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
		ReportingWSSObjectLinkDataSet reportingWSSObjectLinkDataSet = (ReportingWSSObjectLinkDataSet)base.Clone();
		reportingWSSObjectLinkDataSet.InitVars();
		reportingWSSObjectLinkDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingWSSObjectLinkDataSet;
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
			if (dataSet.Tables["WSSObjectLinkData"] != null)
			{
				base.Tables.Add(new WSSObjectLinkDataDataTable(dataSet.Tables["WSSObjectLinkData"]));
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
		tableWSSObjectLinkData = (WSSObjectLinkDataDataTable)base.Tables["WSSObjectLinkData"];
		if (initTable && tableWSSObjectLinkData != null)
		{
			tableWSSObjectLinkData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingWSSObjectLinkDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingWSSObjectLinkDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWSSObjectLinkData = new WSSObjectLinkDataDataTable();
		base.Tables.Add(tableWSSObjectLinkData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWSSObjectLinkData()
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
		ReportingWSSObjectLinkDataSet reportingWSSObjectLinkDataSet = new ReportingWSSObjectLinkDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingWSSObjectLinkDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingWSSObjectLinkDataSet.GetSchemaSerializable();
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
