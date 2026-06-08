using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;

[ClientCallableType(Name = "ClientPeoplePickerQueryParameters", ServerTypeId = "{AC9358C6-E9B1-4514-BF6E-106ACBFB19CE}", ValueObject = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ClientPeoplePickerQueryParameters
{
	[ClientCallable]
	public SPWeb Web { get; set; }

	[ClientCallable]
	public bool Required { get; set; }

	[ClientCallable]
	public bool AllowMultipleEntities { get; set; }

	[ClientCallable]
	public string QueryString { get; set; }

	[ClientCallable]
	public SPUrlZone UrlZone { get; set; }

	[ClientCallable]
	public bool UrlZoneSpecified { get; set; }

	[ClientCallable]
	public bool AllUrlZones { get; set; }

	[ClientCallable]
	public SPPrincipalType PrincipalType { get; set; }

	[ClientCallable]
	public Guid WebApplicationID { get; set; }

	[ClientCallable]
	public int SharePointGroupID { get; set; }

	[ClientCallable]
	public bool ForceClaims { get; set; }

	[ClientCallable]
	public bool AllowEmailAddresses { get; set; }

	[ClientCallable]
	public bool AllowOnlyEmailAddresses { get; set; }

	[ClientCallable]
	public string EnabledClaimProviders { get; set; }

	[ClientCallable]
	public int MaximumEntitySuggestions { get; set; }

	[ClientCallable]
	public SPPrincipalSource PrincipalSource { get; set; }

	internal SPGroup SharePointGroup { get; set; }

	internal SPUserCollection SharePointGroupUsers { get; set; }

	[ClientCallable]
	public PeoplePickerQuerySettings QuerySettings { get; set; }

	[ClientCallable]
	public ClientPeoplePickerQueryParameters()
	{
	}

	[ClientCallable]
	public ClientPeoplePickerQueryParameters(ClientPeoplePickerQueryParameters src)
	{
		QueryString = src.QueryString;
		Web = src.Web;
		UrlZone = src.UrlZone;
		UrlZoneSpecified = src.UrlZoneSpecified;
		ForceClaims = src.ForceClaims;
		AllUrlZones = src.AllUrlZones;
		PrincipalType = src.PrincipalType;
		WebApplicationID = src.WebApplicationID;
		SharePointGroupID = src.SharePointGroupID;
		AllowEmailAddresses = src.AllowEmailAddresses;
		AllowOnlyEmailAddresses = src.AllowOnlyEmailAddresses;
		EnabledClaimProviders = src.EnabledClaimProviders;
		MaximumEntitySuggestions = src.MaximumEntitySuggestions;
		PrincipalSource = src.PrincipalSource;
		SharePointGroup = src.SharePointGroup;
		SharePointGroupUsers = src.SharePointGroupUsers;
		Required = src.Required;
		AllowMultipleEntities = src.AllowMultipleEntities;
		QuerySettings = src.QuerySettings;
	}
}
