using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal abstract class SingleItemSyncProcessor : SyncProcessor
{
	protected internal TranslatableVariantItem Item { get; set; }

	protected Guid RedirectTermSetId { get; private set; }

	protected Guid RedirectTermId { get; private set; }

	internal SingleItemSyncProcessor(TranslatableVariantItem item, RecordCollection records, Guid packageGroupId)
		: base(item.TranslatableList, records, packageGroupId)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		Item = item;
	}

	internal SingleItemSyncProcessor(TranslatableVariantItem item, Guid redirectTermSetId, Guid redirectTermId, RecordCollection records, Guid packageGroupId)
		: this(item, records, packageGroupId)
	{
		RedirectTermSetId = redirectTermSetId;
		RedirectTermId = redirectTermId;
	}
}
