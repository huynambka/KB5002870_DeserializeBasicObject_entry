using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

public class ExchangeSettings
{
	public const string SiteSubscriptionIdPropertyKey = "SiteSubscriptionId";

	public const string AutodiscoverDomainPropertyKey = "AutodiscoverDomain";

	public const string RealmPropertyKey = "Realm";

	public const string EwsUrlPropertyKey = "EwsUrl";

	public const string UserEmailPropertyKey = "UserEmail";

	public const string UserAgentPropertyKey = "UserAgent";

	public string SiteSubscriptionId { get; set; }

	public string AutodiscoverDomain { get; set; }

	public string Realm { get; set; }

	public string EwsUrl { get; set; }

	public string UserEmail { get; set; }

	public string UserAgent { get; set; }

	public ExchangeSettings()
	{
	}

	public ExchangeSettings(Dictionary<string, string> propertyBag)
	{
		if (propertyBag == null)
		{
			return;
		}
		foreach (string key in propertyBag.Keys)
		{
			switch (key)
			{
			case "SiteSubscriptionId":
				SiteSubscriptionId = propertyBag[key];
				break;
			case "AutodiscoverDomain":
				AutodiscoverDomain = propertyBag[key];
				break;
			case "Realm":
				Realm = propertyBag[key];
				break;
			case "EwsUrl":
				EwsUrl = propertyBag[key];
				break;
			case "UserEmail":
				UserEmail = propertyBag[key];
				break;
			case "UserAgent":
				UserAgent = propertyBag[key];
				break;
			}
		}
	}

	public Dictionary<string, string> GetPropertyBag()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("SiteSubscriptionId", SiteSubscriptionId);
		dictionary.Add("AutodiscoverDomain", AutodiscoverDomain);
		dictionary.Add("Realm", Realm);
		dictionary.Add("EwsUrl", EwsUrl);
		dictionary.Add("UserEmail", UserEmail);
		dictionary.Add("UserAgent", UserAgent);
		return dictionary;
	}
}
