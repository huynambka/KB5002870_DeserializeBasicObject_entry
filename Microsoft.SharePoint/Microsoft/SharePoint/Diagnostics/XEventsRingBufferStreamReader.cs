using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BD4 RID: 11220
	internal sealed class XEventsRingBufferStreamReader
	{
		// Token: 0x17008A3C RID: 35388
		// (get) Token: 0x0601B211 RID: 111121 RVA: 0x00955D15 File Offset: 0x00953F15
		internal XmlReader Reader
		{
			get
			{
				return this.m_Reader;
			}
		}

		// Token: 0x0601B212 RID: 111122 RVA: 0x00955D1D File Offset: 0x00953F1D
		public XEventsRingBufferStreamReader(XmlReader reader, Version sqlServerVersion)
		{
			this.m_Reader = reader;
			this.m_Factory = ((sqlServerVersion.Major >= 11) ? new SqlDenaliEventFactory() : new SqlEventFactory());
		}

		// Token: 0x0601B213 RID: 111123 RVA: 0x00955D48 File Offset: 0x00953F48
		public IEnumerable<SqlExtendedEvent> GetEvents()
		{
			List<SqlExtendedEvent> list = new List<SqlExtendedEvent>();
			while (this.Reader.Read())
			{
				if (this.Reader.IsStartElement("event"))
				{
					SqlExtendedEvent sqlExtendedEvent = this.ReadEvent();
					if (sqlExtendedEvent != null)
					{
						list.Add(sqlExtendedEvent);
					}
				}
				else if (this.Reader.IsStartElement("RingBufferTarget"))
				{
					string attribute = this.Reader.GetAttribute("eventsPerSec");
					string attribute2 = this.Reader.GetAttribute("processingTime");
					string attribute3 = this.Reader.GetAttribute("totalEventsProcessed");
					string attribute4 = this.Reader.GetAttribute("eventCount");
					string attribute5 = this.Reader.GetAttribute("droppedCount");
					string attribute6 = this.Reader.GetAttribute("memoryUsed");
					ULS.SendTraceTag(1079265U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, XEventsRingBufferStreamReader.SUMMARYTEXT, new object[]
					{
						(attribute == null) ? string.Empty : attribute,
						(attribute2 == null) ? string.Empty : attribute2,
						(attribute3 == null) ? string.Empty : attribute3,
						(attribute4 == null) ? string.Empty : attribute4,
						(attribute5 == null) ? string.Empty : attribute5,
						(attribute6 == null) ? string.Empty : attribute6
					});
				}
			}
			return list;
		}

		// Token: 0x0601B214 RID: 111124 RVA: 0x00955EB0 File Offset: 0x009540B0
		private SqlExtendedEvent ReadEvent()
		{
			if (this.Reader.HasAttributes)
			{
				string text = null;
				string text2 = null;
				DateTime dateTime = new DateTime(0L, DateTimeKind.Utc);
				text = this.Reader.GetAttribute("name");
				text2 = this.Reader.GetAttribute("package");
				string attribute = this.Reader.GetAttribute("timestamp");
				if (string.IsNullOrEmpty(attribute))
				{
					ULS.SendTraceTag(295969U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Cannot get Timestamp for event {0}.{1}", new object[]
					{
						(text2 == null) ? string.Empty : text2,
						(text == null) ? string.Empty : text
					});
				}
				else
				{
					try
					{
						dateTime = DateTime.Parse(attribute, CultureInfo.InvariantCulture);
					}
					catch (FormatException ex)
					{
						ULS.SendTraceTag(295970U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Format is wrong for DateTime value {0}. Error {1} ", new object[] { attribute, ex.Message });
					}
				}
				if (text != null && text2 != null)
				{
					ULS.SendTraceTag(2433047U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Parsing Event {0}.{1} ", new object[] { text2, text });
					SqlExtendedEvent sqlExtendedEvent = this.m_Factory.CreateEvent(text, text2);
					sqlExtendedEvent.TimeStampUtc = dateTime;
					this.ProcessActionOrData(sqlExtendedEvent);
					return sqlExtendedEvent;
				}
			}
			return null;
		}

		// Token: 0x0601B215 RID: 111125 RVA: 0x00955FFC File Offset: 0x009541FC
		private void ProcessActionOrData(SqlExtendedEvent evt)
		{
			int num = 0;
			while (this.Reader.Read())
			{
				if (!this.Reader.IsStartElement("data"))
				{
					goto IL_00C6;
				}
				this.Reader.GetAttribute("name");
				if (this.Reader.ReadToDescendant("type"))
				{
					this.Reader.GetAttribute("package");
					if (this.Reader.ReadToFollowing("value"))
					{
						string text = this.Reader.ReadString();
						try
						{
							evt.SetData(num++, text);
							goto IL_016B;
						}
						catch (FormatException ex)
						{
							ULS.SendTraceTag(295971U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Format is wrong for value {0} on column {1}. Error {2}", new object[]
							{
								text,
								num - 1,
								ex.Message
							});
							goto IL_016B;
						}
						goto IL_00C6;
					}
				}
				IL_016B:
				if (this.Reader.NodeType == XmlNodeType.EndElement && this.Reader.Name == "event")
				{
					return;
				}
				continue;
				IL_00C6:
				if (!this.Reader.IsStartElement("action"))
				{
					goto IL_016B;
				}
				string attribute = this.Reader.GetAttribute("name");
				string attribute2 = this.Reader.GetAttribute("package");
				if (this.Reader.ReadToDescendant("value"))
				{
					string text2 = this.Reader.ReadString();
					try
					{
						evt.SetAction(attribute2, attribute, text2);
					}
					catch (FormatException ex2)
					{
						ULS.SendTraceTag(296000U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Format is wrong for value {0} on column {1}. Error {2}", new object[]
						{
							text2,
							num - 1,
							ex2.Message
						});
					}
					goto IL_016B;
				}
				goto IL_016B;
			}
		}

		// Token: 0x04011E30 RID: 73264
		private SqlEventFactory m_Factory;

		// Token: 0x04011E31 RID: 73265
		private XmlReader m_Reader;

		// Token: 0x04011E32 RID: 73266
		private static string SUMMARYTEXT = "Sql Ring buffer status eventsPerSec = {0},processingTime={1},totalEventsProcessed={2},eventCount={3},droppedCount={4},memoryUsed={5}";
	}
}
