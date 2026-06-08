using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ServerTypeId = "1b87335f-2ae9-432b-896a-c50e8e458db3", ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ColumnLink), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal class ColumnLinkEntitySet : IEnumerable<ColumnLink>, IEnumerable
{
	private readonly ContentType m_contentType;

	public ColumnLinkEntitySet(ContentType contentType)
	{
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		m_contentType = contentType;
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ColumnLink Create(ColumnLink columnLink)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.AddColumnLinkMonitoringData.APIName, TaggingUtilities.ReserveTag(22636439u), TaggingUtilities.ReserveTag(22636440u), TaggingUtilities.ReserveTag(22636441u));
		try
		{
			ISPFieldWrapper iSPFieldWrapper = null;
			if (columnLink.Id != null)
			{
				Guid result = Guid.Empty;
				if (!Guid.TryParse(columnLink.Id, out result))
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.AddColumnLinkMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided column id is not valid");
				}
				iSPFieldWrapper = m_contentType.FieldWrapperSource.GetField(result);
			}
			else if (columnLink.Name != null)
			{
				iSPFieldWrapper = m_contentType.FieldWrapperSource.GetField(columnLink.Name);
			}
			if (iSPFieldWrapper == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.AddColumnLinkMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The referenced column does not exist");
			}
			ISPFieldLinkWrapper fieldLinkWrapper = m_contentType.ContentTypeWrapper.AddFieldLink(iSPFieldWrapper);
			m_contentType.ContentTypeWrapper.Update();
			ColumnLink result2 = new ColumnLink(m_contentType, fieldLinkWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result2;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.AddColumnLinkMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ColumnLink GetById(Guid id)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetColumnLinkByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(22636442u), TaggingUtilities.ReserveTag(22636443u), TaggingUtilities.ReserveTag(22636444u));
		try
		{
			ISPFieldLinkWrapper fieldLink = m_contentType.ContentTypeWrapper.GetFieldLink(id);
			if (fieldLink == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetListItemByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified column link was not found");
			}
			ColumnLink result = new ColumnLink(m_contentType, fieldLink);
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetColumnLinkByIdMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	IEnumerator<ColumnLink> IEnumerable<ColumnLink>.GetEnumerator()
	{
		return Enumerable.Empty<ColumnLink>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Enumerable.Empty<ColumnLink>().GetEnumerator();
	}

	internal RESTfulQueryResult<ColumnLink> GetRESTfulQueryResult(RESTfulQuery query)
	{
		return new RESTfulQueryResult<ColumnLink>(m_contentType.ContentTypeWrapper.FieldLinks.Select((ISPFieldLinkWrapper x) => new ColumnLink(m_contentType, x)));
	}
}
