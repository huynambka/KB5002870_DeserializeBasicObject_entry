using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002079 RID: 8313
	[Serializable]
	public sealed class SPDiagnosticsState : IXmlSerializable
	{
		// Token: 0x17006203 RID: 25091
		// (get) Token: 0x06014715 RID: 83733 RVA: 0x007EABD0 File Offset: 0x007E8DD0
		public static SPDiagnosticsState Current
		{
			get
			{
				bool flag = false;
				SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
				if (spmonitoredScope != null)
				{
					flag = spmonitoredScope.IsDeveloperDashboardEnabled;
				}
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
				if (!ULS.GetOverrideTraceLevel(ref ulstraceLevel))
				{
					ulstraceLevel = ULSTraceLevel.Unexpected;
				}
				return new SPDiagnosticsState(ULS.CorrelationGetVisibleID(), ulstraceLevel, flag);
			}
		}

		// Token: 0x17006204 RID: 25092
		// (get) Token: 0x06014716 RID: 83734 RVA: 0x007EAC0A File Offset: 0x007E8E0A
		internal Guid CorrelationId
		{
			get
			{
				return this.m_CorrelationId;
			}
		}

		// Token: 0x17006205 RID: 25093
		// (get) Token: 0x06014717 RID: 83735 RVA: 0x007EAC12 File Offset: 0x007E8E12
		internal ULSTraceLevel TraceOverrideLevel
		{
			get
			{
				return this.m_TraceOverrideLevel;
			}
		}

		// Token: 0x17006206 RID: 25094
		// (get) Token: 0x06014718 RID: 83736 RVA: 0x007EAC1A File Offset: 0x007E8E1A
		internal bool IsDeveloperDashboardEnabled
		{
			get
			{
				return this.m_IsDevDashboardEnabled;
			}
		}

		// Token: 0x06014719 RID: 83737 RVA: 0x007EAC22 File Offset: 0x007E8E22
		internal SPDiagnosticsState(Guid correlationId, ULSTraceLevel traceOverrideLevel, bool isDevDashBoardEnabled)
		{
			this.m_Version = 1;
			this.m_CorrelationId = correlationId;
			this.m_TraceOverrideLevel = traceOverrideLevel;
			this.m_IsDevDashboardEnabled = isDevDashBoardEnabled;
		}

		// Token: 0x0601471A RID: 83738 RVA: 0x007EAC46 File Offset: 0x007E8E46
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x0601471B RID: 83739 RVA: 0x007EAD48 File Offset: 0x007E8F48
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			int traceLevel;
			this.ReadElement(reader, "AsyncContext", delegate
			{
				this.ReadElement<int>(reader, "Version", out this.m_Version);
				int version = this.m_Version;
				if (version == 1)
				{
					this.ReadElement<Guid>(reader, "CorrelationId", out this.m_CorrelationId);
					this.ReadElement<int>(reader, "TraceLevel", out traceLevel);
					this.m_TraceOverrideLevel = (ULSTraceLevel)traceLevel;
					this.ReadElement<bool>(reader, "DevDashboard", out this.m_IsDevDashboardEnabled);
					return;
				}
				ULS.SendTraceTag(1681230U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Invalid StateVersion ({0}) specified in serialized SPDiagnosticsState.", new object[] { this.m_Version });
				throw new InvalidOperationException(SPResource.GetString("InvalidSPDiagnosticsState", new object[0]));
			});
		}

		// Token: 0x0601471C RID: 83740 RVA: 0x007EAE24 File Offset: 0x007E9024
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			this.WriteElement(writer, "AsyncContext", delegate
			{
				this.WriteElement<int>(writer, "Version", this.m_Version);
				this.WriteElement<Guid>(writer, "CorrelationId", this.m_CorrelationId);
				this.WriteElement<int>(writer, "TraceLevel", (int)this.m_TraceOverrideLevel);
				this.WriteElement<bool>(writer, "DevDashboard", this.m_IsDevDashboardEnabled);
			});
		}

		// Token: 0x0601471D RID: 83741 RVA: 0x007EAE62 File Offset: 0x007E9062
		private void ReadElement(XmlReader reader, string elementName, Action innerReadAction)
		{
			reader.ReadStartElement(elementName);
			innerReadAction();
			reader.ReadEndElement();
		}

		// Token: 0x0601471E RID: 83742 RVA: 0x007EAEB4 File Offset: 0x007E90B4
		private void ReadElement<T>(XmlReader reader, string elementName, out T value)
		{
			T localValue = default(T);
			this.ReadElement(reader, elementName, delegate
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				localValue = (T)((object)xmlSerializer.Deserialize(reader));
			});
			value = localValue;
		}

		// Token: 0x0601471F RID: 83743 RVA: 0x007EAEFF File Offset: 0x007E90FF
		private void WriteElement(XmlWriter writer, string elementName, Action innerWriteAction)
		{
			writer.WriteStartElement(elementName);
			innerWriteAction();
			writer.WriteEndElement();
		}

		// Token: 0x06014720 RID: 83744 RVA: 0x007EAF50 File Offset: 0x007E9150
		private void WriteElement<T>(XmlWriter writer, string elementName, T value)
		{
			this.WriteElement(writer, elementName, delegate
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				xmlSerializer.Serialize(writer, value);
			});
		}

		// Token: 0x0400D5BD RID: 54717
		private const string ContextElementName = "AsyncContext";

		// Token: 0x0400D5BE RID: 54718
		private const string VersionElementName = "Version";

		// Token: 0x0400D5BF RID: 54719
		private const string CorrelationName = "CorrelationId";

		// Token: 0x0400D5C0 RID: 54720
		private const string TraceOverrideName = "TraceLevel";

		// Token: 0x0400D5C1 RID: 54721
		private const string DevDashboardName = "DevDashboard";

		// Token: 0x0400D5C2 RID: 54722
		private int m_Version;

		// Token: 0x0400D5C3 RID: 54723
		private Guid m_CorrelationId;

		// Token: 0x0400D5C4 RID: 54724
		private ULSTraceLevel m_TraceOverrideLevel;

		// Token: 0x0400D5C5 RID: 54725
		private bool m_IsDevDashboardEnabled;

		// Token: 0x0200207A RID: 8314
		private enum StateVersion
		{
			// Token: 0x0400D5C7 RID: 54727
			Current = 1
		}
	}
}
