using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal.Home;

[ClientCallableType(ServerTypeId = "{D71CDA0B-D4D5-4986-9C22-626E0C192AC6}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
[Serializable]
internal class SharePointHomePageContext
{
	[ClientCallableProperty(Name = "ActiveFlights", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string[] activeFlights { get; internal set; }

	[ClientCallableProperty(Name = "MicroserviceFlights", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string[] microserviceFlights { get; internal set; }

	[ClientCallableProperty(Name = "IsLoggingUploadEnabled", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isLoggingUploadEnabled { get; internal set; }

	[ClientCallableProperty(Name = "IsMobile", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isMobile { get; internal set; }

	[ClientCallableProperty(Name = "IsRtl", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isRtl { get; internal set; }

	[ClientCallableProperty(Name = "IsSelfServiceSiteCreationEnabled", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isSelfServiceSiteCreationEnabled { get; internal set; }

	[ClientCallableProperty(Name = "IsUserVoiceEnabled", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isUserVoiceEnabled { get; internal set; }

	[ClientCallableProperty(Name = "LoadSuiteNav", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool loadSuiteNav { get; internal set; }

	[ClientCallableProperty(Name = "SearchCenterUrl", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string searchCenterUrl { get; internal set; }

	[ClientCallableProperty(Name = "MicroserviceUrl", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string microserviceUrl { get; internal set; }

	[ClientCallableProperty(Name = "IsOrgLinksProvisioned", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isOrgLinksProvisioned { get; internal set; }

	[ClientCallableProperty(Name = "IsGraphEnabled", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isGraphEnabled { get; internal set; }

	[ClientCallableProperty(Name = "IsModernSearchEnabled", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isModernSearchEnabled { get; internal set; }

	[ClientCallableProperty(Name = "ShowFirstRunExperience", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool showFirstRunExperience { get; internal set; }

	[ClientCallableProperty(Name = "ShowMobileUpsell", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool showMobileUpsell { get; internal set; }

	[ClientCallableProperty(Name = "ShowCreateNewsTeachingBubble", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool showCreateNewsTeachingBubble { get; internal set; }

	[ClientCallableProperty(Name = "UserAcronym", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string userAcronym { get; internal set; }

	[ClientCallableProperty(Name = "UserBannerColor", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string userBannerColor { get; internal set; }

	[ClientCallableProperty(Name = "VideoChannelUrlTemplate", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string videoChannelUrlTemplate { get; internal set; }

	[ClientCallableProperty(Name = "VideoPlayerUrlTemplate", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string videoPlayerUrlTemplate { get; internal set; }

	[ClientCallableProperty(Name = "IsGroupCreationNewUXEnabled", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool isGroupCreationNewUXEnabled { get; internal set; }

	[ClientCallableProperty(Name = "MySiteUrl", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string mySiteUrl { get; internal set; }

	[ClientCallableProperty(Name = "ExperienceState", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public long experienceState { get; internal set; }

	[ClientCallableProperty(Name = "AlternateWebAppHost", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string alternateWebAppHost { get; internal set; }

	[ClientCallable(RequiredRight = ResourceRight.None, IsBeta = true)]
	public SharePointHomePageContext()
	{
	}
}
