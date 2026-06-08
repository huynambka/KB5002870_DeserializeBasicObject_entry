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
[XmlRoot("LocalCustomFieldDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class LocalCustomFieldDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CustomFieldsRowChangeEventHandler(object sender, CustomFieldsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class CustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnPROJ_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnMD_PROP_UID_SECONDARY;

		private DataColumn columnMD_PROP_ID_SECONDARY;

		private DataColumn columnMD_ENT_TYPE_UID;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnMD_PROP_IS_CALC;

		private DataColumn columnMD_LOOKUP_TABLE_UID;

		private DataColumn columnMD_LOOKUP_DIMENSION_MASK;

		private DataColumn columnMD_LOOKUP_IS_MEASURE;

		private DataColumn columnMD_FREEFORM_ROLE;

		private DataColumn columnMD_PROP_IS_REQUIRED;

		private DataColumn columnMD_AGGREGATION_TYPE_ENUM;

		private DataColumn columnMD_PROP_TYPE_ENUM;

		private DataColumn columnMD_PROP_DEFAULT_VALUE;

		private DataColumn columnMD_PROP_IS_LEAF_NODE_ONLY;

		private DataColumn columnMD_PROP_MAX_VALUES;

		private DataColumn columnMD_PROP_USE_FOR_MATCHING;

		private DataColumn columnMD_PROP_FORMULA;

		private DataColumn columnMD_PROP_GRAPHICAL_INDICATOR;

		private DataColumn columnMD_PROP_SUMM_GRAPHICAL_INDICATOR;

		private DataColumn columnMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR;

		private DataColumn columnMD_PROP_GRAPHICAL_INDICATOR_TOOLTIP;

		private DataColumn columnMD_PROP_ROLLDOWN_TO_ASSN;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_REV_COUNTER;

		private DataColumn columnMOD_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PROJ_UIDColumn => columnPROJ_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UID_SECONDARYColumn => columnMD_PROP_UID_SECONDARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_ID_SECONDARYColumn => columnMD_PROP_ID_SECONDARY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_ENT_TYPE_UIDColumn => columnMD_ENT_TYPE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IS_CALCColumn => columnMD_PROP_IS_CALC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_LOOKUP_TABLE_UIDColumn => columnMD_LOOKUP_TABLE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_LOOKUP_DIMENSION_MASKColumn => columnMD_LOOKUP_DIMENSION_MASK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_LOOKUP_IS_MEASUREColumn => columnMD_LOOKUP_IS_MEASURE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_FREEFORM_ROLEColumn => columnMD_FREEFORM_ROLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IS_REQUIREDColumn => columnMD_PROP_IS_REQUIRED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_AGGREGATION_TYPE_ENUMColumn => columnMD_AGGREGATION_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_TYPE_ENUMColumn => columnMD_PROP_TYPE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_DEFAULT_VALUEColumn => columnMD_PROP_DEFAULT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IS_LEAF_NODE_ONLYColumn => columnMD_PROP_IS_LEAF_NODE_ONLY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_MAX_VALUESColumn => columnMD_PROP_MAX_VALUES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_USE_FOR_MATCHINGColumn => columnMD_PROP_USE_FOR_MATCHING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_FORMULAColumn => columnMD_PROP_FORMULA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_GRAPHICAL_INDICATORColumn => columnMD_PROP_GRAPHICAL_INDICATOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_SUMM_GRAPHICAL_INDICATORColumn => columnMD_PROP_SUMM_GRAPHICAL_INDICATOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORColumn => columnMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_GRAPHICAL_INDICATOR_TOOLTIPColumn => columnMD_PROP_GRAPHICAL_INDICATOR_TOOLTIP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_ROLLDOWN_TO_ASSNColumn => columnMD_PROP_ROLLDOWN_TO_ASSN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_REV_COUNTERColumn => columnCREATED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_REV_COUNTERColumn => columnMOD_REV_COUNTER;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow this[int index] => (CustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CustomFieldsRowChangeEventHandler CustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsDataTable()
		{
			base.TableName = "CustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldsDataTable(DataTable table)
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
		protected CustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCustomFieldsRow(CustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow AddCustomFieldsRow(Guid PROJ_UID, Guid MD_PROP_UID, int MD_PROP_ID, Guid MD_PROP_UID_SECONDARY, int MD_PROP_ID_SECONDARY, Guid MD_ENT_TYPE_UID, string MD_PROP_NAME, bool MD_PROP_IS_CALC, Guid MD_LOOKUP_TABLE_UID, int MD_LOOKUP_DIMENSION_MASK, bool MD_LOOKUP_IS_MEASURE, int MD_FREEFORM_ROLE, bool MD_PROP_IS_REQUIRED, byte MD_AGGREGATION_TYPE_ENUM, byte MD_PROP_TYPE_ENUM, Guid MD_PROP_DEFAULT_VALUE, bool MD_PROP_IS_LEAF_NODE_ONLY, int MD_PROP_MAX_VALUES, bool MD_PROP_USE_FOR_MATCHING, string MD_PROP_FORMULA, string MD_PROP_GRAPHICAL_INDICATOR, string MD_PROP_SUMM_GRAPHICAL_INDICATOR, string MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR, bool MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP, bool MD_PROP_ROLLDOWN_TO_ASSN, DateTime CREATED_DATE, DateTime MOD_DATE, int CREATED_REV_COUNTER, int MOD_REV_COUNTER)
		{
			CustomFieldsRow customFieldsRow = (CustomFieldsRow)NewRow();
			object[] itemArray = new object[29]
			{
				PROJ_UID, MD_PROP_UID, MD_PROP_ID, MD_PROP_UID_SECONDARY, MD_PROP_ID_SECONDARY, MD_ENT_TYPE_UID, MD_PROP_NAME, MD_PROP_IS_CALC, MD_LOOKUP_TABLE_UID, MD_LOOKUP_DIMENSION_MASK,
				MD_LOOKUP_IS_MEASURE, MD_FREEFORM_ROLE, MD_PROP_IS_REQUIRED, MD_AGGREGATION_TYPE_ENUM, MD_PROP_TYPE_ENUM, MD_PROP_DEFAULT_VALUE, MD_PROP_IS_LEAF_NODE_ONLY, MD_PROP_MAX_VALUES, MD_PROP_USE_FOR_MATCHING, MD_PROP_FORMULA,
				MD_PROP_GRAPHICAL_INDICATOR, MD_PROP_SUMM_GRAPHICAL_INDICATOR, MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR, MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP, MD_PROP_ROLLDOWN_TO_ASSN, CREATED_DATE, MOD_DATE, CREATED_REV_COUNTER, MOD_REV_COUNTER
			};
			customFieldsRow.ItemArray = itemArray;
			base.Rows.Add(customFieldsRow);
			return customFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow FindByPROJ_UIDMD_PROP_UID(Guid PROJ_UID, Guid MD_PROP_UID)
		{
			return (CustomFieldsRow)base.Rows.Find(new object[2] { PROJ_UID, MD_PROP_UID });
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
			CustomFieldsDataTable customFieldsDataTable = (CustomFieldsDataTable)base.Clone();
			customFieldsDataTable.InitVars();
			return customFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPROJ_UID = base.Columns["PROJ_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnMD_PROP_UID_SECONDARY = base.Columns["MD_PROP_UID_SECONDARY"];
			columnMD_PROP_ID_SECONDARY = base.Columns["MD_PROP_ID_SECONDARY"];
			columnMD_ENT_TYPE_UID = base.Columns["MD_ENT_TYPE_UID"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnMD_PROP_IS_CALC = base.Columns["MD_PROP_IS_CALC"];
			columnMD_LOOKUP_TABLE_UID = base.Columns["MD_LOOKUP_TABLE_UID"];
			columnMD_LOOKUP_DIMENSION_MASK = base.Columns["MD_LOOKUP_DIMENSION_MASK"];
			columnMD_LOOKUP_IS_MEASURE = base.Columns["MD_LOOKUP_IS_MEASURE"];
			columnMD_FREEFORM_ROLE = base.Columns["MD_FREEFORM_ROLE"];
			columnMD_PROP_IS_REQUIRED = base.Columns["MD_PROP_IS_REQUIRED"];
			columnMD_AGGREGATION_TYPE_ENUM = base.Columns["MD_AGGREGATION_TYPE_ENUM"];
			columnMD_PROP_TYPE_ENUM = base.Columns["MD_PROP_TYPE_ENUM"];
			columnMD_PROP_DEFAULT_VALUE = base.Columns["MD_PROP_DEFAULT_VALUE"];
			columnMD_PROP_IS_LEAF_NODE_ONLY = base.Columns["MD_PROP_IS_LEAF_NODE_ONLY"];
			columnMD_PROP_MAX_VALUES = base.Columns["MD_PROP_MAX_VALUES"];
			columnMD_PROP_USE_FOR_MATCHING = base.Columns["MD_PROP_USE_FOR_MATCHING"];
			columnMD_PROP_FORMULA = base.Columns["MD_PROP_FORMULA"];
			columnMD_PROP_GRAPHICAL_INDICATOR = base.Columns["MD_PROP_GRAPHICAL_INDICATOR"];
			columnMD_PROP_SUMM_GRAPHICAL_INDICATOR = base.Columns["MD_PROP_SUMM_GRAPHICAL_INDICATOR"];
			columnMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = base.Columns["MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR"];
			columnMD_PROP_GRAPHICAL_INDICATOR_TOOLTIP = base.Columns["MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP"];
			columnMD_PROP_ROLLDOWN_TO_ASSN = base.Columns["MD_PROP_ROLLDOWN_TO_ASSN"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_REV_COUNTER = base.Columns["CREATED_REV_COUNTER"];
			columnMOD_REV_COUNTER = base.Columns["MOD_REV_COUNTER"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPROJ_UID = new DataColumn("PROJ_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPROJ_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnMD_PROP_UID_SECONDARY = new DataColumn("MD_PROP_UID_SECONDARY", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID_SECONDARY);
			columnMD_PROP_ID_SECONDARY = new DataColumn("MD_PROP_ID_SECONDARY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID_SECONDARY);
			columnMD_ENT_TYPE_UID = new DataColumn("MD_ENT_TYPE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_ENT_TYPE_UID);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnMD_PROP_IS_CALC = new DataColumn("MD_PROP_IS_CALC", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_IS_CALC);
			columnMD_LOOKUP_TABLE_UID = new DataColumn("MD_LOOKUP_TABLE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_LOOKUP_TABLE_UID);
			columnMD_LOOKUP_DIMENSION_MASK = new DataColumn("MD_LOOKUP_DIMENSION_MASK", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_LOOKUP_DIMENSION_MASK);
			columnMD_LOOKUP_IS_MEASURE = new DataColumn("MD_LOOKUP_IS_MEASURE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_LOOKUP_IS_MEASURE);
			columnMD_FREEFORM_ROLE = new DataColumn("MD_FREEFORM_ROLE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_FREEFORM_ROLE);
			columnMD_PROP_IS_REQUIRED = new DataColumn("MD_PROP_IS_REQUIRED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_IS_REQUIRED);
			columnMD_AGGREGATION_TYPE_ENUM = new DataColumn("MD_AGGREGATION_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnMD_AGGREGATION_TYPE_ENUM);
			columnMD_PROP_TYPE_ENUM = new DataColumn("MD_PROP_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_TYPE_ENUM);
			columnMD_PROP_DEFAULT_VALUE = new DataColumn("MD_PROP_DEFAULT_VALUE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_DEFAULT_VALUE);
			columnMD_PROP_IS_LEAF_NODE_ONLY = new DataColumn("MD_PROP_IS_LEAF_NODE_ONLY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_IS_LEAF_NODE_ONLY);
			columnMD_PROP_MAX_VALUES = new DataColumn("MD_PROP_MAX_VALUES", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_MAX_VALUES);
			columnMD_PROP_USE_FOR_MATCHING = new DataColumn("MD_PROP_USE_FOR_MATCHING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_USE_FOR_MATCHING);
			columnMD_PROP_FORMULA = new DataColumn("MD_PROP_FORMULA", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_FORMULA);
			columnMD_PROP_GRAPHICAL_INDICATOR = new DataColumn("MD_PROP_GRAPHICAL_INDICATOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_GRAPHICAL_INDICATOR);
			columnMD_PROP_SUMM_GRAPHICAL_INDICATOR = new DataColumn("MD_PROP_SUMM_GRAPHICAL_INDICATOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_SUMM_GRAPHICAL_INDICATOR);
			columnMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = new DataColumn("MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR);
			columnMD_PROP_GRAPHICAL_INDICATOR_TOOLTIP = new DataColumn("MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_GRAPHICAL_INDICATOR_TOOLTIP);
			columnMD_PROP_ROLLDOWN_TO_ASSN = new DataColumn("MD_PROP_ROLLDOWN_TO_ASSN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ROLLDOWN_TO_ASSN);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_REV_COUNTER = new DataColumn("CREATED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCREATED_REV_COUNTER);
			columnMOD_REV_COUNTER = new DataColumn("MOD_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMOD_REV_COUNTER);
			base.Constraints.Add(new UniqueConstraint("LocalCustomFieldDataSetKey1", new DataColumn[2] { columnPROJ_UID, columnMD_PROP_UID }, isPrimaryKey: true));
			columnPROJ_UID.AllowDBNull = false;
			columnMD_PROP_UID.AllowDBNull = false;
			columnMD_ENT_TYPE_UID.AllowDBNull = false;
			columnMD_PROP_NAME.AllowDBNull = false;
			columnMD_PROP_IS_CALC.DefaultValue = false;
			columnMD_LOOKUP_IS_MEASURE.DefaultValue = false;
			columnMD_PROP_IS_REQUIRED.DefaultValue = false;
			columnMD_PROP_TYPE_ENUM.AllowDBNull = false;
			columnMD_PROP_MAX_VALUES.DefaultValue = 1;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow NewCustomFieldsRow()
		{
			return (CustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CustomFieldsRowChanged != null)
			{
				this.CustomFieldsRowChanged(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CustomFieldsRowChanging != null)
			{
				this.CustomFieldsRowChanging(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CustomFieldsRowDeleted != null)
			{
				this.CustomFieldsRowDeleted(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CustomFieldsRowDeleting != null)
			{
				this.CustomFieldsRowDeleting(this, new CustomFieldsRowChangeEvent((CustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCustomFieldsRow(CustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			LocalCustomFieldDataSet localCustomFieldDataSet = new LocalCustomFieldDataSet();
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
			xmlSchemaAttribute.FixedValue = localCustomFieldDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = localCustomFieldDataSet.GetSchemaSerializable();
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

	public class CustomFieldsRow : DataRow
	{
		private CustomFieldsDataTable tableCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROJ_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.PROJ_UIDColumn];
			}
			set
			{
				base[tableCustomFields.PROJ_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.MD_PROP_UIDColumn];
			}
			set
			{
				base[tableCustomFields.MD_PROP_UIDColumn] = value;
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
					return (int)base[tableCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_UID_SECONDARY
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFields.MD_PROP_UID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID_SECONDARY' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_UID_SECONDARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_ID_SECONDARY
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.MD_PROP_ID_SECONDARYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID_SECONDARY' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_ID_SECONDARYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableCustomFields.MD_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableCustomFields.MD_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				return (string)base[tableCustomFields.MD_PROP_NAMEColumn];
			}
			set
			{
				base[tableCustomFields.MD_PROP_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_IS_CALC
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.MD_PROP_IS_CALCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_IS_CALC' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_IS_CALCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_LOOKUP_TABLE_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFields.MD_LOOKUP_TABLE_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_LOOKUP_TABLE_UID' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_LOOKUP_TABLE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_LOOKUP_DIMENSION_MASK
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.MD_LOOKUP_DIMENSION_MASKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_LOOKUP_DIMENSION_MASK' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_LOOKUP_DIMENSION_MASKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_LOOKUP_IS_MEASURE
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.MD_LOOKUP_IS_MEASUREColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_LOOKUP_IS_MEASURE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_LOOKUP_IS_MEASUREColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_FREEFORM_ROLE
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.MD_FREEFORM_ROLEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_FREEFORM_ROLE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_FREEFORM_ROLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_IS_REQUIRED
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.MD_PROP_IS_REQUIREDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_IS_REQUIRED' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_IS_REQUIREDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte MD_AGGREGATION_TYPE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableCustomFields.MD_AGGREGATION_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_AGGREGATION_TYPE_ENUM' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_AGGREGATION_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte MD_PROP_TYPE_ENUM
		{
			get
			{
				return (byte)base[tableCustomFields.MD_PROP_TYPE_ENUMColumn];
			}
			set
			{
				base[tableCustomFields.MD_PROP_TYPE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid MD_PROP_DEFAULT_VALUE
		{
			get
			{
				try
				{
					return (Guid)base[tableCustomFields.MD_PROP_DEFAULT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_DEFAULT_VALUE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_DEFAULT_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_IS_LEAF_NODE_ONLY
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.MD_PROP_IS_LEAF_NODE_ONLYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_IS_LEAF_NODE_ONLY' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_IS_LEAF_NODE_ONLYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MD_PROP_MAX_VALUES
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.MD_PROP_MAX_VALUESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_MAX_VALUES' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_MAX_VALUESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_USE_FOR_MATCHING
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.MD_PROP_USE_FOR_MATCHINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_USE_FOR_MATCHING' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_USE_FOR_MATCHINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_FORMULA
		{
			get
			{
				try
				{
					return (string)base[tableCustomFields.MD_PROP_FORMULAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_FORMULA' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_FORMULAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_GRAPHICAL_INDICATOR
		{
			get
			{
				try
				{
					return (string)base[tableCustomFields.MD_PROP_GRAPHICAL_INDICATORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_GRAPHICAL_INDICATOR' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_GRAPHICAL_INDICATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_SUMM_GRAPHICAL_INDICATOR
		{
			get
			{
				try
				{
					return (string)base[tableCustomFields.MD_PROP_SUMM_GRAPHICAL_INDICATORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_SUMM_GRAPHICAL_INDICATOR' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_SUMM_GRAPHICAL_INDICATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR
		{
			get
			{
				try
				{
					return (string)base[tableCustomFields.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool MD_PROP_ROLLDOWN_TO_ASSN
		{
			get
			{
				try
				{
					return (bool)base[tableCustomFields.MD_PROP_ROLLDOWN_TO_ASSNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ROLLDOWN_TO_ASSN' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MD_PROP_ROLLDOWN_TO_ASSNColumn] = value;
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
					return (DateTime)base[tableCustomFields.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableCustomFields.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CREATED_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.CREATED_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_REV_COUNTER' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.CREATED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MOD_REV_COUNTER
		{
			get
			{
				try
				{
					return (int)base[tableCustomFields.MOD_REV_COUNTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_REV_COUNTER' in table 'CustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCustomFields.MOD_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCustomFields = (CustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UID_SECONDARYNull()
		{
			return IsNull(tableCustomFields.MD_PROP_UID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UID_SECONDARYNull()
		{
			base[tableCustomFields.MD_PROP_UID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_ID_SECONDARYNull()
		{
			return IsNull(tableCustomFields.MD_PROP_ID_SECONDARYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_ID_SECONDARYNull()
		{
			base[tableCustomFields.MD_PROP_ID_SECONDARYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IS_CALCNull()
		{
			return IsNull(tableCustomFields.MD_PROP_IS_CALCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IS_CALCNull()
		{
			base[tableCustomFields.MD_PROP_IS_CALCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_LOOKUP_TABLE_UIDNull()
		{
			return IsNull(tableCustomFields.MD_LOOKUP_TABLE_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_LOOKUP_TABLE_UIDNull()
		{
			base[tableCustomFields.MD_LOOKUP_TABLE_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_LOOKUP_DIMENSION_MASKNull()
		{
			return IsNull(tableCustomFields.MD_LOOKUP_DIMENSION_MASKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_LOOKUP_DIMENSION_MASKNull()
		{
			base[tableCustomFields.MD_LOOKUP_DIMENSION_MASKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_LOOKUP_IS_MEASURENull()
		{
			return IsNull(tableCustomFields.MD_LOOKUP_IS_MEASUREColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_LOOKUP_IS_MEASURENull()
		{
			base[tableCustomFields.MD_LOOKUP_IS_MEASUREColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_FREEFORM_ROLENull()
		{
			return IsNull(tableCustomFields.MD_FREEFORM_ROLEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_FREEFORM_ROLENull()
		{
			base[tableCustomFields.MD_FREEFORM_ROLEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IS_REQUIREDNull()
		{
			return IsNull(tableCustomFields.MD_PROP_IS_REQUIREDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IS_REQUIREDNull()
		{
			base[tableCustomFields.MD_PROP_IS_REQUIREDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_AGGREGATION_TYPE_ENUMNull()
		{
			return IsNull(tableCustomFields.MD_AGGREGATION_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_AGGREGATION_TYPE_ENUMNull()
		{
			base[tableCustomFields.MD_AGGREGATION_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_DEFAULT_VALUENull()
		{
			return IsNull(tableCustomFields.MD_PROP_DEFAULT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_DEFAULT_VALUENull()
		{
			base[tableCustomFields.MD_PROP_DEFAULT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IS_LEAF_NODE_ONLYNull()
		{
			return IsNull(tableCustomFields.MD_PROP_IS_LEAF_NODE_ONLYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IS_LEAF_NODE_ONLYNull()
		{
			base[tableCustomFields.MD_PROP_IS_LEAF_NODE_ONLYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_MAX_VALUESNull()
		{
			return IsNull(tableCustomFields.MD_PROP_MAX_VALUESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_MAX_VALUESNull()
		{
			base[tableCustomFields.MD_PROP_MAX_VALUESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_USE_FOR_MATCHINGNull()
		{
			return IsNull(tableCustomFields.MD_PROP_USE_FOR_MATCHINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_USE_FOR_MATCHINGNull()
		{
			base[tableCustomFields.MD_PROP_USE_FOR_MATCHINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_FORMULANull()
		{
			return IsNull(tableCustomFields.MD_PROP_FORMULAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_FORMULANull()
		{
			base[tableCustomFields.MD_PROP_FORMULAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_GRAPHICAL_INDICATORNull()
		{
			return IsNull(tableCustomFields.MD_PROP_GRAPHICAL_INDICATORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_GRAPHICAL_INDICATORNull()
		{
			base[tableCustomFields.MD_PROP_GRAPHICAL_INDICATORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull()
		{
			return IsNull(tableCustomFields.MD_PROP_SUMM_GRAPHICAL_INDICATORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_SUMM_GRAPHICAL_INDICATORNull()
		{
			base[tableCustomFields.MD_PROP_SUMM_GRAPHICAL_INDICATORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull()
		{
			return IsNull(tableCustomFields.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull()
		{
			base[tableCustomFields.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_GRAPHICAL_INDICATOR_TOOLTIPNull()
		{
			return IsNull(tableCustomFields.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_GRAPHICAL_INDICATOR_TOOLTIPNull()
		{
			base[tableCustomFields.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_ROLLDOWN_TO_ASSNNull()
		{
			return IsNull(tableCustomFields.MD_PROP_ROLLDOWN_TO_ASSNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_ROLLDOWN_TO_ASSNNull()
		{
			base[tableCustomFields.MD_PROP_ROLLDOWN_TO_ASSNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableCustomFields.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableCustomFields.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableCustomFields.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableCustomFields.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_REV_COUNTERNull()
		{
			return IsNull(tableCustomFields.CREATED_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_REV_COUNTERNull()
		{
			base[tableCustomFields.CREATED_REV_COUNTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_REV_COUNTERNull()
		{
			return IsNull(tableCustomFields.MOD_REV_COUNTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_REV_COUNTERNull()
		{
			base[tableCustomFields.MOD_REV_COUNTERColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CustomFieldsRowChangeEvent : EventArgs
	{
		private CustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CustomFieldsRowChangeEvent(CustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private CustomFieldsDataTable tableCustomFields;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CustomFieldsDataTable CustomFields => tableCustomFields;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CustomFields, "MD_PROP_TYPE_ENUM", "CREATED_DATE", "MD_PROP_IS_REQUIRED", "MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP", "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR", "MOD_REV_COUNTER", "MD_PROP_UID_SECONDARY", "MD_PROP_SUMM_GRAPHICAL_INDICATOR", "MD_AGGREGATION_TYPE_ENUM", "MD_PROP_GRAPHICAL_INDICATOR", "MD_PROP_FORMULA", "MD_PROP_MAX_VALUES", "MD_PROP_IS_CALC", "MD_PROP_ROLLDOWN_TO_ASSN", "MD_FREEFORM_ROLE", "MD_PROP_USE_FOR_MATCHING", "MD_ENT_TYPE_UID", "CREATED_REV_COUNTER", "MD_PROP_IS_LEAF_NODE_ONLY", "MD_LOOKUP_DIMENSION_MASK", "MD_LOOKUP_IS_MEASURE", "MD_PROP_DEFAULT_VALUE", "MD_PROP_NAME", "MD_PROP_ID", "MD_PROP_UID", "MOD_DATE", "MD_PROP_ID_SECONDARY", "PROJ_UID", "MD_LOOKUP_TABLE_UID");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public LocalCustomFieldDataSet()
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
	protected LocalCustomFieldDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["CustomFields"] != null)
			{
				base.Tables.Add(new CustomFieldsDataTable(dataSet.Tables["CustomFields"]));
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
		LocalCustomFieldDataSet localCustomFieldDataSet = (LocalCustomFieldDataSet)base.Clone();
		localCustomFieldDataSet.InitVars();
		localCustomFieldDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return localCustomFieldDataSet;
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
			if (dataSet.Tables["CustomFields"] != null)
			{
				base.Tables.Add(new CustomFieldsDataTable(dataSet.Tables["CustomFields"]));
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
		tableCustomFields = (CustomFieldsDataTable)base.Tables["CustomFields"];
		if (initTable && tableCustomFields != null)
		{
			tableCustomFields.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "LocalCustomFieldDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/LocalCustomFieldDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableCustomFields = new CustomFieldsDataTable();
		base.Tables.Add(tableCustomFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCustomFields()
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
		LocalCustomFieldDataSet localCustomFieldDataSet = new LocalCustomFieldDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = localCustomFieldDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = localCustomFieldDataSet.GetSchemaSerializable();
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
