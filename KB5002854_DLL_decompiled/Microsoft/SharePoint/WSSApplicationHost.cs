using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection;
using System.Security.Permissions;
using System.Web.Hosting;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class WSSApplicationHost : MarshalByRefObject, IRegisteredObject
{
	void IRegisteredObject.Stop(bool immediate)
	{
		HostingEnvironment.UnregisterObject(this);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal ArrayList GetBinAssemblyList()
	{
		ArrayList arrayList = new ArrayList();
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				SafeControlsContainer safeControlsContainer = (SafeControlsContainer)ConfigurationManager.GetSection("SharePoint/SafeControls");
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (SafeControlConfigEntry safeControlConfigEntry in safeControlsContainer.SafeControlConfigEntries)
				{
					if (!(safeControlConfigEntry is SafeControlConfigTypeEntry))
					{
						continue;
					}
					SafeControlConfigTypeEntry safeControlConfigTypeEntry = safeControlConfigEntry as SafeControlConfigTypeEntry;
					string assemblyNormalizedName = safeControlConfigTypeEntry.GetAssemblyNormalizedName();
					if (!dictionary.ContainsKey(assemblyNormalizedName))
					{
						dictionary[assemblyNormalizedName] = null;
						try
						{
							Assembly assembly = Assembly.Load(assemblyNormalizedName);
							BinAssemblyInfo value = new BinAssemblyInfo(assemblyNormalizedName, assembly.FullName, assembly.CodeBase);
							arrayList.Add(value);
						}
						catch
						{
						}
					}
				}
				return arrayList;
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	internal AppDomain GetAppDomain()
	{
		return AppDomain.CurrentDomain;
	}
}
