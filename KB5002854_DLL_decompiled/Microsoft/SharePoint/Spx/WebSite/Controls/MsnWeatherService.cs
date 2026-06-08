using System;
using System.Text;
using Microsoft.Security.Application;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public sealed class MsnWeatherService
{
	private MsnWeatherService()
	{
	}

	public static string GetWeatherDataXml(string locationCode, string cultureName, string units)
	{
		if (locationCode == null)
		{
			throw new ArgumentNullException("locationCode");
		}
		locationCode = locationCode.Trim();
		if (locationCode.Length == 0)
		{
			throw new ArgumentException("Argument locationCode cannot be empty.");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(WebConfigManager.GetConfigData("WeatherServiceUrl"));
		if (cultureName != null)
		{
			cultureName = cultureName.Trim();
			if (cultureName.Length != 0)
			{
				stringBuilder.Append("&culture=");
				stringBuilder.Append(AntiXss.UrlEncode(cultureName));
			}
		}
		if (units != null)
		{
			units = units.Trim();
			if (units.Length != 0)
			{
				stringBuilder.Append("&weadegreetype=");
				if (units.Equals("Metric", StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append("C");
				}
				else
				{
					stringBuilder.Append("F");
				}
			}
		}
		stringBuilder.Append("&wealocations=");
		stringBuilder.Append(AntiXss.UrlEncode(locationCode));
		return HtmlUtility.GetWebData(stringBuilder.ToString());
	}

	public static string FindWeatherLocationsXml(string searchStr, string cultureName, string units)
	{
		if (searchStr == null)
		{
			throw new ArgumentNullException("searchStr");
		}
		searchStr = searchStr.Trim();
		if (searchStr.Length == 0)
		{
			throw new ArgumentException("Argument searchStr cannot be empty.");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("http://weather.service.msn.com/data.aspx?src=Office_Live&outputview=search");
		if (cultureName != null)
		{
			cultureName = cultureName.Trim();
			if (cultureName.Length != 0)
			{
				stringBuilder.Append("&culture=");
				stringBuilder.Append(AntiXss.UrlEncode(cultureName));
			}
		}
		if (units != null)
		{
			units = units.Trim();
			if (units.Length != 0)
			{
				stringBuilder.Append("&weadegreetype=");
				if (units.Equals("Metric", StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append("C");
				}
				else
				{
					stringBuilder.Append("F");
				}
			}
		}
		stringBuilder.Append("&weasearchstr=");
		stringBuilder.Append(AntiXss.UrlEncode(searchStr));
		return HtmlUtility.GetWebData(stringBuilder.ToString());
	}
}
