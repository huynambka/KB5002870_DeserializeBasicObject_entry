using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.UsageReporting;

internal class UsagePool
{
	public const int MAX_INACTIVITY_COUNT = 12;

	public const int PING_TIME_SECONDS = 300;

	private Timer pingTimer;

	private object timerLock = new object();

	private Dictionary<string, UsagePoolClientPing> Clients = new Dictionary<string, UsagePoolClientPing>();

	private Dictionary<Guid, UsagePoolClientPing_ModelHandle> ModelHandles = new Dictionary<Guid, UsagePoolClientPing_ModelHandle>();

	private Dictionary<Guid, UsagePoolClientPing_ConnectionHandle> ConnectionHandles = new Dictionary<Guid, UsagePoolClientPing_ConnectionHandle>();

	public UsageReportingClient GetClient(string SiteUrl)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::UsagePool GetClient");
		bool flag = false;
		UsagePoolClientPing usagePoolClientPing = null;
		if (Clients.Count == 0)
		{
			flag = true;
		}
		if ((usagePoolClientPing = ClientAt(SiteUrl)) == null)
		{
			usagePoolClientPing = new UsagePoolClientPing(SiteUrl);
			usagePoolClientPing.Client.ModelHandleRetrieved += Client_ModelHandleRetrieved;
			usagePoolClientPing.Client.ConnectionHandleRetrieved += Client_ConnectionHandleRetrieved;
			usagePoolClientPing.Status = UsagePoolClientPing.ClientAvailability.Disconnected;
			lock (timerLock)
			{
				Clients.Add(SiteUrl, usagePoolClientPing);
			}
		}
		lock (timerLock)
		{
			usagePoolClientPing.InactivityCount = 0;
		}
		if (flag)
		{
			lock (timerLock)
			{
				if (pingTimer == null)
				{
					pingTimer = new Timer(300000.0);
					pingTimer.Elapsed += pingTimer_Elapsed;
					pingTimer.Start();
				}
			}
		}
		if (usagePoolClientPing.Status == UsagePoolClientPing.ClientAvailability.Disconnected)
		{
			lock (timerLock)
			{
				if (usagePoolClientPing.Client.Ping())
				{
					usagePoolClientPing.Status = UsagePoolClientPing.ClientAvailability.Available;
				}
				else
				{
					usagePoolClientPing.Status = UsagePoolClientPing.ClientAvailability.Unavailable;
				}
			}
			return null;
		}
		if (usagePoolClientPing.Status == UsagePoolClientPing.ClientAvailability.Unavailable)
		{
			return null;
		}
		return usagePoolClientPing.Client;
	}

	public UsageReportingClient GetClientByModel(Guid ModelHandle)
	{
		if (ModelHandles.Count == 0 || !ModelHandles.ContainsKey(ModelHandle))
		{
			return null;
		}
		UsagePoolClientPing_ModelHandle usagePoolClientPing_ModelHandle = ModelHandles[ModelHandle];
		lock (timerLock)
		{
			usagePoolClientPing_ModelHandle.InactivityCount = 0;
			usagePoolClientPing_ModelHandle.Connection.InactivityCount = 0;
		}
		return usagePoolClientPing_ModelHandle.Connection.Client;
	}

	public List<UsageReportingClient> GetClientsByServerName(string ServerName)
	{
		if (Clients.Count == 0)
		{
			return null;
		}
		List<KeyValuePair<string, UsagePoolClientPing>> list = Clients.Where((KeyValuePair<string, UsagePoolClientPing> c) => c.Value.ServerNames.Contains(ServerName)).ToList();
		lock (timerLock)
		{
			foreach (KeyValuePair<string, UsagePoolClientPing> item in list)
			{
				item.Value.InactivityCount = 0;
			}
		}
		return list.Select((KeyValuePair<string, UsagePoolClientPing> rc) => rc.Value.Client).ToList();
	}

	public UsageReportingClient GetClientByConnection(Guid ConnectionHandle)
	{
		if (ConnectionHandles.Count == 0 || !ConnectionHandles.ContainsKey(ConnectionHandle))
		{
			return null;
		}
		UsagePoolClientPing_ConnectionHandle usagePoolClientPing_ConnectionHandle = ConnectionHandles[ConnectionHandle];
		lock (timerLock)
		{
			usagePoolClientPing_ConnectionHandle.InactivityCount = 0;
			usagePoolClientPing_ConnectionHandle.ModelHandle.InactivityCount = 0;
			usagePoolClientPing_ConnectionHandle.ModelHandle.Connection.InactivityCount = 0;
		}
		return usagePoolClientPing_ConnectionHandle.ModelHandle.Connection.Client;
	}

	internal void ResetCerts()
	{
		foreach (KeyValuePair<string, UsagePoolClientPing> client in Clients)
		{
			client.Value.Client.ResetCert();
		}
	}

	private UsagePoolClientPing ClientAt(string SiteUrl)
	{
		IEnumerable<UsagePoolClientPing> source = from c in Clients
			where c.Key.Equals(SiteUrl, StringComparison.OrdinalIgnoreCase)
			select c.Value;
		if (source.Count() == 0)
		{
			return null;
		}
		return source.First();
	}

	private void Client_ModelHandleRetrieved(object sender, ModelHandleRetrievedEventArgs e)
	{
		UsagePoolClientPing usagePoolClientPing = ClientAt(e.SiteUrl);
		if (usagePoolClientPing != null)
		{
			UsagePoolClientPing_ModelHandle usagePoolClientPing_ModelHandle = new UsagePoolClientPing_ModelHandle(e.ModelHandle, usagePoolClientPing);
			lock (timerLock)
			{
				ModelHandles.Add(e.ModelHandle, usagePoolClientPing_ModelHandle);
				usagePoolClientPing.ModelHandles.Add(usagePoolClientPing_ModelHandle);
			}
		}
	}

	private void Client_ConnectionHandleRetrieved(object sender, ConnectionHandleRetrievedEventArgs e)
	{
		UsagePoolClientPing usagePoolClientPing = ClientAt(e.SiteUrl);
		if (usagePoolClientPing == null)
		{
			return;
		}
		UsagePoolClientPing_ModelHandle usagePoolClientPing_ModelHandle = ModelHandles[e.ModelHandle];
		if (usagePoolClientPing_ModelHandle != null)
		{
			UsagePoolClientPing_ConnectionHandle usagePoolClientPing_ConnectionHandle = new UsagePoolClientPing_ConnectionHandle(e.ConnectionHandle, ModelHandles[e.ModelHandle]);
			lock (timerLock)
			{
				ConnectionHandles.Add(e.ConnectionHandle, usagePoolClientPing_ConnectionHandle);
				usagePoolClientPing_ModelHandle.ConnectionHandles.Add(usagePoolClientPing_ConnectionHandle);
			}
		}
	}

	private void pingTimer_Elapsed(object sender, ElapsedEventArgs e)
	{
		List<string> list = new List<string>();
		lock (timerLock)
		{
			pingTimer.Stop();
			foreach (KeyValuePair<string, UsagePoolClientPing> client in Clients)
			{
				if (client.Value.Status == UsagePoolClientPing.ClientAvailability.Available)
				{
					if (client.Value.InactivityCount > 12)
					{
						client.Value.Status = UsagePoolClientPing.ClientAvailability.Disconnected;
						continue;
					}
					if (client.Value.Client.Ping())
					{
						client.Value.InactivityCount++;
						continue;
					}
					client.Value.Status = UsagePoolClientPing.ClientAvailability.Unavailable;
					client.Value.InactivityCount = 0;
				}
				else if (client.Value.Status == UsagePoolClientPing.ClientAvailability.Disconnected)
				{
					if (client.Value.InactivityCount > 12)
					{
						list.Add(client.Key);
					}
					else
					{
						client.Value.InactivityCount++;
					}
				}
				else if (client.Value.Status == UsagePoolClientPing.ClientAvailability.Unavailable && client.Value.InactivityCount > 12)
				{
					list.Add(client.Key);
				}
			}
			List<Guid> modelHandles;
			List<Guid> connectionHandles;
			foreach (string item in list)
			{
				UsagePoolClientPing usagePoolClientPing = ClientAt(item);
				usagePoolClientPing.Clear(out modelHandles, out connectionHandles);
				foreach (Guid item2 in modelHandles)
				{
					ModelHandles.Remove(item2);
				}
				foreach (Guid item3 in connectionHandles)
				{
					ConnectionHandles.Remove(item3);
				}
				Clients.Remove(item);
			}
			modelHandles = new List<Guid>();
			connectionHandles = new List<Guid>();
			foreach (KeyValuePair<string, UsagePoolClientPing> client2 in Clients)
			{
				foreach (UsagePoolClientPing_ModelHandle modelHandle in client2.Value.ModelHandles)
				{
					if (modelHandle.InactivityCount > 12)
					{
						modelHandles.Add(modelHandle.ModelHandle);
					}
					else
					{
						modelHandle.InactivityCount++;
					}
				}
				foreach (Guid item4 in modelHandles)
				{
					UsagePoolClientPing_ModelHandle usagePoolClientPing_ModelHandle = ModelHandles[item4];
					usagePoolClientPing_ModelHandle.Clear(out connectionHandles);
					foreach (Guid item5 in connectionHandles)
					{
						ConnectionHandles.Remove(item5);
					}
					ModelHandles.Remove(item4);
				}
			}
			modelHandles = new List<Guid>();
			connectionHandles = new List<Guid>();
			foreach (KeyValuePair<Guid, UsagePoolClientPing_ModelHandle> modelHandle2 in ModelHandles)
			{
				foreach (UsagePoolClientPing_ConnectionHandle connectionHandle in modelHandle2.Value.ConnectionHandles)
				{
					if (connectionHandle.InactivityCount > 12)
					{
						connectionHandles.Add(connectionHandle.ConnectionHandle);
					}
					else
					{
						connectionHandle.InactivityCount++;
					}
				}
				foreach (Guid item6 in connectionHandles)
				{
					UsagePoolClientPing_ConnectionHandle usagePoolClientPing_ConnectionHandle = ConnectionHandles[item6];
					usagePoolClientPing_ConnectionHandle.Clear();
					ConnectionHandles.Remove(item6);
				}
			}
			if (Clients.Count > 0)
			{
				pingTimer.Start();
			}
			else
			{
				pingTimer = null;
			}
		}
	}
}
