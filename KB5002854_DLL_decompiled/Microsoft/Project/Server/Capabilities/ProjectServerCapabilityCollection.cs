using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Project.Server.Capabilities;

internal sealed class ProjectServerCapabilityCollection
{
	private IPlatformContext context;

	private static IEnumerable<IProjectServerCapabilityProvider> CapabilityProviders = new List<IProjectServerCapabilityProvider>
	{
		new PrimaryTestFeatureCapabilityProvider(),
		new SecondaryTestFeatureCapabilityProvider(),
		new CoreProject16FeatureCapabilityProvider(),
		new ResourceManagementFeatureCapabilityProvider(),
		new EditProjectUtilizationInfoCapabilityProvider(),
		new DiagnosticSchedulingReplayFeatureCapabilityProvider(),
		new TaskBoardCapabilityProvider(),
		new ProjectCustomFieldLossMitigationCapabilityProvider()
	};

	internal ProjectServerCapabilityCollection(IPlatformContext context)
	{
		this.context = context;
	}

	internal IEnumerable<ProjectServerCapability> GetEnabledCapabilities()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ProjectServerCapabilityCollection.GetCapabilities");
		try
		{
			List<ProjectServerCapability> list = new List<ProjectServerCapability>();
			foreach (IProjectServerCapabilityProvider capabilityProvider in CapabilityProviders)
			{
				ProjectServerCapability capability = capabilityProvider.Capability;
				bool flag;
				try
				{
					string text = $"ProjectServerCapabilityCollection.GetCapabilities - IsCapabilityEnabled {capability.Name}";
					SPMonitoredScope val2 = new SPMonitoredScope(text, (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						flag = capabilityProvider.IsCapabilityEnabled(context);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					string output = $"Capability provider {capabilityProvider.Capability.Name} threw an exception in IsEnabled: {ex.GetStringForULS()}";
					ULS.SendTraceTag(4990406u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, output);
					throw;
				}
				if (flag)
				{
					ULS.SendTraceTag(4990407u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Capability {0} with ID {1} is enabled", capability.Name, capability.Id);
					list.Add(capability);
				}
				else
				{
					ULS.SendTraceTag(4990408u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Capability {0} with ID {1} is not enabled", capability.Name, capability.Id);
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
