using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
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

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class LobSystemAccessor : IndividuallySecurableMetadataObjectAccessor
{
	private static LobSystemAccessor value;

	private static object syncRoot = new object();

	public static LobSystemAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new LobSystemAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(ILobSystem);

	protected LobSystemAccessor()
	{
	}

	private void CheckRemoteAssemblyManipulationRights(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			IAccessControlList accessControlList = GetAccessControlList(lobSystemStruct, dbSessionWrapper);
			if (!accessControlList.AccessCheck((BdcRights)2))
			{
				ULS.SendTraceTag(1731226466u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, lobSystemStruct.Name));
				throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
			}
		}
	}

	public byte[] GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (lobSystemStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("LobSystemStruct.Id");
		}
		if (dbSessionWrapper == null)
		{
			throw new ArgumentNullException("dbSessionWrapper");
		}
		return GetLobSystemAllAssembliesBytes(lobSystemStruct, dbSessionWrapper)?[0];
	}

	public List<byte[]> GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (lobSystemStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("LobSystemStruct.Id");
		}
		if (dbSessionWrapper == null)
		{
			throw new ArgumentNullException("dbSessionWrapper");
		}
		ProxyGenerationResult lobSystemDataByLobSystem = GetLobSystemDataByLobSystem(lobSystemStruct, dbSessionWrapper);
		if (lobSystemDataByLobSystem == null || lobSystemDataByLobSystem.CompiledBytes == null)
		{
			return null;
		}
		byte[] compiledBytes = lobSystemDataByLobSystem.CompiledBytes;
		string systemUtilityTypeNameForLobSystem = GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper);
		Type type = Type.GetType(systemUtilityTypeNameForLobSystem);
		byte[] array = compiledBytes;
		object obj = Activator.CreateInstance(type);
		ISystemProxyAssemblyManager val = (ISystemProxyAssemblyManager)((obj is ISystemProxyAssemblyManager) ? obj : null);
		List<byte[]> list = null;
		if (val != null)
		{
			try
			{
				IList<byte[]> collection = default(IList<byte[]>);
				array = val.RetreiveAssemblyBytes(compiledBytes, ref collection);
				list = new List<byte[]>(collection);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1630627703u, ULSCat.msoulscat_SPS_BusinessData, ex, "Unexpected exception when trying to retreive assembly bytes from SystemUtility of Type '{0}'", systemUtilityTypeNameForLobSystem);
				throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfISystemProxyAssemblyManager"), new object[1] { systemUtilityTypeNameForLobSystem }), ex);
			}
			if (array == null || array.Length == 0)
			{
				ULS.SendTraceTag(1630627704u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "SystemUtility of Type '{0}' implements ISystemProxyAssemblyManager but did not ", systemUtilityTypeNameForLobSystem);
				throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfISystemProxyAssemblyManager"), new object[1] { systemUtilityTypeNameForLobSystem }));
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

	public ProxyGenerationResult GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		CheckRemoteAssemblyManipulationRights(lobSystemStruct, dbSessionWrapper);
		ULS.SendTraceTag(962999663u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemDataForLobSystemId for LobSystem with Id {0}", lobSystemStruct.Id);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemDataBySystemId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, lobSystemStruct.PartitionId, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		if (dataReader.Read())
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
			ProxyGenerationResult val = new ProxyGenerationResult();
			val.CompiledBytes = array3;
			val.Fingerprint = array2;
			return val;
		}
		return null;
	}

	public void SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (proxyGenerationResult == null)
		{
			throw new ArgumentNullException("proxyGenerationResult");
		}
		ULS.SendTraceTag(962999664u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling SetLobSystemDataForLobSystemId for LobSystem with Id {0}", lobSystemId);
		LobSystemStruct lobSystemStruct = (LobSystemStruct)GetMetadataObjectById(lobSystemId, partitionId, dbSessionWrapper);
		IAccessControlList accessControlList = GetAccessControlList(lobSystemStruct, dbSessionWrapper);
		if (!accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1735144049u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(GetAccessControlList(lobSystemStruct, dbSessionWrapper), (MemberInfo)MetadataObjectType, lobSystemStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, lobSystemStruct.Name, ExceptionHelper.Instance);
		}
		MemoryStream memoryStream = new MemoryStream();
		byte[] fingerprint = proxyGenerationResult.Fingerprint;
		if (fingerprint != null)
		{
			memoryStream.Write(new byte[2]
			{
				(byte)(fingerprint.Length % 256),
				(byte)(fingerprint.Length / 256)
			}, 0, 2);
			memoryStream.Write(fingerprint, 0, fingerprint.Length);
		}
		else
		{
			byte[] buffer = new byte[2];
			memoryStream.Write(buffer, 0, 2);
		}
		memoryStream.Write(proxyGenerationResult.CompiledBytes, 0, proxyGenerationResult.CompiledBytes.Length);
		memoryStream.Flush();
		byte[] buffer2 = memoryStream.GetBuffer();
		memoryStream.Close();
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetSystemDataBySystemId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@AssemblyName", DbType.String, "", dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Length", DbType.Int32, buffer2.Length, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Data", DbType.Binary, buffer2, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Result", DbType.Int32, 0, ParameterDirection.ReturnValue, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		if ((int)((IDbDataParameter)dbCommand.Parameters["@Result"]).Value == -2)
		{
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { lobSystemId.ToString(CultureInfo.CurrentCulture) }));
		}
		if ((int)((IDbDataParameter)dbCommand.Parameters["@Result"]).Value != 1)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs1"));
		}
	}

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
		ULS.SendTraceTag(962999665u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemsLikeName");
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemsLikeNameWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, callerCultureLcid, cmd);
		object obj = ((searchLikeName != null) ? Util.FixupWildcardedString(searchLikeName, DbObjectFactory.Value.WildcardCharacter, DbObjectFactory.Value.WildcardEscapeSequence).ToUpper(MetadataObjectConstants.MetadataObjectNameCultureInfo) : null);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectName", DbType.String, obj, cmd);
		LobSystemStruct[] array = CreateTStructs<LobSystemStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			List<LobSystemStruct> list = new List<LobSystemStruct>();
			LobSystemStruct[] array2 = array;
			foreach (LobSystemStruct lobSystemStruct in array2)
			{
				if (Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
				{
					list.Add(lobSystemStruct);
				}
			}
			return list.ToArray();
		}
		return array;
	}

	public LobSystemStruct GetLobSystemByName(string name, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (name != null && name.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		ULS.SendTraceTag(962999666u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemByName for Name " + name);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemByName", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, cmd);
		LobSystemStruct[] array = CreateTStructs<LobSystemStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
		if (array.Length == 1)
		{
			LobSystemStruct lobSystemStruct = array[0];
			if (BdcAccessControlList.CameThroughRemoteAdminService && !Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
			{
				ULS.SendTraceTag(1718838320u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[2] { "LobSystem", lobSystemStruct.Name }));
				throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
			}
			return lobSystemStruct;
		}
		throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, "LobSystem Name = {0}", new object[1] { name }));
	}

	public LobSystemStruct[] GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemConstants.LobSystemsInModelQuery queryMode, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999667u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemsReferencedByEntitiesAssociatedWithModel for Model with Id {0}", modelId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemsReferencedByEntitiesAssociatedWithModelId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, modelId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Mode", DbType.Byte, Convert.ToByte(queryMode, CultureInfo.InvariantCulture), cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		LobSystemStruct[] array = CreateTStructs<LobSystemStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			List<LobSystemStruct> list = new List<LobSystemStruct>();
			LobSystemStruct[] array2 = array;
			foreach (LobSystemStruct lobSystemStruct in array2)
			{
				if (Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
				{
					list.Add(lobSystemStruct);
				}
			}
			return list.ToArray();
		}
		return array;
	}

	public string GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between Unknown and I4
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (lobSystemStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("LobSystemStruct.Id");
		}
		Type type = null;
		SystemType systemType = lobSystemStruct.SystemType;
		switch (systemType - 1)
		{
		case 0:
			type = typeof(DbSystemUtility);
			break;
		case 8:
			type = typeof(DotNetAssemblySystemUtility);
			break;
		case 1:
			type = typeof(WebServiceSystemUtility);
			break;
		case 7:
			type = typeof(WcfSystemUtility);
			break;
		case 9:
			type = typeof(ODataSystemUtility);
			break;
		case 5:
			type = GetCustomSystemUtilityType(lobSystemStruct, dbSessionWrapper);
			break;
		}
		if ((int)lobSystemStruct.SystemType == 6)
		{
			return type.AssemblyQualifiedName;
		}
		return type.FullName;
	}

	private Type GetCustomSystemUtilityType(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		Type type;
		try
		{
			object obj = null;
			PropertyStruct[] allProperties = GetAllProperties(lobSystemStruct, null, merged: false, dbSessionWrapper);
			foreach (PropertyStruct propertyStruct in allProperties)
			{
				if (propertyStruct.Name == "SystemUtilityTypeName")
				{
					obj = propertyStruct.GetValue();
					break;
				}
			}
			if (obj == null)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_MissingCustomSystemUtilityTypeNameProperty"), new object[1] { lobSystemStruct.Name }), "SystemUtilityTypeName", lobSystemStruct.Name, MetadataObjectType);
			}
			if (!(obj is string typeName))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_InvalidCustomSystemUtilityTypeNameProperty"), new object[1] { lobSystemStruct.Name }), "SystemUtilityTypeName", lobSystemStruct.Name, MetadataObjectType);
			}
			type = Type.GetType(typeName, throwOnError: true);
		}
		catch (TypeLoadException innerException)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeLoad"), "systemUtilityTypeName", innerException);
		}
		catch (FileNotFoundException innerException2)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileNotFound"), "systemUtilityTypeName", innerException2);
		}
		catch (FileLoadException innerException3)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileLoad"), "systemUtilityTypeName", innerException3);
		}
		if (!typeof(ISystemUtility).IsAssignableFrom(type))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadSubclassSysUtil"), "systemUtilityTypeName");
		}
		return type;
	}

	public void GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
	{
		CheckRemoteAssemblyManipulationRights(lobSystemStruct, dbSessionWrapper);
		ILobSystemStruct lobSystem = (ILobSystemStruct)(object)new ApplicationServerLobSystemStruct(lobSystemStruct, Type.GetType(GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper), throwOnError: true), null, bdcServiceApplication);
		ProxyAssemblyCache.Value.GetProxyAssembly(lobSystem);
	}

	public void DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
	{
		CheckRemoteAssemblyManipulationRights(lobSystemStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetSystemDataBySystemId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@AssemblyName", DbType.String, DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Length", DbType.Int32, DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Data", DbType.Binary, DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, lobSystemStruct.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Result", DbType.Int32, 0, ParameterDirection.ReturnValue, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, lobSystemStruct.PartitionId, dbSessionWrapper);
		if ((int)((IDbDataParameter)dbCommand.Parameters["@Result"]).Value == -2)
		{
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { lobSystemStruct.Id.ToString(CultureInfo.CurrentCulture) }));
		}
		ILobSystemStruct lobSystem = (ILobSystemStruct)(object)new ApplicationServerLobSystemStruct(lobSystemStruct, Type.GetType(GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper), throwOnError: true), null, bdcServiceApplication);
		ProxyAssemblyCache.Value.RemoveAssembly(lobSystem);
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint lobSystemId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<LobSystemStruct>(lobSystemId, performErrorCheck, partitionId, "proc_ar_GetSystemById", dbSessionWrapper);
	}

	public int GetEntityCount(uint lobSystemId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesForSystemCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, false, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		dataReader.Read();
		return (int)dataReader[0];
	}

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
		CheckCreateAccess(parentStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(lobSystemStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache, lobSystemStruct.PartitionId, dbSessionWrapper);
		return result;
	}

	private LobSystemStruct CreateInternal(LobSystemStruct rawValues, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (rawValues == null)
		{
			throw new ArgumentNullException("rawValues");
		}
		if (!Enum.IsDefined(typeof(SystemType), rawValues.SystemType))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystem_BadType"), "rawValues.SystemType");
		}
		CheckSystemType(rawValues.SystemType);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateSystem", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemType", DbType.Byte, rawValues.SystemType, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (LobSystemStruct)PostCreate(dbCommand, -1, rawValues, rawValues, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
		CheckSystemType(lobSystemStruct.SystemType);
		base.Update((MetadataObjectStruct)lobSystemStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateSystemById", dbSessionWrapper);
		UpdateCommon(dbCommand, lobSystemStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemType", DbType.Byte, lobSystemStruct.SystemType, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, -1, lobSystemStruct, null, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache, lobSystemStruct.PartitionId, dbSessionWrapper);
		return lobSystemStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
		base.Delete((MetadataObjectStruct)lobSystemStruct, dbSessionWrapper);
		DeleteInternal(lobSystemStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache, lobSystemStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (GetEntityCount(lobSystemStruct.Id, lobSystemStruct.PartitionId, dbSessionWrapper) != 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_UndeletedChild"), new object[3] { MetadataObjectType.Name, lobSystemStruct.Name, lobSystemStruct.Id }));
		}
		LobSystemInstanceStruct[] lobSystemInstancesForLobSystem = LobSystemInstanceAccessor.Value.GetLobSystemInstancesForLobSystem(lobSystemStruct.Id, lobSystemStruct.PartitionId, dbSessionWrapper);
		foreach (LobSystemInstanceStruct lobSystemInstanceStruct in lobSystemInstancesForLobSystem)
		{
			LobSystemInstanceAccessor.Value.DeleteInternal(lobSystemInstanceStruct, dbSessionWrapper);
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteSystemById", dbSessionWrapper);
		DeleteCommon(dbCommand, lobSystemStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, lobSystemStruct, dbSessionWrapper);
		BdcEventBroker.Instance.NotifyObjectCacheInvalidation(typeof(ILobSystemStruct));
	}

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
		MetadataObjectStruct metadataObjectStruct = LobSystemParser.MergeXml(xmlReader, parseContext, packageContents, (string name) => GetLobSystemsLikeName(name, callerCultureLcid, parentStruct.PartitionId, dbSessionWrapper)[0], delegate(LobSystemStruct lobSystemStruct)
		{
			ReadXmlLocalizedNames(lobSystemStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
			ReadXmlProperties(lobSystemStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
			MergeXmlSecurity(lobSystemStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper);
		}, (LobSystemStruct lobSystemStruct) => (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, lobSystemStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (LobSystemStruct lobSystemStruct) => (EntityStruct)EntityAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, lobSystemStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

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
		CheckCreateAccess(administrationMetadataCatalogStruct, dbSessionWrapper);
		MetadataObjectStruct metadataObjectStruct = ReadXmlInternal(xmlReader, parseContext, packageContents, administrationMetadataCatalogStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
		if (metadataObjectStruct != null)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}
		return metadataObjectStruct;
	}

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
		bool duplicateLobDetected = false;
		LobSystemStruct lobSystemStruct = LobSystemParser.ReadXml(xmlReader, parseContext, packageContents, (string name, string displayName, bool isCached, SystemType systemType) => CreateLobSystemWrapper(new LobSystemStruct(0u, name, isCached, 0, systemType, administrationMetadataCatalogStruct.PartitionId), displayName, callerCultureLcid, dbSessionWrapper, parseContext), (LobSystemStruct lobSystemStruct2, string lobSystemName) => ReadResources(lobSystemStruct2, administrationMetadataCatalogStruct.PartitionId, lobSystemName, xmlReader, parseContext, packageContents, null, callerCultureLcid, dbSessionWrapper, sliced), delegate(string name)
		{
			LobSystemStruct[] lobSystemsLikeName = GetLobSystemsLikeName(name, callerCultureLcid, administrationMetadataCatalogStruct.PartitionId, dbSessionWrapper);
			return (lobSystemsLikeName.Length != 1) ? null : lobSystemsLikeName[0];
		}, (LobSystemStruct parentStruct) => (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, parentStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (LobSystemStruct parentStruct) => (EntityStruct)EntityAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, parentStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (LobSystemStruct lobSystemStruct2) => (ILobSystemStruct)(object)new ApplicationServerLobSystemStruct(lobSystemStruct2, Type.GetType(GetSystemUtilityTypeNameForLobSystem(lobSystemStruct2, dbSessionWrapper), throwOnError: true), null, bdcServiceApplication), sliced, out duplicateLobDetected);
		if (lobSystemStruct != null)
		{
			if (duplicateLobDetected)
			{
				InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, lobSystemStruct.PartitionId, dbSessionWrapper);
			}
			return lobSystemStruct;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CouldNotReadObjectInXml"), new object[1] { MetadataObjectType }), parseContext);
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		WriteXml(metadataObjectStruct, xmlWriter, packageContents, null, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
	}

	public void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, ModelStruct modelStruct, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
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
			xmlWriter.WriteAttributeString("Type", ((object)lobSystemStruct.SystemType).ToString());
		}
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		if ((packageContents & (PackageContents.Model | PackageContents.InlineProxies)) == (PackageContents.Model | PackageContents.InlineProxies))
		{
			xmlWriter.WriteStartElement("Proxy");
			ProxyGenerationResult lobSystemDataByLobSystem = GetLobSystemDataByLobSystem(lobSystemStruct, dbSessionWrapper);
			if (lobSystemDataByLobSystem != null)
			{
				MemoryStream memoryStream = new MemoryStream();
				byte[] fingerprint = lobSystemDataByLobSystem.Fingerprint;
				if (fingerprint != null)
				{
					memoryStream.Write(new byte[2]
					{
						(byte)(fingerprint.Length % 256),
						(byte)(fingerprint.Length / 256)
					}, 0, 2);
					memoryStream.Write(fingerprint, 0, fingerprint.Length);
				}
				else
				{
					byte[] buffer = new byte[2];
					memoryStream.Write(buffer, 0, 2);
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
			LobSystemInstanceStruct[] array = lobSystemInstancesForLobSystem;
			foreach (LobSystemInstanceStruct metadataObjectStruct2 in array)
			{
				LobSystemInstanceAccessor.Value.WriteXml(metadataObjectStruct2, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		IDictionary<uint, EntityStruct> dictionary = new Dictionary<uint, EntityStruct>();
		if (modelStruct != null)
		{
			EntityStruct[] entitiesReferencedByModelId = EntityAccessor.Value.GetEntitiesReferencedByModelId(modelStruct.Id, EntityConstants.EntitiesInModelQuery.AllEntitiesInModel, activeOnly: false, modelStruct.PartitionId, dbSessionWrapper);
			foreach (EntityStruct entityStruct in entitiesReferencedByModelId)
			{
				dictionary[entityStruct.Id] = entityStruct;
			}
		}
		EntityStruct[] entitiesForSystem = EntityAccessor.Value.GetEntitiesForSystem(metadataObjectStruct.Id, activeOnly: false, metadataObjectStruct.PartitionId, dbSessionWrapper);
		if (entitiesForSystem.Length > 0)
		{
			xmlWriter.WriteStartElement("Entities");
			EntityStruct[] array2 = entitiesForSystem;
			foreach (EntityStruct entityStruct2 in array2)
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

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new LobSystemStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
		if (Enum.IsDefined(typeof(SystemType), Convert.ToInt32(reader["SystemType"], CultureInfo.InvariantCulture)))
		{
			lobSystemStruct.SystemType = (SystemType)(byte)reader["SystemType"];
			return;
		}
		throw new InvalidMetadataObjectException(metadataObjectStruct.Id, metadataObjectStruct.Name, "SystemType", MetadataObjectType);
	}

	private LobSystemStruct CreateLobSystemWrapper(LobSystemStruct rawValues, string displayName, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, ParseContext context)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			LobSystemStruct lobSystemStruct = CreateInternal(rawValues, dbSessionWrapper);
			context.CreatedLobSystems.Add(lobSystemStruct);
			SaveLocalizedNameInternal(lobSystemStruct, 0u, (displayName != null) ? displayName : rawValues.Name, null, dbSessionWrapper);
			return lobSystemStruct;
		}
		catch (DuplicateMetadataObjectException)
		{
			LobSystemStruct lobSystemStruct2 = GetLobSystemsLikeName(rawValues.Name, callerCultureLcid, rawValues.PartitionId, dbSessionWrapper)[0];
			if (rawValues.SystemType == lobSystemStruct2.SystemType)
			{
				return null;
			}
			throw;
		}
	}

	private bool ReadResources(LobSystemStruct lobSystemStruct, Guid partitionId, string lobSystemName, XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, string settingId, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (lobSystemStruct != null)
		{
			ReadXmlLocalizedNames(lobSystemStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
			ReadXmlProperties(lobSystemStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
			ReadXmlSecurity(lobSystemStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper, sliced);
			return true;
		}
		LobSystemStruct metadataObjectStruct = GetLobSystemsLikeName(lobSystemName, callerCultureLcid, partitionId, dbSessionWrapper)[0];
		PropertyStruct[] allProperties = GetAllProperties(metadataObjectStruct, null, merged: false, dbSessionWrapper);
		HybridDictionary hybridDictionary = new HybridDictionary();
		ReadXmlLocalizedNames(metadataObjectStruct, xmlReader, parseContext, PackageContents.None, settingId, dbSessionWrapper, sliced);
		MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, commit: true, hybridDictionary, lobSystemName, typeof(LobSystemStruct));
		bool flag = true;
		int num = 0;
		PropertyStruct[] array = allProperties;
		foreach (PropertyStruct propertyStruct in array)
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
			ReadXmlSecurity(metadataObjectStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper, sliced);
			parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_AlreadyLoaded"), new object[1] { lobSystemName }));
			return false;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_Collision"), new object[1] { lobSystemName }), parseContext);
	}

	protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		return EntityAccessor.Value.GetEntitiesForSystem(metadataObjectStruct.Id, activeOnly: false, metadataObjectStruct.PartitionId, dbSessionWrapper);
	}

	public void CheckSystemType(SystemType type)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		bool flag = SPFarm.Local.ServerDebugFlags.Contains(57007);
		bool flag2 = SPFarm.Local.ServerDebugFlags.Contains(57008);
		if ((int)type == 9 && !flag)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_DotNetAssemblyTypeNotSupported"));
		}
		if ((int)type == 2 && !flag2)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_WebServiceTypeNotSupported"));
		}
	}
}
