using System;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Flighting;
using Microsoft.Office.Web.Environment.Datacenter;

namespace Microsoft.Office.Web.Common;

public class WacCreateNewFlightHelper
{
	private string _flightId = "";

	private string _flightOverride = "";

	private string _host = "";

	public string Host => _host;

	public WacCreateNewFlightHelper(IBaseUser baseUser, HttpRequestBase request)
		: this(baseUser, request, OfficeApplicationId.Unknown)
	{
	}

	public WacCreateNewFlightHelper(IBaseUser baseUser, HttpRequestBase request, OfficeApplicationId app)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_flightOverride = request.QueryString["wdtf"];
			IDCBaseUser val = (IDCBaseUser)((baseUser is IDCBaseUser) ? baseUser : null);
			if ((int)val.Provider == 2)
			{
				_host = CommonConstants.SharePointOnlineHostName;
			}
			else if ((int)val.Provider == 0)
			{
				_host = CommonConstants.SkyDriveOriginalName;
			}
			else
			{
				_host = "";
				Log.TraceTag(36513882u, (LogCategory)822, Log.Level.Info, "User host was not OrgId or LiveId so setting it to empty when creating WacManualFlightManager");
			}
			_flightId = WacFlighting.DetermineFlightId(baseUser.UserString, null, _host, baseUser.RegionalSettings.UICulture.Name, app.ToApplicationString(), baseUser.IsAuthenticated, _flightOverride, firstRelease: true);
			string traceMessage = DataMiningLoggingUtils.FormatSingleValue("WacFlighting", "FlightId", _flightId);
			Log.TraceTag(36513883u, (LogCategory)822, Log.Level.Info, traceMessage);
		}
		catch (Exception ex)
		{
			Log.TraceTag(36513884u, (LogCategory)822, Log.Level.Error, "Exception creating WacManualFlightManager {0}", ex);
			throw;
		}
	}

	public bool IsFeatureEnabledAndOnFlight<T>(string configSetting) where T : IEnableableSetting
	{
		if (GetFlightedSetting<T>().Enabled)
		{
			return Config.GetClusterSpecificValueWithFallback(configSetting, defaultValue: false);
		}
		return false;
	}

	public T GetFlightedSetting<T>()
	{
		return WacFlighting.GetFlightedSetting<T>(_flightId, _flightOverride);
	}
}
