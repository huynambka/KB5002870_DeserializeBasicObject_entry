using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", RequiredRight = ResourceRight.None, ServerTypeId = "1059FC51-C8D1-4E7D-B1BF-B6FBCB95F817", ClientLibraryTargets = ClientLibraryTargets.RESTful, OnRESTfulQueryingMethodName = "GetResult", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(Permission))]
internal sealed class PermissionEntitySet : IEnumerable<Permission>, IEnumerable
{
	private List<Permission> m_permissions;

	private string m_itemETag;

	private Drive m_drive;

	internal PermissionEntitySet()
	{
	}

	internal PermissionEntitySet(List<Permission> permissions, string itemETag, Drive drive)
	{
		m_permissions = permissions;
		m_itemETag = itemETag;
		m_drive = drive;
	}

	public IEnumerator<Permission> GetEnumerator()
	{
		if (m_permissions != null)
		{
			return m_permissions.GetEnumerator();
		}
		return Enumerable.Empty<Permission>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Permission GetById(string id)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.PermissionsGetMonitoringData.APIName, TaggingUtilities.ReserveTag(18374730u), TaggingUtilities.ReserveTag(18374731u), TaggingUtilities.ReserveTag(18374732u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			Permission permission = m_permissions.FirstOrDefault((Permission x) => x.Id == id);
			if (permission == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.PermissionsGetMonitoringData);
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return permission;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.PermissionsGetMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void GetResult(RESTfulQuery query)
	{
	}
}
