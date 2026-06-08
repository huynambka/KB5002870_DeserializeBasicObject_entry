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

internal class ActionMaterializer : AbstractMaterializer, IActionMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 5000;

	protected override Type InterfaceType => typeof(IAction);

	internal ActionMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public uint[] GetActionIdsForEntity(uint entityId)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		ActionStruct[] actionsForEntity = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetActionsForEntity(entityId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (actionsForEntity.Length > 20)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ActionMaterializer_cs0"), new object[2] { 20, InterfaceType.Name }), InterfaceType, 20, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998841u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Action records for Entity with Id '{1}'", actionsForEntity.Length, entityId);
		uint[] array = new uint[actionsForEntity.Length];
		ProcessRecordSet(array, actionsForEntity);
		ValidateActionsForEntity(array);
		return array;
	}

	public NamedActionDictionary GetNamedActionDictionary(uint[] actionIds)
	{
		NamedActionDictionary namedActionDictionary = new NamedActionDictionary(actionIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in actionIds)
			{
				Action action = (Action)GetByIdInternal(id);
				namedActionDictionary.Set(action.Name, (IAction)(object)action);
			}
			return namedActionDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateActionsForEntity(uint[] actionIds)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(actionIds.Length);
			foreach (uint id in actionIds)
			{
				Action action = (Action)GetByIdInternal(id);
				if (!dictionary.ContainsKey(action.Name))
				{
					dictionary[action.Name] = action.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)action, "Name", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetActionById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
