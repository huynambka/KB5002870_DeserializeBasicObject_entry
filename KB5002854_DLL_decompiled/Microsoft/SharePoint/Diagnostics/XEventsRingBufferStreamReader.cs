using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class XEventsRingBufferStreamReader
{
	private SqlEventFactory m_Factory;

	private XmlReader m_Reader;

	private static string SUMMARYTEXT = "Sql Ring buffer status eventsPerSec = {0},processingTime={1},totalEventsProcessed={2},eventCount={3},droppedCount={4},memoryUsed={5}";

	internal XmlReader Reader => m_Reader;

	public XEventsRingBufferStreamReader(XmlReader reader, Version sqlServerVersion)
	{
		m_Reader = reader;
		m_Factory = ((sqlServerVersion.Major >= 11) ? new SqlDenaliEventFactory() : new SqlEventFactory());
	}

	public IEnumerable<SqlExtendedEvent> GetEvents()
	{
		List<SqlExtendedEvent> list = new List<SqlExtendedEvent>();
		while (Reader.Read())
		{
			if (Reader.IsStartElement("event"))
			{
				SqlExtendedEvent sqlExtendedEvent = ReadEvent();
				if (sqlExtendedEvent != null)
				{
					list.Add(sqlExtendedEvent);
				}
			}
			else if (Reader.IsStartElement("RingBufferTarget"))
			{
				string text2;
				string text3;
				string text4;
				string text5;
				string text = (text2 = (text3 = (text4 = (text5 = null))));
				string attribute = Reader.GetAttribute("eventsPerSec");
				text = Reader.GetAttribute("processingTime");
				text2 = Reader.GetAttribute("totalEventsProcessed");
				text3 = Reader.GetAttribute("eventCount");
				text4 = Reader.GetAttribute("droppedCount");
				text5 = Reader.GetAttribute("memoryUsed");
				ULS.SendTraceTag(1079265u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, SUMMARYTEXT, (attribute == null) ? string.Empty : attribute, (text == null) ? string.Empty : text, (text2 == null) ? string.Empty : text2, (text3 == null) ? string.Empty : text3, (text4 == null) ? string.Empty : text4, (text5 == null) ? string.Empty : text5);
			}
		}
		return list;
	}

	private SqlExtendedEvent ReadEvent()
	{
		if (Reader.HasAttributes)
		{
			string text = null;
			string text2 = null;
			DateTime timeStampUtc = new DateTime(0L, DateTimeKind.Utc);
			text = Reader.GetAttribute("name");
			text2 = Reader.GetAttribute("package");
			string attribute = Reader.GetAttribute("timestamp");
			if (string.IsNullOrEmpty(attribute))
			{
				ULS.SendTraceTag(295969u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Cannot get Timestamp for event {0}.{1}", (text2 == null) ? string.Empty : text2, (text == null) ? string.Empty : text);
			}
			else
			{
				try
				{
					timeStampUtc = DateTime.Parse(attribute, CultureInfo.InvariantCulture);
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(295970u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Format is wrong for DateTime value {0}. Error {1} ", attribute, ex.Message);
				}
			}
			if (text != null && text2 != null)
			{
				ULS.SendTraceTag(2433047u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Parsing Event {0}.{1} ", text2, text);
				SqlExtendedEvent sqlExtendedEvent = m_Factory.CreateEvent(text, text2);
				sqlExtendedEvent.TimeStampUtc = timeStampUtc;
				ProcessActionOrData(sqlExtendedEvent);
				return sqlExtendedEvent;
			}
		}
		return null;
	}

	private void ProcessActionOrData(SqlExtendedEvent evt)
	{
		int num = 0;
		while (Reader.Read())
		{
			if (Reader.IsStartElement("data"))
			{
				Reader.GetAttribute("name");
				if (Reader.ReadToDescendant("type"))
				{
					Reader.GetAttribute("package");
					if (Reader.ReadToFollowing("value"))
					{
						string text = Reader.ReadString();
						try
						{
							evt.SetData(num++, text);
						}
						catch (FormatException ex)
						{
							ULS.SendTraceTag(295971u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Format is wrong for value {0} on column {1}. Error {2}", text, num - 1, ex.Message);
						}
					}
				}
			}
			else if (Reader.IsStartElement("action"))
			{
				string attribute = Reader.GetAttribute("name");
				string attribute2 = Reader.GetAttribute("package");
				if (Reader.ReadToDescendant("value"))
				{
					string text2 = Reader.ReadString();
					try
					{
						evt.SetAction(attribute2, attribute, text2);
					}
					catch (FormatException ex2)
					{
						ULS.SendTraceTag(296000u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Format is wrong for value {0} on column {1}. Error {2}", text2, num - 1, ex2.Message);
					}
				}
			}
			if (Reader.NodeType == XmlNodeType.EndElement && Reader.Name == "event")
			{
				break;
			}
		}
	}
}
