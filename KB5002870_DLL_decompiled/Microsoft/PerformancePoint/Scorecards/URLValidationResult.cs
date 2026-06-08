using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum URLValidationResult
{
	SiteCollectionOrSite,
	SiteCollection,
	Site,
	List,
	DocumentLibrary,
	InvalidURL,
	AlreadyExists,
	NonexistentSiteCollection,
	NonexistentSite,
	PPSNotActivatedOnSiteCollection,
	URLZoneNotAllowed,
	NoAccess,
	InvalidSiteVersion
}
