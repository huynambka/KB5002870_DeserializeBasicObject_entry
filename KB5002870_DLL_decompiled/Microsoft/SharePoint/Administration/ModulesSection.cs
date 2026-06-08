using System.Collections.Generic;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

internal class ModulesSection : ConfigurationSection
{
	public bool RunAllManagedModulesForAllRequests
	{
		get
		{
			return (bool)((ConfigurationElement)this)["runAllManagedModulesForAllRequests"];
		}
		set
		{
			((ConfigurationElement)this)["runAllManagedModulesForAllRequests"] = value;
		}
	}

	public static ModulesSection GetSection(Configuration configuration)
	{
		return configuration.GetSection("system.webServer/modules", typeof(ModulesSection)) as ModulesSection;
	}

	public void RemoveModule(string moduleName)
	{
		ConfigurationElementCollection collection = ((ConfigurationElement)this).GetCollection();
		ConfigurationElement val = SPApplicationHostConfiguration.FindElement(collection, "add", new Dictionary<string, string> { { "name", moduleName } });
		if (val != null)
		{
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Remove(val);
		}
	}
}
