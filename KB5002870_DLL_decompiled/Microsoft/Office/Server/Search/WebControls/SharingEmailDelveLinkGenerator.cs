using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Delve;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SharingEmailDelveLinkGenerator : Control, IFormDelegateControlSource
{
	private const string ResultUrl = "ResultUrl";

	private const string TrackingGuid = "TrackingGuid";

	private const string DelvePageUrl = "DelvePageUrl";

	private const string MainThreadCall = "MainThreadCall";

	private const string FlightAndTenantCheckOn = "FlightAndTenantCheckOn";

	private const string AadHttpWebRequest = "AadHttpWebRequest";

	private const string AvailabilityCheckOff = "AvailabilityCheckOff";

	private const string OfficeGraphFlightAndTenantStatus = "OfficeGraphFlightAndTenantStatus";

	private const string UserName = "UserName";

	private const string CurrentTenantId = "CurrentTenantId";

	internal bool ValidateAndInitializeParameters(object objOfInterest, out Dictionary<string, object> controlArgs, out bool mainThreadCall)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharingEmailDelveLinkGenerator-ValidateAndInitializeParameters", TaggingUtilities.ReserveTag(8261779u), TaggingUtilities.ReserveTag(8261780u), TaggingUtilities.ReserveTag(8261781u), (SPLogType)0);
		mainThreadCall = false;
		controlArgs = objOfInterest as Dictionary<string, object>;
		if (controlArgs == null)
		{
			string message = $"Invalid arguments passed to SharingEmailDelveLinkGenerator: {objOfInterest}";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261782u), message);
			return false;
		}
		if (controlArgs.ContainsKey("MainThreadCall") && (bool)controlArgs["MainThreadCall"])
		{
			controlArgs.Add("FlightAndTenantCheckOn", null);
			controlArgs.Add("AadHttpWebRequest", null);
			controlArgs.Add("AvailabilityCheckOff", null);
			controlArgs.Add("UserName", null);
			mainThreadCall = true;
			sPReliabilityMonitor.Success();
			return true;
		}
		if (!controlArgs.ContainsKey("DelvePageUrl") || !(controlArgs["DelvePageUrl"] is string))
		{
			string message2 = $"No DelvePageUrl:string parameter in dictionary passed to SharingEmailDelveLinkGenerator {controlArgs}";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261783u), message2);
			return false;
		}
		if (!controlArgs.ContainsKey("TrackingGuid") || !(controlArgs["TrackingGuid"] is Guid))
		{
			string message3 = $"No TrackingGuid:Guid parameter in dictionary passed to SharingEmailDelveLinkGenerator {controlArgs}";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261784u), message3);
			return false;
		}
		if (!controlArgs.ContainsKey("AadHttpWebRequest") || !(controlArgs["AadHttpWebRequest"] is HttpWebRequest))
		{
			string message4 = $"No AadHttpWebRequest:HttpWebRequest parameter in dictionary passed to SharingEmailDelveLinkGenerator {controlArgs}";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8777872u), message4);
			return false;
		}
		if (!controlArgs.ContainsKey("UserName") || !(controlArgs["UserName"] is string))
		{
			string message5 = $"No UserName:string parameter in dictionary passed to SharingEmailDelveLinkGenerator {controlArgs}";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8777873u), message5);
			return false;
		}
		controlArgs.Add("ResultUrl", string.Empty);
		sPReliabilityMonitor.Success();
		return true;
	}

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharingEmailDelveLinkGenerator-OnFormInit", TaggingUtilities.ReserveTag(8261785u), TaggingUtilities.ReserveTag(8261786u), TaggingUtilities.ReserveTag(8261787u), (SPLogType)0);
		if (!ValidateAndInitializeParameters(objOfInterest, out var controlArgs, out var mainThreadCall))
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261788u), "Failure initializing parameters in SharingEmailDelveLinkGenerator");
			return;
		}
		bool availabilityCheckOff = false;
		bool officeGraphFlightAndTenantEnabled = true;
		if (mainThreadCall)
		{
			HttpWebRequest value = DelveUtils.PrefetchServiceAvailability(out availabilityCheckOff, out officeGraphFlightAndTenantEnabled);
			controlArgs["CurrentTenantId"] = DelveUtils.TenantId;
			controlArgs["FlightAndTenantCheckOn"] = officeGraphFlightAndTenantEnabled;
			controlArgs["AadHttpWebRequest"] = value;
			controlArgs["AvailabilityCheckOff"] = availabilityCheckOff;
			controlArgs["UserName"] = DelveUtils.GetUserName();
			sPReliabilityMonitor.Success();
			return;
		}
		DelveUtils.TenantId = (Guid)controlArgs["CurrentTenantId"];
		HttpWebRequest aadHttpWebRequest = (HttpWebRequest)controlArgs["AadHttpWebRequest"];
		availabilityCheckOff = (bool)controlArgs["AvailabilityCheckOff"];
		Task<Tuple<bool, Guid>> task = DelveUtils.FetchServiceAvailabilityAsync(aadHttpWebRequest, availabilityCheckOff, officeGraphFlightAndTenantEnabled: true);
		if (!task.Result.Item1)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8261789u), "Delve is not available for current user");
			return;
		}
		Guid item = task.Result.Item2;
		if (!item.Equals(Guid.Empty))
		{
			controlArgs["ResultUrl"] = SearchAdminUtils.AppendQueryStringParameterToUrl((string)controlArgs["DelvePageUrl"], "u", item.ToString());
		}
		else
		{
			controlArgs["ResultUrl"] = SearchAdminUtils.AppendQueryStringParameterToUrl((string)controlArgs["DelvePageUrl"], "p", (string)controlArgs["UserName"]);
			ULS.SendTraceTag(8777874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to get AadObjectID for user. Falling back to username: " + (string)controlArgs["UserName"]);
		}
		controlArgs["ResultUrl"] = SearchAdminUtils.AppendQueryStringParameterToUrl((string)controlArgs["ResultUrl"], "origin", controlArgs["TrackingGuid"].ToString());
		controlArgs["ResultUrl"] = SearchAdminUtils.AppendQueryStringParameterToUrl((string)controlArgs["ResultUrl"], "v", "work");
		sPReliabilityMonitor.Success();
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		throw new NotImplementedException();
	}
}
