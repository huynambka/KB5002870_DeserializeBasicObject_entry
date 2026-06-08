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
[XmlRoot("ASCubeSettingDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ASCubeSettingDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TypedDataset_ASCubeSettingRowChangeEventHandler(object sender, TypedDataset_ASCubeSettingRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TypedDataset_ASCubeSettingDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWADMIN_AS_DATABASE_UID;

		private DataColumn columnWADMIN_CUBE_BUILD;

		private DataColumn columnWADMIN_CUBE_OLAP_SERVER;

		private DataColumn columnWADMIN_CUBE_NAME;

		private DataColumn columnWADMIN_CUBE_DESCRIPTION;

		private DataColumn columnWADMIN_CUBE_DATE_RANGE;

		private DataColumn columnWADMIN_CUBE_DATE_RANGE_NEXT_NUM;

		private DataColumn columnWADMIN_CUBE_DATE_RANGE_NEXT_UNIT;

		private DataColumn columnWADMIN_CUBE_DATE_RANGE_PAST_NUM;

		private DataColumn columnWADMIN_CUBE_DATE_RANGE_PAST_UNIT;

		private DataColumn columnWADMIN_CUBE_DATE_RANGE_FROM;

		private DataColumn columnWADMIN_CUBE_DATE_RANGE_TO;

		private DataColumn columnWADMIN_CUBE_LOG_STATUS_TIMESTAMP;

		private DataColumn columnWADMIN_CUBE_LOG_STATUS;

		private DataColumn columnWADMIN_CUBE_LOG_STATUS_TEXT;

		private DataColumn columnWADMIN_RES_DATE_RANGE;

		private DataColumn columnWADMIN_RES_DATE_RANGE_NEXT_NUM;

		private DataColumn columnWADMIN_RES_DATE_RANGE_NEXT_UNIT;

		private DataColumn columnWADMIN_RES_DATE_RANGE_PAST_NUM;

		private DataColumn columnWADMIN_RES_DATE_RANGE_PAST_UNIT;

		private DataColumn columnWADMIN_RES_DATE_RANGE_FROM;

		private DataColumn columnWADMIN_RES_DATE_RANGE_TO;

		private DataColumn columnWADMIN_AUTO_LAST_RUN;

		private DataColumn columnWADMIN_UPDATE_RECUR;

		private DataColumn columnWADMIN_UPDATE_FREQ_EVERY;

		private DataColumn columnWADMIN_UPDATE_FREQ_UNIT;

		private DataColumn columnWADMIN_UPDATE_FREQ_START_DATE;

		private DataColumn columnWADMIN_UPDATE_FREQ_START_TIME;

		private DataColumn columnWADMIN_UPDATE_RES;

		private DataColumn columnWADMIN_UPDATE_CUBE;

		private DataColumn columnWADMIN_CUBE_EXTRANET_OLAP_SERVER;

		private DataColumn columnWADMIN_CUBE_BUILD_GUID;

		private DataColumn columnWADMIN_IS_DATABASE_ENABLED;

		private DataColumn columnWADMIN_IS_DATABASE_DEFAULT;

		private DataColumn columnWADMIN_IS_INACTIVETASKS_ENABLED;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnAS_DATABASE_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AS_DATABASE_UIDColumn => columnWADMIN_AS_DATABASE_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_BUILDColumn => columnWADMIN_CUBE_BUILD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_OLAP_SERVERColumn => columnWADMIN_CUBE_OLAP_SERVER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_NAMEColumn => columnWADMIN_CUBE_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_DESCRIPTIONColumn => columnWADMIN_CUBE_DESCRIPTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_DATE_RANGEColumn => columnWADMIN_CUBE_DATE_RANGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_DATE_RANGE_NEXT_NUMColumn => columnWADMIN_CUBE_DATE_RANGE_NEXT_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_DATE_RANGE_NEXT_UNITColumn => columnWADMIN_CUBE_DATE_RANGE_NEXT_UNIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_DATE_RANGE_PAST_NUMColumn => columnWADMIN_CUBE_DATE_RANGE_PAST_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_DATE_RANGE_PAST_UNITColumn => columnWADMIN_CUBE_DATE_RANGE_PAST_UNIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_DATE_RANGE_FROMColumn => columnWADMIN_CUBE_DATE_RANGE_FROM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_DATE_RANGE_TOColumn => columnWADMIN_CUBE_DATE_RANGE_TO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn => columnWADMIN_CUBE_LOG_STATUS_TIMESTAMP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_LOG_STATUSColumn => columnWADMIN_CUBE_LOG_STATUS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_LOG_STATUS_TEXTColumn => columnWADMIN_CUBE_LOG_STATUS_TEXT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RES_DATE_RANGEColumn => columnWADMIN_RES_DATE_RANGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RES_DATE_RANGE_NEXT_NUMColumn => columnWADMIN_RES_DATE_RANGE_NEXT_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RES_DATE_RANGE_NEXT_UNITColumn => columnWADMIN_RES_DATE_RANGE_NEXT_UNIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RES_DATE_RANGE_PAST_NUMColumn => columnWADMIN_RES_DATE_RANGE_PAST_NUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RES_DATE_RANGE_PAST_UNITColumn => columnWADMIN_RES_DATE_RANGE_PAST_UNIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RES_DATE_RANGE_FROMColumn => columnWADMIN_RES_DATE_RANGE_FROM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RES_DATE_RANGE_TOColumn => columnWADMIN_RES_DATE_RANGE_TO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AUTO_LAST_RUNColumn => columnWADMIN_AUTO_LAST_RUN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UPDATE_RECURColumn => columnWADMIN_UPDATE_RECUR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UPDATE_FREQ_EVERYColumn => columnWADMIN_UPDATE_FREQ_EVERY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UPDATE_FREQ_UNITColumn => columnWADMIN_UPDATE_FREQ_UNIT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UPDATE_FREQ_START_DATEColumn => columnWADMIN_UPDATE_FREQ_START_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UPDATE_FREQ_START_TIMEColumn => columnWADMIN_UPDATE_FREQ_START_TIME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UPDATE_RESColumn => columnWADMIN_UPDATE_RES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UPDATE_CUBEColumn => columnWADMIN_UPDATE_CUBE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn => columnWADMIN_CUBE_EXTRANET_OLAP_SERVER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CUBE_BUILD_GUIDColumn => columnWADMIN_CUBE_BUILD_GUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_DATABASE_ENABLEDColumn => columnWADMIN_IS_DATABASE_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_DATABASE_DEFAULTColumn => columnWADMIN_IS_DATABASE_DEFAULT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_INACTIVETASKS_ENABLEDColumn => columnWADMIN_IS_INACTIVETASKS_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AS_DATABASE_STATUSColumn => columnAS_DATABASE_STATUS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TypedDataset_ASCubeSettingRow this[int index] => (TypedDataset_ASCubeSettingRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TypedDataset_ASCubeSettingRowChangeEventHandler TypedDataset_ASCubeSettingRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TypedDataset_ASCubeSettingRowChangeEventHandler TypedDataset_ASCubeSettingRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TypedDataset_ASCubeSettingRowChangeEventHandler TypedDataset_ASCubeSettingRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TypedDataset_ASCubeSettingRowChangeEventHandler TypedDataset_ASCubeSettingRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TypedDataset_ASCubeSettingDataTable()
		{
			base.TableName = "TypedDataset_ASCubeSetting";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TypedDataset_ASCubeSettingDataTable(DataTable table)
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
		protected TypedDataset_ASCubeSettingDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTypedDataset_ASCubeSettingRow(TypedDataset_ASCubeSettingRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TypedDataset_ASCubeSettingRow AddTypedDataset_ASCubeSettingRow(Guid WADMIN_AS_DATABASE_UID, byte WADMIN_CUBE_BUILD, string WADMIN_CUBE_OLAP_SERVER, string WADMIN_CUBE_NAME, string WADMIN_CUBE_DESCRIPTION, int WADMIN_CUBE_DATE_RANGE, int WADMIN_CUBE_DATE_RANGE_NEXT_NUM, int WADMIN_CUBE_DATE_RANGE_NEXT_UNIT, int WADMIN_CUBE_DATE_RANGE_PAST_NUM, int WADMIN_CUBE_DATE_RANGE_PAST_UNIT, DateTime WADMIN_CUBE_DATE_RANGE_FROM, DateTime WADMIN_CUBE_DATE_RANGE_TO, DateTime WADMIN_CUBE_LOG_STATUS_TIMESTAMP, int WADMIN_CUBE_LOG_STATUS, string WADMIN_CUBE_LOG_STATUS_TEXT, int WADMIN_RES_DATE_RANGE, int WADMIN_RES_DATE_RANGE_NEXT_NUM, int WADMIN_RES_DATE_RANGE_NEXT_UNIT, int WADMIN_RES_DATE_RANGE_PAST_NUM, int WADMIN_RES_DATE_RANGE_PAST_UNIT, DateTime WADMIN_RES_DATE_RANGE_FROM, DateTime WADMIN_RES_DATE_RANGE_TO, DateTime WADMIN_AUTO_LAST_RUN, byte WADMIN_UPDATE_RECUR, int WADMIN_UPDATE_FREQ_EVERY, int WADMIN_UPDATE_FREQ_UNIT, DateTime WADMIN_UPDATE_FREQ_START_DATE, int WADMIN_UPDATE_FREQ_START_TIME, byte WADMIN_UPDATE_RES, byte WADMIN_UPDATE_CUBE, string WADMIN_CUBE_EXTRANET_OLAP_SERVER, Guid WADMIN_CUBE_BUILD_GUID, bool WADMIN_IS_DATABASE_ENABLED, bool WADMIN_IS_DATABASE_DEFAULT, bool WADMIN_IS_INACTIVETASKS_ENABLED, DateTime CREATED_DATE, DateTime MOD_DATE, int AS_DATABASE_STATUS)
		{
			TypedDataset_ASCubeSettingRow typedDataset_ASCubeSettingRow = (TypedDataset_ASCubeSettingRow)NewRow();
			object[] itemArray = new object[38]
			{
				WADMIN_AS_DATABASE_UID, WADMIN_CUBE_BUILD, WADMIN_CUBE_OLAP_SERVER, WADMIN_CUBE_NAME, WADMIN_CUBE_DESCRIPTION, WADMIN_CUBE_DATE_RANGE, WADMIN_CUBE_DATE_RANGE_NEXT_NUM, WADMIN_CUBE_DATE_RANGE_NEXT_UNIT, WADMIN_CUBE_DATE_RANGE_PAST_NUM, WADMIN_CUBE_DATE_RANGE_PAST_UNIT,
				WADMIN_CUBE_DATE_RANGE_FROM, WADMIN_CUBE_DATE_RANGE_TO, WADMIN_CUBE_LOG_STATUS_TIMESTAMP, WADMIN_CUBE_LOG_STATUS, WADMIN_CUBE_LOG_STATUS_TEXT, WADMIN_RES_DATE_RANGE, WADMIN_RES_DATE_RANGE_NEXT_NUM, WADMIN_RES_DATE_RANGE_NEXT_UNIT, WADMIN_RES_DATE_RANGE_PAST_NUM, WADMIN_RES_DATE_RANGE_PAST_UNIT,
				WADMIN_RES_DATE_RANGE_FROM, WADMIN_RES_DATE_RANGE_TO, WADMIN_AUTO_LAST_RUN, WADMIN_UPDATE_RECUR, WADMIN_UPDATE_FREQ_EVERY, WADMIN_UPDATE_FREQ_UNIT, WADMIN_UPDATE_FREQ_START_DATE, WADMIN_UPDATE_FREQ_START_TIME, WADMIN_UPDATE_RES, WADMIN_UPDATE_CUBE,
				WADMIN_CUBE_EXTRANET_OLAP_SERVER, WADMIN_CUBE_BUILD_GUID, WADMIN_IS_DATABASE_ENABLED, WADMIN_IS_DATABASE_DEFAULT, WADMIN_IS_INACTIVETASKS_ENABLED, CREATED_DATE, MOD_DATE, AS_DATABASE_STATUS
			};
			typedDataset_ASCubeSettingRow.ItemArray = itemArray;
			base.Rows.Add(typedDataset_ASCubeSettingRow);
			return typedDataset_ASCubeSettingRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TypedDataset_ASCubeSettingRow FindByWADMIN_AS_DATABASE_UID(Guid WADMIN_AS_DATABASE_UID)
		{
			return (TypedDataset_ASCubeSettingRow)base.Rows.Find(new object[1] { WADMIN_AS_DATABASE_UID });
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
			TypedDataset_ASCubeSettingDataTable typedDataset_ASCubeSettingDataTable = (TypedDataset_ASCubeSettingDataTable)base.Clone();
			typedDataset_ASCubeSettingDataTable.InitVars();
			return typedDataset_ASCubeSettingDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TypedDataset_ASCubeSettingDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWADMIN_AS_DATABASE_UID = base.Columns["WADMIN_AS_DATABASE_UID"];
			columnWADMIN_CUBE_BUILD = base.Columns["WADMIN_CUBE_BUILD"];
			columnWADMIN_CUBE_OLAP_SERVER = base.Columns["WADMIN_CUBE_OLAP_SERVER"];
			columnWADMIN_CUBE_NAME = base.Columns["WADMIN_CUBE_NAME"];
			columnWADMIN_CUBE_DESCRIPTION = base.Columns["WADMIN_CUBE_DESCRIPTION"];
			columnWADMIN_CUBE_DATE_RANGE = base.Columns["WADMIN_CUBE_DATE_RANGE"];
			columnWADMIN_CUBE_DATE_RANGE_NEXT_NUM = base.Columns["WADMIN_CUBE_DATE_RANGE_NEXT_NUM"];
			columnWADMIN_CUBE_DATE_RANGE_NEXT_UNIT = base.Columns["WADMIN_CUBE_DATE_RANGE_NEXT_UNIT"];
			columnWADMIN_CUBE_DATE_RANGE_PAST_NUM = base.Columns["WADMIN_CUBE_DATE_RANGE_PAST_NUM"];
			columnWADMIN_CUBE_DATE_RANGE_PAST_UNIT = base.Columns["WADMIN_CUBE_DATE_RANGE_PAST_UNIT"];
			columnWADMIN_CUBE_DATE_RANGE_FROM = base.Columns["WADMIN_CUBE_DATE_RANGE_FROM"];
			columnWADMIN_CUBE_DATE_RANGE_TO = base.Columns["WADMIN_CUBE_DATE_RANGE_TO"];
			columnWADMIN_CUBE_LOG_STATUS_TIMESTAMP = base.Columns["WADMIN_CUBE_LOG_STATUS_TIMESTAMP"];
			columnWADMIN_CUBE_LOG_STATUS = base.Columns["WADMIN_CUBE_LOG_STATUS"];
			columnWADMIN_CUBE_LOG_STATUS_TEXT = base.Columns["WADMIN_CUBE_LOG_STATUS_TEXT"];
			columnWADMIN_RES_DATE_RANGE = base.Columns["WADMIN_RES_DATE_RANGE"];
			columnWADMIN_RES_DATE_RANGE_NEXT_NUM = base.Columns["WADMIN_RES_DATE_RANGE_NEXT_NUM"];
			columnWADMIN_RES_DATE_RANGE_NEXT_UNIT = base.Columns["WADMIN_RES_DATE_RANGE_NEXT_UNIT"];
			columnWADMIN_RES_DATE_RANGE_PAST_NUM = base.Columns["WADMIN_RES_DATE_RANGE_PAST_NUM"];
			columnWADMIN_RES_DATE_RANGE_PAST_UNIT = base.Columns["WADMIN_RES_DATE_RANGE_PAST_UNIT"];
			columnWADMIN_RES_DATE_RANGE_FROM = base.Columns["WADMIN_RES_DATE_RANGE_FROM"];
			columnWADMIN_RES_DATE_RANGE_TO = base.Columns["WADMIN_RES_DATE_RANGE_TO"];
			columnWADMIN_AUTO_LAST_RUN = base.Columns["WADMIN_AUTO_LAST_RUN"];
			columnWADMIN_UPDATE_RECUR = base.Columns["WADMIN_UPDATE_RECUR"];
			columnWADMIN_UPDATE_FREQ_EVERY = base.Columns["WADMIN_UPDATE_FREQ_EVERY"];
			columnWADMIN_UPDATE_FREQ_UNIT = base.Columns["WADMIN_UPDATE_FREQ_UNIT"];
			columnWADMIN_UPDATE_FREQ_START_DATE = base.Columns["WADMIN_UPDATE_FREQ_START_DATE"];
			columnWADMIN_UPDATE_FREQ_START_TIME = base.Columns["WADMIN_UPDATE_FREQ_START_TIME"];
			columnWADMIN_UPDATE_RES = base.Columns["WADMIN_UPDATE_RES"];
			columnWADMIN_UPDATE_CUBE = base.Columns["WADMIN_UPDATE_CUBE"];
			columnWADMIN_CUBE_EXTRANET_OLAP_SERVER = base.Columns["WADMIN_CUBE_EXTRANET_OLAP_SERVER"];
			columnWADMIN_CUBE_BUILD_GUID = base.Columns["WADMIN_CUBE_BUILD_GUID"];
			columnWADMIN_IS_DATABASE_ENABLED = base.Columns["WADMIN_IS_DATABASE_ENABLED"];
			columnWADMIN_IS_DATABASE_DEFAULT = base.Columns["WADMIN_IS_DATABASE_DEFAULT"];
			columnWADMIN_IS_INACTIVETASKS_ENABLED = base.Columns["WADMIN_IS_INACTIVETASKS_ENABLED"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnAS_DATABASE_STATUS = base.Columns["AS_DATABASE_STATUS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWADMIN_AS_DATABASE_UID = new DataColumn("WADMIN_AS_DATABASE_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AS_DATABASE_UID);
			columnWADMIN_CUBE_BUILD = new DataColumn("WADMIN_CUBE_BUILD", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_BUILD);
			columnWADMIN_CUBE_OLAP_SERVER = new DataColumn("WADMIN_CUBE_OLAP_SERVER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_OLAP_SERVER);
			columnWADMIN_CUBE_NAME = new DataColumn("WADMIN_CUBE_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_NAME);
			columnWADMIN_CUBE_DESCRIPTION = new DataColumn("WADMIN_CUBE_DESCRIPTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_DESCRIPTION);
			columnWADMIN_CUBE_DATE_RANGE = new DataColumn("WADMIN_CUBE_DATE_RANGE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_DATE_RANGE);
			columnWADMIN_CUBE_DATE_RANGE_NEXT_NUM = new DataColumn("WADMIN_CUBE_DATE_RANGE_NEXT_NUM", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_DATE_RANGE_NEXT_NUM);
			columnWADMIN_CUBE_DATE_RANGE_NEXT_UNIT = new DataColumn("WADMIN_CUBE_DATE_RANGE_NEXT_UNIT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_DATE_RANGE_NEXT_UNIT);
			columnWADMIN_CUBE_DATE_RANGE_PAST_NUM = new DataColumn("WADMIN_CUBE_DATE_RANGE_PAST_NUM", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_DATE_RANGE_PAST_NUM);
			columnWADMIN_CUBE_DATE_RANGE_PAST_UNIT = new DataColumn("WADMIN_CUBE_DATE_RANGE_PAST_UNIT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_DATE_RANGE_PAST_UNIT);
			columnWADMIN_CUBE_DATE_RANGE_FROM = new DataColumn("WADMIN_CUBE_DATE_RANGE_FROM", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_DATE_RANGE_FROM);
			columnWADMIN_CUBE_DATE_RANGE_TO = new DataColumn("WADMIN_CUBE_DATE_RANGE_TO", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_DATE_RANGE_TO);
			columnWADMIN_CUBE_LOG_STATUS_TIMESTAMP = new DataColumn("WADMIN_CUBE_LOG_STATUS_TIMESTAMP", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_LOG_STATUS_TIMESTAMP);
			columnWADMIN_CUBE_LOG_STATUS = new DataColumn("WADMIN_CUBE_LOG_STATUS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_LOG_STATUS);
			columnWADMIN_CUBE_LOG_STATUS_TEXT = new DataColumn("WADMIN_CUBE_LOG_STATUS_TEXT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_LOG_STATUS_TEXT);
			columnWADMIN_RES_DATE_RANGE = new DataColumn("WADMIN_RES_DATE_RANGE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RES_DATE_RANGE);
			columnWADMIN_RES_DATE_RANGE_NEXT_NUM = new DataColumn("WADMIN_RES_DATE_RANGE_NEXT_NUM", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RES_DATE_RANGE_NEXT_NUM);
			columnWADMIN_RES_DATE_RANGE_NEXT_UNIT = new DataColumn("WADMIN_RES_DATE_RANGE_NEXT_UNIT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RES_DATE_RANGE_NEXT_UNIT);
			columnWADMIN_RES_DATE_RANGE_PAST_NUM = new DataColumn("WADMIN_RES_DATE_RANGE_PAST_NUM", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RES_DATE_RANGE_PAST_NUM);
			columnWADMIN_RES_DATE_RANGE_PAST_UNIT = new DataColumn("WADMIN_RES_DATE_RANGE_PAST_UNIT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RES_DATE_RANGE_PAST_UNIT);
			columnWADMIN_RES_DATE_RANGE_FROM = new DataColumn("WADMIN_RES_DATE_RANGE_FROM", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RES_DATE_RANGE_FROM);
			columnWADMIN_RES_DATE_RANGE_TO = new DataColumn("WADMIN_RES_DATE_RANGE_TO", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RES_DATE_RANGE_TO);
			columnWADMIN_AUTO_LAST_RUN = new DataColumn("WADMIN_AUTO_LAST_RUN", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AUTO_LAST_RUN);
			columnWADMIN_UPDATE_RECUR = new DataColumn("WADMIN_UPDATE_RECUR", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UPDATE_RECUR);
			columnWADMIN_UPDATE_FREQ_EVERY = new DataColumn("WADMIN_UPDATE_FREQ_EVERY", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UPDATE_FREQ_EVERY);
			columnWADMIN_UPDATE_FREQ_UNIT = new DataColumn("WADMIN_UPDATE_FREQ_UNIT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UPDATE_FREQ_UNIT);
			columnWADMIN_UPDATE_FREQ_START_DATE = new DataColumn("WADMIN_UPDATE_FREQ_START_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UPDATE_FREQ_START_DATE);
			columnWADMIN_UPDATE_FREQ_START_TIME = new DataColumn("WADMIN_UPDATE_FREQ_START_TIME", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UPDATE_FREQ_START_TIME);
			columnWADMIN_UPDATE_RES = new DataColumn("WADMIN_UPDATE_RES", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UPDATE_RES);
			columnWADMIN_UPDATE_CUBE = new DataColumn("WADMIN_UPDATE_CUBE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UPDATE_CUBE);
			columnWADMIN_CUBE_EXTRANET_OLAP_SERVER = new DataColumn("WADMIN_CUBE_EXTRANET_OLAP_SERVER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_EXTRANET_OLAP_SERVER);
			columnWADMIN_CUBE_BUILD_GUID = new DataColumn("WADMIN_CUBE_BUILD_GUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CUBE_BUILD_GUID);
			columnWADMIN_IS_DATABASE_ENABLED = new DataColumn("WADMIN_IS_DATABASE_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_DATABASE_ENABLED);
			columnWADMIN_IS_DATABASE_DEFAULT = new DataColumn("WADMIN_IS_DATABASE_DEFAULT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_DATABASE_DEFAULT);
			columnWADMIN_IS_INACTIVETASKS_ENABLED = new DataColumn("WADMIN_IS_INACTIVETASKS_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_INACTIVETASKS_ENABLED);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnAS_DATABASE_STATUS = new DataColumn("AS_DATABASE_STATUS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAS_DATABASE_STATUS);
			base.Constraints.Add(new UniqueConstraint("ASCubeSettingDataSetKey1", new DataColumn[1] { columnWADMIN_AS_DATABASE_UID }, isPrimaryKey: true));
			columnWADMIN_AS_DATABASE_UID.AllowDBNull = false;
			columnWADMIN_AS_DATABASE_UID.Unique = true;
			columnWADMIN_CUBE_BUILD.AllowDBNull = false;
			columnWADMIN_CUBE_OLAP_SERVER.AllowDBNull = false;
			columnWADMIN_CUBE_NAME.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_NEXT_NUM.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_NEXT_UNIT.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_PAST_NUM.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_PAST_UNIT.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_FROM.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_TO.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_NEXT_NUM.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_NEXT_UNIT.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_PAST_NUM.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_PAST_UNIT.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_FROM.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_TO.AllowDBNull = false;
			columnWADMIN_AUTO_LAST_RUN.AllowDBNull = false;
			columnWADMIN_UPDATE_RECUR.AllowDBNull = false;
			columnWADMIN_UPDATE_FREQ_EVERY.AllowDBNull = false;
			columnWADMIN_UPDATE_FREQ_UNIT.AllowDBNull = false;
			columnWADMIN_UPDATE_FREQ_START_DATE.AllowDBNull = false;
			columnWADMIN_UPDATE_FREQ_START_TIME.AllowDBNull = false;
			columnWADMIN_UPDATE_RES.AllowDBNull = false;
			columnWADMIN_UPDATE_CUBE.AllowDBNull = false;
			columnCREATED_DATE.AllowDBNull = false;
			columnAS_DATABASE_STATUS.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TypedDataset_ASCubeSettingRow NewTypedDataset_ASCubeSettingRow()
		{
			return (TypedDataset_ASCubeSettingRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TypedDataset_ASCubeSettingRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TypedDataset_ASCubeSettingRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TypedDataset_ASCubeSettingRowChanged != null)
			{
				this.TypedDataset_ASCubeSettingRowChanged(this, new TypedDataset_ASCubeSettingRowChangeEvent((TypedDataset_ASCubeSettingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TypedDataset_ASCubeSettingRowChanging != null)
			{
				this.TypedDataset_ASCubeSettingRowChanging(this, new TypedDataset_ASCubeSettingRowChangeEvent((TypedDataset_ASCubeSettingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TypedDataset_ASCubeSettingRowDeleted != null)
			{
				this.TypedDataset_ASCubeSettingRowDeleted(this, new TypedDataset_ASCubeSettingRowChangeEvent((TypedDataset_ASCubeSettingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TypedDataset_ASCubeSettingRowDeleting != null)
			{
				this.TypedDataset_ASCubeSettingRowDeleting(this, new TypedDataset_ASCubeSettingRowChangeEvent((TypedDataset_ASCubeSettingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTypedDataset_ASCubeSettingRow(TypedDataset_ASCubeSettingRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ASCubeSettingDataSet aSCubeSettingDataSet = new ASCubeSettingDataSet();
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
			xmlSchemaAttribute.FixedValue = aSCubeSettingDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TypedDataset_ASCubeSettingDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = aSCubeSettingDataSet.GetSchemaSerializable();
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

	public class TypedDataset_ASCubeSettingRow : DataRow
	{
		private TypedDataset_ASCubeSettingDataTable tableTypedDataset_ASCubeSetting;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_AS_DATABASE_UID
		{
			get
			{
				return (Guid)base[tableTypedDataset_ASCubeSetting.WADMIN_AS_DATABASE_UIDColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_AS_DATABASE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_CUBE_BUILD
		{
			get
			{
				return (byte)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_BUILDColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_BUILDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_CUBE_OLAP_SERVER
		{
			get
			{
				return (string)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_OLAP_SERVERColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_OLAP_SERVERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_CUBE_NAME
		{
			get
			{
				return (string)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_NAMEColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_CUBE_DESCRIPTION
		{
			get
			{
				try
				{
					return (string)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_DESCRIPTION' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGEColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE_NEXT_NUM
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_NEXT_NUMColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_NEXT_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE_NEXT_UNIT
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_NEXT_UNITColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_NEXT_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE_PAST_NUM
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_PAST_NUMColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_PAST_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE_PAST_UNIT
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_PAST_UNITColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_PAST_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_CUBE_DATE_RANGE_FROM
		{
			get
			{
				return (DateTime)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_FROMColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_FROMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_CUBE_DATE_RANGE_TO
		{
			get
			{
				return (DateTime)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_TOColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DATE_RANGE_TOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_CUBE_LOG_STATUS_TIMESTAMP
		{
			get
			{
				try
				{
					return (DateTime)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_LOG_STATUS_TIMESTAMP' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_LOG_STATUS
		{
			get
			{
				try
				{
					return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_LOG_STATUS' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_CUBE_LOG_STATUS_TEXT
		{
			get
			{
				try
				{
					return (string)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUS_TEXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_LOG_STATUS_TEXT' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUS_TEXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGEColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE_NEXT_NUM
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_NEXT_NUMColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_NEXT_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE_NEXT_UNIT
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_NEXT_UNITColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_NEXT_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE_PAST_NUM
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_PAST_NUMColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_PAST_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE_PAST_UNIT
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_PAST_UNITColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_PAST_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_RES_DATE_RANGE_FROM
		{
			get
			{
				return (DateTime)base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_FROMColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_FROMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_RES_DATE_RANGE_TO
		{
			get
			{
				return (DateTime)base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_TOColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_RES_DATE_RANGE_TOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_AUTO_LAST_RUN
		{
			get
			{
				return (DateTime)base[tableTypedDataset_ASCubeSetting.WADMIN_AUTO_LAST_RUNColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_AUTO_LAST_RUNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_UPDATE_RECUR
		{
			get
			{
				return (byte)base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_RECURColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_RECURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_UPDATE_FREQ_EVERY
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_FREQ_EVERYColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_FREQ_EVERYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_UPDATE_FREQ_UNIT
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_FREQ_UNITColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_FREQ_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_UPDATE_FREQ_START_DATE
		{
			get
			{
				return (DateTime)base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_FREQ_START_DATEColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_FREQ_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_UPDATE_FREQ_START_TIME
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_FREQ_START_TIMEColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_FREQ_START_TIMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_UPDATE_RES
		{
			get
			{
				return (byte)base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_RESColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_RESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_UPDATE_CUBE
		{
			get
			{
				return (byte)base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_CUBEColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_UPDATE_CUBEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_CUBE_EXTRANET_OLAP_SERVER
		{
			get
			{
				try
				{
					return (string)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_EXTRANET_OLAP_SERVER' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_CUBE_BUILD_GUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_BUILD_GUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_BUILD_GUID' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_BUILD_GUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_DATABASE_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableTypedDataset_ASCubeSetting.WADMIN_IS_DATABASE_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_DATABASE_ENABLED' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_IS_DATABASE_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_DATABASE_DEFAULT
		{
			get
			{
				try
				{
					return (bool)base[tableTypedDataset_ASCubeSetting.WADMIN_IS_DATABASE_DEFAULTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_DATABASE_DEFAULT' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_IS_DATABASE_DEFAULTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_INACTIVETASKS_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableTypedDataset_ASCubeSetting.WADMIN_IS_INACTIVETASKS_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_INACTIVETASKS_ENABLED' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.WADMIN_IS_INACTIVETASKS_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				return (DateTime)base[tableTypedDataset_ASCubeSetting.CREATED_DATEColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableTypedDataset_ASCubeSetting.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'TypedDataset_ASCubeSetting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AS_DATABASE_STATUS
		{
			get
			{
				return (int)base[tableTypedDataset_ASCubeSetting.AS_DATABASE_STATUSColumn];
			}
			set
			{
				base[tableTypedDataset_ASCubeSetting.AS_DATABASE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TypedDataset_ASCubeSettingRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTypedDataset_ASCubeSetting = (TypedDataset_ASCubeSettingDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_DESCRIPTIONNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_DESCRIPTIONNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_LOG_STATUS_TIMESTAMPNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_LOG_STATUS_TIMESTAMPNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_LOG_STATUSNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_LOG_STATUSNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_LOG_STATUS_TEXTNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUS_TEXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_LOG_STATUS_TEXTNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_LOG_STATUS_TEXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_EXTRANET_OLAP_SERVERNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_EXTRANET_OLAP_SERVERNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_BUILD_GUIDNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_CUBE_BUILD_GUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_BUILD_GUIDNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_CUBE_BUILD_GUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_DATABASE_ENABLEDNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_IS_DATABASE_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_DATABASE_ENABLEDNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_IS_DATABASE_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_DATABASE_DEFAULTNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_IS_DATABASE_DEFAULTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_DATABASE_DEFAULTNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_IS_DATABASE_DEFAULTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_INACTIVETASKS_ENABLEDNull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.WADMIN_IS_INACTIVETASKS_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_INACTIVETASKS_ENABLEDNull()
		{
			base[tableTypedDataset_ASCubeSetting.WADMIN_IS_INACTIVETASKS_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableTypedDataset_ASCubeSetting.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableTypedDataset_ASCubeSetting.MOD_DATEColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TypedDataset_ASCubeSettingRowChangeEvent : EventArgs
	{
		private TypedDataset_ASCubeSettingRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TypedDataset_ASCubeSettingRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TypedDataset_ASCubeSettingRowChangeEvent(TypedDataset_ASCubeSettingRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TypedDataset_ASCubeSettingDataTable tableTypedDataset_ASCubeSetting;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TypedDataset_ASCubeSettingDataTable TypedDataset_ASCubeSetting => tableTypedDataset_ASCubeSetting;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TypedDataset_ASCubeSetting, "WADMIN_RES_DATE_RANGE_NEXT_NUM", "WADMIN_UPDATE_RES", "WADMIN_CUBE_DATE_RANGE_FROM", "CREATED_DATE", "WADMIN_RES_DATE_RANGE", "WADMIN_UPDATE_FREQ_START_TIME", "WADMIN_CUBE_BUILD", "WADMIN_IS_DATABASE_ENABLED", "WADMIN_UPDATE_RECUR", "WADMIN_IS_INACTIVETASKS_ENABLED", "WADMIN_CUBE_BUILD_GUID", "WADMIN_RES_DATE_RANGE_NEXT_UNIT", "WADMIN_CUBE_DATE_RANGE_PAST_NUM", "WADMIN_CUBE_OLAP_SERVER", "WADMIN_AS_DATABASE_UID", "WADMIN_UPDATE_CUBE", "WADMIN_CUBE_DATE_RANGE_NEXT_NUM", "WADMIN_CUBE_DATE_RANGE", "MOD_DATE", "WADMIN_CUBE_NAME", "WADMIN_CUBE_EXTRANET_OLAP_SERVER", "WADMIN_CUBE_DATE_RANGE_NEXT_UNIT", "WADMIN_RES_DATE_RANGE_FROM", "WADMIN_CUBE_LOG_STATUS_TEXT", "WADMIN_UPDATE_FREQ_EVERY", "WADMIN_AUTO_LAST_RUN", "WADMIN_UPDATE_FREQ_UNIT", "WADMIN_CUBE_DATE_RANGE_TO", "WADMIN_RES_DATE_RANGE_TO", "AS_DATABASE_STATUS", "WADMIN_IS_DATABASE_DEFAULT", "WADMIN_CUBE_LOG_STATUS", "WADMIN_UPDATE_FREQ_START_DATE", "WADMIN_CUBE_DATE_RANGE_PAST_UNIT", "WADMIN_CUBE_DESCRIPTION", "WADMIN_CUBE_LOG_STATUS_TIMESTAMP", "WADMIN_RES_DATE_RANGE_PAST_UNIT", "WADMIN_RES_DATE_RANGE_PAST_NUM");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ASCubeSettingDataSet()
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
	protected ASCubeSettingDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["TypedDataset_ASCubeSetting"] != null)
			{
				base.Tables.Add(new TypedDataset_ASCubeSettingDataTable(dataSet.Tables["TypedDataset_ASCubeSetting"]));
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
		ASCubeSettingDataSet aSCubeSettingDataSet = (ASCubeSettingDataSet)base.Clone();
		aSCubeSettingDataSet.InitVars();
		aSCubeSettingDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return aSCubeSettingDataSet;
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
			if (dataSet.Tables["TypedDataset_ASCubeSetting"] != null)
			{
				base.Tables.Add(new TypedDataset_ASCubeSettingDataTable(dataSet.Tables["TypedDataset_ASCubeSetting"]));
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
		tableTypedDataset_ASCubeSetting = (TypedDataset_ASCubeSettingDataTable)base.Tables["TypedDataset_ASCubeSetting"];
		if (initTable && tableTypedDataset_ASCubeSetting != null)
		{
			tableTypedDataset_ASCubeSetting.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ASCubeSettingDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ASCubeSettingDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTypedDataset_ASCubeSetting = new TypedDataset_ASCubeSettingDataTable();
		base.Tables.Add(tableTypedDataset_ASCubeSetting);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTypedDataset_ASCubeSetting()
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
		ASCubeSettingDataSet aSCubeSettingDataSet = new ASCubeSettingDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = aSCubeSettingDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = aSCubeSettingDataSet.GetSchemaSerializable();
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
