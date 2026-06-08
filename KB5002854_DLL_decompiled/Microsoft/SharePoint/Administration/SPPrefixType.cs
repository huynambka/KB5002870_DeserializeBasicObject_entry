using System;

namespace Microsoft.SharePoint.Administration;

public enum SPPrefixType
{
	ExplicitInclusion = 0,
	Explicit = 0,
	WildcardInclusion = 1,
	Wildcard = 1,
	[Obsolete("Exclusions are no longer necessary.  SharePoint will detect existing files and virtual directories in the same IIS Web Site and allow them to be served by IIS.", false)]
	Exclusion = 2
}
