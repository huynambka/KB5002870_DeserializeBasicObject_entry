using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[Guid("FE65EF27-73F5-47C3-B23E-3D4FE5E10079")]
internal class SPConnectedServiceApplication : SPPersistedObject
{
	[Persisted]
	private Guid m_ApplicationId;

	[Persisted]
	private List<Uri> m_ApplicationAddresses;

	[Persisted]
	private SPConnectedServiceApplicationAddressesState m_ApplicationAddressesState;

	internal Guid ApplicationId => m_ApplicationId;

	internal List<Uri> ApplicationAddresses
	{
		get
		{
			List<Uri> list = null;
			SPFarm farm = base.Farm;
			if (null == farm)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
			}
			SPTopologyWebServiceApplicationProxy sPTopologyWebServiceApplicationProxy = base.Parent as SPTopologyWebServiceApplicationProxy;
			if (null == sPTopologyWebServiceApplicationProxy)
			{
				throw new InvalidOperationException();
			}
			Guid applicationId = sPTopologyWebServiceApplicationProxy.ApplicationId;
			Guid applicationId2 = ApplicationId;
			SPTopologyWebServiceApplication sPTopologyWebServiceApplication = farm.GetObject(applicationId) as SPTopologyWebServiceApplication;
			ISharedServiceApplication sharedServiceApplication = farm.GetObject(applicationId2) as ISharedServiceApplication;
			if (null != sPTopologyWebServiceApplication && sharedServiceApplication != null)
			{
				IServiceEndpoint defaultEndpoint = sharedServiceApplication.DefaultEndpoint;
				if (defaultEndpoint == null)
				{
					ULSEvent.eventSharedServices_NoDefaultServiceEndpoint.Send(sharedServiceApplication.DisplayName, applicationId2.ToString());
					throw new SPException(SPResource.GetString("NoDefaultServiceEndpoint"));
				}
				list = new List<Uri>(defaultEndpoint.ListenUris);
				if (list.Count == 0)
				{
					string @string = sharedServiceApplication.DisplayName;
					SPServiceApplication sPServiceApplication = sharedServiceApplication as SPServiceApplication;
					if (null != sPServiceApplication && null != sPServiceApplication.Service)
					{
						@string = sPServiceApplication.Service.TypeName;
					}
					ULSEvent.eventSharedServices_NoOnlineServiceInstancesInLocalFarm.Send(@string);
					list = new List<Uri>();
				}
			}
			else
			{
				if (m_ApplicationAddresses == null)
				{
					throw new SPException(SPResource.GetString("RemoteApplicationAddressesNotFetched"));
				}
				if (m_ApplicationAddresses.Count == 0)
				{
					ULSEvent.eventSharedServices_NoOnlineServiceInstancesInRemoteFarm.Send(applicationId2.ToString(), sPTopologyWebServiceApplicationProxy.ServiceEndpointUri.ToString());
					list = new List<Uri>();
				}
				list = m_ApplicationAddresses;
			}
			return list;
		}
		set
		{
			m_ApplicationAddresses = value;
			m_ApplicationAddressesState = SPConnectedServiceApplicationAddressesState.UpToDate;
		}
	}

	internal SPConnectedServiceApplicationAddressesState ApplicationAddressesState => m_ApplicationAddressesState;

	public SPConnectedServiceApplication()
	{
	}

	internal SPConnectedServiceApplication(string name, Guid applicationId, SPTopologyWebServiceApplicationProxy appProxy)
		: base(name, appProxy)
	{
		if (Guid.Empty == applicationId)
		{
			throw new ArgumentOutOfRangeException("applicationId");
		}
		m_ApplicationId = applicationId;
	}

	internal SPConnectedServiceApplication(string name, Guid applicationId, Uri initialUri, SPTopologyWebServiceApplicationProxy appProxy)
		: base(name, appProxy)
	{
		if (null == initialUri)
		{
			throw new ArgumentNullException("initialUri");
		}
		if (Guid.Empty == applicationId)
		{
			throw new ArgumentOutOfRangeException("applicationId");
		}
		m_ApplicationId = applicationId;
		m_ApplicationAddresses = new List<Uri>();
		m_ApplicationAddresses.Add(initialUri);
	}

	internal void UpdateAddresses(ReadOnlyCollection<Uri> endPoints)
	{
		if (m_ApplicationAddresses != null && endPoints != null && m_ApplicationAddresses.Count == endPoints.Count)
		{
			bool flag = false;
			foreach (Uri endPoint in endPoints)
			{
				if (!m_ApplicationAddresses.Contains(endPoint))
				{
					flag = true;
					break;
				}
			}
			if (!flag && m_ApplicationAddresses.Count == endPoints.Count)
			{
				ULS.SendTraceTag(862745396u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Application addresses for connected application: {0} are up-to-date", Name);
				UpdateAddressesState(SPConnectedServiceApplicationAddressesState.UpToDate);
				return;
			}
		}
		ULS.SendTraceTag(862745457u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating application addresses for connected application: {0}", Name);
		m_ApplicationAddresses = new List<Uri>(endPoints);
		m_ApplicationAddressesState = SPConnectedServiceApplicationAddressesState.UpToDate;
		Update();
		ULS.SendTraceTag(862745458u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully updated application addresses for connected application: {0}", Name);
	}

	internal void UpdateAddressesState(SPConnectedServiceApplicationAddressesState state)
	{
		if (m_ApplicationAddressesState != state)
		{
			try
			{
				m_ApplicationAddressesState = state;
				Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6141954u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to update application addresses state. Error: {0}", ex.ToString());
			}
		}
	}
}
