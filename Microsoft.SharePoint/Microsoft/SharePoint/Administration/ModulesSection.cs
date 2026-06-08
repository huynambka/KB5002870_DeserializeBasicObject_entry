using System;
using System.Collections.Generic;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200072B RID: 1835
	internal class ModulesSection : ConfigurationSection
	{
		// Token: 0x060047A4 RID: 18340 RVA: 0x00234178 File Offset: 0x00232378
		public static ModulesSection GetSection(Configuration configuration)
		{
			return configuration.GetSection("system.webServer/modules", typeof(ModulesSection)) as ModulesSection;
		}

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x060047A5 RID: 18341 RVA: 0x00234194 File Offset: 0x00232394
		// (set) Token: 0x060047A6 RID: 18342 RVA: 0x002341A6 File Offset: 0x002323A6
		public bool RunAllManagedModulesForAllRequests
		{
			get
			{
				return (bool)base["runAllManagedModulesForAllRequests"];
			}
			set
			{
				base["runAllManagedModulesForAllRequests"] = value;
			}
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x002341BC File Offset: 0x002323BC
		public void RemoveModule(string moduleName)
		{
			ConfigurationElementCollection collection = base.GetCollection();
			ConfigurationElement configurationElement = SPApplicationHostConfiguration.FindElement(collection, "add", new Dictionary<string, string> { { "name", moduleName } });
			if (configurationElement != null)
			{
				collection.Remove(configurationElement);
			}
		}
	}
}
