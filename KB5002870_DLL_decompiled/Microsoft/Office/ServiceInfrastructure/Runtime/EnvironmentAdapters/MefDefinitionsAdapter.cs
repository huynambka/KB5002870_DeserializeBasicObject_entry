using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.IO;
using System.Linq;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class MefDefinitionsAdapter : AMefDefinitionsAdapter
{
	protected override IEnumerable<ComposablePartCatalog> GetCatalogs()
	{
		return GetCatalogs(GetAgentDirectories());
	}

	protected override IEnumerable<ComposablePartCatalog> GetCatalogs(OfficeServiceType agentType)
	{
		return GetCatalogs(new List<string> { ServiceInstanceFinder.FindLocalAgentDirectory(agentType) });
	}

	protected override IEnumerable<ComposablePartCatalog> GetCatalogs(DirectoryInfo directory)
	{
		return GetCatalogs(new List<string> { directory.FullName });
	}

	private IEnumerable<ComposablePartCatalog> GetCatalogs(IEnumerable<string> directoriesToScan)
	{
		foreach (string item in directoriesToScan)
		{
			if (!string.IsNullOrWhiteSpace(item) && Directory.Exists(item))
			{
				yield return new DirectoryCatalog(item, "*.OsiDefinitions.*dll");
			}
		}
		yield return new AssemblyCatalog(typeof(IOsiSettings).Assembly);
	}

	private IEnumerable<string> GetAgentDirectories()
	{
		foreach (ServiceInstance item in from x in ServiceInstanceFinder.GetServiceInstances()
			where x.MachineFunction.Equals(ServiceInstanceFinder.MachineFunction, StringComparison.OrdinalIgnoreCase)
			select x)
		{
			string text = ServiceInstanceFinder.FindLocalAgentDirectory(item.ServiceType);
			if (!string.IsNullOrWhiteSpace(text))
			{
				yield return text;
			}
		}
	}
}
