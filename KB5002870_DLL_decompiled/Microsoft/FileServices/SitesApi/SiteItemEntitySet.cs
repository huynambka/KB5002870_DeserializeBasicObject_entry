using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", CollectionChildItemType = typeof(BaseItem), CollectionIndexerMethodClientName = "GetById", RequiredRight = ResourceRight.None, ServerTypeId = "4744833A-04F2-4E54-B910-2AD024C22532", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SiteItemEntitySet : IEnumerable<BaseItem>, IEnumerable
{
	private readonly Site m_site;

	public SiteItemEntitySet(Site site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_site = site;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public BaseItem GetById(string id)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetSiteItemByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(20015252u), TaggingUtilities.ReserveTag(20015253u), TaggingUtilities.ReserveTag(20015254u));
		try
		{
			BaseItem baseItem = null;
			if (!Guid.TryParse(id, out var result))
			{
				throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided site item id is not valid");
			}
			ISPListItemWrapper listItem = m_site.WebWrapper.GetListItem(result);
			if (listItem != null)
			{
				ISPListWrapper list = listItem.List;
				baseItem = new ListItem(new List(m_site, list), listItem);
			}
			else
			{
				ISPListWrapper list2 = m_site.WebWrapper.GetList(result);
				if (list2 != null)
				{
					baseItem = new List(m_site, list2);
				}
			}
			if (baseItem == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetSiteItemByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Requested site item could not be found");
			}
			iSPReliabilityMonitorWrapper.Success();
			return baseItem;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetSiteItemByIdMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	IEnumerator<BaseItem> IEnumerable<BaseItem>.GetEnumerator()
	{
		throw new InvalidRequestFileServiceException(null);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		throw new InvalidRequestFileServiceException(null);
	}
}
