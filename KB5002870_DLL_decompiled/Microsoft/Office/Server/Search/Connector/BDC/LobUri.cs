using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public abstract class LobUri : ILobUri
{
	private string protocol;

	private static Dictionary<string, CustomConnectorSchemaCacheEntry> customConnectorSchemaCache = new Dictionary<string, CustomConnectorSchemaCacheEntry>();

	private static Timer cacheCleanupTimer = new Timer(CleanupUnusedEntires, null, 0, 60000);

	private static object cacheLock = 1;

	private static object cacheUpdateLock = 1;

	public abstract Guid PartitionId { get; }

	public virtual IMetadataCatalog Catalog
	{
		get
		{
			if (!customConnectorSchemaCache.TryGetValue(protocol, out var value))
			{
				lock (cacheUpdateLock)
				{
					if (!customConnectorSchemaCache.ContainsKey(protocol))
					{
						value = new CustomConnectorSchemaCacheEntry(protocol);
						customConnectorSchemaCache.Add(protocol, value);
					}
					else
					{
						bool flag = customConnectorSchemaCache.TryGetValue(protocol, out value);
					}
				}
			}
			return value?.Catalog;
		}
	}

	public abstract ILobSystem LobSystem { get; }

	public abstract ILobSystemInstance LobSystemInstance { get; }

	public abstract IEntity Entity { get; }

	public abstract Identity Identity { get; }

	public abstract Uri SourceUri { get; set; }

	protected LobUri(string protocol)
	{
		this.protocol = protocol;
	}

	private static void CleanupUnusedEntires(object state)
	{
		lock (cacheLock)
		{
			DateTime dateTime = DateTime.Now.Subtract(new TimeSpan(0, 10, 0));
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, CustomConnectorSchemaCacheEntry> item in customConnectorSchemaCache)
			{
				CustomConnectorSchemaCacheEntry value = item.Value;
				if (value.LastAccessedTime < dateTime)
				{
					list.Add(item.Key);
				}
			}
			foreach (string item2 in list)
			{
				customConnectorSchemaCache.Remove(item2);
			}
		}
	}

	public abstract void Initialize(IConnectionContext context);
}
