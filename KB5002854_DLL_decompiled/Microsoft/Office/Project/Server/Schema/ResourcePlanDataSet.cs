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
[XmlRoot("ResourcePlanDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ResourcePlanDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void UtilizationRowChangeEventHandler(object sender, UtilizationRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PlanResourcesRowChangeEventHandler(object sender, PlanResourcesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PlanAssignmentCustomFieldsRowChangeEventHandler(object sender, PlanAssignmentCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DatesRowChangeEventHandler(object sender, DatesRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class UtilizationDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnRESPLAN_UTILIZATION_TYPE;

		private DataColumn columnRESPLAN_UTILIZATION_DATE;

		private DataColumn columnRESPLAN_START_DATE;

		private DataColumn columnRESPLAN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESPLAN_UTILIZATION_TYPEColumn => columnRESPLAN_UTILIZATION_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESPLAN_UTILIZATION_DATEColumn => columnRESPLAN_UTILIZATION_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESPLAN_START_DATEColumn => columnRESPLAN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RESPLAN_FINISH_DATEColumn => columnRESPLAN_FINISH_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UtilizationRow this[int index] => (UtilizationRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UtilizationRowChangeEventHandler UtilizationRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UtilizationRowChangeEventHandler UtilizationRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UtilizationRowChangeEventHandler UtilizationRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event UtilizationRowChangeEventHandler UtilizationRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UtilizationDataTable()
		{
			base.TableName = "Utilization";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal UtilizationDataTable(DataTable table)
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
		protected UtilizationDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddUtilizationRow(UtilizationRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UtilizationRow AddUtilizationRow(Guid PROJ_UID, int RESPLAN_UTILIZATION_TYPE, DateTime RESPLAN_UTILIZATION_DATE, DateTime RESPLAN_START_DATE, DateTime RESPLAN_FINISH_DATE)
		{
			UtilizationRow utilizationRow = (UtilizationRow)NewRow();
			object[] itemArray = new object[5] { PROJ_UID, RESPLAN_UTILIZATION_TYPE, RESPLAN_UTILIZATION_DATE, RESPLAN_START_DATE, RESPLAN_FINISH_DATE };
			utilizationRow.ItemArray = itemArray;
			base.Rows.Add(utilizationRow);
			return utilizationRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UtilizationRow FindByPROJ_UID(Guid PROJ_UID)
		{
			return (UtilizationRow)base.Rows.Find(new object[1] { PROJ_UID });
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
			UtilizationDataTable utilizationDataTable = (UtilizationDataTable)base.Clone();
			utilizationDataTable.InitVars();
			return utilizationDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new UtilizationDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnRESPLAN_UTILIZATION_TYPE = base.Columns["RESPLAN_UTILIZATION_TYPE"];
			columnRESPLAN_UTILIZATION_DATE = base.Columns["RESPLAN_UTILIZATION_DATE"];
			columnRESPLAN_START_DATE = base.Columns["RESPLAN_START_DATE"];
			columnRESPLAN_FINISH_DATE = base.Columns["RESPLAN_FINISH_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnRESPLAN_UTILIZATION_TYPE = new DataColumn("RESPLAN_UTILIZATION_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRESPLAN_UTILIZATION_TYPE);
			columnRESPLAN_UTILIZATION_DATE = new DataColumn("RESPLAN_UTILIZATION_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRESPLAN_UTILIZATION_DATE);
			columnRESPLAN_START_DATE = new DataColumn("RESPLAN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRESPLAN_START_DATE);
			columnRESPLAN_FINISH_DATE = new DataColumn("RESPLAN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRESPLAN_FINISH_DATE);
			base.Constraints.Add(new UniqueConstraint("UtilizationKey", new DataColumn[1] { columnPROJ_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnPROJ_UID.Unique = true;
			columnRESPLAN_UTILIZATION_TYPE.AllowDBNull = false;
			columnRESPLAN_UTILIZATION_TYPE.DefaultValue = 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UtilizationRow NewUtilizationRow()
		{
			return (UtilizationRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new UtilizationRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(UtilizationRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.UtilizationRowChanged != null)
			{
				this.UtilizationRowChanged(this, new UtilizationRowChangeEvent((UtilizationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.UtilizationRowChanging != null)
			{
				this.UtilizationRowChanging(this, new UtilizationRowChangeEvent((UtilizationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.UtilizationRowDeleted != null)
			{
				this.UtilizationRowDeleted(this, new UtilizationRowChangeEvent((UtilizationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.UtilizationRowDeleting != null)
			{
				this.UtilizationRowDeleting(this, new UtilizationRowChangeEvent((UtilizationRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveUtilizationRow(UtilizationRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourcePlanDataSet resourcePlanDataSet = new ResourcePlanDataSet();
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
			xmlSchemaAttribute.FixedValue = resourcePlanDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "UtilizationDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourcePlanDataSet.GetSchemaSerializable();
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
	public class PlanResourcesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRES_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnRES_NAME;

		private DataColumn columnRES_TYPE;

		private DataColumn columnRES_CAN_LEVEL;

		private DataColumn columnRES_TIMESHEET_MGR_UID;

		private DataColumn columnRES_DEF_ASSN_OWNER;

		private DataColumn columnRES_INITIALS;

		private DataColumn columnRES_PHONETICS;

		private DataColumn columnRES_MATERIAL_LABEL;

		private DataColumn columnRES_GROUP;

		private DataColumn columnRES_CODE;

		private DataColumn columnRES_COST_CENTER;

		private DataColumn columnRES_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnRES_HYPERLINK_ADDRESS;

		private DataColumn columnRES_HYPERLINK_SUB_ADDRESS;

		private DataColumn columnWRES_EMAIL;

		private DataColumn columnWRES_EMAIL_LANGUAGE;

		private DataColumn columnRES_ID;

		private DataColumn columnASSN_BOOKING_TYPE;

		private DataColumn columnRES_HIRE_DATE;

		private DataColumn columnRES_TERMINATION_DATE;

		private DataColumn columnRES_IS_TEAM;

		private DataColumn columnASSN_START_DATE;

		private DataColumn columnASSN_FINISH_DATE;

		private DataColumn columnASSN_WORK;

		private DataColumn columnRES_REQUIRES_ENGAGEMENTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TYPEColumn => columnRES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CAN_LEVELColumn => columnRES_CAN_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TIMESHEET_MGR_UIDColumn => columnRES_TIMESHEET_MGR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_DEF_ASSN_OWNERColumn => columnRES_DEF_ASSN_OWNER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_INITIALSColumn => columnRES_INITIALS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_PHONETICSColumn => columnRES_PHONETICS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_MATERIAL_LABELColumn => columnRES_MATERIAL_LABEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_GROUPColumn => columnRES_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CODEColumn => columnRES_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_CENTERColumn => columnRES_COST_CENTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HYPERLINK_FRIENDLY_NAMEColumn => columnRES_HYPERLINK_FRIENDLY_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HYPERLINK_ADDRESSColumn => columnRES_HYPERLINK_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HYPERLINK_SUB_ADDRESSColumn => columnRES_HYPERLINK_SUB_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAILColumn => columnWRES_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAIL_LANGUAGEColumn => columnWRES_EMAIL_LANGUAGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IDColumn => columnRES_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_BOOKING_TYPEColumn => columnASSN_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HIRE_DATEColumn => columnRES_HIRE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TERMINATION_DATEColumn => columnRES_TERMINATION_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IS_TEAMColumn => columnRES_IS_TEAM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_START_DATEColumn => columnASSN_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_FINISH_DATEColumn => columnASSN_FINISH_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_WORKColumn => columnASSN_WORK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REQUIRES_ENGAGEMENTSColumn => columnRES_REQUIRES_ENGAGEMENTS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanResourcesRow this[int index] => (PlanResourcesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PlanResourcesRowChangeEventHandler PlanResourcesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PlanResourcesRowChangeEventHandler PlanResourcesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PlanResourcesRowChangeEventHandler PlanResourcesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PlanResourcesRowChangeEventHandler PlanResourcesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanResourcesDataTable()
		{
			base.TableName = "PlanResources";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PlanResourcesDataTable(DataTable table)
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
		protected PlanResourcesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPlanResourcesRow(PlanResourcesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanResourcesRow AddPlanResourcesRow(Guid RES_UID, Guid PROJ_UID, Guid ASSN_UID, string RES_NAME, int RES_TYPE, bool RES_CAN_LEVEL, Guid RES_TIMESHEET_MGR_UID, Guid RES_DEF_ASSN_OWNER, string RES_INITIALS, string RES_PHONETICS, string RES_MATERIAL_LABEL, string RES_GROUP, string RES_CODE, string RES_COST_CENTER, string RES_HYPERLINK_FRIENDLY_NAME, string RES_HYPERLINK_ADDRESS, string RES_HYPERLINK_SUB_ADDRESS, string WRES_EMAIL, int WRES_EMAIL_LANGUAGE, int RES_ID, byte ASSN_BOOKING_TYPE, DateTime RES_HIRE_DATE, DateTime RES_TERMINATION_DATE, bool RES_IS_TEAM, DateTime ASSN_START_DATE, DateTime ASSN_FINISH_DATE, decimal ASSN_WORK, bool RES_REQUIRES_ENGAGEMENTS)
		{
			PlanResourcesRow planResourcesRow = (PlanResourcesRow)NewRow();
			object[] itemArray = new object[28]
			{
				RES_UID, PROJ_UID, ASSN_UID, RES_NAME, RES_TYPE, RES_CAN_LEVEL, RES_TIMESHEET_MGR_UID, RES_DEF_ASSN_OWNER, RES_INITIALS, RES_PHONETICS,
				RES_MATERIAL_LABEL, RES_GROUP, RES_CODE, RES_COST_CENTER, RES_HYPERLINK_FRIENDLY_NAME, RES_HYPERLINK_ADDRESS, RES_HYPERLINK_SUB_ADDRESS, WRES_EMAIL, WRES_EMAIL_LANGUAGE, RES_ID,
				ASSN_BOOKING_TYPE, RES_HIRE_DATE, RES_TERMINATION_DATE, RES_IS_TEAM, ASSN_START_DATE, ASSN_FINISH_DATE, ASSN_WORK, RES_REQUIRES_ENGAGEMENTS
			};
			planResourcesRow.ItemArray = itemArray;
			base.Rows.Add(planResourcesRow);
			return planResourcesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanResourcesRow FindByRES_UIDPROJ_UID(Guid RES_UID, Guid PROJ_UID)
		{
			return (PlanResourcesRow)base.Rows.Find(new object[2] { RES_UID, PROJ_UID });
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
			PlanResourcesDataTable planResourcesDataTable = (PlanResourcesDataTable)base.Clone();
			planResourcesDataTable.InitVars();
			return planResourcesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PlanResourcesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRES_UID = base.Columns["RES_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnRES_TYPE = base.Columns["RES_TYPE"];
			columnRES_CAN_LEVEL = base.Columns["RES_CAN_LEVEL"];
			columnRES_TIMESHEET_MGR_UID = base.Columns["RES_TIMESHEET_MGR_UID"];
			columnRES_DEF_ASSN_OWNER = base.Columns["RES_DEF_ASSN_OWNER"];
			columnRES_INITIALS = base.Columns["RES_INITIALS"];
			columnRES_PHONETICS = base.Columns["RES_PHONETICS"];
			columnRES_MATERIAL_LABEL = base.Columns["RES_MATERIAL_LABEL"];
			columnRES_GROUP = base.Columns["RES_GROUP"];
			columnRES_CODE = base.Columns["RES_CODE"];
			columnRES_COST_CENTER = base.Columns["RES_COST_CENTER"];
			columnRES_HYPERLINK_FRIENDLY_NAME = base.Columns["RES_HYPERLINK_FRIENDLY_NAME"];
			columnRES_HYPERLINK_ADDRESS = base.Columns["RES_HYPERLINK_ADDRESS"];
			columnRES_HYPERLINK_SUB_ADDRESS = base.Columns["RES_HYPERLINK_SUB_ADDRESS"];
			columnWRES_EMAIL = base.Columns["WRES_EMAIL"];
			columnWRES_EMAIL_LANGUAGE = base.Columns["WRES_EMAIL_LANGUAGE"];
			columnRES_ID = base.Columns["RES_ID"];
			columnASSN_BOOKING_TYPE = base.Columns["ASSN_BOOKING_TYPE"];
			columnRES_HIRE_DATE = base.Columns["RES_HIRE_DATE"];
			columnRES_TERMINATION_DATE = base.Columns["RES_TERMINATION_DATE"];
			columnRES_IS_TEAM = base.Columns["RES_IS_TEAM"];
			columnASSN_START_DATE = base.Columns["ASSN_START_DATE"];
			columnASSN_FINISH_DATE = base.Columns["ASSN_FINISH_DATE"];
			columnASSN_WORK = base.Columns["ASSN_WORK"];
			columnRES_REQUIRES_ENGAGEMENTS = base.Columns["RES_REQUIRES_ENGAGEMENTS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnRES_TYPE = new DataColumn("RES_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_TYPE);
			columnRES_CAN_LEVEL = new DataColumn("RES_CAN_LEVEL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_CAN_LEVEL);
			columnRES_TIMESHEET_MGR_UID = new DataColumn("RES_TIMESHEET_MGR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_TIMESHEET_MGR_UID);
			columnRES_DEF_ASSN_OWNER = new DataColumn("RES_DEF_ASSN_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_DEF_ASSN_OWNER);
			columnRES_INITIALS = new DataColumn("RES_INITIALS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_INITIALS);
			columnRES_PHONETICS = new DataColumn("RES_PHONETICS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_PHONETICS);
			columnRES_MATERIAL_LABEL = new DataColumn("RES_MATERIAL_LABEL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_MATERIAL_LABEL);
			columnRES_GROUP = new DataColumn("RES_GROUP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_GROUP);
			columnRES_CODE = new DataColumn("RES_CODE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_CODE);
			columnRES_COST_CENTER = new DataColumn("RES_COST_CENTER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_CENTER);
			columnRES_HYPERLINK_FRIENDLY_NAME = new DataColumn("RES_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_FRIENDLY_NAME);
			columnRES_HYPERLINK_ADDRESS = new DataColumn("RES_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_ADDRESS);
			columnRES_HYPERLINK_SUB_ADDRESS = new DataColumn("RES_HYPERLINK_SUB_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_SUB_ADDRESS);
			columnWRES_EMAIL = new DataColumn("WRES_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL);
			columnWRES_EMAIL_LANGUAGE = new DataColumn("WRES_EMAIL_LANGUAGE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL_LANGUAGE);
			columnRES_ID = new DataColumn("RES_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_ID);
			columnASSN_BOOKING_TYPE = new DataColumn("ASSN_BOOKING_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnASSN_BOOKING_TYPE);
			columnRES_HIRE_DATE = new DataColumn("RES_HIRE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_HIRE_DATE);
			columnRES_TERMINATION_DATE = new DataColumn("RES_TERMINATION_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_TERMINATION_DATE);
			columnRES_IS_TEAM = new DataColumn("RES_IS_TEAM", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_IS_TEAM);
			columnASSN_START_DATE = new DataColumn("ASSN_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_START_DATE);
			columnASSN_FINISH_DATE = new DataColumn("ASSN_FINISH_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnASSN_FINISH_DATE);
			columnASSN_WORK = new DataColumn("ASSN_WORK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnASSN_WORK);
			columnRES_REQUIRES_ENGAGEMENTS = new DataColumn("RES_REQUIRES_ENGAGEMENTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_REQUIRES_ENGAGEMENTS);
			base.Constraints.Add(new UniqueConstraint("PlanResourcesKey", new DataColumn[2] { columnRES_UID, columnPROJ_UID }, isPrimaryKey: true));
			columnRES_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnRES_NAME.ReadOnly = true;
			columnRES_TYPE.AllowDBNull = false;
			columnRES_TYPE.ReadOnly = true;
			columnRES_TYPE.DefaultValue = 1;
			columnRES_CAN_LEVEL.ReadOnly = true;
			columnRES_CAN_LEVEL.DefaultValue = true;
			columnRES_TIMESHEET_MGR_UID.ReadOnly = true;
			columnRES_DEF_ASSN_OWNER.ReadOnly = true;
			columnRES_INITIALS.ReadOnly = true;
			columnRES_PHONETICS.ReadOnly = true;
			columnRES_MATERIAL_LABEL.ReadOnly = true;
			columnRES_GROUP.ReadOnly = true;
			columnRES_CODE.ReadOnly = true;
			columnRES_COST_CENTER.ReadOnly = true;
			columnRES_HYPERLINK_FRIENDLY_NAME.ReadOnly = true;
			columnRES_HYPERLINK_ADDRESS.ReadOnly = true;
			columnRES_HYPERLINK_SUB_ADDRESS.ReadOnly = true;
			columnWRES_EMAIL.ReadOnly = true;
			columnWRES_EMAIL_LANGUAGE.ReadOnly = true;
			columnRES_ID.AllowDBNull = false;
			columnRES_ID.ReadOnly = true;
			columnRES_ID.DefaultValue = -1;
			columnASSN_BOOKING_TYPE.AllowDBNull = false;
			columnRES_HIRE_DATE.ReadOnly = true;
			columnRES_TERMINATION_DATE.ReadOnly = true;
			columnRES_IS_TEAM.ReadOnly = true;
			columnRES_IS_TEAM.DefaultValue = false;
			columnASSN_START_DATE.ReadOnly = true;
			columnASSN_FINISH_DATE.ReadOnly = true;
			columnASSN_WORK.ReadOnly = true;
			columnRES_REQUIRES_ENGAGEMENTS.ReadOnly = true;
			columnRES_REQUIRES_ENGAGEMENTS.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanResourcesRow NewPlanResourcesRow()
		{
			return (PlanResourcesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PlanResourcesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PlanResourcesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PlanResourcesRowChanged != null)
			{
				this.PlanResourcesRowChanged(this, new PlanResourcesRowChangeEvent((PlanResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PlanResourcesRowChanging != null)
			{
				this.PlanResourcesRowChanging(this, new PlanResourcesRowChangeEvent((PlanResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PlanResourcesRowDeleted != null)
			{
				this.PlanResourcesRowDeleted(this, new PlanResourcesRowChangeEvent((PlanResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PlanResourcesRowDeleting != null)
			{
				this.PlanResourcesRowDeleting(this, new PlanResourcesRowChangeEvent((PlanResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePlanResourcesRow(PlanResourcesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourcePlanDataSet resourcePlanDataSet = new ResourcePlanDataSet();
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
			xmlSchemaAttribute.FixedValue = resourcePlanDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PlanResourcesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourcePlanDataSet.GetSchemaSerializable();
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
	public class PlanAssignmentCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnPROJ_UID;

		private DataColumn columnASSN_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnIS_ROLLED_DOWN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ASSN_UIDColumn => columnASSN_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DATE_VALUEColumn => columnDATE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CODE_VALUEColumn => columnCODE_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_VALUEColumn => columnDUR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NUM_VALUEColumn => columnNUM_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DUR_FMTColumn => columnDUR_FMT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IS_ROLLED_DOWNColumn => columnIS_ROLLED_DOWN;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanAssignmentCustomFieldsRow this[int index] => (PlanAssignmentCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PlanAssignmentCustomFieldsRowChangeEventHandler PlanAssignmentCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PlanAssignmentCustomFieldsRowChangeEventHandler PlanAssignmentCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PlanAssignmentCustomFieldsRowChangeEventHandler PlanAssignmentCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event PlanAssignmentCustomFieldsRowChangeEventHandler PlanAssignmentCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanAssignmentCustomFieldsDataTable()
		{
			base.TableName = "PlanAssignmentCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PlanAssignmentCustomFieldsDataTable(DataTable table)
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
		protected PlanAssignmentCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddPlanAssignmentCustomFieldsRow(PlanAssignmentCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanAssignmentCustomFieldsRow AddPlanAssignmentCustomFieldsRow(Guid CUSTOM_FIELD_UID, Guid PROJ_UID, Guid ASSN_UID, Guid MD_PROP_UID, int MD_PROP_ID, byte FIELD_TYPE_ENUM, bool FLAG_VALUE, string TEXT_VALUE, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, bool IS_ROLLED_DOWN)
		{
			PlanAssignmentCustomFieldsRow planAssignmentCustomFieldsRow = (PlanAssignmentCustomFieldsRow)NewRow();
			object[] itemArray = new object[14]
			{
				CUSTOM_FIELD_UID, PROJ_UID, ASSN_UID, MD_PROP_UID, MD_PROP_ID, FIELD_TYPE_ENUM, FLAG_VALUE, TEXT_VALUE, DATE_VALUE, CODE_VALUE,
				DUR_VALUE, NUM_VALUE, DUR_FMT, IS_ROLLED_DOWN
			};
			planAssignmentCustomFieldsRow.ItemArray = itemArray;
			base.Rows.Add(planAssignmentCustomFieldsRow);
			return planAssignmentCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanAssignmentCustomFieldsRow FindByCUSTOM_FIELD_UIDASSN_UID(Guid CUSTOM_FIELD_UID, Guid ASSN_UID)
		{
			return (PlanAssignmentCustomFieldsRow)base.Rows.Find(new object[2] { CUSTOM_FIELD_UID, ASSN_UID });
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
			PlanAssignmentCustomFieldsDataTable planAssignmentCustomFieldsDataTable = (PlanAssignmentCustomFieldsDataTable)base.Clone();
			planAssignmentCustomFieldsDataTable.InitVars();
			return planAssignmentCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new PlanAssignmentCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnASSN_UID = base.Columns["ASSN_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnIS_ROLLED_DOWN = base.Columns["IS_ROLLED_DOWN"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnASSN_UID = new DataColumn("ASSN_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnASSN_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnDATE_VALUE = new DataColumn("DATE_VALUE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnDATE_VALUE);
			columnCODE_VALUE = new DataColumn("CODE_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCODE_VALUE);
			columnDUR_VALUE = new DataColumn("DUR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnDUR_VALUE);
			columnNUM_VALUE = new DataColumn("NUM_VALUE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNUM_VALUE);
			columnDUR_FMT = new DataColumn("DUR_FMT", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnDUR_FMT);
			columnIS_ROLLED_DOWN = new DataColumn("IS_ROLLED_DOWN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIS_ROLLED_DOWN);
			base.Constraints.Add(new UniqueConstraint("PlanAssignmentCustomFields", new DataColumn[2] { columnCUSTOM_FIELD_UID, columnASSN_UID }, isPrimaryKey: true));
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnPROJ_UID.AllowDBNull = false;
			columnASSN_UID.AllowDBNull = false;
			columnIS_ROLLED_DOWN.ReadOnly = true;
			columnIS_ROLLED_DOWN.DefaultValue = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanAssignmentCustomFieldsRow NewPlanAssignmentCustomFieldsRow()
		{
			return (PlanAssignmentCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PlanAssignmentCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PlanAssignmentCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.PlanAssignmentCustomFieldsRowChanged != null)
			{
				this.PlanAssignmentCustomFieldsRowChanged(this, new PlanAssignmentCustomFieldsRowChangeEvent((PlanAssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.PlanAssignmentCustomFieldsRowChanging != null)
			{
				this.PlanAssignmentCustomFieldsRowChanging(this, new PlanAssignmentCustomFieldsRowChangeEvent((PlanAssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.PlanAssignmentCustomFieldsRowDeleted != null)
			{
				this.PlanAssignmentCustomFieldsRowDeleted(this, new PlanAssignmentCustomFieldsRowChangeEvent((PlanAssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.PlanAssignmentCustomFieldsRowDeleting != null)
			{
				this.PlanAssignmentCustomFieldsRowDeleting(this, new PlanAssignmentCustomFieldsRowChangeEvent((PlanAssignmentCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovePlanAssignmentCustomFieldsRow(PlanAssignmentCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourcePlanDataSet resourcePlanDataSet = new ResourcePlanDataSet();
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
			xmlSchemaAttribute.FixedValue = resourcePlanDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PlanAssignmentCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourcePlanDataSet.GetSchemaSerializable();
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
	public class DatesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnStartDate;

		private DataColumn columnEndDate;

		private DataColumn columnIntervalName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn StartDateColumn => columnStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EndDateColumn => columnEndDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IntervalNameColumn => columnIntervalName;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DatesRow this[int index] => (DatesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DatesRowChangeEventHandler DatesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DatesRowChangeEventHandler DatesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DatesRowChangeEventHandler DatesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DatesRowChangeEventHandler DatesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DatesDataTable()
		{
			base.TableName = "Dates";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DatesDataTable(DataTable table)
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
		protected DatesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDatesRow(DatesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DatesRow AddDatesRow(DateTime StartDate, DateTime EndDate, string IntervalName)
		{
			DatesRow datesRow = (DatesRow)NewRow();
			object[] itemArray = new object[3] { StartDate, EndDate, IntervalName };
			datesRow.ItemArray = itemArray;
			base.Rows.Add(datesRow);
			return datesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DatesRow FindByIntervalName(string IntervalName)
		{
			return (DatesRow)base.Rows.Find(new object[1] { IntervalName });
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
			DatesDataTable datesDataTable = (DatesDataTable)base.Clone();
			datesDataTable.InitVars();
			return datesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DatesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnStartDate = base.Columns["StartDate"];
			columnEndDate = base.Columns["EndDate"];
			columnIntervalName = base.Columns["IntervalName"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnStartDate = new DataColumn("StartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnStartDate);
			columnEndDate = new DataColumn("EndDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnEndDate);
			columnIntervalName = new DataColumn("IntervalName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnIntervalName);
			base.Constraints.Add(new UniqueConstraint("DatesKey", new DataColumn[1] { columnIntervalName }, isPrimaryKey: true));
			columnStartDate.AllowDBNull = false;
			columnEndDate.AllowDBNull = false;
			columnIntervalName.AllowDBNull = false;
			columnIntervalName.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DatesRow NewDatesRow()
		{
			return (DatesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DatesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DatesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DatesRowChanged != null)
			{
				this.DatesRowChanged(this, new DatesRowChangeEvent((DatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DatesRowChanging != null)
			{
				this.DatesRowChanging(this, new DatesRowChangeEvent((DatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DatesRowDeleted != null)
			{
				this.DatesRowDeleted(this, new DatesRowChangeEvent((DatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DatesRowDeleting != null)
			{
				this.DatesRowDeleting(this, new DatesRowChangeEvent((DatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDatesRow(DatesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourcePlanDataSet resourcePlanDataSet = new ResourcePlanDataSet();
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
			xmlSchemaAttribute.FixedValue = resourcePlanDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DatesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourcePlanDataSet.GetSchemaSerializable();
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

	public class UtilizationRow : DataRow
	{
		private UtilizationDataTable tableUtilization;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableUtilization.PROJ_UIDColumn];
			}
			set
			{
				base[tableUtilization.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RESPLAN_UTILIZATION_TYPE
		{
			get
			{
				return (int)base[tableUtilization.RESPLAN_UTILIZATION_TYPEColumn];
			}
			set
			{
				base[tableUtilization.RESPLAN_UTILIZATION_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RESPLAN_UTILIZATION_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableUtilization.RESPLAN_UTILIZATION_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESPLAN_UTILIZATION_DATE' in table 'Utilization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableUtilization.RESPLAN_UTILIZATION_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RESPLAN_START_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableUtilization.RESPLAN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESPLAN_START_DATE' in table 'Utilization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableUtilization.RESPLAN_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RESPLAN_FINISH_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableUtilization.RESPLAN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RESPLAN_FINISH_DATE' in table 'Utilization' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableUtilization.RESPLAN_FINISH_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal UtilizationRow(DataRowBuilder rb)
			: base(rb)
		{
			tableUtilization = (UtilizationDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESPLAN_UTILIZATION_DATENull()
		{
			return IsNull(tableUtilization.RESPLAN_UTILIZATION_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESPLAN_UTILIZATION_DATENull()
		{
			base[tableUtilization.RESPLAN_UTILIZATION_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESPLAN_START_DATENull()
		{
			return IsNull(tableUtilization.RESPLAN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESPLAN_START_DATENull()
		{
			base[tableUtilization.RESPLAN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRESPLAN_FINISH_DATENull()
		{
			return IsNull(tableUtilization.RESPLAN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRESPLAN_FINISH_DATENull()
		{
			base[tableUtilization.RESPLAN_FINISH_DATEColumn] = Convert.DBNull;
		}
	}

	public class PlanResourcesRow : DataRow
	{
		private PlanResourcesDataTable tablePlanResources;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tablePlanResources.RES_UIDColumn];
			}
			set
			{
				base[tablePlanResources.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tablePlanResources.PROJ_UIDColumn];
			}
			set
			{
				base[tablePlanResources.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				try
				{
					return (Guid)base[tablePlanResources.ASSN_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_UID' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.ASSN_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NAME' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_TYPE
		{
			get
			{
				return (int)base[tablePlanResources.RES_TYPEColumn];
			}
			set
			{
				base[tablePlanResources.RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_CAN_LEVEL
		{
			get
			{
				try
				{
					return (bool)base[tablePlanResources.RES_CAN_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CAN_LEVEL' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_CAN_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_TIMESHEET_MGR_UID
		{
			get
			{
				try
				{
					return (Guid)base[tablePlanResources.RES_TIMESHEET_MGR_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TIMESHEET_MGR_UID' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_TIMESHEET_MGR_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_DEF_ASSN_OWNER
		{
			get
			{
				try
				{
					return (Guid)base[tablePlanResources.RES_DEF_ASSN_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_DEF_ASSN_OWNER' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_DEF_ASSN_OWNERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_INITIALS
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_INITIALSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_INITIALS' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_INITIALSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_PHONETICS
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_PHONETICSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_PHONETICS' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_PHONETICSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_MATERIAL_LABEL
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_MATERIAL_LABELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_MATERIAL_LABEL' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_MATERIAL_LABELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_GROUP
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_GROUPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_GROUP' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_CODE
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_CODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CODE' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_CODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_COST_CENTER
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_COST_CENTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST_CENTER' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_COST_CENTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_HYPERLINK_FRIENDLY_NAME
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_FRIENDLY_NAME' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_HYPERLINK_FRIENDLY_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_HYPERLINK_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_ADDRESS' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_HYPERLINK_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_HYPERLINK_SUB_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tablePlanResources.RES_HYPERLINK_SUB_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_SUB_ADDRESS' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_HYPERLINK_SUB_ADDRESSColumn] = value;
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
					return (string)base[tablePlanResources.WRES_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.WRES_EMAILColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WRES_EMAIL_LANGUAGE
		{
			get
			{
				try
				{
					return (int)base[tablePlanResources.WRES_EMAIL_LANGUAGEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL_LANGUAGE' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.WRES_EMAIL_LANGUAGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_ID
		{
			get
			{
				return (int)base[tablePlanResources.RES_IDColumn];
			}
			set
			{
				base[tablePlanResources.RES_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ASSN_BOOKING_TYPE
		{
			get
			{
				return (byte)base[tablePlanResources.ASSN_BOOKING_TYPEColumn];
			}
			set
			{
				base[tablePlanResources.ASSN_BOOKING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_HIRE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePlanResources.RES_HIRE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HIRE_DATE' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_HIRE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_TERMINATION_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePlanResources.RES_TERMINATION_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TERMINATION_DATE' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_TERMINATION_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_IS_TEAM
		{
			get
			{
				try
				{
					return (bool)base[tablePlanResources.RES_IS_TEAMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_IS_TEAM' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_IS_TEAMColumn] = value;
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
					return (DateTime)base[tablePlanResources.ASSN_START_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_START_DATE' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.ASSN_START_DATEColumn] = value;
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
					return (DateTime)base[tablePlanResources.ASSN_FINISH_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_FINISH_DATE' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.ASSN_FINISH_DATEColumn] = value;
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
					return (decimal)base[tablePlanResources.ASSN_WORKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ASSN_WORK' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.ASSN_WORKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_REQUIRES_ENGAGEMENTS
		{
			get
			{
				try
				{
					return (bool)base[tablePlanResources.RES_REQUIRES_ENGAGEMENTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_REQUIRES_ENGAGEMENTS' in table 'PlanResources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanResources.RES_REQUIRES_ENGAGEMENTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PlanResourcesRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePlanResources = (PlanResourcesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_UIDNull()
		{
			return IsNull(tablePlanResources.ASSN_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_UIDNull()
		{
			base[tablePlanResources.ASSN_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NAMENull()
		{
			return IsNull(tablePlanResources.RES_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NAMENull()
		{
			base[tablePlanResources.RES_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CAN_LEVELNull()
		{
			return IsNull(tablePlanResources.RES_CAN_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CAN_LEVELNull()
		{
			base[tablePlanResources.RES_CAN_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TIMESHEET_MGR_UIDNull()
		{
			return IsNull(tablePlanResources.RES_TIMESHEET_MGR_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TIMESHEET_MGR_UIDNull()
		{
			base[tablePlanResources.RES_TIMESHEET_MGR_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_DEF_ASSN_OWNERNull()
		{
			return IsNull(tablePlanResources.RES_DEF_ASSN_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_DEF_ASSN_OWNERNull()
		{
			base[tablePlanResources.RES_DEF_ASSN_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_INITIALSNull()
		{
			return IsNull(tablePlanResources.RES_INITIALSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_INITIALSNull()
		{
			base[tablePlanResources.RES_INITIALSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_PHONETICSNull()
		{
			return IsNull(tablePlanResources.RES_PHONETICSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_PHONETICSNull()
		{
			base[tablePlanResources.RES_PHONETICSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_MATERIAL_LABELNull()
		{
			return IsNull(tablePlanResources.RES_MATERIAL_LABELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_MATERIAL_LABELNull()
		{
			base[tablePlanResources.RES_MATERIAL_LABELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_GROUPNull()
		{
			return IsNull(tablePlanResources.RES_GROUPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_GROUPNull()
		{
			base[tablePlanResources.RES_GROUPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CODENull()
		{
			return IsNull(tablePlanResources.RES_CODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CODENull()
		{
			base[tablePlanResources.RES_CODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COST_CENTERNull()
		{
			return IsNull(tablePlanResources.RES_COST_CENTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COST_CENTERNull()
		{
			base[tablePlanResources.RES_COST_CENTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tablePlanResources.RES_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tablePlanResources.RES_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tablePlanResources.RES_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_ADDRESSNull()
		{
			base[tablePlanResources.RES_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_SUB_ADDRESSNull()
		{
			return IsNull(tablePlanResources.RES_HYPERLINK_SUB_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_SUB_ADDRESSNull()
		{
			base[tablePlanResources.RES_HYPERLINK_SUB_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAILNull()
		{
			return IsNull(tablePlanResources.WRES_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAILNull()
		{
			base[tablePlanResources.WRES_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAIL_LANGUAGENull()
		{
			return IsNull(tablePlanResources.WRES_EMAIL_LANGUAGEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAIL_LANGUAGENull()
		{
			base[tablePlanResources.WRES_EMAIL_LANGUAGEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HIRE_DATENull()
		{
			return IsNull(tablePlanResources.RES_HIRE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HIRE_DATENull()
		{
			base[tablePlanResources.RES_HIRE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TERMINATION_DATENull()
		{
			return IsNull(tablePlanResources.RES_TERMINATION_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TERMINATION_DATENull()
		{
			base[tablePlanResources.RES_TERMINATION_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IS_TEAMNull()
		{
			return IsNull(tablePlanResources.RES_IS_TEAMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IS_TEAMNull()
		{
			base[tablePlanResources.RES_IS_TEAMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_START_DATENull()
		{
			return IsNull(tablePlanResources.ASSN_START_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_START_DATENull()
		{
			base[tablePlanResources.ASSN_START_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_FINISH_DATENull()
		{
			return IsNull(tablePlanResources.ASSN_FINISH_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_FINISH_DATENull()
		{
			base[tablePlanResources.ASSN_FINISH_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsASSN_WORKNull()
		{
			return IsNull(tablePlanResources.ASSN_WORKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetASSN_WORKNull()
		{
			base[tablePlanResources.ASSN_WORKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_REQUIRES_ENGAGEMENTSNull()
		{
			return IsNull(tablePlanResources.RES_REQUIRES_ENGAGEMENTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_REQUIRES_ENGAGEMENTSNull()
		{
			base[tablePlanResources.RES_REQUIRES_ENGAGEMENTSColumn] = Convert.DBNull;
		}
	}

	public class PlanAssignmentCustomFieldsRow : DataRow
	{
		private PlanAssignmentCustomFieldsDataTable tablePlanAssignmentCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tablePlanAssignmentCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tablePlanAssignmentCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tablePlanAssignmentCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tablePlanAssignmentCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ASSN_UID
		{
			get
			{
				return (Guid)base[tablePlanAssignmentCustomFields.ASSN_UIDColumn];
			}
			set
			{
				base[tablePlanAssignmentCustomFields.ASSN_UIDColumn] = value;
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
					return (Guid)base[tablePlanAssignmentCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.MD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID
		{
			get
			{
				try
				{
					return (int)base[tablePlanAssignmentCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte FIELD_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tablePlanAssignmentCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.FIELD_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool FLAG_VALUE
		{
			get
			{
				try
				{
					return (bool)base[tablePlanAssignmentCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.FLAG_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TEXT_VALUE
		{
			get
			{
				try
				{
					return (string)base[tablePlanAssignmentCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.TEXT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime DATE_VALUE
		{
			get
			{
				try
				{
					return (DateTime)base[tablePlanAssignmentCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.DATE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CODE_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tablePlanAssignmentCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.CODE_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int DUR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tablePlanAssignmentCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.DUR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NUM_VALUE
		{
			get
			{
				try
				{
					return (decimal)base[tablePlanAssignmentCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.NUM_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte DUR_FMT
		{
			get
			{
				try
				{
					return (byte)base[tablePlanAssignmentCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IS_ROLLED_DOWN
		{
			get
			{
				try
				{
					return (bool)base[tablePlanAssignmentCustomFields.IS_ROLLED_DOWNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IS_ROLLED_DOWN' in table 'PlanAssignmentCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePlanAssignmentCustomFields.IS_ROLLED_DOWNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PlanAssignmentCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePlanAssignmentCustomFields = (PlanAssignmentCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tablePlanAssignmentCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tablePlanAssignmentCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tablePlanAssignmentCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tablePlanAssignmentCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tablePlanAssignmentCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tablePlanAssignmentCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tablePlanAssignmentCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tablePlanAssignmentCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tablePlanAssignmentCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tablePlanAssignmentCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tablePlanAssignmentCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tablePlanAssignmentCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tablePlanAssignmentCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tablePlanAssignmentCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tablePlanAssignmentCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tablePlanAssignmentCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tablePlanAssignmentCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tablePlanAssignmentCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tablePlanAssignmentCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tablePlanAssignmentCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIS_ROLLED_DOWNNull()
		{
			return IsNull(tablePlanAssignmentCustomFields.IS_ROLLED_DOWNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIS_ROLLED_DOWNNull()
		{
			base[tablePlanAssignmentCustomFields.IS_ROLLED_DOWNColumn] = Convert.DBNull;
		}
	}

	public class DatesRow : DataRow
	{
		private DatesDataTable tableDates;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime StartDate
		{
			get
			{
				return (DateTime)base[tableDates.StartDateColumn];
			}
			set
			{
				base[tableDates.StartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime EndDate
		{
			get
			{
				return (DateTime)base[tableDates.EndDateColumn];
			}
			set
			{
				base[tableDates.EndDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string IntervalName
		{
			get
			{
				return (string)base[tableDates.IntervalNameColumn];
			}
			set
			{
				base[tableDates.IntervalNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DatesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDates = (DatesDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class UtilizationRowChangeEvent : EventArgs
	{
		private UtilizationRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UtilizationRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public UtilizationRowChangeEvent(UtilizationRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PlanResourcesRowChangeEvent : EventArgs
	{
		private PlanResourcesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanResourcesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanResourcesRowChangeEvent(PlanResourcesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PlanAssignmentCustomFieldsRowChangeEvent : EventArgs
	{
		private PlanAssignmentCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanAssignmentCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PlanAssignmentCustomFieldsRowChangeEvent(PlanAssignmentCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DatesRowChangeEvent : EventArgs
	{
		private DatesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DatesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DatesRowChangeEvent(DatesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private UtilizationDataTable tableUtilization;

	private PlanResourcesDataTable tablePlanResources;

	private PlanAssignmentCustomFieldsDataTable tablePlanAssignmentCustomFields;

	private DatesDataTable tableDates;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public UtilizationDataTable Utilization => tableUtilization;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PlanResourcesDataTable PlanResources => tablePlanResources;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public PlanAssignmentCustomFieldsDataTable PlanAssignmentCustomFields => tablePlanAssignmentCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DatesDataTable Dates => tableDates;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Utilization, "RESPLAN_UTILIZATION_DATE", "PROJ_UID", "RESPLAN_UTILIZATION_TYPE", "RESPLAN_START_DATE", "RESPLAN_FINISH_DATE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(PlanResources, "ASSN_FINISH_DATE", "WRES_EMAIL", "RES_DEF_ASSN_OWNER", "RES_UID", "RES_HYPERLINK_SUB_ADDRESS", "RES_INITIALS", "RES_TIMESHEET_MGR_UID", "ASSN_UID", "RES_GROUP", "RES_REQUIRES_ENGAGEMENTS", "RES_HYPERLINK_ADDRESS", "RES_CODE", "RES_HIRE_DATE", "ASSN_WORK", "RES_IS_TEAM", "RES_PHONETICS", "RES_HYPERLINK_FRIENDLY_NAME", "RES_ID", "RES_CAN_LEVEL", "RES_TYPE", "RES_NAME", "RES_MATERIAL_LABEL", "ASSN_START_DATE", "RES_TERMINATION_DATE", "PROJ_UID", "ASSN_BOOKING_TYPE", "RES_COST_CENTER", "WRES_EMAIL_LANGUAGE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Dates, "EndDate", "IntervalName", "StartDate");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(PlanAssignmentCustomFields, "NUM_VALUE", "CUSTOM_FIELD_UID", "TEXT_VALUE", "DUR_FMT", "ASSN_UID", "DATE_VALUE", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "IS_ROLLED_DOWN", "DUR_VALUE", "CODE_VALUE", "PROJ_UID", "FLAG_VALUE");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourcePlanDataSet()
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
	protected ResourcePlanDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Utilization"] != null)
			{
				base.Tables.Add(new UtilizationDataTable(dataSet.Tables["Utilization"]));
			}
			if (dataSet.Tables["PlanResources"] != null)
			{
				base.Tables.Add(new PlanResourcesDataTable(dataSet.Tables["PlanResources"]));
			}
			if (dataSet.Tables["PlanAssignmentCustomFields"] != null)
			{
				base.Tables.Add(new PlanAssignmentCustomFieldsDataTable(dataSet.Tables["PlanAssignmentCustomFields"]));
			}
			if (dataSet.Tables["Dates"] != null)
			{
				base.Tables.Add(new DatesDataTable(dataSet.Tables["Dates"]));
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
		ResourcePlanDataSet resourcePlanDataSet = (ResourcePlanDataSet)base.Clone();
		resourcePlanDataSet.InitVars();
		resourcePlanDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return resourcePlanDataSet;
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
			if (dataSet.Tables["Utilization"] != null)
			{
				base.Tables.Add(new UtilizationDataTable(dataSet.Tables["Utilization"]));
			}
			if (dataSet.Tables["PlanResources"] != null)
			{
				base.Tables.Add(new PlanResourcesDataTable(dataSet.Tables["PlanResources"]));
			}
			if (dataSet.Tables["PlanAssignmentCustomFields"] != null)
			{
				base.Tables.Add(new PlanAssignmentCustomFieldsDataTable(dataSet.Tables["PlanAssignmentCustomFields"]));
			}
			if (dataSet.Tables["Dates"] != null)
			{
				base.Tables.Add(new DatesDataTable(dataSet.Tables["Dates"]));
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
		tableUtilization = (UtilizationDataTable)base.Tables["Utilization"];
		if (initTable && tableUtilization != null)
		{
			tableUtilization.InitVars();
		}
		tablePlanResources = (PlanResourcesDataTable)base.Tables["PlanResources"];
		if (initTable && tablePlanResources != null)
		{
			tablePlanResources.InitVars();
		}
		tablePlanAssignmentCustomFields = (PlanAssignmentCustomFieldsDataTable)base.Tables["PlanAssignmentCustomFields"];
		if (initTable && tablePlanAssignmentCustomFields != null)
		{
			tablePlanAssignmentCustomFields.InitVars();
		}
		tableDates = (DatesDataTable)base.Tables["Dates"];
		if (initTable && tableDates != null)
		{
			tableDates.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ResourcePlanDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlanDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableUtilization = new UtilizationDataTable();
		base.Tables.Add(tableUtilization);
		tablePlanResources = new PlanResourcesDataTable();
		base.Tables.Add(tablePlanResources);
		tablePlanAssignmentCustomFields = new PlanAssignmentCustomFieldsDataTable();
		base.Tables.Add(tablePlanAssignmentCustomFields);
		tableDates = new DatesDataTable();
		base.Tables.Add(tableDates);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeUtilization()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePlanResources()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializePlanAssignmentCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDates()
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
		ResourcePlanDataSet resourcePlanDataSet = new ResourcePlanDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = resourcePlanDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = resourcePlanDataSet.GetSchemaSerializable();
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
