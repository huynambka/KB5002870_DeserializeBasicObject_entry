using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003863 RID: 14435
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal abstract class AccessControlledMetadataObjectAccessor : MetadataObjectAccessor
	{
		// Token: 0x060214D2 RID: 136402 RVA: 0x00B8E823 File Offset: 0x00B8CA23
		protected internal virtual IAccessControlList GetAccessControlList(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			return this.GetAccessControlList(metadataObjectStruct, null, true, dbSessionWrapper);
		}

		// Token: 0x060214D3 RID: 136403 RVA: 0x00B8E830 File Offset: 0x00B8CA30
		protected internal virtual IAccessControlList GetAccessControlList(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, DbSessionWrapper dbSessionWrapper)
		{
			metadataObjectStruct = this.GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(metadataObjectStruct, dbSessionWrapper);
			IndividuallySecurableMetadataObjectAccessor individuallySecurableMetadataObjectAccessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
			return individuallySecurableMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper);
		}

		// Token: 0x060214D4 RID: 136404 RVA: 0x00B8E860 File Offset: 0x00B8CA60
		public virtual AccessControlEntryStruct[] GetAccessControlEntriesExternal(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
				IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper);
				if (!accessControlList.AccessCheck(BdcRights.Edit))
				{
					ULS.SendTraceTag(1731226226U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, metadataObjectStruct.GetType(), metadataObjectStruct.Name));
					throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
				}
			}
			return this.GetAccessControlEntries(metadataObjectStruct, settingId, fallback, dbSessionWrapper);
		}

		// Token: 0x060214D5 RID: 136405 RVA: 0x00B8E8E8 File Offset: 0x00B8CAE8
		public virtual AccessControlEntryStruct[] GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			MetadataObjectStruct nearestIndividuallySecurableMetadataObjectAncestorForMetadataObject = this.GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(metadataObjectStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAccessControlEntriesForMetadataObject", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, nearestIndividuallySecurableMetadataObjectAncestorForMetadataObject.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Fallback", DbType.Boolean, fallback, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			IList<AccessControlEntryStruct> list = new List<AccessControlEntryStruct>(5);
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				ULS.SendTraceTag(962999091U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reading ACEs from Database");
				while (dataReader.Read())
				{
					if ((long)dataReader["Rights"] < 0L)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcAccessControlList_InvalidRightsMask"), new object[0]));
					}
					list.Add(new AccessControlEntryStruct((string)dataReader["IdentityName"], (string)dataReader["DisplayName"], (dataReader["RawSid"] != DBNull.Value) ? ((byte[])dataReader["RawSid"]) : null, Convert.ToUInt64((long)dataReader["Rights"])));
					ULS.SendTraceTag(962999092U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new string[]
					{
						"Constructing SharePoint Foundation ACE with Identity '",
						(string)dataReader["IdentityName"],
						"' and Rights '",
						((BdcRights)Convert.ToUInt64((long)dataReader["Rights"])).ToString(),
						"'"
					}));
				}
			}
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[] { nearestIndividuallySecurableMetadataObjectAncestorForMetadataObject.Id }), null, "Id=" + nearestIndividuallySecurableMetadataObjectAncestorForMetadataObject.Id);
			}
			AccessControlEntryStruct[] array = new AccessControlEntryStruct[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x060214D6 RID: 136406 RVA: 0x00B8EBB8 File Offset: 0x00B8CDB8
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			if (accessControlledMetadataObjectAccessor != null && !accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226227U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper), accessControlledMetadataObjectAccessor.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
			return metadataObjectStruct;
		}

		// Token: 0x060214D7 RID: 136407 RVA: 0x00B8EC28 File Offset: 0x00B8CE28
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			if (accessControlledMetadataObjectAccessor != null && !accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226228U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper), accessControlledMetadataObjectAccessor.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
		}

		// Token: 0x060214D8 RID: 136408
		protected abstract MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper);

		// Token: 0x060214D9 RID: 136409 RVA: 0x00B8EC96 File Offset: 0x00B8CE96
		protected virtual void WriteXmlSecurity(XmlWriter xmlWriter, PackageContents packageContents)
		{
		}

		// Token: 0x060214DA RID: 136410 RVA: 0x00B8EC98 File Offset: 0x00B8CE98
		internal bool HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, string settingId, bool fallBack, DbSessionWrapper dbSessionWrapper)
		{
			return this.GetAccessControlList(metadataObjectStruct, settingId, fallBack, dbSessionWrapper).AccessCheck(rights);
		}
	}
}
