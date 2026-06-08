using System;
using System.Collections;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using System.Web.Compilation;
using System.Web.Hosting;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001257 RID: 4695
	internal class SPAssemblyLoader
	{
		// Token: 0x0600BA2D RID: 47661 RVA: 0x004B9EAE File Offset: 0x004B80AE
		internal static bool InNonVrootAppDomain(SPSite site)
		{
			return SPAssemblyLoader.InNonVrootAppDomain(site.WebApplication, site.Zone);
		}

		// Token: 0x0600BA2E RID: 47662 RVA: 0x004B9EC4 File Offset: 0x004B80C4
		internal static bool InNonVrootAppDomain(SPWebApplication app, SPUrlZone zone)
		{
			bool flag = false;
			string text = SPAssemblyLoader.FindConfigPath(app, zone);
			string text2 = null;
			if (AppDomain.CurrentDomain != null && AppDomain.CurrentDomain.SetupInformation != null)
			{
				text2 = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			}
			if (text2 != null && text != null && !text.Equals(text2, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600BA2F RID: 47663 RVA: 0x004B9F14 File Offset: 0x004B8114
		private static void SetupAppDomainShadowCopyPath(string rootBinPath)
		{
			string text = AppDomain.CurrentDomain.SetupInformation.ShadowCopyDirectories;
			if (text != null && text.Length > 0)
			{
				text += ";";
			}
			text += rootBinPath;
			AppDomain.CurrentDomain.SetupInformation.ShadowCopyDirectories = text;
		}

		// Token: 0x170037A6 RID: 14246
		// (get) Token: 0x0600BA30 RID: 47664 RVA: 0x004B9F61 File Offset: 0x004B8161
		internal static string SharePointAssemblyName
		{
			get
			{
				if (SPAssemblyLoader._sharepointAssembly == null)
				{
					SPAssemblyLoader._sharepointAssembly = typeof(SPAssemblyLoader).Assembly;
				}
				return SPAssemblyLoader._sharepointAssembly.FullName;
			}
		}

		// Token: 0x0600BA31 RID: 47665 RVA: 0x004B9F90 File Offset: 0x004B8190
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static Assembly Load(string assemblyName)
		{
			return Assembly.Load(assemblyName);
		}

		// Token: 0x0600BA32 RID: 47666 RVA: 0x004B9FA5 File Offset: 0x004B81A5
		public static Assembly Load(Uri context, string assemblyName)
		{
			return SPAssemblyLoader.Load(assemblyName);
		}

		// Token: 0x0600BA33 RID: 47667 RVA: 0x004B9FAD File Offset: 0x004B81AD
		internal static Assembly LoadForObjectModel(SPSite site, string assemblyName)
		{
			if (site != null)
			{
				return SPAssemblyLoader.LoadForObjectModel(site.WebApplication, site.Zone, assemblyName);
			}
			return SPAssemblyLoader.LoadForObjectModel(null, SPUrlZone.Default, assemblyName);
		}

		// Token: 0x0600BA34 RID: 47668 RVA: 0x004B9FD0 File Offset: 0x004B81D0
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static Assembly LoadForObjectModel(SPWebApplication app, SPUrlZone zone, string assemblyName)
		{
			Assembly assembly = null;
			try
			{
				SPAssemblyLoader.SetSiteForAssemblyResolveEvent(app, zone);
				assembly = Assembly.Load(assemblyName);
			}
			finally
			{
				SPAssemblyLoader.SetSiteForAssemblyResolveEvent(null, SPUrlZone.Default);
			}
			return assembly;
		}

		// Token: 0x0600BA35 RID: 47669 RVA: 0x004BA008 File Offset: 0x004B8208
		public static Type GetTypeForBinAssembly(SPSite site, string typeName)
		{
			Type type = null;
			if (site != null && typeName != null)
			{
				Dictionary<string, BinAssemblyInfo> binAssemblyInformation = SPAssemblyLoader.GetBinAssemblyInformation(site.WebApplication, site.Zone, false);
				if (binAssemblyInformation != null)
				{
					foreach (BinAssemblyInfo binAssemblyInfo in binAssemblyInformation.Values)
					{
						if (null != binAssemblyInfo.Assembly)
						{
							type = binAssemblyInfo.Assembly.GetType(typeName);
							if (null != type)
							{
								break;
							}
						}
					}
				}
			}
			return type;
		}

		// Token: 0x0600BA36 RID: 47670 RVA: 0x004BA098 File Offset: 0x004B8298
		private static Assembly ResolveBinAssembliesEventHandler(object sender, ResolveEventArgs args)
		{
			Assembly assembly = null;
			if (!SPAssemblyLoader._inResolveAssemblyHandler)
			{
				try
				{
					SPAssemblyLoader._inResolveAssemblyHandler = true;
					SPAssemblyLoader._WebApplicationZone webApplicationZone = Thread.GetData(SPAssemblyLoader._siteForAssemblyResolveEvent) as SPAssemblyLoader._WebApplicationZone;
					if (webApplicationZone != null)
					{
						assembly = SPAssemblyLoader.ResolveBinAssemblies(webApplicationZone.WebApplication, webApplicationZone.Zone, sender, args);
					}
				}
				finally
				{
					SPAssemblyLoader._inResolveAssemblyHandler = false;
				}
			}
			return assembly;
		}

		// Token: 0x0600BA37 RID: 47671 RVA: 0x004BA0F8 File Offset: 0x004B82F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private static Assembly ResolveBinAssemblies(SPWebApplication app, SPUrlZone zone, object sender, ResolveEventArgs args)
		{
			Assembly assembly = null;
			string name = args.Name;
			Dictionary<string, BinAssemblyInfo> binAssemblyInformation = SPAssemblyLoader.GetBinAssemblyInformation(app, zone, true);
			BinAssemblyInfo binAssemblyInfo;
			if (binAssemblyInformation != null && binAssemblyInformation.TryGetValue(SPAssemblyLoader.AssemblyNameFromString(name).ToString(), out binAssemblyInfo) && binAssemblyInfo != null)
			{
				if (null == binAssemblyInfo.Assembly && !binAssemblyInfo.HaveAttemptedLoadingAssembly)
				{
					try
					{
						try
						{
							using (SecurityContext.RevertToSelf())
							{
								assembly = Assembly.LoadFrom(binAssemblyInfo.CodeBase);
							}
						}
						catch (Exception)
						{
							throw;
						}
					}
					catch
					{
						assembly = null;
					}
					binAssemblyInfo.Assembly = assembly;
					binAssemblyInfo.HaveAttemptedLoadingAssembly = true;
				}
				else
				{
					assembly = binAssemblyInfo.Assembly;
				}
			}
			return assembly;
		}

		// Token: 0x0600BA38 RID: 47672 RVA: 0x004BA1B8 File Offset: 0x004B83B8
		internal static void SetSiteForAssemblyResolveEvent(SPSite site)
		{
			if (site != null)
			{
				SPAssemblyLoader.SetSiteForAssemblyResolveEvent(site.WebApplication, site.Zone);
				return;
			}
			SPAssemblyLoader.SetSiteForAssemblyResolveEvent(null, SPUrlZone.Default);
		}

		// Token: 0x0600BA39 RID: 47673 RVA: 0x004BA1D8 File Offset: 0x004B83D8
		internal static void SetSiteForAssemblyResolveEvent(SPWebApplication app, SPUrlZone zone)
		{
			if (null != app && SPAssemblyLoader.InNonVrootAppDomain(app, zone))
			{
				if (SPAssemblyLoader._siteForAssemblyResolveEvent == null)
				{
					lock (SPAssemblyLoader.InternalSyncObject)
					{
						if (SPAssemblyLoader._siteForAssemblyResolveEvent == null)
						{
							SPAssemblyLoader._siteForAssemblyResolveEvent = Thread.AllocateDataSlot();
							AppDomain currentDomain = AppDomain.CurrentDomain;
							currentDomain.AssemblyResolve += SPAssemblyLoader.ResolveBinAssembliesEventHandler;
						}
					}
				}
				Thread.SetData(SPAssemblyLoader._siteForAssemblyResolveEvent, new SPAssemblyLoader._WebApplicationZone(app, zone));
				return;
			}
			if (SPAssemblyLoader._siteForAssemblyResolveEvent != null)
			{
				Thread.SetData(SPAssemblyLoader._siteForAssemblyResolveEvent, null);
			}
		}

		// Token: 0x0600BA3A RID: 47674 RVA: 0x004BA278 File Offset: 0x004B8478
		private static Dictionary<string, BinAssemblyInfo> GetBinAssemblyInformation(SPWebApplication app, SPUrlZone zone, bool allowCreate)
		{
			Dictionary<string, BinAssemblyInfo> dictionary = null;
			if (SPAssemblyLoader._sitesBinAssemblyLists == null)
			{
				lock (SPAssemblyLoader.InternalSyncObject)
				{
					if (SPAssemblyLoader._sitesBinAssemblyLists == null)
					{
						SPAssemblyLoader._sitesBinAssemblyLists = new Dictionary<Guid, Dictionary<string, BinAssemblyInfo>>();
					}
				}
			}
			if (null == app)
			{
				return null;
			}
			Guid id = app.Id;
			if (!SPAssemblyLoader._sitesBinAssemblyLists.TryGetValue(id, out dictionary) && allowCreate)
			{
				lock (SPAssemblyLoader.InternalSyncObject)
				{
					if (!SPAssemblyLoader._sitesBinAssemblyLists.TryGetValue(id, out dictionary))
					{
						try
						{
							using (SecurityContext.RevertToSelf())
							{
								string text = null;
								try
								{
									text = SPAssemblyLoader.FindWebApplicationPath(app, zone);
									if (text != null)
									{
										ClientBuildManager clientBuildManager = new ClientBuildManager("/", text);
										IRegisteredObject registeredObject = clientBuildManager.CreateObject(typeof(WSSApplicationHost), false);
										WSSApplicationHost wssapplicationHost = registeredObject as WSSApplicationHost;
										ArrayList binAssemblyList = wssapplicationHost.GetBinAssemblyList();
										clientBuildManager.Unload();
										dictionary = new Dictionary<string, BinAssemblyInfo>();
										foreach (object obj in binAssemblyList)
										{
											BinAssemblyInfo binAssemblyInfo = (BinAssemblyInfo)obj;
											dictionary[binAssemblyInfo.AssemblyString] = binAssemblyInfo;
											dictionary[binAssemblyInfo.AssemblyFullName] = binAssemblyInfo;
										}
									}
								}
								catch
								{
									dictionary = null;
									throw;
								}
								finally
								{
									SPAssemblyLoader._sitesBinAssemblyLists[id] = dictionary;
									if (dictionary == null)
									{
										ULSEvent.eventULS5629.Send("Failed to load the SafeControl assembly paths for web.config. " + text);
									}
								}
								if (dictionary != null && !string.IsNullOrEmpty(text))
								{
									SPAssemblyLoader.SetupAppDomainShadowCopyPath(text + "\\bin");
									CodeAccessSecurityEnforcer.EnsureCodeAccessSecurity(text);
								}
							}
						}
						catch (Exception)
						{
							throw;
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x170037A7 RID: 14247
		// (get) Token: 0x0600BA3B RID: 47675 RVA: 0x004BA4DC File Offset: 0x004B86DC
		private static object InternalSyncObject
		{
			get
			{
				if (SPAssemblyLoader._internalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref SPAssemblyLoader._internalSyncObject, obj, null);
				}
				return SPAssemblyLoader._internalSyncObject;
			}
		}

		// Token: 0x0600BA3C RID: 47676 RVA: 0x004BA508 File Offset: 0x004B8708
		internal static string FindWebApplicationPath(SPSite site)
		{
			return SPAssemblyLoader.FindWebApplicationPath(site.WebApplication, site.Zone);
		}

		// Token: 0x0600BA3D RID: 47677 RVA: 0x004BA51C File Offset: 0x004B871C
		internal static string FindWebApplicationPath(SPWebApplication app, SPUrlZone zone)
		{
			string text = null;
			if (app != null)
			{
				SPIisSettings iisSettingsWithFallback = app.GetIisSettingsWithFallback(zone);
				if (iisSettingsWithFallback != null)
				{
					DirectoryInfo path = iisSettingsWithFallback.Path;
					if (path != null)
					{
						text = path.ToString();
					}
				}
			}
			return text;
		}

		// Token: 0x0600BA3E RID: 47678 RVA: 0x004BA551 File Offset: 0x004B8751
		internal static string FindConfigPath(SPSite spSite)
		{
			return SPAssemblyLoader.FindConfigPath(spSite.WebApplication, spSite.Zone);
		}

		// Token: 0x0600BA3F RID: 47679 RVA: 0x004BA564 File Offset: 0x004B8764
		internal static string FindConfigPath(SPWebApplication app, SPUrlZone zone)
		{
			string text = null;
			string text2 = SPAssemblyLoader.FindWebApplicationPath(app, zone);
			if (!string.IsNullOrEmpty(text2))
			{
				text = text2 + "\\web.config";
			}
			return text;
		}

		// Token: 0x0600BA40 RID: 47680 RVA: 0x004BA590 File Offset: 0x004B8790
		internal static string FindBinDirectoryPath(SPSite spSite)
		{
			string text = null;
			string text2 = SPAssemblyLoader.FindWebApplicationPath(spSite);
			if (!string.IsNullOrEmpty(text2))
			{
				text = text2 + "\\bin\\";
			}
			return text;
		}

		// Token: 0x0600BA41 RID: 47681 RVA: 0x004BA5BC File Offset: 0x004B87BC
		protected static DirectoryEntry FindVirtualPath(DirectoryEntry de, string[] dirs)
		{
			DirectoryEntry directoryEntry = de;
			int num = 1;
			for (;;)
			{
				if (num >= dirs.Length || (dirs[num] != null && !(dirs[num] == string.Empty)))
				{
					if (num >= dirs.Length)
					{
						break;
					}
					bool flag = false;
					foreach (object obj in directoryEntry.Children)
					{
						DirectoryEntry directoryEntry2 = (DirectoryEntry)obj;
						if (directoryEntry2.SchemaClassName == "IIsWebVirtualDir" && directoryEntry2.Name == dirs[num])
						{
							directoryEntry = directoryEntry2;
							flag = true;
							num++;
							break;
						}
					}
					if (!flag)
					{
						return directoryEntry;
					}
				}
				else
				{
					num++;
				}
			}
			return directoryEntry;
		}

		// Token: 0x0600BA42 RID: 47682 RVA: 0x004BA678 File Offset: 0x004B8878
		internal static Assembly LoadStrongNamedAssembly(string assemblyName)
		{
			AssemblyName assemblyName2 = SPAssemblyLoader.AssemblyNameFromString(assemblyName);
			string name = assemblyName2.Name;
			byte[] publicKeyToken = assemblyName2.GetPublicKeyToken();
			if (publicKeyToken == null || publicKeyToken.Length == 0)
			{
				return null;
			}
			return Assembly.Load(assemblyName);
		}

		// Token: 0x0600BA43 RID: 47683 RVA: 0x004BA6B0 File Offset: 0x004B88B0
		protected static string GetKeyValue(string s, string k)
		{
			string text = s.ToUpper(CultureInfo.InvariantCulture);
			string text2 = k.ToUpper(CultureInfo.InvariantCulture);
			int num = text.IndexOf(text2);
			if (num == -1)
			{
				return null;
			}
			int num2 = text.IndexOf(",", num);
			int num3;
			if (num2 == -1)
			{
				num3 = text.Length - num;
			}
			else
			{
				num3 = num2 - num;
			}
			int num4 = text.IndexOf("=", num, num3);
			if (num4 == -1)
			{
				return null;
			}
			string text3 = s.Substring(num4 + 1, num3 - (num4 + 1 - num));
			return text3.Trim();
		}

		// Token: 0x0600BA44 RID: 47684 RVA: 0x004BA73C File Offset: 0x004B893C
		internal static AssemblyName AssemblyNameFromString(string assemblyName)
		{
			int num = 0;
			bool flag = false;
			AssemblyName assemblyName2 = new AssemblyName();
			for (;;)
			{
				num = assemblyName.IndexOf(",", num);
				if (num > 0 && assemblyName[num - 1] != '\\')
				{
					break;
				}
				num++;
				if (num <= 0)
				{
					goto IL_0037;
				}
			}
			flag = true;
			IL_0037:
			string text;
			if (flag)
			{
				text = assemblyName.Substring(0, num);
				string keyValue = SPAssemblyLoader.GetKeyValue(assemblyName.Substring(num + 1), "Version");
				if (keyValue != null)
				{
					assemblyName2.Version = new Version(keyValue);
				}
				else
				{
					assemblyName2.Version = null;
				}
				string keyValue2 = SPAssemblyLoader.GetKeyValue(assemblyName.Substring(num + 1), "Culture");
				if (keyValue2 == null || keyValue2 == "\"\"" || string.Compare(keyValue2, "NEUTRAL", true, CultureInfo.InvariantCulture) == 0)
				{
					assemblyName2.CultureInfo = CultureInfo.InvariantCulture;
				}
				else
				{
					assemblyName2.CultureInfo = new CultureInfo(keyValue2);
				}
				string keyValue3 = SPAssemblyLoader.GetKeyValue(assemblyName.Substring(num + 1), "PublicKeyToken");
				if (keyValue3 != null && keyValue3.Length != 0 && string.Compare(keyValue3, "NULL", true, CultureInfo.InvariantCulture) != 0)
				{
					if (keyValue3.Length % 2 != 0)
					{
						throw new Exception();
					}
					byte[] array = new byte[keyValue3.Length / 2];
					for (int i = 0; i < keyValue3.Length; i += 2)
					{
						array[i / 2] = Convert.ToByte(keyValue3.Substring(i, 2), 16);
					}
					assemblyName2.SetPublicKeyToken(array);
				}
				else
				{
					assemblyName2.SetPublicKeyToken(new byte[0]);
				}
			}
			else
			{
				text = assemblyName;
			}
			assemblyName2.Name = text.Trim();
			return assemblyName2;
		}

		// Token: 0x04006DCF RID: 28111
		private static Assembly _sharepointAssembly;

		// Token: 0x04006DD0 RID: 28112
		private static object _internalSyncObject;

		// Token: 0x04006DD1 RID: 28113
		private static Dictionary<Guid, Dictionary<string, BinAssemblyInfo>> _sitesBinAssemblyLists;

		// Token: 0x04006DD2 RID: 28114
		private static LocalDataStoreSlot _siteForAssemblyResolveEvent;

		// Token: 0x04006DD3 RID: 28115
		private static bool _inResolveAssemblyHandler;

		// Token: 0x02001258 RID: 4696
		private class _WebApplicationZone
		{
			// Token: 0x0600BA46 RID: 47686 RVA: 0x004BA8CC File Offset: 0x004B8ACC
			public _WebApplicationZone(SPWebApplication app, SPUrlZone zone)
			{
				this.m_application = app;
				this.m_zone = zone;
			}

			// Token: 0x170037A8 RID: 14248
			// (get) Token: 0x0600BA47 RID: 47687 RVA: 0x004BA8E2 File Offset: 0x004B8AE2
			public SPWebApplication WebApplication
			{
				get
				{
					return this.m_application;
				}
			}

			// Token: 0x170037A9 RID: 14249
			// (get) Token: 0x0600BA48 RID: 47688 RVA: 0x004BA8EA File Offset: 0x004B8AEA
			public SPUrlZone Zone
			{
				get
				{
					return this.m_zone;
				}
			}

			// Token: 0x04006DD4 RID: 28116
			private SPWebApplication m_application;

			// Token: 0x04006DD5 RID: 28117
			private SPUrlZone m_zone;
		}
	}
}
