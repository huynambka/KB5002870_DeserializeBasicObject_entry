using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDiagnosticsEventProvider
{
	public enum DataType
	{
		Int64,
		Double,
		String,
		Binary
	}

	private static Guid ProviderGuid = SharePointDiagnosticsProviderTraceEventParser.ProviderGuid;

	private EventProvider m_EventProvider;

	private static SPDiagnosticsEventProvider s_Local = new SPDiagnosticsEventProvider();

	private static int s_ErrorCount = 0;

	private static DateTime s_LastLogTime;

	public static SPDiagnosticsEventProvider Local => s_Local;

	private SPDiagnosticsEventProvider()
	{
		SecurityContext.CodeToRunElevated secureCode = delegate
		{
			m_EventProvider = new EventProvider(ProviderGuid);
			AppDomain.CurrentDomain.DomainUnload += CurrentDomain_DomainUnload;
		};
		SecurityContext.RunAsProcess(secureCode);
	}

	public void LogMonitoredScopeStart(SPMonitoredScope scope)
	{
		if (scope == null)
		{
			throw new ArgumentNullException("scope");
		}
		Local.WriteSPMonitoredScopeStart(scope.Name, scope.ScopeId, scope.ParentScopeId);
	}

	public void LogMonitoredScopeEnd(SPMonitoredScope scope)
	{
		if (scope == null)
		{
			throw new ArgumentNullException("scope");
		}
		EventDescriptor descriptor = GetDescriptorForCurrentContext(SPDiagnosticsEventDescriptor.SPDiagnosticsData);
		foreach (KeyValuePair<string, object> nVPMonitorValue in scope.GetNVPMonitorValues())
		{
			Local.WriteSPDiagnosticData(scope.ScopeId, nVPMonitorValue.Key, nVPMonitorValue.Value, ref descriptor);
		}
		Local.WriteSPMonitoredScopeEnd(scope.Name, scope.ScopeId);
	}

	private void WriteSPMonitoredScopeStart(string name, long Id, long parentId)
	{
		try
		{
			EventDescriptor eventDescriptor = GetDescriptorForCurrentContext(SPDiagnosticsEventDescriptor.SPMonitoredScopeStart);
			name = ((name.Length > 256) ? name.Substring(0, 256) : name);
			bool flag = m_EventProvider.WriteEvent(ref eventDescriptor, name, Id, parentId);
			if (0 != (eventDescriptor.Keywords & 1))
			{
				ULS.SendTraceTag(640594u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Write Debug Scope start event {0} Id:{1} Parent ID:{2}", name, Id, parentId);
			}
			if (!flag && (s_ErrorCount++ < 100 || DateTime.UtcNow.AddSeconds(-10.0) > s_LastLogTime))
			{
				ULS.SendTraceTag(1802057585u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Fail to write diagnostics event with eror {0}", EventProvider.GetLastWriteEventError());
				s_LastLogTime = DateTime.UtcNow;
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(1802057586u, ULSCatBase.msoulscat_Unknown, ex);
		}
	}

	private void WriteSPMonitoredScopeEnd(string name, long Id)
	{
		try
		{
			EventDescriptor eventDescriptor = GetDescriptorForCurrentContext(SPDiagnosticsEventDescriptor.SPMonitoredScopeStop);
			name = ((name.Length > 256) ? name.Substring(0, 256) : name);
			bool flag = m_EventProvider.WriteEvent(ref eventDescriptor, name, Id);
			if (0 != (eventDescriptor.Keywords & 1))
			{
				ULS.SendTraceTag(640595u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Write Debug Scope End event {0} Id:{1} ", name, Id);
			}
			if (!flag && (s_ErrorCount++ < 100 || DateTime.UtcNow.AddSeconds(-10.0) > s_LastLogTime))
			{
				ULS.SendTraceTag(1802057587u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Fail to write diagnostics event with eror {0}", EventProvider.GetLastWriteEventError());
				s_LastLogTime = DateTime.UtcNow;
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(1802057588u, ULSCatBase.msoulscat_Unknown, ex);
		}
	}

	internal void WriteSPDiagnosticData(long scopeId, string name, object value)
	{
		EventDescriptor descriptor = GetDescriptorForCurrentContext(SPDiagnosticsEventDescriptor.SPDiagnosticsData);
		WriteSPDiagnosticData(scopeId, name, value, ref descriptor);
	}

	internal void WriteSPDiagnosticData(long scopeId, string name, object value, ref EventDescriptor descriptor)
	{
		try
		{
			DataType dataType = GetDataType(value);
			object obj;
			switch (dataType)
			{
			case DataType.Double:
				obj = Convert.ToDouble(value, CultureInfo.InvariantCulture);
				break;
			case DataType.Int64:
				obj = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				break;
			case DataType.String:
			{
				string text = value.ToString();
				obj = ((text.Length > 30720) ? text.Substring(0, 30720) : text);
				break;
			}
			case DataType.Binary:
				obj = value as byte[];
				break;
			default:
				obj = null;
				break;
			}
			if (obj != null && !m_EventProvider.WriteEvent(ref descriptor, scopeId, name, (byte)dataType, obj) && (s_ErrorCount++ < 100 || DateTime.UtcNow.AddSeconds(-10.0) > s_LastLogTime))
			{
				ULS.SendTraceTag(1802057589u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Fail to write diagnostics event with error {0}", EventProvider.GetLastWriteEventError());
				s_LastLogTime = DateTime.UtcNow;
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(1802057590u, ULSCat.msoulscat_WSS_Runtime, ex);
		}
	}

	private static EventDescriptor GetDescriptorForCurrentContext(EventDescriptor descriptor)
	{
		bool? flag = DeveloperDashboard.IsEnabled;
		if (flag.HasValue && flag.Value)
		{
			return new EventDescriptor(descriptor.EventId, descriptor.Version, descriptor.Channel, 4, descriptor.Opcode, descriptor.Task, descriptor.Keywords | 1);
		}
		return descriptor;
	}

	internal static DataType GetDataType(object value)
	{
		if (value.GetType() == typeof(byte) || value.GetType() == typeof(short) || value.GetType() == typeof(int) || value.GetType() == typeof(long) || value.GetType() == typeof(ushort) || value.GetType() == typeof(uint) || value.GetType() == typeof(ulong))
		{
			return DataType.Int64;
		}
		if (value.GetType() == typeof(float) || value.GetType() == typeof(double) || value.GetType() == typeof(decimal))
		{
			return DataType.Double;
		}
		if (value.GetType() == typeof(byte[]))
		{
			return DataType.Binary;
		}
		return DataType.String;
	}

	private void CurrentDomain_DomainUnload(object sender, EventArgs e)
	{
		m_EventProvider.Dispose();
	}
}
