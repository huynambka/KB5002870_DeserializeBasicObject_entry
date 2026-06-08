using System;
using System.Collections;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.Flighting;

public class BrotliCompressionForStaticContentSettingsFlightAttendent : AEnableableSettingFlightingAttendant<IBrotliCompressionForStaticContentSettings>
{
	private const string BrotliCompressionForStaticContentIsEnabledConfigSetting = "BrotliCompressionForStaticContentIsEnabled";

	protected override string ConfigSetting => "BrotliCompressionForStaticContentIsEnabled";

	protected override string SettingName => "BrotliCompressionForStaticContentIsEnabled";

	private bool DoesClientSupportBrotli()
	{
		string text = HttpContext.Current.Request.Headers["Accept-Encoding"];
		int num;
		if (text != null)
		{
			num = (text.Contains("br") ? 1 : 0);
			if (num != 0)
			{
				LogFlightUsage();
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	private static void LogFlightUsage()
	{
		IDictionary dictionary = null;
		bool flag;
		try
		{
			dictionary = HttpContext.Current.Items;
			flag = (dictionary["LoggedBrotliFlightUsage"] as bool?) ?? false;
		}
		catch (Exception)
		{
			flag = false;
		}
		if (!flag)
		{
			WacFlighting.LogFlightedSettingUsage<IBrotliCompressionForStaticContentSettings>();
			if (dictionary != null)
			{
				dictionary["LoggedBrotliFlightUsage"] = true;
			}
		}
	}

	public override bool IsFeatureEnabledAndOnFlight(BaseDocument baseDoc)
	{
		if (DoesClientSupportBrotli())
		{
			return base.IsFeatureEnabledAndOnFlight(baseDoc);
		}
		return false;
	}

	public override bool IsFeatureEnabledAndOnFlight(string flightId, string testFlightId)
	{
		if (DoesClientSupportBrotli())
		{
			return base.IsFeatureEnabledAndOnFlight(flightId, testFlightId);
		}
		return false;
	}
}
