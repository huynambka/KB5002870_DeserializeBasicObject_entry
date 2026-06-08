using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ResourceDalBase : DAL.SubDal
{
	protected class ResIdentifierUpdateItemsUdtRecord
	{
		internal Guid RES_UID;

		internal string RES_IDENTIFIER;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ResIdentifierUpdateItemsUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RES_IDENTIFIER", SqlDbType.NVarChar, 255L));
			foreach (ResIdentifierUpdateItemsUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.RES_UID, udtRecord.RES_IDENTIFIER);
				yield return sqlRecord;
			}
		}
	}

	protected class ResourceDeletionInfoUdtRecord
	{
		internal Guid RES_UID;

		internal int DELETED_REV_COUNTER;

		internal static IList<ResourceDeletionInfoUdtRecord> FromTable(DataTable inputTable, string[] ignoreFields)
		{
			bool flag = ignoreFields.Contains("RES_UID");
			bool flag2 = ignoreFields.Contains("DELETED_REV_COUNTER");
			List<ResourceDeletionInfoUdtRecord> list = new List<ResourceDeletionInfoUdtRecord>();
			if (inputTable == null)
			{
				return list;
			}
			foreach (DataRow row in inputTable.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					ResourceDeletionInfoUdtRecord resourceDeletionInfoUdtRecord = new ResourceDeletionInfoUdtRecord();
					if (!flag)
					{
						resourceDeletionInfoUdtRecord.RES_UID = row.Field<Guid>("RES_UID");
					}
					if (!flag2)
					{
						resourceDeletionInfoUdtRecord.DELETED_REV_COUNTER = row.Field<int>("DELETED_REV_COUNTER");
					}
					list.Add(resourceDeletionInfoUdtRecord);
				}
			}
			return list;
		}

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ResourceDeletionInfoUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("DELETED_REV_COUNTER", SqlDbType.Int));
			foreach (ResourceDeletionInfoUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.RES_UID, udtRecord.DELETED_REV_COUNTER);
				yield return sqlRecord;
			}
		}
	}

	public class ProjectResourceCalendarInfoUdtRecord
	{
		internal Guid PROJ_UID;

		internal Guid CAL_UID;

		internal byte[] CAL_INFO;

		internal static IList<ProjectResourceCalendarInfoUdtRecord> FromTable(DataTable inputTable, string[] ignoreFields)
		{
			bool flag = ignoreFields.Contains("PROJ_UID");
			bool flag2 = ignoreFields.Contains("CAL_UID");
			bool flag3 = ignoreFields.Contains("CAL_INFO");
			List<ProjectResourceCalendarInfoUdtRecord> list = new List<ProjectResourceCalendarInfoUdtRecord>();
			if (inputTable == null)
			{
				return list;
			}
			foreach (DataRow row in inputTable.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					ProjectResourceCalendarInfoUdtRecord projectResourceCalendarInfoUdtRecord = new ProjectResourceCalendarInfoUdtRecord();
					if (!flag)
					{
						projectResourceCalendarInfoUdtRecord.PROJ_UID = row.Field<Guid>("PROJ_UID");
					}
					if (!flag2)
					{
						projectResourceCalendarInfoUdtRecord.CAL_UID = row.Field<Guid>("CAL_UID");
					}
					if (!flag3)
					{
						projectResourceCalendarInfoUdtRecord.CAL_INFO = row.Field<byte[]>("CAL_INFO");
					}
					list.Add(projectResourceCalendarInfoUdtRecord);
				}
			}
			return list;
		}

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ProjectResourceCalendarInfoUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("CAL_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("CAL_INFO", SqlDbType.VarBinary, -1L));
			foreach (ProjectResourceCalendarInfoUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.PROJ_UID, udtRecord.CAL_UID, udtRecord.CAL_INFO);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class GetDBCleanableResourcesResourceDataSet : ResourceDataSet, ISerializable
	{
		public GetDBCleanableResourcesResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetDBCleanableResourcesFilterByNameOrEmailResourceDataSet : ResourceDataSet, ISerializable
	{
		public GetDBCleanableResourcesFilterByNameOrEmailResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetResClaimAccountByUidResourceDataSet : ResourceDataSet, ISerializable
	{
		public GetResClaimAccountByUidResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_NAME");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetResUidsByWresClaimsAccountsResourceDataSet : ResourceDataSet, ISerializable
	{
		public GetResUidsByWresClaimsAccountsResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_NAME");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GuidsToNamesResourceDataSet : ResourceDataSet, ISerializable
	{
		public GuidsToNamesResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadAssignableResourcesResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadAssignableResourcesResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadMinimalDataByUIDListResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadMinimalDataByUIDListResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResourceByLoginNameResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadResourceByLoginNameResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResourceDataForResourceCenterResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadResourceDataForResourceCenterResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResourceDataForResourceCenterByIdsResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadResourceDataForResourceCenterByIdsResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResourceListResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadResourceListResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResourceListByDepartmentResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadResourceListByDepartmentResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResourcesWithoutFacResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadResourcesWithoutFacResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			DataColumnCollection columns2 = base.ResourceCustomFields.Columns;
			columns2.Remove("MD_PROP_NAME");
			columns2.Remove("INDICATOR_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResourceTypesResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadResourceTypesResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_NAME");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserAuthorizationResourceAuthorizationDataSet : ResourceAuthorizationDataSet, ISerializable
	{
		public ReadUserAuthorizationResourceAuthorizationDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_PREVENT_ADSYNC");
			columns.Remove("RES_EXCHANGE_SYNC");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceAuthorizationDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserAuthorizationSummaryResourceAuthorizationDataSet : ResourceAuthorizationDataSet, ISerializable
	{
		public ReadUserAuthorizationSummaryResourceAuthorizationDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_PREVENT_ADSYNC");
			columns.Remove("RES_EXCHANGE_SYNC");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceAuthorizationDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserAuthorizationSummaryWithoutLastConnectDateResourceAuthorizationDataSet : ResourceAuthorizationDataSet, ISerializable
	{
		public ReadUserAuthorizationSummaryWithoutLastConnectDateResourceAuthorizationDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_PREVENT_ADSYNC");
			columns.Remove("RES_EXCHANGE_SYNC");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceAuthorizationDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserAuthorizationWithoutLastConnectDateResourceAuthorizationDataSet : ResourceAuthorizationDataSet, ISerializable
	{
		public ReadUserAuthorizationWithoutLastConnectDateResourceAuthorizationDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_PREVENT_ADSYNC");
			columns.Remove("RES_EXCHANGE_SYNC");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceAuthorizationDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserListResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadUserListResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserListActiveResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadUserListActiveResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserListInactiveResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadUserListInactiveResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUsersAndResourcesForAdSyncResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadUsersAndResourcesForAdSyncResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserSummariesActiveResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadUserSummariesActiveResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserSummariesAllResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadUserSummariesAllResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserSummariesFilterByNameOrEmailResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadUserSummariesFilterByNameOrEmailResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadUserSummaryResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadUserSummaryResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadValidationDataByUidListResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadValidationDataByUidListResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadWorkResourcesResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadWorkResourcesResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_NAME");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class UserGuidsToNamesResourceDataSet : ResourceDataSet, ISerializable
	{
		public UserGuidsToNamesResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_TYPE");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal ResourceDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public bool CheckRBSValue(Guid resUid, Guid callingResUid, Guid candidateRbs)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@calling_res_uid", callingResUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@candidate_rbs", candidateRbs, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@rbs_valid", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CheckRBSValue", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return (bool)sqlParameter4.Value;
	}

	public void DeleteResourceCustomFields_Published(Guid resUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DeleteResourceCustomFields_Published", sqlParameter, sqlParameter2, sqlParameter3);
	}

	protected void DeleteResources_Published(IEnumerable<ResourceDeletionInfoUdtRecord> resUids, bool deleteUsers)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", ResourceDeletionInfoUdtRecord.ToSqlDataRecords(resUids), "ResourceDeletionInfo");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@delete_users", deleteUsers, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DeleteResources_Published", sqlParameter, sqlParameter2);
	}

	public DataSet ExportResourceData(Guid resourceUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportResourceData", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ResourceUID"] };
		dataSet.Tables[0].TableName = "ResourceData";
		dataSet.Tables[1].TableName = "CustomFields";
		dataSet.Tables[2].TableName = "DefaultAssignmentOwnerResources";
		return dataSet;
	}

	public ReportingResourceDataSet GetAllResourcesData()
	{
		ReportingResourceDataSet reportingResourceDataSet = new ReportingResourceDataSet();
		reportingResourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceDataSet, new string[1] { "ResourceData" }, "MSP_GetAllResourcesData");
		return reportingResourceDataSet;
	}

	public ReportingResourceDataSet GetAllResourcesUsingBaseCalendarData(Guid baseCalendarUid)
	{
		ReportingResourceDataSet reportingResourceDataSet = new ReportingResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@BaseCalendarUID", baseCalendarUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingResourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceDataSet, new string[1] { "ResourceData" }, "MSP_GetAllResourcesUsingBaseCalendarData", sqlParameter);
		return reportingResourceDataSet;
	}

	public DataSet GetAvailAndRateTableBlobs(string resUidsAvail, string resUidsRates)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uids_avail", resUidsAvail, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uids_rates", resUidsRates, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GetAvailAndRateTableBlobs", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["RES_UID"] };
		dataSet.Tables[1].PrimaryKey = new DataColumn[1] { dataSet.Tables[1].Columns["RES_UID"] };
		dataSet.Tables[0].TableName = "Availability";
		dataSet.Tables[1].TableName = "Rates";
		return dataSet;
	}

	public IProjectServerDataReader GetResourceCustomFieldValues(Guid resourceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_GetResourceCustomFieldValues", sqlParameter);
	}

	public ReportingResourceDataSet GetResourceData(Guid resourceUid)
	{
		ReportingResourceDataSet reportingResourceDataSet = new ReportingResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingResourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceDataSet, new string[1] { "ResourceData" }, "MSP_GetResourceData", sqlParameter);
		return reportingResourceDataSet;
	}

	public ReportingItemsListDataSet GetExistingEnterpriseResourcesList()
	{
		ReportingItemsListDataSet reportingItemsListDataSet = new ReportingItemsListDataSet();
		reportingItemsListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingItemsListDataSet, new string[1] { "ItemsList" }, "MSP_REPORTING_GET_EXISTING_ENTERPRISE_RESOURCES_LIST");
		return reportingItemsListDataSet;
	}

	public ReportingResourcesListDataSet GetListOfAllEnterpriseResources()
	{
		ReportingResourcesListDataSet reportingResourcesListDataSet = new ReportingResourcesListDataSet();
		reportingResourcesListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourcesListDataSet, new string[1] { "ListOfResources" }, "MSP_REPORTING_GET_LIST_OF_ALL_ENTERPRISE_RESOURCES");
		return reportingResourcesListDataSet;
	}

	public ReportingResourceUIDListDataSet GetResourcesAffectedByBaseCalendar(Guid calendarUid)
	{
		ReportingResourceUIDListDataSet reportingResourceUIDListDataSet = new ReportingResourceUIDListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CalendarUID", calendarUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingResourceUIDListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceUIDListDataSet, new string[1] { "ListOfResourceUid" }, "MSP_REPORTING_GET_RESOURCES_AFFECTED_BY_BASE_CALENDAR", sqlParameter);
		return reportingResourceUIDListDataSet;
	}

	public DataSet ResIDtoResUID(ISet<int> resIds)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_ids", DAL.SubDal.IEnumerableToSqlDataRecords(resIds, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		FillTypedDataSet(dataSet, new string[0], "MSP_ResIDtoResUID", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["RES_ID"] };
		dataSet.Tables[0].TableName = "Resources";
		return dataSet;
	}

	public void ActivateResources(string resList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_list", resList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_ActivateResources", sqlParameter);
	}

	public byte CheckExistanceForRedaction(Guid resUid, string resClaimsAccount)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_claims_account", resClaimsAccount, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@res_existance_state_for_redaction", SqlDbType.TinyInt, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_CheckExistanceForRedaction", sqlParameter, sqlParameter2, sqlParameter3);
		return (byte)sqlParameter3.Value;
	}

	public void DeactivateResources(string resList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_list", resList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_DeactivateResources", sqlParameter);
	}

	public DataSet GetAllAssignableResourcesOnProject(ISet<string> claims, Guid resUid, Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_GetAllAssignableResourcesOnProject", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet GetAllUserAndResourceUids()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_GetAllUserAndResourceUids");
		return dataSet;
	}

	public ResourceDataSet GetDBCleanableResources(int lcid)
	{
		ResourceDataSet resourceDataSet = new GetDBCleanableResourcesResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_GetDBCleanableResources", sqlParameter);
		return resourceDataSet;
	}

	public ResourceDataSet GetDBCleanableResourcesFilterByNameOrEmail(string filter, int lcid)
	{
		ResourceDataSet resourceDataSet = new GetDBCleanableResourcesFilterByNameOrEmailResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filter", filter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_GetDBCleanableResourcesFilterByNameOrEmail", sqlParameter, sqlParameter2);
		return resourceDataSet;
	}

	public DataSet GetProjectOwnersForResources(ISet<Guid> resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_GetProjectOwnersForResources_2", sqlParameter);
		return dataSet;
	}

	public ResourceDataSet GetResClaimAccountByUid(Guid userId)
	{
		ResourceDataSet resourceDataSet = new GetResClaimAccountByUidResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@userId", userId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_GetResClaimAccountByUid", sqlParameter);
		return resourceDataSet;
	}

	public byte[] GetResourceCalInfo(Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cal_info", SqlDbType.VarBinary, -1, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_GetResourceCalInfo", sqlParameter, sqlParameter2);
		return sqlParameter2.Value as byte[];
	}

	public DataSet GetResourceCalInfoForAllProjects(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_GetResourceCalInfoForAllProjects", sqlParameter);
		dataSet.Tables[0].TableName = "CAL_INFO";
		return dataSet;
	}

	public DataSet GetResourceDeletionConstraints(ISet<Guid> resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_GetResourceDeletionConstraints_2", sqlParameter);
		return dataSet;
	}

	public byte GetResourceRedactionState(Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_redaction_state", SqlDbType.TinyInt, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_GetResourceRedactionState", sqlParameter, sqlParameter2);
		return (byte)sqlParameter2.Value;
	}

	public ResourceDataSet GetResUidsByWresClaimsAccounts(ISet<string> accounts)
	{
		ResourceDataSet resourceDataSet = new GetResUidsByWresClaimsAccountsResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@accounts", DAL.SubDal.IEnumerableToSqlDataRecords(accounts, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_GetResUidsByWresClaimsAccounts", sqlParameter);
		return resourceDataSet;
	}

	public DataSet GetResUniqueIdentifiersForSync()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_GetResUniqueIdentifiersForSync");
		return dataSet;
	}

	public ResourceDataSet GuidsToNames(ISet<Guid> resUids)
	{
		ResourceDataSet resourceDataSet = new GuidsToNamesResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_GuidsToNames2", sqlParameter);
		return resourceDataSet;
	}

	protected void UpdateAlternateResUniqueIdentifiers(IEnumerable<ResIdentifierUpdateItemsUdtRecord> resourceUpdate)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resourceUpdate", ResIdentifierUpdateItemsUdtRecord.ToSqlDataRecords(resourceUpdate), "ResIdentifierUpdateItems");
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_MSP_RESOURCE_UpdateAlternateResUniqueIdentifiersForSync", sqlParameter);
	}

	public ResourceDataSet ReadAssignableResources()
	{
		ResourceDataSet resourceDataSet = new ReadAssignableResourcesResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadActiveResources");
		return resourceDataSet;
	}

	public BatchResultForQuery<ResourceDataSet> ReadAssignableResources(ISqlBatchRequest batch, Action<BatchResultForQuery<ResourceDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "Resources" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESOURCE_ReadActiveResources");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ResourceDataSet>, ResourceDataSet>(command, tableNames, callback);
	}

	public ResourceDataSet ReadMinimalDataByUIDList(string resUids)
	{
		ResourceDataSet resourceDataSet = new ReadMinimalDataByUIDListResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uids", resUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadMinimalDataByUIDList", sqlParameter);
		return resourceDataSet;
	}

	public BatchResultForQuery<ResourceDataSet> ReadMinimalDataByUIDList(ISqlBatchRequest batch, string resUids, Action<BatchResultForQuery<ResourceDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uids", resUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Resources" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESOURCE_ReadMinimalDataByUIDList", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ResourceDataSet>, ResourceDataSet>(command, tableNames, callback);
	}

	public ResourceDataSet ReadResourceByLoginName(string resLoginName)
	{
		ResourceDataSet resourceDataSet = new ReadResourceByLoginNameResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_loginName", resLoginName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadResourceByLoginName", sqlParameter);
		return resourceDataSet;
	}

	public ResourceDataSet ReadResourceDataForResourceCenter(ISet<Guid> resUids, ISet<string> claims, Guid resUid, Guid permUid)
	{
		ResourceDataSet resourceDataSet = new ReadResourceDataForResourceCenterResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ResUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PermUid", permUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadResourceDataForResourceCenter", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return resourceDataSet;
	}

	public ResourceDataSet ReadResourceDataForResourceCenterByIds(ISet<int> resIds, ISet<string> claims, Guid resUid, Guid permUid)
	{
		ResourceDataSet resourceDataSet = new ReadResourceDataForResourceCenterByIdsResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_ids", DAL.SubDal.IEnumerableToSqlDataRecords(resIds, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ResUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PermUid", permUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadResourceDataForResourceCenterByIds", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return resourceDataSet;
	}

	public ResourceDataSet ReadResourceList()
	{
		ResourceDataSet resourceDataSet = new ReadResourceListResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadResourceList");
		return resourceDataSet;
	}

	public ResourceDataSet ReadResourceListByDepartment(Guid? departmentUid, ISet<string> claims, Guid resUid, Guid permUid)
	{
		ResourceDataSet resourceDataSet = new ReadResourceListByDepartmentResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DepartmentUid", departmentUid.HasValue ? ((object)departmentUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ResUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PermUid", permUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadResourceListByDepartment", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return resourceDataSet;
	}

	public DataSet ReadResourcesForResPicker(int pickerType, Guid resUid, string query)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@picker_type", pickerType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@query", query, SqlDbType.VarChar, 255, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_ReadResourcesForResPicker", sqlParameter, sqlParameter2, sqlParameter3);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["RES_UID"] };
		dataSet.Tables[0].TableName = "MSP_RESOURCES";
		return dataSet;
	}

	public ResourceDataSet ReadResourcesWithoutFac(string resUids)
	{
		ResourceDataSet resourceDataSet = new ReadResourcesWithoutFacResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uids", resUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[2] { "Resources", "ResourceCustomFields" }, "MSP_RESOURCE_ReadResourcesWithoutFac", sqlParameter);
		return resourceDataSet;
	}

	public BatchResultForQuery<ResourceDataSet> ReadResourcesWithoutFac(ISqlBatchRequest batch, string resUids, Action<BatchResultForQuery<ResourceDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uids", resUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		string[] tableNames = new string[2] { "Resources", "ResourceCustomFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESOURCE_ReadResourcesWithoutFac", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ResourceDataSet>, ResourceDataSet>(command, tableNames, callback);
	}

	public ResourceDataSet ReadResourceTypes(ISet<Guid> resUids)
	{
		ResourceDataSet resourceDataSet = new ReadResourceTypesResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadResourceTypes", sqlParameter);
		return resourceDataSet;
	}

	public BatchResultForQuery<ResourceDataSet> ReadResourceTypes(ISqlBatchRequest batch, ISet<Guid> resUids, Action<BatchResultForQuery<ResourceDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "Resources" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESOURCE_ReadResourceTypes", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ResourceDataSet>, ResourceDataSet>(command, tableNames, callback);
	}

	[DAL.BuildVersionClassReference(typeof(ProjectResPubIndexAddDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet ReadResourceUidsByProjectUIDList_Obsolete(ISet<Guid> projUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_ReadResourceUids_ByProjectUIDList", sqlParameter);
		return dataSet;
	}

	public DataSet ReadResourceUidsByProjectUIDList2(ISet<Guid> projUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_ReadResourceUids_ByProjectUIDList2", sqlParameter);
		return dataSet;
	}

	public DataSet ReadSpecifiedUserSummaries(string resList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_list", resList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_ReadSpecifiedUserSummaries", sqlParameter);
		return dataSet;
	}

	public ResourceAuthorizationDataSet ReadUserAuthorization(Guid resUid)
	{
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ReadUserAuthorizationResourceAuthorizationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceAuthorizationDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceAuthorizationDataSet, new string[5] { "Resources", "SecurityPrincipleCategoryRelations", "CategoryPermissions", "GlobalPermissions", "GroupMemberships" }, "MSP_RESOURCE_ReadUserAuthorization", sqlParameter);
		return resourceAuthorizationDataSet;
	}

	public ResourceAuthorizationDataSet ReadUserAuthorizationSummary(Guid resUid)
	{
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ReadUserAuthorizationSummaryResourceAuthorizationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceAuthorizationDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceAuthorizationDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserAuthorizationSummary", sqlParameter);
		return resourceAuthorizationDataSet;
	}

	public ResourceAuthorizationDataSet ReadUserAuthorizationSummaryWithoutLastConnectDate(Guid resUid)
	{
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ReadUserAuthorizationSummaryWithoutLastConnectDateResourceAuthorizationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceAuthorizationDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceAuthorizationDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserAuthorizationSummaryWithoutLastConnectDate", sqlParameter);
		return resourceAuthorizationDataSet;
	}

	public ResourceAuthorizationDataSet ReadUserAuthorizationWithoutLastConnectDate(Guid resUid)
	{
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ReadUserAuthorizationWithoutLastConnectDateResourceAuthorizationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceAuthorizationDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceAuthorizationDataSet, new string[5] { "Resources", "SecurityPrincipleCategoryRelations", "CategoryPermissions", "GlobalPermissions", "GroupMemberships" }, "MSP_RESOURCE_ReadUserAuthorizationWithoutLastConnectDate", sqlParameter);
		return resourceAuthorizationDataSet;
	}

	public ResourceDataSet ReadUserList()
	{
		ResourceDataSet resourceDataSet = new ReadUserListResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserList");
		return resourceDataSet;
	}

	public ResourceDataSet ReadUserListActive()
	{
		ResourceDataSet resourceDataSet = new ReadUserListActiveResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserListActive");
		return resourceDataSet;
	}

	public BatchResultForQuery<ResourceDataSet> ReadUserListActive(ISqlBatchRequest batch, Action<BatchResultForQuery<ResourceDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "Resources" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESOURCE_ReadUserListActive");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ResourceDataSet>, ResourceDataSet>(command, tableNames, callback);
	}

	public ResourceDataSet ReadUserListInactive()
	{
		ResourceDataSet resourceDataSet = new ReadUserListInactiveResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserListInactive");
		return resourceDataSet;
	}

	public ResourceDataSet ReadUsersAndResourcesForAdSync()
	{
		ResourceDataSet resourceDataSet = new ReadUsersAndResourcesForAdSyncResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUsersAndResourcesForAdSync");
		return resourceDataSet;
	}

	public ResourceDataSet ReadUserSummariesActive()
	{
		ResourceDataSet resourceDataSet = new ReadUserSummariesActiveResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserSummariesActive");
		return resourceDataSet;
	}

	public ResourceDataSet ReadUserSummariesAll(int lcid)
	{
		ResourceDataSet resourceDataSet = new ReadUserSummariesAllResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserSummariesAll", sqlParameter);
		return resourceDataSet;
	}

	public ResourceDataSet ReadUserSummariesFilterByNameOrEmail(string filter, int lcid)
	{
		ResourceDataSet resourceDataSet = new ReadUserSummariesFilterByNameOrEmailResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filter", filter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserSummariesFilterByNameOrEmail", sqlParameter, sqlParameter2);
		return resourceDataSet;
	}

	public ResourceDataSet ReadUserSummary(Guid resUid, int lcid)
	{
		ResourceDataSet resourceDataSet = new ReadUserSummaryResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadUserSummary", sqlParameter, sqlParameter2);
		return resourceDataSet;
	}

	public ResourceDataSet ReadValidationDataByUidList(ISet<Guid> resUids)
	{
		ResourceDataSet resourceDataSet = new ReadValidationDataByUidListResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadValidationDataByUIDList", sqlParameter);
		return resourceDataSet;
	}

	public ResourceDataSet ReadWorkResources()
	{
		ResourceDataSet resourceDataSet = new ReadWorkResourcesResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_ReadWorkResources");
		return resourceDataSet;
	}

	public BatchResultForQuery<ResourceDataSet> ReadWorkResources(ISqlBatchRequest batch, Action<BatchResultForQuery<ResourceDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "Resources" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESOURCE_ReadWorkResources");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ResourceDataSet>, ResourceDataSet>(command, tableNames, callback);
	}

	public void RedactUser(Guid resUid, string resNewName, string resNewInitials, bool updateTimesheetNames, Guid newResUidForTimesheet)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_new_name", resNewName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@res_new_initials", resNewInitials, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@update_timesheet_names", updateTimesheetNames, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@new_res_uid_for_timesheet", newResUidForTimesheet, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_RedactUser", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public void RedactUserByClaimsAccount(string resClaimsAccount, string resNewName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_claims_account", resClaimsAccount, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_new_name", resNewName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_RedactUserByClaimsAccount", sqlParameter, sqlParameter2);
	}

	public void SetResourceCalInfo(Guid resUid, byte[] calInfo)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cal_info", calInfo, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_SetResourceCalInfo", sqlParameter, sqlParameter2);
	}

	public void SetResourceCalInfoForProjects(IEnumerable<ProjectResourceCalendarInfoUdtRecord> calInfo)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@cal_info", ProjectResourceCalendarInfoUdtRecord.ToSqlDataRecords(calInfo), "ProjectResourceCalendarInfo");
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_SetResourceCalInfoForProjects", sqlParameter);
	}

	public void SetResourceRedactionState(Guid resUid, byte resRedactionState)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_redaction_state", resRedactionState, SqlDbType.TinyInt, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_SetResourceRedactionState", sqlParameter, sqlParameter2);
	}

	public ResourceDataSet UserGuidsToNames(ISet<Guid> resUids)
	{
		ResourceDataSet resourceDataSet = new UserGuidsToNamesResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_RESOURCE_UserGuidsToNames2", sqlParameter);
		return resourceDataSet;
	}

	public DataSet UserNamesToGuids(ISet<string> resNames)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_names", DAL.SubDal.IEnumerableToSqlDataRecords(resNames, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_UserNamesToGuids", sqlParameter);
		return dataSet;
	}

	public DataSet UserNamesToGuidsForTimesheet(ISet<string> resNames, Guid tsUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_names", DAL.SubDal.IEnumerableToSqlDataRecords(resNames, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ts_UID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_UserNamesToGuidsForTimesheet", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet ReturnAllItemsCheckedOutToUsers(string resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uids", resUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ReturnAllItemsCheckedOutToUsers", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["UID"] };
		dataSet.Tables[0].TableName = "Items";
		return dataSet;
	}

	public DataSet GetResCount(bool onlyUsers)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ONLY_USERS", onlyUsers, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_ResGetCount", sqlParameter);
		return dataSet;
	}

	public DataSet GetMatchingEnterpriseResourcesNamed(IEnumerable<string> resNames)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@RES_NAMES", DAL.SubDal.IEnumerableToSqlDataRecords(resNames, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "NonUniqueStringArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_ENT_RES_FOR_NAMES", sqlParameter);
		return dataSet;
	}

	public DataSet GetMatchingEnterpriseResourcesWithUids(IEnumerable<Guid> resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@RES_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "NonUniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_ENT_RES_FOR_UIDS", sqlParameter);
		return dataSet;
	}

	public DataSet CheckOutResources(Guid[] arrayToCheckOut, bool checkOnly)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkout_Resources", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckOut), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckOut.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@current_date", DateTime.UtcNow, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@check_only", checkOnly, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInResources(Guid[] arrayToCheckIn, Guid spuid, bool force)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkin_Resources", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", spuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckIn), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckIn.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@force", force, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInResources(Guid[] arrayToCheckIn, bool force)
	{
		return CheckInResources(arrayToCheckIn, _dal.Context.ResId, force);
	}

	public DataSet VerifyCheckedOutResources(Guid[] arrayToVerify)
	{
		return ExecuteStoredProcedureDataSet("MSP_VerifyCheckedOut_Resources", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToVerify), DbType.AnsiString, ParameterDirection.Input));
	}
}
