using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ServerTypeId = "67dd5efd-3267-4237-a7d7-ab21f7f0b0f5", ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ContentType), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal class ListContentTypeEntitySet : IEnumerable<ContentType>, IEnumerable
{
	private readonly List m_list;

	public ListContentTypeEntitySet(List list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		m_list = list;
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ContentType Create(IDictionary<string, object> contentType)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.AddContentTypeMonitoringData.APIName, TaggingUtilities.ReserveTag(24150176u), TaggingUtilities.ReserveTag(24150177u), TaggingUtilities.ReserveTag(24150178u));
		try
		{
			ContentType contentType2 = new ContentType(contentType);
			if (contentType2.Id == null)
			{
				throw new BadArgumentFileServiceException(MonitoringDataProvider.AddContentTypeMonitoringData, exposeMessageToClient: true, isExpected: true, null, "'id' of site content type must be provided");
			}
			ISPContentTypeWrapper contentType3 = m_list.Site.WebWrapper.GetContentType(contentType2.Id);
			if (contentType3 == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.AddContentTypeMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified site content type was not found");
			}
			ISPContentTypeWrapper contentTypeWrapper = m_list.ListWrapper.AddContentType(contentType3);
			m_list.ListWrapper.Update();
			ContentType result = new ContentType(m_list.UrlPath, contentTypeWrapper, m_list.ListWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.AddContentTypeMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ContentType GetById(string id)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetContentTypeByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(24150179u), TaggingUtilities.ReserveTag(24150208u), TaggingUtilities.ReserveTag(24150209u));
		try
		{
			ISPContentTypeWrapper contentType = m_list.ListWrapper.GetContentType(id);
			if (contentType == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetListItemByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified content type was not found");
			}
			ContentType result = new ContentType(m_list.UrlPath, contentType, m_list.ListWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetContentTypeByIdMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	IEnumerator<ContentType> IEnumerable<ContentType>.GetEnumerator()
	{
		return Enumerable.Empty<ContentType>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Enumerable.Empty<ContentType>().GetEnumerator();
	}

	internal RESTfulQueryResult<ContentType> GetRESTfulQueryResult(RESTfulQuery query)
	{
		return new RESTfulQueryResult<ContentType>(from x in m_list.ListWrapper.ContentTypes
			select new ContentType(m_list.UrlPath, x, m_list.ListWrapper) into x
			orderby (x.Order == null) ? int.MaxValue : x.Order.Position, x.Name
			select x);
	}
}
