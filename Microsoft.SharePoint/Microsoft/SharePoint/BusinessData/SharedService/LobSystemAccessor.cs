using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.DotNetAssembly;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003887 RID: 14471
	internal class LobSystemAccessor : IndividuallySecurableMetadataObjectAccessor
	{
		// Token: 0x06021784 RID: 137092 RVA: 0x00BA701D File Offset: 0x00BA521D
		protected LobSystemAccessor()
		{
		}

		// Token: 0x1700A890 RID: 43152
		// (get) Token: 0x06021785 RID: 137093 RVA: 0x00BA7028 File Offset: 0x00BA5228
		public static LobSystemAccessor Value
		{
			get
			{
				if (LobSystemAccessor.value == null)
				{
					lock (LobSystemAccessor.syncRoot)
					{
						if (LobSystemAccessor.value == null)
						{
							LobSystemAccessor.value = new LobSystemAccessor();
						}
					}
				}
				return LobSystemAccessor.value;
			}
		}

		// Token: 0x06021786 RID: 137094 RVA: 0x00BA7080 File Offset: 0x00BA5280
		private void CheckRemoteAssemblyManipulationRights(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				IAccessControlList accessControlList = this.GetAccessControlList(lobSystemStruct, dbSessionWrapper);
				if (!accessControlList.AccessCheck(BdcRights.Edit))
				{
					ULS.SendTraceTag(1731226466U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, lobSystemStruct.Name));
					throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
				}
			}
		}

		// Token: 0x06021787 RID: 137095 RVA: 0x00BA70F0 File Offset: 0x00BA52F0
		public byte[] GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (lobSystemStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("LobSystemStruct.Id");
			}
			if (dbSessionWrapper == null)
			{
				throw new ArgumentNullException("dbSessionWrapper");
			}
			List<byte[]> lobSystemAllAssembliesBytes = this.GetLobSystemAllAssembliesBytes(lobSystemStruct, dbSessionWrapper);
			if (lobSystemAllAssembliesBytes == null)
			{
				return null;
			}
			return lobSystemAllAssembliesBytes[0];
		}

		// Token: 0x06021788 RID: 137096 RVA: 0x00BA7144 File Offset: 0x00BA5344
		public List<byte[]> GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (lobSystemStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("LobSystemStruct.Id");
			}
			if (dbSessionWrapper == null)
			{
				throw new ArgumentNullException("dbSessionWrapper");
			}
			ProxyGenerationResult lobSystemDataByLobSystem = this.GetLobSystemDataByLobSystem(lobSystemStruct, dbSessionWrapper);
			if (lobSystemDataByLobSystem == null || lobSystemDataByLobSystem.CompiledBytes == null)
			{
				return null;
			}
			byte[] compiledBytes = lobSystemDataByLobSystem.CompiledBytes;
			string systemUtilityTypeNameForLobSystem = this.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper);
			Type type = Type.GetType(systemUtilityTypeNameForLobSystem);
			byte[] array = compiledBytes;
			ISystemProxyAssemblyManager systemProxyAssemblyManager = Activator.CreateInstance(type) as ISystemProxyAssemblyManager;
			List<byte[]> list = null;
			if (systemProxyAssemblyManager != null)
			{
				try
				{
					IList<byte[]> list2;
					array = systemProxyAssemblyManager.RetreiveAssemblyBytes(compiledBytes, out list2);
					list = new List<byte[]>(list2);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1630627703U, ULSCat.msoulscat_SPS_BusinessData, ex, "Unexpected exception when trying to retreive assembly bytes from SystemUtility of Type '{0}'", new object[] { systemUtilityTypeNameForLobSystem });
					throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfISystemProxyAssemblyManager"), new object[] { systemUtilityTypeNameForLobSystem }), ex);
				}
				if (array == null || array.Length == 0)
				{
					ULS.SendTraceTag(1630627704U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "SystemUtility of Type '{0}' implements ISystemProxyAssemblyManager but did not ", new object[] { systemUtilityTypeNameForLobSystem });
					throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfISystemProxyAssemblyManager"), new object[] { systemUtilityTypeNameForLobSystem }));
				}
				list.Insert(0, array);
			}
			else
			{
				list = new List<byte[]>(1);
				list.Add(compiledBytes);
			}
			return list;
		}

		// Token: 0x06021789 RID: 137097 RVA: 0x00BA72C0 File Offset: 0x00BA54C0
		public ProxyGenerationResult GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			this.CheckRemoteAssemblyManipulationRights(lobSystemStruct, dbSessionWrapper);
			ULS.SendTraceTag(962999663U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemDataForLobSystemId for LobSystem with Id {0}", new object[] { lobSystemStruct.Id });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemDataBySystemId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, lobSystemStruct.PartitionId, dbCommand);
			ProxyGenerationResult proxyGenerationResult;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				bool flag = dataReader.Read();
				if (flag)
				{
					byte[] array = new byte[(int)dataReader["Length"]];
					dataReader.GetBytes(1, 0L, array, 0, array.Length);
					MemoryStream memoryStream = new MemoryStream(array);
					int num = memoryStream.ReadByte() + memoryStream.ReadByte() * 256;
					byte[] array2 = new byte[num];
					memoryStream.Read(array2, 0, num);
					byte[] array3 = new byte[array.Length - 2 - num];
					memoryStream.Read(array3, 0, array3.Length);
					memoryStream.Close();
					proxyGenerationResult = new ProxyGenerationResult
					{
						CompiledBytes = array3,
						Fingerprint = array2
					};
				}
				else
				{
					proxyGenerationResult = null;
				}
			}
			return proxyGenerationResult;
		}

		// Token: 0x0602178A RID: 137098 RVA: 0x00BA7428 File Offset: 0x00BA5628
		public void SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (proxyGenerationResult == null)
			{
				throw new ArgumentNullException("proxyGenerationResult");
			}
			ULS.SendTraceTag(962999664U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling SetLobSystemDataForLobSystemId for LobSystem with Id {0}", new object[] { lobSystemId });
			LobSystemStruct lobSystemStruct = (LobSystemStruct)base.GetMetadataObjectById(lobSystemId, partitionId, dbSessionWrapper);
			IAccessControlList accessControlList = this.GetAccessControlList(lobSystemStruct, dbSessionWrapper);
			if (!accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1735144049U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(this.GetAccessControlList(lobSystemStruct, dbSessionWrapper), this.MetadataObjectType, lobSystemStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, lobSystemStruct.Name, ExceptionHelper.Instance);
			}
			MemoryStream memoryStream = new MemoryStream();
			byte[] fingerprint = proxyGenerationResult.Fingerprint;
			if (fingerprint != null)
			{
				memoryStream.Write(new byte[]
				{
					(byte)(fingerprint.Length % 256),
					(byte)(fingerprint.Length / 256)
				}, 0, 2);
				memoryStream.Write(fingerprint, 0, fingerprint.Length);
			}
			else
			{
				Stream stream = memoryStream;
				byte[] array = new byte[2];
				stream.Write(array, 0, 2);
			}
			memoryStream.Write(proxyGenerationResult.CompiledBytes, 0, proxyGenerationResult.CompiledBytes.Length);
			memoryStream.Flush();
			byte[] buffer = memoryStream.GetBuffer();
			memoryStream.Close();
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetSystemDataBySystemId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@AssemblyName", DbType.String, "", dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Length", DbType.Int32, buffer.Length, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Data", DbType.Binary, buffer, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Result", DbType.Int32, 0, ParameterDirection.ReturnValue, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			if ((int)((IDbDataParameter)dbCommand.Parameters["@Result"]).Value == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { lobSystemId.ToString(CultureInfo.CurrentCulture) }));
			}
			if ((int)((IDbDataParameter)dbCommand.Parameters["@Result"]).Value != 1)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs1"));
			}
		}

		// Token: 0x0602178B RID: 137099 RVA: 0x00BA76AC File Offset: 0x00BA58AC
		public LobSystemStruct[] GetLobSystemsLikeName(string searchLikeName, int callerCultureLcid, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (searchLikeName == null)
			{
				throw new ArgumentNullException("searchLikeName");
			}
			if (searchLikeName != null && searchLikeName.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			ULS.SendTraceTag(962999665U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemsLikeName");
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemsLikeNameWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, callerCultureLcid, dbCommand);
			object obj = ((searchLikeName != null) ? Microsoft.SharePoint.BusinessData.Infrastructure.Util.FixupWildcardedString(searchLikeName, DbObjectFactory.Value.WildcardCharacter, DbObjectFactory.Value.WildcardEscapeSequence).ToUpper(MetadataObjectConstants.MetadataObjectNameCultureInfo) : null);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectName", DbType.String, obj, dbCommand);
			LobSystemStruct[] array = this.CreateTStructs<LobSystemStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				List<LobSystemStruct> list = new List<LobSystemStruct>();
				foreach (LobSystemStruct lobSystemStruct in array)
				{
					if (LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
					{
						list.Add(lobSystemStruct);
					}
				}
				return list.ToArray();
			}
			return array;
		}

		// Token: 0x0602178C RID: 137100 RVA: 0x00BA77E4 File Offset: 0x00BA59E4
		public LobSystemStruct GetLobSystemByName(string name, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name != null && name.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			ULS.SendTraceTag(962999666U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemByName for Name " + name);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemByName", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, dbCommand);
			LobSystemStruct[] array = this.CreateTStructs<LobSystemStruct>(dbSessionWrapper, dbCommand, false, partitionId);
			if (array.Length != 1)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, "LobSystem Name = {0}", new object[] { name }));
			}
			LobSystemStruct lobSystemStruct = array[0];
			if (BdcAccessControlList.CameThroughRemoteAdminService && !LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1718838320U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[] { "LobSystem", lobSystemStruct.Name }));
				throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
			}
			return lobSystemStruct;
		}

		// Token: 0x0602178D RID: 137101 RVA: 0x00BA793C File Offset: 0x00BA5B3C
		public LobSystemStruct[] GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemConstants.LobSystemsInModelQuery queryMode, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999667U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemsReferencedByEntitiesAssociatedWithModel for Model with Id {0}", new object[] { modelId });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemsReferencedByEntitiesAssociatedWithModelId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, modelId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Mode", DbType.Byte, Convert.ToByte(queryMode, CultureInfo.InvariantCulture), dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			LobSystemStruct[] array = this.CreateTStructs<LobSystemStruct>(dbSessionWrapper, dbCommand, false, partitionId);
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				List<LobSystemStruct> list = new List<LobSystemStruct>();
				foreach (LobSystemStruct lobSystemStruct in array)
				{
					if (LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
					{
						list.Add(lobSystemStruct);
					}
				}
				return list.ToArray();
			}
			return array;
		}

		// Token: 0x0602178E RID: 137102 RVA: 0x00BA7A38 File Offset: 0x00BA5C38
		public string GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (lobSystemStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("LobSystemStruct.Id");
			}
			Type type = null;
			switch (lobSystemStruct.SystemType)
			{
			case SystemType.Database:
				type = typeof(DbSystemUtility);
				break;
			case SystemType.WebService:
				type = typeof(WebServiceSystemUtility);
				break;
			case SystemType.Custom:
				type = this.GetCustomSystemUtilityType(lobSystemStruct, dbSessionWrapper);
				break;
			case SystemType.Wcf:
				type = typeof(WcfSystemUtility);
				break;
			case SystemType.DotNetAssembly:
				type = typeof(DotNetAssemblySystemUtility);
				break;
			case SystemType.OData:
				type = typeof(ODataSystemUtility);
				break;
			}
			if (lobSystemStruct.SystemType == SystemType.Custom)
			{
				return type.AssemblyQualifiedName;
			}
			return type.FullName;
		}

		// Token: 0x0602178F RID: 137103 RVA: 0x00BA7B04 File Offset: 0x00BA5D04
		private Type GetCustomSystemUtilityType(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			Type type;
			try
			{
				object obj = null;
				foreach (PropertyStruct propertyStruct in base.GetAllProperties(lobSystemStruct, null, false, dbSessionWrapper))
				{
					if (propertyStruct.Name == "SystemUtilityTypeName")
					{
						obj = propertyStruct.GetValue();
						break;
					}
				}
				if (obj == null)
				{
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_MissingCustomSystemUtilityTypeNameProperty"), new object[] { lobSystemStruct.Name }), "SystemUtilityTypeName", lobSystemStruct.Name, this.MetadataObjectType);
				}
				string text = obj as string;
				if (text == null)
				{
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_InvalidCustomSystemUtilityTypeNameProperty"), new object[] { lobSystemStruct.Name }), "SystemUtilityTypeName", lobSystemStruct.Name, this.MetadataObjectType);
				}
				type = Type.GetType(text, true);
			}
			catch (TypeLoadException ex)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeLoad"), "systemUtilityTypeName", ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileNotFound"), "systemUtilityTypeName", ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileLoad"), "systemUtilityTypeName", ex3);
			}
			if (!typeof(ISystemUtility).IsAssignableFrom(type))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadSubclassSysUtil"), "systemUtilityTypeName");
			}
			return type;
		}

		// Token: 0x06021790 RID: 137104 RVA: 0x00BA7CA4 File Offset: 0x00BA5EA4
		public void GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
		{
			this.CheckRemoteAssemblyManipulationRights(lobSystemStruct, dbSessionWrapper);
			ILobSystemStruct lobSystemStruct2 = new ApplicationServerLobSystemStruct(lobSystemStruct, Type.GetType(this.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper), true), null, bdcServiceApplication);
			ProxyAssemblyCache.Value.GetProxyAssembly(lobSystemStruct2);
		}

		// Token: 0x06021791 RID: 137105 RVA: 0x00BA7CDC File Offset: 0x00BA5EDC
		public void DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
		{
			this.CheckRemoteAssemblyManipulationRights(lobSystemStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetSystemDataBySystemId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@AssemblyName", DbType.String, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Length", DbType.Int32, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Data", DbType.Binary, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, lobSystemStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Result", DbType.Int32, 0, ParameterDirection.ReturnValue, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, lobSystemStruct.PartitionId, dbSessionWrapper);
			if ((int)((IDbDataParameter)dbCommand.Parameters["@Result"]).Value == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { lobSystemStruct.Id.ToString(CultureInfo.CurrentCulture) }));
			}
			ILobSystemStruct lobSystemStruct2 = new ApplicationServerLobSystemStruct(lobSystemStruct, Type.GetType(this.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper), true), null, bdcServiceApplication);
			ProxyAssemblyCache.Value.RemoveAssembly(lobSystemStruct2);
		}

		// Token: 0x06021792 RID: 137106 RVA: 0x00BA7E41 File Offset: 0x00BA6041
		public override MetadataObjectStruct GetMetadataObjectById(uint lobSystemId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<LobSystemStruct>(lobSystemId, performErrorCheck, partitionId, "proc_ar_GetSystemById", dbSessionWrapper);
		}

		// Token: 0x06021793 RID: 137107 RVA: 0x00BA7E54 File Offset: 0x00BA6054
		public int GetEntityCount(uint lobSystemId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesForSystemCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, false, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			int num;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				dataReader.Read();
				num = (int)dataReader[0];
			}
			return num;
		}

		// Token: 0x06021794 RID: 137108 RVA: 0x00BA7EF8 File Offset: 0x00BA60F8
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (parentStruct == null)
			{
				throw new ArgumentNullException("parentStruct");
			}
			if (rawValues == null)
			{
				throw new ArgumentNullException("rawValues");
			}
			LobSystemStruct lobSystemStruct = rawValues as LobSystemStruct;
			base.CheckCreateAccess(parentStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(lobSystemStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache, lobSystemStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021795 RID: 137109 RVA: 0x00BA7F50 File Offset: 0x00BA6150
		private LobSystemStruct CreateInternal(LobSystemStruct rawValues, DbSessionWrapper dbSessionWrapper)
		{
			if (rawValues == null)
			{
				throw new ArgumentNullException("rawValues");
			}
			if (!Enum.IsDefined(typeof(SystemType), rawValues.SystemType))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystem_BadType"), "rawValues.SystemType");
			}
			this.CheckSystemType(rawValues.SystemType);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateSystem", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemType", DbType.Byte, rawValues.SystemType, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (LobSystemStruct)this.PostCreate(dbCommand, -1, rawValues, rawValues, dbSessionWrapper);
		}

		// Token: 0x06021796 RID: 137110 RVA: 0x00BA7FFC File Offset: 0x00BA61FC
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
			this.CheckSystemType(lobSystemStruct.SystemType);
			base.Update(lobSystemStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateSystemById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, lobSystemStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemType", DbType.Byte, lobSystemStruct.SystemType, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, -1, lobSystemStruct, null, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache, lobSystemStruct.PartitionId, dbSessionWrapper);
			return lobSystemStruct;
		}

		// Token: 0x06021797 RID: 137111 RVA: 0x00BA808C File Offset: 0x00BA628C
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
			base.Delete(lobSystemStruct, dbSessionWrapper);
			this.DeleteInternal(lobSystemStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache, lobSystemStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021798 RID: 137112 RVA: 0x00BA80D4 File Offset: 0x00BA62D4
		internal void DeleteInternal(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (this.GetEntityCount(lobSystemStruct.Id, lobSystemStruct.PartitionId, dbSessionWrapper) != 0)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_UndeletedChild"), new object[]
				{
					this.MetadataObjectType.Name,
					lobSystemStruct.Name,
					lobSystemStruct.Id
				}));
			}
			foreach (LobSystemInstanceStruct lobSystemInstanceStruct in LobSystemInstanceAccessor.Value.GetLobSystemInstancesForLobSystem(lobSystemStruct.Id, lobSystemStruct.PartitionId, dbSessionWrapper))
			{
				LobSystemInstanceAccessor.Value.DeleteInternal(lobSystemInstanceStruct, dbSessionWrapper);
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteSystemById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, lobSystemStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, lobSystemStruct, dbSessionWrapper);
			BdcEventBroker.Instance.NotifyObjectCacheInvalidation(typeof(ILobSystemStruct));
		}

		// Token: 0x06021799 RID: 137113 RVA: 0x00BA831C File Offset: 0x00BA651C
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (parentStruct == null)
			{
				throw new ArgumentNullException("parentStruct");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = LobSystemParser.MergeXml<LobSystemStruct, LobSystemInstanceStruct, EntityStruct>(xmlReader, parseContext, packageContents, (string name) => this.GetLobSystemsLikeName(name, callerCultureLcid, parentStruct.PartitionId, dbSessionWrapper)[0], delegate(LobSystemStruct lobSystemStruct)
			{
				this.ReadXmlLocalizedNames(lobSystemStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
				this.ReadXmlProperties(lobSystemStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
				this.MergeXmlSecurity(lobSystemStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper);
			}, (LobSystemStruct lobSystemStruct) => (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, lobSystemStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (LobSystemStruct lobSystemStruct) => (EntityStruct)EntityAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, lobSystemStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x0602179A RID: 137114 RVA: 0x00BA8438 File Offset: 0x00BA6638
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct administrationMetadataCatalogStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (administrationMetadataCatalogStruct == null)
			{
				throw new ArgumentNullException("administrationMetadataCatalogStruct");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			base.CheckCreateAccess(administrationMetadataCatalogStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, administrationMetadataCatalogStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			if (metadataObjectStruct != null)
			{
				base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			}
			return metadataObjectStruct;
		}

		// Token: 0x0602179B RID: 137115 RVA: 0x00BA864C File Offset: 0x00BA684C
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct administrationMetadataCatalogStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (administrationMetadataCatalogStruct == null)
			{
				throw new ArgumentNullException("administrationMetadataCatalogStruct");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			bool flag = false;
			LobSystemStruct lobSystemStruct2 = LobSystemParser.ReadXml<LobSystemStruct, LobSystemInstanceStruct, EntityStruct>(xmlReader, parseContext, packageContents, (string name, string displayName, bool isCached, SystemType systemType) => this.CreateLobSystemWrapper(new LobSystemStruct(0U, name, isCached, 0, systemType, administrationMetadataCatalogStruct.PartitionId), displayName, callerCultureLcid, dbSessionWrapper, parseContext), (LobSystemStruct lobSystemStruct, string lobSystemName) => this.ReadResources(lobSystemStruct, administrationMetadataCatalogStruct.PartitionId, lobSystemName, xmlReader, parseContext, packageContents, null, callerCultureLcid, dbSessionWrapper, sliced), delegate(string name)
			{
				LobSystemStruct[] lobSystemsLikeName = this.GetLobSystemsLikeName(name, callerCultureLcid, administrationMetadataCatalogStruct.PartitionId, dbSessionWrapper);
				if (lobSystemsLikeName.Length != 1)
				{
					return null;
				}
				return lobSystemsLikeName[0];
			}, (LobSystemStruct lobSystemStruct) => (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, lobSystemStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (LobSystemStruct lobSystemStruct) => (EntityStruct)EntityAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, lobSystemStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (LobSystemStruct lobSystemStruct) => new ApplicationServerLobSystemStruct(lobSystemStruct, Type.GetType(this.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper), true), null, bdcServiceApplication), sliced, out flag);
			if (lobSystemStruct2 != null)
			{
				if (flag)
				{
					base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, lobSystemStruct2.PartitionId, dbSessionWrapper);
				}
				return lobSystemStruct2;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CouldNotReadObjectInXml"), new object[] { this.MetadataObjectType }), parseContext);
		}

		// Token: 0x0602179C RID: 137116 RVA: 0x00BA87C0 File Offset: 0x00BA69C0
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			this.WriteXml(metadataObjectStruct, xmlWriter, packageContents, null, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		}

		// Token: 0x0602179D RID: 137117 RVA: 0x00BA87E0 File Offset: 0x00BA69E0
		public void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, ModelStruct modelStruct, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("LobSystem", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlWriter.WriteAttributeString("Type", lobSystemStruct.SystemType.ToString());
			}
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			if ((packageContents & (PackageContents.Model | PackageContents.InlineProxies)) == (PackageContents.Model | PackageContents.InlineProxies))
			{
				xmlWriter.WriteStartElement("Proxy");
				ProxyGenerationResult lobSystemDataByLobSystem = this.GetLobSystemDataByLobSystem(lobSystemStruct, dbSessionWrapper);
				if (lobSystemDataByLobSystem != null)
				{
					MemoryStream memoryStream = new MemoryStream();
					byte[] fingerprint = lobSystemDataByLobSystem.Fingerprint;
					if (fingerprint != null)
					{
						memoryStream.Write(new byte[]
						{
							(byte)(fingerprint.Length % 256),
							(byte)(fingerprint.Length / 256)
						}, 0, 2);
						memoryStream.Write(fingerprint, 0, fingerprint.Length);
					}
					else
					{
						Stream stream = memoryStream;
						byte[] array = new byte[2];
						stream.Write(array, 0, 2);
					}
					memoryStream.Write(lobSystemDataByLobSystem.CompiledBytes, 0, lobSystemDataByLobSystem.CompiledBytes.Length);
					memoryStream.Flush();
					xmlWriter.WriteString(Convert.ToBase64String(memoryStream.GetBuffer()));
					memoryStream.Close();
				}
				xmlWriter.WriteEndElement();
			}
			LobSystemInstanceStruct[] lobSystemInstancesForLobSystem = LobSystemInstanceAccessor.Value.GetLobSystemInstancesForLobSystem(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
			if (lobSystemInstancesForLobSystem.Length > 0)
			{
				xmlWriter.WriteStartElement("LobSystemInstances");
				foreach (LobSystemInstanceStruct lobSystemInstanceStruct in lobSystemInstancesForLobSystem)
				{
					LobSystemInstanceAccessor.Value.WriteXml(lobSystemInstanceStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			IDictionary<uint, EntityStruct> dictionary = new Dictionary<uint, EntityStruct>();
			if (modelStruct != null)
			{
				foreach (EntityStruct entityStruct in EntityAccessor.Value.GetEntitiesReferencedByModelId(modelStruct.Id, EntityConstants.EntitiesInModelQuery.AllEntitiesInModel, false, modelStruct.PartitionId, dbSessionWrapper))
				{
					dictionary[entityStruct.Id] = entityStruct;
				}
			}
			EntityStruct[] entitiesForSystem = EntityAccessor.Value.GetEntitiesForSystem(metadataObjectStruct.Id, false, metadataObjectStruct.PartitionId, dbSessionWrapper);
			if (entitiesForSystem.Length > 0)
			{
				xmlWriter.WriteStartElement("Entities");
				foreach (EntityStruct entityStruct2 in entitiesForSystem)
				{
					if (modelStruct != null && dictionary.ContainsKey(entityStruct2.Id))
					{
						EntityAccessor.Value.WriteXml(entityStruct2, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
					}
					else if (modelStruct == null)
					{
						EntityAccessor.Value.WriteXml(entityStruct2, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
					}
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x0602179E RID: 137118 RVA: 0x00BA8A8C File Offset: 0x00BA6C8C
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new LobSystemStruct();
		}

		// Token: 0x0602179F RID: 137119 RVA: 0x00BA8A94 File Offset: 0x00BA6C94
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
			if (Enum.IsDefined(typeof(SystemType), Convert.ToInt32(reader["SystemType"], CultureInfo.InvariantCulture)))
			{
				lobSystemStruct.SystemType = (SystemType)((byte)reader["SystemType"]);
				return;
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(metadataObjectStruct.Id, metadataObjectStruct.Name, "SystemType", this.MetadataObjectType);
		}

		// Token: 0x1700A891 RID: 43153
		// (get) Token: 0x060217A0 RID: 137120 RVA: 0x00BA8B0E File Offset: 0x00BA6D0E
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(ILobSystem);
			}
		}

		// Token: 0x060217A1 RID: 137121 RVA: 0x00BA8B1C File Offset: 0x00BA6D1C
		private LobSystemStruct CreateLobSystemWrapper(LobSystemStruct rawValues, string displayName, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, ParseContext context)
		{
			LobSystemStruct lobSystemStruct2;
			try
			{
				LobSystemStruct lobSystemStruct = this.CreateInternal(rawValues, dbSessionWrapper);
				context.CreatedLobSystems.Add(lobSystemStruct);
				base.SaveLocalizedNameInternal(lobSystemStruct, 0U, (displayName != null) ? displayName : rawValues.Name, null, dbSessionWrapper);
				lobSystemStruct2 = lobSystemStruct;
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.DuplicateMetadataObjectException)
			{
				LobSystemStruct lobSystemStruct3 = this.GetLobSystemsLikeName(rawValues.Name, callerCultureLcid, rawValues.PartitionId, dbSessionWrapper)[0];
				if (rawValues.SystemType != lobSystemStruct3.SystemType)
				{
					throw;
				}
				lobSystemStruct2 = null;
			}
			return lobSystemStruct2;
		}

		// Token: 0x060217A2 RID: 137122 RVA: 0x00BA8B9C File Offset: 0x00BA6D9C
		private bool ReadResources(LobSystemStruct lobSystemStruct, Guid partitionId, string lobSystemName, XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, string settingId, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (lobSystemStruct != null)
			{
				this.ReadXmlLocalizedNames(lobSystemStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
				this.ReadXmlProperties(lobSystemStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
				this.ReadXmlSecurity(lobSystemStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper, sliced);
				return true;
			}
			LobSystemStruct lobSystemStruct2 = this.GetLobSystemsLikeName(lobSystemName, callerCultureLcid, partitionId, dbSessionWrapper)[0];
			PropertyStruct[] allProperties = base.GetAllProperties(lobSystemStruct2, null, false, dbSessionWrapper);
			HybridDictionary hybridDictionary = new HybridDictionary();
			this.ReadXmlLocalizedNames(lobSystemStruct2, xmlReader, parseContext, PackageContents.None, settingId, dbSessionWrapper, sliced);
			MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, true, hybridDictionary, lobSystemName, typeof(LobSystemStruct));
			bool flag = true;
			int num = 0;
			foreach (PropertyStruct propertyStruct in allProperties)
			{
				if (!hybridDictionary.Contains(propertyStruct.Name) || !hybridDictionary[propertyStruct.Name].Equals(propertyStruct.GetValue()))
				{
					flag = false;
					break;
				}
				num++;
			}
			if (flag && num == hybridDictionary.Count)
			{
				this.ReadXmlSecurity(lobSystemStruct2, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper, sliced);
				parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_AlreadyLoaded"), new object[] { lobSystemName }));
				return false;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_Collision"), new object[] { lobSystemName }), parseContext);
		}

		// Token: 0x060217A3 RID: 137123 RVA: 0x00BA8D10 File Offset: 0x00BA6F10
		protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			return EntityAccessor.Value.GetEntitiesForSystem(metadataObjectStruct.Id, false, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x060217A4 RID: 137124 RVA: 0x00BA8D2C File Offset: 0x00BA6F2C
		public void CheckSystemType(SystemType type)
		{
			bool flag = SPFarm.Local.ServerDebugFlags.Contains(57007);
			bool flag2 = SPFarm.Local.ServerDebugFlags.Contains(57008);
			if (type == SystemType.DotNetAssembly && !flag)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_DotNetAssemblyTypeNotSupported"));
			}
			if (type == SystemType.WebService && !flag2)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_WebServiceTypeNotSupported"));
			}
		}

		// Token: 0x0401B036 RID: 110646
		private static LobSystemAccessor value;

		// Token: 0x0401B037 RID: 110647
		private static object syncRoot = new object();
	}
}
