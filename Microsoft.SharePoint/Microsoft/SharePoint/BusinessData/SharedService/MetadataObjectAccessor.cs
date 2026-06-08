using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003862 RID: 14434
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal abstract class MetadataObjectAccessor
	{
		// Token: 0x0602149B RID: 136347
		public abstract MetadataObjectStruct GetMetadataObjectById(uint metadataObjectId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper);

		// Token: 0x0602149C RID: 136348 RVA: 0x00B8B637 File Offset: 0x00B89837
		internal MetadataObjectStruct GetMetadataObjectById(uint metadataObjectId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return this.GetMetadataObjectById(metadataObjectId, true, partitionId, dbSessionWrapper);
		}

		// Token: 0x0602149D RID: 136349 RVA: 0x00B8B644 File Offset: 0x00B89844
		internal static MetadataObjectConstants.MetadataObjectType GetVerifiedType(uint metadataObjectId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetTypeById", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Result", DbType.Int32, 0, ParameterDirection.ReturnValue, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (MetadataObjectConstants.MetadataObjectType)((IDbDataParameter)dbCommand.Parameters["@Result"]).Value;
		}

		// Token: 0x0602149E RID: 136350 RVA: 0x00B8B6BB File Offset: 0x00B898BB
		public LocalizedNameStruct[] GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged, DbSessionWrapper dbSessionWrapper)
		{
			return MetadataObjectAccessor.GetAllLocalizedNames(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, settingId, merged, dbSessionWrapper);
		}

		// Token: 0x0602149F RID: 136351 RVA: 0x00B8B6D4 File Offset: 0x00B898D4
		public static LocalizedNameStruct[] GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectId < 1U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectId");
			}
			ULS.SendTraceTag(962999671U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAllLocalizedNames for object with Id " + metadataObjectId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand(merged ? "proc_ar_GetAllMergedLocalizedNamesForMetadataObjectWithCount" : "proc_ar_GetAllLocalizedNamesForMetadataObjectWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
			LocalizedNameStruct[] array2;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				dataReader.Read();
				LocalizedNameStruct[] array = new LocalizedNameStruct[(int)dataReader[0]];
				dataReader.NextResult();
				int num = 0;
				while (dataReader.Read())
				{
					object obj = dataReader["SettingId"];
					array[num] = new LocalizedNameStruct(Convert.ToUInt32((int)dataReader["Id"]), Convert.ToUInt32((int)dataReader["LCID"]), (string)dataReader["LocalizedName"], (obj != DBNull.Value) ? ((string)obj) : null);
					num++;
				}
				array2 = array;
			}
			return array2;
		}

		// Token: 0x060214A0 RID: 136352 RVA: 0x00B8B83C File Offset: 0x00B89A3C
		public static ICollection<string> GetAllSlices(uint metadataObjectId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(1651193188U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling sproc to get all slices.");
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAllSlicesForMetadataObjectId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
			List<string> list = new List<string>();
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				while (dataReader.Read())
				{
					object obj = dataReader["SettingId"];
					string text;
					if (obj == DBNull.Value)
					{
						text = null;
					}
					else
					{
						text = (string)obj;
					}
					list.Add(text);
				}
			}
			return list;
		}

		// Token: 0x060214A1 RID: 136353 RVA: 0x00B8B8E8 File Offset: 0x00B89AE8
		public PropertyStruct[] GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged, DbSessionWrapper dbSessionWrapper)
		{
			return MetadataObjectAccessor.GetAllProperties(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, settingId, merged, dbSessionWrapper);
		}

		// Token: 0x060214A2 RID: 136354 RVA: 0x00B8B900 File Offset: 0x00B89B00
		public static PropertyStruct[] GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectId < 1U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectId");
			}
			ULS.SendTraceTag(962999672U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAllProperties for object with Id " + metadataObjectId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand(merged ? "proc_ar_GetMergedPropertiesForMetadataObject" : "proc_ar_GetPropertiesForMetadataObject", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			IList<PropertyStruct> list = new List<PropertyStruct>(5);
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				while (dataReader.Read())
				{
					string text = (string)dataReader["Name"];
					object obj = dataReader["Value"];
					object obj2 = dataReader["SettingId"];
					if (obj == DBNull.Value)
					{
						obj = null;
					}
					else
					{
						try
						{
							obj = SqlVariantFormatter.FromSqlVariant(obj);
						}
						catch (SerializationException)
						{
							throw;
						}
					}
					if (!merged || obj != null)
					{
						list.Add(new PropertyStruct(metadataObjectId, text, (obj == null) ? null : obj.GetType().FullName, obj, (obj2 != DBNull.Value) ? ((string)obj2) : null, true));
					}
				}
			}
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(typeof(MetadataObject), "Id=" + metadataObjectId);
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), typeof(MetadataObject));
			}
			PropertyStruct[] array = new PropertyStruct[list.Count];
			list.CopyTo(array, 0);
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				MetadataObjectConstants.MetadataObjectType verifiedType = MetadataObjectAccessor.GetVerifiedType(metadataObjectId, dbSessionWrapper);
				if (verifiedType == MetadataObjectConstants.MetadataObjectType.LobSystem)
				{
					LobSystemStruct lobSystemStruct = new LobSystemStruct(metadataObjectId, null, false, 0, SystemType.Database, partitionId);
					if (!LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
					{
						ULS.SendTraceTag(1718838321U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[] { "LobSystem", lobSystemStruct.Name }));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
					}
				}
				else if (verifiedType == MetadataObjectConstants.MetadataObjectType.LobSystemInstance)
				{
					LobSystemInstanceStruct lobSystemInstanceStruct = (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.GetMetadataObjectById(metadataObjectId, partitionId, dbSessionWrapper);
					if (!LobSystemInstanceAccessor.Value.GetAccessControlList(lobSystemInstanceStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
					{
						ULS.SendTraceTag(1718838322U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[] { "LobSystemInstance", lobSystemInstanceStruct.Name }));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
					}
				}
			}
			return array;
		}

		// Token: 0x060214A3 RID: 136355 RVA: 0x00B8BC70 File Offset: 0x00B89E70
		protected T GetMetadataObjectById<T>(uint metadataObjectId, bool performErrorCheck, Guid partitionId, string sproc, DbSessionWrapper dbSessionWrapper) where T : MetadataObjectStruct
		{
			if (metadataObjectId == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectId");
			}
			ULS.SendTraceTag(962999673U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetMetadataObjectById with Id " + metadataObjectId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand(sproc, dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			T[] array = this.CreateTStructs<T>(dbSessionWrapper, dbCommand, false, partitionId);
			if (array.Length == 1)
			{
				T t = array[0];
				t.AssertParentCorrect();
				return t;
			}
			if (performErrorCheck)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { metadataObjectId.ToString(CultureInfo.CurrentCulture) }));
			}
			return default(T);
		}

		// Token: 0x060214A4 RID: 136356
		public abstract MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper);

		// Token: 0x060214A5 RID: 136357 RVA: 0x00B8BD60 File Offset: 0x00B89F60
		protected void CheckCreateAccess(MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
		{
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = parentStruct.Accessor as AccessControlledMetadataObjectAccessor;
			if (accessControlledMetadataObjectAccessor != null && !accessControlledMetadataObjectAccessor.GetAccessControlList(parentStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226467U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(parentStruct, dbSessionWrapper), accessControlledMetadataObjectAccessor.MetadataObjectType, parentStruct.Name));
				throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, parentStruct.Name, ExceptionHelper.Instance);
			}
		}

		// Token: 0x060214A6 RID: 136358 RVA: 0x00B8BDD0 File Offset: 0x00B89FD0
		protected void CheckCreateAccess(MetadataObjectStruct parentStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = parentStruct.Accessor as AccessControlledMetadataObjectAccessor;
			if (accessControlledMetadataObjectAccessor != null && !accessControlledMetadataObjectAccessor.GetAccessControlList(parentStruct, settingId, true, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226468U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(parentStruct, dbSessionWrapper), accessControlledMetadataObjectAccessor.MetadataObjectType, parentStruct.Name));
				throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, parentStruct.Name, ExceptionHelper.Instance);
			}
		}

		// Token: 0x060214A7 RID: 136359 RVA: 0x00B8BE40 File Offset: 0x00B8A040
		protected virtual MetadataObjectStruct PostCreate(IDbCommand cmd, int limit, MetadataObjectStruct currentStruct, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
		{
			int num = (int)((IDbDataParameter)cmd.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				uint num2 = Convert.ToUInt32((int)((IDbDataParameter)cmd.Parameters["@CreatedId"]).Value);
				return this.GetMetadataObjectById(num2, parentStruct.PartitionId, dbSessionWrapper);
			}
			if (num == -1)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.DuplicateMetadataObjectException(currentStruct.Name, "name", this.MetadataObjectType);
			}
			if (num == -7)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_CannotAlterMetadataOfAnActiveEntity"), new object[]
				{
					this.MetadataObjectType.Name,
					currentStruct.Name
				}));
			}
			if (num == -3)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_ExceededMetadataObjectLimit"), new object[]
				{
					limit,
					this.MetadataObjectType.Name,
					parentStruct.Accessor.MetadataObjectType.Name
				}), this.MetadataObjectType, limit);
			}
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_InvalidReferenceMetadataObjectCreation"), new object[]
				{
					this.MetadataObjectType.Name,
					currentStruct.Name
				}));
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
		}

		// Token: 0x060214A8 RID: 136360
		public abstract MetadataObjectStruct Update(MetadataObjectStruct metadataObject, DbSessionWrapper dbSessionWrapper);

		// Token: 0x060214A9 RID: 136361 RVA: 0x00B8BFF0 File Offset: 0x00B8A1F0
		protected virtual void PostUpdate(IDbCommand cmd, int limit, MetadataObjectStruct updateStruct, string parentStructName, DbSessionWrapper dbSessionWrapper)
		{
			int num = (int)((IDbDataParameter)cmd.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				updateStruct.ObjectVersion = (int)((IDbDataParameter)cmd.Parameters["@Version"]).Value;
				return;
			}
			if (num == -1)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.DuplicateMetadataObjectException(updateStruct.Name, "Name", this.MetadataObjectType);
			}
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, "Id=" + updateStruct.Id);
			}
			if (num == -4)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(updateStruct.Id, updateStruct.Name, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), this.MetadataObjectType);
			}
			if (num == -6)
			{
				throw new ConcurrentModificationException(updateStruct.Id, this.MetadataObjectType);
			}
			if (num == -7)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_CannotAlterMetadataOfAnActiveEntity"), new object[]
				{
					this.MetadataObjectType.Name,
					updateStruct.Name
				}));
			}
			if (num == -3)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_ExceededMetadataObjectLimit"), new object[]
				{
					limit,
					this.MetadataObjectType.Name,
					parentStructName
				}), this.MetadataObjectType, limit);
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
		}

		// Token: 0x060214AA RID: 136362
		public abstract void Delete(MetadataObjectStruct metadataObject, DbSessionWrapper dbSessionWrapper);

		// Token: 0x060214AB RID: 136363 RVA: 0x00B8C194 File Offset: 0x00B8A394
		protected virtual void PostDelete(IDbCommand cmd, MetadataObjectStruct deleteStruct, DbSessionWrapper dbSessionWrapper)
		{
			int num = (int)((IDbDataParameter)cmd.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFound"), new object[]
				{
					this.MetadataObjectType.Name,
					deleteStruct.Name,
					deleteStruct.Id.ToString(CultureInfo.CurrentCulture)
				}), this.MetadataObjectType, "Id=" + deleteStruct.Id.ToString(CultureInfo.CurrentCulture));
			}
			if (num == -5)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_UndeletedChild"), new object[]
				{
					this.MetadataObjectType.Name,
					deleteStruct.Name,
					deleteStruct.Id
				}));
			}
			if (num == -6)
			{
				throw new ConcurrentModificationException(deleteStruct.Id, this.MetadataObjectType);
			}
			if (num == -7)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_CannotAlterMetadataOfAnActiveEntity"), new object[]
				{
					this.MetadataObjectType.Name,
					deleteStruct.Name
				}));
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
		}

		// Token: 0x060214AC RID: 136364 RVA: 0x00B8C330 File Offset: 0x00B8A530
		protected internal virtual void CreateCommon(IDbCommand cmd, MetadataObjectStruct rawValues)
		{
			if (string.IsNullOrEmpty(rawValues.Name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[]
				{
					this.MetadataObjectType.Name,
					"name"
				}));
			}
			if (rawValues.Name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[]
				{
					this.MetadataObjectType.Name,
					"name"
				}));
			}
			DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, rawValues.Name, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsCached", DbType.Boolean, rawValues.IsCached, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, rawValues.PartitionId, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@CreatedId", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
		}

		// Token: 0x060214AD RID: 136365 RVA: 0x00B8C45C File Offset: 0x00B8A65C
		protected internal virtual void UpdateCommon(IDbCommand cmd, MetadataObjectStruct metadataObjectStruct)
		{
			DbObjectFactory.Value.CreateProviderDataParameter("@Id", DbType.Int32, metadataObjectStruct.Id, cmd);
			if (string.IsNullOrEmpty(metadataObjectStruct.Name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[]
				{
					this.MetadataObjectType.Name,
					"metadataObjectStruct.Name"
				}));
			}
			if (metadataObjectStruct.Name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[]
				{
					this.MetadataObjectType.Name,
					"metadataObjectStruct.Name"
				}));
			}
			DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, metadataObjectStruct.Name, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsCached", DbType.Boolean, metadataObjectStruct.IsCached, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, metadataObjectStruct.ObjectVersion, ParameterDirection.InputOutput, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
		}

		// Token: 0x060214AE RID: 136366 RVA: 0x00B8C5AC File Offset: 0x00B8A7AC
		protected internal virtual void DeleteCommon(IDbCommand cmd, MetadataObjectStruct metadataObjectStruct)
		{
			DbObjectFactory.Value.CreateProviderDataParameter("@Id", DbType.Int32, metadataObjectStruct.Id, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, metadataObjectStruct.ObjectVersion, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
		}

		// Token: 0x060214AF RID: 136367 RVA: 0x00B8C62C File Offset: 0x00B8A82C
		internal void SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, true, dbSessionWrapper);
			if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226469U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
			this.SaveLocalizedNameInternal(metadataObjectStruct, lcid, name, settingId, dbSessionWrapper);
			if (settingId == null)
			{
				this.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			}
		}

		// Token: 0x060214B0 RID: 136368 RVA: 0x00B8C6E0 File Offset: 0x00B8A8E0
		internal void SaveLocalizedNameInternal(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_AddOrInsertLocalizedNameForMetadataObjectId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LocalizedName", DbType.String, name, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, lcid, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num != 0)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedName_InvalidOperation"), new object[] { num, name, lcid, metadataObjectStruct.Id }));
			}
		}

		// Token: 0x060214B1 RID: 136369 RVA: 0x00B8C818 File Offset: 0x00B8AA18
		internal void ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, true, dbSessionWrapper);
			if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226470U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
			this.ClearLocalizedNamesInternal(metadataObjectStruct, settingId, dbSessionWrapper);
			if (settingId != null)
			{
				this.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			}
		}

		// Token: 0x060214B2 RID: 136370 RVA: 0x00B8C8B4 File Offset: 0x00B8AAB4
		internal void ClearLocalizedNamesInternal(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteLocalizedNamesByMetadataObjectId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, settingId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, "Id=" + metadataObjectStruct.Id);
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
		}

		// Token: 0x060214B3 RID: 136371 RVA: 0x00B8C9C4 File Offset: 0x00B8ABC4
		internal void RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, true, dbSessionWrapper);
			if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226471U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
			this.RemoveLocalizedNameInternal(metadataObjectStruct, lcid, settingId, dbSessionWrapper);
			if (settingId == null)
			{
				this.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			}
		}

		// Token: 0x060214B4 RID: 136372 RVA: 0x00B8CA64 File Offset: 0x00B8AC64
		internal void RemoveLocalizedNameInternal(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteLocalizedNameForMetadataObjectByLCID", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, lcid, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedNameCollectionAdmin_LocNameNotFound"), new object[] { lcid, metadataObjectStruct.Name, metadataObjectStruct.Id }));
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
		}

		// Token: 0x060214B5 RID: 136373 RVA: 0x00B8CBBC File Offset: 0x00B8ADBC
		internal void SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (propertyStruct == null)
			{
				throw new ArgumentNullException("propertyStruct");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, propertyStruct.SettingId, true, dbSessionWrapper);
			if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226472U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
			this.SavePropertyInternal(metadataObjectStruct, propertyStruct, dbSessionWrapper);
			if (propertyStruct.SettingId == null)
			{
				this.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			}
		}

		// Token: 0x060214B6 RID: 136374 RVA: 0x00B8CC70 File Offset: 0x00B8AE70
		private static void ThrowIfDisallowedProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct, DbSessionWrapper dbSessionWrapper)
		{
			BdcServiceApplication serviceApplication = dbSessionWrapper.ServiceApplication;
			SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions(serviceApplication);
			if (partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription || (partitionOptions == SPPartitionOptions.UnPartitioned && !serviceApplication.RevertToSelfAllowed))
			{
				object value = propertyStruct.GetValue();
				string text = null;
				if (value != null)
				{
					text = value.ToString().Trim();
				}
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				string name;
				if ((name = propertyStruct.Name) != null)
				{
					if (!(name == "WebServiceAuthenticationMode"))
					{
						if (!(name == "WcfAuthenticationMode"))
						{
							if (!(name == "AuthenticationMode"))
							{
								if (!(name == "ODataServiceAuthenticationMode"))
								{
									if (!(name == "WsdlFetchAuthenticationMode"))
									{
										return;
									}
									if (HttpAuthenticationMode.RevertToSelf == (HttpAuthenticationMode)Enum.Parse(typeof(HttpAuthenticationMode), text))
									{
										ULS.SendTraceTag(1718630708U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
										throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, MetadataObjectAccessor.GetRevertToSelfErrorMessage(partitionOptions), new object[]
										{
											metadataObjectStruct.Name,
											"WsdlFetchAuthenticationMode",
											HttpAuthenticationMode.RevertToSelf.ToString()
										}));
									}
									if (WcfAuthenticationMode.RevertToSelf == (WcfAuthenticationMode)Enum.Parse(typeof(WcfAuthenticationMode), text))
									{
										ULS.SendTraceTag(1718630709U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
										throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, MetadataObjectAccessor.GetRevertToSelfErrorMessage(partitionOptions), new object[]
										{
											metadataObjectStruct.Name,
											"WsdlFetchAuthenticationMode",
											WcfAuthenticationMode.RevertToSelf.ToString()
										}));
									}
								}
								else if (ODataAuthenticationMode.RevertToSelf == (ODataAuthenticationMode)Enum.Parse(typeof(ODataAuthenticationMode), text))
								{
									ULS.SendTraceTag(84193U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
									throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, MetadataObjectAccessor.GetRevertToSelfErrorMessage(partitionOptions), new object[]
									{
										metadataObjectStruct.Name,
										"ODataServiceAuthenticationMode",
										ODataAuthenticationMode.RevertToSelf.ToString()
									}));
								}
							}
							else if (DbAuthenticationMode.RevertToSelf == (DbAuthenticationMode)Enum.Parse(typeof(DbAuthenticationMode), text))
							{
								ULS.SendTraceTag(1718630707U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
								throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, MetadataObjectAccessor.GetRevertToSelfErrorMessage(partitionOptions), new object[]
								{
									metadataObjectStruct.Name,
									"AuthenticationMode",
									DbAuthenticationMode.RevertToSelf.ToString()
								}));
							}
						}
						else if (WcfAuthenticationMode.RevertToSelf == (WcfAuthenticationMode)Enum.Parse(typeof(WcfAuthenticationMode), text))
						{
							ULS.SendTraceTag(1718630706U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
							throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, MetadataObjectAccessor.GetRevertToSelfErrorMessage(partitionOptions), new object[]
							{
								metadataObjectStruct.Name,
								"WcfAuthenticationMode",
								WcfAuthenticationMode.RevertToSelf.ToString()
							}));
						}
					}
					else if (HttpAuthenticationMode.RevertToSelf == (HttpAuthenticationMode)Enum.Parse(typeof(HttpAuthenticationMode), text))
					{
						ULS.SendTraceTag(1718630705U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
						throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, MetadataObjectAccessor.GetRevertToSelfErrorMessage(partitionOptions), new object[]
						{
							metadataObjectStruct.Name,
							"WebServiceAuthenticationMode",
							HttpAuthenticationMode.RevertToSelf.ToString()
						}));
					}
				}
			}
		}

		// Token: 0x060214B7 RID: 136375 RVA: 0x00B8CFCE File Offset: 0x00B8B1CE
		private static string GetRevertToSelfErrorMessage(SPPartitionOptions options)
		{
			if (options == SPPartitionOptions.UniquePartitionPerSubscription)
			{
				return Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Property_InvalidAuthenticationModeForTenant");
			}
			if (options == SPPartitionOptions.UnPartitioned)
			{
				return Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Property_InvalidAuthenticationModeForUnpartitioned");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060214B8 RID: 136376 RVA: 0x00B8CFFC File Offset: 0x00B8B1FC
		internal void SavePropertyInternal(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct, DbSessionWrapper dbSessionWrapper)
		{
			object obj = propertyStruct.SerializableForm;
			if (obj != null)
			{
				try
				{
					obj = SqlVariantFormatter.ToSqlVariant(obj);
					goto IL_002F;
				}
				catch (ArgumentOutOfRangeException)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Property_cs0"));
				}
			}
			obj = DBNull.Value;
			IL_002F:
			MetadataObjectAccessor.ThrowIfDisallowedProperty(metadataObjectStruct, propertyStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_AddOrInsertPropertyForMetadataObjectId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, propertyStruct.Name, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Value", DbType.Object, obj, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (propertyStruct.SettingId != null) ? propertyStruct.SettingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				ULS.SendTraceTag(962999674U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new object[]
				{
					"Created property ",
					propertyStruct.Name,
					"=",
					propertyStruct.GetValue()
				}));
				return;
			}
			if (num == -3)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Property_ExceededMetaDataObjectLimitException"), new object[] { 50 }));
			}
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Property_MetaDataObjectNotFoundException"), new object[] { metadataObjectStruct.Id }));
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Property_InvalidOperationException"), new object[] { num, propertyStruct.Name, obj }));
		}

		// Token: 0x060214B9 RID: 136377 RVA: 0x00B8D230 File Offset: 0x00B8B430
		internal void ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, true, dbSessionWrapper);
			if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226473U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
			this.ClearPropertiesInternal(metadataObjectStruct, settingId, dbSessionWrapper);
			if (settingId == null)
			{
				this.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			}
		}

		// Token: 0x060214BA RID: 136378 RVA: 0x00B8D2CC File Offset: 0x00B8B4CC
		internal void ClearPropertiesInternal(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeletePropertiesById", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, settingId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, "Id=" + metadataObjectStruct.Id);
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
		}

		// Token: 0x060214BB RID: 136379 RVA: 0x00B8D3DC File Offset: 0x00B8B5DC
		internal void RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "Property" }), "name");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, true, dbSessionWrapper);
			if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226474U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
			this.RemovePropertyInternal(metadataObjectStruct, name, settingId, dbSessionWrapper);
			if (settingId == null)
			{
				this.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			}
		}

		// Token: 0x060214BC RID: 136380 RVA: 0x00B8D4B8 File Offset: 0x00B8B6B8
		internal void RemovePropertyInternal(MetadataObjectStruct metadataObjectStruct, string name, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeletePropertyForMetadataObjectId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PropertyCollectionAdmin_PropertyNotFound"), new object[] { name, metadataObjectStruct.Name, metadataObjectStruct.Id }));
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
		}

		// Token: 0x060214BD RID: 136381 RVA: 0x00B8D608 File Offset: 0x00B8B808
		protected virtual void ReadXmlProperties(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (sliced)
			{
				IList<KeyValuePair<KeyValuePair<string, object>, string>> list = MetadataObjectParser.ReadAllSlicedPropertyTriplets(xmlReader, parseContext, metadataObjectStruct.Name, metadataObjectStruct.GetType());
				using (IEnumerator<KeyValuePair<KeyValuePair<string, object>, string>> enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<KeyValuePair<string, object>, string> keyValuePair = enumerator.Current;
						string key = keyValuePair.Key.Key;
						object value = keyValuePair.Key.Value;
						string value2 = keyValuePair.Value;
						this.SavePropertyInternal(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, key, null, value, value2), dbSessionWrapper);
					}
					return;
				}
			}
			PropertyStruct[] allProperties = this.GetAllProperties(metadataObjectStruct, settingId, false, dbSessionWrapper);
			IDictionary dictionary = new HybridDictionary();
			foreach (PropertyStruct propertyStruct in allProperties)
			{
				dictionary[propertyStruct.Name] = propertyStruct.GetValue();
			}
			MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, (packageContents & PackageContents.Properties) == PackageContents.Properties, dictionary, metadataObjectStruct.Name, metadataObjectStruct.GetType());
			if (dictionary.Count > 0 && (packageContents & PackageContents.Properties) == PackageContents.Properties)
			{
				foreach (object obj in dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if ((packageContents & PackageContents.Model) == PackageContents.Model)
					{
						this.SavePropertyInternal(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, (string)dictionaryEntry.Key, null, dictionaryEntry.Value, settingId), dbSessionWrapper);
					}
					else
					{
						this.SaveProperty(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, (string)dictionaryEntry.Key, null, dictionaryEntry.Value, settingId), dbSessionWrapper);
					}
				}
			}
		}

		// Token: 0x060214BE RID: 136382 RVA: 0x00B8D7D0 File Offset: 0x00B8B9D0
		protected virtual void ReadXmlLocalizedNames(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext context, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (sliced)
			{
				IList<KeyValuePair<KeyValuePair<int, string>, string>> list = MetadataObjectParser.ReadAllSlicedLocalizedNameTriplets(xmlReader, context);
				using (IEnumerator<KeyValuePair<KeyValuePair<int, string>, string>> enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<KeyValuePair<int, string>, string> keyValuePair = enumerator.Current;
						int key = keyValuePair.Key.Key;
						string value = keyValuePair.Key.Value;
						string value2 = keyValuePair.Value;
						this.SaveLocalizedNameInternal(metadataObjectStruct, Convert.ToUInt32(key), value, value2, dbSessionWrapper);
					}
					return;
				}
			}
			LocalizedNameStruct[] allLocalizedNames = this.GetAllLocalizedNames(metadataObjectStruct, settingId, false, dbSessionWrapper);
			IDictionary dictionary = new HybridDictionary();
			foreach (LocalizedNameStruct localizedNameStruct in allLocalizedNames)
			{
				dictionary[localizedNameStruct.LCID] = localizedNameStruct.Value;
			}
			MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames, dictionary);
			if (dictionary.Count > 0 && (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames)
			{
				foreach (object obj in dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if ((packageContents & PackageContents.Model) == PackageContents.Model)
					{
						this.SaveLocalizedNameInternal(metadataObjectStruct, Convert.ToUInt32(dictionaryEntry.Key, CultureInfo.InvariantCulture), (string)dictionaryEntry.Value, settingId, dbSessionWrapper);
					}
					else
					{
						this.SaveLocalizedName(metadataObjectStruct, Convert.ToUInt32(dictionaryEntry.Key, CultureInfo.InvariantCulture), (string)dictionaryEntry.Value, settingId, dbSessionWrapper);
					}
				}
			}
		}

		// Token: 0x060214BF RID: 136383 RVA: 0x00B8D974 File Offset: 0x00B8BB74
		protected virtual void ReadResources(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			this.ReadXmlLocalizedNames(metadataObjectStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
			this.ReadXmlProperties(metadataObjectStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
		}

		// Token: 0x060214C0 RID: 136384
		public abstract MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper);

		// Token: 0x060214C1 RID: 136385
		public abstract MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced);

		// Token: 0x060214C2 RID: 136386
		internal abstract MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced);

		// Token: 0x060214C3 RID: 136387 RVA: 0x00B8D998 File Offset: 0x00B8BB98
		protected virtual void WriteXmlProperties(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, string settingId, bool merge, DbSessionWrapper dbSessionWrapper, bool sliced, PackageContents packageContents)
		{
			if (sliced)
			{
				if (xmlWriter == null)
				{
					throw new ArgumentNullException("xmlWriter");
				}
				bool flag = false;
				foreach (string text in MetadataObjectAccessor.GetAllSlices(metadataObjectStruct.Id, dbSessionWrapper))
				{
					IDictionary<string, object> dictionary = new Dictionary<string, object>();
					foreach (PropertyStruct propertyStruct in this.GetAllProperties(metadataObjectStruct, text, merge && !sliced, dbSessionWrapper))
					{
						if (propertyStruct.GetValue() != null)
						{
							dictionary[propertyStruct.Name] = propertyStruct.GetValue();
						}
					}
					if (dictionary.Count > 0)
					{
						if (!flag)
						{
							xmlWriter.WriteStartElement("Properties", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
							flag = true;
						}
						foreach (KeyValuePair<string, object> keyValuePair in dictionary)
						{
							xmlWriter.WriteStartElement("Property");
							xmlWriter.WriteAttributeString("Name", keyValuePair.Key);
							if (text != null)
							{
								xmlWriter.WriteAttributeString("Slice", text);
							}
							object obj = keyValuePair.Value;
							if (obj is long || obj is int || obj is short || obj is byte || obj is bool || obj is double || obj is DateTime || obj is decimal || obj is float || obj is string || obj is ushort || obj is uint || obj is ulong || obj is Guid || obj is char || obj is Enum || obj is sbyte)
							{
								if (obj is Enum)
								{
									if (obj.GetType().Assembly.FullName.Equals(Assembly.GetExecutingAssembly().FullName))
									{
										xmlWriter.WriteAttributeString("Type", keyValuePair.Value.GetType().FullName);
									}
									else
									{
										xmlWriter.WriteAttributeString("Type", keyValuePair.Value.GetType().AssemblyQualifiedName);
									}
								}
								else
								{
									xmlWriter.WriteAttributeString("Type", keyValuePair.Value.GetType().FullName);
								}
							}
							else
							{
								xmlWriter.WriteAttributeString("Type", "System.Object");
							}
							if (obj is DateTime)
							{
								xmlWriter.WriteString(((DateTime)obj).ToUniversalTime().ToString("u", DateTimeFormatInfo.InvariantInfo));
							}
							else if (obj is bool)
							{
								xmlWriter.WriteString(XmlConvert.ToString((bool)obj));
							}
							else if (!(obj is long) && !(obj is int) && !(obj is short) && !(obj is byte) && !(obj is bool) && !(obj is double) && !(obj is DateTime) && !(obj is decimal) && !(obj is float) && !(obj is string) && !(obj is Enum) && !(obj is Guid) && !(obj is char))
							{
								if (obj is ushort || obj is uint || obj is ulong || obj is sbyte)
								{
									xmlWriter.WriteValue(obj);
								}
								else
								{
									obj = SqlVariantFormatter.ToSqlVariant(obj);
									string text2 = Convert.ToBase64String((byte[])obj);
									xmlWriter.WriteString(text2);
								}
							}
							else if (obj is Enum || obj is char || obj is Guid)
							{
								xmlWriter.WriteString(obj.ToString());
							}
							else
							{
								xmlWriter.WriteValue(obj);
							}
							xmlWriter.WriteEndElement();
						}
					}
				}
				if (flag)
				{
					xmlWriter.WriteEndElement();
					return;
				}
			}
			else
			{
				if (xmlWriter == null)
				{
					throw new ArgumentNullException("xmlWriter");
				}
				bool flag2 = false;
				foreach (PropertyStruct propertyStruct2 in this.GetAllProperties(metadataObjectStruct, settingId, merge, dbSessionWrapper))
				{
					if (propertyStruct2.GetValue() != null)
					{
						if (!flag2)
						{
							xmlWriter.WriteStartElement("Properties", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
							flag2 = true;
						}
						xmlWriter.WriteStartElement("Property");
						xmlWriter.WriteAttributeString("Name", propertyStruct2.Name);
						object obj2 = propertyStruct2.GetValue();
						if (obj2 is long || obj2 is int || obj2 is short || obj2 is byte || obj2 is bool || obj2 is double || obj2 is DateTime || obj2 is decimal || obj2 is float || obj2 is string || obj2 is ushort || obj2 is uint || obj2 is ulong || obj2 is Guid || obj2 is char || obj2 is Enum || obj2 is sbyte)
						{
							if (obj2 is Enum)
							{
								if (obj2.GetType().Assembly.FullName.Equals(Assembly.GetExecutingAssembly().FullName))
								{
									xmlWriter.WriteAttributeString("Type", obj2.GetType().FullName);
								}
								else
								{
									xmlWriter.WriteAttributeString("Type", obj2.GetType().AssemblyQualifiedName);
								}
							}
							else
							{
								xmlWriter.WriteAttributeString("Type", obj2.GetType().FullName);
							}
						}
						else
						{
							xmlWriter.WriteAttributeString("Type", "System.Object");
						}
						DateTime? dateTime = obj2 as DateTime?;
						if (dateTime != null)
						{
							xmlWriter.WriteString(dateTime.Value.ToUniversalTime().ToString("u", DateTimeFormatInfo.InvariantInfo));
						}
						else
						{
							bool? flag4;
							bool? flag3 = (flag4 = obj2 as bool?);
							if (flag4 != null)
							{
								xmlWriter.WriteString(XmlConvert.ToString(flag3.Value));
							}
							else if (!(obj2 is long) && !(obj2 is int) && !(obj2 is short) && !(obj2 is byte) && !(obj2 is bool) && !(obj2 is double) && !(obj2 is DateTime) && !(obj2 is decimal) && !(obj2 is float) && !(obj2 is string) && !(obj2 is Enum) && !(obj2 is Guid) && !(obj2 is char))
							{
								if (obj2 is ushort || obj2 is uint || obj2 is ulong || obj2 is sbyte)
								{
									xmlWriter.WriteValue(obj2);
								}
								else
								{
									obj2 = SqlVariantFormatter.ToSqlVariant(obj2);
									string text3 = Convert.ToBase64String((byte[])obj2);
									xmlWriter.WriteString(text3);
								}
							}
							else if (obj2 is Enum || obj2 is char || obj2 is Guid)
							{
								xmlWriter.WriteString(obj2.ToString());
							}
							else
							{
								xmlWriter.WriteValue(obj2);
							}
						}
						xmlWriter.WriteEndElement();
					}
				}
				if (flag2)
				{
					xmlWriter.WriteEndElement();
				}
			}
		}

		// Token: 0x060214C4 RID: 136388 RVA: 0x00B8E0F4 File Offset: 0x00B8C2F4
		private void WriteXmlLocalizedNamesSliced(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, DbSessionWrapper dbSessionWrapper, PackageContents packageContents)
		{
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			bool flag = false;
			foreach (string text in MetadataObjectAccessor.GetAllSlices(metadataObjectStruct.Id, dbSessionWrapper))
			{
				IDictionary<uint, LocalizedNameStruct> dictionary = new Dictionary<uint, LocalizedNameStruct>();
				foreach (LocalizedNameStruct localizedNameStruct in this.GetAllLocalizedNames(metadataObjectStruct, text, false, dbSessionWrapper))
				{
					dictionary[localizedNameStruct.LCID] = localizedNameStruct;
				}
				if ((dictionary.ContainsKey(0U) && dictionary.Count > 1) || (!dictionary.ContainsKey(0U) && dictionary.Count > 0))
				{
					if (!flag)
					{
						xmlWriter.WriteStartElement("LocalizedDisplayNames", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
						flag = true;
					}
					foreach (LocalizedNameStruct localizedNameStruct2 in dictionary.Values)
					{
						if (localizedNameStruct2.LCID != 0U)
						{
							xmlWriter.WriteStartElement("LocalizedDisplayName");
							xmlWriter.WriteAttributeString("LCID", localizedNameStruct2.LCID.ToString(NumberFormatInfo.InvariantInfo));
							if (text != null)
							{
								xmlWriter.WriteAttributeString("Slice", text);
							}
							xmlWriter.WriteString(localizedNameStruct2.Value);
							xmlWriter.WriteEndElement();
						}
					}
				}
			}
			if (flag)
			{
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x060214C5 RID: 136389 RVA: 0x00B8E288 File Offset: 0x00B8C488
		private void WriteXmlLocalizedNamesUnsliced(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, string settingId, bool merge, DbSessionWrapper dbSessionWrapper, PackageContents packageContents)
		{
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			IDictionary<uint, LocalizedNameStruct> dictionary = new Dictionary<uint, LocalizedNameStruct>();
			foreach (LocalizedNameStruct localizedNameStruct in this.GetAllLocalizedNames(metadataObjectStruct, settingId, merge, dbSessionWrapper))
			{
				dictionary[localizedNameStruct.LCID] = localizedNameStruct;
			}
			if ((dictionary.ContainsKey(0U) && dictionary.Count > 1) || (!dictionary.ContainsKey(0U) && dictionary.Count > 0))
			{
				xmlWriter.WriteStartElement("LocalizedDisplayNames", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
				foreach (LocalizedNameStruct localizedNameStruct2 in dictionary.Values)
				{
					if (localizedNameStruct2.LCID != 0U)
					{
						xmlWriter.WriteStartElement("LocalizedDisplayName");
						xmlWriter.WriteAttributeString("LCID", localizedNameStruct2.LCID.ToString(NumberFormatInfo.InvariantInfo));
						xmlWriter.WriteString(localizedNameStruct2.Value);
						xmlWriter.WriteEndElement();
					}
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x060214C6 RID: 136390 RVA: 0x00B8E3A0 File Offset: 0x00B8C5A0
		protected virtual void WriteXmlLocalizedNames(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, string settingId, bool merge, DbSessionWrapper dbSessionWrapper, bool sliced, PackageContents packageContents)
		{
			if (sliced)
			{
				this.WriteXmlLocalizedNamesSliced(metadataObjectStruct, xmlWriter, dbSessionWrapper, packageContents);
				return;
			}
			this.WriteXmlLocalizedNamesUnsliced(metadataObjectStruct, xmlWriter, settingId, merge, dbSessionWrapper, packageContents);
		}

		// Token: 0x060214C7 RID: 136391 RVA: 0x00B8E3C4 File Offset: 0x00B8C5C4
		public virtual void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteAttributeString("Name", metadataObjectStruct.Name);
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				LocalizedNameStruct[] allLocalizedNames = this.GetAllLocalizedNames(metadataObjectStruct, null, false, dbSessionWrapper);
				string text = null;
				foreach (LocalizedNameStruct localizedNameStruct in allLocalizedNames)
				{
					if (localizedNameStruct.LCID == 0U)
					{
						text = localizedNameStruct.Value;
					}
				}
				if (text != null && !text.Equals(metadataObjectStruct.DefaultDisplayName))
				{
					xmlWriter.WriteAttributeString("DefaultDisplayName", text);
				}
				if (!metadataObjectStruct.IsCached)
				{
					xmlWriter.WriteAttributeString("IsCached", XmlConvert.ToString(metadataObjectStruct.IsCached));
				}
			}
			if ((packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames)
			{
				this.WriteXmlLocalizedNames(metadataObjectStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
			}
			if ((packageContents & PackageContents.Properties) == PackageContents.Properties)
			{
				this.WriteXmlProperties(metadataObjectStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
			}
		}

		// Token: 0x060214C8 RID: 136392 RVA: 0x00B8E4C8 File Offset: 0x00B8C6C8
		protected internal virtual T[] CreateTStructs<T>(DbSessionWrapper dbSessionWrapper, IDbCommand cmd, bool withCount, Guid partitionIdToCheck) where T : MetadataObjectStruct
		{
			T[] array2;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(cmd))
			{
				T[] array;
				if (withCount)
				{
					dataReader.Read();
					array = new T[(int)dataReader[0]];
					dataReader.NextResult();
					this.FillTStructs<T>(array, partitionIdToCheck, dataReader);
				}
				else
				{
					IList<T> list = this.FillTList<T>(partitionIdToCheck, dataReader);
					array = new T[list.Count];
					list.CopyTo(array, 0);
				}
				array2 = array;
			}
			return array2;
		}

		// Token: 0x060214C9 RID: 136393 RVA: 0x00B8E54C File Offset: 0x00B8C74C
		private void FillTStructs<T>(T[] arrayToFill, Guid partitionIdToCheck, IDataReader reader) where T : MetadataObjectStruct
		{
			int num = 0;
			while (reader.Read())
			{
				if (partitionIdToCheck.Equals(reader["PartitionId"]))
				{
					arrayToFill[num] = (T)((object)this.CreateStruct());
					this.FillStruct(arrayToFill[num], reader);
				}
				num++;
			}
		}

		// Token: 0x060214CA RID: 136394 RVA: 0x00B8E5A8 File Offset: 0x00B8C7A8
		private IList<T> FillTList<T>(Guid partitionIdToCheck, IDataReader reader) where T : MetadataObjectStruct
		{
			IList<T> list = new List<T>();
			int num = 0;
			while (reader.Read())
			{
				list.Add((T)((object)this.CreateStruct()));
				this.FillStruct(list[num], reader);
				num++;
			}
			return list;
		}

		// Token: 0x060214CB RID: 136395
		protected internal abstract MetadataObjectStruct CreateStruct();

		// Token: 0x060214CC RID: 136396 RVA: 0x00B8E5F0 File Offset: 0x00B8C7F0
		protected internal virtual void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			metadataObjectStruct.Id = Convert.ToUInt32((int)reader["Id"]);
			metadataObjectStruct.Name = (string)reader["Name"];
			metadataObjectStruct.IsCached = (bool)reader["IsCached"];
			metadataObjectStruct.ObjectVersion = (int)reader["Version"];
			metadataObjectStruct.PartitionId = (Guid)reader["PartitionId"];
		}

		// Token: 0x1700A859 RID: 43097
		// (get) Token: 0x060214CD RID: 136397 RVA: 0x00B8E670 File Offset: 0x00B8C870
		protected internal virtual Type MetadataObjectType
		{
			get
			{
				return typeof(IMetadataObject);
			}
		}

		// Token: 0x060214CE RID: 136398 RVA: 0x00B8E67C File Offset: 0x00B8C87C
		protected LobSystemStruct GetLobSystemStructForParameterStruct(ParameterStruct parameterStruct, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemForParameterId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, parameterStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, parameterStruct.PartitionId, dbCommand);
			LobSystemStruct[] array = LobSystemAccessor.Value.CreateTStructs<LobSystemStruct>(dbSessionWrapper, dbCommand, false, parameterStruct.PartitionId);
			return array[0];
		}

		// Token: 0x060214CF RID: 136399 RVA: 0x00B8E6F0 File Offset: 0x00B8C8F0
		protected LobSystemStruct GetLobSystemStructForTypeDescriptorStruct(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemForTypeDescriptorId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, typeDescriptorStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, typeDescriptorStruct.PartitionId, dbCommand);
			LobSystemStruct[] array = LobSystemAccessor.Value.CreateTStructs<LobSystemStruct>(dbSessionWrapper, dbCommand, false, typeDescriptorStruct.PartitionId);
			return array[0];
		}

		// Token: 0x060214D0 RID: 136400 RVA: 0x00B8E764 File Offset: 0x00B8C964
		protected internal void InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector lines, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (dbSessionWrapper.ServiceDatabase == null)
			{
				dbSessionWrapper = dbSessionWrapper.ServiceApplication.GetCachingDatabaseSessionWrapper();
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_BumpCacheInvalidationCounters", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@CacheLines", DbType.Int64, lines, dbCommand);
			long num = DateTime.Now.Ticks & 1152921504606842880L;
			int num2 = this.randomGenerator.Next(4094);
			DbObjectFactory.Value.CreateProviderDataParameter("@LastModified", DbType.Int64, num | (long)((ulong)num2), dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
		}

		// Token: 0x0401AFB6 RID: 110518
		private Random randomGenerator = new Random();
	}
}
