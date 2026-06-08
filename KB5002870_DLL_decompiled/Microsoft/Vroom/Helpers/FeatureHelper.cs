using System;
using System.Web;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Vroom.Helpers;

[PerRequestLifetime]
[ServiceImplementation(typeof(IFeatureHelper))]
internal class FeatureHelper : IFeatureHelper
{
	private readonly IOwinRequest owinRequest;

	private static readonly Guid FlightOverrideQueryParameterInVroomKillSwitch = new Guid("9ce6fb40-d34e-4aee-9600-a371116148d2");

	private static readonly Guid KillSwitchOverrideQueryParameterInVroomKillSwitch = new Guid("6fd2d48d-92c5-4946-bc23-238388092ee6");

	public FeatureHelper(ISelma selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		owinRequest = selma.Silent.Get<IOwinRequest>();
	}

	public T ChooseUsingKillSwitch<T>(Guid id, string lastModifiedDate, string label, T notKilled, T killed)
	{
		if (IsKilled(id, lastModifiedDate, label))
		{
			return killed;
		}
		return notKilled;
	}

	public T ChooseUsingKillSwitch<T>(Guid id, string lastModifiedDate, string label, Func<T> notKilled, Func<T> killed)
	{
		if (IsKilled(id, lastModifiedDate, label))
		{
			return killed();
		}
		return notKilled();
	}

	public bool IsEnabled(ExpFeatureId id)
	{
		if (!IsKilled(FlightOverrideQueryParameterInVroomKillSwitch, "20171114", "FlightOverrideQueryParameterInVroomKillSwitch"))
		{
			switch (GetOverrideQueryValue("FlightOverride_" + id))
			{
			case "0":
				return false;
			case "1":
				return true;
			}
		}
		return DarkDeploymentUtility.IsFeatureEnabled(id, (SPWeb)null);
	}

	public bool IsKilled(Guid id, string lastModifiedDate, string label)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchOverrideQueryParameterInVroomKillSwitch, "20171114", "KillSwitchOverrideQueryParameterInVroomKillSwitch"))
		{
			switch (GetOverrideQueryValue("KillSwitchOverride_" + id.ToString()))
			{
			case "0":
				return false;
			case "1":
				return true;
			}
		}
		return SPKillSwitch.IsActivated(id, lastModifiedDate, label);
	}

	private string GetOverrideQueryValue(string key)
	{
		if (owinRequest != null)
		{
			return owinRequest.Query[key];
		}
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			HttpRequest request = current.Request;
			if (request != null)
			{
				return request.QueryString[key];
			}
		}
		return null;
	}
}
