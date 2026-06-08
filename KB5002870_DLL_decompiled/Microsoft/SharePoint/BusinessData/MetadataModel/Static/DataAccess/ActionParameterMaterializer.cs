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

internal class ActionParameterMaterializer : AbstractMaterializer, IActionParameterMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 20000;

	protected override Type InterfaceType => typeof(IActionParameter);

	internal ActionParameterMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public uint[] GetActionParameterIdsForAction(uint actionId)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		ActionParameterStruct[] actionParametersForAction = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetActionParametersForAction(actionId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (actionParametersForAction.Length > 20)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ActionParameterMaterializer_cs0"), new object[2] { 20, InterfaceType.Name }), InterfaceType, 20, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998882u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} ActionParameters records for Action with Id '{1}'", actionParametersForAction.Length, actionId);
		uint[] array = new uint[actionParametersForAction.Length];
		ProcessRecordSet(array, actionParametersForAction);
		ValidateActionParametersForAction(array);
		return array;
	}

	public NamedActionParameterDictionary GetNamedActionParameterDictionary(uint[] actionParameterIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		NamedActionParameterDictionary namedActionParameterDictionary = new NamedActionParameterDictionary(actionParameterIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in actionParameterIds)
			{
				IActionParameter val = (IActionParameter)GetByIdInternal(id);
				namedActionParameterDictionary.Set(((IMetadataStruct)val).Name, val);
			}
			return namedActionParameterDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateActionParametersForAction(uint[] actionParameterIds)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(actionParameterIds.Length);
			foreach (uint id in actionParameterIds)
			{
				ActionParameter actionParameter = (ActionParameter)GetByIdInternal(id);
				if (!dictionary.ContainsKey(actionParameter.Name))
				{
					dictionary[actionParameter.Name] = actionParameter.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)actionParameter, "Name", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetActionParameterById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
