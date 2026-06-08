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
[XmlRoot("CubeSettingsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class CubeSettingsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CubeSettingsRowChangeEventHandler(object sender, CubeSettingsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CubeFieldSettingsRowChangeEventHandler(object sender, CubeFieldSettingsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CalculatedMembersRowChangeEventHandler(object sender, CalculatedMembersRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DepartmentsRowChangeEventHandler(object sender, DepartmentsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class CubeSettingsDataTable : DataTable, IEnumerable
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
		public CubeSettingsRow this[int index] => (CubeSettingsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CubeSettingsRowChangeEventHandler CubeSettingsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CubeSettingsRowChangeEventHandler CubeSettingsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CubeSettingsRowChangeEventHandler CubeSettingsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CubeSettingsRowChangeEventHandler CubeSettingsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeSettingsDataTable()
		{
			base.TableName = "CubeSettings";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CubeSettingsDataTable(DataTable table)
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
		protected CubeSettingsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCubeSettingsRow(CubeSettingsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeSettingsRow AddCubeSettingsRow(Guid WADMIN_AS_DATABASE_UID, byte WADMIN_CUBE_BUILD, string WADMIN_CUBE_OLAP_SERVER, string WADMIN_CUBE_NAME, string WADMIN_CUBE_DESCRIPTION, int WADMIN_CUBE_DATE_RANGE, int WADMIN_CUBE_DATE_RANGE_NEXT_NUM, int WADMIN_CUBE_DATE_RANGE_NEXT_UNIT, int WADMIN_CUBE_DATE_RANGE_PAST_NUM, int WADMIN_CUBE_DATE_RANGE_PAST_UNIT, DateTime WADMIN_CUBE_DATE_RANGE_FROM, DateTime WADMIN_CUBE_DATE_RANGE_TO, DateTime WADMIN_CUBE_LOG_STATUS_TIMESTAMP, int WADMIN_CUBE_LOG_STATUS, string WADMIN_CUBE_LOG_STATUS_TEXT, int WADMIN_RES_DATE_RANGE, int WADMIN_RES_DATE_RANGE_NEXT_NUM, int WADMIN_RES_DATE_RANGE_NEXT_UNIT, int WADMIN_RES_DATE_RANGE_PAST_NUM, int WADMIN_RES_DATE_RANGE_PAST_UNIT, DateTime WADMIN_RES_DATE_RANGE_FROM, DateTime WADMIN_RES_DATE_RANGE_TO, DateTime WADMIN_AUTO_LAST_RUN, byte WADMIN_UPDATE_RECUR, int WADMIN_UPDATE_FREQ_EVERY, int WADMIN_UPDATE_FREQ_UNIT, DateTime WADMIN_UPDATE_FREQ_START_DATE, int WADMIN_UPDATE_FREQ_START_TIME, byte WADMIN_UPDATE_RES, byte WADMIN_UPDATE_CUBE, string WADMIN_CUBE_EXTRANET_OLAP_SERVER, bool WADMIN_IS_DATABASE_ENABLED, bool WADMIN_IS_DATABASE_DEFAULT, bool WADMIN_IS_INACTIVETASKS_ENABLED, DateTime CREATED_DATE, DateTime MOD_DATE, int AS_DATABASE_STATUS)
		{
			CubeSettingsRow cubeSettingsRow = (CubeSettingsRow)NewRow();
			object[] itemArray = new object[37]
			{
				WADMIN_AS_DATABASE_UID, WADMIN_CUBE_BUILD, WADMIN_CUBE_OLAP_SERVER, WADMIN_CUBE_NAME, WADMIN_CUBE_DESCRIPTION, WADMIN_CUBE_DATE_RANGE, WADMIN_CUBE_DATE_RANGE_NEXT_NUM, WADMIN_CUBE_DATE_RANGE_NEXT_UNIT, WADMIN_CUBE_DATE_RANGE_PAST_NUM, WADMIN_CUBE_DATE_RANGE_PAST_UNIT,
				WADMIN_CUBE_DATE_RANGE_FROM, WADMIN_CUBE_DATE_RANGE_TO, WADMIN_CUBE_LOG_STATUS_TIMESTAMP, WADMIN_CUBE_LOG_STATUS, WADMIN_CUBE_LOG_STATUS_TEXT, WADMIN_RES_DATE_RANGE, WADMIN_RES_DATE_RANGE_NEXT_NUM, WADMIN_RES_DATE_RANGE_NEXT_UNIT, WADMIN_RES_DATE_RANGE_PAST_NUM, WADMIN_RES_DATE_RANGE_PAST_UNIT,
				WADMIN_RES_DATE_RANGE_FROM, WADMIN_RES_DATE_RANGE_TO, WADMIN_AUTO_LAST_RUN, WADMIN_UPDATE_RECUR, WADMIN_UPDATE_FREQ_EVERY, WADMIN_UPDATE_FREQ_UNIT, WADMIN_UPDATE_FREQ_START_DATE, WADMIN_UPDATE_FREQ_START_TIME, WADMIN_UPDATE_RES, WADMIN_UPDATE_CUBE,
				WADMIN_CUBE_EXTRANET_OLAP_SERVER, WADMIN_IS_DATABASE_ENABLED, WADMIN_IS_DATABASE_DEFAULT, WADMIN_IS_INACTIVETASKS_ENABLED, CREATED_DATE, MOD_DATE, AS_DATABASE_STATUS
			};
			cubeSettingsRow.ItemArray = itemArray;
			base.Rows.Add(cubeSettingsRow);
			return cubeSettingsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeSettingsRow FindByWADMIN_AS_DATABASE_UID(Guid WADMIN_AS_DATABASE_UID)
		{
			return (CubeSettingsRow)base.Rows.Find(new object[1] { WADMIN_AS_DATABASE_UID });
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
			CubeSettingsDataTable cubeSettingsDataTable = (CubeSettingsDataTable)base.Clone();
			cubeSettingsDataTable.InitVars();
			return cubeSettingsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CubeSettingsDataTable();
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
			columnWADMIN_CUBE_BUILD.ReadOnly = true;
			columnWADMIN_CUBE_OLAP_SERVER.AllowDBNull = false;
			columnWADMIN_CUBE_NAME.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_NEXT_NUM.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_NEXT_UNIT.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_PAST_NUM.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_PAST_UNIT.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_FROM.AllowDBNull = false;
			columnWADMIN_CUBE_DATE_RANGE_TO.AllowDBNull = false;
			columnWADMIN_CUBE_LOG_STATUS_TIMESTAMP.ReadOnly = true;
			columnWADMIN_CUBE_LOG_STATUS.ReadOnly = true;
			columnWADMIN_CUBE_LOG_STATUS_TEXT.ReadOnly = true;
			columnWADMIN_RES_DATE_RANGE.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE.ReadOnly = true;
			columnWADMIN_RES_DATE_RANGE_NEXT_NUM.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_NEXT_NUM.ReadOnly = true;
			columnWADMIN_RES_DATE_RANGE_NEXT_UNIT.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_NEXT_UNIT.ReadOnly = true;
			columnWADMIN_RES_DATE_RANGE_PAST_NUM.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_PAST_NUM.ReadOnly = true;
			columnWADMIN_RES_DATE_RANGE_PAST_UNIT.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_PAST_UNIT.ReadOnly = true;
			columnWADMIN_RES_DATE_RANGE_FROM.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_FROM.ReadOnly = true;
			columnWADMIN_RES_DATE_RANGE_TO.AllowDBNull = false;
			columnWADMIN_RES_DATE_RANGE_TO.ReadOnly = true;
			columnWADMIN_AUTO_LAST_RUN.AllowDBNull = false;
			columnWADMIN_AUTO_LAST_RUN.ReadOnly = true;
			columnWADMIN_UPDATE_RECUR.AllowDBNull = false;
			columnWADMIN_UPDATE_FREQ_EVERY.AllowDBNull = false;
			columnWADMIN_UPDATE_FREQ_UNIT.AllowDBNull = false;
			columnWADMIN_UPDATE_FREQ_START_DATE.AllowDBNull = false;
			columnWADMIN_UPDATE_FREQ_START_TIME.AllowDBNull = false;
			columnWADMIN_UPDATE_RES.AllowDBNull = false;
			columnWADMIN_UPDATE_RES.ReadOnly = true;
			columnWADMIN_UPDATE_CUBE.AllowDBNull = false;
			columnWADMIN_UPDATE_CUBE.ReadOnly = true;
			columnCREATED_DATE.AllowDBNull = false;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
			columnAS_DATABASE_STATUS.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeSettingsRow NewCubeSettingsRow()
		{
			return (CubeSettingsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CubeSettingsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CubeSettingsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CubeSettingsRowChanged != null)
			{
				this.CubeSettingsRowChanged(this, new CubeSettingsRowChangeEvent((CubeSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CubeSettingsRowChanging != null)
			{
				this.CubeSettingsRowChanging(this, new CubeSettingsRowChangeEvent((CubeSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CubeSettingsRowDeleted != null)
			{
				this.CubeSettingsRowDeleted(this, new CubeSettingsRowChangeEvent((CubeSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CubeSettingsRowDeleting != null)
			{
				this.CubeSettingsRowDeleting(this, new CubeSettingsRowChangeEvent((CubeSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCubeSettingsRow(CubeSettingsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeSettingsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CubeSettingsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeSettingsDataSet.GetSchemaSerializable();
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
	public class CubeFieldSettingsDataTable : DataTable, IEnumerable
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

		private DataColumn columnEntityType;

		private DataColumn columnOlapRole;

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
		public DataColumn EntityTypeColumn => columnEntityType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OlapRoleColumn => columnOlapRole;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PRIMARY_ENT_TYPE_UIDColumn => columnPRIMARY_ENT_TYPE_UID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeFieldSettingsRow this[int index] => (CubeFieldSettingsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CubeFieldSettingsRowChangeEventHandler CubeFieldSettingsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CubeFieldSettingsRowChangeEventHandler CubeFieldSettingsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CubeFieldSettingsRowChangeEventHandler CubeFieldSettingsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CubeFieldSettingsRowChangeEventHandler CubeFieldSettingsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeFieldSettingsDataTable()
		{
			base.TableName = "CubeFieldSettings";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CubeFieldSettingsDataTable(DataTable table)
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
		protected CubeFieldSettingsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCubeFieldSettingsRow(CubeFieldSettingsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeFieldSettingsRow AddCubeFieldSettingsRow(Guid PROP_UID, int PROP_ID, Guid ENT_TYPE_UID, string ENT_NAME, string PROP_NAME, bool InCube, byte PROP_TYPE, bool IsIntrinsic, bool IsLookUp, byte EntityType, byte OlapRole, Guid PRIMARY_ENT_TYPE_UID)
		{
			CubeFieldSettingsRow cubeFieldSettingsRow = (CubeFieldSettingsRow)NewRow();
			object[] itemArray = new object[12]
			{
				PROP_UID, PROP_ID, ENT_TYPE_UID, ENT_NAME, PROP_NAME, InCube, PROP_TYPE, IsIntrinsic, IsLookUp, EntityType,
				OlapRole, PRIMARY_ENT_TYPE_UID
			};
			cubeFieldSettingsRow.ItemArray = itemArray;
			base.Rows.Add(cubeFieldSettingsRow);
			return cubeFieldSettingsRow;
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
			CubeFieldSettingsDataTable cubeFieldSettingsDataTable = (CubeFieldSettingsDataTable)base.Clone();
			cubeFieldSettingsDataTable.InitVars();
			return cubeFieldSettingsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CubeFieldSettingsDataTable();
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
			columnEntityType = base.Columns["EntityType"];
			columnOlapRole = base.Columns["OlapRole"];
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
			columnEntityType = new DataColumn("EntityType", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnEntityType);
			columnOlapRole = new DataColumn("OlapRole", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnOlapRole);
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
		public CubeFieldSettingsRow NewCubeFieldSettingsRow()
		{
			return (CubeFieldSettingsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CubeFieldSettingsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CubeFieldSettingsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CubeFieldSettingsRowChanged != null)
			{
				this.CubeFieldSettingsRowChanged(this, new CubeFieldSettingsRowChangeEvent((CubeFieldSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CubeFieldSettingsRowChanging != null)
			{
				this.CubeFieldSettingsRowChanging(this, new CubeFieldSettingsRowChangeEvent((CubeFieldSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CubeFieldSettingsRowDeleted != null)
			{
				this.CubeFieldSettingsRowDeleted(this, new CubeFieldSettingsRowChangeEvent((CubeFieldSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CubeFieldSettingsRowDeleting != null)
			{
				this.CubeFieldSettingsRowDeleting(this, new CubeFieldSettingsRowChangeEvent((CubeFieldSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCubeFieldSettingsRow(CubeFieldSettingsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeSettingsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CubeFieldSettingsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeSettingsDataSet.GetSchemaSerializable();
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
	public class CalculatedMembersDataTable : DataTable, IEnumerable
	{
		private DataColumn columnUID;

		private DataColumn columnCubeID;

		private DataColumn columnMemberName;

		private DataColumn columnMemberDefinition;

		private DataColumn columnIsEnabled;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn UIDColumn => columnUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CubeIDColumn => columnCubeID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemberNameColumn => columnMemberName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemberDefinitionColumn => columnMemberDefinition;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsEnabledColumn => columnIsEnabled;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalculatedMembersRow this[int index] => (CalculatedMembersRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalculatedMembersRowChangeEventHandler CalculatedMembersRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalculatedMembersRowChangeEventHandler CalculatedMembersRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalculatedMembersRowChangeEventHandler CalculatedMembersRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalculatedMembersRowChangeEventHandler CalculatedMembersRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalculatedMembersDataTable()
		{
			base.TableName = "CalculatedMembers";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalculatedMembersDataTable(DataTable table)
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
		protected CalculatedMembersDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCalculatedMembersRow(CalculatedMembersRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalculatedMembersRow AddCalculatedMembersRow(Guid UID, int CubeID, string MemberName, string MemberDefinition, bool IsEnabled)
		{
			CalculatedMembersRow calculatedMembersRow = (CalculatedMembersRow)NewRow();
			object[] itemArray = new object[5] { UID, CubeID, MemberName, MemberDefinition, IsEnabled };
			calculatedMembersRow.ItemArray = itemArray;
			base.Rows.Add(calculatedMembersRow);
			return calculatedMembersRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalculatedMembersRow FindByUID(Guid UID)
		{
			return (CalculatedMembersRow)base.Rows.Find(new object[1] { UID });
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
			CalculatedMembersDataTable calculatedMembersDataTable = (CalculatedMembersDataTable)base.Clone();
			calculatedMembersDataTable.InitVars();
			return calculatedMembersDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CalculatedMembersDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnUID = base.Columns["UID"];
			columnCubeID = base.Columns["CubeID"];
			columnMemberName = base.Columns["MemberName"];
			columnMemberDefinition = base.Columns["MemberDefinition"];
			columnIsEnabled = base.Columns["IsEnabled"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnUID = new DataColumn("UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnUID);
			columnCubeID = new DataColumn("CubeID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCubeID);
			columnMemberName = new DataColumn("MemberName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemberName);
			columnMemberDefinition = new DataColumn("MemberDefinition", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemberDefinition);
			columnIsEnabled = new DataColumn("IsEnabled", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsEnabled);
			base.Constraints.Add(new UniqueConstraint("CubeCalculatedMemberDataSetKey1", new DataColumn[1] { columnUID }, isPrimaryKey: true));
			columnUID.AllowDBNull = false;
			columnUID.Unique = true;
			columnCubeID.AllowDBNull = false;
			columnMemberName.AllowDBNull = false;
			columnMemberDefinition.AllowDBNull = false;
			columnIsEnabled.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalculatedMembersRow NewCalculatedMembersRow()
		{
			return (CalculatedMembersRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CalculatedMembersRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CalculatedMembersRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CalculatedMembersRowChanged != null)
			{
				this.CalculatedMembersRowChanged(this, new CalculatedMembersRowChangeEvent((CalculatedMembersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CalculatedMembersRowChanging != null)
			{
				this.CalculatedMembersRowChanging(this, new CalculatedMembersRowChangeEvent((CalculatedMembersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CalculatedMembersRowDeleted != null)
			{
				this.CalculatedMembersRowDeleted(this, new CalculatedMembersRowChangeEvent((CalculatedMembersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CalculatedMembersRowDeleting != null)
			{
				this.CalculatedMembersRowDeleting(this, new CalculatedMembersRowChangeEvent((CalculatedMembersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCalculatedMembersRow(CalculatedMembersRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeSettingsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CalculatedMembersDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeSettingsDataSet.GetSchemaSerializable();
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
	public class DepartmentsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_PROP_UID;

		private DataColumn columnDEPARTMENT_CF_UID;

		private DataColumn columnIsSelected;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_PROP_UIDColumn => columnCUSTOM_FIELD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DEPARTMENT_CF_UIDColumn => columnDEPARTMENT_CF_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsSelectedColumn => columnIsSelected;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRow this[int index] => (DepartmentsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DepartmentsRowChangeEventHandler DepartmentsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DepartmentsRowChangeEventHandler DepartmentsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DepartmentsRowChangeEventHandler DepartmentsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event DepartmentsRowChangeEventHandler DepartmentsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsDataTable()
		{
			base.TableName = "Departments";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DepartmentsDataTable(DataTable table)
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
		protected DepartmentsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDepartmentsRow(DepartmentsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRow AddDepartmentsRow(Guid CUSTOM_FIELD_PROP_UID, Guid DEPARTMENT_CF_UID, bool IsSelected)
		{
			DepartmentsRow departmentsRow = (DepartmentsRow)NewRow();
			object[] itemArray = new object[3] { CUSTOM_FIELD_PROP_UID, DEPARTMENT_CF_UID, IsSelected };
			departmentsRow.ItemArray = itemArray;
			base.Rows.Add(departmentsRow);
			return departmentsRow;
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
			DepartmentsDataTable departmentsDataTable = (DepartmentsDataTable)base.Clone();
			departmentsDataTable.InitVars();
			return departmentsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DepartmentsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_PROP_UID = base.Columns["CUSTOM_FIELD_PROP_UID"];
			columnDEPARTMENT_CF_UID = base.Columns["DEPARTMENT_CF_UID"];
			columnIsSelected = base.Columns["IsSelected"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCUSTOM_FIELD_PROP_UID = new DataColumn("CUSTOM_FIELD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_PROP_UID);
			columnDEPARTMENT_CF_UID = new DataColumn("DEPARTMENT_CF_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnDEPARTMENT_CF_UID);
			columnIsSelected = new DataColumn("IsSelected", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnIsSelected);
			columnCUSTOM_FIELD_PROP_UID.AllowDBNull = false;
			columnDEPARTMENT_CF_UID.AllowDBNull = false;
			columnIsSelected.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRow NewDepartmentsRow()
		{
			return (DepartmentsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DepartmentsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(DepartmentsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.DepartmentsRowChanged != null)
			{
				this.DepartmentsRowChanged(this, new DepartmentsRowChangeEvent((DepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.DepartmentsRowChanging != null)
			{
				this.DepartmentsRowChanging(this, new DepartmentsRowChangeEvent((DepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.DepartmentsRowDeleted != null)
			{
				this.DepartmentsRowDeleted(this, new DepartmentsRowChangeEvent((DepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.DepartmentsRowDeleting != null)
			{
				this.DepartmentsRowDeleting(this, new DepartmentsRowChangeEvent((DepartmentsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDepartmentsRow(DepartmentsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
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
			xmlSchemaAttribute.FixedValue = cubeSettingsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DepartmentsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = cubeSettingsDataSet.GetSchemaSerializable();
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

	public class CubeSettingsRow : DataRow
	{
		private CubeSettingsDataTable tableCubeSettings;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_AS_DATABASE_UID
		{
			get
			{
				return (Guid)base[tableCubeSettings.WADMIN_AS_DATABASE_UIDColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_AS_DATABASE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_CUBE_BUILD
		{
			get
			{
				return (byte)base[tableCubeSettings.WADMIN_CUBE_BUILDColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_BUILDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_CUBE_OLAP_SERVER
		{
			get
			{
				return (string)base[tableCubeSettings.WADMIN_CUBE_OLAP_SERVERColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_OLAP_SERVERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_CUBE_NAME
		{
			get
			{
				return (string)base[tableCubeSettings.WADMIN_CUBE_NAMEColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_NAMEColumn] = value;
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
					return (string)base[tableCubeSettings.WADMIN_CUBE_DESCRIPTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_DESCRIPTION' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_DESCRIPTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_CUBE_DATE_RANGEColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_DATE_RANGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE_NEXT_NUM
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_NEXT_NUMColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_NEXT_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE_NEXT_UNIT
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_NEXT_UNITColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_NEXT_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE_PAST_NUM
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_PAST_NUMColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_PAST_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CUBE_DATE_RANGE_PAST_UNIT
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_PAST_UNITColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_PAST_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_CUBE_DATE_RANGE_FROM
		{
			get
			{
				return (DateTime)base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_FROMColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_FROMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_CUBE_DATE_RANGE_TO
		{
			get
			{
				return (DateTime)base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_TOColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_DATE_RANGE_TOColumn] = value;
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
					return (DateTime)base[tableCubeSettings.WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_LOG_STATUS_TIMESTAMP' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn] = value;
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
					return (int)base[tableCubeSettings.WADMIN_CUBE_LOG_STATUSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_LOG_STATUS' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_LOG_STATUSColumn] = value;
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
					return (string)base[tableCubeSettings.WADMIN_CUBE_LOG_STATUS_TEXTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_LOG_STATUS_TEXT' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_LOG_STATUS_TEXTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_RES_DATE_RANGEColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_RES_DATE_RANGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE_NEXT_NUM
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_RES_DATE_RANGE_NEXT_NUMColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_RES_DATE_RANGE_NEXT_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE_NEXT_UNIT
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_RES_DATE_RANGE_NEXT_UNITColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_RES_DATE_RANGE_NEXT_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE_PAST_NUM
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_RES_DATE_RANGE_PAST_NUMColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_RES_DATE_RANGE_PAST_NUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RES_DATE_RANGE_PAST_UNIT
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_RES_DATE_RANGE_PAST_UNITColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_RES_DATE_RANGE_PAST_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_RES_DATE_RANGE_FROM
		{
			get
			{
				return (DateTime)base[tableCubeSettings.WADMIN_RES_DATE_RANGE_FROMColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_RES_DATE_RANGE_FROMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_RES_DATE_RANGE_TO
		{
			get
			{
				return (DateTime)base[tableCubeSettings.WADMIN_RES_DATE_RANGE_TOColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_RES_DATE_RANGE_TOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_AUTO_LAST_RUN
		{
			get
			{
				return (DateTime)base[tableCubeSettings.WADMIN_AUTO_LAST_RUNColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_AUTO_LAST_RUNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_UPDATE_RECUR
		{
			get
			{
				return (byte)base[tableCubeSettings.WADMIN_UPDATE_RECURColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_UPDATE_RECURColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_UPDATE_FREQ_EVERY
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_UPDATE_FREQ_EVERYColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_UPDATE_FREQ_EVERYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_UPDATE_FREQ_UNIT
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_UPDATE_FREQ_UNITColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_UPDATE_FREQ_UNITColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_UPDATE_FREQ_START_DATE
		{
			get
			{
				return (DateTime)base[tableCubeSettings.WADMIN_UPDATE_FREQ_START_DATEColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_UPDATE_FREQ_START_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_UPDATE_FREQ_START_TIME
		{
			get
			{
				return (int)base[tableCubeSettings.WADMIN_UPDATE_FREQ_START_TIMEColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_UPDATE_FREQ_START_TIMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_UPDATE_RES
		{
			get
			{
				return (byte)base[tableCubeSettings.WADMIN_UPDATE_RESColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_UPDATE_RESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_UPDATE_CUBE
		{
			get
			{
				return (byte)base[tableCubeSettings.WADMIN_UPDATE_CUBEColumn];
			}
			set
			{
				base[tableCubeSettings.WADMIN_UPDATE_CUBEColumn] = value;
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
					return (string)base[tableCubeSettings.WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CUBE_EXTRANET_OLAP_SERVER' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn] = value;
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
					return (bool)base[tableCubeSettings.WADMIN_IS_DATABASE_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_DATABASE_ENABLED' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.WADMIN_IS_DATABASE_ENABLEDColumn] = value;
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
					return (bool)base[tableCubeSettings.WADMIN_IS_DATABASE_DEFAULTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_DATABASE_DEFAULT' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.WADMIN_IS_DATABASE_DEFAULTColumn] = value;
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
					return (bool)base[tableCubeSettings.WADMIN_IS_INACTIVETASKS_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_INACTIVETASKS_ENABLED' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.WADMIN_IS_INACTIVETASKS_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				return (DateTime)base[tableCubeSettings.CREATED_DATEColumn];
			}
			set
			{
				base[tableCubeSettings.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableCubeSettings.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'CubeSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeSettings.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AS_DATABASE_STATUS
		{
			get
			{
				return (int)base[tableCubeSettings.AS_DATABASE_STATUSColumn];
			}
			set
			{
				base[tableCubeSettings.AS_DATABASE_STATUSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CubeSettingsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCubeSettings = (CubeSettingsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_DESCRIPTIONNull()
		{
			return IsNull(tableCubeSettings.WADMIN_CUBE_DESCRIPTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_DESCRIPTIONNull()
		{
			base[tableCubeSettings.WADMIN_CUBE_DESCRIPTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_LOG_STATUS_TIMESTAMPNull()
		{
			return IsNull(tableCubeSettings.WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_LOG_STATUS_TIMESTAMPNull()
		{
			base[tableCubeSettings.WADMIN_CUBE_LOG_STATUS_TIMESTAMPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_LOG_STATUSNull()
		{
			return IsNull(tableCubeSettings.WADMIN_CUBE_LOG_STATUSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_LOG_STATUSNull()
		{
			base[tableCubeSettings.WADMIN_CUBE_LOG_STATUSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_LOG_STATUS_TEXTNull()
		{
			return IsNull(tableCubeSettings.WADMIN_CUBE_LOG_STATUS_TEXTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_LOG_STATUS_TEXTNull()
		{
			base[tableCubeSettings.WADMIN_CUBE_LOG_STATUS_TEXTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CUBE_EXTRANET_OLAP_SERVERNull()
		{
			return IsNull(tableCubeSettings.WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CUBE_EXTRANET_OLAP_SERVERNull()
		{
			base[tableCubeSettings.WADMIN_CUBE_EXTRANET_OLAP_SERVERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_DATABASE_ENABLEDNull()
		{
			return IsNull(tableCubeSettings.WADMIN_IS_DATABASE_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_DATABASE_ENABLEDNull()
		{
			base[tableCubeSettings.WADMIN_IS_DATABASE_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_DATABASE_DEFAULTNull()
		{
			return IsNull(tableCubeSettings.WADMIN_IS_DATABASE_DEFAULTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_DATABASE_DEFAULTNull()
		{
			base[tableCubeSettings.WADMIN_IS_DATABASE_DEFAULTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_INACTIVETASKS_ENABLEDNull()
		{
			return IsNull(tableCubeSettings.WADMIN_IS_INACTIVETASKS_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_INACTIVETASKS_ENABLEDNull()
		{
			base[tableCubeSettings.WADMIN_IS_INACTIVETASKS_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableCubeSettings.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableCubeSettings.MOD_DATEColumn] = Convert.DBNull;
		}
	}

	public class CubeFieldSettingsRow : DataRow
	{
		private CubeFieldSettingsDataTable tableCubeFieldSettings;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PROP_UID
		{
			get
			{
				return (Guid)base[tableCubeFieldSettings.PROP_UIDColumn];
			}
			set
			{
				base[tableCubeFieldSettings.PROP_UIDColumn] = value;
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
					return (int)base[tableCubeFieldSettings.PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_ID' in table 'CubeFieldSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeFieldSettings.PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableCubeFieldSettings.ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableCubeFieldSettings.ENT_TYPE_UIDColumn] = value;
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
					return (string)base[tableCubeFieldSettings.ENT_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ENT_NAME' in table 'CubeFieldSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeFieldSettings.ENT_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PROP_NAME
		{
			get
			{
				return (string)base[tableCubeFieldSettings.PROP_NAMEColumn];
			}
			set
			{
				base[tableCubeFieldSettings.PROP_NAMEColumn] = value;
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
					return (bool)base[tableCubeFieldSettings.InCubeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'InCube' in table 'CubeFieldSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeFieldSettings.InCubeColumn] = value;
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
					return (byte)base[tableCubeFieldSettings.PROP_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PROP_TYPE' in table 'CubeFieldSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeFieldSettings.PROP_TYPEColumn] = value;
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
					return (bool)base[tableCubeFieldSettings.IsIntrinsicColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsIntrinsic' in table 'CubeFieldSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeFieldSettings.IsIntrinsicColumn] = value;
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
					return (bool)base[tableCubeFieldSettings.IsLookUpColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'IsLookUp' in table 'CubeFieldSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeFieldSettings.IsLookUpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte EntityType
		{
			get
			{
				try
				{
					return (byte)base[tableCubeFieldSettings.EntityTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EntityType' in table 'CubeFieldSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeFieldSettings.EntityTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte OlapRole
		{
			get
			{
				try
				{
					return (byte)base[tableCubeFieldSettings.OlapRoleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OlapRole' in table 'CubeFieldSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCubeFieldSettings.OlapRoleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PRIMARY_ENT_TYPE_UID
		{
			get
			{
				return (Guid)base[tableCubeFieldSettings.PRIMARY_ENT_TYPE_UIDColumn];
			}
			set
			{
				base[tableCubeFieldSettings.PRIMARY_ENT_TYPE_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CubeFieldSettingsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCubeFieldSettings = (CubeFieldSettingsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_IDNull()
		{
			return IsNull(tableCubeFieldSettings.PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_IDNull()
		{
			base[tableCubeFieldSettings.PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENT_NAMENull()
		{
			return IsNull(tableCubeFieldSettings.ENT_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetENT_NAMENull()
		{
			base[tableCubeFieldSettings.ENT_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInCubeNull()
		{
			return IsNull(tableCubeFieldSettings.InCubeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInCubeNull()
		{
			base[tableCubeFieldSettings.InCubeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPROP_TYPENull()
		{
			return IsNull(tableCubeFieldSettings.PROP_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPROP_TYPENull()
		{
			base[tableCubeFieldSettings.PROP_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsIntrinsicNull()
		{
			return IsNull(tableCubeFieldSettings.IsIntrinsicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsIntrinsicNull()
		{
			base[tableCubeFieldSettings.IsIntrinsicColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsLookUpNull()
		{
			return IsNull(tableCubeFieldSettings.IsLookUpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsLookUpNull()
		{
			base[tableCubeFieldSettings.IsLookUpColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEntityTypeNull()
		{
			return IsNull(tableCubeFieldSettings.EntityTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEntityTypeNull()
		{
			base[tableCubeFieldSettings.EntityTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOlapRoleNull()
		{
			return IsNull(tableCubeFieldSettings.OlapRoleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOlapRoleNull()
		{
			base[tableCubeFieldSettings.OlapRoleColumn] = Convert.DBNull;
		}
	}

	public class CalculatedMembersRow : DataRow
	{
		private CalculatedMembersDataTable tableCalculatedMembers;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid UID
		{
			get
			{
				return (Guid)base[tableCalculatedMembers.UIDColumn];
			}
			set
			{
				base[tableCalculatedMembers.UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CubeID
		{
			get
			{
				return (int)base[tableCalculatedMembers.CubeIDColumn];
			}
			set
			{
				base[tableCalculatedMembers.CubeIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemberName
		{
			get
			{
				return (string)base[tableCalculatedMembers.MemberNameColumn];
			}
			set
			{
				base[tableCalculatedMembers.MemberNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemberDefinition
		{
			get
			{
				return (string)base[tableCalculatedMembers.MemberDefinitionColumn];
			}
			set
			{
				base[tableCalculatedMembers.MemberDefinitionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEnabled
		{
			get
			{
				return (bool)base[tableCalculatedMembers.IsEnabledColumn];
			}
			set
			{
				base[tableCalculatedMembers.IsEnabledColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalculatedMembersRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCalculatedMembers = (CalculatedMembersDataTable)base.Table;
		}
	}

	public class DepartmentsRow : DataRow
	{
		private DepartmentsDataTable tableDepartments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_PROP_UID
		{
			get
			{
				return (Guid)base[tableDepartments.CUSTOM_FIELD_PROP_UIDColumn];
			}
			set
			{
				base[tableDepartments.CUSTOM_FIELD_PROP_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid DEPARTMENT_CF_UID
		{
			get
			{
				return (Guid)base[tableDepartments.DEPARTMENT_CF_UIDColumn];
			}
			set
			{
				base[tableDepartments.DEPARTMENT_CF_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSelected
		{
			get
			{
				return (bool)base[tableDepartments.IsSelectedColumn];
			}
			set
			{
				base[tableDepartments.IsSelectedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DepartmentsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDepartments = (DepartmentsDataTable)base.Table;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CubeSettingsRowChangeEvent : EventArgs
	{
		private CubeSettingsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeSettingsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeSettingsRowChangeEvent(CubeSettingsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CubeFieldSettingsRowChangeEvent : EventArgs
	{
		private CubeFieldSettingsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeFieldSettingsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CubeFieldSettingsRowChangeEvent(CubeFieldSettingsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CalculatedMembersRowChangeEvent : EventArgs
	{
		private CalculatedMembersRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalculatedMembersRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalculatedMembersRowChangeEvent(CalculatedMembersRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DepartmentsRowChangeEvent : EventArgs
	{
		private DepartmentsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DepartmentsRowChangeEvent(DepartmentsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private CubeSettingsDataTable tableCubeSettings;

	private CubeFieldSettingsDataTable tableCubeFieldSettings;

	private CalculatedMembersDataTable tableCalculatedMembers;

	private DepartmentsDataTable tableDepartments;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CubeSettingsDataTable CubeSettings => tableCubeSettings;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CubeFieldSettingsDataTable CubeFieldSettings => tableCubeFieldSettings;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CalculatedMembersDataTable CalculatedMembers => tableCalculatedMembers;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DepartmentsDataTable Departments => tableDepartments;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Departments, "DEPARTMENT_CF_UID", "IsSelected", "CUSTOM_FIELD_PROP_UID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CalculatedMembers, "MemberDefinition", "UID", "MemberName", "IsEnabled", "CubeID");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CubeFieldSettings, "IsIntrinsic", "ENT_TYPE_UID", "PROP_UID", "IsLookUp", "PROP_ID", "InCube", "PRIMARY_ENT_TYPE_UID", "PROP_TYPE", "ENT_NAME", "OlapRole", "EntityType", "PROP_NAME");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CubeSettings, "WADMIN_RES_DATE_RANGE_NEXT_NUM", "WADMIN_UPDATE_RES", "WADMIN_CUBE_DATE_RANGE_FROM", "CREATED_DATE", "WADMIN_RES_DATE_RANGE", "WADMIN_UPDATE_FREQ_START_TIME", "WADMIN_CUBE_BUILD", "WADMIN_IS_DATABASE_ENABLED", "WADMIN_UPDATE_RECUR", "WADMIN_IS_INACTIVETASKS_ENABLED", "WADMIN_RES_DATE_RANGE_NEXT_UNIT", "WADMIN_CUBE_DATE_RANGE_PAST_NUM", "WADMIN_CUBE_OLAP_SERVER", "WADMIN_AS_DATABASE_UID", "WADMIN_UPDATE_CUBE", "WADMIN_CUBE_DATE_RANGE_NEXT_NUM", "WADMIN_CUBE_DATE_RANGE", "MOD_DATE", "WADMIN_CUBE_NAME", "WADMIN_CUBE_EXTRANET_OLAP_SERVER", "WADMIN_CUBE_DATE_RANGE_NEXT_UNIT", "WADMIN_RES_DATE_RANGE_FROM", "WADMIN_CUBE_LOG_STATUS_TEXT", "WADMIN_UPDATE_FREQ_EVERY", "WADMIN_AUTO_LAST_RUN", "WADMIN_UPDATE_FREQ_UNIT", "WADMIN_CUBE_DATE_RANGE_TO", "WADMIN_RES_DATE_RANGE_TO", "AS_DATABASE_STATUS", "WADMIN_IS_DATABASE_DEFAULT", "WADMIN_CUBE_LOG_STATUS", "WADMIN_UPDATE_FREQ_START_DATE", "WADMIN_CUBE_DATE_RANGE_PAST_UNIT", "WADMIN_CUBE_DESCRIPTION", "WADMIN_CUBE_LOG_STATUS_TIMESTAMP", "WADMIN_RES_DATE_RANGE_PAST_UNIT", "WADMIN_RES_DATE_RANGE_PAST_NUM");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CubeSettingsDataSet()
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
	protected CubeSettingsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["CubeSettings"] != null)
			{
				base.Tables.Add(new CubeSettingsDataTable(dataSet.Tables["CubeSettings"]));
			}
			if (dataSet.Tables["CubeFieldSettings"] != null)
			{
				base.Tables.Add(new CubeFieldSettingsDataTable(dataSet.Tables["CubeFieldSettings"]));
			}
			if (dataSet.Tables["CalculatedMembers"] != null)
			{
				base.Tables.Add(new CalculatedMembersDataTable(dataSet.Tables["CalculatedMembers"]));
			}
			if (dataSet.Tables["Departments"] != null)
			{
				base.Tables.Add(new DepartmentsDataTable(dataSet.Tables["Departments"]));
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
		CubeSettingsDataSet cubeSettingsDataSet = (CubeSettingsDataSet)base.Clone();
		cubeSettingsDataSet.InitVars();
		cubeSettingsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return cubeSettingsDataSet;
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
			if (dataSet.Tables["CubeSettings"] != null)
			{
				base.Tables.Add(new CubeSettingsDataTable(dataSet.Tables["CubeSettings"]));
			}
			if (dataSet.Tables["CubeFieldSettings"] != null)
			{
				base.Tables.Add(new CubeFieldSettingsDataTable(dataSet.Tables["CubeFieldSettings"]));
			}
			if (dataSet.Tables["CalculatedMembers"] != null)
			{
				base.Tables.Add(new CalculatedMembersDataTable(dataSet.Tables["CalculatedMembers"]));
			}
			if (dataSet.Tables["Departments"] != null)
			{
				base.Tables.Add(new DepartmentsDataTable(dataSet.Tables["Departments"]));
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
		tableCubeSettings = (CubeSettingsDataTable)base.Tables["CubeSettings"];
		if (initTable && tableCubeSettings != null)
		{
			tableCubeSettings.InitVars();
		}
		tableCubeFieldSettings = (CubeFieldSettingsDataTable)base.Tables["CubeFieldSettings"];
		if (initTable && tableCubeFieldSettings != null)
		{
			tableCubeFieldSettings.InitVars();
		}
		tableCalculatedMembers = (CalculatedMembersDataTable)base.Tables["CalculatedMembers"];
		if (initTable && tableCalculatedMembers != null)
		{
			tableCalculatedMembers.InitVars();
		}
		tableDepartments = (DepartmentsDataTable)base.Tables["Departments"];
		if (initTable && tableDepartments != null)
		{
			tableDepartments.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "CubeSettingsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CubeSettingsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableCubeSettings = new CubeSettingsDataTable();
		base.Tables.Add(tableCubeSettings);
		tableCubeFieldSettings = new CubeFieldSettingsDataTable();
		base.Tables.Add(tableCubeFieldSettings);
		tableCalculatedMembers = new CalculatedMembersDataTable();
		base.Tables.Add(tableCalculatedMembers);
		tableDepartments = new DepartmentsDataTable();
		base.Tables.Add(tableDepartments);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCubeSettings()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCubeFieldSettings()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCalculatedMembers()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDepartments()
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
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = cubeSettingsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = cubeSettingsDataSet.GetSchemaSerializable();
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
