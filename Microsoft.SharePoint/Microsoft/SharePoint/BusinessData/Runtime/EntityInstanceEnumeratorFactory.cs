using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036FB RID: 14075
	internal static class EntityInstanceEnumeratorFactory
	{
		// Token: 0x060208A7 RID: 133287 RVA: 0x00B4682C File Offset: 0x00B44A2C
		internal static IEntityInstanceEnumerator CreateEntityInstanceEnumerator(IEntity entity, IMethodInstance methodInstance, IFilterCollection filters, ILobSystemInstance lobSystemInstance, ExecutionCallBack executionCallBack)
		{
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
			INamedPropertyDictionary properties = methodInstance.GetProperties();
			if (properties.ContainsKey("BatchByDefault"))
			{
				bool? flag2 = properties["BatchByDefault"] as bool?;
				if (flag2 == null)
				{
					throw new InvalidMetadataPropertyException("BatchByDefault", methodInstance.Name, typeof(IMethodInstance), ExceptionHelper.Instance);
				}
				flag = new bool?(flag2.Value);
			}
			List<IFilter> list = new List<IFilter>();
			List<IFilter> list2 = new List<IFilter>();
			List<IFilter> list3 = new List<IFilter>();
			foreach (IFilter filter in filters)
			{
				FilterType type = filter.FilterDescriptor.Type;
				switch (type)
				{
				case FilterType.LastId:
					list.Add(filter);
					break;
				case FilterType.Limit:
					break;
				case FilterType.PageNumber:
					list2.Add(filter);
					break;
				default:
					if (type == FilterType.Batching)
					{
						list3.Add(filter);
					}
					break;
				}
			}
			if (list.Count == 1 && list3.Count == 0 && list2.Count == 0)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat(new object[] { "Using LastSeenId based batching for MethodInstance Name = '", methodInstance.Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "'" }), new object[0]);
				}
				return new LastSeenIdBasedBatchingEntityInstanceEnumerator(entity, methodInstance, filters, lobSystemInstance, executionCallBack, flag == null || flag.Value);
			}
			if (list.Count == 0 && list3.Count == 0 && list2.Count == 1)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat(new object[] { "Using Page Number based batching for MethodInstance Name = '", methodInstance.Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "'" }), new object[0]);
				}
				return new PagingEntityInstanceEnumerator(entity, methodInstance, filters, lobSystemInstance, executionCallBack, flag != null && flag.Value);
			}
			if (list.Count == 0 && list3.Count > 0 && list2.Count == 0)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat(new object[] { "Using Custom batching based on Batching Filters for MethodInstance Name = '", methodInstance.Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "'" }), new object[0]);
				}
				return new CustomBatchedEntityInstanceEnumerator(entity, methodInstance, filters, lobSystemInstance, executionCallBack, flag == null || flag.Value);
			}
			if (list.Count > 0 || list3.Count > 0 || list2.Count > 0)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat(new object[] { "Resorting to non batched behavior for MethodInstance Name = '", methodInstance.Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "' as the batching pattern could not be deciphered from filters" }), new object[0]);
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Number of LastIdFilters:" + list.Count, new object[0]);
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Number of PageNumberFilters:" + list2.Count, new object[0]);
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Number of BatchingFilters:" + list3.Count, new object[0]);
				}
			}
			else if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat(new object[] { "Resorting to non batched behavior for MethodInstance Name = '", methodInstance.Name, "' MethodInstanceType ='", methodInstance.MethodInstanceType, "' as no batching pattern could be found" }), new object[0]);
			}
			return executionCallBack(entity, methodInstance, filters, lobSystemInstance);
		}
	}
}
