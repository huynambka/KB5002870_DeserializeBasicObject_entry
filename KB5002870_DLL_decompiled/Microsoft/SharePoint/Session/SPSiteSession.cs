using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Session;

internal class SPSiteSession : ISiteSession, ISiteSessionMeta
{
	private readonly Dictionary<SiteSessionItemCategory, Dictionary<Guid, ISiteSessionItem>> _data = new Dictionary<SiteSessionItemCategory, Dictionary<Guid, ISiteSessionItem>>();

	private DateTime _expiration;

	public Guid SiteId { get; private set; }

	public string SessionId { get; private set; }

	public DateTime Expiration
	{
		get
		{
			return _expiration;
		}
		set
		{
			if (value == DateTime.MinValue)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_expiration = value.ToUniversalTime();
		}
	}

	public IEnumerable<SiteSessionItemCategory> Categories => _data.Keys;

	public IEnumerable<ISiteSessionItem> Items
	{
		get
		{
			foreach (KeyValuePair<SiteSessionItemCategory, Dictionary<Guid, ISiteSessionItem>> categoryItems in _data)
			{
				KeyValuePair<SiteSessionItemCategory, Dictionary<Guid, ISiteSessionItem>> keyValuePair = categoryItems;
				foreach (KeyValuePair<Guid, ISiteSessionItem> entry in keyValuePair.Value)
				{
					KeyValuePair<Guid, ISiteSessionItem> keyValuePair2 = entry;
					yield return keyValuePair2.Value;
				}
			}
		}
	}

	internal SPSiteSession(Guid siteId, string sessionId, DateTime expiration)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("siteId");
		}
		if (string.IsNullOrWhiteSpace(sessionId))
		{
			throw new ArgumentNullException("sessionId");
		}
		SiteId = siteId;
		SessionId = sessionId;
		Expiration = expiration;
	}

	public bool TryGet(SiteSessionItemCategory category, Guid key, out ISiteSessionItem item)
	{
		item = null;
		if (_data.TryGetValue(category, out var value) && value.TryGetValue(key, out item))
		{
			return true;
		}
		return false;
	}

	public bool TryGet(SiteSessionItemCategory category, out IList<ISiteSessionItem> items)
	{
		items = null;
		if (_data.TryGetValue(category, out var value))
		{
			items = new List<ISiteSessionItem>(value.Count);
			foreach (KeyValuePair<Guid, ISiteSessionItem> item in value)
			{
				items.Add(item.Value);
			}
			return true;
		}
		return false;
	}

	public void Set(ISiteSessionItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!_data.TryGetValue(item.Category, out var value))
		{
			value = new Dictionary<Guid, ISiteSessionItem>();
			_data[item.Category] = value;
		}
		value[item.Key] = item;
	}

	public void Set(IEnumerable<ISiteSessionItem> items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		foreach (ISiteSessionItem item in items)
		{
			if (item != null)
			{
				Set(item);
			}
		}
	}

	public bool Remove(SiteSessionItemCategory category, Guid key)
	{
		if (_data.TryGetValue(category, out var value))
		{
			value.Remove(key);
			if (value.Count == 0)
			{
				return _data.Remove(category);
			}
		}
		return false;
	}

	public bool Remove(ISiteSessionItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return Remove(item.Category, item.Key);
	}

	public void Remove(IEnumerable<ISiteSessionItem> items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		foreach (ISiteSessionItem item in items)
		{
			if (item != null)
			{
				Remove(item.Category, item.Key);
			}
		}
	}

	public void Clear(SiteSessionItemCategory category)
	{
		_data.Remove(category);
	}

	public void ClearAllItems()
	{
		_data.Clear();
	}
}
