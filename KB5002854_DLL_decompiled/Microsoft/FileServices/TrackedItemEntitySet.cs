using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "18C71885-39FD-4240-94C8-0B5519B7A1C1", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "CreateObject", CollectionChildItemType = typeof(FileSystemItem), Internal = true)]
internal sealed class TrackedItemEntitySet : IEnumerable<FileSystemItem>, IEnumerable
{
	private readonly Drive m_drive;

	private ITrackedItemProvider m_trackedItemProvider;

	internal Guid SiteId { get; private set; }

	internal Guid WebId { get; private set; }

	private ITrackedItemProvider TrackedItemProvider
	{
		get
		{
			if (m_trackedItemProvider == null)
			{
				m_trackedItemProvider = new TrackedItemProvider(m_drive);
			}
			return m_trackedItemProvider;
		}
	}

	internal TrackedItemEntitySet(Drive drive)
	{
		m_drive = drive;
		if (m_drive != null)
		{
			SiteId = m_drive.Site.SiteId;
			WebId = m_drive.Web.ID;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public FileSystemItem CreateObject(FileSystemItemInformation fileSystemItemInformation)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.TrackedItemsCreateObjectMonitoringData.APIName, TaggingUtilities.ReserveTag(20190239u), TaggingUtilities.ReserveTag(20190240u), TaggingUtilities.ReserveTag(20190241u));
		try
		{
			FileSystemItem result = TrackedItemProvider.CreateItem(fileSystemItemInformation);
			if (RESTfulOperationContext.Current != null)
			{
				RESTfulOperationContext.Current.StatusCode = HttpStatusCode.Created;
			}
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.TrackedItemsCreateObjectMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			if (RESTfulOperationContext.Current != null)
			{
				RESTfulOperationContext.Current.StatusCode = HttpStatusCode.InternalServerError;
			}
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public FileSystemItem GetById(string trackedItemId)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.TrackedItemsGetByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(20190242u), TaggingUtilities.ReserveTag(20190243u), TaggingUtilities.ReserveTag(20190272u));
		try
		{
			Guid guid = FileServiceHelper.DecodeId(trackedItemId, SiteId, WebId);
			if (guid == Guid.Empty)
			{
				MonitoringData trackedItemsGetByIdMonitoringData = MonitoringDataProvider.TrackedItemsGetByIdMonitoringData;
				Exception innerException = null;
				string message = "Item with the passed in ID does not exist";
				throw new BadArgumentFileServiceException(trackedItemsGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, innerException, message);
			}
			FileSystemItem trackedItem = TrackedItemProvider.GetTrackedItem(guid.ToString());
			iSPReliabilityMonitorWrapper.Success();
			return trackedItem;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.TrackedItemsGetByIdMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	public IEnumerator<FileSystemItem> GetEnumerator()
	{
		throw new NotSupportedFileServiceException(null, exposeMessageToClient: false, isExpected: true, null, "Enumeration of TrackedItemEntitySet is not supported");
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
