using System;

namespace Microsoft.SharePoint.Administration;

internal struct EmailAliasRecord
{
	public string alias;

	public Guid listId;

	public Guid webId;

	public Guid siteId;

	public bool IsValid
	{
		get
		{
			if (siteId != Guid.Empty && webId != Guid.Empty)
			{
				return listId != Guid.Empty;
			}
			return false;
		}
	}
}
