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
[XmlRoot("ResourceDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ResourceDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourcesRowChangeEventHandler(object sender, ResourcesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourceCustomFieldsRowChangeEventHandler(object sender, ResourceCustomFieldsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CalendarExceptionsRowChangeEventHandler(object sender, CalendarExceptionsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourceRatesRowChangeEventHandler(object sender, ResourceRatesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourceAvailabilitiesRowChangeEventHandler(object sender, ResourceAvailabilitiesRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ResourcesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRES_UID;

		private DataColumn columnRES_ID;

		private DataColumn columnRES_TYPE;

		private DataColumn columnRES_HAS_NOTES;

		private DataColumn columnRES_CAN_LEVEL;

		private DataColumn columnRES_ACCRUE_AT;

		private DataColumn columnRES_BOOKING_TYPE;

		private DataColumn columnRES_NAME;

		private DataColumn columnRES_INITIALS;

		private DataColumn columnRES_PHONETICS;

		private DataColumn columnRES_MATERIAL_LABEL;

		private DataColumn columnRES_RTF_NOTES;

		private DataColumn columnWRES_ACCOUNT;

		private DataColumn columnRES_IS_WINDOWS_USER;

		private DataColumn columnWRES_EMAIL;

		private DataColumn columnWRES_EMAIL_LANGUAGE;

		private DataColumn columnRES_CHECKOUTBY;

		private DataColumn columnRES_CHECKOUTDATE;

		private DataColumn columnRES_HYPERLINK_FRIENDLY_NAME;

		private DataColumn columnRES_HYPERLINK_ADDRESS;

		private DataColumn columnRES_HYPERLINK_SUB_ADDRESS;

		private DataColumn columnRES_CODE;

		private DataColumn columnRES_GROUP;

		private DataColumn columnRES_EXTERNAL_ID;

		private DataColumn columnRES_TIMESHEET_MGR_UID;

		private DataColumn columnRES_DEF_ASSN_OWNER;

		private DataColumn columnRES_HIRE_DATE;

		private DataColumn columnRES_TERMINATION_DATE;

		private DataColumn columnRES_IS_TEAM;

		private DataColumn columnRES_EXCHANGE_SYNC;

		private DataColumn columnRES_EXCHANGE_EWS_URL;

		private DataColumn columnRES_CAL_OOF_EXCHANGE_SYNC;

		private DataColumn columnRES_COST_CENTER;

		private DataColumn columnRES_NOTES;

		private DataColumn columnBaseCalendarUniqueId;

		private DataColumn columnRES_REQUIRES_ENGAGEMENTS;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IDColumn => columnRES_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TYPEColumn => columnRES_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_HAS_NOTESColumn => columnRES_HAS_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CAN_LEVELColumn => columnRES_CAN_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_ACCRUE_ATColumn => columnRES_ACCRUE_AT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_BOOKING_TYPEColumn => columnRES_BOOKING_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NAMEColumn => columnRES_NAME;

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
		public DataColumn RES_RTF_NOTESColumn => columnRES_RTF_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_ACCOUNTColumn => columnWRES_ACCOUNT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_IS_WINDOWS_USERColumn => columnRES_IS_WINDOWS_USER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAILColumn => columnWRES_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WRES_EMAIL_LANGUAGEColumn => columnWRES_EMAIL_LANGUAGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CHECKOUTBYColumn => columnRES_CHECKOUTBY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CHECKOUTDATEColumn => columnRES_CHECKOUTDATE;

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
		public DataColumn RES_CODEColumn => columnRES_CODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_GROUPColumn => columnRES_GROUP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_EXTERNAL_IDColumn => columnRES_EXTERNAL_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_TIMESHEET_MGR_UIDColumn => columnRES_TIMESHEET_MGR_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_DEF_ASSN_OWNERColumn => columnRES_DEF_ASSN_OWNER;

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
		public DataColumn RES_EXCHANGE_SYNCColumn => columnRES_EXCHANGE_SYNC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_EXCHANGE_EWS_URLColumn => columnRES_EXCHANGE_EWS_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_CAL_OOF_EXCHANGE_SYNCColumn => columnRES_CAL_OOF_EXCHANGE_SYNC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_CENTERColumn => columnRES_COST_CENTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_NOTESColumn => columnRES_NOTES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BaseCalendarUniqueIdColumn => columnBaseCalendarUniqueId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_REQUIRES_ENGAGEMENTSColumn => columnRES_REQUIRES_ENGAGEMENTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow this[int index] => (ResourcesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourcesRowChangeEventHandler ResourcesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesDataTable()
		{
			base.TableName = "Resources";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourcesDataTable(DataTable table)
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
		protected ResourcesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourcesRow(ResourcesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow AddResourcesRow(Guid RES_UID, int RES_ID, int RES_TYPE, bool RES_HAS_NOTES, bool RES_CAN_LEVEL, short RES_ACCRUE_AT, int RES_BOOKING_TYPE, string RES_NAME, string RES_INITIALS, string RES_PHONETICS, string RES_MATERIAL_LABEL, byte[] RES_RTF_NOTES, string WRES_ACCOUNT, bool RES_IS_WINDOWS_USER, string WRES_EMAIL, int WRES_EMAIL_LANGUAGE, Guid RES_CHECKOUTBY, DateTime RES_CHECKOUTDATE, string RES_HYPERLINK_FRIENDLY_NAME, string RES_HYPERLINK_ADDRESS, string RES_HYPERLINK_SUB_ADDRESS, string RES_CODE, string RES_GROUP, string RES_EXTERNAL_ID, Guid RES_TIMESHEET_MGR_UID, Guid RES_DEF_ASSN_OWNER, DateTime RES_HIRE_DATE, DateTime RES_TERMINATION_DATE, bool RES_IS_TEAM, bool RES_EXCHANGE_SYNC, string RES_EXCHANGE_EWS_URL, bool RES_CAL_OOF_EXCHANGE_SYNC, string RES_COST_CENTER, string RES_NOTES, Guid BaseCalendarUniqueId, bool RES_REQUIRES_ENGAGEMENTS, DateTime CREATED_DATE, DateTime MOD_DATE)
		{
			ResourcesRow resourcesRow = (ResourcesRow)NewRow();
			object[] itemArray = new object[38]
			{
				RES_UID, RES_ID, RES_TYPE, RES_HAS_NOTES, RES_CAN_LEVEL, RES_ACCRUE_AT, RES_BOOKING_TYPE, RES_NAME, RES_INITIALS, RES_PHONETICS,
				RES_MATERIAL_LABEL, RES_RTF_NOTES, WRES_ACCOUNT, RES_IS_WINDOWS_USER, WRES_EMAIL, WRES_EMAIL_LANGUAGE, RES_CHECKOUTBY, RES_CHECKOUTDATE, RES_HYPERLINK_FRIENDLY_NAME, RES_HYPERLINK_ADDRESS,
				RES_HYPERLINK_SUB_ADDRESS, RES_CODE, RES_GROUP, RES_EXTERNAL_ID, RES_TIMESHEET_MGR_UID, RES_DEF_ASSN_OWNER, RES_HIRE_DATE, RES_TERMINATION_DATE, RES_IS_TEAM, RES_EXCHANGE_SYNC,
				RES_EXCHANGE_EWS_URL, RES_CAL_OOF_EXCHANGE_SYNC, RES_COST_CENTER, RES_NOTES, BaseCalendarUniqueId, RES_REQUIRES_ENGAGEMENTS, CREATED_DATE, MOD_DATE
			};
			resourcesRow.ItemArray = itemArray;
			base.Rows.Add(resourcesRow);
			return resourcesRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow FindByRES_UID(Guid RES_UID)
		{
			return (ResourcesRow)base.Rows.Find(new object[1] { RES_UID });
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
			ResourcesDataTable resourcesDataTable = (ResourcesDataTable)base.Clone();
			resourcesDataTable.InitVars();
			return resourcesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourcesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_ID = base.Columns["RES_ID"];
			columnRES_TYPE = base.Columns["RES_TYPE"];
			columnRES_HAS_NOTES = base.Columns["RES_HAS_NOTES"];
			columnRES_CAN_LEVEL = base.Columns["RES_CAN_LEVEL"];
			columnRES_ACCRUE_AT = base.Columns["RES_ACCRUE_AT"];
			columnRES_BOOKING_TYPE = base.Columns["RES_BOOKING_TYPE"];
			columnRES_NAME = base.Columns["RES_NAME"];
			columnRES_INITIALS = base.Columns["RES_INITIALS"];
			columnRES_PHONETICS = base.Columns["RES_PHONETICS"];
			columnRES_MATERIAL_LABEL = base.Columns["RES_MATERIAL_LABEL"];
			columnRES_RTF_NOTES = base.Columns["RES_RTF_NOTES"];
			columnWRES_ACCOUNT = base.Columns["WRES_ACCOUNT"];
			columnRES_IS_WINDOWS_USER = base.Columns["RES_IS_WINDOWS_USER"];
			columnWRES_EMAIL = base.Columns["WRES_EMAIL"];
			columnWRES_EMAIL_LANGUAGE = base.Columns["WRES_EMAIL_LANGUAGE"];
			columnRES_CHECKOUTBY = base.Columns["RES_CHECKOUTBY"];
			columnRES_CHECKOUTDATE = base.Columns["RES_CHECKOUTDATE"];
			columnRES_HYPERLINK_FRIENDLY_NAME = base.Columns["RES_HYPERLINK_FRIENDLY_NAME"];
			columnRES_HYPERLINK_ADDRESS = base.Columns["RES_HYPERLINK_ADDRESS"];
			columnRES_HYPERLINK_SUB_ADDRESS = base.Columns["RES_HYPERLINK_SUB_ADDRESS"];
			columnRES_CODE = base.Columns["RES_CODE"];
			columnRES_GROUP = base.Columns["RES_GROUP"];
			columnRES_EXTERNAL_ID = base.Columns["RES_EXTERNAL_ID"];
			columnRES_TIMESHEET_MGR_UID = base.Columns["RES_TIMESHEET_MGR_UID"];
			columnRES_DEF_ASSN_OWNER = base.Columns["RES_DEF_ASSN_OWNER"];
			columnRES_HIRE_DATE = base.Columns["RES_HIRE_DATE"];
			columnRES_TERMINATION_DATE = base.Columns["RES_TERMINATION_DATE"];
			columnRES_IS_TEAM = base.Columns["RES_IS_TEAM"];
			columnRES_EXCHANGE_SYNC = base.Columns["RES_EXCHANGE_SYNC"];
			columnRES_EXCHANGE_EWS_URL = base.Columns["RES_EXCHANGE_EWS_URL"];
			columnRES_CAL_OOF_EXCHANGE_SYNC = base.Columns["RES_CAL_OOF_EXCHANGE_SYNC"];
			columnRES_COST_CENTER = base.Columns["RES_COST_CENTER"];
			columnRES_NOTES = base.Columns["RES_NOTES"];
			columnBaseCalendarUniqueId = base.Columns["BaseCalendarUniqueId"];
			columnRES_REQUIRES_ENGAGEMENTS = base.Columns["RES_REQUIRES_ENGAGEMENTS"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_ID = new DataColumn("RES_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_ID);
			columnRES_TYPE = new DataColumn("RES_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_TYPE);
			columnRES_HAS_NOTES = new DataColumn("RES_HAS_NOTES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_HAS_NOTES);
			columnRES_CAN_LEVEL = new DataColumn("RES_CAN_LEVEL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_CAN_LEVEL);
			columnRES_ACCRUE_AT = new DataColumn("RES_ACCRUE_AT", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnRES_ACCRUE_AT);
			columnRES_BOOKING_TYPE = new DataColumn("RES_BOOKING_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_BOOKING_TYPE);
			columnRES_NAME = new DataColumn("RES_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NAME);
			columnRES_INITIALS = new DataColumn("RES_INITIALS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_INITIALS);
			columnRES_PHONETICS = new DataColumn("RES_PHONETICS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_PHONETICS);
			columnRES_MATERIAL_LABEL = new DataColumn("RES_MATERIAL_LABEL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_MATERIAL_LABEL);
			columnRES_RTF_NOTES = new DataColumn("RES_RTF_NOTES", typeof(byte[]), null, MappingType.Element);
			base.Columns.Add(columnRES_RTF_NOTES);
			columnWRES_ACCOUNT = new DataColumn("WRES_ACCOUNT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_ACCOUNT);
			columnRES_IS_WINDOWS_USER = new DataColumn("RES_IS_WINDOWS_USER", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_IS_WINDOWS_USER);
			columnWRES_EMAIL = new DataColumn("WRES_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL);
			columnWRES_EMAIL_LANGUAGE = new DataColumn("WRES_EMAIL_LANGUAGE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWRES_EMAIL_LANGUAGE);
			columnRES_CHECKOUTBY = new DataColumn("RES_CHECKOUTBY", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_CHECKOUTBY);
			columnRES_CHECKOUTDATE = new DataColumn("RES_CHECKOUTDATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_CHECKOUTDATE);
			columnRES_HYPERLINK_FRIENDLY_NAME = new DataColumn("RES_HYPERLINK_FRIENDLY_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_FRIENDLY_NAME);
			columnRES_HYPERLINK_ADDRESS = new DataColumn("RES_HYPERLINK_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_ADDRESS);
			columnRES_HYPERLINK_SUB_ADDRESS = new DataColumn("RES_HYPERLINK_SUB_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_HYPERLINK_SUB_ADDRESS);
			columnRES_CODE = new DataColumn("RES_CODE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_CODE);
			columnRES_GROUP = new DataColumn("RES_GROUP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_GROUP);
			columnRES_EXTERNAL_ID = new DataColumn("RES_EXTERNAL_ID", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_EXTERNAL_ID);
			columnRES_TIMESHEET_MGR_UID = new DataColumn("RES_TIMESHEET_MGR_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_TIMESHEET_MGR_UID);
			columnRES_DEF_ASSN_OWNER = new DataColumn("RES_DEF_ASSN_OWNER", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_DEF_ASSN_OWNER);
			columnRES_HIRE_DATE = new DataColumn("RES_HIRE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_HIRE_DATE);
			columnRES_TERMINATION_DATE = new DataColumn("RES_TERMINATION_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_TERMINATION_DATE);
			columnRES_IS_TEAM = new DataColumn("RES_IS_TEAM", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_IS_TEAM);
			columnRES_EXCHANGE_SYNC = new DataColumn("RES_EXCHANGE_SYNC", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_EXCHANGE_SYNC);
			columnRES_EXCHANGE_EWS_URL = new DataColumn("RES_EXCHANGE_EWS_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_EXCHANGE_EWS_URL);
			columnRES_CAL_OOF_EXCHANGE_SYNC = new DataColumn("RES_CAL_OOF_EXCHANGE_SYNC", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_CAL_OOF_EXCHANGE_SYNC);
			columnRES_COST_CENTER = new DataColumn("RES_COST_CENTER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_CENTER);
			columnRES_NOTES = new DataColumn("RES_NOTES", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRES_NOTES);
			columnBaseCalendarUniqueId = new DataColumn("BaseCalendarUniqueId", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnBaseCalendarUniqueId);
			columnRES_REQUIRES_ENGAGEMENTS = new DataColumn("RES_REQUIRES_ENGAGEMENTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnRES_REQUIRES_ENGAGEMENTS);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			base.Constraints.Add(new UniqueConstraint("ResourceDataSetKey1", new DataColumn[1] { columnRES_UID }, isPrimaryKey: true));
			columnRES_UID.AllowDBNull = false;
			columnRES_UID.Unique = true;
			columnRES_ID.AllowDBNull = false;
			columnRES_ID.DefaultValue = -1;
			columnRES_TYPE.AllowDBNull = false;
			columnRES_TYPE.DefaultValue = 2;
			columnRES_HAS_NOTES.DefaultValue = false;
			columnRES_CAN_LEVEL.DefaultValue = true;
			columnRES_NAME.AllowDBNull = false;
			columnWRES_ACCOUNT.ReadOnly = true;
			columnRES_IS_WINDOWS_USER.ReadOnly = true;
			columnRES_CHECKOUTBY.ReadOnly = true;
			columnRES_CHECKOUTDATE.ReadOnly = true;
			columnRES_IS_TEAM.DefaultValue = false;
			columnRES_EXCHANGE_SYNC.DefaultValue = false;
			columnRES_CAL_OOF_EXCHANGE_SYNC.DefaultValue = false;
			columnRES_REQUIRES_ENGAGEMENTS.DefaultValue = false;
			columnCREATED_DATE.ReadOnly = true;
			columnMOD_DATE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow NewResourcesRow()
		{
			return (ResourcesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourcesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourcesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourcesRowChanged != null)
			{
				this.ResourcesRowChanged(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourcesRowChanging != null)
			{
				this.ResourcesRowChanging(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourcesRowDeleted != null)
			{
				this.ResourcesRowDeleted(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourcesRowDeleting != null)
			{
				this.ResourcesRowDeleting(this, new ResourcesRowChangeEvent((ResourcesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourcesRow(ResourcesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourceDataSet resourceDataSet = new ResourceDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourcesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceDataSet.GetSchemaSerializable();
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
	public class ResourceCustomFieldsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnCUSTOM_FIELD_UID;

		private DataColumn columnRES_UID;

		private DataColumn columnMD_PROP_UID;

		private DataColumn columnFLAG_VALUE;

		private DataColumn columnMD_PROP_ID;

		private DataColumn columnMD_PROP_NAME;

		private DataColumn columnTEXT_VALUE;

		private DataColumn columnFIELD_TYPE_ENUM;

		private DataColumn columnDATE_VALUE;

		private DataColumn columnCODE_VALUE;

		private DataColumn columnDUR_VALUE;

		private DataColumn columnNUM_VALUE;

		private DataColumn columnDUR_FMT;

		private DataColumn columnINDICATOR_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CUSTOM_FIELD_UIDColumn => columnCUSTOM_FIELD_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_UIDColumn => columnMD_PROP_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FLAG_VALUEColumn => columnFLAG_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_IDColumn => columnMD_PROP_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MD_PROP_NAMEColumn => columnMD_PROP_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TEXT_VALUEColumn => columnTEXT_VALUE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FIELD_TYPE_ENUMColumn => columnFIELD_TYPE_ENUM;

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
		public DataColumn INDICATOR_VALUEColumn => columnINDICATOR_VALUE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow this[int index] => (ResourceCustomFieldsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceCustomFieldsRowChangeEventHandler ResourceCustomFieldsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceCustomFieldsRowChangeEventHandler ResourceCustomFieldsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceCustomFieldsRowChangeEventHandler ResourceCustomFieldsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceCustomFieldsRowChangeEventHandler ResourceCustomFieldsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsDataTable()
		{
			base.TableName = "ResourceCustomFields";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceCustomFieldsDataTable(DataTable table)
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
		protected ResourceCustomFieldsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourceCustomFieldsRow(ResourceCustomFieldsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow AddResourceCustomFieldsRow(Guid CUSTOM_FIELD_UID, ResourcesRow parentResourcesRowByResourcesResourceCustomFields, Guid MD_PROP_UID, bool FLAG_VALUE, int MD_PROP_ID, string MD_PROP_NAME, string TEXT_VALUE, byte FIELD_TYPE_ENUM, DateTime DATE_VALUE, Guid CODE_VALUE, int DUR_VALUE, decimal NUM_VALUE, byte DUR_FMT, int INDICATOR_VALUE)
		{
			ResourceCustomFieldsRow resourceCustomFieldsRow = (ResourceCustomFieldsRow)NewRow();
			object[] array = new object[14]
			{
				CUSTOM_FIELD_UID, null, MD_PROP_UID, FLAG_VALUE, MD_PROP_ID, MD_PROP_NAME, TEXT_VALUE, FIELD_TYPE_ENUM, DATE_VALUE, CODE_VALUE,
				DUR_VALUE, NUM_VALUE, DUR_FMT, INDICATOR_VALUE
			};
			if (parentResourcesRowByResourcesResourceCustomFields != null)
			{
				array[1] = parentResourcesRowByResourcesResourceCustomFields[0];
			}
			resourceCustomFieldsRow.ItemArray = array;
			base.Rows.Add(resourceCustomFieldsRow);
			return resourceCustomFieldsRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow FindByCUSTOM_FIELD_UID(Guid CUSTOM_FIELD_UID)
		{
			return (ResourceCustomFieldsRow)base.Rows.Find(new object[1] { CUSTOM_FIELD_UID });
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
			ResourceCustomFieldsDataTable resourceCustomFieldsDataTable = (ResourceCustomFieldsDataTable)base.Clone();
			resourceCustomFieldsDataTable.InitVars();
			return resourceCustomFieldsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourceCustomFieldsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnCUSTOM_FIELD_UID = base.Columns["CUSTOM_FIELD_UID"];
			columnRES_UID = base.Columns["RES_UID"];
			columnMD_PROP_UID = base.Columns["MD_PROP_UID"];
			columnFLAG_VALUE = base.Columns["FLAG_VALUE"];
			columnMD_PROP_ID = base.Columns["MD_PROP_ID"];
			columnMD_PROP_NAME = base.Columns["MD_PROP_NAME"];
			columnTEXT_VALUE = base.Columns["TEXT_VALUE"];
			columnFIELD_TYPE_ENUM = base.Columns["FIELD_TYPE_ENUM"];
			columnDATE_VALUE = base.Columns["DATE_VALUE"];
			columnCODE_VALUE = base.Columns["CODE_VALUE"];
			columnDUR_VALUE = base.Columns["DUR_VALUE"];
			columnNUM_VALUE = base.Columns["NUM_VALUE"];
			columnDUR_FMT = base.Columns["DUR_FMT"];
			columnINDICATOR_VALUE = base.Columns["INDICATOR_VALUE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCUSTOM_FIELD_UID = new DataColumn("CUSTOM_FIELD_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnCUSTOM_FIELD_UID);
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnMD_PROP_UID = new DataColumn("MD_PROP_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_UID);
			columnFLAG_VALUE = new DataColumn("FLAG_VALUE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnFLAG_VALUE);
			columnMD_PROP_ID = new DataColumn("MD_PROP_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_ID);
			columnMD_PROP_NAME = new DataColumn("MD_PROP_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMD_PROP_NAME);
			columnTEXT_VALUE = new DataColumn("TEXT_VALUE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTEXT_VALUE);
			columnFIELD_TYPE_ENUM = new DataColumn("FIELD_TYPE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnFIELD_TYPE_ENUM);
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
			columnINDICATOR_VALUE = new DataColumn("INDICATOR_VALUE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnINDICATOR_VALUE);
			base.Constraints.Add(new UniqueConstraint("ResourceDataSetKey3", new DataColumn[1] { columnCUSTOM_FIELD_UID }, isPrimaryKey: true));
			columnCUSTOM_FIELD_UID.AllowDBNull = false;
			columnCUSTOM_FIELD_UID.Unique = true;
			columnRES_UID.AllowDBNull = false;
			columnINDICATOR_VALUE.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow NewResourceCustomFieldsRow()
		{
			return (ResourceCustomFieldsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourceCustomFieldsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourceCustomFieldsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourceCustomFieldsRowChanged != null)
			{
				this.ResourceCustomFieldsRowChanged(this, new ResourceCustomFieldsRowChangeEvent((ResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourceCustomFieldsRowChanging != null)
			{
				this.ResourceCustomFieldsRowChanging(this, new ResourceCustomFieldsRowChangeEvent((ResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourceCustomFieldsRowDeleted != null)
			{
				this.ResourceCustomFieldsRowDeleted(this, new ResourceCustomFieldsRowChangeEvent((ResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourceCustomFieldsRowDeleting != null)
			{
				this.ResourceCustomFieldsRowDeleting(this, new ResourceCustomFieldsRowChangeEvent((ResourceCustomFieldsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourceCustomFieldsRow(ResourceCustomFieldsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourceDataSet resourceDataSet = new ResourceDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourceCustomFieldsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceDataSet.GetSchemaSerializable();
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
	public class CalendarExceptionsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRES_UID;

		private DataColumn columnName;

		private DataColumn columnStart;

		private DataColumn columnFinish;

		private DataColumn columnShift1Start;

		private DataColumn columnShift1Finish;

		private DataColumn columnShift2Start;

		private DataColumn columnShift2Finish;

		private DataColumn columnShift3Start;

		private DataColumn columnShift3Finish;

		private DataColumn columnShift4Start;

		private DataColumn columnShift4Finish;

		private DataColumn columnShift5Start;

		private DataColumn columnShift5Finish;

		private DataColumn columnRecurrenceType;

		private DataColumn columnRecurrenceFrequency;

		private DataColumn columnRecurrenceDays;

		private DataColumn columnRecurrenceMonthDay;

		private DataColumn columnRecurrenceMonth;

		private DataColumn columnRecurrencePosition;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NameColumn => columnName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn StartColumn => columnStart;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FinishColumn => columnFinish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift1StartColumn => columnShift1Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift1FinishColumn => columnShift1Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift2StartColumn => columnShift2Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift2FinishColumn => columnShift2Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift3StartColumn => columnShift3Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift3FinishColumn => columnShift3Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift4StartColumn => columnShift4Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift4FinishColumn => columnShift4Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift5StartColumn => columnShift5Start;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Shift5FinishColumn => columnShift5Finish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceTypeColumn => columnRecurrenceType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceFrequencyColumn => columnRecurrenceFrequency;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceDaysColumn => columnRecurrenceDays;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceMonthDayColumn => columnRecurrenceMonthDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrenceMonthColumn => columnRecurrenceMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecurrencePositionColumn => columnRecurrencePosition;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow this[int index] => (CalendarExceptionsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarExceptionsRowChangeEventHandler CalendarExceptionsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarExceptionsRowChangeEventHandler CalendarExceptionsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarExceptionsRowChangeEventHandler CalendarExceptionsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CalendarExceptionsRowChangeEventHandler CalendarExceptionsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsDataTable()
		{
			base.TableName = "CalendarExceptions";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalendarExceptionsDataTable(DataTable table)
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
		protected CalendarExceptionsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCalendarExceptionsRow(CalendarExceptionsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow AddCalendarExceptionsRow(ResourcesRow parentResourcesRowByResourcesCalendarExceptions, string Name, DateTime Start, DateTime Finish, int Shift1Start, int Shift1Finish, int Shift2Start, int Shift2Finish, int Shift3Start, int Shift3Finish, int Shift4Start, int Shift4Finish, int Shift5Start, int Shift5Finish, int RecurrenceType, int RecurrenceFrequency, int RecurrenceDays, int RecurrenceMonthDay, int RecurrenceMonth, int RecurrencePosition)
		{
			CalendarExceptionsRow calendarExceptionsRow = (CalendarExceptionsRow)NewRow();
			object[] array = new object[20]
			{
				null, Name, Start, Finish, Shift1Start, Shift1Finish, Shift2Start, Shift2Finish, Shift3Start, Shift3Finish,
				Shift4Start, Shift4Finish, Shift5Start, Shift5Finish, RecurrenceType, RecurrenceFrequency, RecurrenceDays, RecurrenceMonthDay, RecurrenceMonth, RecurrencePosition
			};
			if (parentResourcesRowByResourcesCalendarExceptions != null)
			{
				array[0] = parentResourcesRowByResourcesCalendarExceptions[0];
			}
			calendarExceptionsRow.ItemArray = array;
			base.Rows.Add(calendarExceptionsRow);
			return calendarExceptionsRow;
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
			CalendarExceptionsDataTable calendarExceptionsDataTable = (CalendarExceptionsDataTable)base.Clone();
			calendarExceptionsDataTable.InitVars();
			return calendarExceptionsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CalendarExceptionsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRES_UID = base.Columns["RES_UID"];
			columnName = base.Columns["Name"];
			columnStart = base.Columns["Start"];
			columnFinish = base.Columns["Finish"];
			columnShift1Start = base.Columns["Shift1Start"];
			columnShift1Finish = base.Columns["Shift1Finish"];
			columnShift2Start = base.Columns["Shift2Start"];
			columnShift2Finish = base.Columns["Shift2Finish"];
			columnShift3Start = base.Columns["Shift3Start"];
			columnShift3Finish = base.Columns["Shift3Finish"];
			columnShift4Start = base.Columns["Shift4Start"];
			columnShift4Finish = base.Columns["Shift4Finish"];
			columnShift5Start = base.Columns["Shift5Start"];
			columnShift5Finish = base.Columns["Shift5Finish"];
			columnRecurrenceType = base.Columns["RecurrenceType"];
			columnRecurrenceFrequency = base.Columns["RecurrenceFrequency"];
			columnRecurrenceDays = base.Columns["RecurrenceDays"];
			columnRecurrenceMonthDay = base.Columns["RecurrenceMonthDay"];
			columnRecurrenceMonth = base.Columns["RecurrenceMonth"];
			columnRecurrencePosition = base.Columns["RecurrencePosition"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnName = new DataColumn("Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnName);
			columnStart = new DataColumn("Start", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnStart);
			columnFinish = new DataColumn("Finish", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnFinish);
			columnShift1Start = new DataColumn("Shift1Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift1Start);
			columnShift1Finish = new DataColumn("Shift1Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift1Finish);
			columnShift2Start = new DataColumn("Shift2Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift2Start);
			columnShift2Finish = new DataColumn("Shift2Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift2Finish);
			columnShift3Start = new DataColumn("Shift3Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift3Start);
			columnShift3Finish = new DataColumn("Shift3Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift3Finish);
			columnShift4Start = new DataColumn("Shift4Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift4Start);
			columnShift4Finish = new DataColumn("Shift4Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift4Finish);
			columnShift5Start = new DataColumn("Shift5Start", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift5Start);
			columnShift5Finish = new DataColumn("Shift5Finish", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShift5Finish);
			columnRecurrenceType = new DataColumn("RecurrenceType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceType);
			columnRecurrenceFrequency = new DataColumn("RecurrenceFrequency", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceFrequency);
			columnRecurrenceDays = new DataColumn("RecurrenceDays", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceDays);
			columnRecurrenceMonthDay = new DataColumn("RecurrenceMonthDay", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceMonthDay);
			columnRecurrenceMonth = new DataColumn("RecurrenceMonth", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrenceMonth);
			columnRecurrencePosition = new DataColumn("RecurrencePosition", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRecurrencePosition);
			columnRES_UID.AllowDBNull = false;
			columnName.AllowDBNull = false;
			columnStart.AllowDBNull = false;
			columnFinish.AllowDBNull = false;
			columnRecurrenceType.AllowDBNull = false;
			columnRecurrenceFrequency.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow NewCalendarExceptionsRow()
		{
			return (CalendarExceptionsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CalendarExceptionsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CalendarExceptionsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CalendarExceptionsRowChanged != null)
			{
				this.CalendarExceptionsRowChanged(this, new CalendarExceptionsRowChangeEvent((CalendarExceptionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CalendarExceptionsRowChanging != null)
			{
				this.CalendarExceptionsRowChanging(this, new CalendarExceptionsRowChangeEvent((CalendarExceptionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CalendarExceptionsRowDeleted != null)
			{
				this.CalendarExceptionsRowDeleted(this, new CalendarExceptionsRowChangeEvent((CalendarExceptionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CalendarExceptionsRowDeleting != null)
			{
				this.CalendarExceptionsRowDeleting(this, new CalendarExceptionsRowChangeEvent((CalendarExceptionsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCalendarExceptionsRow(CalendarExceptionsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourceDataSet resourceDataSet = new ResourceDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CalendarExceptionsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceDataSet.GetSchemaSerializable();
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
	public class ResourceRatesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRES_UID;

		private DataColumn columnRES_RATE_TABLE;

		private DataColumn columnRES_RATE_EFFECTIVE_DATE;

		private DataColumn columnRES_STD_RATE;

		private DataColumn columnRES_OVT_RATE;

		private DataColumn columnRES_COST_PER_USE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_RATE_TABLEColumn => columnRES_RATE_TABLE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_RATE_EFFECTIVE_DATEColumn => columnRES_RATE_EFFECTIVE_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_STD_RATEColumn => columnRES_STD_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_OVT_RATEColumn => columnRES_OVT_RATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_COST_PER_USEColumn => columnRES_COST_PER_USE;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceRatesRow this[int index] => (ResourceRatesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceRatesRowChangeEventHandler ResourceRatesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceRatesRowChangeEventHandler ResourceRatesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceRatesRowChangeEventHandler ResourceRatesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceRatesRowChangeEventHandler ResourceRatesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceRatesDataTable()
		{
			base.TableName = "ResourceRates";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceRatesDataTable(DataTable table)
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
		protected ResourceRatesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourceRatesRow(ResourceRatesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceRatesRow AddResourceRatesRow(ResourcesRow parentResourcesRowByResourcesResourceRates, int RES_RATE_TABLE, DateTime RES_RATE_EFFECTIVE_DATE, double RES_STD_RATE, double RES_OVT_RATE, double RES_COST_PER_USE)
		{
			ResourceRatesRow resourceRatesRow = (ResourceRatesRow)NewRow();
			object[] array = new object[6] { null, RES_RATE_TABLE, RES_RATE_EFFECTIVE_DATE, RES_STD_RATE, RES_OVT_RATE, RES_COST_PER_USE };
			if (parentResourcesRowByResourcesResourceRates != null)
			{
				array[0] = parentResourcesRowByResourcesResourceRates[0];
			}
			resourceRatesRow.ItemArray = array;
			base.Rows.Add(resourceRatesRow);
			return resourceRatesRow;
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
			ResourceRatesDataTable resourceRatesDataTable = (ResourceRatesDataTable)base.Clone();
			resourceRatesDataTable.InitVars();
			return resourceRatesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourceRatesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_RATE_TABLE = base.Columns["RES_RATE_TABLE"];
			columnRES_RATE_EFFECTIVE_DATE = base.Columns["RES_RATE_EFFECTIVE_DATE"];
			columnRES_STD_RATE = base.Columns["RES_STD_RATE"];
			columnRES_OVT_RATE = base.Columns["RES_OVT_RATE"];
			columnRES_COST_PER_USE = base.Columns["RES_COST_PER_USE"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_RATE_TABLE = new DataColumn("RES_RATE_TABLE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnRES_RATE_TABLE);
			columnRES_RATE_EFFECTIVE_DATE = new DataColumn("RES_RATE_EFFECTIVE_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_RATE_EFFECTIVE_DATE);
			columnRES_STD_RATE = new DataColumn("RES_STD_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_STD_RATE);
			columnRES_OVT_RATE = new DataColumn("RES_OVT_RATE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_OVT_RATE);
			columnRES_COST_PER_USE = new DataColumn("RES_COST_PER_USE", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_COST_PER_USE);
			columnRES_UID.AllowDBNull = false;
			columnRES_RATE_TABLE.AllowDBNull = false;
			columnRES_RATE_TABLE.DefaultValue = 0;
			columnRES_STD_RATE.DefaultValue = 0.0;
			columnRES_OVT_RATE.DefaultValue = 0.0;
			columnRES_COST_PER_USE.DefaultValue = 0.0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceRatesRow NewResourceRatesRow()
		{
			return (ResourceRatesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourceRatesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourceRatesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourceRatesRowChanged != null)
			{
				this.ResourceRatesRowChanged(this, new ResourceRatesRowChangeEvent((ResourceRatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourceRatesRowChanging != null)
			{
				this.ResourceRatesRowChanging(this, new ResourceRatesRowChangeEvent((ResourceRatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourceRatesRowDeleted != null)
			{
				this.ResourceRatesRowDeleted(this, new ResourceRatesRowChangeEvent((ResourceRatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourceRatesRowDeleting != null)
			{
				this.ResourceRatesRowDeleting(this, new ResourceRatesRowChangeEvent((ResourceRatesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourceRatesRow(ResourceRatesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourceDataSet resourceDataSet = new ResourceDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourceRatesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceDataSet.GetSchemaSerializable();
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
	public class ResourceAvailabilitiesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnRES_UID;

		private DataColumn columnRES_AVAIL_FROM;

		private DataColumn columnRES_AVAIL_TO;

		private DataColumn columnRES_AVAIL_UNITS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_UIDColumn => columnRES_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AVAIL_FROMColumn => columnRES_AVAIL_FROM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AVAIL_TOColumn => columnRES_AVAIL_TO;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RES_AVAIL_UNITSColumn => columnRES_AVAIL_UNITS;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceAvailabilitiesRow this[int index] => (ResourceAvailabilitiesRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceAvailabilitiesRowChangeEventHandler ResourceAvailabilitiesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceAvailabilitiesRowChangeEventHandler ResourceAvailabilitiesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceAvailabilitiesRowChangeEventHandler ResourceAvailabilitiesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceAvailabilitiesRowChangeEventHandler ResourceAvailabilitiesRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceAvailabilitiesDataTable()
		{
			base.TableName = "ResourceAvailabilities";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceAvailabilitiesDataTable(DataTable table)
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
		protected ResourceAvailabilitiesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourceAvailabilitiesRow(ResourceAvailabilitiesRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceAvailabilitiesRow AddResourceAvailabilitiesRow(ResourcesRow parentResourcesRowByResourcesResourceAvailabilities, DateTime RES_AVAIL_FROM, DateTime RES_AVAIL_TO, double RES_AVAIL_UNITS)
		{
			ResourceAvailabilitiesRow resourceAvailabilitiesRow = (ResourceAvailabilitiesRow)NewRow();
			object[] array = new object[4] { null, RES_AVAIL_FROM, RES_AVAIL_TO, RES_AVAIL_UNITS };
			if (parentResourcesRowByResourcesResourceAvailabilities != null)
			{
				array[0] = parentResourcesRowByResourcesResourceAvailabilities[0];
			}
			resourceAvailabilitiesRow.ItemArray = array;
			base.Rows.Add(resourceAvailabilitiesRow);
			return resourceAvailabilitiesRow;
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
			ResourceAvailabilitiesDataTable resourceAvailabilitiesDataTable = (ResourceAvailabilitiesDataTable)base.Clone();
			resourceAvailabilitiesDataTable.InitVars();
			return resourceAvailabilitiesDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourceAvailabilitiesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnRES_UID = base.Columns["RES_UID"];
			columnRES_AVAIL_FROM = base.Columns["RES_AVAIL_FROM"];
			columnRES_AVAIL_TO = base.Columns["RES_AVAIL_TO"];
			columnRES_AVAIL_UNITS = base.Columns["RES_AVAIL_UNITS"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnRES_UID = new DataColumn("RES_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnRES_UID);
			columnRES_AVAIL_FROM = new DataColumn("RES_AVAIL_FROM", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_FROM);
			columnRES_AVAIL_TO = new DataColumn("RES_AVAIL_TO", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_TO);
			columnRES_AVAIL_UNITS = new DataColumn("RES_AVAIL_UNITS", typeof(double), null, MappingType.Element);
			base.Columns.Add(columnRES_AVAIL_UNITS);
			columnRES_UID.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceAvailabilitiesRow NewResourceAvailabilitiesRow()
		{
			return (ResourceAvailabilitiesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourceAvailabilitiesRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourceAvailabilitiesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourceAvailabilitiesRowChanged != null)
			{
				this.ResourceAvailabilitiesRowChanged(this, new ResourceAvailabilitiesRowChangeEvent((ResourceAvailabilitiesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourceAvailabilitiesRowChanging != null)
			{
				this.ResourceAvailabilitiesRowChanging(this, new ResourceAvailabilitiesRowChangeEvent((ResourceAvailabilitiesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourceAvailabilitiesRowDeleted != null)
			{
				this.ResourceAvailabilitiesRowDeleted(this, new ResourceAvailabilitiesRowChangeEvent((ResourceAvailabilitiesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourceAvailabilitiesRowDeleting != null)
			{
				this.ResourceAvailabilitiesRowDeleting(this, new ResourceAvailabilitiesRowChangeEvent((ResourceAvailabilitiesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourceAvailabilitiesRow(ResourceAvailabilitiesRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ResourceDataSet resourceDataSet = new ResourceDataSet();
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
			xmlSchemaAttribute.FixedValue = resourceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourceAvailabilitiesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = resourceDataSet.GetSchemaSerializable();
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

	public class ResourcesRow : DataRow
	{
		private ResourcesDataTable tableResources;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableResources.RES_UIDColumn];
			}
			set
			{
				base[tableResources.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_ID
		{
			get
			{
				return (int)base[tableResources.RES_IDColumn];
			}
			set
			{
				base[tableResources.RES_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_TYPE
		{
			get
			{
				return (int)base[tableResources.RES_TYPEColumn];
			}
			set
			{
				base[tableResources.RES_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_HAS_NOTES
		{
			get
			{
				try
				{
					return (bool)base[tableResources.RES_HAS_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HAS_NOTES' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_HAS_NOTESColumn] = value;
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
					return (bool)base[tableResources.RES_CAN_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CAN_LEVEL' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_CAN_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short RES_ACCRUE_AT
		{
			get
			{
				try
				{
					return (short)base[tableResources.RES_ACCRUE_ATColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_ACCRUE_AT' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_ACCRUE_ATColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_BOOKING_TYPE
		{
			get
			{
				try
				{
					return (int)base[tableResources.RES_BOOKING_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_BOOKING_TYPE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_BOOKING_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NAME
		{
			get
			{
				return (string)base[tableResources.RES_NAMEColumn];
			}
			set
			{
				base[tableResources.RES_NAMEColumn] = value;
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
					return (string)base[tableResources.RES_INITIALSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_INITIALS' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_INITIALSColumn] = value;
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
					return (string)base[tableResources.RES_PHONETICSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_PHONETICS' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_PHONETICSColumn] = value;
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
					return (string)base[tableResources.RES_MATERIAL_LABELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_MATERIAL_LABEL' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_MATERIAL_LABELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte[] RES_RTF_NOTES
		{
			get
			{
				try
				{
					return (byte[])base[tableResources.RES_RTF_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_RTF_NOTES' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_RTF_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WRES_ACCOUNT
		{
			get
			{
				try
				{
					return (string)base[tableResources.WRES_ACCOUNTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_ACCOUNT' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.WRES_ACCOUNTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_IS_WINDOWS_USER
		{
			get
			{
				try
				{
					return (bool)base[tableResources.RES_IS_WINDOWS_USERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_IS_WINDOWS_USER' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_IS_WINDOWS_USERColumn] = value;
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
					return (string)base[tableResources.WRES_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.WRES_EMAILColumn] = value;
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
					return (int)base[tableResources.WRES_EMAIL_LANGUAGEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WRES_EMAIL_LANGUAGE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.WRES_EMAIL_LANGUAGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_CHECKOUTBY
		{
			get
			{
				try
				{
					return (Guid)base[tableResources.RES_CHECKOUTBYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CHECKOUTBY' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_CHECKOUTBYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_CHECKOUTDATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableResources.RES_CHECKOUTDATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CHECKOUTDATE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_CHECKOUTDATEColumn] = value;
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
					return (string)base[tableResources.RES_HYPERLINK_FRIENDLY_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_FRIENDLY_NAME' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_HYPERLINK_FRIENDLY_NAMEColumn] = value;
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
					return (string)base[tableResources.RES_HYPERLINK_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_ADDRESS' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_HYPERLINK_ADDRESSColumn] = value;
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
					return (string)base[tableResources.RES_HYPERLINK_SUB_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HYPERLINK_SUB_ADDRESS' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_HYPERLINK_SUB_ADDRESSColumn] = value;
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
					return (string)base[tableResources.RES_CODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CODE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_CODEColumn] = value;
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
					return (string)base[tableResources.RES_GROUPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_GROUP' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_GROUPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_EXTERNAL_ID
		{
			get
			{
				try
				{
					return (string)base[tableResources.RES_EXTERNAL_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_EXTERNAL_ID' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_EXTERNAL_IDColumn] = value;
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
					return (Guid)base[tableResources.RES_TIMESHEET_MGR_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TIMESHEET_MGR_UID' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_TIMESHEET_MGR_UIDColumn] = value;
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
					return (Guid)base[tableResources.RES_DEF_ASSN_OWNERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_DEF_ASSN_OWNER' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_DEF_ASSN_OWNERColumn] = value;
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
					return (DateTime)base[tableResources.RES_HIRE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_HIRE_DATE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_HIRE_DATEColumn] = value;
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
					return (DateTime)base[tableResources.RES_TERMINATION_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_TERMINATION_DATE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_TERMINATION_DATEColumn] = value;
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
					return (bool)base[tableResources.RES_IS_TEAMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_IS_TEAM' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_IS_TEAMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_EXCHANGE_SYNC
		{
			get
			{
				try
				{
					return (bool)base[tableResources.RES_EXCHANGE_SYNCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_EXCHANGE_SYNC' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_EXCHANGE_SYNCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_EXCHANGE_EWS_URL
		{
			get
			{
				try
				{
					return (string)base[tableResources.RES_EXCHANGE_EWS_URLColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_EXCHANGE_EWS_URL' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_EXCHANGE_EWS_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool RES_CAL_OOF_EXCHANGE_SYNC
		{
			get
			{
				try
				{
					return (bool)base[tableResources.RES_CAL_OOF_EXCHANGE_SYNCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_CAL_OOF_EXCHANGE_SYNC' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_CAL_OOF_EXCHANGE_SYNCColumn] = value;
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
					return (string)base[tableResources.RES_COST_CENTERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST_CENTER' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_COST_CENTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RES_NOTES
		{
			get
			{
				try
				{
					return (string)base[tableResources.RES_NOTESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_NOTES' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_NOTESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid BaseCalendarUniqueId
		{
			get
			{
				try
				{
					return (Guid)base[tableResources.BaseCalendarUniqueIdColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'BaseCalendarUniqueId' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.BaseCalendarUniqueIdColumn] = value;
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
					return (bool)base[tableResources.RES_REQUIRES_ENGAGEMENTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_REQUIRES_ENGAGEMENTS' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.RES_REQUIRES_ENGAGEMENTSColumn] = value;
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
					return (DateTime)base[tableResources.CREATED_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CREATED_DATE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.CREATED_DATEColumn] = value;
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
					return (DateTime)base[tableResources.MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MOD_DATE' in table 'Resources' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResources.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourcesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResources = (ResourcesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HAS_NOTESNull()
		{
			return IsNull(tableResources.RES_HAS_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HAS_NOTESNull()
		{
			base[tableResources.RES_HAS_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CAN_LEVELNull()
		{
			return IsNull(tableResources.RES_CAN_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CAN_LEVELNull()
		{
			base[tableResources.RES_CAN_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_ACCRUE_ATNull()
		{
			return IsNull(tableResources.RES_ACCRUE_ATColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_ACCRUE_ATNull()
		{
			base[tableResources.RES_ACCRUE_ATColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_BOOKING_TYPENull()
		{
			return IsNull(tableResources.RES_BOOKING_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_BOOKING_TYPENull()
		{
			base[tableResources.RES_BOOKING_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_INITIALSNull()
		{
			return IsNull(tableResources.RES_INITIALSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_INITIALSNull()
		{
			base[tableResources.RES_INITIALSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_PHONETICSNull()
		{
			return IsNull(tableResources.RES_PHONETICSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_PHONETICSNull()
		{
			base[tableResources.RES_PHONETICSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_MATERIAL_LABELNull()
		{
			return IsNull(tableResources.RES_MATERIAL_LABELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_MATERIAL_LABELNull()
		{
			base[tableResources.RES_MATERIAL_LABELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_RTF_NOTESNull()
		{
			return IsNull(tableResources.RES_RTF_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_RTF_NOTESNull()
		{
			base[tableResources.RES_RTF_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_ACCOUNTNull()
		{
			return IsNull(tableResources.WRES_ACCOUNTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_ACCOUNTNull()
		{
			base[tableResources.WRES_ACCOUNTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IS_WINDOWS_USERNull()
		{
			return IsNull(tableResources.RES_IS_WINDOWS_USERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IS_WINDOWS_USERNull()
		{
			base[tableResources.RES_IS_WINDOWS_USERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAILNull()
		{
			return IsNull(tableResources.WRES_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAILNull()
		{
			base[tableResources.WRES_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWRES_EMAIL_LANGUAGENull()
		{
			return IsNull(tableResources.WRES_EMAIL_LANGUAGEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWRES_EMAIL_LANGUAGENull()
		{
			base[tableResources.WRES_EMAIL_LANGUAGEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CHECKOUTBYNull()
		{
			return IsNull(tableResources.RES_CHECKOUTBYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CHECKOUTBYNull()
		{
			base[tableResources.RES_CHECKOUTBYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CHECKOUTDATENull()
		{
			return IsNull(tableResources.RES_CHECKOUTDATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CHECKOUTDATENull()
		{
			base[tableResources.RES_CHECKOUTDATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_FRIENDLY_NAMENull()
		{
			return IsNull(tableResources.RES_HYPERLINK_FRIENDLY_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_FRIENDLY_NAMENull()
		{
			base[tableResources.RES_HYPERLINK_FRIENDLY_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_ADDRESSNull()
		{
			return IsNull(tableResources.RES_HYPERLINK_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_ADDRESSNull()
		{
			base[tableResources.RES_HYPERLINK_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HYPERLINK_SUB_ADDRESSNull()
		{
			return IsNull(tableResources.RES_HYPERLINK_SUB_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HYPERLINK_SUB_ADDRESSNull()
		{
			base[tableResources.RES_HYPERLINK_SUB_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CODENull()
		{
			return IsNull(tableResources.RES_CODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CODENull()
		{
			base[tableResources.RES_CODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_GROUPNull()
		{
			return IsNull(tableResources.RES_GROUPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_GROUPNull()
		{
			base[tableResources.RES_GROUPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_EXTERNAL_IDNull()
		{
			return IsNull(tableResources.RES_EXTERNAL_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_EXTERNAL_IDNull()
		{
			base[tableResources.RES_EXTERNAL_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TIMESHEET_MGR_UIDNull()
		{
			return IsNull(tableResources.RES_TIMESHEET_MGR_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TIMESHEET_MGR_UIDNull()
		{
			base[tableResources.RES_TIMESHEET_MGR_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_DEF_ASSN_OWNERNull()
		{
			return IsNull(tableResources.RES_DEF_ASSN_OWNERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_DEF_ASSN_OWNERNull()
		{
			base[tableResources.RES_DEF_ASSN_OWNERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_HIRE_DATENull()
		{
			return IsNull(tableResources.RES_HIRE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_HIRE_DATENull()
		{
			base[tableResources.RES_HIRE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_TERMINATION_DATENull()
		{
			return IsNull(tableResources.RES_TERMINATION_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_TERMINATION_DATENull()
		{
			base[tableResources.RES_TERMINATION_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_IS_TEAMNull()
		{
			return IsNull(tableResources.RES_IS_TEAMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_IS_TEAMNull()
		{
			base[tableResources.RES_IS_TEAMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_EXCHANGE_SYNCNull()
		{
			return IsNull(tableResources.RES_EXCHANGE_SYNCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_EXCHANGE_SYNCNull()
		{
			base[tableResources.RES_EXCHANGE_SYNCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_EXCHANGE_EWS_URLNull()
		{
			return IsNull(tableResources.RES_EXCHANGE_EWS_URLColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_EXCHANGE_EWS_URLNull()
		{
			base[tableResources.RES_EXCHANGE_EWS_URLColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_CAL_OOF_EXCHANGE_SYNCNull()
		{
			return IsNull(tableResources.RES_CAL_OOF_EXCHANGE_SYNCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_CAL_OOF_EXCHANGE_SYNCNull()
		{
			base[tableResources.RES_CAL_OOF_EXCHANGE_SYNCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COST_CENTERNull()
		{
			return IsNull(tableResources.RES_COST_CENTERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COST_CENTERNull()
		{
			base[tableResources.RES_COST_CENTERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_NOTESNull()
		{
			return IsNull(tableResources.RES_NOTESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_NOTESNull()
		{
			base[tableResources.RES_NOTESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBaseCalendarUniqueIdNull()
		{
			return IsNull(tableResources.BaseCalendarUniqueIdColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBaseCalendarUniqueIdNull()
		{
			base[tableResources.BaseCalendarUniqueIdColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_REQUIRES_ENGAGEMENTSNull()
		{
			return IsNull(tableResources.RES_REQUIRES_ENGAGEMENTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_REQUIRES_ENGAGEMENTSNull()
		{
			base[tableResources.RES_REQUIRES_ENGAGEMENTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCREATED_DATENull()
		{
			return IsNull(tableResources.CREATED_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCREATED_DATENull()
		{
			base[tableResources.CREATED_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOD_DATENull()
		{
			return IsNull(tableResources.MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOD_DATENull()
		{
			base[tableResources.MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow[] GetResourceCustomFieldsRows()
		{
			if (base.Table.ChildRelations["ResourcesResourceCustomFields"] == null)
			{
				return new ResourceCustomFieldsRow[0];
			}
			return (ResourceCustomFieldsRow[])GetChildRows(base.Table.ChildRelations["ResourcesResourceCustomFields"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow[] GetCalendarExceptionsRows()
		{
			if (base.Table.ChildRelations["ResourcesCalendarExceptions"] == null)
			{
				return new CalendarExceptionsRow[0];
			}
			return (CalendarExceptionsRow[])GetChildRows(base.Table.ChildRelations["ResourcesCalendarExceptions"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceRatesRow[] GetResourceRatesRows()
		{
			if (base.Table.ChildRelations["ResourcesResourceRates"] == null)
			{
				return new ResourceRatesRow[0];
			}
			return (ResourceRatesRow[])GetChildRows(base.Table.ChildRelations["ResourcesResourceRates"]);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceAvailabilitiesRow[] GetResourceAvailabilitiesRows()
		{
			if (base.Table.ChildRelations["ResourcesResourceAvailabilities"] == null)
			{
				return new ResourceAvailabilitiesRow[0];
			}
			return (ResourceAvailabilitiesRow[])GetChildRows(base.Table.ChildRelations["ResourcesResourceAvailabilities"]);
		}
	}

	public class ResourceCustomFieldsRow : DataRow
	{
		private ResourceCustomFieldsDataTable tableResourceCustomFields;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid CUSTOM_FIELD_UID
		{
			get
			{
				return (Guid)base[tableResourceCustomFields.CUSTOM_FIELD_UIDColumn];
			}
			set
			{
				base[tableResourceCustomFields.CUSTOM_FIELD_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableResourceCustomFields.RES_UIDColumn];
			}
			set
			{
				base[tableResourceCustomFields.RES_UIDColumn] = value;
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
					return (Guid)base[tableResourceCustomFields.MD_PROP_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_UID' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.MD_PROP_UIDColumn] = value;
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
					return (bool)base[tableResourceCustomFields.FLAG_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FLAG_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.FLAG_VALUEColumn] = value;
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
					return (int)base[tableResourceCustomFields.MD_PROP_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_ID' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.MD_PROP_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MD_PROP_NAME
		{
			get
			{
				try
				{
					return (string)base[tableResourceCustomFields.MD_PROP_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'MD_PROP_NAME' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.MD_PROP_NAMEColumn] = value;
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
					return (string)base[tableResourceCustomFields.TEXT_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TEXT_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.TEXT_VALUEColumn] = value;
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
					return (byte)base[tableResourceCustomFields.FIELD_TYPE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FIELD_TYPE_ENUM' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.FIELD_TYPE_ENUMColumn] = value;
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
					return (DateTime)base[tableResourceCustomFields.DATE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DATE_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.DATE_VALUEColumn] = value;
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
					return (Guid)base[tableResourceCustomFields.CODE_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'CODE_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.CODE_VALUEColumn] = value;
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
					return (int)base[tableResourceCustomFields.DUR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.DUR_VALUEColumn] = value;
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
					return (decimal)base[tableResourceCustomFields.NUM_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'NUM_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.NUM_VALUEColumn] = value;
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
					return (byte)base[tableResourceCustomFields.DUR_FMTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DUR_FMT' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.DUR_FMTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int INDICATOR_VALUE
		{
			get
			{
				try
				{
					return (int)base[tableResourceCustomFields.INDICATOR_VALUEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'INDICATOR_VALUE' in table 'ResourceCustomFields' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceCustomFields.INDICATOR_VALUEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow ResourcesRow
		{
			get
			{
				return (ResourcesRow)GetParentRow(base.Table.ParentRelations["ResourcesResourceCustomFields"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["ResourcesResourceCustomFields"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceCustomFieldsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResourceCustomFields = (ResourceCustomFieldsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_UIDNull()
		{
			return IsNull(tableResourceCustomFields.MD_PROP_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_UIDNull()
		{
			base[tableResourceCustomFields.MD_PROP_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFLAG_VALUENull()
		{
			return IsNull(tableResourceCustomFields.FLAG_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFLAG_VALUENull()
		{
			base[tableResourceCustomFields.FLAG_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_IDNull()
		{
			return IsNull(tableResourceCustomFields.MD_PROP_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_IDNull()
		{
			base[tableResourceCustomFields.MD_PROP_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMD_PROP_NAMENull()
		{
			return IsNull(tableResourceCustomFields.MD_PROP_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMD_PROP_NAMENull()
		{
			base[tableResourceCustomFields.MD_PROP_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTEXT_VALUENull()
		{
			return IsNull(tableResourceCustomFields.TEXT_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTEXT_VALUENull()
		{
			base[tableResourceCustomFields.TEXT_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFIELD_TYPE_ENUMNull()
		{
			return IsNull(tableResourceCustomFields.FIELD_TYPE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFIELD_TYPE_ENUMNull()
		{
			base[tableResourceCustomFields.FIELD_TYPE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDATE_VALUENull()
		{
			return IsNull(tableResourceCustomFields.DATE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDATE_VALUENull()
		{
			base[tableResourceCustomFields.DATE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCODE_VALUENull()
		{
			return IsNull(tableResourceCustomFields.CODE_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCODE_VALUENull()
		{
			base[tableResourceCustomFields.CODE_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_VALUENull()
		{
			return IsNull(tableResourceCustomFields.DUR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_VALUENull()
		{
			base[tableResourceCustomFields.DUR_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNUM_VALUENull()
		{
			return IsNull(tableResourceCustomFields.NUM_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNUM_VALUENull()
		{
			base[tableResourceCustomFields.NUM_VALUEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDUR_FMTNull()
		{
			return IsNull(tableResourceCustomFields.DUR_FMTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDUR_FMTNull()
		{
			base[tableResourceCustomFields.DUR_FMTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsINDICATOR_VALUENull()
		{
			return IsNull(tableResourceCustomFields.INDICATOR_VALUEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetINDICATOR_VALUENull()
		{
			base[tableResourceCustomFields.INDICATOR_VALUEColumn] = Convert.DBNull;
		}
	}

	public class CalendarExceptionsRow : DataRow
	{
		private CalendarExceptionsDataTable tableCalendarExceptions;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableCalendarExceptions.RES_UIDColumn];
			}
			set
			{
				base[tableCalendarExceptions.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Name
		{
			get
			{
				return (string)base[tableCalendarExceptions.NameColumn];
			}
			set
			{
				base[tableCalendarExceptions.NameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime Start
		{
			get
			{
				return (DateTime)base[tableCalendarExceptions.StartColumn];
			}
			set
			{
				base[tableCalendarExceptions.StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime Finish
		{
			get
			{
				return (DateTime)base[tableCalendarExceptions.FinishColumn];
			}
			set
			{
				base[tableCalendarExceptions.FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift1Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift1StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift1Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift1StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift1Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift1FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift1Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift1FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift2Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift2StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift2Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift2StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift2Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift2FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift2Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift2FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift3Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift3StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift3Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift3StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift3Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift3FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift3Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift3FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift4Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift4StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift4Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift4StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift4Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift4FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift4Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift4FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift5Start
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift5StartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift5Start' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift5StartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Shift5Finish
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.Shift5FinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Shift5Finish' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.Shift5FinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceType
		{
			get
			{
				return (int)base[tableCalendarExceptions.RecurrenceTypeColumn];
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceFrequency
		{
			get
			{
				return (int)base[tableCalendarExceptions.RecurrenceFrequencyColumn];
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceFrequencyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceDays
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrenceDaysColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrenceDays' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceDaysColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceMonthDay
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrenceMonthDayColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrenceMonthDay' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceMonthDayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrenceMonth
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrenceMonthColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrenceMonth' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrenceMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RecurrencePosition
		{
			get
			{
				try
				{
					return (int)base[tableCalendarExceptions.RecurrencePositionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RecurrencePosition' in table 'CalendarExceptions' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCalendarExceptions.RecurrencePositionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow ResourcesRow
		{
			get
			{
				return (ResourcesRow)GetParentRow(base.Table.ParentRelations["ResourcesCalendarExceptions"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["ResourcesCalendarExceptions"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CalendarExceptionsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCalendarExceptions = (CalendarExceptionsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift1StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift1StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift1StartNull()
		{
			base[tableCalendarExceptions.Shift1StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift1FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift1FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift1FinishNull()
		{
			base[tableCalendarExceptions.Shift1FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift2StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift2StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift2StartNull()
		{
			base[tableCalendarExceptions.Shift2StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift2FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift2FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift2FinishNull()
		{
			base[tableCalendarExceptions.Shift2FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift3StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift3StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift3StartNull()
		{
			base[tableCalendarExceptions.Shift3StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift3FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift3FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift3FinishNull()
		{
			base[tableCalendarExceptions.Shift3FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift4StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift4StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift4StartNull()
		{
			base[tableCalendarExceptions.Shift4StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift4FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift4FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift4FinishNull()
		{
			base[tableCalendarExceptions.Shift4FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift5StartNull()
		{
			return IsNull(tableCalendarExceptions.Shift5StartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift5StartNull()
		{
			base[tableCalendarExceptions.Shift5StartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShift5FinishNull()
		{
			return IsNull(tableCalendarExceptions.Shift5FinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShift5FinishNull()
		{
			base[tableCalendarExceptions.Shift5FinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrenceDaysNull()
		{
			return IsNull(tableCalendarExceptions.RecurrenceDaysColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrenceDaysNull()
		{
			base[tableCalendarExceptions.RecurrenceDaysColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrenceMonthDayNull()
		{
			return IsNull(tableCalendarExceptions.RecurrenceMonthDayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrenceMonthDayNull()
		{
			base[tableCalendarExceptions.RecurrenceMonthDayColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrenceMonthNull()
		{
			return IsNull(tableCalendarExceptions.RecurrenceMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrenceMonthNull()
		{
			base[tableCalendarExceptions.RecurrenceMonthColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecurrencePositionNull()
		{
			return IsNull(tableCalendarExceptions.RecurrencePositionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecurrencePositionNull()
		{
			base[tableCalendarExceptions.RecurrencePositionColumn] = Convert.DBNull;
		}
	}

	public class ResourceRatesRow : DataRow
	{
		private ResourceRatesDataTable tableResourceRates;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableResourceRates.RES_UIDColumn];
			}
			set
			{
				base[tableResourceRates.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int RES_RATE_TABLE
		{
			get
			{
				return (int)base[tableResourceRates.RES_RATE_TABLEColumn];
			}
			set
			{
				base[tableResourceRates.RES_RATE_TABLEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_RATE_EFFECTIVE_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableResourceRates.RES_RATE_EFFECTIVE_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_RATE_EFFECTIVE_DATE' in table 'ResourceRates' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceRates.RES_RATE_EFFECTIVE_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_STD_RATE
		{
			get
			{
				try
				{
					return (double)base[tableResourceRates.RES_STD_RATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_STD_RATE' in table 'ResourceRates' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceRates.RES_STD_RATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_OVT_RATE
		{
			get
			{
				try
				{
					return (double)base[tableResourceRates.RES_OVT_RATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_OVT_RATE' in table 'ResourceRates' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceRates.RES_OVT_RATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_COST_PER_USE
		{
			get
			{
				try
				{
					return (double)base[tableResourceRates.RES_COST_PER_USEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_COST_PER_USE' in table 'ResourceRates' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceRates.RES_COST_PER_USEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow ResourcesRow
		{
			get
			{
				return (ResourcesRow)GetParentRow(base.Table.ParentRelations["ResourcesResourceRates"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["ResourcesResourceRates"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceRatesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResourceRates = (ResourceRatesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_RATE_EFFECTIVE_DATENull()
		{
			return IsNull(tableResourceRates.RES_RATE_EFFECTIVE_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_RATE_EFFECTIVE_DATENull()
		{
			base[tableResourceRates.RES_RATE_EFFECTIVE_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_STD_RATENull()
		{
			return IsNull(tableResourceRates.RES_STD_RATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_STD_RATENull()
		{
			base[tableResourceRates.RES_STD_RATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_OVT_RATENull()
		{
			return IsNull(tableResourceRates.RES_OVT_RATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_OVT_RATENull()
		{
			base[tableResourceRates.RES_OVT_RATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_COST_PER_USENull()
		{
			return IsNull(tableResourceRates.RES_COST_PER_USEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_COST_PER_USENull()
		{
			base[tableResourceRates.RES_COST_PER_USEColumn] = Convert.DBNull;
		}
	}

	public class ResourceAvailabilitiesRow : DataRow
	{
		private ResourceAvailabilitiesDataTable tableResourceAvailabilities;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid RES_UID
		{
			get
			{
				return (Guid)base[tableResourceAvailabilities.RES_UIDColumn];
			}
			set
			{
				base[tableResourceAvailabilities.RES_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_AVAIL_FROM
		{
			get
			{
				try
				{
					return (DateTime)base[tableResourceAvailabilities.RES_AVAIL_FROMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AVAIL_FROM' in table 'ResourceAvailabilities' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceAvailabilities.RES_AVAIL_FROMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime RES_AVAIL_TO
		{
			get
			{
				try
				{
					return (DateTime)base[tableResourceAvailabilities.RES_AVAIL_TOColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AVAIL_TO' in table 'ResourceAvailabilities' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceAvailabilities.RES_AVAIL_TOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double RES_AVAIL_UNITS
		{
			get
			{
				try
				{
					return (double)base[tableResourceAvailabilities.RES_AVAIL_UNITSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'RES_AVAIL_UNITS' in table 'ResourceAvailabilities' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceAvailabilities.RES_AVAIL_UNITSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow ResourcesRow
		{
			get
			{
				return (ResourcesRow)GetParentRow(base.Table.ParentRelations["ResourcesResourceAvailabilities"]);
			}
			set
			{
				SetParentRow(value, base.Table.ParentRelations["ResourcesResourceAvailabilities"]);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceAvailabilitiesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResourceAvailabilities = (ResourceAvailabilitiesDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AVAIL_FROMNull()
		{
			return IsNull(tableResourceAvailabilities.RES_AVAIL_FROMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AVAIL_FROMNull()
		{
			base[tableResourceAvailabilities.RES_AVAIL_FROMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AVAIL_TONull()
		{
			return IsNull(tableResourceAvailabilities.RES_AVAIL_TOColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AVAIL_TONull()
		{
			base[tableResourceAvailabilities.RES_AVAIL_TOColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRES_AVAIL_UNITSNull()
		{
			return IsNull(tableResourceAvailabilities.RES_AVAIL_UNITSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRES_AVAIL_UNITSNull()
		{
			base[tableResourceAvailabilities.RES_AVAIL_UNITSColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourcesRowChangeEvent : EventArgs
	{
		private ResourcesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourcesRowChangeEvent(ResourcesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourceCustomFieldsRowChangeEvent : EventArgs
	{
		private ResourceCustomFieldsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceCustomFieldsRowChangeEvent(ResourceCustomFieldsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CalendarExceptionsRowChangeEvent : EventArgs
	{
		private CalendarExceptionsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CalendarExceptionsRowChangeEvent(CalendarExceptionsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourceRatesRowChangeEvent : EventArgs
	{
		private ResourceRatesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceRatesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceRatesRowChangeEvent(ResourceRatesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourceAvailabilitiesRowChangeEvent : EventArgs
	{
		private ResourceAvailabilitiesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceAvailabilitiesRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceAvailabilitiesRowChangeEvent(ResourceAvailabilitiesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ResourcesDataTable tableResources;

	private ResourceCustomFieldsDataTable tableResourceCustomFields;

	private CalendarExceptionsDataTable tableCalendarExceptions;

	private ResourceRatesDataTable tableResourceRates;

	private ResourceAvailabilitiesDataTable tableResourceAvailabilities;

	private DataRelation relationResourcesResourceCustomFields;

	private DataRelation relationResourcesCalendarExceptions;

	private DataRelation relationResourcesResourceRates;

	private DataRelation relationResourcesResourceAvailabilities;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourcesDataTable Resources => tableResources;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceCustomFieldsDataTable ResourceCustomFields => tableResourceCustomFields;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CalendarExceptionsDataTable CalendarExceptions => tableCalendarExceptions;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceRatesDataTable ResourceRates => tableResourceRates;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceAvailabilitiesDataTable ResourceAvailabilities => tableResourceAvailabilities;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ResourceCustomFields, "NUM_VALUE", "RES_UID", "CUSTOM_FIELD_UID", "INDICATOR_VALUE", "TEXT_VALUE", "DUR_FMT", "DATE_VALUE", "MD_PROP_UID", "MD_PROP_ID", "MD_PROP_NAME", "FIELD_TYPE_ENUM", "DUR_VALUE", "CODE_VALUE", "FLAG_VALUE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(Resources, "RES_EXCHANGE_SYNC", "WRES_EMAIL", "RES_DEF_ASSN_OWNER", "CREATED_DATE", "RES_TIMESHEET_MGR_UID", "RES_GROUP", "RES_CHECKOUTBY", "RES_NOTES", "RES_EXTERNAL_ID", "RES_CODE", "RES_HIRE_DATE", "RES_EXCHANGE_EWS_URL", "RES_HYPERLINK_FRIENDLY_NAME", "MOD_DATE", "RES_NAME", "RES_TYPE", "RES_MATERIAL_LABEL", "RES_IS_WINDOWS_USER", "RES_COST_CENTER", "RES_UID", "RES_HYPERLINK_SUB_ADDRESS", "RES_INITIALS", "RES_CHECKOUTDATE", "RES_REQUIRES_ENGAGEMENTS", "RES_ACCRUE_AT", "RES_HYPERLINK_ADDRESS", "RES_CAL_OOF_EXCHANGE_SYNC", "RES_RTF_NOTES", "BaseCalendarUniqueId", "RES_PHONETICS", "RES_HAS_NOTES", "RES_IS_TEAM", "RES_ID", "RES_CAN_LEVEL", "RES_TERMINATION_DATE", "WRES_ACCOUNT", "WRES_EMAIL_LANGUAGE", "RES_BOOKING_TYPE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ResourceAvailabilities, "RES_AVAIL_TO", "RES_UID", "RES_AVAIL_UNITS", "RES_AVAIL_FROM");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ResourceRates, "RES_COST_PER_USE", "RES_UID", "RES_OVT_RATE", "RES_RATE_EFFECTIVE_DATE", "RES_RATE_TABLE", "RES_STD_RATE");
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CalendarExceptions, "Shift1Start", "RES_UID", "RecurrenceMonth", "RecurrenceFrequency", "RecurrenceType", "Start", "Shift4Start", "Shift3Finish", "RecurrencePosition", "RecurrenceMonthDay", "Shift1Finish", "RecurrenceDays", "Finish", "Shift2Start", "Shift3Start", "Shift5Start", "Name", "Shift4Finish", "Shift2Finish", "Shift5Finish");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceDataSet()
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
	protected ResourceDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Resources"] != null)
			{
				base.Tables.Add(new ResourcesDataTable(dataSet.Tables["Resources"]));
			}
			if (dataSet.Tables["ResourceCustomFields"] != null)
			{
				base.Tables.Add(new ResourceCustomFieldsDataTable(dataSet.Tables["ResourceCustomFields"]));
			}
			if (dataSet.Tables["CalendarExceptions"] != null)
			{
				base.Tables.Add(new CalendarExceptionsDataTable(dataSet.Tables["CalendarExceptions"]));
			}
			if (dataSet.Tables["ResourceRates"] != null)
			{
				base.Tables.Add(new ResourceRatesDataTable(dataSet.Tables["ResourceRates"]));
			}
			if (dataSet.Tables["ResourceAvailabilities"] != null)
			{
				base.Tables.Add(new ResourceAvailabilitiesDataTable(dataSet.Tables["ResourceAvailabilities"]));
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
		ResourceDataSet resourceDataSet = (ResourceDataSet)base.Clone();
		resourceDataSet.InitVars();
		resourceDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return resourceDataSet;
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
			if (dataSet.Tables["Resources"] != null)
			{
				base.Tables.Add(new ResourcesDataTable(dataSet.Tables["Resources"]));
			}
			if (dataSet.Tables["ResourceCustomFields"] != null)
			{
				base.Tables.Add(new ResourceCustomFieldsDataTable(dataSet.Tables["ResourceCustomFields"]));
			}
			if (dataSet.Tables["CalendarExceptions"] != null)
			{
				base.Tables.Add(new CalendarExceptionsDataTable(dataSet.Tables["CalendarExceptions"]));
			}
			if (dataSet.Tables["ResourceRates"] != null)
			{
				base.Tables.Add(new ResourceRatesDataTable(dataSet.Tables["ResourceRates"]));
			}
			if (dataSet.Tables["ResourceAvailabilities"] != null)
			{
				base.Tables.Add(new ResourceAvailabilitiesDataTable(dataSet.Tables["ResourceAvailabilities"]));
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
		tableResources = (ResourcesDataTable)base.Tables["Resources"];
		if (initTable && tableResources != null)
		{
			tableResources.InitVars();
		}
		tableResourceCustomFields = (ResourceCustomFieldsDataTable)base.Tables["ResourceCustomFields"];
		if (initTable && tableResourceCustomFields != null)
		{
			tableResourceCustomFields.InitVars();
		}
		tableCalendarExceptions = (CalendarExceptionsDataTable)base.Tables["CalendarExceptions"];
		if (initTable && tableCalendarExceptions != null)
		{
			tableCalendarExceptions.InitVars();
		}
		tableResourceRates = (ResourceRatesDataTable)base.Tables["ResourceRates"];
		if (initTable && tableResourceRates != null)
		{
			tableResourceRates.InitVars();
		}
		tableResourceAvailabilities = (ResourceAvailabilitiesDataTable)base.Tables["ResourceAvailabilities"];
		if (initTable && tableResourceAvailabilities != null)
		{
			tableResourceAvailabilities.InitVars();
		}
		relationResourcesResourceCustomFields = Relations["ResourcesResourceCustomFields"];
		relationResourcesCalendarExceptions = Relations["ResourcesCalendarExceptions"];
		relationResourcesResourceRates = Relations["ResourcesResourceRates"];
		relationResourcesResourceAvailabilities = Relations["ResourcesResourceAvailabilities"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ResourceDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ResourceDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableResources = new ResourcesDataTable();
		base.Tables.Add(tableResources);
		tableResourceCustomFields = new ResourceCustomFieldsDataTable();
		base.Tables.Add(tableResourceCustomFields);
		tableCalendarExceptions = new CalendarExceptionsDataTable();
		base.Tables.Add(tableCalendarExceptions);
		tableResourceRates = new ResourceRatesDataTable();
		base.Tables.Add(tableResourceRates);
		tableResourceAvailabilities = new ResourceAvailabilitiesDataTable();
		base.Tables.Add(tableResourceAvailabilities);
		ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint("ResourcesResourceCustomFields", new DataColumn[1] { tableResources.RES_UIDColumn }, new DataColumn[1] { tableResourceCustomFields.RES_UIDColumn });
		tableResourceCustomFields.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("ResourcesCalendarExceptions", new DataColumn[1] { tableResources.RES_UIDColumn }, new DataColumn[1] { tableCalendarExceptions.RES_UIDColumn });
		tableCalendarExceptions.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("ResourcesResourceRates", new DataColumn[1] { tableResources.RES_UIDColumn }, new DataColumn[1] { tableResourceRates.RES_UIDColumn });
		tableResourceRates.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		foreignKeyConstraint = new ForeignKeyConstraint("ResourcesResourceAvailabilities", new DataColumn[1] { tableResources.RES_UIDColumn }, new DataColumn[1] { tableResourceAvailabilities.RES_UIDColumn });
		tableResourceAvailabilities.Constraints.Add(foreignKeyConstraint);
		foreignKeyConstraint.AcceptRejectRule = AcceptRejectRule.None;
		foreignKeyConstraint.DeleteRule = Rule.Cascade;
		foreignKeyConstraint.UpdateRule = Rule.Cascade;
		relationResourcesResourceCustomFields = new DataRelation("ResourcesResourceCustomFields", new DataColumn[1] { tableResources.RES_UIDColumn }, new DataColumn[1] { tableResourceCustomFields.RES_UIDColumn }, createConstraints: false);
		Relations.Add(relationResourcesResourceCustomFields);
		relationResourcesCalendarExceptions = new DataRelation("ResourcesCalendarExceptions", new DataColumn[1] { tableResources.RES_UIDColumn }, new DataColumn[1] { tableCalendarExceptions.RES_UIDColumn }, createConstraints: false);
		Relations.Add(relationResourcesCalendarExceptions);
		relationResourcesResourceRates = new DataRelation("ResourcesResourceRates", new DataColumn[1] { tableResources.RES_UIDColumn }, new DataColumn[1] { tableResourceRates.RES_UIDColumn }, createConstraints: false);
		Relations.Add(relationResourcesResourceRates);
		relationResourcesResourceAvailabilities = new DataRelation("ResourcesResourceAvailabilities", new DataColumn[1] { tableResources.RES_UIDColumn }, new DataColumn[1] { tableResourceAvailabilities.RES_UIDColumn }, createConstraints: false);
		Relations.Add(relationResourcesResourceAvailabilities);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResources()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResourceCustomFields()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCalendarExceptions()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResourceRates()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResourceAvailabilities()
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
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = resourceDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = resourceDataSet.GetSchemaSerializable();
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
