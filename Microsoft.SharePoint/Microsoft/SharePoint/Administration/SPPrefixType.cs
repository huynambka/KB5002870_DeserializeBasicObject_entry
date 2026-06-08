using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200097E RID: 2430
	public enum SPPrefixType
	{
		// Token: 0x04003BEE RID: 15342
		ExplicitInclusion,
		// Token: 0x04003BEF RID: 15343
		Explicit = 0,
		// Token: 0x04003BF0 RID: 15344
		WildcardInclusion,
		// Token: 0x04003BF1 RID: 15345
		Wildcard = 1,
		// Token: 0x04003BF2 RID: 15346
		[Obsolete("Exclusions are no longer necessary.  SharePoint will detect existing files and virtual directories in the same IIS Web Site and allow them to be served by IIS.", false)]
		Exclusion
	}
}
