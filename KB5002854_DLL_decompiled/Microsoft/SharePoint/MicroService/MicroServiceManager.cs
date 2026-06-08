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

namespace Microsoft.SharePoint.MicroService;

[ClientCallableType(ServerTypeId = "{23AD6FB5-1BF9-4D1B-B0D5-28520E9F7D67}", IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class MicroServiceManager
{
	[ClientCallable]
	public MicroServiceManager()
	{
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
	public List<string> GetServiceUrls(string service)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetServiceUrls", TaggingUtilities.ReserveTag(18358415u), TaggingUtilities.ReserveTag(18358416u), TaggingUtilities.ReserveTag(18358417u));
		try
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ServiceLocationRestCall))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18358418u), "Flight is not turned on.");
				throw new SPExperimentalFeatureException();
			}
			List<string> serviceEndpointUrl = MicroServiceUtilities.GetServiceEndpointUrl(service);
			if (serviceEndpointUrl == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18358419u), "Can't retrieve service locations. Locations are null.");
				throw new SPException("ServiceLocationNotFound");
			}
			sPReliabilityMonitor.Success();
			return serviceEndpointUrl;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
	internal List<string> GetServiceInternalUrls(string service)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetServiceInternalUrls", TaggingUtilities.ReserveTag(20833116u), TaggingUtilities.ReserveTag(20833117u), TaggingUtilities.ReserveTag(20833118u));
		try
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ServiceLocationRestCall))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20833119u), "Flight is not turned on.");
				throw new SPExperimentalFeatureException();
			}
			List<string> serviceInternalEndpointUrl = MicroServiceUtilities.GetServiceInternalEndpointUrl(service);
			if (serviceInternalEndpointUrl == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20833120u), "Can't retrieve service locations. Locations are null.");
				throw new SPException("ServiceLocationNotFound");
			}
			sPReliabilityMonitor.Success();
			return serviceInternalEndpointUrl;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
			throw;
		}
	}

	[ClientCallableMethod(Name = "AddMicroserviceWorkItem", IsBeta = true)]
	internal Guid AddMicroserviceWorkItem(byte[] payLoad, int minutes, MicroServiceWorkItemProperties properties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddMicroserviceWorkItem", TaggingUtilities.ReserveTag(21283533u), TaggingUtilities.ReserveTag(21283534u), TaggingUtilities.ReserveTag(21283535u));
		try
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MicroserviceWorkItemAPI))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283536u), "Flight is not turned on.");
				throw new SPExperimentalFeatureException();
			}
			if (!IsFirstPartyApp())
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283537u), "Request is unauthorized.");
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
			string value = SPHttpUtility.UrlPathEncode(web.Url, allowHashParameter: true, encodeUnicodeCharacters: true, rfcCompliant: true);
			properties.HttpHeaders["X-WorkItemQueueUrl"] = value;
			Guid result = MicroServiceUtilities.addWorkItemToWorkItemQueue(DateTime.UtcNow.AddMinutes(minutes), web, payLoad, properties);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
			throw;
		}
	}

	[ClientCallableMethod(Name = "DeleteMicroserviceWorkItem", IsBeta = true)]
	internal bool DeleteMicroserviceWorkItem(Guid workItemId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeleteMicroserviceWorkItem", TaggingUtilities.ReserveTag(21283538u), TaggingUtilities.ReserveTag(21283539u), TaggingUtilities.ReserveTag(21283540u));
		try
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MicroserviceWorkItemAPI))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283541u), "Flight is not turned on.");
				throw new SPExperimentalFeatureException();
			}
			if (!IsFirstPartyApp())
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283542u), "Request is unauthorized.");
				throw new UnauthorizedAccessException();
			}
			if (workItemId == Guid.Empty)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21283543u), "Work item id is missing or empty.");
				throw new ArgumentNullException("workItemId");
			}
			SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(SPContext.Current.Site, SPMicroserviceWorkItemJobDefinition.MicroserviceWIType);
			sPWorkItemCollection.DeleteWorkItemNoCatch(SPContext.Current.Site.ID, workItemId);
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
			throw;
		}
	}

	public static bool IsFirstPartyApp()
	{
		if (SPAppRequestContext.Current != null)
		{
			string clientId = SPAppRequestContext.Current.ClientId;
			if (!string.IsNullOrWhiteSpace(clientId) && clientId.Equals("3138fe80-4087-4b04-80a6-8866c738028a", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			ULS.SendTraceTag(21283544u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The app appId={0} is not allowed to call Microservice Manager Internal 1st party app APIs.", clientId);
		}
		else
		{
			ULS.SendTraceTag(21283545u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Unexpected, "Not app request is present.");
		}
		return false;
	}
}
