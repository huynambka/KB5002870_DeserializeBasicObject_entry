using System;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "listItemVersion", RequiredRight = ResourceRight.None, ServerTypeId = "31DEC6EA-5FFF-4AB0-B2D7-2E83589C7210", ClientLibraryTargets = ClientLibraryTargets.RESTful, DeleteMethodClientName = "DeleteVersion", EntityKeyPropertyNames = "Id")]
internal class ListItemVersion : BaseVersion
{
	private ISPListItemVersionWrapper m_spListItemVersionWrapper;

	private FieldValueSet m_cachedFieldValues;

	[ClientCallableProperty(Name = "fields", RequiredRight = ResourceRight.None, SetProperty = false)]
	public FieldValueSet Fields
	{
		get
		{
			if (m_cachedFieldValues == null)
			{
				m_cachedFieldValues = new FieldValueSet(m_spListItemVersionWrapper.ListItem, m_spListItemVersionWrapper);
			}
			return m_cachedFieldValues;
		}
	}

	public ListItemVersion(ISPListItemVersionWrapper spListItemVersionWrapper)
	{
		if (spListItemVersionWrapper == null)
		{
			throw new ArgumentNullException("spListItemVersionWrapper");
		}
		FieldValueSet.SetAutoExpandFields();
		m_spListItemVersionWrapper = spListItemVersionWrapper;
		Id = m_spListItemVersionWrapper.VersionLabel;
		LastModifiedDateTime = m_spListItemVersionWrapper.LastModifiedDateTime;
		if (m_spListItemVersionWrapper.LastModifiedBy != null)
		{
			LastModifiedBy = new IdentitySet(m_spListItemVersionWrapper.LastModifiedBy);
		}
		PublicationFacet = new PublicationFacet(spListItemVersionWrapper);
	}

	public override void DeleteVersion()
	{
		if (m_spListItemVersionWrapper.IsCurrent)
		{
			throw new BadArgumentFileServiceException(MonitoringDataProvider.DeleteListItemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, "You cannot delete the current version.");
		}
		m_spListItemVersionWrapper.Delete();
	}

	public override void RestoreVersion()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (m_spListItemVersionWrapper.IsCurrent)
		{
			throw new BadArgumentFileServiceException(MonitoringDataProvider.RestoreListItemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, "You cannot restore the current version.");
		}
		if ((int)m_spListItemVersionWrapper.Level == 255)
		{
			throw new BadArgumentFileServiceException(MonitoringDataProvider.RestoreListItemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, "You cannot restore a version while the current list item is checked out");
		}
		if (m_spListItemVersionWrapper.VersionId == int.MinValue)
		{
			throw new BadArgumentFileServiceException(MonitoringDataProvider.RestoreListItemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, "This file version could not be restored.");
		}
		m_spListItemVersionWrapper.Restore();
	}
}
