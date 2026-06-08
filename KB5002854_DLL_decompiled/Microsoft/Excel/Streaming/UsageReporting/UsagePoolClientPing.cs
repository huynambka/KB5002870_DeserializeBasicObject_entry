using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Excel.Streaming.UsageReporting;

internal class UsagePoolClientPing
{
	public enum ClientAvailability
	{
		Available,
		Disconnected,
		Unavailable
	}

	public ClientAvailability Status { get; set; }

	public UsageReportingClient Client { get; set; }

	public int InactivityCount { get; set; }

	public List<UsagePoolClientPing_ModelHandle> ModelHandles { get; set; }

	public List<string> ServerNames { get; set; }

	public UsagePoolClientPing(string SiteUrl)
	{
		InactivityCount = 0;
		Status = ClientAvailability.Disconnected;
		Client = new UsageReportingClient(SiteUrl);
		ModelHandles = new List<UsagePoolClientPing_ModelHandle>();
		ServerNames = new List<string>();
	}

	public void AddServer(string serverName)
	{
		ServerNames.Add(serverName.ToLowerInvariant());
	}

	public void Clear(out List<Guid> modelHandles, out List<Guid> connectionHandles)
	{
		Client = null;
		modelHandles = ModelHandles.Select((UsagePoolClientPing_ModelHandle mh) => mh.ModelHandle).ToList();
		connectionHandles = new List<Guid>();
		foreach (UsagePoolClientPing_ModelHandle modelHandle in ModelHandles)
		{
			modelHandle.Clear(out var connectionHandles2);
			connectionHandles.AddRange(connectionHandles2);
		}
		ModelHandles.Clear();
		ServerNames.Clear();
		Status = ClientAvailability.Unavailable;
	}
}
