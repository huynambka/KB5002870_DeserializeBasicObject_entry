using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ServerTypeId = "a7f7f1b2-eafd-4c33-9c59-75de568c0695", ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ContentType), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal class SiteContentTypeEntitySet : IEnumerable<ContentType>, IEnumerable
{
	private readonly Site m_site;

	public SiteContentTypeEntitySet(Site site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_site = site;
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ContentType Create(IDictionary<string, object> contentType)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.AddContentTypeMonitoringData.APIName, TaggingUtilities.ReserveTag(24000582u), TaggingUtilities.ReserveTag(24000583u), TaggingUtilities.ReserveTag(24000584u));
		try
		{
			ContentType contentType2 = new ContentType(contentType);
			ISPContentTypeWrapper iSPContentTypeWrapper = null;
			if (!string.IsNullOrEmpty(contentType2.ParentId))
			{
				iSPContentTypeWrapper = m_site.WebWrapper.GetContentType(contentType2.ParentId);
				if (iSPContentTypeWrapper == null)
				{
					throw new ItemNotFoundFileServiceException(MonitoringDataProvider.AddContentTypeMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Specified parent content type does not exist");
				}
			}
			ISPContentTypeWrapper iSPContentTypeWrapper2 = m_site.WebWrapper.AddContentType(iSPContentTypeWrapper, contentType2.Name);
			ContentType.ApplyUpdates(contentType2, iSPContentTypeWrapper2);
			if (contentType.TryGetValue("columnLinks", out var value))
			{
				List<Dictionary<string, IClientValue>> source = (List<Dictionary<string, IClientValue>>)value;
				foreach (ColumnLink item in source.Select((Dictionary<string, IClientValue> x) => new ColumnLink(x)))
				{
					ISPFieldWrapper iSPFieldWrapper = null;
					if (item.Id != null)
					{
						Guid result = Guid.Empty;
						if (!Guid.TryParse(item.Id, out result))
						{
							throw new BadArgumentFileServiceException(MonitoringDataProvider.AddColumnLinkMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided column id is not valid");
						}
						iSPFieldWrapper = m_site.WebWrapper.GetField(result);
					}
					else if (item.Name != null)
					{
						iSPFieldWrapper = m_site.WebWrapper.GetField(item.Name);
					}
					if (iSPFieldWrapper == null)
					{
						throw new ItemNotFoundFileServiceException(MonitoringDataProvider.AddColumnLinkMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The referenced column does not exist");
					}
					iSPContentTypeWrapper2.AddFieldLink(iSPFieldWrapper);
				}
			}
			iSPContentTypeWrapper2.Update();
			m_site.WebWrapper.Update();
			ContentType result2 = new ContentType(m_site.UrlPath, iSPContentTypeWrapper2, m_site.WebWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result2;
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
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetContentTypeByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(24000585u), TaggingUtilities.ReserveTag(24000586u), TaggingUtilities.ReserveTag(24000587u));
		try
		{
			ISPContentTypeWrapper contentType = m_site.WebWrapper.GetContentType(id);
			if (contentType == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetListItemByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified content type was not found");
			}
			ContentType result = new ContentType(m_site.UrlPath, contentType, m_site.WebWrapper);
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
		return new RESTfulQueryResult<ContentType>(m_site.WebWrapper.AvailableContentTypes.Select((ISPContentTypeWrapper x) => new ContentType(m_site.UrlPath, x, m_site.WebWrapper)));
	}
}
