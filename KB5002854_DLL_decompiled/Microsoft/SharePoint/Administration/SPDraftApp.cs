using System;

namespace Microsoft.SharePoint.Administration;

internal class SPDraftApp
{
	internal Guid ProductId { get; private set; }

	internal Version AppVersion { get; private set; }

	internal string Title { get; private set; }

	internal Guid AppInstanceId { get; private set; }

	internal Guid AppParentWebId { get; private set; }

	internal DateTime CreationDate { get; private set; }

	internal DateTime ModifiedDate { get; private set; }

	internal string ModifiedBy { get; private set; }

	internal string LaunchUrl { get; private set; }

	internal SPDraftApp(Guid productId, string versionStr, string title, Guid appInstanceId, Guid appParentWebId, DateTime creationDate, DateTime modifiedDate, string modifiedBy, string launchUrl)
	{
		ProductId = productId;
		AppVersion = new Version(versionStr);
		Title = title;
		AppInstanceId = appInstanceId;
		AppParentWebId = appParentWebId;
		CreationDate = creationDate;
		ModifiedDate = modifiedDate;
		ModifiedBy = modifiedBy;
		LaunchUrl = launchUrl;
	}
}
