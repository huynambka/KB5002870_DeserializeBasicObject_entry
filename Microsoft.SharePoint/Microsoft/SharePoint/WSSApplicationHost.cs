using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection;
using System.Security.Permissions;
using System.Web.Hosting;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200125B RID: 4699
	internal class WSSApplicationHost : MarshalByRefObject, IRegisteredObject
	{
		// Token: 0x0600BA57 RID: 47703 RVA: 0x004BAAA3 File Offset: 0x004B8CA3
		void IRegisteredObject.Stop(bool immediate)
		{
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x0600BA58 RID: 47704 RVA: 0x004BAAAC File Offset: 0x004B8CAC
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
						if (safeControlConfigEntry is SafeControlConfigTypeEntry)
						{
							SafeControlConfigTypeEntry safeControlConfigTypeEntry = safeControlConfigEntry as SafeControlConfigTypeEntry;
							string assemblyNormalizedName = safeControlConfigTypeEntry.GetAssemblyNormalizedName();
							if (!dictionary.ContainsKey(assemblyNormalizedName))
							{
								dictionary[assemblyNormalizedName] = null;
								try
								{
									Assembly assembly = Assembly.Load(assemblyNormalizedName);
									BinAssemblyInfo binAssemblyInfo = new BinAssemblyInfo(assemblyNormalizedName, assembly.FullName, assembly.CodeBase);
									arrayList.Add(binAssemblyInfo);
								}
								catch
								{
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
			return arrayList;
		}

		// Token: 0x0600BA59 RID: 47705 RVA: 0x004BABB0 File Offset: 0x004B8DB0
		internal AppDomain GetAppDomain()
		{
			return AppDomain.CurrentDomain;
		}
	}
}
