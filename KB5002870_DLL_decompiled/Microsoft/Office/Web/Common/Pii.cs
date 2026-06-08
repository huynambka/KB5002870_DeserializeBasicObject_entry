using System.Collections.Generic;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class Pii
{
	public static string Scrub(string piiFormattedString, params object[] formatItems)
	{
		return HostEnvironment.PiiScrubberAdapter.Scrub(piiFormattedString, formatItems);
	}

	public static string Scrub(string genericData)
	{
		return Scrub("{0}", GenericTag(genericData));
	}

	public static string ScrubEmailAddress(string emailAddress)
	{
		return Scrub("{0}", EmailAddressTag(emailAddress));
	}

	public static string ScrubIPv4Address(string ipv4Address)
	{
		return Scrub("{0}", IPv4AddressTag(ipv4Address));
	}

	public static string ScrubIPv6Address(string ipv6Address)
	{
		return Scrub("{0}", IPv6AddressTag(ipv6Address));
	}

	public static string ScrubUrlAddress(string urlAddress)
	{
		return Scrub("{0}", UrlAddressTag(urlAddress));
	}

	public static string ScrubUrlAddress(string urlAddress, List<string> queryParamsToScrub)
	{
		return Scrub("{0}", UrlAddressTag(urlAddress, queryParamsToScrub));
	}

	public static string ScrubTelephoneNumber(string phoneNumber)
	{
		return Scrub("{0}", TelephoneNumberTag(phoneNumber));
	}

	public static PiiTag EmailAddressTag(string emailAddress)
	{
		return new PiiTag(PiiType.SmtpAddress, emailAddress);
	}

	public static PiiTag IPv4AddressTag(string ipv4Address)
	{
		return new PiiTag(PiiType.IPv4Address, ipv4Address);
	}

	public static PiiTag IPv6AddressTag(string ipv6Address)
	{
		return new PiiTag(PiiType.IPv6Address, ipv6Address);
	}

	public static PiiTag UrlAddressTag(string urlAddress)
	{
		return new PiiTag(PiiType.Uri, urlAddress);
	}

	public static SurgicalUrlPiiTag UrlAddressTag(string urlAddress, List<string> queryParamsToScrub)
	{
		return new SurgicalUrlPiiTag(urlAddress, queryParamsToScrub);
	}

	public static PiiTag TelephoneNumberTag(string telephoneNumber)
	{
		return new PiiTag(PiiType.TelephoneNumber, telephoneNumber);
	}

	public static PiiTag NameTag(string name)
	{
		return new PiiTag(PiiType.UserName, name);
	}

	public static AutoGenericPiiTag AutoGenericTag(string autoGenericData, PiiSelectionType piiSelection = PiiSelectionType.ScanFirstBlock)
	{
		return new AutoGenericPiiTag(autoGenericData, piiSelection);
	}

	public static AutoJsonPiiTag AutoJsonTag(string jsonData, string[] tagsToScrub)
	{
		return new AutoJsonPiiTag(jsonData, tagsToScrub);
	}

	public static PiiTag GenericTag(string genericData)
	{
		return new PiiTag(PiiType.Generic, genericData);
	}
}
