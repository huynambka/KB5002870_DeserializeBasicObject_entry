using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Threading;
using System.Xml;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

internal class TraceEventsReader
{
	private class Lock
	{
	}

	private ITrace trace;

	private Server server;

	private Thread eventsReader;

	private AnalysisServicesClient analysisServicesClient;

	private XmlReader xmlReader;

	private TraceEventHandler eventHandler;

	private TraceStoppedEventHandler stopEventHandler;

	private bool stopping;

	private Lock lockForDisconnect = new Lock();

	private object connectionLock = new object();

	private bool connected;

	private bool disconnected;

	internal bool IsWorking => null != eventsReader;

	internal void Start(ITrace trace, TraceEventHandler eventHandler, TraceStoppedEventHandler stopEventHandler)
	{
		stopping = false;
		this.trace = trace;
		this.eventHandler = eventHandler;
		this.stopEventHandler = stopEventHandler;
		server = trace.Parent;
		eventsReader = new Thread(RetrieveEvents);
		eventsReader.Name = ((trace is SessionTrace) ? "AMO Session Trace" : ("AMO Trace [" + ((NamedComponent)(Trace)trace).Name + "]"));
		connected = false;
		disconnected = false;
		ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false);
		eventsReader.Start(manualResetEvent);
		manualResetEvent.WaitOne(30000);
	}

	internal void Stop()
	{
		stopping = true;
		try
		{
			lock (connectionLock)
			{
				if (connected)
				{
					Disconnect();
				}
				disconnected = true;
			}
			try
			{
				if (eventsReader != null)
				{
					eventsReader.Join();
				}
			}
			finally
			{
				eventsReader = null;
			}
			if (stopEventHandler != null)
			{
				stopEventHandler(trace, new TraceStoppedEventArgs((TraceStopCause)0, null));
			}
		}
		finally
		{
			stopping = false;
		}
	}

	private void RetrieveEvents(object threadStartedEvent)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Expected O, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		TraceStoppedEventArgs e = null;
		bool flag = false;
		try
		{
			lock (connectionLock)
			{
				if (disconnected)
				{
					return;
				}
				ConnectionInfo val = new ConnectionInfo(((Server)server).ConnectionInfo, false);
				val.IsLightweightConnection = true;
				analysisServicesClient = new AnalysisServicesClient();
				if (trace is SessionTrace)
				{
					((XmlaClient)analysisServicesClient).Connect(val, ((Server)server).SessionID);
				}
				else
				{
					((XmlaClient)analysisServicesClient).Connect(val, false);
				}
				connected = true;
			}
			this.xmlReader = analysisServicesClient.Subscribe((trace is SessionTrace) ? null : ((NamedComponent)(Trace)trace).ID);
			((ManualResetEvent)threadStartedEvent).Set();
			Hashtable hashtable = new Hashtable();
			Hashtable jobIDsToObjects = new Hashtable();
			StringDictionary stringDictionary = new StringDictionary();
			XmlReader xmlReader = this.xmlReader;
			XmlaResult val2 = new XmlaResult();
			xmlReader.ReadStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
			xmlReader.ReadStartElement("return");
			xmlReader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
			xmlReader.ReadStartElement("schema", "http://www.w3.org/2001/XMLSchema");
			xmlReader.MoveToContent();
			while (xmlReader.ReadState != ReadState.Closed && string.Compare(xmlReader.GetAttribute("name"), "row", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				xmlReader.Skip();
				xmlReader.MoveToContent();
			}
			if (xmlReader.ReadState == ReadState.Closed)
			{
				flag = true;
			}
			if (!flag)
			{
				xmlReader.ReadStartElement("complexType", "http://www.w3.org/2001/XMLSchema");
				xmlReader.ReadStartElement("sequence", "http://www.w3.org/2001/XMLSchema");
				string[] names = Enum.GetNames(typeof(TraceColumn));
				foreach (string key in names)
				{
					stringDictionary.Add(key, null);
				}
				while (xmlReader.ReadState != ReadState.Closed && xmlReader.IsStartElement("element", "http://www.w3.org/2001/XMLSchema"))
				{
					string attribute = xmlReader.GetAttribute("field", "urn:schemas-microsoft-com:xml-sql");
					string attribute2 = xmlReader.GetAttribute("name");
					if (stringDictionary.ContainsKey(attribute))
					{
						hashtable.Add(attribute2, Enum.Parse(typeof(TraceColumn), attribute, ignoreCase: true));
					}
					xmlReader.Skip();
				}
				if (xmlReader.ReadState == ReadState.Closed)
				{
					flag = true;
				}
				if (!flag)
				{
					xmlReader.ReadEndElement();
					xmlReader.ReadEndElement();
					xmlReader.ReadEndElement();
				}
			}
			if (!flag)
			{
				bool flag2 = false;
				while (xmlReader.ReadState != ReadState.Closed && xmlReader.IsStartElement("row"))
				{
					TraceEventArgs e2 = new TraceEventArgs();
					val2.Messages.Clear();
					xmlReader.ReadStartElement();
					while (xmlReader.IsStartElement())
					{
						object obj = hashtable[xmlReader.Name];
						if (obj == null)
						{
							if (xmlReader.ReadState == ReadState.Closed || xmlReader.ReadState == ReadState.Error)
							{
								break;
							}
							xmlReader.Skip();
						}
						else
						{
							if (flag2)
							{
								break;
							}
							if (xmlReader.IsEmptyElement)
							{
								xmlReader.Skip();
							}
							else
							{
								xmlReader.ReadStartElement();
								if (!XmlaClient.CheckForRowsetError(xmlReader, val2, false))
								{
									if (obj != null)
									{
										e2[(TraceColumn)obj] = xmlReader.ReadString();
									}
									else
									{
										xmlReader.ReadString();
									}
								}
								xmlReader.ReadEndElement();
							}
						}
						if (xmlReader.ReadState == ReadState.Closed || xmlReader.ReadState == ReadState.Error)
						{
							flag2 = true;
						}
					}
					if (val2.Messages.Count > 0)
					{
						e2.xmlaMessages = new XmlaMessageCollection();
						XmlaMessageCollection messages = val2.Messages;
						int j = 0;
						for (int count = messages.Count; j < count; j++)
						{
							e2.xmlaMessages.Add(messages[j]);
						}
					}
					if (eventHandler != null)
					{
						try
						{
							eventHandler(GetObject(e2, jobIDsToObjects), e2);
						}
						catch
						{
						}
					}
					xmlReader.ReadEndElement();
				}
				XmlaClient.CheckForException(xmlReader, new XmlaResult(), true);
				xmlReader.ReadEndElement();
			}
			e = new TraceStoppedEventArgs((TraceStopCause)1, null);
		}
		catch (Exception exception)
		{
			if (!stopping)
			{
				e = new TraceStoppedEventArgs((TraceStopCause)2, exception);
			}
			((ManualResetEvent)threadStartedEvent).Set();
		}
		finally
		{
			Disconnect();
			if (e != null && stopEventHandler != null)
			{
				stopEventHandler(trace, e);
			}
		}
	}

	private object GetObject(TraceEventArgs eventArgs, Hashtable jobIDsToObjects)
	{
		string objectReference = eventArgs.ObjectReference;
		string jobID = eventArgs.JobID;
		if (objectReference == null || objectReference.Length == 0)
		{
			if (jobID == null || jobID.Length == 0)
			{
				return null;
			}
			return jobIDsToObjects[jobID];
		}
		object obj = null;
		using (XmlTextReader xmlTextReader = new XmlTextReader(objectReference, XmlNodeType.Document, null))
		{
			xmlTextReader.MoveToContent();
			obj = ObjectReference.ResolveObjectReference(server, ObjectReference.Deserialize(xmlTextReader.ReadInnerXml(), xmlFragmentIsComplete: false), forceLoad: false);
			xmlTextReader.Close();
		}
		if (obj != null && jobID != null)
		{
			jobIDsToObjects[jobID] = obj;
		}
		return obj;
	}

	private void Disconnect()
	{
		lock (lockForDisconnect)
		{
			try
			{
				if (analysisServicesClient != null)
				{
					((XmlaClient)analysisServicesClient).Disconnect(false);
				}
			}
			finally
			{
				trace = null;
				server = null;
				analysisServicesClient = null;
				xmlReader = null;
			}
		}
	}
}
