using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class XEventsSession
{
	private interface IEventHandler<out T> where T : SqlExtendedEvent
	{
		void Execute(SqlExtendedEvent evt);
	}

	private class EventHandler<T> : IEventHandler<T> where T : SqlExtendedEvent
	{
		private Action<T> m_Action;

		public EventHandler(Action<T> action)
		{
			m_Action = action;
		}

		public void Execute(SqlExtendedEvent evt)
		{
			T obj = evt as T;
			m_Action(obj);
		}
	}

	private static XmlReaderSettings s_XmlReaderSettings;

	private string RingBufferSelectText;

	private string m_Name;

	private Dictionary<string, SqlExtendedEvent> m_RegisteredEvents = new Dictionary<string, SqlExtendedEvent>();

	private Dictionary<RuntimeTypeHandle, IEventHandler<SqlExtendedEvent>> m_ListenedEvents = new Dictionary<RuntimeTypeHandle, IEventHandler<SqlExtendedEvent>>();

	public SqlSession SqlSession { get; set; }

	public string Name => m_Name;

	public bool HasStarted { get; private set; }

	public int BufferSizeInMB { get; set; }

	public bool TrackCausality { get; set; }

	public Version SqlServerVersion { get; set; }

	public XEventsSession(string name, string connectionString, Version sqlVersion)
	{
		m_Name = name;
		SqlSession = new SqlSession(connectionString);
		RingBufferSelectText = "";
		if (SqlSession.IsSqlAzure)
		{
			RingBufferSelectText = string.Format(CultureInfo.InvariantCulture, "SELECT t.target_data FROM sys.dm_xe_database_sessions s \r\n                    INNER JOIN sys.dm_xe_database_session_targets t ON s.address = t.event_session_address WHERE s.name = @SessionName;\r\n                    ALTER EVENT SESSION {0} ON DATABASE STATE=STOP;\r\n                    ALTER EVENT SESSION {0} ON DATABASE STATE=START", new object[1] { m_Name });
		}
		else
		{
			RingBufferSelectText = string.Format(CultureInfo.InvariantCulture, "SELECT t.target_data FROM sys.dm_xe_sessions s \r\n                    INNER JOIN sys.dm_xe_session_targets t ON s.address = t.event_session_address WHERE s.name = @SessionName;\r\n                    ALTER EVENT SESSION {0} ON SERVER STATE=STOP;\r\n                    ALTER EVENT SESSION {0} ON SERVER STATE=START", new object[1] { m_Name });
		}
		if (SqlSession.IsSqlAzure)
		{
			BufferSizeInMB = 8;
		}
		else
		{
			BufferSizeInMB = 48;
		}
		TrackCausality = true;
		if (s_XmlReaderSettings == null)
		{
			s_XmlReaderSettings = new XmlReaderSettings();
			s_XmlReaderSettings.ValidationType = ValidationType.None;
			s_XmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			s_XmlReaderSettings.XmlResolver = null;
		}
		SqlServerVersion = sqlVersion;
	}

	public void RegisterListener<T>(Action<T> action) where T : SqlExtendedEvent
	{
		RuntimeTypeHandle typeHandle = typeof(T).TypeHandle;
		if (!m_ListenedEvents.ContainsKey(typeHandle))
		{
			m_ListenedEvents.Add(typeHandle, new EventHandler<T>(action));
			return;
		}
		throw new InvalidOperationException("Delegate has already been added");
	}

	public void RegisterEvent(SqlExtendedEvent e)
	{
		string key = e.EventName.ToUpperInvariant();
		if (!m_RegisteredEvents.ContainsKey(key))
		{
			m_RegisteredEvents.Add(key, e);
		}
	}

	public void RegisterEvent(IEnumerable<SqlExtendedEvent> events)
	{
		foreach (SqlExtendedEvent @event in events)
		{
			RegisterEvent(@event);
		}
	}

	public void UnRegisterEvent(SqlExtendedEvent e)
	{
		string key = e.EventName.ToUpperInvariant();
		if (m_RegisteredEvents.ContainsKey(key))
		{
			m_RegisteredEvents.Remove(key);
		}
	}

	public void Start()
	{
		EnsureSessionExist();
		string text = "";
		text = ((!SqlSession.IsSqlAzure) ? string.Format(CultureInfo.InvariantCulture, "ALTER EVENT SESSION {0} ON SERVER STATE = START", new object[1] { m_Name }) : string.Format(CultureInfo.InvariantCulture, "ALTER EVENT SESSION {0} ON DATABASE STATE = START", new object[1] { m_Name }));
		using (SqlCommand command = new SqlCommand(text))
		{
			SqlSession.ExecuteNonQuery(command);
		}
		HasStarted = true;
	}

	public void Stop()
	{
		if (HasStarted)
		{
			string cmdText = ((!SqlSession.IsSqlAzure) ? string.Format(CultureInfo.InvariantCulture, "IF EXISTS(SELECT 1 FROM sys.dm_xe_sessions WHERE name=@SessionName) ALTER EVENT SESSION {0} ON SERVER STATE = STOP", new object[1] { m_Name }) : string.Format(CultureInfo.InvariantCulture, "IF EXISTS(SELECT 1 FROM sys.dm_xe_database_sessions WHERE name=@SessionName) ALTER EVENT SESSION {0} ON DATABASE STATE = STOP", new object[1] { m_Name }));
			using (SqlCommand sqlCommand = new SqlCommand(cmdText))
			{
				sqlCommand.Parameters.Add(new SqlParameter("@SessionName", SqlDbType.NVarChar, 255)).Value = m_Name;
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
			HasStarted = false;
		}
	}

	public XmlReader ReadRingBuffer()
	{
		XmlReader result = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandText = RingBufferSelectText;
			sqlCommand.Parameters.Add("@SessionName", SqlDbType.NVarChar, 256).Value = Name;
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				string s = sqlDataReader.GetString(0);
				result = XmlReader.Create(new StringReader(s), s_XmlReaderSettings);
			}
			else
			{
				result = XmlReader.Create(new StringReader(string.Empty), s_XmlReaderSettings);
				ULS.SendTraceTag(1079264u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed to retrieve the buffer. Session Name: {0}", Name);
			}
		}
		return result;
	}

	public void UpdatePredicate(string predicate)
	{
		foreach (KeyValuePair<string, SqlExtendedEvent> registeredEvent in m_RegisteredEvents)
		{
			registeredEvent.Value.Predicate = predicate;
		}
	}

	public void ProcessData()
	{
		using XmlReader reader = ReadRingBuffer();
		XEventsRingBufferStreamReader xEventsRingBufferStreamReader = new XEventsRingBufferStreamReader(reader, SqlServerVersion);
		List<SqlExtendedEvent> list = new List<SqlExtendedEvent>(xEventsRingBufferStreamReader.GetEvents());
		ULS.SendTraceTag(295968u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "{0} events were read from the Ring buffer", list.Count);
		foreach (SqlExtendedEvent item in list)
		{
			if (m_ListenedEvents.TryGetValue(item.GetType().TypeHandle, out var value))
			{
				value.Execute(item);
			}
			if (m_ListenedEvents.TryGetValue(typeof(SqlExtendedEvent).TypeHandle, out value))
			{
				value.Execute(item);
			}
		}
	}

	private void EnsureSessionExist()
	{
		string text = "";
		text = ((!SqlSession.IsSqlAzure) ? string.Format(CultureInfo.InvariantCulture, " IF EXISTS(SELECT * FROM sys.server_event_sessions WHERE name=@SessionName) \r\n                            DROP EVENT SESSION {0} ON SERVER", new object[1] { m_Name }) : string.Format(CultureInfo.InvariantCulture, " IF EXISTS(SELECT * FROM sys.database_event_sessions WHERE name=@SessionName) \r\n                            DROP EVENT SESSION {0} ON DATABASE", new object[1] { m_Name }));
		using (SqlCommand sqlCommand = new SqlCommand(text))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@SessionName", SqlDbType.NVarChar, 255)).Value = m_Name;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		CreateSession();
	}

	private void CreateSession()
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		if (SqlSession.IsSqlAzure)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " CREATE EVENT SESSION {0} ON DATABASE {1}", new object[2]
			{
				m_Name,
				Environment.NewLine
			}));
		}
		else
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " CREATE EVENT SESSION {0} ON SERVER {1}", new object[2]
			{
				m_Name,
				Environment.NewLine
			}));
		}
		foreach (SqlExtendedEvent value in m_RegisteredEvents.Values)
		{
			stringBuilder.Append(value.CreateAddEventSql());
			stringBuilder.Append(",");
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " ADD TARGET package0.ring_buffer (set max_memory={0})\r\n                with (MAX_MEMORY={1}mb,TRACK_CAUSALITY={2},MAX_DISPATCH_LATENCY = 1 SECONDS)", new object[3]
		{
			BufferSizeInMB * 1024,
			BufferSizeInMB * 2,
			TrackCausality ? "On" : "Off"
		}));
		using SqlCommand command = new SqlCommand(stringBuilder.ToString());
		SqlSession.ExecuteNonQuery(command);
	}
}
