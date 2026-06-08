using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal abstract class SharedTermSetItem : SharedItem
{
	internal Dictionary<string, string> customProperties;

	internal Dictionary<string, string> CustomProperties
	{
		get
		{
			if (customProperties == null)
			{
				customProperties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			return customProperties;
		}
	}

	internal SharedTermSetItem()
	{
		throw new InvalidOperationException();
	}

	internal SharedTermSetItem(IDataReader reader)
		: base(reader)
	{
	}

	internal SharedTermSetItem(Guid newUniqueId, int temporaryId, Guid siteGroupId)
		: base(newUniqueId, temporaryId, siteGroupId)
	{
	}

	internal SharedTermSetItem(SharedTermSetItem source)
		: base(source)
	{
	}

	internal virtual void DeserializeCustomProperties(IDataReader reader)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		string key = reader.GetString("a37");
		string value = reader.GetString("a38");
		CustomProperties.Add(key, value);
	}
}
