using System;

namespace Microsoft.SharePoint.Session;

internal class SPSessionItem : ISiteSessionItem
{
	private DateTime? _expiration;

	public SiteSessionItemCategory Category { get; set; }

	public Guid Key { get; set; }

	public int IntValue { get; set; }

	public DateTime? Expiration
	{
		get
		{
			return _expiration;
		}
		set
		{
			if (value.HasValue)
			{
				_expiration = value.Value.ToUniversalTime();
			}
			else
			{
				_expiration = null;
			}
		}
	}

	internal SPSessionItem()
	{
	}

	internal SPSessionItem(SiteSessionItemCategory category, Guid key, int value)
	{
		if (key == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("name");
		}
		Category = category;
		Key = key;
		IntValue = value;
	}
}
