using System;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Administration;

internal class InternalAppStateInfo : AppStateAssetInfo
{
	internal static readonly Guid[] FieldIds = new Guid[3]
	{
		GuidConstants.ProductIDFieldID,
		GuidConstants.VersionFieldID,
		GuidConstants.SupportUrlFieldID
	};

	private Guid productIdAsGuid = Guid.Empty;

	internal Guid SubscriptionId { get; private set; }

	internal Guid WebApplicationId { get; private set; }

	internal Guid ProductIdAsGuid
	{
		get
		{
			return productIdAsGuid;
		}
		private set
		{
			productIdAsGuid = value;
			base.ProductId = productIdAsGuid.ToString();
		}
	}

	internal InternalAppStateInfo(Guid productId, Guid webApplicationId, Guid subscriptionId, Version appVersion, AppState appState)
	{
		ProductIdAsGuid = productId;
		WebApplicationId = webApplicationId;
		SubscriptionId = subscriptionId;
		base.Version = appVersion;
		base.State = appState;
	}
}
