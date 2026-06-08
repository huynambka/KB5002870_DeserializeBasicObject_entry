using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B2D RID: 2861
	[Guid("FE65EF27-73F5-47C3-B23E-3D4FE5E10079")]
	internal class SPConnectedServiceApplication : SPPersistedObject
	{
		// Token: 0x170023A2 RID: 9122
		// (get) Token: 0x06007A75 RID: 31349 RVA: 0x00386D68 File Offset: 0x00384F68
		internal Guid ApplicationId
		{
			get
			{
				return this.m_ApplicationId;
			}
		}

		// Token: 0x170023A3 RID: 9123
		// (get) Token: 0x06007A76 RID: 31350 RVA: 0x00386D70 File Offset: 0x00384F70
		// (set) Token: 0x06007A77 RID: 31351 RVA: 0x00386F01 File Offset: 0x00385101
		internal List<Uri> ApplicationAddresses
		{
			get
			{
				SPFarm farm = base.Farm;
				if (null == farm)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				SPTopologyWebServiceApplicationProxy sptopologyWebServiceApplicationProxy = base.Parent as SPTopologyWebServiceApplicationProxy;
				if (null == sptopologyWebServiceApplicationProxy)
				{
					throw new InvalidOperationException();
				}
				Guid applicationId = sptopologyWebServiceApplicationProxy.ApplicationId;
				Guid applicationId2 = this.ApplicationId;
				SPTopologyWebServiceApplication sptopologyWebServiceApplication = farm.GetObject(applicationId) as SPTopologyWebServiceApplication;
				ISharedServiceApplication sharedServiceApplication = farm.GetObject(applicationId2) as ISharedServiceApplication;
				List<Uri> list;
				if (null != sptopologyWebServiceApplication && sharedServiceApplication != null)
				{
					IServiceEndpoint defaultEndpoint = sharedServiceApplication.DefaultEndpoint;
					if (defaultEndpoint == null)
					{
						ULSEvent.eventSharedServices_NoDefaultServiceEndpoint.Send(sharedServiceApplication.DisplayName, applicationId2.ToString());
						throw new SPException(SPResource.GetString("NoDefaultServiceEndpoint", new object[0]));
					}
					list = new List<Uri>(defaultEndpoint.ListenUris);
					if (list.Count == 0)
					{
						string text = sharedServiceApplication.DisplayName;
						SPServiceApplication spserviceApplication = sharedServiceApplication as SPServiceApplication;
						if (null != spserviceApplication && null != spserviceApplication.Service)
						{
							text = spserviceApplication.Service.TypeName;
						}
						ULSEvent.eventSharedServices_NoOnlineServiceInstancesInLocalFarm.Send(text);
						list = new List<Uri>();
					}
				}
				else
				{
					if (this.m_ApplicationAddresses == null)
					{
						throw new SPException(SPResource.GetString("RemoteApplicationAddressesNotFetched", new object[0]));
					}
					if (this.m_ApplicationAddresses.Count == 0)
					{
						ULSEvent.eventSharedServices_NoOnlineServiceInstancesInRemoteFarm.Send(applicationId2.ToString(), sptopologyWebServiceApplicationProxy.ServiceEndpointUri.ToString());
						list = new List<Uri>();
					}
					list = this.m_ApplicationAddresses;
				}
				return list;
			}
			set
			{
				this.m_ApplicationAddresses = value;
				this.m_ApplicationAddressesState = SPConnectedServiceApplicationAddressesState.UpToDate;
			}
		}

		// Token: 0x170023A4 RID: 9124
		// (get) Token: 0x06007A78 RID: 31352 RVA: 0x00386F11 File Offset: 0x00385111
		internal SPConnectedServiceApplicationAddressesState ApplicationAddressesState
		{
			get
			{
				return this.m_ApplicationAddressesState;
			}
		}

		// Token: 0x06007A79 RID: 31353 RVA: 0x00386F19 File Offset: 0x00385119
		public SPConnectedServiceApplication()
		{
		}

		// Token: 0x06007A7A RID: 31354 RVA: 0x00386F21 File Offset: 0x00385121
		internal SPConnectedServiceApplication(string name, Guid applicationId, SPTopologyWebServiceApplicationProxy appProxy)
			: base(name, appProxy)
		{
			if (Guid.Empty == applicationId)
			{
				throw new ArgumentOutOfRangeException("applicationId");
			}
			this.m_ApplicationId = applicationId;
		}

		// Token: 0x06007A7B RID: 31355 RVA: 0x00386F4C File Offset: 0x0038514C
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
			this.m_ApplicationId = applicationId;
			this.m_ApplicationAddresses = new List<Uri>();
			this.m_ApplicationAddresses.Add(initialUri);
		}

		// Token: 0x06007A7C RID: 31356 RVA: 0x00386FAC File Offset: 0x003851AC
		internal void UpdateAddresses(ReadOnlyCollection<Uri> endPoints)
		{
			if (this.m_ApplicationAddresses != null && endPoints != null && this.m_ApplicationAddresses.Count == endPoints.Count)
			{
				bool flag = false;
				foreach (Uri uri in endPoints)
				{
					if (!this.m_ApplicationAddresses.Contains(uri))
					{
						flag = true;
						break;
					}
				}
				if (!flag && this.m_ApplicationAddresses.Count == endPoints.Count)
				{
					ULS.SendTraceTag(862745396U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Application addresses for connected application: {0} are up-to-date", new object[] { this.Name });
					this.UpdateAddressesState(SPConnectedServiceApplicationAddressesState.UpToDate);
					return;
				}
			}
			ULS.SendTraceTag(862745457U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating application addresses for connected application: {0}", new object[] { this.Name });
			this.m_ApplicationAddresses = new List<Uri>(endPoints);
			this.m_ApplicationAddressesState = SPConnectedServiceApplicationAddressesState.UpToDate;
			this.Update();
			ULS.SendTraceTag(862745458U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully updated application addresses for connected application: {0}", new object[] { this.Name });
		}

		// Token: 0x06007A7D RID: 31357 RVA: 0x003870D8 File Offset: 0x003852D8
		internal void UpdateAddressesState(SPConnectedServiceApplicationAddressesState state)
		{
			if (this.m_ApplicationAddressesState != state)
			{
				try
				{
					this.m_ApplicationAddressesState = state;
					this.Update();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6141954U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to update application addresses state. Error: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x0400455F RID: 17759
		[Persisted]
		private Guid m_ApplicationId;

		// Token: 0x04004560 RID: 17760
		[Persisted]
		private List<Uri> m_ApplicationAddresses;

		// Token: 0x04004561 RID: 17761
		[Persisted]
		private SPConnectedServiceApplicationAddressesState m_ApplicationAddressesState;
	}
}
