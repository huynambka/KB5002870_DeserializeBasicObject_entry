using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BD1 RID: 11217
	internal sealed class XEventsSession
	{
		// Token: 0x17008A36 RID: 35382
		// (get) Token: 0x0601B1F7 RID: 111095 RVA: 0x00955490 File Offset: 0x00953690
		// (set) Token: 0x0601B1F8 RID: 111096 RVA: 0x00955498 File Offset: 0x00953698
		public SqlSession SqlSession { get; set; }

		// Token: 0x17008A37 RID: 35383
		// (get) Token: 0x0601B1F9 RID: 111097 RVA: 0x009554A1 File Offset: 0x009536A1
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17008A38 RID: 35384
		// (get) Token: 0x0601B1FA RID: 111098 RVA: 0x009554A9 File Offset: 0x009536A9
		// (set) Token: 0x0601B1FB RID: 111099 RVA: 0x009554B1 File Offset: 0x009536B1
		public bool HasStarted { get; private set; }

		// Token: 0x17008A39 RID: 35385
		// (get) Token: 0x0601B1FC RID: 111100 RVA: 0x009554BA File Offset: 0x009536BA
		// (set) Token: 0x0601B1FD RID: 111101 RVA: 0x009554C2 File Offset: 0x009536C2
		public int BufferSizeInMB { get; set; }

		// Token: 0x17008A3A RID: 35386
		// (get) Token: 0x0601B1FE RID: 111102 RVA: 0x009554CB File Offset: 0x009536CB
		// (set) Token: 0x0601B1FF RID: 111103 RVA: 0x009554D3 File Offset: 0x009536D3
		public bool TrackCausality { get; set; }

		// Token: 0x17008A3B RID: 35387
		// (get) Token: 0x0601B200 RID: 111104 RVA: 0x009554DC File Offset: 0x009536DC
		// (set) Token: 0x0601B201 RID: 111105 RVA: 0x009554E4 File Offset: 0x009536E4
		public Version SqlServerVersion { get; set; }

		// Token: 0x0601B202 RID: 111106 RVA: 0x009554F0 File Offset: 0x009536F0
		public XEventsSession(string name, string connectionString, Version sqlVersion)
		{
			this.m_Name = name;
			this.SqlSession = new SqlSession(connectionString, null);
			this.RingBufferSelectText = "";
			if (this.SqlSession.IsSqlAzure)
			{
				this.RingBufferSelectText = string.Format(CultureInfo.InvariantCulture, "SELECT t.target_data FROM sys.dm_xe_database_sessions s \r\n                    INNER JOIN sys.dm_xe_database_session_targets t ON s.address = t.event_session_address WHERE s.name = @SessionName;\r\n                    ALTER EVENT SESSION {0} ON DATABASE STATE=STOP;\r\n                    ALTER EVENT SESSION {0} ON DATABASE STATE=START", new object[] { this.m_Name });
			}
			else
			{
				this.RingBufferSelectText = string.Format(CultureInfo.InvariantCulture, "SELECT t.target_data FROM sys.dm_xe_sessions s \r\n                    INNER JOIN sys.dm_xe_session_targets t ON s.address = t.event_session_address WHERE s.name = @SessionName;\r\n                    ALTER EVENT SESSION {0} ON SERVER STATE=STOP;\r\n                    ALTER EVENT SESSION {0} ON SERVER STATE=START", new object[] { this.m_Name });
			}
			if (this.SqlSession.IsSqlAzure)
			{
				this.BufferSizeInMB = 8;
			}
			else
			{
				this.BufferSizeInMB = 48;
			}
			this.TrackCausality = true;
			if (XEventsSession.s_XmlReaderSettings == null)
			{
				XEventsSession.s_XmlReaderSettings = new XmlReaderSettings();
				XEventsSession.s_XmlReaderSettings.ValidationType = ValidationType.None;
				XEventsSession.s_XmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
				XEventsSession.s_XmlReaderSettings.XmlResolver = null;
			}
			this.SqlServerVersion = sqlVersion;
		}

		// Token: 0x0601B203 RID: 111107 RVA: 0x009555F4 File Offset: 0x009537F4
		public void RegisterListener<T>(Action<T> action) where T : SqlExtendedEvent
		{
			RuntimeTypeHandle typeHandle = typeof(T).TypeHandle;
			if (!this.m_ListenedEvents.ContainsKey(typeHandle))
			{
				this.m_ListenedEvents.Add(typeHandle, new XEventsSession.EventHandler<T>(action));
				return;
			}
			throw new InvalidOperationException("Delegate has already been added");
		}

		// Token: 0x0601B204 RID: 111108 RVA: 0x0095563C File Offset: 0x0095383C
		public void RegisterEvent(SqlExtendedEvent e)
		{
			string text = e.EventName.ToUpperInvariant();
			if (!this.m_RegisteredEvents.ContainsKey(text))
			{
				this.m_RegisteredEvents.Add(text, e);
			}
		}

		// Token: 0x0601B205 RID: 111109 RVA: 0x00955670 File Offset: 0x00953870
		public void RegisterEvent(IEnumerable<SqlExtendedEvent> events)
		{
			foreach (SqlExtendedEvent sqlExtendedEvent in events)
			{
				this.RegisterEvent(sqlExtendedEvent);
			}
		}

		// Token: 0x0601B206 RID: 111110 RVA: 0x009556B8 File Offset: 0x009538B8
		public void UnRegisterEvent(SqlExtendedEvent e)
		{
			string text = e.EventName.ToUpperInvariant();
			if (this.m_RegisteredEvents.ContainsKey(text))
			{
				this.m_RegisteredEvents.Remove(text);
			}
		}

		// Token: 0x0601B207 RID: 111111 RVA: 0x009556EC File Offset: 0x009538EC
		public void Start()
		{
			this.EnsureSessionExist();
			string text;
			if (this.SqlSession.IsSqlAzure)
			{
				text = string.Format(CultureInfo.InvariantCulture, "ALTER EVENT SESSION {0} ON DATABASE STATE = START", new object[] { this.m_Name });
			}
			else
			{
				text = string.Format(CultureInfo.InvariantCulture, "ALTER EVENT SESSION {0} ON SERVER STATE = START", new object[] { this.m_Name });
			}
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			this.HasStarted = true;
		}

		// Token: 0x0601B208 RID: 111112 RVA: 0x00955790 File Offset: 0x00953990
		public void Stop()
		{
			if (!this.HasStarted)
			{
				return;
			}
			string text;
			if (this.SqlSession.IsSqlAzure)
			{
				text = string.Format(CultureInfo.InvariantCulture, "IF EXISTS(SELECT 1 FROM sys.dm_xe_database_sessions WHERE name=@SessionName) ALTER EVENT SESSION {0} ON DATABASE STATE = STOP", new object[] { this.m_Name });
			}
			else
			{
				text = string.Format(CultureInfo.InvariantCulture, "IF EXISTS(SELECT 1 FROM sys.dm_xe_sessions WHERE name=@SessionName) ALTER EVENT SESSION {0} ON SERVER STATE = STOP", new object[] { this.m_Name });
			}
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.Parameters.Add(new SqlParameter("@SessionName", SqlDbType.NVarChar, 255)).Value = this.m_Name;
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			this.HasStarted = false;
		}

		// Token: 0x0601B209 RID: 111113 RVA: 0x00955858 File Offset: 0x00953A58
		public XmlReader ReadRingBuffer()
		{
			XmlReader xmlReader = null;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = this.RingBufferSelectText;
				sqlCommand.Parameters.Add("@SessionName", SqlDbType.NVarChar, 256).Value = this.Name;
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						xmlReader = XmlReader.Create(new StringReader(@string), XEventsSession.s_XmlReaderSettings);
					}
					else
					{
						xmlReader = XmlReader.Create(new StringReader(string.Empty), XEventsSession.s_XmlReaderSettings);
						ULS.SendTraceTag(1079264U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed to retrieve the buffer. Session Name: {0}", new object[] { this.Name });
					}
				}
			}
			return xmlReader;
		}

		// Token: 0x0601B20A RID: 111114 RVA: 0x00955940 File Offset: 0x00953B40
		public void UpdatePredicate(string predicate)
		{
			foreach (KeyValuePair<string, SqlExtendedEvent> keyValuePair in this.m_RegisteredEvents)
			{
				keyValuePair.Value.Predicate = predicate;
			}
		}

		// Token: 0x0601B20B RID: 111115 RVA: 0x0095599C File Offset: 0x00953B9C
		public void ProcessData()
		{
			using (XmlReader xmlReader = this.ReadRingBuffer())
			{
				XEventsRingBufferStreamReader xeventsRingBufferStreamReader = new XEventsRingBufferStreamReader(xmlReader, this.SqlServerVersion);
				List<SqlExtendedEvent> list = new List<SqlExtendedEvent>(xeventsRingBufferStreamReader.GetEvents());
				ULS.SendTraceTag(295968U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "{0} events were read from the Ring buffer", new object[] { list.Count });
				foreach (SqlExtendedEvent sqlExtendedEvent in list)
				{
					XEventsSession.IEventHandler<SqlExtendedEvent> eventHandler;
					if (this.m_ListenedEvents.TryGetValue(sqlExtendedEvent.GetType().TypeHandle, out eventHandler))
					{
						eventHandler.Execute(sqlExtendedEvent);
					}
					if (this.m_ListenedEvents.TryGetValue(typeof(SqlExtendedEvent).TypeHandle, out eventHandler))
					{
						eventHandler.Execute(sqlExtendedEvent);
					}
				}
			}
		}

		// Token: 0x0601B20C RID: 111116 RVA: 0x00955A94 File Offset: 0x00953C94
		private void EnsureSessionExist()
		{
			string text;
			if (this.SqlSession.IsSqlAzure)
			{
				text = string.Format(CultureInfo.InvariantCulture, " IF EXISTS(SELECT * FROM sys.database_event_sessions WHERE name=@SessionName) \r\n                            DROP EVENT SESSION {0} ON DATABASE", new object[] { this.m_Name });
			}
			else
			{
				text = string.Format(CultureInfo.InvariantCulture, " IF EXISTS(SELECT * FROM sys.server_event_sessions WHERE name=@SessionName) \r\n                            DROP EVENT SESSION {0} ON SERVER", new object[] { this.m_Name });
			}
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.Parameters.Add(new SqlParameter("@SessionName", SqlDbType.NVarChar, 255)).Value = this.m_Name;
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			this.CreateSession();
		}

		// Token: 0x0601B20D RID: 111117 RVA: 0x00955B58 File Offset: 0x00953D58
		private void CreateSession()
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (this.SqlSession.IsSqlAzure)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " CREATE EVENT SESSION {0} ON DATABASE {1}", new object[]
				{
					this.m_Name,
					Environment.NewLine
				}));
			}
			else
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " CREATE EVENT SESSION {0} ON SERVER {1}", new object[]
				{
					this.m_Name,
					Environment.NewLine
				}));
			}
			foreach (SqlExtendedEvent sqlExtendedEvent in this.m_RegisteredEvents.Values)
			{
				stringBuilder.Append(sqlExtendedEvent.CreateAddEventSql());
				stringBuilder.Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " ADD TARGET package0.ring_buffer (set max_memory={0})\r\n                with (MAX_MEMORY={1}mb,TRACK_CAUSALITY={2},MAX_DISPATCH_LATENCY = 1 SECONDS)", new object[]
			{
				this.BufferSizeInMB * 1024,
				this.BufferSizeInMB * 2,
				this.TrackCausality ? "On" : "Off"
			}));
			using (SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString()))
			{
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x04011E25 RID: 73253
		private static XmlReaderSettings s_XmlReaderSettings;

		// Token: 0x04011E26 RID: 73254
		private string RingBufferSelectText;

		// Token: 0x04011E27 RID: 73255
		private string m_Name;

		// Token: 0x04011E28 RID: 73256
		private Dictionary<string, SqlExtendedEvent> m_RegisteredEvents = new Dictionary<string, SqlExtendedEvent>();

		// Token: 0x04011E29 RID: 73257
		private Dictionary<RuntimeTypeHandle, XEventsSession.IEventHandler<SqlExtendedEvent>> m_ListenedEvents = new Dictionary<RuntimeTypeHandle, XEventsSession.IEventHandler<SqlExtendedEvent>>();

		// Token: 0x02002BD2 RID: 11218
		private interface IEventHandler<out T> where T : SqlExtendedEvent
		{
			// Token: 0x0601B20E RID: 111118
			void Execute(SqlExtendedEvent evt);
		}

		// Token: 0x02002BD3 RID: 11219
		private class EventHandler<T> : XEventsSession.IEventHandler<T> where T : SqlExtendedEvent
		{
			// Token: 0x0601B20F RID: 111119 RVA: 0x00955CE0 File Offset: 0x00953EE0
			public EventHandler(Action<T> action)
			{
				this.m_Action = action;
			}

			// Token: 0x0601B210 RID: 111120 RVA: 0x00955CF0 File Offset: 0x00953EF0
			public void Execute(SqlExtendedEvent evt)
			{
				T t = evt as T;
				this.m_Action(t);
			}

			// Token: 0x04011E2F RID: 73263
			private Action<T> m_Action;
		}
	}
}
