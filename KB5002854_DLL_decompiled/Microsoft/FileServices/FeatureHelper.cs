using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;

namespace Microsoft.FileServices;

internal class FeatureHelper : IFeatureHelper
{
	private static readonly Guid FlightOverrideQueryParameterKillswitch;

	private static readonly Guid KillSwitchOverrideQueryParameterKillswitch;

	public static IFeatureHelper Instance { get; internal set; }

	static FeatureHelper()
	{
		FlightOverrideQueryParameterKillswitch = new Guid("999c24ef-9c6f-4cfe-8821-2ccf4ad74b7c");
		KillSwitchOverrideQueryParameterKillswitch = new Guid("0711e407-12ad-46a6-94ce-1b309f7b2f8f");
		Instance = new FeatureHelper();
	}

	public bool IsEnabled(ExpFeatureId id)
	{
		if (!IsKilled(FlightOverrideQueryParameterKillswitch, "2016/06/10", "FlightOverrideQueryParameterKillswitch"))
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null && current.RequestProcessor is IRestRequestProcessor { QueryStrings: not null } restRequestProcessor)
			{
				switch (restRequestProcessor.QueryStrings["FlightOverride_" + id])
				{
				case "0":
					return false;
				case "1":
					return true;
				}
			}
		}
		return DarkDeploymentUtility.IsFeatureEnabled(id, (SPWeb)null);
	}

	public bool IsKilled(Guid id, string lastModifiedDate, string label)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchOverrideQueryParameterKillswitch, "2017/02/23", "KillSwitchOverrideQueryParameterKillswitch"))
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null && current.RequestProcessor is IRestRequestProcessor { QueryStrings: not null } restRequestProcessor)
			{
				switch (restRequestProcessor.QueryStrings["KillSwitchOverride_" + id.ToString()])
				{
				case "0":
					return false;
				case "1":
					return true;
				}
			}
		}
		return SPKillSwitch.IsActivated(id, lastModifiedDate, label);
	}
}
