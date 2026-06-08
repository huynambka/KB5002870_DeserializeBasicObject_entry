using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ServerTypeId = "3D0E27A5-A522-414A-860E-9E07762E976F", ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ListItem), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal class ListItemEntitySet : IEnumerable<ListItem>, IEnumerable
{
	private readonly List m_list;

	public ListItemEntitySet(List list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		m_list = list;
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ListItem Create(IDictionary<string, object> listItem)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.AddListItemMonitoringData.APIName, TaggingUtilities.ReserveTag(20015249u), TaggingUtilities.ReserveTag(20015250u), TaggingUtilities.ReserveTag(20015251u));
		try
		{
			ISPListItemWrapper iSPListItemWrapper = m_list.ListWrapper.AddListItem(Enumerable.Empty<KeyValuePair<string, object>>());
			if (listItem.TryGetValue("contentType", out var value))
			{
				ContentTypeFacet contentTypeFacet = (ContentTypeFacet)value;
				if (contentTypeFacet != null && contentTypeFacet.Id != null)
				{
					iSPListItemWrapper.ContentTypeId = contentTypeFacet.Id;
				}
			}
			if (listItem.TryGetValue("fields", out var value2))
			{
				List<Dictionary<string, IClientValue>> list = (List<Dictionary<string, IClientValue>>)value2;
				FieldValueSet fieldValueSet = new FieldValueSet(iSPListItemWrapper);
				fieldValueSet.Update(new DictionaryAdapter<string, IClientValue, object>(list[0]));
			}
			iSPListItemWrapper.Update();
			ListItem result = new ListItem(m_list, iSPListItemWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.AddListItemMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ListItem GetById(string id)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetListItemByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(19789212u), TaggingUtilities.ReserveTag(19789213u), TaggingUtilities.ReserveTag(19789214u));
		try
		{
			ISPListItemWrapper iSPListItemWrapper = null;
			if (int.TryParse(id, out var result))
			{
				iSPListItemWrapper = m_list.ListWrapper.GetListItem(result);
			}
			else
			{
				if (!Guid.TryParse(id, out var result2))
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.GetListItemByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided list item identifer is not in an allowed format");
				}
				iSPListItemWrapper = m_list.ListWrapper.GetListItem(result2);
			}
			if (iSPListItemWrapper == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetListItemByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified list was not found");
			}
			ListItem result3 = new ListItem(m_list, iSPListItemWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result3;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetListItemByIdMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	public IEnumerator<ListItem> GetEnumerator()
	{
		return Enumerable.Empty<ListItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Enumerable.Empty<ListItem>().GetEnumerator();
	}

	internal RESTfulQueryResult<ListItem> GetRESTfulQueryResult(RESTfulQuery query)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.EnumerateListItemsMonitoringData.APIName, TaggingUtilities.ReserveTag(19789215u), TaggingUtilities.ReserveTag(19789216u), TaggingUtilities.ReserveTag(19789217u));
		try
		{
			PagedResult<ISPListItemWrapper> listItems = m_list.ListWrapper.GetListItems(query);
			RESTfulQueryResult<ListItem> rESTfulQueryResult = new RESTfulQueryResult<ListItem>(listItems.Items.Select((ISPListItemWrapper x) => new ListItem(m_list, x)));
			if (listItems.PagingInfo != null)
			{
				rESTfulQueryResult.NextPageSkipToken = listItems.PagingInfo;
			}
			iSPReliabilityMonitorWrapper.Success();
			return rESTfulQueryResult;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.EnumerateListItemsMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}
}
