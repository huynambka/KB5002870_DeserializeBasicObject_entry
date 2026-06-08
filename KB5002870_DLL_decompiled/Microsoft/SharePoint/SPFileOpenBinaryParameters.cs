using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class SPFileOpenBinaryParameters
{
	internal OpenBinaryFlags OpenOptions { get; set; }

	internal string ETagNotMatch { get; set; }

	internal SPFileRightsManagementSettings RightsManagementSettings { get; set; }

	internal bool ThrowOnVirusFound { get; set; }

	internal SPVirusCheckStatus VirusCheckStatus { get; set; }

	internal string VirusCheckMessage { get; set; }

	internal string ETagNew { get; set; }

	internal string ContentTagNew { get; set; }

	internal SPFileInfo FileInfo { get; set; }
}
