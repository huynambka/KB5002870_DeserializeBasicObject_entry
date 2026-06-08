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
[XmlRoot("PDPFeatureInformationDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class PDPFeatureInformationDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PDPInformationRowChangeEventHandler(object sender, PDPInformationRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void StageInformationRowChangeEventHandler(object sender, StageInformationRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void StageRequiredCustomFieldsRowChangeEventHandler(object sender, StageRequiredCustomFieldsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class PDPInformationDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPDP_UID;

		private DataColumn columnPDP_URL;

		private DataColumn columnPAGE_ORDER;

		private DataColumn columnREQUIRES_ATTENTION;

		private DataColumn columnPAGE_NAME;

		private DataColumn columnSTATUS;

		private DataColumn columnDESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_UIDColumn => columnPDP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PDP_URLColumn => columnPDP_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PAGE_ORDERColumn => columnPAGE_ORDER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn REQUIRES_ATTENTIONColumn => columnREQUIRES_ATTENTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PAGE_NAMEColumn => columnPAGE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STATUSColumn => columnSTATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DESCRIPTIONColumn => columnDESCRIPTION;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PDPInformationRow this[int index] => (PDPInformationRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PDPInformationRowChangeEventHandler PDPInformationRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PDPInformationRowChangeEventHandler PDPInformationRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PDPInformationRowChangeEventHandler PDPInformationRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PDPInformationRowChangeEventHandler PDPInformationRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PDPInformationDataTable()
		{
			base.TableName = "PDPInformation";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PDPInformationDataTable(DataTable table)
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
		protected PDPInformationDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPDPInformationRow(PDPInformationRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PDPInformationRow AddPDPInformationRow(Guid PDP_UID, string PDP_URL, int PAGE_ORDER, int REQUIRES_ATTENTION, string PAGE_NAME, string STATUS, string DESCRIPTION)
		{
			PDPInformationRow pDPInformationRow = (PDPInformationRow)NewRow();
			object[] itemArray = new object[7] { PDP_UID, PDP_URL, PAGE_ORDER, REQUIRES_ATTENTION, PAGE_NAME, STATUS, DESCRIPTION };
			pDPInformationRow.ItemArray = itemArray;
			base.Rows.Add(pDPInformationRow);
			return pDPInformationRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PDPInformationRow FindByPDP_UID(Guid PDP_UID)
		{
			return (PDPInformationRow)base.Rows.Find(new object[1] { PDP_UID });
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
			PDPInformationDataTable pDPInformationDataTable = (PDPInformationDataTable)base.Clone();
			pDPInformationDataTable.InitVars();
			return pDPInformationDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PDPInformationDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPDP_UID = base.Columns["PDP_UID"];
			columnPDP_URL = base.Columns["PDP_URL"];
			columnPAGE_ORDER = base.Columns["PAGE_ORDER"];
			columnREQUIRES_ATTENTION = base.Columns["REQUIRES_ATTENTION"];
			columnPAGE_NAME = base.Columns["PAGE_NAME"];
			columnSTATUS = base.Columns["STATUS"];
			columnDESCRIPTION = base.Columns["DESCRIPTION"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPDP_UID = new DataColumn("PDP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPDP_UID);
			columnPDP_URL = new DataColumn("PDP_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPDP_URL);
			columnPAGE_ORDER = new DataColumn("PAGE_ORDER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPAGE_ORDER);
			columnREQUIRES_ATTENTION = new DataColumn("REQUIRES_ATTENTION", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnREQUIRES_ATTENTION);
			columnPAGE_NAME = new DataColumn("PAGE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPAGE_NAME);
			columnSTATUS = new DataColumn("STATUS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTATUS);
			columnDESCRIPTION = new DataColumn("DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDESCRIPTION);
			base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnPDP_UID }, isPrimaryKey: true));
			columnPDP_UID.AllowDBNull = false;
			columnPDP_UID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PDPInformationRow NewPDPInformationRow()
		{
			return (PDPInformationRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PDPInformationRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PDPInformationRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PDPInformationRowChanged != null)
			{
				this.PDPInformationRowChanged(this, new PDPInformationRowChangeEvent((PDPInformationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PDPInformationRowChanging != null)
			{
				this.PDPInformationRowChanging(this, new PDPInformationRowChangeEvent((PDPInformationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PDPInformationRowDeleted != null)
			{
				this.PDPInformationRowDeleted(this, new PDPInformationRowChangeEvent((PDPInformationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PDPInformationRowDeleting != null)
			{
				this.PDPInformationRowDeleting(this, new PDPInformationRowChangeEvent((PDPInformationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePDPInformationRow(PDPInformationRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PDPFeatureInformationDataSet pDPFeatureInformationDataSet = new PDPFeatureInformationDataSet();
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
			xmlSchemaAttribute.FixedValue = pDPFeatureInformationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PDPInformationDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = pDPFeatureInformationDataSet.GetSchemaSerializable();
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
	public class StageInformationDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSTAGE_UID;

		private DataColumn columnSTAGE_NAME;

		private DataColumn columnSTAGE_DESCRIPTION;

		private DataColumn columnSTRATEGIC_IMPACT_BEHAVIOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_UIDColumn => columnSTAGE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_NAMEColumn => columnSTAGE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_DESCRIPTIONColumn => columnSTAGE_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STRATEGIC_IMPACT_BEHAVIORColumn => columnSTRATEGIC_IMPACT_BEHAVIOR;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageInformationRow this[int index] => (StageInformationRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StageInformationRowChangeEventHandler StageInformationRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StageInformationRowChangeEventHandler StageInformationRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StageInformationRowChangeEventHandler StageInformationRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StageInformationRowChangeEventHandler StageInformationRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageInformationDataTable()
		{
			base.TableName = "StageInformation";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StageInformationDataTable(DataTable table)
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
		protected StageInformationDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddStageInformationRow(StageInformationRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageInformationRow AddStageInformationRow(Guid STAGE_UID, string STAGE_NAME, string STAGE_DESCRIPTION, byte STRATEGIC_IMPACT_BEHAVIOR)
		{
			StageInformationRow stageInformationRow = (StageInformationRow)NewRow();
			object[] itemArray = new object[4] { STAGE_UID, STAGE_NAME, STAGE_DESCRIPTION, STRATEGIC_IMPACT_BEHAVIOR };
			stageInformationRow.ItemArray = itemArray;
			base.Rows.Add(stageInformationRow);
			return stageInformationRow;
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
			StageInformationDataTable stageInformationDataTable = (StageInformationDataTable)base.Clone();
			stageInformationDataTable.InitVars();
			return stageInformationDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new StageInformationDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSTAGE_UID = base.Columns["STAGE_UID"];
			columnSTAGE_NAME = base.Columns["STAGE_NAME"];
			columnSTAGE_DESCRIPTION = base.Columns["STAGE_DESCRIPTION"];
			columnSTRATEGIC_IMPACT_BEHAVIOR = base.Columns["STRATEGIC_IMPACT_BEHAVIOR"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSTAGE_UID = new DataColumn("STAGE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_UID);
			columnSTAGE_NAME = new DataColumn("STAGE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_NAME);
			columnSTAGE_DESCRIPTION = new DataColumn("STAGE_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_DESCRIPTION);
			columnSTRATEGIC_IMPACT_BEHAVIOR = new DataColumn("STRATEGIC_IMPACT_BEHAVIOR", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnSTRATEGIC_IMPACT_BEHAVIOR);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageInformationRow NewStageInformationRow()
		{
			return (StageInformationRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new StageInformationRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(StageInformationRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.StageInformationRowChanged != null)
			{
				this.StageInformationRowChanged(this, new StageInformationRowChangeEvent((StageInformationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.StageInformationRowChanging != null)
			{
				this.StageInformationRowChanging(this, new StageInformationRowChangeEvent((StageInformationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.StageInformationRowDeleted != null)
			{
				this.StageInformationRowDeleted(this, new StageInformationRowChangeEvent((StageInformationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.StageInformationRowDeleting != null)
			{
				this.StageInformationRowDeleting(this, new StageInformationRowChangeEvent((StageInformationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveStageInformationRow(StageInformationRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PDPFeatureInformationDataSet pDPFeatureInformationDataSet = new PDPFeatureInformationDataSet();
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
			xmlSchemaAttribute.FixedValue = pDPFeatureInformationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "StageInformationDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = pDPFeatureInformationDataSet.GetSchemaSerializable();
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
	public class StageRequiredCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnSTAGE_UID;

		private DataColumn columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STAGE_UIDColumn => columnSTAGE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageRequiredCustomFieldsRow this[int index] => (StageRequiredCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StageRequiredCustomFieldsRowChangeEventHandler StageRequiredCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StageRequiredCustomFieldsRowChangeEventHandler StageRequiredCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StageRequiredCustomFieldsRowChangeEventHandler StageRequiredCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StageRequiredCustomFieldsRowChangeEventHandler StageRequiredCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageRequiredCustomFieldsDataTable()
		{
			base.TableName = "StageRequiredCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StageRequiredCustomFieldsDataTable(DataTable table)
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
		protected StageRequiredCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddStageRequiredCustomFieldsRow(StageRequiredCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageRequiredCustomFieldsRow AddStageRequiredCustomFieldsRow(Guid STAGE_UID, Guid MD_PROP_UID)
		{
			StageRequiredCustomFieldsRow stageRequiredCustomFieldsRow = (StageRequiredCustomFieldsRow)NewRow();
			object[] itemArray = new object[2] { STAGE_UID, MD_PROP_UID };
			stageRequiredCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(stageRequiredCustomFieldsRow);
			return stageRequiredCustomFieldsRow;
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
			StageRequiredCustomFieldsDataTable stageRequiredCustomFieldsDataTable = (StageRequiredCustomFieldsDataTable)base.Clone();
			stageRequiredCustomFieldsDataTable.InitVars();
			return stageRequiredCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new StageRequiredCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnSTAGE_UID = base.Columns["STAGE_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSTAGE_UID = new DataColumn("STAGE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnSTAGE_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageRequiredCustomFieldsRow NewStageRequiredCustomFieldsRow()
		{
			return (StageRequiredCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new StageRequiredCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(StageRequiredCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.StageRequiredCustomFieldsRowChanged != null)
			{
				this.StageRequiredCustomFieldsRowChanged(this, new StageRequiredCustomFieldsRowChangeEvent((StageRequiredCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.StageRequiredCustomFieldsRowChanging != null)
			{
				this.StageRequiredCustomFieldsRowChanging(this, new StageRequiredCustomFieldsRowChangeEvent((StageRequiredCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.StageRequiredCustomFieldsRowDeleted != null)
			{
				this.StageRequiredCustomFieldsRowDeleted(this, new StageRequiredCustomFieldsRowChangeEvent((StageRequiredCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.StageRequiredCustomFieldsRowDeleting != null)
			{
				this.StageRequiredCustomFieldsRowDeleting(this, new StageRequiredCustomFieldsRowChangeEvent((StageRequiredCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveStageRequiredCustomFieldsRow(StageRequiredCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			PDPFeatureInformationDataSet pDPFeatureInformationDataSet = new PDPFeatureInformationDataSet();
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
			xmlSchemaAttribute.FixedValue = pDPFeatureInformationDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "StageRequiredCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = pDPFeatureInformationDataSet.GetSchemaSerializable();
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

	public class PDPInformationRow : DataRow
	{
		private PDPInformationDataTable tablePDPInformation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PDP_UID
		{
			get
			{
				return (Guid)base[tablePDPInformation.PDP_UIDColumn];
			}
			set
			{
				base[tablePDPInformation.PDP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PDP_URL
		{
			get
			{
				try
				{
					return (string)base[tablePDPInformation.PDP_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PDP_URL' in table 'PDPInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePDPInformation.PDP_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PAGE_ORDER
		{
			get
			{
				try
				{
					return (int)base[tablePDPInformation.PAGE_ORDERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PAGE_ORDER' in table 'PDPInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePDPInformation.PAGE_ORDERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int REQUIRES_ATTENTION
		{
			get
			{
				try
				{
					return (int)base[tablePDPInformation.REQUIRES_ATTENTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'REQUIRES_ATTENTION' in table 'PDPInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePDPInformation.REQUIRES_ATTENTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PAGE_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePDPInformation.PAGE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PAGE_NAME' in table 'PDPInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePDPInformation.PAGE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STATUS
		{
			get
			{
				try
				{
					return (string)base[tablePDPInformation.STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STATUS' in table 'PDPInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePDPInformation.STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tablePDPInformation.DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DESCRIPTION' in table 'PDPInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePDPInformation.DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PDPInformationRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePDPInformation = (PDPInformationDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPDP_URLNull()
		{
			return IsNull(tablePDPInformation.PDP_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPDP_URLNull()
		{
			base[tablePDPInformation.PDP_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPAGE_ORDERNull()
		{
			return IsNull(tablePDPInformation.PAGE_ORDERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPAGE_ORDERNull()
		{
			base[tablePDPInformation.PAGE_ORDERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsREQUIRES_ATTENTIONNull()
		{
			return IsNull(tablePDPInformation.REQUIRES_ATTENTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetREQUIRES_ATTENTIONNull()
		{
			base[tablePDPInformation.REQUIRES_ATTENTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPAGE_NAMENull()
		{
			return IsNull(tablePDPInformation.PAGE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPAGE_NAMENull()
		{
			base[tablePDPInformation.PAGE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTATUSNull()
		{
			return IsNull(tablePDPInformation.STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTATUSNull()
		{
			base[tablePDPInformation.STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDESCRIPTIONNull()
		{
			return IsNull(tablePDPInformation.DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDESCRIPTIONNull()
		{
			base[tablePDPInformation.DESCRIPTIONColumn] = Convert.DBNull;
		}
	}

	public class StageInformationRow : DataRow
	{
		private StageInformationDataTable tableStageInformation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STAGE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableStageInformation.STAGE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_UID' in table 'StageInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStageInformation.STAGE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_NAME
		{
			get
			{
				try
				{
					return (string)base[tableStageInformation.STAGE_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_NAME' in table 'StageInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStageInformation.STAGE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STAGE_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableStageInformation.STAGE_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_DESCRIPTION' in table 'StageInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStageInformation.STAGE_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte STRATEGIC_IMPACT_BEHAVIOR
		{
			get
			{
				try
				{
					return (byte)base[tableStageInformation.STRATEGIC_IMPACT_BEHAVIORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STRATEGIC_IMPACT_BEHAVIOR' in table 'StageInformation' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStageInformation.STRATEGIC_IMPACT_BEHAVIORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StageInformationRow(DataRowBuilder rb)
			: base(rb)
		{
			tableStageInformation = (StageInformationDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_UIDNull()
		{
			return IsNull(tableStageInformation.STAGE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_UIDNull()
		{
			base[tableStageInformation.STAGE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_NAMENull()
		{
			return IsNull(tableStageInformation.STAGE_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_NAMENull()
		{
			base[tableStageInformation.STAGE_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_DESCRIPTIONNull()
		{
			return IsNull(tableStageInformation.STAGE_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_DESCRIPTIONNull()
		{
			base[tableStageInformation.STAGE_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTRATEGIC_IMPACT_BEHAVIORNull()
		{
			return IsNull(tableStageInformation.STRATEGIC_IMPACT_BEHAVIORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTRATEGIC_IMPACT_BEHAVIORNull()
		{
			base[tableStageInformation.STRATEGIC_IMPACT_BEHAVIORColumn] = Convert.DBNull;
		}
	}

	public class StageRequiredCustomFieldsRow : DataRow
	{
		private StageRequiredCustomFieldsDataTable tableStageRequiredCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid STAGE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableStageRequiredCustomFields.STAGE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'STAGE_UID' in table 'StageRequiredCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStageRequiredCustomFields.STAGE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableStageRequiredCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'StageRequiredCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStageRequiredCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StageRequiredCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableStageRequiredCustomFields = (StageRequiredCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTAGE_UIDNull()
		{
			return IsNull(tableStageRequiredCustomFields.STAGE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTAGE_UIDNull()
		{
			base[tableStageRequiredCustomFields.STAGE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableStageRequiredCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableStageRequiredCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PDPInformationRowChangeEvent : EventArgs
	{
		private PDPInformationRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PDPInformationRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PDPInformationRowChangeEvent(PDPInformationRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class StageInformationRowChangeEvent : EventArgs
	{
		private StageInformationRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageInformationRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageInformationRowChangeEvent(StageInformationRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class StageRequiredCustomFieldsRowChangeEvent : EventArgs
	{
		private StageRequiredCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageRequiredCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StageRequiredCustomFieldsRowChangeEvent(StageRequiredCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private PDPInformationDataTable tablePDPInformation;

	private StageInformationDataTable tableStageInformation;

	private StageRequiredCustomFieldsDataTable tableStageRequiredCustomFields;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PDPInformationDataTable PDPInformation => tablePDPInformation;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StageInformationDataTable StageInformation => tableStageInformation;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StageRequiredCustomFieldsDataTable StageRequiredCustomFields => tableStageRequiredCustomFields;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(StageRequiredCustomFields, "MD_PROP_UID", "STAGE_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(StageInformation, "STRATEGIC_IMPACT_BEHAVIOR", "STAGE_UID", "STAGE_DESCRIPTION", "STAGE_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(PDPInformation, "PAGE_ORDER", "DESCRIPTION", "STATUS", "REQUIRES_ATTENTION", "PDP_URL", "PAGE_NAME", "PDP_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PDPFeatureInformationDataSet()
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
	protected PDPFeatureInformationDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["PDPInformation"] != null)
			{
				base.Tables.Add(new PDPInformationDataTable(dataSet.Tables["PDPInformation"]));
			}
			if (dataSet.Tables["StageInformation"] != null)
			{
				base.Tables.Add(new StageInformationDataTable(dataSet.Tables["StageInformation"]));
			}
			if (dataSet.Tables["StageRequiredCustomFields"] != null)
			{
				base.Tables.Add(new StageRequiredCustomFieldsDataTable(dataSet.Tables["StageRequiredCustomFields"]));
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
		PDPFeatureInformationDataSet pDPFeatureInformationDataSet = (PDPFeatureInformationDataSet)base.Clone();
		pDPFeatureInformationDataSet.InitVars();
		pDPFeatureInformationDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return pDPFeatureInformationDataSet;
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
			if (dataSet.Tables["PDPInformation"] != null)
			{
				base.Tables.Add(new PDPInformationDataTable(dataSet.Tables["PDPInformation"]));
			}
			if (dataSet.Tables["StageInformation"] != null)
			{
				base.Tables.Add(new StageInformationDataTable(dataSet.Tables["StageInformation"]));
			}
			if (dataSet.Tables["StageRequiredCustomFields"] != null)
			{
				base.Tables.Add(new StageRequiredCustomFieldsDataTable(dataSet.Tables["StageRequiredCustomFields"]));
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
		tablePDPInformation = (PDPInformationDataTable)base.Tables["PDPInformation"];
		if (initTable && tablePDPInformation != null)
		{
			tablePDPInformation.InitVars();
		}
		tableStageInformation = (StageInformationDataTable)base.Tables["StageInformation"];
		if (initTable && tableStageInformation != null)
		{
			tableStageInformation.InitVars();
		}
		tableStageRequiredCustomFields = (StageRequiredCustomFieldsDataTable)base.Tables["StageRequiredCustomFields"];
		if (initTable && tableStageRequiredCustomFields != null)
		{
			tableStageRequiredCustomFields.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "PDPFeatureInformationDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PDPFeatureInformationDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablePDPInformation = new PDPInformationDataTable();
		base.Tables.Add(tablePDPInformation);
		tableStageInformation = new StageInformationDataTable();
		base.Tables.Add(tableStageInformation);
		tableStageRequiredCustomFields = new StageRequiredCustomFieldsDataTable();
		base.Tables.Add(tableStageRequiredCustomFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePDPInformation()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeStageInformation()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeStageRequiredCustomFields()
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
		PDPFeatureInformationDataSet pDPFeatureInformationDataSet = new PDPFeatureInformationDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = pDPFeatureInformationDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = pDPFeatureInformationDataSet.GetSchemaSerializable();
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
