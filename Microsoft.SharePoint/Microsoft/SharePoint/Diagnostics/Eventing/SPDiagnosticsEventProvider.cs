using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019C1 RID: 6593
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDiagnosticsEventProvider
	{
		// Token: 0x1700526C RID: 21100
		// (get) Token: 0x060109EF RID: 68079 RVA: 0x0065FD10 File Offset: 0x0065DF10
		public static SPDiagnosticsEventProvider Local
		{
			get
			{
				return SPDiagnosticsEventProvider.s_Local;
			}
		}

		// Token: 0x060109F0 RID: 68080 RVA: 0x0065FD40 File Offset: 0x0065DF40
		private SPDiagnosticsEventProvider()
		{
			SecurityContext.RunAsProcess(delegate
			{
				this.m_EventProvider = new EventProvider(SPDiagnosticsEventProvider.ProviderGuid);
				AppDomain.CurrentDomain.DomainUnload += this.CurrentDomain_DomainUnload;
			});
		}

		// Token: 0x060109F1 RID: 68081 RVA: 0x0065FD6B File Offset: 0x0065DF6B
		public void LogMonitoredScopeStart(SPMonitoredScope scope)
		{
			if (scope == null)
			{
				throw new ArgumentNullException("scope");
			}
			SPDiagnosticsEventProvider.Local.WriteSPMonitoredScopeStart(scope.Name, scope.ScopeId, scope.ParentScopeId);
		}

		// Token: 0x060109F2 RID: 68082 RVA: 0x0065FD98 File Offset: 0x0065DF98
		public void LogMonitoredScopeEnd(SPMonitoredScope scope)
		{
			if (scope == null)
			{
				throw new ArgumentNullException("scope");
			}
			EventDescriptor descriptorForCurrentContext = SPDiagnosticsEventProvider.GetDescriptorForCurrentContext(SPDiagnosticsEventDescriptor.SPDiagnosticsData);
			foreach (KeyValuePair<string, object> keyValuePair in scope.GetNVPMonitorValues())
			{
				SPDiagnosticsEventProvider.Local.WriteSPDiagnosticData(scope.ScopeId, keyValuePair.Key, keyValuePair.Value, ref descriptorForCurrentContext);
			}
			SPDiagnosticsEventProvider.Local.WriteSPMonitoredScopeEnd(scope.Name, scope.ScopeId);
		}

		// Token: 0x060109F3 RID: 68083 RVA: 0x0065FE30 File Offset: 0x0065E030
		private void WriteSPMonitoredScopeStart(string name, long Id, long parentId)
		{
			try
			{
				EventDescriptor descriptorForCurrentContext = SPDiagnosticsEventProvider.GetDescriptorForCurrentContext(SPDiagnosticsEventDescriptor.SPMonitoredScopeStart);
				name = ((name.Length > 256) ? name.Substring(0, 256) : name);
				bool flag = this.m_EventProvider.WriteEvent(ref descriptorForCurrentContext, new object[] { name, Id, parentId });
				if (0L != (descriptorForCurrentContext.Keywords & 1L))
				{
					ULS.SendTraceTag(640594U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Write Debug Scope start event {0} Id:{1} Parent ID:{2}", new object[] { name, Id, parentId });
				}
				if (!flag && (SPDiagnosticsEventProvider.s_ErrorCount++ < 100 || DateTime.UtcNow.AddSeconds(-10.0) > SPDiagnosticsEventProvider.s_LastLogTime))
				{
					ULS.SendTraceTag(1802057585U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Fail to write diagnostics event with eror {0}", new object[] { EventProvider.GetLastWriteEventError() });
					SPDiagnosticsEventProvider.s_LastLogTime = DateTime.UtcNow;
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1802057586U, ULSCatBase.msoulscat_Unknown, ex);
			}
		}

		// Token: 0x060109F4 RID: 68084 RVA: 0x0065FF7C File Offset: 0x0065E17C
		private void WriteSPMonitoredScopeEnd(string name, long Id)
		{
			try
			{
				EventDescriptor descriptorForCurrentContext = SPDiagnosticsEventProvider.GetDescriptorForCurrentContext(SPDiagnosticsEventDescriptor.SPMonitoredScopeStop);
				name = ((name.Length > 256) ? name.Substring(0, 256) : name);
				bool flag = this.m_EventProvider.WriteEvent(ref descriptorForCurrentContext, new object[] { name, Id });
				if (0L != (descriptorForCurrentContext.Keywords & 1L))
				{
					ULS.SendTraceTag(640595U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Write Debug Scope End event {0} Id:{1} ", new object[] { name, Id });
				}
				if (!flag && (SPDiagnosticsEventProvider.s_ErrorCount++ < 100 || DateTime.UtcNow.AddSeconds(-10.0) > SPDiagnosticsEventProvider.s_LastLogTime))
				{
					ULS.SendTraceTag(1802057587U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Fail to write diagnostics event with eror {0}", new object[] { EventProvider.GetLastWriteEventError() });
					SPDiagnosticsEventProvider.s_LastLogTime = DateTime.UtcNow;
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1802057588U, ULSCatBase.msoulscat_Unknown, ex);
			}
		}

		// Token: 0x060109F5 RID: 68085 RVA: 0x006600A8 File Offset: 0x0065E2A8
		internal void WriteSPDiagnosticData(long scopeId, string name, object value)
		{
			EventDescriptor descriptorForCurrentContext = SPDiagnosticsEventProvider.GetDescriptorForCurrentContext(SPDiagnosticsEventDescriptor.SPDiagnosticsData);
			this.WriteSPDiagnosticData(scopeId, name, value, ref descriptorForCurrentContext);
		}

		// Token: 0x060109F6 RID: 68086 RVA: 0x006600CC File Offset: 0x0065E2CC
		internal void WriteSPDiagnosticData(long scopeId, string name, object value, ref EventDescriptor descriptor)
		{
			try
			{
				SPDiagnosticsEventProvider.DataType dataType = SPDiagnosticsEventProvider.GetDataType(value);
				object obj;
				switch (dataType)
				{
				case SPDiagnosticsEventProvider.DataType.Int64:
					obj = Convert.ToInt64(value, CultureInfo.InvariantCulture);
					break;
				case SPDiagnosticsEventProvider.DataType.Double:
					obj = Convert.ToDouble(value, CultureInfo.InvariantCulture);
					break;
				case SPDiagnosticsEventProvider.DataType.String:
				{
					string text = value.ToString();
					obj = ((text.Length > 30720) ? text.Substring(0, 30720) : text);
					break;
				}
				case SPDiagnosticsEventProvider.DataType.Binary:
					obj = value as byte[];
					break;
				default:
					obj = null;
					break;
				}
				if (obj != null && !this.m_EventProvider.WriteEvent(ref descriptor, new object[]
				{
					scopeId,
					name,
					(byte)dataType,
					obj
				}) && (SPDiagnosticsEventProvider.s_ErrorCount++ < 100 || DateTime.UtcNow.AddSeconds(-10.0) > SPDiagnosticsEventProvider.s_LastLogTime))
				{
					ULS.SendTraceTag(1802057589U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Fail to write diagnostics event with error {0}", new object[] { EventProvider.GetLastWriteEventError() });
					SPDiagnosticsEventProvider.s_LastLogTime = DateTime.UtcNow;
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1802057590U, ULSCat.msoulscat_WSS_Runtime, ex);
			}
		}

		// Token: 0x060109F7 RID: 68087 RVA: 0x00660234 File Offset: 0x0065E434
		private static EventDescriptor GetDescriptorForCurrentContext(EventDescriptor descriptor)
		{
			bool? flag = new bool?(DeveloperDashboard.IsEnabled);
			if (flag != null && flag.Value)
			{
				return new EventDescriptor(descriptor.EventId, descriptor.Version, descriptor.Channel, 4, descriptor.Opcode, descriptor.Task, descriptor.Keywords | 1L);
			}
			return descriptor;
		}

		// Token: 0x060109F8 RID: 68088 RVA: 0x00660294 File Offset: 0x0065E494
		internal static SPDiagnosticsEventProvider.DataType GetDataType(object value)
		{
			if (value.GetType() == typeof(byte) || value.GetType() == typeof(short) || value.GetType() == typeof(int) || value.GetType() == typeof(long) || value.GetType() == typeof(ushort) || value.GetType() == typeof(uint) || value.GetType() == typeof(ulong))
			{
				return SPDiagnosticsEventProvider.DataType.Int64;
			}
			if (value.GetType() == typeof(float) || value.GetType() == typeof(double) || value.GetType() == typeof(decimal))
			{
				return SPDiagnosticsEventProvider.DataType.Double;
			}
			if (value.GetType() == typeof(byte[]))
			{
				return SPDiagnosticsEventProvider.DataType.Binary;
			}
			return SPDiagnosticsEventProvider.DataType.String;
		}

		// Token: 0x060109F9 RID: 68089 RVA: 0x006603A8 File Offset: 0x0065E5A8
		private void CurrentDomain_DomainUnload(object sender, EventArgs e)
		{
			this.m_EventProvider.Dispose();
		}

		// Token: 0x0400AA4E RID: 43598
		private static Guid ProviderGuid = SharePointDiagnosticsProviderTraceEventParser.ProviderGuid;

		// Token: 0x0400AA4F RID: 43599
		private EventProvider m_EventProvider;

		// Token: 0x0400AA50 RID: 43600
		private static SPDiagnosticsEventProvider s_Local = new SPDiagnosticsEventProvider();

		// Token: 0x0400AA51 RID: 43601
		private static int s_ErrorCount = 0;

		// Token: 0x0400AA52 RID: 43602
		private static DateTime s_LastLogTime;

		// Token: 0x020019C2 RID: 6594
		public enum DataType
		{
			// Token: 0x0400AA54 RID: 43604
			Int64,
			// Token: 0x0400AA55 RID: 43605
			Double,
			// Token: 0x0400AA56 RID: 43606
			String,
			// Token: 0x0400AA57 RID: 43607
			Binary
		}
	}
}
