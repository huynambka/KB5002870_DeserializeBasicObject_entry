using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D13 RID: 7443
	[ClientCallableType(ServerTypeId = "{23AD6FB5-1BF9-4D1B-B0D5-28520E9F7D67}", IsBeta = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class MicroServiceManager
	{
		// Token: 0x06012683 RID: 75395 RVA: 0x00710D5D File Offset: 0x0070EF5D
		[ClientCallable]
		public MicroServiceManager()
		{
		}

		// Token: 0x06012684 RID: 75396 RVA: 0x00710D68 File Offset: 0x0070EF68
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
		public List<string> GetServiceUrls(string service)
		{
			List<string> list;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetServiceUrls", TaggingUtilities.ReserveTag(18358415U), TaggingUtilities.ReserveTag(18358416U), TaggingUtilities.ReserveTag(18358417U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ServiceLocationRestCall))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18358418U), "Flight is not turned on.", null);
						throw new SPExperimentalFeatureException();
					}
					List<string> serviceEndpointUrl = MicroServiceUtilities.GetServiceEndpointUrl(service);
					if (serviceEndpointUrl == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18358419U), "Can't retrieve service locations. Locations are null.", null);
						throw new SPException("ServiceLocationNotFound");
					}
					spreliabilityMonitor.Success(null);
					list = serviceEndpointUrl;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
					throw;
				}
			}
			return list;
		}

		// Token: 0x06012685 RID: 75397 RVA: 0x00710E44 File Offset: 0x0070F044
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
		internal List<string> GetServiceInternalUrls(string service)
		{
			List<string> list;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetServiceInternalUrls", TaggingUtilities.ReserveTag(20833116U), TaggingUtilities.ReserveTag(20833117U), TaggingUtilities.ReserveTag(20833118U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ServiceLocationRestCall))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20833119U), "Flight is not turned on.", null);
						throw new SPExperimentalFeatureException();
					}
					List<string> serviceInternalEndpointUrl = MicroServiceUtilities.GetServiceInternalEndpointUrl(service);
					if (serviceInternalEndpointUrl == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20833120U), "Can't retrieve service locations. Locations are null.", null);
						throw new SPException("ServiceLocationNotFound");
					}
					spreliabilityMonitor.Success(null);
					list = serviceInternalEndpointUrl;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
					throw;
				}
			}
			return list;
		}

		// Token: 0x06012686 RID: 75398 RVA: 0x00710F20 File Offset: 0x0070F120
		[ClientCallableMethod(Name = "AddMicroserviceWorkItem", IsBeta = true)]
		internal Guid AddMicroserviceWorkItem(byte[] payLoad, int minutes, MicroServiceWorkItemProperties properties)
		{
			Guid guid2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddMicroserviceWorkItem", TaggingUtilities.ReserveTag(21283533U), TaggingUtilities.ReserveTag(21283534U), TaggingUtilities.ReserveTag(21283535U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MicroserviceWorkItemAPI))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283536U), "Flight is not turned on.", null);
						throw new SPExperimentalFeatureException();
					}
					if (!MicroServiceManager.IsFirstPartyApp())
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283537U), "Request is unauthorized.", null);
						throw new UnauthorizedAccessException();
					}
					if (minutes < 0)
					{
						throw new ArgumentException("minutes");
					}
					SPWeb web = SPContext.Current.Web;
					if (web == null)
					{
						throw new ArgumentNullException("web");
					}
					string text = SPHttpUtility.UrlPathEncode(web.Url, true, true, true);
					properties.HttpHeaders["X-WorkItemQueueUrl"] = text;
					Guid guid = MicroServiceUtilities.addWorkItemToWorkItemQueue(DateTime.UtcNow.AddMinutes((double)minutes), web, payLoad, properties);
					spreliabilityMonitor.Success(null);
					guid2 = guid;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
					throw;
				}
			}
			return guid2;
		}

		// Token: 0x06012687 RID: 75399 RVA: 0x00711058 File Offset: 0x0070F258
		[ClientCallableMethod(Name = "DeleteMicroserviceWorkItem", IsBeta = true)]
		internal bool DeleteMicroserviceWorkItem(Guid workItemId)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DeleteMicroserviceWorkItem", TaggingUtilities.ReserveTag(21283538U), TaggingUtilities.ReserveTag(21283539U), TaggingUtilities.ReserveTag(21283540U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MicroserviceWorkItemAPI))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283541U), "Flight is not turned on.", null);
						throw new SPExperimentalFeatureException();
					}
					if (!MicroServiceManager.IsFirstPartyApp())
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283542U), "Request is unauthorized.", null);
						throw new UnauthorizedAccessException();
					}
					if (workItemId == Guid.Empty)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283543U), "Work item id is missing or empty.", null);
						throw new ArgumentNullException("workItemId");
					}
					SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(SPContext.Current.Site, SPMicroserviceWorkItemJobDefinition.MicroserviceWIType);
					spworkItemCollection.DeleteWorkItemNoCatch(SPContext.Current.Site.ID, workItemId);
					spreliabilityMonitor.Success(null);
					flag = true;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06012688 RID: 75400 RVA: 0x00711184 File Offset: 0x0070F384
		public static bool IsFirstPartyApp()
		{
			if (SPAppRequestContext.Current != null)
			{
				string clientId = SPAppRequestContext.Current.ClientId;
				if (!string.IsNullOrWhiteSpace(clientId) && clientId.Equals("3138fe80-4087-4b04-80a6-8866c738028a", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				ULS.SendTraceTag(21283544U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The app appId={0} is not allowed to call Microservice Manager Internal 1st party app APIs.", new object[] { clientId });
			}
			else
			{
				ULS.SendTraceTag(21283545U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Unexpected, "Not app request is present.");
			}
			return false;
		}
	}
}
