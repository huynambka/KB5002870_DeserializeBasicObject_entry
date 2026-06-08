using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class LobSystemMaterializer : AbstractMaterializer, ILobSystemMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 1000;

	protected override Type InterfaceType => typeof(ILobSystem);

	internal LobSystemMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public NamedLobSystemDictionary GetNamedLobSystemDictionary(string wildcardedLobSystemName)
	{
		LobSystemStruct[] lobSystemsLikeName = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetLobSystemsLikeName(wildcardedLobSystemName, CultureInfo.CurrentUICulture.LCID, base.MaterializerFactory.MetadataCatalog.PartitionId);
		ULS.SendTraceTag(962998899u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} LobSystem records", lobSystemsLikeName.Length);
		uint[] array = new uint[lobSystemsLikeName.Length];
		ProcessRecordSet(array, lobSystemsLikeName);
		return GetNamedLobSystemDictionary(array);
	}

	public NamedLobSystemDictionary GetNamedLobSystemDictionary(uint[] lobSystemIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		NamedLobSystemDictionary namedLobSystemDictionary = new NamedLobSystemDictionary(lobSystemIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in lobSystemIds)
			{
				ILobSystem val = (ILobSystem)GetByIdInternal(id);
				namedLobSystemDictionary.Set(((IMetadataStruct)val).Name, val);
			}
			return namedLobSystemDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateLobSystems(uint[] lobSystemIds)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(lobSystemIds.Length);
			foreach (uint id in lobSystemIds)
			{
				LobSystem lobSystem = (LobSystem)GetByIdInternal(id);
				if (!dictionary.ContainsKey(lobSystem.Name))
				{
					dictionary[lobSystem.Name] = lobSystem.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)lobSystem, "Name", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetLobSystemById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
