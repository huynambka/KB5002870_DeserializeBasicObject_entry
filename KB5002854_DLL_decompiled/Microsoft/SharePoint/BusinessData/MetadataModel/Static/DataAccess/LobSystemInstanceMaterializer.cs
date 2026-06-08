using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class LobSystemInstanceMaterializer : AbstractMaterializer, ILobSystemInstanceMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 1000;

	protected override Type InterfaceType => typeof(ILobSystemInstance);

	internal LobSystemInstanceMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public uint[] GetLobSystemInstanceIdsForSystem(uint lobSystemId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		LobSystemInstanceStruct[] lobSystemInstancesForLobSystem = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetLobSystemInstancesForLobSystem(lobSystemId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (lobSystemInstancesForLobSystem.Length > 300)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstanceMaterializer_cs0"), new object[2] { 300, InterfaceType.Name }), InterfaceType, 300, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998898u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} SystemInstance records for LobSystem with Id '{1}'", lobSystemInstancesForLobSystem.Length, lobSystemId);
		uint[] array = new uint[lobSystemInstancesForLobSystem.Length];
		ProcessRecordSet(array, lobSystemInstancesForLobSystem);
		ValidateLobSystemInstances(array);
		return array;
	}

	public NamedLobSystemInstanceDictionary GetNamedLobSystemInstanceDictionary(uint[] lobSystemInstanceIds)
	{
		NamedLobSystemInstanceDictionary namedLobSystemInstanceDictionary = new NamedLobSystemInstanceDictionary(lobSystemInstanceIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in lobSystemInstanceIds)
			{
				LobSystemInstance lobSystemInstance = (LobSystemInstance)GetByIdInternal(id);
				namedLobSystemInstanceDictionary.Set(lobSystemInstance.Name, (ILobSystemInstance)(object)lobSystemInstance);
			}
			return namedLobSystemInstanceDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public LobSystemInstance GetLobSystemInstanceByName(string name, uint[] lobSystemInstanceIds)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in lobSystemInstanceIds)
			{
				LobSystemInstance lobSystemInstance = (LobSystemInstance)GetByIdInternal(id);
				if (lobSystemInstance.Name.Equals(name))
				{
					return lobSystemInstance;
				}
			}
			throw new MetadataObjectNotFoundException(InterfaceType, "Name=" + name, ExceptionHelper.Instance);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateLobSystemInstances(uint[] lobSystemInstanceIds)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(lobSystemInstanceIds.Length);
			foreach (uint id in lobSystemInstanceIds)
			{
				LobSystemInstance lobSystemInstance = (LobSystemInstance)GetByIdInternal(id);
				if (!dictionary.ContainsKey(lobSystemInstance.Name))
				{
					dictionary[lobSystemInstance.Name] = lobSystemInstance.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)lobSystemInstance, "Name", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetLobSystemInstanceById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
