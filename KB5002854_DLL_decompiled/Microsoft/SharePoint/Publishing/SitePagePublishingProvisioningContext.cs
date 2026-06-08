using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
internal class SitePagePublishingProvisioningContext : SiteProvisioningContext
{
	private const string classificationSerializeString = "sitePagePublishingClassification";

	private const string allowFileSharingSerializeString = "sitePagePublishingAllowFileSharingForGuestUsers";

	internal bool AllowFileSharingForGuestUsers { get; set; }

	internal SitePagePublishingProvisioningContext(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			base.DesiredAbsoluteUri = new HttpUrlBuilder(url).GetAsUri();
		}
	}

	internal SitePagePublishingProvisioningContext(CommunicationSiteCreationRequest creationRequest)
	{
		base.Title = creationRequest.Title;
		if (!string.IsNullOrEmpty(creationRequest.Url))
		{
			base.DesiredAbsoluteUri = new HttpUrlBuilder(creationRequest.Url).GetAsUri();
		}
		base.Description = creationRequest.Description;
		base.Classification = creationRequest.Classification;
		base.SiteDesignId = creationRequest.SiteDesignId;
		AllowFileSharingForGuestUsers = creationRequest.AllowFileSharingForGuestUsers;
		base.WebTemplateExtensionId = creationRequest.WebTemplateExtensionId;
	}

	public SitePagePublishingProvisioningContext(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			if (base.ProvCtxVersion == 8)
			{
				base.Classification = (string)info.GetValue("sitePagePublishingClassification", typeof(string));
			}
			AllowFileSharingForGuestUsers = (bool)info.GetValue("sitePagePublishingAllowFileSharingForGuestUsers", typeof(bool));
		}
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (base.ProvCtxVersion == 8)
		{
			info.AddValue("sitePagePublishingClassification", base.Classification, typeof(string));
		}
		info.AddValue("sitePagePublishingAllowFileSharingForGuestUsers", AllowFileSharingForGuestUsers, typeof(bool));
	}
}
