using System;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

internal class EDiscoverySource : BaseSource
{
	internal override SPContentTypeId LocationContentTypeId => DlcContentTypeIds.Location;

	internal EDiscoverySource(SPListItem item, Case parentCase, Source parent)
		: base(item, parentCase, parent)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!Case.IsValidFeature(item))
		{
			throw new ArgumentException("item.ParentList");
		}
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.Source))
		{
			throw new ArgumentException("item.ContentTypeId");
		}
	}
}
