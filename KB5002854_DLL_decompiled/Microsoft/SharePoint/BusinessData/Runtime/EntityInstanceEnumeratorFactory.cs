using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal static class EntityInstanceEnumeratorFactory
{
	internal static IEntityInstanceEnumerator CreateEntityInstanceEnumerator(IEntity entity, IMethodInstance methodInstance, IFilterCollection filters, ILobSystemInstance lobSystemInstance, ExecutionCallBack executionCallBack)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected I4, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Invalid comparison between Unknown and I4
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (executionCallBack == null)
		{
			throw new ArgumentNullException("executionCallBack");
		}
		bool? flag = null;
		INamedPropertyDictionary properties = ((IMetadataObject)methodInstance).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("BatchByDefault"))
		{
			bool? flag2 = ((IReadOnlyDictionary<string, object>)(object)properties)["BatchByDefault"] as bool?;
			if (!flag2.HasValue)
			{
				throw new InvalidMetadataPropertyException("BatchByDefault", ((IMetadataStruct)methodInstance).Name, typeof(IMethodInstance), ExceptionHelper.Instance);
			}
			flag = flag2.Value;
		}
		List<IFilter> list = new List<IFilter>();
		List<IFilter> list2 = new List<IFilter>();
		List<IFilter> list3 = new List<IFilter>();
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			FilterType type = item.FilterDescriptor.Type;
			switch (type - 3)
			{
			case 0:
				list.Add(item);
				continue;
			case 2:
				list2.Add(item);
				continue;
			case 1:
				continue;
			}
			if ((int)type == 17)
			{
				list3.Add(item);
			}
		}
		if (list.Count == 1 && list3.Count == 0 && list2.Count == 0)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat("Using LastSeenId based batching for MethodInstance Name = '", ((IMetadataStruct)methodInstance).Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "'"));
			}
			return (IEntityInstanceEnumerator)(object)new LastSeenIdBasedBatchingEntityInstanceEnumerator(entity, methodInstance, filters, lobSystemInstance, executionCallBack, !flag.HasValue || flag.Value);
		}
		if (list.Count == 0 && list3.Count == 0 && list2.Count == 1)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat("Using Page Number based batching for MethodInstance Name = '", ((IMetadataStruct)methodInstance).Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "'"));
			}
			return (IEntityInstanceEnumerator)(object)new PagingEntityInstanceEnumerator(entity, methodInstance, filters, lobSystemInstance, executionCallBack, flag.HasValue && flag.Value);
		}
		if (list.Count == 0 && list3.Count > 0 && list2.Count == 0)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat("Using Custom batching based on Batching Filters for MethodInstance Name = '", ((IMetadataStruct)methodInstance).Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "'"));
			}
			return (IEntityInstanceEnumerator)(object)new CustomBatchedEntityInstanceEnumerator(entity, methodInstance, filters, lobSystemInstance, executionCallBack, !flag.HasValue || flag.Value);
		}
		if (list.Count > 0 || list3.Count > 0 || list2.Count > 0)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat("Resorting to non batched behavior for MethodInstance Name = '", ((IMetadataStruct)methodInstance).Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "' as the batching pattern could not be deciphered from filters"));
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Number of LastIdFilters:" + list.Count);
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Number of PageNumberFilters:" + list2.Count);
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Number of BatchingFilters:" + list3.Count);
			}
		}
		else if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat("Resorting to non batched behavior for MethodInstance Name = '", ((IMetadataStruct)methodInstance).Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "' as no batching pattern could be found"));
		}
		return executionCallBack(entity, methodInstance, filters, lobSystemInstance);
	}
}
