using System;
using System.Collections;

namespace Microsoft.SharePoint;

public sealed class SPChangeDeletedSite : SPChange
{
	public Guid? SiteSubscriptionId
	{
		get
		{
			if (base.ChangeType != SPChangeType.Delete)
			{
				return null;
			}
			if (m_row[7] == null || m_row[7] is DBNull)
			{
				return null;
			}
			return (Guid)m_row[7];
		}
	}

	internal SPChangeDeletedSite(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
