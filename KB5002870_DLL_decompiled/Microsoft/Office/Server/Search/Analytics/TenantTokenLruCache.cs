using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics;

internal class TenantTokenLruCache
{
	internal class TenantTokenEntry
	{
		public TenantTokenEntry Next { get; set; }

		public TenantTokenEntry Previous { get; set; }

		public Guid Key { get; set; }

		public string Value { get; set; }

		public DateTimeOffset ExpiresOn { get; set; }

		public DateTimeOffset CreatedTime { get; set; }
	}

	private const int TenantTokenLruCacheDefaultCapacity = 1000;

	private readonly Dictionary<Guid, TenantTokenEntry> entries;

	private readonly int capacity;

	private TenantTokenEntry head;

	private TenantTokenEntry tail;

	private object lockObj = new object();

	public TenantTokenLruCache(int capacity)
	{
		this.capacity = ((capacity <= 0) ? 1000 : capacity);
		entries = new Dictionary<Guid, TenantTokenEntry>();
		head = null;
		tail = null;
		ULS.SendTraceTag(17409624u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] Tenant token cache created. Capacity: {0}", capacity);
	}

	public void Set(Guid key, string value, DateTimeOffset expiresOn)
	{
		lock (lockObj)
		{
			if (entries.TryGetValue(key, out var value2))
			{
				value2.Value = value;
				value2.ExpiresOn = expiresOn;
				value2.CreatedTime = DateTimeOffset.UtcNow;
				entries[key] = value2;
			}
			else
			{
				TenantTokenEntry tenantTokenEntry = new TenantTokenEntry();
				tenantTokenEntry.Key = key;
				tenantTokenEntry.Value = value;
				tenantTokenEntry.ExpiresOn = expiresOn;
				tenantTokenEntry.CreatedTime = DateTimeOffset.UtcNow;
				value2 = tenantTokenEntry;
				if (entries.Count >= capacity)
				{
					entries.Remove(tail.Key);
					tail = tail.Previous;
					if (tail != null)
					{
						tail.Next = null;
					}
				}
				entries.Add(key, value2);
			}
			MoveToHead(value2);
			if (tail == null)
			{
				tail = head;
			}
		}
	}

	public TenantTokenEntry GetValue(Guid key)
	{
		lock (lockObj)
		{
			if (!entries.TryGetValue(key, out var value))
			{
				return null;
			}
			if (value.ExpiresOn < new DateTimeOffset(DateTime.UtcNow))
			{
				entries.Remove(value.Key);
				RemoveEntryFromList(value);
				return null;
			}
			MoveToHead(value);
			return value;
		}
	}

	private void RemoveEntryFromList(TenantTokenEntry entry)
	{
		TenantTokenEntry next = entry.Next;
		TenantTokenEntry previous = entry.Previous;
		if (next != null)
		{
			next.Previous = entry.Previous;
		}
		if (previous != null)
		{
			previous.Next = entry.Next;
		}
		if (entry == head)
		{
			head = next;
		}
		if (entry == tail)
		{
			tail = previous;
		}
	}

	private void MoveToHead(TenantTokenEntry entry)
	{
		if (entry != head && entry != null)
		{
			RemoveEntryFromList(entry);
			entry.Previous = null;
			entry.Next = head;
			if (head != null)
			{
				head.Previous = entry;
			}
			head = entry;
		}
	}

	public override string ToString()
	{
		lock (lockObj)
		{
			if (entries == null || entries.Count == 0)
			{
				return "Empty";
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<Guid, TenantTokenEntry> entry in entries)
			{
				stringBuilder.AppendFormat("key:{0}; ExpiresOn:{1}; CreatedTime:{2}", entry.Key, entry.Value.ExpiresOn, entry.Value.CreatedTime);
			}
			return stringBuilder.ToString();
		}
	}
}
