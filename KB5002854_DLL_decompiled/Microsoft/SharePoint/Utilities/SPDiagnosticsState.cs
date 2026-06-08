using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

[Serializable]
public sealed class SPDiagnosticsState : IXmlSerializable
{
	private enum StateVersion
	{
		Current = 1
	}

	private const string ContextElementName = "AsyncContext";

	private const string VersionElementName = "Version";

	private const string CorrelationName = "CorrelationId";

	private const string TraceOverrideName = "TraceLevel";

	private const string DevDashboardName = "DevDashboard";

	private int m_Version;

	private Guid m_CorrelationId;

	private ULSTraceLevel m_TraceOverrideLevel;

	private bool m_IsDevDashboardEnabled;

	public static SPDiagnosticsState Current
	{
		get
		{
			bool isDevDashBoardEnabled = false;
			SPMonitoredScope current = SPMonitoredScope.Current;
			if (current != null)
			{
				isDevDashBoardEnabled = current.IsDeveloperDashboardEnabled;
			}
			ULSTraceLevel level = ULSTraceLevel.Unexpected;
			if (!ULS.GetOverrideTraceLevel(ref level))
			{
				level = ULSTraceLevel.Unexpected;
			}
			return new SPDiagnosticsState(ULS.CorrelationGetVisibleID(), level, isDevDashBoardEnabled);
		}
	}

	internal Guid CorrelationId => m_CorrelationId;

	internal ULSTraceLevel TraceOverrideLevel => m_TraceOverrideLevel;

	internal bool IsDeveloperDashboardEnabled => m_IsDevDashboardEnabled;

	internal SPDiagnosticsState(Guid correlationId, ULSTraceLevel traceOverrideLevel, bool isDevDashBoardEnabled)
	{
		m_Version = 1;
		m_CorrelationId = correlationId;
		m_TraceOverrideLevel = traceOverrideLevel;
		m_IsDevDashboardEnabled = isDevDashBoardEnabled;
	}

	XmlSchema IXmlSerializable.GetSchema()
	{
		return null;
	}

	void IXmlSerializable.ReadXml(XmlReader reader)
	{
		int traceLevel;
		ReadElement(reader, "AsyncContext", delegate
		{
			ReadElement(reader, "Version", out m_Version);
			int version = m_Version;
			if (version == 1)
			{
				ReadElement(reader, "CorrelationId", out m_CorrelationId);
				ReadElement(reader, "TraceLevel", out traceLevel);
				m_TraceOverrideLevel = (ULSTraceLevel)traceLevel;
				ReadElement(reader, "DevDashboard", out m_IsDevDashboardEnabled);
				return;
			}
			ULS.SendTraceTag(1681230u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Invalid StateVersion ({0}) specified in serialized SPDiagnosticsState.", m_Version);
			throw new InvalidOperationException(SPResource.GetString("InvalidSPDiagnosticsState"));
		});
	}

	void IXmlSerializable.WriteXml(XmlWriter writer)
	{
		WriteElement(writer, "AsyncContext", delegate
		{
			WriteElement(writer, "Version", m_Version);
			WriteElement(writer, "CorrelationId", m_CorrelationId);
			WriteElement(writer, "TraceLevel", (int)m_TraceOverrideLevel);
			WriteElement(writer, "DevDashboard", m_IsDevDashboardEnabled);
		});
	}

	private void ReadElement(XmlReader reader, string elementName, Action innerReadAction)
	{
		reader.ReadStartElement(elementName);
		innerReadAction();
		reader.ReadEndElement();
	}

	private void ReadElement<T>(XmlReader reader, string elementName, out T value)
	{
		T localValue = default(T);
		ReadElement(reader, elementName, delegate
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			localValue = (T)xmlSerializer.Deserialize(reader);
		});
		value = localValue;
	}

	private void WriteElement(XmlWriter writer, string elementName, Action innerWriteAction)
	{
		writer.WriteStartElement(elementName);
		innerWriteAction();
		writer.WriteEndElement();
	}

	private void WriteElement<T>(XmlWriter writer, string elementName, T value)
	{
		WriteElement(writer, elementName, delegate
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			xmlSerializer.Serialize(writer, value);
		});
	}
}
