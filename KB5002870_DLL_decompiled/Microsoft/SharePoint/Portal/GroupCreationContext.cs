using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{9AE3C424-4901-4DF2-BCF4-78E35F86DEFA}", ValueObject = true, IsBeta = true)]
public class GroupCreationContext
{
	[ClientCallableProperty(SetProperty = false)]
	public bool RequireSecondaryContact { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool ExternalInvitationEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string UsageGuidelineUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string[] DataClassificationOptions { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string CustomFormUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string SitePath { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string DefaultClassification { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Dictionary<string, string> ClassificationDescriptions { get; set; }
}
